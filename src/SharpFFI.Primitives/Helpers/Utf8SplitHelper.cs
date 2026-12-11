using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8SplitHelper
{
    private const byte AsciiUpperBound = 0x80;
    private const byte Latin1LeadByte = 0xC2;
    private const int AsciiUtf8Length = 1;
    private const int TwoByteUtf8Length = 2;
    private const int ThreeByteUtf8Length = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Split(ReadOnlySpan<byte> source, Span<Range> destination, byte separator, StringSplitOptions options) => SplitCore(source, destination, SplitMode.SingleByte, separator, default, options);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Split(ReadOnlySpan<byte> source, Span<Range> destination, scoped ReadOnlySpan<byte> separator, StringSplitOptions options) => separator.Length switch
    {
        0 => SplitCore(source, destination, SplitMode.None, 0, default, options),
        1 => SplitCore(source, destination, SplitMode.SingleByte, separator[0], default, options),
        _ => SplitCore(source, destination, SplitMode.Sequence, 0, separator, options)
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int SplitAny(ReadOnlySpan<byte> source, Span<Range> destination, scoped ReadOnlySpan<byte> separators, StringSplitOptions options) => separators.Length switch
    {
        0 => SplitCore(source, destination, SplitMode.WhiteSpace, 0, default, options),
        1 => SplitCore(source, destination, SplitMode.SingleByte, separators[0], default, options),
        _ => SplitCore(source, destination, SplitMode.AnyByte, 0, separators, options)
    };

    private static bool TryFindNextSeparator(
        ReadOnlySpan<byte> slice,
        SplitMode mode,
        byte singleSeparator,
        scoped ReadOnlySpan<byte> separators,
        out int sepIndex,
        out int sepLength)
    {
        switch (mode)
        {
            case SplitMode.SingleByte:
                sepIndex = slice.IndexOf(singleSeparator);
                sepLength = AsciiUtf8Length;
                return sepIndex >= 0;

            case SplitMode.Sequence:
                sepIndex = slice.IndexOf(separators);
                sepLength = separators.Length;
                return sepIndex >= 0;

            case SplitMode.AnyByte:
                sepIndex = slice.IndexOfAny(separators);
                sepLength = AsciiUtf8Length;
                return sepIndex >= 0;

            case SplitMode.WhiteSpace:
                sepIndex = Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace(slice);
                if (sepIndex < 0)
                {
                    sepLength = 0;
                    return false;
                }

                var lead = slice[sepIndex];
                sepLength = lead switch
                {
                    < AsciiUpperBound => AsciiUtf8Length,
                    Latin1LeadByte => TwoByteUtf8Length,
                    _ => ThreeByteUtf8Length
                };
                return true;

            default:
                sepIndex = -1;
                sepLength = 0;
                return false;
        }
    }

    private static int SplitCore(
        ReadOnlySpan<byte> source,
        Span<Range> destination,
        SplitMode mode,
        byte singleSeparator,
        scoped ReadOnlySpan<byte> separators,
        StringSplitOptions options)
    {
        if ((options & ~(StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)) != 0)
            throw new ArgumentException("Invalid StringSplitOptions value.", nameof(options));

        if (destination.IsEmpty)
            return 0;

        var trim = (options & StringSplitOptions.TrimEntries) != 0;
        var removeEmpty = (options & StringSplitOptions.RemoveEmptyEntries) != 0;
        var count = 0;
        var pos = 0;

        while (true)
        {
            if (count == destination.Length - 1 && !removeEmpty)
            {
                destination[count++] = trim ? Utf8WhiteSpaceHelper.TrimRange(source, pos, source.Length) : pos..source.Length;
                return count;
            }

            if (!TryFindNextSeparator(source[pos..], mode, singleSeparator, separators, out var relSepIndex, out var sepLength))
            {
                var lastRange = trim ? Utf8WhiteSpaceHelper.TrimRange(source, pos, source.Length) : pos..source.Length;
                if (!removeEmpty || lastRange.End.Value > lastRange.Start.Value)
                {
                    destination[count++] = lastRange;
                }

                return count;
            }

            var segEnd = pos + relSepIndex;
            var candidate = trim ? Utf8WhiteSpaceHelper.TrimRange(source, pos, segEnd) : pos..segEnd;

            if (removeEmpty && candidate.End.Value == candidate.Start.Value)
            {
                pos = segEnd + sepLength;
                continue;
            }

            if (count == destination.Length - 1)
            {
                destination[count++] = trim ? Utf8WhiteSpaceHelper.TrimRange(source, pos, source.Length) : pos..source.Length;
                return count;
            }

            destination[count++] = candidate;
            pos = segEnd + sepLength;
        }
    }

    private enum SplitMode : byte
    {
        None,
        SingleByte,
        Sequence,
        AnyByte,
        WhiteSpace
    }
}
