using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public readonly record struct CUnionMemberInfo(
    string Name,
    string TypeFullName,
    string TypeShortName,
    string Accessibility,
    RefKind RefKind,
    bool HasGetter,
    bool HasSetter,
    bool IsInitOnly,
    bool IsReadOnly,
    bool IsGetterReadOnly,
    bool IsPointerType,
    bool IsUtf8SpanFormattable);

public readonly record struct CUnionContext(
    TargetStructInfo Target,
    int Size,
    int Pack,
    EquatableArray<CUnionMemberInfo> Members);

public sealed class CUnionSpec : TypeGenerationSpec<CUnionContext>
{
    public static readonly CUnionSpec Instance = new();

    private const string StructLayoutAttributeFullName = "System.Runtime.InteropServices.StructLayoutAttribute";

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.CUnionAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    private static (int Size, int Pack) ReadLayoutArguments(AttributeData attribute)
    {
        var size = 0;
        var pack = 0;

        foreach (var pair in attribute.NamedArguments)
        {
            if (pair is { Key: "Size", Value.Value: int sizeValue })
                size = sizeValue;
            else if (pair is { Key: "Pack", Value.Value: int packValue })
                pack = packValue;
        }

        return (size, pack);
    }

    private static bool IsValidPack(int pack) => pack is 0 or 1 or 2 or 4 or 8 or 16 or 32 or 64 or 128;

    private static bool HasStructLayoutAttribute(INamedTypeSymbol symbol) =>
        symbol.GetAttributes().Any(static attr => attr.AttributeClass?.ToDisplayString() == StructLayoutAttributeFullName);

    private static bool AreMembersValid(INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.GetMembers())
        {
            switch (member)
            {
                case IFieldSymbol { IsStatic: false, IsConst: false } field when !field.IsImplicitlyDeclared || field.AssociatedSymbol is IPropertySymbol or IEventSymbol:
                case IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop when prop.Type.TypeKind == TypeKind.Error || !prop.Type.IsUnmanagedType || prop.GetMethod is null:
                    return false;
            }
        }

        return true;
    }

    private static Location GetPropertyTypeLocation(IPropertySymbol property, CancellationToken cancellationToken)
    {
        if (property.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) is PropertyDeclarationSyntax propSyntax)
            return propSyntax.Type.GetLocation();

        return property.Locations.FirstOrDefault() ?? Location.None;
    }

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var cancellationToken = context.CancellationToken;
        var (size, pack) = ReadLayoutArguments(attribute);

        if (size < 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                attribute.GetNamedArgumentLocation("Size", symbol, cancellationToken),
                symbol.Name,
                $"Size '{size}' must be non-negative"));
        }

        if (!IsValidPack(pack))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                attribute.GetNamedArgumentLocation("Pack", symbol, cancellationToken),
                symbol.Name,
                $"Pack '{pack}' must be 0 or a power of two between 1 and 128"));
        }

        foreach (var attr in symbol.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() != StructLayoutAttributeFullName)
                continue;

            var location = attr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                location,
                symbol.Name,
                "cannot declare [StructLayout] manually because [CUnion] generates [StructLayout(LayoutKind.Explicit)]"));
        }

        var memberCount = 0;

        foreach (var member in symbol.GetMembers())
        {
            if (member is IFieldSymbol { IsStatic: false, IsConst: false } field)
            {
                var target = !field.IsImplicitlyDeclared ? field : field.AssociatedSymbol as IPropertySymbol ?? (ISymbol?)(field.AssociatedSymbol as IEventSymbol);

                if (target is not null)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.UnionFieldNotAllowedError,
                        target.Locations.FirstOrDefault() ?? Location.None,
                        symbol.Name,
                        target.Name));
                }

                continue;
            }

            if (member is not IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop)
                continue;

            memberCount++;

            if (prop.Type.TypeKind != TypeKind.Error && !prop.Type.IsUnmanagedType)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.NonUnmanagedUnionMemberError,
                    GetPropertyTypeLocation(prop, cancellationToken),
                    symbol.Name,
                    prop.Name,
                    prop.Type.GetShortName()));
            }

            if (prop.GetMethod is null)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.UnionMemberMissingGetterError,
                    prop.Locations.FirstOrDefault() ?? Location.None,
                    symbol.Name,
                    prop.Name));
            }
        }

        if (memberCount == 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.EmptyUnionError,
                symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name));
        }
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in CUnionContext context, CancellationToken token)
    {
        if (context.Size < 0 || !IsValidPack(context.Pack) || context.Members.IsEmpty)
            return false;

        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        return !HasStructLayoutAttribute(symbol) && AreMembersValid(symbol);
    }

    public override CUnionContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];
        var (size, pack) = ReadLayoutArguments(attribute);
        var builder = ImmutableArray.CreateBuilder<CUnionMemberInfo>();

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop)
                continue;

            var propSyntax = prop.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as PropertyDeclarationSyntax;
            var isPropertyReadOnly = propSyntax?.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) == true;
            var isGetterReadOnly = !target.IsReadOnly && !isPropertyReadOnly && prop.GetMethod?.IsReadOnly == true;
            var isPointerType = prop.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer;
            var isUtf8SpanFormattable = isPointerType ||
                prop.Type.AllInterfaces.Any(static i =>
                    i.Name == "IUtf8SpanFormattable" &&
                    i.ContainingNamespace is { IsGlobalNamespace: false } ns &&
                    ns.ToDisplayString() == "System");

            builder.Add(new CUnionMemberInfo(
                Name: prop.Name,
                TypeFullName: prop.Type.GetFullyQualifiedName(),
                TypeShortName: prop.Type.GetShortName(),
                Accessibility: prop.DeclaredAccessibility.FormatAccessibility(),
                RefKind: prop.RefKind,
                HasGetter: prop.GetMethod is not null,
                HasSetter: prop.SetMethod is not null,
                IsInitOnly: prop.SetMethod?.IsInitOnly == true,
                IsReadOnly: isPropertyReadOnly,
                IsGetterReadOnly: isGetterReadOnly,
                IsPointerType: isPointerType,
                IsUtf8SpanFormattable: isUtf8SpanFormattable));
        }

        return new CUnionContext(target, size, pack, new EquatableArray<CUnionMemberInfo>(builder.ToImmutable()));
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class CUnionGenerator() : TypeGenerator<CUnionContext>(CUnionSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.Diagnostics;
        using System.Diagnostics.CodeAnalysis;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        using System.Text.Unicode;
        using SharpFFI.Primitives.Helpers;
        """;

    private static string FormatStructLayoutAttribute(int size, int pack) => (size, pack) switch
    {
        ( > 0, > 0) => $"[StructLayout(LayoutKind.Explicit, Size = {size}, Pack = {pack})]",
        ( > 0, _) => $"[StructLayout(LayoutKind.Explicit, Size = {size})]",
        (_, > 0) => $"[StructLayout(LayoutKind.Explicit, Pack = {pack})]",
        _ => "[StructLayout(LayoutKind.Explicit)]"
    };

    private static string FormatLayoutDocComment(CUnionContext context)
    {
        var layoutExtra = (context.Size, context.Pack) switch
        {
            ( > 0, > 0) => $", Size = {context.Size}, Pack = {context.Pack}",
            ( > 0, _) => $", Size = {context.Size}",
            (_, > 0) => $", Pack = {context.Pack}",
            _ => string.Empty
        };

        var membersList = string.Join(
            ", ",
            context.Members.Select(static m => $"<c>{EscapeXml(m.TypeShortName)} {m.Name}</c>"));

        return $"""
            /// <remarks>
            /// <b>Memory layout (<see cref="LayoutKind.Explicit"/>{layoutExtra}, blittable):</b>
            /// overlaid members at offset <c>0</c>: {membersList}.
            /// </remarks>
            """;
    }

    private static string FormatTypeHeader(TargetStructInfo target, bool hasPointerMembers, bool supportsUtf8Format)
    {
        var ro = target.IsReadOnly ? "readonly " : string.Empty;
        var uns = hasPointerMembers ? "unsafe " : string.Empty;
        var name = target.DeclarationName;

        return supportsUtf8Format
            ? $"""
                {ro}{uns}partial struct {name} :
                    IEquatable<{name}>,
                    IEqualityOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable
                """
            : $"""
                {ro}{uns}partial struct {name} :
                    IEquatable<{name}>,
                    IEqualityOperators<{name}, {name}, bool>,
                    ISpanFormattable
                """;
    }

    private static string GetFieldsSection(EquatableArray<CUnionMemberInfo> members, bool isReadOnly)
    {
        var ro = isReadOnly ? "readonly " : string.Empty;
        return string.Join(
            "\n\n",
            members.Select(m => $"""
                [FieldOffset(0)]
                private {ro}{m.TypeFullName} __{m.Name};
                """));
    }

    private static string GetStaticFactoriesSection(string name, EquatableArray<CUnionMemberInfo> members, bool isReadOnly) =>
        string.Join(
            "\n\n",
            members.Select(m =>
            {
                var paramDecl = m.IsPointerType ? $"{m.TypeFullName} value" : $"scoped in {m.TypeFullName} value";
                var sizeType = m.IsPointerType ? "nint" : m.TypeFullName;
                var assignStmt = isReadOnly switch
                {
                    true when m.IsPointerType => $"*({m.TypeFullName}*)&result = value;",
                    true => $"Unsafe.AsRef(in result.__{m.Name}) = value;",
                    _ => $"result.__{m.Name} = value;"
                };

                return $$"""
                         [MethodImpl(MethodImplOptions.AggressiveInlining)]
                         {{m.Accessibility}} static {{name}} From{{m.Name}}({{paramDecl}})
                         {
                             {{name}} result;
                             if (Unsafe.SizeOf<{{sizeType}}>() < Unsafe.SizeOf<{{name}}>())
                                 result = default;
                             else
                                 Unsafe.SkipInit(out result);

                             {{assignStmt}}
                             return result;
                         }
                         """;
            }));

    private static string GetPropertiesSection(EquatableArray<CUnionMemberInfo> members, bool isStructReadOnly) =>
        string.Join(
            "\n\n",
            members.Select(m =>
            {
                var refPrefix = m.RefKind switch
                {
                    RefKind.Ref => "ref ",
                    RefKind.RefReadOnly => "ref readonly ",
                    _ => string.Empty
                };
                var propReadOnly = !isStructReadOnly && m.IsReadOnly ? "readonly " : string.Empty;
                var getterReadOnly = !isStructReadOnly && m is { IsReadOnly: false, IsGetterReadOnly: true } ? "readonly " : string.Empty;

                if (m.RefKind is RefKind.Ref or RefKind.RefReadOnly)
                {
                    return $$"""
                        [UnscopedRef]
                        {{m.Accessibility}} {{propReadOnly}}partial {{refPrefix}}{{m.TypeFullName}} {{m.Name}}
                        {
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {{getterReadOnly}}get => ref __{{m.Name}};
                        }
                        """;
                }

                if (m.HasSetter)
                {
                    var setKeyword = m.IsInitOnly ? "init" : "set";
                    return $$"""
                        {{m.Accessibility}} {{propReadOnly}}partial {{m.TypeFullName}} {{m.Name}}
                        {
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {{getterReadOnly}}get => __{{m.Name}};
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {{setKeyword}} => __{{m.Name}} = value;
                        }
                        """;
                }

                return $$"""
                    {{m.Accessibility}} {{propReadOnly}}partial {{m.TypeFullName}} {{m.Name}}
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{getterReadOnly}}get => __{{m.Name}};
                    }
                    """;
            }));

    private static string GetRefAccessorsSection(EquatableArray<CUnionMemberInfo> members, bool isReadOnly)
    {
        var refReturn = isReadOnly ? "ref readonly " : "ref ";
        return string.Join(
            "\n\n",
            members
                .Where(static m => m.RefKind == RefKind.None)
                .Select(m => $"""
                    [UnscopedRef]
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {m.Accessibility} {refReturn}{m.TypeFullName} As{m.Name}Ref() => ref __{m.Name};
                    """));
    }

    private static string FormatToStringInterpolation(TargetStructInfo target, EquatableArray<CUnionMemberInfo> members)
    {
        var items = string.Join(", ", members.Select(static m => m.IsPointerType ? $"{m.Name}: 0x{{(nuint)__{m.Name}:X}}" : $"{m.Name}: {{__{m.Name}}}"));

        return $"{target.DisplayName}({items})";
    }

    private static string GetOperatorMembers(string name) =>
        $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, in {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, in {name} right) => !left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator ==({name} left, {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator !=({name} left, {name} right) => !left.Equals(in right);
            """;

    private static string EscapeXml(string text) => text.Replace("<", "&lt;").Replace(">", "&gt;");

    protected override string GenerateSource(CUnionContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var ro = target.IsReadOnly ? string.Empty : "readonly ";
        var hasPointerMembers = context.Members.Any(static m => m.IsPointerType);
        var supportsUtf8Format = context.Members.All(static m => m.IsUtf8SpanFormattable);
        var toStringInterpolation = FormatToStringInterpolation(target, context.Members);

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: FormatLayoutDocComment(context),
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                FormatStructLayoutAttribute(context.Size, context.Pack),
                target.SkipLocalsInitAttribute
            ],
            typeHeader: FormatTypeHeader(target, hasPointerMembers, supportsUtf8Format),
            members:
            [
                GetFieldsSection(context.Members, target.IsReadOnly),
                $"public static {name} Zero => default;",
                GetStaticFactoriesSection(name, context.Members, target.IsReadOnly),
                $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {name} FromBytes(scoped ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<{name}>(bytes);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool TryFromBytes(scoped ReadOnlySpan<byte> bytes, out {name} result) => MemoryMarshal.TryRead(bytes, out result);
                """,
                GetPropertiesSection(context.Members, target.IsReadOnly),
                GetRefAccessorsSection(context.Members, target.IsReadOnly),
                target.IsReadOnly ? string.Empty : """
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => this = default;

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<byte> AsBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref this, 1));
                """,
                $"""
                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}ReadOnlySpan<byte> AsReadOnlyBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in this, 1));

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}void CopyTo(scoped Span<byte> destination) => AsReadOnlyBytes().CopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}bool TryCopyTo(scoped Span<byte> destination) => AsReadOnlyBytes().TryCopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}bool Equals(in {name} other) => AsReadOnlyBytes().SequenceEqual(other.AsReadOnlyBytes());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}override bool Equals(object? obj) => obj is {name} other && Equals(in other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {ro}override int GetHashCode() => SpanHashHelper.GetHashCode(AsReadOnlyBytes());

                public {ro}override string ToString() => $"{toStringInterpolation}";

                public {ro}bool TryFormat(Span<char> destination, out int charsWritten) =>
                    MemoryExtensions.TryWrite(destination, $"{toStringInterpolation}", out charsWritten);
                """,
                supportsUtf8Format ? $"""
                public {ro}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) =>
                    Utf8.TryWrite(utf8Destination, $"{toStringInterpolation}", out bytesWritten);
                """ : string.Empty,
                $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {ro}bool IEquatable<{name}>.Equals({name} other) => Equals(in other);

                {ro}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

                {ro}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                    MemoryExtensions.TryWrite(destination, provider, $"{toStringInterpolation}", out charsWritten);
                """,
                supportsUtf8Format ? $"""
                {ro}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                    Utf8.TryWrite(utf8Destination, provider, $"{toStringInterpolation}", out bytesWritten);
                """ : string.Empty,
                GetOperatorMembers(name)
            ]);
    }
}
