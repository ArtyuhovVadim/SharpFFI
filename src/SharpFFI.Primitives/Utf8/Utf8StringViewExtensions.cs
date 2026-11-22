using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides standard library span extension methods for <see cref="ReadOnlyUtf8StringView"/> and <see cref="Utf8StringView"/>.
/// </summary>
public static class Utf8StringViewExtensions
{
    private static readonly SearchValues<byte> AsciiWhiteSpace = SearchValues.Create(" \t\n\v\f\r"u8);
    private static readonly SearchValues<byte> AsciiWhiteSpaceOrNonAscii = CreateAsciiWhiteSpaceOrNonAscii();

    private enum SplitMode : byte
    {
        None,
        SingleByte,
        Sequence,
        AnyByte,
        WhiteSpace
    }

    extension(ReadOnlyUtf8StringView view)
    {
        // --- IndexOf / LastIndexOf ---

        /// <summary>Searches for the specified byte and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(byte value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified byte using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(byte value, IEqualityComparer<byte>? comparer) => view.Span.IndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => view.Span.IndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/> and returns the starting byte index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => IndexOfCore(view.Span, value, comparisonType);

        /// <summary>Searches for the specified byte and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(byte value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified byte using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(byte value, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/> and returns the starting byte index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => LastIndexOfCore(view.Span, value, comparisonType);

        // --- IndexOfAny / LastIndexOfAny ---

        /// <summary>Searches for the first occurrence of either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1) => view.Span.IndexOfAny(value0, value1);

        /// <summary>Searches for the first occurrence of either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, byte value2) => view.Span.IndexOfAny(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<byte> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAny(values, comparer);

        /// <summary>Searches for the first occurrence of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<byte> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the last occurrence of either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1) => view.Span.LastIndexOfAny(value0, value1);

        /// <summary>Searches for the last occurrence of either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, byte value2) => view.Span.LastIndexOfAny(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<byte> values) => view.Span.LastIndexOfAny(values);

        /// <summary>Searches for the last occurrence of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAny(values, comparer);

        /// <summary>Searches for the last occurrence of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(SearchValues<byte> values) => view.Span.LastIndexOfAny(values);

        // --- IndexOfAnyExcept / LastIndexOfAnyExcept ---

        /// <summary>Searches for the first occurrence of any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value) => view.Span.IndexOfAnyExcept(value);

        /// <summary>Searches for the first occurrence of any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1) => view.Span.IndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the first occurrence of any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, byte value2) => view.Span.IndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<byte> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the first occurrence of any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.IndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the first occurrence of any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(SearchValues<byte> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value) => view.Span.LastIndexOfAnyExcept(value);

        /// <summary>Searches for the last occurrence of any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1) => view.Span.LastIndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the last occurrence of any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, byte value2) => view.Span.LastIndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<byte> values) => view.Span.LastIndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.LastIndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the last occurrence of any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(SearchValues<byte> values) => view.Span.LastIndexOfAnyExcept(values);

        // --- InRange / WhiteSpace IndexOf ---

        /// <summary>Searches for the first occurrence of any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.IndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the first occurrence of any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.IndexOfAnyExceptInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.LastIndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.LastIndexOfAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Searches for the first occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyWhiteSpace() => IndexOfAnyWhiteSpaceCore(view.Span);

        /// <summary>Searches for the first occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => IndexOfAnyExceptWhiteSpaceCore(view.Span);

        /// <summary>Searches for the last occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => LastIndexOfAnyWhiteSpaceCore(view.Span);

        /// <summary>Searches for the last occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => FindLastNonWhiteSpace(view.Span, out _);
#endif

        // --- Contains / StartsWith / EndsWith / IsWhiteSpace ---

        /// <summary>Determines whether the view contains the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value, IEqualityComparer<byte>? comparer) => view.Span.Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<byte> value, StringComparison comparisonType) => ContainsCore(view.Span, value, comparisonType);

        /// <summary>Determines whether the view contains either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1) => view.Span.ContainsAny(value0, value1);

        /// <summary>Determines whether the view contains either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.ContainsAny(value0, value1, comparer);

        /// <summary>Determines whether the view contains any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, byte value2) => view.Span.ContainsAny(value0, value1, value2);

        /// <summary>Determines whether the view contains any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.ContainsAny(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<byte> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.ContainsAny(values, comparer);

        /// <summary>Determines whether the view contains any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<byte> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value) => view.Span.ContainsAnyExcept(value);

        /// <summary>Determines whether the view contains any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value, IEqualityComparer<byte>? comparer) => view.Span.ContainsAnyExcept(value, comparer);

        /// <summary>Determines whether the view contains any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1) => view.Span.ContainsAnyExcept(value0, value1);

        /// <summary>Determines whether the view contains any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => view.Span.ContainsAnyExcept(value0, value1, comparer);

        /// <summary>Determines whether the view contains any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, byte value2) => view.Span.ContainsAnyExcept(value0, value1, value2);

        /// <summary>Determines whether the view contains any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => view.Span.ContainsAnyExcept(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<byte> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.ContainsAnyExcept(values, comparer);

        /// <summary>Determines whether the view contains any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(SearchValues<byte> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.ContainsAnyInRange(lowInclusive, highInclusive);

        /// <summary>Determines whether the view contains any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.ContainsAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Determines whether the view contains any Unicode white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyWhiteSpace() => IndexOfAnyWhiteSpaceCore(view.Span) >= 0;
#endif

        /// <summary>Determines whether the view is empty or composed entirely of Unicode white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => IndexOfAnyExceptWhiteSpaceCore(view.Span) < 0;

        /// <summary>Determines whether the beginning of the view matches the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(byte value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(byte value, IEqualityComparer<byte>? comparer) => view.Span.StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => view.Span.StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => StartsWithCore(view.Span, value, comparisonType);

        /// <summary>Determines whether the end of the view matches the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(byte value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(byte value, IEqualityComparer<byte>? comparer) => view.Span.EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => view.Span.EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => EndsWithCore(view.Span, value, comparisonType);

        // --- Equality / Comparison / Prefix / Count / Min / Max / BinarySearch / Overlaps ---

        /// <summary>Determines whether this view and the specified UTF-8 byte sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<byte> other, StringComparison comparisonType) => EqualsCore(view.Span, other, comparisonType);

        /// <summary>Determines whether this view and the specified byte sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified byte sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<byte> other, StringComparison comparisonType) => CompareToCore(view.Span, other, comparisonType);

        /// <summary>Compares this view lexicographically with the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<byte> other) => view.Span.SequenceCompareTo(other);

        /// <summary>Compares this view with the specified byte sequence using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<byte> other, IComparer<byte>? comparer) => view.Span.SequenceCompareTo(other, comparer);

        /// <summary>Determines the length of the common prefix shared with the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<byte> other) => view.Span.CommonPrefixLength(other);

        /// <summary>Determines the length of the common prefix shared with the specified byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.CommonPrefixLength(other, comparer);

        /// <summary>Counts the number of occurrences of the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(byte value) => view.Span.Count(value);

        /// <summary>Counts the number of occurrences of the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(byte value, IEqualityComparer<byte>? comparer) => view.Span.Count(value, comparer);

        /// <summary>Counts the number of non-overlapping occurrences of the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<byte> value) => view.Span.Count(value);

        /// <summary>Counts the number of non-overlapping occurrences of the specified byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => view.Span.Count(value, comparer);

        /// <summary>Counts the number of occurrences of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(SearchValues<byte> values) => view.Span.CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(params scoped ReadOnlySpan<byte> values) => view.Span.CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => view.Span.CountAny(values, comparer);

#if NET11_0_OR_GREATER
        /// <summary>Returns the minimum byte in the view, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Min() => view.Span.Min();

        /// <summary>Returns the minimum byte in the view according to the specified comparer, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Min(IComparer<byte>? comparer) => view.Span.Min(comparer);

        /// <summary>Returns the maximum byte in the view, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Max() => view.Span.Max();

        /// <summary>Returns the maximum byte in the view according to the specified comparer, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Max(IComparer<byte>? comparer) => view.Span.Max(comparer);
#endif

        /// <summary>Searches an entire sorted view for a value using the specified <see cref="IComparable{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch(IComparable<byte> comparable) => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for a value using the specified comparable instance.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparable>(TComparable comparable)
            where TComparable : IComparable<byte>, allows ref struct
            => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified byte using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(byte value, TComparer comparer)
            where TComparer : IComparer<byte>, allows ref struct
            => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        // --- Trim / TrimStart / TrimEnd ---

        /// <summary>Removes all leading and trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim() => ReadOnlyUtf8StringView.FromUtf8Span(TrimCore(view.Span));

        /// <summary>Removes all leading and trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.Trim(trimByte));

        /// <summary>Removes all leading and trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.Trim(trimBytes));

        /// <summary>Removes all leading Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart() => ReadOnlyUtf8StringView.FromUtf8Span(TrimStartCore(view.Span));

        /// <summary>Removes all leading occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimStart(trimByte));

        /// <summary>Removes all leading occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimStart(trimBytes));

        /// <summary>Removes all trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd() => ReadOnlyUtf8StringView.FromUtf8Span(TrimEndCore(view.Span));

        /// <summary>Removes all trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimEnd(trimByte));

        /// <summary>Removes all trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimEnd(trimBytes));

        // --- Split / SplitAny / EnumerateLines ---

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(byte separator) => view.Span.Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(ReadOnlySpan<byte> separator) => view.Span.Split(separator);

        /// <summary>Parses the view for the specified byte separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, byte separator, StringSplitOptions options = StringSplitOptions.None)
            => SplitCore(view.Span, destination, SplitMode.SingleByte, separator, default, options);

        /// <summary>Parses the view for the specified byte sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<byte> separator, StringSplitOptions options = StringSplitOptions.None)
            => separator.Length switch
            {
                0 => SplitCore(view.Span, destination, SplitMode.None, 0, default, options),
                1 => SplitCore(view.Span, destination, SplitMode.SingleByte, separator[0], default, options),
                _ => SplitCore(view.Span, destination, SplitMode.Sequence, 0, separator, options)
            };

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified byte separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny([UnscopedRef] params ReadOnlySpan<byte> separators) => view.Span.SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny(SearchValues<byte> separators) => view.Span.SplitAny(separators);

        /// <summary>Parses the view for any of the specified byte separators (or Unicode white-space if <paramref name="separators"/> is empty), populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)
            => separators.Length switch
            {
                0 => SplitCore(view.Span, destination, SplitMode.WhiteSpace, 0, default, options),
                1 => SplitCore(view.Span, destination, SplitMode.SingleByte, separators[0], default, options),
                _ => SplitCore(view.Span, destination, SplitMode.AnyByte, 0, separators, options)
            };

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8LineEnumerator EnumerateLines() => new(view.Span);

        // --- Case Conversion ---

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<byte> destination, CultureInfo? culture)
        {
            ArgumentNullException.ThrowIfNull(culture);
            return ChangeCaseCore(view.Span, destination, culture, toUpper: false, invariant: false);
        }

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<byte> destination)
            => ChangeCaseCore(view.Span, destination, CultureInfo.InvariantCulture, toUpper: false, invariant: true);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<byte> destination)
            => ChangeCaseOrdinalCore(view.Span, destination, toUpper: false);
#endif

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<byte> destination, CultureInfo? culture)
        {
            ArgumentNullException.ThrowIfNull(culture);
            return ChangeCaseCore(view.Span, destination, culture, toUpper: true, invariant: false);
        }

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<byte> destination)
            => ChangeCaseCore(view.Span, destination, CultureInfo.InvariantCulture, toUpper: true, invariant: true);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<byte> destination)
            => ChangeCaseOrdinalCore(view.Span, destination, toUpper: true);
#endif

        // --- Copying Replace ---

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<byte> destination, byte oldValue, byte newValue) => view.Span.Replace(destination, oldValue, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<byte> destination, byte oldValue, byte newValue, IEqualityComparer<byte>? comparer) => view.Span.Replace(destination, oldValue, newValue, comparer);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any byte in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(Span<byte> destination, SearchValues<byte> values, byte newValue) => view.Span.ReplaceAny(destination, values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any byte not in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(Span<byte> destination, SearchValues<byte> values, byte newValue) => view.Span.ReplaceAnyExcept(destination, values, newValue);

        // --- Collections ---

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<byte> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf8StringView view)
    {
        // --- IndexOf / LastIndexOf ---

        /// <summary>Searches for the specified byte and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(byte value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified byte using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/> and returns the starting byte index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => IndexOfCore(view.Span, value, comparisonType);

        /// <summary>Searches for the specified byte and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(byte value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified byte using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOf(value, comparer);

        /// <summary>Searches for the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/> and returns the starting byte index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => LastIndexOfCore(view.Span, value, comparisonType);

        // --- IndexOfAny / LastIndexOfAny ---

        /// <summary>Searches for the first occurrence of either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1) => view.Span.IndexOfAny(value0, value1);

        /// <summary>Searches for the first occurrence of either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, byte value2) => view.Span.IndexOfAny(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<byte> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAny(values, comparer);

        /// <summary>Searches for the first occurrence of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<byte> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the last occurrence of either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1) => view.Span.LastIndexOfAny(value0, value1);

        /// <summary>Searches for the last occurrence of either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, byte value2) => view.Span.LastIndexOfAny(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<byte> values) => view.Span.LastIndexOfAny(values);

        /// <summary>Searches for the last occurrence of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAny(values, comparer);

        /// <summary>Searches for the last occurrence of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(SearchValues<byte> values) => view.Span.LastIndexOfAny(values);

        // --- IndexOfAnyExcept / LastIndexOfAnyExcept ---

        /// <summary>Searches for the first occurrence of any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value) => view.Span.IndexOfAnyExcept(value);

        /// <summary>Searches for the first occurrence of any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1) => view.Span.IndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the first occurrence of any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, byte value2) => view.Span.IndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<byte> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the first occurrence of any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).IndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the first occurrence of any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(SearchValues<byte> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value) => view.Span.LastIndexOfAnyExcept(value);

        /// <summary>Searches for the last occurrence of any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1) => view.Span.LastIndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the last occurrence of any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, byte value2) => view.Span.LastIndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<byte> values) => view.Span.LastIndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).LastIndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the last occurrence of any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(SearchValues<byte> values) => view.Span.LastIndexOfAnyExcept(values);

        // --- InRange / WhiteSpace IndexOf ---

        /// <summary>Searches for the first occurrence of any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.IndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the first occurrence of any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.IndexOfAnyExceptInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.LastIndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.LastIndexOfAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Searches for the first occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyWhiteSpace() => IndexOfAnyWhiteSpaceCore(view.Span);

        /// <summary>Searches for the first occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => IndexOfAnyExceptWhiteSpaceCore(view.Span);

        /// <summary>Searches for the last occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => LastIndexOfAnyWhiteSpaceCore(view.Span);

        /// <summary>Searches for the last occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => FindLastNonWhiteSpace(view.Span, out _);
#endif

        // --- Contains / StartsWith / EndsWith / IsWhiteSpace ---

        /// <summary>Determines whether the view contains the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<byte> value, StringComparison comparisonType) => ContainsCore(view.Span, value, comparisonType);

        /// <summary>Determines whether the view contains either of the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1) => view.Span.ContainsAny(value0, value1);

        /// <summary>Determines whether the view contains either of the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAny(value0, value1, comparer);

        /// <summary>Determines whether the view contains any of the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, byte value2) => view.Span.ContainsAny(value0, value1, value2);

        /// <summary>Determines whether the view contains any of the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAny(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<byte> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAny(values, comparer);

        /// <summary>Determines whether the view contains any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<byte> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any byte other than the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value) => view.Span.ContainsAnyExcept(value);

        /// <summary>Determines whether the view contains any byte other than the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAnyExcept(value, comparer);

        /// <summary>Determines whether the view contains any byte other than the two specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1) => view.Span.ContainsAnyExcept(value0, value1);

        /// <summary>Determines whether the view contains any byte other than the two specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAnyExcept(value0, value1, comparer);

        /// <summary>Determines whether the view contains any byte other than the three specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, byte value2) => view.Span.ContainsAnyExcept(value0, value1, value2);

        /// <summary>Determines whether the view contains any byte other than the three specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(byte value0, byte value1, byte value2, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAnyExcept(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any byte other than the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<byte> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any byte other than the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).ContainsAnyExcept(values, comparer);

        /// <summary>Determines whether the view contains any byte outside the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(SearchValues<byte> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any byte in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyInRange(byte lowInclusive, byte highInclusive) => view.Span.ContainsAnyInRange(lowInclusive, highInclusive);

        /// <summary>Determines whether the view contains any byte outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExceptInRange(byte lowInclusive, byte highInclusive) => view.Span.ContainsAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Determines whether the view contains any Unicode white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyWhiteSpace() => IndexOfAnyWhiteSpaceCore(view.Span) >= 0;
#endif

        /// <summary>Determines whether the view is empty or composed entirely of Unicode white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => IndexOfAnyExceptWhiteSpaceCore(view.Span) < 0;

        /// <summary>Determines whether the beginning of the view matches the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(byte value) => ((ReadOnlySpan<byte>)view.Span).StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => StartsWithCore(view.Span, value, comparisonType);

        /// <summary>Determines whether the end of the view matches the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(byte value) => ((ReadOnlySpan<byte>)view.Span).EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => EndsWithCore(view.Span, value, comparisonType);

        // --- Equality / Comparison / Prefix / Count / Min / Max / BinarySearch / Overlaps ---

        /// <summary>Determines whether this view and the specified UTF-8 byte sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<byte> other, StringComparison comparisonType) => EqualsCore(view.Span, other, comparisonType);

        /// <summary>Determines whether this view and the specified byte sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified byte sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<byte> other, StringComparison comparisonType) => CompareToCore(view.Span, other, comparisonType);

        /// <summary>Compares this view lexicographically with the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<byte> other) => view.Span.SequenceCompareTo(other);

        /// <summary>Compares this view with the specified byte sequence using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<byte> other, IComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).SequenceCompareTo(other, comparer);

        /// <summary>Determines the length of the common prefix shared with the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<byte> other) => view.Span.CommonPrefixLength(other);

        /// <summary>Determines the length of the common prefix shared with the specified byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.CommonPrefixLength(other, comparer);

        /// <summary>Counts the number of occurrences of the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(byte value) => view.Span.Count(value);

        /// <summary>Counts the number of occurrences of the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Count(value, comparer);

        /// <summary>Counts the number of non-overlapping occurrences of the specified byte sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<byte> value) => view.Span.Count(value);

        /// <summary>Counts the number of non-overlapping occurrences of the specified byte sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<byte> value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Count(value, comparer);

        /// <summary>Counts the number of occurrences of any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(SearchValues<byte> values) => ((ReadOnlySpan<byte>)view.Span).CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified bytes.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(params scoped ReadOnlySpan<byte> values) => ((ReadOnlySpan<byte>)view.Span).CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified bytes using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(ReadOnlySpan<byte> values, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).CountAny(values, comparer);

#if NET11_0_OR_GREATER
        /// <summary>Returns the minimum byte in the view, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Min() => ((ReadOnlySpan<byte>)view.Span).Min();

        /// <summary>Returns the minimum byte in the view according to the specified comparer, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Min(IComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Min(comparer);

        /// <summary>Returns the maximum byte in the view, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Max() => ((ReadOnlySpan<byte>)view.Span).Max();

        /// <summary>Returns the maximum byte in the view according to the specified comparer, or <c>0</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public byte Max(IComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Max(comparer);
#endif

        /// <summary>Searches an entire sorted view for a value using the specified <see cref="IComparable{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch(IComparable<byte> comparable) => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for a value using the specified comparable instance.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparable>(TComparable comparable)
            where TComparable : IComparable<byte>, allows ref struct
            => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified byte using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(byte value, TComparer comparer)
            where TComparer : IComparer<byte>, allows ref struct
            => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        // --- Trim / TrimStart / TrimEnd ---

        /// <summary>Removes all leading and trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim() => Utf8StringView.FromUtf8Span(TrimMutableCore(view.Span));

        /// <summary>Removes all leading and trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.Trim(trimByte));

        /// <summary>Removes all leading and trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.Trim(trimBytes));

        /// <summary>Removes all leading Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart() => Utf8StringView.FromUtf8Span(TrimStartMutableCore(view.Span));

        /// <summary>Removes all leading occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.TrimStart(trimByte));

        /// <summary>Removes all leading occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.TrimStart(trimBytes));

        /// <summary>Removes all trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd() => Utf8StringView.FromUtf8Span(TrimEndMutableCore(view.Span));

        /// <summary>Removes all trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.TrimEnd(trimByte));

        /// <summary>Removes all trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.TrimEnd(trimBytes));

        // --- Split / SplitAny / EnumerateLines ---

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(byte separator) => ((ReadOnlySpan<byte>)view.Span).Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(ReadOnlySpan<byte> separator) => ((ReadOnlySpan<byte>)view.Span).Split(separator);

        /// <summary>Parses the view for the specified byte separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, byte separator, StringSplitOptions options = StringSplitOptions.None)
            => SplitCore(view.Span, destination, SplitMode.SingleByte, separator, default, options);

        /// <summary>Parses the view for the specified byte sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<byte> separator, StringSplitOptions options = StringSplitOptions.None)
            => separator.Length switch
            {
                0 => SplitCore(view.Span, destination, SplitMode.None, 0, default, options),
                1 => SplitCore(view.Span, destination, SplitMode.SingleByte, separator[0], default, options),
                _ => SplitCore(view.Span, destination, SplitMode.Sequence, 0, separator, options)
            };

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified byte separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny([UnscopedRef] params ReadOnlySpan<byte> separators) => ((ReadOnlySpan<byte>)view.Span).SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny(SearchValues<byte> separators) => ((ReadOnlySpan<byte>)view.Span).SplitAny(separators);

        /// <summary>Parses the view for any of the specified byte separators (or Unicode white-space if <paramref name="separators"/> is empty), populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None)
            => separators.Length switch
            {
                0 => SplitCore(view.Span, destination, SplitMode.WhiteSpace, 0, default, options),
                1 => SplitCore(view.Span, destination, SplitMode.SingleByte, separators[0], default, options),
                _ => SplitCore(view.Span, destination, SplitMode.AnyByte, 0, separators, options)
            };

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8LineEnumerator EnumerateLines() => new(view.Span);

        // --- Case Conversion ---

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<byte> destination, CultureInfo? culture)
        {
            ArgumentNullException.ThrowIfNull(culture);
            return ChangeCaseCore(view.Span, destination, culture, toUpper: false, invariant: false);
        }

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<byte> destination)
            => ChangeCaseCore(view.Span, destination, CultureInfo.InvariantCulture, toUpper: false, invariant: true);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<byte> destination)
            => ChangeCaseOrdinalCore(view.Span, destination, toUpper: false);
#endif

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<byte> destination, CultureInfo? culture)
        {
            ArgumentNullException.ThrowIfNull(culture);
            return ChangeCaseCore(view.Span, destination, culture, toUpper: true, invariant: false);
        }

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<byte> destination)
            => ChangeCaseCore(view.Span, destination, CultureInfo.InvariantCulture, toUpper: true, invariant: true);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<byte> destination)
            => ChangeCaseOrdinalCore(view.Span, destination, toUpper: true);
#endif

        // --- In-Place & Copying Replace / Reverse / Sort ---

        /// <summary>Replaces all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(byte oldValue, byte newValue) => view.Span.Replace(oldValue, newValue);

        /// <summary>Replaces all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> in place using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(byte oldValue, byte newValue, IEqualityComparer<byte>? comparer) => view.Span.Replace(oldValue, newValue, comparer);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<byte> destination, byte oldValue, byte newValue) => ((ReadOnlySpan<byte>)view.Span).Replace(destination, oldValue, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<byte> destination, byte oldValue, byte newValue, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Replace(destination, oldValue, newValue, comparer);

        /// <summary>Replaces all occurrences of any byte in <paramref name="values"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(SearchValues<byte> values, byte newValue) => view.Span.ReplaceAny(values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any byte in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(Span<byte> destination, SearchValues<byte> values, byte newValue) => ((ReadOnlySpan<byte>)view.Span).ReplaceAny(destination, values, newValue);

        /// <summary>Replaces all occurrences of any byte not in <paramref name="values"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(SearchValues<byte> values, byte newValue) => view.Span.ReplaceAnyExcept(values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any byte not in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(Span<byte> destination, SearchValues<byte> values, byte newValue) => ((ReadOnlySpan<byte>)view.Span).ReplaceAnyExcept(destination, values, newValue);

        /// <summary>Reverses the sequence of bytes in the view in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reverse() => view.Span.Reverse();

        /// <summary>Sorts the bytes in the view in place using the default comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort() => view.Span.Sort();

        /// <summary>Sorts the bytes in the view in place using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TComparer>(TComparer comparer)
            where TComparer : IComparer<byte>
            => view.Span.Sort(comparer);

        /// <summary>Sorts the bytes in the view in place using the specified comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort(Comparison<byte> comparison) => view.Span.Sort(comparison);

        /// <summary>Sorts a pair of spans (this view containing the keys and <paramref name="items"/> containing the corresponding values) in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items) => view.Span.Sort(items);

        /// <summary>Sorts a pair of spans in place using the specified key comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue, TComparer>(Span<TValue> items, TComparer comparer)
            where TComparer : IComparer<byte>
            => view.Span.Sort(items, comparer);

        /// <summary>Sorts a pair of spans in place using the specified key comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items, Comparison<byte> comparison) => view.Span.Sort(items, comparison);

        // --- Collections ---

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<byte> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf8StringView destination)
    {
        // --- TryWrite ---

        /// <summary>Writes the specified interpolated string as UTF-8 into the byte view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(
            [InterpolatedStringHandlerArgument("destination")] ref System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler handler,
            out int bytesWritten)
            => System.Text.Unicode.Utf8.TryWrite(destination.Span, ref handler, out bytesWritten);

        /// <summary>Writes the specified interpolated string as UTF-8 into the byte view using the specified format provider.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(
            IFormatProvider? provider,
            [InterpolatedStringHandlerArgument("destination", "provider")] ref System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler handler,
            out int bytesWritten)
            => System.Text.Unicode.Utf8.TryWrite(destination.Span, provider, ref handler, out bytesWritten);
    }

    // --- Private Helpers ---

    private static SearchValues<byte> CreateAsciiWhiteSpaceOrNonAscii()
    {
        Span<byte> bytes = stackalloc byte[6 + 128];
        " \t\n\v\f\r"u8.CopyTo(bytes);
        for (var i = 0; i < 128; i++)
        {
            bytes[6 + i] = (byte)(0x80 + i);
        }

        return SearchValues.Create(bytes);
    }

    [DoesNotReturn]
    private static void ThrowInvalidStringComparison(StringComparison comparisonType)
        => throw new ArgumentException("The string comparison type passed in is currently not supported.", nameof(comparisonType));

    private static bool EqualsCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.SequenceEqual(other);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(other))
            return Ascii.EqualsIgnoreCase(span, other);

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = other.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = other.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(other.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(other, bufB)];
            return ((ReadOnlySpan<char>)charsA).Equals(charsB, comparisonType);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    private static int CompareToCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> other, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.SequenceCompareTo(other);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(other))
        {
            var minLen = Math.Min(span.Length, other.Length);
            for (var i = 0; i < minLen; i++)
            {
                uint c1 = span[i];
                uint c2 = other[i];
                if (c1 == c2)
                    continue;

                if (c1 - 'a' <= 'z' - 'a') c1 -= 0x20;
                if (c2 - 'a' <= 'z' - 'a') c2 -= 0x20;
                if (c1 != c2)
                    return (int)c1 - (int)c2;
            }

            return span.Length - other.Length;
        }

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = other.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = other.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(other.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(other, bufB)];
            return ((ReadOnlySpan<char>)charsA).CompareTo(charsB, comparisonType);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    private static bool StartsWithCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.StartsWith(value);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
            return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[..value.Length], value);

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = value.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(value, bufB)];
            return ((ReadOnlySpan<char>)charsA).StartsWith(charsB, comparisonType);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    private static bool EndsWithCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.EndsWith(value);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
            return value.Length <= span.Length && Ascii.EqualsIgnoreCase(span[(span.Length - value.Length)..], value);

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = value.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(value, bufB)];
            return ((ReadOnlySpan<char>)charsA).EndsWith(charsB, comparisonType);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ContainsCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType)
        => IndexOfCore(span, value, comparisonType) >= 0;

    private static int IndexOfCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.IndexOf(value);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
            return IndexOfAsciiIgnoreCase(span, value);

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = value.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(value, bufB)];
            var charIdx = ((ReadOnlySpan<char>)charsA).IndexOf(charsB, comparisonType);
            return charIdx < 0 ? -1 : CharIndexToUtf8ByteIndex(span, charIdx);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    private static int LastIndexOfCore(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value, StringComparison comparisonType)
    {
        if (comparisonType == StringComparison.Ordinal)
            return span.LastIndexOf(value);

        if ((uint)comparisonType > (uint)StringComparison.OrdinalIgnoreCase)
            ThrowInvalidStringComparison(comparisonType);

        if (comparisonType == StringComparison.OrdinalIgnoreCase && Ascii.IsValid(span) && Ascii.IsValid(value))
            return LastIndexOfAsciiIgnoreCase(span, value);

        char[]? rentedA = null;
        char[]? rentedB = null;
        var stackA = span.Length <= 256 ? stackalloc char[256] : default;
        var stackB = value.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var bufA = span.Length <= 256 ? stackA : (rentedA = ArrayPool<char>.Shared.Rent(span.Length));
            var bufB = value.Length <= 256 ? stackB : (rentedB = ArrayPool<char>.Shared.Rent(value.Length));
            var charsA = bufA[..Encoding.UTF8.GetChars(span, bufA)];
            var charsB = bufB[..Encoding.UTF8.GetChars(value, bufB)];
            var charIdx = ((ReadOnlySpan<char>)charsA).LastIndexOf(charsB, comparisonType);
            return charIdx < 0 ? -1 : CharIndexToUtf8ByteIndex(span, charIdx);
        }
        finally
        {
            if (rentedA is not null) ArrayPool<char>.Shared.Return(rentedA);
            if (rentedB is not null) ArrayPool<char>.Shared.Return(rentedB);
        }
    }

    private static int IndexOfAsciiIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return 0;

        var maxStart = span.Length - value.Length;
        if (maxStart < 0)
            return -1;

        var first = value[0];
        var isLetter = (uint)((first | 0x20) - 'a') <= ('z' - 'a');
        var upper = (byte)(first & ~0x20);
        var lower = (byte)(first | 0x20);
        var tail = value[1..];
        var pos = 0;

        while (pos <= maxStart)
        {
            var searchWindow = span.Slice(pos, maxStart - pos + 1);
            var rel = isLetter
                ? searchWindow.IndexOfAny(upper, lower)
                : searchWindow.IndexOf(first);
            if (rel < 0)
                return -1;

            var candidate = pos + rel;
            if (tail.IsEmpty || Ascii.EqualsIgnoreCase(span.Slice(candidate + 1, tail.Length), tail))
                return candidate;

            pos = candidate + 1;
        }

        return -1;
    }

    private static int LastIndexOfAsciiIgnoreCase(ReadOnlySpan<byte> span, ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return span.Length;

        var maxStart = span.Length - value.Length;
        if (maxStart < 0)
            return -1;

        var first = value[0];
        var isLetter = (uint)((first | 0x20) - 'a') <= ('z' - 'a');
        var upper = (byte)(first & ~0x20);
        var lower = (byte)(first | 0x20);
        var tail = value[1..];
        var searchEnd = maxStart + 1;

        while (searchEnd > 0)
        {
            var searchWindow = span[..searchEnd];
            var candidate = isLetter
                ? searchWindow.LastIndexOfAny(upper, lower)
                : searchWindow.LastIndexOf(first);
            if (candidate < 0)
                return -1;

            if (tail.IsEmpty || Ascii.EqualsIgnoreCase(span.Slice(candidate + 1, tail.Length), tail))
                return candidate;

            searchEnd = candidate;
        }

        return -1;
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

    private static int IndexOfAnyWhiteSpaceCore(ReadOnlySpan<byte> span)
    {
        var offset = 0;
        while (offset < span.Length)
        {
            var rel = span[offset..].IndexOfAny(AsciiWhiteSpaceOrNonAscii);
            if (rel < 0)
                return -1;

            var idx = offset + rel;
            if (span[idx] < 0x80)
                return idx;

            if (Rune.DecodeFromUtf8(span[idx..], out var rune, out var consumed) == OperationStatus.Done && Rune.IsWhiteSpace(rune))
                return idx;

            offset = idx + consumed;
        }

        return -1;
    }

#if NET11_0_OR_GREATER
    private static int LastIndexOfAnyWhiteSpaceCore(ReadOnlySpan<byte> span)
    {
        var end = span.Length;
        while (end > 0)
        {
            var idx = span[..end].LastIndexOfAny(AsciiWhiteSpaceOrNonAscii);
            if (idx < 0)
                return -1;

            if (span[idx] < 0x80)
                return idx;

            var sliceEnd = idx + 1;
            var status = Rune.DecodeLastFromUtf8(span[..sliceEnd], out var rune, out var consumed);
            var runeStart = sliceEnd - consumed;
            if (status == OperationStatus.Done && Rune.IsWhiteSpace(rune))
                return runeStart;

            end = runeStart;
        }

        return -1;
    }
#endif

    private static int IndexOfAnyExceptWhiteSpaceCore(ReadOnlySpan<byte> span)
    {
        var idx = span.IndexOfAnyExcept(AsciiWhiteSpace);
        if (idx < 0)
            return -1;

        if (span[idx] < 0x80)
            return idx;

        while (idx < span.Length)
        {
            var b = span[idx];
            if (b < 0x80)
            {
                if (b != (byte)' ' && (uint)(b - (byte)'\t') > ((byte)'\r' - (byte)'\t'))
                    return idx;

                idx++;
            }
            else
            {
                if (Rune.DecodeFromUtf8(span[idx..], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
                    return idx;

                idx += consumed;
            }
        }

        return -1;
    }

    private static int FindLastNonWhiteSpace(ReadOnlySpan<byte> span, out int trimEndLength)
    {
        var idx = span.LastIndexOfAnyExcept(AsciiWhiteSpace);
        if (idx < 0)
        {
            trimEndLength = 0;
            return -1;
        }

        if (span[idx] < 0x80)
        {
            trimEndLength = idx + 1;
            return idx;
        }

        var end = idx + 1;
        while (end > 0)
        {
            var b = span[end - 1];
            if (b < 0x80)
            {
                if (b != (byte)' ' && (uint)(b - (byte)'\t') > ((byte)'\r' - (byte)'\t'))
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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<byte> TrimStartCore(ReadOnlySpan<byte> span)
    {
        var start = IndexOfAnyExceptWhiteSpaceCore(span);
        return start < 0 ? default : span[start..];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span<byte> TrimStartMutableCore(Span<byte> span)
    {
        var start = IndexOfAnyExceptWhiteSpaceCore(span);
        return start < 0 ? default : span[start..];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<byte> TrimEndCore(ReadOnlySpan<byte> span)
    {
        _ = FindLastNonWhiteSpace(span, out var len);
        return span[..len];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span<byte> TrimEndMutableCore(Span<byte> span)
    {
        _ = FindLastNonWhiteSpace(span, out var len);
        return span[..len];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<byte> TrimCore(ReadOnlySpan<byte> span)
    {
        var start = IndexOfAnyExceptWhiteSpaceCore(span);
        if (start < 0)
            return default;

        var sliced = span[start..];
        _ = FindLastNonWhiteSpace(sliced, out var len);
        return sliced[..len];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Span<byte> TrimMutableCore(Span<byte> span)
    {
        var start = IndexOfAnyExceptWhiteSpaceCore(span);
        if (start < 0)
            return default;

        var sliced = span[start..];
        _ = FindLastNonWhiteSpace(sliced, out var len);
        return sliced[..len];
    }

    private static Range TrimRange(ReadOnlySpan<byte> source, int start, int end)
    {
        var slice = source[start..end];
        var relStart = IndexOfAnyExceptWhiteSpaceCore(slice);
        if (relStart < 0)
            return end..end;

        var afterStart = slice[relStart..];
        _ = FindLastNonWhiteSpace(afterStart, out var len);
        var finalStart = start + relStart;
        return finalStart..(finalStart + len);
    }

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
                sepLength = 1;
                return sepIndex >= 0;

            case SplitMode.Sequence:
                sepIndex = slice.IndexOf(separators);
                sepLength = separators.Length;
                return sepIndex >= 0;

            case SplitMode.AnyByte:
                sepIndex = slice.IndexOfAny(separators);
                sepLength = 1;
                return sepIndex >= 0;

            case SplitMode.WhiteSpace:
                sepIndex = IndexOfAnyWhiteSpaceCore(slice);
                if (sepIndex < 0)
                {
                    sepLength = 0;
                    return false;
                }

                if (slice[sepIndex] < 0x80)
                {
                    sepLength = 1;
                }
                else
                {
                    _ = Rune.DecodeFromUtf8(slice[sepIndex..], out _, out sepLength);
                }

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
                destination[count++] = trim ? TrimRange(source, pos, source.Length) : pos..source.Length;
                return count;
            }

            if (!TryFindNextSeparator(source[pos..], mode, singleSeparator, separators, out var relSepIndex, out var sepLength))
            {
                var lastRange = trim ? TrimRange(source, pos, source.Length) : pos..source.Length;
                if (!removeEmpty || lastRange.End.Value > lastRange.Start.Value)
                {
                    destination[count++] = lastRange;
                }

                return count;
            }

            var segEnd = pos + relSepIndex;
            var candidate = trim ? TrimRange(source, pos, segEnd) : pos..segEnd;

            if (removeEmpty && candidate.End.Value == candidate.Start.Value)
            {
                pos = segEnd + sepLength;
                continue;
            }

            if (count == destination.Length - 1)
            {
                destination[count++] = trim ? TrimRange(source, pos, source.Length) : pos..source.Length;
                return count;
            }

            destination[count++] = candidate;
            pos = segEnd + sepLength;
        }
    }

#if NET11_0_OR_GREATER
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
        var stackSrc = source.Length <= 256 ? stackalloc char[256] : default;
        var stackDst = source.Length <= 256 ? stackalloc char[256] : default;

        try
        {
            var srcBuf = source.Length <= 256 ? stackSrc : (rentedSrc = ArrayPool<char>.Shared.Rent(source.Length));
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
            if (rentedSrc is not null) ArrayPool<char>.Shared.Return(rentedSrc);
            if (rentedDst is not null) ArrayPool<char>.Shared.Return(rentedDst);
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
        var stackCopy = source.Overlaps(destination) && source.Length <= 256
            ? stackalloc byte[256]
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
