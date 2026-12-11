using System.Runtime.InteropServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpFFI.Generators.Core;

internal static class SymbolExtensions
{
    public const string TypeGeneratorBaseMetadataName = "SharpFFI.Primitives.Annotations.TypeGeneratorAttribute";
    public const string StructLayoutAttributeFullName = "System.Runtime.InteropServices.StructLayoutAttribute";

    private const string TypeGeneratorAttributeName = "TypeGeneratorAttribute";
    private const string AnnotationsNamespace = "SharpFFI.Primitives.Annotations";

    private static readonly SymbolDisplayFormat EscapedNamespaceFormat = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        miscellaneousOptions: SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    private static readonly SymbolDisplayFormat EscapedMinimallyQualifiedFormat =
        SymbolDisplayFormat.MinimallyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.EscapeKeywordIdentifiers);

    private static readonly SymbolDisplayFormat NullableFullyQualifiedFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static string GetEscapedNamespace(this ISymbol symbol) => symbol.ContainingNamespace is { IsGlobalNamespace: false } ns ? ns.ToDisplayString(EscapedNamespaceFormat) : string.Empty;

    public static string GetShortName(this ITypeSymbol symbol) => symbol.ToDisplayString(EscapedMinimallyQualifiedFormat);

    public static string GetFullyQualifiedName(this ITypeSymbol symbol) => symbol.ToDisplayString(NullableFullyQualifiedFormat);

    public static string EscapeIdentifier(string name) => SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? $"@{name}" : name;

    public static string EscapeXml(string text) => text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");

    public static int GetVisibilitySortOrder(string formattedAccessibility) => formattedAccessibility switch
    {
        "public" => 0,
        "internal" => 1,
        "protected internal" => 2,
        "protected" => 3,
        "private protected" => 4,
        _ => 5
    };

    public static string IndentBlock(string body, string indent = "    ")
    {
        var sb = new StringBuilder(body.Length + 64);
        using var reader = new StringReader(body);
        var first = true;

        while (reader.ReadLine() is { } line)
        {
            if (!first)
            {
                sb.AppendLine();
            }

            first = false;
            if (!string.IsNullOrWhiteSpace(line))
            {
                sb.Append(indent).Append(line);
            }
        }

        return sb.ToString();
    }

    public static int GetIntArgument(this AttributeData attribute) => attribute.ConstructorArguments is { Length: > 0 } args && args[0].Value is int value ? value : 0;

    public static Location GetArgumentLocation(this AttributeData attribute, int index, INamedTypeSymbol fallbackSymbol, CancellationToken cancellationToken) => attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) switch
    {
        AttributeSyntax { ArgumentList.Arguments: var args } when index < args.Count => args[index].GetLocation(),
        _ => fallbackSymbol.Locations.FirstOrDefault() ?? Location.None
    };

    public static Location GetTypeArgumentLocation(this AttributeData attribute, int index, INamedTypeSymbol fallbackSymbol, CancellationToken cancellationToken)
    {
        if (attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) is AttributeSyntax attrSyntax)
        {
            if (attrSyntax.Name.DescendantNodesAndSelf().OfType<TypeArgumentListSyntax>().LastOrDefault() is { Arguments: var typeArgs } && index < typeArgs.Count)
            {
                return typeArgs[index].GetLocation();
            }

            return attrSyntax.GetLocation();
        }

        return fallbackSymbol.Locations.FirstOrDefault() ?? Location.None;
    }

    public static Location GetNamedArgumentLocation(this AttributeData attribute, string argumentName, INamedTypeSymbol fallbackSymbol, CancellationToken cancellationToken)
    {
        if (attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) is AttributeSyntax { ArgumentList.Arguments: var args } attrSyntax)
        {
            foreach (var arg in args)
            {
                if (arg.NameEquals?.Name.Identifier.ValueText == argumentName)
                {
                    return arg.GetLocation();
                }
            }

            return attrSyntax.GetLocation();
        }

        return fallbackSymbol.Locations.FirstOrDefault() ?? Location.None;
    }

    public static string FormatAccessibility(this Accessibility accessibility) => accessibility switch
    {
        Accessibility.Public => "public",
        Accessibility.Internal => "internal",
        Accessibility.ProtectedOrInternal => "protected internal",
        Accessibility.Protected => "protected",
        Accessibility.ProtectedAndInternal => "private protected",
        _ => "private"
    };

    public static bool HasValidGeneratorAttributes(this INamedTypeSymbol symbol, bool allowMultipleSameKind = false)
    {
        INamedTypeSymbol? firstDef = null;

        foreach (var attribute in symbol.GetAttributes())
        {
            if (!attribute.AttributeClass.IsTypeGeneratorAttribute())
            {
                continue;
            }

            var currentDef = attribute.AttributeClass!.OriginalDefinition;
            if (firstDef is null)
            {
                firstDef = currentDef;
                continue;
            }

            if (!allowMultipleSameKind || !SymbolEqualityComparer.Default.Equals(firstDef, currentDef))
            {
                return false;
            }
        }

        return firstDef is not null;
    }

    public static bool IsTypeGeneratorAttribute(this INamedTypeSymbol? attributeClass)
    {
        for (var baseType = attributeClass?.BaseType; baseType is not null; baseType = baseType.BaseType)
        {
            if (baseType.Name == TypeGeneratorAttributeName && baseType.ContainingNamespace?.ToDisplayString() == AnnotationsNamespace)
            {
                return true;
            }
        }

        return false;
    }

    public static bool IsDirectlyAutoLayout(this INamedTypeSymbol named)
    {
        if (named.IsTupleType || named.SpecialType == SpecialType.System_DateTime || named.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
        {
            return true;
        }

        if (named.ContainingNamespace is { IsGlobalNamespace: false } ns &&
            ns.ToDisplayString() == "System" &&
            named.Name is "ValueTuple" or "DateTimeOffset")
        {
            return true;
        }

        foreach (var attr in named.OriginalDefinition.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == StructLayoutAttributeFullName &&
                attr.ConstructorArguments is { Length: > 0 } args &&
                args[0].Value is (int)LayoutKind.Auto)
            {
                return true;
            }
        }

        return false;
    }

    public static bool HasAutoLayout(this ITypeSymbol type) => HasAutoLayoutCore(type, visited: null);

    public static IEnumerable<AttributeData> EnumerateStructLayoutAttributes(this INamedTypeSymbol symbol)
    {
        foreach (var attr in symbol.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == StructLayoutAttributeFullName &&
                !IsGeneratedSyntaxReference(attr.ApplicationSyntaxReference))
            {
                yield return attr;
            }
        }
    }

    public static bool HasStructLayoutAttribute(this INamedTypeSymbol symbol) => symbol.EnumerateStructLayoutAttributes().Any();

    public static bool HasUserInstanceStateMembers(this INamedTypeSymbol symbol) => symbol.EnumerateUserInstanceStateMembers().Any();

    public static IEnumerable<ISymbol> EnumerateUserInstanceStateMembers(this INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.GetMembers())
        {
            if (member is not IFieldSymbol { IsStatic: false, IsConst: false } field)
            {
                continue;
            }

            var target = !field.IsImplicitlyDeclared
                ? (ISymbol)field
                : field.AssociatedSymbol as IPropertySymbol ?? (ISymbol?)(field.AssociatedSymbol as IEventSymbol);

            if (target is not null && !target.DeclaringSyntaxReferences.All(IsGeneratedSyntaxReference))
            {
                yield return target;
            }
        }
    }

    public static List<IMethodSymbol> FindOrdinaryMethods(this INamedTypeSymbol symbol, string methodName)
    {
        var list = new List<IMethodSymbol>(1);
        foreach (var member in symbol.GetMembers(methodName))
        {
            if (member is IMethodSymbol { MethodKind: MethodKind.Ordinary, IsImplicitlyDeclared: false } method)
            {
                list.Add(method);
            }
        }

        return list;
    }

    public static bool TryGetTopLevelExtensionTarget(
        this INamedTypeSymbol symbol,
        out string extensionAccessibility,
        out string extensionClassPrefix,
        out string qualifiedRawTypeName)
    {
        extensionAccessibility = string.Empty;
        extensionClassPrefix = string.Empty;
        qualifiedRawTypeName = string.Empty;

        var isAllPublic = true;
        var segments = new Stack<string>();
        var rawSegments = new Stack<string>();

        for (var current = symbol; current is not null; current = current.ContainingType)
        {
            if (!SymbolEqualityComparer.Default.Equals(current, symbol) && (!current.TypeParameters.IsEmpty || current.IsRefLikeType))
            {
                return false;
            }

            switch (current.DeclaredAccessibility)
            {
                case Accessibility.Public:
                    break;
                case Accessibility.Internal:
                case Accessibility.ProtectedOrInternal:
                    isAllPublic = false;
                    break;
                default:
                    return false;
            }

            segments.Push(EscapeIdentifier(current.Name));
            rawSegments.Push(current.Name);
        }

        extensionAccessibility = isAllPublic ? "public" : "internal";
        extensionClassPrefix = string.Join("_", rawSegments);
        qualifiedRawTypeName = string.Join(".", segments);
        return true;
    }

    private static bool HasAutoLayoutCore(ITypeSymbol type, HashSet<ITypeSymbol>? visited)
    {
        if (type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer or TypeKind.Enum or TypeKind.TypeParameter ||
            type is not INamedTypeSymbol named)
        {
            return false;
        }

        if (named.IsDirectlyAutoLayout())
        {
            return true;
        }

        visited ??= new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        if (!visited.Add(named))
        {
            return false;
        }

        foreach (var member in named.GetMembers())
        {
            if (member is IFieldSymbol { IsStatic: false, IsConst: false } field && HasAutoLayoutCore(field.Type, visited))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsGeneratedSyntaxReference(SyntaxReference? syntaxReference) => syntaxReference?.SyntaxTree.FilePath is { Length: > 0 } path
        && (path.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".generated.cs", StringComparison.OrdinalIgnoreCase));
}
