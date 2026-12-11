using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// A zero-allocation, variable-length list backed by an inline fixed-capacity buffer.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
/// <typeparam name="TBuffer">The inline buffer struct implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.</typeparam>
/// <remarks>
/// <para>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable when <typeparamref name="TItem"/> is blittable):</b>
/// <c>[0..4): int _count</c> followed at <c>align_up(4, alignof(TItem))</c> by inline <typeparamref name="TBuffer"/> (<c>TItem[Capacity]</c>), total size <c>align_up(4 + pad + Capacity * sizeof(TItem), max(4, alignof(TItem)))</c> (C ABI equivalent: <c>struct { int32_t count; T items[Capacity]; }</c>).
/// </para>
/// <para>
/// Pass by <c>in</c> or <c>ref</c> on hot paths (or project via <see cref="AsView"/>) to avoid copying the inline buffer.
/// <c>this[int]</c> returns <c>ref readonly</c>; use <see cref="GetMutRef"/> or <see cref="AsSpan()"/> for in-place element mutation.
/// </para>
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public struct InlineList<TItem, TBuffer> : IInlineList<InlineList<TItem, TBuffer>, TItem>
    where TBuffer : struct, IInlineBuffer<TBuffer, TItem>
{
    private int _count;

    private TBuffer _buffer;

    /// <summary>
    /// Gets an empty list (<c>default</c>), zero-initializing the entire inline buffer.
    /// </summary>
    /// <remarks>
    /// Complexity: <c>O(Capacity)</c>. Use <c>new(default)</c> under <see cref="SkipLocalsInitAttribute"/> when <typeparamref name="TItem"/> has no GC references to skip zeroing unused slots.
    /// </remarks>
    public static InlineList<TItem, TBuffer> Empty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => default;
    }

    /// <summary>
    /// Creates a new <see cref="InlineList{TItem, TBuffer}"/> by copying elements from <paramref name="items"/>.
    /// </summary>
    /// <param name="items">The initial elements to copy into the list.</param>
    /// <returns>A new <see cref="InlineList{TItem, TBuffer}"/> containing the copied elements.</returns>
    /// <exception cref="ArgumentException"><paramref name="items"/> exceeds <see cref="Capacity"/>.</exception>
    /// <remarks>
    /// For large inline buffers (<c>&gt; 64</c> bytes) on hot paths, prefer the constructor <see cref="InlineList(ReadOnlySpan{TItem})"/> (<c>new(items)</c>) to initialize the target variable in place without return-buffer struct copying.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InlineList<TItem, TBuffer> FromSpan(scoped ReadOnlySpan<TItem> items) => new(items);

    /// <summary>
    /// Initializes a list by copying elements from <paramref name="items"/>.
    /// </summary>
    /// <param name="items">The initial elements to copy into the list.</param>
    /// <exception cref="ArgumentException"><paramref name="items"/> exceeds <see cref="Capacity"/>.</exception>
    /// <remarks>
    /// Complexity: <c>O(items.Length)</c> without GC references (skips zeroing unused slots), or <c>O(Capacity)</c> when <typeparamref name="TItem"/> contains GC references.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineList(scoped ReadOnlySpan<TItem> items)
    {
        var count = items.Length;
        if ((uint)count > (uint)TBuffer.Length)
            ThrowInitialCountExceeded();

        Unsafe.SkipInit(out _buffer);
        _count = count;
        if (count != 0)
            items.CopyTo(TBuffer.AsSpan(ref _buffer, count));

        if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>() && count < TBuffer.Length)
            TBuffer.AsSpan(ref _buffer, count, TBuffer.Length - count).Clear();
    }

    /// <summary>
    /// Gets the maximum number of elements the list can hold.
    /// </summary>
    public static int Capacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => TBuffer.Length;
    }

    /// <summary>
    /// Gets the number of elements in the list.
    /// </summary>
    public readonly int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _count;
    }

    /// <summary>
    /// Gets the number of unused element slots remaining before reaching <see cref="Capacity"/>.
    /// </summary>
    public readonly int RemainingCapacity
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => TBuffer.Length - _count;
    }

    /// <summary>
    /// Gets a value indicating whether the list is empty (<c>Count == 0</c>).
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _count == 0;
    }

    /// <summary>
    /// Gets a value indicating whether the list has reached <see cref="Capacity"/>.
    /// </summary>
    public readonly bool IsFull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (uint)_count >= (uint)TBuffer.Length;
    }

    /// <summary>
    /// Gets a read-only reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c>. Use <see cref="GetMutRef"/> to mutate an element in place.
    /// </remarks>
    [UnscopedRef]
    public readonly ref readonly TItem this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var count = GetValidatedCount();
            EnsureElementIndex(index, count);
            return ref TBuffer.GetReadOnlyItemRef(in _buffer, index);
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The element index from the start or end of the list.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves outside <c>[0..Count)</c>.</exception>
    [UnscopedRef]
    public readonly ref readonly TItem this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var count = GetValidatedCount();
            return ref TBuffer.GetReadOnlyItemRef(in _buffer, index.GetCheckedOffset(count));
        }
    }

    /// <summary>
    /// Returns a read-only span over the specified <paramref name="range"/> of active elements.
    /// </summary>
    /// <param name="range">The sub-range of active elements.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Count]</c>.</exception>
    [UnscopedRef]
    public readonly ReadOnlySpan<TItem> this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var (offset, length) = range.GetOffsetAndLength(GetValidatedCount());
            return TBuffer.AsReadOnlySpan(in _buffer, offset, length);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static int IInlineList<InlineList<TItem, TBuffer>, TItem>.GetCount(in InlineList<TItem, TBuffer> self) => self._count;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Span<TItem> IInlineList<InlineList<TItem, TBuffer>, TItem>.AsSpan([UnscopedRef] ref InlineList<TItem, TBuffer> self) => self.AsSpan();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static ReadOnlySpan<TItem> IInlineList<InlineList<TItem, TBuffer>, TItem>.AsReadOnlySpan([UnscopedRef] ref readonly InlineList<TItem, TBuffer> self) => self.AsReadOnlySpan();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static InlineListView<TItem> IInlineList<InlineList<TItem, TBuffer>, TItem>.AsView([UnscopedRef] ref InlineList<TItem, TBuffer> self) => self.AsView();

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
    private static void EnsureCountForPop(int popCount, int count)
    {
        if ((uint)popCount > (uint)count)
            ThrowIndexOutOfRange();
    }

    [DoesNotReturn]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index was outside the bounds of the InlineList<T>.");

    [DoesNotReturn]
    private static void ThrowInitialCountExceeded() => throw new ArgumentException("Source span exceeds the capacity of InlineList<T>.", "items");

    [DoesNotReturn]
    private static void ThrowCapacityExceeded() => throw new InvalidOperationException("Item count exceeds the capacity of InlineList<T>.");

    /// <summary>
    /// Returns a diagnostic string formatted as <c>InlineList&lt;TItem&gt;[Count/Capacity]</c> (allocates).
    /// </summary>
    /// <returns>A diagnostic string representation of this list.</returns>
    public readonly override string ToString() => $"InlineList<{typeof(TItem).Name}>[{_count}/{Capacity}]";

    /// <summary>
    /// Returns a mutable reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based index of the element to retrieve.</param>
    /// <returns>A mutable reference to the element at <paramref name="index"/>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem GetMutRef(int index)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(index, count);
        return ref TBuffer.GetItemRef(ref _buffer, index);
    }

    /// <summary>
    /// Reserves an uninitialized slot at the end of the list and returns a mutable reference to it.
    /// </summary>
    /// <returns>A mutable reference to the newly reserved slot.</returns>
    /// <exception cref="InvalidOperationException">The list is full.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c>. For types without GC references, the slot is not cleared and may contain stale or uninitialized data — overwrite the entire element.
    /// </remarks>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem Append()
    {
        var count = _count;
        if ((uint)count >= (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        _count = count + 1;
        return ref TBuffer.GetItemRef(ref _buffer, count);
    }

    /// <summary>
    /// Appends <paramref name="item"/> to the end of the list.
    /// </summary>
    /// <param name="item">The element to append.</param>
    /// <exception cref="InvalidOperationException">The list is full.</exception>
    /// <remarks>Complexity: <c>O(1)</c>. Safe when <paramref name="item"/> aliases an element in this list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Append(scoped in TItem item)
    {
        var count = _count;
        if ((uint)count >= (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        TBuffer.GetItemRef(ref _buffer, count) = item;
        _count = count + 1;
    }

    /// <summary>
    /// Appends <paramref name="item"/> if capacity permits.
    /// </summary>
    /// <param name="item">The element to append.</param>
    /// <returns><see langword="true"/> if appended; <see langword="false"/> if the list is full.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryAppend(scoped in TItem item)
    {
        var count = _count;
        if ((uint)count >= (uint)TBuffer.Length)
            return false;

        TBuffer.GetItemRef(ref _buffer, count) = item;
        _count = count + 1;
        return true;
    }

    /// <summary>
    /// Appends <paramref name="items"/> to the end of the list.
    /// </summary>
    /// <param name="items">The elements to append.</param>
    /// <exception cref="InvalidOperationException">Remaining capacity is insufficient.</exception>
    /// <remarks>Complexity: <c>O(items.Length)</c>. Safe when <paramref name="items"/> slices this list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Append(scoped ReadOnlySpan<TItem> items)
    {
        var count = _count;
        var length = items.Length;
        if ((ulong)(uint)count + (uint)length > (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        items.CopyTo(TBuffer.AsSpan(ref _buffer, count, length));
        _count = count + length;
    }

    /// <summary>
    /// Appends <paramref name="items"/> to the end of the list if remaining capacity permits.
    /// </summary>
    /// <param name="items">The elements to append.</param>
    /// <returns><see langword="true"/> if all elements were appended; <see langword="false"/> if remaining capacity is insufficient.</returns>
    /// <remarks>Complexity: <c>O(items.Length)</c> on success, or <c>O(1)</c> if capacity is insufficient. Safe when <paramref name="items"/> slices this list.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryAppend(scoped ReadOnlySpan<TItem> items)
    {
        var count = _count;
        var length = items.Length;
        if ((ulong)(uint)count + (uint)length > (uint)TBuffer.Length)
            return false;

        items.CopyTo(TBuffer.AsSpan(ref _buffer, count, length));
        _count = count + length;
        return true;
    }

    /// <summary>
    /// Reserves <paramref name="count"/> uninitialized slots at the end of the list and returns a mutable span over them.
    /// </summary>
    /// <param name="count">The number of slots to reserve.</param>
    /// <returns>A mutable span over the reserved slots.</returns>
    /// <exception cref="InvalidOperationException"><paramref name="count"/> is negative or exceeds remaining capacity.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c>. For types without GC references, the span may contain stale or uninitialized data — initialize all elements.
    /// </remarks>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AppendUninitialized(int count)
    {
        var currentCount = _count;
        if ((ulong)(uint)currentCount + (uint)count > (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        var uninitialized = TBuffer.AsSpan(ref _buffer, currentCount, count);
        _count = currentCount + count;
        return uninitialized;
    }

    /// <summary>
    /// Inserts <paramref name="item"/> at <paramref name="index"/>, shifting subsequent elements right.
    /// </summary>
    /// <param name="index">The zero-based insertion index in <c>[0..Count]</c>.</param>
    /// <param name="item">The element to insert.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count]</c>.</exception>
    /// <exception cref="InvalidOperationException">The list is full.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c> at <c>index == Count</c>; otherwise <c>O(Count - index)</c>. Safe against self-aliasing.
    /// </remarks>
    public void Insert(int index, scoped in TItem item)
    {
        var count = GetValidatedCount();
        EnsureInsertionIndex(index, count);
        if (count == TBuffer.Length)
            ThrowCapacityExceeded();

        _count = count + 1;

        if (index == count)
        {
            TBuffer.GetItemRef(ref _buffer, count) = item;
            return;
        }

        var itemCopy = item;
        var moveCount = count - index;

        TBuffer.AsSpan(ref _buffer, index, moveCount).CopyTo(TBuffer.AsSpan(ref _buffer, index + 1, moveCount));
        TBuffer.GetItemRef(ref _buffer, index) = itemCopy;
    }

    /// <summary>
    /// Inserts <paramref name="items"/> at <paramref name="index"/>, shifting subsequent elements right.
    /// </summary>
    /// <param name="index">The zero-based insertion index in <c>[0..Count]</c>.</param>
    /// <param name="items">The elements to insert.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count]</c>.</exception>
    /// <exception cref="InvalidOperationException">Remaining capacity is insufficient.</exception>
    /// <remarks>
    /// Complexity: <c>O(1)</c> when empty; otherwise <c>O((Count - index) + items.Length)</c>. Self-overlapping slices are handled safely in place without allocations.
    /// </remarks>
    public void Insert(int index, scoped ReadOnlySpan<TItem> items)
    {
        var count = GetValidatedCount();
        EnsureInsertionIndex(index, count);

        var length = items.Length;
        if (length == 0)
            return;

        if ((ulong)(uint)count + (uint)length > (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        var moveCount = count - index;
        var work = TBuffer.AsSpan(ref _buffer, index, moveCount + length);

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
    /// <param name="offset">The zero-based offset from the end of the list.</param>
    /// <returns>A read-only reference to the element at <c>Count - 1 - offset</c>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="offset"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ref readonly TItem Peek(int offset = 0)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(offset, count);
        return ref TBuffer.GetReadOnlyItemRef(in _buffer, count - 1 - offset);
    }

    /// <summary>
    /// Returns a mutable reference to the element at <paramref name="offset"/> from the end (<c>0</c> is the last element).
    /// </summary>
    /// <param name="offset">The zero-based offset from the end of the list.</param>
    /// <returns>A mutable reference to the element at <c>Count - 1 - offset</c>.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="offset"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref TItem PeekMut(int offset = 0)
    {
        var count = GetValidatedCount();
        EnsureElementIndex(offset, count);
        return ref TBuffer.GetItemRef(ref _buffer, count - 1 - offset);
    }

    /// <summary>
    /// Copies the last element to <paramref name="item"/> if the list is non-empty.
    /// </summary>
    /// <param name="item">When this method returns, contains the last element if non-empty; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if the list is non-empty; <see langword="false"/> if empty.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryPeek([MaybeNullWhen(false)] out TItem item) => TryPeek(0, out item);

    /// <summary>
    /// Copies the element at <paramref name="offset"/> from the end (<c>0</c> is the last element) to <paramref name="item"/> if in range.
    /// </summary>
    /// <param name="offset">The zero-based offset from the end of the list.</param>
    /// <param name="item">When this method returns, contains the element at <c>Count - 1 - offset</c> if in range; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if <paramref name="offset"/> is within <c>[0..Count)</c>; otherwise <see langword="false"/>.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryPeek(int offset, [MaybeNullWhen(false)] out TItem item)
    {
        var count = _count;
        if ((uint)count > (uint)TBuffer.Length || (uint)offset >= (uint)count)
        {
            item = default!;
            return false;
        }

        item = TBuffer.GetReadOnlyItemRef(in _buffer, count - 1 - offset);
        return true;
    }

    /// <summary>
    /// Removes and returns the last element.
    /// </summary>
    /// <returns>The removed element.</returns>
    /// <exception cref="IndexOutOfRangeException">The list is empty.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TItem Pop()
    {
        var newCount = _count - 1;
        if ((uint)newCount >= (uint)TBuffer.Length)
            ThrowIndexOutOfRange();

        _count = newCount;
        ref var item = ref TBuffer.GetItemRef(ref _buffer, newCount);

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return item;

        var result = item;
        item = default!;

        return result;
    }

    /// <summary>
    /// Removes and returns the last element if the list is non-empty.
    /// </summary>
    /// <param name="item">When this method returns, contains the removed element if non-empty; otherwise, <see langword="default"/>.</param>
    /// <returns><see langword="true"/> if an element was removed; <see langword="false"/> if empty.</returns>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPop([MaybeNullWhen(false)] out TItem item)
    {
        var newCount = _count - 1;
        if ((uint)newCount >= (uint)TBuffer.Length)
        {
            item = default!;
            return false;
        }

        _count = newCount;
        ref var element = ref TBuffer.GetItemRef(ref _buffer, newCount);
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
    /// <remarks>Complexity: <c>O(1)</c> without GC references, or <c>O(count)</c> when clearing GC references.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Pop(int count)
    {
        var currentCount = GetValidatedCount();
        EnsureCountForPop(count, currentCount);

        var newCount = currentCount - count;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        TBuffer.AsSpan(ref _buffer, newCount, count).Clear();
    }

    /// <summary>
    /// Removes the element at <paramref name="index"/>, shifting subsequent elements left.
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>
    /// Complexity: <c>O(Count - index)</c> (<c>O(1)</c> at the end). Use <see cref="RemoveSwap"/> for <c>O(1)</c> unordered removal.
    /// </remarks>
    public void RemoveAt(int index)
    {
        var currentCount = GetValidatedCount();
        EnsureElementIndex(index, currentCount);

        var moveCount = currentCount - index - 1;

        if (moveCount > 0)
            TBuffer.AsSpan(ref _buffer, index + 1, moveCount).CopyTo(TBuffer.AsSpan(ref _buffer, index, moveCount));

        var newCount = currentCount - 1;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        TBuffer.GetItemRef(ref _buffer, newCount) = default!;
    }

    /// <summary>
    /// Removes <paramref name="count"/> elements starting at <paramref name="index"/>, shifting subsequent elements left.
    /// </summary>
    /// <param name="index">The zero-based starting index.</param>
    /// <param name="count">The number of elements to remove.</param>
    /// <exception cref="IndexOutOfRangeException">The range exceeds <c>[0..Count)</c>.</exception>
    /// <remarks>
    /// Complexity: <c>O(Count - index - count)</c> without GC references, or <c>O(Count - index)</c> with GC references.
    /// </remarks>
    public void RemoveRange(int index, int count)
    {
        var currentCount = GetValidatedCount();
        EnsureRange(index, count, currentCount);

        if (count == 0)
            return;

        var moveCount = currentCount - index - count;

        if (moveCount > 0)
            TBuffer.AsSpan(ref _buffer, index + count, moveCount).CopyTo(TBuffer.AsSpan(ref _buffer, index, moveCount));

        var newCount = currentCount - count;
        _count = newCount;

        if (!RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            return;

        TBuffer.AsSpan(ref _buffer, newCount, count).Clear();
    }

    /// <summary>
    /// Removes and returns the element at <paramref name="index"/> by moving the last element into its slot (does not preserve order).
    /// </summary>
    /// <param name="index">The zero-based index of the element to remove.</param>
    /// <returns>The removed element.</returns>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Count)</c>.</exception>
    /// <remarks>Complexity: <c>O(1)</c>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public TItem RemoveSwap(int index)
    {
        var currentCount = GetValidatedCount();
        EnsureElementIndex(index, currentCount);

        var newCount = currentCount - 1;
        _count = newCount;
        ref var target = ref TBuffer.GetItemRef(ref _buffer, index);
        var removed = target;

        if (index != newCount)
        {
            ref var last = ref TBuffer.GetItemRef(ref _buffer, newCount);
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
    /// <remarks>Complexity: <c>O(1)</c> without GC references, or <c>O(Count)</c> when clearing GC references.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        if (RuntimeHelpers.IsReferenceOrContainsReferences<TItem>())
            AsSpan().Clear();

        _count = 0;
    }

    /// <summary>
    /// Returns a universal <see cref="InlineListView{TItem}"/> over this list's inline buffer and count, erasing <typeparamref name="TBuffer"/>.
    /// </summary>
    /// <returns>A mutable <see cref="InlineListView{TItem}"/> bound to this list.</returns>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineListView<TItem> AsView() => new(TBuffer.AsSpan(ref _buffer, TBuffer.Length), ref _count);

    /// <summary>
    /// Returns a mutable span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A mutable span over the active elements.</returns>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan() => TBuffer.AsSpan(ref _buffer, GetValidatedCount());

    /// <summary>
    /// Returns a mutable span over active elements starting at <paramref name="start"/> (<c>[start..Count)</c>).
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A mutable span over <c>[start..Count)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside <c>[0..Count]</c>.</exception>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan(int start) => AsSpan()[start..];

    /// <summary>
    /// Returns a mutable span of <paramref name="length"/> active elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A mutable span over <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range exceeds <c>[0..Count]</c>.</exception>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<TItem> AsSpan(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Returns a read-only span over the active elements (<c>[0..Count)</c>).
    /// </summary>
    /// <returns>A read-only span over the active elements.</returns>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<TItem> AsReadOnlySpan() => TBuffer.AsReadOnlySpan(in _buffer, GetValidatedCount());

    /// <summary>
    /// Returns a read-only span over active elements starting at <paramref name="start"/> (<c>[start..Count)</c>).
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A read-only span over <c>[start..Count)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is outside <c>[0..Count]</c>.</exception>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<TItem> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

    /// <summary>
    /// Returns a read-only span of <paramref name="length"/> active elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A read-only span over <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The range exceeds <c>[0..Count]</c>.</exception>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<TItem> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);

    /// <summary>
    /// Copies all active elements to <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The target span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Count"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void CopyTo(scoped Span<TItem> destination) => AsReadOnlySpan().CopyTo(destination);

    /// <summary>
    /// Copies all active elements to <paramref name="destination"/> if it is large enough.
    /// </summary>
    /// <param name="destination">The target span.</param>
    /// <returns><see langword="true"/> if copied; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Count"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryCopyTo(scoped Span<TItem> destination) => AsReadOnlySpan().TryCopyTo(destination);

    /// <summary>
    /// Copies the active elements into a new managed array.
    /// </summary>
    /// <returns>A new array containing the active elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly TItem[] ToArray() => AsReadOnlySpan().ToArray();

    /// <summary>
    /// Returns a read-only reference to the first active element, or a null reference if empty, for use with the <see langword="fixed"/> statement.
    /// </summary>
    /// <returns>A read-only reference to element <c>0</c>, or a null reference if <see cref="IsEmpty"/> is <see langword="true"/>.</returns>
    [UnscopedRef]
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ref readonly TItem GetPinnableReference() => ref AsReadOnlySpan().GetPinnableReference();

    /// <summary>
    /// Returns a zero-allocation read-only enumerator (supports <c>foreach (ref readonly var item in list)</c>).
    /// </summary>
    /// <returns>A span enumerator over the active elements.</returns>
    [UnscopedRef]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<TItem>.Enumerator GetEnumerator() => AsReadOnlySpan().GetEnumerator();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private readonly int GetValidatedCount()
    {
        var count = _count;
        if ((uint)count > (uint)TBuffer.Length)
            ThrowCapacityExceeded();

        return count;
    }
}
