using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

namespace SharpFFI.Primitives;

/// <summary>
/// Represents an 8-bit boolean value compatible with C <c>bool</c> / <c>_Bool</c> and C++ <c>bool</c> ABIs.
/// </summary>
/// <remarks>
/// Occupies 1 byte in memory. Any non-zero underlying byte value is treated as <see langword="true"/>,
/// and marshalling via <see cref="Bool8Marshaller"/> in <see cref="LibraryImportAttribute"/> signatures normalizes non-zero unmanaged values to <c>1</c>.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
[NativeMarshalling(typeof(Bool8Marshaller))]
public readonly struct Bool8 :
    IEquatable<Bool8>,
    IComparable<Bool8>,
    IComparable,
    IComparisonOperators<Bool8, Bool8, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable,
    ISpanParsable<Bool8>,
    IUtf8SpanParsable<Bool8>
{
    /// <summary>
    /// Gets the canonical <see langword="false"/> value (<c>0</c>).
    /// </summary>
    public static Bool8 False => default;

    /// <summary>
    /// Gets the canonical <see langword="true"/> value (<c>1</c>).
    /// </summary>
    public static Bool8 True => new(true);

    /// <summary>
    /// Gets the underlying 8-bit value (1 for <see langword="true"/>, 0 for <see langword="false"/>).
    /// </summary>
    public readonly byte Value;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool8"/> struct from a managed <see cref="bool"/>.
    /// </summary>
    /// <param name="value">The boolean value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool8(bool value) => Value = value ? (byte)1 : (byte)0;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool8"/> struct from a raw unsigned byte value.
    /// Non-zero values are normalized to 1 (<see langword="true"/>).
    /// </summary>
    /// <param name="value">The byte value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool8(byte value) => Value = value != 0 ? (byte)1 : (byte)0;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool8"/> struct from a raw signed byte value.
    /// Non-zero values are normalized to 1 (<see langword="true"/>).
    /// </summary>
    /// <param name="value">The signed byte value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool8(sbyte value) => Value = value != 0 ? (byte)1 : (byte)0;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool8"/> struct from a <see cref="Bool32"/> value.
    /// </summary>
    /// <param name="value">The 32-bit boolean value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool8(Bool32 value) => Value = value.Value != 0 ? (byte)1 : (byte)0;

    /// <summary>
    /// Indicates whether the current instance is equal to another <see cref="Bool8"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool8"/> to compare with this instance.</param>
    /// <returns><see langword="true"/> if both instances represent the same truth value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Bool8 other) => (Value != 0) == (other.Value != 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Bool8 other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => Value != 0 ? 1 : 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => Value != 0 ? bool.TrueString : bool.FalseString;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool8"/> instance into the provided span of characters.
    /// </summary>
    /// <param name="destination">The span in which to write this instance's value formatted as a span of characters.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters that were written in <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => (Value != 0).TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool8"/> instance as UTF-8 bytes into the provided span.
    /// </summary>
    /// <param name="utf8Destination">The span in which to write this instance's value formatted as UTF-8 bytes.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes that were written in <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten)
    {
        var literal = Value != 0 ? "True"u8 : "False"u8;
        if (!literal.TryCopyTo(utf8Destination))
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = literal.Length;
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Converts the specified string representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="value">A string containing the value to convert.</param>
    /// <returns>A <see cref="Bool8"/> equivalent to the value contained in <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="value"/> is not equivalent to <see cref="bool.TrueString"/> or <see cref="bool.FalseString"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool8 Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Bool8(bool.Parse(value));
    }

    /// <summary>
    /// Converts the specified span representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="value">A character span containing the value to convert.</param>
    /// <returns>A <see cref="Bool8"/> equivalent to the value contained in <paramref name="value"/>.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not equivalent to <see cref="bool.TrueString"/> or <see cref="bool.FalseString"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool8 Parse(ReadOnlySpan<char> value) => new(bool.Parse(value));

    /// <summary>
    /// Converts the specified UTF-8 byte span representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="utf8Text">A UTF-8 byte span containing the value to convert.</param>
    /// <returns>A <see cref="Bool8"/> equivalent to the value contained in <paramref name="utf8Text"/>.</returns>
    /// <exception cref="FormatException"><paramref name="utf8Text"/> is not equivalent to <c>"True"</c> or <c>"False"</c>.</exception>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool8 Parse(ReadOnlySpan<byte> utf8Text) => TryParse(utf8Text, out var result) ? result : throw new FormatException("String was not recognized as a valid Boolean.");

    /// <summary>
    /// Tries to convert the specified string representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="value">A string containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool8"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse([NotNullWhen(true)] string? value, out Bool8 result)
    {
        if (bool.TryParse(value, out var parsed))
        {
            result = new Bool8(parsed);
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Tries to convert the specified character span representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="value">A character span containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool8"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> value, out Bool8 result)
    {
        if (bool.TryParse(value, out var parsed))
        {
            result = new Bool8(parsed);
            return true;
        }

        result = default;
        return false;
    }

    /// <summary>
    /// Tries to convert the specified UTF-8 byte span representation of a logical value to its <see cref="Bool8"/> equivalent.
    /// </summary>
    /// <param name="utf8Text">A UTF-8 byte span containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool8"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="utf8Text"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [OverloadResolutionPriority(-1)]
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out Bool8 result)
    {
        utf8Text = TrimWhiteSpaceAndNull(utf8Text);

        if (Ascii.EqualsIgnoreCase(utf8Text, "True"u8))
        {
            result = new Bool8(true);
            return true;
        }

        if (Ascii.EqualsIgnoreCase(utf8Text, "False"u8))
        {
            result = new Bool8(false);
            return true;
        }

        result = default;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ReadOnlySpan<byte> TrimWhiteSpaceAndNull(ReadOnlySpan<byte> utf8Text)
    {
        while (!utf8Text.IsEmpty)
        {
            if (Rune.DecodeFromUtf8(utf8Text, out var rune, out var consumed) != System.Buffers.OperationStatus.Done || (!Rune.IsWhiteSpace(rune) && rune.Value != 0))
                break;
            utf8Text = utf8Text[consumed..];
        }

        while (!utf8Text.IsEmpty)
        {
            if (Rune.DecodeLastFromUtf8(utf8Text, out var rune, out var consumed) != System.Buffers.OperationStatus.Done || (!Rune.IsWhiteSpace(rune) && rune.Value != 0))
                break;
            utf8Text = utf8Text[..^consumed];
        }

        return utf8Text;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool8 IParsable<Bool8>.Parse(string s, IFormatProvider? provider) => Parse(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IParsable<Bool8>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Bool8 result) => TryParse(s, out result);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool8 ISpanParsable<Bool8>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool ISpanParsable<Bool8>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Bool8 result) => TryParse(s, out result);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool8 IUtf8SpanParsable<Bool8>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(utf8Text);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IUtf8SpanParsable<Bool8>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Bool8 result) => TryParse(utf8Text, out result);

    /// <summary>
    /// Compares this instance to another <see cref="Bool8"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool8"/> to compare with this instance.</param>
    /// <returns>A signed number indicating the relative order (<c>false &lt; true</c>).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Bool8 other) => (Value != 0 ? 1 : 0).CompareTo(other.Value != 0 ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        return obj is Bool8 other ? CompareTo(other) : throw new ArgumentException($"Object must be of type {nameof(Bool8)}", nameof(obj));
    }

    /// <summary>
    /// Implicitly converts a <see cref="Bool32"/> to a <see cref="Bool8"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Bool8(Bool32 value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="Bool8"/> to a managed <see cref="bool"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator bool(Bool8 value) => value.Value != 0;

    /// <summary>
    /// Implicitly converts a managed <see cref="bool"/> to a <see cref="Bool8"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Bool8(bool value) => new(value);

    /// <summary>
    /// Computes the logical NOT of the specified <see cref="Bool8"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(Bool8 value) => value.Value == 0;

    /// <summary>
    /// Determines whether two <see cref="Bool8"/> instances have the same value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Bool8 left, Bool8 right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Bool8"/> instances have different values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Bool8 left, Bool8 right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Bool8"/> is strictly less than another (<c>false &lt; true</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Bool8 left, Bool8 right) => (left.Value != 0 ? 1 : 0) < (right.Value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool8"/> is strictly greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Bool8 left, Bool8 right) => (left.Value != 0 ? 1 : 0) > (right.Value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool8"/> is less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Bool8 left, Bool8 right) => (left.Value != 0 ? 1 : 0) <= (right.Value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool8"/> is greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Bool8 left, Bool8 right) => (left.Value != 0 ? 1 : 0) >= (right.Value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether the <see cref="Bool8"/> evaluates to <see langword="true"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Bool8 value) => value.Value != 0;

    /// <summary>
    /// Determines whether the <see cref="Bool8"/> evaluates to <see langword="false"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Bool8 value) => value.Value == 0;
}
