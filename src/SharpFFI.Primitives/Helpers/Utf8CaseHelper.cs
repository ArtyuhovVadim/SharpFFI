using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8CaseHelper
{
    private const int StackCharBufferLength = 256;
    private const int MaxCaseExpansionFactor = 3;
    private const char LowerILetter = 'i';
    private const char UpperILetter = 'I';

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLower(ReadOnlySpan<byte> source, Span<byte> destination, CultureInfo? culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var canUseAscii = char.ToLower(UpperILetter, culture) == LowerILetter;
        return ChangeCase(source, destination, culture, CaseMode.LowerCulture, toUpper: false, canUseAscii);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLowerInvariant(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCase(source, destination, CultureInfo.InvariantCulture, CaseMode.LowerInvariant, toUpper: false, canUseAscii: true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpper(ReadOnlySpan<byte> source, Span<byte> destination, CultureInfo? culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        var canUseAscii = char.ToUpper(LowerILetter, culture) == UpperILetter;
        return ChangeCase(source, destination, culture, CaseMode.UpperCulture, toUpper: true, canUseAscii);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpperInvariant(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCase(source, destination, CultureInfo.InvariantCulture, CaseMode.UpperInvariant, toUpper: true, canUseAscii: true);

#if NET11_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLowerOrdinal(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCase(source, destination, CultureInfo.InvariantCulture, CaseMode.LowerOrdinal, toUpper: false, canUseAscii: true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpperOrdinal(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCase(source, destination, CultureInfo.InvariantCulture, CaseMode.UpperOrdinal, toUpper: true, canUseAscii: true);
#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ChangeCase(
        ReadOnlySpan<byte> source,
        Span<byte> destination,
        CultureInfo culture,
        CaseMode mode,
        bool toUpper,
        bool canUseAscii)
    {
        if (source.IsEmpty)
            return 0;

        if (canUseAscii)
        {
            if (!source.Overlaps(destination, out var elementOffset))
            {
                if (destination.Length >= source.Length)
                {
                    var status = toUpper ? Ascii.ToUpper(source, destination, out var written) : Ascii.ToLower(source, destination, out written);
                    if (status == OperationStatus.Done)
                    {
                        return written;
                    }
                }
                else if (Ascii.IsValid(source))
                {
                    return -1;
                }
            }
            else if (Ascii.IsValid(source))
            {
                if (destination.Length < source.Length)
                {
                    return -1;
                }

                if (elementOffset != 0)
                {
                    source.CopyTo(destination);
                }

                if (toUpper)
                {
                    _ = Ascii.ToUpperInPlace(destination[..source.Length], out _);
                }
                else
                {
                    _ = Ascii.ToLowerInPlace(destination[..source.Length], out _);
                }

                return source.Length;
            }
        }

        return ChangeCaseUnicodeFallback(source, destination, culture, mode);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ChangeCaseUnicodeFallback(
        ReadOnlySpan<byte> source,
        Span<byte> destination,
        CultureInfo culture,
        CaseMode mode)
    {
        if (destination.IsEmpty || (ulong)(uint)destination.Length * 3 < (ulong)(uint)source.Length)
            return -1;

        char[]? rentedSrc = null;
        char[]? rentedDst = null;
        var stackSrc = source.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;
        var stackDst = source.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;

        try
        {
            var srcBuf = !stackSrc.IsEmpty ? stackSrc : rentedSrc = ArrayPool<char>.Shared.Rent(source.Length);
            _ = System.Text.Unicode.Utf8.ToUtf16(source, srcBuf, out _, out var charCount, replaceInvalidSequences: true);
            if (mode is not (CaseMode.LowerCulture or CaseMode.UpperCulture) && destination.Length < charCount)
            {
                return -1;
            }

            ReadOnlySpan<char> srcChars = srcBuf[..charCount];

            var maxDstChars = mode is CaseMode.LowerCulture or CaseMode.UpperCulture ? (int)Math.Min((long)charCount * MaxCaseExpansionFactor, destination.Length) : charCount;
            var dstBuf = !stackDst.IsEmpty ? stackDst : rentedDst = ArrayPool<char>.Shared.Rent(maxDstChars);

            var writtenChars = ChangeCharsCase(srcChars, dstBuf, culture, mode);
            if (writtenChars < 0 && dstBuf.Length < maxDstChars)
            {
                dstBuf = rentedDst = ArrayPool<char>.Shared.Rent(maxDstChars);
                writtenChars = ChangeCharsCase(srcChars, dstBuf, culture, mode);
            }

            if (writtenChars < 0 || destination.Length < writtenChars)
            {
                return -1;
            }

            ReadOnlySpan<char> casedChars = dstBuf[..writtenChars];
            if ((long)destination.Length < (long)writtenChars * 3)
            {
                if (writtenChars <= Utf8TranscodeHelper.MaxSinglePassChars)
                {
                    Span<byte> utf8Scratch = stackalloc byte[Utf8TranscodeHelper.MaxSinglePassUtf8ScratchBytes];
                    var scratchWritten = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch(casedChars, utf8Scratch);
                    if (scratchWritten > destination.Length)
                    {
                        return -1;
                    }

                    utf8Scratch[..scratchWritten].CopyTo(destination);
                    return scratchWritten;
                }

                if (Utf8TranscodeHelper.GetUtf8ByteCount(casedChars) > destination.Length)
                {
                    return -1;
                }
            }

            var utf8Status = System.Text.Unicode.Utf8.FromUtf16(casedChars, destination, out _, out var bytesWritten, replaceInvalidSequences: true);
            return utf8Status == OperationStatus.Done ? bytesWritten : -1;
        }
        finally
        {
            if (rentedSrc is not null)
                ArrayPool<char>.Shared.Return(rentedSrc);
            if (rentedDst is not null)
                ArrayPool<char>.Shared.Return(rentedDst);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ChangeCharsCase(ReadOnlySpan<char> srcChars, Span<char> dstBuf, CultureInfo culture, CaseMode mode) => mode switch
    {
        CaseMode.LowerInvariant => srcChars.ToLowerInvariant(dstBuf),
        CaseMode.UpperInvariant => srcChars.ToUpperInvariant(dstBuf),
        CaseMode.LowerCulture => srcChars.ToLower(dstBuf, culture),
        CaseMode.UpperCulture => srcChars.ToUpper(dstBuf, culture),
#if NET11_0_OR_GREATER
        CaseMode.LowerOrdinal => srcChars.ToLowerOrdinal(dstBuf),
        CaseMode.UpperOrdinal => srcChars.ToUpperOrdinal(dstBuf),
#endif
        _ => -1
    };

    private enum CaseMode : byte
    {
        LowerInvariant,
        UpperInvariant,
        LowerCulture,
        UpperCulture,
#if NET11_0_OR_GREATER
        LowerOrdinal,
        UpperOrdinal
#endif
    }
}
