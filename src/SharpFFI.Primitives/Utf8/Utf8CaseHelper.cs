using System.Buffers;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

internal static class Utf8CaseHelper
{
    private const int StackBufferLength = 256;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLower(ReadOnlySpan<byte> source, Span<byte> destination, CultureInfo? culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        return ChangeCaseCore(source, destination, culture, toUpper: false, invariant: false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLowerInvariant(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCaseCore(source, destination, CultureInfo.InvariantCulture, toUpper: false, invariant: true);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpper(ReadOnlySpan<byte> source, Span<byte> destination, CultureInfo? culture)
    {
        ArgumentNullException.ThrowIfNull(culture);
        return ChangeCaseCore(source, destination, culture, toUpper: true, invariant: false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpperInvariant(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCaseCore(source, destination, CultureInfo.InvariantCulture, toUpper: true, invariant: true);

#if NET11_0_OR_GREATER
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToLowerOrdinal(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCaseOrdinalCore(source, destination, toUpper: false);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int ToUpperOrdinal(ReadOnlySpan<byte> source, Span<byte> destination) => ChangeCaseOrdinalCore(source, destination, toUpper: true);

    private static int ChangeCaseOrdinalCore(ReadOnlySpan<byte> source, Span<byte> destination, bool toUpper)
    {
        if (source.IsEmpty)
            return 0;

        if (Ascii.IsValid(source))
        {
            if (destination.Length < source.Length)
                return -1;

            if (source.Overlaps(destination, out var elementOffset))
            {
                if (elementOffset != 0)
                    source.CopyTo(destination);

                if (toUpper)
                    _ = Ascii.ToUpperInPlace(destination[..source.Length], out _);
                else
                    _ = Ascii.ToLowerInPlace(destination[..source.Length], out _);

                return source.Length;
            }

            var status = toUpper
                ? Ascii.ToUpper(source, destination, out var written)
                : Ascii.ToLower(source, destination, out written);
            return status == OperationStatus.Done ? written : -1;
        }

        char[]? rentedSrc = null;
        char[]? rentedDst = null;
        var stackSrc = source.Length <= StackBufferLength ? stackalloc char[StackBufferLength] : default;
        var stackDst = source.Length <= StackBufferLength ? stackalloc char[StackBufferLength] : default;

        try
        {
            var srcBuf = source.Length <= StackBufferLength ? stackSrc : (rentedSrc = ArrayPool<char>.Shared.Rent(source.Length));
            var charCount = Encoding.UTF8.GetChars(source, srcBuf);
            var srcChars = srcBuf[..charCount];
            var dstBuf = !stackDst.IsEmpty ? stackDst : (rentedDst = ArrayPool<char>.Shared.Rent(charCount));
            var dstChars = dstBuf[..charCount];

            var writtenChars = toUpper
                ? srcChars.ToUpperOrdinal(dstChars)
                : srcChars.ToLowerOrdinal(dstChars);
            if (writtenChars < 0)
                return -1;

            return Encoding.UTF8.TryGetBytes(dstChars[..writtenChars], destination, out var bytesWritten) ? bytesWritten : -1;
        }
        finally
        {
            if (rentedSrc is not null)
                ArrayPool<char>.Shared.Return(rentedSrc);
            if (rentedDst is not null)
                ArrayPool<char>.Shared.Return(rentedDst);
        }
    }
#endif

    private static int ChangeCaseCore(
        ReadOnlySpan<byte> source,
        Span<byte> destination,
        CultureInfo culture,
        bool toUpper,
        bool invariant)
    {
        if (source.IsEmpty)
            return 0;

        var canUseAsciiFastPath = invariant ||
            (Rune.ToUpper(new Rune('i'), culture) == new Rune('I') &&
             Rune.ToLower(new Rune('I'), culture) == new Rune('i'));

        if (canUseAsciiFastPath && Ascii.IsValid(source))
        {
            if (destination.Length < source.Length)
                return -1;

            if (source.Overlaps(destination, out var elementOffset))
            {
                if (elementOffset != 0)
                    source.CopyTo(destination);

                if (toUpper)
                    _ = Ascii.ToUpperInPlace(destination[..source.Length], out _);
                else
                    _ = Ascii.ToLowerInPlace(destination[..source.Length], out _);

                return source.Length;
            }

            var status = toUpper
                ? Ascii.ToUpper(source, destination, out var written)
                : Ascii.ToLower(source, destination, out written);
            return status == OperationStatus.Done ? written : -1;
        }

        byte[]? rented = null;
        scoped var input = source;
        var stackCopy = source.Overlaps(destination) && source.Length <= StackBufferLength
            ? stackalloc byte[StackBufferLength]
            : default;

        if (source.Overlaps(destination))
        {
            var copySlice = !stackCopy.IsEmpty
                ? stackCopy[..source.Length]
                : (rented = ArrayPool<byte>.Shared.Rent(source.Length)).AsSpan(0, source.Length);
            source.CopyTo(copySlice);
            input = copySlice;
        }

        try
        {
            var remaining = input;
            var totalWritten = 0;

            while (!remaining.IsEmpty)
            {
                var status = Rune.DecodeFromUtf8(remaining, out var rune, out var consumed);
                if (status == OperationStatus.Done)
                {
                    var converted = invariant
                        ? (toUpper ? Rune.ToUpperInvariant(rune) : Rune.ToLowerInvariant(rune))
                        : (toUpper ? Rune.ToUpper(rune, culture) : Rune.ToLower(rune, culture));

                    if (!converted.TryEncodeToUtf8(destination[totalWritten..], out var encoded))
                        return -1;

                    totalWritten += encoded;
                }
                else
                {
                    if (!remaining[..consumed].TryCopyTo(destination[totalWritten..]))
                        return -1;

                    totalWritten += consumed;
                }

                remaining = remaining[consumed..];
            }

            return totalWritten;
        }
        finally
        {
            if (rented is not null)
                ArrayPool<byte>.Shared.Return(rented);
        }
    }
}
