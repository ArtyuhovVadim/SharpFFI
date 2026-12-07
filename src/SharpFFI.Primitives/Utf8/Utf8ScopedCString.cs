using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;

#pragma warning disable CS0809

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents a scoped, null-terminated UTF-8 string designed for interop scenarios.
/// Uses a caller-provided pinned or <c>stackalloc</c> buffer, falling back to unmanaged native memory if the buffer is insufficient.
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// <list type="bullet">
/// <item><description><b>Fields:</b> <c>byte* _pointer</c>, <c>int _length</c>, <c>bool _heapAllocated</c> (<c>16</c> bytes on 64-bit with trailing alignment padding).</description></item>
/// <item><description><b>Target Buffer:</b> <c>Length + 1</c> contiguous bytes in caller-supplied <c>stackalloc</c>/pinned storage or <see cref="NativeMemory"/> fallback, always terminated by <c>'\0'</c>.</description></item>
/// </list>
/// </para>
/// <para>
/// Always dispose instances via <see langword="using"/> so any fallback unmanaged allocation is released when leaving the scope.
/// Implicitly converts to <see cref="ReadOnlyUtf8CString"/> (<c>const char*</c>) for passing directly to <see cref="LibraryImportAttribute"/> methods.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct Utf8ScopedCString :
    IDisposable,
    IEquatable<Utf8ScopedCString>,
    IComparable<Utf8ScopedCString>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const char NullChar = '\0';
    private const byte NullByte = 0;

    private byte* _pointer;
    private int _length;
    private bool _heapAllocated;

    /// <summary>
    /// Gets a <see cref="Utf8ScopedCString"/> whose pointer is <see langword="null"/>.
    /// </summary>
    public static Utf8ScopedCString Null => default;

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by encoding a managed string into UTF-8.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the string contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The managed string to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromString(string value, Span<byte> pinnedBuffer = default)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromUtf16Span(value, pinnedBuffer);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by encoding a UTF-16 character span into UTF-8.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-16 character span to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16Span(ReadOnlySpan<char> value, Span<byte> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullChar);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf16SpanNoEmbeddedNull(value, pinnedBuffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf8ScopedCString FromUtf16SpanNoEmbeddedNull(ReadOnlySpan<char> value, Span<byte> pinnedBuffer)
    {
        if (value.Length < pinnedBuffer.Length)
        {
            var status = System.Text.Unicode.Utf8.FromUtf16(value, pinnedBuffer[..^1], out var charsRead, out var written, replaceInvalidSequences: true);

            if (status == OperationStatus.Done)
            {
                pinnedBuffer[written] = NullByte;
                return new Utf8ScopedCString((byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), written, heapAllocated: false);
            }

            return AllocateFromUtf16Remainder(pinnedBuffer, written, value, charsRead);
        }

        return AllocateFromUtf16(value);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by copying a UTF-8 byte span.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-8 byte span to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf8Span(ReadOnlySpan<byte> value, Span<byte> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullByte);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        var length = value.Length;
        if (length < pinnedBuffer.Length)
        {
            value.CopyTo(pinnedBuffer);
            pinnedBuffer[length] = NullByte;
            return new Utf8ScopedCString((byte*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), length, heapAllocated: false);
        }

        return AllocateFromUtf8(value);
    }

    /// <summary>
    /// Encodes a <see cref="ReadOnlyUtf16CString"/> into UTF-8, preserving <see cref="Null"/> when <paramref name="value"/> is null.
    /// </summary>
    /// <param name="value">The null-terminated UTF-16 C string to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/>, or <see cref="Null"/> if <paramref name="value"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16CString(ReadOnlyUtf16CString value, Span<byte> pinnedBuffer = default) =>
        value.IsNull ? Null : FromUtf16SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(value.Pointer), pinnedBuffer);

    /// <summary>
    /// Encodes a <see cref="Utf16CString"/> into UTF-8, preserving <see cref="Null"/> when <paramref name="value"/> is null.
    /// </summary>
    /// <param name="value">The null-terminated UTF-16 C string to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/>, or <see cref="Null"/> if <paramref name="value"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16CString(Utf16CString value, Span<byte> pinnedBuffer = default) =>
        value.IsNull ? Null : FromUtf16SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(value.Pointer), pinnedBuffer);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf8ScopedCString AllocateFromUtf16(ReadOnlySpan<char> value)
    {
        var length = Utf8TranscodeHelper.GetUtf8ByteCount(value);
        var pointer = (byte*)NativeMemory.Alloc((nuint)(length + 1));
        if (length > 0)
            _ = System.Text.Unicode.Utf8.FromUtf16(value, new Span<byte>(pointer, length), out _, out _, replaceInvalidSequences: true);

        pointer[length] = NullByte;
        return new Utf8ScopedCString(pointer, length, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf8ScopedCString AllocateFromUtf16Remainder(ReadOnlySpan<byte> pinnedBuffer, int written, ReadOnlySpan<char> value, int charsRead)
    {
        var encodedPrefix = pinnedBuffer[..written];
        var remaining = value[charsRead..];
        var tailLength = Utf8TranscodeHelper.GetUtf8ByteCount(remaining);
        var totalLength = checked(written + tailLength);
        var pointer = (byte*)NativeMemory.Alloc((nuint)totalLength + 1);

        encodedPrefix.CopyTo(new Span<byte>(pointer, written));
        _ = System.Text.Unicode.Utf8.FromUtf16(remaining, new Span<byte>(pointer + written, tailLength), out _, out _, replaceInvalidSequences: true);
        pointer[totalLength] = NullByte;

        return new Utf8ScopedCString(pointer, totalLength, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf8ScopedCString AllocateFromUtf8(ReadOnlySpan<byte> value)
    {
        var length = value.Length;
        var pointer = (byte*)NativeMemory.Alloc((nuint)(length + 1));
        value.CopyTo(new Span<byte>(pointer, length));
        pointer[length] = NullByte;
        return new Utf8ScopedCString(pointer, length, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8ScopedCString(byte* pointer, int length, bool heapAllocated)
    {
        _pointer = pointer;
        _length = length;
        _heapAllocated = heapAllocated;
    }

    private readonly Span<byte> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer, _length);
    }

    /// <summary>
    /// Gets a read-only reference to the UTF-8 byte at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the byte to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is negative or greater than or equal to <see cref="Length"/>.</exception>
    public readonly ref readonly byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Gets the raw pointer to the null-terminated UTF-8 byte buffer, or <see langword="null"/> if uninitialized or disposed.
    /// </summary>
    public readonly byte* Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _pointer;
    }

    /// <summary>
    /// Gets a value indicating whether the underlying pointer is <see langword="null"/>.
    /// </summary>
    public readonly bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _pointer is null;
    }

    /// <summary>
    /// Gets the number of UTF-8 bytes in this string, excluding the null terminator.
    /// </summary>
    public readonly int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length;
    }

    /// <summary>
    /// Gets a value indicating whether this string is empty (<see cref="Length"/> is 0).
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Length == 0;
    }

    /// <summary>
    /// Returns a read-only span over the UTF-8 bytes of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> representing the content of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf8StringView AsReadOnlyView() => ReadOnlyUtf8StringView.FromPointerLength(_pointer, _length);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

    /// <summary>
    /// Returns an enumeration that decodes and iterates through the UTF-16 characters (<see cref="char"/>) represented by this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public readonly override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public readonly override int GetHashCode() => throw new NotSupportedException();

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf8ScopedCString"/> have the same byte content.
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Utf8ScopedCString other)
    {
        if (_pointer == other._pointer) return _length == other._length;
        if (_pointer is null || other._pointer is null) return false;
        return AsReadOnlyView().Equals(other.AsReadOnlyView());
    }

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf8ScopedCString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(Utf8ScopedCString other)
    {
        if (_pointer == other._pointer && _length == other._length) return 0;
        if (_pointer is null) return -1;
        if (other._pointer is null) return 1;
        return AsReadOnlyView().CompareTo(other.AsReadOnlyView());
    }

    /// <summary>
    /// Copies this UTF-8 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8String ToUtf8String() => Utf8String.FromUtf8Span(Span);

    /// <summary>
    /// Decodes this UTF-8 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => IsEmpty ? string.Empty : Encoding.UTF8.GetString(Span);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to decode and format this UTF-8 string into the destination UTF-16 character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="Utf8ScopedCString"/> instances have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8ScopedCString left, Utf8ScopedCString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf8ScopedCString"/> instances have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8ScopedCString left, Utf8ScopedCString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Utf8ScopedCString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf8ScopedCString left, Utf8ScopedCString right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8ScopedCString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf8ScopedCString left, Utf8ScopedCString right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8ScopedCString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf8ScopedCString left, Utf8ScopedCString right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8ScopedCString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf8ScopedCString left, Utf8ScopedCString right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="Utf8ScopedCString"/> to an unmanaged <see cref="ReadOnlyUtf8CString"/> pointer wrapper.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf8CString(Utf8ScopedCString str) => ReadOnlyUtf8CString.FromPointer(str._pointer);

    /// <summary>
    /// Releases unmanaged native heap memory if it was allocated.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        if (_heapAllocated)
        {
            NativeMemory.Free(_pointer);
            _heapAllocated = false;
        }

        _pointer = null;
        _length = 0;
    }
}
