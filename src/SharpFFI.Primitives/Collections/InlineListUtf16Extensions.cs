using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides UTF-16 string view projection extensions for character-backed inline lists and list views.
/// </summary>
public static class InlineListUtf16Extensions
{
    /// <summary>
    /// Projects the active characters of <paramref name="list"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <typeparam name="TList">The inline list type.</typeparam>
    /// <param name="list">The character inline list.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View<TList>([UnscopedRef] this ref TList list) where TList : struct, IInlineList<TList, char> => Utf16StringView.FromUtf16Span(TList.AsSpan(ref list));

    /// <summary>
    /// Projects the active characters of <paramref name="list"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The inline buffer type.</typeparam>
    /// <param name="list">The character inline list.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View<TBuffer>([UnscopedRef] this ref readonly InlineList<char, TBuffer> list) where TBuffer : struct, IInlineBuffer<TBuffer, char> => ReadOnlyUtf16StringView.FromUtf16Span(list.AsReadOnlySpan());

    /// <summary>
    /// Projects the active characters of <paramref name="list"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <typeparam name="TList">The inline list type.</typeparam>
    /// <param name="list">The character inline list.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..Count)</c>.</returns>
    [OverloadResolutionPriority(-1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View<TList>([UnscopedRef] this ref TList list) where TList : struct, IInlineList<TList, char> => ReadOnlyUtf16StringView.FromUtf16Span(TList.AsReadOnlySpan(in list));

    /// <summary>
    /// Projects the active characters of <paramref name="view"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="view">The character inline list view.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this InlineListView<char> view) => Utf16StringView.FromUtf16Span(view.AsSpan());

    /// <summary>
    /// Projects the active characters of <paramref name="view"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="view">The character inline list view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[0..Count)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this InlineListView<char> view) => ReadOnlyUtf16StringView.FromUtf16Span(view.AsReadOnlySpan());
}
