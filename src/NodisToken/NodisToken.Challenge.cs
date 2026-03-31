using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Linq;
using Neo.SmartContract.Framework.Native;
using Neo.SmartContract.Framework.Services;
using System.Numerics;

namespace NodisToken
{
    public class Challenge
    {
        public UInt160 Owner;
        public ByteString ChallengeId;
        public string State;
        public List<ByteString> Submissions;
        public BigInteger Timestamp;
    }

    public partial class NodisToken : Nep17Token
    {
        private static ByteString GenerateChallengeKey(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid, "Invalid owner address");
            ExecutionEngine.Assert(challengeId.Length > 0 && challengeId.Length < 24 , "Challenge id must be between 1 and 23 characters long");
            return owner.Concat(challengeId);
        }

        private static ByteString Concat(ByteString key, UInt160 owner) => key.Concat(owner);

        private static void SetChallenge(ByteString challengeKey, Challenge challenge)
        {
            var challengeStorage = new StorageMap(Storage.CurrentContext, challengePrefix);
            challengeStorage.Put(challengeKey, StdLib.Serialize(challenge));
        }

        private static Challenge? GetChallenge(ByteString challengeKey)
        {
            var challengeStorage = new StorageMap(Storage.CurrentReadOnlyContext, challengePrefix);
            var data = challengeStorage.Get(challengeKey);
            if (data != null)
            {
                return (Challenge)StdLib.Deserialize(data);
            }
            return null;
        }

        private static BigInteger LastChallengeTimestamp(UInt160 owner)
        {
            var challengeStorage = new StorageMap(Storage.CurrentReadOnlyContext, challengePrefix);
            var key = Concat("Last_Challenge_", owner);
            var timestamp = challengeStorage.Get(key);
            return timestamp != null ? (BigInteger)timestamp : 0;
        }

        private static void UpdateLastChallengeDate(UInt160 owner, BigInteger timestamp)
        {
            var challengeStorage = new StorageMap(Storage.CurrentContext, challengePrefix);
            var key = Concat("Last_Challenge_", owner);
            challengeStorage.Put(key, timestamp);
        }

        private static BigInteger CheckChallengePackageInternal(UInt160 owner)
        {
            var challengeStorage = new StorageMap(Storage.CurrentReadOnlyContext, challengePrefix);
            var key = Concat("Challenge_Package_", owner);
            var challenges = challengeStorage.Get(key);
            return challenges != null ? (BigInteger)challenges : 0;
        }

        private static BigInteger BuyChallengePackageInternal(UInt160 owner, BigInteger newChallenges)
        {
            var challengeStorage = new StorageMap(Storage.CurrentContext, challengePrefix);
            var key = Concat("Challenge_Package_", owner);
            var currentChallenges = CheckChallengePackageInternal(owner);
            var numberChallenges = currentChallenges + newChallenges;
            challengeStorage.Put(key, numberChallenges);
            return numberChallenges;
        }

        private static void DecrementChallengePackage(UInt160 owner)
        {
            var challengeStorage = new StorageMap(Storage.CurrentContext, challengePrefix);
            var key = Concat("Challenge_Package_", owner);
            var currentChallenges = CheckChallengePackageInternal(owner);
            var numberChallenges = currentChallenges - 1;
            challengeStorage.Put(key, numberChallenges);
        }

        private static bool CreateChallengeInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var lastChallengeDate = LastChallengeTimestamp(owner);
            var challengePackage = CheckChallengePackageInternal(owner);
            var usingPackage = false;
            var canCreateChallenge = false;
            var currentTime = Runtime.Time;

            if (currentTime > lastChallengeDate + challengeCooldown)
            {
                canCreateChallenge = true;
            }
            else if (challengePackage > 0)
            {
                canCreateChallenge = true;
                usingPackage = true;
            }

            if (canCreateChallenge)
            {
                var existingChallenge = GetChallenge(challengeKey);
                if (existingChallenge == null)
                {
                    var challenge = new Challenge
                    {
                        Owner = owner,
                        ChallengeId = challengeId,
                        State = "OPEN",
                        Submissions = [],
                        Timestamp = currentTime
                    };
                    SetChallenge(challengeKey, challenge);
                    UpdateLastChallengeDate(owner, currentTime);
                    if (usingPackage)
                    {
                        DecrementChallengePackage(owner);
                    }
                    return true;
                }
            }
            return false;
        }

        private static bool SubmitChallengeInternal(ByteString challengeKey, ByteString submissionKey)
        {
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                if (challenge.State == "OPEN")
                {
                    if (challenge.Submissions.Contains(submissionKey))
                    {
                        return false;
                    }
                    challenge.Submissions.Add(submissionKey);
                    SetChallenge(challengeKey, challenge);
                    return true;
                }
            }
            return false;
        }

        private static bool CloseChallengeInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                if (challenge.State != "CLOSED")
                {
                    challenge.State = "CLOSED";
                    SetChallenge(challengeKey, challenge);
                }
                return true;
            }
            return false;
        }

        private static bool IsChallengeClosedInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                return challenge.State == "CLOSED";
            }
            return false;
        }

        private static bool IsChallengeOpenInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                return challenge.State == "OPEN";
            }
            return false;
        }

        private static BigInteger SubmissionNumberInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                return challenge.Submissions.Count;
            }
            return 0;
        }

        private static BigInteger ChallengeExpiryDateInternal(UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var challenge = GetChallenge(challengeKey);
            if (challenge != null)
            {
                return challenge.Timestamp + challengeExpiry;
            }
            return 0;
        }
    }
}
