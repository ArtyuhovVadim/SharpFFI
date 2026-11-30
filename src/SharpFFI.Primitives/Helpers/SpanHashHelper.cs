using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SharpFFI.Primitives.Helpers;

internal static class SpanHashHelper
{
    private const int EmptyLength = 0;
    private const int MinUintLength = sizeof(uint);
    private const int MaxTwoUintLength = sizeof(ulong);
    private const int MaxTwoUlongLength = 2 * sizeof(ulong);
    private const int MaxFourUlongLength = 4 * sizeof(ulong);
    private const int SecondTailUlongOffset = 2 * sizeof(ulong);

    private const int MiddleByteShift = 8;
    private const int LastByteShift = 16;
    private const int LengthByteShift = 24;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(ReadOnlySpan<byte> span)
    {
        var length = span.Length;
        if ((uint)length > MaxFourUlongLength)
            return GetHashCodeLong(span);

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
                var u1 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, sizeof(ulong)));
                var u2 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, length - SecondTailUlongOffset));
                var u3 = Unsafe.ReadUnaligned<ulong>(ref Unsafe.Add(ref r0, length - sizeof(ulong)));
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

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int GetHashCodeLong(ReadOnlySpan<byte> span)
    {
        var hashCode = new HashCode();
        hashCode.AddBytes(span);
        return hashCode.ToHashCode();
    }
}
