using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public enum HandleCtorKind
{
    None,
    Private,
    Internal,
    Public
}

public readonly record struct HandleContext(
    TargetStructInfo Target,
    HandleCtorKind Ctor,
    string UnderlyingTypeKeyword,
    bool IsPointerLike);

public sealed class HandleSpec : TypeGenerationSpec<HandleContext>
{
    public static readonly HandleSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute")
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword),

        new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute`1")
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword)
    ];

    private static bool TryResolveUnderlyingType(ITypeSymbol typeSymbol, out string keyword, out bool isPointerLike)
    {
        var resolved = typeSymbol.SpecialType switch
        {
            SpecialType.System_IntPtr => ("nint", true),
            SpecialType.System_UIntPtr => ("nuint", true),
            SpecialType.System_Byte => ("byte", false),
            SpecialType.System_SByte => ("sbyte", false),
            SpecialType.System_Int16 => ("short", false),
            SpecialType.System_UInt16 => ("ushort", false),
            SpecialType.System_Int32 => ("int", false),
            SpecialType.System_UInt32 => ("uint", false),
            SpecialType.System_Int64 => ("long", false),
            SpecialType.System_UInt64 => ("ulong", false),
            _ => ((string Keyword, bool IsPointerLike)?)null
        };

        (keyword, isPointerLike) = resolved ?? ("nint", true);
        return resolved.HasValue;
    }

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        if (attribute.AttributeClass is not { IsGenericType: true, TypeArguments.Length: 1 } genericClass)
            return;

        var typeArgument = genericClass.TypeArguments[0];
        if (typeArgument.TypeKind == TypeKind.Error || TryResolveUnderlyingType(typeArgument, out _, out _))
            return;

        var symbol = (INamedTypeSymbol)context.Symbol;
        var location = attribute.GetTypeArgumentLocation(0, symbol, context.CancellationToken);

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.InvalidHandleTypeError,
            location,
            symbol.Name,
            typeArgument.GetShortName()));
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in HandleContext context, CancellationToken token) =>
        !string.IsNullOrEmpty(context.UnderlyingTypeKeyword);

    public override HandleContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var attribute = generatorContext.Attributes[0];
        var ctor = HandleCtorKind.None;

        foreach (var pair in attribute.NamedArguments)
        {
            if (pair is { Key: "Ctor", Value.Value: int intValue and >= (int)HandleCtorKind.None and <= (int)HandleCtorKind.Public })
                ctor = (HandleCtorKind)intValue;
        }

        if (attribute.AttributeClass is { IsGenericType: true, TypeArguments.Length: 1 } genericClass)
        {
            return TryResolveUnderlyingType(genericClass.TypeArguments[0], out var keyword, out var isPointerLike)
                ? new HandleContext(target, ctor, keyword, isPointerLike)
                : new HandleContext(target, ctor, string.Empty, IsPointerLike: false);
        }

        return new HandleContext(target, ctor, "nint", IsPointerLike: true);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class HandleGenerator() : TypeGenerator<HandleContext>(HandleSpec.Instance)
{
    private static string GenerateStructSourceCode(HandleContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var underlyingType = context.UnderlyingTypeKeyword;
        var defaultInterpolation = FormatDefaultInterpolation(target.DisplayName, context.IsPointerLike);
        var unformattedFallback = FormatUnformattedFallback(defaultInterpolation, context.IsPointerLike);

        return target.FormatSourceFile(
            usings: """
                using System;
                using System.Diagnostics;
                using System.Numerics;
                using System.Runtime.CompilerServices;
                using System.Runtime.InteropServices;
                using System.Text.Unicode;
                """,
            docComment: $"""
                /// <remarks>
                /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
                /// <c>sizeof == sizeof({underlyingType})</c>, <c>alignof == alignof({underlyingType})</c>, single field <c>[0..sizeof({underlyingType})): {underlyingType} Handle</c>.
                /// </remarks>
                """,
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"""
                readonly partial struct {name} :
                    IEquatable<{name}>,
                    IComparable<{name}>,
                    IComparable,
                    IComparisonOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable
                """,
            members:
            [
                $"""
                public readonly {underlyingType} Handle;

                public static {name} Null => default;
                """,
                GetConstructorSection(rawName, underlyingType, context.Ctor),
                $$"""
                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Handle == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals({{name}} other) => Handle == other.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override bool Equals(object? obj) => obj is {{name}} other && Equals(other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override int GetHashCode() => Handle.GetHashCode();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public int CompareTo({{name}} other) => (Handle > other.Handle ? 1 : 0) - (Handle < other.Handle ? 1 : 0);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public int CompareTo(object? obj)
                {
                    if (obj is null)
                        return 1;

                    return obj is {{name}} other ? CompareTo(other) : throw new ArgumentException("Object must be of type {{rawName}}", nameof(obj));
                }

                public override string ToString() => $"{{defaultInterpolation}}";

                public string ToString(string? format, IFormatProvider? formatProvider = null) =>
                    string.IsNullOrEmpty(format) ? {{unformattedFallback}} : Handle.ToString(format, formatProvider);

                public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
                    format.IsEmpty ? MemoryExtensions.TryWrite(destination, provider, $"{{defaultInterpolation}}", out charsWritten) : Handle.TryFormat(destination, out charsWritten, format, provider);

                public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
                    format.IsEmpty ? Utf8.TryWrite(utf8Destination, provider, $"{{defaultInterpolation}}", out bytesWritten) : Handle.TryFormat(utf8Destination, out bytesWritten, format, provider);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !({{name}} value) => value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator true({{name}} value) => !value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator false({{name}} value) => value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator ==({{name}} left, {{name}} right) => left.Handle == right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !=({{name}} left, {{name}} right) => left.Handle != right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator <({{name}} left, {{name}} right) => left.Handle < right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator >({{name}} left, {{name}} right) => left.Handle > right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator <=({{name}} left, {{name}} right) => left.Handle <= right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator >=({{name}} left, {{name}} right) => left.Handle >= right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {{underlyingType}}({{name}} handle) => handle.Handle;
                """
            ]);
    }

    private static string GenerateRefStructSourceCode(HandleContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var underlyingType = context.UnderlyingTypeKeyword;
        var defaultInterpolation = FormatDefaultInterpolation(target.DisplayName, context.IsPointerLike);
        var unformattedFallback = FormatUnformattedFallback(defaultInterpolation, context.IsPointerLike);

        return target.FormatSourceFile(
            usings: """
                using System;
                using System.ComponentModel;
                using System.Diagnostics;
                using System.Runtime.CompilerServices;
                using System.Runtime.InteropServices;
                using System.Text.Unicode;
                """,
            docComment: $"""
                /// <remarks>
                /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, stack-only <see langword="ref struct"/>):</b>
                /// <c>sizeof == sizeof({underlyingType})</c>, <c>alignof == alignof({underlyingType})</c>, single field <c>[0..sizeof({underlyingType})): {underlyingType} Handle</c>.
                /// </remarks>
                """,
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            extraDirectives: "#pragma warning disable CS0809",
            typeHeader: $"""
                readonly ref partial struct {name} :
                    IEquatable<{name}>,
                    IComparable<{name}>,
                    ISpanFormattable,
                    IUtf8SpanFormattable
                """,
            members:
            [
                $"""
                public readonly {underlyingType} Handle;

                public static {name} Null => default;
                """,
                GetConstructorSection(rawName, underlyingType, context.Ctor),
                $$"""
                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Handle == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals({{name}} other) => Handle == other.Handle;

                [EditorBrowsable(EditorBrowsableState.Never)]
                [Obsolete("Equals(object) on ref struct is not supported.", true)]
                public override bool Equals(object? obj) => throw new NotSupportedException();

                [EditorBrowsable(EditorBrowsableState.Never)]
                [Obsolete("GetHashCode() on ref struct is not supported.", true)]
                public override int GetHashCode() => throw new NotSupportedException();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public int CompareTo({{name}} other) => (Handle > other.Handle ? 1 : 0) - (Handle < other.Handle ? 1 : 0);

                public override string ToString() => $"{{defaultInterpolation}}";

                public string ToString(string? format, IFormatProvider? formatProvider = null) =>
                    string.IsNullOrEmpty(format) ? {{unformattedFallback}} : Handle.ToString(format, formatProvider);

                public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
                    format.IsEmpty ? MemoryExtensions.TryWrite(destination, provider, $"{{defaultInterpolation}}", out charsWritten) : Handle.TryFormat(destination, out charsWritten, format, provider);

                public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) =>
                    format.IsEmpty ? Utf8.TryWrite(utf8Destination, provider, $"{{defaultInterpolation}}", out bytesWritten) : Handle.TryFormat(utf8Destination, out bytesWritten, format, provider);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !({{name}} value) => value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator true({{name}} value) => !value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator false({{name}} value) => value.IsNull;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator ==({{name}} left, {{name}} right) => left.Handle == right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !=({{name}} left, {{name}} right) => left.Handle != right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator <({{name}} left, {{name}} right) => left.Handle < right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator >({{name}} left, {{name}} right) => left.Handle > right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator <=({{name}} left, {{name}} right) => left.Handle <= right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator >=({{name}} left, {{name}} right) => left.Handle >= right.Handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {{underlyingType}}({{name}} handle) => handle.Handle;
                """
            ]);
    }

    private static string GetConstructorSection(string rawName, string underlyingType, HandleCtorKind ctor)
    {
        var visibility = ctor switch
        {
            HandleCtorKind.Private => "private",
            HandleCtorKind.Internal => "internal",
            HandleCtorKind.Public => "public",
            _ => null
        };

        if (visibility is null)
            return string.Empty;

        return $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {visibility} {rawName}({underlyingType} handle) => Handle = handle;
            """;
    }

    private static string FormatDefaultInterpolation(string displayName, bool isPointerLike) =>
        isPointerLike ? $"{displayName}(0x{{Handle:X}})" : $"{displayName}({{Handle}})";

    private static string FormatUnformattedFallback(string defaultInterpolation, bool isPointerLike) =>
        isPointerLike ? "ToString()" : $"string.Create(formatProvider, $\"{defaultInterpolation}\")";

    protected override string GenerateSource(HandleContext context) =>
        context.Target.IsRefLike
            ? GenerateRefStructSourceCode(context)
            : GenerateStructSourceCode(context);
}
