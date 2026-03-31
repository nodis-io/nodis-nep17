using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Attributes;
using Neo.SmartContract.Framework.Services;
using System.Numerics;

namespace NodisToken
{
    public partial class NodisToken : Nep17Token
    {
        private static ByteString GenerateBusinessKey(UInt160 address) => ((ByteString)"Business:").Concat(address);

        private static bool RegisterBusinessInternal(UInt160 address)
        {
            StorageMap miningStorage = new StorageMap(Storage.CurrentContext, miningPrefix);
            var key = GenerateBusinessKey(address);
            miningStorage.Put(key, 1);
            return true;
        }

        private static bool CheckBusinessInternal(UInt160 address)
        {
            StorageMap miningStorage = new StorageMap(Storage.CurrentReadOnlyContext, miningPrefix);
            var key = GenerateBusinessKey(address);
            var status = miningStorage.GetInteger(key);
            return status == 1;
        }

        private static bool Signout(UInt160 address)
        {
            StorageMap miningStorage = new StorageMap(Storage.CurrentContext, miningPrefix);
            var key = GenerateBusinessKey(address);
            miningStorage.Delete(key);
            return true;
        }

        private static BigInteger CalculateMiningRate()
        {
            return BalanceOf(ChallengeSystemReserve) / 5_900_000;
        }

        private static BigInteger CalculatePromoterMiningRate()
        {
            return CalculateMiningRate();
        }

        private static BigInteger CalculateApproverMiningRate(BigInteger numberOfApprovers)
        {
            var miningRate = CalculateMiningRate();
            var rate = miningRate / 100;
            var approversReward = 60 * rate;
            return approversReward / numberOfApprovers;
        }

        private static BigInteger CalculateRejecterMiningRate(BigInteger numberOfRejecters)
        {
            var miningRate = CalculateMiningRate();
            var rate = miningRate / 100;
            var rejectersReward = 40 * rate;
            return rejectersReward / numberOfRejecters;
        }

        [NoReentrant]
        private static bool ClaimFunds(UInt160 to, BigInteger amount)
        {
            ExecutionEngine.Assert(to.IsValid && !to.IsZero, "Invalid to address");
            ExecutionEngine.Assert(amount > 0, "Amount must be greater than zero");

            ExecutionEngine.Assert(UpdateBalance(ChallengeSystemReserve, -amount), "Insufficient tokens in Reserve");
            ExecutionEngine.Assert(UpdateBalance(to, amount), "Error while increasing balance");

            PostTransfer(ChallengeSystemReserve, to, amount, null);

            return true;
        }

        public static bool RegisterBusiness(UInt160 address)
        {
            ExecutionEngine.Assert(address.IsValid && !address.IsZero, "Invalid address");
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");
            return RegisterBusinessInternal(address);
        }

        [Safe]
        public static bool CheckBusiness(UInt160 address)
        {
            ExecutionEngine.Assert(address.IsValid && !address.IsZero, "Invalid address");
            return CheckBusinessInternal(address);
        }

        public static bool SignoutBusiness(UInt160 address)
        {
            ExecutionEngine.Assert(address.IsValid && !address.IsZero, "Invalid address");
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");
            return Signout(address);
        }

        [Safe]
        public static UInt160 GetReserve()
        {
            return ChallengeSystemReserve;
        }

        [Safe]
        public static BigInteger ChallengeReserve()
        {
            return BalanceOf(ChallengeSystemReserve);
        }

        [Safe]
        public static BigInteger GetMiningRate()
        {
            return CalculateMiningRate();
        }

        [Safe]
        public static BigInteger GetPromoterMiningRate()
        {
            return CalculatePromoterMiningRate();
        }

        [Safe]
        public static BigInteger GetApproverMiningRate(BigInteger numberOfApprovers)
        {
            ExecutionEngine.Assert(numberOfApprovers > 0, "Number of approvers must be greater than zero");
            return CalculateApproverMiningRate(numberOfApprovers);
        }

        [Safe]
        public static BigInteger GetRejecterMiningRate(BigInteger numberOfRejecters)
        {
            ExecutionEngine.Assert(numberOfRejecters > 0, "Number of rejecters must be greater than zero");
            return CalculateRejecterMiningRate(numberOfRejecters);
        }

        [Safe]
        public static BigInteger CheckChallengePackage(UInt160 owner)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return CheckChallengePackageInternal(owner);
        }

        public static BigInteger BuyChallengePackage(UInt160 business, BigInteger number)
        {
            ExecutionEngine.Assert(business.IsValid && !business.IsZero, "Invalid business address");
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");
            return BuyChallengePackageInternal(business, number);
        }

        public static bool CreateChallenge(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(Runtime.CheckWitness(owner), "Invalid owner witness");
            ExecutionEngine.Assert(CheckBusinessInternal(owner), "Business not registered");
            return CreateChallengeInternal(owner, challengeId);
        }

        public static bool CloseChallenge(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(Runtime.CheckWitness(owner), "Invalid owner witness");
            ExecutionEngine.Assert(CheckBusinessInternal(owner), "Business not registered");
            return CloseChallengeInternal(owner, challengeId);
        }

        [Safe]
        public static bool IsChallengeClosed(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return IsChallengeClosedInternal(owner, challengeId);
        }

        [Safe]
        public static bool IsChallengeOpen(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return IsChallengeOpenInternal(owner, challengeId);
        }

        [Safe]
        public static BigInteger SubmissionNumber(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return SubmissionNumberInternal(owner, challengeId);
        }

        [Safe]
        public static BigInteger ChallengeExpiryDate(UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return ChallengeExpiryDateInternal(owner, challengeId);
        }

        public static ByteString? Submit(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(challenger), "Invalid challenger witness");
            return CreateSubmission(challenger, owner, challengeId);
        }

        [Safe]
        public static BigInteger SubmissionApproverNumber(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return SubmissionApproverNumberInternal(challenger, owner, challengeId);
        }

        [Safe]
        public static BigInteger SubmissionRejecterNumber(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return SubmissionRejecterNumberInternal(challenger, owner, challengeId);
        }

        [Safe]
        public static BigInteger SubmissionExpiryDate(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            return SubmissionExpiryDateInternal(challenger, owner, challengeId);
        }

        public static bool ApproveSubmission(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(voter), "Invalid voter witness");
            return ApproveSubmissionInternal(voter, challenger, owner, challengeId);
        }

        public static bool RejectSubmission(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(voter), "Invalid voter witness");
            return RejectSubmissionInternal(voter, challenger, owner, challengeId);
        }

        public static bool PromoterClaim(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(challenger), "Invalid challenger witness");

            var isApproved = PromoterFundClaim(challenger, owner, challengeId);
            if (isApproved)
            {
                var amount = CalculatePromoterMiningRate();
                return ClaimFunds(challenger, amount);
            }
            return false;
        }

        public static bool ApproverClaim(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(voter), "Invalid voter witness");

            var hasApproved = ApproverFundClaim(voter, challenger, owner, challengeId);
            if (hasApproved > 0)
            {
                var amount = CalculateApproverMiningRate(hasApproved);
                return ClaimFunds(voter, amount);
            }
            return false;
        }

        public static bool RejecterClaim(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid && !challenger.IsZero, "Invalid challenger address");
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(Runtime.CheckWitness(voter), "Invalid voter witness");

            var hasRejected = RejecterFundClaim(voter, challenger, owner, challengeId);
            if (hasRejected > 0)
            {
                var amount = CalculateRejecterMiningRate(hasRejected);
                return ClaimFunds(voter, amount);
            }
            return false;
        }

        public static bool LoadChallengeReserve(BigInteger amount)
        {
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");
            ExecutionEngine.Assert(amount > 0, "Amount must be greater than zero");

            ExecutionEngine.Assert(UpdateBalance(GetOwner(), -amount), "Insufficient tokens in owner");
            ExecutionEngine.Assert(UpdateBalance(ChallengeSystemReserve, amount), "Error while increasing balance");
            ExecutionEngine.Assert(BalanceOf(ChallengeSystemReserve) <= ChallengeSystemInitialAmount, "Funds would exceed maximum amount");

            return true;
        }
    }
}
