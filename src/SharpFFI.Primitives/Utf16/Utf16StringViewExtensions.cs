using System.Buffers;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Provides standard library span extension methods for <see cref="ReadOnlyUtf16StringView"/> and <see cref="Utf16StringView"/>.
/// </summary>
public static class Utf16StringViewExtensions
{
    extension(ReadOnlyUtf16StringView view)
    {
        // --- IndexOf / LastIndexOf ---

        /// <summary>Searches for the specified character and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(char value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified character using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(char value, IEqualityComparer<char>? comparer) => view.Span.IndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified character sequence using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => view.Span.IndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence using the specified <see cref="StringComparison"/> and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType) => view.Span.IndexOf(value, comparisonType);

        /// <summary>Searches for the specified character and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(char value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified character using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(char value, IEqualityComparer<char>? comparer) => view.Span.LastIndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified character sequence using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => view.Span.LastIndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence using the specified <see cref="StringComparison"/> and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType) => view.Span.LastIndexOf(value, comparisonType);

        // --- IndexOfAny / LastIndexOfAny ---

        /// <summary>Searches for the first occurrence of either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1) => view.Span.IndexOfAny(value0, value1);

        /// <summary>Searches for the first occurrence of either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.IndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, char value2) => view.Span.IndexOfAny(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.IndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<char> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.IndexOfAny(values, comparer);

        /// <summary>Searches for the first occurrence of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<char> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any string in the specified <see cref="SearchValues{String}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<string> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the last occurrence of either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1) => view.Span.LastIndexOfAny(value0, value1);

        /// <summary>Searches for the last occurrence of either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, char value2) => view.Span.LastIndexOfAny(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<char> values) => view.Span.LastIndexOfAny(values);

        /// <summary>Searches for the last occurrence of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAny(values, comparer);

        /// <summary>Searches for the last occurrence of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(SearchValues<char> values) => view.Span.LastIndexOfAny(values);

        // --- IndexOfAnyExcept / LastIndexOfAnyExcept ---

        /// <summary>Searches for the first occurrence of any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value) => view.Span.IndexOfAnyExcept(value);

        /// <summary>Searches for the first occurrence of any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value, IEqualityComparer<char>? comparer) => view.Span.IndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the first occurrence of any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1) => view.Span.IndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the first occurrence of any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.IndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, char value2) => view.Span.IndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.IndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<char> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the first occurrence of any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.IndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the first occurrence of any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(SearchValues<char> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value) => view.Span.LastIndexOfAnyExcept(value);

        /// <summary>Searches for the last occurrence of any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the last occurrence of any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1) => view.Span.LastIndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the last occurrence of any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, char value2) => view.Span.LastIndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values) => view.Span.LastIndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.LastIndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the last occurrence of any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(SearchValues<char> values) => view.Span.LastIndexOfAnyExcept(values);

        // --- InRange / WhiteSpace IndexOf ---

        /// <summary>Searches for the first occurrence of any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyInRange(char lowInclusive, char highInclusive) => view.Span.IndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the first occurrence of any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.IndexOfAnyExceptInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyInRange(char lowInclusive, char highInclusive) => view.Span.LastIndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.LastIndexOfAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Searches for the first occurrence of any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyWhiteSpace() => view.Span.IndexOfAnyWhiteSpace();

        /// <summary>Searches for the first occurrence of any non-white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => view.Span.IndexOfAnyExceptWhiteSpace();

        /// <summary>Searches for the last occurrence of any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => view.Span.LastIndexOfAnyWhiteSpace();

        /// <summary>Searches for the last occurrence of any non-white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => view.Span.LastIndexOfAnyExceptWhiteSpace();
#endif

        // --- Contains / StartsWith / EndsWith / IsWhiteSpace ---

        /// <summary>Determines whether the view contains the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(char value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(char value, IEqualityComparer<char>? comparer) => view.Span.Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType) => view.Span.Contains(value, comparisonType);

        /// <summary>Determines whether the view contains either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1) => view.Span.ContainsAny(value0, value1);

        /// <summary>Determines whether the view contains either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.ContainsAny(value0, value1, comparer);

        /// <summary>Determines whether the view contains any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, char value2) => view.Span.ContainsAny(value0, value1, value2);

        /// <summary>Determines whether the view contains any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.ContainsAny(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<char> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.ContainsAny(values, comparer);

        /// <summary>Determines whether the view contains any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<char> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any string in the specified <see cref="SearchValues{String}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<string> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value) => view.Span.ContainsAnyExcept(value);

        /// <summary>Determines whether the view contains any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value, IEqualityComparer<char>? comparer) => view.Span.ContainsAnyExcept(value, comparer);

        /// <summary>Determines whether the view contains any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1) => view.Span.ContainsAnyExcept(value0, value1);

        /// <summary>Determines whether the view contains any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => view.Span.ContainsAnyExcept(value0, value1, comparer);

        /// <summary>Determines whether the view contains any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, char value2) => view.Span.ContainsAnyExcept(value0, value1, value2);

        /// <summary>Determines whether the view contains any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => view.Span.ContainsAnyExcept(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<char> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.ContainsAnyExcept(values, comparer);

        /// <summary>Determines whether the view contains any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(SearchValues<char> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyInRange(char lowInclusive, char highInclusive) => view.Span.ContainsAnyInRange(lowInclusive, highInclusive);

        /// <summary>Determines whether the view contains any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.ContainsAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Determines whether the view contains any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyWhiteSpace() => view.Span.ContainsAnyWhiteSpace();
#endif

        /// <summary>Determines whether the view is empty or composed entirely of white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => view.Span.IsWhiteSpace();

        /// <summary>Determines whether the beginning of the view matches the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(char value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(char value, IEqualityComparer<char>? comparer) => view.Span.StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => view.Span.StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType) => view.Span.StartsWith(value, comparisonType);

        /// <summary>Determines whether the end of the view matches the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(char value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(char value, IEqualityComparer<char>? comparer) => view.Span.EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => view.Span.EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType) => view.Span.EndsWith(value, comparisonType);

        // --- Equality / Comparison / Prefix / Count / Min / Max / BinarySearch / Overlaps ---

        /// <summary>Determines whether this view and the specified character sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<char> other, StringComparison comparisonType) => view.Span.Equals(other, comparisonType);

        /// <summary>Determines whether this view and the specified character sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<char> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified character sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<char> other, IEqualityComparer<char>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<char> other, StringComparison comparisonType) => view.Span.CompareTo(other, comparisonType);

        /// <summary>Compares this view lexicographically with the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<char> other) => view.Span.SequenceCompareTo(other);

        /// <summary>Compares this view with the specified character sequence using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<char> other, IComparer<char>? comparer) => view.Span.SequenceCompareTo(other, comparer);

        /// <summary>Determines the length of the common prefix shared with the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<char> other) => view.Span.CommonPrefixLength(other);

        /// <summary>Determines the length of the common prefix shared with the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<char> other, IEqualityComparer<char>? comparer) => view.Span.CommonPrefixLength(other, comparer);

        /// <summary>Counts the number of occurrences of the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(char value) => view.Span.Count(value);

        /// <summary>Counts the number of occurrences of the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(char value, IEqualityComparer<char>? comparer) => view.Span.Count(value, comparer);

        /// <summary>Counts the number of non-overlapping occurrences of the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<char> value) => view.Span.Count(value);

        /// <summary>Counts the number of non-overlapping occurrences of the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => view.Span.Count(value, comparer);

        /// <summary>Counts the number of occurrences of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(SearchValues<char> values) => view.Span.CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(params scoped ReadOnlySpan<char> values) => view.Span.CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => view.Span.CountAny(values, comparer);

#if NET11_0_OR_GREATER
        /// <summary>Returns the minimum character in the view, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Min() => view.Span.Min();

        /// <summary>Returns the minimum character in the view according to the specified comparer, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Min(IComparer<char>? comparer) => view.Span.Min(comparer);

        /// <summary>Returns the maximum character in the view, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Max() => view.Span.Max();

        /// <summary>Returns the maximum character in the view according to the specified comparer, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Max(IComparer<char>? comparer) => view.Span.Max(comparer);
#endif

        /// <summary>Searches an entire sorted view for a value using the specified <see cref="IComparable{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch(IComparable<char> comparable) => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for a value using the specified comparable instance.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparable>(TComparable comparable)
            where TComparable : IComparable<char>, allows ref struct
            => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified character using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(char value, TComparer comparer)
            where TComparer : IComparer<char>, allows ref struct
            => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified character span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<char> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified character span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<char> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        // --- Trim / TrimStart / TrimEnd ---

        /// <summary>Removes all leading and trailing white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView Trim() => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.Trim());

        /// <summary>Removes all leading and trailing occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView Trim(char trimChar) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.Trim(trimChar));

        /// <summary>Removes all leading and trailing occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView Trim(ReadOnlySpan<char> trimChars) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.Trim(trimChars));

        /// <summary>Removes all leading white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimStart() => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimStart());

        /// <summary>Removes all leading occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimStart(char trimChar) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimStart(trimChar));

        /// <summary>Removes all leading occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimStart(ReadOnlySpan<char> trimChars) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimStart(trimChars));

        /// <summary>Removes all trailing white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimEnd() => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimEnd());

        /// <summary>Removes all trailing occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimEnd(char trimChar) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimEnd(trimChar));

        /// <summary>Removes all trailing occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ReadOnlyUtf16StringView TrimEnd(ReadOnlySpan<char> trimChars) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span.TrimEnd(trimChars));

        // --- Split / SplitAny / EnumerateLines ---

        /// <summary>Returns an enumerator that iterates through ranges split by the specified character separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> Split(char separator) => view.Span.Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> Split(ReadOnlySpan<char> separator) => view.Span.Split(separator);

        /// <summary>Parses the view for the specified character separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, char separator, StringSplitOptions options = StringSplitOptions.None) => view.Span.Split(destination, separator, options);

        /// <summary>Parses the view for the specified sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<char> separator, StringSplitOptions options = StringSplitOptions.None) => view.Span.Split(destination, separator, options);

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified character separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> SplitAny([UnscopedRef] params ReadOnlySpan<char> separators) => view.Span.SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> SplitAny(SearchValues<char> separators) => view.Span.SplitAny(separators);

        /// <summary>Parses the view for any of the specified character separators, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None) => view.Span.SplitAny(destination, separators, options);

        /// <summary>Parses the view for any of the specified string separators, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [OverloadResolutionPriority(-1)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<string> separators, StringSplitOptions options = StringSplitOptions.None) => view.Span.SplitAny(destination, separators, options);

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SpanLineEnumerator EnumerateLines() => view.Span.EnumerateLines();

        // --- Case Conversion ---

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<char> destination, CultureInfo? culture) => view.Span.ToLower(destination, culture);

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<char> destination) => view.Span.ToLowerInvariant(destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<char> destination) => view.Span.ToLowerOrdinal(destination);
#endif

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<char> destination, CultureInfo? culture) => view.Span.ToUpper(destination, culture);

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<char> destination) => view.Span.ToUpperInvariant(destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<char> destination) => view.Span.ToUpperOrdinal(destination);
#endif

        // --- Copying Replace ---

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<char> destination, char oldValue, char newValue) => view.Span.Replace(destination, oldValue, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<char> destination, char oldValue, char newValue, IEqualityComparer<char>? comparer) => view.Span.Replace(destination, oldValue, newValue, comparer);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any character in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(Span<char> destination, SearchValues<char> values, char newValue) => view.Span.ReplaceAny(destination, values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any character not in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(Span<char> destination, SearchValues<char> values, char newValue) => view.Span.ReplaceAnyExcept(destination, values, newValue);

        // --- Unicode Normalization ---

        /// <summary>Indicates whether this view is in the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsNormalized(NormalizationForm normalizationForm = NormalizationForm.FormC) => view.Span.IsNormalized(normalizationForm);

        /// <summary>Gets the buffer length required to normalize this view into the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetNormalizedLength(NormalizationForm normalizationForm = NormalizationForm.FormC) => view.Span.GetNormalizedLength(normalizationForm);

        /// <summary>Attempts to normalize this view into <paramref name="destination"/> using the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryNormalize(Span<char> destination, out int charsWritten, NormalizationForm normalizationForm = NormalizationForm.FormC) => view.Span.TryNormalize(destination, out charsWritten, normalizationForm);

        // --- Collections ---

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<char> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf16StringView view)
    {
        // --- IndexOf / LastIndexOf ---

        /// <summary>Searches for the specified character and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(char value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified character using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value) => view.Span.IndexOf(value);

        /// <summary>Searches for the specified character sequence using the specified equality comparer and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence using the specified <see cref="StringComparison"/> and returns the index of its first occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOf(ReadOnlySpan<char> value, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).IndexOf(value, comparisonType);

        /// <summary>Searches for the specified character and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(char value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified character using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value) => view.Span.LastIndexOf(value);

        /// <summary>Searches for the specified character sequence using the specified equality comparer and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOf(value, comparer);

        /// <summary>Searches for the specified character sequence using the specified <see cref="StringComparison"/> and returns the index of its last occurrence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOf(ReadOnlySpan<char> value, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).LastIndexOf(value, comparisonType);

        // --- IndexOfAny / LastIndexOfAny ---

        /// <summary>Searches for the first occurrence of either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1) => view.Span.IndexOfAny(value0, value1);

        /// <summary>Searches for the first occurrence of either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, char value2) => view.Span.IndexOfAny(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<char> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAny(values, comparer);

        /// <summary>Searches for the first occurrence of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<char> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the first occurrence of any string in the specified <see cref="SearchValues{String}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAny(SearchValues<string> values) => view.Span.IndexOfAny(values);

        /// <summary>Searches for the last occurrence of either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1) => view.Span.LastIndexOfAny(value0, value1);

        /// <summary>Searches for the last occurrence of either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAny(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, char value2) => view.Span.LastIndexOfAny(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAny(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<char> values) => view.Span.LastIndexOfAny(values);

        /// <summary>Searches for the last occurrence of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAny(values, comparer);

        /// <summary>Searches for the last occurrence of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAny(SearchValues<char> values) => view.Span.LastIndexOfAny(values);

        // --- IndexOfAnyExcept / LastIndexOfAnyExcept ---

        /// <summary>Searches for the first occurrence of any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value) => view.Span.IndexOfAnyExcept(value);

        /// <summary>Searches for the first occurrence of any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the first occurrence of any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1) => view.Span.IndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the first occurrence of any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the first occurrence of any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, char value2) => view.Span.IndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the first occurrence of any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the first occurrence of any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<char> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the first occurrence of any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).IndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the first occurrence of any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExcept(SearchValues<char> values) => view.Span.IndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value) => view.Span.LastIndexOfAnyExcept(value);

        /// <summary>Searches for the last occurrence of any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyExcept(value, comparer);

        /// <summary>Searches for the last occurrence of any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1) => view.Span.LastIndexOfAnyExcept(value0, value1);

        /// <summary>Searches for the last occurrence of any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyExcept(value0, value1, comparer);

        /// <summary>Searches for the last occurrence of any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, char value2) => view.Span.LastIndexOfAnyExcept(value0, value1, value2);

        /// <summary>Searches for the last occurrence of any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyExcept(value0, value1, value2, comparer);

        /// <summary>Searches for the last occurrence of any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values) => view.Span.LastIndexOfAnyExcept(values);

        /// <summary>Searches for the last occurrence of any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyExcept(values, comparer);

        /// <summary>Searches for the last occurrence of any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExcept(SearchValues<char> values) => view.Span.LastIndexOfAnyExcept(values);

        // --- InRange / WhiteSpace IndexOf ---

        /// <summary>Searches for the first occurrence of any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyInRange(char lowInclusive, char highInclusive) => view.Span.IndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the first occurrence of any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.IndexOfAnyExceptInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyInRange(char lowInclusive, char highInclusive) => view.Span.LastIndexOfAnyInRange(lowInclusive, highInclusive);

        /// <summary>Searches for the last occurrence of any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.LastIndexOfAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Searches for the first occurrence of any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyWhiteSpace() => ((ReadOnlySpan<char>)view.Span).IndexOfAnyWhiteSpace();

        /// <summary>Searches for the first occurrence of any non-white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int IndexOfAnyExceptWhiteSpace() => ((ReadOnlySpan<char>)view.Span).IndexOfAnyExceptWhiteSpace();

        /// <summary>Searches for the last occurrence of any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyWhiteSpace() => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyWhiteSpace();

        /// <summary>Searches for the last occurrence of any non-white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int LastIndexOfAnyExceptWhiteSpace() => ((ReadOnlySpan<char>)view.Span).LastIndexOfAnyExceptWhiteSpace();
#endif

        // --- Contains / StartsWith / EndsWith / IsWhiteSpace ---

        /// <summary>Determines whether the view contains the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(char value) => view.Span.Contains(value);

        /// <summary>Determines whether the view contains the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Contains(value, comparer);

        /// <summary>Determines whether the view contains the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Contains(ReadOnlySpan<char> value, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).Contains(value, comparisonType);

        /// <summary>Determines whether the view contains either of the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1) => view.Span.ContainsAny(value0, value1);

        /// <summary>Determines whether the view contains either of the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAny(value0, value1, comparer);

        /// <summary>Determines whether the view contains any of the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, char value2) => view.Span.ContainsAny(value0, value1, value2);

        /// <summary>Determines whether the view contains any of the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAny(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<char> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAny(values, comparer);

        /// <summary>Determines whether the view contains any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<char> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any string in the specified <see cref="SearchValues{String}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAny(SearchValues<string> values) => view.Span.ContainsAny(values);

        /// <summary>Determines whether the view contains any character other than the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value) => view.Span.ContainsAnyExcept(value);

        /// <summary>Determines whether the view contains any character other than the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAnyExcept(value, comparer);

        /// <summary>Determines whether the view contains any character other than the two specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1) => view.Span.ContainsAnyExcept(value0, value1);

        /// <summary>Determines whether the view contains any character other than the two specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAnyExcept(value0, value1, comparer);

        /// <summary>Determines whether the view contains any character other than the three specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, char value2) => view.Span.ContainsAnyExcept(value0, value1, value2);

        /// <summary>Determines whether the view contains any character other than the three specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(char value0, char value1, char value2, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAnyExcept(value0, value1, value2, comparer);

        /// <summary>Determines whether the view contains any character other than the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<char> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any character other than the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).ContainsAnyExcept(values, comparer);

        /// <summary>Determines whether the view contains any character outside the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExcept(SearchValues<char> values) => view.Span.ContainsAnyExcept(values);

        /// <summary>Determines whether the view contains any character in the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyInRange(char lowInclusive, char highInclusive) => view.Span.ContainsAnyInRange(lowInclusive, highInclusive);

        /// <summary>Determines whether the view contains any character outside the inclusive range.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyExceptInRange(char lowInclusive, char highInclusive) => view.Span.ContainsAnyExceptInRange(lowInclusive, highInclusive);

#if NET11_0_OR_GREATER
        /// <summary>Determines whether the view contains any white-space character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool ContainsAnyWhiteSpace() => ((ReadOnlySpan<char>)view.Span).ContainsAnyWhiteSpace();
#endif

        /// <summary>Determines whether the view is empty or composed entirely of white-space characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsWhiteSpace() => ((ReadOnlySpan<char>)view.Span).IsWhiteSpace();

        /// <summary>Determines whether the beginning of the view matches the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(char value) => ((ReadOnlySpan<char>)view.Span).StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value) => view.Span.StartsWith(value);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).StartsWith(value, comparer);

        /// <summary>Determines whether the beginning of the view matches the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool StartsWith(ReadOnlySpan<char> value, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).StartsWith(value, comparisonType);

        /// <summary>Determines whether the end of the view matches the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(char value) => ((ReadOnlySpan<char>)view.Span).EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value) => view.Span.EndsWith(value);

        /// <summary>Determines whether the end of the view matches the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).EndsWith(value, comparer);

        /// <summary>Determines whether the end of the view matches the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool EndsWith(ReadOnlySpan<char> value, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).EndsWith(value, comparisonType);

        // --- Equality / Comparison / Prefix / Count / Min / Max / BinarySearch / Overlaps ---

        /// <summary>Determines whether this view and the specified character sequence are equal using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Equals(ReadOnlySpan<char> other, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).Equals(other, comparisonType);

        /// <summary>Determines whether this view and the specified character sequence contain identical elements.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<char> other) => view.Span.SequenceEqual(other);

        /// <summary>Determines whether this view and the specified character sequence contain equal elements using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool SequenceEqual(ReadOnlySpan<char> other, IEqualityComparer<char>? comparer) => view.Span.SequenceEqual(other, comparer);

        /// <summary>Compares this view with the specified character sequence using the specified <see cref="StringComparison"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CompareTo(ReadOnlySpan<char> other, StringComparison comparisonType) => ((ReadOnlySpan<char>)view.Span).CompareTo(other, comparisonType);

        /// <summary>Compares this view lexicographically with the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<char> other) => view.Span.SequenceCompareTo(other);

        /// <summary>Compares this view with the specified character sequence using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SequenceCompareTo(ReadOnlySpan<char> other, IComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).SequenceCompareTo(other, comparer);

        /// <summary>Determines the length of the common prefix shared with the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<char> other) => view.Span.CommonPrefixLength(other);

        /// <summary>Determines the length of the common prefix shared with the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CommonPrefixLength(ReadOnlySpan<char> other, IEqualityComparer<char>? comparer) => view.Span.CommonPrefixLength(other, comparer);

        /// <summary>Counts the number of occurrences of the specified character.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(char value) => view.Span.Count(value);

        /// <summary>Counts the number of occurrences of the specified character using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(char value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Count(value, comparer);

        /// <summary>Counts the number of non-overlapping occurrences of the specified character sequence.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<char> value) => view.Span.Count(value);

        /// <summary>Counts the number of non-overlapping occurrences of the specified character sequence using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Count(ReadOnlySpan<char> value, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Count(value, comparer);

        /// <summary>Counts the number of occurrences of any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(SearchValues<char> values) => ((ReadOnlySpan<char>)view.Span).CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified characters.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(params scoped ReadOnlySpan<char> values) => ((ReadOnlySpan<char>)view.Span).CountAny(values);

        /// <summary>Counts the number of occurrences of any of the specified characters using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int CountAny(ReadOnlySpan<char> values, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).CountAny(values, comparer);

#if NET11_0_OR_GREATER
        /// <summary>Returns the minimum character in the view, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Min() => ((ReadOnlySpan<char>)view.Span).Min();

        /// <summary>Returns the minimum character in the view according to the specified comparer, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Min(IComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Min(comparer);

        /// <summary>Returns the maximum character in the view, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Max() => ((ReadOnlySpan<char>)view.Span).Max();

        /// <summary>Returns the maximum character in the view according to the specified comparer, or <c>'\0'</c> if empty.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public char Max(IComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Max(comparer);
#endif

        /// <summary>Searches an entire sorted view for a value using the specified <see cref="IComparable{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch(IComparable<char> comparable) => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for a value using the specified comparable instance.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparable>(TComparable comparable)
            where TComparable : IComparable<char>, allows ref struct
            => view.Span.BinarySearch(comparable);

        /// <summary>Searches an entire sorted view for the specified character using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int BinarySearch<TComparer>(char value, TComparer comparer)
            where TComparer : IComparer<char>, allows ref struct
            => view.Span.BinarySearch(value, comparer);

        /// <summary>Determines whether this view overlaps in memory with the specified character span.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<char> other) => view.Span.Overlaps(other);

        /// <summary>Determines whether this view overlaps in memory with the specified character span and outputs the element offset.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Overlaps(ReadOnlySpan<char> other, out int elementOffset) => view.Span.Overlaps(other, out elementOffset);

        // --- Trim / TrimStart / TrimEnd ---

        /// <summary>Removes all leading and trailing white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView Trim() => Utf16StringView.FromUtf16Span(view.Span.Trim());

        /// <summary>Removes all leading and trailing occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView Trim(char trimChar) => Utf16StringView.FromUtf16Span(view.Span.Trim(trimChar));

        /// <summary>Removes all leading and trailing occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView Trim(ReadOnlySpan<char> trimChars) => Utf16StringView.FromUtf16Span(view.Span.Trim(trimChars));

        /// <summary>Removes all leading white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimStart() => Utf16StringView.FromUtf16Span(view.Span.TrimStart());

        /// <summary>Removes all leading occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimStart(char trimChar) => Utf16StringView.FromUtf16Span(view.Span.TrimStart(trimChar));

        /// <summary>Removes all leading occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimStart(ReadOnlySpan<char> trimChars) => Utf16StringView.FromUtf16Span(view.Span.TrimStart(trimChars));

        /// <summary>Removes all trailing white-space characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimEnd() => Utf16StringView.FromUtf16Span(view.Span.TrimEnd());

        /// <summary>Removes all trailing occurrences of the specified character from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimEnd(char trimChar) => Utf16StringView.FromUtf16Span(view.Span.TrimEnd(trimChar));

        /// <summary>Removes all trailing occurrences of a set of characters from the view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Utf16StringView TrimEnd(ReadOnlySpan<char> trimChars) => Utf16StringView.FromUtf16Span(view.Span.TrimEnd(trimChars));

        // --- Split / SplitAny / EnumerateLines ---

        /// <summary>Returns an enumerator that iterates through ranges split by the specified character separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> Split(char separator) => ((ReadOnlySpan<char>)view.Span).Split(separator);

        /// <summary>Returns an enumerator that iterates through ranges split by the specified sequence separator.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> Split(ReadOnlySpan<char> separator) => ((ReadOnlySpan<char>)view.Span).Split(separator);

        /// <summary>Parses the view for the specified character separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, char separator, StringSplitOptions options = StringSplitOptions.None) => ((ReadOnlySpan<char>)view.Span).Split(destination, separator, options);

        /// <summary>Parses the view for the specified sequence separator, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int Split(Span<Range> destination, scoped ReadOnlySpan<char> separator, StringSplitOptions options = StringSplitOptions.None) => ((ReadOnlySpan<char>)view.Span).Split(destination, separator, options);

        /// <summary>Returns an enumerator that iterates through ranges split by any of the specified character separators.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> SplitAny([UnscopedRef] params ReadOnlySpan<char> separators) => ((ReadOnlySpan<char>)view.Span).SplitAny(separators);

        /// <summary>Returns an enumerator that iterates through ranges split by any character in the specified <see cref="SearchValues{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public MemoryExtensions.SpanSplitEnumerator<char> SplitAny(SearchValues<char> separators) => ((ReadOnlySpan<char>)view.Span).SplitAny(separators);

        /// <summary>Parses the view for any of the specified character separators, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<char> separators, StringSplitOptions options = StringSplitOptions.None) => ((ReadOnlySpan<char>)view.Span).SplitAny(destination, separators, options);

        /// <summary>Parses the view for any of the specified string separators, populating <paramref name="destination"/> with the resulting ranges.</summary>
        [OverloadResolutionPriority(-1)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int SplitAny(Span<Range> destination, scoped ReadOnlySpan<string> separators, StringSplitOptions options = StringSplitOptions.None) => ((ReadOnlySpan<char>)view.Span).SplitAny(destination, separators, options);

        /// <summary>Returns an enumerator that iterates through the lines of this view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SpanLineEnumerator EnumerateLines() => view.Span.EnumerateLines();

        // --- Case Conversion ---

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using the specified culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLower(Span<char> destination, CultureInfo? culture) => ((ReadOnlySpan<char>)view.Span).ToLower(destination, culture);

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using the invariant culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerInvariant(Span<char> destination) => ((ReadOnlySpan<char>)view.Span).ToLowerInvariant(destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to lowercase using ordinal casing rules.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToLowerOrdinal(Span<char> destination) => ((ReadOnlySpan<char>)view.Span).ToLowerOrdinal(destination);
#endif

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using the specified culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpper(Span<char> destination, CultureInfo? culture) => ((ReadOnlySpan<char>)view.Span).ToUpper(destination, culture);

        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using the invariant culture.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperInvariant(Span<char> destination) => ((ReadOnlySpan<char>)view.Span).ToUpperInvariant(destination);

#if NET11_0_OR_GREATER
        /// <summary>Copies the characters from this view to <paramref name="destination"/>, converting each to uppercase using ordinal casing rules.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int ToUpperOrdinal(Span<char> destination) => ((ReadOnlySpan<char>)view.Span).ToUpperOrdinal(destination);
#endif

        // --- In-Place & Copying Replace / Reverse / Sort ---

        /// <summary>Replaces all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(char oldValue, char newValue) => view.Span.Replace(oldValue, newValue);

        /// <summary>Replaces all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> in place using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(char oldValue, char newValue, IEqualityComparer<char>? comparer) => view.Span.Replace(oldValue, newValue, comparer);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<char> destination, char oldValue, char newValue) => ((ReadOnlySpan<char>)view.Span).Replace(destination, oldValue, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of <paramref name="oldValue"/> with <paramref name="newValue"/> using an equality comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Replace(Span<char> destination, char oldValue, char newValue, IEqualityComparer<char>? comparer) => ((ReadOnlySpan<char>)view.Span).Replace(destination, oldValue, newValue, comparer);

        /// <summary>Replaces all occurrences of any character in <paramref name="values"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(SearchValues<char> values, char newValue) => view.Span.ReplaceAny(values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any character in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAny(Span<char> destination, SearchValues<char> values, char newValue) => ((ReadOnlySpan<char>)view.Span).ReplaceAny(destination, values, newValue);

        /// <summary>Replaces all occurrences of any character not in <paramref name="values"/> with <paramref name="newValue"/> in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(SearchValues<char> values, char newValue) => view.Span.ReplaceAnyExcept(values, newValue);

        /// <summary>Copies the view to <paramref name="destination"/>, replacing all occurrences of any character not in <paramref name="values"/> with <paramref name="newValue"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void ReplaceAnyExcept(Span<char> destination, SearchValues<char> values, char newValue) => ((ReadOnlySpan<char>)view.Span).ReplaceAnyExcept(destination, values, newValue);

        /// <summary>Reverses the sequence of characters in the view in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reverse() => view.Span.Reverse();

        /// <summary>Sorts the characters in the view in place using the default comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort() => view.Span.Sort();

        /// <summary>Sorts the characters in the view in place using the specified comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TComparer>(TComparer comparer)
            where TComparer : IComparer<char>
            => view.Span.Sort(comparer);

        /// <summary>Sorts the characters in the view in place using the specified comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort(Comparison<char> comparison) => view.Span.Sort(comparison);

        /// <summary>Sorts a pair of spans (this view containing the keys and <paramref name="items"/> containing the corresponding values) in place.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items) => view.Span.Sort(items);

        /// <summary>Sorts a pair of spans in place using the specified key comparer.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue, TComparer>(Span<TValue> items, TComparer comparer)
            where TComparer : IComparer<char>
            => view.Span.Sort(items, comparer);

        /// <summary>Sorts a pair of spans in place using the specified key comparison delegate.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Sort<TValue>(Span<TValue> items, Comparison<char> comparison) => view.Span.Sort(items, comparison);

        // --- Unicode Normalization ---

        /// <summary>Indicates whether this view is in the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool IsNormalized(NormalizationForm normalizationForm = NormalizationForm.FormC) => ((ReadOnlySpan<char>)view.Span).IsNormalized(normalizationForm);

        /// <summary>Gets the buffer length required to normalize this view into the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public int GetNormalizedLength(NormalizationForm normalizationForm = NormalizationForm.FormC) => ((ReadOnlySpan<char>)view.Span).GetNormalizedLength(normalizationForm);

        /// <summary>Attempts to normalize this view into <paramref name="destination"/> using the specified Unicode normalization form.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryNormalize(Span<char> destination, out int charsWritten, NormalizationForm normalizationForm = NormalizationForm.FormC) => ((ReadOnlySpan<char>)view.Span).TryNormalize(destination, out charsWritten, normalizationForm);

        // --- Collections ---

        /// <summary>Copies the contents of this view into a new <see cref="ImmutableArray{Char}"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ImmutableArray<char> ToImmutableArray() => view.Span.ToImmutableArray();
    }

    extension(Utf16StringView destination)
    {
        // --- TryWrite ---

        /// <summary>Writes the specified interpolated string into the character view.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(
            [InterpolatedStringHandlerArgument("destination")] ref MemoryExtensions.TryWriteInterpolatedStringHandler handler,
            out int charsWritten)
            => destination.Span.TryWrite(ref handler, out charsWritten);

        /// <summary>Writes the specified interpolated string into the character view using the specified format provider.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(
            IFormatProvider? provider,
            [InterpolatedStringHandlerArgument("destination", "provider")] ref MemoryExtensions.TryWriteInterpolatedStringHandler handler,
            out int charsWritten)
            => destination.Span.TryWrite(provider, ref handler, out charsWritten);

        /// <summary>Writes the formatted representation of one argument into the character view using a <see cref="CompositeFormat"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite<TArg0>(IFormatProvider? provider, CompositeFormat format, out int charsWritten, TArg0 arg0)
            => destination.Span.TryWrite(provider, format, out charsWritten, arg0);

        /// <summary>Writes the formatted representation of two arguments into the character view using a <see cref="CompositeFormat"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite<TArg0, TArg1>(IFormatProvider? provider, CompositeFormat format, out int charsWritten, TArg0 arg0, TArg1 arg1)
            => destination.Span.TryWrite(provider, format, out charsWritten, arg0, arg1);

        /// <summary>Writes the formatted representation of three arguments into the character view using a <see cref="CompositeFormat"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite<TArg0, TArg1, TArg2>(IFormatProvider? provider, CompositeFormat format, out int charsWritten, TArg0 arg0, TArg1 arg1, TArg2 arg2)
            => destination.Span.TryWrite(provider, format, out charsWritten, arg0, arg1, arg2);

        /// <summary>Writes the formatted representation of an object array into the character view using a <see cref="CompositeFormat"/>.</summary>
        [OverloadResolutionPriority(-1)]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(IFormatProvider? provider, CompositeFormat format, out int charsWritten, params object?[] args)
            => destination.Span.TryWrite(provider, format, out charsWritten, args);

        /// <summary>Writes the formatted representation of a span of objects into the character view using a <see cref="CompositeFormat"/>.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(IFormatProvider? provider, CompositeFormat format, out int charsWritten, params scoped ReadOnlySpan<object?> args)
            => destination.Span.TryWrite(provider, format, out charsWritten, args);
    }
}
