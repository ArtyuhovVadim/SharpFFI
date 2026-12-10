using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives;

/// <summary>
/// Represents a non-owning, blittable typed pointer (<c>T*</c>) usable in generic types, spans, and safe code.
/// </summary>
/// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): T* Value</c> (C / C++ ABI equivalent: <c>T*</c>).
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
    /// The underlying raw typed pointer.
    /// </summary>
    public readonly T* Value;

    /// <summary>
    /// Gets a <see cref="Ptr{T}"/> whose underlying address is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public static Ptr<T> Null => default;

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
    /// Creates a <see cref="Ptr{T}"/> from a signed native integer address.
    /// </summary>
    /// <param name="address">The native memory address.</param>
    /// <returns>A <see cref="Ptr{T}"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer(nint address) => new((T*)address);

    /// <summary>
    /// Creates a <see cref="Ptr{T}"/> from an unsigned native integer address.
    /// </summary>
    /// <param name="address">The unsigned native memory address.</param>
    /// <returns>A <see cref="Ptr{T}"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer(nuint address) => new((T*)address);

    /// <summary>
    /// Initializes a new <see cref="Ptr{T}"/> wrapping the specified raw value.
    /// </summary>
    /// <param name="value">The raw value to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr(T* value) => Value = value;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Value is null;
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified 32-bit integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The element offset from <see cref="Value"/>.</param>
    public ref T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified signed native integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The signed element offset from <see cref="Value"/>.</param>
    public ref T this[nint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <summary>
    /// Gets a mutable reference to the element at the specified unsigned native integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The unsigned element offset from <see cref="Value"/>.</param>
    public ref T this[nuint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <summary>
    /// Dereferences the pointer and returns a mutable reference to the value at <see cref="Value"/>.
    /// </summary>
    /// <returns>A mutable reference to <c>*Value</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref T AsRef()
    {
        Debug.Assert(Value is not null);
        return ref *Value;
    }

    /// <summary>
    /// Reinterprets this pointer as a mutable <see cref="Ptr{TOther}"/> to a different unmanaged type.
    /// </summary>
    /// <typeparam name="TOther">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="Ptr{TOther}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<TOther> Cast<TOther>() where TOther : unmanaged => new((TOther*)Value);

    /// <summary>
    /// Returns a new <see cref="Ptr{T}"/> offset by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Value"/>.</param>
    /// <returns>A <see cref="Ptr{T}"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> AddByteOffset(nint byteOffset) => new((T*)((byte*)Value + byteOffset));

    /// <summary>
    /// Returns a new <see cref="Ptr{T}"/> offset backward by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Value"/>.</param>
    /// <returns>A <see cref="Ptr{T}"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> SubtractByteOffset(nint byteOffset) => new((T*)((byte*)Value - byteOffset));

    /// <summary>
    /// Returns a read-only <see cref="ReadOnlyPtr{T}"/> over the same memory address.
    /// </summary>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to <see cref="Value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> AsReadOnly() => new(Value);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a mutable <see cref="Span{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A mutable <see cref="Span{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsSpan(int length) => new(Value, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int length) => new(Value, length);

    /// <summary>
    /// Scans from <see cref="Value"/> up to the first zero-initialized (<see langword="default"/>) sentinel element and returns a mutable <see cref="Span{T}"/> over the preceding elements (or <see cref="Span{T}.Empty"/> if <see cref="IsNull"/>).
    /// </summary>
    /// <returns>A mutable <see cref="Span{T}"/> excluding the terminating zero element.</returns>
    /// <exception cref="OverflowException">The number of elements before the terminator exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Span<T> AsNullTerminatedSpan() => new(Value, PtrHelper.GetNullTerminatedLength(Value));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(int length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable mutable <see cref="PtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="PtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PtrSpan<T> AsPtrSpan(nuint length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int length) => new(AsReadOnly(), length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(nuint length) => new(AsReadOnly(), length);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr<T> other) => Value == other.Value;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The read-only pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr<T> other) => Value == other.Pointer;

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is Ptr<T> other && Value == other.Value) ||
        (obj is ReadOnlyPtr<T> roOther && Value == roOther.Pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Value).GetHashCode();

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr<T> other) => (Value > other.Value ? 1 : 0) - (Value < other.Value ? 1 : 0);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The read-only pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr<T> other) => (Value > other.Pointer ? 1 : 0) - (Value < other.Pointer ? 1 : 0);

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
    public override string ToString() => $"0x{(nuint)Value:X}";

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    /// <param name="format">A standard or custom numeric format string forwarded to <see cref="nuint.ToString(string?, IFormatProvider?)"/>, or <see langword="null"/>/empty for default <c>0x...</c> formatting.</param>
    /// <param name="formatProvider">An optional format provider.</param>
    /// <returns>The formatted address string.</returns>
    public string ToString(string? format, IFormatProvider? formatProvider = null) =>
        string.IsNullOrEmpty(format) ? $"0x{(nuint)Value:X}" : ((nuint)Value).ToString(format, formatProvider);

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
            return ((nuint)Value).TryFormat(destination, out charsWritten, format, provider);

        if (destination.Length >= 3 && ((nuint)Value).TryFormat(destination[2..], out var hexChars, "X", provider))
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
            return ((nuint)Value).TryFormat(utf8Destination, out bytesWritten, format, provider);

        if (utf8Destination.Length >= 3 && ((nuint)Value).TryFormat(utf8Destination[2..], out var hexBytes, "X", provider))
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
    public static bool operator !(Ptr<T> value) => value.Value is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Ptr<T> value) => value.Value is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Ptr<T> value) => value.Value is null;

    /// <summary>
    /// Advances the pointer by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator ++(Ptr<T> pointer) => new(pointer.Value + 1);

    /// <summary>
    /// Moves the pointer backward by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator --(Ptr<T> pointer) => new(pointer.Value - 1);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, int offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, nint offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(Ptr<T> pointer, nuint offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(int offset, Ptr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(nint offset, Ptr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator +(nuint offset, Ptr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Moves the pointer backward by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, int offset) => new(pointer.Value - offset);

    /// <summary>
    /// Moves the pointer backward by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, nint offset) => new(pointer.Value - offset);

    /// <summary>
    /// Moves the pointer backward by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> operator -(Ptr<T> pointer, nuint offset) => new(pointer.Value - offset);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between two pointers of type <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(Ptr<T> left, Ptr<T> right) => (nint)(left.Value - right.Value);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(Ptr<T> left, ReadOnlyPtr<T> right) => (nint)(left.Value - right.Pointer);

    /// <summary>
    /// Determines whether two <see cref="Ptr{T}"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, Ptr<T> right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="Ptr{T}"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, Ptr<T> right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value == right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a <see cref="ReadOnlyPtr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a raw <c>T*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr<T> left, T* right) => left.Value == right;

    /// <summary>
    /// Determines whether a <see cref="Ptr{T}"/> and a raw <c>T*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr<T> left, T* right) => left.Value != right;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="Ptr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(T* left, Ptr<T> right) => left == right.Value;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="Ptr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(T* left, Ptr<T> right) => left != right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Ptr<T> left, Ptr<T> right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Ptr<T> left, Ptr<T> right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Ptr<T> left, Ptr<T> right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first pointer to compare.</param>
    /// <param name="right">The second pointer to compare.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Ptr<T> left, Ptr<T> right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value < right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value > right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value <= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Ptr<T> left, ReadOnlyPtr<T> right) => left.Value >= right.Pointer;

    /// <summary>
    /// Implicitly widens a mutable <see cref="Ptr{T}"/> to an untyped <see cref="Ptr"/> (<c>T*</c> to <c>void*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Ptr(Ptr<T> pointer) => new(pointer.Value);

    /// <summary>
    /// Implicitly widens a mutable <see cref="Ptr{T}"/> to an untyped <see cref="ReadOnlyPtr"/> (<c>T*</c> to <c>const void*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(Ptr<T> pointer) => new(pointer.Value);

    /// <summary>
    /// Implicitly widens a mutable <see cref="Ptr{T}"/> to a <see cref="ReadOnlyPtr{T}"/> (<c>T*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr<T>(Ptr<T> pointer) => new(pointer.Value);

    /// <summary>
    /// Implicitly wraps a raw <c>T*</c> pointer in a <see cref="Ptr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Ptr<T>(T* pointer) => new(pointer);

    /// <summary>
    /// Implicitly unwraps a <see cref="Ptr{T}"/> to its raw <c>T*</c> pointer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator T*(Ptr<T> pointer) => pointer.Value;

    /// <summary>
    /// Explicitly reinterprets an untyped <see cref="Ptr"/> as a typed <see cref="Ptr{T}"/> (<c>void*</c> to <c>T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Ptr<T>(Ptr pointer) => new((T*)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="Ptr{T}"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(Ptr<T> pointer) => unchecked((nint)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="Ptr{T}"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(Ptr<T> pointer) => (nuint)pointer.Value;
}

/// <summary>
/// Represents a non-owning, blittable untyped mutable pointer (<c>void*</c>) usable in generic types, spans, FFI structs, and safe code.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): void* Value</c> (C / C++ ABI equivalent: <c>void*</c>).
/// If pointing into the managed GC heap, the target object must remain pinned for the entire lifetime of this instance.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe struct Ptr :
    IEquatable<Ptr>,
    IEquatable<ReadOnlyPtr>,
    IComparable<Ptr>,
    IComparable<ReadOnlyPtr>,
    IComparable,
    IComparisonOperators<Ptr, Ptr, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable
{
    /// <summary>
    /// The underlying raw untyped pointer.
    /// </summary>
    public readonly void* Value;

    /// <summary>
    /// Gets a <see cref="Ptr"/> whose underlying address is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public static Ptr Null => default;

    /// <summary>
    /// Creates a <see cref="Ptr"/> from a raw untyped <c>void*</c> pointer.
    /// </summary>
    /// <param name="pointer">The untyped pointer to wrap.</param>
    /// <returns>A <see cref="Ptr"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr FromPointer(void* pointer) => new(pointer);

    /// <summary>
    /// Creates a <see cref="Ptr"/> from a signed native integer address.
    /// </summary>
    /// <param name="address">The native memory address.</param>
    /// <returns>A <see cref="Ptr"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr FromPointer(nint address) => new(unchecked((void*)address));

    /// <summary>
    /// Creates a <see cref="Ptr"/> from an unsigned native integer address.
    /// </summary>
    /// <param name="address">The unsigned native memory address.</param>
    /// <returns>A <see cref="Ptr"/> pointing to <paramref name="address"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr FromPointer(nuint address) => new((void*)address);

    /// <summary>
    /// Initializes a new <see cref="Ptr"/> wrapping the specified raw untyped pointer.
    /// </summary>
    /// <param name="value">The raw untyped pointer to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr(void* value) => Value = value;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Value is null;
    }

    /// <summary>
    /// Wraps a raw unmanaged typed pointer in a <see cref="Ptr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="Ptr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Ptr<T> FromPointer<T>(T* pointer) where T : unmanaged => new(pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) =>
        (obj is Ptr other && Value == other.Value) ||
        (obj is ReadOnlyPtr roOther && Value == roOther.Pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Value).GetHashCode();

    /// <summary>
    /// Formats the pointer address as an uppercase hexadecimal string prefixed with <c>0x</c> (e.g., <c>0x7FF81234</c>, or <c>0x0</c> for <see cref="Null"/>).
    /// </summary>
    /// <returns>The hexadecimal string representation of the address.</returns>
    public override string ToString() => $"0x{(nuint)Value:X}";

    /// <summary>
    /// Reinterprets this untyped pointer as a mutable <see cref="Ptr{T}"/> to an unmanaged type.
    /// </summary>
    /// <typeparam name="T">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="Ptr{T}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> Cast<T>() where T : unmanaged => new((T*)Value);

    /// <summary>
    /// Returns a new <see cref="Ptr"/> offset by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Value"/>.</param>
    /// <returns>A <see cref="Ptr"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr AddByteOffset(nint byteOffset) => new((byte*)Value + byteOffset);

    /// <summary>
    /// Returns a new <see cref="Ptr"/> offset backward by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Value"/>.</param>
    /// <returns>A <see cref="Ptr"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr SubtractByteOffset(nint byteOffset) => new((byte*)Value - byteOffset);

    /// <summary>
    /// Returns a read-only <see cref="ReadOnlyPtr"/> over the same memory address.
    /// </summary>
    /// <returns>A <see cref="ReadOnlyPtr"/> pointing to <see cref="Value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr AsReadOnly() => new(Value);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr other) => Value == other.Value;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr other) => Value == other.Pointer;

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr other) => ((nuint)Value).CompareTo((nuint)other.Value);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr other) => ((nuint)Value).CompareTo((nuint)other.Pointer);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        Ptr other => CompareTo(other),
        ReadOnlyPtr roOther => CompareTo(roOther),
        _ => throw new ArgumentException($"Object must be of type {nameof(Ptr)} or {nameof(ReadOnlyPtr)}", nameof(obj))
    };

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    public string ToString(string? format, IFormatProvider? formatProvider = null) =>
        string.IsNullOrEmpty(format) ? $"0x{(nuint)Value:X}" : ((nuint)Value).ToString(format, formatProvider);

    /// <summary>
    /// Attempts to format the pointer address into the destination UTF-16 character span without heap allocations.
    /// </summary>
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null)
    {
        if (!format.IsEmpty)
            return ((nuint)Value).TryFormat(destination, out charsWritten, format, provider);

        if (destination.Length >= 3 && ((nuint)Value).TryFormat(destination[2..], out var hexChars, "X", provider))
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
            return ((nuint)Value).TryFormat(utf8Destination, out bytesWritten, format, provider);

        if (utf8Destination.Length >= 3 && ((nuint)Value).TryFormat(utf8Destination[2..], out var hexBytes, "X", provider))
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
    public static bool operator !(Ptr value) => value.Value is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(Ptr value) => value.Value is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(Ptr value) => value.Value is null;

    /// <summary>
    /// Determines whether two <see cref="Ptr"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr left, Ptr right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="Ptr"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr left, Ptr right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="Ptr"/> and a <see cref="ReadOnlyPtr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr left, ReadOnlyPtr right) => left.Value == right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr"/> and a <see cref="ReadOnlyPtr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr left, ReadOnlyPtr right) => left.Value != right.Pointer;

    /// <summary>
    /// Determines whether a <see cref="Ptr"/> and a raw <c>void*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Ptr left, void* right) => left.Value == right;

    /// <summary>
    /// Determines whether a <see cref="Ptr"/> and a raw <c>void*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Ptr left, void* right) => left.Value != right;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="Ptr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(void* left, Ptr right) => left == right.Value;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="Ptr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(void* left, Ptr right) => left != right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Ptr left, Ptr right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Ptr left, Ptr right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Ptr left, Ptr right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Ptr left, Ptr right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Ptr left, ReadOnlyPtr right) => left.Value < right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Ptr left, ReadOnlyPtr right) => left.Value > right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Ptr left, ReadOnlyPtr right) => left.Value <= right.Pointer;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Ptr left, ReadOnlyPtr right) => left.Value >= right.Pointer;

    /// <summary>
    /// Implicitly widens a mutable <see cref="Ptr"/> to a <see cref="ReadOnlyPtr"/> (<c>void*</c> to <c>const void*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(Ptr pointer) => new(pointer.Value);

    /// <summary>
    /// Implicitly wraps a raw <c>void*</c> pointer in a <see cref="Ptr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator Ptr(void* pointer) => new(pointer);

    /// <summary>
    /// Implicitly unwraps a <see cref="Ptr"/> to its raw <c>void*</c> pointer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator void*(Ptr pointer) => pointer.Value;

    /// <summary>
    /// Explicitly converts a <see cref="Ptr"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(Ptr pointer) => unchecked((nint)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="Ptr"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(Ptr pointer) => (nuint)pointer.Value;

    /// <summary>
    /// Explicitly converts a signed native integer address to a <see cref="Ptr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Ptr(nint address) => FromPointer(address);

    /// <summary>
    /// Explicitly converts an unsigned native integer address to a <see cref="Ptr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator Ptr(nuint address) => FromPointer(address);
}
