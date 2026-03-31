using Neo.Cryptography.ECC;
using Neo.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Numerics;

namespace Neo.SmartContract.Testing;

public abstract class NodisToken(Neo.SmartContract.Testing.SmartContractInitialize initialize) : Neo.SmartContract.Testing.SmartContract(initialize), Neo.SmartContract.Testing.TestingStandards.INep17Standard, Neo.SmartContract.Testing.TestingStandards.IOwnable, Neo.SmartContract.Testing.TestingStandards.IVerificable, IContractInfo
{
    #region Compiled data

    public static Neo.SmartContract.Manifest.ContractManifest Manifest => Neo.SmartContract.Manifest.ContractManifest.Parse(@"{""name"":""NodisToken"",""groups"":[],""features"":{},""supportedstandards"":[""NEP-17""],""abi"":{""methods"":[{""name"":""symbol"",""parameters"":[],""returntype"":""String"",""offset"":0,""safe"":true},{""name"":""decimals"",""parameters"":[],""returntype"":""Integer"",""offset"":8,""safe"":true},{""name"":""totalSupply"",""parameters"":[],""returntype"":""Integer"",""offset"":10,""safe"":true},{""name"":""balanceOf"",""parameters"":[{""name"":""owner"",""type"":""Hash160""}],""returntype"":""Integer"",""offset"":48,""safe"":true},{""name"":""transfer"",""parameters"":[{""name"":""from"",""type"":""Hash160""},{""name"":""to"",""type"":""Hash160""},{""name"":""amount"",""type"":""Integer""},{""name"":""data"",""type"":""Any""}],""returntype"":""Boolean"",""offset"":226,""safe"":false},{""name"":""approve"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""spender"",""type"":""Hash160""},{""name"":""amount"",""type"":""Integer""}],""returntype"":""Boolean"",""offset"":549,""safe"":false},{""name"":""allowance"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""spender"",""type"":""Hash160""}],""returntype"":""Integer"",""offset"":796,""safe"":true},{""name"":""transferFrom"",""parameters"":[{""name"":""from"",""type"":""Hash160""},{""name"":""to"",""type"":""Hash160""},{""name"":""amount"",""type"":""Integer""},{""name"":""data"",""type"":""Any""}],""returntype"":""Boolean"",""offset"":949,""safe"":false},{""name"":""verify"",""parameters"":[],""returntype"":""Boolean"",""offset"":2523,""safe"":true},{""name"":""_deploy"",""parameters"":[{""name"":""data"",""type"":""Any""},{""name"":""update"",""type"":""Boolean""}],""returntype"":""Void"",""offset"":2582,""safe"":false},{""name"":""registerBusiness"",""parameters"":[{""name"":""address"",""type"":""Hash160""}],""returntype"":""Boolean"",""offset"":3180,""safe"":false},{""name"":""checkBusiness"",""parameters"":[{""name"":""address"",""type"":""Hash160""}],""returntype"":""Boolean"",""offset"":3254,""safe"":true},{""name"":""signoutBusiness"",""parameters"":[{""name"":""address"",""type"":""Hash160""}],""returntype"":""Boolean"",""offset"":3305,""safe"":false},{""name"":""getReserve"",""parameters"":[],""returntype"":""Hash160"",""offset"":3379,""safe"":true},{""name"":""challengeReserve"",""parameters"":[],""returntype"":""Integer"",""offset"":3402,""safe"":true},{""name"":""getMiningRate"",""parameters"":[],""returntype"":""Integer"",""offset"":3430,""safe"":true},{""name"":""getPromoterMiningRate"",""parameters"":[],""returntype"":""Integer"",""offset"":3436,""safe"":true},{""name"":""getApproverMiningRate"",""parameters"":[{""name"":""numberOfApprovers"",""type"":""Integer""}],""returntype"":""Integer"",""offset"":3442,""safe"":true},{""name"":""getRejecterMiningRate"",""parameters"":[{""name"":""numberOfRejecters"",""type"":""Integer""}],""returntype"":""Integer"",""offset"":3505,""safe"":true},{""name"":""checkChallengePackage"",""parameters"":[{""name"":""owner"",""type"":""Hash160""}],""returntype"":""Integer"",""offset"":3568,""safe"":true},{""name"":""buyChallengePackage"",""parameters"":[{""name"":""business"",""type"":""Hash160""},{""name"":""number"",""type"":""Integer""}],""returntype"":""Integer"",""offset"":3625,""safe"":false},{""name"":""createChallenge"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":3709,""safe"":false},{""name"":""closeChallenge"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":3786,""safe"":false},{""name"":""isChallengeClosed"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":3863,""safe"":true},{""name"":""isChallengeOpen"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":3921,""safe"":true},{""name"":""submissionNumber"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Integer"",""offset"":3979,""safe"":true},{""name"":""challengeExpiryDate"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Integer"",""offset"":4037,""safe"":true},{""name"":""submit"",""parameters"":[{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""ByteArray"",""offset"":4095,""safe"":false},{""name"":""submissionApproverNumber"",""parameters"":[{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Integer"",""offset"":4362,""safe"":true},{""name"":""submissionRejecterNumber"",""parameters"":[{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Integer"",""offset"":4542,""safe"":true},{""name"":""submissionExpiryDate"",""parameters"":[{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Integer"",""offset"":4680,""safe"":true},{""name"":""approveSubmission"",""parameters"":[{""name"":""voter"",""type"":""Hash160""},{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":4823,""safe"":false},{""name"":""rejectSubmission"",""parameters"":[{""name"":""voter"",""type"":""Hash160""},{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":5175,""safe"":false},{""name"":""promoterClaim"",""parameters"":[{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":5529,""safe"":false},{""name"":""approverClaim"",""parameters"":[{""name"":""voter"",""type"":""Hash160""},{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":5734,""safe"":false},{""name"":""rejecterClaim"",""parameters"":[{""name"":""voter"",""type"":""Hash160""},{""name"":""challenger"",""type"":""Hash160""},{""name"":""owner"",""type"":""Hash160""},{""name"":""challengeId"",""type"":""ByteArray""}],""returntype"":""Boolean"",""offset"":6069,""safe"":false},{""name"":""loadChallengeReserve"",""parameters"":[{""name"":""amount"",""type"":""Integer""}],""returntype"":""Boolean"",""offset"":6329,""safe"":false},{""name"":""getOwner"",""parameters"":[],""returntype"":""Hash160"",""offset"":2534,""safe"":true},{""name"":""setOwner"",""parameters"":[{""name"":""newOwner"",""type"":""Hash160""}],""returntype"":""Void"",""offset"":6572,""safe"":false},{""name"":""update"",""parameters"":[{""name"":""nefFile"",""type"":""ByteArray""},{""name"":""manifest"",""type"":""String""},{""name"":""data"",""type"":""Any""}],""returntype"":""Void"",""offset"":6728,""safe"":false},{""name"":""_initialize"",""parameters"":[],""returntype"":""Void"",""offset"":6761,""safe"":false}],""events"":[{""name"":""Transfer"",""parameters"":[{""name"":""from"",""type"":""Hash160""},{""name"":""to"",""type"":""Hash160""},{""name"":""amount"",""type"":""Integer""}]},{""name"":""Approve"",""parameters"":[{""name"":""owner"",""type"":""Hash160""},{""name"":""spender"",""type"":""Hash160""},{""name"":""amount"",""type"":""Integer""}]},{""name"":""SetOwner"",""parameters"":[{""name"":""previousOwner"",""type"":""Hash160""},{""name"":""newOwner"",""type"":""Hash160""}]}]},""permissions"":[{""contract"":""*"",""methods"":""*""}],""trusts"":[],""extra"":{""Author"":""Nodis"",""Description"":""NEP-17 token for the NODIS project with challenge and reward system support."",""Version"":""2.0"",""Sourcecode"":""https://github.com/nodis-io/nodis-token-smart-contract"",""nef"":{""optimization"":""All""}}}");

    /// <summary>
    /// Optimization: "All"
    /// </summary>
    public static Neo.SmartContract.NefFile Nef => Convert.FromBase64String(@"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").AsSerializable<Neo.SmartContract.NefFile>();

    #endregion

    #region Events

    public delegate void delApprove(UInt160? owner, UInt160? spender, BigInteger? amount);

    [DisplayName("Approve")]
    public event delApprove? OnApprove;

    [DisplayName("SetOwner")]
    public event Neo.SmartContract.Testing.TestingStandards.IOwnable.delSetOwner? OnSetOwner;

    [DisplayName("Transfer")]
    public event Neo.SmartContract.Testing.TestingStandards.INep17Standard.delTransfer? OnTransfer;

    #endregion

    #region Properties

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract BigInteger? ChallengeReserve { [DisplayName("challengeReserve")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract BigInteger? Decimals { [DisplayName("decimals")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract BigInteger? MiningRate { [DisplayName("getMiningRate")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract UInt160? Owner { [DisplayName("getOwner")] get; [DisplayName("setOwner")] set; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract BigInteger? PromoterMiningRate { [DisplayName("getPromoterMiningRate")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract UInt160? Reserve { [DisplayName("getReserve")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract string? Symbol { [DisplayName("symbol")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract BigInteger? TotalSupply { [DisplayName("totalSupply")] get; }

    /// <summary>
    /// Safe property
    /// </summary>
    public abstract bool? Verify { [DisplayName("verify")] get; }

    #endregion

    #region Safe methods

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwMCeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B5StkoJAZFCSIGygAUsyQFCSIEebEkHAwXSW52YWxpZCBzcGVuZGVyIGFkZHJlc3PgQfa0a+IBoQARiE4QUdBQEsBweHmL2yhxaWjBRVOLUEGSXegxcmrYJA1qStgmBUUQQNshQBBA
    /// INITSLOT 0302 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1C [2 datoshi]
    /// PUSHDATA1 496E76616C6964207370656E6465722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// SYSCALL F6B46BE2 'System.Storage.GetReadOnlyContext' [16 datoshi]
    /// PUSHINT16 A100 [1 datoshi]
    /// PUSH1 [1 datoshi]
    /// NEWBUFFER [256 datoshi]
    /// TUCK [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// ROT [2 datoshi]
    /// SETITEM [8192 datoshi]
    /// SWAP [2 datoshi]
    /// PUSH2 [1 datoshi]
    /// PACK [2048 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// CAT [2048 datoshi]
    /// CONVERT 28 'ByteString' [8192 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL 925DE831 'System.Storage.Get' [32768 datoshi]
    /// STLOC2 [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIF 0D [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIFNOT 05 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// RET [0 datoshi]
    /// CONVERT 21 'Integer' [8192 datoshi]
    /// RET [0 datoshi]
    /// PUSH0 [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("allowance")]
    public abstract BigInteger? Allowance(UInt160? owner, UInt160? spender);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwEBeErZKCQGRQkiBsoAFLMkJQwgVGhlIGFyZ3VtZW50ICJvd25lciIgaXMgaW52YWxpZC46QZv2Z84REYhOEFHQUBLAcHhowUVTi1BBkl3oMUrYJgVFEEDbIUA=
    /// INITSLOT 0101 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 25 [2 datoshi]
    /// PUSHDATA1 54686520617267756D656E7420226F776E65722220697320696E76616C69642E [8 datoshi]
    /// THROW [512 datoshi]
    /// SYSCALL 9BF667CE 'System.Storage.GetContext' [16 datoshi]
    /// PUSH1 [1 datoshi]
    /// PUSH1 [1 datoshi]
    /// NEWBUFFER [256 datoshi]
    /// TUCK [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// ROT [2 datoshi]
    /// SETITEM [8192 datoshi]
    /// SWAP [2 datoshi]
    /// PUSH2 [1 datoshi]
    /// PACK [2048 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL 925DE831 'System.Storage.Get' [32768 datoshi]
    /// DUP [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIFNOT 05 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// RET [0 datoshi]
    /// CONVERT 21 'Integer' [8192 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("balanceOf")]
    public abstract BigInteger? BalanceOf(UInt160? owner);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B5eDXA+f//QA==
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L C0F9FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("challengeExpiryDate")]
    public abstract BigInteger? ChallengeExpiryDate(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeErZKCQGRQkiBsoAFLMkBQkiBHixJBQMD0ludmFsaWQgYWRkcmVzc+B4Ndz9//9A
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 14 [2 datoshi]
    /// PUSHDATA1 496E76616C69642061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L DCFDFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("checkBusiness")]
    public abstract bool? CheckBusiness(UInt160? address);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B4NfX4//9A
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L F5F8FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("checkChallengePackage")]
    public abstract BigInteger? CheckChallengePackage(UInt160? owner);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeBC3JDIMLU51bWJlciBvZiBhcHByb3ZlcnMgbXVzdCBiZSBncmVhdGVyIHRoYW4gemVyb+B4NYz9//9A
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIF 32 [2 datoshi]
    /// PUSHDATA1 4E756D626572206F6620617070726F76657273206D7573742062652067726561746572207468616E207A65726F [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 8CFDFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("getApproverMiningRate")]
    public abstract BigInteger? GetApproverMiningRate(BigInteger? numberOfApprovers);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeBC3JDIMLU51bWJlciBvZiByZWplY3RlcnMgbXVzdCBiZSBncmVhdGVyIHRoYW4gemVyb+B4NWH9//9A
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIF 32 [2 datoshi]
    /// PUSHDATA1 4E756D626572206F662072656A656374657273206D7573742062652067726561746572207468616E207A65726F [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 61FDFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("getRejecterMiningRate")]
    public abstract BigInteger? GetRejecterMiningRate(BigInteger? numberOfRejecters);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B5eDUJ+v//QA==
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 09FAFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("isChallengeClosed")]
    public abstract bool? IsChallengeClosed(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B5eDX0+f//QA==
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L F4F9FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("isChallengeOpen")]
    public abstract bool? IsChallengeOpen(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwADeErZKCQGRQkiBsoAFLMkBQkiBHixJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HlK2SgkBkUJIgbKABSzJAUJIgR5sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3Pgenl4NANA
    /// INITSLOT 0003 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("submissionApproverNumber")]
    public abstract BigInteger? SubmissionApproverNumber(UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwADeErZKCQGRQkiBsoAFLMkBQkiBHixJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HlK2SgkBkUJIgbKABSzJAUJIgR5sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3Pgenl4NANA
    /// INITSLOT 0003 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("submissionExpiryDate")]
    public abstract BigInteger? SubmissionExpiryDate(UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeErZKCQGRQkiBsoAFLMkBQkiBHixJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B5eDXd+f//QA==
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L DDF9FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("submissionNumber")]
    public abstract BigInteger? SubmissionNumber(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Safe method
    /// </summary>
    /// <remarks>
    /// Script: VwADeErZKCQGRQkiBsoAFLMkBQkiBHixJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HlK2SgkBkUJIgbKABSzJAUJIgR5sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3Pgenl4NANA
    /// INITSLOT 0003 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("submissionRejecterNumber")]
    public abstract BigInteger? SubmissionRejecterNumber(UInt160? challenger, UInt160? owner, byte[]? challengeId);

    #endregion

    #region Unsafe methods

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwMDeEH4J+yMJBoMFUludmFsaWQgb3duZXIgd2l0bmVzc+B5StkoJAZFCSIGygAUsyQFCSIEebEkHAwXSW52YWxpZCBzcGVuZGVyIGFkZHJlc3PgehC4JB4MGUFtb3VudCBjYW5ub3QgYmUgbmVnYXRpdmXgeXiXJgQIQHg1jv3//3BoergkJAwfSW5zdWZmaWNpZW50IGJhbGFuY2UgdG8gYXBwcm92ZeBBm/ZnzgGhABGIThBR0FASwHF4eYvbKHJ6EJcmEGppwUVTi1BBL1jF7SIPemppwUVTi1BB5j8YhHp5eBPADAdBcHByb3ZlQZUBb2EIQA==
    /// INITSLOT 0303 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1C [2 datoshi]
    /// PUSHDATA1 496E76616C6964207370656E6465722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GE [8 datoshi]
    /// JMPIF 1E [2 datoshi]
    /// PUSHDATA1 416D6F756E742063616E6E6F74206265206E65676174697665 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// EQUAL [32 datoshi]
    /// JMPIFNOT 04 [2 datoshi]
    /// PUSHT [1 datoshi]
    /// RET [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 8EFDFFFF [512 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// GE [8 datoshi]
    /// JMPIF 24 [2 datoshi]
    /// PUSHDATA1 496E73756666696369656E742062616C616E636520746F20617070726F7665 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// SYSCALL 9BF667CE 'System.Storage.GetContext' [16 datoshi]
    /// PUSHINT16 A100 [1 datoshi]
    /// PUSH1 [1 datoshi]
    /// NEWBUFFER [256 datoshi]
    /// TUCK [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// ROT [2 datoshi]
    /// SETITEM [8192 datoshi]
    /// SWAP [2 datoshi]
    /// PUSH2 [1 datoshi]
    /// PACK [2048 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// CAT [2048 datoshi]
    /// CONVERT 28 'ByteString' [8192 datoshi]
    /// STLOC2 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// EQUAL [32 datoshi]
    /// JMPIFNOT 10 [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL 2F58C5ED 'System.Storage.Delete' [32768 datoshi]
    /// JMP 0F [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL E63F1884 'System.Storage.Put' [32768 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// PUSH3 [1 datoshi]
    /// PACK [2048 datoshi]
    /// PUSHDATA1 417070726F7665 'Approve' [8 datoshi]
    /// SYSCALL 95016F61 'System.Runtime.Notify' [32768 datoshi]
    /// PUSHT [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("approve")]
    public abstract bool? Approve(UInt160? owner, UInt160? spender, BigInteger? amount);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwIEeUrZKCQGRQkiBsoAFLMkBQkiBHmxJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HpK2SgkBkUJIgbKABSzJAUJIgR6sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3PgeEH4J+yMJBoMFUludmFsaWQgdm90ZXIgd2l0bmVzc+B7enl4NBlwaBC3JhFoNT70//9xaXg1XvT//0AJQA==
    /// INITSLOT 0204 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C696420766F746572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 19 [512 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIFNOT 11 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// CALL_L 3EF4FFFF [512 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 5EF4FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// PUSHF [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("approverClaim")]
    public abstract bool? ApproverClaim(UInt160? voter, UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwAEeUrZKCQGRQkiBsoAFLMkBQkiBHmxJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HpK2SgkBkUJIgbKABSzJAUJIgR6sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3PgeEH4J+yMJBoMFUludmFsaWQgdm90ZXIgd2l0bmVzc+B7enl4NANA
    /// INITSLOT 0004 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C696420766F746572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("approveSubmission")]
    public abstract bool? ApproveSubmission(UInt160? voter, UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeErZKCQGRQkiBsoAFLMkBQkiBHixJB0MGEludmFsaWQgYnVzaW5lc3MgYWRkcmVzc+A1gPv//yQSDA1JbnZhbGlkIG93bmVy4Hl4Ne/4//9A
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1D [2 datoshi]
    /// PUSHDATA1 496E76616C696420627573696E6573732061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// CALL_L 80FBFFFF [512 datoshi]
    /// JMPIF 12 [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L EFF8FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("buyChallengePackage")]
    public abstract BigInteger? BuyChallengePackage(UInt160? business, BigInteger? number);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeEH4J+yMJBoMFUludmFsaWQgb3duZXIgd2l0bmVzc+B4NdH7//8kHAwXQnVzaW5lc3Mgbm90IHJlZ2lzdGVyZWTgeXg1Bvr//0A=
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L D1FBFFFF [512 datoshi]
    /// JMPIF 1C [2 datoshi]
    /// PUSHDATA1 427573696E657373206E6F742072656769737465726564 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 06FAFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("closeChallenge")]
    public abstract bool? CloseChallenge(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwACeEH4J+yMJBoMFUludmFsaWQgb3duZXIgd2l0bmVzc+B4NR78//8kHAwXQnVzaW5lc3Mgbm90IHJlZ2lzdGVyZWTgeXg1Mfn//0A=
    /// INITSLOT 0002 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 1EFCFFFF [512 datoshi]
    /// JMPIF 1C [2 datoshi]
    /// PUSHDATA1 427573696E657373206E6F742072656769737465726564 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 31F9FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("createChallenge")]
    public abstract bool? CreateChallenge(UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwABNSLx//8kEgwNSW52YWxpZCBvd25lcuB4ELckJQwgQW1vdW50IG11c3QgYmUgZ3JlYXRlciB0aGFuIHplcm/geJs16fD//zWK5///JCEMHEluc3VmZmljaWVudCB0b2tlbnMgaW4gb3duZXLgeAwUjLOgAu8kFu8WsP5Ah7+ABsr0Pf41Tef//yQjDB5FcnJvciB3aGlsZSBpbmNyZWFzaW5nIGJhbGFuY2XgDBSMs6AC7yQW7xaw/kCHv4AGyvQ9/jWz5v//XLYkJgwhRnVuZHMgd291bGQgZXhjZWVkIG1heGltdW0gYW1vdW504AhA
    /// INITSLOT 0001 [64 datoshi]
    /// CALL_L 22F1FFFF [512 datoshi]
    /// JMPIF 12 [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIF 25 [2 datoshi]
    /// PUSHDATA1 416D6F756E74206D7573742062652067726561746572207468616E207A65726F [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// NEGATE [4 datoshi]
    /// CALL_L E9F0FFFF [512 datoshi]
    /// CALL_L 8AE7FFFF [512 datoshi]
    /// JMPIF 21 [2 datoshi]
    /// PUSHDATA1 496E73756666696369656E7420746F6B656E7320696E206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// PUSHDATA1 8CB3A002EF2416EF16B0FE4087BF8006CAF43DFE [8 datoshi]
    /// CALL_L 4DE7FFFF [512 datoshi]
    /// JMPIF 23 [2 datoshi]
    /// PUSHDATA1 4572726F72207768696C6520696E6372656173696E672062616C616E6365 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// PUSHDATA1 8CB3A002EF2416EF16B0FE4087BF8006CAF43DFE [8 datoshi]
    /// CALL_L B3E6FFFF [512 datoshi]
    /// LDSFLD4 [2 datoshi]
    /// LE [8 datoshi]
    /// JMPIF 26 [2 datoshi]
    /// PUSHDATA1 46756E647320776F756C6420657863656564206D6178696D756D20616D6F756E74 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// PUSHT [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("loadChallengeReserve")]
    public abstract bool? LoadChallengeReserve(BigInteger? amount);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwIDeUrZKCQGRQkiBsoAFLMkBQkiBHmxJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B4Qfgn7IwkHwwaSW52YWxpZCBjaGFsbGVuZ2VyIHdpdG5lc3Pgenl4NBZwaCYQNTv1//9xaXg1XvX//0AJQA==
    /// INITSLOT 0203 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E676572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 16 [512 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// JMPIFNOT 10 [2 datoshi]
    /// CALL_L 3BF5FFFF [512 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 5EF5FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// PUSHF [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("promoterClaim")]
    public abstract bool? PromoterClaim(UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeErZKCQGRQkiBsoAFLMkBQkiBHixJBQMD0ludmFsaWQgYWRkcmVzc+A1Rv3//yQSDA1JbnZhbGlkIG93bmVy4Hg15/3//0A=
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 14 [2 datoshi]
    /// PUSHDATA1 496E76616C69642061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// CALL_L 46FDFFFF [512 datoshi]
    /// JMPIF 12 [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L E7FDFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("registerBusiness")]
    public abstract bool? RegisterBusiness(UInt160? address);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwIEeUrZKCQGRQkiBsoAFLMkBQkiBHmxJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HpK2SgkBkUJIgbKABSzJAUJIgR6sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3PgeEH4J+yMJBoMFUludmFsaWQgdm90ZXIgd2l0bmVzc+B7enl4NBlwaBC3JhFoNQPz//9xaXg1D/P//0AJQA==
    /// INITSLOT 0204 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C696420766F746572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 19 [512 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIFNOT 11 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// CALL_L 03F3FFFF [512 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 0FF3FFFF [512 datoshi]
    /// RET [0 datoshi]
    /// PUSHF [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("rejecterClaim")]
    public abstract bool? RejecterClaim(UInt160? voter, UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwAEeUrZKCQGRQkiBsoAFLMkBQkiBHmxJB8MGkludmFsaWQgY2hhbGxlbmdlciBhZGRyZXNz4HpK2SgkBkUJIgbKABSzJAUJIgR6sSQaDBVJbnZhbGlkIG93bmVyIGFkZHJlc3PgeEH4J+yMJBoMFUludmFsaWQgdm90ZXIgd2l0bmVzc+B7enl4NANA
    /// INITSLOT 0004 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E6765722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C696420766F746572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("rejectSubmission")]
    public abstract bool? RejectSubmission(UInt160? voter, UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwABeErZKCQGRQkiBsoAFLMkBQkiBHixJBQMD0ludmFsaWQgYWRkcmVzc+A1yfz//yQSDA1JbnZhbGlkIG93bmVy4Hg1vv3//0A=
    /// INITSLOT 0001 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 14 [2 datoshi]
    /// PUSHDATA1 496E76616C69642061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// CALL_L C9FCFFFF [512 datoshi]
    /// JMPIF 12 [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L BEFDFFFF [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("signoutBusiness")]
    public abstract bool? SignoutBusiness(UInt160? address);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwADeUrZKCQGRQkiBsoAFLMkBQkiBHmxJBoMFUludmFsaWQgb3duZXIgYWRkcmVzc+B4Qfgn7IwkHwwaSW52YWxpZCBjaGFsbGVuZ2VyIHdpdG5lc3Pgenl4NANA
    /// INITSLOT 0003 [64 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 1A [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E65722061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 1F [2 datoshi]
    /// PUSHDATA1 496E76616C6964206368616C6C656E676572207769746E657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 03 [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("submit")]
    public abstract byte[]? Submit(UInt160? challenger, UInt160? owner, byte[]? challengeId);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwEEeErZKCQGRQkiBsoAFLMkJAwfVGhlIGFyZ3VtZW50ICJmcm9tIiBpcyBpbnZhbGlkLjp5cGjYJgUIIhF5StkoJAZFCSIGygAUs6omIgwdVGhlIGFyZ3VtZW50ICJ0byIgaXMgaW52YWxpZC46ehC1JioMJVRoZSBhbW91bnQgbXVzdCBiZSBhIHBvc2l0aXZlIG51bWJlci46eEH4J+yMJAQJQHoQmCYWept4Nfz+//8kBAlAenk18f7//0V7enl4NAQIQA==
    /// INITSLOT 0104 [64 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 24 [2 datoshi]
    /// PUSHDATA1 54686520617267756D656E74202266726F6D2220697320696E76616C69642E [8 datoshi]
    /// THROW [512 datoshi]
    /// LDARG1 [2 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIFNOT 05 [2 datoshi]
    /// PUSHT [1 datoshi]
    /// JMP 11 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// NOT [4 datoshi]
    /// JMPIFNOT 22 [2 datoshi]
    /// PUSHDATA1 54686520617267756D656E742022746F2220697320696E76616C69642E [8 datoshi]
    /// THROW [512 datoshi]
    /// LDARG2 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// LT [8 datoshi]
    /// JMPIFNOT 2A [2 datoshi]
    /// PUSHDATA1 54686520616D6F756E74206D757374206265206120706F736974697665206E756D6265722E [8 datoshi]
    /// THROW [512 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL F827EC8C 'System.Runtime.CheckWitness' [1024 datoshi]
    /// JMPIF 04 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// RET [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// NOTEQUAL [32 datoshi]
    /// JMPIFNOT 16 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// NEGATE [4 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L FCFEFFFF [512 datoshi]
    /// JMPIF 04 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// RET [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// CALL_L F1FEFFFF [512 datoshi]
    /// DROP [2 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL 04 [512 datoshi]
    /// PUSHT [1 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("transfer")]
    public abstract bool? Transfer(UInt160? from, UInt160? to, BigInteger? amount, object? data = null);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwUEWdgmHgsLEsAMC25vUmVlbnRyYW50Af8AEk01ewEAAGFZNZQBAAB6ELckJQwgQW1vdW50IG11c3QgYmUgZ3JlYXRlciB0aGFuIHplcm/geErZKCQGRQkiBsoAFLMkBQkiBHixJBkMFEludmFsaWQgZnJvbSBhZGRyZXNz4HlK2SgkBkUJIgbKABSzJAUJIgR5sSQXDBJJbnZhbGlkIHRvIGFkZHJlc3PgQZv2Z84BoQARiE4QUdBQEsBweEEtUQgwE86L2yhxaWjBRVOLUEGSXegxcmrYJA9qStgmBkUQIgfbISIDEHNrergkIAwbSW5zdWZmaWNpZW50IGZ1bmRzIGFwcHJvdmVk4Gt6n3RsEJcmEGlowUVTi1BBL1jF7SIPbGlowUVTi1BB5j8YhHqbeDWk+///JCgMI0luc3VmZmljaWVudCB0b2tlbnMgaW4gZnJvbSBiYWxhbmNl4Hp5NXX7//8kIwweRXJyb3Igd2hpbGUgaW5jcmVhc2luZyBiYWxhbmNl4Ht6eXg1Zvz//whZNF9A
    /// INITSLOT 0504 [64 datoshi]
    /// LDSFLD1 [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIFNOT 1E [2 datoshi]
    /// PUSHNULL [1 datoshi]
    /// PUSHNULL [1 datoshi]
    /// PUSH2 [1 datoshi]
    /// PACK [2048 datoshi]
    /// PUSHDATA1 6E6F5265656E7472616E74 'noReentrant' [8 datoshi]
    /// PUSHINT16 FF00 [1 datoshi]
    /// PUSH2 [1 datoshi]
    /// PICK [2 datoshi]
    /// CALL_L 7B010000 [512 datoshi]
    /// STSFLD1 [2 datoshi]
    /// LDSFLD1 [2 datoshi]
    /// CALL_L 94010000 [512 datoshi]
    /// LDARG2 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// GT [8 datoshi]
    /// JMPIF 25 [2 datoshi]
    /// PUSHDATA1 416D6F756E74206D7573742062652067726561746572207468616E207A65726F [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG0 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 19 [2 datoshi]
    /// PUSHDATA1 496E76616C69642066726F6D2061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG1 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISTYPE 28 'ByteString' [2 datoshi]
    /// JMPIF 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 06 [2 datoshi]
    /// SIZE [4 datoshi]
    /// PUSHINT8 14 [1 datoshi]
    /// NUMEQUAL [8 datoshi]
    /// JMPIF 05 [2 datoshi]
    /// PUSHF [1 datoshi]
    /// JMP 04 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// NZ [4 datoshi]
    /// JMPIF 17 [2 datoshi]
    /// PUSHDATA1 496E76616C696420746F2061646472657373 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// SYSCALL 9BF667CE 'System.Storage.GetContext' [16 datoshi]
    /// PUSHINT16 A100 [1 datoshi]
    /// PUSH1 [1 datoshi]
    /// NEWBUFFER [256 datoshi]
    /// TUCK [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// ROT [2 datoshi]
    /// SETITEM [8192 datoshi]
    /// SWAP [2 datoshi]
    /// PUSH2 [1 datoshi]
    /// PACK [2048 datoshi]
    /// STLOC0 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// SYSCALL 2D510830 'System.Runtime.GetScriptContainer' [8 datoshi]
    /// PUSH3 [1 datoshi]
    /// PICKITEM [64 datoshi]
    /// CAT [2048 datoshi]
    /// CONVERT 28 'ByteString' [8192 datoshi]
    /// STLOC1 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL 925DE831 'System.Storage.Get' [32768 datoshi]
    /// STLOC2 [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIF 0F [2 datoshi]
    /// LDLOC2 [2 datoshi]
    /// DUP [2 datoshi]
    /// ISNULL [2 datoshi]
    /// JMPIFNOT 06 [2 datoshi]
    /// DROP [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// JMP 07 [2 datoshi]
    /// CONVERT 21 'Integer' [8192 datoshi]
    /// JMP 03 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// STLOC3 [2 datoshi]
    /// LDLOC3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// GE [8 datoshi]
    /// JMPIF 20 [2 datoshi]
    /// PUSHDATA1 496E73756666696369656E742066756E647320617070726F766564 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDLOC3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// SUB [8 datoshi]
    /// STLOC4 [2 datoshi]
    /// LDLOC4 [2 datoshi]
    /// PUSH0 [1 datoshi]
    /// EQUAL [32 datoshi]
    /// JMPIFNOT 10 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL 2F58C5ED 'System.Storage.Delete' [32768 datoshi]
    /// JMP 0F [2 datoshi]
    /// LDLOC4 [2 datoshi]
    /// LDLOC1 [2 datoshi]
    /// LDLOC0 [2 datoshi]
    /// UNPACK [2048 datoshi]
    /// DROP [2 datoshi]
    /// REVERSE3 [2 datoshi]
    /// CAT [2048 datoshi]
    /// SWAP [2 datoshi]
    /// SYSCALL E63F1884 'System.Storage.Put' [32768 datoshi]
    /// LDARG2 [2 datoshi]
    /// NEGATE [4 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L A4FBFFFF [512 datoshi]
    /// JMPIF 28 [2 datoshi]
    /// PUSHDATA1 496E73756666696369656E7420746F6B656E7320696E2066726F6D2062616C616E6365 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// CALL_L 75FBFFFF [512 datoshi]
    /// JMPIF 23 [2 datoshi]
    /// PUSHDATA1 4572726F72207768696C6520696E6372656173696E672062616C616E6365 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG3 [2 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALL_L 66FCFFFF [512 datoshi]
    /// PUSHT [1 datoshi]
    /// LDSFLD1 [2 datoshi]
    /// CALL 5F [512 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("transferFrom")]
    public abstract bool? TransferFrom(UInt160? from, UInt160? to, BigInteger? amount, object? data = null);

    /// <summary>
    /// Unsafe method
    /// </summary>
    /// <remarks>
    /// Script: VwADNZPv//8kEgwNSW52YWxpZCBvd25lcuB6eXg3AwBA
    /// INITSLOT 0003 [64 datoshi]
    /// CALL_L 93EFFFFF [512 datoshi]
    /// JMPIF 12 [2 datoshi]
    /// PUSHDATA1 496E76616C6964206F776E6572 [8 datoshi]
    /// ABORTMSG [0 datoshi]
    /// LDARG2 [2 datoshi]
    /// LDARG1 [2 datoshi]
    /// LDARG0 [2 datoshi]
    /// CALLT 0300 [32768 datoshi]
    /// RET [0 datoshi]
    /// </remarks>
    [DisplayName("update")]
    public abstract void Update(byte[]? nefFile, string? manifest, object? data = null);

    #endregion
}
