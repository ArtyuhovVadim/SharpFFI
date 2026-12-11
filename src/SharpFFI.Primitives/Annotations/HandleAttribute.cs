using System.Diagnostics;
using System.Numerics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Specifies the accessibility of the generated single-argument raw handle constructor.
/// </summary>
public enum DefaultHandleCtor
{
    /// <summary>Do not generate a raw-value constructor.</summary>
    None,

    /// <summary>Generate a <see langword="private"/> raw-value constructor.</summary>
    Private,

    /// <summary>Generate an <see langword="internal"/> raw-value constructor.</summary>
    Internal,

    /// <summary>Generate a <see langword="public"/> raw-value constructor.</summary>
    Public
}

/// <summary>
/// Generates a strongly-typed opaque handle struct backed by <see cref="nint"/>.
/// </summary>
/// <remarks>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Sequential)]</c>, <c>sizeof == sizeof(nint)</c> (<c>8</c> bytes on 64-bit, <c>4</c> bytes on 32-bit), single field <c>[0..sizeof(nint)): nint Value</c> (blittable when not a <see langword="ref struct"/>, C ABI equivalent: <c>void*</c> / <c>intptr_t</c>).
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class HandleAttribute : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets or sets the visibility of the generated raw-value constructor (defaults to <see cref="DefaultHandleCtor.None"/>).
    /// </summary>
    public DefaultHandleCtor Ctor { get; set; } = DefaultHandleCtor.None;
}

/// <summary>
/// Generates a strongly-typed opaque handle struct backed by the primitive integer type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The underlying unmanaged integer type (<see cref="nint"/>, <see cref="nuint"/>, <see cref="byte"/>, <see cref="sbyte"/>, <see cref="short"/>, <see cref="ushort"/>, <see cref="int"/>, <see cref="uint"/>, <see cref="long"/>, or <see cref="ulong"/>).</typeparam>
/// <remarks>
/// Generated binary layout: <c>[StructLayout(LayoutKind.Sequential)]</c>, <c>sizeof == sizeof(T)</c>, <c>alignof == alignof(T)</c>, single field <c>[0..sizeof(T)): T Value</c> (blittable when not a <see langword="ref struct"/>).
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class HandleAttribute<T> : TypeGeneratorAttribute where T : unmanaged, IBinaryInteger<T>
{
    /// <summary>
    /// Gets or sets the visibility of the generated raw-value constructor (defaults to <see cref="DefaultHandleCtor.None"/>).
    /// </summary>
    public DefaultHandleCtor Ctor { get; set; } = DefaultHandleCtor.None;
}
