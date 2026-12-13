using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents a scoped, null-terminated UTF-8 string designed for interop scenarios.
/// Uses a caller-provided pinned or <c>stackalloc</c> buffer, falling back to unmanaged native memory if the buffer is insufficient.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// wraps <see cref="ScopedBuffer{T}"/> (<c>byte* _pointer</c>, <c>int _length</c>, <c>bool _heapAllocated</c>; <c>16</c> bytes on 64-bit) over <c>Length + 1</c> null-terminated UTF-8 bytes in caller-supplied storage or <see cref="NativeMemory"/> fallback.
/// Always dispose via <see langword="using"/>; project to <c>const char*</c> via <see cref="AsCString"/> or <see cref="Pointer"/>.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public ref struct Utf8ScopedCString :
    IDisposable,
    IEquatable<Utf8ScopedCString>,
    IComparable<Utf8ScopedCString>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    private const char NullChar = '\0';
    private const byte NullByte = 0;
    private const int MaxUtf8BytesPerChar = 3;
    private const int MaxSinglePassCharLength = 4096;

    private ScopedBuffer<byte> _buffer;

    /// <summary>
    /// Gets a <see cref="Utf8ScopedCString"/> whose pointer is <see cref="ReadOnlyPtr{T}.Null"/>.
    /// </summary>
    public static Utf8ScopedCString Null => default;

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by encoding a managed string into UTF-8 (truncating at the first embedded null character, if any, and treating <see langword="null"/> as empty).
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// </summary>
    /// <param name="value">The managed string to encode, or <see langword="null"/> for an empty null-terminated string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromString(string? value, Span<byte> pinnedBuffer = default) => value is null ? FromUtf8SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf16Span(value, pinnedBuffer);

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by encoding a UTF-16 character span into UTF-8.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-16 character span to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16Span(scoped ReadOnlySpan<char> value, Span<byte> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullChar);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf16SpanNoEmbeddedNull(value, pinnedBuffer);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by copying a UTF-8 byte span.
    /// Uses <paramref name="pinnedBuffer"/> if sufficient; otherwise allocates unmanaged native memory.
    /// If the span contains embedded null bytes, it is truncated at the first null byte.
    /// </summary>
    /// <param name="value">The UTF-8 byte span to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer, typically allocated on the stack via <c>stackalloc</c> or pinned.</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf8Span(scoped ReadOnlySpan<byte> value, Span<byte> pinnedBuffer = default)
    {
        var indexOfNullTerminator = value.IndexOf(NullByte);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf8SpanNoEmbeddedNull(value, pinnedBuffer);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8ScopedCString"/> by copying up to <paramref name="length"/> UTF-8 bytes from <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The non-negative maximum number of bytes to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is greater than 0.</exception>
    public static Utf8ScopedCString FromPointerLength(ReadOnlyPtr<byte> pointer, int length, Span<byte> pinnedBuffer = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf8SpanNoEmbeddedNull(default, pinnedBuffer);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf8Span(pointer.AsReadOnlySpan(length), pinnedBuffer);
    }

    /// <summary>
    /// Copies a null-terminated UTF-8 pointer into a <see cref="Utf8ScopedCString"/> (treating null as an empty null-terminated string).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromPointer(ReadOnlyPtr<byte> pointer, Span<byte> pinnedBuffer = default) => pointer.IsNull ? FromUtf8SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf8SpanNoEmbeddedNull(pointer.AsNullTerminatedSpan(), pinnedBuffer);

    /// <summary>
    /// Copies a <see cref="ReadOnlyUtf8CString"/> into a <see cref="Utf8ScopedCString"/> (treating <see cref="ReadOnlyUtf8CString.Null"/> as an empty null-terminated string).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-8 C string to copy.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf8CString(ReadOnlyUtf8CString value, Span<byte> pinnedBuffer = default) => FromPointer(value.Pointer, pinnedBuffer);

    /// <summary>
    /// Encodes up to <paramref name="length"/> UTF-16 characters starting at <paramref name="pointer"/> into a <see cref="Utf8ScopedCString"/>.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The non-negative maximum number of UTF-16 characters to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is greater than 0.</exception>
    public static Utf8ScopedCString FromUtf16PointerLength(ReadOnlyPtr<char> pointer, int length, Span<byte> pinnedBuffer = default)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf8SpanNoEmbeddedNull(default, pinnedBuffer);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf16Span(pointer.AsReadOnlySpan(length), pinnedBuffer);
    }

    /// <summary>
    /// Encodes a null-terminated UTF-16 pointer into UTF-8 (treating null as an empty null-terminated string).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16Pointer(ReadOnlyPtr<char> pointer, Span<byte> pinnedBuffer = default) => pointer.IsNull ? FromUtf8SpanNoEmbeddedNull(default, pinnedBuffer) : FromUtf16SpanNoEmbeddedNull(pointer.AsNullTerminatedSpan(), pinnedBuffer);

    /// <summary>
    /// Encodes a <see cref="ReadOnlyUtf16CString"/> into UTF-8 (treating <see cref="ReadOnlyUtf16CString.Null"/> as an empty null-terminated string).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-16 C string to encode.</param>
    /// <param name="pinnedBuffer">An optional destination buffer (typically <c>stackalloc</c>).</param>
    /// <returns>A new <see cref="Utf8ScopedCString"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8ScopedCString FromUtf16CString(ReadOnlyUtf16CString value, Span<byte> pinnedBuffer = default) => FromUtf16Pointer(value.Pointer, pinnedBuffer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8ScopedCString(ScopedBuffer<byte> buffer) => _buffer = buffer;

    /// <summary>
    /// Gets the typed read-only pointer to the null-terminated UTF-8 byte buffer, or <see cref="ReadOnlyPtr{T}.Null"/> if uninitialized or disposed.
    /// </summary>
    public readonly ReadOnlyPtr<byte> Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Pointer;
    }

    /// <summary>
    /// Gets the number of UTF-8 bytes in this string, excluding the null terminator.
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

    private readonly Span<byte> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _buffer.Pointer.AsSpan(Length);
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
    /// Gets a read-only reference to the UTF-8 byte at the specified index.
    /// </summary>
    /// <param name="index">The byte index from the start or end of the string.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves outside <c>[0..Length)</c>.</exception>
    public readonly ref readonly byte this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Forms a zero-allocation <see cref="ReadOnlyUtf8StringView"/> over the specified byte <paramref name="range"/>.
    /// </summary>
    /// <param name="range">The sub-range of UTF-8 bytes.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Length]</c>.</exception>
    public readonly ReadOnlyUtf8StringView this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => AsReadOnlyView()[range];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf8ScopedCString FromUtf8SpanNoEmbeddedNull(scoped ReadOnlySpan<byte> value, Span<byte> pinnedBuffer)
    {
        var length = value.Length;
        var buffer = ScopedBuffer.Create(checked(length + 1), pinnedBuffer);
        value.CopyTo(buffer.AsSpan());
        buffer.Pointer[length] = NullByte;
        return new Utf8ScopedCString(buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static Utf8ScopedCString FromUtf16SpanNoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<byte> pinnedBuffer)
    {
        if (value.Length < pinnedBuffer.Length)
        {
            var status = System.Text.Unicode.Utf8.FromUtf16(value, pinnedBuffer[..^1], out var charsRead, out var written, replaceInvalidSequences: true);

            if (status == OperationStatus.Done)
            {
                pinnedBuffer[written] = NullByte;
                return new Utf8ScopedCString(ScopedBuffer<byte>.WrapPinned(pinnedBuffer, written + 1));
            }

            return AllocateFromUtf16Remainder(pinnedBuffer, written, value, charsRead);
        }

        return AllocateFromUtf16(value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf8ScopedCString AllocateFromUtf16(scoped ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
        {
            return new Utf8ScopedCString(ScopedBuffer<byte>.AllocateNative(1, clear: true));
        }

        if (value.Length <= MaxSinglePassCharLength)
        {
            var maxByteLength = value.Length * MaxUtf8BytesPerChar;
            var upperBuffer = ScopedBuffer<byte>.AllocateNative(maxByteLength + 1);
            _ = System.Text.Unicode.Utf8.FromUtf16(value, upperBuffer.AsSpan(0, maxByteLength), out _, out var written, replaceInvalidSequences: true);
            upperBuffer.Pointer[written] = NullByte;
            return new Utf8ScopedCString(upperBuffer.TrimLength(written + 1));
        }

        var length = Utf8TranscodeHelper.GetUtf8ByteCount(value);
        var buffer = ScopedBuffer<byte>.AllocateNative(checked(length + 1));
        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer.AsSpan(0, length), out _, out _, replaceInvalidSequences: true);
        buffer.Pointer[length] = NullByte;
        return new Utf8ScopedCString(buffer);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static Utf8ScopedCString AllocateFromUtf16Remainder(scoped ReadOnlySpan<byte> pinnedBuffer, int written, scoped ReadOnlySpan<char> value, int charsRead)
    {
        var encodedPrefix = pinnedBuffer[..written];
        var remaining = value[charsRead..];
        if (remaining.Length <= MaxSinglePassCharLength)
        {
            var maxTailLength = remaining.Length * MaxUtf8BytesPerChar;
            var upperBuffer = ScopedBuffer<byte>.AllocateNative(checked(written + maxTailLength + 1));
            encodedPrefix.CopyTo(upperBuffer.AsSpan(0, written));
            _ = System.Text.Unicode.Utf8.FromUtf16(remaining, upperBuffer.AsSpan(written, maxTailLength), out _, out var tailWritten, replaceInvalidSequences: true);
            var actualLength = written + tailWritten;
            upperBuffer.Pointer[actualLength] = NullByte;
            return new Utf8ScopedCString(upperBuffer.TrimLength(actualLength + 1));
        }

        var tailLength = Utf8TranscodeHelper.GetUtf8ByteCount(remaining);
        var totalLength = checked(written + tailLength);
        var buffer = ScopedBuffer<byte>.AllocateNative(checked(totalLength + 1));

        encodedPrefix.CopyTo(buffer.AsSpan(0, written));
        _ = System.Text.Unicode.Utf8.FromUtf16(remaining, buffer.AsSpan(written, tailLength), out _, out _, replaceInvalidSequences: true);
        buffer.Pointer[totalLength] = NullByte;

        return new Utf8ScopedCString(buffer);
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
    /// Decodes this UTF-8 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly override string ToString() => IsEmpty ? string.Empty : Encoding.UTF8.GetString(Span);

    /// <summary>
    /// Projects the underlying null-terminated UTF-8 pointer as an unmanaged <see cref="ReadOnlyUtf8CString"/> valid until this instance is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf8CString AsCString() => ReadOnlyUtf8CString.FromPointer(_buffer.Pointer);

    /// <summary>
    /// Returns a read-only span over the UTF-8 bytes of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a read-only span over the UTF-8 bytes of this string starting at <paramref name="start"/> (excluding the null terminator).
    /// </summary>
    /// <param name="start">The zero-based start byte index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> AsReadOnlySpan(int start) => Span[start..];

    /// <summary>
    /// Returns a read-only span over <paramref name="length"/> UTF-8 bytes of this string starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based start byte index.</param>
    /// <param name="length">The number of UTF-8 bytes in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<byte> AsReadOnlySpan(int start, int length) => Span.Slice(start, length);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> representing the content of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf8StringView AsReadOnlyView() => ReadOnlyUtf8StringView.FromPointerLength(_buffer.Pointer, Length);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> over the UTF-8 bytes of this string starting at <paramref name="start"/> (excluding the null terminator).
    /// </summary>
    /// <param name="start">The zero-based start byte index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf8StringView AsReadOnlyView(int start) => AsReadOnlyView().Slice(start);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> over <paramref name="length"/> UTF-8 bytes of this string starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based start byte index.</param>
    /// <param name="length">The number of UTF-8 bytes in the view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyUtf8StringView AsReadOnlyView(int start, int length) => AsReadOnlyView().Slice(start, length);

    /// <summary>
    /// Projects the UTF-8 payload bytes (excluding the null terminator) as a blittable <see cref="ReadOnlyPtrSpan{T}"/> valid until this instance is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyPtrSpan<byte> AsReadOnlyPtrSpan() => new(_buffer.Pointer, (nuint)Length, true);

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

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf8ScopedCString"/> have the same byte content.
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool Equals(Utf8ScopedCString other)
    {
        if (_buffer.Pointer == other._buffer.Pointer)
            return _buffer.Length == other._buffer.Length;
        if (_buffer.Pointer.IsNull || other._buffer.Pointer.IsNull)
            return false;

        return Span.SequenceEqual(other.Span);
    }

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf8ScopedCString"/> (<see cref="Null"/> precedes non-null instances).
    /// </summary>
    /// <param name="other">The scoped string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly int CompareTo(Utf8ScopedCString other)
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
    /// Copies this UTF-8 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8String ToUtf8String() => Utf8String.FromUtf8Span(Span);

    /// <summary>
    /// Attempts to decode and format this UTF-8 string into the destination UTF-16 character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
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
    /// Determines whether two <see cref="Utf8ScopedCString"/> instances have the same byte content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8ScopedCString left, Utf8ScopedCString right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf8ScopedCString"/> instances have different byte content.
    /// </summary>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8ScopedCString left, Utf8ScopedCString right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a non-null <see cref="Utf8ScopedCString"/> and a UTF-8 byte span have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8ScopedCString left, ReadOnlySpan<byte> right) => !left.IsNull && left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8ScopedCString"/> and a UTF-8 byte span have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8ScopedCString left, ReadOnlySpan<byte> right) => !(left == right);

    /// <summary>
    /// Determines whether a UTF-8 byte span and a non-null <see cref="Utf8ScopedCString"/> have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlySpan<byte> left, Utf8ScopedCString right) => right == left;

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="Utf8ScopedCString"/> have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlySpan<byte> left, Utf8ScopedCString right) => !(right == left);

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
}
