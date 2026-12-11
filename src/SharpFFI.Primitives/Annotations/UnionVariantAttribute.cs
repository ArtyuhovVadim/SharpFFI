using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Configures a nested <see langword="partial"/> variant struct inside a <see cref="TaggedCUnionAttribute"/> or <see cref="TaggedCUnionAttribute{TTag}"/> type.
/// </summary>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class UnionVariantAttribute : Attribute
{
    /// <summary>
    /// Initializes a new <see cref="UnionVariantAttribute"/> with default configuration.
    /// </summary>
    public UnionVariantAttribute()
    {
    }

    /// <summary>
    /// Initializes a new <see cref="UnionVariantAttribute"/> with an explicit discriminator enum or integer constant value.
    /// </summary>
    /// <param name="value">The discriminator enum member or integer constant value associated with this variant.</param>
    public UnionVariantAttribute(object value) => Value = value;

    /// <summary>
    /// Gets the explicit discriminator value assigned to this variant, or <see langword="null"/> when inferred automatically.
    /// </summary>
    public object? Value { get; }
}
