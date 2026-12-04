using System.Diagnostics.CodeAnalysis;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Defines a fixed-capacity inline list over contiguous element storage.
/// </summary>
/// <typeparam name="TSelf">The implementing inline list struct type.</typeparam>
/// <typeparam name="TItem">The element type.</typeparam>
public interface IInlineList<TSelf, TItem> where TSelf : struct, IInlineList<TSelf, TItem>
{
    /// <summary>
    /// Gets the maximum number of elements the list can hold.
    /// </summary>
    static abstract int Capacity { get; }

    /// <summary>
    /// Gets the number of active elements in the list.
    /// </summary>
    int Count { get; }

    /// <summary>
    /// Returns a mutable span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A mutable span over the active elements.</returns>
    [UnscopedRef]
    Span<TItem> AsSpan();

    /// <summary>
    /// Returns a read-only span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A read-only span over the active elements.</returns>
    [UnscopedRef]
    ReadOnlySpan<TItem> AsReadOnlySpan();

    /// <summary>
    /// Returns a universal <see cref="InlineListView{TItem}"/> bound to this list's buffer and count.
    /// </summary>
    /// <returns>A mutable <see cref="InlineListView{TItem}"/> bound to this list.</returns>
    [UnscopedRef]
    InlineListView<TItem> AsView();
}
