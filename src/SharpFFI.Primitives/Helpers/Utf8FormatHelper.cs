using System.Buffers;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8FormatHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFormatToUtf16(ReadOnlySpan<byte> utf8Source, Span<char> destination, out int charsWritten)
    {
        if ((ulong)(uint)destination.Length * 3 >= (ulong)(uint)utf8Source.Length &&
            System.Text.Unicode.Utf8.ToUtf16(utf8Source, destination, out _, out charsWritten, replaceInvalidSequences: true) == OperationStatus.Done)
        {
            return true;
        }

        charsWritten = 0;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFormatToUtf8(ReadOnlySpan<char> utf16Source, Span<byte> utf8Destination, out int bytesWritten)
    {
        if (utf8Destination.Length >= utf16Source.Length && System.Text.Unicode.Utf8.FromUtf16(utf16Source, utf8Destination, out _, out bytesWritten, replaceInvalidSequences: true) == OperationStatus.Done)
            return true;

        bytesWritten = 0;
        return false;
    }
}
