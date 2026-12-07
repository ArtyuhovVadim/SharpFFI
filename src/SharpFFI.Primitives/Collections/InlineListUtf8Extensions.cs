using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-8 string view projection extensions for byte-backed inline lists and list views.
/// </summary>
public static class InlineListUtf8Extensions
{
    /// <summary>
    /// Projects the active bytes of <paramref name="list"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <typeparam name="TList">The inline list type.</typeparam>
    /// <param name="list">The byte inline list.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View<TList>([UnscopedRef] this ref TList list) where TList : struct, IInlineList<TList, byte> => Utf8StringView.FromUtf8Span(TList.AsSpan(ref list));

    /// <summary>
    /// Projects the active bytes of <paramref name="list"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="list">The byte inline list.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View<TBuffer>([UnscopedRef] this ref readonly InlineList<byte, TBuffer> list) where TBuffer : struct, IInlineBuffer<TBuffer, byte> => ReadOnlyUtf8StringView.FromUtf8Span(list.AsReadOnlySpan());

    /// <summary>
    /// Projects the active bytes of <paramref name="list"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <typeparam name="TList">The inline list type.</typeparam>
    /// <param name="list">The byte inline list.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..Count)</c>.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View<TList>([UnscopedRef] this ref TList list) where TList : struct, IInlineList<TList, byte> => ReadOnlyUtf8StringView.FromUtf8Span(TList.AsReadOnlySpan(in list));

    /// <summary>
    /// Projects the active bytes of <paramref name="view"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="view">The byte inline list view.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this InlineListView<byte> view) => Utf8StringView.FromUtf8Span(view.AsSpan());

    /// <summary>
    /// Projects the active bytes of <paramref name="view"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="view">The byte inline list view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this InlineListView<byte> view) => ReadOnlyUtf8StringView.FromUtf8Span(view.AsReadOnlySpan());
}
