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
    /// Projects the elements of <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, byte> =>
        Utf8StringView.FromUtf8Span(TBuffer.AsSpan(ref buffer, TBuffer.Length));

    /// <summary>
    /// Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The byte inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> bytes.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, byte> =>
        ReadOnlyUtf8StringView.FromUtf8Span(TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length));

    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this ScopedBuffer<byte> buffer) => Utf8StringView.FromUtf8Span(buffer.Span);

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ScopedBuffer<byte> buffer) => ReadOnlyUtf8StringView.FromUtf8Span(buffer.ReadOnlySpan);

    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this NativeBuffer<byte> buffer) => Utf8StringView.FromUtf8Span(buffer.Span);

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this NativeBuffer<byte> buffer) => ReadOnlyUtf8StringView.FromUtf8Span(buffer.ReadOnlySpan);
}
