using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf8;

#pragma warning disable CS0809

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Represents a read-only, stack-only view over a UTF-16 character buffer.
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// <list type="bullet">
/// <item><description><b>Fields:</b> wraps a single <see cref="ReadOnlySpan{T}"/> (<c>ref readonly char</c> interior pointer + <c>int Length</c>; <c>16</c> bytes on 64-bit).</description></item>
/// <item><description><b>Interop note:</b> Not blittable across P/Invoke boundaries as a struct field; pin via <see langword="fixed"/> or pass <see cref="Span"/> directly to <see cref="LibraryImportAttribute"/>.</description></item>
/// </list>
/// </para>
/// <para>
/// Non-owning view; if initialized from a raw pointer into the managed GC heap, the target object must remain pinned for the entire lifetime of this view.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct ReadOnlyUtf16StringView :
    IEquatable<ReadOnlyUtf16StringView>,
    IComparable<ReadOnlyUtf16StringView>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Gets an empty <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    public static ReadOnlyUtf16StringView Empty => default;

    /// <summary>
    /// The underlying read-only character span represented by this view.
    /// </summary>
    public readonly ReadOnlySpan<char> Span;

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> wrapping the specified managed string.
    /// </summary>
    /// <param name="value">The string to wrap, or <see langword="null"/> for an empty view.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromString(string? value) => new(value.AsSpan());

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> wrapping the specified read-only character span.
    /// </summary>
    /// <param name="value">The character span to wrap.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromUtf16Span(ReadOnlySpan<char> value) => new(value);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from a pointer and explicit character length.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromPointerLength(char* pointer, int length) => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from an unmanaged integer pointer and explicit character length.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromPointerLength(nint pointer, int length) => FromPointerLength((char*)pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from a null-terminated character pointer by scanning for the null terminator.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromPointer(char* pointer) => new(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer));

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from a null-terminated unmanaged integer pointer by scanning for the null terminator.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromPointer(nint pointer) => FromPointer((char*)pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from a <see cref="Utf16CString"/> by scanning for the null terminator.
    /// </summary>
    /// <param name="value">The null-terminated UTF-16 C string.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromUtf16CString(Utf16CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> from a <see cref="ReadOnlyUtf16CString"/> by scanning for the null terminator.
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-16 C string.</param>
    /// <returns>A new <see cref="ReadOnlyUtf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView FromUtf16CString(ReadOnlyUtf16CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Computes the length in characters of a null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>The number of characters up to the null terminator, or 0 if <paramref name="pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(char* pointer) => Utf16StringView.GetLength(pointer);

    /// <summary>
    /// Computes the length in characters of a null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The unmanaged integer pointer to the null-terminated UTF-16 string.</param>
    /// <returns>The number of characters up to the null terminator, or 0 if <paramref name="pointer"/> is 0.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(nint pointer) => Utf16StringView.GetLength(pointer);

    /// <summary>
    /// Computes the length in characters of a UTF-16 string within the specified span up to the first null terminator.
    /// </summary>
    /// <param name="span">The span to scan for a null terminator.</param>
    /// <returns>The number of characters before the first null terminator, or the full length of the span if no null terminator is present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(ReadOnlySpan<char> span) => Utf16StringView.GetLength(span);

    /// <summary>
    /// Computes a 32-bit hash code for the specified UTF-16 character span.
    /// </summary>
    /// <param name="span">The character span to hash.</param>
    /// <returns>A 32-bit signed integer hash code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(ReadOnlySpan<char> span) => Utf16StringView.GetHashCode(span);

    /// <summary>
    /// Computes a 32-bit hash code for the null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A 32-bit signed integer hash code, or 0 if <paramref name="pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(char* pointer) => Utf16StringView.GetHashCode(pointer);

    /// <summary>
    /// Computes a 32-bit hash code for the null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The unmanaged integer pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A 32-bit signed integer hash code, or 0 if <paramref name="pointer"/> is 0.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(nint pointer) => Utf16StringView.GetHashCode(pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ReadOnlyUtf16StringView(ReadOnlySpan<char> value) => Span = value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ReadOnlyUtf16StringView(char* pointer, int length) => Span = new ReadOnlySpan<char>(pointer, length);

    /// <summary>
    /// Gets a read-only reference to the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is out of bounds.</exception>
    public ref readonly char this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Gets the number of characters in this view.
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
    /// Gets a value indicating whether all characters in this view are valid ASCII (<c>&lt;= U+007F</c>).
    /// </summary>
    public bool IsAscii
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Ascii.IsValid(Span);
    }

    /// <summary>
    /// Gets a value indicating whether the character sequence in this view is well-formed UTF-16 (contains no unpaired surrogates).
    /// </summary>
    public bool IsValidUtf16
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
#if NET11_0_OR_GREATER
        get => System.Text.Unicode.Utf16.IsValid(Span);
#else
        get => Utf16ValidationHelper.IsValid(Span);
#endif
    }

    /// <summary>
    /// Copies the contents of this view into a destination mutable view.
    /// </summary>
    /// <param name="destination">The target view.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than this view.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(Utf16StringView destination) => Span.CopyTo(destination.Span);

    /// <summary>
    /// Attempts to copy the contents of this view into a destination mutable view.
    /// </summary>
    /// <param name="destination">The target view.</param>
    /// <returns><see langword="true"/> if the copy succeeded; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(Utf16StringView destination) => Span.TryCopyTo(destination.Span);

    /// <summary>
    /// Forms a slice out of the current view starting at a specified index.
    /// </summary>
    /// <param name="start">The zero-based start index.</param>
    /// <returns>A sliced view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf16StringView Slice(int start) => new(Span[start..]);

    /// <summary>
    /// Forms a slice out of the current view starting at a specified index for a specified length.
    /// </summary>
    /// <param name="start">The zero-based start index.</param>
    /// <param name="length">The number of characters in the slice.</param>
    /// <returns>A sliced view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf16StringView Slice(int start, int length) => new(Span.Slice(start, length));

    /// <summary>
    /// Copies the contents of this view to a new character array.
    /// </summary>
    /// <returns>A character array containing the characters of this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char[] ToArray() => Span.ToArray();

    /// <summary>
    /// Returns a read-only reference to the character at index 0, or a null reference if the view is empty, for use with the <see langword="fixed"/> statement.
    /// </summary>
    /// <returns>A read-only reference to the first character, or a null reference if empty.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly char GetPinnableReference() => ref Span.GetPinnableReference();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public override int GetHashCode() => throw new NotSupportedException();

    /// <summary>
    /// Determines whether this view and another view contain the same character sequence.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns><see langword="true"/> if both views have equal sequences; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf16StringView other) => Span == other.Span || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Compares this view lexicographically with another <see cref="ReadOnlyUtf16StringView"/> by UTF-16 code units.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the views.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf16StringView other) => Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 view.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> for this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator GetEnumerator() => new(Span);

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 view.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator EnumerateRunes() => new(Span);

    /// <summary>
    /// Returns an enumeration that iterates through the UTF-16 characters (<see cref="char"/>) in this view.
    /// </summary>
    /// <returns>A <see cref="Utf16CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CharEnumerator EnumerateChars() => new(Span);

    /// <summary>
    /// Encodes the UTF-16 characters in this view into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> containing a null-terminated UTF-8 copy of this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromUtf16Span(Span);

    /// <summary>
    /// Converts the characters in this view into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : Span.ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to copy the UTF-16 characters of this view into the destination character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the view fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten)
    {
        if (!Span.TryCopyTo(destination))
        {
            charsWritten = 0;
            return false;
        }

        charsWritten = Span.Length;
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to encode and format this UTF-16 view as UTF-8 bytes into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the encoded bytes fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => Utf8FormatHelper.TryFormatToUtf8(Span, utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyUtf16StringView"/> instances contain the same character sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyUtf16StringView"/> instances contain different character sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf16StringView"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf16StringView"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf16StringView"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="ReadOnlyUtf16StringView"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyUtf16StringView left, ReadOnlyUtf16StringView right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="ReadOnlyUtf16StringView"/> to a <see cref="ReadOnlySpan{Char}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<char>(ReadOnlyUtf16StringView view) => view.Span;

    /// <summary>
    /// Implicitly converts a <see cref="ReadOnlySpan{Char}"/> to a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16StringView(ReadOnlySpan<char> span) => new(span);

    /// <summary>
    /// Implicitly converts a <see cref="Span{Char}"/> to a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16StringView(Span<char> span) => new(span);

    /// <summary>
    /// Implicitly converts a managed <see cref="string"/> to a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16StringView(string? value) => new(value.AsSpan());
}
