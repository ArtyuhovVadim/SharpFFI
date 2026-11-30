using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides standard library span extension methods for <see cref="ReadOnlyUtf8StringView"/> and <see cref="Utf8StringView"/>.
/// </summary>
public static class Utf8StringViewExtensions
{
    extension(ReadOnlyUtf8StringView view)
    {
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
        public int IndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.IndexOf(view.Span, value, comparisonType);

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
        public int LastIndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.LastIndexOf(view.Span, value, comparisonType);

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
        public int IndexOfAnyWhiteSpace() => Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace(view.Span);

        /// <summary>Searches for the first occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => Utf8WhiteSpaceHelper.IndexOfAnyExceptWhiteSpace(view.Span);

        /// <summary>Searches for the last occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace(view.Span);

        /// <summary>Searches for the last occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => Utf8WhiteSpaceHelper.LastIndexOfAnyExceptWhiteSpace(view.Span);
#endif

        /// <summary>Determines whether the view contains the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value, IEqualityComparer<byte>? comparer) => view.Span.Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.Contains(view.Span, value, comparisonType);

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
        public bool ContainsAnyWhiteSpace() => Utf8WhiteSpaceHelper.ContainsAnyWhiteSpace(view.Span);
#endif

        /// <summary>Determines whether the view is empty or composed entirely of Unicode white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => Utf8WhiteSpaceHelper.IsWhiteSpace(view.Span);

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
        public bool StartsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.StartsWith(view.Span, value, comparisonType);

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
        public bool EndsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.EndsWith(view.Span, value, comparisonType);

        /// <summary>Determines whether this view and the specified UTF-8 byte sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<byte> other, StringComparison comparisonType) => Utf8ComparisonHelper.Equals(view.Span, other, comparisonType);

        /// <summary>Determines whether this view and the specified byte sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified byte sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<byte> other, StringComparison comparisonType) => Utf8ComparisonHelper.CompareTo(view.Span, other, comparisonType);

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
        public int BinarySearch<TComparable>(TComparable comparable) where TComparable : IComparable<byte>, allows ref struct => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified byte using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(byte value, TComparer comparer) where TComparer : IComparer<byte>, allows ref struct => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        /// <summary>Removes all leading and trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim() => ReadOnlyUtf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.Trim(view.Span));

        /// <summary>Removes all leading and trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.Trim(trimByte));

        /// <summary>Removes all leading and trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView Trim(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.Trim(trimBytes));

        /// <summary>Removes all leading Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart() => ReadOnlyUtf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.TrimStart(view.Span));

        /// <summary>Removes all leading occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimStart(trimByte));

        /// <summary>Removes all leading occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimStart(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimStart(trimBytes));

        /// <summary>Removes all trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd() => ReadOnlyUtf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.TrimEnd(view.Span));

        /// <summary>Removes all trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd(byte trimByte) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimEnd(trimByte));

        /// <summary>Removes all trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf8StringView TrimEnd(ReadOnlySpan<byte> trimBytes) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span.TrimEnd(trimBytes));

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(byte separator) => view.Span.Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(ReadOnlySpan<byte> separator) => view.Span.Split(separator);

        /// <summary>Parses the view for the specified byte separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, byte separator, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.Split(view.Span, destination, separator, options);

        /// <summary>Parses the view for the specified byte sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<byte> separator, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.Split(view.Span, destination, separator, options);

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified byte separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny([UnscopedRef] params ReadOnlySpan<byte> separators) => view.Span.SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny(SearchValues<byte> separators) => view.Span.SplitAny(separators);

        /// <summary>Parses the view for any of the specified byte separators (or Unicode white-space if <paramref name="separators"/> is empty), populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.SplitAny(view.Span, destination, separators, options);

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8LineEnumerator EnumerateLines() => new(view.Span);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<byte> destination, CultureInfo? culture) => Utf8CaseHelper.ToLower(view.Span, destination, culture);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<byte> destination) => Utf8CaseHelper.ToLowerInvariant(view.Span, destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<byte> destination) => Utf8CaseHelper.ToLowerOrdinal(view.Span, destination);
#endif

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<byte> destination, CultureInfo? culture) => Utf8CaseHelper.ToUpper(view.Span, destination, culture);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<byte> destination) => Utf8CaseHelper.ToUpperInvariant(view.Span, destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<byte> destination) => Utf8CaseHelper.ToUpperOrdinal(view.Span, destination);
#endif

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

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<byte> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf8StringView view)
    {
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
        public int IndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.IndexOf(view.Span, value, comparisonType);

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
        public int LastIndexOf(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.LastIndexOf(view.Span, value, comparisonType);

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
        public int IndexOfAnyWhiteSpace() => Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace(view.Span);

        /// <summary>Searches for the first occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => Utf8WhiteSpaceHelper.IndexOfAnyExceptWhiteSpace(view.Span);

        /// <summary>Searches for the last occurrence of any Unicode white-space character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace(view.Span);

        /// <summary>Searches for the last occurrence of any non-white-space byte or character and returns its starting byte index.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => Utf8WhiteSpaceHelper.LastIndexOfAnyExceptWhiteSpace(view.Span);
#endif

        /// <summary>Determines whether the view contains the specified byte.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified byte using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(byte value, IEqualityComparer<byte>? comparer) => ((ReadOnlySpan<byte>)view.Span).Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.Contains(view.Span, value, comparisonType);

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
        public bool ContainsAnyWhiteSpace() => Utf8WhiteSpaceHelper.ContainsAnyWhiteSpace(view.Span);
#endif

        /// <summary>Determines whether the view is empty or composed entirely of Unicode white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => Utf8WhiteSpaceHelper.IsWhiteSpace(view.Span);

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
        public bool StartsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.StartsWith(view.Span, value, comparisonType);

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
        public bool EndsWith(ReadOnlySpan<byte> value, StringComparison comparisonType) => Utf8ComparisonHelper.EndsWith(view.Span, value, comparisonType);

        /// <summary>Determines whether this view and the specified UTF-8 byte sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<byte> other, StringComparison comparisonType) => Utf8ComparisonHelper.Equals(view.Span, other, comparisonType);

        /// <summary>Determines whether this view and the specified byte sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified byte sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<byte> other, IEqualityComparer<byte>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<byte> other, StringComparison comparisonType) => Utf8ComparisonHelper.CompareTo(view.Span, other, comparisonType);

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
        public int BinarySearch<TComparable>(TComparable comparable) where TComparable : IComparable<byte>, allows ref struct => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified byte using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(byte value, TComparer comparer) where TComparer : IComparer<byte>, allows ref struct => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified byte span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<byte> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        /// <summary>Removes all leading and trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim() => Utf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.Trim(view.Span));

        /// <summary>Removes all leading and trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.Trim(trimByte));

        /// <summary>Removes all leading and trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView Trim(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.Trim(trimBytes));

        /// <summary>Removes all leading Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart() => Utf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.TrimStart(view.Span));

        /// <summary>Removes all leading occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.TrimStart(trimByte));

        /// <summary>Removes all leading occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimStart(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.TrimStart(trimBytes));

        /// <summary>Removes all trailing Unicode white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd() => Utf8StringView.FromUtf8Span(Utf8WhiteSpaceHelper.TrimEnd(view.Span));

        /// <summary>Removes all trailing occurrences of the specified byte from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd(byte trimByte) => Utf8StringView.FromUtf8Span(view.Span.TrimEnd(trimByte));

        /// <summary>Removes all trailing occurrences of a set of bytes from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8StringView TrimEnd(ReadOnlySpan<byte> trimBytes) => Utf8StringView.FromUtf8Span(view.Span.TrimEnd(trimBytes));

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(byte separator) => ((ReadOnlySpan<byte>)view.Span).Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified byte sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> Split(ReadOnlySpan<byte> separator) => ((ReadOnlySpan<byte>)view.Span).Split(separator);

        /// <summary>Parses the view for the specified byte separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, byte separator, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.Split(view.Span, destination, separator, options);

        /// <summary>Parses the view for the specified byte sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<byte> separator, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.Split(view.Span, destination, separator, options);

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified byte separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny([UnscopedRef] params ReadOnlySpan<byte> separators) => ((ReadOnlySpan<byte>)view.Span).SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any byte in the specified <see cref="SearchValues{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<byte> SplitAny(SearchValues<byte> separators) => ((ReadOnlySpan<byte>)view.Span).SplitAny(separators);

        /// <summary>Parses the view for any of the specified byte separators (or Unicode white-space if <paramref name="separators"/> is empty), populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<byte> separators, StringSplitOptions options = StringSplitOptions.None) => Utf8SplitHelper.SplitAny(view.Span, destination, separators, options);

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf8LineEnumerator EnumerateLines() => new(view.Span);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<byte> destination, CultureInfo? culture) => Utf8CaseHelper.ToLower(view.Span, destination, culture);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<byte> destination) => Utf8CaseHelper.ToLowerInvariant(view.Span, destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<byte> destination) => Utf8CaseHelper.ToLowerOrdinal(view.Span, destination);
#endif

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<byte> destination, CultureInfo? culture) => Utf8CaseHelper.ToUpper(view.Span, destination, culture);

        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<byte> destination) => Utf8CaseHelper.ToUpperInvariant(view.Span, destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the UTF-8 characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules, or returns <c>-1</c> if <paramref name="destination"/> is too small.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<byte> destination) => Utf8CaseHelper.ToUpperOrdinal(view.Span, destination);
#endif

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
        public void Sort<TComparer>(TComparer comparer) where TComparer : IComparer<byte> => view.Span.Sort(comparer);

        /// <summary>Sorts the bytes in the view in place using the specified comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort(Comparison<byte> comparison) => view.Span.Sort(comparison);

        /// <summary>Sorts a pair of spans (this view containing the keys and <paramref name="items"/> containing the corresponding values) in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items) => view.Span.Sort(items);

        /// <summary>Sorts a pair of spans in place using the specified key comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue, TComparer>(Span<TValue> items, TComparer comparer) where TComparer : IComparer<byte> => view.Span.Sort(items, comparer);

        /// <summary>Sorts a pair of spans in place using the specified key comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items, Comparison<byte> comparison) => view.Span.Sort(items, comparison);

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Byte}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<byte> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf8StringView destination)
    {
        /// <summary>Writes the specified interpolated string as UTF-8 into the byte view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite([InterpolatedStringHandlerArgument("destination")] ref System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler handler, out int bytesWritten) => System.Text.Unicode.Utf8.TryWrite(destination.Span, ref handler, out bytesWritten);

        /// <summary>Writes the specified interpolated string as UTF-8 into the byte view using the specified format provider.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(IFormatProvider? provider, [InterpolatedStringHandlerArgument("destination", "provider")] ref System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler handler, out int bytesWritten) => System.Text.Unicode.Utf8.TryWrite(destination.Span, provider, ref handler, out bytesWritten);
    }
}
