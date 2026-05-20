# Texnomic.Keccak

[![NuGet](https://img.shields.io/nuget/v/Texnomic.Keccak.svg)](https://www.nuget.org/packages/Texnomic.Keccak/)
[![Downloads](https://img.shields.io/nuget/dt/Texnomic.Keccak.svg)](https://www.nuget.org/packages/Texnomic.Keccak/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4.svg)](https://dotnet.microsoft.com/)

Managed C# / .NET 10 implementation of the **Keccak** family (224 / 256 / 384 / 512) using the **original Keccak padding** (`0x01 .. 0x80`) — the variant adopted by Ethereum, *not* FIPS-202 SHA-3. Allocation-free `ref struct` hasher, fully unrolled `Keccak-f[1600]` permutation, Span-based API throughout.

> ⚠️ This is **not** SHA-3 (FIPS-202). FIPS-202 SHA-3 uses the `0x06 .. 0x80` padding rule and produces different digests for the same input. Ethereum standardised on Keccak before FIPS-202 was finalised, hence the divergence. If you need FIPS-202 SHA-3, use `System.Security.Cryptography.SHA3_256` / `SHA3_512`.

## Installation

```sh
dotnet add package Texnomic.Keccak
```

## Usage

```csharp
using Texnomic.Keccak;

// One-shot
byte[] Digest = Keccak.Hash256("abc"u8);
// 4e03657aea45a94fc7d47ba826c8d667c0d1e6e33a64a036ec44f58fa12d6c45

// Hash into a caller-supplied buffer (no allocation)
Span<byte> Out = stackalloc byte[32];
Keccak.HashTo("abc"u8, KeccakSize.Bits256, Out);
```

### Streaming

```csharp
KeccakHasher Hasher = new(KeccakSize.Bits256);

Hasher.Update(BlockA);
Hasher.Update(BlockB);

Span<byte> Digest = stackalloc byte[32];
Hasher.Finish(Digest);
```

`KeccakHasher` is a `ref struct` — single-shot, stack-allocated, no GC traffic. Once `Finish` is called the hasher is consumed; reuse requires a fresh instance.

### Other digest sizes

```csharp
byte[] D224 = Keccak.Hash224(Data);   // 28 bytes
byte[] D256 = Keccak.Hash256(Data);   // 32 bytes — Ethereum's hash
byte[] D384 = Keccak.Hash384(Data);   // 48 bytes
byte[] D512 = Keccak.Hash512(Data);   // 64 bytes
```

Or pick a size dynamically:

```csharp
byte[] Digest = Keccak.Hash(Data, KeccakSize.Bits512);
```

## Why Keccak (and not SHA-3)?

| | Keccak (this library) | FIPS-202 SHA-3 |
|---|---|---|
| Padding | `0x01 .. 0x80` (original) | `0x06 .. 0x80` (domain separator) |
| Permutation | Keccak-f[1600] | Keccak-f[1600] (identical) |
| `Hash256("")` | `c5d2460186f7233c927e7db2dcc703c0e500b653ca82273b7bfad8045d85a470` | `a7ffc6f8bf1ed76651c14756a061d662f580ff4de43b49fa82d80a4b80f8434a` |
| Used by | Ethereum, Solidity `keccak256`, EVM precompiles | NIST standard, `System.Security.Cryptography.SHA3_*` |

If you're hashing Ethereum addresses, signing EIP-712 typed data, or implementing anything in the EVM ecosystem, you want Keccak — *this* library, not SHA-3.

## Verification

Standard Keccak test vectors are exercised in `Texnomic.Keccak.Tests`:

- Empty input (`""`).
- `"abc"` (3 bytes).
- 1-million-`a` long-message vector.
- Random buffers hashed one-shot vs. byte-at-a-time streaming.

All four digest sizes (224 / 256 / 384 / 512) are covered.

## Performance

The permutation is fully unrolled across 25 lanes with 24 inlined rounds. The hasher is a `ref struct` backed by inline arrays — no heap allocation on the hot path, no array-pool rentals, no `Span<T>.CopyTo` past the rate boundary.

For a single short message (e.g. 32-byte input → 32-byte digest) the entire hash runs in stack memory.

## Supported platforms

Pure managed code — runs anywhere .NET 10 runs:

| OS | Architecture | Status |
|---|---|---|
| Windows | x64 / arm64 | ✅ |
| Linux | x64 / arm64 | ✅ |
| macOS | x64 / arm64 | ✅ |

## Building from source

```sh
git clone https://github.com/texnomic/Keccak
cd Keccak
dotnet build
dotnet test
dotnet pack -c Release
```

## Releasing

Releases are cut locally so the Certum SimplySign code-signing certificate stays
off CI runners. The flow is wrapped by [`scripts/Release.ps1`](scripts/Release.ps1):

1. **Make sure SimplySign Desktop is running and logged in** — this exposes the
   code-signing cert in your `CurrentUser\My` certificate store.
2. **Export the cert's SHA-256 fingerprint** so the script can find it:
   ```powershell
   $env:SIGNING_CERT_FINGERPRINT = '<your cert SHA-256 thumbprint, uppercase, no spaces>'
   $env:NUGET_API_KEY            = '<your nuget.org API key>'
   ```
3. **Run the release**:
   ```powershell
   pwsh .\scripts\Release.ps1 -Version 1.0.0
   ```

The script will:

1. Verify the working tree is clean and `main` is up-to-date.
2. `dotnet restore`, `build`, `test`, `pack` with the supplied version into
   `artifacts/`.
3. Sign the produced `.nupkg` via `dotnet nuget sign` (SimplySign Mobile prompts
   on your phone for each signature).
4. Verify each signature with `dotnet nuget verify --all`.
5. `dotnet nuget push --skip-duplicate` to NuGet.org.
6. Create and push a `v1.0.0` tag, then `gh release create` with the package
   attached.

Skip individual phases with `-SkipBuild`, `-SkipSign`, `-SkipPush`, or
`-SkipGitHubRelease`. Use `-DryRun` to print every command without executing.

## License

[MIT](LICENSE) © Texnomic.
