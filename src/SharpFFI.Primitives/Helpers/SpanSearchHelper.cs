using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Helpers;

internal static class SpanSearchHelper
{
    /// <summary>
    /// Workaround for .NET 10/11 <see cref="MemoryExtensions.LastIndexOf{T}(ReadOnlySpan{T}, ReadOnlySpan{T}, IEqualityComparer{T}?)"/>
    /// ignoring custom <paramref name="comparer"/> when <typeparamref name="T"/> is a 1- or 2-byte bitwise-equatable primitive.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LastIndexOf<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> value, IEqualityComparer<T>? comparer) => comparer is null || ReferenceEquals(comparer, EqualityComparer<T>.Default) ? span.LastIndexOf(value) : LastIndexOfCustomComparer(span, value, comparer);

    private static int LastIndexOfCustomComparer<T>(ReadOnlySpan<T> span, ReadOnlySpan<T> value, IEqualityComparer<T> comparer)
    {
        if (value.IsEmpty)
        {
            return span.Length;
        }

        if (value.Length > span.Length)
        {
            return -1;
        }

        var head = value[0];
        var tail = value[1..];
        var searchLength = span.Length - tail.Length;

        while (searchLength > 0)
        {
            var index = span[..searchLength].LastIndexOf(head, comparer);
            if (index < 0)
            {
                return -1;
            }

            if (span.Slice(index + 1, tail.Length).SequenceEqual(tail, comparer))
            {
                return index;
            }

            searchLength = index;
        }

        return -1;
    }
}
