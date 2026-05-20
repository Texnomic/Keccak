// SPDX-License-Identifier: MIT

namespace Texnomic.Keccak;

/// <summary>
/// One-shot helpers over <see cref="KeccakHasher"/>.  For incremental
/// hashing of streamed data, use <see cref="KeccakHasher"/> directly.
/// </summary>
public static class Keccak
{
    public static byte[] Hash224(ReadOnlySpan<byte> Data) => Hash(Data, KeccakSize.Bits224);

    /// <summary>Computes Keccak-256 (Ethereum's hash function).</summary>
    public static byte[] Hash256(ReadOnlySpan<byte> Data) => Hash(Data, KeccakSize.Bits256);

    public static byte[] Hash384(ReadOnlySpan<byte> Data) => Hash(Data, KeccakSize.Bits384);

    public static byte[] Hash512(ReadOnlySpan<byte> Data) => Hash(Data, KeccakSize.Bits512);

    public static byte[] Hash(ReadOnlySpan<byte> Data, KeccakSize Size)
    {
        byte[] Digest = new byte[(int)Size];
        HashTo(Data, Size, Digest);
        return Digest;
    }

    public static void HashTo(ReadOnlySpan<byte> Data, KeccakSize Size, Span<byte> Destination)
    {
        KeccakHasher Hasher = new(Size);
        Hasher.Update(Data);
        Hasher.Finish(Destination);
    }
}
