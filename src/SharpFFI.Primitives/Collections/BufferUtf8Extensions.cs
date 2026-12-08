using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-8 string view projection extensions for byte-backed <see cref="ScopedBuffer{T}"/> and <see cref="NativeBuffer{T}"/> instances.
/// </summary>
public static class BufferUtf8Extensions
{
    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this ScopedBuffer<byte> buffer) => Utf8StringView.FromUtf8Span(buffer.AsSpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The scoped UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ScopedBuffer<byte> buffer) => ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this NativeBuffer<byte> buffer) => Utf8StringView.FromUtf8Span(buffer.AsSpan());

    /// <summary>
    /// Projects <paramref name="buffer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="buffer">The native UTF-8 byte buffer.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the buffer bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this NativeBuffer<byte> buffer) => ReadOnlyUtf8StringView.FromUtf8Span(buffer.AsReadOnlySpan());
}
