using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Generates a generic zero-allocation, variable-length list struct backed by an inline buffer of <paramref name="capacity"/> elements.
/// </summary>
/// <param name="capacity">The maximum element capacity of the inline list (must be greater than zero).</param>
/// <remarks>
/// <para>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Sequential)]</c>, <c>[0..4): int _count</c> followed at <c>align_up(4, alignof(T))</c> by <c>T[capacity]</c>, total size <c>align_up(4 + pad + capacity * sizeof(T), max(4, alignof(T)))</c> (C ABI equivalent: <c>struct { int32_t count; T items[capacity]; }</c>; blittable when <c>T</c> is blittable).
/// </para>
/// <para>
/// For large capacities (<c>&gt; 64</c> bytes) on hot paths, prefer the span constructor <c>new(items)</c> over <c>FromSpan(items)</c> to initialize storage in place without return-buffer struct copying.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class InlineListAttribute(int capacity) : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets the maximum element capacity of the inline list.
    /// </summary>
    public int Capacity { get; } = capacity;
}
