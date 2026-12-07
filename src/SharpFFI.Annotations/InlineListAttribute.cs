using System.Diagnostics;

namespace SharpFFI.Annotations;

/// <summary>
/// Generates a generic zero-allocation, variable-length list struct backed by an inline buffer of <paramref name="capacity"/> elements.
/// </summary>
/// <param name="capacity">The maximum element capacity of the inline list (must be greater than zero).</param>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineListAttribute(int capacity) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the maximum element capacity of the inline list.
    /// </summary>
    public int Capacity { get; } = capacity;
}
