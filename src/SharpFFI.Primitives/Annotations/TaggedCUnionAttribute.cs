using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Specifies how the discriminator field and variant payloads are laid out in memory for a <see cref="TaggedCUnionAttribute"/> or <see cref="TaggedCUnionAttribute{TTag}"/> struct.
/// </summary>
public enum TaggedCUnionLayout
{
    /// <summary>
    /// Sequential layout: the discriminator field precedes the overlaid payload union (<c>struct { TTag Type; union { ... } payload; }</c>, matching C tagged structs and Rust <c>#[repr(C, ...)]</c>).
    /// </summary>
    Adjacent,

    /// <summary>
    /// Explicit overlay layout: the discriminator field and every non-empty variant start at byte offset <c>0</c> (matching C common-initial-sequence unions such as <c>SDL_Event</c>, <c>XEvent</c>, and <c>sockaddr</c>).
    /// </summary>
    Overlay
}

/// <summary>
/// Generates a blittable unmanaged tagged C-union struct backed by an auto-generated <see cref="byte"/> discriminator enum and nested <see langword="partial"/> variant structs.
/// </summary>
/// <remarks>
/// <para>
/// Nested <see langword="partial"/> <see langword="struct"/> and <see langword="partial"/> <see langword="record struct"/> declarations become union variants (all must be <see langword="unmanaged"/>); empty zero-field structs occupy no payload storage.
/// </para>
/// <para>
/// When compiling with C# 15+ against a target framework providing <c>System.Runtime.CompilerServices.UnionAttribute</c> and <c>IUnion</c> (such as <c>net11.0</c>), native non-boxing C# 15 union support is emitted automatically.
/// Prefer an exhaustive discard arm (<c>_ =&gt; ...</c>) over <c>null =&gt; ...</c> in C# 15 <see langword="switch"/> expressions to avoid an implicit <c>SwitchExpressionException</c> fallback copy, and prefer <c>switch (u.Type)</c> with <c>u.As*Ref()</c> for large payloads (<c>&gt; 16</c> bytes) on hot loops to inspect variants by reference with zero copying.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class TaggedCUnionAttribute : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets or sets the name of the generated <see langword="public readonly"/> discriminator field (defaults to <c>"Type"</c>).
    /// </summary>
    public string TypeFieldName { get; set; } = "Type";

    /// <summary>
    /// Gets or sets the name of the auto-generated nested discriminator enum (defaults to <c>"VariantType"</c>).
    /// </summary>
    public string EnumName { get; set; } = "VariantType";

    /// <summary>
    /// Gets or sets the binary memory layout strategy (defaults to <see cref="TaggedCUnionLayout.Adjacent"/>).
    /// </summary>
    public TaggedCUnionLayout Layout { get; set; } = TaggedCUnionLayout.Adjacent;

    /// <summary>
    /// Gets or sets whether the auto-generated discriminator enum reserves value <c>0</c> for <c>None</c> (defaults to <see langword="true"/>).
    /// </summary>
    public bool HasNone { get; set; } = true;

    /// <summary>
    /// Gets or sets the minimum total size of the union in bytes (<c>0</c> uses the natural layout size).
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Gets or sets the packing alignment of the union in bytes (<c>0</c> uses the default packing; valid non-zero values are powers of two from <c>1</c> to <c>128</c>).
    /// </summary>
    public int Pack { get; set; }
}

/// <summary>
/// Generates a blittable unmanaged tagged C-union struct backed by the specified discriminator type <typeparamref name="TTag"/> (an existing <see langword="enum"/> or an unmanaged integer primitive <see cref="byte"/>–<see cref="ulong"/>).
/// </summary>
/// <typeparam name="TTag">An existing unmanaged <see langword="enum"/> type to use directly as the discriminator, or an unmanaged integer primitive (<see cref="byte"/>, <see cref="sbyte"/>, <see cref="short"/>, <see cref="ushort"/>, <see cref="int"/>, <see cref="uint"/>, <see cref="long"/>, or <see cref="ulong"/>) used as the underlying type of the auto-generated discriminator enum.</typeparam>
/// <remarks>
/// <para>
/// Nested <see langword="partial"/> <see langword="struct"/> and <see langword="partial"/> <see langword="record struct"/> declarations become union variants (all must be <see langword="unmanaged"/>); empty zero-field structs occupy no payload storage.
/// </para>
/// <para>
/// When compiling with C# 15+ against a target framework providing <c>System.Runtime.CompilerServices.UnionAttribute</c> and <c>IUnion</c> (such as <c>net11.0</c>), native non-boxing C# 15 union support is emitted automatically.
/// Prefer an exhaustive discard arm (<c>_ =&gt; ...</c>) over <c>null =&gt; ...</c> in C# 15 <see langword="switch"/> expressions to avoid an implicit <c>SwitchExpressionException</c> fallback copy, and prefer <c>switch (u.Type)</c> with <c>u.As*Ref()</c> for large payloads (<c>&gt; 16</c> bytes) on hot loops to inspect variants by reference with zero copying.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class TaggedCUnionAttribute<TTag> : TypeGeneratorAttribute where TTag : unmanaged
{
    /// <summary>
    /// Gets or sets the name of the generated <see langword="public readonly"/> discriminator field (defaults to <c>"Type"</c>).
    /// </summary>
    public string TypeFieldName { get; set; } = "Type";

    /// <summary>
    /// Gets or sets the name of the auto-generated nested discriminator enum when <typeparamref name="TTag"/> is an integer primitive (defaults to <c>"VariantType"</c>).
    /// </summary>
    public string EnumName { get; set; } = "VariantType";

    /// <summary>
    /// Gets or sets the binary memory layout strategy (defaults to <see cref="TaggedCUnionLayout.Adjacent"/>).
    /// </summary>
    public TaggedCUnionLayout Layout { get; set; } = TaggedCUnionLayout.Adjacent;

    /// <summary>
    /// Gets or sets whether discriminator value <c>0</c> is reserved for the uninitialized / empty union state (<c>None</c> / <c>IsNone</c>, emitting <c>None = 0</c> when the discriminator enum is auto-generated; defaults to <see langword="true"/>).
    /// </summary>
    public bool HasNone { get; set; } = true;

    /// <summary>
    /// Gets or sets the minimum total size of the union in bytes (<c>0</c> uses the natural layout size).
    /// </summary>
    public int Size { get; set; }

    /// <summary>
    /// Gets or sets the packing alignment of the union in bytes (<c>0</c> uses the default packing; valid non-zero values are powers of two from <c>1</c> to <c>128</c>).
    /// </summary>
    public int Pack { get; set; }
}
