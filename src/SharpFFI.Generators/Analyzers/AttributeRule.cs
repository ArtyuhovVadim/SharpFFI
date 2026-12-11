using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Analyzers;

public sealed class AttributeRule(string attributeFullName)
{
    public const string DisableRuntimeMarshallingAttributeFullName = "System.Runtime.CompilerServices.DisableRuntimeMarshallingAttribute";

    public string AttributeFullName { get; } = attributeFullName;

    public HashSet<SyntaxKind> RequiredModifiers { get; } = [];

    public HashSet<SyntaxKind> ForbiddenModifiers { get; } = [];

    public int? ExpectedArity { get; private set; }

    public bool RequiresAllowUnsafe { get; private set; }

    public bool RequiresDisableRuntimeMarshalling { get; private set; }

    public bool AllowsMultiple { get; private set; }

    public bool ForbidsEnclosingTypeParameters { get; private set; }

    public static bool HasDisableRuntimeMarshalling(Compilation compilation)
    {
        if (compilation.GetTypeByMetadataName(DisableRuntimeMarshallingAttributeFullName) is not { } targetAttr)
        {
            return false;
        }

        foreach (var attribute in compilation.Assembly.GetAttributes())
        {
            if (SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, targetAttr))
            {
                return true;
            }
        }

        return false;
    }

    public AttributeRule Require(params SyntaxKind[] modifiers)
    {
        foreach (var modifier in modifiers)
        {
            RequiredModifiers.Add(modifier);
        }

        return this;
    }

    public AttributeRule Forbid(params SyntaxKind[] modifiers)
    {
        foreach (var modifier in modifiers)
        {
            ForbiddenModifiers.Add(modifier);
        }

        return this;
    }

    public AttributeRule RequireArity(int arity)
    {
        ExpectedArity = arity;
        return this;
    }

    public AttributeRule RequireAllowUnsafe()
    {
        RequiresAllowUnsafe = true;
        return this;
    }

    public AttributeRule RequireDisableRuntimeMarshalling()
    {
        RequiresDisableRuntimeMarshalling = true;
        return this;
    }

    public AttributeRule AllowMultiple()
    {
        AllowsMultiple = true;
        return this;
    }

    public AttributeRule ForbidEnclosingTypeParameters()
    {
        ForbidsEnclosingTypeParameters = true;
        return this;
    }

    public bool IsCompilationValid(Compilation compilation) => IsCompilationValid(compilation, out _);

    public bool IsCompilationValid(Compilation compilation, out bool allowUnsafe)
    {
        allowUnsafe = compilation.Options is CSharpCompilationOptions { AllowUnsafe: true };
        return (!RequiresAllowUnsafe || allowUnsafe) &&
               (!RequiresDisableRuntimeMarshalling || HasDisableRuntimeMarshalling(compilation));
    }

    public bool IsCompilationValid(bool allowUnsafe, bool hasDisableRuntimeMarshalling) => (!RequiresAllowUnsafe || allowUnsafe) && (!RequiresDisableRuntimeMarshalling || hasDisableRuntimeMarshalling);

    public bool IsSyntaxValid(SyntaxNode syntaxNode)
    {
        if (syntaxNode is not StructDeclarationSyntax syntax)
        {
            return false;
        }

        if (ExpectedArity is { } arity && (syntax.TypeParameterList?.Parameters.Count ?? 0) != arity)
        {
            return false;
        }

        if (syntax.Modifiers.Any(SyntaxKind.FileKeyword))
        {
            return false;
        }

        if (RequiredModifiers.Contains(SyntaxKind.PartialKeyword) && !syntax.Modifiers.Any(SyntaxKind.PartialKeyword))
        {
            return false;
        }

        foreach (var modifier in syntax.Modifiers)
        {
            if (ForbiddenModifiers.Contains(modifier.Kind()))
            {
                return false;
            }
        }

        for (var parent = syntax.Parent as TypeDeclarationSyntax; parent is not null; parent = parent.Parent as TypeDeclarationSyntax)
        {
            if (!parent.Modifiers.Any(SyntaxKind.PartialKeyword) || parent.Modifiers.Any(SyntaxKind.FileKeyword))
            {
                return false;
            }

            if (ForbidsEnclosingTypeParameters && parent.TypeParameterList is { Parameters.Count: > 0 })
            {
                return false;
            }
        }

        return true;
    }

    public bool IsSymbolValid(INamedTypeSymbol symbol)
    {
        if (symbol.IsRecord || symbol.IsFileLocal || !symbol.HasValidGeneratorAttributes(AllowsMultiple))
        {
            return false;
        }

        if (ExpectedArity is { } arity && symbol.TypeParameters.Length != arity)
        {
            return false;
        }

        for (var parent = symbol.ContainingType; parent is not null; parent = parent.ContainingType)
        {
            if (parent.IsFileLocal || (ForbidsEnclosingTypeParameters && !parent.TypeParameters.IsEmpty))
            {
                return false;
            }
        }

        if (ForbiddenModifiers.Contains(SyntaxKind.ReadOnlyKeyword) && symbol.IsReadOnly)
        {
            return false;
        }

        if (ForbiddenModifiers.Contains(SyntaxKind.RefKeyword) && symbol.IsRefLikeType)
        {
            return false;
        }

        if (RequiredModifiers.Contains(SyntaxKind.ReadOnlyKeyword) && !symbol.IsReadOnly)
        {
            return false;
        }

        if (RequiredModifiers.Contains(SyntaxKind.RefKeyword) && !symbol.IsRefLikeType)
        {
            return false;
        }

        if (RequiredModifiers.Contains(SyntaxKind.PartialKeyword))
        {
            foreach (var syntaxRef in symbol.DeclaringSyntaxReferences)
            {
                if (syntaxRef.GetSyntax() is TypeDeclarationSyntax decl && !decl.Modifiers.Any(SyntaxKind.PartialKeyword))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
