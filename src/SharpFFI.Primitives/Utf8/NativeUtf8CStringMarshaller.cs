using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides source-generated input marshalling for <see cref="NativeUtf8CString"/>.
/// </summary>
/// <remarks>
/// <para>
/// For direct input parameters (<see cref="MarshalMode.ManagedToUnmanagedIn"/>), <see cref="ManagedToUnmanagedIn"/> forwards
/// the underlying unmanaged pointer with zero copying and keeps the managed wrapper alive across the native call via <see cref="GC.KeepAlive"/>.
/// For read-only input collections and spans (<see cref="MarshalMode.ElementIn"/>), <see cref="ElementIn"/> forwards each element's
/// unmanaged pointer with zero copying and without transferring ownership.
/// </para>
/// <para>
/// Return values, <see langword="out"/>, and <see langword="ref"/> parameters are intentionally unsupported to prevent taking ownership of non-owned native pointers;
/// marshal returned pointers as <see cref="ReadOnlyUtf8CString"/> or <see cref="Utf8CString"/>.
/// </para>
/// </remarks>
[CustomMarshaller(typeof(NativeUtf8CString), MarshalMode.ManagedToUnmanagedIn, typeof(ManagedToUnmanagedIn))]
[CustomMarshaller(typeof(NativeUtf8CString), MarshalMode.ElementIn, typeof(ElementIn))]
public static unsafe class NativeUtf8CStringMarshaller
{
    /// <summary>
    /// Stateful input marshaller that passes the underlying native UTF-8 pointer without copying and prevents premature finalization during the call.
    /// </summary>
    public ref struct ManagedToUnmanagedIn
    {
        private NativeUtf8CString? _managed;

        /// <summary>
        /// Captures the managed <see cref="NativeUtf8CString"/> instance before invoking unmanaged code.
        /// </summary>
        /// <param name="managed">The <see cref="NativeUtf8CString"/> instance to marshal, or <see langword="null"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void FromManaged(NativeUtf8CString? managed) => _managed = managed;

        /// <summary>
        /// Returns the unmanaged null-terminated UTF-8 pointer to pass to the native function.
        /// </summary>
        /// <returns>The underlying <see cref="NativeUtf8CString.Pointer"/>, or <see langword="null"/> if the instance is <see langword="null"/> or disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly byte* ToUnmanaged() => _managed is null ? null : _managed.Pointer.Pointer;

        /// <summary>
        /// Extends the lifetime of the captured <see cref="NativeUtf8CString"/> instance until the unmanaged call completes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void Free() => GC.KeepAlive(_managed);
    }

    /// <summary>
    /// Provides stateless input-element marshalling (<see cref="MarshalMode.ElementIn"/>) for <see cref="NativeUtf8CString"/> collections and spans.
    /// </summary>
    /// <remarks>
    /// Forwards each element's unmanaged pointer directly with zero copying and without freeing or transferring ownership of the element's buffer.
    /// Because collection element marshallers in .NET are stateless, callers passing a <see cref="ReadOnlySpan{T}"/> of <see cref="NativeUtf8CString"/>
    /// must ensure the element instances remain reachable and undisposed for the duration of the native call.
    /// </remarks>
    public static class ElementIn
    {
        /// <summary>
        /// Returns the unmanaged null-terminated UTF-8 pointer of <paramref name="managed"/> without copying or transferring ownership.
        /// </summary>
        /// <param name="managed">The <see cref="NativeUtf8CString"/> element to marshal, or <see langword="null"/>.</param>
        /// <returns>The underlying <see cref="NativeUtf8CString.Pointer"/>, or <see langword="null"/> if <paramref name="managed"/> is <see langword="null"/> or disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static byte* ConvertToUnmanaged(NativeUtf8CString? managed) => managed is null ? null : managed.Pointer.Pointer;

        /// <summary>
        /// Copies an input unmanaged UTF-8 element into a new <see cref="NativeUtf8CString"/> for reverse P/Invoke scenarios without taking ownership of <paramref name="unmanaged"/>.
        /// </summary>
        /// <param name="unmanaged">The unmanaged null-terminated UTF-8 pointer to copy from, or <see langword="null"/>.</param>
        /// <returns>A new <see cref="NativeUtf8CString"/> containing a copy of the string, or <see langword="null"/> if <paramref name="unmanaged"/> is <see langword="null"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static NativeUtf8CString? ConvertToManaged(byte* unmanaged)
            => unmanaged is null ? null : NativeUtf8CString.FromUtf8Span(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(unmanaged));
    }
}
