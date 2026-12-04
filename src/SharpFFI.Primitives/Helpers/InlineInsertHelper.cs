using System.ComponentModel;
using System.Runtime.CompilerServices;

#pragma warning disable CS1591

namespace SharpFFI.Primitives.Helpers;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class InlineInsertHelper
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void InsertOverlapping<TItem>(Span<TItem> work, int moveCount, scoped ReadOnlySpan<TItem> items, int offset)
    {
        var length = items.Length;

        // 1. items lies completely inside active tail [index .. count): shifting right moves items intact to offset + length.
        if (offset >= 0 && offset + length <= moveCount)
        {
            work[..moveCount].CopyTo(work[length..]);
            work.Slice(offset + length, length).CopyTo(work[..length]);
            return;
        }

        // 2. items starts before index (-length < offset < 0) and extends into work[0 .. inLen).
        if (offset < 0)
        {
            var extLen = -offset;
            var inLen = length - extLen;

            if (inLen <= moveCount)
            {
                work[..moveCount].CopyTo(work[length..]);
                work.Slice(length, inLen).CopyTo(work.Slice(extLen, inLen));
            }
            else
            {
                var tailPartLen = inLen - moveCount;
                work.Slice(moveCount, tailPartLen).CopyTo(work.Slice(extLen + moveCount, tailPartLen));
                work[..moveCount].CopyTo(work[length..]);
                work[length..].CopyTo(work.Slice(extLen, moveCount));
            }

            items[..extLen].CopyTo(work[..extLen]);
            return;
        }

        // 3. items starts in [index .. count] and extends into unused tail [count .. count + length).
        if (offset <= moveCount)
        {
            var sharedTailLen = moveCount - offset;
            if (sharedTailLen > 0)
                work.Slice(offset, sharedTailLen).CopyTo(work.Slice(offset + length, sharedTailLen));

            if (offset > 0)
                RotateLeft(work[..(offset + length)], offset);

            return;
        }

        // 4. items starts after count (moveCount < offset < moveCount + length) and extends beyond work.
        var insideWorkLen = moveCount + length - offset;
        work.Slice(offset, insideWorkLen).CopyTo(work.Slice(moveCount, insideWorkLen));
        RotateLeft(work[..(moveCount + insideWorkLen)], moveCount);
        work.Slice(insideWorkLen, moveCount).CopyTo(work[length..]);
        items[insideWorkLen..].CopyTo(work.Slice(insideWorkLen, length - insideWorkLen));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void RotateLeft<TItem>(Span<TItem> span, int pivot)
    {
        span[..pivot].Reverse();
        span[pivot..].Reverse();
        span.Reverse();
    }
}
