#if !NET11_0_OR_GREATER
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf16ValidationHelper
{
    private const ushort HighSurrogateStart = 0xD800;
    private const ushort LowSurrogateStart = 0xDC00;
    private const ushort SingleSurrogateRange = 0x03FF;
    private const ushort SurrogateMask = 0xF800;
    private const int ScalarLookaheadLimit = 16;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsValid(ReadOnlySpan<char> span)
    {
        if (span.IsEmpty)
            return true;

        ref var baseRef = ref Unsafe.As<char, ushort>(ref MemoryMarshal.GetReference(span));
        var index = IndexOfSurrogate(ref baseRef, span.Length);
        return index < 0 || IsValidSurrogates(ref Unsafe.Add(ref baseRef, (nuint)index), span.Length - index);
    }

    private static int IndexOfSurrogate(ref ushort start, int length)
    {
        var pos = 0;

        if (Vector512.IsHardwareAccelerated && length >= Vector512<ushort>.Count)
        {
            var maskVec = Vector512.Create(SurrogateMask);
            var targetVec = Vector512.Create(HighSurrogateStart);
            var maxPos = length - Vector512<ushort>.Count;
            while (pos <= maxPos)
            {
                var v = Vector512.LoadUnsafe(ref start, (nuint)pos);
                var match = Vector512.Equals(v & maskVec, targetVec).ExtractMostSignificantBits();
                if (match != 0)
                {
                    return pos + BitOperations.TrailingZeroCount(match);
                }

                pos += Vector512<ushort>.Count;
            }
        }

        if (Vector256.IsHardwareAccelerated && pos <= length - Vector256<ushort>.Count)
        {
            var maskVec = Vector256.Create(SurrogateMask);
            var targetVec = Vector256.Create(HighSurrogateStart);
            var maxPos = length - Vector256<ushort>.Count;
            while (pos <= maxPos)
            {
                var v = Vector256.LoadUnsafe(ref start, (nuint)pos);
                var match = Vector256.Equals(v & maskVec, targetVec).ExtractMostSignificantBits();
                if (match != 0)
                {
                    return pos + BitOperations.TrailingZeroCount(match);
                }

                pos += Vector256<ushort>.Count;
            }
        }

        if (Vector128.IsHardwareAccelerated && pos <= length - Vector128<ushort>.Count)
        {
            var maskVec = Vector128.Create(SurrogateMask);
            var targetVec = Vector128.Create(HighSurrogateStart);
            var maxPos = length - Vector128<ushort>.Count;
            while (pos <= maxPos)
            {
                var v = Vector128.LoadUnsafe(ref start, (nuint)pos);
                var match = Vector128.Equals(v & maskVec, targetVec).ExtractMostSignificantBits();
                if (match != 0)
                {
                    return pos + BitOperations.TrailingZeroCount(match);
                }

                pos += Vector128<ushort>.Count;
            }
        }

        for (; pos < length; pos++)
        {
            if ((Unsafe.Add(ref start, (nuint)pos) & SurrogateMask) == HighSurrogateStart)
            {
                return pos;
            }
        }

        return -1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool IsValidSurrogates(ref ushort baseRef, int length)
    {
        var pos = 0;

        while (pos < length)
        {
            var high = Unsafe.Add(ref baseRef, (nuint)pos);
            if ((uint)(high - HighSurrogateStart) > SingleSurrogateRange ||
                pos + 1 >= length ||
                (uint)(Unsafe.Add(ref baseRef, (nuint)(pos + 1)) - LowSurrogateStart) > SingleSurrogateRange)
            {
                return false;
            }

            pos += 2;

            // Drain adjacent surrogate pairs and short BMP gaps in registers without restarting SIMD setup
            var scalarLimit = Math.Min(length, pos + ScalarLookaheadLimit);
            var foundNextSurrogate = false;
            while (pos < scalarLimit)
            {
                if ((Unsafe.Add(ref baseRef, (nuint)pos) & SurrogateMask) == HighSurrogateStart)
                {
                    foundNextSurrogate = true;
                    break;
                }

                pos++;
            }

            if (foundNextSurrogate || pos >= length)
            {
                continue;
            }

            var nextRel = IndexOfSurrogate(ref Unsafe.Add(ref baseRef, (nuint)pos), length - pos);
            if (nextRel < 0)
            {
                return true;
            }

            pos += nextRel;
        }

        return true;
    }
}
#endif
