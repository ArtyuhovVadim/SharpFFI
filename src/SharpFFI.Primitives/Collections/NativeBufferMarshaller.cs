using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// Provides source-generated input marshalling for <see cref="NativeBuffer{T}"/>.
/// </summary>
/// <typeparam name="T">The unmanaged element type.</typeparam>
/// <remarks>
/// <para>
/// For direct input parameters (<see cref="MarshalMode.ManagedToUnmanagedIn"/>), <see cref="ManagedToUnmanagedIn"/> forwards
/// the underlying unmanaged pointer (<c>T*</c>) with zero copying and keeps the managed owner alive across the native call via <see cref="GC.KeepAlive"/>.
/// For read-only input collections and spans (<see cref="MarshalMode.ElementIn"/>, such as planar buffer tables <c>T* const*</c>),
/// <see cref="ElementIn"/> forwards each element's unmanaged pointer with zero copying and without transferring ownership.
/// </para>
/// <para>
/// Return values, <see langword="out"/>, and <see langword="ref"/> parameters are intentionally unsupported to prevent taking ownership of non-owned native pointers
/// or buffers of unknown length; marshal returned pointers as <see cref="Ptr{T}"/> or <see cref="ReadOnlyPtr{T}"/>.
/// </para>
/// </remarks>
[CustomMarshaller(typeof(NativeBuffer<>), MarshalMode.ManagedToUnmanagedIn, typeof(NativeBufferMarshaller<>.ManagedToUnmanagedIn))]
[CustomMarshaller(typeof(NativeBuffer<>), MarshalMode.ElementIn, typeof(NativeBufferMarshaller<>.ElementIn))]
public static unsafe class NativeBufferMarshaller<T> where T : unmanaged
{
    /// <summary>
    /// Stateful input marshaller that passes the underlying native buffer pointer without copying and prevents premature finalization during the call.
    /// </summary>
    public ref struct ManagedToUnmanagedIn
    {
        private NativeBuffer<T>? _managed;

        /// <summary>
        /// Captures the managed <see cref="NativeBuffer{T}"/> instance before invoking unmanaged code.
        /// </summary>
        /// <param name="managed">The <see cref="NativeBuffer{T}"/> instance to marshal, or <see langword="null"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void FromManaged(NativeBuffer<T>? managed) => _managed = managed;

        /// <summary>
        /// Returns the unmanaged element pointer (<c>T*</c>) to pass to the native function.
        /// </summary>
        /// <returns>The underlying <see cref="NativeBuffer{T}.Pointer"/>, or <see langword="null"/> if the instance is <see langword="null"/> or disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly T* ToUnmanaged() => _managed is null ? null : _managed.Pointer.Value;

        /// <summary>
        /// Extends the lifetime of the captured <see cref="NativeBuffer{T}"/> instance until the unmanaged call completes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void Free() => GC.KeepAlive(_managed);
    }

    /// <summary>
    /// Provides stateless input-element marshalling (<see cref="MarshalMode.ElementIn"/>) for <see cref="NativeBuffer{T}"/> collections and spans.
    /// </summary>
    /// <remarks>
    /// Forwards each element's unmanaged pointer directly with zero copying and without freeing or transferring ownership of the element's buffer.
    /// Because collection element marshallers in .NET are stateless, callers passing a <see cref="ReadOnlySpan{T}"/> of <see cref="NativeBuffer{T}"/>
    /// must ensure the element instances remain reachable and undisposed for the duration of the native call.
    /// </remarks>
    public static class ElementIn
    {
        /// <summary>
        /// Returns the unmanaged element pointer (<c>T*</c>) of <paramref name="managed"/> without copying or transferring ownership.
        /// </summary>
        /// <param name="managed">The <see cref="NativeBuffer{T}"/> element to marshal, or <see langword="null"/>.</param>
        /// <returns>The underlying <see cref="NativeBuffer{T}.Pointer"/>, or <see langword="null"/> if <paramref name="managed"/> is <see langword="null"/> or disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T* ConvertToUnmanaged(NativeBuffer<T>? managed) => managed is null ? null : managed.Pointer.Value;

        /// <summary>
        /// Unsupported reverse P/Invoke element conversion because raw unmanaged element pointers do not carry buffer length or allocator ownership.
        /// </summary>
        /// <param name="unmanaged">The unmanaged element pointer.</param>
        /// <returns>Never returns; always throws <see cref="NotSupportedException"/>.</returns>
        /// <exception cref="NotSupportedException">Always thrown because the length and ownership of <paramref name="unmanaged"/> are unknown.</exception>
        public static NativeBuffer<T>? ConvertToManaged(T* unmanaged)
        {
            throw new NotSupportedException("Marshalling an unmanaged element pointer into NativeBuffer<T> is not supported because the buffer length and ownership are unknown; use Ptr<T> or ReadOnlyPtr<T> instead.");
        }
    }
}
