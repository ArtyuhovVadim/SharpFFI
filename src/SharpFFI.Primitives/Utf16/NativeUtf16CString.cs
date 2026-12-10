using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Represents an unmanaged null-terminated UTF-16 string allocated on the native heap.
/// Owns the underlying native memory and frees it when disposed or finalized.
/// </summary>
/// <remarks>
/// <b>Memory layout (managed owner class + unmanaged <see cref="NativeMemory"/> buffer):</b>
/// owns <c>(Length + 1) * sizeof(char)</c> unmanaged bytes (<c>[0..Length)</c> UTF-16 code units + <c>[Length] == '\0'</c>).
/// Marshals via <see cref="NativeUtf16CStringMarshaller"/> directly as <see cref="Pointer"/> (<c>const char16_t*</c> / <c>LPCWSTR</c>) with zero copying and <see cref="GC.KeepAlive"/> lifetime protection.
/// Unwrapped projections (<see cref="Pointer"/>, <see cref="AsReadOnlySpan"/>, <see cref="AsReadOnlyView"/>, <see cref="AsReadOnlyPtrSpan"/>) do not root this instance; keep it alive (e.g. via <see langword="using"/>) while those views are in use.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[NativeMarshalling(typeof(NativeUtf16CStringMarshaller))]
public sealed unsafe class NativeUtf16CString :
    IEquatable<NativeUtf16CString>,
    IComparable<NativeUtf16CString>,
    IComparable,
    IComparisonOperators<NativeUtf16CString, NativeUtf16CString, bool>,
    ISpanFormattable,
    IUtf8SpanFormattable,
    ISpanParsable<NativeUtf16CString>,
    IUtf8SpanParsable<NativeUtf16CString>,
    IDisposable
{
    private char* _pointer;
    private int _length;

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a managed string into native memory.
    /// If the string contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The managed string to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="null"/>.</exception>
    public static NativeUtf16CString FromString(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FromUtf16Span(value);
    }

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a UTF-16 character span into native memory.
    /// If the span contains embedded null characters, it is truncated at the first null character.
    /// </summary>
    /// <param name="value">The UTF-16 character span to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    public static NativeUtf16CString FromUtf16Span(ReadOnlySpan<char> value)
    {
        var indexOfNullTerminator = value.IndexOf('\0');
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf16SpanNoEmbeddedNull(value);
    }

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding a UTF-8 byte span into native UTF-16 memory.
    /// If the span contains embedded null bytes, it is truncated at the first null byte.
    /// </summary>
    /// <param name="value">The UTF-8 byte span to decode.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    public static NativeUtf16CString FromUtf8Span(ReadOnlySpan<byte> value)
    {
        var indexOfNullTerminator = value.IndexOf((byte)0);
        if (indexOfNullTerminator >= 0)
            value = value[..indexOfNullTerminator];

        return FromUtf8SpanNoEmbeddedNull(value);
    }

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying <paramref name="length"/> UTF-16 characters from the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null and <paramref name="length"/> is greater than 0.</exception>
    [OverloadResolutionPriority(1)]
    public static NativeUtf16CString FromPointerLength(ReadOnlyPtr<char> pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf16Span(default);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf16Span(pointer.AsReadOnlySpan(length));
    }

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying <paramref name="length"/> UTF-16 characters from an untyped read-only pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The number of characters to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromPointerLength(ReadOnlyPtr pointer, int length) =>
        FromPointerLength(pointer.Cast<char>(), length);

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a null-terminated UTF-16 pointer (treats null as empty).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromPointer(ReadOnlyPtr<char> pointer) =>
        pointer.IsNull ? FromUtf16SpanNoEmbeddedNull(default) : FromUtf16SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Pointer));

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a null-terminated UTF-16 untyped read-only pointer (treats null as empty).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromPointer(ReadOnlyPtr pointer) =>
        FromPointer(pointer.Cast<char>());

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a <see cref="Utf16CString"/> into native memory.
    /// </summary>
    /// <param name="value">The null-terminated UTF-16 C string to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf16CString(Utf16CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by copying a <see cref="ReadOnlyUtf16CString"/> into native memory.
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-16 C string to copy.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf16CString(ReadOnlyUtf16CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding <paramref name="length"/> UTF-8 bytes from the specified pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The number of UTF-8 bytes to decode.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null and <paramref name="length"/> is greater than 0.</exception>
    [OverloadResolutionPriority(1)]
    public static NativeUtf16CString FromUtf8PointerLength(ReadOnlyPtr<byte> pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return FromUtf8Span(default);

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf8Span(pointer.AsReadOnlySpan(length));
    }

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding <paramref name="length"/> UTF-8 bytes from an untyped read-only pointer.
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The number of UTF-8 bytes to decode.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf8PointerLength(ReadOnlyPtr pointer, int length) =>
        FromUtf8PointerLength(pointer.Cast<byte>(), length);

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding a null-terminated UTF-8 pointer (treats null as empty).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [OverloadResolutionPriority(1)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf8Pointer(ReadOnlyPtr<byte> pointer) =>
        pointer.IsNull ? FromUtf8SpanNoEmbeddedNull(default) : FromUtf8SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Pointer));

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding a null-terminated UTF-8 untyped read-only pointer (treats null as empty).
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf8Pointer(ReadOnlyPtr pointer) =>
        FromUtf8Pointer(pointer.Cast<byte>());

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding a <see cref="Utf8CString"/> into native UTF-16 memory.
    /// </summary>
    /// <param name="value">The null-terminated UTF-8 C string to decode.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf8CString(Utf8CString value) => FromUtf8Pointer(value.Pointer);

    /// <summary>
    /// Creates a new <see cref="NativeUtf16CString"/> by decoding a <see cref="ReadOnlyUtf8CString"/> into native UTF-16 memory.
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-8 C string to decode.</param>
    /// <returns>A new <see cref="NativeUtf16CString"/> containing the null-terminated UTF-16 characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static NativeUtf16CString FromUtf8CString(ReadOnlyUtf8CString value) => FromUtf8Pointer(value.Pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private NativeUtf16CString(char* pointer, int length)
    {
        _pointer = pointer;
        _length = length;
    }

    /// <summary>
    /// Finalizes an instance of the <see cref="NativeUtf16CString"/> class.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    ~NativeUtf16CString() => ReleaseUnmanagedResources();

    /// <summary>
    /// Gets the typed read-only pointer to the null-terminated UTF-16 character buffer, or <see cref="ReadOnlyPtr{T}.Null"/> if this instance has been disposed.
    /// </summary>
    public ReadOnlyPtr<char> Pointer
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer);
    }

    /// <summary>
    /// Gets the number of UTF-16 characters in this string, excluding the null terminator.
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length;
    }

    /// <summary>
    /// Gets a value indicating whether this string is empty (<see cref="Length"/> is 0).
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _length == 0;
    }

    /// <summary>
    /// Gets a value indicating whether the underlying unmanaged memory has been released.
    /// </summary>
    public bool IsDisposed
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _pointer is null;
    }

    private Span<char> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => new(_pointer, _length);
    }

    /// <summary>
    /// Gets a read-only reference to the UTF-16 character at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the character to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is negative or greater than or equal to <see cref="Length"/>.</exception>
    public ref readonly char this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static NativeUtf16CString IParsable<NativeUtf16CString>.Parse(string s, IFormatProvider? provider) => FromString(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IParsable<NativeUtf16CString>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out NativeUtf16CString result)
    {
        if (s is null)
        {
            result = null;
            return false;
        }

        result = FromUtf16Span(s);
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static NativeUtf16CString ISpanParsable<NativeUtf16CString>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => FromUtf16Span(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool ISpanParsable<NativeUtf16CString>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, [MaybeNullWhen(false)] out NativeUtf16CString result)
    {
        result = FromUtf16Span(s);
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static NativeUtf16CString IUtf8SpanParsable<NativeUtf16CString>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => FromUtf8Span(utf8Text);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IUtf8SpanParsable<NativeUtf16CString>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, [MaybeNullWhen(false)] out NativeUtf16CString result)
    {
        result = FromUtf8Span(utf8Text);
        return true;
    }

    private static NativeUtf16CString FromUtf16SpanNoEmbeddedNull(ReadOnlySpan<char> value)
    {
        var length = value.Length;
        var pointer = (char*)NativeMemory.Alloc((nuint)((length + 1) * sizeof(char)));
        var result = new NativeUtf16CString(pointer, length);

        value.CopyTo(result.Span);
        pointer[length] = '\0';
        return result;
    }

    private static NativeUtf16CString FromUtf8SpanNoEmbeddedNull(ReadOnlySpan<byte> value)
    {
        var charCount = Utf8TranscodeHelper.GetUtf16CharCount(value);
        var pointer = (char*)NativeMemory.Alloc((nuint)((charCount + 1) * sizeof(char)));
        var result = new NativeUtf16CString(pointer, charCount);

        if (charCount > 0)
            _ = System.Text.Unicode.Utf8.ToUtf16(value, result.Span, out _, out _, replaceInvalidSequences: true);

        pointer[charCount] = '\0';
        return result;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static int Compare(NativeUtf16CString? left, NativeUtf16CString? right)
    {
        if (ReferenceEquals(left, right)) return 0;
        if (left is null) return -1;
        if (right is null) return 1;
        if (left._pointer == right._pointer) return 0;
        if (left._pointer is null) return -1;
        if (right._pointer is null) return 1;
        return left.AsReadOnlyView().CompareTo(right.AsReadOnlyView());
    }

    /// <summary>
    /// Returns a read-only span over the UTF-16 characters of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<char> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf16StringView"/> representing the content of this string (excluding the null terminator).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf16StringView AsReadOnlyView() => ReadOnlyUtf16StringView.FromPointerLength(new ReadOnlyPtr<char>(_pointer), _length);

    /// <summary>
    /// Projects the UTF-16 payload characters (excluding the null terminator) as a blittable <see cref="ReadOnlyPtrSpan{T}"/> valid while this instance remains alive and undisposed.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyPtrSpan<char> AsReadOnlyPtrSpan() => new(new ReadOnlyPtr<char>(_pointer), (nuint)_length, true);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-16 string.
    /// </summary>
    /// <returns>A <see cref="Utf16RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

    /// <summary>
    /// Returns an enumeration that iterates through the UTF-16 characters (<see cref="char"/>) in this string.
    /// </summary>
    /// <returns>A <see cref="Utf16CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf16CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

    /// <summary>
    /// Determines whether this instance and another <see cref="NativeUtf16CString"/> have the same character content.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal character content; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(NativeUtf16CString? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;
        if (_pointer == other._pointer) return true;
        if (_pointer is null || other._pointer is null) return false;
        return AsReadOnlyView().Equals(other.AsReadOnlyView());
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is NativeUtf16CString other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => _pointer is null ? 0 : Utf16StringView.GetHashCode(Span);

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="NativeUtf16CString"/>.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(NativeUtf16CString? other) => Compare(this, other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj)
    {
        if (obj is null) return 1;
        return obj is NativeUtf16CString other ? CompareTo(other) : throw new ArgumentException($"Object must be of type {nameof(NativeUtf16CString)}", nameof(obj));
    }

    /// <summary>
    /// Encodes this UTF-16 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <returns>A managed <see cref="Utf8String"/> representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8String ToUtf8String() => Utf8String.FromUtf16Span(Span);

    /// <summary>
    /// Converts this UTF-16 string into a managed <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : Span.ToString();

    /// <summary>
    /// Attempts to copy the UTF-16 characters of this string (excluding the null terminator) into the destination character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

    /// <summary>
    /// Attempts to encode and format this UTF-16 string as UTF-8 bytes into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the encoded bytes fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Releases the unmanaged memory allocated for this string.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Dispose()
    {
        ReleaseUnmanagedResources();
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ReleaseUnmanagedResources()
    {
        NativeMemory.Free(_pointer);
        _pointer = null;
        _length = 0;
    }

    /// <summary>
    /// Determines whether two <see cref="NativeUtf16CString"/> instances have the same character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(NativeUtf16CString? left, NativeUtf16CString? right)
    {
        if (ReferenceEquals(left, right)) return true;
        if (left is null) return false;
        return left.Equals(right);
    }

    /// <summary>
    /// Determines whether two <see cref="NativeUtf16CString"/> instances have different character content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(NativeUtf16CString? left, NativeUtf16CString? right) => !(left == right);

    /// <summary>
    /// Determines whether one <see cref="NativeUtf16CString"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(NativeUtf16CString? left, NativeUtf16CString? right) => Compare(left, right) < 0;

    /// <summary>
    /// Determines whether one <see cref="NativeUtf16CString"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(NativeUtf16CString? left, NativeUtf16CString? right) => Compare(left, right) > 0;

    /// <summary>
    /// Determines whether one <see cref="NativeUtf16CString"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(NativeUtf16CString? left, NativeUtf16CString? right) => Compare(left, right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="NativeUtf16CString"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(NativeUtf16CString? left, NativeUtf16CString? right) => Compare(left, right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="NativeUtf16CString"/> to an unmanaged <see cref="ReadOnlyUtf16CString"/> pointer wrapper.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf16CString(NativeUtf16CString? str) =>
        str is null ? ReadOnlyUtf16CString.Null : ReadOnlyUtf16CString.FromPointer(new ReadOnlyPtr<char>(str._pointer));
}
