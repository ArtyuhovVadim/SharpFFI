using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Helpers;

internal static class IndexRangeHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nuint GetCheckedOffset(this Index index, nuint length)
    {
        var offset = index.IsFromEnd ? length - (nuint)(uint)index.Value : (nuint)(uint)index.Value;
        if (offset >= length)
            ThrowIndexOutOfRange();

        return offset;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetCheckedOffset(this Index index, int length)
    {
        var offset = index.GetOffset(length);
        if ((uint)offset >= (uint)length)
            ThrowIndexOutOfRange();

        return offset;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (nuint Offset, nuint Length) GetCheckedOffsetAndLength(this Range range, nuint length)
    {
        var startIndex = range.Start;
        var start = startIndex.IsFromEnd ? length - (nuint)(uint)startIndex.Value : (nuint)(uint)startIndex.Value;
        var endIndex = range.End;
        var end = endIndex.IsFromEnd ? length - (nuint)(uint)endIndex.Value : (nuint)(uint)endIndex.Value;
        if (start > end || end > length)
            ThrowRangeOutOfRange();

        return (start, end - start);
    }

    [DoesNotReturn]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index was outside the bounds of the sequence.");

    [DoesNotReturn]
    private static void ThrowRangeOutOfRange() => throw new ArgumentOutOfRangeException("range", "Specified range was outside the bounds of the sequence.");
}
