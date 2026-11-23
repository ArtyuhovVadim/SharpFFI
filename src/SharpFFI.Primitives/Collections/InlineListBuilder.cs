using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Collection expression builder (<c>[a, b, ...]</c> and <c>[]</c>) for <see cref="InlineList{TItem, TBuffer}"/>.
/// </summary>
public static class InlineListBuilder
{
    /// <summary>
    /// Creates an <see cref="InlineList{TItem, TBuffer}"/> initialized from <paramref name="items"/>.
    /// </summary>
    /// <typeparam name="TItem">The element type.</typeparam>
    /// <typeparam name="TBuffer">The inline buffer struct implementing <see cref="IInlineArray{TSelf, TItem}"/>.</typeparam>
    /// <param name="items">The initial elements to copy into the list.</param>
    /// <returns>A new <see cref="InlineList{TItem, TBuffer}"/> containing <paramref name="items"/>.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="items"/> exceeds buffer capacity.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineList<TItem, TBuffer> Create<TItem, TBuffer>(ReadOnlySpan<TItem> items) where TBuffer : struct, IInlineArray<TBuffer, TItem> => new(items);
}
