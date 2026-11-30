using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides source-generated input interop marshalling for <see cref="Utf8String"/>.
/// </summary>
/// <remarks>
/// <para>
/// For direct input parameters (<see cref="MarshalMode.ManagedToUnmanagedIn"/>), the <see cref="LibraryImportAttribute"/> generator
/// pins the underlying null-terminated <see cref="byte"/> array directly in place via <see cref="GetPinnableReference"/>
/// with zero heap allocations and zero copying.
/// In non-pinnable input contexts such as read-only collection or span elements (<see cref="MarshalMode.ElementIn"/>),
/// <see cref="ElementIn"/> allocates and frees temporary unmanaged copies via <see cref="NativeMemory"/>.
/// </para>
/// <para>
/// Return values, <see langword="out"/>, and <see langword="ref"/> parameters are intentionally unsupported to prevent freeing non-owned native pointers;
/// marshal returned pointers as <see cref="ReadOnlyUtf8CString"/> or <see cref="Utf8CString"/> and call <see cref="ReadOnlyUtf8CString.ToUtf8String"/> when a managed copy is required.
/// </para>
/// </remarks>
[CustomMarshaller(typeof(Utf8String), MarshalMode.ManagedToUnmanagedIn, typeof(Utf8StringMarshaller))]
[CustomMarshaller(typeof(Utf8String), MarshalMode.ElementIn, typeof(ElementIn))]
public static unsafe class Utf8StringMarshaller
{
    /// <summary>
    /// Returns a pinnable reference to the null-terminated UTF-8 buffer of <paramref name="managed"/> for zero-copy pinning.
    /// </summary>
    /// <param name="managed">The <see cref="Utf8String"/> to pin.</param>
    /// <returns>A read-only reference to the first byte of the null-terminated buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly byte GetPinnableReference(Utf8String managed) => ref managed.GetPinnableReference();

    /// <summary>
    /// Allocates a null-terminated unmanaged copy of <paramref name="managed"/> when pinning is not used.
    /// </summary>
    /// <param name="managed">The <see cref="Utf8String"/> to marshal.</param>
    /// <returns>A pointer to the allocated null-terminated UTF-8 buffer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte* ConvertToUnmanaged(Utf8String managed)
    {
        var nullTerminated = managed.NullTerminatedSpan;
        var ptr = (byte*)NativeMemory.Alloc((nuint)nullTerminated.Length);
        nullTerminated.CopyTo(MemoryMarshal.CreateSpan(ref *ptr, nullTerminated.Length));
        return ptr;
    }

    /// <summary>
    /// Frees an unmanaged buffer previously allocated by <see cref="ConvertToUnmanaged"/>.
    /// </summary>
    /// <param name="unmanaged">The unmanaged pointer to free.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Free(byte* unmanaged) => NativeMemory.Free(unmanaged);

    /// <summary>
    /// Provides stateless input-element marshalling (<see cref="MarshalMode.ElementIn"/>) for <see cref="Utf8String"/> collections and spans.
    /// </summary>
    public static class ElementIn
    {
        /// <summary>
        /// Allocates a null-terminated unmanaged copy of <paramref name="managed"/>.
        /// </summary>
        /// <param name="managed">The <see cref="Utf8String"/> element to marshal.</param>
        /// <returns>A pointer to the allocated null-terminated UTF-8 buffer.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte* ConvertToUnmanaged(Utf8String managed) => Utf8StringMarshaller.ConvertToUnmanaged(managed);

        /// <summary>
        /// Copies an input unmanaged UTF-8 element into a managed <see cref="Utf8String"/> for reverse P/Invoke scenarios.
        /// </summary>
        /// <param name="unmanaged">The unmanaged pointer to copy from.</param>
        /// <returns>A new <see cref="Utf8String"/>, or <see cref="Utf8String.Empty"/> if <paramref name="unmanaged"/> is <see langword="null"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Utf8String ConvertToManaged(byte* unmanaged) => Utf8String.FromPointer(unmanaged);

        /// <summary>
        /// Frees a temporary unmanaged element buffer previously allocated by <see cref="ConvertToUnmanaged"/>.
        /// </summary>
        /// <param name="unmanaged">The unmanaged pointer to free.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Free(byte* unmanaged) => NativeMemory.Free(unmanaged);
    }
}
