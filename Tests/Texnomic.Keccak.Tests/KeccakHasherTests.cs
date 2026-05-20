namespace Texnomic.Keccak.Tests;

public class KeccakHasherTests
{
    [Theory]
    [InlineData(KeccakSize.Bits224)]
    [InlineData(KeccakSize.Bits256)]
    [InlineData(KeccakSize.Bits384)]
    [InlineData(KeccakSize.Bits512)]
    public void Incremental_Matches_OneShot(KeccakSize Size)
    {
        byte[] Data = new byte[4096];
        new Random(Seed: 0xC0FFEE).NextBytes(Data);

        byte[] OneShot = Keccak.Hash(Data, Size);

        // Stream the same buffer in irregularly-sized chunks crossing the rate
        // boundary, so the buffer-spill paths are exercised.
        KeccakHasher Hasher = new(Size);
        int[] Chunks = [1, 7, 64, 135, 1, 200, 512, 1024, 999];
        int Offset = 0;
        foreach (int Step in Chunks)
        {
            int Take = Math.Min(Step, Data.Length - Offset);
            if (Take == 0)
            {
                break;
            }
            Hasher.Update(Data.AsSpan(Offset, Take));
            Offset += Take;
        }
        if (Offset < Data.Length)
        {
            Hasher.Update(Data.AsSpan(Offset));
        }

        byte[] Streamed = new byte[(int)Size];
        Hasher.Finish(Streamed);

        Assert.Equal(OneShot, Streamed);
    }

    [Fact]
    public void Finish_TwiceThrows()
    {
        KeccakHasher Hasher = new(KeccakSize.Bits256);
        Hasher.Update("abc"u8);

        byte[] First = new byte[32];
        Hasher.Finish(First);

        byte[] Second = new byte[32];
        InvalidOperationException? Caught = null;
        try
        {
            Hasher.Finish(Second);
        }
        catch (InvalidOperationException E)
        {
            Caught = E;
        }
        Assert.NotNull(Caught);
    }

    [Fact]
    public void Update_AfterFinishThrows()
    {
        KeccakHasher Hasher = new(KeccakSize.Bits256);
        Hasher.Update("abc"u8);

        byte[] Out = new byte[32];
        Hasher.Finish(Out);

        InvalidOperationException? Caught = null;
        try
        {
            Hasher.Update("def"u8);
        }
        catch (InvalidOperationException E)
        {
            Caught = E;
        }
        Assert.NotNull(Caught);
    }

    [Fact]
    public void Finish_WrongDestinationLengthThrows()
    {
        KeccakHasher Hasher = new(KeccakSize.Bits256);
        byte[] Out = new byte[16];

        ArgumentException? Caught = null;
        try
        {
            Hasher.Finish(Out);
        }
        catch (ArgumentException E)
        {
            Caught = E;
        }
        Assert.NotNull(Caught);
    }

    [Fact]
    public void HashTo_WritesDigestToCallerBuffer()
    {
        Span<byte> Out = stackalloc byte[32];
        Keccak.HashTo("abc"u8, KeccakSize.Bits256, Out);
        Assert.Equal(KatVectors.Abc256, KatVectors.ToHex(Out));
    }
}
