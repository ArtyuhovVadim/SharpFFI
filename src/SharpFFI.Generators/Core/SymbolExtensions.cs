using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpFFI.Generators.Core;

public static class SymbolExtensions
{
    public const string TypeGeneratorBaseMetadataName = "SharpFFI.Primitives.Annotations.TypeGeneratorAttribute";
    public const string StructLayoutAttributeFullName = "System.Runtime.InteropServices.StructLayoutAttribute";

    private const string TypeGeneratorAttributeName = "TypeGeneratorAttribute";
    private const string AnnotationsNamespace = "SharpFFI.Primitives.Annotations";

    private static readonly SymbolDisplayFormat NullableFullyQualifiedFormat =
        SymbolDisplayFormat.FullyQualifiedFormat.AddMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.IncludeNullableReferenceTypeModifier);

    public static string GetShortName(this ITypeSymbol symbol) =>
        symbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);

    public static string GetFullyQualifiedName(this ITypeSymbol symbol) =>
        symbol.ToDisplayString(NullableFullyQualifiedFormat);

    public static string EscapeIdentifier(string name) =>
        SyntaxFacts.GetKeywordKind(name) != SyntaxKind.None ? $"@{name}" : name;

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

    public static bool HasStructLayoutAttribute(this INamedTypeSymbol symbol) =>
        symbol.EnumerateStructLayoutAttributes().Any();

    public static bool HasUserInstanceStateMembers(this INamedTypeSymbol symbol) =>
        symbol.EnumerateUserInstanceStateMembers().Any();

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
            if (member is IMethodSymbol { MethodKind: MethodKind.Ordinary } method && !method.IsImplicitlyDeclared)
            {
                list.Add(method);
            }
        }

        return list;
    }

    private static bool IsGeneratedSyntaxReference(SyntaxReference? syntaxReference)
    {
        if (syntaxReference is null)
        {
            return false;
        }

        var path = syntaxReference.SyntaxTree.FilePath;
        return !string.IsNullOrEmpty(path) &&
               (path.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase) ||
                path.EndsWith(".generated.cs", StringComparison.OrdinalIgnoreCase));
    }
}
