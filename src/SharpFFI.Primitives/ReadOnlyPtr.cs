using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives;

/// <summary>
/// Represents a non-owning, blittable read-only typed pointer (<c>const T*</c>) usable in generic types, spans, and safe code.
/// </summary>
/// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): T* Value</c> (C / C++ ABI equivalent: <c>const T*</c>).
/// If pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct ReadOnlyPtr<T> :
    IEquatable<ReadOnlyPtr<T>>,
    IEquatable<Ptr<T>>,
    IComparable<ReadOnlyPtr<T>>,
    IComparable<Ptr<T>>,
    IComparable,
    IComparisonOperators<ReadOnlyPtr<T>, ReadOnlyPtr<T>, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
    where T : unmanaged
{
    /// <summary>
    /// The underlying raw typed pointer.
    /// </summary>
    public readonly T* Pointer;

    /// <summary>
    /// Gets a <see cref="ReadOnlyPtr{T}"/> whose underlying address is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public static ReadOnlyPtr<T> Null => default;

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> from a raw typed pointer.
    /// </summary>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer(T* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> from an untyped <c>const void*</c> pointer.
    /// </summary>
    /// <param name="pointer">The untyped pointer to reinterpret as <c>const T*</c>.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer(void* pointer) => new((T*)pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> from a signed native integer address.
    /// </summary>
    /// <param name="address">The native memory address.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer(nint address) => new(unchecked((T*)address));

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> from an unsigned native integer address.
    /// </summary>
    /// <param name="address">The unsigned native memory address.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer(nuint address) => new((T*)address);

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtr{T}"/> wrapping the specified raw pointer.
    /// </summary>
    /// <param name="pointer">The raw pointer to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr(T* pointer) => Pointer = pointer;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer is null;
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified 32-bit integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The element offset from <see cref="Pointer"/>.</param>
    public ref readonly T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified signed native integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The signed element offset from <see cref="Pointer"/>.</param>
    public ref readonly T this[nint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified unsigned native integer offset from <see cref="Pointer"/>.
    /// </summary>
    /// <param name="index">The unsigned element offset from <see cref="Pointer"/>.</param>
    public ref readonly T this[nuint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Pointer is not null);
            return ref Pointer[index];
        }
    }

    /// <summary>
    /// Dereferences the pointer and returns a read-only reference to the value at <see cref="Pointer"/>.
    /// </summary>
    /// <returns>A read-only reference to <c>*Value</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly T AsRef()
    {
        Debug.Assert(Pointer is not null);
        return ref *Pointer;
    }

    /// <summary>
    /// Reinterprets this pointer as a read-only <see cref="ReadOnlyPtr{TOther}"/> to a different unmanaged type.
    /// </summary>
    /// <typeparam name="TOther">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="ReadOnlyPtr{TOther}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<TOther> Cast<TOther>() where TOther : unmanaged => new((TOther*)Pointer);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr{T}"/> offset by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> AddByteOffset(nint byteOffset) => new((T*)((byte*)Pointer + byteOffset));

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr{T}"/> offset backward by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> SubtractByteOffset(nint byteOffset) => new((T*)((byte*)Pointer - byteOffset));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int length) => new(Pointer, length);

    /// <summary>
    /// Scans from <see cref="Pointer"/> up to the first zero-initialized (<see langword="default"/>) sentinel element and returns a <see cref="ReadOnlySpan{T}"/> over the preceding elements (or <see cref="ReadOnlySpan{T}.Empty"/> if <see cref="IsNull"/>).
    /// </summary>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> excluding the terminating zero element.</returns>
    /// <exception cref="OverflowException">The number of elements before the terminator exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsNullTerminatedSpan() => new(Pointer, PtrHelper.GetNullTerminatedLength(Pointer));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Pointer"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(nuint length) => new(this, length);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr<T> other) => Pointer == other.Pointer;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The mutable pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr<T> other) => Pointer == other.Value;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is ReadOnlyPtr<T> other && Pointer == other.Pointer) ||
        (obj is Ptr<T> mutOther && Pointer == mutOther.Value);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Pointer).GetHashCode();

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr<T> other) => (Pointer > other.Pointer ? 1 : 0) - (Pointer < other.Pointer ? 1 : 0);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The mutable pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr<T> other) => (Pointer > other.Value ? 1 : 0) - (Pointer < other.Value ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        ReadOnlyPtr<T> other => CompareTo(other),
        Ptr<T> mutOther => CompareTo(mutOther),
        _ => throw new ArgumentException($"Object must be of type {nameof(ReadOnlyPtr<>)} or {nameof(Ptr<>)}", nameof(obj))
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
    public static bool operator !(ReadOnlyPtr<T> value) => value.Pointer is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(ReadOnlyPtr<T> value) => value.Pointer is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(ReadOnlyPtr<T> value) => value.Pointer is null;

    /// <summary>
    /// Advances the pointer by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator ++(ReadOnlyPtr<T> pointer) => new(pointer.Pointer + 1);

    /// <summary>
    /// Moves the pointer backward by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator --(ReadOnlyPtr<T> pointer) => new(pointer.Pointer - 1);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, int offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, nint offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, nuint offset) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(int offset, ReadOnlyPtr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(nint offset, ReadOnlyPtr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(nuint offset, ReadOnlyPtr<T> pointer) => new(pointer.Pointer + offset);

    /// <summary>
    /// Moves the pointer backward by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, int offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Moves the pointer backward by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, nint offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Moves the pointer backward by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, nuint offset) => new(pointer.Pointer - offset);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between two read-only pointers of type <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => (nint)(left.Pointer - right.Pointer);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(ReadOnlyPtr<T> left, Ptr<T> right) => (nint)(left.Pointer - right.Value);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr{T}"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer == right.Pointer;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr{T}"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer == right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a raw <c>T*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, T* right) => left.Pointer == right;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a raw <c>T*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, T* right) => left.Pointer != right;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="ReadOnlyPtr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(T* left, ReadOnlyPtr<T> right) => left == right.Pointer;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="ReadOnlyPtr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(T* left, ReadOnlyPtr<T> right) => left != right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer < right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer > right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer <= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Pointer >= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Pointer >= right.Value;

    /// <summary>
    /// Implicitly widens a <see cref="ReadOnlyPtr{T}"/> to an untyped <see cref="ReadOnlyPtr"/> (<c>const T*</c> to <c>const void*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(ReadOnlyPtr<T> pointer) => new(pointer.Pointer);

    /// <summary>
    /// Implicitly wraps a raw <c>T*</c> pointer in a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr<T>(T* pointer) => new(pointer);

    /// <summary>
    /// Explicitly reinterprets an untyped <see cref="ReadOnlyPtr"/> as a typed <see cref="ReadOnlyPtr{T}"/> (<c>const void*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(ReadOnlyPtr pointer) => new((T*)pointer.Pointer);

    /// <summary>
    /// Explicitly reinterprets an untyped <see cref="Ptr"/> as a typed <see cref="ReadOnlyPtr{T}"/> (<c>void*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(Ptr pointer) => new((T*)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr{T}"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(ReadOnlyPtr<T> pointer) => unchecked((nint)pointer.Pointer);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr{T}"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(ReadOnlyPtr<T> pointer) => (nuint)pointer.Pointer;
}

/// <summary>
/// Represents a non-owning, blittable untyped read-only pointer (<c>const void*</c>) usable in generic types, spans, FFI structs, and safe code.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): void* Pointer</c> (C / C++ ABI equivalent: <c>const void*</c>).
/// If pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct ReadOnlyPtr :
    IEquatable<ReadOnlyPtr>,
    IEquatable<Ptr>,
    IComparable<ReadOnlyPtr>,
    IComparable<Ptr>,
    IComparable,
    IComparisonOperators<ReadOnlyPtr, ReadOnlyPtr, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The underlying raw untyped pointer.
    /// </summary>
    public readonly void* Pointer;

    /// <summary>
    /// Gets a <see cref="ReadOnlyPtr"/> whose underlying address is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public static ReadOnlyPtr Null => default;

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr"/> from a raw untyped <c>const void*</c> pointer.
    /// </summary>
    /// <param name="pointer">The untyped pointer to wrap.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromPointer(void* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr"/> from a signed native integer address.
    /// </summary>
    /// <param name="address">The native memory address.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromPointer(nint address) => new(unchecked((void*)address));

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr"/> from an unsigned native integer address.
    /// </summary>
    /// <param name="address">The unsigned native memory address.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromPointer(nuint address) => new((void*)address);

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtr"/> wrapping the specified raw untyped pointer.
    /// </summary>
    /// <param name="pointer">The raw untyped pointer to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr(void* pointer) => Pointer = pointer;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Pointer is null;
    }

    /// <summary>
    /// Wraps a raw unmanaged typed pointer in a read-only <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer<T>(T* pointer) where T : unmanaged => new(pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is ReadOnlyPtr other && Pointer == other.Pointer) ||
        (obj is Ptr mutOther && Pointer == mutOther.Value);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Pointer).GetHashCode();

    /// <summary>
    /// Formats the pointer address as an uppercase hexadecimal string prefixed with <c>0x</c> (e.g., <c>0x7FF81234</c>, or <c>0x0</c> for <see cref="Null"/>).
    /// </summary>
    /// <returns>The hexadecimal string representation of the address.</returns>
    public override string ToString() => $"0x{(nuint)Pointer:X}";

    /// <summary>
    /// Reinterprets this untyped pointer as a read-only <see cref="ReadOnlyPtr{T}"/> to an unmanaged type.
    /// </summary>
    /// <typeparam name="T">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> Cast<T>() where T : unmanaged => new((T*)Pointer);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr"/> offset by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr AddByteOffset(nint byteOffset) => new((byte*)Pointer + byteOffset);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr"/> offset backward by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Pointer"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr SubtractByteOffset(nint byteOffset) => new((byte*)Pointer - byteOffset);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr other) => Pointer == other.Pointer;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr other) => Pointer == other.Value;

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr other) => ((nuint)Pointer).CompareTo((nuint)other.Pointer);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr other) => ((nuint)Pointer).CompareTo((nuint)other.Value);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        ReadOnlyPtr other => CompareTo(other),
        Ptr mutOther => CompareTo(mutOther),
        _ => throw new ArgumentException($"Object must be of type {nameof(ReadOnlyPtr)} or {nameof(Ptr)}", nameof(obj))
    };

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    public string ToString(string? format, IFormatProvider? formatProvider = null) =>
        string.IsNullOrEmpty(format) ? $"0x{(nuint)Pointer:X}" : ((nuint)Pointer).ToString(format, formatProvider);

    /// <summary>
    /// Attempts to format the pointer address into the destination UTF-16 character span without heap allocations.
    /// </summary>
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(ReadOnlyPtr value) => value.Pointer is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(ReadOnlyPtr value) => value.Pointer is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(ReadOnlyPtr value) => value.Pointer is null;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer == right.Pointer;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a <see cref="Ptr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, Ptr right) => left.Pointer == right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a <see cref="Ptr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, Ptr right) => left.Pointer != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a raw <c>void*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, void* right) => left.Pointer == right;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a raw <c>void*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, void* right) => left.Pointer != right;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="ReadOnlyPtr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(void* left, ReadOnlyPtr right) => left == right.Pointer;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="ReadOnlyPtr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(void* left, ReadOnlyPtr right) => left != right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer < right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer > right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer <= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Pointer >= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr left, Ptr right) => left.Pointer < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr left, Ptr right) => left.Pointer > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr left, Ptr right) => left.Pointer <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr left, Ptr right) => left.Pointer >= right.Value;

    /// <summary>
    /// Implicitly wraps a raw <c>const void*</c> pointer in a <see cref="ReadOnlyPtr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(void* pointer) => new(pointer);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(ReadOnlyPtr pointer) => unchecked((nint)pointer.Pointer);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(ReadOnlyPtr pointer) => (nuint)pointer.Pointer;

    /// <summary>
    /// Explicitly converts a signed native integer address to a <see cref="ReadOnlyPtr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr(nint address) => FromPointer(address);

    /// <summary>
    /// Explicitly converts an unsigned native integer address to a <see cref="ReadOnlyPtr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr(nuint address) => FromPointer(address);
}
