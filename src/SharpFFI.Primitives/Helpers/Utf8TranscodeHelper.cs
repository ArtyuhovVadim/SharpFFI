using System.Buffers;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8TranscodeHelper
{
    public const int MaxSinglePassChars = 256;
    public const int MaxSinglePassUtf8ScratchBytes = MaxSinglePassChars * 3;
    public const int MaxSinglePassUtf8Bytes = 256;

    private const int ScratchByteBufferLength = 512;
    private const int ScratchCharBufferLength = 256;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TranscodeUtf16ToUtf8Scratch(ReadOnlySpan<char> source, Span<byte> scratch)
    {
        Debug.Assert(!source.IsEmpty && scratch.Length >= source.Length * 3);
        var likelyAscii = source.Length switch
        {
            >= 4 => (Unsafe.ReadUnaligned<ulong>(ref Unsafe.As<char, byte>(ref MemoryMarshal.GetReference(source))) & 0xFF80_FF80_FF80_FF80UL) == 0,
            _ => (source[0] | source[^1]) <= 0x7F
        };

        if (likelyAscii)
        {
            if (Ascii.FromUtf16(source, scratch, out var asciiWritten) == OperationStatus.Done)
            {
                return asciiWritten;
            }

            _ = System.Text.Unicode.Utf8.FromUtf16(
                source[asciiWritten..],
                scratch[asciiWritten..],
                out _,
                out var tailWritten,
                replaceInvalidSequences: true);
            return asciiWritten + tailWritten;
        }

        _ = System.Text.Unicode.Utf8.FromUtf16(source, scratch, out _, out var bytesWritten, replaceInvalidSequences: true);
        return bytesWritten;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TranscodeUtf8ToUtf16Scratch(ReadOnlySpan<byte> utf8Source, Span<char> scratch)
    {
        Debug.Assert(!utf8Source.IsEmpty && scratch.Length >= utf8Source.Length);
        var likelyAscii = utf8Source.Length switch
        {
            >= 4 => (Unsafe.ReadUnaligned<uint>(ref MemoryMarshal.GetReference(utf8Source)) & 0x8080_8080u) == 0,
            _ => (utf8Source[0] | utf8Source[^1]) <= 0x7F
        };

        if (likelyAscii)
        {
            if (Ascii.ToUtf16(utf8Source, scratch, out var asciiWritten) == OperationStatus.Done)
            {
                return asciiWritten;
            }

            _ = System.Text.Unicode.Utf8.ToUtf16(
                utf8Source[asciiWritten..],
                scratch[asciiWritten..],
                out _,
                out var tailWritten,
                replaceInvalidSequences: true);
            return asciiWritten + tailWritten;
        }

        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Source, scratch, out _, out var charsWritten, replaceInvalidSequences: true);
        return charsWritten;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetUtf8ByteCount(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return 0;

        if (Ascii.IsValid(value))
            return value.Length;

        return GetNonAsciiUtf8ByteCount(value);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetUtf16CharCount(ReadOnlySpan<byte> utf8Value)
    {
        if (utf8Value.IsEmpty)
            return 0;

        if (Ascii.IsValid(utf8Value))
            return utf8Value.Length;

        return GetNonAsciiUtf16CharCount(utf8Value);
    }

    private static int GetNonAsciiUtf8ByteCount(ReadOnlySpan<char> value)
    {
#if NET11_0_OR_GREATER
        var invalidIndex = System.Text.Unicode.Utf16.IndexOfInvalidSubsequence(value);
        if (invalidIndex < 0)
            return Encoding.UTF8.GetByteCount(value);

        var validPrefixBytes = invalidIndex > 0 ? Encoding.UTF8.GetByteCount(value[..invalidIndex]) : 0;
        return checked(validPrefixBytes + CountUtf8BytesWithReplacement(value[invalidIndex..]));
#else
        if (value.Length <= MaxSinglePassChars)
        {
            Span<byte> scratch = stackalloc byte[MaxSinglePassUtf8ScratchBytes];
            _ = System.Text.Unicode.Utf8.FromUtf16(value, scratch, out _, out var bytesWritten, replaceInvalidSequences: true);
            return bytesWritten;
        }

        return Utf16ValidationHelper.IsValid(value) ? Encoding.UTF8.GetByteCount(value) : CountUtf8BytesWithReplacement(value);
#endif
    }

    private static int GetNonAsciiUtf16CharCount(ReadOnlySpan<byte> utf8Value)
    {
#if NET11_0_OR_GREATER
        var invalidIndex = System.Text.Unicode.Utf8.IndexOfInvalidSubsequence(utf8Value);
        if (invalidIndex < 0)
            return Encoding.UTF8.GetCharCount(utf8Value);

        var validPrefixChars = invalidIndex > 0 ? Encoding.UTF8.GetCharCount(utf8Value[..invalidIndex]) : 0;
        return checked(validPrefixChars + CountUtf16CharsWithReplacement(utf8Value[invalidIndex..]));
#else
        return System.Text.Unicode.Utf8.IsValid(utf8Value) ? Encoding.UTF8.GetCharCount(utf8Value) : CountUtf16CharsWithReplacement(utf8Value);
#endif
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
