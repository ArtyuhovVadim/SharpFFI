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

    public static ImmutableArray<DiagnosticDescriptor> All { get; } =
    [
        InvalidInlineSizeError,
        ForbiddenModifierError,
        RequiredModifierMissingError,
        EnclosingTypeMustBePartialError,
        InvalidHandleTypeError,
        InvalidTypeArityError,
        ConflictingAttributesError
    ];
}
