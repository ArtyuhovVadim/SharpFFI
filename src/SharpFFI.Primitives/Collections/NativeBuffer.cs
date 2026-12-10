using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides factory methods with generic type inference for allocating <see cref="NativeBuffer{T}"/> instances.
/// </summary>
public static class NativeBuffer
{
    /// <summary>
    /// Allocates an unmanaged <see cref="NativeBuffer{T}"/> of <paramref name="length"/> elements with optional byte alignment.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="length">The number of elements to allocate (must be non-negative).</param>
    /// <param name="alignment">The required byte alignment (<c>0</c> for natural allocator alignment, or a power of two such as <c>16</c>, <c>32</c>, or <c>64</c>).</param>
    /// <param name="zeroed"><see langword="true"/> (the default) to zero-initialize the allocated memory; <see langword="false"/> to leave it uninitialized.</param>
    /// <returns>A new <see cref="NativeBuffer{T}"/> owning the unmanaged memory block.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeBuffer<T> Allocate<T>(int length, nuint alignment = 0, bool zeroed = true)
        where T : unmanaged => NativeBuffer<T>.Allocate(length, alignment, zeroed);

    /// <summary>
    /// Allocates an unmanaged <see cref="NativeBuffer{T}"/> and initializes it with a copy of <paramref name="source"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="source">The elements to copy into native memory.</param>
    /// <param name="alignment">The required byte alignment (<c>0</c> for natural allocator alignment, or a power of two such as <c>16</c>, <c>32</c>, or <c>64</c>).</param>
    /// <returns>A new <see cref="NativeBuffer{T}"/> containing a copy of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>source.Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeBuffer<T> FromSpan<T>(scoped ReadOnlySpan<T> source, nuint alignment = 0)
        where T : unmanaged => NativeBuffer<T>.FromSpan(source, alignment);
}

/// <summary>
/// Owns a contiguous block of unmanaged <see cref="NativeMemory"/> for <typeparamref name="T"/> elements with optional power-of-two SIMD/hardware alignment and safe <see cref="Resize"/> support.
/// </summary>
/// <typeparam name="T">The unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (managed owner class + unmanaged <see cref="NativeMemory"/> block):</b>
/// owns <c>Length * sizeof(T)</c> contiguous unmanaged bytes allocated via <see cref="NativeMemory.Alloc(nuint)"/> (<c>Alignment == 0</c>) or <see cref="NativeMemory.AlignedAlloc"/> (<c>Alignment &gt; 0</c>), automatically matching <see cref="NativeMemory.Free"/> / <see cref="NativeMemory.AlignedFree"/> on disposal or finalization.
/// Marshals via <see cref="NativeBufferMarshaller{T}"/> directly as <see cref="Pointer"/> (<c>T*</c>) with zero copying and <see cref="GC.KeepAlive"/> lifetime protection.
/// Unwrapped projections (<see cref="Pointer"/>, <see cref="AsSpan()"/>, <see cref="AsReadOnlySpan()"/>, <see cref="AsPtrSpan()"/>, <see cref="AsReadOnlyPtrSpan()"/>, <see cref="Slice(int, int)"/>) do not root this instance; keep it alive (e.g. via <see langword="using"/>) while those views are in use.
/// </remarks>
[DebuggerDisplay("Length = {Length}, Alignment = {Alignment}, IsDisposed = {IsDisposed}")]
[NativeMarshalling(typeof(NativeBufferMarshaller<>))]
public sealed unsafe class NativeBuffer<T> : IDisposable where T : unmanaged
{
    private readonly nuint _alignment;
    private T* _pointer;
    private int _length;
    private int _disposed;

    /// <summary>
    /// Allocates an unmanaged <see cref="NativeBuffer{T}"/> of <paramref name="length"/> elements with optional byte alignment.
    /// </summary>
    /// <param name="length">The number of elements to allocate (must be non-negative).</param>
    /// <param name="alignment">The required byte alignment (<c>0</c> for natural allocator alignment, or a power of two such as <c>16</c>, <c>32</c>, or <c>64</c>).</param>
    /// <param name="zeroed"><see langword="true"/> (the default) to zero-initialize the allocated memory; <see langword="false"/> to leave it uninitialized.</param>
    /// <returns>A new <see cref="NativeBuffer{T}"/> owning the unmanaged memory block.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    public static NativeBuffer<T> Allocate(int length, nuint alignment = 0, bool zeroed = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        var effectiveAlignment = NormalizeAlignment(alignment);
        var pointer = AllocRaw(length, effectiveAlignment, zeroed);
        return new NativeBuffer<T>(pointer, length, effectiveAlignment);
    }

    /// <summary>
    /// Allocates an unmanaged <see cref="NativeBuffer{T}"/> and initializes it with a copy of <paramref name="source"/>.
    /// </summary>
    /// <param name="source">The elements to copy into native memory.</param>
    /// <param name="alignment">The required byte alignment (<c>0</c> for natural allocator alignment, or a power of two such as <c>16</c>, <c>32</c>, or <c>64</c>).</param>
    /// <returns>A new <see cref="NativeBuffer{T}"/> containing a copy of <paramref name="source"/>.</returns>
    /// <exception cref="ArgumentException"><paramref name="alignment"/> is non-zero and not a power of two.</exception>
    /// <exception cref="OverflowException"><c>source.Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    public static NativeBuffer<T> FromSpan(scoped ReadOnlySpan<T> source, nuint alignment = 0)
    {
        var effectiveAlignment = NormalizeAlignment(alignment);
        var length = source.Length;
        var pointer = AllocRaw(length, effectiveAlignment, zeroed: false);
        if (length > 0)
            source.CopyTo(new Span<T>(pointer, length));

        return new NativeBuffer<T>(pointer, length, effectiveAlignment);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private NativeBuffer(T* pointer, int length, nuint alignment)
    {
        _pointer = pointer;
        _length = length;
        _alignment = alignment;
    }

    /// <summary>
    /// Finalizes this <see cref="NativeBuffer{T}"/> instance and releases its unmanaged memory if not already disposed.
    /// </summary>
    ~NativeBuffer() => ReleaseUnmanagedResources();

    /// <summary>
    /// Gets a <see cref="Ptr{T}"/> to the start of the unmanaged buffer (implicitly widens to <see cref="ReadOnlyPtr{T}"/> and <c>T*</c>).
    /// </summary>
    public Ptr<T> Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer);
    }

    /// <summary>
    /// Gets the number of <typeparamref name="T"/> elements currently allocated (<c>0</c> if empty or disposed).
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length;
    }

    /// <summary>
    /// Gets the total size of the allocated buffer in bytes (<c>Length * sizeof(T)</c>).
    /// </summary>
    public nuint ByteLength
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (nuint)_length * (nuint)sizeof(T);
    }

    /// <summary>
    /// Gets the effective byte alignment (<c>0</c> when using natural <see cref="NativeMemory.Alloc(nuint)"/> alignment, or the power-of-two alignment <c>&gt;= sizeof(nint)</c>).
    /// </summary>
    public nuint Alignment
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _alignment;
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Length"/> is <c>0</c>.
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length == 0;
    }

    /// <summary>
    /// Gets a value indicating whether this buffer has been disposed.
    /// </summary>
    public bool IsDisposed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Volatile.Read(ref _disposed) != 0;
    }

    /// <summary>
    /// Gets a mutable bounds-checked reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based element index.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is outside <c>[0..Length)</c>.</exception>
    public ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref AsSpan()[index];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static nuint NormalizeAlignment(nuint alignment)
    {
        if (alignment == 0)
            return 0;

        if (!BitOperations.IsPow2(alignment))
            ThrowInvalidAlignment();

        var minPosixAlignment = (nuint)sizeof(nint);
        return alignment < minPosixAlignment ? minPosixAlignment : alignment;
    }

    private static T* AllocRaw(int length, nuint effectiveAlignment, bool zeroed)
    {
        if (length == 0)
            return null;

        var byteCount = checked((nuint)length * (nuint)sizeof(T));
        if (effectiveAlignment == 0)
            return (T*)(zeroed ? NativeMemory.AllocZeroed(byteCount) : NativeMemory.Alloc(byteCount));

        var pointer = (T*)NativeMemory.AlignedAlloc(byteCount, effectiveAlignment);
        if (zeroed)
            NativeMemory.Clear(pointer, byteCount);

        return pointer;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void FreeRaw(T* pointer, nuint effectiveAlignment)
    {
        if (effectiveAlignment == 0)
            NativeMemory.Free(pointer);
        else
            NativeMemory.AlignedFree(pointer);
    }

    [DoesNotReturn]
    private static void ThrowInvalidAlignment() =>
        throw new ArgumentException("Alignment must be zero or a positive power of two.", "alignment");

    /// <summary>
    /// Resizes the underlying unmanaged memory block to <paramref name="newLength"/> elements, preserving existing elements up to <c>min(Length, newLength)</c> and honoring <see cref="Alignment"/>.
    /// </summary>
    /// <param name="newLength">The new element count (must be non-negative).</param>
    /// <param name="zeroNewElements"><see langword="true"/> (the default) to zero-initialize newly added trailing elements when growing; <see langword="false"/> to leave them uninitialized.</param>
    /// <exception cref="ObjectDisposedException">This buffer has already been disposed.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="newLength"/> is negative.</exception>
    /// <exception cref="OverflowException"><c>newLength * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    public void Resize(int newLength, bool zeroNewElements = true)
    {
        ObjectDisposedException.ThrowIf(_disposed != 0, this);
        ArgumentOutOfRangeException.ThrowIfNegative(newLength);

        var oldLength = _length;
        if (newLength == oldLength)
            return;

        if (newLength == 0)
        {
            FreeRaw(_pointer, _alignment);
            _pointer = null;
            _length = 0;
            return;
        }

        if (_pointer is null)
        {
            _pointer = AllocRaw(newLength, _alignment, zeroNewElements);
            _length = newLength;
            return;
        }

        var newByteCount = checked((nuint)newLength * (nuint)sizeof(T));
        var newPointer = (T*)(_alignment == 0
            ? NativeMemory.Realloc(_pointer, newByteCount)
            : NativeMemory.AlignedRealloc(_pointer, newByteCount, _alignment));

        if (zeroNewElements && newLength > oldLength)
        {
            var oldByteCount = (nuint)oldLength * (nuint)sizeof(T);
            NativeMemory.Clear((byte*)newPointer + oldByteCount, newByteCount - oldByteCount);
        }

        _pointer = newPointer;
        _length = newLength;
    }

    /// <summary>
    /// Zeroes all bytes in the buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Clear()
    {
        if (_pointer is not null)
            NativeMemory.Clear(_pointer, ByteLength);
    }

    /// <summary>
    /// Fills all elements in the buffer with <paramref name="value"/>.
    /// </summary>
    /// <param name="value">The value to assign to each element.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Fill(T value) => AsSpan().Fill(value);

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> over the entire buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan() => new(_pointer, _length);

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan(int start) => AsSpan()[start..];

    /// <summary>
    /// Returns a mutable <see cref="Span{T}"/> over <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> over the entire buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan() => new(_pointer, _length);

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

    /// <summary>
    /// Returns a <see cref="ReadOnlySpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);

    /// <summary>
    /// Projects this buffer as a non-owning mutable <see cref="PtrSpan{T}"/> valid until the next <see cref="Resize"/> or <see cref="Dispose"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan() => new(new Ptr<T>(_pointer), (nuint)_length, true);

    /// <summary>
    /// Projects a sub-range starting at <paramref name="start"/> to the end of this buffer as a non-owning mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(int start) => AsPtrSpan().Slice(start);

    /// <summary>
    /// Projects a sub-range of this buffer as a non-owning mutable <see cref="PtrSpan{T}"/> valid until the next <see cref="Resize"/> or <see cref="Dispose"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(int start, int length) => AsPtrSpan().Slice(start, length);

    /// <summary>
    /// Projects this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/> valid until the next <see cref="Resize"/> or <see cref="Dispose"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan() => new(new ReadOnlyPtr<T>(_pointer), (nuint)_length, true);

    /// <summary>
    /// Projects a sub-range starting at <paramref name="start"/> to the end of this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int start) => AsReadOnlyPtrSpan().Slice(start);

    /// <summary>
    /// Projects a sub-range of this buffer as a non-owning <see cref="ReadOnlyPtrSpan{T}"/> valid until the next <see cref="Resize"/> or <see cref="Dispose"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int start, int length) => AsReadOnlyPtrSpan().Slice(start, length);

    /// <summary>
    /// Forms a mutable <see cref="Span{T}"/> slice starting at <paramref name="start"/> to the end of the buffer.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[start..Length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> Slice(int start) => AsSpan()[start..];

    /// <summary>
    /// Forms a mutable <see cref="Span{T}"/> slice of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the slice.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[start .. start + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> Slice(int start, int length) => AsSpan().Slice(start, length);

    /// <summary>
    /// Copies the elements of this buffer into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(scoped Span<T> destination) => AsReadOnlySpan().CopyTo(destination);

    /// <summary>
    /// Attempts to copy the elements of this buffer into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns><see langword="true"/> if copying succeeded; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Length"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(scoped Span<T> destination) => AsReadOnlySpan().TryCopyTo(destination);

    /// <summary>
    /// Copies the elements of this buffer into a new managed array.
    /// </summary>
    /// <returns>A new managed array containing a copy of the elements.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T[] ToArray() => AsReadOnlySpan().ToArray();

    /// <summary>
    /// Returns a reference to the first element for custom <see langword="fixed"/> statements.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref T GetPinnableReference() => ref MemoryMarshal.GetReference(AsSpan());

    /// <summary>
    /// Returns a zero-allocation span enumerator over the elements of this buffer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T>.Enumerator GetEnumerator() => AsSpan().GetEnumerator();

    /// <summary>
    /// Releases the owned unmanaged memory block (using <see cref="NativeMemory.Free"/> or <see cref="NativeMemory.AlignedFree"/> according to <see cref="Alignment"/>).
    /// </summary>
    public void Dispose()
    {
        ReleaseUnmanagedResources();
        GC.SuppressFinalize(this);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ReleaseUnmanagedResources()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        var pointer = _pointer;
        _pointer = null;
        _length = 0;

        if (pointer is not null)
            FreeRaw(pointer, _alignment);
    }
}
