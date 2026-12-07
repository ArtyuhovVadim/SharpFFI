using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Represents a non-owning pointer wrapper for a null-terminated UTF-16 wide string (<c>wchar_t*</c> / <c>char16_t*</c>).
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <list type="bullet">
/// <item><description><b>Size / Alignment:</b> <c>sizeof(nint)</c> (<c>8</c> bytes on 64-bit, <c>4</c> bytes on 32-bit) / <c>sizeof(nint)</c>.</description></item>
/// <item><description><b>Fields:</b> <c>[0..sizeof(nint))</c> — <c>char* Pointer</c> (address of a null-terminated UTF-16 buffer, or <c>null</c>).</description></item>
/// <item><description><b>C / C++ ABI equivalent:</b> <c>char16_t*</c>, Windows <c>wchar_t*</c> / <c>LPWSTR</c> (<c>uint16_t*</c>).</description></item>
/// </list>
/// </para>
/// <para>
/// Non-owning pointer value type; passed directly as a raw pointer in <see cref="LibraryImportAttribute"/> declarations (with <see cref="DisableRuntimeMarshallingAttribute"/> enabled on the consuming assembly) and supports zero-copy <c>fixed</c> pinning in <see cref="Span{T}"/>.
/// When pointing to memory on the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct Utf16CString :
    IEquatable<Utf16CString>,
    IEquatable<ReadOnlyUtf16CString>,
    IComparable<Utf16CString>,
    IComparable<ReadOnlyUtf16CString>,
    IComparable,
    IComparisonOperators<Utf16CString, Utf16CString, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Gets a <see cref="Utf16CString"/> whose pointer is <see langword="null"/>.
    /// </summary>
    public static Utf16CString Null => default;

    /// <summary>
    /// The raw pointer to the null-terminated UTF-16 character buffer.
    /// </summary>
    public readonly char* Pointer;

    /// <summary>
    /// Creates a <see cref="Utf16CString"/> from a raw character pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="Utf16CString"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this instance.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16CString FromPointer(char* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="Utf16CString"/> from an unmanaged integer pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="Utf16CString"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this instance.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16CString FromPointer(nint pointer) => new((char*)pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16CString(char* pointer) => Pointer = pointer;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/>.
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer is null;
    }

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> or points to a null terminator (empty string).
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer is null || *Pointer == '\0';
    }

    /// <summary>
    /// Gets a mutable reference to the character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based offset from the starting pointer.</param>
    public ref char this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Pointer[index];
    }

    /// <summary>
    /// Returns a mutable character span over the string up to the null terminator, or an empty span if <see cref="Pointer"/> is <see langword="null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<char> AsSpan() => new(Pointer, Utf16StringView.GetLength(Pointer));

    /// <summary>
    /// Returns a read-only character span over the string up to the null terminator, or an empty span if <see cref="Pointer"/> is <see langword="null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<char> AsReadOnlySpan() => MemoryMarshal.CreateReadOnlySpanFromNullTerminated(Pointer);

    /// <summary>
    /// Creates a mutable <see cref="Utf16StringView"/> over the string up to the null terminator.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16StringView AsView() => Utf16StringView.FromPointer(Pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyUtf16StringView"/> over the string up to the null terminator.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf16StringView AsReadOnlyView() => ReadOnlyUtf16StringView.FromPointer(Pointer);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

    /// <summary>
    /// Returns an enumeration that iterates through the UTF-16 characters (<see cref="char"/>) in this string.
    /// </summary>
    /// <returns>A <see cref="Utf16CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf16CString"/> have the same character content.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal character content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Utf16CString other) => ((ReadOnlyUtf16CString)this).Equals(other);

    /// <summary>
    /// Determines whether this instance and a <see cref="ReadOnlyUtf16CString"/> have the same character content.
    /// </summary>
    /// <param name="other">The read-only string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal character content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf16CString other) => ((ReadOnlyUtf16CString)this).Equals(other);

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf16CString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Utf16CString other) => ((ReadOnlyUtf16CString)this).CompareTo(other);

    /// <summary>
    /// Compares this instance lexicographically with a <see cref="ReadOnlyUtf16CString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The read-only string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf16CString other) => ((ReadOnlyUtf16CString)this).CompareTo(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        return obj is Utf16CString other ? CompareTo(other) : throw new ArgumentException($"Object must be of type {nameof(Utf16CString)}", nameof(obj));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Utf16CString other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => Utf16StringView.GetHashCode(Pointer);

    /// <summary>
    /// Encodes the null-terminated UTF-16 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content, or <see cref="Utf8String.Empty"/> if <see cref="Pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromUtf16Pointer(Pointer);

    /// <summary>
    /// Converts the null-terminated UTF-16 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the content, or an empty string if <see cref="Pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : AsReadOnlyView().ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to copy the UTF-16 characters of this string (excluding the null terminator) into the destination character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to encode and format this UTF-16 string as UTF-8 bytes into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the encoded bytes fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="Utf16CString"/> instances have the same character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16CString left, Utf16CString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf16CString"/> instances have different character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16CString left, Utf16CString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Utf16CString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf16CString left, Utf16CString right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16CString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf16CString left, Utf16CString right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16CString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf16CString left, Utf16CString right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16CString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf16CString left, Utf16CString right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a mutable <see cref="Utf16CString"/> to a <see cref="ReadOnlyUtf16CString"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16CString(Utf16CString str) => ReadOnlyUtf16CString.FromPointer(str.Pointer);
}
