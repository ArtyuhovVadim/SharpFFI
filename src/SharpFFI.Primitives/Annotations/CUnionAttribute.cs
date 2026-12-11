using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Generates an untagged unmanaged C-compatible union struct with overlapping fields mapped to user-declared <see langword="partial"/> properties.
/// </summary>
/// <remarks>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Explicit)]</c> with every union member overlaid at <c>[FieldOffset(0)]</c> (blittable, all member types must be <see langword="unmanaged"/>).
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class CUnionAttribute : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets or sets the minimum total size of the union in bytes (<c>0</c> uses the size of the largest member).
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Gets or sets the packing alignment of the union in bytes (<c>0</c> uses the default packing; valid non-zero values are powers of two from <c>1</c> to <c>128</c>).
    /// </summary>
    public int Pack { get; set; }
}
