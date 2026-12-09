using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace SharpFFI.Generators.Core;

public static class DiagnosticDescriptors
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
        UnionMemberMissingGetterError
    ];
}
