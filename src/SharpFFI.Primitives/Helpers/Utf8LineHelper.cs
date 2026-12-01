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

    public static bool TryFindNextLineBreak(ReadOnlySpan<byte> span, out int index, out int stride)
    {
        ref var start = ref MemoryMarshal.GetReference(span);
        var length = span.Length;
        var pos = 0;

        if (Vector512.IsHardwareAccelerated && length >= Vector512<byte>.Count + MaxLookaheadBytes)
        {
            var lfVec = Vector512.Create(LineFeedByte);
            var crVec = Vector512.Create(CarriageReturnByte);
            var ffVec = Vector512.Create(FormFeedByte);
            var c2Vec = Vector512.Create(NelLeadByte);
            var e2Vec = Vector512.Create(LineSepLeadByte);

            var maxVecPos = length - (Vector512<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector512.LoadUnsafe(ref start, (nuint)pos);
                var asciiMatch = Vector512.Equals(v0, lfVec) | Vector512.Equals(v0, crVec) | Vector512.Equals(v0, ffVec);
                var unicodeLead = Vector512.Equals(v0, c2Vec) | Vector512.Equals(v0, e2Vec);

                if ((asciiMatch | unicodeLead) == Vector512<byte>.Zero)
                {
                    pos += Vector512<byte>.Count;
                    continue;
                }

                var finalMatch = asciiMatch;
                if (unicodeLead != Vector512<byte>.Zero)
                {
                    var v1 = Vector512.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var v2 = Vector512.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));

                    var nelMatch = Vector512.Equals(v0, c2Vec) & Vector512.Equals(v1, Vector512.Create(NelTrailByte));
                    var lsPsMatch = Vector512.Equals(v0, e2Vec)
                        & Vector512.Equals(v1, Vector512.Create(LineSepMidByte))
                        & (Vector512.Equals(v2, Vector512.Create(LineSepTrailByte)) | Vector512.Equals(v2, Vector512.Create(ParaSepTrailByte)));

                    finalMatch |= nelMatch | lsPsMatch;
                }

                var mask = finalMatch.ExtractMostSignificantBits();
                if (mask == 0)
                {
                    pos += Vector512<byte>.Count;
                    continue;
                }

                index = pos + BitOperations.TrailingZeroCount(mask);
                stride = ResolveMatchedStride(ref start, index);
                return true;
            }
        }

        if (Vector256.IsHardwareAccelerated && pos <= length - (Vector256<byte>.Count + MaxLookaheadBytes))
        {
            var lfVec = Vector256.Create(LineFeedByte);
            var crVec = Vector256.Create(CarriageReturnByte);
            var ffVec = Vector256.Create(FormFeedByte);
            var c2Vec = Vector256.Create(NelLeadByte);
            var e2Vec = Vector256.Create(LineSepLeadByte);

            var maxVecPos = length - (Vector256<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector256.LoadUnsafe(ref start, (nuint)pos);
                var asciiMatch = Vector256.Equals(v0, lfVec) | Vector256.Equals(v0, crVec) | Vector256.Equals(v0, ffVec);
                var unicodeLead = Vector256.Equals(v0, c2Vec) | Vector256.Equals(v0, e2Vec);

                if ((asciiMatch | unicodeLead) == Vector256<byte>.Zero)
                {
                    pos += Vector256<byte>.Count;
                    continue;
                }

                var finalMatch = asciiMatch;
                if (unicodeLead != Vector256<byte>.Zero)
                {
                    var v1 = Vector256.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var v2 = Vector256.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));

                    var nelMatch = Vector256.Equals(v0, c2Vec) & Vector256.Equals(v1, Vector256.Create(NelTrailByte));
                    var lsPsMatch = Vector256.Equals(v0, e2Vec)
                        & Vector256.Equals(v1, Vector256.Create(LineSepMidByte))
                        & (Vector256.Equals(v2, Vector256.Create(LineSepTrailByte)) | Vector256.Equals(v2, Vector256.Create(ParaSepTrailByte)));

                    finalMatch |= nelMatch | lsPsMatch;
                }

                var mask = finalMatch.ExtractMostSignificantBits();
                if (mask == 0)
                {
                    pos += Vector256<byte>.Count;
                    continue;
                }

                index = pos + BitOperations.TrailingZeroCount(mask);
                stride = ResolveMatchedStride(ref start, index);
                return true;
            }
        }

        if (Vector128.IsHardwareAccelerated && pos <= length - (Vector128<byte>.Count + MaxLookaheadBytes))
        {
            var lfVec = Vector128.Create(LineFeedByte);
            var crVec = Vector128.Create(CarriageReturnByte);
            var ffVec = Vector128.Create(FormFeedByte);
            var c2Vec = Vector128.Create(NelLeadByte);
            var e2Vec = Vector128.Create(LineSepLeadByte);

            var maxVecPos = length - (Vector128<byte>.Count + MaxLookaheadBytes);
            while (pos <= maxVecPos)
            {
                var v0 = Vector128.LoadUnsafe(ref start, (nuint)pos);
                var asciiMatch = Vector128.Equals(v0, lfVec) | Vector128.Equals(v0, crVec) | Vector128.Equals(v0, ffVec);
                var unicodeLead = Vector128.Equals(v0, c2Vec) | Vector128.Equals(v0, e2Vec);

                if ((asciiMatch | unicodeLead) == Vector128<byte>.Zero)
                {
                    pos += Vector128<byte>.Count;
                    continue;
                }

                var finalMatch = asciiMatch;
                if (unicodeLead != Vector128<byte>.Zero)
                {
                    var v1 = Vector128.LoadUnsafe(ref start, (nuint)(pos + FirstLookaheadOffset));
                    var v2 = Vector128.LoadUnsafe(ref start, (nuint)(pos + SecondLookaheadOffset));

                    var nelMatch = Vector128.Equals(v0, c2Vec) & Vector128.Equals(v1, Vector128.Create(NelTrailByte));
                    var lsPsMatch = Vector128.Equals(v0, e2Vec)
                        & Vector128.Equals(v1, Vector128.Create(LineSepMidByte))
                        & (Vector128.Equals(v2, Vector128.Create(LineSepTrailByte)) | Vector128.Equals(v2, Vector128.Create(ParaSepTrailByte)));

                    finalMatch |= nelMatch | lsPsMatch;
                }

                var mask = finalMatch.ExtractMostSignificantBits();
                if (mask == 0)
                {
                    pos += Vector128<byte>.Count;
                    continue;
                }

                index = pos + BitOperations.TrailingZeroCount(mask);
                stride = ResolveMatchedStride(ref start, index);
                return true;
            }
        }

        for (; pos < length; pos++)
        {
            var b = Unsafe.Add(ref start, (nuint)pos);
            if (b <= CarriageReturnByte)
            {
                if (b is LineFeedByte or FormFeedByte)
                {
                    index = pos;
                    stride = AsciiNewLineStride;
                    return true;
                }

                if (b == CarriageReturnByte)
                {
                    index = pos;
                    stride = pos + FirstLookaheadOffset < length && Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == LineFeedByte
                        ? CrLfStride
                        : AsciiNewLineStride;
                    return true;
                }
            }
            else if (b == NelLeadByte)
            {
                if (pos + FirstLookaheadOffset < length && Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == NelTrailByte)
                {
                    index = pos;
                    stride = NelStride;
                    return true;
                }
            }
            else if (b == LineSepLeadByte)
            {
                if (pos + SecondLookaheadOffset < length &&
                    Unsafe.Add(ref start, (nuint)(pos + FirstLookaheadOffset)) == LineSepMidByte &&
                    Unsafe.Add(ref start, (nuint)(pos + SecondLookaheadOffset)) is LineSepTrailByte or ParaSepTrailByte)
                {
                    index = pos;
                    stride = LineSepStride;
                    return true;
                }
            }
        }

        index = -1;
        stride = 0;
        return false;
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
