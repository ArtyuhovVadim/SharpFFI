using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides factory methods with generic type inference for creating <see cref="Ptr{T}"/> instances.
/// </summary>
public static unsafe class Ptr
{
    /// <summary>
    /// Wraps a raw unmanaged pointer in a typed <see cref="Ptr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="Ptr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer<T>(T* pointer) where T : unmanaged => new(pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static int GetNullTerminatedLength<T>(T* pointer) where T : unmanaged
    {
        if (pointer is null)
            return 0;

        if (sizeof(T) == sizeof(byte))
            return MemoryMarshal.CreateReadOnlySpanFromNullTerminated((byte*)pointer).Length;

        if (sizeof(T) == sizeof(char))
            return MemoryMarshal.CreateReadOnlySpanFromNullTerminated((char*)pointer).Length;

        nuint count = 0;
        if (sizeof(T) == sizeof(uint))
        {
            var p = (uint*)pointer;
            while (p[count] != 0)
                count++;
        }
        else if (sizeof(T) == sizeof(ulong))
        {
            var p = (ulong*)pointer;
            while (p[count] != 0)
                count++;
        }
        else
        {
            while (!IsZero(in pointer[count]))
                count++;
        }

        return checked((int)count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsZero<T>(in T value) where T : unmanaged
    {
        if (sizeof(T) == 16)
            return Unsafe.As<T, UInt128>(ref Unsafe.AsRef(in value)) == default;

        return !MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<T, byte>(ref Unsafe.AsRef(in value)), sizeof(T)).ContainsAnyExcept((byte)0);
    }
}

/// <summary>
/// Represents a non-owning, blittable typed pointer (<c>T*</c>) usable in generic types, spans, and safe code.
/// </summary>
/// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): T* Pointer</c> (C / C++ ABI equivalent: <c>T*</c>).
/// If pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct Ptr<T> :
    IEquatable<Ptr<T>>,
    IEquatable<ReadOnlyPtr<T>>,
    IComparable<Ptr<T>>,
    IComparable<ReadOnlyPtr<T>>,
    IComparable,
    IComparisonOperators<Ptr<T>, Ptr<T>, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
    where T : unmanaged
{
    /// <summary>
    /// Gets a <see cref="Ptr{T}"/> whose underlying address is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public static Ptr<T> Null => default;

    /// <summary>
    /// The underlying raw typed pointer.
    /// </summary>
    public readonly T* Pointer;

    /// <summary>
    /// Initializes a new <see cref="Ptr{T}"/> wrapping the specified raw pointer.
    /// </summary>
    /// <param name="pointer">The raw pointer to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr(T* pointer) => Pointer = pointer;

    /// <summary>
    /// Creates a <see cref="Ptr{T}"/> from a raw typed pointer.
    /// </summary>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="Ptr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer(T* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="Ptr{T}"/> from an untyped <c>void*</c> pointer.
    /// </summary>
    /// <param name="pointer">The untyped pointer to reinterpret as <c>T*</c>.</param>
    /// <returns>A <see cref="Ptr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer(void* pointer) => new((T*)pointer);

    /// <summary>
    /// Creates a <see cref="Ptr{T}"/> from a native integer address.
    /// </summary>
    /// <param name="address">The native memory address.</param>
    /// <returns>A <see cref="Ptr{T}"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer(nint address) => new((T*)address);

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer is null;
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified 32-bit integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The element offset from <see cref="Pointer"/>.</param>
    public ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified signed native integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The signed element offset from <see cref="Pointer"/>.</param>
    public ref T this[nint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified unsigned native integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The unsigned element offset from <see cref="Pointer"/>.</param>
    public ref T this[nuint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Dereferences the pointer and returns a mutable reference to the value at <see cref="Pointer"/>.
    /// </summary>
    /// <returns>A mutable reference to <c>*Pointer</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref T AsRef()
    {
        Debug.Assert(Pointer is not null);
        return ref *Pointer;
    }

    /// <summary>
    /// Reinterprets this pointer as a mutable <see cref="Ptr{TOther}"/> to a different unmanaged type.
    /// </summary>
    /// <typeparam name="TOther">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="Ptr{TOther}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<TOther> Cast<TOther>() where TOther : unmanaged => new((TOther*)Pointer);

    /// <summary>
    /// Returns a new <see cref="Ptr{T}"/> offset by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="Ptr{T}"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> AddByteOffset(nint byteOffset) => new((T*)((byte*)Pointer + byteOffset));

    /// <summary>
    /// Returns a new <see cref="Ptr{T}"/> offset backward by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="Ptr{T}"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> SubtractByteOffset(nint byteOffset) => new((T*)((byte*)Pointer - byteOffset));

    /// <summary>
    /// Returns a read-only <see cref="ReadOnlyPtr{T}"/> over the same memory address.
    /// </summary>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to <see cref="Pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> AsReadOnly() => new(Pointer);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a mutable <see cref="Span{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan(int length) => new(Pointer, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int length) => new(Pointer, length);

    /// <summary>
    /// Scans from <see cref="Pointer"/> up to the first zero-initialized (<see langword="default"/>) sentinel element and returns a mutable <see cref="Span{T}"/> over the preceding elements (or <see cref="Span{T}.Empty"/> if <see cref="IsNull"/>).
    /// </summary>
    /// <returns>A mutable <see cref="Span{T}"/> excluding the terminating zero element.</returns>
    /// <exception cref="OverflowException">The number of elements before the terminator exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsNullTerminatedSpan() => new(Pointer, Ptr.GetNullTerminatedLength(Pointer));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(int length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(nuint length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int length) => new(AsReadOnly(), length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Pointer .. Pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(nuint length) => new(AsReadOnly(), length);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr<T> other) => Pointer == other.Pointer;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The read-only pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr<T> other) => Pointer == other.Pointer;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is Ptr<T> other && Pointer == other.Pointer) ||
        (obj is ReadOnlyPtr<T> roOther && Pointer == roOther.Pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Pointer).GetHashCode();

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr<T> other) => (Pointer > other.Pointer ? 1 : 0) - (Pointer < other.Pointer ? 1 : 0);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The read-only pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr<T> other) => (Pointer > other.Pointer ? 1 : 0) - (Pointer < other.Pointer ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        Ptr<T> other => CompareTo(other),
        ReadOnlyPtr<T> roOther => CompareTo(roOther),
        _ => throw new ArgumentException($"Object must be of type {nameof(Ptr<>)} or {nameof(ReadOnlyPtr<>)}", nameof(obj))
    };

    /// <summary>
    /// Formats the pointer address as an uppercase hexadecimal string prefixed with <c>0x</c> (e.g., <c>0x7FF81234</c>, or <c>0x0</c> for <see cref="Null"/>).
    /// </summary>
    /// <returns>The hexadecimal string representation of the address.</returns>
    public override string ToString() => $"0x{(nuint)Pointer:X}";

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    /// <param name="format">A standard or custom numeric format string forwarded to <see cref="nuint.ToString(string?, IFormatProvider?)"/>, or <see langword="null"/>/empty for default <c>0x...</c> formatting.</param>
    /// <param name="formatProvider">An optional format provider.</param>
    /// <returns>The formatted address string.</returns>
    public string ToString(string? format, IFormatProvider? formatProvider = null) =>
        string.IsNullOrEmpty(format) ? $"0x{(nuint)Pointer:X}" : ((nuint)Pointer).ToString(format, formatProvider);

    /// <summary>
    /// Attempts to format the pointer address into the destination UTF-16 character span without heap allocations.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written.</param>
    /// <param name="format">An optional numeric format specifier, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
    {
        if (!format.IsEmpty)
            return ((nuint)Pointer).TryFormat(destination, out charsWritten, format, provider);

        if (destination.Length >= 3 && ((nuint)Pointer).TryFormat(destination[2..], out var hexChars, "X", provider))
        {
            destination[0] = '0';
            destination[1] = 'x';
            charsWritten = hexChars + 2;
            return true;
        }

        charsWritten = 0;
        return false;
    }

    /// <summary>
    /// Attempts to format the pointer address directly into the destination UTF-8 byte span without heap allocations.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written.</param>
    /// <param name="format">An optional numeric format specifier, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
    {
        if (!format.IsEmpty)
            return ((nuint)Pointer).TryFormat(utf8Destination, out bytesWritten, format, provider);

        if (utf8Destination.Length >= 3 && ((nuint)Pointer).TryFormat(utf8Destination[2..], out var hexBytes, "X", provider))
        {
            utf8Destination[0] = (byte)'0';
            utf8Destination[1] = (byte)'x';
            bytesWritten = hexBytes + 2;
            return true;
        }

        bytesWritten = 0;
        return false;
    }

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(Ptr<T> value) => value.Pointer is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Ptr<T> value) => value.Pointer is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Ptr<T> value) => value.Pointer is null;

    /// <summary>
    /// Advances the pointer by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator ++(Ptr<T> pointer) => new(pointer.Pointer + 1);

    /// <summary>
    /// Moves the pointer backward by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator --(Ptr<T> pointer) => new(pointer.Pointer - 1);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, int offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, nint offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, nuint offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(int offset, Ptr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(nint offset, Ptr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(nuint offset, Ptr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Moves the pointer backward by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, int offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Moves the pointer backward by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, nint offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Moves the pointer backward by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, nuint offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between two pointers of type <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(Ptr<T> left, Ptr<T> right) => (nint)(left.Pointer - right.Pointer);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(Ptr<T> left, ReadOnlyPtr<T> right) => (nint)(left.Pointer - right.Pointer);

    /// <summary>
    /// Determines whether two <see cref="Ptr{T}"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, Ptr<T> right) => left.Pointer == right.Pointer;

    /// <summary>
    /// Determines whether two <see cref="Ptr{T}"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, Ptr<T> right) => left.Pointer != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, ReadOnlyPtr<T> right) => left.Pointer == right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, ReadOnlyPtr<T> right) => left.Pointer != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a raw <c>T*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, T* right) => left.Pointer == right;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a raw <c>T*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, T* right) => left.Pointer != right;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="Ptr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(T* left, Ptr<T> right) => left == right.Pointer;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="Ptr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(T* left, Ptr<T> right) => left != right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Ptr<T> left, Ptr<T> right) => left.Pointer < right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Ptr<T> left, Ptr<T> right) => left.Pointer > right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Ptr<T> left, Ptr<T> right) => left.Pointer <= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Ptr<T> left, Ptr<T> right) => left.Pointer >= right.Pointer;

    /// <summary>
    /// Implicitly widens a mutable <see cref="Ptr{T}"/> to a <see cref="ReadOnlyPtr{T}"/> (<c>T*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr<T>(Ptr<T> pointer) => new(pointer.Pointer);

    /// <summary>
    /// Implicitly wraps a raw <c>T*</c> pointer in a <see cref="Ptr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Ptr<T>(T* pointer) => new(pointer);

    /// <summary>
    /// Implicitly unwraps a <see cref="Ptr{T}"/> to its raw <c>T*</c> pointer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator T*(Ptr<T> pointer) => pointer.Pointer;

    /// <summary>
    /// Explicitly converts a <see cref="Ptr{T}"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(Ptr<T> pointer) => (nint)pointer.Pointer;

    /// <summary>
    /// Explicitly converts a <see cref="Ptr{T}"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(Ptr<T> pointer) => (nuint)pointer.Pointer;
}
