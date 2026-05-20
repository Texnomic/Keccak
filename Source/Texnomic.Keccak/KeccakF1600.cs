// SPDX-License-Identifier: MIT

namespace Texnomic.Keccak;

/// <summary>
/// In-place Keccak-f[1600] permutation over a 25-lane (5×5) state of
/// 64-bit lanes.  Used by every Keccak-family hasher in this assembly.
/// </summary>
internal static class KeccakF1600
{
    public const int Rounds = 24;

    private static ReadOnlySpan<ulong> RoundConstants => new ulong[]
    {
        0x0000000000000001UL, 0x0000000000008082UL, 0x800000000000808AUL, 0x8000000080008000UL,
        0x000000000000808BUL, 0x0000000080000001UL, 0x8000000080008081UL, 0x8000000000008009UL,
        0x000000000000008AUL, 0x0000000000000088UL, 0x0000000080008009UL, 0x000000008000000AUL,
        0x000000008000808BUL, 0x800000000000008BUL, 0x8000000000008089UL, 0x8000000000008003UL,
        0x8000000000008002UL, 0x8000000000000080UL, 0x000000000000800AUL, 0x800000008000000AUL,
        0x8000000080008081UL, 0x8000000000008080UL, 0x0000000080000001UL, 0x8000000080008008UL,
    };

    public static void Permute(Span<ulong> State)
    {
        if (State.Length != 25)
        {
            throw new ArgumentException("Keccak state must be exactly 25 lanes.", nameof(State));
        }

        ulong A00 = State[0];
        ulong A01 = State[1];
        ulong A02 = State[2];
        ulong A03 = State[3];
        ulong A04 = State[4];
        ulong A05 = State[5];
        ulong A06 = State[6];
        ulong A07 = State[7];
        ulong A08 = State[8];
        ulong A09 = State[9];
        ulong A10 = State[10];
        ulong A11 = State[11];
        ulong A12 = State[12];
        ulong A13 = State[13];
        ulong A14 = State[14];
        ulong A15 = State[15];
        ulong A16 = State[16];
        ulong A17 = State[17];
        ulong A18 = State[18];
        ulong A19 = State[19];
        ulong A20 = State[20];
        ulong A21 = State[21];
        ulong A22 = State[22];
        ulong A23 = State[23];
        ulong A24 = State[24];

        for (int Round = 0; Round < Rounds; Round++)
        {
            ulong C0 = A00 ^ A05 ^ A10 ^ A15 ^ A20;
            ulong C1 = A01 ^ A06 ^ A11 ^ A16 ^ A21;
            ulong C2 = A02 ^ A07 ^ A12 ^ A17 ^ A22;
            ulong C3 = A03 ^ A08 ^ A13 ^ A18 ^ A23;
            ulong C4 = A04 ^ A09 ^ A14 ^ A19 ^ A24;

            ulong D0 = C4 ^ Rotl(C1, 1);
            ulong D1 = C0 ^ Rotl(C2, 1);
            ulong D2 = C1 ^ Rotl(C3, 1);
            ulong D3 = C2 ^ Rotl(C4, 1);
            ulong D4 = C3 ^ Rotl(C0, 1);

            A00 ^= D0;
            A05 ^= D0;
            A10 ^= D0;
            A15 ^= D0;
            A20 ^= D0;
            A01 ^= D1;
            A06 ^= D1;
            A11 ^= D1;
            A16 ^= D1;
            A21 ^= D1;
            A02 ^= D2;
            A07 ^= D2;
            A12 ^= D2;
            A17 ^= D2;
            A22 ^= D2;
            A03 ^= D3;
            A08 ^= D3;
            A13 ^= D3;
            A18 ^= D3;
            A23 ^= D3;
            A04 ^= D4;
            A09 ^= D4;
            A14 ^= D4;
            A19 ^= D4;
            A24 ^= D4;

            ulong B00 = A00;
            ulong B10 = Rotl(A01, 1);
            ulong B20 = Rotl(A02, 62);
            ulong B05 = Rotl(A03, 28);
            ulong B15 = Rotl(A04, 27);

            ulong B16 = Rotl(A05, 36);
            ulong B01 = Rotl(A06, 44);
            ulong B11 = Rotl(A07, 6);
            ulong B21 = Rotl(A08, 55);
            ulong B06 = Rotl(A09, 20);

            ulong B07 = Rotl(A10, 3);
            ulong B17 = Rotl(A11, 10);
            ulong B02 = Rotl(A12, 43);
            ulong B12 = Rotl(A13, 25);
            ulong B22 = Rotl(A14, 39);

            ulong B23 = Rotl(A15, 41);
            ulong B08 = Rotl(A16, 45);
            ulong B18 = Rotl(A17, 15);
            ulong B03 = Rotl(A18, 21);
            ulong B13 = Rotl(A19, 8);

            ulong B14 = Rotl(A20, 18);
            ulong B24 = Rotl(A21, 2);
            ulong B09 = Rotl(A22, 61);
            ulong B19 = Rotl(A23, 56);
            ulong B04 = Rotl(A24, 14);

            A00 = B00 ^ ((~B01) & B02);
            A01 = B01 ^ ((~B02) & B03);
            A02 = B02 ^ ((~B03) & B04);
            A03 = B03 ^ ((~B04) & B00);
            A04 = B04 ^ ((~B00) & B01);

            A05 = B05 ^ ((~B06) & B07);
            A06 = B06 ^ ((~B07) & B08);
            A07 = B07 ^ ((~B08) & B09);
            A08 = B08 ^ ((~B09) & B05);
            A09 = B09 ^ ((~B05) & B06);

            A10 = B10 ^ ((~B11) & B12);
            A11 = B11 ^ ((~B12) & B13);
            A12 = B12 ^ ((~B13) & B14);
            A13 = B13 ^ ((~B14) & B10);
            A14 = B14 ^ ((~B10) & B11);

            A15 = B15 ^ ((~B16) & B17);
            A16 = B16 ^ ((~B17) & B18);
            A17 = B17 ^ ((~B18) & B19);
            A18 = B18 ^ ((~B19) & B15);
            A19 = B19 ^ ((~B15) & B16);

            A20 = B20 ^ ((~B21) & B22);
            A21 = B21 ^ ((~B22) & B23);
            A22 = B22 ^ ((~B23) & B24);
            A23 = B23 ^ ((~B24) & B20);
            A24 = B24 ^ ((~B20) & B21);

            A00 ^= RoundConstants[Round];
        }

        State[0] = A00;
        State[1] = A01;
        State[2] = A02;
        State[3] = A03;
        State[4] = A04;
        State[5] = A05;
        State[6] = A06;
        State[7] = A07;
        State[8] = A08;
        State[9] = A09;
        State[10] = A10;
        State[11] = A11;
        State[12] = A12;
        State[13] = A13;
        State[14] = A14;
        State[15] = A15;
        State[16] = A16;
        State[17] = A17;
        State[18] = A18;
        State[19] = A19;
        State[20] = A20;
        State[21] = A21;
        State[22] = A22;
        State[23] = A23;
        State[24] = A24;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong Rotl(ulong X, int N) => (X << N) | (X >> (64 - N));
}
