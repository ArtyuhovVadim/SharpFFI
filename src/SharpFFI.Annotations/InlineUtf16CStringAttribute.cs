using System.Diagnostics;

namespace SharpFFI.Annotations;

/// <summary>
/// Generates a null-terminated inline UTF-16 C-string struct of fixed <paramref name="capacity"/> characters (including the trailing null terminator).
/// </summary>
/// <param name="capacity">The total inline UTF-16 character capacity, including the null terminator (must be greater than zero).</param>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineUtf16CStringAttribute(int capacity) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the total inline UTF-16 character capacity, including the trailing null terminator.
    /// </summary>
    public int Capacity { get; } = capacity;
}
