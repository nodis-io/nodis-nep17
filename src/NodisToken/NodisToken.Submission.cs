using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Linq;
using Neo.SmartContract.Framework.Native;
using Neo.SmartContract.Framework.Services;
using System.Numerics;

namespace NodisToken
{
    public class Submission
    {
        public UInt160 Challenger;
        public ByteString ChallengeKey;
        public List<UInt160> Voters;
        public int Difference;
        public List<UInt160> Approvers;
        public int ApproverCount;
        public List<UInt160> Rejecters;
        public int RejecterCount;
        public string Status;
        public string State;
        public BigInteger Timestamp;
        public bool Claimed;
    }

    public partial class NodisToken : Nep17Token
    {
        private static void SetSubmission(ByteString submissionKey, Submission submission)
        {
            var serialized = StdLib.Serialize(submission);
            var submissionStorage = new StorageMap(Storage.CurrentContext, submissionPrefix);
            submissionStorage.Put(submissionKey, serialized);
        }

        private static Submission? GetSubmission(ByteString submissionKey)
        {
            var submissionStorage = new StorageMap(Storage.CurrentReadOnlyContext, submissionPrefix);
            var data = submissionStorage.Get(submissionKey);
            if (data != null)
            {
                return (Submission)StdLib.Deserialize(data);
            }
            return null;
        }

        private static ByteString GenerateSubmissionKey(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            ExecutionEngine.Assert(challenger.IsValid, "Invalid challenger address");
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            return challenger.Concat(challengeKey);
        }

        private static ByteString? CreateSubmission(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var challengeKey = GenerateChallengeKey(owner, challengeId);
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var status = SubmitChallengeInternal(challengeKey, submissionKey);

            if (status)
            {
                var submission = new Submission
                {
                    Challenger = challenger,
                    ChallengeKey = challengeKey,
                    Voters = [],
                    Difference = 0,
                    Approvers = [],
                    ApproverCount = 0,
                    Rejecters = [],
                    RejecterCount = 0,
                    Status = "APPROVED",
                    State = "OPEN",
                    Timestamp = Runtime.Time,
                    Claimed = false
                };
                SetSubmission(submissionKey, submission);
                return submissionKey;
            }
            return null;
        }

        private static bool ApproveSubmissionInternal(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                if (Runtime.Time < submission.Timestamp + submissionExpiry)
                {
                    if (!submission.Voters.Contains(voter))
                    {
                        submission.Voters.Add(voter);
                        submission.Approvers.Add(voter);

                        var approverCount = submission.Approvers.Count;
                        var rejecterCount = submission.Rejecters.Count;
                        var difference = approverCount - rejecterCount;
                        var status = difference >= 0 ? "APPROVED" : "REJECTED";

                        submission.ApproverCount = approverCount;
                        submission.Difference = difference;
                        submission.Status = status;
                        SetSubmission(submissionKey, submission);
                        return true;
                    }
                }
                else
                {
                    submission.State = "CLOSED";
                    SetSubmission(submissionKey, submission);
                }
            }
            return false;
        }

        private static bool RejectSubmissionInternal(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                var currentTime = Runtime.Time;
                if (currentTime < submission.Timestamp + submissionExpiry)
                {
                    if (!submission.Voters.Contains(voter))
                    {
                        submission.Voters.Add(voter);
                        submission.Rejecters.Add(voter);

                        var approverCount = submission.Approvers.Count;
                        var rejecterCount = submission.Rejecters.Count;
                        var difference = approverCount - rejecterCount;
                        var status = difference >= 0 ? "APPROVED" : "REJECTED";

                        submission.RejecterCount = rejecterCount;
                        submission.Difference = difference;
                        submission.Status = status;
                        SetSubmission(submissionKey, submission);
                        return true;
                    }
                }
                else
                {
                    submission.State = "CLOSED";
                    SetSubmission(submissionKey, submission);
                }
            }
            return false;
        }

        private static bool PromoterFundClaim(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                if (Runtime.Time >= submission.Timestamp + submissionExpiry)
                {
                    submission.State = "CLOSED";
                    if (submission.Status == "APPROVED")
                    {
                        if (!submission.Claimed)
                        {
                            submission.Claimed = true;
                            SetSubmission(submissionKey, submission);
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        private static BigInteger RejecterFundClaim(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                if (submission.Status == "REJECTED" && Runtime.Time >= submission.Timestamp + submissionExpiry)
                {
                    if (Remove(submission.Rejecters, voter))
                    {
                        submission.State = "CLOSED";
                        SetSubmission(submissionKey, submission);
                        return submission.RejecterCount;
                    }
                }
            }
            return 0;
        }

        private static BigInteger ApproverFundClaim(UInt160 voter, UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                if (submission.Status == "APPROVED" && Runtime.Time >= submission.Timestamp + submissionExpiry)
                {
                    if (Remove(submission.Approvers, voter))
                    {
                        submission.State = "CLOSED";
                        SetSubmission(submissionKey, submission);
                        return submission.ApproverCount;
                    }
                }
            }
            return 0;
        }

        private static BigInteger SubmissionApproverNumberInternal(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                return submission.Approvers.Count;
            }
            return 0;
        }

        private static BigInteger SubmissionRejecterNumberInternal(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                return submission.Rejecters.Count;
            }
            return 0;
        }

        private static BigInteger SubmissionExpiryDateInternal(UInt160 challenger, UInt160 owner, ByteString challengeId)
        {
            var submissionKey = GenerateSubmissionKey(challenger, owner, challengeId);
            var submission = GetSubmission(submissionKey);
            if (submission != null)
            {
                return submission.Timestamp + submissionExpiry;
            }
            return 0;
        }

        private static bool Remove(List<UInt160> array, UInt160 item)
        {
            for (int i = 0; i < array.Count; i++)
            {
                if (array[i].Equals(item))
                {
                    array.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }
    }
}
