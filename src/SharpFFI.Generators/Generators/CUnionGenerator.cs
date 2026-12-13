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
    string RawName,
    string TypeFullName,
    string TypeShortName,
    string Accessibility,
    string? GetterAccessibility,
    string? SetterAccessibility,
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
    bool EmitIsZero,
    EquatableArray<CUnionMemberInfo> Members);

public sealed class CUnionSpec : TypeGenerationSpec<CUnionContext>
{
    public static readonly CUnionSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.CUnionAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
            .ForbidEnclosingTypeParameters()
    ];

    private static (int Size, int Pack) ReadLayoutArguments(AttributeData attribute)
    {
        var size = 0;
        var pack = 0;

        foreach (var pair in attribute.NamedArguments)
        {
            if (pair is { Key: "Size", Value.Value: int sizeValue })
            {
                size = sizeValue;
            }
            else if (pair is { Key: "Pack", Value.Value: int packValue })
            {
                pack = packValue;
            }
        }

        return (size, pack);
    }

    private static bool IsValidPack(int pack) => pack is 0 or 1 or 2 or 4 or 8 or 16 or 32 or 64 or 128;

    private static string? FormatAccessorAccessibility(Accessibility propertyAccessibility, IMethodSymbol? accessor) => accessor is not null && accessor.DeclaredAccessibility != propertyAccessibility ? accessor.DeclaredAccessibility.FormatAccessibility() : null;

    private static bool HasUserIsZeroMember(INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.GetMembers("IsZero"))
        {
            if (!member.IsImplicitlyDeclared &&
                member.DeclaringSyntaxReferences.Any(static r => !r.SyntaxTree.FilePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }
        }

        return false;
    }

    private static bool AreMembersValid(INamedTypeSymbol symbol, bool allowUnsafe)
    {
        if (symbol.HasUserInstanceStateMembers())
            return false;

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop)
            {
                continue;
            }

            if (prop.Type.TypeKind == TypeKind.Error ||
                !prop.Type.IsUnmanagedType ||
                prop.Type.HasAutoLayout() ||
                prop.GetMethod is null)
            {
                return false;
            }

            if (!allowUnsafe && prop.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer)
            {
                return false;
            }

            if (symbol.IsReadOnly && (prop.RefKind == RefKind.Ref || prop.SetMethod is { IsInitOnly: false }))
            {
                return false;
            }
        }

        return true;
    }

    private static Location GetPropertyTypeLocation(IPropertySymbol property, CancellationToken cancellationToken) => property.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) switch
    {
        PropertyDeclarationSyntax propSyntax => propSyntax.Type.GetLocation(),
        _ => property.Locations.FirstOrDefault() ?? Location.None
    };

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var cancellationToken = context.CancellationToken;
        var allowUnsafe = context.Compilation.Options is CSharpCompilationOptions { AllowUnsafe: true };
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

        foreach (var attr in symbol.EnumerateStructLayoutAttributes())
        {
            var location = attr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                location,
                symbol.Name,
                "cannot declare [StructLayout] manually because [CUnion] generates [StructLayout(LayoutKind.Explicit)]"));
        }

        foreach (var stateMember in symbol.EnumerateUserInstanceStateMembers())
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.UnionFieldNotAllowedError,
                stateMember.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                stateMember.Name));
        }

        var memberCount = 0;
        var hasPointerMember = false;

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop)
            {
                continue;
            }

            memberCount++;
            var propLoc = prop.Locations.FirstOrDefault() ?? Location.None;

            if (prop.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer)
            {
                hasPointerMember = true;
            }

            if (prop.Type.TypeKind != TypeKind.Error)
            {
                if (!prop.Type.IsUnmanagedType)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.NonUnmanagedUnionMemberError,
                        GetPropertyTypeLocation(prop, cancellationToken),
                        symbol.Name,
                        prop.Name,
                        prop.Type.GetShortName()));
                }
                else if (prop.Type.HasAutoLayout())
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidUnionLayoutError,
                        GetPropertyTypeLocation(prop, cancellationToken),
                        symbol.Name,
                        $"member '{prop.Name}' of type '{prop.Type.GetShortName()}' uses LayoutKind.Auto, which is forbidden inside [StructLayout(LayoutKind.Explicit)]"));
                }
            }

            if (prop.GetMethod is null)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.UnionMemberMissingGetterError,
                    propLoc,
                    symbol.Name,
                    prop.Name));
            }

            if (symbol.IsReadOnly && prop.RefKind == RefKind.Ref)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidUnionLayoutError,
                    propLoc,
                    symbol.Name,
                    $"readonly union cannot return member '{prop.Name}' by mutable 'ref'; use 'ref readonly' or remove 'readonly' from the struct"));
            }

            if (symbol.IsReadOnly && prop.SetMethod is { IsInitOnly: false })
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidUnionLayoutError,
                    prop.SetMethod.Locations.FirstOrDefault() ?? propLoc,
                    symbol.Name,
                    $"readonly union member '{prop.Name}' cannot declare a mutable 'set' accessor; use 'init' instead"));
            }
        }

        if (!allowUnsafe && hasPointerMember)
        {
            var attrLoc = attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.UnsafeBlocksRequiredError,
                attrLoc,
                symbol.Name,
                attribute.AttributeClass!.GetShortName()));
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
        return !symbol.HasStructLayoutAttribute() && AreMembersValid(symbol, context.Target.AllowUnsafe);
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
            {
                continue;
            }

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
                Name: SymbolExtensions.EscapeIdentifier(prop.Name),
                RawName: prop.Name,
                TypeFullName: prop.Type.GetFullyQualifiedName(),
                TypeShortName: prop.Type.GetShortName(),
                Accessibility: prop.DeclaredAccessibility.FormatAccessibility(),
                GetterAccessibility: FormatAccessorAccessibility(prop.DeclaredAccessibility, prop.GetMethod),
                SetterAccessibility: FormatAccessorAccessibility(prop.DeclaredAccessibility, prop.SetMethod),
                RefKind: prop.RefKind,
                HasGetter: prop.GetMethod is not null,
                HasSetter: prop.SetMethod is not null,
                IsInitOnly: prop.SetMethod?.IsInitOnly == true,
                IsReadOnly: isPropertyReadOnly,
                IsGetterReadOnly: isGetterReadOnly,
                IsPointerType: isPointerType,
                IsUtf8SpanFormattable: isUtf8SpanFormattable));
        }

        var emitIsZero = !HasUserIsZeroMember(symbol);
        return new CUnionContext(target, size, pack, emitIsZero, new EquatableArray<CUnionMemberInfo>(builder.ToImmutable()));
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
            context.Members.Select(static m => $"<c>{SymbolExtensions.EscapeXml(m.TypeShortName)} {m.RawName}</c>"));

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
                {target.Accessibility} {ro}{uns}partial struct {name} :
                    IEquatable<{name}>,
                    IEqualityOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable
                """
            : $"""
                {target.Accessibility} {ro}{uns}partial struct {name} :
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
                private {ro}{m.TypeFullName} __{m.RawName};
                """));
    }

    private static string FormatFactoryMethod(string name, CUnionMemberInfo m)
    {
        if (m.IsPointerType)
        {
            return $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {m.Accessibility} static {name} From{m.RawName}({m.TypeFullName} value) => SpanBufferHelper.CreateUnionFromMember<{name}, nint>((nint)value);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {m.Accessibility} static void From{m.RawName}({m.TypeFullName} value, out {name} result) => SpanBufferHelper.InitUnionFromMember((nint)value, out result);
                """;
        }

        return $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {m.Accessibility} static {name} From{m.RawName}(scoped in {m.TypeFullName} value) => SpanBufferHelper.CreateUnionFromMember<{name}, {m.TypeFullName}>(in value);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {m.Accessibility} static void From{m.RawName}(scoped in {m.TypeFullName} value, out {name} result) => SpanBufferHelper.InitUnionFromMember(in value, out result);
            """;
    }

    private static string GetNonPrivateFactoriesSection(string name, EquatableArray<CUnionMemberInfo> members)
    {
        var blocks = new List<string>(members.Length + 2);
        foreach (var m in members.Where(static m => m.Accessibility == "public"))
        {
            blocks.Add(FormatFactoryMethod(name, m));
        }

        blocks.Add($"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} FromBytes(scoped ReadOnlySpan<byte> bytes) => MemoryMarshal.Read<{name}>(bytes);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static void FromBytes(scoped ReadOnlySpan<byte> bytes, out {name} result) => result = MemoryMarshal.Read<{name}>(bytes);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool TryFromBytes(scoped ReadOnlySpan<byte> bytes, out {name} result) => MemoryMarshal.TryRead(bytes, out result);
            """);

        foreach (var m in members
            .Where(static m => m.Accessibility is not "public" and not "private")
            .OrderBy(static m => SymbolExtensions.GetVisibilitySortOrder(m.Accessibility)))
        {
            blocks.Add(FormatFactoryMethod(name, m));
        }

        return string.Join("\n\n", blocks);
    }

    private static string GetPrivateFactoriesSection(string name, EquatableArray<CUnionMemberInfo> members) =>
        string.Join(
            "\n\n",
            members
                .Where(static m => m.Accessibility == "private")
                .Select(m => FormatFactoryMethod(name, m)));

    private static string GetPropertiesSection(CUnionContext context)
    {
        var isStructReadOnly = context.Target.IsReadOnly;
        var ro = isStructReadOnly ? string.Empty : "readonly ";
        var blocks = new List<string>(context.Members.Length + 1);

        if (context.EmitIsZero)
        {
            blocks.Add($$"""
                public {{ro}}bool IsZero
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => !AsReadOnlyBytes().ContainsAnyExcept((byte)0);
                }
                """);
        }

        foreach (var m in context.Members.OrderBy(static m => SymbolExtensions.GetVisibilitySortOrder(m.Accessibility)))
        {
            var refPrefix = m.RefKind switch
            {
                RefKind.Ref => "ref ",
                RefKind.RefReadOnly => "ref readonly ",
                _ => string.Empty
            };
            var propReadOnly = !isStructReadOnly && m.IsReadOnly ? "readonly " : string.Empty;
            var getAcc = m.GetterAccessibility is not null ? $"{m.GetterAccessibility} " : string.Empty;
            var getterReadOnly = !isStructReadOnly && m is { IsReadOnly: false, IsGetterReadOnly: true } ? "readonly " : string.Empty;

            if (m.RefKind is RefKind.Ref or RefKind.RefReadOnly)
            {
                blocks.Add($$"""
                    [UnscopedRef]
                    {{m.Accessibility}} {{propReadOnly}}partial {{refPrefix}}{{m.TypeFullName}} {{m.Name}}
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{getAcc}}{{getterReadOnly}}get => ref __{{m.RawName}};
                    }
                    """);
                continue;
            }

            if (m.HasSetter)
            {
                var setAcc = m.SetterAccessibility is not null ? $"{m.SetterAccessibility} " : string.Empty;
                var setKeyword = m.IsInitOnly ? "init" : "set";
                blocks.Add($$"""
                    {{m.Accessibility}} {{propReadOnly}}partial {{m.TypeFullName}} {{m.Name}}
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{getAcc}}{{getterReadOnly}}get => __{{m.RawName}};
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{setAcc}}{{setKeyword}} => __{{m.RawName}} = value;
                    }
                    """);
                continue;
            }

            blocks.Add($$"""
                {{m.Accessibility}} {{propReadOnly}}partial {{m.TypeFullName}} {{m.Name}}
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{getAcc}}{{getterReadOnly}}get => __{{m.RawName}};
                }
                """);
        }

        return string.Join("\n\n", blocks);
    }

    private static string FormatRefAccessor(CUnionMemberInfo m, string refReturn) => $"""
        [UnscopedRef]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        {m.Accessibility} {refReturn}{m.TypeFullName} As{m.RawName}Ref() => ref __{m.RawName};
        """;

    private static string FormatToStringInterpolation(TargetStructInfo target, EquatableArray<CUnionMemberInfo> members)
    {
        var items = string.Join(", ", members.Select(static m => m.IsPointerType ? $"{m.RawName}: 0x{{(nuint)__{m.RawName}:X}}" : $"{m.RawName}: {{__{m.RawName}}}"));
        return $"{target.DisplayName}({items})";
    }

    private static string GetInstanceMethodsSection(CUnionContext context, bool supportsUtf8Format, string toStringInterpolation)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var ro = target.IsReadOnly ? string.Empty : "readonly ";
        var refReturn = target.IsReadOnly ? "ref readonly " : "ref ";
        var blocks = new List<string>(16);

        blocks.Add($"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}override bool Equals(object? obj) => obj is {name} other && Equals(in other);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}override int GetHashCode() => SpanHashHelper.GetHashCode(AsReadOnlyBytes());

            public {ro}override string ToString() => $"{toStringInterpolation}";
            """);

        foreach (var m in context.Members.Where(static m => m.RefKind == RefKind.None && m.Accessibility == "public"))
        {
            blocks.Add(FormatRefAccessor(m, refReturn));
        }

        if (!target.IsReadOnly)
        {
            blocks.Add("""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => this = default;

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<byte> AsBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref this, 1));
                """);
        }

        blocks.Add($"""
            [UnscopedRef]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}ReadOnlySpan<byte> AsReadOnlyBytes() => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in this, 1));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}void CopyTo(scoped Span<byte> destination) => AsReadOnlyBytes().CopyTo(destination);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}bool TryCopyTo(scoped Span<byte> destination) => AsReadOnlyBytes().TryCopyTo(destination);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}bool Equals(in {name} other) => AsReadOnlyBytes().SequenceEqual(other.AsReadOnlyBytes());

            public {ro}bool TryFormat(Span<char> destination, out int charsWritten) => MemoryExtensions.TryWrite(destination, $"{toStringInterpolation}", out charsWritten);
            """);

        if (supportsUtf8Format)
        {
            blocks.Add($"""
                public {ro}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => Utf8.TryWrite(utf8Destination, $"{toStringInterpolation}", out bytesWritten);
                """);
        }

        foreach (var m in context.Members
            .Where(static m => m.RefKind == RefKind.None && m.Accessibility is not "public" and not "private")
            .OrderBy(static m => SymbolExtensions.GetVisibilitySortOrder(m.Accessibility)))
        {
            blocks.Add(FormatRefAccessor(m, refReturn));
        }

        blocks.Add($"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {ro}bool IEquatable<{name}>.Equals({name} other) => Equals(in other);

            {ro}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

            {ro}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => MemoryExtensions.TryWrite(destination, provider, $"{toStringInterpolation}", out charsWritten);
            """);

        if (supportsUtf8Format)
        {
            blocks.Add($"""
                {ro}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => Utf8.TryWrite(utf8Destination, provider, $"{toStringInterpolation}", out bytesWritten);
                """);
        }

        foreach (var m in context.Members.Where(static m => m.RefKind == RefKind.None && m.Accessibility == "private"))
        {
            blocks.Add(FormatRefAccessor(m, refReturn));
        }

        return string.Join("\n\n", blocks);
    }

    private static string GetOperatorMembers(string name) => $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, in {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, in {name} right) => !left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator ==({name} left, {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator !=({name} left, {name} right) => !left.Equals(in right);
            """;

    protected override string GenerateSource(CUnionContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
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
                GetNonPrivateFactoriesSection(name, context.Members),
                GetPropertiesSection(context),
                GetPrivateFactoriesSection(name, context.Members),
                GetInstanceMethodsSection(context, supportsUtf8Format, toStringInterpolation),
                GetOperatorMembers(name)
            ]);
    }
}
