using System.Diagnostics.CodeAnalysis;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Defines a fixed-capacity inline list over contiguous element storage.
/// </summary>
/// <typeparam name="TSelf">The implementing inline list struct type.</typeparam>
/// <typeparam name="TItem">The element type.</typeparam>
/// <remarks>
/// Uses <see langword="static abstract"/> accessors taking <c>in</c> / <c>ref readonly</c> / <c>ref</c> receivers (matching <see cref="IInlineBuffer{TSelf, TItem}"/>)
/// so generic algorithms over <c>in TSelf</c> never trigger hidden defensive copies of the inline buffer.
/// </remarks>
public interface IInlineList<TSelf, TItem> where TSelf : struct, IInlineList<TSelf, TItem>
{
    /// <summary>
    /// Gets the maximum number of elements the list can hold.
    /// </summary>
    public static abstract int Capacity { get; }

    /// <summary>
    /// Returns the number of active elements in <paramref name="self"/> without creating a defensive copy.
    /// </summary>
    /// <param name="self">The inline list instance.</param>
    /// <returns>The number of active elements in <paramref name="self"/>.</returns>
    public static abstract int GetCount(in TSelf self);

    /// <summary>
    /// Returns a mutable span over the active elements (<c>[0..Count)</c>) of <paramref name="self"/>.
    /// </summary>
    /// <param name="self">The inline list instance.</param>
    /// <returns>A mutable span over the active elements.</returns>
    public static abstract Span<TItem> AsSpan([UnscopedRef] ref TSelf self);

    /// <summary>
    /// Returns a read-only span over the active elements (<c>[0..Count)</c>) of <paramref name="self"/> without creating a defensive copy.
    /// </summary>
    /// <param name="self">The inline list instance.</param>
    /// <returns>A read-only span over the active elements.</returns>
    public static abstract ReadOnlySpan<TItem> AsReadOnlySpan([UnscopedRef] ref readonly TSelf self);

    /// <summary>
    /// Returns a universal <see cref="InlineListView{TItem}"/> bound to <paramref name="self"/>'s buffer and count.
    /// </summary>
    /// <param name="self">The inline list instance.</param>
    /// <returns>A mutable <see cref="InlineListView{TItem}"/> bound to <paramref name="self"/>.</returns>
    public static abstract InlineListView<TItem> AsView([UnscopedRef] ref TSelf self);
}
