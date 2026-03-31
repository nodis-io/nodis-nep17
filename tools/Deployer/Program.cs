using Neo;
using Neo.Extensions;
using Neo.Network.P2P.Payloads;
using Neo.SmartContract;
using Neo.SmartContract.Manifest;
using Neo.SmartContract.Native;
using Neo.VM;
using Neo.Wallets;
using System;
using System.CommandLine;
using System.CommandLine.Parsing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Deployer
{
    internal class Program
    {
        private static readonly Option<string> PrivateKeyOption = new Option<string>("--wif", "-w") { Required = true, Description = "Private key as string" };
        private static readonly Option<string> NetworkOption = new Option<string>("--network", "-k") { Required = true, Description = "Network: testnet or mainnet" };
        private static readonly Option<string> NefOption = new Option<string>("--nef") { Required = true, Description = "Nef file" };
        private static readonly Option<string> ManifestOption = new Option<string>("--manifest") { Required = true, Description = "Manifest file" };
        private static readonly Option<string?> UpdateContractOption = new("--update") { Description = "Contract hash (hex) to update" };

        async static Task<int> Main(string[] args)
        {
            var rootCommand = new RootCommand("Deployer")
            {
                PrivateKeyOption,
                NetworkOption,
                NefOption,
                ManifestOption,
                UpdateContractOption
            };

            rootCommand.SetAction(Action);
            var parseResult = rootCommand.Parse(args);

            if (parseResult.Errors.Count == 0)
            {
                return await parseResult.InvokeAsync();
            }

            foreach (ParseError parseError in parseResult.Errors)
            {
                Console.Error.WriteLine(parseError.Message);
            }
            return 1;
        }

        async static Task<int> Action(ParseResult result)
        {
            var nefFile = Path.GetFullPath(result.GetValue<string>(NefOption) ?? "contract.nef");
            var manifestFile = Path.GetFullPath(result.GetValue<string>(ManifestOption) ?? "contract.manifest.json");

            Console.WriteLine($"Deploying files:");
            Console.WriteLine($"NEF File: {nefFile}");
            Console.WriteLine($"Manifest File: {manifestFile}");

            if (!File.Exists(nefFile))
            {
                Console.WriteLine($"NEF file not found: {nefFile}");
                return -1;
            }

            if (!File.Exists(manifestFile))
            {
                Console.WriteLine($"Manifest file not found: {manifestFile}");
                return -1;
            }

            // Read Files

            var nef = File.ReadAllBytes(nefFile).AsSerializable<NefFile>();
            var contractManifest = ContractManifest.Parse(File.ReadAllText(manifestFile));

            // Get parameters

            var wif = result.GetValue<string>(PrivateKeyOption)!;
            var network = result.GetValue<string>(NetworkOption) ?? "testnet";
            var rpc = network.Equals("mainnet", StringComparison.InvariantCultureIgnoreCase) == true ?
                "http://seed1.neo.org:10332" : "http://seed1t5.neo.org:20332";

            // Connect to RPC

            var rpcClient = new Neo.Network.RPC.RpcClient(new Uri(rpc));
            var version = await rpcClient.GetVersionAsync();

            Console.WriteLine($"Connected to NEO node. Network: {version.Protocol.Network} node. Version: {version.UserAgent}");

            var currentBlock = await rpcClient.GetBlockCountAsync();
            var keyPair = new KeyPair(Wallet.GetPrivateKeyFromWIF(wif));
            var contract = Contract.CreateSignatureContract(keyPair.PublicKey);

            Console.WriteLine($"Current block: {currentBlock}");
            Console.WriteLine($"Deployer: {contract.ScriptHash} [{contract.ScriptHash.ToAddress(version.Protocol.AddressVersion)}]");

            var updateTarget = result.GetValue<string?>(UpdateContractOption);
            using var script = new ScriptBuilder();

            if (!string.IsNullOrWhiteSpace(updateTarget))
            {
                UInt160 contractHash;
                try
                {
                    contractHash = UInt160.Parse(updateTarget);
                }
                catch (Exception ex)
                {
                    Console.Error.WriteLine($"Invalid --update value: {ex.Message}");
                    return -1;
                }

                ContractState? currentContract = null;
                try
                {
                    currentContract = await rpcClient.GetContractStateAsync(contractHash.ToString());
                }
                catch
                {
                    // RPC error or contract missing
                }

                if (currentContract == null)
                {
                    Console.Error.WriteLine($"No contract found on chain for {contractHash} [{contractHash.ToAddress(version.Protocol.AddressVersion)}].");
                    return -1;
                }

                Console.WriteLine($"Updating contract {contractHash} ...");

                var updateNef = currentContract.Nef.ToArray().SequenceEqual(nef.ToArray()) == false;
                var updateManifest = currentContract.Manifest.ToJson().ToString().SequenceEqual(contractManifest.ToJson().ToString()) == false;

                if (!updateNef && !updateManifest)
                {
                    Console.WriteLine("No changes detected between current and new contract. Exiting.");
                    return 0;
                }

                Console.WriteLine($"Updating NEF: {updateNef}, Updating Manifest: {updateManifest}");

                script.EmitDynamicCall(contractHash, "update",
                    [
                    /* byte[] nefFile */ updateNef ? nef.ToArray() : null,
                    /* string manifestJson */ updateManifest ? contractManifest.ToJson().ToString() : null,
                    /* object data */ null
                    ]);
            }
            else
            {
                var expectedHash = Neo.SmartContract.Helper.GetContractHash(contract.ScriptHash, nef.CheckSum, contractManifest.Name);
                Console.WriteLine($"Deploying new contract (expected hash {expectedHash})...");

                script.EmitDynamicCall(NativeContract.ContractManagement.Hash, "deploy",
                    [
                    /* byte[] nefFile */ nef.ToArray(),
                    /* string manifestJson */ contractManifest.ToJson().ToString(),
                    /* object data */ null
                    ]);
            }

            var transaction = new Transaction()
            {
                Attributes = [],
                Signers = [new Signer() { Account = contract.ScriptHash, Scopes = WitnessScope.Global }],
                Nonce = (uint)new Random().Next(),
                Script = script.ToArray(),
                ValidUntilBlock = currentBlock + 1000,
                Witnesses = [new Witness() { InvocationScript = contract.Script, VerificationScript = new byte[70] }]
            };

            // Calculating fees

            var feePerByte = 1_000L; // The default network fee per byte of transactions

            using var feeScript = new ScriptBuilder();
            {
                feeScript.EmitDynamicCall(NativeContract.Policy.Hash, "getFeePerByte", []);

                var resFee = await rpcClient.InvokeScriptAsync(feeScript.ToArray());

                if (resFee.Stack.Length == 0 || resFee.Stack.FirstOrDefault()?.Type != Neo.VM.Types.StackItemType.Integer)
                {
                    Console.WriteLine("Failed to retrieve fee per byte from the node. Using default value.");
                }
                else
                {
                    feePerByte = (long)resFee.Stack.First().GetInteger();
                }
            }

            // Calculate execution fee factor with NOP opcode

            var execFeeFactor = (await rpcClient.InvokeScriptAsync(new byte[] { (byte)OpCode.NOP })).GasConsumed;

            transaction.NetworkFee =
                (feePerByte * transaction.Size) +
                (Neo.SmartContract.Helper.SignatureContractCost() * execFeeFactor);
            Console.WriteLine($"Network fee: {transaction.NetworkFee}");
            transaction.SystemFee = (await rpcClient.InvokeScriptAsync(transaction.Script, transaction.Signers)).GasConsumed;
            Console.WriteLine($"System fee: {transaction.SystemFee}");

            // Sign

            var context = new ContractParametersContext(null!, transaction, version.Protocol.Network);
            var signature = context.Verifiable.Sign(keyPair, context.Network);
            var fSuccess = context.AddSignature(contract, keyPair.PublicKey, signature);

            transaction.Witnesses = context.GetWitnesses();

            // Sending

            Console.Write("Confirm sending transaction to the network? (y/N): ");
            var confirm = Console.ReadLine()?.Trim();
            if (!string.Equals(confirm, "y", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(confirm, "yes", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Send cancelled.");
                return 0;
            }

            var txHash = await rpcClient.SendRawTransactionAsync(transaction.ToArray());

            Console.WriteLine($"Transaction sent: {txHash}");
            return 0;
        }
    }
}
