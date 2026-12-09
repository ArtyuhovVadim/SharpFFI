using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpFFI.Generators.Core;

public static class SymbolExtensions
{
    public const string TypeGeneratorBaseMetadataName = "SharpFFI.Annotations.TypeGeneratorAttribute";

    private const string TypeGeneratorAttributeName = "TypeGeneratorAttribute";
    private const string AnnotationsNamespace = "SharpFFI.Annotations";

    private static readonly SymbolDisplayFormat NullableFullyQualifiedFormat = SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static string GetShortName(this ITypeSymbol symbol) => symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

    public static string GetFullyQualifiedName(this ITypeSymbol symbol) => symbol.ToDisplayString(NullableFullyQualifiedFormat);

    public static int GetIntArgument(this AttributeData attribute) =>
        attribute.ConstructorArguments.Length > 0 && attribute.ConstructorArguments[0].Value is int value ? value : 0;

    public static Location GetArgumentLocation(this AttributeData attribute, int index, INamedTypeSymbol fallbackSymbol, CancellationToken cancellationToken) =>
        attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) is AttributeSyntax { ArgumentList.Arguments: var args } && index < args.Count
            ? args[index].GetLocation()
            : fallbackSymbol.Locations.FirstOrDefault() ?? Location.None;

    public static Location GetTypeArgumentLocation(this AttributeData attribute, int index, INamedTypeSymbol fallbackSymbol, CancellationToken cancellationToken)
    {
        if (attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken) is AttributeSyntax attrSyntax)
        {
            return attrSyntax.Name.DescendantNodesAndSelf().OfType<TypeArgumentListSyntax>().LastOrDefault() is { Arguments: var typeArgs } && index < typeArgs.Count
                ? typeArgs[index].GetLocation()
                : attrSyntax.GetLocation();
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
                    return arg.GetLocation();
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

    public static bool HasSingleGeneratorAttribute(this INamedTypeSymbol symbol)
    {
        var count = 0;

        if (symbol.GetAttributes().Any(attribute => attribute.AttributeClass.IsTypeGeneratorAttribute() && ++count > 1))
            return false;

        return count == 1;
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
}
