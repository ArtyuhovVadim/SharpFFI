using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides stateless source-generated interop marshalling for <see cref="Utf8CString"/> and <see cref="ReadOnlyUtf8CString"/>.
/// </summary>
/// <remarks>
/// Because <see cref="Utf8CString"/> and <see cref="ReadOnlyUtf8CString"/> are non-owning pointer wrappers,
/// this marshaller performs zero-cost pointer pass-through without allocating or freeing unmanaged memory.
/// </remarks>
[CustomMarshaller(typeof(Utf8CString), MarshalMode.Default, typeof(Utf8CStringMarshaller))]
[CustomMarshaller(typeof(ReadOnlyUtf8CString), MarshalMode.Default, typeof(ReadOnly))]
public static unsafe class Utf8CStringMarshaller
{
    /// <summary>
    /// Converts a managed <see cref="Utf8CString"/> wrapper to an unmanaged UTF-8 byte pointer.
    /// </summary>
    /// <param name="managed">The <see cref="Utf8CString"/> to marshal.</param>
    /// <returns>The underlying <see cref="Utf8CString.Pointer"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte* ConvertToUnmanaged(Utf8CString managed) => managed.Pointer;

    /// <summary>
    /// Wraps an unmanaged UTF-8 byte pointer in a <see cref="Utf8CString"/>.
    /// </summary>
    /// <param name="unmanaged">The unmanaged pointer to wrap.</param>
    /// <returns>A <see cref="Utf8CString"/> wrapping <paramref name="unmanaged"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8CString ConvertToManaged(byte* unmanaged) => Utf8CString.FromPointer(unmanaged);

    /// <summary>
    /// Provides stateless marshalling implementation for <see cref="ReadOnlyUtf8CString"/>.
    /// </summary>
    public static class ReadOnly
    {
        /// <summary>
        /// Converts a managed <see cref="ReadOnlyUtf8CString"/> wrapper to an unmanaged UTF-8 byte pointer.
        /// </summary>
        /// <param name="managed">The <see cref="ReadOnlyUtf8CString"/> to marshal.</param>
        /// <returns>The underlying <see cref="ReadOnlyUtf8CString.Pointer"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte* ConvertToUnmanaged(ReadOnlyUtf8CString managed) => managed.Pointer;

        /// <summary>
        /// Wraps an unmanaged UTF-8 byte pointer in a <see cref="ReadOnlyUtf8CString"/>.
        /// </summary>
        /// <param name="unmanaged">The unmanaged pointer to wrap.</param>
        /// <returns>A <see cref="ReadOnlyUtf8CString"/> wrapping <paramref name="unmanaged"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static ReadOnlyUtf8CString ConvertToManaged(byte* unmanaged) => ReadOnlyUtf8CString.FromPointer(unmanaged);
    }
}
