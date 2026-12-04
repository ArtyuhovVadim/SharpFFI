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
    /// Projects the elements of <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, char> =>
        Utf16StringView.FromUtf16Span(TBuffer.AsSpan(ref buffer, TBuffer.Length));

    /// <summary>
    /// Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="buffer">The character inline buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over all <see cref="IInlineBuffer{TSelf, TItem}.Length"/> characters.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View<TBuffer>([UnscopedRef] this ref TBuffer buffer) where TBuffer : struct, IInlineBuffer<TBuffer, char> =>
        ReadOnlyUtf16StringView.FromUtf16Span(TBuffer.AsReadOnlySpan(in buffer, TBuffer.Length));

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer2<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer4<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer8<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer16<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer32<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer64<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer128<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>Projects the elements of <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly InlineBuffer256<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());
}
