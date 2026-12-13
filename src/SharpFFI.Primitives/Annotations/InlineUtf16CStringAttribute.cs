using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Generates a null-terminated inline UTF-16 C-string struct of fixed <paramref name="capacity"/> characters (including the trailing null terminator).
/// </summary>
/// <param name="capacity">The total inline UTF-16 character capacity, including the null terminator (must be greater than zero).</param>
/// <remarks>
/// <para>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Sequential)]</c> + <c>[InlineArray(capacity)]</c> over blittable <c>ushort</c> code units, <c>sizeof == capacity * 2</c> bytes, <c>alignof == 2</c> bytes, storage <c>[0..capacity * 2): ushort[capacity]</c> (<c>MaxCharLength == capacity - 1</c> + trailing <c>'\0'</c>, blittable, C ABI equivalent: <c>char16_t value[capacity]</c> / Windows <c>WCHAR value[capacity]</c>).
/// </para>
/// <para>
/// For large capacities (<c>&gt; 32</c> characters) on hot paths, prefer in-place <c>From*(..., out var result)</c> / <c>TryFrom*(..., out var result)</c> overloads or mutable <c>Set*</c> / <c>TryWrite</c> (and <c>[module: SkipLocalsInit]</c> in consumer assemblies) to write directly in place without return-buffer struct copying.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineUtf16CStringAttribute(int capacity) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the total inline UTF-16 character capacity, including the trailing null terminator.
    /// </summary>
    public int Capacity { get; } = capacity;
}
