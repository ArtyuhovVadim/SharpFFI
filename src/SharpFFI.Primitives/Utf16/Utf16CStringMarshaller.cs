using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Provides stateless source-generated interop marshalling for <see cref="Utf16CString"/> and <see cref="ReadOnlyUtf16CString"/>.
/// </summary>
/// <remarks>
/// Because <see cref="Utf16CString"/> and <see cref="ReadOnlyUtf16CString"/> are non-owning pointer wrappers,
/// this marshaller performs zero-cost pointer pass-through without allocating or freeing unmanaged memory.
/// </remarks>
[CustomMarshaller(typeof(Utf16CString), MarshalMode.Default, typeof(Utf16CStringMarshaller))]
[CustomMarshaller(typeof(ReadOnlyUtf16CString), MarshalMode.Default, typeof(ReadOnly))]
public static unsafe class Utf16CStringMarshaller
{
    /// <summary>
    /// Converts a managed <see cref="Utf16CString"/> wrapper to an unmanaged UTF-16 character pointer.
    /// </summary>
    /// <param name="managed">The <see cref="Utf16CString"/> to marshal.</param>
    /// <returns>The underlying <see cref="Utf16CString.Pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static char* ConvertToUnmanaged(Utf16CString managed) => managed.Pointer;

    /// <summary>
    /// Wraps an unmanaged UTF-16 character pointer in a <see cref="Utf16CString"/>.
    /// </summary>
    /// <param name="unmanaged">The unmanaged pointer to wrap.</param>
    /// <returns>A <see cref="Utf16CString"/> wrapping <paramref name="unmanaged"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf16CString ConvertToManaged(char* unmanaged) => Utf16CString.FromPointer(unmanaged);

    /// <summary>
    /// Provides stateless marshalling implementation for <see cref="ReadOnlyUtf16CString"/>.
    /// </summary>
    public static class ReadOnly
    {
        /// <summary>
        /// Converts a managed <see cref="ReadOnlyUtf16CString"/> wrapper to an unmanaged UTF-16 character pointer.
        /// </summary>
        /// <param name="managed">The <see cref="ReadOnlyUtf16CString"/> to marshal.</param>
        /// <returns>The underlying <see cref="ReadOnlyUtf16CString.Pointer"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static char* ConvertToUnmanaged(ReadOnlyUtf16CString managed) => managed.Pointer;

        /// <summary>
        /// Wraps an unmanaged UTF-16 character pointer in a <see cref="ReadOnlyUtf16CString"/>.
        /// </summary>
        /// <param name="unmanaged">The unmanaged pointer to wrap.</param>
        /// <returns>A <see cref="ReadOnlyUtf16CString"/> wrapping <paramref name="unmanaged"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyUtf16CString ConvertToManaged(char* unmanaged) => ReadOnlyUtf16CString.FromPointer(unmanaged);
    }
}
