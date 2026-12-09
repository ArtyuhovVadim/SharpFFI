using System.ComponentModel;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SharpFFI.Primitives.Helpers;

/// <summary>
/// Provides fast non-cryptographic hashing helpers for contiguous byte spans.
/// Intended for internal and source-generated code.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class SpanHashHelper
{
    private const int EmptyLength = 0;
    private const int MinUintLength = sizeof(uint);
    private const int MaxTwoUintLength = sizeof(ulong);
    private const int MaxTwoUlongLength = 2 * sizeof(ulong);
    private const int MaxFourUlongLength = 4 * sizeof(ulong);

    private const int Lane1ByteOffset = sizeof(ulong);
    private const int Lane2ByteOffset = 2 * sizeof(ulong);
    private const int Lane3ByteOffset = 3 * sizeof(ulong);
    private const int StripeByteSize = 4 * sizeof(ulong);

    private const int MiddleByteShift = 8;
    private const int LastByteShift = 16;
    private const int LengthByteShift = 24;

    private const ulong Prime64_1 = 0x9E3779B185EBCA87UL;
    private const ulong Prime64_2 = 0xC2B2AE3D27D4EB4FUL;
    private const ulong Prime64_3 = 0x165667B19E3779F9UL;
    private const ulong Prime64_4 = 0x85EBCA77C2B2AE63UL;

    private const int RoundRotateBits = 31;
    private const int MergeRotateBits = 27;
    private const int ConvergeRotateLane0 = 1;
    private const int ConvergeRotateLane1 = 7;
    private const int ConvergeRotateLane2 = 12;
    private const int ConvergeRotateLane3 = 18;
    private const int AvalancheShift1 = 33;
    private const int AvalancheShift2 = 29;
    private const int AvalancheShift3 = 32;
    private const int FoldHighShift = 32;

    private static readonly ulong ProcessSeed = InitializeProcessSeed();

    /// <summary>
    /// Computes a fast hash code for the specified byte span.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(ReadOnlySpan<byte> span)
    {
        var length = span.Length;
        if ((uint)length > MaxFourUlongLength)
            return GetHashCodeLong(ref MemoryMarshal.GetReference(span), length);

        ref var r0 = ref MemoryMarshal.GetReference(span);

        switch (length)
        {
            case >= MinUintLength and <= MaxTwoUintLength:
            {
                var lo = Unsafe.ReadUnaligned<uint>(ref r0);
                var hi = Unsafe.ReadUnaligned<uint>(ref Unsafe.Add(ref r0, length - sizeof(uint)));
                return HashCode.Combine(lo, hi, (uint)length);
            }

            case > MaxTwoUintLength and <= MaxTwoUlongLength:
            {
                var lo = Unsafe.ReadUnaligned<ulong>(ref r0);
                var hi = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, length - sizeof(ulong)));
                return HashCode.Combine(lo, hi, (uint)length);
            }

            case > MaxTwoUlongLength:
            {
                var u0 = Unsafe.ReadUnaligned<ulong>(ref r0);
                var u1 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, Lane1ByteOffset));
                var u2 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, length - Lane2ByteOffset));
                var u3 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, length - Lane1ByteOffset));
                return HashCode.Combine(HashCode.Combine(u0, u1), u2, u3, (uint)length);
            }

            case EmptyLength:
                return HashCode.Combine(0u);

            default:
            {
                var packed = r0
                    | ((uint)Unsafe.Add(ref r0, length >> 1) << MiddleByteShift)
                    | ((uint)Unsafe.Add(ref r0, length - 1) << LastByteShift)
                    | ((uint)length << LengthByteShift);
                return HashCode.Combine(packed);
            }
        }
    }

    // Invoked only when length > StripeByteSize (>= 33 bytes), guaranteeing at least one full 32-byte stripe.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int GetHashCodeLong(ref byte r0, int length)
    {
        var seed = ProcessSeed;
        var v0 = seed + Prime64_1 + Prime64_2;
        var v1 = seed + Prime64_2;
        var v2 = seed;
        var v3 = seed - Prime64_1;

        var offset = 0;
        var maxStripeOffset = length - StripeByteSize;

        do
        {
            ref var stripe = ref Unsafe.Add(ref r0, offset);
            v0 = Round(v0, Unsafe.ReadUnaligned<ulong>(ref stripe));
            v1 = Round(v1, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref stripe, Lane1ByteOffset)));
            v2 = Round(v2, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref stripe, Lane2ByteOffset)));
            v3 = Round(v3, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref stripe, Lane3ByteOffset)));
            offset += StripeByteSize;
        }
        while (offset <= maxStripeOffset);

        if (offset < length)
        {
            ref var tail = ref Unsafe.Add(ref r0, maxStripeOffset);
            v0 = Round(v0, Unsafe.ReadUnaligned<ulong>(ref tail));
            v1 = Round(v1, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref tail, Lane1ByteOffset)));
            v2 = Round(v2, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref tail, Lane2ByteOffset)));
            v3 = Round(v3, Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref tail, Lane3ByteOffset)));
        }

        var hash = BitOperations.RotateLeft(v0, ConvergeRotateLane0)
                 + BitOperations.RotateLeft(v1, ConvergeRotateLane1)
                 + BitOperations.RotateLeft(v2, ConvergeRotateLane2)
                 + BitOperations.RotateLeft(v3, ConvergeRotateLane3);

        hash = MergeRound(hash, v0);
        hash = MergeRound(hash, v1);
        hash = MergeRound(hash, v2);
        hash = MergeRound(hash, v3);
        hash += (ulong)length;

        return AvalancheToInt32(hash);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong Round(ulong acc, ulong lane)
        => BitOperations.RotateLeft(acc + lane * Prime64_2, RoundRotateBits) * Prime64_1;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ulong MergeRound(ulong acc, ulong lane)
    {
        acc ^= Round(0UL, lane);
        return acc * Prime64_1 + Prime64_4;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int AvalancheToInt32(ulong hash)
    {
        hash ^= hash >> AvalancheShift1;
        hash *= Prime64_2;
        hash ^= hash >> AvalancheShift2;
        hash *= Prime64_3;
        hash ^= hash >> AvalancheShift3;
        return (int)hash ^ (int)(hash >> FoldHighShift);
    }

    private static ulong InitializeProcessSeed()
    {
        var lo = (uint)HashCode.Combine(Prime64_1);
        var hi = (uint)HashCode.Combine(Prime64_2);
        return ((ulong)hi << FoldHighShift) | lo;
    }
}
