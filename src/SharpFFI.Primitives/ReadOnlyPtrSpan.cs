using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides factory methods with generic type inference for creating <see cref="ReadOnlyPtrSpan{T}"/> instances.
/// </summary>
public static unsafe class ReadOnlyPtrSpan
{
    /// <summary>
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting read-only typed pointer.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(ReadOnlyPtr<T> pointer, nuint length) where T : unmanaged => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting read-only typed pointer.</param>
    /// <param name="length">The non-negative number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(ReadOnlyPtr<T> pointer, int length) where T : unmanaged => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at raw <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting raw pointer.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/> while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(T* pointer, nuint length) where T : unmanaged => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at raw <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting raw pointer.</param>
    /// <param name="length">The non-negative number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/> while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(T* pointer, int length) where T : unmanaged => new(pointer, length);
}

/// <summary>
/// Represents a non-owning, blittable read-only pointer-backed span (<c>{ const T* Pointer; size_t Length; }</c>) usable in FFI struct fields, collections, and scatter-gather I/O.
/// </summary>
/// <typeparam name="T">The unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == 2 * sizeof(nint)</c> (<c>16</c> bytes on 64-bit, <c>8</c> bytes on 32-bit), <c>alignof == sizeof(nint)</c>, fields <c>[0..sizeof(nint)): ReadOnlyPtr&lt;T&gt; Pointer</c> and <c>[sizeof(nint)..2 * sizeof(nint)): nuint Length</c> (C / C++ ABI equivalent: <c>struct { const T* data; size_t length; }</c>, WebGPU <c>WGPUStringView</c>, C++20 <c>std::span&lt;const T&gt;</c>).
/// Non-owning view; if pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this span.
/// </remarks>
[DebuggerDisplay("Pointer = {Pointer}, Length = {Length}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct ReadOnlyPtrSpan<T> :
    IEquatable<ReadOnlyPtrSpan<T>>,
    IEquatable<PtrSpan<T>>
    where T : unmanaged
{
    /// <summary>
    /// Gets an empty, null <see cref="ReadOnlyPtrSpan{T}"/> instance.
    /// </summary>
    public static ReadOnlyPtrSpan<T> Empty => default;

    /// <summary>
    /// The starting read-only typed pointer of the span.
    /// </summary>
    public readonly ReadOnlyPtr<T> Pointer;

    /// <summary>
    /// The number of <typeparamref name="T"/> elements in the span (<c>size_t</c>).
    /// </summary>
    public readonly nuint Length;

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The starting read-only typed pointer.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan(ReadOnlyPtr<T> pointer, nuint length)
    {
        if (pointer.IsNull && length != 0)
            ThrowNullPointerNonZeroLength();

        Pointer = pointer;
        Length = length;
    }

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The starting read-only typed pointer.</param>
    /// <param name="length">The non-negative number of elements in the span.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan(ReadOnlyPtr<T> pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (pointer.IsNull && length != 0)
            ThrowNullPointerNonZeroLength();

        Pointer = pointer;
        Length = (nuint)length;
    }

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at raw <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The starting raw pointer.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/> while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan(T* pointer, nuint length) : this(new ReadOnlyPtr<T>(pointer), length)
    {
    }

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at raw <paramref name="pointer"/>.
    /// </summary>
    /// <param name="pointer">The starting raw pointer.</param>
    /// <param name="length">The non-negative number of elements in the span.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is <see langword="null"/> while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan(T* pointer, int length) : this(new ReadOnlyPtr<T>(pointer), length)
    {
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal ReadOnlyPtrSpan(ReadOnlyPtr<T> pointer, nuint length, bool _)
    {
        Pointer = pointer;
        Length = length;
    }

    /// <summary>
    /// Gets the number of elements as a 32-bit signed integer.
    /// </summary>
    /// <exception cref="OverflowException"><see cref="Length"/> exceeds <see cref="int.MaxValue"/>.</exception>
    public int IntLength
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => checked((int)Length);
    }

    /// <summary>
    /// Gets the total size of the span in bytes (<c>Length * sizeof(T)</c>).
    /// </summary>
    /// <exception cref="OverflowException"><c>Length * sizeof(T)</c> overflows <see cref="nuint"/>.</exception>
    public nuint ByteLength
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => checked(Length * (nuint)sizeof(T));
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Length"/> is <c>0</c>.
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Length == 0;
    }

    /// <summary>
    /// Gets a value indicating whether <see cref="Pointer"/> is <see cref="ReadOnlyPtr{T}.Null"/>.
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer.IsNull;
    }

    /// <summary>
    /// Gets a read-only bounds-checked reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based unsigned element index.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is greater than or equal to <see cref="Length"/>.</exception>
    public ref readonly T this[nuint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if (index >= Length)
                ThrowIndexOutOfRange();

            return ref Pointer.Pointer[index];
        }
    }

    /// <summary>
    /// Gets a read-only bounds-checked reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based 32-bit element index.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is negative or greater than or equal to <see cref="Length"/>.</exception>
    public ref readonly T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if (index < 0 || (nuint)index >= Length)
                ThrowIndexOutOfRange();

            return ref Pointer.Pointer[(nuint)index];
        }
    }

    /// <summary>
    /// Forms a slice out of the current span starting at <paramref name="start"/> to the end.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <returns>A sub-span covering <c>[start..Length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> exceeds <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> Slice(nuint start)
    {
        if (start > Length)
            ThrowArgumentOutOfRange();

        return new ReadOnlyPtrSpan<T>(new ReadOnlyPtr<T>(Pointer.Pointer + start), Length - start, true);
    }

    /// <summary>
    /// Forms a slice of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the sub-span.</param>
    /// <returns>A sub-span covering <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><c>start + length</c> exceeds <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> Slice(nuint start, nuint length)
    {
        if (start > Length || length > Length - start)
            ThrowArgumentOutOfRange();

        return new ReadOnlyPtrSpan<T>(new ReadOnlyPtr<T>(Pointer.Pointer + start), length, true);
    }

    /// <summary>
    /// Forms a slice out of the current span starting at 32-bit <paramref name="start"/> to the end.
    /// </summary>
    /// <param name="start">The non-negative starting element index.</param>
    /// <returns>A sub-span covering <c>[start..Length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> is negative or exceeds <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> Slice(int start)
    {
        if (start < 0 || (nuint)start > Length)
            ThrowArgumentOutOfRange();

        return new ReadOnlyPtrSpan<T>(new ReadOnlyPtr<T>(Pointer.Pointer + (nuint)start), Length - (nuint)start, true);
    }

    /// <summary>
    /// Forms a slice of 32-bit <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The non-negative starting element index.</param>
    /// <param name="length">The non-negative number of elements in the sub-span.</param>
    /// <returns>A sub-span covering <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <paramref name="length"/> is negative, or <c>start + length</c> exceeds <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> Slice(int start, int length)
    {
        if (start < 0 || length < 0 || (nuint)start > Length || (nuint)length > Length - (nuint)start)
            ThrowArgumentOutOfRange();

        return new ReadOnlyPtrSpan<T>(new ReadOnlyPtr<T>(Pointer.Pointer + (nuint)start), (nuint)length, true);
    }

    /// <summary>
    /// Projects this pointer span as a stack-only <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over the elements.</returns>
    /// <exception cref="OverflowException"><see cref="Length"/> exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan() => new(Pointer.Pointer, checked((int)Length));

    /// <summary>
    /// Reinterprets this pointer span as a read-only raw byte <see cref="ReadOnlyPtrSpan{T}"/> of length <see cref="ByteLength"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<byte> AsReadOnlyBytes() => new(Pointer.Cast<byte>(), ByteLength, true);

    /// <summary>
    /// Copies the contents of this pointer span into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(Span<T> destination)
    {
        if (Length > (nuint)destination.Length)
            ThrowDestinationTooShort();

        if (Length != 0)
            new ReadOnlySpan<T>(Pointer.Pointer, (int)Length).CopyTo(destination);
    }

    /// <summary>
    /// Attempts to copy the contents of this pointer span into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns><see langword="true"/> if copying succeeded; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Length"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(Span<T> destination)
    {
        if (Length > (nuint)destination.Length)
            return false;

        if (Length != 0)
            new ReadOnlySpan<T>(Pointer.Pointer, (int)Length).CopyTo(destination);

        return true;
    }

    /// <summary>
    /// Copies the elements of this pointer span into a new managed array.
    /// </summary>
    /// <returns>A new managed array containing a copy of the elements.</returns>
    /// <exception cref="OverflowException"><see cref="Length"/> exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T[] ToArray() => AsReadOnlySpan().ToArray();

    /// <summary>
    /// Returns a read-only reference to the first element (or a null reference if empty) for custom <see langword="fixed"/> statements.
    /// </summary>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly T GetPinnableReference() => ref *(Length == 0 ? null : Pointer.Pointer);

    /// <summary>
    /// Returns a zero-allocation read-only span enumerator over the elements of this pointer span.
    /// </summary>
    /// <exception cref="OverflowException"><see cref="Length"/> exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T>.Enumerator GetEnumerator() => AsReadOnlySpan().GetEnumerator();

    /// <summary>
    /// Determines whether this pointer span and <paramref name="other"/> refer to the exact same address and element length.
    /// </summary>
    /// <param name="other">The pointer span to compare with this instance.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtrSpan<T> other) => Pointer == other.Pointer && Length == other.Length;

    /// <summary>
    /// Determines whether this pointer span and <paramref name="other"/> refer to the exact same address and element length.
    /// </summary>
    /// <param name="other">The mutable pointer span to compare with this instance.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(PtrSpan<T> other) => Pointer == other.Pointer && Length == other.Length;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is ReadOnlyPtrSpan<T> other && Equals(other)) ||
        (obj is PtrSpan<T> mutOther && Equals(mutOther));

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => HashCode.Combine(Pointer, Length);

    /// <summary>
    /// Formats the pointer span as <c>0x{Address:X}[{Length}]</c>.
    /// </summary>
    public override string ToString() => $"{Pointer}[{Length}]";

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtrSpan{T}"/> instances refer to the same address and length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtrSpan<T> left, ReadOnlyPtrSpan<T> right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtrSpan{T}"/> instances differ in address or length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtrSpan<T> left, ReadOnlyPtrSpan<T> right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtrSpan{T}"/> and a <see cref="PtrSpan{T}"/> refer to the same address and length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtrSpan<T> left, PtrSpan<T> right) => left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtrSpan{T}"/> and a <see cref="PtrSpan{T}"/> differ in address or length.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtrSpan<T> left, PtrSpan<T> right) => !left.Equals(right);

    [DoesNotReturn]
    private static void ThrowNullPointerNonZeroLength() =>
        throw new ArgumentNullException("pointer", "Pointer cannot be null when span length is greater than zero.");

    [DoesNotReturn]
    private static void ThrowIndexOutOfRange() =>
        throw new IndexOutOfRangeException("Index was outside the bounds of the pointer span.");

    [DoesNotReturn]
    private static void ThrowArgumentOutOfRange() =>
        throw new ArgumentOutOfRangeException("start", "Specified range was outside the bounds of the pointer span.");

    [DoesNotReturn]
    private static void ThrowDestinationTooShort() =>
        throw new ArgumentException("Destination span is shorter than the source pointer span.", "destination");
}
