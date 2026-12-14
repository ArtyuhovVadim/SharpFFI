using System.Collections.Immutable;
using System.Runtime.InteropServices;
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
    string RawName,
    string Accessibility,
    string TagExpression,
    string? ExplicitEnumValue,
    bool IsEmpty,
    bool IsReadOnly,
    bool IsRecord,
    bool HasManualStructLayout,
    bool ImplementsIEquatable,
    bool IsUtf8SpanFormattable);

public readonly record struct TaggedCUnionContext(
    TargetStructInfo Target,
    string TypeFieldName,
    string TypeFieldRawName,
    string TagTypeFullName,
    string TagTypeShortName,
    string TagUnderlyingKeyword,
    string? GeneratedEnumName,
    string? NoneTagExpression,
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

    private const string UnionVariantAttributeFullName = "SharpFFI.Primitives.Annotations.UnionVariantAttribute";
    private const string FieldOffsetAttributeFullName = "System.Runtime.InteropServices.FieldOffsetAttribute";
    private const string CSharpUnionAttributeFullName = "System.Runtime.CompilerServices.UnionAttribute";
    private const string CSharpIUnionFullName = "System.Runtime.CompilerServices.IUnion";
    private const int CSharp15LanguageVersion = 1500;

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.TaggedCUnionAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
            .ForbidEnclosingTypeParameters(),

        new AttributeRule("SharpFFI.Primitives.Annotations.TaggedCUnionAttribute`1")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
            .ForbidEnclosingTypeParameters()
    ];

    private static UnionAttributeOptions ReadAttributeOptions(AttributeData attribute)
    {
        var typeFieldRawName = "Type";
        var enumRawName = "VariantType";
        var layout = TaggedCUnionLayoutType.Adjacent;
        var hasNone = true;
        var size = 0;
        var pack = 0;

        foreach (var pair in attribute.NamedArguments)
        {
            switch (pair.Key)
            {
                case "TypeFieldName" when pair.Value.Value is string s && !string.IsNullOrWhiteSpace(s):
                    typeFieldRawName = s.TrimStart('@');
                    break;
                case "EnumName" when pair.Value.Value is string s && !string.IsNullOrWhiteSpace(s):
                    enumRawName = s.TrimStart('@');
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

        return new UnionAttributeOptions(
            TypeFieldRawName: typeFieldRawName,
            TypeFieldName: SymbolExtensions.EscapeIdentifier(typeFieldRawName),
            EnumRawName: enumRawName,
            EnumName: SymbolExtensions.EscapeIdentifier(enumRawName),
            Layout: layout,
            HasNone: hasNone,
            Size: size,
            Pack: pack);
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
                    GeneratedEnumRawName: null,
                    Integer: enumInteger);
                return true;
            }

            if (IntegerTypeInfo.TryCreate(tagArg, out var integer))
            {
                tagSpec = new TagTypeSpec(
                    IsExternalEnum: false,
                    ExternalEnumSymbol: null,
                    TagTypeFullName: options.EnumName,
                    TagTypeShortName: options.EnumRawName,
                    GeneratedEnumName: options.EnumName,
                    GeneratedEnumRawName: options.EnumRawName,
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
            TagTypeShortName: options.EnumRawName,
            GeneratedEnumName: options.EnumName,
            GeneratedEnumRawName: options.EnumRawName,
            Integer: IntegerTypeInfo.Byte);
        return true;
    }

    private static string? ResolveNoneTagExpression(TagTypeSpec tagSpec, bool hasNone)
    {
        if (!hasNone)
            return null;

        if (!tagSpec.IsExternalEnum)
            return $"{tagSpec.TagTypeFullName}.None";

        var zeroMember = FindEnumMemberNameByValue(tagSpec.ExternalEnumSymbol!, tagSpec.Integer, 0);
        return zeroMember is not null
            ? $"{tagSpec.TagTypeFullName}.{SymbolExtensions.EscapeIdentifier(zeroMember)}"
            : $"({tagSpec.TagTypeFullName})0";
    }

    private static AttributeData? FindUnionVariantAttribute(INamedTypeSymbol variant)
    {
        foreach (var attr in variant.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == UnionVariantAttributeFullName)
            {
                return attr;
            }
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
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasExplicitZeroOffset(IFieldSymbol field)
    {
        foreach (var attr in field.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == FieldOffsetAttributeFullName &&
                attr.ConstructorArguments is { Length: 1 } args &&
                args[0].Value is 0)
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
            if (attr.AttributeClass?.ToDisplayString() == SymbolExtensions.StructLayoutAttributeFullName &&
                attr.ConstructorArguments is { Length: > 0 } args &&
                args[0].Value is (int)LayoutKind.Explicit)
            {
                return true;
            }
        }

        return false;
    }

    private static TypeSyntax? TryGetFieldTypeSyntax(IFieldSymbol field) => (field.AssociatedSymbol ?? field).DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() switch
    {
        VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax varDecl } => varDecl.Type,
        ParameterSyntax param => param.Type,
        PropertyDeclarationSyntax prop => prop.Type,
        _ => null
    };

    private static bool IsPendingGeneratedEnumReference(IFieldSymbol field, INamedTypeSymbol unionSymbol, TagTypeSpec tagSpec)
    {
        if (tagSpec.IsExternalEnum || field.Type.TypeKind != TypeKind.Error || field.Type.Name != tagSpec.GeneratedEnumRawName)
            return false;

        return TryGetFieldTypeSyntax(field) switch
        {
            IdentifierNameSyntax id => id.Identifier.ValueText == tagSpec.GeneratedEnumRawName,
            QualifiedNameSyntax { Left: IdentifierNameSyntax left, Right.Identifier.ValueText: var right } =>
                left.Identifier.ValueText == unionSymbol.Name && right == tagSpec.GeneratedEnumRawName,
            _ => false
        };
    }

    private static bool IsUnmanagedVariantType(
        INamedTypeSymbol variantType,
        INamedTypeSymbol unionSymbol,
        TagTypeSpec tagSpec,
        out bool hasUnresolvedErrorField,
        int depth = 0)
    {
        hasUnresolvedErrorField = false;
        if (depth > 8)
            return false;

        foreach (var member in variantType.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field)
            {
                continue;
            }

            if (IsPendingGeneratedEnumReference(field, unionSymbol, tagSpec))
            {
                continue;
            }

            if (field.Type.TypeKind == TypeKind.Error)
            {
                hasUnresolvedErrorField = true;
                return false;
            }

            if (field.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct } nestedStruct)
            {
                if (!IsUnmanagedVariantType(nestedStruct, unionSymbol, tagSpec, out hasUnresolvedErrorField, depth + 1))
                {
                    return false;
                }

                continue;
            }

            if (!field.Type.IsUnmanagedType)
            {
                return false;
            }
        }

        return true;
    }

    private static bool MatchesOverlayTagType(IFieldSymbol field, INamedTypeSymbol unionSymbol, TagTypeSpec tagSpec)
    {
        var fieldType = field.Type;
        if (tagSpec.IsExternalEnum)
            return SymbolEqualityComparer.Default.Equals(fieldType, tagSpec.ExternalEnumSymbol);

        if (fieldType.SpecialType == tagSpec.Integer.SpecialType)
            return true;

        if (fieldType is INamedTypeSymbol { TypeKind: TypeKind.Enum, Name: var name } enumType &&
            name == tagSpec.GeneratedEnumRawName &&
            SymbolEqualityComparer.Default.Equals(enumType.ContainingType, unionSymbol))
        {
            return true;
        }

        return IsPendingGeneratedEnumReference(field, unionSymbol, tagSpec);
    }

    private static bool HasLeadingOverlayTagField(INamedTypeSymbol variantType, INamedTypeSymbol unionSymbol, TagTypeSpec tagSpec, int depth = 0)
    {
        if (depth > 8)
            return false;

        if (IsExplicitLayout(variantType))
        {
            foreach (var member in variantType.GetMembers())
            {
                if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field || !HasExplicitZeroOffset(field))
                {
                    continue;
                }

                if (MatchesOverlayTagType(field, unionSymbol, tagSpec))
                {
                    return true;
                }

                if (field.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct } nested &&
                    HasLeadingOverlayTagField(nested, unionSymbol, tagSpec, depth + 1))
                {
                    return true;
                }
            }

            return false;
        }

        foreach (var member in variantType.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } firstField)
            {
                continue;
            }

            if (MatchesOverlayTagType(firstField, unionSymbol, tagSpec))
            {
                return true;
            }

            return firstField.Type is INamedTypeSymbol { TypeKind: TypeKind.Struct } nested &&
                   HasLeadingOverlayTagField(nested, unionSymbol, tagSpec, depth + 1);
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

        if (options.HasNone && variant.Name == "None")
        {
            errorMessage = "variant cannot be named 'None' when HasNone is true";
            return false;
        }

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

                if (options.HasNone && numericKey == 0)
                {
                    errorMessage = "discriminator value 0 is reserved for 'None' when HasNone is true; set HasNone = false to allow a variant with value 0";
                    return false;
                }

                var literal = integer.Format(numericKey);
                var matchedMember = FindEnumMemberNameByValue(enumSymbol, integer, numericKey);
                if (matchedMember is not null)
                {
                    tagExpression = $"{tagSpec.TagTypeFullName}.{SymbolExtensions.EscapeIdentifier(matchedMember)}";
                }
                else
                {
                    tagExpression = integer.IsNegative(numericKey)
                        ? $"({tagSpec.TagTypeFullName})({literal})"
                        : $"({tagSpec.TagTypeFullName}){literal}";
                }

                return true;
            }

            foreach (var member in enumSymbol.GetMembers())
            {
                if (member is IFieldSymbol { HasConstantValue: true } field &&
                    field.Name == variant.Name &&
                    integer.TryParse(field.ConstantValue, out numericKey))
                {
                    if (options.HasNone && numericKey == 0)
                    {
                        errorMessage = "discriminator value 0 is reserved for 'None' when HasNone is true; set HasNone = false to allow a variant with value 0";
                        return false;
                    }

                    tagExpression = $"{tagSpec.TagTypeFullName}.{SymbolExtensions.EscapeIdentifier(field.Name)}";
                    return true;
                }
            }

            errorMessage = $"no matching member '{variant.Name}' found in '{tagSpec.TagTypeShortName}'; specify [UnionVariant(...)] explicitly";
            return false;
        }

        var escapedVariantName = SymbolExtensions.EscapeIdentifier(variant.Name);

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
            tagExpression = $"{tagSpec.TagTypeFullName}.{escapedVariantName}";
            nextAutoOverflowed = !integer.TryIncrement(numericKey, out nextAutoValue);
            return true;
        }

        if (nextAutoOverflowed)
        {
            errorMessage = $"auto-assigned discriminator exceeds the range of '{integer.Keyword}'";
            return false;
        }

        numericKey = nextAutoValue;
        tagExpression = $"{tagSpec.TagTypeFullName}.{escapedVariantName}";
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

        foreach (var attr in symbol.EnumerateStructLayoutAttributes())
        {
            var location = attr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidUnionLayoutError,
                location,
                symbol.Name,
                "cannot declare [StructLayout] manually because [TaggedCUnion] controls struct layout"));
        }

        foreach (var stateMember in symbol.EnumerateUserInstanceStateMembers())
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.UnionFieldNotAllowedError,
                stateMember.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                stateMember.Name));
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
            {
                continue;
            }

            variantCount++;
            var variantLocation = nested.Locations.FirstOrDefault() ?? Location.None;
            var variantAttr = FindUnionVariantAttribute(nested);

            if (!HasPartialModifier(nested, cancellationToken))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.RequiredModifierMissingError,
                    variantLocation,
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

            if (nested.TypeKind != TypeKind.Error)
            {
                var isUnmanaged = IsUnmanagedVariantType(nested, symbol, tagSpec, out var hasUnresolvedErrorField);
                if (!isUnmanaged && !hasUnresolvedErrorField)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.NonUnmanagedUnionMemberError,
                        variantLocation,
                        symbol.Name,
                        nested.Name,
                        nested.GetShortName()));
                }
                else if (isUnmanaged && nested.HasAutoLayout())
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidUnionLayoutError,
                        variantLocation,
                        symbol.Name,
                        $"variant '{nested.Name}' uses LayoutKind.Auto (directly or via a field), which is forbidden inside a union payload"));
                }
            }

            if (nested.Name == options.TypeFieldRawName || (!tagSpec.IsExternalEnum && nested.Name == options.EnumRawName))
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
                    !HasLeadingOverlayTagField(nested, symbol, tagSpec))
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

        if (symbol.HasStructLayoutAttribute() || symbol.HasUserInstanceStateMembers())
            return false;

        if (!TryResolveTagSpec(attribute, options, out var tagSpec, out _))
            return false;

        var usedTagValues = new HashSet<ulong>();
        var nextAutoValue = options.HasNone ? 1UL : 0UL;
        var nextAutoOverflowed = false;

        foreach (var nested in symbol.GetTypeMembers())
        {
            if (!IsCandidateVariant(nested, token))
            {
                continue;
            }

            if (!HasPartialModifier(nested, token) ||
                nested.IsRefLikeType ||
                nested.Arity != 0 ||
                nested.TypeKind == TypeKind.Error ||
                !IsUnmanagedVariantType(nested, symbol, tagSpec, out _) ||
                nested.HasAutoLayout() ||
                nested.Name == options.TypeFieldRawName ||
                (!tagSpec.IsExternalEnum && nested.Name == options.EnumRawName))
            {
                return false;
            }

            if (options.Layout == TaggedCUnionLayoutType.Overlay &&
                HasInstanceFields(nested) &&
                !HasLeadingOverlayTagField(nested, symbol, tagSpec))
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
                options.TypeFieldRawName,
                string.Empty,
                string.Empty,
                string.Empty,
                null,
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
            {
                continue;
            }

            var variantAttr = FindUnionVariantAttribute(nested);
            if (!TryResolveVariantTag(nested, variantAttr, tagSpec, options, ref nextAutoValue, ref nextAutoOverflowed, out var numericKey, out var tagExpression, out var explicitEnumValue, out _))
            {
                continue;
            }

            if (numericKey == 0)
            {
                anyVariantMapsToZero = true;
            }

            builder.Add(new TaggedCUnionVariantInfo(
                Name: SymbolExtensions.EscapeIdentifier(nested.Name),
                RawName: nested.Name,
                Accessibility: nested.DeclaredAccessibility.FormatAccessibility(),
                TagExpression: tagExpression,
                ExplicitEnumValue: explicitEnumValue,
                IsEmpty: !HasInstanceFields(nested),
                IsReadOnly: nested.IsReadOnly,
                IsRecord: nested.IsRecord,
                HasManualStructLayout: nested.HasStructLayoutAttribute(),
                ImplementsIEquatable: ImplementsIEquatable(nested),
                IsUtf8SpanFormattable: ImplementsIUtf8SpanFormattable(nested)));
        }

        var variants = new EquatableArray<TaggedCUnionVariantInfo>(builder.ToImmutable());
        var emitHasValue = options.HasNone || !anyVariantMapsToZero;
        var emitCSharpUnion = SupportsNativeCSharpUnion(generatorContext.SemanticModel.Compilation);
        var noneTagExpression = ResolveNoneTagExpression(tagSpec, options.HasNone);

        return new TaggedCUnionContext(
            target,
            options.TypeFieldName,
            options.TypeFieldRawName,
            tagSpec.TagTypeFullName,
            tagSpec.TagTypeShortName,
            tagSpec.Integer.Keyword,
            tagSpec.GeneratedEnumName,
            noneTagExpression,
            options.Layout,
            options.HasNone,
            emitHasValue,
            emitCSharpUnion,
            options.Size,
            options.Pack,
            variants);
    }

    private readonly record struct UnionAttributeOptions(
        string TypeFieldRawName,
        string TypeFieldName,
        string EnumRawName,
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
        string? GeneratedEnumRawName,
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

        var escapedTagShort = SymbolExtensions.EscapeXml(context.TagTypeShortName);
        var nonEmptyList = string.Join(", ", context.Variants.Where(static v => !v.IsEmpty).Select(static v => $"<c>{SymbolExtensions.EscapeXml(v.RawName)}</c>"));
        var emptyList = string.Join(", ", context.Variants.Where(static v => v.IsEmpty).Select(static v => $"<c>{SymbolExtensions.EscapeXml(v.RawName)}</c>"));
        var emptySuffix = string.IsNullOrEmpty(emptyList) ? string.Empty : $"; tag-only variants (0 B payload): {emptyList}";
        var layoutDetails = (context.Layout == TaggedCUnionLayoutType.Overlay, string.IsNullOrEmpty(nonEmptyList)) switch
        {
            (true, true) => $"single discriminator field at offset <c>0</c>: <c>{escapedTagShort} {context.TypeFieldRawName}</c>{emptySuffix}",
            (true, false) => $"overlaid at offset <c>0</c>: <c>{escapedTagShort} {context.TypeFieldRawName}</c> + {nonEmptyList}{emptySuffix}",
            (false, true) => $"single discriminator field <c>{escapedTagShort} {context.TypeFieldRawName}</c>{emptySuffix}",
            (false, false) => $"<c>{escapedTagShort} {context.TypeFieldRawName}</c> followed by overlaid payload: {nonEmptyList}{emptySuffix}"
        };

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

        var interfaces = new List<string>(5);
        if (context.EmitCSharpUnion)
            interfaces.Add("global::System.Runtime.CompilerServices.IUnion");

        interfaces.Add($"IEquatable<{name}>");
        interfaces.Add($"IEqualityOperators<{name}, {name}, bool>");
        interfaces.Add("ISpanFormattable");

        if (supportsUtf8Format)
            interfaces.Add("IUtf8SpanFormattable");

        var interfaceList = string.Join(",\n    ", interfaces);
        return $"""
            {target.Accessibility} {ro}partial struct {name} :
                {interfaceList}
            """;
    }

    private static string GetFieldAccess(TaggedCUnionContext context, TaggedCUnionVariantInfo variant, string receiver = "") =>
        context.Layout == TaggedCUnionLayoutType.Overlay
            ? $"{receiver}_v_{variant.RawName}"
            : $"{receiver}__payload.V_{variant.RawName}";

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
                        private {ro}{v.Name} _v_{v.RawName};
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

    private static string FormatEmptyVariantFactory(string name, TaggedCUnionVariantInfo v) => $"""
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        {v.Accessibility} static {name} From{v.RawName}() => new(default({v.Name}));
        """;

    private static string GetNonPrivateEmptyVariantFactoriesSection(TaggedCUnionContext context)
    {
        var name = context.Target.DeclarationName;
        return string.Join(
            "\n\n",
            context.Variants
                .Where(static v => v.IsEmpty && v.Accessibility != "private")
                .OrderBy(static v => SymbolExtensions.GetVisibilitySortOrder(v.Accessibility))
                .Select(v => FormatEmptyVariantFactory(name, v)));
    }

    private static string GetStaticHelperMethodsSection(TaggedCUnionContext context, bool hasNonEmptyVariants)
    {
        var name = context.Target.DeclarationName;
        var blocks = new List<string>(4);

        foreach (var v in context.Variants.Where(static v => v.IsEmpty && v.Accessibility == "private"))
        {
            blocks.Add(FormatEmptyVariantFactory(name, v));
        }

        if (hasNonEmptyVariants)
        {
            blocks.Add($$"""
                [DoesNotReturn]
                private static void ThrowInvalidVariant({{context.TagTypeFullName}} actual, {{context.TagTypeFullName}} expected) =>
                    throw new InvalidOperationException($"Tagged union '{{context.Target.DisplayName}}' holds variant '{actual}', expected '{expected}'.");
                """);
        }

        return string.Join("\n\n", blocks);
    }

    private static string GetConstructorsSection(TaggedCUnionContext context, bool hasNonEmptyVariants)
    {
        var rawName = context.Target.RawName;
        var name = context.Target.DeclarationName;
        var typeField = context.TypeFieldName;

        return string.Join(
            "\n\n",
            context.Variants
                .OrderBy(static v => SymbolExtensions.GetVisibilitySortOrder(v.Accessibility))
                .Select(v =>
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
                                {
                                    this = default;
                                }
                                else
                                {
                                    Unsafe.SkipInit(out this);
                                }

                                _v_{{v.RawName}} = value;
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
                            {
                                payload = default;
                            }
                            else
                            {
                                Unsafe.SkipInit(out payload);
                            }

                            payload.V_{{v.RawName}} = value;
                            {{typeField}} = {{v.TagExpression}};
                            __payload = payload;
                        }
                        """;
                }));
    }

    private static string FormatHasValueProperty(TaggedCUnionContext context, string ro)
    {
        if (!context.EmitHasValue)
            return string.Empty;

        var typeField = context.TypeFieldName;
        var condition = context.GeneratedEnumName is not null && context.HasNone
            ? $"{typeField} != {context.NoneTagExpression}"
            : $"{typeField} is {string.Join(" or ", context.Variants.Select(static v => v.TagExpression))}";

        return $$"""
            public {{ro}}bool HasValue
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => {{condition}};
            }
            """;
    }

    private static string FormatIsVariantProperty(TaggedCUnionVariantInfo v, string ro, string typeField) => $$"""
        {{v.Accessibility}} {{ro}}bool Is{{v.RawName}}
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => {{typeField}} == {{v.TagExpression}};
        }
        """;

    private static string GetPropertiesSection(TaggedCUnionContext context)
    {
        var ro = context.Target.IsReadOnly ? string.Empty : "readonly ";
        var typeField = context.TypeFieldName;
        var blocks = new List<string>(context.Variants.Length + 3);

        var hasValueProp = FormatHasValueProperty(context, ro);
        if (!string.IsNullOrEmpty(hasValueProp))
            blocks.Add(hasValueProp);

        if (context.HasNone && context.NoneTagExpression is not null)
        {
            blocks.Add($$"""
                public {{ro}}bool IsNone
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{typeField}} == {{context.NoneTagExpression}};
                }
                """);
        }

        foreach (var v in context.Variants.Where(static v => v.Accessibility == "public"))
        {
            blocks.Add(FormatIsVariantProperty(v, ro, typeField));
        }

        if (context.EmitCSharpUnion)
        {
            var objectValueArms = string.Join(
                "\n    ",
                context.Variants.Select(v => v.IsEmpty
                    ? $"{v.TagExpression} => default({v.Name}),"
                    : $"{v.TagExpression} => {GetFieldAccess(context, v)},"));

            blocks.Add($$"""
                [EditorBrowsable(EditorBrowsableState.Never)]
                public {{ro}}object? Value => {{typeField}} switch
                {
                    {{objectValueArms}}
                    _ => null
                };
                """);
        }

        foreach (var v in context.Variants
            .Where(static v => v.Accessibility != "public")
            .OrderBy(static v => SymbolExtensions.GetVisibilitySortOrder(v.Accessibility)))
        {
            blocks.Add(FormatIsVariantProperty(v, ro, typeField));
        }

        return string.Join("\n\n", blocks);
    }

    private static void AppendVariantInstanceMethods(List<string> blocks, TaggedCUnionContext context, TaggedCUnionVariantInfo v)
    {
        var isReadOnly = context.Target.IsReadOnly;
        var ro = isReadOnly ? string.Empty : "readonly ";
        var refReturn = isReadOnly ? "ref readonly " : "ref ";
        var typeField = context.TypeFieldName;

        if (!isReadOnly)
        {
            blocks.Add(v.IsEmpty
                ? $"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {v.Accessibility} void Set({v.Name} value) => this = new(value);
                    """
                : $"""
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {v.Accessibility} void Set(scoped in {v.Name} value) => this = new(in value);
                    """);
        }

        blocks.Add(v.IsEmpty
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
                """);

        if (!v.IsEmpty)
        {
            blocks.Add($$"""
                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{v.Accessibility}} {{refReturn}}{{v.Name}} As{{v.RawName}}Ref()
                {
                    if ({{typeField}} != {{v.TagExpression}})
                        ThrowInvalidVariant({{typeField}}, {{v.TagExpression}});

                    return ref {{GetFieldAccess(context, v)}};
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{v.Accessibility}} {{refReturn}}{{v.Name}} As{{v.RawName}}Unchecked() => ref {{GetFieldAccess(context, v)}};
                """);
        }
    }

    private static string GetInstanceMethodsSection(TaggedCUnionContext context, bool supportsUtf8Format)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var displayName = target.DisplayName;
        var ro = target.IsReadOnly ? string.Empty : "readonly ";
        var typeField = context.TypeFieldName;
        var blocks = new List<string>(24);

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
                ? $"{v.TagExpression} => \"{displayName}.{v.RawName}\","
                : $"{v.TagExpression} => $\"{displayName}.{v.RawName}({{{GetFieldAccess(context, v)}}})\","));

        var tryFormatCharArms = string.Join(
            "\n    ",
            context.Variants.Select(v => v.IsEmpty
                ? $"{v.TagExpression} => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.{v.RawName}\", out charsWritten),"
                : $"{v.TagExpression} => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.{v.RawName}({{{GetFieldAccess(context, v)}}})\", out charsWritten),"));

        var noneToStringArm = context.HasNone && context.NoneTagExpression is not null
            ? $"\n    {context.NoneTagExpression} => \"{displayName}.None\","
            : string.Empty;

        var noneTryFormatCharArm = context.HasNone && context.NoneTagExpression is not null
            ? $"\n    {context.NoneTagExpression} => MemoryExtensions.TryWrite(destination, provider, $\"{displayName}.None\", out charsWritten),"
            : string.Empty;

        blocks.Add($$"""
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
            """);

        if (!target.IsReadOnly)
        {
            blocks.Add("""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => this = default;
                """);
        }

        foreach (var v in context.Variants.Where(static v => v.Accessibility == "public"))
        {
            AppendVariantInstanceMethods(blocks, context, v);
        }

        blocks.Add($$"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {{ro}}bool Equals(in {{name}} other) =>
                {{typeField}} == other.{{typeField}} && {{typeField}} switch
                {
                    {{equalsArms}}
                    _ => true
                };

            public {{ro}}bool TryFormat(Span<char> destination, out int charsWritten, IFormatProvider? provider = null) => {{typeField}} switch
            {
                {{tryFormatCharArms}}{{noneTryFormatCharArm}}
                _ => MemoryExtensions.TryWrite(destination, provider, $"{{displayName}}({{{typeField}}})", out charsWritten)
            };
            """);

        if (supportsUtf8Format)
        {
            var tryFormatUtf8Arms = string.Join(
                "\n    ",
                context.Variants.Select(v => v.IsEmpty
                    ? $"{v.TagExpression} => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.{v.RawName}\", out bytesWritten),"
                    : $"{v.TagExpression} => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.{v.RawName}({{{GetFieldAccess(context, v)}}})\", out bytesWritten),"));

            var noneTryFormatUtf8Arm = context.HasNone && context.NoneTagExpression is not null
                ? $"\n    {context.NoneTagExpression} => Utf8.TryWrite(utf8Destination, provider, $\"{displayName}.None\", out bytesWritten),"
                : string.Empty;

            blocks.Add($$"""
                public {{ro}}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, IFormatProvider? provider = null) => {{typeField}} switch
                {
                    {{tryFormatUtf8Arms}}{{noneTryFormatUtf8Arm}}
                    _ => Utf8.TryWrite(utf8Destination, provider, $"{{displayName}}({{{typeField}}})", out bytesWritten)
                };
                """);
        }

        foreach (var v in context.Variants
            .Where(static v => v.Accessibility is not "public" and not "private")
            .OrderBy(static v => SymbolExtensions.GetVisibilitySortOrder(v.Accessibility)))
        {
            AppendVariantInstanceMethods(blocks, context, v);
        }

        blocks.Add($"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {ro}bool IEquatable<{name}>.Equals({name} other) => Equals(in other);

            {ro}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

            {ro}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                TryFormat(destination, out charsWritten, provider);
            """);

        if (supportsUtf8Format)
        {
            blocks.Add($"""
                {ro}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                    TryFormat(utf8Destination, out bytesWritten, provider);
                """);
        }

        foreach (var v in context.Variants.Where(static v => v.Accessibility == "private"))
        {
            AppendVariantInstanceMethods(blocks, context, v);
        }

        return string.Join("\n\n", blocks);
    }

    private static string GetOperatorMembers(TaggedCUnionContext context)
    {
        var name = context.Target.DeclarationName;
        var blocks = new List<string>(context.Variants.Length + 2)
        {
            $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, in {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, in {name} right) => !left.Equals(in right);
            """
        };

        foreach (var v in context.Variants.Where(static v => v.Accessibility == "public"))
        {
            var ctorArg = v.IsEmpty ? "value" : "in value";
            blocks.Add($"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {name}({v.Name} value) => new({ctorArg});
                """);
        }

        blocks.Add($"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator ==({name} left, {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator !=({name} left, {name} right) => !left.Equals(in right);
            """);

        return string.Join("\n\n", blocks);
    }

    private static string GetGeneratedEnumSection(TaggedCUnionContext context)
    {
        if (context.GeneratedEnumName is null)
            return string.Empty;

        var entries = new List<string>(context.Variants.Length + 1);
        if (context.HasNone)
            entries.Add("None = 0");

        foreach (var v in context.Variants)
        {
            entries.Add(v.ExplicitEnumValue is not null ? $"{v.Name} = {v.ExplicitEnumValue}" : v.Name);
        }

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
            context.Variants
                .OrderBy(static v => SymbolExtensions.GetVisibilitySortOrder(v.Accessibility))
                .Select(static v =>
                {
                    var ro = v.IsReadOnly ? "readonly " : string.Empty;
                    var kind = v.IsRecord ? "record struct" : "struct";
                    return v.HasManualStructLayout
                        ? $"{v.Accessibility} {ro}partial {kind} {v.Name};"
                        : $"""
                            [StructLayout(LayoutKind.Sequential)]
                            {v.Accessibility} {ro}partial {kind} {v.Name};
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
                .Select(static v => $"[FieldOffset(0)]\n    public {v.Name} V_{v.RawName};"));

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
                context.HasNone ? $"public static {name} None => default;" : string.Empty,
                GetNonPrivateEmptyVariantFactoriesSection(context),
                GetConstructorsSection(context, hasNonEmptyVariants),
                GetPropertiesSection(context),
                GetStaticHelperMethodsSection(context, hasNonEmptyVariants),
                GetInstanceMethodsSection(context, supportsUtf8Format),
                GetOperatorMembers(context),
                GetGeneratedEnumSection(context),
                GetVariantLayoutPartialsSection(context),
                GetNestedPayloadStructSection(context, hasNonEmptyVariants)
            ]);
    }
}
