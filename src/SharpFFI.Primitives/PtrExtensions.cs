using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides zero-copy string and string-view projections over <see cref="Ptr{T}"/> and <see cref="ReadOnlyPtr{T}"/> for <see cref="byte"/> and <see cref="char"/> buffers.
/// </summary>
public static unsafe class PtrExtensions
{
    /// <summary>
    /// Reinterprets a null-terminated UTF-8 byte pointer as a mutable <see cref="Utf8CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-8 buffer, or <see cref="Ptr{T}.Null"/>.</param>
    /// <returns>A <see cref="Utf8CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8CString AsUtf8CString(this Ptr<byte> pointer) => Utf8CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Reinterprets a null-terminated UTF-8 byte pointer as a <see cref="ReadOnlyUtf8CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-8 buffer, or <see cref="Ptr{T}.Null"/>.</param>
    /// <returns>A <see cref="ReadOnlyUtf8CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8CString AsReadOnlyUtf8CString(this Ptr<byte> pointer) => ReadOnlyUtf8CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Reinterprets a read-only null-terminated UTF-8 byte pointer as a <see cref="ReadOnlyUtf8CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-8 buffer, or <see cref="ReadOnlyPtr{T}.Null"/>.</param>
    /// <returns>A <see cref="ReadOnlyUtf8CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8CString AsReadOnlyUtf8CString(this ReadOnlyPtr<byte> pointer) => ReadOnlyUtf8CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Projects <paramref name="length"/> UTF-8 bytes starting at <paramref name="pointer"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting UTF-8 byte pointer.</param>
    /// <param name="length">The number of bytes in the view.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this Ptr<byte> pointer, int length) => Utf8StringView.FromUtf8Span(pointer.AsSpan(length));

    /// <summary>
    /// Projects <paramref name="length"/> UTF-8 bytes starting at <paramref name="pointer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting UTF-8 byte pointer.</param>
    /// <param name="length">The number of bytes in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this Ptr<byte> pointer, int length) => ReadOnlyUtf8StringView.FromUtf8Span(pointer.AsReadOnlySpan(length));

    /// <summary>
    /// Projects <paramref name="length"/> UTF-8 bytes starting at <paramref name="pointer"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting read-only UTF-8 byte pointer.</param>
    /// <param name="length">The number of bytes in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ReadOnlyPtr<byte> pointer, int length) => ReadOnlyUtf8StringView.FromUtf8Span(pointer.AsReadOnlySpan(length));

    /// <summary>
    /// Reinterprets a null-terminated UTF-16 character pointer as a mutable <see cref="Utf16CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-16 buffer, or <see cref="Ptr{T}.Null"/>.</param>
    /// <returns>A <see cref="Utf16CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16CString AsUtf16CString(this Ptr<char> pointer) => Utf16CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Reinterprets a null-terminated UTF-16 character pointer as a <see cref="ReadOnlyUtf16CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-16 buffer, or <see cref="Ptr{T}.Null"/>.</param>
    /// <returns>A <see cref="ReadOnlyUtf16CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16CString AsReadOnlyUtf16CString(this Ptr<char> pointer) => ReadOnlyUtf16CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Reinterprets a read-only null-terminated UTF-16 character pointer as a <see cref="ReadOnlyUtf16CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-16 buffer, or <see cref="ReadOnlyPtr{T}.Null"/>.</param>
    /// <returns>A <see cref="ReadOnlyUtf16CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16CString AsReadOnlyUtf16CString(this ReadOnlyPtr<char> pointer) => ReadOnlyUtf16CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Projects <paramref name="length"/> UTF-16 characters starting at <paramref name="pointer"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting UTF-16 character pointer.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this Ptr<char> pointer, int length) => Utf16StringView.FromUtf16Span(pointer.AsSpan(length));

    /// <summary>
    /// Projects <paramref name="length"/> UTF-16 characters starting at <paramref name="pointer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting UTF-16 character pointer.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this Ptr<char> pointer, int length) => ReadOnlyUtf16StringView.FromUtf16Span(pointer.AsReadOnlySpan(length));

    /// <summary>
    /// Projects <paramref name="length"/> UTF-16 characters starting at <paramref name="pointer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting read-only UTF-16 character pointer.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ReadOnlyPtr<char> pointer, int length) => ReadOnlyUtf16StringView.FromUtf16Span(pointer.AsReadOnlySpan(length));

    /// <summary>
    /// Projects <paramref name="span"/> as a mutable <see cref="Utf8StringView"/>.
    /// </summary>
    /// <param name="span">The mutable UTF-8 byte pointer span.</param>
    /// <returns>A mutable <see cref="Utf8StringView"/> over the span bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8StringView AsUtf8View(this PtrSpan<byte> span) => Utf8StringView.FromUtf8Span(span.AsSpan());

    /// <summary>
    /// Projects <paramref name="span"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="span">The UTF-8 byte pointer span.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the span bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this PtrSpan<byte> span) => ReadOnlyUtf8StringView.FromUtf8Span(span.AsReadOnlySpan());

    /// <summary>
    /// Projects <paramref name="span"/> as a <see cref="ReadOnlyUtf8StringView"/>.
    /// </summary>
    /// <param name="span">The read-only UTF-8 byte pointer span.</param>
    /// <returns>A <see cref="ReadOnlyUtf8StringView"/> over the span bytes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf8StringView AsReadOnlyUtf8View(this ReadOnlyPtrSpan<byte> span) => ReadOnlyUtf8StringView.FromUtf8Span(span.AsReadOnlySpan());

    /// <summary>
    /// Projects <paramref name="span"/> as a mutable <see cref="Utf16StringView"/>.
    /// </summary>
    /// <param name="span">The mutable UTF-16 character pointer span.</param>
    /// <returns>A mutable <see cref="Utf16StringView"/> over the span characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16StringView AsUtf16View(this PtrSpan<char> span) => Utf16StringView.FromUtf16Span(span.AsSpan());

    /// <summary>
    /// Projects <paramref name="span"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="span">The UTF-16 character pointer span.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the span characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this PtrSpan<char> span) => ReadOnlyUtf16StringView.FromUtf16Span(span.AsReadOnlySpan());

    /// <summary>
    /// Projects <paramref name="span"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="span">The read-only UTF-16 character pointer span.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over the span characters.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ReadOnlyPtrSpan<char> span) => ReadOnlyUtf16StringView.FromUtf16Span(span.AsReadOnlySpan());
}
