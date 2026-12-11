using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// A universal, stack-only fixed-capacity list view over an arbitrary <see cref="Span{T}"/> buffer and external element counter.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>, non-blittable):</b>
/// <c>Span&lt;TItem&gt; _items</c> + <c>ref int _count</c> (<c>24</c> bytes on 64-bit).
/// Non-owning view; mutations (<see cref="Append()"/>, <see cref="Insert(int, in TItem)"/>, <see cref="Pop()"/>, <see cref="RemoveAt"/>, <see cref="Clear"/>) write directly through to the backing buffer and referenced counter.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly ref struct InlineListView<TItem>
{
    private readonly Span<TItem> _items;
    private readonly ref int _count;

    /// <summary>
    /// Initializes a new <see cref="InlineListView{TItem}"/> over <paramref name="buffer"/> and <paramref name="count"/>.
    /// </summary>
    /// <param name="buffer">The backing storage span whose length defines <see cref="Capacity"/>.</param>
    /// <param name="count">A reference to the active element count in <c>[0..buffer.Length]</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is a null reference.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative or exceeds <c>buffer.Length</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineListView(Span<TItem> buffer, ref int count)
    {
        if (Unsafe.IsNullRef(ref count))
            InlineListView.ThrowNullCountReference();
        if ((uint)count > (uint)buffer.Length)
            ThrowCountOutOfRange();

        _items = buffer;
        _count = ref count;
    }

    /// <summary>
    /// Initializes a new <see cref="InlineListView{TItem}"/> over <paramref name="buffer"/> and an unsigned 32-bit <paramref name="count"/> reference.
    /// </summary>
    /// <param name="buffer">The backing storage span whose length defines <see cref="Capacity"/>.</param>
    /// <param name="count">A reference to the unsigned active element count in <c>[0..buffer.Length]</c>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is a null reference.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> exceeds <c>buffer.Length</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineListView(Span<TItem> buffer, ref uint count)
    {
        if (Unsafe.IsNullRef(ref count))
            InlineListView.ThrowNullCountReference();
        if (count > (uint)buffer.Length)
            ThrowCountOutOfRange();

        _items = buffer;
        _count = ref Unsafe.As<uint, int>(ref count);
    }

    /// <summary>
    /// Gets the number of active elements in the view.
    /// </summary>
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _count;
    }

    /// <summary>
    /// Gets the maximum number of elements the backing buffer can hold.
    /// </summary>
    public int Capacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _items.Length;
    }

    /// <summary>
    /// Gets the number of unused element slots remaining before reaching <see cref="Capacity"/>.
    /// </summary>
    public int RemainingCapacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _items.Length - GetValidatedCount();
    }

    /// <summary>
    /// Gets a value indicating whether this view is an uninitialized <see langword="default"/> instance with no bound count reference.
    /// </summary>
    public bool IsDefault
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Unsafe.IsNullRef(in _count);
    }

    /// <summary>
    /// Gets a value indicating whether the view contains zero elements (<c>Count == 0</c>).
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _count == 0;
    }

    /// <summary>
    /// Gets a value indicating whether the view has reached <see cref="Capacity"/>.
    /// </summary>
    public bool IsFull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _count >= _items.Length;
    }

    /// <summary>
    /// Gets a read-only reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c>. Use <see cref="GetMutRef"/> to mutate an element in place.
    /// </remarks>
    public ref readonly TItem this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var count = GetValidatedCount();
            EnsureElementIndex(index, count);
            return ref SpanBufferHelper.GetReadOnlyItemRef(_items, index);
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The element index from the start or end of the list.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves outside <c>[0..Count)</c>.</exception>
    public ref readonly TItem this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var count = GetValidatedCount();
            return ref SpanBufferHelper.GetReadOnlyItemRef(_items, index.GetCheckedOffset(count));
        }
    }

    /// <summary>
    /// Returns a read-only span over the specified <paramref name="range"/> of active elements.
    /// </summary>
    /// <param name="range">The sub-range of active elements.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Count]</c>.</exception>
    public ReadOnlySpan<TItem> this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var (offset, length) = range.GetOffsetAndLength(GetValidatedCount());
            return SpanBufferHelper.AsReadOnlySpan(_items, offset, length);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureElementIndex(int index, int count)
    {
        if ((uint)index >= (uint)count)
            ThrowIndexOutOfRange();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureInsertionIndex(int index, int count)
    {
        if ((uint)index > (uint)count)
            ThrowIndexOutOfRange();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureRange(int start, int length, int count)
    {
        if ((ulong)(uint)start + (uint)length > (uint)count)
            ThrowIndexOutOfRange();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureNotEmpty(int count)
    {
        if (count == 0)
            ThrowIndexOutOfRange();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void EnsureCountForPop(int popCount, int count)
    {
        if ((uint)popCount > (uint)count)
            ThrowIndexOutOfRange();
    }

    [DoesNotReturn]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index was outside the bounds of the InlineListView<T>.");

    [DoesNotReturn]
    private static void ThrowCapacityExceeded() => throw new InvalidOperationException("Item count exceeds the capacity of InlineListView<T>.");

    [DoesNotReturn]
    private static void ThrowCountOutOfRange() => throw new ArgumentOutOfRangeException("count", "The count must be non-negative and must not exceed the buffer capacity.");

#pragma warning disable CS0809
    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public override int GetHashCode() => throw new NotSupportedException();
#pragma warning restore CS0809

    /// <summary>
    /// Returns a diagnostic string formatted as <c>InlineListView&lt;TItem&gt;[Count/Capacity]</c>, or <c>InlineListView&lt;TItem&gt;[default]</c> when <see cref="IsDefault"/> is <see langword="true"/> (allocates).
    /// </summary>
    /// <returns>A diagnostic string representation of this view.</returns>
    public override string ToString() => IsDefault ? $"InlineListView<{typeof(TItem).Name}>[default]" : $"InlineListView<{typeof(TItem).Name}>[{_count}/{_items.Length}]";

    /// <summary>
    /// Returns a mutable reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns>A mutable reference to the element at <paramref name="index"/>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem GetMutRef(int index)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(index, count);
        return ref SpanBufferHelper.GetItemRef(_items, index);
    }

    /// <summary>
    /// Reserves an uninitialized slot at the end of the list and returns a mutable reference to it.
    /// </summary>
    /// <returns>A mutable reference to the newly reserved slot.</returns>
    /// <exception cref="InvalidOperationException">The backing buffer is full.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem Append()
    {
        var count = _count;
        EnsureCanAppendSingle(count);

        _count = count + 1;
        return ref SpanBufferHelper.GetItemRef(_items, count);
    }

    /// <summary>
    /// Appends <paramref name="item"/> to the end of the list.
    /// </summary>
    /// <param name="item">The element to append.</param>
    /// <exception cref="InvalidOperationException">The backing buffer is full.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Append(scoped in TItem item)
    {
        var count = _count;
        EnsureCanAppendSingle(count);

        SpanBufferHelper.GetItemRef(_items, count) = item;
        _count = count + 1;
    }

    /// <summary>
    /// Appends <paramref name="item"/> if capacity permits.
    /// </summary>
    /// <param name="item">The element to append.</param>
    /// <returns><see langword="true"/> if appended; <see langword="false"/> if the backing buffer is full.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryAppend(scoped in TItem item)
    {
        var count = _count;
        if ((uint)count >= (uint)_items.Length)
        {
            if (count != _items.Length)
            {
                ThrowCountOutOfRange();
            }

            return false;
        }

        SpanBufferHelper.GetItemRef(_items, count) = item;
        _count = count + 1;
        return true;
    }

    /// <summary>
    /// Appends <paramref name="items"/> to the end of the list.
    /// </summary>
    /// <param name="items">The elements to append.</param>
    /// <exception cref="InvalidOperationException">Remaining capacity is insufficient.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Append(scoped ReadOnlySpan<TItem> items)
    {
        var count = GetValidatedCount();
        EnsureHasCapacityFor(count, items.Length);

        items.CopyTo(SpanBufferHelper.AsSpan(_items, count, items.Length));
        _count = count + items.Length;
    }

    /// <summary>
    /// Appends <paramref name="items"/> to the end of the list if remaining capacity permits.
    /// </summary>
    /// <param name="items">The elements to append.</param>
    /// <returns><see langword="true"/> if all elements were appended; <see langword="false"/> if remaining capacity is insufficient.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryAppend(scoped ReadOnlySpan<TItem> items)
    {
        var count = GetValidatedCount();
        if ((ulong)(uint)items.Length + (uint)count > (uint)_items.Length)
            return false;

        items.CopyTo(SpanBufferHelper.AsSpan(_items, count, items.Length));
        _count = count + items.Length;
        return true;
    }

    /// <summary>
    /// Reserves <paramref name="count"/> uninitialized slots at the end of the list and returns a mutable span over them.
    /// </summary>
    /// <param name="count">The number of slots to reserve.</param>
    /// <returns>A mutable span over the reserved slots.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="count"/> is negative or exceeds remaining capacity.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AppendUninitialized(int count)
    {
        var currentCount = GetValidatedCount();
        EnsureHasCapacityFor(currentCount, count);

        var uninitialized = SpanBufferHelper.AsSpan(_items, currentCount, count);
        _count = currentCount + count;

        return uninitialized;
    }

    /// <summary>
    /// Inserts <paramref name="item"/> at <paramref name="index"/>, shifting subsequent elements right.
    /// </summary>
    /// <param name="index">The zero-based insertion index in <c>[0..Count]</c>.</param>
    /// <param name="item">The element to insert.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count]</c>.</exception>
    /// <exception cref="InvalidOperationException">The backing buffer is full.</exception>
    public void Insert(int index, scoped in TItem item)
    {
        var count = GetValidatedCount();
        EnsureInsertionIndex(index, count);
        EnsureCanAppendSingle(count);

        _count = count + 1;

        if (index == count)
        {
            SpanBufferHelper.GetItemRef(_items, count) = item;
            return;
        }

        var itemCopy = item;
        var moveCount = count - index;

        SpanBufferHelper.AsSpan(_items, index, moveCount).CopyTo(SpanBufferHelper.AsSpan(_items, index + 1, moveCount));
        SpanBufferHelper.GetItemRef(_items, index) = itemCopy;
    }

    /// <summary>
    /// Inserts <paramref name="items"/> at <paramref name="index"/>, shifting subsequent elements right.
    /// </summary>
    /// <param name="index">The zero-based insertion index in <c>[0..Count]</c>.</param>
    /// <param name="items">The elements to insert.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count]</c>.</exception>
    /// <exception cref="InvalidOperationException">Remaining capacity is insufficient.</exception>
    /// <remarks>
    /// Self-overlapping slices are handled safely in place without allocations.
    /// </remarks>
    public void Insert(int index, scoped ReadOnlySpan<TItem> items)
    {
        var count = GetValidatedCount();
        EnsureInsertionIndex(index, count);

        var length = items.Length;
        if (length == 0)
            return;

        EnsureHasCapacityFor(count, length);

        var moveCount = count - index;
        var work = SpanBufferHelper.AsSpan(_items, index, moveCount + length);

        if (moveCount > 0 && work.Overlaps(items, out var offset))
        {
            InlineInsertHelper.InsertOverlapping(work, moveCount, items, offset);
        }
        else
        {
            if (moveCount > 0)
            {
                work[..moveCount].CopyTo(work[length..]);
            }

            items.CopyTo(work[..length]);
        }

        _count = count + length;
    }

    /// <summary>
    /// Returns a read-only reference to the element at <paramref name="offset"/> from the end (<c>0</c> is the last element).
    /// </summary>
    /// <param name="offset">The zero-based offset from the end of the view.</param>
    /// <returns>A read-only reference to the element at <c>Count - 1 - offset</c>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="offset"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly TItem Peek(int offset = 0)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(offset, count);
        return ref SpanBufferHelper.GetReadOnlyItemRef(_items, count - 1 - offset);
    }

    /// <summary>
    /// Returns a mutable reference to the element at <paramref name="offset"/> from the end (<c>0</c> is the last element).
    /// </summary>
    /// <param name="offset">The zero-based offset from the end of the view.</param>
    /// <returns>A mutable reference to the element at <c>Count - 1 - offset</c>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="offset"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem PeekMut(int offset = 0)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(offset, count);
        return ref SpanBufferHelper.GetItemRef(_items, count - 1 - offset);
    }

    /// <summary>
    /// Copies the last element to <paramref name="item"/> if the view is non-empty.
    /// </summary>
    /// <param name="item">When this method returns, contains the last element if non-empty; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if the view is non-empty; <see langword="false"/> if empty.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPeek([MaybeNullWhen(false)] out TItem item) => TryPeek(0, out item);

    /// <summary>
    /// Copies the element at <paramref name="offset"/> from the end (<c>0</c> is the last element) to <paramref name="item"/> if in range.
    /// </summary>
    /// <param name="offset">The zero-based offset from the end of the view.</param>
    /// <param name="item">When this method returns, contains the element at <c>Count - 1 - offset</c> if in range; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="offset"/> is within <c>[0..Count)</c>; otherwise <see langword="false"/>.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPeek(int offset, [MaybeNullWhen(false)] out TItem item)
    {
        var count = GetValidatedCount();
        if ((uint)offset >= (uint)count)
        {
            item = default!;
            return false;
        }

        item = SpanBufferHelper.GetReadOnlyItemRef(_items, count - 1 - offset);
        return true;
    }

    /// <summary>
    /// Removes and returns the last element.
    /// </summary>
    /// <returns>The removed element.</returns>
    /// <exception cref="IndexOutOfRangeException">The view is empty.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TItem Pop()
    {
        var count = GetValidatedCount();
        EnsureNotEmpty(count);

        var newCount = count - 1;
        _count = newCount;
        ref var item = ref SpanBufferHelper.GetItemRef(_items, newCount);

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return item;

        var result = item;
        item = default!;

        return result;
    }

    /// <summary>
    /// Removes and returns the last element if the view is non-empty.
    /// </summary>
    /// <param name="item">When this method returns, contains the removed element if non-empty; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if an element was removed; <see langword="false"/> if empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPop([MaybeNullWhen(false)] out TItem item)
    {
        var count = GetValidatedCount();
        if (count == 0)
        {
            item = default!;
            return false;
        }

        var newCount = count - 1;
        _count = newCount;
        ref var element = ref SpanBufferHelper.GetItemRef(_items, newCount);
        item = element;
        if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            element = default!;

        return true;
    }

    /// <summary>
    /// Removes <paramref name="count"/> elements from the end of the list.
    /// </summary>
    /// <param name="count">The number of elements to remove.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="count"/> is outside <c>[0..Count]</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pop(int count)
    {
        var currentCount = GetValidatedCount();
        EnsureCountForPop(count, currentCount);

        var newCount = currentCount - count;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        SpanBufferHelper.AsSpan(_items, newCount, count).Clear();
    }

    /// <summary>
    /// Removes the element at <paramref name="index"/>, shifting subsequent elements left.
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    public void RemoveAt(int index)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(index, count);

        var moveCount = count - index - 1;

        if (moveCount > 0)
            SpanBufferHelper.AsSpan(_items, index + 1, moveCount).CopyTo(SpanBufferHelper.AsSpan(_items, index, moveCount));

        var newCount = count - 1;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        SpanBufferHelper.GetItemRef(_items, newCount) = default!;
    }

    /// <summary>
    /// Removes <paramref name="count"/> elements starting at <paramref name="index"/>, shifting subsequent elements left.
    /// </summary>
    /// <param name="index">The zero-based starting index.</param>
    /// <param name="count">The number of elements to remove.</param>
    /// <exception cref="IndexOutOfRangeException">The range exceeds <c>[0..Count)</c>.</exception>
    public void RemoveRange(int index, int count)
    {
        var currentCount = GetValidatedCount();
        EnsureRange(index, count, currentCount);

        if (count == 0)
            return;

        var moveCount = currentCount - index - count;

        if (moveCount > 0)
            SpanBufferHelper.AsSpan(_items, index + count, moveCount).CopyTo(SpanBufferHelper.AsSpan(_items, index, moveCount));

        var newCount = currentCount - count;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        SpanBufferHelper.AsSpan(_items, newCount, count).Clear();
    }

    /// <summary>
    /// Removes and returns the element at <paramref name="index"/> by moving the last element into its slot (does not preserve order).
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    /// <returns>The removed element.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TItem RemoveSwap(int index)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(index, count);

        var newCount = count - 1;
        _count = newCount;
        ref var target = ref SpanBufferHelper.GetItemRef(_items, index);
        var removed = target;

        if (index != newCount)
        {
            ref var last = ref SpanBufferHelper.GetItemRef(_items, newCount);
            target = last;

            if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            {
                last = default!;
            }
        }
        else if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
        {
            target = default!;
        }

        return removed;
    }

    /// <summary>
    /// Removes all elements from the list.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            AsSpan().Clear();

        _count = 0;
    }

    /// <summary>
    /// Returns a mutable span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A mutable span over the active elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan() => SpanBufferHelper.AsSpan(_items, GetValidatedCount());

    /// <summary>
    /// Returns a mutable span over active elements starting at <paramref name="start"/> (<c>[start..Count)</c>).
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A mutable span over <c>[start..Count)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside <c>[0..Count]</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan(int start) => AsSpan()[start..];

    /// <summary>
    /// Returns a mutable span of <paramref name="length"/> active elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A mutable span over <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range exceeds <c>[0..Count]</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Returns a read-only span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A read-only span over the active elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<TItem> AsReadOnlySpan() => SpanBufferHelper.AsReadOnlySpan(_items, GetValidatedCount());

    /// <summary>
    /// Returns a read-only span over active elements starting at <paramref name="start"/> (<c>[start..Count)</c>).
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A read-only span over <c>[start..Count)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside <c>[0..Count]</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<TItem> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

    /// <summary>
    /// Returns a read-only span of <paramref name="length"/> active elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A read-only span over <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range exceeds <c>[0..Count]</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<TItem> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);

    /// <summary>
    /// Copies all active elements to <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The target span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Count"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(scoped Span<TItem> destination) => AsReadOnlySpan().CopyTo(destination);

    /// <summary>
    /// Copies all active elements to <paramref name="destination"/> if it is large enough.
    /// </summary>
    /// <param name="destination">The target span.</param>
    /// <returns><see langword="true"/> if copied; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Count"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(scoped Span<TItem> destination) => AsReadOnlySpan().TryCopyTo(destination);

    /// <summary>
    /// Copies the active elements into a new managed array.
    /// </summary>
    /// <returns>A new array containing the active elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TItem[] ToArray() => AsReadOnlySpan().ToArray();

    /// <summary>
    /// Returns a mutable reference to the first active element, or a null reference if empty, for use with the <see langword="fixed"/> statement.
    /// </summary>
    /// <returns>A mutable reference to element <c>0</c>, or a null reference if <see cref="IsEmpty"/> is <see langword="true"/>.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem GetPinnableReference() => ref AsSpan().GetPinnableReference();

    /// <summary>
    /// Returns a zero-allocation read-only enumerator (supports <c>foreach (ref readonly var item in view)</c>).
    /// </summary>
    /// <returns>A span enumerator over the active elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<TItem>.Enumerator GetEnumerator() => AsReadOnlySpan().GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private int GetValidatedCount()
    {
        var count = _count;
        if ((uint)count > (uint)_items.Length)
            ThrowCountOutOfRange();

        return count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureCanAppendSingle(int count)
    {
        if ((uint)count >= (uint)_items.Length)
        {
            if (count != _items.Length)
            {
                ThrowCountOutOfRange();
            }

            ThrowCapacityExceeded();
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void EnsureHasCapacityFor(int count, int additionalCount)
    {
        if ((ulong)(uint)additionalCount + (uint)count > (uint)_items.Length)
            ThrowCapacityExceeded();
    }

    /// <summary>
    /// Implicitly converts an <see cref="InlineListView{TItem}"/> to a mutable <see cref="Span{T}"/> over its active elements (<c>[0..Count)</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Span<TItem>(InlineListView<TItem> view) => view.AsSpan();

    /// <summary>
    /// Implicitly converts an <see cref="InlineListView{TItem}"/> to a <see cref="ReadOnlySpan{T}"/> over its active elements (<c>[0..Count)</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<TItem>(InlineListView<TItem> view) => view.AsReadOnlySpan();
}

/// <summary>
/// Provides factory methods with type inference for creating <see cref="InlineListView{TItem}"/> instances.
/// </summary>
public static class InlineListView
{
    /// <summary>
    /// Creates an <see cref="InlineListView{TItem}"/> over the specified backing span and mutable count reference.
    /// </summary>
    /// <typeparam name="TItem">The element type.</typeparam>
    /// <param name="buffer">The backing storage buffer whose length defines <see cref="InlineListView{TItem}.Capacity"/>.</param>
    /// <param name="count">A reference to the active element count in <c>[0..buffer.Length]</c>.</param>
    /// <returns>A new <see cref="InlineListView{TItem}"/> bound to <paramref name="buffer"/> and <paramref name="count"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is a null reference.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is negative or exceeds <c>buffer.Length</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineListView<TItem> Create<TItem>(Span<TItem> buffer, ref int count) => new(buffer, ref count);

    /// <summary>
    /// Creates an <see cref="InlineListView{TItem}"/> over the specified backing span and unsigned 32-bit count reference (commonly used in C/C++ structs).
    /// </summary>
    /// <typeparam name="TItem">The element type.</typeparam>
    /// <param name="buffer">The backing storage buffer whose length defines <see cref="InlineListView{TItem}.Capacity"/>.</param>
    /// <param name="count">A reference to the unsigned active element count in <c>[0..buffer.Length]</c>.</param>
    /// <returns>A new <see cref="InlineListView{TItem}"/> bound to <paramref name="buffer"/> and <paramref name="count"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is a null reference.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> exceeds <c>buffer.Length</c>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineListView<TItem> Create<TItem>(Span<TItem> buffer, ref uint count) => new(buffer, ref count);

    /// <summary>
    /// Creates an <see cref="InlineListView{TItem}"/> from typed unmanaged buffer and count pointers.
    /// </summary>
    /// <typeparam name="TItem">The unmanaged element type.</typeparam>
    /// <param name="buffer">The pointer to the start of the unmanaged element buffer.</param>
    /// <param name="capacity">The maximum number of elements <paramref name="buffer"/> can hold.</param>
    /// <param name="count">A pointer to the active element count in <c>[0..capacity]</c>.</param>
    /// <returns>A new <see cref="InlineListView{TItem}"/> bound to the unmanaged storage.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is negative or <c>*count</c> is outside <c>[0..capacity]</c>.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is null, or <paramref name="buffer"/> is null when <paramref name="capacity"/> is positive.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineListView<TItem> FromPointers<TItem>(Ptr<TItem> buffer, int capacity, Ptr<int> count) where TItem : unmanaged
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        if (buffer.IsNull && capacity > 0)
            ThrowNullBufferPointer();
        if (count.IsNull)
            ThrowNullCountReference();

        return new InlineListView<TItem>(buffer.AsSpan(capacity), ref count.AsRef());
    }

    /// <summary>
    /// Creates an <see cref="InlineListView{TItem}"/> from a typed unmanaged buffer pointer and an unsigned 32-bit count pointer.
    /// </summary>
    /// <typeparam name="TItem">The unmanaged element type.</typeparam>
    /// <param name="buffer">The pointer to the start of the unmanaged element buffer.</param>
    /// <param name="capacity">The maximum number of elements <paramref name="buffer"/> can hold.</param>
    /// <param name="count">A pointer to the unsigned active element count in <c>[0..capacity]</c>.</param>
    /// <returns>A new <see cref="InlineListView{TItem}"/> bound to the unmanaged storage.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is negative or <c>*count</c> exceeds <paramref name="capacity"/>.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="count"/> is null, or <paramref name="buffer"/> is null when <paramref name="capacity"/> is positive.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineListView<TItem> FromPointers<TItem>(Ptr<TItem> buffer, int capacity, Ptr<uint> count) where TItem : unmanaged
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacity);
        if (buffer.IsNull && capacity > 0)
            ThrowNullBufferPointer();
        if (count.IsNull)
            ThrowNullCountReference();

        return new InlineListView<TItem>(buffer.AsSpan(capacity), ref count.AsRef());
    }

    [DoesNotReturn]
    internal static void ThrowNullCountReference() => throw new ArgumentNullException("count", "The count reference cannot be null.");

    [DoesNotReturn]
    private static void ThrowNullBufferPointer() => throw new ArgumentNullException("buffer", "The buffer pointer cannot be null when capacity is greater than zero.");
}
