// SPDX-License-Identifier: MIT

namespace Texnomic.Keccak;

/// <summary>
/// Incremental, allocation-free Keccak hasher.  The configured
/// <see cref="KeccakSize"/> determines the output size and the
/// absorbing rate (r = 1600 - 2·d in bits).  Uses the <b>original
/// Keccak padding</b> (domain separator <c>0x01</c>) — Ethereum's
/// hash, distinct from FIPS-202 SHA3 (<c>0x06</c>).
///
/// Single-shot: once <see cref="Finish"/> is called, the hasher is
/// consumed.  Reuse requires a fresh instance.
/// </summary>
public ref struct KeccakHasher
{
    private const int LaneCount = 25;
    private const int MaxRateBytes = 144; // Keccak-224 has rate 1152 bits = 144 B

    private readonly int _Rate;
    private readonly int _DigestBytes;

    private Lanes _State;
    private Buffer _Buffer;
    private int _BufferLen;
    private bool _Finished;

    public KeccakHasher(KeccakSize Size)
    {
        _DigestBytes = (int)Size;
        _Rate = 200 - (2 * _DigestBytes);
        _State = default;
        _Buffer = default;
        _BufferLen = 0;
        _Finished = false;
    }

    public readonly int DigestSize => _DigestBytes;

    public readonly int RateBytes => _Rate;

    public void Update(ReadOnlySpan<byte> Data)
    {
        if (_Finished)
        {
            throw new InvalidOperationException("Hasher is already finalised.");
        }

        if (_BufferLen > 0)
        {
            int Need = _Rate - _BufferLen;
            int Take = Math.Min(Need, Data.Length);
            Data[..Take].CopyTo(_Buffer.AsSpan().Slice(_BufferLen, Take));
            _BufferLen += Take;
            Data = Data[Take..];

            if (_BufferLen == _Rate)
            {
                AbsorbBlock(_Buffer.AsSpan()[.._Rate]);
                _BufferLen = 0;
            }
        }

        while (Data.Length >= _Rate)
        {
            AbsorbBlock(Data[.._Rate]);
            Data = Data[_Rate..];
        }

        if (Data.Length > 0)
        {
            Data.CopyTo(_Buffer.AsSpan()[..Data.Length]);
            _BufferLen = Data.Length;
        }
    }

    public void Finish(Span<byte> Destination)
    {
        if (_Finished)
        {
            throw new InvalidOperationException("Hasher is already finalised.");
        }
        if (Destination.Length != _DigestBytes)
        {
            throw new ArgumentException(
                $"Destination must be exactly {_DigestBytes} bytes for this digest size.",
                nameof(Destination));
        }

        // Pad the final block with the original Keccak padding (0x01 ... 0x80).
        Span<byte> Pad = _Buffer.AsSpan()[.._Rate];
        Pad[_BufferLen..].Clear();
        Pad[_BufferLen] |= 0x01;
        Pad[_Rate - 1] |= 0x80;
        AbsorbBlock(Pad);

        // Squeeze (single squeeze always sufficient for d ≤ 64 ≤ rate).
        Span<ulong> State = _State.AsSpan();
        int Produced = 0;
        Span<byte> LaneBytes = stackalloc byte[8];
        while (Produced < _DigestBytes)
        {
            int LaneIndex = Produced / 8;
            BinaryPrimitives.WriteUInt64LittleEndian(LaneBytes, State[LaneIndex]);
            int CopyLen = Math.Min(8, _DigestBytes - Produced);
            LaneBytes[..CopyLen].CopyTo(Destination.Slice(Produced, CopyLen));
            Produced += CopyLen;
        }

        _Finished = true;
    }

    private void AbsorbBlock(ReadOnlySpan<byte> Block)
    {
        Span<ulong> State = _State.AsSpan();
        int Lanes = Block.Length / 8;
        for (int I = 0; I < Lanes; I++)
        {
            ulong Lane = BinaryPrimitives.ReadUInt64LittleEndian(Block.Slice(I * 8, 8));
            State[I] ^= Lane;
        }
        KeccakF1600.Permute(State);
    }

    [InlineArray(LaneCount)]
    private struct Lanes
    {
#pragma warning disable IDE0044, IDE0051, CS0169
        private ulong _Element0;
#pragma warning restore IDE0044, IDE0051, CS0169

        public Span<ulong> AsSpan() => MemoryMarshal.CreateSpan(ref _Element0, LaneCount);
    }

    [InlineArray(MaxRateBytes)]
    private struct Buffer
    {
#pragma warning disable IDE0044, IDE0051, CS0169
        private byte _Element0;
#pragma warning restore IDE0044, IDE0051, CS0169

        public Span<byte> AsSpan() => MemoryMarshal.CreateSpan(ref _Element0, MaxRateBytes);
    }
}
