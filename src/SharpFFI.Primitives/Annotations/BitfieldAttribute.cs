using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Generates a blittable bitfield struct backed by a single unsigned integer storage field <typeparamref name="T"/> (<see cref="byte"/>, <see cref="ushort"/>, <see cref="uint"/>, or <see cref="ulong"/>).
/// </summary>
/// <typeparam name="T">The unsigned integer storage type (<see cref="byte"/>, <see cref="ushort"/>, <see cref="uint"/>, or <see cref="ulong"/>).</typeparam>
/// <remarks>
/// Declare bitfield members as instance <see langword="partial"/> properties decorated with <see cref="BitsAttribute"/>.
/// Bits are packed from LSB (bit <c>0</c>) to MSB, matching C bitfield layout within a single storage unit on x86/x64/ARM64.
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class BitfieldAttribute<T> : TypeGeneratorAttribute where T : unmanaged
{
    /// <summary>
    /// Gets or sets whether bit ranges of different properties are permitted to overlap (defaults to <see langword="false"/>).
    /// </summary>
    public bool AllowOverlapping { get; set; }
}
