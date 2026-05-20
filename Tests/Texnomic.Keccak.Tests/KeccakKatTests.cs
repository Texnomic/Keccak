namespace Texnomic.Keccak.Tests;

public class KeccakKatTests
{
    // ---- Empty input ------------------------------------------------------

    [Fact]
    public void Empty_Keccak224()
    {
        Assert.Equal(KatVectors.Empty224, KatVectors.ToHex(Keccak.Hash224([])));
    }

    [Fact]
    public void Empty_Keccak256()
    {
        Assert.Equal(KatVectors.Empty256, KatVectors.ToHex(Keccak.Hash256([])));
    }

    [Fact]
    public void Empty_Keccak384()
    {
        Assert.Equal(KatVectors.Empty384, KatVectors.ToHex(Keccak.Hash384([])));
    }

    [Fact]
    public void Empty_Keccak512()
    {
        Assert.Equal(KatVectors.Empty512, KatVectors.ToHex(Keccak.Hash512([])));
    }

    // ---- "abc" ------------------------------------------------------------

    [Fact]
    public void Abc_Keccak224()
    {
        Assert.Equal(KatVectors.Abc224, KatVectors.ToHex(Keccak.Hash224("abc"u8)));
    }

    [Fact]
    public void Abc_Keccak256()
    {
        Assert.Equal(KatVectors.Abc256, KatVectors.ToHex(Keccak.Hash256("abc"u8)));
    }

    [Fact]
    public void Abc_Keccak384()
    {
        Assert.Equal(KatVectors.Abc384, KatVectors.ToHex(Keccak.Hash384("abc"u8)));
    }

    [Fact]
    public void Abc_Keccak512()
    {
        Assert.Equal(KatVectors.Abc512, KatVectors.ToHex(Keccak.Hash512("abc"u8)));
    }

    // ---- 1 000 000 × 'a' (streamed) ---------------------------------------

    [Theory]
    [InlineData(KeccakSize.Bits224, KatVectors.Million224)]
    [InlineData(KeccakSize.Bits256, KatVectors.Million256)]
    [InlineData(KeccakSize.Bits384, KatVectors.Million384)]
    [InlineData(KeccakSize.Bits512, KatVectors.Million512)]
    public void Million_A(KeccakSize Size, string Expected)
    {
        KeccakHasher Hasher = new(Size);
        byte[] Block = new byte[10_000];
        Array.Fill(Block, (byte)'a');
        for (int I = 0; I < 100; I++)
        {
            Hasher.Update(Block);
        }

        byte[] Digest = new byte[(int)Size];
        Hasher.Finish(Digest);
        Assert.Equal(Expected, KatVectors.ToHex(Digest));
    }
}
