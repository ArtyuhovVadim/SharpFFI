using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public enum TaggedCUnionLayoutType
{
    Adjacent,
    Overlay
}

public readonly record struct TaggedCUnionVariantInfo(
    string Name,
    string Accessibility,
    string TagExpression,
    string? ExplicitEnumValue,
    bool IsEmpty,
    bool IsReadOnly,
    bool IsRecord,
    bool HasManualStructLayout,
    bool ImplementsIEquatable,
    bool IsUtf8SpanFormattable,
    bool MapsToZero);

public readonly record struct TaggedCUnionContext(
    TargetStructInfo Target,
    string TypeFieldName,
    string TagTypeFullName,
    string TagTypeShortName,
    string TagUnderlyingKeyword,
    string? GeneratedEnumName,
    TaggedCUnionLayoutType Layout,
    bool HasNone,
    bool EmitHasValue,
    bool EmitCSharpUnion,
    int Size,
    int Pack,
    EquatableArray<TaggedCUnionVariantInfo> Variants);

public sealed class TaggedCUnionSpec : TypeGenerationSpec<TaggedCUnionContext>
{
    public static readonly TaggedCUnionSpec Instance = new();

    private const string StructLayoutAttributeFullName = "System.Runtime.InteropServices.StructLayoutAttribute";
    private const string UnionVariantAttributeFullName = "SharpFFI.Primitives.Annotations.UnionVariantAttribute";
    private const string CSharpUnionAttributeFullName = "System.Runtime.CompilerServices.UnionAttribute";
    private const string CSharpIUnionFullName = "System.Runtime.CompilerServices.IUnion";
    private const int CSharp15LanguageVersion = 1500;

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.TaggedCUnionAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0),

        new AttributeRule("SharpFFI.Primitives.Annotations.TaggedCUnionAttribute`1")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    private static UnionAttributeOptions ReadAttributeOptions(AttributeData attribute)
    {
        var typeFieldName = "Type";
        var enumName = "VariantType";
        var layout = TaggedCUnionLayoutType.Adjacent;
        var hasNone = true;
        var size = 0;
        var pack = 0;

        foreach (var pair in attribute.NamedArguments)
        {
            switch (pair.Key)
            {
                case "TypeFieldName" when pair.Value.Value is string s && !string.IsNullOrWhiteSpace(s):
                    typeFieldName = s;
                    break;
                case "EnumName" when pair.Value.Value is string s && !string.IsNullOrWhiteSpace(s):
                    enumName = s;
                    break;
                case "Layout" when pair.Value.Value is int layoutVal and >= 0 and <= 1:
                    layout = (TaggedCUnionLayoutType)layoutVal;
                    break;
                case "HasNone" when pair.Value.Value is bool b:
                    hasNone = b;
                    break;
                case "Size" when pair.Value.Value is int s:
                    size = s;
                    break;
                case "Pack" when pair.Value.Value is int p:
                    pack = p;
                    break;
            }
        }

        return new UnionAttributeOptions(typeFieldName, enumName, layout, hasNone, size, pack);
    }

    private static bool IsValidPack(int pack) => pack is 0 or 1 or 2 or 4 or 8 or 16 or 32 or 64 or 128;

    private static bool TryResolveTagSpec(
        AttributeData attribute,
        UnionAttributeOptions options,
        out TagTypeSpec tagSpec,
        out ITypeSymbol? invalidTagType)
    {
        invalidTagType = null;

        if (attribute.AttributeClass is { IsGenericType: true, TypeArguments.Length: 1 } genericClass)
        {
            var tagArg = genericClass.TypeArguments[0];
            if (tagArg.TypeKind == TypeKind.Error)
            {
                tagSpec = default;
                return false;
            }

            if (tagArg is INamedTypeSymbol { TypeKind: TypeKind.Enum, EnumUnderlyingType: { } enumUnderlying } enumSymbol &&
                IntegerTypeInfo.TryCreate(enumUnderlying, out var enumInteger))
            {
                tagSpec = new TagTypeSpec(
                    IsExternalEnum: true,
                    ExternalEnumSymbol: enumSymbol,
                    TagTypeFullName: enumSymbol.GetFullyQualifiedName(),
                    TagTypeShortName: enumSymbol.GetShortName(),
                    GeneratedEnumName: null,
                    Integer: enumInteger);
                return true;
            }

            if (IntegerTypeInfo.TryCreate(tagArg, out var integer))
            {
                tagSpec = new TagTypeSpec(
                    IsExternalEnum: false,
                    ExternalEnumSymbol: null,
                    TagTypeFullName: options.EnumName,
                    TagTypeShortName: options.EnumName,
                    GeneratedEnumName: options.EnumName,
                    Integer: integer);
                return true;
            }

            invalidTagType = tagArg;
            tagSpec = default;
            return false;
        }

        tagSpec = new TagTypeSpec(
            IsExternalEnum: false,
            ExternalEnumSymbol: null,
            TagTypeFullName: options.EnumName,
            TagTypeShortName: options.EnumName,
            GeneratedEnumName: options.EnumName,
            Integer: IntegerTypeInfo.Byte);
        return true;
    }

    private static bool HasStructLayoutAttribute(INamedTypeSymbol symbol) =>
        symbol.GetAttributes().Any(static attr => attr.AttributeClass?.ToDisplayString() == StructLayoutAttributeFullName);

    private static AttributeData? FindUnionVariantAttribute(INamedTypeSymbol variant)
    {
        foreach (var attr in variant.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == UnionVariantAttributeFullName)
                return attr;
        }

        return null;
    }

    private static bool HasPartialModifier(INamedTypeSymbol type, CancellationToken cancellationToken)
    {
        foreach (var syntaxRef in type.DeclaringSyntaxReferences)
        {
            if (syntaxRef.GetSyntax(cancellationToken) is TypeDeclarationSyntax decl &&
                decl.Modifiers.Any(SyntaxKind.PartialKeyword))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsCandidateVariant(INamedTypeSymbol nested, CancellationToken cancellationToken) =>
        nested.TypeKind == TypeKind.Struct &&
        (HasPartialModifier(nested, cancellationToken) || FindUnionVariantAttribute(nested) is not null);

    private static bool HasInstanceFields(INamedTypeSymbol type)
    {
        foreach (var member in type.GetMembers())
        {
            if (member is IFieldSymbol { IsStatic: false, IsConst: false })
                return true;
        }

        return false;
    }

    private static bool HasExplicitZeroOffset(IFieldSymbol field)
    {
        foreach (var attr in field.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == "System.Runtime.InteropServices.FieldOffsetAttribute" &&
                attr.ConstructorArguments.Length == 1 &&
                attr.ConstructorArguments[0].Value is 0)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsExplicitLayout(INamedTypeSymbol type)
    {
        foreach (var attr in type.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == StructLayoutAttributeFullName &&
                attr.ConstructorArguments.Length == 1 &&
                attr.ConstructorArguments[0].Value is 2) // LayoutKind.Explicit == 2
            {
                return true;
            }
        }

        return false;
    }

    private static bool MatchesOverlayTagType(ITypeSymbol fieldType, TagTypeSpec tagSpec)
    {
        if (tagSpec.IsExternalEnum)
            return SymbolEqualityComparer.Default.Equals(fieldType, tagSpec.ExternalEnumSymbol);

        return fieldType.SpecialType == tagSpec.Integer.SpecialType ||
               (fieldType is INamedTypeSymbol { TypeKind: TypeKind.Enum, Name: var name } && name == tagSpec.GeneratedEnumName);
    }

    private static bool HasLeadingOverlayTagField(INamedTypeSymbol variantType, TagTypeSpec tagSpec, int depth = 0)
    {
        if (depth > 8)
            return false;

        if (IsExplicitLayout(variantType))
        {
            foreach (var member in variantType.GetMembers())
            {
                if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field || !HasExplicitZeroOffset(field))
                    continue;

                if (MatchesOverlayTagType(field.Type, tagSpec))
                    return true;

                if (field.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct } nested &&
                    HasLeadingOverlayTagField(nested, tagSpec, depth + 1))
                {
                    return true;
                }
            }

            return false;
        }

        foreach (var member in variantType.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } firstField)
                continue;

            if (MatchesOverlayTagType(firstField.Type, tagSpec))
                return true;

            return firstField.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct } nested &&
                   HasLeadingOverlayTagField(nested, tagSpec, depth + 1);
        }

        return false;
    }

    private static string? FindEnumMemberNameByValue(INamedTypeSymbol enumSymbol, IntegerTypeInfo integer, ulong targetKey)
    {
        foreach (var member in enumSymbol.GetMembers())
        {
            if (member is IFieldSymbol { HasConstantValue: true } field &&
                integer.TryParse(field.ConstantValue, out var fieldKey) &&
                fieldKey == targetKey)
            {
                return field.Name;
            }
        }

        return null;
    }

    private static bool TryResolveVariantTag(
        INamedTypeSymbol variant,
        AttributeData? variantAttr,
        TagTypeSpec tagSpec,
        UnionAttributeOptions options,
        ref ulong nextAutoValue,
        ref bool nextAutoOverflowed,
        out ulong numericKey,
        out string tagExpression,
        out string? explicitEnumValue,
        out string? errorMessage)
    {
        numericKey = 0;
        tagExpression = string.Empty;
        explicitEnumValue = null;
        errorMessage = null;

        var integer = tagSpec.Integer;
        var hasExplicitValue = variantAttr is { ConstructorArguments.Length: 1 };

        if (tagSpec.IsExternalEnum)
        {
            var enumSymbol = tagSpec.ExternalEnumSymbol!;

            if (hasExplicitValue)
            {
                var arg = variantAttr!.ConstructorArguments[0];
                if (arg.IsNull)
                {
                    errorMessage = "discriminator value cannot be null";
                    return false;
                }

                if (arg.Type is not null &&
                    !SymbolEqualityComparer.Default.Equals(arg.Type, enumSymbol) &&
                    arg.Type.SpecialType != integer.SpecialType &&
                    arg.Type.SpecialType != SpecialType.System_Int32)
                {
                    errorMessage = $"value of type '{arg.Type.GetShortName()}' is incompatible with '{tagSpec.TagTypeShortName}'";
                    return false;
                }

                if (!integer.TryParse(arg.Value, out numericKey))
                {
                    errorMessage = $"value '{arg.Value}' is out of range for '{tagSpec.TagTypeShortName}'";
                    return false;
                }

                var literal = integer.Format(numericKey);
                var matchedMember = FindEnumMemberNameByValue(enumSymbol, integer, numericKey);
                tagExpression = matchedMember is not null
                    ? $"{tagSpec.TagTypeFullName}.{matchedMember}"
                    : integer.IsNegative(numericKey)
                        ? $"({tagSpec.TagTypeFullName})({literal})"
                        : $"({tagSpec.TagTypeFullName}){literal}";
                return true;
            }

            foreach (var member in enumSymbol.GetMembers())
            {
                if (member is IFieldSymbol { HasConstantValue: true } field &&
                    field.Name == variant.Name &&
                    integer.TryParse(field.ConstantValue, out numericKey))
                {
                    tagExpression = $"{tagSpec.TagTypeFullName}.{field.Name}";
                    return true;
                }
            }

            errorMessage = $"no matching member '{variant.Name}' found in '{tagSpec.TagTypeShortName}'; specify [UnionVariant(...)] explicitly";
            return false;
        }

        if (options.HasNone && variant.Name == "None")
        {
            errorMessage = "variant cannot be named 'None' when HasNone is true";
            return false;
        }

        if (hasExplicitValue)
        {
            var arg = variantAttr!.ConstructorArguments[0];
            if (arg.IsNull || !integer.TryParse(arg.Value, out numericKey))
            {
                errorMessage = $"value '{arg.Value}' is invalid or out of range for '{integer.Keyword}'";
                return false;
            }

            if (options.HasNone && numericKey == 0)
            {
                errorMessage = "discriminator value 0 is reserved for 'None' when HasNone is true";
                return false;
            }

            explicitEnumValue = integer.Format(numericKey);
            tagExpression = $"{tagSpec.TagTypeFullName}.{variant.Name}";
            nextAutoOverflowed = !integer.TryIncrement(numericKey, out nextAutoValue);
            return true;
        }

        if (nextAutoOverflowed)
        {
            errorMessage = $"auto-assigned discriminator exceeds the range of '{integer.Keyword}'";
            return false;
        }

        numericKey = nextAutoValue;
        tagExpression = $"{tagSpec.TagTypeFullName}.{variant.Name}";
        nextAutoOverflowed = !integer.TryIncrement(numericKey, out nextAutoValue);
        return true;
    }

    private static bool SupportsNativeCSharpUnion(Compilation compilation) =>
        compilation is CSharpCompilation cs &&
        (int)cs.LanguageVersion >= CSharp15LanguageVersion &&
        compilation.GetTypeByMetadataName(CSharpUnionAttributeFullName) is not null &&
        compilation.GetTypeByMetadataName(CSharpIUnionFullName) is not null;

    private static bool ImplementsIEquatable(INamedTypeSymbol type)
    {
        foreach (var symbol in type.AllInterfaces)
        {
            if (symbol.Name == "IEquatable" &&
                symbol.TypeArguments.Length == 1 &&
                symbol.ContainingNamespace is { IsGlobalNamespace: false } ns &&
                ns.ToDisplayString() == "System" &&
                SymbolEqualityComparer.Default.Equals(symbol.TypeArguments[0], type))
            {
                return true;
            }
        }

        return false;
    }

    private static bool ImplementsIUtf8SpanFormattable(INamedTypeSymbol type) =>
        type.AllInterfaces.Any(static i =>
            i.Name == "IUtf8SpanFormattable" &&
            i.ContainingNamespace is { IsGlobalNamespace: false } ns &&
            ns.ToDisplayString() == "System");

    private static bool HasUserInstanceFields(INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.GetMembers())
        {
            if (member is IFieldSymbol { IsStatic: false, IsConst: false } field &&
                (!field.IsImplicitlyDeclared || field.AssociatedSymbol is IPropertySymbol or IEventSymbol))
            {
                return true;
            }
        }

        return false;
    }

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var cancellationToken = context.CancellationToken;
        var options = ReadAttributeOptions(attribute);

        if (options.Size < 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                attribute.GetNamedArgumentLocation("Size", symbol, cancellationToken),
                symbol.Name,
                $"Size '{options.Size}' must be non-negative"));
        }

        if (!IsValidPack(options.Pack))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                attribute.GetNamedArgumentLocation("Pack", symbol, cancellationToken),
                symbol.Name,
                $"Pack '{options.Pack}' must be 0 or a power of two between 1 and 128"));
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
                "cannot declare [StructLayout] manually because [TaggedCUnion] controls struct layout"));
        }

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field)
                continue;

            var target = !field.IsImplicitlyDeclared ? field : field.AssociatedSymbol as IPropertySymbol ?? (ISymbol?)(field.AssociatedSymbol as IEventSymbol);

            if (target is not null)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.UnionFieldNotAllowedError,
                    target.Locations.FirstOrDefault() ?? Location.None,
                    symbol.Name,
                    target.Name));
            }
        }

        var tagValid = TryResolveTagSpec(attribute, options, out var tagSpec, out var invalidTagType);
        if (!tagValid && invalidTagType is not null)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionTagTypeError,
                attribute.GetTypeArgumentLocation(0, symbol, cancellationToken),
                symbol.Name,
                invalidTagType.GetShortName()));
        }

        var usedTagValues = new HashSet<ulong>();
        var nextAutoValue = options.HasNone ? 1UL : 0UL;
        var nextAutoOverflowed = false;
        var variantCount = 0;

        foreach (var nested in symbol.GetTypeMembers())
        {
            if (!IsCandidateVariant(nested, cancellationToken))
                continue;

            variantCount++;
            var variantLocation = nested.Locations.FirstOrDefault() ?? Location.None;
            var variantAttr = FindUnionVariantAttribute(nested);

            if (!HasPartialModifier(nested, cancellationToken))
            {
                var properties = ImmutableDictionary<string, string?>.Empty.Add(AttributeRule.RequiredModifierPropertyName, "partial");
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.RequiredModifierMissingError,
                    variantLocation,
                    properties,
                    nested.Name,
                    "UnionVariantAttribute",
                    "partial"));
            }

            if (nested.IsRefLikeType)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ForbiddenModifierError,
                    variantLocation,
                    nested.Name,
                    "TaggedCUnionAttribute",
                    "ref"));
            }

            if (nested.Arity != 0)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidTypeArityError,
                    variantLocation,
                    nested.Name,
                    "TaggedCUnionAttribute",
                    0,
                    nested.Arity));
            }

            if (nested.TypeKind != TypeKind.Error && !nested.IsUnmanagedType)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.NonUnmanagedUnionMemberError,
                    variantLocation,
                    symbol.Name,
                    nested.Name,
                    nested.GetShortName()));
            }

            if (nested.Name == options.TypeFieldName || (!tagSpec.IsExternalEnum && nested.Name == options.EnumName))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidUnionVariantTagError,
                    variantLocation,
                    symbol.Name,
                    nested.Name,
                    $"variant name '{nested.Name}' conflicts with generated discriminator member"));
            }

            if (tagValid)
            {
                if (options.Layout == TaggedCUnionLayoutType.Overlay &&
                    HasInstanceFields(nested) &&
                    !HasLeadingOverlayTagField(nested, tagSpec))
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidOverlayVariantPrefixError,
                        variantLocation,
                        symbol.Name,
                        nested.Name,
                        tagSpec.TagTypeShortName));
                }

                if (!TryResolveVariantTag(nested, variantAttr, tagSpec, options, ref nextAutoValue, ref nextAutoOverflowed, out var numericKey, out _, out _, out var errorMessage))
                {
                    var errorLoc = variantAttr?.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation() ?? variantLocation;
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidUnionVariantTagError,
                        errorLoc,
                        symbol.Name,
                        nested.Name,
                        errorMessage!));
                }
                else if (!usedTagValues.Add(numericKey))
                {
                    var errorLoc = variantAttr?.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation() ?? variantLocation;
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidUnionVariantTagError,
                        errorLoc,
                        symbol.Name,
                        nested.Name,
                        $"duplicate discriminator value '{tagSpec.Integer.Format(numericKey)}'"));
                }
            }
        }

        if (variantCount == 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.EmptyTaggedCUnionError,
                symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name));
        }
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in TaggedCUnionContext context, CancellationToken token)
    {
        if (context.Size < 0 || !IsValidPack(context.Pack) || context.Variants.IsEmpty || string.IsNullOrEmpty(context.TagTypeFullName))
            return false;

        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];
        var options = ReadAttributeOptions(attribute);

        if (HasStructLayoutAttribute(symbol) || HasUserInstanceFields(symbol))
            return false;

        if (!TryResolveTagSpec(attribute, options, out var tagSpec, out _))
            return false;

        var usedTagValues = new HashSet<ulong>();
        var nextAutoValue = options.HasNone ? 1UL : 0UL;
        var nextAutoOverflowed = false;

        foreach (var nested in symbol.GetTypeMembers())
        {
            if (!IsCandidateVariant(nested, token))
                continue;

            if (!HasPartialModifier(nested, token) ||
                nested.IsRefLikeType ||
                nested.Arity != 0 ||
                nested.TypeKind == TypeKind.Error ||
                !nested.IsUnmanagedType ||
                nested.Name == options.TypeFieldName ||
                (!tagSpec.IsExternalEnum && nested.Name == options.EnumName))
            {
                return false;
            }

            if (options.Layout == TaggedCUnionLayoutType.Overlay &&
                HasInstanceFields(nested) &&
                !HasLeadingOverlayTagField(nested, tagSpec))
            {
                return false;
            }

            var variantAttr = FindUnionVariantAttribute(nested);
            if (!TryResolveVariantTag(nested, variantAttr, tagSpec, options, ref nextAutoValue, ref nextAutoOverflowed, out var numericKey, out _, out _, out _) ||
                !usedTagValues.Add(numericKey))
            {
                return false;
            }
        }

        return true;
    }

    public override TaggedCUnionContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];
        var options = ReadAttributeOptions(attribute);

        if (!TryResolveTagSpec(attribute, options, out var tagSpec, out _))
        {
            return new TaggedCUnionContext(
                target,
                options.TypeFieldName,
                string.Empty,
                string.Empty,
                string.Empty,
                null,
                options.Layout,
                options.HasNone,
                EmitHasValue: true,
                EmitCSharpUnion: false,
                options.Size,
                options.Pack,
                EquatableArray<TaggedCUnionVariantInfo>.Empty);
        }

        var builder = ImmutableArray.CreateBuilder<TaggedCUnionVariantInfo>();
        var nextAutoValue = options.HasNone ? 1UL : 0UL;
        var nextAutoOverflowed = false;
        var anyVariantMapsToZero = false;

        foreach (var nested in symbol.GetTypeMembers())
        {
            if (!IsCandidateVariant(nested, CancellationToken.None))
                continue;

            var variantAttr = FindUnionVariantAttribute(nested);
            if (!TryResolveVariantTag(nested, variantAttr, tagSpec, options, ref nextAutoValue, ref nextAutoOverflowed, out var numericKey, out var tagExpression, out var explicitEnumValue, out _))
                continue;

            var mapsToZero = numericKey == 0;
            if (mapsToZero)
                anyVariantMapsToZero = true;

            builder.Add(new TaggedCUnionVariantInfo(
                Name: nested.Name,
                Accessibility: nested.DeclaredAccessibility.FormatAccessibility(),
                TagExpression: tagExpression,
                ExplicitEnumValue: explicitEnumValue,
                IsEmpty: !HasInstanceFields(nested),
                IsReadOnly: nested.IsReadOnly,
                IsRecord: nested.IsRecord,
                HasManualStructLayout: HasStructLayoutAttribute(nested),
                ImplementsIEquatable: ImplementsIEquatable(nested),
                IsUtf8SpanFormattable: ImplementsIUtf8SpanFormattable(nested),
                MapsToZero: mapsToZero));
        }

        var variants = new EquatableArray<TaggedCUnionVariantInfo>(builder.ToImmutable());
        var emitHasValue = options.HasNone || !anyVariantMapsToZero;
        var emitCSharpUnion = SupportsNativeCSharpUnion(generatorContext.SemanticModel.Compilation);

        return new TaggedCUnionContext(
            target,
            options.TypeFieldName,
            tagSpec.TagTypeFullName,
            tagSpec.TagTypeShortName,
            tagSpec.Integer.Keyword,
            tagSpec.GeneratedEnumName,
            options.Layout,
            options.HasNone,
            emitHasValue,
            emitCSharpUnion,
            options.Size,
            options.Pack,
            variants);
    }

    private readonly record struct UnionAttributeOptions(
        string TypeFieldName,
        string EnumName,
        TaggedCUnionLayoutType Layout,
        bool HasNone,
        int Size,
        int Pack);

    private readonly record struct TagTypeSpec(
        bool IsExternalEnum,
        INamedTypeSymbol? ExternalEnumSymbol,
        string TagTypeFullName,
        string TagTypeShortName,
        string? GeneratedEnumName,
        IntegerTypeInfo Integer);
}

[Generator(LanguageNames.CSharp)]
public sealed class TaggedCUnionGenerator() : TypeGenerator<TaggedCUnionContext>(TaggedCUnionSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.ComponentModel;
        using System.Diagnostics;
        using System.Diagnostics.CodeAnalysis;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        using System.Text.Unicode;
        using SharpFFI.Primitives.Helpers;
        """;

    private static string FormatStructLayoutAttribute(TaggedCUnionLayoutType layout, int size, int pack)
    {
        var kind = layout == TaggedCUnionLayoutType.Overlay ? "LayoutKind.Explicit" : "LayoutKind.Sequential";
        return (size, pack) switch
        {
            ( > 0, > 0) => $"[StructLayout({kind}, Size = {size}, Pack = {pack})]",
            ( > 0, _) => $"[StructLayout({kind}, Size = {size})]",
            (_, > 0) => $"[StructLayout({kind}, Pack = {pack})]",
            _ => $"[StructLayout({kind})]"
        };
    }

    private static string FormatLayoutDocComment(TaggedCUnionContext context)
    {
        var layoutKind = context.Layout == TaggedCUnionLayoutType.Overlay ? "LayoutKind.Explicit" : "LayoutKind.Sequential";
        var layoutExtra = (context.Size, context.Pack) switch
        {
            ( > 0, > 0) => $", Size = {context.Size}, Pack = {context.Pack}",
            ( > 0, _) => $", Size = {context.Size}",
            (_, > 0) => $", Pack = {context.Pack}",
            _ => string.Empty
        };

        var variantsList = string.Join(", ", context.Variants.Select(static v => $"<c>{v.Name}</c>"));
        var layoutDetails = context.Layout == TaggedCUnionLayoutType.Overlay
            ? $"overlaid at offset <c>0</c>: <c>{context.TagTypeShortName} {context.TypeFieldName}</c> + {variantsList}"
            : $"<c>{context.TagTypeShortName} {context.TypeFieldName}</c> followed by overlaid payload: {variantsList}";

        return $"""
            /// <remarks>
            /// <b>Memory layout (<see cref="{layoutKind}"/>{layoutExtra}, blittable):</b>
            /// {layoutDetails}.
            /// </remarks>
            """;
    }

    private static string FormatTypeHeader(TaggedCUnionContext context, bool supportsUtf8Format)
    {
        var target = context.Target;
        var ro = target.IsReadOnly ? "readonly " : string.Empty;
        var name = target.DeclarationName;

        var interfaces = new List<string>();
        if (context.EmitCSharpUnion)
            interfaces.Add("global::System.Runtime.CompilerServices.IUnion");

        interfaces.Add($"IEquatable<{name}>");
        interfaces.Add($"IEqualityOperators<{name}, {name}, bool>");
        interfaces.Add("ISpanFormattable");

        if (supportsUtf8Format)
            interfaces.Add("IUtf8SpanFormattable");

        var interfaceList = string.Join(",\n    ", interfaces);
        return $"""
            {ro}partial struct {name} :
                {interfaceList}
            """;
    }

    private static string GetFieldAccess(TaggedCUnionContext context, TaggedCUnionVariantInfo variant, string receiver = "") =>
        context.Layout == TaggedCUnionLayoutType.Overlay
            ? $"{receiver}__{variant.Name}"
            : $"{receiver}__payload.__{variant.Name}";

    private static string GetFieldsSection(TaggedCUnionContext context, bool hasNonEmptyVariants)
    {
        var ro = context.Target.IsReadOnly ? "readonly " : string.Empty;

        if (context.Layout == TaggedCUnionLayoutType.Overlay)
        {
            var tagField = $"""
                [FieldOffset(0)]
                public readonly {context.TagTypeFullName} {context.TypeFieldName};
                """;

            if (!hasNonEmptyVariants)
                return tagField;

            var variantFields = string.Join(
                "\n\n",
                context.Variants
                    .Where(static v => !v.IsEmpty)
                    .Select(v => $"""
                        [FieldOffset(0)]
                        private {ro}{v.Name} __{v.Name};
                        """));

            return $"{tagField}\n\n{variantFields}";
        }

        if (!hasNonEmptyVariants)
            return $"public readonly {context.TagTypeFullName} {context.TypeFieldName};";

        return $"""
            public readonly {context.TagTypeFullName} {context.TypeFieldName};
            private {ro}__Payload __payload;
            """;
    }

    private static string GetEmptyVariantFactoriesSection(TaggedCUnionContext context)
    {
        var name = context.Target.DeclarationName;
        return string.Join(
            "\n\n",
            context.Variants
                .Where(static v => v.IsEmpty)
                .Select(v => $"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {v.Accessibility} static {name} From{v.Name}() => new(default({v.Name}));
                    """));
    }

    private static string GetConstructorsSection(TaggedCUnionContext context, bool hasNonEmptyVariants)
    {
        var rawName = context.Target.RawName;
        var name = context.Target.DeclarationName;
        var typeField = context.TypeFieldName;

        return string.Join(
            "\n\n",
            context.Variants.Select(v =>
            {
                if (v.IsEmpty)
                {
                    if (context.Layout == TaggedCUnionLayoutType.Overlay)
                    {
                        return $$"""
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {{v.Accessibility}} {{rawName}}({{v.Name}} _)
                            {
                                this = default;
                                {{typeField}} = {{v.TagExpression}};
                            }
                            """;
                    }

                    return hasNonEmptyVariants
                        ? $$"""
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {{v.Accessibility}} {{rawName}}({{v.Name}} _)
                            {
                                {{typeField}} = {{v.TagExpression}};
                                __payload = default;
                            }
                            """
                        : $"""
                            [MethodImpl(MethodImplOptions.AggressiveInlining)]
                            {v.Accessibility} {rawName}({v.Name} _) => {typeField} = {v.TagExpression};
                            """;
                }

                if (context.Layout == TaggedCUnionLayoutType.Overlay)
                {
                    return $$"""
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{v.Accessibility}} {{rawName}}(scoped in {{v.Name}} value)
                        {
                            if (Unsafe.SizeOf<{{v.Name}}>() < Unsafe.SizeOf<{{name}}>())
                                this = default;
                            else
                                Unsafe.SkipInit(out this);

                            __{{v.Name}} = value;
                            {{typeField}} = {{v.TagExpression}};
                        }
                        """;
                }

                return $$"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{v.Accessibility}} {{rawName}}(scoped in {{v.Name}} value)
                    {
                        __Payload payload;
                        if (Unsafe.SizeOf<{{v.Name}}>() < Unsafe.SizeOf<__Payload>())
                            payload = default;
                        else
                            Unsafe.SkipInit(out payload);

                        payload.__{{v.Name}} = value;
                        {{typeField}} = {{v.TagExpression}};
                        __payload = payload;
                    }
                    """;
            }));
    }

    private static string GetPropertiesSection(TaggedCUnionContext context)
    {
        var ro = context.Target.IsReadOnly ? string.Empty : "readonly ";
        var typeField = context.TypeFieldName;
        var isAutoNone = context.GeneratedEnumName is not null && context.HasNone;

        var hasValueProp = context.EmitHasValue
            ? isAutoNone
                ? $$"""
                    public {{ro}}bool HasValue
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        get => {{typeField}} != {{context.TagTypeFullName}}.None;
                    }
                    """
                : $$"""
                    public {{ro}}bool HasValue
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        get => {{typeField}} is {{string.Join(" or ", context.Variants.Select(static v => v.TagExpression))}};
                    }
                    """
            : string.Empty;

        var isNoneProp = isAutoNone
            ? $$"""
                public {{ro}}bool IsNone
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{typeField}} == {{context.TagTypeFullName}}.None;
                }
                """
            : string.Empty;

        var variantChecks = string.Join(
            "\n\n",
            context.Variants.Select(v => $$"""
                {{v.Accessibility}} {{ro}}bool Is{{v.Name}}
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{typeField}} == {{v.TagExpression}};
                }
                """));

        var objectValueArms = string.Join(
            "\n    ",
            context.Variants.Select(v => v.IsEmpty
                ? $"{v.TagExpression} => default({v.Name}),"
                : $"{v.TagExpression} => {GetFieldAccess(context, v)},"));

        var objectValueProp = context.EmitCSharpUnion
            ? $$"""
                [EditorBrowsable(EditorBrowsableState.Never)]
                public {{ro}}object? Value => {{typeField}} switch
                {
                    {{objectValueArms}}
                    _ => null
                };
                """
            : string.Empty;

        return string.Join(
            "\n\n",
            new[] { hasValueProp, isNoneProp, variantChecks, objectValueProp }
                .Where(static s => !string.IsNullOrEmpty(s)));
    }

    private static string GetMutableSettersSection(TaggedCUnionContext context)
    {
        if (context.Target.IsReadOnly)
            return string.Empty;

        var clearMethod = """
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Clear() => this = default;
            """;

        var setMethods = string.Join(
            "\n\n",
            context.Variants.Select(v => v.IsEmpty
                ? $"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {v.Accessibility} void Set({v.Name} value) => this = new(value);
                    """
                : $"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {v.Accessibility} void Set(scoped in {v.Name} value) => this = new(in value);
                    """));

        return $"{clearMethod}\n\n{setMethods}";
    }

    private static string GetTryGetValueMethodsSection(TaggedCUnionContext context)
    {
        var ro = context.Target.IsReadOnly ? string.Empty : "readonly ";
        var typeField = context.TypeFieldName;

        return string.Join(
            "\n\n",
            context.Variants.Select(v => v.IsEmpty
                ? $$"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{v.Accessibility}} {{ro}}bool TryGetValue(out {{v.Name}} value)
                    {
                        value = default;
                        return {{typeField}} == {{v.TagExpression}};
                    }
                    """
                : $$"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{v.Accessibility}} {{ro}}bool TryGetValue(out {{v.Name}} value)
                    {
                        if ({{typeField}} == {{v.TagExpression}})
                        {
                            value = {{GetFieldAccess(context, v)}};
                            return true;
                        }

                        value = default;
                        return false;
                    }
                    """));
    }

    private static string GetRefAccessorsSection(TaggedCUnionContext context)
    {
        var refReturn = context.Target.IsReadOnly ? "ref readonly " : "ref ";
        var typeField = context.TypeFieldName;

        return string.Join(
            "\n\n",
            context.Variants
                .Where(static v => !v.IsEmpty)
                .Select(v => $$"""
                    [UnscopedRef]
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{v.Accessibility}} {{refReturn}}{{v.Name}} As{{v.Name}}Ref()
                    {
                        if ({{typeField}} != {{v.TagExpression}})
                            ThrowInvalidVariant({{typeField}}, {{v.TagExpression}});

                        return ref {{GetFieldAccess(context, v)}};
                    }

                    [UnscopedRef]
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{v.Accessibility}} {{refReturn}}{{v.Name}} As{{v.Name}}Unchecked() => ref {{GetFieldAccess(context, v)}};
                    """));
    }

    private static string GetEqualityAndFormattingSection(TaggedCUnionContext context, bool supportsUtf8Format)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var displayName = target.DisplayName;
        var ro = target.IsReadOnly ? string.Empty : "readonly ";
        var typeField = context.TypeFieldName;
        var isAutoNone = context.GeneratedEnumName is not null && context.HasNone;

        var equalsArms = string.Join(
            "\n        ",
            context.Variants.Select(v =>
            {
                if (v.IsEmpty)
                    return $"{v.TagExpression} => true,";

                var left = GetFieldAccess(context, v);
                var right = GetFieldAccess(context, v, "other.");
                return v.ImplementsIEquatable
                    ? $"{v.TagExpression} => {left}.Equals({right}),"
                    : $"{v.TagExpression} => MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in {left}, 1)).SequenceEqual(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in {right}, 1))),";
            }));

        var hashArms = string.Join(
            "\n    ",
            context.Variants.Select(v =>
            {
                if (v.IsEmpty)
                    return $"{v.TagExpression} => HashCode.Combine({typeField}),";

                var field = GetFieldAccess(context, v);
                return v.ImplementsIEquatable
                    ? $"{v.TagExpression} => HashCode.Combine({typeField}, {field}),"
                    : $"{v.TagExpression} => HashCode.Combine({typeField}, SpanHashHelper.GetHashCode(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in {field}, 1)))),";
            }));

        var toStringArms = string.Join(
            "\n    ",
            context.Variants.Select(v => v.IsEmpty
                ? $"{v.TagExpression} => \"{displayName}.{v.Name}\","
                : $"{v.TagExpression} => $\"{displayName}.{v.Name}({{{GetFieldAccess(context, v)}}})\"," ));

        var tryFormatCharArms = string.Join(
            "\n    ",
            context.Variants.Select(v => v.IsEmpty
                ? $"{v.TagExpression} => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.{v.Name}\", out charsWritten),"
                : $"{v.TagExpression} => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.{v.Name}({{{GetFieldAccess(context, v)}}})\", out charsWritten),"));

        var noneToStringArm = isAutoNone
            ? $"\n    {context.TagTypeFullName}.None => \"{displayName}.None\","
            : string.Empty;

        var noneTryFormatCharArm = isAutoNone
            ? $"\n    {context.TagTypeFullName}.None => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.None\", out charsWritten),"
            : string.Empty;

        var coreMethods = $$"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {{ro}}bool Equals(in {{name}} other) =>
                {{typeField}} == other.{{typeField}} && {{typeField}} switch
                {
                    {{equalsArms}}
                    _ => true
                };

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {{ro}}override bool Equals(object? obj) => obj is {{name}} other && Equals(in other);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {{ro}}override int GetHashCode() => {{typeField}} switch
            {
                {{hashArms}}
                _ => HashCode.Combine({{typeField}})
            };

            public {{ro}}override string ToString() => {{typeField}} switch
            {
                {{toStringArms}}{{noneToStringArm}}
                _ => $"{{displayName}}({{{typeField}}})"
            };

            public {{ro}}bool TryFormat(Span<char> destination, out int charsWritten, IFormatProvider? provider = null) => {{typeField}} switch
            {
                {{tryFormatCharArms}}{{noneTryFormatCharArm}}
                _ => MemoryExtensions.TryWrite(destination, provider, $"{{displayName}}({{{typeField}}})", out charsWritten)
            };
            """;

        if (!supportsUtf8Format)
        {
            return $"""
                {coreMethods}

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {ro}bool IEquatable<{name}>.Equals({name} other) => Equals(in other);

                {ro}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

                {ro}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                    TryFormat(destination, out charsWritten, provider);
                """;
        }

        var tryFormatUtf8Arms = string.Join(
            "\n    ",
            context.Variants.Select(v => v.IsEmpty
                ? $"{v.TagExpression} => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.{v.Name}\", out bytesWritten),"
                : $"{v.TagExpression} => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.{v.Name}({{{GetFieldAccess(context, v)}}})\", out bytesWritten),"));

        var noneTryFormatUtf8Arm = isAutoNone
            ? $"\n    {context.TagTypeFullName}.None => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.None\", out bytesWritten),"
            : string.Empty;

        return $$"""
            {{coreMethods}}

            public {{ro}}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, IFormatProvider? provider = null) => {{typeField}} switch
            {
                {{tryFormatUtf8Arms}}{{noneTryFormatUtf8Arm}}
                _ => Utf8.TryWrite(utf8Destination, provider, $"{{displayName}}({({{context.TagUnderlyingKeyword}}){{typeField}}})", out bytesWritten)
            };

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {{ro}}bool IEquatable<{{name}}>.Equals({{name}} other) => Equals(in other);

            {{ro}}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

            {{ro}}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                TryFormat(destination, out charsWritten, provider);

            {{ro}}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                TryFormat(utf8Destination, out bytesWritten, provider);
            """;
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

    private static string GetGeneratedEnumSection(TaggedCUnionContext context)
    {
        if (context.GeneratedEnumName is null)
            return string.Empty;

        var entries = new List<string>();
        if (context.HasNone)
            entries.Add("None = 0");

        foreach (var v in context.Variants)
            entries.Add(v.ExplicitEnumValue is not null ? $"{v.Name} = {v.ExplicitEnumValue}" : v.Name);

        var body = string.Join(",\n    ", entries);
        return $$"""
            public enum {{context.GeneratedEnumName}} : {{context.TagUnderlyingKeyword}}
            {
                {{body}}
            }
            """;
    }

    private static string GetVariantLayoutPartialsSection(TaggedCUnionContext context) =>
        string.Join(
            "\n\n",
            context.Variants.Select(static v =>
            {
                var ro = v.IsReadOnly ? "readonly " : string.Empty;
                var kind = v.IsRecord ? "record struct" : "struct";
                return v.HasManualStructLayout
                    ? $"{ro}partial {kind} {v.Name};"
                    : $"""
                        [StructLayout(LayoutKind.Sequential)]
                        {ro}partial {kind} {v.Name};
                        """;
            }));

    private static string GetNestedPayloadStructSection(TaggedCUnionContext context, bool hasNonEmptyVariants)
    {
        if (context.Layout != TaggedCUnionLayoutType.Adjacent || !hasNonEmptyVariants)
            return string.Empty;

        var layoutAttr = context.Pack > 0
            ? $"[StructLayout(LayoutKind.Explicit, Pack = {context.Pack})]"
            : "[StructLayout(LayoutKind.Explicit)]";

        var fields = string.Join(
            "\n\n    ",
            context.Variants
                .Where(static v => !v.IsEmpty)
                .Select(static v => $"[FieldOffset(0)]\n    public {v.Name} __{v.Name};"));

        return $$"""
            {{layoutAttr}}
            private struct __Payload
            {
                {{fields}}
            }
            """;
    }

    protected override string GenerateSource(TaggedCUnionContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var hasNonEmptyVariants = context.Variants.Any(static v => !v.IsEmpty);
        var supportsUtf8Format = context.Variants.All(static v => v.IsEmpty || v.IsUtf8SpanFormattable);
        var isAutoNone = context.GeneratedEnumName is not null && context.HasNone;

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: FormatLayoutDocComment(context),
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                context.EmitCSharpUnion ? "[global::System.Runtime.CompilerServices.Union]" : string.Empty,
                FormatStructLayoutAttribute(context.Layout, context.Size, context.Pack),
                target.SkipLocalsInitAttribute
            ],
            typeHeader: FormatTypeHeader(context, supportsUtf8Format),
            members:
            [
                GetFieldsSection(context, hasNonEmptyVariants),
                isAutoNone ? $"public static {name} None => default;" : string.Empty,
                GetEmptyVariantFactoriesSection(context),
                GetConstructorsSection(context, hasNonEmptyVariants),
                GetPropertiesSection(context),
                hasNonEmptyVariants ? $$"""
                [DoesNotReturn]
                private static void ThrowInvalidVariant({{context.TagTypeFullName}} actual, {{context.TagTypeFullName}} expected) =>
                    throw new InvalidOperationException($"Tagged union '{{target.DisplayName}}' holds variant '{actual}', expected '{expected}'.");
                """ : string.Empty,
                GetMutableSettersSection(context),
                GetTryGetValueMethodsSection(context),
                GetRefAccessorsSection(context),
                GetEqualityAndFormattingSection(context, supportsUtf8Format),
                GetOperatorMembers(name),
                GetGeneratedEnumSection(context),
                GetVariantLayoutPartialsSection(context),
                GetNestedPayloadStructSection(context, hasNonEmptyVariants)
            ]);
    }
}
