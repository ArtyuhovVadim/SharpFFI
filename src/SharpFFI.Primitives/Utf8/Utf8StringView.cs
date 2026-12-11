using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents a mutable, stack-only view over a UTF-8 byte buffer.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>, non-blittable):</b>
/// single <see cref="Span{T}"/> field (<c>ref byte</c> + <c>int Length</c>; <c>16</c> bytes on 64-bit).
/// Pin via <see langword="fixed"/> or pass <see cref="Span"/> directly to <see cref="LibraryImportAttribute"/>; if created from a pointer into the GC heap, keep the target object pinned.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct Utf8StringView :
    IEquatable<Utf8StringView>,
    IEquatable<ReadOnlyUtf8StringView>,
    IComparable<Utf8StringView>,
    IComparable<ReadOnlyUtf8StringView>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The underlying byte span represented by this view.
    /// </summary>
    public readonly Span<byte> Span;

    /// <summary>
    /// Gets an empty <see cref="Utf8StringView"/>.
    /// </summary>
    public static Utf8StringView Empty => default;

    /// <summary>
    /// Creates a <see cref="Utf8StringView"/> wrapping the specified byte span.
    /// </summary>
    /// <param name="value">The byte span to wrap.</param>
    /// <returns>A new <see cref="Utf8StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView FromUtf8Span(Span<byte> value) => new(value);

    /// <summary>
    /// Creates a <see cref="Utf8StringView"/> from a mutable UTF-8 byte pointer and explicit byte length.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The number of bytes in the view.</param>
    /// <returns>A new <see cref="Utf8StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView FromPointerLength(Ptr<byte> pointer, int length) => new(pointer.AsSpan(length));

    /// <summary>
    /// Creates a <see cref="Utf8StringView"/> from a null-terminated mutable UTF-8 byte pointer by scanning for the null terminator.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="Utf8StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView FromPointer(Ptr<byte> pointer) => new(pointer.AsSpan(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value).Length));

    /// <summary>
    /// Creates a <see cref="Utf8StringView"/> from a <see cref="Utf8CString"/> by scanning for the null terminator.
    /// </summary>
    /// <param name="value">The null-terminated UTF-8 C string.</param>
    /// <returns>A new <see cref="Utf8StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView FromUtf8CString(Utf8CString value) => FromPointer(value.Pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8StringView(Span<byte> value) => Span = value;

    /// <summary>
    /// Gets the number of bytes in this view.
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Span.Length;
    }

    /// <summary>
    /// Gets a value indicating whether this view is empty.
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Span.IsEmpty;
    }

    /// <summary>
    /// Gets a value indicating whether all bytes in this view are valid ASCII (<c>&lt;= 0x7F</c>).
    /// </summary>
    public bool IsAscii
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Ascii.IsValid(Span);
    }

    /// <summary>
    /// Gets a value indicating whether this view contains a well-formed UTF-8 byte sequence.
    /// </summary>
    public bool IsValidUtf8
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => System.Text.Unicode.Utf8.IsValid(Span);
    }

    /// <summary>
    /// Gets a mutable reference to the byte at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the byte to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is out of bounds.</exception>
    public ref byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Gets a mutable reference to the byte at the specified index.
    /// </summary>
    /// <param name="index">The byte index from the start or end of the view.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves out of bounds.</exception>
    public ref byte this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Forms a mutable <see cref="Utf8StringView"/> slice over the specified <paramref name="range"/>.
    /// </summary>
    /// <param name="range">The byte range to slice.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Length]</c>.</exception>
    public Utf8StringView this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(Span[range]);
    }

    /// <summary>
    /// Computes the length in bytes of a null-terminated UTF-8 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>The number of bytes up to the null terminator, or 0 if <paramref name="pointer"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetNullTerminatedLength(ReadOnlyPtr<byte> pointer) => MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value).Length;

    /// <summary>
    /// Computes the length in bytes of a UTF-8 string within the specified span up to the first null terminator.
    /// </summary>
    /// <param name="span">The span to scan for a null terminator.</param>
    /// <returns>The number of bytes before the first null terminator, or the full length of the span if no null terminator is present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetNullTerminatedLength(ReadOnlySpan<byte> span)
    {
        var index = span.IndexOf((byte)0);
        return index >= 0 ? index : span.Length;
    }

    /// <summary>
    /// Computes a 32-bit hash code for the specified UTF-8 byte span.
    /// </summary>
    /// <param name="span">The UTF-8 byte span to hash.</param>
    /// <returns>A 32-bit signed integer hash code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(ReadOnlySpan<byte> span) => SpanHashHelper.GetHashCode(span);

    /// <summary>
    /// Computes a 32-bit hash code for the null-terminated UTF-8 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A 32-bit signed integer hash code, or 0 if <paramref name="pointer"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetNullTerminatedHashCode(ReadOnlyPtr<byte> pointer) => pointer.IsNull ? 0 : GetHashCode(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value));

#pragma warning disable CS0809
    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public override int GetHashCode() => throw new NotSupportedException();
#pragma warning restore CS0809

    /// <summary>
    /// Decodes the UTF-8 bytes in this view into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : Encoding.UTF8.GetString(Span);

    /// <summary>
    /// Clears the contents of this view by filling it with zeroes.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => Span.Clear();

    /// <summary>
    /// Fills the view with the specified byte value.
    /// </summary>
    /// <param name="value">The byte value to fill with.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fill(byte value) => Span.Fill(value);

    /// <summary>
    /// Forms a slice out of the current view starting at a specified index.
    /// </summary>
    /// <param name="start">The zero-based start index.</param>
    /// <returns>A sliced view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8StringView Slice(int start) => new(Span[start..]);

    /// <summary>
    /// Forms a slice out of the current view starting at a specified index for a specified length.
    /// </summary>
    /// <param name="start">The zero-based start index.</param>
    /// <param name="length">The number of bytes in the slice.</param>
    /// <returns>A sliced view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8StringView Slice(int start, int length) => new(Span.Slice(start, length));

    /// <summary>
    /// Copies the contents of this view into a destination byte span.
    /// </summary>
    /// <param name="destination">The target byte span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than this view.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(scoped Span<byte> destination) => Span.CopyTo(destination);

    /// <summary>
    /// Copies the contents of this view into a destination view.
    /// </summary>
    /// <param name="destination">The target view.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than this view.</exception>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(scoped Utf8StringView destination) => Span.CopyTo(destination.Span);

    /// <summary>
    /// Attempts to copy the contents of this view into a destination byte span.
    /// </summary>
    /// <param name="destination">The target byte span.</param>
    /// <returns><see langword="true"/> if the copy succeeded; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(scoped Span<byte> destination) => Span.TryCopyTo(destination);

    /// <summary>
    /// Attempts to copy the contents of this view into a destination view.
    /// </summary>
    /// <param name="destination">The target view.</param>
    /// <returns><see langword="true"/> if the copy succeeded; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(scoped Utf8StringView destination) => Span.TryCopyTo(destination.Span);

    /// <summary>
    /// Copies the contents of this view to a new byte array.
    /// </summary>
    /// <returns>A byte array containing the bytes of this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public byte[] ToArray() => Span.ToArray();

    /// <summary>
    /// Returns a reference to the byte at index 0, or a null reference if the view is empty, for use with the <see langword="fixed"/> statement.
    /// </summary>
    /// <returns>A reference to the first byte, or a null reference if empty.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref byte GetPinnableReference() => ref Span.GetPinnableReference();

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 view.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> for this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator GetEnumerator() => new(Span);

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 view.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator EnumerateRunes() => new(Span);

    /// <summary>
    /// Returns an enumeration that decodes and iterates through the UTF-16 characters (<see cref="char"/>) represented by this UTF-8 view.
    /// </summary>
    /// <returns>A <see cref="Utf8CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CharEnumerator EnumerateChars() => new(Span);

    /// <summary>
    /// Determines whether this view and another view contain the same byte sequence.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns><see langword="true"/> if both views have equal sequences; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Utf8StringView other) => Span == other.Span || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Determines whether this view and a read-only view contain the same byte sequence.
    /// </summary>
    /// <param name="other">The read-only view to compare with this instance.</param>
    /// <returns><see langword="true"/> if both views have equal sequences; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf8StringView other) => Span == other.Span || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Compares this view lexicographically with another <see cref="Utf8StringView"/> by byte sequence.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the views.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Utf8StringView other) => Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Compares this view lexicographically with a <see cref="ReadOnlyUtf8StringView"/> by byte sequence.
    /// </summary>
    /// <param name="other">The read-only view to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the views.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf8StringView other) => Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Copies the UTF-8 bytes in this view into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> containing a null-terminated copy of this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromUtf8Span(Span);

    /// <summary>
    /// Attempts to decode and format this UTF-8 view into the destination UTF-16 character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the view fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => Utf8FormatHelper.TryFormatToUtf16(Span, destination, out charsWritten);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this view into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the view fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten)
    {
        if (!Span.TryCopyTo(utf8Destination))
        {
            bytesWritten = 0;
            return false;
        }

        bytesWritten = Span.Length;
        return true;
    }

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
    /// Determines whether two <see cref="Utf8StringView"/> instances contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8StringView left, Utf8StringView right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf8StringView"/> instances contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8StringView left, Utf8StringView right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a <see cref="ReadOnlyUtf8StringView"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8StringView left, ReadOnlyUtf8StringView right) => left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a <see cref="ReadOnlyUtf8StringView"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8StringView left, ReadOnlyUtf8StringView right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyUtf8StringView"/> and a <see cref="Utf8StringView"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyUtf8StringView left, Utf8StringView right) => right.Equals(left);

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyUtf8StringView"/> and a <see cref="Utf8StringView"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyUtf8StringView left, Utf8StringView right) => !right.Equals(left);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a mutable byte span contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8StringView left, Span<byte> right) => left.Span == right || left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a mutable byte span contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8StringView left, Span<byte> right) => !(left == right);

    /// <summary>
    /// Determines whether a mutable byte span and a <see cref="Utf8StringView"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Span<byte> left, Utf8StringView right) => right == left;

    /// <summary>
    /// Determines whether a mutable byte span and a <see cref="Utf8StringView"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Span<byte> left, Utf8StringView right) => !(right == left);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a UTF-8 byte span contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8StringView left, ReadOnlySpan<byte> right) => left.Span == right || left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a UTF-8 byte span contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8StringView left, ReadOnlySpan<byte> right) => !(left == right);

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="Utf8StringView"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlySpan<byte> left, Utf8StringView right) => right == left;

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="Utf8StringView"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlySpan<byte> left, Utf8StringView right) => !(right == left);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a <see cref="Utf8String"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8StringView left, Utf8String right) => left.Span.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether a <see cref="Utf8StringView"/> and a <see cref="Utf8String"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8StringView left, Utf8String right) => !left.Span.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether a <see cref="Utf8String"/> and a <see cref="Utf8StringView"/> contain the same byte sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8String left, Utf8StringView right) => left.Span.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether a <see cref="Utf8String"/> and a <see cref="Utf8StringView"/> contain different byte sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8String left, Utf8StringView right) => !left.Span.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether one <see cref="Utf8StringView"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf8StringView left, Utf8StringView right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8StringView"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf8StringView left, Utf8StringView right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8StringView"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf8StringView left, Utf8StringView right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8StringView"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf8StringView left, Utf8StringView right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="Utf8StringView"/> to a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf8StringView(Utf8StringView view) => ReadOnlyUtf8StringView.FromUtf8Span(view.Span);

    /// <summary>
    /// Implicitly converts a <see cref="Utf8StringView"/> to a <see cref="Span{Byte}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Span<byte>(Utf8StringView view) => view.Span;

    /// <summary>
    /// Implicitly converts a <see cref="Utf8StringView"/> to a <see cref="ReadOnlySpan{Byte}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<byte>(Utf8StringView view) => view.Span;

    /// <summary>
    /// Implicitly converts a <see cref="Span{Byte}"/> to a <see cref="Utf8StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Utf8StringView(Span<byte> span) => new(span);
}
