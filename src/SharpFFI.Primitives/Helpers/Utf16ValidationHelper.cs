#if !NET11_0_OR_GREATER
using System.Buffers;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf16ValidationHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsValid(ReadOnlySpan<char> span)
    {
        var index = span.IndexOfAnyInRange('\uD800', '\uDFFF');
        return index < 0 || IsValidSurrogates(span[index..]);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool IsValidSurrogates(ReadOnlySpan<char> span)
    {
        while (!span.IsEmpty)
        {
            if (Rune.DecodeFromUtf16(span, out _, out var charsConsumed) != OperationStatus.Done)
                return false;

            span = span[charsConsumed..];
            var nextSurrogate = span.IndexOfAnyInRange('\uD800', '\uDFFF');
            if (nextSurrogate < 0)
                return true;

            span = span[nextSurrogate..];
        }

        return true;
    }
}
#endif
