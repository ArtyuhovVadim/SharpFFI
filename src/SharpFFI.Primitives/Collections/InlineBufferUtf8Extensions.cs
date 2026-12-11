using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-8 string view projection extensions for byte-backed inline buffers.
/// </summary>
public static class InlineBufferUtf8Extensions
{
    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, byte> => Utf8StringView.FromUtf8Span(TBuffer.AsSpan(ref buffer, TBuffer.Length));

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer, int length) where TBuffer : struct, IInlineBuffer<TBuffer, byte>
    {
        if ((uint)length > (uint)TBuffer.Length)
            ThrowLengthOutOfRange();

        return Utf8StringView.FromUtf8Span(TBuffer.AsSpan(ref buffer, length));
    }

    /// <summary>
    /// Projects all bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> bytes.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, byte> => ReadOnlyUtf8StringView.FromUtf8Span(TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length));

    /// <summary>
    /// Projects the first <paramref name="length"/> bytes of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <param name="length">The non-negative number of bytes to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</exception>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer, int length) where TBuffer : struct, IInlineBuffer<TBuffer, byte>
    {
        if ((uint)length > (uint)TBuffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf8StringView.FromUtf8Span(TBuffer.AsReadOnlySpan(in buffer, length));
    }

    /// <summary>
    /// Projects the bytes of <paramref name="buffer"/> up to the first null terminator (or the full buffer capacity if none is present) as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> bounded safely by <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsNullTerminatedUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, byte>
    {
        var span = TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length);
        return ReadOnlyUtf8StringView.FromUtf8Span(span[..Utf8StringView.GetNullTerminatedLength(span)]);
    }

    [DoesNotReturn]
    private static void ThrowLengthOutOfRange() => throw new ArgumentOutOfRangeException("length", "Specified length was outside the bounds of the inline buffer.");
}
