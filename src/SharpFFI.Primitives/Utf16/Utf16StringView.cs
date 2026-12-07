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
/// Represents a mutable, stack-only view over a UTF-16 character buffer.
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// <list type="bullet">
/// <item><description><b>Fields:</b> wraps a single <see cref="Span{T}"/> (<c>ref char</c> interior pointer + <c>int Length</c>; <c>16</c> bytes on 64-bit).</description></item>
/// <item><description><b>Interop note:</b> Not blittable across P/Invoke boundaries as a struct field; pin via <see langword="fixed"/> or pass <see cref="Span"/> directly to <see cref="LibraryImportAttribute"/>.</description></item>
/// </list>
/// </para>
/// <para>
/// Non-owning view; if initialized from a raw pointer into the managed GC heap, the target object must remain pinned for the entire lifetime of this view.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct Utf16StringView :
    IEquatable<Utf16StringView>,
    IEquatable<ReadOnlyUtf16StringView>,
    IComparable<Utf16StringView>,
    IComparable<ReadOnlyUtf16StringView>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Gets an empty <see cref="Utf16StringView"/>.
    /// </summary>
    public static Utf16StringView Empty => default;

    /// <summary>
    /// The underlying character span represented by this view.
    /// </summary>
    public readonly Span<char> Span;

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> wrapping the specified character span.
    /// </summary>
    /// <param name="value">The character span to wrap.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromUtf16Span(Span<char> value) => new(value);

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> from a pointer and explicit character length.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromPointerLength(char* pointer, int length) => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> from an unmanaged integer pointer and explicit character length.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromPointerLength(nint pointer, int length) => FromPointerLength((char*)pointer, length);

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> from a null-terminated character pointer by scanning for the null terminator.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromPointer(char* pointer) => new(pointer, MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer).Length);

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> from a null-terminated unmanaged integer pointer by scanning for the null terminator.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this view.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromPointer(nint pointer) => FromPointer((char*)pointer);

    /// <summary>
    /// Creates a <see cref="Utf16StringView"/> from a <see cref="Utf16CString"/> by scanning for the null terminator.
    /// </summary>
    /// <param name="value">The null-terminated UTF-16 C string.</param>
    /// <returns>A new <see cref="Utf16StringView"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView FromUtf16CString(Utf16CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Computes the length in characters of a null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>The number of characters up to the null terminator, or 0 if <paramref name="pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(char* pointer) => MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer).Length;

    /// <summary>
    /// Computes the length in characters of a null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The unmanaged integer pointer to the null-terminated UTF-16 string.</param>
    /// <returns>The number of characters up to the null terminator, or 0 if <paramref name="pointer"/> is 0.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(nint pointer) => GetLength((char*)pointer);

    /// <summary>
    /// Computes the length in characters of a UTF-16 string within the specified span up to the first null terminator.
    /// </summary>
    /// <param name="span">The span to scan for a null terminator.</param>
    /// <returns>The number of characters before the first null terminator, or the full length of the span if no null terminator is present.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetLength(ReadOnlySpan<char> span)
    {
        var index = span.IndexOf('\0');
        return index >= 0 ? index : span.Length;
    }

    /// <summary>
    /// Computes a 32-bit hash code for the specified UTF-16 character span.
    /// </summary>
    /// <param name="span">The character span to hash.</param>
    /// <returns>A 32-bit signed integer hash code.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(ReadOnlySpan<char> span) => SpanHashHelper.GetHashCode(MemoryMarshal.AsBytes(span));

    /// <summary>
    /// Computes a 32-bit hash code for the null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A 32-bit signed integer hash code, or 0 if <paramref name="pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(char* pointer) => pointer is null ? 0 : GetHashCode(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer));

    /// <summary>
    /// Computes a 32-bit hash code for the null-terminated UTF-16 string at the specified pointer.
    /// </summary>
    /// <param name="pointer">The unmanaged integer pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A 32-bit signed integer hash code, or 0 if <paramref name="pointer"/> is 0.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetHashCode(nint pointer) => GetHashCode((char*)pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16StringView(Span<char> value) => Span = value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16StringView(char* pointer, int length) => Span = new Span<char>(pointer, length);

    /// <summary>
    /// Gets a mutable reference to the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is out of bounds.</exception>
    public ref char this[int index]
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
    /// Clears the contents of this view by filling it with zeroes (<c>'\0'</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear() => Span.Clear();

    /// <summary>
    /// Fills the view with the specified character value.
    /// </summary>
    /// <param name="value">The character value to fill with.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fill(char value) => Span.Fill(value);

    /// <summary>
    /// Copies the contents of this view into a destination view.
    /// </summary>
    /// <param name="destination">The target view.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than this view.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(Utf16StringView destination) => Span.CopyTo(destination.Span);

    /// <summary>
    /// Attempts to copy the contents of this view into a destination view.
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
    public Utf16StringView Slice(int start) => new(Span[start..]);

    /// <summary>
    /// Forms a slice out of the current view starting at a specified index for a specified length.
    /// </summary>
    /// <param name="start">The zero-based start index.</param>
    /// <param name="length">The number of characters in the slice.</param>
    /// <returns>A sliced view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16StringView Slice(int start, int length) => new(Span.Slice(start, length));

    /// <summary>
    /// Copies the contents of this view to a new character array.
    /// </summary>
    /// <returns>A character array containing the characters of this view.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public char[] ToArray() => Span.ToArray();

    /// <summary>
    /// Returns a reference to the character at index 0, or a null reference if the view is empty, for use with the <see langword="fixed"/> statement.
    /// </summary>
    /// <returns>A reference to the first character, or a null reference if empty.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref char GetPinnableReference() => ref Span.GetPinnableReference();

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
    public bool Equals(Utf16StringView other) => Span == other.Span || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Determines whether this view and a read-only view contain the same character sequence.
    /// </summary>
    /// <param name="other">The read-only view to compare with this instance.</param>
    /// <returns><see langword="true"/> if both views have equal sequences; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf16StringView other) => Span == other.Span || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Compares this view lexicographically with another <see cref="Utf16StringView"/> by UTF-16 code units.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the views.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Utf16StringView other) => Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Compares this view lexicographically with a <see cref="ReadOnlyUtf16StringView"/> by UTF-16 code units.
    /// </summary>
    /// <param name="other">The read-only view to compare with this instance.</param>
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
    /// Determines whether two <see cref="Utf16StringView"/> instances contain the same character sequence.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16StringView left, Utf16StringView right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf16StringView"/> instances contain different character sequences.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16StringView left, Utf16StringView right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Utf16StringView"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf16StringView left, Utf16StringView right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16StringView"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf16StringView left, Utf16StringView right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16StringView"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf16StringView left, Utf16StringView right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16StringView"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf16StringView left, Utf16StringView right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="Utf16StringView"/> to a <see cref="Span{Char}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Span<char>(Utf16StringView view) => view.Span;

    /// <summary>
    /// Implicitly converts a <see cref="Utf16StringView"/> to a <see cref="ReadOnlySpan{Char}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<char>(Utf16StringView view) => view.Span;

    /// <summary>
    /// Implicitly converts a <see cref="Span{Char}"/> to a <see cref="Utf16StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Utf16StringView(Span<char> span) => new(span);

    /// <summary>
    /// Implicitly converts a <see cref="Utf16StringView"/> to a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16StringView(Utf16StringView view) => ReadOnlyUtf16StringView.FromUtf16Span(view.Span);
}
