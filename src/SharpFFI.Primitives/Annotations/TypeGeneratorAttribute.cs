namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Serves as the base class for SharpFFI compile-time type-generation attributes.
/// </summary>
/// <remarks>
/// Distinct <see cref="TypeGeneratorAttribute"/> kinds are mutually exclusive on a single target struct;
/// attributes configured with <see cref="AttributeUsageAttribute.AllowMultiple"/> (such as <see cref="FunctionCallbackAttribute{TFunctionPointer}"/>)
/// may appear multiple times when all instances are of the same attribute kind.
/// </remarks>
public abstract class TypeGeneratorAttribute : Attribute;
