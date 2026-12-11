using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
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
    public readonly T* Value;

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
    /// Creates a <see cref="ReadOnlyPtr{T}"/> pointing to the first element of a pinned array handle (or <see cref="Null"/> if the handle target is <see langword="null"/>).
    /// </summary>
    /// <param name="handle">An allocated <see cref="PinnedGCHandle{T}"/> pinning a <typeparamref name="T"/> array. The handle must remain alive for as long as the returned pointer is used.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> to element <c>0</c> of the pinned array.</returns>
    /// <exception cref="NullReferenceException"><paramref name="handle"/> is not initialized or is already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPinnedArray(PinnedGCHandle<T[]> handle) => new(handle.GetAddressOfArrayData());

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> reinterpreting the raw object payload of a pinned object handle (such as a boxed <typeparamref name="T"/> struct or sequential blittable class).
    /// </summary>
    /// <typeparam name="TObject">The pinned reference type.</typeparam>
    /// <param name="handle">An allocated <see cref="PinnedGCHandle{T}"/> pinning the target object. The handle must remain alive for as long as the returned pointer is used.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to the first instance field of the pinned object (or <see cref="Null"/> if the handle target is <see langword="null"/>).</returns>
    /// <exception cref="NullReferenceException"><paramref name="handle"/> is not initialized or is already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPinnedObjectData<TObject>(PinnedGCHandle<TObject> handle) where TObject : class => new((T*)handle.GetAddressOfObjectData());

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtr{T}"/> wrapping the specified raw value.
    /// </summary>
    /// <param name="value">The raw value to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr(T* value) => Value = value;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Value is null;
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified 32-bit integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The element offset from <see cref="Value"/>.</param>
    public ref readonly T this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified signed native integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The signed element offset from <see cref="Value"/>.</param>
    public ref readonly T this[nint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <summary>
    /// Gets a read-only reference to the element at the specified unsigned native integer offset from <see cref="Value"/>.
    /// </summary>
    /// <param name="index">The unsigned element offset from <see cref="Value"/>.</param>
    public ref readonly T this[nuint index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            Debug.Assert(Value is not null);
            return ref Value[index];
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return (obj is ReadOnlyPtr<T> other && Value == other.Value) ||
               (obj is Ptr<T> mutOther && Value == mutOther.Value);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Value).GetHashCode();

    /// <summary>
    /// Formats the pointer address as an uppercase hexadecimal string prefixed with <c>0x</c> (e.g., <c>0x7FF81234</c>, or <c>0x0</c> for <see cref="Null"/>).
    /// </summary>
    /// <returns>The hexadecimal string representation of the address.</returns>
    public override string ToString() => $"0x{(nuint)Value:X}";

    /// <summary>
    /// Dereferences the pointer and returns a read-only reference to the value at <see cref="Value"/>.
    /// </summary>
    /// <returns>A read-only reference to <c>*Value</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly T AsRef()
    {
        Debug.Assert(Value is not null);
        return ref *Value;
    }

    /// <summary>
    /// Reinterprets this pointer as a read-only <see cref="ReadOnlyPtr{TOther}"/> to a different unmanaged type.
    /// </summary>
    /// <typeparam name="TOther">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="ReadOnlyPtr{TOther}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<TOther> Cast<TOther>() where TOther : unmanaged => new((TOther*)Value);

    /// <summary>
    /// Explicitly strips read-only qualification (<c>const_cast</c>) and returns a mutable <see cref="Ptr{T}"/> to the same memory address.
    /// </summary>
    /// <remarks>
    /// Intended for interoperating with legacy C APIs whose parameters omit <c>const</c> despite not mutating the target memory. Mutating genuinely read-only memory (such as string literals in <c>.rdata</c>) causes undefined behavior.
    /// </remarks>
    /// <returns>A mutable <see cref="Ptr{T}"/> pointing to <see cref="Value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr<T> DangerousAsMutable() => new(Value);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr{T}"/> offset by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Value"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> AddByteOffset(nint byteOffset) => new((T*)((byte*)Value + byteOffset));

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr{T}"/> offset backward by <paramref name="byteOffset"/> raw bytes (rather than <c>sizeof(T)</c> elements).
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Value"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> SubtractByteOffset(nint byteOffset) => new((T*)((byte*)Value - byteOffset));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a <see cref="ReadOnlySpan{T}"/>.
    /// </summary>
    /// <param name="length">The number of <typeparamref name="T"/> elements in the span.</param>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsReadOnlySpan(int length) => new(Value, length);

    /// <summary>
    /// Scans from <see cref="Value"/> up to the first zero-initialized (<see langword="default"/>) sentinel element and returns a <see cref="ReadOnlySpan{T}"/> over the preceding elements (or <see cref="ReadOnlySpan{T}.Empty"/> if <see cref="IsNull"/>).
    /// </summary>
    /// <returns>A <see cref="ReadOnlySpan{T}"/> excluding the terminating zero element.</returns>
    /// <exception cref="ArgumentException">The number of elements before the terminator exceeds <see cref="int.MaxValue"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<T> AsNullTerminatedSpan() => new(Value, PtrHelper.GetNullTerminatedLength(Value));

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
    /// </summary>
    /// <param name="length">The non-negative number of <typeparamref name="T"/> elements in the pointer span.</param>
    /// <returns>A <see cref="ReadOnlyPtrSpan{T}"/> over <c>[Value .. Value + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<T> AsReadOnlyPtrSpan(int length) => new(this, length);

    /// <summary>
    /// Projects <paramref name="length"/> contiguous elements starting at <see cref="Value"/> as a blittable <see cref="ReadOnlyPtrSpan{T}"/>.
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
    public bool Equals(ReadOnlyPtr<T> other) => Value == other.Value;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    /// <param name="other">The mutable pointer to compare with this instance.</param>
    /// <returns><see langword="true"/> if both pointers hold the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr<T> other) => Value == other.Value;

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr<T> other) => (Value > other.Value ? 1 : 0) - (Value < other.Value ? 1 : 0);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The mutable pointer to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the memory addresses.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr<T> other) => (Value > other.Value ? 1 : 0) - (Value < other.Value ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        return obj switch
        {
            null => 1,
            ReadOnlyPtr<T> other => CompareTo(other),
            Ptr<T> mutOther => CompareTo(mutOther),
            _ => throw new ArgumentException($"Object must be of type {nameof(ReadOnlyPtr<>)} or {nameof(Ptr<>)}", nameof(obj))
        };
    }

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    /// <param name="format">A standard or custom numeric format string forwarded to <see cref="nuint.ToString(string?, IFormatProvider?)"/>, or <see langword="null"/>/empty for default <c>0x...</c> formatting.</param>
    /// <param name="formatProvider">An optional format provider.</param>
    /// <returns>The formatted address string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToString(string? format, IFormatProvider? formatProvider = null) => PtrHelper.Format((nuint)Value, format, formatProvider);

    /// <summary>
    /// Attempts to format the pointer address into the destination UTF-16 character span without heap allocations.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written.</param>
    /// <param name="format">An optional numeric format specifier, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormat((nuint)Value, destination, out charsWritten, format, provider);

    /// <summary>
    /// Attempts to format the pointer address directly into the destination UTF-8 byte span without heap allocations.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written.</param>
    /// <param name="format">An optional numeric format specifier, or empty for default <c>0x...</c> formatting.</param>
    /// <param name="provider">An optional format provider.</param>
    /// <returns><see langword="true"/> if formatting succeeded; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormat((nuint)Value, utf8Destination, out bytesWritten, format, provider);

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(ReadOnlyPtr<T> value) => value.Value is null;

    /// <summary>
    /// Advances the pointer by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator ++(ReadOnlyPtr<T> pointer) => new(pointer.Value + 1);

    /// <summary>
    /// Moves the pointer backward by one <typeparamref name="T"/> element.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator --(ReadOnlyPtr<T> pointer) => new(pointer.Value - 1);

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(ReadOnlyPtr<T> value) => value.Value is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    /// <param name="value">The pointer to check.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(ReadOnlyPtr<T> value) => value.Value is null;

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, int offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, nint offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(ReadOnlyPtr<T> pointer, nuint offset) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(int offset, ReadOnlyPtr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(nint offset, ReadOnlyPtr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Advances the pointer by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator +(nuint offset, ReadOnlyPtr<T> pointer) => new(pointer.Value + offset);

    /// <summary>
    /// Moves the pointer backward by the specified 32-bit element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, int offset) => new(pointer.Value - offset);

    /// <summary>
    /// Moves the pointer backward by the specified signed element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, nint offset) => new(pointer.Value - offset);

    /// <summary>
    /// Moves the pointer backward by the specified unsigned element offset.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> operator -(ReadOnlyPtr<T> pointer, nuint offset) => new(pointer.Value - offset);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between two read-only pointers of type <typeparamref name="T"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => (nint)(left.Value - right.Value);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(ReadOnlyPtr<T> left, Ptr<T> right) => (nint)(left.Value - right.Value);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a <see cref="ReadOnlyPtr{T}"/> and a raw <c>T*</c> pointer.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(ReadOnlyPtr<T> left, T* right) => (nint)(left.Value - right);

    /// <summary>
    /// Computes the signed element distance (<c>ptrdiff_t</c>) between a raw <c>T*</c> pointer and a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static nint operator -(T* left, ReadOnlyPtr<T> right) => (nint)(left - right.Value);

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr{T}"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr{T}"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a <see cref="Ptr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a raw <c>T*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr<T> left, T* right) => left.Value == right;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr{T}"/> and a raw <c>T*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr<T> left, T* right) => left.Value != right;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="ReadOnlyPtr{T}"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(T* left, ReadOnlyPtr<T> right) => left == right.Value;

    /// <summary>
    /// Determines whether a raw <c>T*</c> pointer and a <see cref="ReadOnlyPtr{T}"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(T* left, ReadOnlyPtr<T> right) => left != right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr<T> left, ReadOnlyPtr<T> right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr<T> left, Ptr<T> right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr<T> left, T* right) => left.Value < right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr<T> left, T* right) => left.Value > right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr<T> left, T* right) => left.Value <= right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr<T> left, T* right) => left.Value >= right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(T* left, ReadOnlyPtr<T> right) => left < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(T* left, ReadOnlyPtr<T> right) => left > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(T* left, ReadOnlyPtr<T> right) => left <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(T* left, ReadOnlyPtr<T> right) => left >= right.Value;

    /// <summary>
    /// Implicitly widens a <see cref="ReadOnlyPtr{T}"/> to an untyped <see cref="ReadOnlyPtr"/> (<c>const T*</c> to <c>const void*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(ReadOnlyPtr<T> pointer) => new(pointer.Value);

    /// <summary>
    /// Implicitly wraps a raw <c>T*</c> pointer in a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr<T>(T* pointer) => new(pointer);

    /// <summary>
    /// Explicitly reinterprets an untyped <see cref="ReadOnlyPtr"/> as a typed <see cref="ReadOnlyPtr{T}"/> (<c>const void*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(ReadOnlyPtr pointer) => new((T*)pointer.Value);

    /// <summary>
    /// Explicitly reinterprets an untyped <see cref="Ptr"/> as a typed <see cref="ReadOnlyPtr{T}"/> (<c>void*</c> to <c>const T*</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(Ptr pointer) => new((T*)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr{T}"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(ReadOnlyPtr<T> pointer) => unchecked((nint)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr{T}"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(ReadOnlyPtr<T> pointer) => (nuint)pointer.Value;

    /// <summary>
    /// Explicitly converts a signed native integer address to a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(nint address) => FromPointer(address);

    /// <summary>
    /// Explicitly converts an unsigned native integer address to a <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator ReadOnlyPtr<T>(nuint address) => FromPointer(address);
}

/// <summary>
/// Represents a non-owning, blittable untyped read-only pointer (<c>const void*</c>) usable in generic types, spans, FFI structs, and safe code.
/// </summary>
/// <remarks>
/// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): void* Value</c> (C / C++ ABI equivalent: <c>const void*</c>).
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
    public readonly void* Value;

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
    /// Creates an opaque <see cref="ReadOnlyPtr"/> (<c>const void* user_data</c>) representing an allocated <see cref="GCHandle{T}"/> slot.
    /// </summary>
    /// <typeparam name="T">The tracked managed reference type.</typeparam>
    /// <param name="handle">The <see cref="GCHandle{T}"/> to convert. The caller remains responsible for disposing <paramref name="handle"/>.</param>
    /// <returns>An opaque <see cref="ReadOnlyPtr"/> that can be passed to native code and recovered via <see cref="ToGCHandle{T}"/> or <see cref="GetGCHandleTarget{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromGCHandle<T>(GCHandle<T> handle) where T : class => FromPointer(GCHandle<T>.ToIntPtr(handle));

    /// <summary>
    /// Creates an opaque <see cref="ReadOnlyPtr"/> (<c>const void* user_data</c>) representing an allocated <see cref="WeakGCHandle{T}"/> slot.
    /// </summary>
    /// <typeparam name="T">The weakly tracked managed reference type.</typeparam>
    /// <param name="handle">The <see cref="WeakGCHandle{T}"/> to convert. The caller remains responsible for disposing <paramref name="handle"/>.</param>
    /// <returns>An opaque <see cref="ReadOnlyPtr"/> that can be passed to native code and recovered via <see cref="ToWeakGCHandle{T}"/> or <see cref="TryGetWeakGCHandleTarget{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromGCHandle<T>(WeakGCHandle<T> handle) where T : class => FromPointer(WeakGCHandle<T>.ToIntPtr(handle));

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr"/> pointing directly to the raw object payload of a pinned object handle (such as a boxed <see langword="unmanaged"/> struct or sequential blittable class).
    /// </summary>
    /// <typeparam name="T">The pinned reference type.</typeparam>
    /// <param name="handle">An allocated <see cref="PinnedGCHandle{T}"/> pinning the target object. The handle must remain alive for as long as the returned pointer is used.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> to the first instance field of the pinned object (or <see cref="Null"/> if the handle target is <see langword="null"/>).</returns>
    /// <exception cref="NullReferenceException"><paramref name="handle"/> is not initialized or is already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr FromPinnedObjectData<T>(PinnedGCHandle<T> handle) where T : class => new(handle.GetAddressOfObjectData());

    /// <summary>
    /// Initializes a new <see cref="ReadOnlyPtr"/> wrapping the specified raw untyped pointer.
    /// </summary>
    /// <param name="value">The raw untyped pointer to wrap.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr(void* value) => Value = value;

    /// <summary>
    /// Gets a value indicating whether the pointer is <see langword="null"/> (<c>0</c>).
    /// </summary>
    public bool IsNull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Value is null;
    }

    /// <summary>
    /// Wraps a raw unmanaged typed pointer in a read-only <see cref="ReadOnlyPtr{T}"/>.
    /// </summary>
    /// <typeparam name="T">The pointed-to unmanaged element type.</typeparam>
    /// <param name="pointer">The raw pointer to wrap.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> wrapping <paramref name="pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPointer<T>(T* pointer) where T : unmanaged => new(pointer);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> pointing to the first element of a pinned array handle (or <see cref="ReadOnlyPtr{T}.Null"/> if the handle target is <see langword="null"/>).
    /// </summary>
    /// <typeparam name="T">The unmanaged array element type.</typeparam>
    /// <param name="handle">An allocated <see cref="PinnedGCHandle{T}"/> pinning a <typeparamref name="T"/> array. The handle must remain alive for as long as the returned pointer is used.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> to element <c>0</c> of the pinned array.</returns>
    /// <exception cref="NullReferenceException"><paramref name="handle"/> is not initialized or is already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<T> FromPinnedArray<T>(PinnedGCHandle<T[]> handle) where T : unmanaged => ReadOnlyPtr<T>.FromPinnedArray(handle);

    /// <summary>
    /// Creates a <see cref="ReadOnlyPtr{T}"/> of <see cref="char"/> pointing to the first character of a pinned string handle (or <see cref="ReadOnlyPtr{T}.Null"/> if the handle target is <see langword="null"/>).
    /// </summary>
    /// <param name="handle">An allocated <see cref="PinnedGCHandle{T}"/> pinning a <see cref="string"/>. The handle must remain alive for as long as the returned pointer is used.</param>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> to character <c>0</c> of the pinned null-terminated UTF-16 string.</returns>
    /// <exception cref="NullReferenceException"><paramref name="handle"/> is not initialized or is already disposed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyPtr<char> FromPinnedString(PinnedGCHandle<string> handle) => new(handle.GetAddressOfStringData());

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
    {
        return (obj is ReadOnlyPtr other && Value == other.Value) ||
               (obj is Ptr mutOther && Value == mutOther.Value);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => ((nuint)Value).GetHashCode();

    /// <summary>
    /// Formats the pointer address as an uppercase hexadecimal string prefixed with <c>0x</c> (e.g., <c>0x7FF81234</c>, or <c>0x0</c> for <see cref="Null"/>).
    /// </summary>
    /// <returns>The hexadecimal string representation of the address.</returns>
    public override string ToString() => $"0x{(nuint)Value:X}";

    /// <summary>
    /// Dereferences this untyped pointer as <typeparamref name="T"/> and returns a read-only reference to the value at <see cref="Value"/>.
    /// </summary>
    /// <typeparam name="T">The target unmanaged value type.</typeparam>
    /// <returns>A read-only reference to <c>*(T*)Value</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly T AsRef<T>() where T : unmanaged
    {
        Debug.Assert(Value is not null);
        return ref *(T*)Value;
    }

    /// <summary>
    /// Reinterprets this untyped pointer as a read-only <see cref="ReadOnlyPtr{T}"/> to an unmanaged type.
    /// </summary>
    /// <typeparam name="T">The target unmanaged element type.</typeparam>
    /// <returns>A <see cref="ReadOnlyPtr{T}"/> pointing to the same memory address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr<T> Cast<T>() where T : unmanaged => new((T*)Value);

    /// <summary>
    /// Explicitly strips read-only qualification (<c>const_cast</c>) and returns a mutable <see cref="Ptr"/> to the same memory address.
    /// </summary>
    /// <remarks>
    /// Intended for interoperating with legacy C APIs whose parameters omit <c>const</c> despite not mutating the target memory. Mutating genuinely read-only memory (such as string literals in <c>.rdata</c>) causes undefined behavior.
    /// </remarks>
    /// <returns>A mutable <see cref="Ptr"/> pointing to <see cref="Value"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Ptr DangerousAsMutable() => new(Value);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr"/> offset by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to add to <see cref="Value"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> shifted by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr AddByteOffset(nint byteOffset) => new((byte*)Value + byteOffset);

    /// <summary>
    /// Returns a new <see cref="ReadOnlyPtr"/> offset backward by <paramref name="byteOffset"/> raw bytes.
    /// </summary>
    /// <param name="byteOffset">The signed byte offset to subtract from <see cref="Value"/>.</param>
    /// <returns>A <see cref="ReadOnlyPtr"/> shifted backward by <paramref name="byteOffset"/> bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtr SubtractByteOffset(nint byteOffset) => new((byte*)Value - byteOffset);

    /// <summary>
    /// Reconstructs the <see cref="GCHandle{T}"/> previously converted via <see cref="FromGCHandle{T}(GCHandle{T})"/>.
    /// </summary>
    /// <typeparam name="T">The tracked managed reference type.</typeparam>
    /// <returns>The reconstructed <see cref="GCHandle{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public GCHandle<T> ToGCHandle<T>() where T : class => GCHandle<T>.FromIntPtr(unchecked((nint)Value));

    /// <summary>
    /// Retrieves the target object from an opaque <see cref="GCHandle{T}"/> pointer previously created via <see cref="FromGCHandle{T}(GCHandle{T})"/>.
    /// </summary>
    /// <typeparam name="T">The tracked managed reference type.</typeparam>
    /// <returns>The managed target object stored in the <see cref="GCHandle{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T GetGCHandleTarget<T>() where T : class => GCHandle<T>.FromIntPtr(unchecked((nint)Value)).Target;

    /// <summary>
    /// Reconstructs the <see cref="WeakGCHandle{T}"/> previously converted via <see cref="FromGCHandle{T}(WeakGCHandle{T})"/>.
    /// </summary>
    /// <typeparam name="T">The weakly tracked managed reference type.</typeparam>
    /// <returns>The reconstructed <see cref="WeakGCHandle{T}"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WeakGCHandle<T> ToWeakGCHandle<T>() where T : class => WeakGCHandle<T>.FromIntPtr(unchecked((nint)Value));

    /// <summary>
    /// Attempts to retrieve the live target object from an opaque <see cref="WeakGCHandle{T}"/> pointer previously created via <see cref="FromGCHandle{T}(WeakGCHandle{T})"/>.
    /// </summary>
    /// <typeparam name="T">The weakly tracked managed reference type.</typeparam>
    /// <param name="target">When this method returns <see langword="true"/>, contains the live target object; otherwise, <see langword="null"/>.</param>
    /// <returns><see langword="true"/> if the target object has not been garbage-collected; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryGetWeakGCHandleTarget<T>([NotNullWhen(true)] out T? target) where T : class => WeakGCHandle<T>.FromIntPtr(unchecked((nint)Value)).TryGetTarget(out target);

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyPtr other) => Value == other.Value;

    /// <summary>
    /// Determines whether this pointer and <paramref name="other"/> refer to the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Ptr other) => Value == other.Value;

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyPtr other) => (Value > other.Value ? 1 : 0) - (Value < other.Value ? 1 : 0);

    /// <summary>
    /// Compares the unsigned memory address of this pointer with <paramref name="other"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Ptr other) => (Value > other.Value ? 1 : 0) - (Value < other.Value ? 1 : 0);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        return obj switch
        {
            null => 1,
            ReadOnlyPtr other => CompareTo(other),
            Ptr mutOther => CompareTo(mutOther),
            _ => throw new ArgumentException($"Object must be of type {nameof(ReadOnlyPtr)} or {nameof(Ptr)}", nameof(obj))
        };
    }

    /// <summary>
    /// Formats the pointer address using the specified format string (or <c>0x{Address:X}</c> when <paramref name="format"/> is empty).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToString(string? format, IFormatProvider? formatProvider = null) => PtrHelper.Format((nuint)Value, format, formatProvider);

    /// <summary>
    /// Attempts to format the pointer address into the destination UTF-16 character span without heap allocations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormat((nuint)Value, destination, out charsWritten, format, provider);

    /// <summary>
    /// Attempts to format the pointer address directly into the destination UTF-8 byte span without heap allocations.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => PtrHelper.TryFormat((nuint)Value, utf8Destination, out bytesWritten, format, provider);

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !(ReadOnlyPtr value) => value.Value is null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is non-null.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator true(ReadOnlyPtr value) => value.Value is not null;

    /// <summary>
    /// Returns <see langword="true"/> if <paramref name="value"/> is <see cref="Null"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator false(ReadOnlyPtr value) => value.Value is null;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr"/> instances hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="ReadOnlyPtr"/> instances hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a <see cref="Ptr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, Ptr right) => left.Value == right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a <see cref="Ptr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, Ptr right) => left.Value != right.Value;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a raw <c>void*</c> pointer hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlyPtr left, void* right) => left.Value == right;

    /// <summary>
    /// Determines whether a <see cref="ReadOnlyPtr"/> and a raw <c>void*</c> pointer hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlyPtr left, void* right) => left.Value != right;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="ReadOnlyPtr"/> hold the same memory address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(void* left, ReadOnlyPtr right) => left == right.Value;

    /// <summary>
    /// Determines whether a raw <c>void*</c> pointer and a <see cref="ReadOnlyPtr"/> hold different memory addresses.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(void* left, ReadOnlyPtr right) => left != right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr left, ReadOnlyPtr right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr left, Ptr right) => left.Value < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr left, Ptr right) => left.Value > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr left, Ptr right) => left.Value <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr left, Ptr right) => left.Value >= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(ReadOnlyPtr left, void* right) => left.Value < right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(ReadOnlyPtr left, void* right) => left.Value > right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(ReadOnlyPtr left, void* right) => left.Value <= right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(ReadOnlyPtr left, void* right) => left.Value >= right;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(void* left, ReadOnlyPtr right) => left < right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(void* left, ReadOnlyPtr right) => left > right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is less than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(void* left, ReadOnlyPtr right) => left <= right.Value;

    /// <summary>
    /// Determines whether the unsigned address of <paramref name="left"/> is greater than or equal to <paramref name="right"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(void* left, ReadOnlyPtr right) => left >= right.Value;

    /// <summary>
    /// Implicitly wraps a raw <c>const void*</c> pointer in a <see cref="ReadOnlyPtr"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyPtr(void* pointer) => new(pointer);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr"/> to a signed native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nint(ReadOnlyPtr pointer) => unchecked((nint)pointer.Value);

    /// <summary>
    /// Explicitly converts a <see cref="ReadOnlyPtr"/> to an unsigned native integer address.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static explicit operator nuint(ReadOnlyPtr pointer) => (nuint)pointer.Value;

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
