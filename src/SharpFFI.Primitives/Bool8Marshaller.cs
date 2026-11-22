using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides stateless source-generated interop marshalling for <see cref="Bool8"/>.
/// </summary>
[CustomMarshaller(typeof(Bool8), MarshalMode.Default, typeof(Bool8Marshaller))]
public static class Bool8Marshaller
{
    /// <summary>
    /// Converts a <see cref="Bool8"/> instance to its 8-bit unmanaged byte representation.
    /// </summary>
    /// <param name="managed">The <see cref="Bool8"/> value to marshal.</param>
    /// <returns><c>1</c> if <paramref name="managed"/> is <see langword="true"/>; otherwise, <c>0</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static byte ConvertToUnmanaged(Bool8 managed) => managed.Value != 0 ? (byte)1 : (byte)0;

    /// <summary>
    /// Converts an 8-bit unmanaged byte value to a normalized <see cref="Bool8"/> instance.
    /// </summary>
    /// <param name="unmanaged">The unmanaged byte value (any non-zero value is treated as <see langword="true"/>).</param>
    /// <returns>A normalized <see cref="Bool8"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool8 ConvertToManaged(byte unmanaged) => new(unmanaged);
}
