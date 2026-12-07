using System.Diagnostics;

namespace SharpFFI.Annotations;

/// <summary>
/// Generates a generic fixed-capacity inline buffer struct of <paramref name="length"/> elements.
/// </summary>
/// <param name="length">The fixed number of elements in the buffer (must be greater than zero).</param>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineBufferAttribute(int length) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the fixed number of elements in the buffer.
    /// </summary>
    public int Length { get; } = length;
}
