# Deployer Tool

This document describes the `Deployer` utility in `tools/Deployer`, used to:

- Deploy a new Neo N3 contract (`deploy`)
- Update an existing deployed contract (`update`)

## What the tool does

The executable takes a `.nef` file and its `manifest.json`, builds a transaction, and sends it through RPC to:

- `testnet` -> `http://seed1t5.neo.org:20332`
- `mainnet` -> `http://seed1.neo.org:10332`

General flow:

1. Validates that NEF and manifest files exist.
2. Loads the deployer private key (`WIF`).
3. Connects to the RPC node based on selected network.
4. Builds either a `deploy` or `update` script.
5. Calculates `NetworkFee` and `SystemFee`.
6. Signs the transaction.
7. Asks for interactive confirmation (`y`/`yes`) before sending.

## CLI parameters

The tool supports the following arguments:

- `--wif` or `-w` (required): private key in WIF format.
- `--network` or `-k` (required): `testnet` or `mainnet`.
- `--nef` (required): path to the `.nef` file.
- `--manifest` (required): path to the `.manifest.json` file.
- `--update` (optional): contract hash to update (UInt160 hex).

## Prerequisites

- Contract artifacts already built:
  - `.nef` file
  - `.manifest.json` file
- Enough GAS in the WIF account to pay transaction fees.
- `.NET SDK` installed with NEO dependencies.

## Build instructions

From the repository root, build the Deployer project:

```powershell
dotnet build .\tools\Deployer\Deployer.csproj -c Debug
```

This produces `Deployer.exe` in:

```text
.\tools\Deployer\bin\Debug\net10.0\Deployer.exe
```

You can also publish a Release build:

```powershell
dotnet publish .\tools\Deployer\Deployer.csproj -c Release
```

## Run instructions

Use the built executable:

```powershell
.\tools\Deployer\bin\Debug\net10.0\Deployer.exe --wif "<YOUR_WIF>" --network testnet --nef ".\path\contract.nef" --manifest ".\path\contract.manifest.json"
```

Alternative (without using the built `.exe`):

```powershell
dotnet run --project .\tools\Deployer\Deployer.csproj -- --wif "<YOUR_WIF>" --network testnet --nef ".\path\contract.nef" --manifest ".\path\contract.manifest.json"
```

## Example 1: Deploy (new contract)

```powershell
.\tools\Deployer\bin\Debug\net10.0\Deployer.exe `
  --wif "<YOUR_WIF>" `
  --network testnet `
  --nef ".\src\NodisToken\bin\sc\NodisToken.nef" `
  --manifest ".\src\NodisToken\bin\sc\NodisToken.manifest.json"
```

## Example 2: Update (existing contract)

```powershell
.\tools\Deployer\bin\Debug\net10.0\Deployer.exe `
  --wif "<YOUR_WIF>" `
  --network testnet `
  --nef ".\src\NodisToken\bin\sc\NodisToken.nef" `
  --manifest ".\src\NodisToken\bin\sc\NodisToken.manifest.json" `
  --update "0x0123456789abcdef0123456789abcdef01234567"
```

## Recommendations

- Test first on `testnet`.
- Ensure the `WIF` belongs to the expected owner/deployer account.
- Double-check `.nef` and `.manifest.json` paths before confirming send.
