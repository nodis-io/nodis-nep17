using Neo.SmartContract.Framework;
using Neo.SmartContract.Framework.Attributes;
using Neo.SmartContract.Framework.Native;
using Neo.SmartContract.Framework.Services;
using System.ComponentModel;
using System.Numerics;

namespace NodisToken
{
    [DisplayName(nameof(NodisToken))]
    [ContractAuthor("Nodis", "https://nodis.io")]
    [ContractDescription("NEP-17 token for the NODIS project with challenge and reward system support.")]
    [ContractVersion("2.0")]
    [ContractSourceCode("https://github.com/nodis-io/nodis-token-smart-contract")]
    [ContractPermission(Permission.Any, Method.Any)]
    [SupportedStandards(NepStandard.Nep17)]
    public partial class NodisToken : Nep17Token
    {
        // NEP-17 Properties
        public override byte Decimals { [Safe] get => 8; }
        public override string Symbol { [Safe] get => "NODIS"; }

        // Token Config
        private static readonly UInt160 ChallengeSystemReserve = "0xfe3df4ca0680bf8740feb016ef1624ef02a0b38c"; // Address NYjvyBLotHbCKfxWXQx4tPV6P7Ni26kUR4 uses a verification script that pushes "NODIS" then returns false, making the reserve unusable outside this contract.
        private static readonly BigInteger ChallengeSystemInitialAmount = (BigInteger)59_000_000 * 100_000_000;
        private static readonly BigInteger OwnerInitialAmount = (BigInteger)41_000_000 * 100_000_000;

        private const uint challengeExpiry = 1_209_600_000; // 14 days - Time to wait before closing a challenge
        private const uint challengeCooldown = 2_592_000_000; // 30 days - Time a user must wait before creating a new challenge
        private const uint submissionExpiry = 172_800_000; // 48 hours - Time to wait before closing a submission

        // Storage Prefixes
        private const byte ownerPrefix = 0xa0;
        private const byte allowancePrefix = 0xa1;
        private const byte challengePrefix = 0xa2;
        private const byte submissionPrefix = 0xa3;
        private const byte miningPrefix = 0xa4;

        [Safe]
        public static bool Verify() => IsOwner();

        [DisplayName("_deploy")]
        public static void Deploy(object data, bool update)
        {
            if (update)
            {
                return;
            }

            // Set Owner
            var newOwner = (UInt160)(data ?? Runtime.Transaction.Sender);
            var ownerStorage = new StorageMap(Storage.CurrentContext, ownerPrefix);
            ownerStorage.Put([], newOwner);
            OnSetOwner!(null, newOwner);

            // Allocate Owner balance
            Nep17Token.Mint(newOwner, OwnerInitialAmount);

            // Allocate Challenge Reserve balance
            Nep17Token.Mint(ChallengeSystemReserve, ChallengeSystemInitialAmount);
        }
    }
}
