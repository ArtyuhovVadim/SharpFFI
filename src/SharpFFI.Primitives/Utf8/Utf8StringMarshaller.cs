using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides source-generated interop marshalling for <see cref="Utf8String"/>.
/// </summary>
/// <remarks>
/// For input parameters (<see cref="MarshalMode.ManagedToUnmanagedIn"/>), the <see cref="LibraryImportAttribute"/> generator
/// pins the underlying null-terminated <see cref="byte"/> array directly in place via <see cref="GetPinnableReference"/>
/// with zero heap allocations and zero copying.
/// In non-pinnable contexts (such as collection elements or struct fields), it allocates and frees native memory via <see cref="NativeMemory"/>.
/// </remarks>
[CustomMarshaller(typeof(Utf8String), MarshalMode.Default, typeof(Utf8StringMarshaller))]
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
    public static byte* ConvertToUnmanaged(Utf8String managed)
    {
        var span = managed.Span;
        var ptr = (byte*)NativeMemory.Alloc((nuint)(span.Length + 1));
        span.CopyTo(new Span<byte>(ptr, span.Length));
        ptr[span.Length] = 0;
        return ptr;
    }

    /// <summary>
    /// Copies a null-terminated unmanaged UTF-8 string into a new managed <see cref="Utf8String"/>.
    /// </summary>
    /// <param name="unmanaged">The unmanaged pointer to copy from.</param>
    /// <returns>A new <see cref="Utf8String"/>, or <see cref="Utf8String.Empty"/> if <paramref name="unmanaged"/> is <see langword="null"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Utf8String ConvertToManaged(byte* unmanaged) => Utf8String.FromPointer(unmanaged);

    /// <summary>
    /// Frees an unmanaged buffer previously allocated by <see cref="ConvertToUnmanaged"/>.
    /// </summary>
    /// <param name="unmanaged">The unmanaged pointer to free.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Free(byte* unmanaged) => NativeMemory.Free(unmanaged);
}
