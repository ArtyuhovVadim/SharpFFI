using System.Buffers;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class Utf8ComparisonHelper
{
    private const int StackCharBufferLength = 256;

    private const byte AsciiUpperBound = 0x80;
    private const byte AsciiCaseBit = 'a' - 'A';
    private const byte AsciiUpperMask = unchecked((byte)~AsciiCaseBit);
    private const byte LowerALetter = (byte)'a';
    private const uint AlphabetLastIndex = 'z' - 'a';

    private const byte Utf8ContinuationMask = 0xC0;
    private const byte Utf8ContinuationValue = 0x80;
    private const byte Utf8LeadByteMin = 0xC0;
    private const int MaxUtf8ContinuationBytes = 3;
    private const int MaxUtf8BytesPerUtf16Char = 3;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Equals(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.SequenceEqual(other),
        StringComparison.OrdinalIgnoreCase => EqualsOrdinalIgnoreCase(span, other),
        _ => ValidateAndExecuteUnicodeCheck(span, other, comparisonType, UnicodeCheckKind.Equals) != 0
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int CompareTo(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.SequenceCompareTo(other),
        StringComparison.OrdinalIgnoreCase => CompareOrdinalIgnoreCase(span, other),
        _ => ValidateAndExecuteUnicodeCheck(span, other, comparisonType, UnicodeCheckKind.CompareTo)
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool StartsWith(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.StartsWith(value),
        StringComparison.OrdinalIgnoreCase => StartsWithOrdinalIgnoreCase(span, value),
        _ => ValidateAndExecuteUnicodeCheck(span, value, comparisonType, UnicodeCheckKind.StartsWith) != 0
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool EndsWith(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.EndsWith(value),
        StringComparison.OrdinalIgnoreCase => EndsWithOrdinalIgnoreCase(span, value),
        _ => ValidateAndExecuteUnicodeCheck(span, value, comparisonType, UnicodeCheckKind.EndsWith) != 0
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Contains(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType) => IndexOf(span, value, comparisonType) >= 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int IndexOf(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.IndexOf(value),
        StringComparison.OrdinalIgnoreCase => IndexOfOrdinalIgnoreCase(span, value),
        _ => ValidateAndExecuteUnicodeSearch(span, value, comparisonType, lastIndexOf: false)
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LastIndexOf(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType) => comparisonType switch
    {
        StringComparison.Ordinal => span.LastIndexOf(value),
        StringComparison.OrdinalIgnoreCase => LastIndexOfOrdinalIgnoreCase(span, value),
        _ => ValidateAndExecuteUnicodeSearch(span, value, comparisonType, lastIndexOf: true)
    };

    private static bool EqualsOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other)
    {
        if (span.Length == other.Length && Ascii.EqualsIgnoreCase(span, other))
            return true;

        var minLength = Math.Min(span.Length, other.Length);
        ref var r1 = ref MemoryMarshal.GetReference(span);
        ref var r2 = ref MemoryMarshal.GetReference(other);
        var diff = 0;

        while (diff < minLength)
        {
            diff += MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref r1, (nuint)diff), span.Length - diff)
                .CommonPrefixLength(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref r2, (nuint)diff), other.Length - diff));

            while (diff < minLength)
            {
                uint c1 = Unsafe.Add(ref r1, (nuint)diff);
                uint c2 = Unsafe.Add(ref r2, (nuint)diff);
                if (c1 == c2)
                {
                    diff++;
                    if (diff < minLength && Unsafe.Add(ref r1, (nuint)diff) == Unsafe.Add(ref r2, (nuint)diff))
                    {
                        break;
                    }

                    continue;
                }

                if ((c1 ^ c2) == AsciiCaseBit && (c1 | AsciiCaseBit) - LowerALetter <= AlphabetLastIndex)
                {
                    diff++;
                    continue;
                }

                if ((c1 | c2) >= AsciiUpperBound)
                {
                    if ((diff == 0 || Unsafe.Add(ref r1, (nuint)(diff - 1)) < AsciiUpperBound) && c1 < AsciiUpperBound != c2 < AsciiUpperBound)
                    {
                        return false;
                    }

                    diff = BackUpToUtf8RuneStart(span, diff);
                    return ExecuteUnicodeCheck(span[diff..], other[diff..], StringComparison.OrdinalIgnoreCase, UnicodeCheckKind.Equals) != 0;
                }

                return false;
            }
        }

        if (span.Length == other.Length)
            return true;

        if (diff == 0 || Unsafe.Add(ref r1, (nuint)(diff - 1)) < AsciiUpperBound)
            return false;

        diff = BackUpToUtf8RuneStart(span, diff);
        return ExecuteUnicodeCheck(span[diff..], other[diff..], StringComparison.OrdinalIgnoreCase, UnicodeCheckKind.Equals) != 0;
    }

    private static int CompareOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other)
    {
        var minLength = Math.Min(span.Length, other.Length);
        ref var r1 = ref MemoryMarshal.GetReference(span);
        ref var r2 = ref MemoryMarshal.GetReference(other);
        var diff = 0;

        while (diff < minLength)
        {
            diff += MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref r1, (nuint)diff), span.Length - diff)
                .CommonPrefixLength(MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref r2, (nuint)diff), other.Length - diff));

            while (diff < minLength)
            {
                uint c1 = Unsafe.Add(ref r1, (nuint)diff);
                uint c2 = Unsafe.Add(ref r2, (nuint)diff);
                if (c1 == c2)
                {
                    diff++;
                    if (diff < minLength && Unsafe.Add(ref r1, (nuint)diff) == Unsafe.Add(ref r2, (nuint)diff))
                    {
                        break;
                    }

                    continue;
                }

                if ((c1 ^ c2) == AsciiCaseBit && (c1 | AsciiCaseBit) - LowerALetter <= AlphabetLastIndex)
                {
                    diff++;
                    continue;
                }

                if ((c1 | c2) >= AsciiUpperBound)
                {
                    diff = BackUpToUtf8RuneStart(span, diff);
                    return ExecuteUnicodeCheck(span[diff..], other[diff..], StringComparison.OrdinalIgnoreCase, UnicodeCheckKind.CompareTo);
                }

                if (c1 - LowerALetter <= AlphabetLastIndex)
                {
                    c1 -= AsciiCaseBit;
                }
                if (c2 - LowerALetter <= AlphabetLastIndex)
                {
                    c2 -= AsciiCaseBit;
                }

                return (int)c1 - (int)c2;
            }
        }

        if (span.Length == other.Length)
            return 0;

        if (diff == 0 || Unsafe.Add(ref r1, (nuint)(diff - 1)) < AsciiUpperBound)
            return span.Length - other.Length;

        diff = BackUpToUtf8RuneStart(span, diff);
        return ExecuteUnicodeCheck(span[diff..], other[diff..], StringComparison.OrdinalIgnoreCase, UnicodeCheckKind.CompareTo);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool StartsWithOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return true;

        if (Ascii.IsValid(value))
            return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[..value.Length], value);

        return !span.IsEmpty && ExecuteOrdinalIgnoreCaseAffixCheck(span, value, startsWith: true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool EndsWithOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return true;

        if (Ascii.IsValid(value))
            return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[^value.Length..], value);

        return !span.IsEmpty && ExecuteOrdinalIgnoreCaseAffixCheck(span, value, startsWith: false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int IndexOfOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return 0;

        if (Ascii.IsValid(value))
            return IndexOfAsciiIgnoreCase(span, value);

        return ExecuteUnicodeSearch(span, value, StringComparison.OrdinalIgnoreCase, lastIndexOf: false);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int LastIndexOfOrdinalIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return span.Length;

        if (Ascii.IsValid(value))
            return LastIndexOfAsciiIgnoreCase(span, value);

        return ExecuteUnicodeSearch(span, value, StringComparison.OrdinalIgnoreCase, lastIndexOf: true);
    }

    private static int IndexOfAsciiIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        var maxStart = span.Length - value.Length;
        if (maxStart < 0)
            return -1;

        var first = value[0];
        var isLetter = (uint)((first | AsciiCaseBit) - LowerALetter) <= AlphabetLastIndex;
        var upper = (byte)(first & AsciiUpperMask);
        var lower = (byte)(first | AsciiCaseBit);
        var tail = value[1..];
        var pos = 0;

        while (pos <= maxStart)
        {
            var searchWindow = span.Slice(pos, maxStart - pos + 1);
            var rel = isLetter ? searchWindow.IndexOfAny(upper, lower) : searchWindow.IndexOf(first);
            if (rel < 0)
            {
                return -1;
            }

            var candidate = pos + rel;
            if (tail.IsEmpty || Ascii.EqualsIgnoreCase(span.Slice(candidate + 1, tail.Length), tail))
            {
                return candidate;
            }

            pos = candidate + 1;
        }

        return -1;
    }

    private static int LastIndexOfAsciiIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        var maxStart = span.Length - value.Length;
        if (maxStart < 0)
            return -1;

        var first = value[0];
        var isLetter = (uint)((first | AsciiCaseBit) - LowerALetter) <= AlphabetLastIndex;
        var upper = (byte)(first & AsciiUpperMask);
        var lower = (byte)(first | AsciiCaseBit);
        var tail = value[1..];
        var searchEnd = maxStart + 1;

        while (searchEnd > 0)
        {
            var searchWindow = span[..searchEnd];
            var candidate = isLetter ? searchWindow.LastIndexOfAny(upper, lower) : searchWindow.LastIndexOf(first);
            if (candidate < 0)
            {
                return -1;
            }

            if (tail.IsEmpty || Ascii.EqualsIgnoreCase(span.Slice(candidate + 1, tail.Length), tail))
            {
                return candidate;
            }

            searchEnd = candidate;
        }

        return -1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool ExecuteOrdinalIgnoreCaseAffixCheck(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, bool startsWith)
    {
        char[]? rentedA = null;
        char[]? rentedB = null;
        bool needStackA;
        if (startsWith)
        {
            needStackA = value.Length <= StackCharBufferLength * MaxUtf8BytesPerUtf16Char;
        }
        else
        {
            needStackA = Math.Min(span.Length, (long)value.Length * MaxUtf8BytesPerUtf16Char + MaxUtf8ContinuationBytes) <= StackCharBufferLength;
        }

        var stackB = value.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;
        var stackA = needStackA ? stackalloc char[StackCharBufferLength] : default;

        try
        {
            var bufB = !stackB.IsEmpty ? stackB : rentedB = ArrayPool<char>.Shared.Rent(value.Length);
            _ = System.Text.Unicode.Utf8.ToUtf16(value, bufB, out _, out var charsBLen, replaceInvalidSequences: true);
            ReadOnlySpan<char> charsB = bufB[..charsBLen];

            if (startsWith)
            {
                var bufA = charsBLen <= stackA.Length ? stackA[..charsBLen] : (rentedA = ArrayPool<char>.Shared.Rent(charsBLen)).AsSpan(0, charsBLen);
                _ = System.Text.Unicode.Utf8.ToUtf16(span, bufA, out _, out var charsALen, replaceInvalidSequences: true);
                return charsALen == charsBLen && bufA.Equals(charsB, StringComparison.OrdinalIgnoreCase);
            }

            var maxSuffixBytes = (long)charsBLen * MaxUtf8BytesPerUtf16Char;
            if (span.Length > maxSuffixBytes)
            {
                var start = span.Length - (int)maxSuffixBytes;
                var steps = 0;
                while (start > 0 && steps < MaxUtf8ContinuationBytes && (span[start] & Utf8ContinuationMask) == Utf8ContinuationValue)
                {
                    start--;
                    steps++;
                }

                span = span[start..];
            }

            var suffixBufA = span.Length <= stackA.Length ? stackA : rentedA = ArrayPool<char>.Shared.Rent(span.Length);

            _ = System.Text.Unicode.Utf8.ToUtf16(span, suffixBufA, out _, out var suffixCharsALen, replaceInvalidSequences: true);
            return suffixBufA[..suffixCharsALen].EndsWith(charsB, StringComparison.OrdinalIgnoreCase);
        }
        finally
        {
            if (rentedA is not null)
                ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null)
                ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ExecuteUnicodeCheck(
        ReadOnlySpan<byte> span,
        ReadOnlySpan<byte> other,
        StringComparison comparisonType,
        UnicodeCheckKind kind)
    {
        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;
        var stackB = other.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;

        try
        {
            var bufA = span.Length <= StackCharBufferLength ? stackA : rentedA = ArrayPool<char>.Shared.Rent(span.Length);
            var bufB = other.Length <= StackCharBufferLength ? stackB : rentedB = ArrayPool<char>.Shared.Rent(other.Length);
            _ = System.Text.Unicode.Utf8.ToUtf16(span, bufA, out _, out var lenA, replaceInvalidSequences: true);
            _ = System.Text.Unicode.Utf8.ToUtf16(other, bufB, out _, out var lenB, replaceInvalidSequences: true);
            ReadOnlySpan<char> charsA = bufA[..lenA];
            ReadOnlySpan<char> charsB = bufB[..lenB];

            return kind switch
            {
                UnicodeCheckKind.Equals => charsA.Equals(charsB, comparisonType) ? 1 : 0,
                UnicodeCheckKind.CompareTo => charsA.CompareTo(charsB, comparisonType),
                UnicodeCheckKind.StartsWith => charsA.StartsWith(charsB, comparisonType) ? 1 : 0,
                UnicodeCheckKind.EndsWith => charsA.EndsWith(charsB, comparisonType) ? 1 : 0,
                _ => 0
            };
        }
        finally
        {
            if (rentedA is not null)
                ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null)
                ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ExecuteUnicodeSearch(
        ReadOnlySpan<byte> span,
        ReadOnlySpan<byte> value,
        StringComparison comparisonType,
        bool lastIndexOf)
    {
        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;
        var stackB = value.Length <= StackCharBufferLength ? stackalloc char[StackCharBufferLength] : default;

        try
        {
            var bufA = span.Length <= StackCharBufferLength ? stackA : rentedA = ArrayPool<char>.Shared.Rent(span.Length);
            var bufB = value.Length <= StackCharBufferLength ? stackB : rentedB = ArrayPool<char>.Shared.Rent(value.Length);
            _ = System.Text.Unicode.Utf8.ToUtf16(span, bufA, out _, out var lenA, replaceInvalidSequences: true);
            _ = System.Text.Unicode.Utf8.ToUtf16(value, bufB, out _, out var lenB, replaceInvalidSequences: true);
            ReadOnlySpan<char> charsA = bufA[..lenA];
            ReadOnlySpan<char> charsB = bufB[..lenB];

            var charIdx = lastIndexOf ? charsA.LastIndexOf(charsB, comparisonType) : charsA.IndexOf(charsB, comparisonType);
            return charIdx < 0 ? -1 : CharIndexToUtf8ByteIndex(span, charIdx);
        }
        finally
        {
            if (rentedA is not null)
                ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null)
                ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int BackUpToUtf8RuneStart(ReadOnlySpan<byte> span, int index)
    {
        if (index <= 0 || span[index - 1] < AsciiUpperBound)
            return index;

        var pos = index;
        var steps = 0;
        while (pos > 0 && steps < MaxUtf8ContinuationBytes && (span[pos - 1] & Utf8ContinuationMask) == Utf8ContinuationValue)
        {
            pos--;
            steps++;
        }

        if (pos > 0 && span[pos - 1] >= Utf8LeadByteMin)
            pos--;

        return pos;
    }

    private static int CharIndexToUtf8ByteIndex(ReadOnlySpan<byte> utf8, int targetCharIndex)
    {
        var bytePos = 0;
        var charPos = 0;

        while (charPos < targetCharIndex && bytePos < utf8.Length)
        {
            _ = Rune.DecodeFromUtf8(utf8[bytePos..], out var rune, out var bytesConsumed);
            charPos += rune.Utf16SequenceLength;
            bytePos += bytesConsumed;
        }

        return bytePos;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ValidateAndExecuteUnicodeCheck(
        ReadOnlySpan<byte> span,
        ReadOnlySpan<byte> other,
        StringComparison comparisonType,
        UnicodeCheckKind kind)
    {
        ValidateStringComparison(comparisonType);
        return ExecuteUnicodeCheck(span, other, comparisonType, kind);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int ValidateAndExecuteUnicodeSearch(
        ReadOnlySpan<byte> span,
        ReadOnlySpan<byte> value,
        StringComparison comparisonType,
        bool lastIndexOf)
    {
        ValidateStringComparison(comparisonType);
        return ExecuteUnicodeSearch(span, value, comparisonType, lastIndexOf);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void ValidateStringComparison(StringComparison comparisonType)
    {
        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);
    }

    [DoesNotReturn]
    private static void ThrowInvalidStringComparison(StringComparison comparisonType) => throw new ArgumentException("The string comparison type passed in is currently not supported.", nameof(comparisonType));

    private enum UnicodeCheckKind : byte
    {
        Equals,
        CompareTo,
        StartsWith,
        EndsWith
    }
}
