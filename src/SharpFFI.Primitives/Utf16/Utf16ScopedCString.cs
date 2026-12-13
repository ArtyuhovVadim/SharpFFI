using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Represents a scoped, null-terminated UTF-16 string designed for interop scenarios.
/// Uses a caller-provided pinned or <c>stackalloc</c> buffer, falling back to unmanaged native memory if the buffer is insufficient.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// wraps <see cref="ScopedBuffer{T}"/> (<c>char* _pointer</c>, <c>int _length</c>, <c>bool _heapAllocated</c>; <c>16</c> bytes on 64-bit) over <c>Length + 1</c> null-terminated UTF-16 code units in caller-supplied storage or <see cref="NativeMemory"/> fallback.
/// Always dispose via <see langword="using"/>; project to <c>const char16_t*</c> / <c>LPCWSTR</c> via <see cref="AsCString"/> or <see cref="Pointer"/>.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public ref struct Utf16ScopedCString :
    IDisposable,
    IEquatable<Utf16ScopedCString>,
    IComparable<Utf16ScopedCString>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const char NullChar = '\0';
    private const byte NullByte = 0;
    private const ulong MaxUtf8BytesPerUtf16Char = 3UL;
    private const int MaxSinglePassUtf8ByteLength = 4096;

    private ScopedBuffer<char> _buffer;

    /// <summary>
    /// Gets a <see cref="Utf16ScopedCString"/> whose pointer is <see cref="ReadOnlyPtr{T}.Null"/>.
    /// </summary>
    public static Utf16ScopedCString Null => default;

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by copying a managed string (truncating at the first embedded null character, if any, and treating <see langword="null"/> as empty).
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// </summary>
    /// <param name="value">The managed string to copy, or <see langword="null"/> for an empty null-terminated string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromString(string? value, Span<char> pinnedBuffer = default) => value is null ? FromUtf16SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf16Span(value, pinnedBuffer);

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by copying a UTF-16 character span.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-16 character span to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf16Span(scoped ReadOnlySpan<char> value, Span<char> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullChar);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf16SpanNoEmbeddedNull(value, pinnedBuffer);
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
    public static Utf16ScopedCString FromUtf8Span(scoped ReadOnlySpan<byte> value, Span<char> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullByte);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf8SpanNoEmbeddedNull(value, pinnedBuffer);
    }

    /// <summary>
    /// Creates a new <see cref="Utf16ScopedCString"/> by copying up to <paramref name="length"/> UTF-16 characters from <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The non-negative maximum number of characters to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is greater than 0.</exception>
    public static Utf16ScopedCString FromPointerLength(ReadOnlyPtr<char> pointer, int length, Span<char> pinnedBuffer = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf16SpanNoEmbeddedNull(default, pinnedBuffer);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf16Span(pointer.AsReadOnlySpan(length), pinnedBuffer);
    }

    /// <summary>
    /// Copies a null-terminated UTF-16 pointer into a <see cref="Utf16ScopedCString"/> (treating null as an empty null-terminated string).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromPointer(ReadOnlyPtr<char> pointer, Span<char> pinnedBuffer = default) => pointer.IsNull ? FromUtf16SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf16SpanNoEmbeddedNull(pointer.AsNullTerminatedSpan(), pinnedBuffer);

    /// <summary>
    /// Copies a <see cref="ReadOnlyUtf16CString"/> into a <see cref="Utf16ScopedCString"/> (treating <see cref="ReadOnlyUtf16CString.Null"/> as an empty null-terminated string).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-16 C string to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf16CString(ReadOnlyUtf16CString value, Span<char> pinnedBuffer = default) => FromPointer(value.Pointer, pinnedBuffer);

    /// <summary>
    /// Decodes up to <paramref name="length"/> UTF-8 bytes starting at <paramref name="pointer"/> into a <see cref="Utf16ScopedCString"/>.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The non-negative maximum number of UTF-8 bytes to decode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is greater than 0.</exception>
    public static Utf16ScopedCString FromUtf8PointerLength(ReadOnlyPtr<byte> pointer, int length, Span<char> pinnedBuffer = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf16SpanNoEmbeddedNull(default, pinnedBuffer);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf8Span(pointer.AsReadOnlySpan(length), pinnedBuffer);
    }

    /// <summary>
    /// Decodes a null-terminated UTF-8 pointer into UTF-16 (treating null as an empty null-terminated string).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf8Pointer(ReadOnlyPtr<byte> pointer, Span<char> pinnedBuffer = default) => pointer.IsNull ? FromUtf16SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf8SpanNoEmbeddedNull(pointer.AsNullTerminatedSpan(), pinnedBuffer);

    /// <summary>
    /// Decodes a <see cref="ReadOnlyUtf8CString"/> into UTF-16 (treating <see cref="ReadOnlyUtf8CString.Null"/> as an empty null-terminated string).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-8 C string to decode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf16ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16ScopedCString FromUtf8CString(ReadOnlyUtf8CString value, Span<char> pinnedBuffer = default) => FromUtf8Pointer(value.Pointer, pinnedBuffer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf16ScopedCString(ScopedBuffer<char> buffer) => _buffer = buffer;

    /// <summary>
    /// Gets the typed read-only pointer to the null-terminated UTF-16 character buffer, or <see cref="ReadOnlyPtr{T}.Null"/> if uninitialized or disposed.
    /// </summary>
    public readonly ReadOnlyPtr<char> Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Pointer;
    }

    /// <summary>
    /// Gets the number of UTF-16 characters in this string, excluding the null terminator.
    /// </summary>
    public readonly int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Length > 0 ? _buffer.Length - 1 : 0;
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Pointer"/> is null.
    /// </summary>
    public readonly bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Pointer.IsNull;
    }

    /// <summary>
    /// Gets a value indicating whether this string is empty (<see cref="Length"/> is 0).
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Length <= 1;
    }

    private readonly Span<char> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Pointer.AsSpan(Length);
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
    /// Gets a read-only reference to the UTF-16 character at the specified index.
    /// </summary>
    /// <param name="index">The character index from the start or end of the string.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves outside <c>[0..Length)</c>.</exception>
    public readonly ref readonly char this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Forms a zero-allocation <see cref="ReadOnlyUtf16StringView"/> over the specified character <paramref name="range"/>.
    /// </summary>
    /// <param name="range">The sub-range of UTF-16 characters.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Length]</c>.</exception>
    public readonly ReadOnlyUtf16StringView this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => AsReadOnlyView()[range];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf16ScopedCString FromUtf16SpanNoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<char> pinnedBuffer)
    {
        var length = value.Length;
        var buffer = ScopedBuffer.Create(checked(length + 1), pinnedBuffer);
        value.CopyTo(buffer.AsSpan());
        buffer.Pointer[length] = NullChar;
        return new Utf16ScopedCString(buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf16ScopedCString FromUtf8SpanNoEmbeddedNull(scoped ReadOnlySpan<byte> value, Span<char> pinnedBuffer)
    {
        if (!pinnedBuffer.IsEmpty && (ulong)value.Length <= MaxUtf8BytesPerUtf16Char * (ulong)(pinnedBuffer.Length - 1))
        {
            var status = System.Text.Unicode.Utf8.ToUtf16(value, pinnedBuffer[..^1], out var bytesRead, out var written, replaceInvalidSequences: true);

            if (status == OperationStatus.Done)
            {
                pinnedBuffer[written] = NullChar;
                return new Utf16ScopedCString(ScopedBuffer<char>.WrapPinned(pinnedBuffer, written + 1));
            }

            return AllocateFromUtf8Remainder(pinnedBuffer, written, value, bytesRead);
        }

        return AllocateFromUtf8(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf16ScopedCString AllocateFromUtf8(scoped ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
        {
            return new Utf16ScopedCString(ScopedBuffer<char>.AllocateNative(1, clear: true));
        }

        if (value.Length <= MaxSinglePassUtf8ByteLength)
        {
            var maxCharLength = value.Length;
            var upperBuffer = ScopedBuffer<char>.AllocateNative(maxCharLength + 1);
            _ = System.Text.Unicode.Utf8.ToUtf16(value, upperBuffer.AsSpan(0, maxCharLength), out _, out var written, replaceInvalidSequences: true);
            upperBuffer.Pointer[written] = NullChar;
            return new Utf16ScopedCString(upperBuffer.TrimLength(written + 1));
        }

        var charCount = Utf8TranscodeHelper.GetUtf16CharCount(value);
        var buffer = ScopedBuffer<char>.AllocateNative(checked(charCount + 1));
        _ = System.Text.Unicode.Utf8.ToUtf16(value, buffer.AsSpan(0, charCount), out _, out _, replaceInvalidSequences: true);
        buffer.Pointer[charCount] = NullChar;
        return new Utf16ScopedCString(buffer);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf16ScopedCString AllocateFromUtf8Remainder(scoped ReadOnlySpan<char> pinnedBuffer, int written, scoped ReadOnlySpan<byte> value, int bytesRead)
    {
        var decodedPrefix = pinnedBuffer[..written];
        var remaining = value[bytesRead..];
        if (remaining.Length <= MaxSinglePassUtf8ByteLength)
        {
            var maxTailChars = remaining.Length;
            var upperBuffer = ScopedBuffer<char>.AllocateNative(checked(written + maxTailChars + 1));
            decodedPrefix.CopyTo(upperBuffer.AsSpan(0, written));
            _ = System.Text.Unicode.Utf8.ToUtf16(remaining, upperBuffer.AsSpan(written, maxTailChars), out _, out var tailWritten, replaceInvalidSequences: true);
            var actualChars = written + tailWritten;
            upperBuffer.Pointer[actualChars] = NullChar;
            return new Utf16ScopedCString(upperBuffer.TrimLength(actualChars + 1));
        }

        var tailChars = Utf8TranscodeHelper.GetUtf16CharCount(remaining);
        var totalChars = checked(written + tailChars);
        var buffer = ScopedBuffer<char>.AllocateNative(checked(totalChars + 1));

        decodedPrefix.CopyTo(buffer.AsSpan(0, written));
        _ = System.Text.Unicode.Utf8.ToUtf16(remaining, buffer.AsSpan(written, tailChars), out _, out _, replaceInvalidSequences: true);
        buffer.Pointer[totalChars] = NullChar;

        return new Utf16ScopedCString(buffer);
    }

#pragma warning disable CS0809
    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public readonly override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public readonly override int GetHashCode() => throw new NotSupportedException();
#pragma warning restore CS0809

    /// <summary>
    /// Converts this UTF-16 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => IsEmpty ? string.Empty : Span.ToString();

    /// <summary>
    /// Projects the underlying null-terminated UTF-16 pointer as an unmanaged <see cref="ReadOnlyUtf16CString"/> valid until this instance is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf16CString AsCString() => ReadOnlyUtf16CString.FromPointer(_buffer.Pointer);

    /// <summary>
    /// Returns a read-only span over the UTF-16 characters of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<char> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a read-only span over the UTF-16 characters of this string starting at <paramref name="start"/> (excluding the null terminator).
    /// </summary>
    /// <param name="start">The zero-based start character index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<char> AsReadOnlySpan(int start) => Span[start..];

    /// <summary>
    /// Returns a read-only span over <paramref name="length"/> UTF-16 characters of this string starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based start character index.</param>
    /// <param name="length">The number of UTF-16 characters in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<char> AsReadOnlySpan(int start, int length) => Span.Slice(start, length);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf16StringView"/> representing the content of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf16StringView AsReadOnlyView() => ReadOnlyUtf16StringView.FromPointerLength(_buffer.Pointer, Length);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf16StringView"/> over the UTF-16 characters of this string starting at <paramref name="start"/> (excluding the null terminator).
    /// </summary>
    /// <param name="start">The zero-based start character index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf16StringView AsReadOnlyView(int start) => AsReadOnlyView().Slice(start);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf16StringView"/> over <paramref name="length"/> UTF-16 characters of this string starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based start character index.</param>
    /// <param name="length">The number of UTF-16 characters in the view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf16StringView AsReadOnlyView(int start, int length) => AsReadOnlyView().Slice(start, length);

    /// <summary>
    /// Projects the UTF-16 payload characters (excluding the null terminator) as a blittable <see cref="ReadOnlyPtrSpan{T}"/> valid until this instance is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyPtrSpan<char> AsReadOnlyPtrSpan() => new(_buffer.Pointer, (nuint)Length, true);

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

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf16ScopedCString"/> have the same character content.
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal character content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Utf16ScopedCString other)
    {
        if (_buffer.Pointer == other._buffer.Pointer)
            return _buffer.Length == other._buffer.Length;
        if (_buffer.Pointer.IsNull || other._buffer.Pointer.IsNull)
            return false;

        return Span.SequenceEqual(other.Span);
    }

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf16ScopedCString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(Utf16ScopedCString other)
    {
        if (_buffer.Pointer == other._buffer.Pointer && _buffer.Length == other._buffer.Length)
            return 0;
        if (_buffer.Pointer.IsNull)
            return -1;
        if (other._buffer.Pointer.IsNull)
            return 1;

        return Span.SequenceCompareTo(other.Span);
    }

    /// <summary>
    /// Encodes this UTF-16 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8String ToUtf8String() => Utf8String.FromUtf16Span(Span);

    /// <summary>
    /// Attempts to copy the UTF-16 characters of this string (excluding the null terminator) into the destination character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to encode and format this UTF-16 string as UTF-8 bytes into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the encoded bytes fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Releases unmanaged native heap memory if it was allocated.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose() => _buffer.Dispose();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    readonly bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Determines whether two <see cref="Utf16ScopedCString"/> instances have the same character content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16ScopedCString left, Utf16ScopedCString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf16ScopedCString"/> instances have different character content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16ScopedCString left, Utf16ScopedCString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a non-null <see cref="Utf16ScopedCString"/> and a character span have the same character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16ScopedCString left, ReadOnlySpan<char> right) => !left.IsNull && left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="Utf16ScopedCString"/> and a character span have different character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16ScopedCString left, ReadOnlySpan<char> right) => !(left == right);

    /// <summary>
    /// Determines whether a character span and a non-null <see cref="Utf16ScopedCString"/> have the same character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlySpan<char> left, Utf16ScopedCString right) => right == left;

    /// <summary>
    /// Determines whether a character span and a <see cref="Utf16ScopedCString"/> have different character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlySpan<char> left, Utf16ScopedCString right) => !(right == left);

    /// <summary>
    /// Determines whether a <see cref="Utf16ScopedCString"/> and a nullable managed <see cref="string"/> have the same value (<see cref="Null"/> matches <see langword="null"/>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf16ScopedCString left, string? right) => right is null ? left.IsNull : !left.IsNull && left.Span.SequenceEqual(right.AsSpan());

    /// <summary>
    /// Determines whether a <see cref="Utf16ScopedCString"/> and a nullable managed <see cref="string"/> have different values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf16ScopedCString left, string? right) => !(left == right);

    /// <summary>
    /// Determines whether a nullable managed <see cref="string"/> and a <see cref="Utf16ScopedCString"/> have the same value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(string? left, Utf16ScopedCString right) => right == left;

    /// <summary>
    /// Determines whether a nullable managed <see cref="string"/> and a <see cref="Utf16ScopedCString"/> have different values.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(string? left, Utf16ScopedCString right) => !(right == left);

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
}
