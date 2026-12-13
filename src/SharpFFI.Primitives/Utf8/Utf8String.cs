using System.Buffers;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Represents an immutable, GC-managed, null-terminated UTF-8 string without embedded null bytes.
/// </summary>
/// <remarks>
/// <b>Memory layout (managed reference wrapper, non-blittable):</b>
/// <c>sizeof == sizeof(nint)</c>, single <c>byte[]?</c> field referencing a GC-allocated <c>byte[Length + 1]</c> (<c>[0..Length)</c> non-zero UTF-8 bytes + <c>[Length] == 0</c>); <see langword="default"/> behaves identically to <see cref="Empty"/>.
/// All creation factories truncate input at the first embedded null terminator so <see cref="Length"/> always matches C <c>strlen</c>.
/// Marshals to <c>const char*</c> on input via <see cref="Utf8StringMarshaller"/> using zero-copy <c>fixed</c> pinning; for unmanaged return pointers, use <see cref="ReadOnlyUtf8CString"/> or <see cref="Utf8CString"/>.
/// </remarks>
[DebuggerDisplay("{ToString(),raw}")]
[NativeMarshalling(typeof(Utf8StringMarshaller))]
public readonly unsafe struct Utf8String :
    IEquatable<Utf8String>,
    IComparable<Utf8String>,
    IComparable,
    IComparisonOperators<Utf8String, Utf8String, bool>,
    IAdditionOperators<Utf8String, Utf8String, Utf8String>,
    ISpanFormattable,
    IUtf8SpanFormattable,
    ISpanParsable<Utf8String>,
    IUtf8SpanParsable<Utf8String>
{
    private static readonly byte[] EmptyBytes = [0];

    private readonly byte[]? _bytes;

    /// <summary>
    /// Gets an empty, null-terminated <see cref="Utf8String"/>.
    /// </summary>
    public static Utf8String Empty => new(EmptyBytes);

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> of a specific byte length and initializes it after allocation using the specified callback (truncating at the first embedded null byte, if any).
    /// </summary>
    /// <remarks>
    /// The <see cref="Span{Byte}"/> passed to <paramref name="action"/> is backed by an uninitialized buffer;
    /// <paramref name="action"/> must overwrite all <paramref name="length"/> bytes. The trailing null terminator is written automatically.
    /// </remarks>
    /// <typeparam name="TState">The type of the state element to pass to <paramref name="action"/>.</typeparam>
    /// <param name="length">The number of UTF-8 bytes in the created string (excluding the trailing null terminator).</param>
    /// <param name="state">The state element to pass to <paramref name="action"/>.</param>
    /// <param name="action">A callback to populate the allocated UTF-8 byte buffer.</param>
    /// <returns>The created <see cref="Utf8String"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="action"/> is <see langword="null"/>.</exception>
    /// <exception cref="OverflowException"><c>length + 1</c> overflows <see cref="int"/>.</exception>
    public static Utf8String Create<TState>(int length, TState state, SpanAction<byte, TState> action) where TState : allows ref struct
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        ArgumentNullException.ThrowIfNull(action);

        if (length == 0)
            return Empty;

        var bytes = GC.AllocateUninitializedArray<byte>(checked(length + 1));
        var span = bytes.AsSpan(0, length);
        action(span, state);

        var nullIndex = span.IndexOf((byte)0);
        if (nullIndex >= 0)
            return FromUtf8SpanNoEmbeddedNull(span[..nullIndex]);

        bytes[length] = 0;
        return new Utf8String(bytes);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by encoding a managed UTF-16 <see cref="string"/> into UTF-8 (truncating at the first embedded null character, if any, and treating <see langword="null"/> as <see cref="Empty"/>).
    /// </summary>
    /// <param name="value">The managed string to encode, or <see langword="null"/> for <see cref="Empty"/>.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="value"/> is <see langword="null"/> or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String FromString(string? value) => value is null ? Empty : FromUtf16Span(value);

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by encoding a UTF-16 character span into UTF-8 (truncating at the first embedded null character, if any).
    /// </summary>
    /// <param name="value">The UTF-16 character span to encode.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="value"/> is empty or starts with a null character.</returns>
    public static Utf8String FromUtf16Span(ReadOnlySpan<char> value)
    {
        var nullIndex = value.IndexOf('\0');
        if (nullIndex >= 0)
            value = value[..nullIndex];

        return FromUtf16SpanNoEmbeddedNull(value);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by copying the specified UTF-8 byte span up to the first null byte and appending a trailing null terminator.
    /// </summary>
    /// <param name="value">The UTF-8 byte span to copy.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="value"/> is empty or starts with a null byte.</returns>
    public static Utf8String FromUtf8Span(ReadOnlySpan<byte> value)
    {
        var nullIndex = value.IndexOf((byte)0);
        if (nullIndex >= 0)
            value = value[..nullIndex];

        return FromUtf8SpanNoEmbeddedNull(value);
    }

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by copying up to <paramref name="length"/> bytes from the specified pointer (truncating at the first embedded null byte, if any).
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-8 bytes.</param>
    /// <param name="length">The maximum number of bytes to copy.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="length"/> is 0 or the first byte is null.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null and <paramref name="length"/> is greater than 0.</exception>
    public static Utf8String FromPointerLength(ReadOnlyPtr<byte> pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return Empty;

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf8Span(pointer.AsReadOnlySpan(length));
    }

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by copying bytes from a null-terminated pointer up to the first null byte.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-8 string.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="pointer"/> is null or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String FromPointer(ReadOnlyPtr<byte> pointer) => pointer.IsNull ? Empty : FromUtf8SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value));

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by copying a <see cref="ReadOnlyUtf8CString"/> up to its null terminator (<see cref="ReadOnlyUtf8CString.Null"/> returns <see cref="Empty"/>).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-8 C string to copy.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="value"/> is <see cref="ReadOnlyUtf8CString.Null"/> or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String FromUtf8CString(ReadOnlyUtf8CString value) => FromPointer(value.Pointer);

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by encoding up to <paramref name="length"/> UTF-16 characters from the specified pointer (truncating at the first embedded null character, if any).
    /// </summary>
    /// <param name="pointer">The pointer to the start of the UTF-16 characters.</param>
    /// <param name="length">The maximum number of UTF-16 characters to encode.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="length"/> is 0 or the first character is null.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="length"/> is negative.</exception>
    /// <exception cref="ArgumentNullException"><paramref name="pointer"/> is null and <paramref name="length"/> is greater than 0.</exception>
    public static Utf8String FromUtf16PointerLength(ReadOnlyPtr<char> pointer, int length)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
            return Empty;

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        return FromUtf16Span(pointer.AsReadOnlySpan(length));
    }

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by encoding characters from a null-terminated UTF-16 pointer up to the first null character.
    /// </summary>
    /// <param name="pointer">The pointer to the null-terminated UTF-16 string.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="pointer"/> is null or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String FromUtf16Pointer(ReadOnlyPtr<char> pointer) => pointer.IsNull ? Empty : FromUtf16SpanNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value));

    /// <summary>
    /// Creates a new <see cref="Utf8String"/> by encoding a <see cref="ReadOnlyUtf16CString"/> up to its null terminator (<see cref="ReadOnlyUtf16CString.Null"/> returns <see cref="Empty"/>).
    /// </summary>
    /// <param name="value">The read-only null-terminated UTF-16 C string to encode.</param>
    /// <returns>A new <see cref="Utf8String"/> instance, or <see cref="Empty"/> if <paramref name="value"/> is <see cref="ReadOnlyUtf16CString.Null"/> or empty.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String FromUtf16CString(ReadOnlyUtf16CString value) => FromUtf16Pointer(value.Pointer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private Utf8String(byte[] bytes) => _bytes = bytes;

    /// <summary>
    /// Gets a read-only span over the UTF-8 bytes of this string (excluding the trailing null terminator).
    /// </summary>
    public ReadOnlySpan<byte> Span
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var bytes = _bytes;
            if (bytes is null)
                return default;

            return MemoryMarshal.CreateReadOnlySpan(ref MemoryMarshal.GetArrayDataReference(bytes), bytes.Length - 1);
        }
    }

    /// <summary>
    /// Gets the number of UTF-8 bytes in this string (excluding the trailing null terminator).
    /// </summary>
    public int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            var bytes = _bytes;
            return bytes is not null ? bytes.Length - 1 : 0;
        }
    }

    /// <summary>
    /// Gets a value indicating whether this string is empty (<see cref="Length"/> is 0).
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Length == 0;
    }

    /// <summary>
    /// Gets a value indicating whether all bytes in this string are valid ASCII (<c>&lt;= 0x7F</c>).
    /// </summary>
    public bool IsAscii
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Ascii.IsValid(Span);
    }

    /// <summary>
    /// Gets a value indicating whether this string contains a well-formed UTF-8 byte sequence.
    /// </summary>
    public bool IsValidUtf8
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => System.Text.Unicode.Utf8.IsValid(Span);
    }

    internal ReadOnlySpan<byte> NullTerminatedSpan
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _bytes ?? EmptyBytes;
    }

    /// <summary>
    /// Gets a read-only reference to the UTF-8 byte at the specified index.
    /// </summary>
    /// <param name="index">The zero-based index of the byte to retrieve.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> is out of bounds.</exception>
    public ref readonly byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Gets a read-only reference to the UTF-8 byte at the specified index.
    /// </summary>
    /// <param name="index">The byte index from the start or end of the string.</param>
    /// <exception cref="IndexOutOfRangeException"><paramref name="index"/> resolves out of bounds.</exception>
    public ref readonly byte this[Index index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Span[index];
    }

    /// <summary>
    /// Forms a zero-allocation <see cref="ReadOnlyUtf8StringView"/> over the specified byte <paramref name="range"/>.
    /// </summary>
    /// <param name="range">The sub-range of UTF-8 bytes.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="range"/> resolves outside <c>[0..Length]</c>.</exception>
    public ReadOnlyUtf8StringView this[Range range]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ReadOnlyUtf8StringView.FromUtf8Span(Span[range]);
    }

    /// <summary>
    /// Concatenates two <see cref="Utf8String"/> instances into a new <see cref="Utf8String"/>.
    /// </summary>
    /// <param name="left">The first string.</param>
    /// <param name="right">The second string.</param>
    /// <returns>The concatenated <see cref="Utf8String"/>.</returns>
    /// <exception cref="OverflowException">The combined UTF-8 byte length plus null terminator exceeds <see cref="int.MaxValue"/>.</exception>
    public static Utf8String Concat(Utf8String left, Utf8String right)
    {
        if (left.IsEmpty)
            return right.IsEmpty ? Empty : right;
        if (right.IsEmpty)
            return left;

        var leftSpan = left.Span;
        var rightSpan = right.Span;
        var totalLength = checked(leftSpan.Length + rightSpan.Length);
        var bytes = GC.AllocateUninitializedArray<byte>(checked(totalLength + 1));
        leftSpan.CopyTo(bytes);
        rightSpan.CopyTo(bytes.AsSpan(leftSpan.Length));
        bytes[totalLength] = 0;
        return new Utf8String(bytes);
    }

    /// <summary>
    /// Concatenates two UTF-8 byte spans (each truncated at its first embedded null byte, if any) into a new <see cref="Utf8String"/>.
    /// </summary>
    /// <param name="left">The first UTF-8 byte span.</param>
    /// <param name="right">The second UTF-8 byte span.</param>
    /// <returns>The concatenated <see cref="Utf8String"/>.</returns>
    /// <exception cref="OverflowException">The combined UTF-8 byte length plus null terminator exceeds <see cref="int.MaxValue"/>.</exception>
    public static Utf8String Concat(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right)
    {
        var leftNull = left.IndexOf((byte)0);
        if (leftNull >= 0)
            left = left[..leftNull];

        var rightNull = right.IndexOf((byte)0);
        if (rightNull >= 0)
            right = right[..rightNull];

        if (left.IsEmpty)
            return FromUtf8SpanNoEmbeddedNull(right);
        if (right.IsEmpty)
            return FromUtf8SpanNoEmbeddedNull(left);

        var totalLength = checked(left.Length + right.Length);
        var bytes = GC.AllocateUninitializedArray<byte>(checked(totalLength + 1));
        left.CopyTo(bytes);
        right.CopyTo(bytes.AsSpan(left.Length));
        bytes[totalLength] = 0;
        return new Utf8String(bytes);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Utf8String IParsable<Utf8String>.Parse(string s, IFormatProvider? provider)
    {
        ArgumentNullException.ThrowIfNull(s);
        return FromUtf16Span(s);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IParsable<Utf8String>.TryParse(string? s, IFormatProvider? provider, out Utf8String result)
    {
        if (s is null)
        {
            result = Empty;
            return false;
        }

        result = FromUtf16Span(s);
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Utf8String ISpanParsable<Utf8String>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => FromUtf16Span(s);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool ISpanParsable<Utf8String>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Utf8String result)
    {
        result = FromUtf16Span(s);
        return true;
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static Utf8String IUtf8SpanParsable<Utf8String>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => FromUtf8Span(utf8Text);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    static bool IUtf8SpanParsable<Utf8String>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out Utf8String result)
    {
        result = FromUtf8Span(utf8Text);
        return true;
    }

    private static Utf8String FromUtf16SpanNoEmbeddedNull(ReadOnlySpan<char> value)
    {
        if (value.IsEmpty)
            return Empty;

        if (value.Length <= Utf8TranscodeHelper.MaxSinglePassChars)
        {
            Span<byte> scratch = stackalloc byte[Utf8TranscodeHelper.MaxSinglePassUtf8ScratchBytes];
            var written = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch(value, scratch);
            var shortBytes = GC.AllocateUninitializedArray<byte>(written + 1);
            scratch[..written].CopyTo(shortBytes);
            shortBytes[written] = 0;
            return new Utf8String(shortBytes);
        }

        var byteCount = Utf8TranscodeHelper.GetUtf8ByteCount(value);
        var bytes = GC.AllocateUninitializedArray<byte>(checked(byteCount + 1));
        if (byteCount == value.Length)
        {
            _ = Ascii.FromUtf16(value, bytes.AsSpan(0, byteCount), out _);
        }
        else
        {
            _ = System.Text.Unicode.Utf8.FromUtf16(value, bytes.AsSpan(0, byteCount), out _, out _, replaceInvalidSequences: true);
        }

        bytes[byteCount] = 0;
        return new Utf8String(bytes);
    }

    private static Utf8String FromUtf8SpanNoEmbeddedNull(ReadOnlySpan<byte> value)
    {
        if (value.IsEmpty)
            return Empty;

        var length = value.Length;
        var bytes = GC.AllocateUninitializedArray<byte>(checked(length + 1));
        value.CopyTo(bytes);
        bytes[length] = 0;
        return new Utf8String(bytes);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj) => obj is Utf8String other && Equals(other);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode() => Utf8StringView.GetHashCode(Span);

    /// <summary>
    /// Decodes this UTF-8 string into a managed UTF-16 <see cref="string"/>.
    /// </summary>
    /// <returns>A managed string representing the decoded content.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override string ToString() => IsEmpty ? string.Empty : Encoding.UTF8.GetString(Span);

    /// <summary>
    /// Returns a read-only span over the UTF-8 bytes of this string (excluding the trailing null terminator).
    /// </summary>
    /// <returns>A read-only span over this string's UTF-8 bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsReadOnlySpan() => Span;

    /// <summary>
    /// Returns a read-only span over the UTF-8 bytes starting at <paramref name="start"/> (excluding the trailing null terminator).
    /// </summary>
    /// <param name="start">The zero-based starting byte index.</param>
    /// <returns>A read-only span over <c>[start..Length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsReadOnlySpan(int start) => Span[start..];

    /// <summary>
    /// Returns a read-only span over <paramref name="length"/> UTF-8 bytes starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting byte index.</param>
    /// <param name="length">The number of bytes in the span.</param>
    /// <returns>A read-only span over <c>[start .. start + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlySpan<byte> AsReadOnlySpan(int start, int length) => Span.Slice(start, length);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> over the content of this string (excluding the trailing null terminator).
    /// </summary>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> wrapping this string's UTF-8 bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf8StringView AsReadOnlyView() => ReadOnlyUtf8StringView.FromUtf8Span(Span);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> starting at <paramref name="start"/> to the end of this string.
    /// </summary>
    /// <param name="start">The zero-based starting byte index.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[start..Length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf8StringView AsReadOnlyView(int start) => ReadOnlyUtf8StringView.FromUtf8Span(Span[start..]);

    /// <summary>
    /// Returns a <see cref="ReadOnlyUtf8StringView"/> over <paramref name="length"/> bytes starting at <paramref name="start"/>.
    /// </summary>
    /// <param name="start">The zero-based starting byte index.</param>
    /// <param name="length">The number of bytes in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[start .. start + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ReadOnlyUtf8StringView AsReadOnlyView(int start, int length) => ReadOnlyUtf8StringView.FromUtf8Span(Span.Slice(start, length));

    /// <summary>
    /// Copies the UTF-8 bytes of this string (excluding the null terminator) into the destination span.
    /// </summary>
    /// <param name="destination">The target byte span.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CopyTo(scoped Span<byte> destination) => Span.CopyTo(destination);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination span.
    /// </summary>
    /// <param name="destination">The target byte span.</param>
    /// <returns><see langword="true"/> if the copy succeeded; <see langword="false"/> if <paramref name="destination"/> is too short.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryCopyTo(scoped Span<byte> destination) => Span.TryCopyTo(destination);

    /// <summary>
    /// Copies the UTF-8 bytes of this string (excluding the null terminator) into a new byte array.
    /// </summary>
    /// <returns>A byte array containing the UTF-8 bytes of this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public byte[] ToArray() => Span.ToArray();

    /// <summary>
    /// Returns a read-only reference to the first byte of the null-terminated buffer for use with the <see langword="fixed"/> statement.
    /// Never returns a null reference: empty or default instances point to a static null terminator (<c>0</c>), matching <see cref="string"/> pinning semantics.
    /// </summary>
    /// <returns>A read-only reference to the start of the null-terminated UTF-8 buffer.</returns>
    [EditorBrowsable(EditorBrowsableState.Never)]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public ref readonly byte GetPinnableReference() => ref MemoryMarshal.GetArrayDataReference(_bytes ?? EmptyBytes);

    /// <summary>
    /// Returns an enumerator that iterates through the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> for this string.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator GetEnumerator() => new(Span);

    /// <summary>
    /// Returns an enumeration of the Unicode scalar values (<see cref="Rune"/>) decoded from this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8RuneEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8RuneEnumerator EnumerateRunes() => new(Span);

    /// <summary>
    /// Returns an enumeration that decodes and iterates through the UTF-16 characters (<see cref="char"/>) represented by this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8CharEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8CharEnumerator EnumerateChars() => new(Span);

    /// <summary>
    /// Returns an enumeration that iterates through the lines of this UTF-8 string.
    /// </summary>
    /// <returns>A <see cref="Utf8LineEnumerator"/> usable in a <see langword="foreach"/> loop.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8LineEnumerator EnumerateLines() => new(Span);

    /// <summary>
    /// Determines whether this instance and another <see cref="Utf8String"/> contain identical UTF-8 bytes.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns><see langword="true"/> if both strings have equal byte sequences; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(Utf8String other) => ReferenceEquals(_bytes, other._bytes) || Span.SequenceEqual(other.Span);

    /// <summary>
    /// Determines whether this instance and a <see cref="ReadOnlyUtf8StringView"/> contain identical UTF-8 bytes.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns><see langword="true"/> if both sequences are equal; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlyUtf8StringView other) => Span.SequenceEqual(other.Span);

    /// <summary>
    /// Determines whether this instance and the specified UTF-8 byte sequence are equal using the specified <see cref="StringComparison"/>.
    /// </summary>
    /// <param name="other">The UTF-8 byte sequence to compare with this instance.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the rules for comparison.</param>
    /// <returns><see langword="true"/> if equal; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(ReadOnlySpan<byte> other, StringComparison comparisonType) => AsReadOnlyView().Equals(other, comparisonType);

    /// <summary>
    /// Compares this instance lexicographically with another <see cref="Utf8String"/> by byte sequence.
    /// </summary>
    /// <param name="other">The string to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the strings.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(Utf8String other) => ReferenceEquals(_bytes, other._bytes) ? 0 : Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Compares this instance lexicographically with a <see cref="ReadOnlyUtf8StringView"/> by byte sequence.
    /// </summary>
    /// <param name="other">The view to compare with this instance.</param>
    /// <returns>A signed integer indicating the relative order of the sequences.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlyUtf8StringView other) => Span.SequenceCompareTo(other.Span);

    /// <summary>
    /// Compares this instance with the specified UTF-8 byte sequence using the specified <see cref="StringComparison"/>.
    /// </summary>
    /// <param name="other">The UTF-8 byte sequence to compare with this instance.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the rules for comparison.</param>
    /// <returns>A signed integer indicating the relative order of the sequences.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(ReadOnlySpan<byte> other, StringComparison comparisonType) => AsReadOnlyView().CompareTo(other, comparisonType);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int CompareTo(object? obj) => obj switch
    {
        null => 1,
        Utf8String other => CompareTo(other),
        _ => throw new ArgumentException($"Object must be of type {nameof(Utf8String)}", nameof(obj))
    };

    /// <summary>
    /// Attempts to decode and format this UTF-8 string into the destination UTF-16 character span.
    /// </summary>
    /// <param name="destination">The target character span.</param>
    /// <param name="charsWritten">When this method returns, contains the number of characters written into <paramref name="destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<char> destination, out int charsWritten) => Utf8FormatHelper.TryFormatToUtf16(Span, destination, out charsWritten);

    /// <summary>
    /// Attempts to copy the UTF-8 bytes of this string (excluding the null terminator) into the destination byte span.
    /// </summary>
    /// <param name="utf8Destination">The target UTF-8 byte span.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written into <paramref name="utf8Destination"/>.</param>
    /// <returns><see langword="true"/> if the string fit into <paramref name="utf8Destination"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);

    /// <summary>
    /// Concatenates two <see cref="Utf8String"/> instances.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String operator +(Utf8String left, Utf8String right) => Concat(left, right);

    /// <summary>
    /// Determines whether two <see cref="Utf8String"/> instances have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8String left, Utf8String right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="Utf8String"/> instances have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8String left, Utf8String right) => !left.Equals(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8String"/> and a UTF-8 byte span have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Utf8String left, ReadOnlySpan<byte> right) => left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a <see cref="Utf8String"/> and a UTF-8 byte span have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Utf8String left, ReadOnlySpan<byte> right) => !left.Span.SequenceEqual(right);

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="Utf8String"/> have the same byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(ReadOnlySpan<byte> left, Utf8String right) => left.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether a UTF-8 byte span and a <see cref="Utf8String"/> have different byte content.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(ReadOnlySpan<byte> left, Utf8String right) => !left.SequenceEqual(right.Span);

    /// <summary>
    /// Determines whether one <see cref="Utf8String"/> is lexicographically less than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(Utf8String left, Utf8String right) => left.CompareTo(right) < 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8String"/> is lexicographically greater than another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(Utf8String left, Utf8String right) => left.CompareTo(right) > 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8String"/> is lexicographically less than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(Utf8String left, Utf8String right) => left.CompareTo(right) <= 0;

    /// <summary>
    /// Determines whether one <see cref="Utf8String"/> is lexicographically greater than or equal to another.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(Utf8String left, Utf8String right) => left.CompareTo(right) >= 0;

    /// <summary>
    /// Implicitly converts a <see cref="Utf8String"/> to a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlyUtf8StringView(Utf8String value) => value.AsReadOnlyView();

    /// <summary>
    /// Implicitly converts a <see cref="Utf8String"/> to a <see cref="ReadOnlySpan{Byte}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static implicit operator ReadOnlySpan<byte>(Utf8String value) => value.Span;
}
