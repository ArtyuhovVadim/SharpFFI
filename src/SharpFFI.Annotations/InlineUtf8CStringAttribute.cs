using System.Diagnostics;

namespace SharpFFI.Annotations;

/// <summary>
/// Generates a null-terminated inline UTF-8 C-string struct of fixed <paramref name="capacity"/> bytes (including the trailing null terminator).
/// </summary>
/// <param name="capacity">The total inline byte capacity, including the null terminator (must be greater than zero).</param>
/// <remarks>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Sequential)]</c> + <c>[InlineArray(capacity)]</c>, <c>sizeof == capacity</c> bytes, <c>alignof == 1</c> byte, storage <c>[0..capacity): byte[capacity]</c> (<c>MaxByteLength == capacity - 1</c> + trailing <c>'\0'</c>, blittable, C ABI equivalent: <c>char value[capacity]</c>).
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineUtf8CStringAttribute(int capacity) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the total inline byte capacity, including the trailing null terminator.
    /// </summary>
    public int Capacity { get; } = capacity;
}
