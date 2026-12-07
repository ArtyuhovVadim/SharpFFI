using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8TranscodeHelper
{
    private const int ScratchByteBufferLength = 256;
    private const int ScratchCharBufferLength = 128;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetUtf8ByteCount(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return 0;

#if NET11_0_OR_GREATER
        var isValid = System.Text.Unicode.Utf16.IsValid(value);
#else
        var isValid = Utf16ValidationHelper.IsValid(value);
#endif
        return isValid ? Encoding.UTF8.GetByteCount(value) : CountUtf8BytesWithReplacement(value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetUtf16CharCount(ReadOnlySpan<byte> utf8Value)
    {
        if (utf8Value.IsEmpty)
            return 0;

        return System.Text.Unicode.Utf8.IsValid(utf8Value)
            ? Encoding.UTF8.GetCharCount(utf8Value)
            : CountUtf16CharsWithReplacement(utf8Value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CountUtf8BytesWithReplacement(ReadOnlySpan<char> value)
    {
        Span<byte> scratch = stackalloc byte[ScratchByteBufferLength];
        var total = 0;

        while (!value.IsEmpty)
        {
            _ = System.Text.Unicode.Utf8.FromUtf16(value, scratch, out var charsRead, out var bytesWritten, replaceInvalidSequences: true);
            total = checked(total + bytesWritten);
            value = value[charsRead..];
        }

        return total;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CountUtf16CharsWithReplacement(ReadOnlySpan<byte> utf8Value)
    {
        Span<char> scratch = stackalloc char[ScratchCharBufferLength];
        var total = 0;

        while (!utf8Value.IsEmpty)
        {
            _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, scratch, out var bytesRead, out var charsWritten, replaceInvalidSequences: true);
            total = checked(total + charsWritten);
            utf8Value = utf8Value[bytesRead..];
        }

        return total;
    }
}
