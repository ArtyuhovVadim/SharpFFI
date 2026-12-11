using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-8 string view projection extensions for byte-backed <see cref="ScopedBuffer{T}"/> and <see cref="NativeBuffer{T}"/> instances.
/// </summary>
public static class BufferUtf8Extensions
{
    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this ScopedBuffer<byte> buffer) => Utf8StringView.FromUtf8Span(buffer.AsSpan());

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="ScopedBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this ScopedBuffer<byte> buffer, int length)
    {
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return Utf8StringView.FromUtf8Span(buffer.AsSpan(0, length));
    }

    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ScopedBuffer<byte> buffer) => ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan());

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="ScopedBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ScopedBuffer<byte> buffer, int length)
    {
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan(0, length));
    }

    /// <summary>
    /// Projects the bytes of <paramref name="buffer"/> up to the first null terminator (or the full buffer length if none is present) as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> bounded safely by <see cref="ScopedBuffer{T}.Length"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsNullTerminatedUtf8View(this ScopedBuffer<byte> buffer)
    {
        var span = buffer.AsReadOnlySpan();
        var nullIndex = span.IndexOf((byte)0);
        return ReadOnlyUtf8StringView.FromUtf8Span(nullIndex < 0 ? span : span[..nullIndex]);
    }

    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this NativeBuffer<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        return Utf8StringView.FromUtf8Span(buffer.AsSpan());
    }

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="NativeBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this NativeBuffer<byte> buffer, int length)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return Utf8StringView.FromUtf8Span(buffer.AsSpan(0, length));
    }

    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this NativeBuffer<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        return ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan());
    }

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="NativeBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this NativeBuffer<byte> buffer, int length)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan(0, length));
    }

    /// <summary>
    /// Projects the bytes of <paramref name="buffer"/> up to the first null terminator (or the full buffer length if none is present) as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> bounded safely by <see cref="NativeBuffer{T}.Length"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsNullTerminatedUtf8View(this NativeBuffer<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        var span = buffer.AsReadOnlySpan();
        var nullIndex = span.IndexOf((byte)0);
        var view = ReadOnlyUtf8StringView.FromUtf8Span(nullIndex < 0 ? span : span[..nullIndex]);
        GC.KeepAlive(buffer);
        return view;
    }

    [DoesNotReturn]
    private static void ThrowLengthOutOfRange() => throw new ArgumentOutOfRangeException("length", "Specified length was outside the bounds of the buffer.");
}
