namespace Texnomic.Keccak.Tests;

/// <summary>
/// Standard Keccak (original padding) known-answer vectors. These are the
/// values produced by the reference Keccak implementation — distinct from
/// FIPS-202 SHA-3, which uses a different padding byte (0x06 vs 0x01).
/// </summary>
public static class KatVectors
{
    // ---- Empty input ("") ----
    public const string Empty224 = "f71837502ba8e10837bdd8d365adb85591895602fc552b48b7390abd";
    public const string Empty256 = "c5d2460186f7233c927e7db2dcc703c0e500b653ca82273b7bfad8045d85a470";
    public const string Empty384 = "2c23146a63a29acf99e73b88f8c24eaa7dc60aa771780ccc006afbfa8fe2479b2dd2b21362337441ac12b515911957ff";
    public const string Empty512 = "0eab42de4c3ceb9235fc91acffe746b29c29a8c366b7c60e4e67c466f36a4304c00fa9caf9d87976ba469bcbe06713b435f091ef2769fb160cdab33d3670680e";

    // ---- "abc" ----
    public const string Abc224 = "c30411768506ebe1c2871b1ee2e87d38df342317300a9b97a95ec6a8";
    public const string Abc256 = "4e03657aea45a94fc7d47ba826c8d667c0d1e6e33a64a036ec44f58fa12d6c45";
    public const string Abc384 = "f7df1165f033337be098e7d288ad6a2f74409d7a60b49c36642218de161b1f99f8c681e4afaf31a34db29fb763e3c28e";
    public const string Abc512 = "18587dc2ea106b9a1563e32b3312421ca164c7f1f07bc922a9c83d77cea3a1e5d0c69910739025372dc14ac9642629379540c17e2a65b19d77aa511a9d00bb96";

    // ---- 1 000 000 × 'a' (long-message vector) ----
    public const string Million224 = "19f9167be2a04c43abd0ed554788101b9c339031acc8e1468531303f";
    public const string Million256 = "fadae6b49f129bbb812be8407b7b2894f34aecf6dbd1f9b0f0c7e9853098fc96";
    public const string Million384 = "0c8324e1ebc182822c5e2a086cac07c2fe00e3bce61d01ba8ad6b71780e2dec5fb89e5ae90cb593e57bc6258fdd94e17";
    public const string Million512 = "5cf53f2e556be5a624425ede23d0e8b2c7814b4ba0e4e09cbbf3c2fac7056f61e048fc341262875ebc58a5183fea651447124370c1ebf4d6c89bc9a7731063bb";

    public static string ToHex(ReadOnlySpan<byte> Bytes)
    {
        StringBuilder Builder = new(Bytes.Length * 2);
        foreach (byte B in Bytes)
        {
            Builder.Append(B.ToString("x2", System.Globalization.CultureInfo.InvariantCulture));
        }
        return Builder.ToString();
    }
}
