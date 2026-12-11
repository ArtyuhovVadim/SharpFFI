using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Configures the bit width and optional starting bit offset of a <see langword="partial"/> property inside a <see cref="BitfieldAttribute{T}"/> struct.
/// </summary>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Property)]
public sealed class BitsAttribute : Attribute
{
    /// <summary>
    /// Initializes a new <see cref="BitsAttribute"/> with the specified bit width (defaults to <c>1</c>).
    /// </summary>
    /// <param name="width">The number of bits occupied by this property.</param>
    public BitsAttribute(int width = 1) => Width = width;

    /// <summary>
    /// Gets the number of bits occupied by this property.
    /// </summary>
    public int Width { get; }

    /// <summary>
    /// Gets or sets the zero-based LSB bit offset, or <c>-1</c> to place the property immediately after the previous bitfield property.
    /// </summary>
    public int Offset { get; set; } = -1;
}
