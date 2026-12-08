using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides zero-copy UTF-16 string and string-view projections over character-backed <see cref="Ptr{T}"/>, <see cref="ReadOnlyPtr{T}"/>, <see cref="PtrSpan{T}"/>, and <see cref="ReadOnlyPtrSpan{T}"/> instances.
/// </summary>
public static unsafe class PtrUtf16Extensions
{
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
    /// Reinterprets a read-only null-terminated UTF-16 character pointer as a <see cref="ReadOnlyUtf16CString"/>.
    /// </summary>
    /// <param name="pointer">A pointer to a null-terminated UTF-16 buffer, or <see cref="ReadOnlyPtr{T}.Null"/>.</param>
    /// <returns>A <see cref="ReadOnlyUtf16CString"/> wrapping the same address.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16CString AsReadOnlyUtf16CString(this ReadOnlyPtr<char> pointer) => ReadOnlyUtf16CString.FromPointer(pointer.Pointer);

    /// <summary>
    /// Projects <paramref name="length"/> UTF-16 characters starting at <paramref name="pointer"/> as a <see cref="ReadOnlyUtf16StringView"/>.
    /// </summary>
    /// <param name="pointer">The starting read-only UTF-16 character pointer.</param>
    /// <param name="length">The number of characters in the view.</param>
    /// <returns>A <see cref="ReadOnlyUtf16StringView"/> over <c>[pointer .. pointer + length)</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlyUtf16StringView AsReadOnlyUtf16View(this ReadOnlyPtr<char> pointer, int length) => ReadOnlyUtf16StringView.FromUtf16Span(pointer.AsReadOnlySpan(length));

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
