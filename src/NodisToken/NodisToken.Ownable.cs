using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Attributes;
using Neo.SmartContract.Framework.Native;
using Neo.SmartContract.Framework.Services;
using System.ComponentModel;

namespace NodisToken
{
    public partial class NodisToken : Nep17Token
    {
        [DisplayName("SetOwner")]
        public static event OnSetOwnerDelegate? OnSetOwner;
        public delegate void OnSetOwnerDelegate(UInt160? previousOwner, UInt160 newOwner);

        [Safe]
        public static UInt160 GetOwner()
        {
            StorageMap ownerStorage = new StorageMap(Storage.CurrentReadOnlyContext, ownerPrefix);
            return (UInt160)ownerStorage.Get([])!;
        }

        private static bool IsOwner() => Runtime.CheckWitness(GetOwner());


        public static void SetOwner(UInt160 newOwner)
        {
            ExecutionEngine.Assert(newOwner.IsValid && !newOwner.IsZero, "new owner must be valid");
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");

            var ownerStorage = new StorageMap(Storage.CurrentContext, ownerPrefix);
            var previousOwner = ownerStorage.Get([])!;
            OnSetOwner!((UInt160)previousOwner, newOwner);
            ownerStorage.Put([], newOwner);
        }

        public static void Update(ByteString nefFile, string manifest, object? data = null)
        {
            ExecutionEngine.Assert(IsOwner(), "Invalid owner");
            ContractManagement.Update(nefFile, manifest, data!);
        }
    }
}
