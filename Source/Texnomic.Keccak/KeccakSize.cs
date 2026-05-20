// SPDX-License-Identifier: MIT

namespace Texnomic.Keccak;

/// <summary>
/// Supported digest sizes for the Keccak family.  The integer value is
/// the digest's output size in bytes.
/// </summary>
public enum KeccakSize
{
    Bits224 = 28,
    Bits256 = 32,
    Bits384 = 48,
    Bits512 = 64,
}
