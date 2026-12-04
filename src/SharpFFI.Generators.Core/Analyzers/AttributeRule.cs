using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpFFI.Generators.Core.Analyzers;

public sealed class AttributeRule(string attributeFullName)
{
    public const string RequiredModifierPropertyName = "RequiredModifier";

    public string AttributeFullName { get; } = attributeFullName;

    public HashSet<SyntaxKind> RequiredModifiers { get; } = [];

    public HashSet<SyntaxKind> ForbiddenModifiers { get; } = [];

    public int? ExpectedArity { get; private set; }

    public AttributeRule Require(params SyntaxKind[] modifiers)
    {
        foreach (var modifier in modifiers)
            RequiredModifiers.Add(modifier);

        return this;
    }

    public AttributeRule Forbid(params SyntaxKind[] modifiers)
    {
        foreach (var modifier in modifiers)
            ForbiddenModifiers.Add(modifier);

        return this;
    }

    public AttributeRule RequireArity(int arity)
    {
        ExpectedArity = arity;
        return this;
    }

    public bool IsSyntaxValid(SyntaxNode syntaxNode)
    {
        if (syntaxNode is not StructDeclarationSyntax syntax)
            return false;

        if (ExpectedArity is { } arity && (syntax.TypeParameterList?.Parameters.Count ?? 0) != arity)
            return false;

        foreach (var required in RequiredModifiers)
        {
            if (!syntax.Modifiers.Any(required))
                return false;
        }

        foreach (var modifier in syntax.Modifiers)
        {
            if (ForbiddenModifiers.Contains(modifier.Kind()))
                return false;
        }

        for (var parent = syntax.Parent as TypeDeclarationSyntax; parent is not null; parent = parent.Parent as TypeDeclarationSyntax)
        {
            if (!parent.Modifiers.Any(SyntaxKind.PartialKeyword))
                return false;
        }

        return true;
    }

    public bool IsSymbolValid(INamedTypeSymbol symbol)
    {
        if (symbol.IsRecord || !symbol.HasSingleGeneratorAttribute())
            return false;

        if (ExpectedArity is { } arity && symbol.TypeParameters.Length != arity)
            return false;

        if (ForbiddenModifiers.Contains(SyntaxKind.ReadOnlyKeyword) && symbol.IsReadOnly)
            return false;

        if (ForbiddenModifiers.Contains(SyntaxKind.RefKeyword) && symbol.IsRefLikeType)
            return false;

        if (RequiredModifiers.Contains(SyntaxKind.ReadOnlyKeyword) && !symbol.IsReadOnly)
            return false;

        return true;
    }
}
