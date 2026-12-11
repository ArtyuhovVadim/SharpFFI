using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace SharpFFI.Generators.Core;

internal static class DiagnosticDescriptors
{
    public static readonly DiagnosticDescriptor InvalidInlineSizeError = new(
        id: "FFI0001",
        title: "Invalid inline length or capacity",
        messageFormat: "The length or capacity '{2}' specified in [{1}] on '{0}' must be greater than zero",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ForbiddenModifierError = new(
        id: "FFI0002",
        title: "Modifier is not allowed",
        messageFormat: "Type '{0}' decorated with [{1}] cannot be declared with the '{2}' modifier",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor RequiredModifierMissingError = new(
        id: "FFI0003",
        title: "Required modifier is missing",
        messageFormat: "Type '{0}' decorated with [{1}] must be declared with the '{2}' modifier",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EnclosingTypeMustBePartialError = new(
        id: "FFI0004",
        title: "Enclosing type must be partial",
        messageFormat: "Type '{0}' containing '{1}' must be declared with the 'partial' keyword",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidHandleTypeError = new(
        id: "FFI0005",
        title: "Invalid underlying handle type",
        messageFormat: "Type '{1}' is not a supported underlying handle type for '{0}'; use nint, nuint, byte, sbyte, short, ushort, int, uint, long, or ulong",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidTypeArityError = new(
        id: "FFI0006",
        title: "Invalid generic type parameter count",
        messageFormat: "Type '{0}' decorated with [{1}] must declare {2} generic type parameter(s), but declares {3}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor ConflictingAttributesError = new(
        id: "FFI0007",
        title: "Conflicting SharpFFI generator attributes",
        messageFormat: "Type '{0}' cannot be decorated with multiple SharpFFI generator attributes ([{1}] and [{2}])",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidUnionLayoutError = new(
        id: "FFI0008",
        title: "Invalid union layout configuration",
        messageFormat: "Union '{0}' has an invalid layout configuration: {1}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor UnionFieldNotAllowedError = new(
        id: "FFI0009",
        title: "Instance field is not allowed in union",
        messageFormat: "Union '{0}' cannot declare instance field or auto-property '{1}'; declare union members as 'partial' properties instead",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EmptyUnionError = new(
        id: "FFI0010",
        title: "Union declares no members",
        messageFormat: "Union '{0}' must declare at least one instance 'partial' property",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor NonUnmanagedUnionMemberError = new(
        id: "FFI0011",
        title: "Union member type must be unmanaged",
        messageFormat: "Union member '{0}.{1}' has type '{2}', which is not an unmanaged type",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor UnionMemberMissingGetterError = new(
        id: "FFI0012",
        title: "Union member must declare a getter",
        messageFormat: "Union member '{0}.{1}' must declare a 'get' accessor",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidUnionTagTypeError = new(
        id: "FFI0013",
        title: "Invalid tagged union discriminator type",
        messageFormat: "Type '{1}' is not a supported discriminator type for tagged union '{0}'; use an enum or byte, sbyte, short, ushort, int, uint, long, or ulong",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidUnionVariantTagError = new(
        id: "FFI0014",
        title: "Invalid or duplicate tagged union variant discriminator",
        messageFormat: "Tagged union variant '{0}.{1}' has an invalid discriminator configuration: {2}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EmptyTaggedCUnionError = new(
        id: "FFI0015",
        title: "Tagged C-union declares no variants",
        messageFormat: "Tagged C-union '{0}' must declare at least one nested 'partial' struct variant",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidOverlayVariantPrefixError = new(
        id: "FFI0016",
        title: "Overlay union variant must start with discriminator field",
        messageFormat: "Overlay tagged union variant '{0}.{1}' must begin with a field of discriminator type '{2}' at offset 0",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidBitfieldStorageTypeError = new(
        id: "FFI0017",
        title: "Invalid bitfield storage type",
        messageFormat: "Type '{1}' is not a supported storage type for bitfield '{0}'; use byte, ushort, uint, or ulong",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor BitfieldFieldNotAllowedError = new(
        id: "FFI0018",
        title: "Manual field or layout attribute is not allowed in bitfield",
        messageFormat: "Bitfield '{0}' cannot declare '{1}' manually; declare bitfield members as 'partial' properties with [Bits] instead",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor EmptyBitfieldError = new(
        id: "FFI0019",
        title: "Bitfield declares no bit properties",
        messageFormat: "Bitfield '{0}' must declare at least one instance 'partial' property decorated with [Bits]",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidBitfieldMemberError = new(
        id: "FFI0020",
        title: "Invalid bitfield property declaration",
        messageFormat: "Bitfield property '{0}.{1}' is invalid: {2}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidBitfieldRangeError = new(
        id: "FFI0021",
        title: "Invalid bitfield width or offset",
        messageFormat: "Bitfield property '{0}.{1}' has an invalid bit range: {2}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor OverlappingBitfieldRangeError = new(
        id: "FFI0022",
        title: "Overlapping bitfield ranges",
        messageFormat: "Bitfield property '{0}.{1}' (bits [{2}..{3})) overlaps with '{4}' (bits [{5}..{6})); set AllowOverlapping = true to allow aliased bit views",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor UnsafeBlocksRequiredError = new(
        id: "FFI0023",
        title: "Unsafe code blocks must be enabled",
        messageFormat: "Type '{0}' decorated with [{1}] requires '<AllowUnsafeBlocks>true</AllowUnsafeBlocks>' in the project configuration",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor DisableRuntimeMarshallingRequiredError = new(
        id: "FFI0024",
        title: "DisableRuntimeMarshalling assembly attribute is required",
        messageFormat: "Type '{0}' decorated with [{1}] requires '[assembly: DisableRuntimeMarshalling]' on the target assembly",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor UnsupportedInteropTypeError = new(
        id: "FFI0025",
        title: "Type is not supported for unmanaged interop",
        messageFormat: "'{1}' in '{0}' has type '{2}' which is not supported: {3}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor FunctionPointerMemberNotAllowedError = new(
        id: "FFI0026",
        title: "Manual field or layout attribute is not allowed in function pointer",
        messageFormat: "Function pointer '{0}' cannot declare '{1}' manually; declare only a single instance 'partial' method named 'Invoke'",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidFunctionPointerInvokeMethodError = new(
        id: "FFI0027",
        title: "Invalid or missing Invoke partial method in function pointer",
        messageFormat: "Function pointer '{0}' must declare a single non-static, non-generic 'partial' method named 'Invoke': {1}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor FunctionCallbackMemberNotAllowedError = new(
        id: "FFI0028",
        title: "Manual field or layout attribute is not allowed in function callback",
        messageFormat: "Function callback '{0}' cannot declare '{1}' manually; callbacks are stateless and must declare only a single 'static' method named 'Invoke'",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidFunctionCallbackTargetError = new(
        id: "FFI0029",
        title: "Invalid target function pointer type in [FunctionCallback]",
        messageFormat: "Target type '{1}' in [FunctionCallback] on '{0}' is invalid: {2}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor InvalidFunctionCallbackInvokeMethodError = new(
        id: "FFI0030",
        title: "Invalid or missing static Invoke method in function callback",
        messageFormat: "Function callback '{0}' has an invalid 'Invoke' declaration: {1}",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static readonly DiagnosticDescriptor RefLikeElementTypeNotAllowedError = new(
        id: "FFI0031",
        title: "Ref-like element type is not allowed",
        messageFormat: "Type parameter '{1}' on '{0}' decorated with [{2}] cannot declare 'allows ref struct' because inline array storage does not support ref-like element types",
        category: "Design",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true);

    public static ImmutableArray<DiagnosticDescriptor> All { get; } =
    [
        InvalidInlineSizeError,
        ForbiddenModifierError,
        RequiredModifierMissingError,
        EnclosingTypeMustBePartialError,
        InvalidHandleTypeError,
        InvalidTypeArityError,
        ConflictingAttributesError,
        InvalidUnionLayoutError,
        UnionFieldNotAllowedError,
        EmptyUnionError,
        NonUnmanagedUnionMemberError,
        UnionMemberMissingGetterError,
        InvalidUnionTagTypeError,
        InvalidUnionVariantTagError,
        EmptyTaggedCUnionError,
        InvalidOverlayVariantPrefixError,
        InvalidBitfieldStorageTypeError,
        BitfieldFieldNotAllowedError,
        EmptyBitfieldError,
        InvalidBitfieldMemberError,
        InvalidBitfieldRangeError,
        OverlappingBitfieldRangeError,
        UnsafeBlocksRequiredError,
        DisableRuntimeMarshallingRequiredError,
        UnsupportedInteropTypeError,
        FunctionPointerMemberNotAllowedError,
        InvalidFunctionPointerInvokeMethodError,
        FunctionCallbackMemberNotAllowedError,
        InvalidFunctionCallbackTargetError,
        InvalidFunctionCallbackInvokeMethodError,
        RefLikeElementTypeNotAllowedError
    ];
}
