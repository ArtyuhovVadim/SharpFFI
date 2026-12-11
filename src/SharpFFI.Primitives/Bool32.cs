using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives;

/// <summary>
/// Represents a 32-bit boolean value compatible with Win32 <c>BOOL</c> and C/C++ 4-byte boolean ABIs.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == 4</c>, <c>alignof == 4</c>, single field <c>[0..4): uint _value</c> (C / C++ ABI equivalent: Win32 <c>BOOL</c>, Vulkan <c>VkBool32</c>, <c>uint32_t</c>).
/// Constructors normalize non-zero inputs to <c>1</c>; use <see cref="FromRaw(uint)"/> / <see cref="FromRaw(int)"/> or <see cref="RawValue"/> to create or inspect unnormalized native words, <see cref="Value"/> for the logical <see cref="bool"/>, and <c>(uint)</c> / <c>(int)</c> for canonical <c>0</c> or <c>1</c>.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly struct Bool32 :
    IEquatable<Bool32>,
    IEquatable<Bool8>,
    IEquatable<bool>,
    IComparable<Bool32>,
    IComparable,
    IComparisonOperators<Bool32, Bool32, bool>,
    IEqualityOperators<Bool32, Bool8, bool>,
    IEqualityOperators<Bool32, bool, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable,
    ISpanParsable<Bool32>,
    IUtf8SpanParsable<Bool32>
{
    private readonly uint _value;

    /// <summary>
    /// Gets the canonical <see langword="false"/> value (<c>0</c>).
    /// </summary>
    public static Bool32 False => default;

    /// <summary>
    /// Gets the canonical <see langword="true"/> value (<c>1</c>).
    /// </summary>
    public static Bool32 True => new(true);

    /// <summary>
    /// Creates a <see cref="Bool32"/> preserving the exact unnormalized 32-bit unsigned integer <paramref name="rawValue"/> in memory.
    /// </summary>
    /// <param name="rawValue">The raw 32-bit unsigned value to store without normalizing to <c>0</c> or <c>1</c>.</param>
    /// <returns>A <see cref="Bool32"/> whose <see cref="RawValue"/> equals <paramref name="rawValue"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 FromRaw(uint rawValue) => Unsafe.BitCast<uint, Bool32>(rawValue);

    /// <summary>
    /// Creates a <see cref="Bool32"/> preserving the exact unnormalized 32-bit signed integer bit-pattern of <paramref name="rawValue"/> (such as Win32 <c>BOOL</c>) in memory.
    /// </summary>
    /// <param name="rawValue">The raw 32-bit signed value to store without normalizing to <c>0</c> or <c>1</c>.</param>
    /// <returns>A <see cref="Bool32"/> whose <see cref="RawValue"/> holds the bit-pattern of <paramref name="rawValue"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 FromRaw(int rawValue) => Unsafe.BitCast<int, Bool32>(rawValue);

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a managed <see cref="bool"/>.
    /// </summary>
    /// <param name="value">The boolean value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(bool value) => _value = value ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a 32-bit signed integer value (such as Win32 <c>BOOL</c>), normalizing non-zero values to <c>1</c>.
    /// </summary>
    /// <param name="value">The signed integer value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(int value) => _value = value != 0 ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a 32-bit unsigned integer value, normalizing non-zero values to <c>1</c>.
    /// </summary>
    /// <param name="value">The unsigned integer value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(uint value) => _value = value != 0 ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a <see cref="Bool8"/> value.
    /// </summary>
    /// <param name="value">The 8-bit boolean value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(Bool8 value) => _value = value.RawValue != 0 ? 1u : 0u;

    /// <summary>
    /// Gets the logical boolean value represented by this instance (<see langword="true"/> when <see cref="RawValue"/> is non-zero; otherwise, <see langword="false"/>).
    /// </summary>
    public bool Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _value != 0;
    }

    /// <summary>
    /// Gets the raw underlying 32-bit unsigned integer stored in memory without normalization.
    /// </summary>
    public uint RawValue
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _value;
    }

    /// <summary>
    /// Converts the specified string representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="value">A string containing the value to convert.</param>
    /// <returns>A <see cref="Bool32"/> equivalent to the value contained in <paramref name="value"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <exception cref="FormatException"><paramref name="value"/> is not equivalent to <see cref="bool.TrueString"/> or <see cref="bool.FalseString"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return new Bool32(bool.Parse(value));
    }

    /// <summary>
    /// Converts the specified span representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="value">A character span containing the value to convert.</param>
    /// <returns>A <see cref="Bool32"/> equivalent to the value contained in <paramref name="value"/>.</returns>
    /// <exception cref="FormatException"><paramref name="value"/> is not equivalent to <see cref="bool.TrueString"/> or <see cref="bool.FalseString"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 Parse(ReadOnlySpan<char> value) => new(bool.Parse(value));

    /// <summary>
    /// Converts the specified UTF-8 byte span representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="utf8Text">A UTF-8 byte span containing the value to convert.</param>
    /// <returns>A <see cref="Bool32"/> equivalent to the value contained in <paramref name="utf8Text"/>.</returns>
    /// <exception cref="FormatException"><paramref name="utf8Text"/> is not equivalent to <c>"True"</c> or <c>"False"</c>.</exception>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 Parse(ReadOnlySpan<byte> utf8Text) => TryParse(utf8Text, out var result) ? result : throw new FormatException("String was not recognized as a valid Boolean.");

    /// <summary>
    /// Tries to convert the specified string representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="value">A string containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool32"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse([NotNullWhen(true)] string? value, out Bool32 result)
    {
        var success = bool.TryParse(value, out var parsed);
        result = new Bool32(parsed);
        return success;
    }

    /// <summary>
    /// Tries to convert the specified character span representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="value">A character span containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool32"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<char> value, out Bool32 result)
    {
        var success = bool.TryParse(value, out var parsed);
        result = new Bool32(parsed);
        return success;
    }

    /// <summary>
    /// Tries to convert the specified UTF-8 byte span representation of a logical value to its <see cref="Bool32"/> equivalent.
    /// </summary>
    /// <param name="utf8Text">A UTF-8 byte span containing the value to convert.</param>
    /// <param name="result">When this method returns, contains the parsed <see cref="Bool32"/> value if conversion succeeded, or <see langword="default"/> if it failed.</param>
    /// <returns><see langword="true"/> if <paramref name="utf8Text"/> was converted successfully; otherwise, <see langword="false"/>.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParse(ReadOnlySpan<byte> utf8Text, out Bool32 result)
    {
        var parsed = BoolParseHelper.TryParseUtf8(utf8Text);
        result = new Bool32(parsed == 1);
        return parsed >= 0;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool32 IParsable<Bool32>.Parse(string s, IFormatProvider? provider) => Parse(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IParsable<Bool32>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Bool32 result) => TryParse(s, out result);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool32 ISpanParsable<Bool32>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool ISpanParsable<Bool32>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Bool32 result) => TryParse(s, out result);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Bool32 IUtf8SpanParsable<Bool32>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => Parse(utf8Text);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IUtf8SpanParsable<Bool32>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Bool32 result) => TryParse(utf8Text, out result);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Bool32 other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => _value != 0 ? 1 : 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => _value != 0 ? bool.TrueString : bool.FalseString;

    /// <summary>
    /// Indicates whether the current instance has the same logical truth value as another <see cref="Bool32"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool32"/> to compare with this instance.</param>
    /// <returns><see langword="true"/> if both instances represent the same truth value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Bool32 other) => (_value != 0) == (other._value != 0);

    /// <summary>
    /// Indicates whether the current instance has the same logical truth value as a <see cref="Bool8"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool8"/> to compare with this instance.</param>
    /// <returns><see langword="true"/> if both instances represent the same truth value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Bool8 other) => (_value != 0) == (other.RawValue != 0);

    /// <summary>
    /// Indicates whether the current instance has the same logical truth value as a managed <see cref="bool"/>.
    /// </summary>
    /// <param name="other">A <see cref="bool"/> to compare with this instance.</param>
    /// <returns><see langword="true"/> if both represent the same truth value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(bool other) => (_value != 0) == other;

    /// <summary>
    /// Compares this instance to another <see cref="Bool32"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool32"/> to compare with this instance.</param>
    /// <returns>A signed number indicating the relative order (<c>false &lt; true</c>).</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Bool32 other) => (_value != 0 ? 1 : 0) - (other._value != 0 ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        return obj switch
        {
            null => 1,
            Bool32 other => CompareTo(other),
            _ => throw new ArgumentException($"Object must be of type {nameof(Bool32)}", nameof(obj))
        };
    }

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool32"/> instance into the provided span of characters.
    /// </summary>
    /// <param name="destination">The span in which to write this instance's value formatted as a span of characters.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters that were written in <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => (_value != 0).TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool32"/> instance as UTF-8 bytes into the provided span.
    /// </summary>
    /// <param name="utf8Destination">The span in which to write this instance's value formatted as UTF-8 bytes.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes that were written in <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => BoolFormatHelper.TryFormatUtf8(_value != 0, utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Computes the logical NOT of the specified <see cref="Bool32"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(Bool32 value) => value._value == 0;

    /// <summary>
    /// Determines whether the <see cref="Bool32"/> evaluates to <see langword="true"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Bool32 value) => value._value != 0;

    /// <summary>
    /// Determines whether the <see cref="Bool32"/> evaluates to <see langword="false"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Bool32 value) => value._value == 0;

    /// <summary>
    /// Determines whether two <see cref="Bool32"/> instances have the same truth value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Bool32 left, Bool32 right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Bool32"/> instances have different truth values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Bool32 left, Bool32 right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Bool32"/> and a <see cref="Bool8"/> have the same truth value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Bool32 left, Bool8 right) => left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Bool32"/> and a <see cref="Bool8"/> have different truth values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Bool32 left, Bool8 right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Bool32"/> and a managed <see cref="bool"/> have the same truth value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Bool32 left, bool right) => left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Bool32"/> and a managed <see cref="bool"/> have different truth values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Bool32 left, bool right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a managed <see cref="bool"/> and a <see cref="Bool32"/> have the same truth value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(bool left, Bool32 right) => right.Equals(left);

    /// <summary>
    /// Determines whether a managed <see cref="bool"/> and a <see cref="Bool32"/> have different truth values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(bool left, Bool32 right) => !right.Equals(left);

    /// <summary>
    /// Determines whether one <see cref="Bool32"/> is strictly less than another (<c>false &lt; true</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Bool32 left, Bool32 right) => (left._value != 0 ? 1 : 0) < (right._value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool32"/> is strictly greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Bool32 left, Bool32 right) => (left._value != 0 ? 1 : 0) > (right._value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool32"/> is less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Bool32 left, Bool32 right) => (left._value != 0 ? 1 : 0) <= (right._value != 0 ? 1 : 0);

    /// <summary>
    /// Determines whether one <see cref="Bool32"/> is greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Bool32 left, Bool32 right) => (left._value != 0 ? 1 : 0) >= (right._value != 0 ? 1 : 0);

    /// <summary>
    /// Implicitly converts a <see cref="Bool32"/> to a managed <see cref="bool"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator bool(Bool32 value) => value._value != 0;

    /// <summary>
    /// Implicitly converts a managed <see cref="bool"/> to a <see cref="Bool32"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Bool32(bool value) => new(value);

    /// <summary>
    /// Implicitly converts a <see cref="Bool8"/> to a <see cref="Bool32"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Bool32(Bool8 value) => new(value);

    /// <summary>
    /// Explicitly converts a <see cref="Bool32"/> to its canonical normalized 32-bit signed integer (<c>1</c> for <see langword="true"/>, <c>0</c> for <see langword="false"/>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator int(Bool32 value) => value._value != 0 ? 1 : 0;

    /// <summary>
    /// Explicitly converts a <see cref="Bool32"/> to its canonical normalized 32-bit unsigned integer (<c>1</c> for <see langword="true"/>, <c>0</c> for <see langword="false"/>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator uint(Bool32 value) => value._value != 0 ? 1u : 0u;

    /// <summary>
    /// Explicitly converts a 32-bit signed integer (such as Win32 <c>BOOL</c>) to a normalized <see cref="Bool32"/> (<c>0</c> for <see langword="false"/>, non-zero normalized to <c>1</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Bool32(int value) => new(value);

    /// <summary>
    /// Explicitly converts a 32-bit unsigned integer to a normalized <see cref="Bool32"/> (<c>0</c> for <see langword="false"/>, non-zero normalized to <c>1</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Bool32(uint value) => new(value);
}
