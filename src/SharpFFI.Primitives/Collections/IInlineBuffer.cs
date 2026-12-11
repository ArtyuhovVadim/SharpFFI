using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Defines a fixed-capacity contiguous inline buffer.
/// </summary>
/// <typeparam name="TSelf">The implementing buffer struct type.</typeparam>
/// <typeparam name="TItem">The element type.</typeparam>
/// <remarks>
/// <list type="bullet">
/// <item><description>Common power-of-two buffers (<see cref="InlineBuffer2{TItem}"/> through <see cref="InlineBuffer256{TItem}"/>) are provided out of the box.</description></item>
/// <item><description>Custom <typeparamref name="TSelf"/> types must be decorated with <c>[InlineArray(Length)]</c> (<c>Length &gt;= 1</c>, with <c>[MethodImpl(AggressiveInlining)]</c> on <see cref="Length"/>).</description></item>
/// <item><description>Default accessors perform <b>no bounds checking</b> — callers must validate indices and ranges against <see cref="Length"/>.</description></item>
/// <item><description>Read-only accessors take <c>ref readonly TSelf</c> to reject rvalue temporaries while avoiding defensive copies.</description></item>
/// </list>
/// </remarks>
public interface IInlineBuffer<TSelf, TItem> where TSelf : struct, IInlineBuffer<TSelf, TItem>
{
    /// <summary>
    /// Gets the fixed capacity of the buffer, in elements.
    /// </summary>
    public static abstract int Length { get; }

    /// <summary>
    /// Returns an unchecked mutable reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="index">The zero-based element index.</param>
    /// <returns>A mutable reference to the element at <paramref name="index"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual ref TItem GetItemRef([UnscopedRef] ref TSelf self, int index) => ref SpanBufferHelper.GetItemRef(ref Unsafe.As<TSelf, TItem>(ref self), index);

    /// <summary>
    /// Returns an unchecked mutable span of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A mutable span over the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual Span<TItem> AsSpan([UnscopedRef] ref TSelf self, int start, int length) => SpanBufferHelper.AsSpan(ref TSelf.GetItemRef(ref self, start), length);

    /// <summary>
    /// Returns an unchecked mutable span over the first <paramref name="length"/> elements.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A mutable span over the first <paramref name="length"/> elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual Span<TItem> AsSpan([UnscopedRef] ref TSelf self, int length) => SpanBufferHelper.AsSpan(ref Unsafe.As<TSelf, TItem>(ref self), length);

    /// <summary>
    /// Returns an unchecked read-only reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="index">The zero-based element index.</param>
    /// <returns>A read-only reference to the element at <paramref name="index"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual ref readonly TItem GetReadOnlyItemRef([UnscopedRef] ref readonly TSelf self, int index) => ref SpanBufferHelper.GetReadOnlyItemRef(in Unsafe.As<TSelf, TItem>(ref Unsafe.AsRef(in self)), index);

    /// <summary>
    /// Returns an unchecked read-only span of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="start">The zero-based starting index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A read-only span over the requested range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual ReadOnlySpan<TItem> AsReadOnlySpan([UnscopedRef] ref readonly TSelf self, int start, int length) => SpanBufferHelper.AsReadOnlySpan(in TSelf.GetReadOnlyItemRef(in self, start), length);

    /// <summary>
    /// Returns an unchecked read-only span over the first <paramref name="length"/> elements.
    /// </summary>
    /// <param name="self">The buffer instance.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A read-only span over the first <paramref name="length"/> elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static virtual ReadOnlySpan<TItem> AsReadOnlySpan([UnscopedRef] ref readonly TSelf self, int length) => SpanBufferHelper.AsReadOnlySpan(in Unsafe.As<TSelf, TItem>(ref Unsafe.AsRef(in self)), length);
}
