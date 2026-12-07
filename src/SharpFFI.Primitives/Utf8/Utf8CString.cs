using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents a non-owning pointer wrapper for a null-terminated UTF-8 string (<c>char*</c>).
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <list type="bullet">
/// <item><description><b>Size / Alignment:</b> <c>sizeof(nint)</c> (<c>8</c> bytes on 64-bit, <c>4</c> bytes on 32-bit) / <c>sizeof(nint)</c>.</description></item>
/// <item><description><b>Fields:</b> <c>[0..sizeof(nint))</c> — <c>byte* Pointer</c> (address of a null-terminated UTF-8 buffer, or <c>null</c>).</description></item>
/// <item><description><b>C / C++ ABI equivalent:</b> <c>char*</c> / <c>uint8_t*</c>.</description></item>
/// </list>
/// </para>
/// <para>
/// Non-owning pointer value type; passed directly as a raw pointer in <see cref="LibraryImportAttribute"/> declarations (with <see cref="DisableRuntimeMarshallingAttribute"/> enabled on the consuming assembly) and supports zero-copy <c>fixed</c> pinning in <see cref="Span{T}"/>.
/// When pointing to memory on the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct Utf8CString :
    IEquatable<Utf8CString>,
    IEquatable<ReadOnlyUtf8CString>,
    IComparable<Utf8CString>,
    IComparable<ReadOnlyUtf8CString>,
    IComparable,
    IComparisonOperators<Utf8CString, Utf8CString, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// Gets a <see cref="Utf8CString"/> whose pointer is <see langword="null"/>.
    /// </summary>
    public static Utf8CString Null => default;

    /// <summary>
    /// The raw pointer to the null-terminated UTF-8 byte buffer.
    /// </summary>
    public readonly byte* Pointer;

    /// <summary>
    /// Creates a <see cref="Utf8CString"/> from a raw byte pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="Utf8CString"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this instance.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8CString FromPointer(byte* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="Utf8CString"/> from an unmanaged integer pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="Utf8CString"/> instance.</returns>
    /// <remarks>
    /// The caller is responsible for ensuring that the memory at <paramref name="pointer"/> remains valid, accessible, and pinned (if allocated on the managed GC heap) for the entire lifetime of this instance.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8CString FromPointer(nint pointer) => new((byte*)pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8CString(byte* pointer) => Pointer = pointer;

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
        get => Pointer is null || *Pointer == 0;
    }

    /// <summary>
    /// Gets a mutable reference to the byte at the specified index.
    /// </summary>
    /// <param name="index">The zero-based offset from the starting pointer.</param>
    public ref byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Pointer[index];
    }

    /// <summary>
    /// Returns a mutable byte span over the string up to the null terminator, or an empty span if <see cref="Pointer"/> is <see langword="null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<byte> AsSpan() => new(Pointer, Utf8StringView.GetLength(Pointer));

    /// <summary>
    /// Returns a read-only byte span over the string up to the null terminator, or an empty span if <see cref="Pointer"/> is <see langword="null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsReadOnlySpan() => MemoryMarshal.CreateReadOnlySpanFromNullTerminated(Pointer);

    /// <summary>
    /// Creates a mutable <see cref="Utf8StringView"/> over the string up to the null terminator.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8StringView AsView() => Utf8StringView.FromPointer(Pointer);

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
    /// Determines whether this instance and another <see cref="Utf8CString"/> have the same byte content.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Utf8CString other) => ((ReadOnlyUtf8CString)this).Equals(other);

    /// <summary>
    /// Determines whether this instance and a <see cref="ReadOnlyUtf8CString"/> have the same byte content.
    /// </summary>
    /// <param name="other">The read-only string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf8CString other) => ((ReadOnlyUtf8CString)this).Equals(other);

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf8CString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Utf8CString other) => ((ReadOnlyUtf8CString)this).CompareTo(other);

    /// <summary>
    /// Compares this instance lexicographically with a <see cref="ReadOnlyUtf8CString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The read-only string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf8CString other) => ((ReadOnlyUtf8CString)this).CompareTo(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        return obj is Utf8CString other ? CompareTo(other) : throw new ArgumentException($"Object must be of type {nameof(Utf8CString)}", nameof(obj));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Utf8CString other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => Utf8StringView.GetHashCode(Pointer);

    /// <summary>
    /// Copies the null-terminated UTF-8 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content, or <see cref="Utf8String.Empty"/> if <see cref="Pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromPointer(Pointer);

    /// <summary>
    /// Decodes the null-terminated UTF-8 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content, or an empty string if <see cref="Pointer"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : AsReadOnlyView().ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to decode and format this UTF-8 string into the destination UTF-16 character span.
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
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="Utf8CString"/> instances have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8CString left, Utf8CString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf8CString"/> instances have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8CString left, Utf8CString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Utf8CString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf8CString left, Utf8CString right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8CString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf8CString left, Utf8CString right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8CString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf8CString left, Utf8CString right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8CString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf8CString left, Utf8CString right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a mutable <see cref="Utf8CString"/> to a <see cref="ReadOnlyUtf8CString"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf8CString(Utf8CString str) => ReadOnlyUtf8CString.FromPointer(str.Pointer);
}
