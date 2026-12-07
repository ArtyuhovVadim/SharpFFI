using System.Diagnostics;

namespace SharpFFI.Annotations;

/// <summary>
/// Generates a generic fixed-capacity inline buffer struct of <paramref name="length"/> elements.
/// </summary>
/// <param name="length">The fixed number of elements in the buffer (must be greater than zero).</param>
/// <remarks>
/// Generated binary layout: <c>[InlineArray(length)]</c>, <c>sizeof == length * sizeof(T)</c>, <c>alignof == alignof(T)</c>, contiguous storage <c>[0..length * sizeof(T)): T[length]</c> (C ABI equivalent: <c>T items[length]</c>; blittable when <c>T</c> is blittable).
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineBufferAttribute(int length) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the fixed number of elements in the buffer.
    /// </summary>
    public int Length { get; } = length;
}
