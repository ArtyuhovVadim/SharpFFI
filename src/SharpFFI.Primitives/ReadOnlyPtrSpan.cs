using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives;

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
    IEquatable<PtrSpan<T>>,
    IEqualityOperators<ReadOnlyPtrSpan<T>, ReadOnlyPtrSpan<T>, bool>,
    IEqualityOperators<ReadOnlyPtrSpan<T>, PtrSpan<T>, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
    where T : unmanaged
{
    /// <summary>
    /// The starting read-only typed pointer of the span.
    /// </summary>
    public readonly ReadOnlyPtr<T> Pointer;

    /// <summary>
    /// The number of <typeparamref name="T"/> elements in the span (<c>size_t</c>).
    /// </summary>
    public readonly nuint Length;

    /// <summary>
    /// Gets an empty, null <see cref="ReadOnlyPtrSpan{T}"/> instance.
    /// </summary>
    public static ReadOnlyPtrSpan<T> Empty => default;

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal ReadOnlyPtrSpan(ReadOnlyPtr<T> pointer, nuint length, bool _)
    {
        Pointer = pointer;
        Length = length;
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

            return ref Pointer[(nuint)index];
        }
    }

    /// <summary>
    /// Gets a read-only bounds-checked reference to the element at <paramref name="index"/>.
    /// </summary>
    /// <param name="index">The zero-based signed native integer element index.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is negative or greater than or equal to <see cref="Length"/>.</exception>
    public ref readonly T this[nint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            if (index < 0 || (nuint)index >= Length)
                ThrowIndexOutOfRange();

            return ref Pointer[(nuint)index];
        }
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

            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Gets a read-only bounds-checked reference to the element at the specified <see cref="Index"/> (including from-end <c>^n</c> indexing across full <see cref="nuint"/> lengths).
    /// </summary>
    /// <param name="index">The element index from the start or end of the span.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves outside <c>[0..Length)</c>.</exception>
    public ref readonly T this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Pointer[index.GetCheckedOffset(Length)];
    }

    /// <summary>
    /// Forms a read-only sub-span over the specified <see cref="Range"/> (supporting <c>a..b</c> and from-end <c>^n</c> endpoints across full <see cref="nuint"/> lengths).
    /// </summary>
    /// <param name="range">The range of elements to slice.</param>
    /// <returns>A read-only sub-span covering <paramref name="range"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Length]</c> or its start exceeds its end.</exception>
    public ReadOnlyPtrSpan<T> this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var (offset, length) = range.GetCheckedOffsetAndLength(Length);
            return new ReadOnlyPtrSpan<T>(Pointer + offset, length, true);
        }
    }

    [DoesNotReturn]
    private static void ThrowNullPointerNonZeroLength() => throw new ArgumentNullException("pointer", "Pointer cannot be null when span length is greater than zero.");

    [DoesNotReturn]
    private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index was outside the bounds of the pointer span.");

    [DoesNotReturn]
    private static void ThrowStartOutOfRange() => throw new ArgumentOutOfRangeException("start", "Specified start index was outside the bounds of the pointer span.");

    [DoesNotReturn]
    private static void ThrowLengthOutOfRange() => throw new ArgumentOutOfRangeException("length", "Specified length was outside the bounds of the pointer span.");

    [DoesNotReturn]
    private static void ThrowDestinationTooShort() => throw new ArgumentException("Destination span is shorter than the source pointer span.", "destination");

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return (obj is ReadOnlyPtrSpan<T> other && Equals(other)) ||
               (obj is PtrSpan<T> mutOther && Equals(mutOther));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => HashCode.Combine(Pointer, Length);

    /// <summary>
    /// Formats the pointer span as <c>0x{Address:X}[{Length}]</c>.
    /// </summary>
    /// <returns>The formatted string representation of this pointer span.</returns>
    public override string ToString() => $"{Pointer}[{Length}]";

    /// <summary>
    /// Deconstructs this pointer span into its <see cref="Pointer"/> and <see cref="Length"/> components.
    /// </summary>
    /// <param name="pointer">When this method returns, contains <see cref="Pointer"/>.</param>
    /// <param name="length">When this method returns, contains <see cref="Length"/>.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Deconstruct(out ReadOnlyPtr<T> pointer, out nuint length)
    {
        pointer = Pointer;
        length = Length;
    }

    /// <summary>
    /// Projects this pointer span as a stack-only <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over the elements.</returns>
    /// <exception cref="OverflowException"><see cref="Length"/> exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan() => Pointer.AsReadOnlySpan(checked((int)Length));

    /// <summary>
    /// Reinterprets this pointer span as a read-only raw byte <see cref="ReadOnlyPtrSpan{T}"/> of length <see cref="ByteLength"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<byte> AsReadOnlyBytes() => new(Pointer.Cast<byte>(), ByteLength, true);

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
            ThrowStartOutOfRange();

        return new ReadOnlyPtrSpan<T>(Pointer + (nuint)start, Length - (nuint)start, true);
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
        if (start < 0 || (nuint)start > Length)
            ThrowStartOutOfRange();

        if (length < 0 || (nuint)length > Length - (nuint)start)
            ThrowLengthOutOfRange();

        return new ReadOnlyPtrSpan<T>(Pointer + (nuint)start, (nuint)length, true);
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
            ThrowStartOutOfRange();

        return new ReadOnlyPtrSpan<T>(Pointer + start, Length - start, true);
    }

    /// <summary>
    /// Forms a slice of <paramref name="length"/> elements starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting element index.</param>
    /// <param name="length">The number of elements in the sub-span.</param>
    /// <returns>A sub-span covering <c>[start .. start + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="start"/> or <c>start + length</c> exceeds <see cref="Length"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> Slice(nuint start, nuint length)
    {
        if (start > Length)
            ThrowStartOutOfRange();

        if (length > Length - start)
            ThrowLengthOutOfRange();

        return new ReadOnlyPtrSpan<T>(Pointer + start, length, true);
    }

    /// <summary>
    /// Copies the contents of this pointer span into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Length"/>.</exception>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(Span<T> destination)
    {
        if (Length > (nuint)destination.Length)
            ThrowDestinationTooShort();

        if (Length != 0)
            Pointer.AsReadOnlySpan((int)Length).CopyTo(destination);
    }

    /// <summary>
    /// Copies the contents of this pointer span into <paramref name="destination"/> (handling overlapping ranges safely across full <see cref="nuint"/> lengths).
    /// </summary>
    /// <param name="destination">The destination pointer span.</param>
    /// <exception cref="ArgumentException"><paramref name="destination"/> is shorter than <see cref="Length"/>.</exception>
    /// <exception cref="OverflowException"><see cref="ByteLength"/> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(PtrSpan<T> destination)
    {
        if (Length > destination.Length)
            ThrowDestinationTooShort();

        if (Length != 0)
        {
            var byteCount = ByteLength;
            Buffer.MemoryCopy(Pointer.Value, destination.Pointer.Value, byteCount, byteCount);
        }
    }

    /// <summary>
    /// Attempts to copy the contents of this pointer span into <paramref name="destination"/>.
    /// </summary>
    /// <param name="destination">The destination span.</param>
    /// <returns><see langword="true"/> if copying succeeded; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Length"/>.</returns>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(Span<T> destination)
    {
        if (Length > (nuint)destination.Length)
            return false;

        if (Length != 0)
            Pointer.AsReadOnlySpan((int)Length).CopyTo(destination);

        return true;
    }

    /// <summary>
    /// Attempts to copy the contents of this pointer span into <paramref name="destination"/> (handling overlapping ranges safely across full <see cref="nuint"/> lengths).
    /// </summary>
    /// <param name="destination">The destination pointer span.</param>
    /// <returns><see langword="true"/> if copying succeeded; <see langword="false"/> if <paramref name="destination"/> is shorter than <see cref="Length"/>.</returns>
    /// <exception cref="OverflowException"><see cref="ByteLength"/> overflows <see cref="nuint"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(PtrSpan<T> destination)
    {
        if (Length > destination.Length)
            return false;

        if (Length != 0)
        {
            var byteCount = ByteLength;
            Buffer.MemoryCopy(Pointer.Value, destination.Pointer.Value, byteCount, byteCount);
        }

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
    public ref readonly T GetPinnableReference()
    {
        if (Length == 0)
            return ref Unsafe.NullRef<T>();

        return ref Pointer.AsRef();
    }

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

    /// <summary>
    /// Formats this pointer span as <c>{Address}[{Length}]</c> using the specified address format specifier (or <c>0x{Address:X}[{Length}]</c> when <paramref name="format"/> is empty).
    /// </summary>
    /// <param name="format">An optional numeric format string applied to the pointer address, or <see langword="null"/>/empty for default <c>0x...</c> formatting.</param>
    /// <param name="formatProvider">An optional format provider.</param>
    /// <returns>The formatted representation of this pointer span.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToString(string? format, IFormatProvider? formatProvider = null) => PtrHelper.FormatSpan((nuint)Pointer.Value, Length, format, formatProvider);

    /// <summary>
    /// Attempts to format this pointer span as <c>{Address}[{Length}]</c> into the destination UTF-16 character span without heap allocations.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written.</param>
    /// <param name="format">An optional numeric format specifier for the address, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormatSpan((nuint)Pointer.Value, Length, destination, out charsWritten, format, provider);

    /// <summary>
    /// Attempts to format this pointer span as <c>{Address}[{Length}]</c> directly into the destination UTF-8 byte span without heap allocations.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written.</param>
    /// <param name="format">An optional numeric format specifier for the address, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormatSpan((nuint)Pointer.Value, Length, utf8Destination, out bytesWritten, format, provider);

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
}

/// <summary>
/// Provides factory methods with generic type inference for creating <see cref="ReadOnlyPtrSpan{T}"/> instances.
/// </summary>
public static class ReadOnlyPtrSpan
{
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
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at mutable <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting mutable typed pointer.</param>
    /// <param name="length">The non-negative number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(Ptr<T> pointer, int length) where T : unmanaged => new(pointer, length);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtrSpan{T}"/> over <paramref name="length"/> elements starting at mutable <paramref name="pointer"/>.
    /// </summary>
    /// <typeparam name="T">The unmanaged element type.</typeparam>
    /// <param name="pointer">The starting mutable typed pointer.</param>
    /// <param name="length">The number of elements in the span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[pointer .. pointer + length)</c>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null while <paramref name="length"/> is non-zero.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtrSpan<T> Create<T>(Ptr<T> pointer, nuint length) where T : unmanaged => new(pointer, length);
}
