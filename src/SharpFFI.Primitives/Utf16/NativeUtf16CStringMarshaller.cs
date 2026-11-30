using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Provides source-generated input marshalling for <see cref="NativeUtf16CString"/> that keeps the managed wrapper alive across the native call.
/// </summary>
[CustomMarshaller(typeof(NativeUtf16CString), MarshalMode.ManagedToUnmanagedIn, typeof(ManagedToUnmanagedIn))]
public static unsafe class NativeUtf16CStringMarshaller
{
    /// <summary>
    /// Stateful input marshaller that passes the underlying native UTF-16 pointer without copying and prevents premature finalization during the call.
    /// </summary>
    public ref struct ManagedToUnmanagedIn
    {
        private NativeUtf16CString? _managed;

        /// <summary>
        /// Captures the managed <see cref="NativeUtf16CString"/> instance before invoking unmanaged code.
        /// </summary>
        /// <param name="managed">The <see cref="NativeUtf16CString"/> instance to marshal, or <see langword="null"/>.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void FromManaged(NativeUtf16CString? managed) => _managed = managed;

        /// <summary>
        /// Returns the unmanaged null-terminated UTF-16 pointer to pass to the native function.
        /// </summary>
        /// <returns>The underlying <see cref="NativeUtf16CString.Pointer"/>, or <see langword="null"/> if the instance is <see langword="null"/> or disposed.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly char* ToUnmanaged() => _managed is null ? null : _managed.Pointer;

        /// <summary>
        /// Extends the lifetime of the captured <see cref="NativeUtf16CString"/> instance until the unmanaged call completes.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly void Free() => GC.KeepAlive(_managed);
    }
}
