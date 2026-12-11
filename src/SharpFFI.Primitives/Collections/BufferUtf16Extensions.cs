using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-16 string view projection extensions for character-backed <see cref="ScopedBuffer{T}"/> and <see cref="NativeBuffer{T}"/> instances.
/// </summary>
public static class BufferUtf16Extensions
{
    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this ScopedBuffer<char> buffer) => Utf16StringView.FromUtf16Span(buffer.AsSpan());

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="ScopedBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this ScopedBuffer<char> buffer, int length)
    {
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return Utf16StringView.FromUtf16Span(buffer.AsSpan(0, length));
    }

    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ScopedBuffer<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="ScopedBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ScopedBuffer<char> buffer, int length)
    {
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan(0, length));
    }

    /// <summary>
    /// Projects the characters of <paramref name="buffer"/> up to the first null terminator (or the full buffer length if none is present) as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> bounded safely by <see cref="ScopedBuffer{T}.Length"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsNullTerminatedUtf16View(this ScopedBuffer<char> buffer)
    {
        var span = buffer.AsReadOnlySpan();
        var nullIndex = span.IndexOf('\0');
        return ReadOnlyUtf16StringView.FromUtf16Span(nullIndex < 0 ? span : span[..nullIndex]);
    }

    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over the buffer characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this NativeBuffer<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        return Utf16StringView.FromUtf16Span(buffer.AsSpan());
    }

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="NativeBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this NativeBuffer<char> buffer, int length)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return Utf16StringView.FromUtf16Span(buffer.AsSpan(0, length));
    }

    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the buffer characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this NativeBuffer<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        return ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());
    }

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="NativeBuffer{T}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this NativeBuffer<char> buffer, int length)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        if ((uint)length > (uint)buffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan(0, length));
    }

    /// <summary>
    /// Projects the characters of <paramref name="buffer"/> up to the first null terminator (or the full buffer length if none is present) as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> bounded safely by <see cref="NativeBuffer{T}.Length"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsNullTerminatedUtf16View(this NativeBuffer<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        var span = buffer.AsReadOnlySpan();
        var nullIndex = span.IndexOf('\0');
        var view = ReadOnlyUtf16StringView.FromUtf16Span(nullIndex < 0 ? span : span[..nullIndex]);
        GC.KeepAlive(buffer);
        return view;
    }

    [DoesNotReturn]
    private static void ThrowLengthOutOfRange() => throw new ArgumentOutOfRangeException("length", "Specified length was outside the bounds of the buffer.");
}
