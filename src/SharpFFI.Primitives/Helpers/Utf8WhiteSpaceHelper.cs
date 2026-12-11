using System.Buffers;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8WhiteSpaceHelper
{
    private const byte AsciiUpperBound = 0x80;
    private const byte SpaceByte = (byte)' ';
    private const byte HorizontalTabByte = (byte)'\t';
    private const byte CarriageReturnByte = (byte)'\r';
    private const byte PrintableAsciiFirstByte = (byte)'!';
    private const byte PrintableAsciiLastByte = (byte)'~';
    private const uint PrintableAsciiRange = PrintableAsciiLastByte - PrintableAsciiFirstByte;

    private const byte Latin1LeadByte = 0xC2;
    private const byte OghamLeadByte = 0xE1;
    private const byte GeneralPunctuationLeadByte = 0xE2;
    private const byte CjkSymbolsLeadByte = 0xE3;

    private static readonly SearchValues<byte> AsciiWhiteSpace = SearchValues.Create(" \t\n\v\f\r"u8);

    private static readonly SearchValues<byte> WhiteSpaceLeadBytes = SearchValues.Create(
        SpaceByte, (byte)'\t', (byte)'\n', (byte)'\v', (byte)'\f', (byte)'\r',
        Latin1LeadByte, OghamLeadByte, GeneralPunctuationLeadByte, CjkSymbolsLeadByte);

    public static int IndexOfAnyWhiteSpace(ReadOnlySpan<byte> span)
    {
        var offset = 0;
        while (offset < span.Length)
        {
            var rel = span[offset..].IndexOfAny(WhiteSpaceLeadBytes);
            if (rel < 0)
            {
                return -1;
            }

            var idx = offset + rel;
            if (span[idx] < AsciiUpperBound)
            {
                return idx;
            }

            if (Rune.DecodeFromUtf8(span[idx..], out var rune, out var consumed) == OperationStatus.Done && Rune.IsWhiteSpace(rune))
            {
                return idx;
            }

            offset = idx + consumed;
        }

        return -1;
    }

#if NET11_0_OR_GREATER
    public static int LastIndexOfAnyWhiteSpace(ReadOnlySpan<byte> span)
    {
        var end = span.Length;
        while (end > 0)
        {
            var idx = span[..end].LastIndexOfAny(WhiteSpaceLeadBytes);
            if (idx < 0)
            {
                return -1;
            }

            if (span[idx] < AsciiUpperBound)
            {
                return idx;
            }

            if (Rune.DecodeFromUtf8(span[idx..], out var rune, out _) == OperationStatus.Done && Rune.IsWhiteSpace(rune))
            {
                return idx;
            }

            end = idx;
        }

        return -1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LastIndexOfAnyExceptWhiteSpace(ReadOnlySpan<byte> span) => FindLastNonWhiteSpace(span, out _);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsAnyWhiteSpace(ReadOnlySpan<byte> span) => IndexOfAnyWhiteSpace(span) >= 0;
#endif

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsWhiteSpace(ReadOnlySpan<byte> span) => IndexOfAnyExceptWhiteSpace(span) < 0;

    public static int IndexOfAnyExceptWhiteSpace(ReadOnlySpan<byte> span)
    {
        var idx = span.IndexOfAnyExcept(AsciiWhiteSpace);
        if (idx < 0)
            return -1;

        if (span[idx] < AsciiUpperBound)
            return idx;

        while (idx < span.Length)
        {
            var b = span[idx];
            if (b < AsciiUpperBound)
            {
                if (b != SpaceByte && (uint)(b - HorizontalTabByte) > CarriageReturnByte - HorizontalTabByte)
                {
                    return idx;
                }

                idx++;
            }
            else
            {
                if (Rune.DecodeFromUtf8(span[idx..], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
                {
                    return idx;
                }

                idx += consumed;
            }
        }

        return -1;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<byte> TrimStart(ReadOnlySpan<byte> span)
    {
        var len = span.Length;
        if (len == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var first = baseRef;
        if (IsPrintableAsciiNonWhiteSpace(first))
            return span;

        if (first == SpaceByte)
        {
            if (len == 1)
            {
                return default;
            }

            if (IsPrintableAsciiNonWhiteSpace(Unsafe.Add(ref baseRef, 1)))
            {
                return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref baseRef, 1), len - 1);
            }
        }

        return TrimStartSlow(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<byte> TrimStart(Span<byte> span)
    {
        var len = span.Length;
        if (len == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var first = baseRef;
        if (IsPrintableAsciiNonWhiteSpace(first))
            return span;

        if (first == SpaceByte)
        {
            if (len == 1)
            {
                return default;
            }

            if (IsPrintableAsciiNonWhiteSpace(Unsafe.Add(ref baseRef, 1)))
            {
                return MemoryMarshal.CreateSpan(ref Unsafe.Add(ref baseRef, 1), len - 1);
            }
        }

        var start = IndexOfAnyExceptWhiteSpace(span);
        return start < 0 ? default : span[start..];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<byte> TrimEnd(ReadOnlySpan<byte> span)
    {
        var len = span.Length;
        if (len == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var last = Unsafe.Add(ref baseRef, (nuint)(len - 1));
        if (IsPrintableAsciiNonWhiteSpace(last))
            return span;

        if (last == SpaceByte)
        {
            if (len == 1)
            {
                return default;
            }

            if (IsPrintableAsciiNonWhiteSpace(Unsafe.Add(ref baseRef, (nuint)(len - 2))))
            {
                return MemoryMarshal.CreateReadOnlySpan(ref baseRef, len - 1);
            }
        }

        return TrimEndSlow(span);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<byte> TrimEnd(Span<byte> span)
    {
        var len = span.Length;
        if (len == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var last = Unsafe.Add(ref baseRef, (nuint)(len - 1));
        if (IsPrintableAsciiNonWhiteSpace(last))
            return span;

        if (last == SpaceByte)
        {
            if (len == 1)
            {
                return default;
            }

            if (IsPrintableAsciiNonWhiteSpace(Unsafe.Add(ref baseRef, (nuint)(len - 2))))
            {
                return MemoryMarshal.CreateSpan(ref baseRef, len - 1);
            }
        }

        _ = FindLastNonWhiteSpace(span, out var trimmedLen);
        return span[..trimmedLen];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<byte> Trim(ReadOnlySpan<byte> span)
    {
        var end = span.Length;
        if (end == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var start = 0;
        var first = baseRef;
        if (first == SpaceByte)
        {
            if (end == 1)
            {
                return default;
            }

            start = 1;
            first = Unsafe.Add(ref baseRef, 1);
        }

        var last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        if (last == SpaceByte)
        {
            end--;
            if (start >= end)
            {
                return default;
            }

            last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        }

        var startClean = IsPrintableAsciiNonWhiteSpace(first);
        var endClean = IsPrintableAsciiNonWhiteSpace(last);
        if (startClean && endClean)
            return MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref baseRef, (nuint)start), end - start);

        return TrimSlow(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref baseRef, (nuint)start), end - start), startClean, endClean);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<byte> Trim(Span<byte> span)
    {
        var end = span.Length;
        if (end == 0)
            return span;

        ref var baseRef = ref MemoryMarshal.GetReference(span);
        var start = 0;
        var first = baseRef;
        if (first == SpaceByte)
        {
            if (end == 1)
            {
                return default;
            }

            start = 1;
            first = Unsafe.Add(ref baseRef, 1);
        }

        var last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        if (last == SpaceByte)
        {
            end--;
            if (start >= end)
            {
                return default;
            }

            last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        }

        var startClean = IsPrintableAsciiNonWhiteSpace(first);
        var endClean = IsPrintableAsciiNonWhiteSpace(last);
        var subSpan = MemoryMarshal.CreateSpan(ref Unsafe.Add(ref baseRef, (nuint)start), end - start);
        if (startClean && endClean)
            return subSpan;

        var relStart = startClean ? 0 : IndexOfAnyExceptWhiteSpace(subSpan);
        if (relStart < 0)
            return default;

        var sliced = subSpan[relStart..];
        if (endClean)
            return sliced;

        _ = FindLastNonWhiteSpace(sliced, out var len);
        return sliced[..len];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Range TrimRange(ReadOnlySpan<byte> source, int start, int end)
    {
        if ((uint)end > (uint)source.Length || (uint)start > (uint)end)
            ThrowArgumentOutOfRange();

        if (start == end)
            return start..end;

        ref var baseRef = ref MemoryMarshal.GetReference(source);
        var first = Unsafe.Add(ref baseRef, (nuint)start);
        if (first == SpaceByte)
        {
            start++;
            if (start == end)
            {
                return end..end;
            }

            first = Unsafe.Add(ref baseRef, (nuint)start);
        }

        var last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        if (last == SpaceByte)
        {
            end--;
            if (start == end)
            {
                return end..end;
            }

            last = Unsafe.Add(ref baseRef, (nuint)(end - 1));
        }

        if (IsPrintableAsciiNonWhiteSpace(first) && IsPrintableAsciiNonWhiteSpace(last))
            return start..end;

        return TrimRangeSlow(ref baseRef, start, end);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static ReadOnlySpan<byte> TrimStartSlow(ReadOnlySpan<byte> span)
    {
        var start = IndexOfAnyExceptWhiteSpace(span);
        return start < 0 ? default : span[start..];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static ReadOnlySpan<byte> TrimEndSlow(ReadOnlySpan<byte> span)
    {
        _ = FindLastNonWhiteSpace(span, out var len);
        return span[..len];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static ReadOnlySpan<byte> TrimSlow(ReadOnlySpan<byte> span, bool startClean, bool endClean)
    {
        var start = startClean ? 0 : IndexOfAnyExceptWhiteSpace(span);
        if (start < 0)
            return default;

        var sliced = span[start..];
        if (endClean)
            return sliced;

        _ = FindLastNonWhiteSpace(sliced, out var len);
        return sliced[..len];
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Range TrimRangeSlow(ref byte baseRef, int start, int end)
    {
        var slice = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref baseRef, (nuint)start), end - start);
        var startClean = IsPrintableAsciiNonWhiteSpace(slice[0]);
        var endClean = IsPrintableAsciiNonWhiteSpace(slice[^1]);

        var relStart = startClean ? 0 : IndexOfAnyExceptWhiteSpace(slice);
        if (relStart < 0)
            return end..end;

        var finalStart = start + relStart;
        if (endClean)
            return finalStart..end;

        _ = FindLastNonWhiteSpace(slice[relStart..], out var trimmedLen);
        return finalStart..(finalStart + trimmedLen);
    }

    [System.Diagnostics.CodeAnalysis.DoesNotReturn]
    private static void ThrowArgumentOutOfRange() => throw new ArgumentOutOfRangeException();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsPrintableAsciiNonWhiteSpace(byte value) => (uint)(value - PrintableAsciiFirstByte) <= PrintableAsciiRange;

    private static int FindLastNonWhiteSpace(ReadOnlySpan<byte> span, out int trimEndLength)
    {
        var idx = span.LastIndexOfAnyExcept(AsciiWhiteSpace);
        if (idx < 0)
        {
            trimEndLength = 0;
            return -1;
        }

        if (span[idx] < AsciiUpperBound)
        {
            trimEndLength = idx + 1;
            return idx;
        }

        var end = idx + 1;
        while (end > 0)
        {
            var b = span[end - 1];
            if (b < AsciiUpperBound)
            {
                if (b != SpaceByte && (uint)(b - HorizontalTabByte) > CarriageReturnByte - HorizontalTabByte)
                {
                    trimEndLength = end;
                    return end - 1;
                }

                end--;
            }
            else
            {
                var status = Rune.DecodeLastFromUtf8(span[..end], out var rune, out var consumed);
                if (status != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
                {
                    trimEndLength = end;
                    return end - consumed;
                }

                end -= consumed;
            }
        }

        trimEndLength = 0;
        return -1;
    }
}
