using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8LineHelper
{
    private const byte LineFeedByte = (byte)'\n';
    private const byte FormFeedByte = (byte)'\f';
    private const byte CarriageReturnByte = (byte)'\r';

    private const byte NelLeadByte = 0xC2;
    private const byte NelTrailByte = 0x85;

    private const byte LineSepLeadByte = 0xE2;
    private const byte LineSepMidByte = 0x80;
    private const byte LineSepTrailByte = 0xA8;
    private const byte ParaSepTrailByte = 0xA9;

    private const int AsciiNewLineStride = 1;
    private const int CrLfStride = 2;
    private const int NelStride = 2;
    private const int LineSepStride = 3;
    private const int FirstLookaheadOffset = 1;
    private const int SecondLookaheadOffset = 2;
    private const int MaxLookaheadBytes = SecondLookaheadOffset;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFindNextLineBreak(ReadOnlySpan<byte> span, out int index, out int stride)
    {
        index = FindNextLineBreak(ref MemoryMarshal.GetReference(span), span.Length, out stride);
        return index >= 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int FindNextLineBreak(ref byte start, int length, out int stride)
    {
        if (Vector128.IsHardwareAccelerated && length >= Vector128<byte>.Count + MaxLookaheadBytes)
            return FindNextLineBreakVectorized(ref start, length, out stride);

        return FindNextLineBreakScalar(ref start, 0, length, out stride);
    }

    private static int FindNextLineBreakVectorized(ref byte start, int length, out int stride)
    {
        var pos = 0;

        if (Vector512.IsHardwareAccelerated && length >= Vector512<byte>.Count + MaxLookaheadBytes)
        {
            var lfVec = Vector512.Create(LineFeedByte);
            var crVec = Vector512.Create(CarriageReturnByte);
            var ffVec = Vector512.Create(FormFeedByte);
            var c2Vec = Vector512.Create(NelLeadByte);
            var e2Vec = Vector512.Create(LineSepLeadByte);
            var nelTrailVec = Vector512.Create(NelTrailByte);
            var lsMidVec = Vector512.Create(LineSepMidByte);
            var lsTrailVec = Vector512.Create(LineSepTrailByte);
            var psTrailVec = Vector512.Create(ParaSepTrailByte);

            var maxVecPos = length - (Vector512<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector512.LoadUnsafe(ref start, (nuint)pos);
                var asciiMask = Vector512.Equals(v0, lfVec).ExtractMostSignificantBits()
                    | Vector512.Equals(v0, crVec).ExtractMostSignificantBits()
                    | Vector512.Equals(v0, ffVec).ExtractMostSignificantBits();
                var c2Mask = Vector512.Equals(v0, c2Vec).ExtractMostSignificantBits();
                var e2Mask = Vector512.Equals(v0, e2Vec).ExtractMostSignificantBits();
                var uniLeadMask = c2Mask | e2Mask;

                if ((asciiMask | uniLeadMask) == 0)
                {
                    pos += Vector512<byte>.Count;
                    continue;
                }

                var finalMask = asciiMask;
                if (uniLeadMask != 0 && (asciiMask == 0 || BitOperations.TrailingZeroCount(uniLeadMask) < BitOperations.TrailingZeroCount(asciiMask)))
                {
                    var v1 = Vector512.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var uniMask = c2Mask & Vector512.Equals(v1, nelTrailVec).ExtractMostSignificantBits();
                    if (e2Mask != 0)
                    {
                        var v2 = Vector512.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));
                        var trailMask = Vector512.Equals(v2, lsTrailVec).ExtractMostSignificantBits()
                            | Vector512.Equals(v2, psTrailVec).ExtractMostSignificantBits();
                        uniMask |= e2Mask & Vector512.Equals(v1, lsMidVec).ExtractMostSignificantBits() & trailMask;
                    }

                    finalMask |= uniMask;
                }

                if (finalMask == 0)
                {
                    pos += Vector512<byte>.Count;
                    continue;
                }

                var index = pos + BitOperations.TrailingZeroCount(finalMask);
                stride = ResolveMatchedStride(ref start, index);
                return index;
            }
        }

        if (Vector256.IsHardwareAccelerated && pos <= length - (Vector256<byte>.Count + MaxLookaheadBytes))
        {
            var lfVec = Vector256.Create(LineFeedByte);
            var crVec = Vector256.Create(CarriageReturnByte);
            var ffVec = Vector256.Create(FormFeedByte);
            var c2Vec = Vector256.Create(NelLeadByte);
            var e2Vec = Vector256.Create(LineSepLeadByte);
            var nelTrailVec = Vector256.Create(NelTrailByte);
            var lsMidVec = Vector256.Create(LineSepMidByte);
            var lsTrailVec = Vector256.Create(LineSepTrailByte);
            var psTrailVec = Vector256.Create(ParaSepTrailByte);

            var maxVecPos = length - (Vector256<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector256.LoadUnsafe(ref start, (nuint)pos);
                var asciiMask = Vector256.Equals(v0, lfVec).ExtractMostSignificantBits()
                    | Vector256.Equals(v0, crVec).ExtractMostSignificantBits()
                    | Vector256.Equals(v0, ffVec).ExtractMostSignificantBits();
                var c2Mask = Vector256.Equals(v0, c2Vec).ExtractMostSignificantBits();
                var e2Mask = Vector256.Equals(v0, e2Vec).ExtractMostSignificantBits();
                var uniLeadMask = c2Mask | e2Mask;

                if ((asciiMask | uniLeadMask) == 0)
                {
                    pos += Vector256<byte>.Count;
                    continue;
                }

                var finalMask = asciiMask;
                if (uniLeadMask != 0 && (asciiMask == 0 || BitOperations.TrailingZeroCount(uniLeadMask) < BitOperations.TrailingZeroCount(asciiMask)))
                {
                    var v1 = Vector256.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var uniMask = c2Mask & Vector256.Equals(v1, nelTrailVec).ExtractMostSignificantBits();
                    if (e2Mask != 0)
                    {
                        var v2 = Vector256.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));
                        var trailMask = Vector256.Equals(v2, lsTrailVec).ExtractMostSignificantBits()
                            | Vector256.Equals(v2, psTrailVec).ExtractMostSignificantBits();
                        uniMask |= e2Mask & Vector256.Equals(v1, lsMidVec).ExtractMostSignificantBits() & trailMask;
                    }

                    finalMask |= uniMask;
                }

                if (finalMask == 0)
                {
                    pos += Vector256<byte>.Count;
                    continue;
                }

                var index = pos + BitOperations.TrailingZeroCount(finalMask);
                stride = ResolveMatchedStride(ref start, index);
                return index;
            }
        }

        if (pos <= length - (Vector128<byte>.Count + MaxLookaheadBytes))
        {
            var lfVec = Vector128.Create(LineFeedByte);
            var crVec = Vector128.Create(CarriageReturnByte);
            var ffVec = Vector128.Create(FormFeedByte);
            var c2Vec = Vector128.Create(NelLeadByte);
            var e2Vec = Vector128.Create(LineSepLeadByte);
            var nelTrailVec = Vector128.Create(NelTrailByte);
            var lsMidVec = Vector128.Create(LineSepMidByte);
            var lsTrailVec = Vector128.Create(LineSepTrailByte);
            var psTrailVec = Vector128.Create(ParaSepTrailByte);

            var maxVecPos = length - (Vector128<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector128.LoadUnsafe(ref start, (nuint)pos);
                var asciiMask = (Vector128.Equals(v0, lfVec) | Vector128.Equals(v0, crVec) | Vector128.Equals(v0, ffVec)).ExtractMostSignificantBits();
                var c2Mask = Vector128.Equals(v0, c2Vec).ExtractMostSignificantBits();
                var e2Mask = Vector128.Equals(v0, e2Vec).ExtractMostSignificantBits();
                var uniLeadMask = c2Mask | e2Mask;

                if ((asciiMask | uniLeadMask) == 0)
                {
                    pos += Vector128<byte>.Count;
                    continue;
                }

                var finalMask = asciiMask;
                if (uniLeadMask != 0 && (asciiMask == 0 || BitOperations.TrailingZeroCount(uniLeadMask) < BitOperations.TrailingZeroCount(asciiMask)))
                {
                    var v1 = Vector128.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var uniMask = c2Mask & Vector128.Equals(v1, nelTrailVec).ExtractMostSignificantBits();
                    if (e2Mask != 0)
                    {
                        var v2 = Vector128.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));
                        var trailMask = (Vector128.Equals(v2, lsTrailVec) | Vector128.Equals(v2, psTrailVec)).ExtractMostSignificantBits();
                        uniMask |= e2Mask & Vector128.Equals(v1, lsMidVec).ExtractMostSignificantBits() & trailMask;
                    }

                    finalMask |= uniMask;
                }

                if (finalMask == 0)
                {
                    pos += Vector128<byte>.Count;
                    continue;
                }

                var index = pos + BitOperations.TrailingZeroCount(finalMask);
                stride = ResolveMatchedStride(ref start, index);
                return index;
            }
        }

        return FindNextLineBreakScalar(ref start, pos, length, out stride);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int FindNextLineBreakScalar(ref byte start, int pos, int length, out int stride)
    {
        for (; pos < length; pos++)
        {
            var b = Unsafe.Add(ref start, (nuint)pos);
            if (b <= CarriageReturnByte)
            {
                if (b is LineFeedByte or FormFeedByte)
                {
                    stride = AsciiNewLineStride;
                    return pos;
                }

                if (b == CarriageReturnByte)
                {
                    stride = pos + FirstLookaheadOffset < length && Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == LineFeedByte
                        ? CrLfStride
                        : AsciiNewLineStride;
                    return pos;
                }
            }
            else if (b == NelLeadByte)
            {
                if (pos + FirstLookaheadOffset < length && Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == NelTrailByte)
                {
                    stride = NelStride;
                    return pos;
                }
            }
            else if (b == LineSepLeadByte)
            {
                if (pos + SecondLookaheadOffset < length &&
                    Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == LineSepMidByte &&
                    Unsafe.Add(ref start, (nuint)(pos + SecondLookaheadOffset)) is LineSepTrailByte or ParaSepTrailByte)
                {
                    stride = LineSepStride;
                    return pos;
                }
            }
        }

        stride = 0;
        return -1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ResolveMatchedStride(ref byte start, int index)
    {
        var b = Unsafe.Add(ref start, (nuint)index);
        if (b is LineFeedByte or FormFeedByte)
            return AsciiNewLineStride;

        if (b == CarriageReturnByte)
            return Unsafe.Add(ref start, (nuint)(index + FirstLookaheadOffset)) == LineFeedByte ? CrLfStride : AsciiNewLineStride;

        return b == NelLeadByte ? NelStride : LineSepStride;
    }
}
