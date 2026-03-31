using Microsoft.VisualStudio.TestTools.UnitTesting;
using Neo.SmartContract.Testing;
using Neo.SmartContract.Testing.InvalidTypes;
using Neo.SmartContract.Testing.TestingStandards;
using System.Numerics;
using System.Text;

namespace NodisToken.Tests
{
    [TestClass]
    public class NodisMiningTests : TestBase<Neo.SmartContract.Testing.NodisToken>
    {
        #region Expected values

        public BigInteger ExpectedChallengeSystemInitialAmount => (BigInteger)59_000_000 * 100_000_000;
        public BigInteger ExpectedInitialTokenOwnerAmount => (BigInteger)41_000_000 * 100_000_000;
        public BigInteger ExpectedInitialMiningRate => (BigInteger)1_000_000_000;
        private const ulong SubmissionExpiry = 604_800_000;
        private const ulong ChallengeCooldownMs = 2_592_000_000;

        #endregion


        /// <summary>
        /// Initialize Test
        /// </summary>
        public NodisMiningTests() : base(Neo.SmartContract.Testing.NodisToken.Nef, Neo.SmartContract.Testing.NodisToken.Manifest)
        {
            TestCleanup.TestInitialize(typeof(Neo.SmartContract.Testing.NodisToken));
        }

        [TestMethod]
        public void TestRegisterBusiness()
        {
            // Invalid address
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.Throws<Exception>(() => Contract.RegisterBusiness(InvalidUInt160.Null));
            Assert.Throws<Exception>(() => Contract.RegisterBusiness(InvalidUInt160.InvalidType));
            Assert.Throws<Exception>(() => Contract.RegisterBusiness(InvalidUInt160.InvalidLength));
            Assert.Throws<Exception>(() => Contract.RegisterBusiness(InvalidUInt160.Zero));

            // Invalid owner
            Engine.SetTransactionSigners(Bob.Account);
            Assert.Throws<Exception>(() => Contract.RegisterBusiness(Bob.Account));

            // Valid registration
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.IsTrue(Contract.RegisterBusiness(Bob.Account));
            Assert.IsTrue(Contract.CheckBusiness(Bob.Account));
        }

        [TestMethod]
        public void TestCheckBusiness()
        {
            // Invalid address
            Assert.Throws<Exception>(() => Contract.CheckBusiness(InvalidUInt160.Null));
            Assert.Throws<Exception>(() => Contract.CheckBusiness(InvalidUInt160.InvalidType));
            Assert.Throws<Exception>(() => Contract.CheckBusiness(InvalidUInt160.InvalidLength));
            Assert.Throws<Exception>(() => Contract.CheckBusiness(InvalidUInt160.Zero));

            // Not registered
            Assert.IsFalse(Contract.CheckBusiness(Bob.Account));

            // Register and check
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Bob.Account);
            Assert.IsTrue(Contract.CheckBusiness(Bob.Account));
        }

        [TestMethod]
        public void TestSignoutBusiness()
        {
            // Invalid address
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.Throws<Exception>(() => Contract.SignoutBusiness(InvalidUInt160.Null));
            Assert.Throws<Exception>(() => Contract.SignoutBusiness(InvalidUInt160.InvalidType));
            Assert.Throws<Exception>(() => Contract.SignoutBusiness(InvalidUInt160.InvalidLength));
            Assert.Throws<Exception>(() => Contract.SignoutBusiness(InvalidUInt160.Zero));

            // Invalid owner
            Engine.SetTransactionSigners(Bob.Account);
            Assert.Throws<Exception>(() => Contract.SignoutBusiness(Bob.Account));

            // Register, signout and verify
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Bob.Account);
            Assert.IsTrue(Contract.CheckBusiness(Bob.Account));
            Assert.IsTrue(Contract.SignoutBusiness(Bob.Account));
            Assert.IsFalse(Contract.CheckBusiness(Bob.Account));
        }

        [TestMethod]
        public void TestChallengeReserve()
        {
            // Initially should be ExpectedChallengeSystemInitialAmount 
            Assert.AreEqual(ExpectedChallengeSystemInitialAmount, Contract.ChallengeReserve);

            // Unload reserve and check
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, 5_000_000 * BigInteger.Pow(10, 8)));
            Assert.AreEqual(ExpectedChallengeSystemInitialAmount - 5_000_000 * BigInteger.Pow(10, 8), Contract.ChallengeReserve);
        }

        [TestMethod]
        public void TestGetMiningRate()
        {
            // Initially should be ExpectedInitialMiningRate
            Assert.AreEqual(ExpectedInitialMiningRate, Contract.MiningRate);

            // Unload reserve and check mining rate
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, 15_000_000 * BigInteger.Pow(10, 8)));
            Assert.AreNotEqual(ExpectedInitialMiningRate, Contract.MiningRate);
            Assert.AreEqual(Contract.ChallengeReserve / 5_900_000, Contract.MiningRate);
        }

        [TestMethod]
        public void TestGetPromoterMiningRate()
        {
            // Initially should be ExpectedInitialMiningRate
            Assert.AreEqual(ExpectedInitialMiningRate, Contract.PromoterMiningRate);

            // Unload reserve and check mining rate
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, 15_000_000 * BigInteger.Pow(10, 8)));
            Assert.AreNotEqual(ExpectedInitialMiningRate, Contract.PromoterMiningRate);
            Assert.AreEqual(Contract.ChallengeReserve / 5_900_000, Contract.PromoterMiningRate);
        }

        [TestMethod]
        public void TestGetApproverMiningRate()
        {
            // Invalid number of approvers
            Assert.Throws<Exception>(() => Contract.GetApproverMiningRate(0));
            Assert.Throws<Exception>(() => Contract.GetApproverMiningRate(-1));

            // Initial
            var approversNumber = 1;
            var approverRate = 60 * (Contract.MiningRate / 100) / approversNumber;
            Assert.AreEqual(approverRate, Contract.GetApproverMiningRate(approversNumber));
            Assert.AreEqual(approverRate / 2, Contract.GetApproverMiningRate(approversNumber * 2));

            // Unload reserve and check
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, 15_000_000 * BigInteger.Pow(10, 8)));

            Assert.AreNotEqual(approverRate, Contract.GetApproverMiningRate(approversNumber));
            Assert.AreEqual(60 * (Contract.MiningRate / 100) / approversNumber, Contract.GetApproverMiningRate(approversNumber));
        }

        [TestMethod]
        public void TestGetRejecterMiningRate()
        {
            // Invalid number of rejecters
            Assert.Throws<Exception>(() => Contract.GetRejecterMiningRate(0));
            Assert.Throws<Exception>(() => Contract.GetRejecterMiningRate(-1));

            // Initial
            var approversNumber = 1;
            var approverRate = 40 * (Contract.MiningRate / 100) / approversNumber;
            Assert.AreEqual(approverRate, Contract.GetRejecterMiningRate(approversNumber));
            Assert.AreEqual(approverRate / 2, Contract.GetRejecterMiningRate(approversNumber * 2));

            // Unload reserve and check
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, 15_000_000 * BigInteger.Pow(10, 8)));

            Assert.AreNotEqual(approverRate, Contract.GetRejecterMiningRate(approversNumber));
            Assert.AreEqual(40 * (Contract.MiningRate / 100) / approversNumber, Contract.GetRejecterMiningRate(approversNumber));
        }

        [TestMethod]
        public void TestCheckChallengePackage()
        {
            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.CheckChallengePackage(InvalidUInt160.Null));
            Assert.Throws<Exception>(() => Contract.CheckChallengePackage(InvalidUInt160.InvalidType));
            Assert.Throws<Exception>(() => Contract.CheckChallengePackage(InvalidUInt160.InvalidLength));
            Assert.Throws<Exception>(() => Contract.CheckChallengePackage(InvalidUInt160.Zero));

            // Initially should be 0
            Assert.AreEqual(0, Contract.CheckChallengePackage(Alice.Account));

            // Buy package and check
            Engine.SetTransactionSigners(Contract.Owner!);
            var packageSize = (BigInteger)5;
            Contract.BuyChallengePackage(Alice.Account, packageSize);
            Assert.AreEqual(packageSize, Contract.CheckChallengePackage(Alice.Account));
        }

        [TestMethod]
        public void TestBuyChallengePackage()
        {
            var User_A = TestEngine.GetNewSigner().Account;
            var User_B = TestEngine.GetNewSigner().Account;

            // Invalid business address
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.Throws<Exception>(() => Contract.BuyChallengePackage(InvalidUInt160.Null, 1));
            Assert.Throws<Exception>(() => Contract.BuyChallengePackage(InvalidUInt160.InvalidType, 1));
            Assert.Throws<Exception>(() => Contract.BuyChallengePackage(InvalidUInt160.InvalidLength, 1));
            Assert.Throws<Exception>(() => Contract.BuyChallengePackage(InvalidUInt160.Zero, 1));

            // Invalid owner
            Engine.SetTransactionSigners(User_B);
            Assert.Throws<Exception>(() => Contract.BuyChallengePackage(User_A, 1));

            // Valid purchase
            Engine.SetTransactionSigners(Contract.Owner!);
            var initialPackage = Contract.CheckChallengePackage(User_A);
            var packageSize = (BigInteger)10;
            var newPackage = Contract.BuyChallengePackage(User_A, packageSize);
            Assert.AreEqual(initialPackage + packageSize, newPackage);
            Assert.AreEqual(initialPackage + packageSize, Contract.CheckChallengePackage(User_A));

            // Buy more
            var additionalPackage = (BigInteger)5;
            var finalPackage = Contract.BuyChallengePackage(User_A, additionalPackage);
            Assert.AreEqual(initialPackage + packageSize + additionalPackage, finalPackage);
            Assert.AreEqual(initialPackage + packageSize + additionalPackage, Contract.CheckChallengePackage(User_A));
        }

        [TestMethod]
        public void TestGetReserve()
        {
            // GetReserve() return ChallengeSystemReserve
            Assert.IsNotNull(Contract.Reserve);
        }

        [TestMethod]
        public void TestCreateChallenge()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0001");

            // Invalid challenge id (empty)
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.CreateChallenge(Alice.Account, Array.Empty<byte>()));

            // Invalid owner witness (Bob signing but owner is Alice)
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.CreateChallenge(Alice.Account, challengeId));

            // Business not registered
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.CreateChallenge(Alice.Account, challengeId));

            // Setup: register business and buy package
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);

            // Valid creation
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.CreateChallenge(Alice.Account, challengeId));
            Assert.IsTrue(Contract.IsChallengeOpen(Alice.Account, challengeId));
            Assert.IsFalse(Contract.IsChallengeClosed(Alice.Account, challengeId));

            // Failed case by challengeCooldown: without packages and without passing the cooldown cannot create another challenge
            var ownerCooldown = TestEngine.GetNewSigner();
            var challengeIdFirst = Encoding.UTF8.GetBytes("Id0002");
            var challengeIdSecond = Encoding.UTF8.GetBytes("Id0003");
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(ownerCooldown.Account);
            Engine.SetTransactionSigners(ownerCooldown);
            Assert.IsTrue(Contract.CreateChallenge(ownerCooldown.Account, challengeIdFirst));
            Assert.IsTrue(Contract.IsChallengeOpen(ownerCooldown.Account, challengeIdFirst));
            Assert.IsFalse(Contract.CreateChallenge(ownerCooldown.Account, challengeIdSecond));

            // Valid case after passing challengeCooldown: advance time and can create second challenge without package
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(ChallengeCooldownMs + 1));
            Assert.IsTrue(Contract.CreateChallenge(ownerCooldown.Account, challengeIdSecond));
            Assert.IsTrue(Contract.IsChallengeOpen(ownerCooldown.Account, challengeIdSecond));
        }

        [TestMethod]
        public void TestCloseChallenge()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0004");
            var User = TestEngine.GetNewSigner();

            // Invalid challenge id
            Engine.SetTransactionSigners(User);
            Assert.Throws<Exception>(() => Contract.CloseChallenge(User.Account, Array.Empty<byte>()));

            // Invalid owner witness
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.CloseChallenge(User.Account, challengeId));

            // Business not registered
            Engine.SetTransactionSigners(User);
            Assert.Throws<Exception>(() => Contract.CloseChallenge(User.Account, challengeId));

            // Setup: register business, buy package, create challenge
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(User.Account);
            Contract.BuyChallengePackage(User.Account, 5);
            Engine.SetTransactionSigners(User);
            Contract.CreateChallenge(User.Account, challengeId);

            // Valid close
            Assert.IsTrue(Contract.CloseChallenge(User.Account, challengeId));
            Assert.IsTrue(Contract.IsChallengeClosed(User.Account, challengeId));
            Assert.IsFalse(Contract.IsChallengeOpen(User.Account, challengeId));
        }

        [TestMethod]
        public void TestIsChallengeClosed()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0005");

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.IsChallengeClosed(InvalidUInt160.Null, challengeId));
            Assert.Throws<Exception>(() => Contract.IsChallengeClosed(InvalidUInt160.InvalidType, challengeId));
            Assert.Throws<Exception>(() => Contract.IsChallengeClosed(InvalidUInt160.InvalidLength, challengeId));
            Assert.Throws<Exception>(() => Contract.IsChallengeClosed(InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.IsChallengeClosed(Alice.Account, Array.Empty<byte>()));

            // Non-existent challenge
            Assert.IsFalse(Contract.IsChallengeClosed(Alice.Account, challengeId));

            // Create and close challenge
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Assert.IsFalse(Contract.IsChallengeClosed(Alice.Account, challengeId));
            Contract.CloseChallenge(Alice.Account, challengeId);
            Assert.IsTrue(Contract.IsChallengeClosed(Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestIsChallengeOpen()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0006");

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.IsChallengeOpen(InvalidUInt160.Null, challengeId));
            Assert.Throws<Exception>(() => Contract.IsChallengeOpen(InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.IsChallengeOpen(Alice.Account, Array.Empty<byte>()));

            // Non-existent challenge
            Assert.IsFalse(Contract.IsChallengeOpen(Alice.Account, challengeId));

            // Create challenge
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Assert.IsTrue(Contract.IsChallengeOpen(Alice.Account, challengeId));
            Contract.CloseChallenge(Alice.Account, challengeId);
            Assert.IsFalse(Contract.IsChallengeOpen(Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestSubmissionNumber()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0007");

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.SubmissionNumber(InvalidUInt160.Null, challengeId));
            Assert.Throws<Exception>(() => Contract.SubmissionNumber(InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.SubmissionNumber(Alice.Account, Array.Empty<byte>()));

            // Non-existent challenge
            Assert.AreEqual(0, Contract.SubmissionNumber(Alice.Account, challengeId));

            // Create challenge, no submissions yet
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Assert.AreEqual(0, Contract.SubmissionNumber(Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestChallengeExpiryDate()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0008");

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.ChallengeExpiryDate(InvalidUInt160.Null, challengeId));
            Assert.Throws<Exception>(() => Contract.ChallengeExpiryDate(InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.ChallengeExpiryDate(Alice.Account, Array.Empty<byte>()));

            // Non-existent challenge returns 0
            Assert.AreEqual(0, Contract.ChallengeExpiryDate(Alice.Account, challengeId));

            // Create challenge and check expiry
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            var expiry = Contract.ChallengeExpiryDate(Alice.Account, challengeId);
            Assert.IsTrue(expiry > 0);
        }

        [TestMethod]
        public void TestSubmit()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0009");

            // Invalid owner address
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.Submit(Bob.Account, InvalidUInt160.Null, challengeId));
            Assert.Throws<Exception>(() => Contract.Submit(Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.Submit(Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid challenger witness (Alice signing but challenger is Bob)
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.Submit(Bob.Account, Alice.Account, challengeId));

            // Setup: register business, buy package, create challenge
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);

            // Valid submission
            Engine.SetTransactionSigners(Bob);
            var submissionKey = Contract.Submit(Bob.Account, Alice.Account, challengeId);
            Assert.IsNotNull(submissionKey);
            Assert.AreEqual(1, Contract.SubmissionNumber(Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestSubmissionApproverNumber()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0010");

            // Invalid challenger address
            Assert.Throws<Exception>(() => Contract.SubmissionApproverNumber(InvalidUInt160.Null, Alice.Account, challengeId));
            Assert.Throws<Exception>(() => Contract.SubmissionApproverNumber(InvalidUInt160.Zero, Alice.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.SubmissionApproverNumber(Bob.Account, InvalidUInt160.Null, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.SubmissionApproverNumber(Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Setup: create challenge and submit
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);

            Assert.AreEqual(0, Contract.SubmissionApproverNumber(Bob.Account, Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestSubmissionRejecterNumber()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0011");

            // Invalid challenger address
            Assert.Throws<Exception>(() => Contract.SubmissionRejecterNumber(InvalidUInt160.Null, Alice.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.SubmissionRejecterNumber(Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.SubmissionRejecterNumber(Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Setup: create challenge and submit
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);

            Assert.AreEqual(0, Contract.SubmissionRejecterNumber(Bob.Account, Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestSubmissionExpiryDate()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0012");

            // Invalid challenger address
            Assert.Throws<Exception>(() => Contract.SubmissionExpiryDate(InvalidUInt160.Null, Alice.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.SubmissionExpiryDate(Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.SubmissionExpiryDate(Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Setup: create challenge and submit
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);

            var expiry = Contract.SubmissionExpiryDate(Bob.Account, Alice.Account, challengeId);
            Assert.IsTrue(expiry > 0);
        }

        [TestMethod]
        public void TestApproveSubmission()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0013");
            var voterSigner = TestEngine.GetNewSigner();

            // Invalid challenger address
            Engine.SetTransactionSigners(voterSigner);
            Assert.Throws<Exception>(() => Contract.ApproveSubmission(voterSigner.Account, InvalidUInt160.Null, Alice.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.ApproveSubmission(voterSigner.Account, Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.ApproveSubmission(voterSigner.Account, Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid voter witness
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.ApproveSubmission(voterSigner.Account, Bob.Account, Alice.Account, challengeId));

            // Setup: create challenge and submit
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);

            // Valid approve
            Engine.SetTransactionSigners(voterSigner);
            Assert.IsTrue(Contract.ApproveSubmission(voterSigner.Account, Bob.Account, Alice.Account, challengeId));
            Assert.AreEqual(1, Contract.SubmissionApproverNumber(Bob.Account, Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestRejectSubmission()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0014");

            // Invalid challenger address
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.RejectSubmission(Alice.Account, InvalidUInt160.Null, Bob.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.RejectSubmission(Alice.Account, Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.RejectSubmission(Alice.Account, Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid voter witness
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.RejectSubmission(Alice.Account, Bob.Account, Alice.Account, challengeId));

            // Setup: Alice=owner, Bob=challenger, create challenge and submit
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);

            // Valid reject from a voter
            var rejecter = TestEngine.GetNewSigner();
            Engine.SetTransactionSigners(rejecter);
            Assert.IsTrue(Contract.RejectSubmission(rejecter.Account, Bob.Account, Alice.Account, challengeId));
            Assert.AreEqual(1, Contract.SubmissionRejecterNumber(Bob.Account, Alice.Account, challengeId));
        }

        [TestMethod]
        public void TestPromoterClaim()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0015");

            // Invalid owner address
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.PromoterClaim(Bob.Account, InvalidUInt160.Null, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.PromoterClaim(Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid challenger witness
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.PromoterClaim(Bob.Account, Alice.Account, challengeId));

            // Failed case: PromoterClaim antes de que expire la submission (PromoterFundClaim no cumple el if) -> false
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Assert.IsFalse(Contract.PromoterClaim(Bob.Account, Alice.Account, challengeId));

            // Valid case: submission APPROVED (from CreateSubmission), passes submission expiry, PromoterClaim executes ClaimFunds
            var challengeIdOk = Encoding.UTF8.GetBytes("Id0016");
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeIdOk);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeIdOk);
            var expectedPromoterAmount = Contract.PromoterMiningRate ?? 0;
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(SubmissionExpiry + 1));
            var balanceBefore = Contract.BalanceOf(Bob.Account) ?? 0;
            Engine.SetTransactionSigners(Bob);
            Assert.IsTrue(Contract.PromoterClaim(Bob.Account, Alice.Account, challengeIdOk));
            Assert.AreEqual(balanceBefore + expectedPromoterAmount, Contract.BalanceOf(Bob.Account) ?? 0);
        }

        [TestMethod]
        public void TestApproverClaim()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0017");
            var approverSigner = TestEngine.GetNewSigner();

            // Invalid challenger address
            Engine.SetTransactionSigners(approverSigner);
            Assert.Throws<Exception>(() => Contract.ApproverClaim(approverSigner.Account, InvalidUInt160.Null, Bob.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.ApproverClaim(approverSigner.Account, Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.ApproverClaim(approverSigner.Account, Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid voter witness
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.ApproverClaim(approverSigner.Account, Bob.Account, Alice.Account, challengeId));

            // Failed case: voter who never approved calls ApproverClaim (after submission expiry) -> false
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(SubmissionExpiry + 1));
            Engine.SetTransactionSigners(approverSigner);
            Assert.IsFalse(Contract.ApproverClaim(approverSigner.Account, Bob.Account, Alice.Account, challengeId));

            // Failed case: claim before submission expiry -> false
            var challengeIdEarly = Encoding.UTF8.GetBytes("Id0018");
            var earlyApprover = TestEngine.GetNewSigner();
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(earlyApprover);
            Contract.ApproveSubmission(earlyApprover.Account, Bob.Account, Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(earlyApprover);
            Assert.IsFalse(Contract.ApproverClaim(earlyApprover.Account, Bob.Account, Alice.Account, challengeIdEarly));

            // Valid case: approver votes, passes submission expiry, ApproverClaim executes ClaimFunds with CalculateApproverMiningRate(1)
            var challengeIdOk = Encoding.UTF8.GetBytes("Id0019");
            var approverOk = TestEngine.GetNewSigner();
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeIdOk);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeIdOk);
            Engine.SetTransactionSigners(approverOk);
            Contract.ApproveSubmission(approverOk.Account, Bob.Account, Alice.Account, challengeIdOk);
            var expectedApproverAmount = Contract.GetApproverMiningRate(1) ?? 0;
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(SubmissionExpiry + 1));
            var balanceBefore = Contract.BalanceOf(approverOk.Account) ?? 0;
            Engine.SetTransactionSigners(approverOk);
            Assert.IsTrue(Contract.ApproverClaim(approverOk.Account, Bob.Account, Alice.Account, challengeIdOk));
            Assert.AreEqual(balanceBefore + expectedApproverAmount, Contract.BalanceOf(approverOk.Account) ?? 0);
        }

        [TestMethod]
        public void TestRejecterClaim()
        {
            var challengeId = Encoding.UTF8.GetBytes("Id0020");
            var rejecterSigner = TestEngine.GetNewSigner();

            // Invalid challenger address
            Engine.SetTransactionSigners(rejecterSigner);
            Assert.Throws<Exception>(() => Contract.RejecterClaim(rejecterSigner.Account, InvalidUInt160.Null, Bob.Account, challengeId));

            // Invalid owner address
            Assert.Throws<Exception>(() => Contract.RejecterClaim(rejecterSigner.Account, Bob.Account, InvalidUInt160.Zero, challengeId));

            // Invalid challenge id
            Assert.Throws<Exception>(() => Contract.RejecterClaim(rejecterSigner.Account, Bob.Account, Alice.Account, Array.Empty<byte>()));

            // Invalid voter witness
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.RejecterClaim(rejecterSigner.Account, Bob.Account, Alice.Account, challengeId));

            // Failed case: voter who never rejected calls RejecterClaim (after submission expiry) -> false
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeId);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeId);
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(SubmissionExpiry + 1));
            Engine.SetTransactionSigners(rejecterSigner);
            Assert.IsFalse(Contract.RejecterClaim(rejecterSigner.Account, Bob.Account, Alice.Account, challengeId));

            // Failed case: claim before submission expiry -> false
            var challengeIdEarly = Encoding.UTF8.GetBytes("Id0021");
            var earlyRejecter = TestEngine.GetNewSigner();
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(earlyRejecter);
            Contract.RejectSubmission(earlyRejecter.Account, Bob.Account, Alice.Account, challengeIdEarly);
            Engine.SetTransactionSigners(earlyRejecter);
            Assert.IsFalse(Contract.RejecterClaim(earlyRejecter.Account, Bob.Account, Alice.Account, challengeIdEarly));

            // Valid case: rejecter votes, status REJECTED, passes submission expiry, RejecterClaim executes ClaimFunds with CalculateRejecterMiningRate(1)
            var challengeIdOk = Encoding.UTF8.GetBytes("Id0022");
            var rejecterOk = TestEngine.GetNewSigner();
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.RegisterBusiness(Alice.Account);
            Contract.BuyChallengePackage(Alice.Account, 5);
            Engine.SetTransactionSigners(Alice);
            Contract.CreateChallenge(Alice.Account, challengeIdOk);
            Engine.SetTransactionSigners(Bob);
            Contract.Submit(Bob.Account, Alice.Account, challengeIdOk);
            Engine.SetTransactionSigners(rejecterOk);
            Contract.RejectSubmission(rejecterOk.Account, Bob.Account, Alice.Account, challengeIdOk);
            var expectedRejecterAmount = Contract.GetRejecterMiningRate(1) ?? 0;
            Engine.PersistingBlock.Advance(TimeSpan.FromMilliseconds(SubmissionExpiry + 1));
            var balanceBefore = Contract.BalanceOf(rejecterOk.Account) ?? 0;
            Engine.SetTransactionSigners(rejecterOk);
            Assert.IsTrue(Contract.RejecterClaim(rejecterOk.Account, Bob.Account, Alice.Account, challengeIdOk));
            Assert.AreEqual(balanceBefore + expectedRejecterAmount, Contract.BalanceOf(rejecterOk.Account) ?? 0);
        }

        [TestMethod]
        public void TestLoadChallengeReserve()
        {
            var amount = (BigInteger)1_000_000 * 100_000_000;

            // Invalid owner
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.LoadChallengeReserve(amount));

            // Amount must be greater than zero
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.Throws<Exception>(() => Contract.LoadChallengeReserve(0));
            Assert.Throws<Exception>(() => Contract.LoadChallengeReserve(-1));

            // Valid load: first decrease reserve (it starts at max), then load from owner
            Engine.SetTransactionSigners(Contract.Reserve!);
            Assert.IsTrue(Contract.Transfer(Contract.Reserve, Bob.Account, amount));
            var reserveAfterTransfer = Contract.ChallengeReserve;
            Engine.SetTransactionSigners(Contract.Owner!);
            Assert.IsTrue(Contract.LoadChallengeReserve(amount));
            Assert.AreEqual(reserveAfterTransfer!.Value + amount, Contract.ChallengeReserve);
        }
    }
}
