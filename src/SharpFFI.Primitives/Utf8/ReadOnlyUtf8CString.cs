using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents a non-owning pointer wrapper for a read-only, null-terminated UTF-8 string (<c>const char*</c>).
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): ReadOnlyPtr&lt;byte&gt; Pointer</c> (C / C++ ABI equivalent: <c>const char*</c> / <c>const uint8_t*</c>).
/// If pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct ReadOnlyUtf8CString :
    IEquatable<ReadOnlyUtf8CString>,
    IComparable<ReadOnlyUtf8CString>,
    IComparable,
    IComparisonOperators<ReadOnlyUtf8CString, ReadOnlyUtf8CString, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The typed read-only pointer to the null-terminated UTF-8 byte buffer.
    /// </summary>
    public readonly ReadOnlyPtr<byte> Pointer;

    private const byte NullTerminator = 0;

    /// <summary>
    /// Gets a <see cref="ReadOnlyUtf8CString"/> whose pointer is <see cref="ReadOnlyPtr{T}.Null"/>.
    /// </summary>
    public static ReadOnlyUtf8CString Null => default;

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf8CString"/> from a read-only UTF-8 byte pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="ReadOnlyUtf8CString"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this instance.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8CString FromPointer(ReadOnlyPtr<byte> pointer) => new(pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ReadOnlyUtf8CString(ReadOnlyPtr<byte> pointer) => Pointer = pointer;

    /// <summary>
    /// Gets a value indicating whether <see cref="Pointer"/> is null.
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer.IsNull;
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Pointer"/> is null or points to a null terminator (empty string).
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer.IsNull || *Pointer.Value == 0;
    }

    /// <summary>
    /// Gets a read-only reference to the byte at the specified index.
    /// </summary>
    /// <param name="index">The zero-based offset from <see cref="Pointer"/>.</param>
    public ref readonly byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Pointer[index];
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj switch
    {
        ReadOnlyUtf8CString other => Equals(other),
        Utf8CString mutOther => Equals(mutOther),
        _ => false
    };

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => Utf8StringView.GetNullTerminatedHashCode(Pointer);

    /// <summary>
    /// Decodes the null-terminated UTF-8 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content, or an empty string if <see cref="IsNull"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : AsReadOnlyView().ToString();

    /// <summary>
    /// Returns a read-only byte span over the string up to the null terminator, or an empty span if <see cref="IsNull"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsReadOnlySpan() => MemoryMarshal.CreateReadOnlySpanFromNullTerminated(Pointer.Value);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf8StringView"/> over the string up to the null terminator.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf8StringView AsReadOnlyView() => ReadOnlyUtf8StringView.FromPointer(Pointer);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

    /// <summary>
    /// Returns an enumeration that decodes and iterates through the UTF-16 characters (<see cref="char"/>) represented by this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

    /// <summary>
    /// Determines whether this instance and another <see cref="ReadOnlyUtf8CString"/> have the same byte content.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf8CString other)
    {
        var p0 = Pointer.Value;
        var p1 = other.Pointer.Value;
        if (p0 == p1)
            return true;
        if (p0 is null || p1 is null)
            return false;

        var first = *p0;
        if (first != *p1)
            return false;
        if (first == NullTerminator)
            return true;

        return MemoryMarshal.CreateReadOnlySpanFromNullTerminated(p0).SequenceEqual(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(p1));
    }

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="ReadOnlyUtf8CString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf8CString other)
    {
        var p0 = Pointer.Value;
        var p1 = other.Pointer.Value;
        if (p0 == p1)
            return 0;
        if (p0 is null)
            return -1;
        if (p1 is null)
            return 1;

        var first = *p0;
        var diff = first - *p1;
        if (diff != 0)
            return diff;
        if (first == NullTerminator)
            return 0;

        return MemoryMarshal.CreateReadOnlySpanFromNullTerminated(p0).SequenceCompareTo(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(p1));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        ReadOnlyUtf8CString other => CompareTo(other),
        _ => throw new ArgumentException($"Object must be of type {nameof(ReadOnlyUtf8CString)}", nameof(obj))
    };

    /// <summary>
    /// Copies the null-terminated UTF-8 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content, or <see cref="Utf8String.Empty"/> if <see cref="IsNull"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromPointer(Pointer);

    /// <summary>
    /// Attempts to decode and format this UTF-8 string into the destination UTF-16 character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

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
    /// Determines whether two <see cref="ReadOnlyUtf8CString"/> instances have the same byte content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyUtf8CString"/> instances have different byte content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a non-null <see cref="ReadOnlyUtf8CString"/> and a UTF-8 byte span have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyUtf8CString left, ReadOnlySpan<byte> right) => !left.IsNull && left.AsReadOnlySpan().SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyUtf8CString"/> and a UTF-8 byte span have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyUtf8CString left, ReadOnlySpan<byte> right) => !(left == right);

    /// <summary>
    /// Determines whether a UTF-8 byte span and a non-null <see cref="ReadOnlyUtf8CString"/> have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlySpan<byte> left, ReadOnlyUtf8CString right) => right == left;

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="ReadOnlyUtf8CString"/> have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlySpan<byte> left, ReadOnlyUtf8CString right) => !(right == left);

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf8CString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf8CString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf8CString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf8CString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyUtf8CString left, ReadOnlyUtf8CString right) => left.CompareTo(right) >= 0;
}
