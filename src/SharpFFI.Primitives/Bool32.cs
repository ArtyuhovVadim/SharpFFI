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
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <list type="bullet">
/// <item><description><b>Size / Alignment:</b> <c>4</c> bytes / <c>4</c> bytes (<c>sizeof(Bool32) == 4</c>).</description></item>
/// <item><description><b>Fields:</b> <c>[0..4)</c> — <c>uint _value</c> (<c>0</c> = <see langword="false"/>, non-zero = <see langword="true"/>).</description></item>
/// <item><description><b>C / C++ ABI equivalent:</b> Win32 <c>BOOL</c>, Vulkan <c>VkBool32</c>, <c>int32_t</c> / <c>uint32_t</c>.</description></item>
/// </list>
/// </para>
/// <para>
/// Passed directly by value, by reference, and via zero-copy <c>fixed</c> pinning of <see cref="Span{T}"/> in <see cref="LibraryImportAttribute"/> declarations (requires <see cref="DisableRuntimeMarshallingAttribute"/> on the consuming assembly).
/// Any non-zero underlying 32-bit integer is treated as <see langword="true"/>: <see cref="Value"/> returns normalized <c>1</c> or <c>0</c>, while <see cref="RawValue"/> exposes the unnormalized 32-bit integer written by native code.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly struct Bool32 :
    IEquatable<Bool32>,
    IComparable<Bool32>,
    IComparable,
    IComparisonOperators<Bool32, Bool32, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable,
    ISpanParsable<Bool32>,
    IUtf8SpanParsable<Bool32>
{
    /// <summary>
    /// Gets the canonical <see langword="false"/> value (<c>0</c>).
    /// </summary>
    public static Bool32 False => default;

    /// <summary>
    /// Gets the canonical <see langword="true"/> value (<c>1</c>).
    /// </summary>
    public static Bool32 True => new(true);

    private readonly uint _value;

    /// <summary>
    /// Gets the normalized 32-bit boolean value (<c>1</c> for <see langword="true"/>, <c>0</c> for <see langword="false"/>).
    /// </summary>
    public uint Value
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _value != 0 ? 1u : 0u;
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
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a managed <see cref="bool"/>.
    /// </summary>
    /// <param name="value">The boolean value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(bool value) => _value = value ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a raw 32-bit unsigned integer value.
    /// Non-zero values are normalized to 1 (<see langword="true"/>).
    /// </summary>
    /// <param name="value">The unsigned integer value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(uint value) => _value = value != 0 ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a raw 32-bit signed integer value (such as Win32 <c>BOOL</c>).
    /// Non-zero values are normalized to 1 (<see langword="true"/>).
    /// </summary>
    /// <param name="value">The signed integer value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(int value) => _value = value != 0 ? 1u : 0u;

    /// <summary>
    /// Initializes a new instance of the <see cref="Bool32"/> struct from a <see cref="Bool8"/> value.
    /// </summary>
    /// <param name="value">The 8-bit boolean value to convert.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Bool32(Bool8 value) => _value = value.RawValue != 0 ? 1u : 0u;

    /// <summary>
    /// Indicates whether the current instance is equal to another <see cref="Bool32"/>.
    /// </summary>
    /// <param name="other">A <see cref="Bool32"/> to compare with this instance.</param>
    /// <returns><see langword="true"/> if both instances represent the same truth value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Bool32 other) => _value != 0 == (other._value != 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Bool32 other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => _value != 0 ? 1 : 0;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => _value != 0 ? bool.TrueString : bool.FalseString;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool32"/> instance into the provided span of characters.
    /// </summary>
    /// <param name="destination">The span in which to write this instance's value formatted as a span of characters.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters that were written in <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => (_value != 0).TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to format the value of the current <see cref="Bool32"/> instance as UTF-8 bytes into the provided span.
    /// </summary>
    /// <param name="utf8Destination">The span in which to write this instance's value formatted as UTF-8 bytes.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes that were written in <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the formatting was successful; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten)
        => BoolFormatHelper.TryFormatUtf8(_value != 0, utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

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
        if (obj is null) return 1;
        return obj is Bool32 other ? CompareTo(other) : throw new ArgumentException($"Object must be of type {nameof(Bool32)}", nameof(obj));
    }

    /// <summary>
    /// Implicitly converts a <see cref="Bool8"/> to a <see cref="Bool32"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Bool32(Bool8 value) => new(value);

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
    /// Computes the logical NOT of the specified <see cref="Bool32"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(Bool32 value) => value._value == 0;

    /// <summary>
    /// Determines whether two <see cref="Bool32"/> instances have the same value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Bool32 left, Bool32 right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Bool32"/> instances have different values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Bool32 left, Bool32 right) => !left.Equals(right);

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
    /// Determines whether the <see cref="Bool32"/> evaluates to <see langword="true"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Bool32 value) => value._value != 0;

    /// <summary>
    /// Determines whether the <see cref="Bool32"/> evaluates to <see langword="false"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Bool32 value) => value._value == 0;
}
