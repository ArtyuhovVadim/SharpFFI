using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-16 string view projection extensions for character-backed inline buffers.
/// </summary>
public static class InlineBufferUtf16Extensions
{
    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, char> => Utf16StringView.FromUtf16Span(TBuffer.AsSpan(ref buffer, TBuffer.Length));

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer, int length) where TBuffer : struct, IInlineBuffer<TBuffer, char>
    {
        if ((uint)length > (uint)TBuffer.Length)
            ThrowLengthOutOfRange();

        return Utf16StringView.FromUtf16Span(TBuffer.AsSpan(ref buffer, length));
    }

    /// <summary>
    /// Projects all characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> characters.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, char> => ReadOnlyUtf16StringView.FromUtf16Span(TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length));

    /// <summary>
    /// Projects the first <paramref name="length"/> characters of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <param name="length">The non-negative number of characters to include in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative or exceeds <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</exception>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer, int length) where TBuffer : struct, IInlineBuffer<TBuffer, char>
    {
        if ((uint)length > (uint)TBuffer.Length)
            ThrowLengthOutOfRange();

        return ReadOnlyUtf16StringView.FromUtf16Span(TBuffer.AsReadOnlySpan(in buffer, length));
    }

    /// <summary>
    /// Projects the characters of <paramref name="buffer"/> up to the first null terminator (or the full buffer capacity if none is present) as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> bounded safely by <see cref="IInlineBuffer{TSelf, TItem}.Length"/>.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsNullTerminatedUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, char>
    {
        var span = TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length);
        return ReadOnlyUtf16StringView.FromUtf16Span(span[..Utf16StringView.GetNullTerminatedLength(span)]);
    }

    [DoesNotReturn]
    private static void ThrowLengthOutOfRange() => throw new ArgumentOutOfRangeException("length", "Specified length was outside the bounds of the inline buffer.");
}
