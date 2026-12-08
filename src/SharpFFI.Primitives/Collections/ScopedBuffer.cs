using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable CS0809

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Represents a zero-GC-allocation, stack-only buffer of <typeparamref name="T"/> elements backed by a caller-supplied <c>stackalloc</c>/pinned span with automatic fallback to <see cref="NativeMemory"/>.
/// </summary>
/// <typeparam name="T">The unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
/// fields <c>T* _pointer</c>, <c>int _length</c>, <c>bool _heapAllocated</c> (<c>16</c> bytes on 64-bit).
/// Always dispose via <see langword="using"/>; when supplying <c>pinnedBuffer</c>, pass <c>stackalloc</c> or memory that remains pinned for the entire scope.
/// </remarks>
[DebuggerDisplay("Length = {Length}, IsHeapAllocated = {IsHeapAllocated}")]
[StructLayout(LayoutKind.Sequential)]
public unsafe ref struct ScopedBuffer<T> : IDisposable where T : unmanaged
{
    private T* _pointer;
    private int _length;
    private bool _heapAllocated;

    /// <summary>
    /// Gets an empty, null <see cref="ScopedBuffer{T}"/> instance.
    /// </summary>
    public static ScopedBuffer<T> Empty => default;

    /// <summary>
    /// Creates a <see cref="ScopedBuffer{T}"/> of <paramref name="length"/> elements, using <paramref name="pinnedBuffer"/> when sufficient or falling back to <see cref="NativeMemory"/>.
    /// </summary>
    /// <param name="length">The required number of elements (must be non-negative).</param>
    /// <param name="pinnedBuffer">An optional caller-supplied <c>stackalloc</c> or pinned buffer.</param>
    /// <param name="clear"><see langword="true"/> to zero-initialize the allocated elements; <see langword="false"/> (the default) to leave them uninitialized.</param>
    /// <returns>A <see cref="ScopedBuffer{T}"/> of <paramref name="length"/> elements.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="OverflowException"><c>length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedBuffer<T> Create(int length, Span<T> pinnedBuffer = default, bool clear = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return default;

        if (length <= pinnedBuffer.Length)
        {
            if (clear)
                pinnedBuffer[..length].Clear();

            return new ScopedBuffer<T>((T*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), length, heapAllocated: false);
        }

        return AllocateNative(length, clear);
    }

    /// <summary>
    /// Creates a <see cref="ScopedBuffer{T}"/> containing a copy of <paramref name="source"/>, using <paramref name="pinnedBuffer"/> when sufficient or falling back to <see cref="NativeMemory"/>.
    /// </summary>
    /// <param name="source">The source elements to copy.</param>
    /// <param name="pinnedBuffer">An optional caller-supplied <c>stackalloc</c> or pinned buffer.</param>
    /// <returns>A <see cref="ScopedBuffer{T}"/> holding a copy of <paramref name="source"/>.</returns>
    /// <exception cref="OverflowException"><c>source.Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedBuffer<T> FromSpan(scoped ReadOnlySpan<T> source, Span<T> pinnedBuffer = default)
    {
        if (source.IsEmpty)
            return default;

        var buffer = Create(source.Length, pinnedBuffer, clear: false);
        source.CopyTo(buffer.AsSpan());
        return buffer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static ScopedBuffer<T> WrapPinned(Span<T> pinnedBuffer, int length)
    {
        Debug.Assert((uint)length <= (uint)pinnedBuffer.Length);
        return new ScopedBuffer<T>((T*)Unsafe.AsPointer(ref MemoryMarshal.GetReference(pinnedBuffer)), length, heapAllocated: false);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    internal static ScopedBuffer<T> AllocateNative(int length, bool clear = false)
    {
        Debug.Assert(length > 0);
        var byteCount = checked((nuint)length * (nuint)sizeof(T));
        var pointer = (T*)(clear ? NativeMemory.AllocZeroed(byteCount) : NativeMemory.Alloc(byteCount));
        return new ScopedBuffer<T>(pointer, length, heapAllocated: true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ScopedBuffer(T* pointer, int length, bool heapAllocated)
    {
        _pointer = pointer;
        _length = length;
        _heapAllocated = heapAllocated;
    }

    /// <summary>
    /// Gets a <see cref="Ptr{T}"/> to the start of the buffer (stable without <see langword="fixed"/>; implicitly widens to <see cref="ReadOnlyPtr{T}"/> and <c>T*</c>).
    /// </summary>
    public readonly Ptr<T> Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer);
    }

    /// <summary>
    /// Gets the number of elements in the buffer.
    /// </summary>
    public readonly int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length;
    }

    /// <summary>
    /// Gets the total size of the buffer in bytes (<c>Length * sizeof(T)</c>).
    /// </summary>
    public readonly nuint ByteLength
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (nuint)_length * (nuint)sizeof(T);
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Length"/> is <c>0</c>.
    /// </summary>
    public readonly bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length == 0;
    }

    /// <summary>
    /// Gets a value indicating whether this buffer fell back to an unmanaged <see cref="NativeMemory"/> allocation.
    /// </summary>
    public readonly bool IsHeapAllocated
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _heapAllocated;
    }

    /// <summary>
    /// Gets a mutable bounds-checked reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based element index.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Length)</c>.</exception>
    public readonly ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref AsSpan()[index];
    }

    /// <summary>
    /// Zeroes all elements in the buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Clear() => AsSpan().Clear();

    /// <summary>
    /// Fills all elements in the buffer with <paramref name="value"/>.
    /// </summary>
    /// <param name="value">The value to assign to each element.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void Fill(T value) => AsSpan().Fill(value);

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> over the entire buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> AsSpan() => new(_pointer, _length);

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> AsSpan(int start) => AsSpan()[start..];

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> over <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> AsSpan(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> over the entire buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<T> AsReadOnlySpan() => new(_pointer, _length);

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<T> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlySpan<T> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);

    /// <summary>
    /// Projects this buffer as a non-owning mutable <see cref="PtrSpan{T}"/> valid until this <see cref="ScopedBuffer{T}"/> is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly PtrSpan<T> AsPtrSpan() => new(new Ptr<T>(_pointer), (nuint)_length, true);

    /// <summary>
    /// Projects a sub-range starting at <paramref name="start"/> to the end of this buffer as a non-owning mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly PtrSpan<T> AsPtrSpan(int start) => AsPtrSpan().Slice(start);

    /// <summary>
    /// Projects a sub-range of this buffer as a non-owning mutable <see cref="PtrSpan{T}"/> valid until this <see cref="ScopedBuffer{T}"/> is disposed.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly PtrSpan<T> AsPtrSpan(int start, int length) => AsPtrSpan().Slice(start, length);

    /// <summary>
    /// Projects this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/> valid until this <see cref="ScopedBuffer{T}"/> is disposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan() => new(new ReadOnlyPtr<T>(_pointer), (nuint)_length, true);

    /// <summary>
    /// Projects a sub-range starting at <paramref name="start"/> to the end of this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int start) => AsReadOnlyPtrSpan().Slice(start);

    /// <summary>
    /// Projects a sub-range of this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/> valid until this <see cref="ScopedBuffer{T}"/> is disposed.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int start, int length) => AsReadOnlyPtrSpan().Slice(start, length);

    /// <summary>
    /// Forms a mutable <see cref="Span{T}"/> slice starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[start..Length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> Slice(int start) => AsSpan()[start..];

    /// <summary>
    /// Forms a mutable <see cref="Span{T}"/> slice of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[start .. start + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T> Slice(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Copies the elements of this buffer into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly void CopyTo(scoped Span<T> destination) => AsReadOnlySpan().CopyTo(destination);

    /// <summary>
    /// Attempts to copy the elements of this buffer into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns><see langword="true"/> if copying succeeded; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Length"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly bool TryCopyTo(scoped Span<T> destination) => AsReadOnlySpan().TryCopyTo(destination);

    /// <summary>
    /// Copies the elements of this buffer into a new managed array.
    /// </summary>
    /// <returns>A new managed array containing a copy of the elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly T[] ToArray() => AsReadOnlySpan().ToArray();

    /// <summary>
    /// Returns a reference to the first element for custom <see langword="fixed"/> statements.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly ref T GetPinnableReference() => ref MemoryMarshal.GetReference(AsSpan());

    /// <summary>
    /// Returns a zero-allocation span enumerator over the elements of this buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Span<T>.Enumerator GetEnumerator() => AsSpan().GetEnumerator();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("Equals(object) on ref struct is not supported.", true)]
    public readonly override bool Equals(object? obj) => throw new NotSupportedException();

    /// <inheritdoc/>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [Obsolete("GetHashCode() on ref struct is not supported.", true)]
    public readonly override int GetHashCode() => throw new NotSupportedException();

    /// <summary>
    /// Releases fallback unmanaged memory if allocated and resets this instance to <see cref="Empty"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        if (_heapAllocated)
        {
            NativeMemory.Free(_pointer);
            _heapAllocated = false;
        }

        _pointer = null;
        _length = 0;
    }

    /// <summary>
    /// Implicitly projects this buffer to its stable mutable <see cref="Ptr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Ptr<T>(ScopedBuffer<T> buffer) => new(buffer._pointer);

    /// <summary>
    /// Implicitly projects this buffer to its stable <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr<T>(ScopedBuffer<T> buffer) => new(buffer._pointer);

    /// <summary>
    /// Implicitly projects this buffer to a mutable <see cref="Span{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Span<T>(ScopedBuffer<T> buffer) => new(buffer._pointer, buffer._length);

    /// <summary>
    /// Implicitly projects this buffer to a <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<T>(ScopedBuffer<T> buffer) => new(buffer._pointer, buffer._length);
}

/// <summary>
/// Provides factory methods with generic type inference for creating <see cref="ScopedBuffer{T}"/> instances.
/// </summary>
public static class ScopedBuffer
{
    /// <summary>
    /// Creates a <see cref="ScopedBuffer{T}"/> of <paramref name="length"/> elements, using <paramref name="pinnedBuffer"/> when sufficient or falling back to <see cref="NativeMemory"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="length">The required number of elements (must be non-negative).</param>
    /// <param name="pinnedBuffer">An optional caller-supplied <c>stackalloc</c> or pinned buffer.</param>
    /// <param name="clear"><see langword="true"/> to zero-initialize the allocated elements; <see langword="false"/> (the default) to leave them uninitialized for maximum throughput.</param>
    /// <returns>A <see cref="ScopedBuffer{T}"/> of <paramref name="length"/> elements.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="OverflowException"><c>length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedBuffer<T> Create<T>(int length, Span<T> pinnedBuffer = default, bool clear = false)
        where T : unmanaged => ScopedBuffer<T>.Create(length, pinnedBuffer, clear);

    /// <summary>
    /// Creates a <see cref="ScopedBuffer{T}"/> containing a copy of <paramref name="source"/>, using <paramref name="pinnedBuffer"/> when sufficient or falling back to <see cref="NativeMemory"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="source">The source elements to copy.</param>
    /// <param name="pinnedBuffer">An optional caller-supplied <c>stackalloc</c> or pinned buffer.</param>
    /// <returns>A <see cref="ScopedBuffer{T}"/> holding a copy of <paramref name="source"/>.</returns>
    /// <exception cref="OverflowException"><c>source.Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ScopedBuffer<T> FromSpan<T>(scoped ReadOnlySpan<T> source, Span<T> pinnedBuffer = default)
        where T : unmanaged => ScopedBuffer<T>.FromSpan(source, pinnedBuffer);
}
