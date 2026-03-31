using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Attributes;
using Neo.SmartContract.Framework.Services;
using System.ComponentModel;
using System.Numerics;

namespace NodisToken
{
    public partial class NodisToken : Nep17Token
    {
        public delegate void OnApproveDelegate(UInt160 owner, UInt160 spender, BigInteger amount);

        [DisplayName("Approve")]
        public static event OnApproveDelegate? OnApprove;

        public static bool Approve(UInt160 owner, UInt160 spender, BigInteger amount)
        {
            ExecutionEngine.Assert(Runtime.CheckWitness(owner), "Invalid owner witness");
            ExecutionEngine.Assert(spender.IsValid && !spender.IsZero, "Invalid spender address");
            ExecutionEngine.Assert(amount >= 0, "Amount cannot be negative");
            if (spender.Equals(owner)) return true;

            var ownerBalance = BalanceOf(owner);
            ExecutionEngine.Assert(ownerBalance >= amount, "Insufficient balance to approve");

            var allowanceStorage = new StorageMap(Storage.CurrentContext, allowancePrefix);
            var allowanceKey = owner.Concat(spender);

            if (amount == 0)
            {
                allowanceStorage.Delete(allowanceKey);
            }
            else
            {
                allowanceStorage.Put(allowanceKey, amount);
            }

            OnApprove!(owner, spender, amount);
            return true;
        }

        [Safe]
        public static BigInteger Allowance(UInt160 owner, UInt160 spender)
        {
            ExecutionEngine.Assert(owner.IsValid && !owner.IsZero, "Invalid owner address");
            ExecutionEngine.Assert(spender.IsValid && !spender.IsZero, "Invalid spender address");

            var allowanceStorage = new StorageMap(Storage.CurrentReadOnlyContext, allowancePrefix);
            var allowanceKey = owner.Concat(spender);
            var allowance = allowanceStorage.Get(allowanceKey);
            return allowance != null ? (BigInteger)allowance : 0;
        }

        [NoReentrant]
        public static bool TransferFrom(UInt160 from, UInt160 to, BigInteger amount, object? data = null)
        {
            ExecutionEngine.Assert(amount > 0, "Amount must be greater than zero");
            ExecutionEngine.Assert(from.IsValid && !from.IsZero, "Invalid from address");
            ExecutionEngine.Assert(to.IsValid && !to.IsZero, "Invalid to address");

            var allowanceStorage = new StorageMap(Storage.CurrentContext, allowancePrefix);
            var allowanceKey = from.Concat(Runtime.Transaction.Sender);
            var allowance = allowanceStorage.Get(allowanceKey);
            var currentAllowance = allowance != null ? (BigInteger)allowance : 0;
            ExecutionEngine.Assert(currentAllowance >= amount, "Insufficient funds approved");

            var newAllowance = currentAllowance - amount;
            if (newAllowance == 0)
            {
                allowanceStorage.Delete(allowanceKey);
            }
            else
            {
                allowanceStorage.Put(allowanceKey, newAllowance);
            }

            ExecutionEngine.Assert(UpdateBalance(from, -amount), "Insufficient tokens in from balance");
            ExecutionEngine.Assert(UpdateBalance(to, amount), "Error while increasing balance");
            PostTransfer(from, to, amount, data);

            return true;
        }
    }
}