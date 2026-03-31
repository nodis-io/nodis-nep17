using Microsoft.VisualStudio.TestTools.UnitTesting;
using Neo.SmartContract.Testing;
using Neo.SmartContract.Testing.InvalidTypes;
using Neo.SmartContract.Testing.TestingStandards;
using System;
using System.Numerics;

namespace NodisToken.Tests
{
    [TestClass]
    public class NodisNep17Tests : Nep17Tests<Neo.SmartContract.Testing.NodisToken>
    {
        #region Expected values in base tests

        public override BigInteger ExpectedTotalSupply => (BigInteger)100_000_000 * 100_000_000;
        public override string ExpectedSymbol => "NODIS";
        public override byte ExpectedDecimals => 8;

        #endregion

        /// <summary>
        /// Initialize Test
        /// </summary>
        public NodisNep17Tests() : base(Neo.SmartContract.Testing.NodisToken.Nef, Neo.SmartContract.Testing.NodisToken.Manifest)
        {
            TestCleanup.TestInitialize(typeof(Neo.SmartContract.Testing.NodisToken));
        }

        [TestMethod]
        public override void TestTransfer()
        {
            Assert.IsTrue(Contract.BalanceOf(Alice.Account) > 0);
            base.TestTransfer();
        }

        [TestMethod]
        public void TestAllowance()
        {
            Assert.AreEqual(0, Contract.Allowance(Alice.Account, Bob.Account));

            Assert.Throws<Exception>(() => Contract.Allowance(Alice.Account, InvalidUInt160.Null));
            Assert.Throws<Exception>(() => Contract.Allowance(Alice.Account, InvalidUInt160.InvalidType));
            Assert.Throws<Exception>(() => Contract.Allowance(Alice.Account, InvalidUInt160.InvalidLength));
            Assert.Throws<Exception>(() => Contract.Allowance(Alice.Account, InvalidUInt160.Zero));

            Assert.Throws<Exception>(() => Contract.Allowance(InvalidUInt160.Null, Alice.Account));
            Assert.Throws<Exception>(() => Contract.Allowance(InvalidUInt160.InvalidType, Alice.Account));
            Assert.Throws<Exception>(() => Contract.Allowance(InvalidUInt160.InvalidLength, Alice.Account));
            Assert.Throws<Exception>(() => Contract.Allowance(InvalidUInt160.Zero, Alice.Account));
        }

        [TestMethod]
        public void TestApprove()
        {
            var spender1 = TestEngine.GetNewSigner().Account;
            var spender2 = TestEngine.GetNewSigner().Account;

            // Invalid owner witness (Bob signing but owner is Alice)
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, Bob.Account, 100));

            // Invalid spender address
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, InvalidUInt160.Null, 100));
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, InvalidUInt160.Zero, 100));
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, InvalidUInt160.InvalidType, 100));
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, InvalidUInt160.InvalidLength, 100));

            // Negative amount
            Engine.SetTransactionSigners(Alice);
            Assert.Throws<Exception>(() => Contract.Approve(Alice.Account, Bob.Account, -1));

            // Approve(owner, owner, amount) returns true and does not change Allowance(owner, other)
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, Alice.Account, 999));
            Assert.AreEqual(0, Contract.Allowance(Alice.Account, Bob.Account));

            // Approve 0 when no prior allowance - success, Allowance stays 0
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, 0));
            Assert.AreEqual(0, Contract.Allowance(Alice.Account, spender1));

            // Insufficient balance: approve amount greater than balance throws
            var poorOwner = TestEngine.GetNewSigner().Account;
            Engine.SetTransactionSigners(poorOwner);
            Assert.Throws<Exception>(() => Contract.Approve(poorOwner, Bob.Account, 1));

            // Approve amount exactly equal to balance - success
            var amountForSpender = (BigInteger)1000;
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.Transfer(Contract.Owner, Bob.Account, amountForSpender);
            Engine.SetTransactionSigners(Bob);
            Assert.IsTrue(Contract.Approve(Bob.Account, spender1, amountForSpender));
            Assert.AreEqual(amountForSpender, Contract.Allowance(Bob.Account, spender1));

            // Approve amount greater than balance - throws
            Engine.SetTransactionSigners(Bob);
            Assert.Throws<Exception>(() => Contract.Approve(Bob.Account, spender2, amountForSpender + 1));

            // Multiple spenders: different allowances for spender1 and spender2
            var amountSpender2 = (BigInteger)500;
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.Transfer(Contract.Owner, Bob.Account, amountSpender2);
            Engine.SetTransactionSigners(Bob);
            Assert.IsTrue(Contract.Approve(Bob.Account, spender2, amountSpender2));
            Assert.AreEqual(amountForSpender, Contract.Allowance(Bob.Account, spender1));
            Assert.AreEqual(amountSpender2, Contract.Allowance(Bob.Account, spender2));

            // Decrease approval (same spender, smaller amount)
            var newAmount = (BigInteger)300;
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, newAmount));
            Assert.AreEqual(newAmount, Contract.Allowance(Alice.Account, spender1));

            // Increase approval (same spender, larger amount when balance allows)
            var increasedAmount = (BigInteger)1500;
            var aliceBalance = Contract.BalanceOf(Alice.Account) ?? 0;
            if (aliceBalance < increasedAmount)
            {
                Engine.SetTransactionSigners(Contract.Owner!);
                Contract.Transfer(Contract.Owner, Alice.Account, increasedAmount - aliceBalance);
            }
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, increasedAmount));
            Assert.AreEqual(increasedAmount, Contract.Allowance(Alice.Account, spender1));

            // Approve 0 clears allowance
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, 0));
            Assert.AreEqual(0, Contract.Allowance(Alice.Account, spender1));

            // Approve same amount again (idempotent) - success
            Engine.SetTransactionSigners(Alice);
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, increasedAmount));
            Assert.IsTrue(Contract.Approve(Alice.Account, spender1, increasedAmount));
            Assert.AreEqual(increasedAmount, Contract.Allowance(Alice.Account, spender1));
        }

        [TestMethod]
        public void TestTransferFrom()
        {
            var User_A = TestEngine.GetNewSigner().Account;
            var User_B = TestEngine.GetNewSigner().Account;
            var User_C = TestEngine.GetNewSigner().Account;

            // Wrong signed

            Engine.SetTransactionSigners(User_B);
            Assert.Throws<Exception>(() => Contract.Approve(User_A, User_B, 123));

            // Correct signed

            Engine.SetTransactionSigners(User_A);
            Assert.Throws<Exception>(() => Contract.Approve(User_A, User_B, -123));
            Assert.Throws<Exception>(() => Contract.Approve(User_A, InvalidUInt160.InvalidLength, 123));
            Assert.Throws<Exception>(() => Contract.Approve(User_A, InvalidUInt160.InvalidType, 123));
            Assert.Throws<Exception>(() => Contract.Approve(User_A, InvalidUInt160.Zero, 123));
            Assert.Throws<Exception>(() => Contract.Approve(User_A, InvalidUInt160.Null, 123));

            Assert.IsTrue(Contract.Approve(User_A, User_A, 123));
            Assert.AreEqual(0, Contract.Allowance(User_A, User_B));

            Assert.Throws<Exception>(() => Contract.Approve(User_A, User_B, -1));
            Assert.Throws<Exception>(() => Contract.Approve(User_A, User_B, 123));

            // Add balance to User_A
            Engine.SetTransactionSigners(Contract.Owner!);
            Contract.Transfer(Contract.Owner, User_A, 123);
            AssertTransferEvent(Contract.Owner, User_A, 123);

            Engine.SetTransactionSigners(User_A);
            Assert.Throws<Exception>(() => Contract.Approve(User_A, User_B, 124));
            Assert.IsTrue(Contract.Approve(User_A, User_B, 123));
            Assert.AreEqual(123, Contract.Allowance(User_A, User_B));
            Assert.IsTrue(Contract.Approve(User_A, User_B, 0));
            Assert.AreEqual(0, Contract.Allowance(User_A, User_B));
            Assert.IsTrue(Contract.Approve(User_A, User_B, 123));
            Assert.AreEqual(123, Contract.Allowance(User_A, User_B));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_B, User_C, 1));

            // TransferFrom tests

            Engine.SetTransactionSigners(User_B);

            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, User_B, -1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, InvalidUInt160.Null, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, InvalidUInt160.InvalidType, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, InvalidUInt160.InvalidLength, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, InvalidUInt160.Zero, 1));

            Assert.Throws<Exception>(() => Contract.TransferFrom(InvalidUInt160.Null, User_A, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(InvalidUInt160.InvalidType, User_A, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(InvalidUInt160.InvalidLength, User_A, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(InvalidUInt160.Zero, User_A, 1));
            Assert.Throws<Exception>(() => Contract.TransferFrom(User_A, User_B, 124));

            Assert.IsTrue(Contract.TransferFrom(User_A, User_C, 120));
            AssertTransferEvent(User_A, User_C, 120);
            Assert.IsTrue(Contract.TransferFrom(User_A, User_C, 3));
            AssertTransferEvent(User_A, User_C, 3);
        }
    }
}
