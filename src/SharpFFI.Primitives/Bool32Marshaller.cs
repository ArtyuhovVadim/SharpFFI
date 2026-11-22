using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;

namespace SharpFFI.Primitives;

/// <summary>
/// Provides stateless source-generated interop marshalling for <see cref="Bool32"/>.
/// </summary>
[CustomMarshaller(typeof(Bool32), MarshalMode.Default, typeof(Bool32Marshaller))]
public static class Bool32Marshaller
{
    /// <summary>
    /// Converts a <see cref="Bool32"/> instance to its 32-bit unmanaged integer representation.
    /// </summary>
    /// <param name="managed">The <see cref="Bool32"/> value to marshal.</param>
    /// <returns><c>1</c> if <paramref name="managed"/> is <see langword="true"/>; otherwise, <c>0</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint ConvertToUnmanaged(Bool32 managed) => managed.Value != 0 ? 1u : 0u;

    /// <summary>
    /// Converts a 32-bit unmanaged unsigned integer value to a normalized <see cref="Bool32"/> instance.
    /// </summary>
    /// <param name="unmanaged">The unmanaged integer value (any non-zero value is treated as <see langword="true"/>).</param>
    /// <returns>A normalized <see cref="Bool32"/> instance.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Bool32 ConvertToManaged(uint unmanaged) => new(unmanaged);
}
