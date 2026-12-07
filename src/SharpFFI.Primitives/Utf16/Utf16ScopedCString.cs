using System.Buffers;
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
/// Represents a scoped, null-terminated UTF-16 string designed for interop scenarios.
/// Uses a caller-provided pinned or <c>stackalloc</c> buffer, falling back to unmanaged native memory if the buffer is insufficient.
/// </summary>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// <list type="bullet">
/// <item><description><b>Fields:</b> <c>char* _pointer</c>, <c>int _length</c>, <c>bool _heapAllocated</c> (<c>16</c> bytes on 64-bit with trailing alignment padding).</description></item>
/// <item><description><b>Target Buffer:</b> <c>(Length + 1) * sizeof(char)</c> contiguous bytes in caller-supplied <c>stackalloc</c>/pinned storage or <see cref="NativeMemory"/> fallback, always terminated by <c>'\0'</c>.</description></item>
/// </list>
/// </para>
/// <para>
/// Always dispose instances via <see langword="using"/> so any fallback unmanaged allocation is released when leaving the scope.
/// Implicitly converts to <see cref="ReadOnlyUtf16CString"/> (<c>const char16_t*</c> / <c>LPCWSTR</c>) for passing directly to <see cref="LibraryImportAttribute"/> methods.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct Utf16ScopedCString :
    IDisposable,
    IEquatable<Utf16ScopedCString>,
    IComparable<Utf16ScopedCString>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const char NullChar = '\0';
    private const byte NullByte = 0;
    private const ulong MaxUtf8BytesPerUtf16Char = 3UL;

    private char* _pointer;
    private int _length;
    private bool _heapAllocated;

    /// <summary>
    /// Gets a <see cref="Utf16ScopedCString"/> whose pointer is <see langword="null"/>.
    /// </summary>
    public static Utf16ScopedCString Null => default;

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by copying a managed string.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the string contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The managed string to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromString(string value, Span<char> pinnedBuffer = default)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromUtf16Span(value, pinnedBuffer);
    }

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by copying a UTF-16 character span.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-16 character span to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf16Span(ReadOnlySpan<char> value, Span<char> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullChar);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        var length = value.Length;
        if (length < pinnedBuffer.Length)
        {
            value.CopyTo(pinnedBuffer);
            pinnedBuffer[length] = NullChar;
            return new Utf16ScopedCString((char*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), length, heapAllocated: false);
        }

        return AllocateFromUtf16(value);
    }

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by decoding a UTF-8 byte span into UTF-16 characters.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null bytes, it is truncated at the first null byte.
    /// </summary>
    /// <param name="value">The UTF-8 byte span to decode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf8Span(ReadOnlySpan<byte> value, Span<char> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullByte);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf8SpanNoEmbeddedNull(value, pinnedBuffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf16ScopedCString FromUtf8SpanNoEmbeddedNull(ReadOnlySpan<byte> value, Span<char> pinnedBuffer)
    {
        if (!pinnedBuffer.IsEmpty && (ulong)value.Length <= MaxUtf8BytesPerUtf16Char * (ulong)(pinnedBuffer.Length - 1))
        {
            var status = System.Text.Unicode.Utf8.ToUtf16(value, pinnedBuffer[..^1], out var bytesRead, out var written, replaceInvalidSequences: true);

            if (status == OperationStatus.Done)
            {
                pinnedBuffer[written] = NullChar;
                return new Utf16ScopedCString((char*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), written, heapAllocated: false);
            }

            return AllocateFromUtf8Remainder(pinnedBuffer, written, value, bytesRead);
        }

        return AllocateFromUtf8(value);
    }

    /// <summary>
    /// Decodes a <see cref="ReadOnlyUtf8CString"/> into UTF-16, preserving <see cref="Null"/> when <paramref name="value"/> is null.
    /// </summary>
    /// <param name="value">The null-terminated UTF-8 C string to decode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/>, or <see cref="Null"/> if <paramref name="value"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf8CString(ReadOnlyUtf8CString value, Span<char> pinnedBuffer = default) =>
        value.IsNull ? Null : FromUtf8SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(value.Pointer), pinnedBuffer);

    /// <summary>
    /// Decodes a <see cref="Utf8CString"/> into UTF-16, preserving <see cref="Null"/> when <paramref name="value"/> is null.
    /// </summary>
    /// <param name="value">The null-terminated UTF-8 C string to decode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/>, or <see cref="Null"/> if <paramref name="value"/> is null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf8CString(Utf8CString value, Span<char> pinnedBuffer = default) =>
        value.IsNull ? Null : FromUtf8SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(value.Pointer), pinnedBuffer);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf16ScopedCString AllocateFromUtf16(ReadOnlySpan<char> value)
    {
        var length = value.Length;
        var pointer = (char*)NativeMemory.Alloc((nuint)(length + 1) * sizeof(char));
        value.CopyTo(new Span<char>(pointer, length));
        pointer[length] = NullChar;
        return new Utf16ScopedCString(pointer, length, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf16ScopedCString AllocateFromUtf8(ReadOnlySpan<byte> value)
    {
        var charCount = Utf8TranscodeHelper.GetUtf16CharCount(value);
        var pointer = (char*)NativeMemory.Alloc((nuint)(charCount + 1) * sizeof(char));
        if (charCount > 0)
            _ = System.Text.Unicode.Utf8.ToUtf16(value, new Span<char>(pointer, charCount), out _, out _, replaceInvalidSequences: true);

        pointer[charCount] = NullChar;
        return new Utf16ScopedCString(pointer, charCount, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf16ScopedCString AllocateFromUtf8Remainder(ReadOnlySpan<char> pinnedBuffer, int written, ReadOnlySpan<byte> value, int bytesRead)
    {
        var decodedPrefix = pinnedBuffer[..written];
        var remaining = value[bytesRead..];
        var tailChars = Utf8TranscodeHelper.GetUtf16CharCount(remaining);
        var totalChars = checked(written + tailChars);
        var pointer = (char*)NativeMemory.Alloc(((nuint)totalChars + 1) * sizeof(char));

        decodedPrefix.CopyTo(new Span<char>(pointer, written));
        _ = System.Text.Unicode.Utf8.ToUtf16(remaining, new Span<char>(pointer + written, tailChars), out _, out _, replaceInvalidSequences: true);
        pointer[totalChars] = NullChar;

        return new Utf16ScopedCString(pointer, totalChars, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16ScopedCString(char* pointer, int length, bool heapAllocated)
    {
        _pointer = pointer;
        _length = length;
        _heapAllocated = heapAllocated;
    }

    private readonly Span<char> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer, _length);
    }

    /// <summary>
    /// Gets a read-only reference to the UTF-16 character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is negative or greater than or equal to <see cref="Length"/>.</exception>
    public readonly ref readonly char this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Gets the raw pointer to the null-terminated UTF-16 character buffer, or <see langword="null"/> if uninitialized or disposed.
    /// </summary>
    public readonly char* Pointer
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
    /// Gets the number of UTF-16 characters in this string, excluding the null terminator.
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
    /// Returns a read-only span over the UTF-16 characters of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<char> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf16StringView"/> representing the content of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf16StringView AsReadOnlyView() => ReadOnlyUtf16StringView.FromPointerLength(_pointer, _length);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf16RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf16RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

    /// <summary>
    /// Returns an enumeration that iterates through the UTF-16 characters (<see cref="char"/>) in this string.
    /// </summary>
    /// <returns>A <see cref="Utf16CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf16CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public readonly override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public readonly override int GetHashCode() => throw new NotSupportedException();

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf16ScopedCString"/> have the same character content.
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal character content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Utf16ScopedCString other)
    {
        if (_pointer == other._pointer) return _length == other._length;
        if (_pointer is null || other._pointer is null) return false;
        return AsReadOnlyView().Equals(other.AsReadOnlyView());
    }

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf16ScopedCString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(Utf16ScopedCString other)
    {
        if (_pointer == other._pointer && _length == other._length) return 0;
        if (_pointer is null) return -1;
        if (other._pointer is null) return 1;
        return AsReadOnlyView().CompareTo(other.AsReadOnlyView());
    }

    /// <summary>
    /// Encodes this UTF-16 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8String ToUtf8String() => Utf8String.FromUtf16Span(Span);

    /// <summary>
    /// Converts this UTF-16 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => IsEmpty ? string.Empty : Span.ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <summary>
    /// Attempts to copy the UTF-16 characters of this string (excluding the null terminator) into the destination character span.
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
    /// Attempts to encode and format this UTF-16 string as UTF-8 bytes into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the encoded bytes fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="Utf16ScopedCString"/> instances have the same character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16ScopedCString left, Utf16ScopedCString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf16ScopedCString"/> instances have different character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16ScopedCString left, Utf16ScopedCString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether one <see cref="Utf16ScopedCString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf16ScopedCString left, Utf16ScopedCString right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16ScopedCString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf16ScopedCString left, Utf16ScopedCString right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16ScopedCString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf16ScopedCString left, Utf16ScopedCString right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf16ScopedCString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf16ScopedCString left, Utf16ScopedCString right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="Utf16ScopedCString"/> to an unmanaged <see cref="ReadOnlyUtf16CString"/> pointer wrapper.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16CString(Utf16ScopedCString str) => ReadOnlyUtf16CString.FromPointer(str._pointer);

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
