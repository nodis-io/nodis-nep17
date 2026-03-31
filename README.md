<p align="center">
  <img
    src="https://nodis.io/logo.png"
    width="125px;">
    
</p>
<h3 align="center">Nodis Smart Contract</h3>
<p align="center">The official Neo N3 NODIS Smart Contract.</p>


# Nodis

Nodis is a social network focused on meaningful connection, authentic participation, and community value exchange. This repository contains the NODIS token smart contract that powers rewards, challenge participation, and marketplace-style utility in the Nodis ecosystem.

## Technical Smart Contract Description

This repository implements a Neo N3 smart contract in C#, based on the NEP-17 token standard.

- Token metadata:
  - Symbol: `NODIS`
  - Decimals: `8`
  - Total Supply: `100,000,000`
  - Standard: `NEP-17`
- Initial minting at deployment:
  - `41,000,000` tokens are minted to the owner.
  - `59,000,000` tokens are minted to a dedicated challenge reserve address.
- Challenge reserve vault details:
  - Reserve address: `NYjvyBLotHbCKfxWXQx4tPV6P7Ni26kUR4`
  - The `ChallengeSystemReserve` address (`NYjvyBLotHbCKfxWXQx4tPV6P7Ni26kUR4`) uses a verification script that pushes `"NODIS"` and then returns `false`, effectively making it function as a vault and preventing its use outside this contract.
- Ownership and administration:
  - Owner is set at deployment and stored on-chain.
  - Owner can transfer ownership, upgrade contract code, manage business registry, and manage challenge reserve loading.
- Allowance subsystem:
  - Includes `approve`, `allowance`, and `transferFrom` for delegated transfer workflows.
- Challenge and submission subsystem:
  - Registered businesses can create challenges.
  - Challenges support open/closed lifecycle and cooldown/package logic.
  - Users can submit to challenges, vote (approve/reject), and later claim rewards depending on outcome.
- Reward mechanics:
  - Rewards are paid from the challenge reserve.
  - Mining rate is dynamic and derived from the current reserve balance: **mining_rate = reserve / (5.9 × 10^6)**.
  - Claims are role-based:
    - Promoter (challenger) claim when submission is approved.
    - Approver/rejecter claims after submission expiry, with reward split logic.
  - Reserve can be topped up by owner, capped to initial reserve max.
- Timing parameters (on-chain constants):
  - `challengeExpiry`: `1,209,600,000` ms (`14 days`)
  - `challengeCooldown`: `2,592,000,000` ms (`30 days`)
  - `submissionExpiry`: `172,800,000` ms (`48 hours`)

## Public Methods

### NEP-17 Standard Methods

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `symbol` | none | `string` | Returns token symbol (`NODIS`). |
| `decimals` | none | `byte` | Returns token decimals (`8`). |
| `totalSupply` | none | `BigInteger` | Returns current total minted supply. |
| `balanceOf` | `account: UInt160` | `BigInteger` | Returns token balance of an account. |
| `transfer` | `from: UInt160, to: UInt160, amount: BigInteger, data: object?` | `bool` | Transfers tokens between accounts. |

### Allowance / Delegated Transfer

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `approve` | `owner: UInt160, spender: UInt160, amount: BigInteger` | `bool` | Sets or clears delegated spending allowance. |
| `allowance` | `owner: UInt160, spender: UInt160` | `BigInteger` | Returns approved allowance from owner to spender. |
| `transferFrom` | `from: UInt160, to: UInt160, amount: BigInteger, data: object?` | `bool` | Transfers from owner balance using spender allowance. |

### Contract Administration

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `getOwner` | none | `UInt160` | Returns the current owner address. |
| `setOwner` | `newOwner: UInt160` | `void` | Transfers contract ownership to a new address. |
| `update` | `nefFile: ByteString, manifest: string, data: object?` | `void` | Updates contract NEF and manifest (owner only). |

### Business Registration and Reserve

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `registerBusiness` | `address: UInt160` | `bool` | Registers a business account (owner only). |
| `checkBusiness` | `address: UInt160` | `bool` | Checks whether an account is a registered business. |
| `signoutBusiness` | `address: UInt160` | `bool` | Removes business registration (owner only). |
| `getReserve` | none | `UInt160` | Returns the challenge reserve address. |
| `challengeReserve` | none | `BigInteger` | Returns current balance of challenge reserve. |
| `loadChallengeReserve` | `amount: BigInteger` | `bool` | Moves tokens from owner to reserve up to reserve cap. |

### Reward Rate Queries

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `getMiningRate` | none | `BigInteger` | Returns current base mining rate from reserve balance. |
| `getPromoterMiningRate` | none | `BigInteger` | Returns promoter reward rate. |
| `getApproverMiningRate` | `numberOfApprovers: BigInteger` | `BigInteger` | Returns per-approver reward estimate. |
| `getRejecterMiningRate` | `numberOfRejecters: BigInteger` | `BigInteger` | Returns per-rejecter reward estimate. |

### Challenge Lifecycle

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `checkChallengePackage` | `owner: UInt160` | `BigInteger` | Returns available challenge package credits for a business. |
| `buyChallengePackage` | `business: UInt160, number: BigInteger` | `BigInteger` | Adds challenge package credits to a business (owner only). |
| `createChallenge` | `owner: UInt160, challengeId: ByteString` | `bool` | Creates a challenge if cooldown/package rules allow it. |
| `closeChallenge` | `owner: UInt160, challengeId: ByteString` | `bool` | Closes an existing challenge. |
| `isChallengeClosed` | `owner: UInt160, challengeId: ByteString` | `bool` | Returns whether challenge is closed. |
| `isChallengeOpen` | `owner: UInt160, challengeId: ByteString` | `bool` | Returns whether challenge is open. |
| `submissionNumber` | `owner: UInt160, challengeId: ByteString` | `BigInteger` | Returns submission count for a challenge. |
| `challengeExpiryDate` | `owner: UInt160, challengeId: ByteString` | `BigInteger` | Returns challenge expiry timestamp. |

### Submission, Voting, and Claims

| Method | Arguments | Returns | Description |
|---|---|---|---|
| `submit` | `challenger: UInt160, owner: UInt160, challengeId: ByteString` | `ByteString?` | Creates a submission and returns its key if accepted. |
| `submissionApproverNumber` | `challenger: UInt160, owner: UInt160, challengeId: ByteString` | `BigInteger` | Returns number of approvers on a submission. |
| `submissionRejecterNumber` | `challenger: UInt160, owner: UInt160, challengeId: ByteString` | `BigInteger` | Returns number of rejecters on a submission. |
| `submissionExpiryDate` | `challenger: UInt160, owner: UInt160, challengeId: ByteString` | `BigInteger` | Returns submission expiry timestamp. |
| `approveSubmission` | `voter: UInt160, challenger: UInt160, owner: UInt160, challengeId: ByteString` | `bool` | Adds an approval vote to a submission. |
| `rejectSubmission` | `voter: UInt160, challenger: UInt160, owner: UInt160, challengeId: ByteString` | `bool` | Adds a rejection vote to a submission. |
| `promoterClaim` | `challenger: UInt160, owner: UInt160, challengeId: ByteString` | `bool` | Claims promoter reward for approved closed submission. |
| `approverClaim` | `voter: UInt160, challenger: UInt160, owner: UInt160, challengeId: ByteString` | `bool` | Claims approver reward share for approved closed submission. |
| `rejecterClaim` | `voter: UInt160, challenger: UInt160, owner: UInt160, challengeId: ByteString` | `bool` | Claims rejecter reward share for rejected closed submission. |

## Unit Tests

Current unit test coverage: **~93%**

| Method                                                 |   Line   |   Branch |
|---|---|---|
| approve(owner,spender,amount)                          | 100.00 % | 100.00 % |
| balanceOf(owner)                                       | 100.00 % | 100.00 % |
| buyChallengePackage(business,number)                   | 100.00 % | 100.00 % |
| challengeExpiryDate(owner,challengeId)                 | 100.00 % | 100.00 % |
| challengeReserve()                                     | 100.00 % | 100.00 % |
| checkBusiness(address)                                 | 100.00 % | 100.00 % |
| checkChallengePackage(owner)                           | 100.00 % | 100.00 % |
| closeChallenge(owner,challengeId)                      | 100.00 % | 100.00 % |
| createChallenge(owner,challengeId)                     | 100.00 % | 100.00 % |
| decimals()                                             | 100.00 % | 100.00 % |
| deploy(data,update)                                    | 100.00 % | 100.00 % |
| getApproverMiningRate(numberOfApprovers)               | 100.00 % | 100.00 % |
| getMiningRate()                                        | 100.00 % | 100.00 % |
| getPromoterMiningRate()                                | 100.00 % | 100.00 % |
| getRejecterMiningRate(numberOfRejecters)               | 100.00 % | 100.00 % |
| getReserve()                                           | 100.00 % | 100.00 % |
| isChallengeClosed(owner,challengeId)                   | 100.00 % | 100.00 % |
| isChallengeOpen(owner,challengeId)                     | 100.00 % | 100.00 % |
| promoterClaim(challenger,owner,challengeId)            | 100.00 % | 100.00 % |
| registerBusiness(address)                              | 100.00 % | 100.00 % |
| signoutBusiness(address)                               | 100.00 % | 100.00 % |
| submissionApproverNumber(challenger,owner,challengeId) | 100.00 % | 100.00 % |
| submissionNumber(owner,challengeId)                    | 100.00 % | 100.00 % |
| submit(challenger,owner,challengeId)                   | 100.00 % | 100.00 % |
| symbol()                                               | 100.00 % | 100.00 % |
| totalSupply()                                          | 100.00 % | 100.00 % |
| transfer(from,to,amount,data)                          | 100.00 % | 100.00 % |
| update(nefFile,manifest,data)                          | 100.00 % | 100.00 % |
| verify()                                               | 100.00 % | 100.00 % |
| setOwner(newOwner)                                     |  98.57 % |  83.33 % |
| getOwner()                                             |  96.77 % |  50.00 % |
| allowance(owner,spender)                               |  95.89 % |  93.75 % |
| transferFrom(from,to,amount,data)                      |  95.45 % |  85.71 % |
| approverClaim(voter,challenger,owner,challengeId)      |  91.53 % |  87.50 % |
| rejecterClaim(voter,challenger,owner,challengeId)      |  91.53 % |  87.50 % |
| approveSubmission(voter,challenger,owner,challengeId)  |  89.58 % |  85.71 % |
| rejectSubmission(voter,challenger,owner,challengeId)   |  89.58 % |  85.71 % |
| submissionExpiryDate(challenger,owner,challengeId)     |  88.10 % |  83.33 % |
| submissionRejecterNumber(challenger,owner,challengeId) |  88.10 % |  83.33 % |
| loadChallengeReserve(amount)                           |  81.82 % |  70.00 % |
