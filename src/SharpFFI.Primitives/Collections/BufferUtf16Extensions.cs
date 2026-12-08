using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-16 string view projection extensions for character-backed <see cref="ScopedBuffer{T}"/> and <see cref="NativeBuffer{T}"/> instances.
/// </summary>
public static class BufferUtf16Extensions
{
    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this ScopedBuffer<char> buffer) => Utf16StringView.FromUtf16Span(buffer.AsSpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ScopedBuffer<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this NativeBuffer<char> buffer) => Utf16StringView.FromUtf16Span(buffer.AsSpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-16 character buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the buffer characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this NativeBuffer<char> buffer) => ReadOnlyUtf16StringView.FromUtf16Span(buffer.AsReadOnlySpan());
}
