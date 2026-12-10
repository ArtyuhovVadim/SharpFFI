using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.Core;

public abstract class TypeGenerator<TContext>(TypeGenerationSpec<TContext> spec) : IIncrementalGenerator
    where TContext : struct, IEquatable<TContext>
{
    private static bool IsPrimaryAttributedDeclaration(
        INamedTypeSymbol symbol,
        SyntaxNode targetNode,
        INamedTypeSymbol expectedAttributeDef,
        CancellationToken cancellationToken)
    {
        foreach (var attribute in symbol.GetAttributes())
        {
            if (!SymbolEqualityComparer.Default.Equals(attribute.AttributeClass?.OriginalDefinition, expectedAttributeDef))
            {
                continue;
            }

            if (attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken)?.FirstAncestorOrSelf<SyntaxNode>(static n => n.IsKind(SyntaxKind.StructDeclaration)) is { } firstStruct)
            {
                return firstStruct == targetNode;
            }
        }

        return true;
    }

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var compilationFlags = context.CompilationProvider.Select(static (compilation, _) => (
            AllowUnsafe: compilation.Options is CSharpCompilationOptions { AllowUnsafe: true },
            HasDisableRuntimeMarshalling: AttributeRule.HasDisableRuntimeMarshalling(compilation)));

        foreach (var rule in spec.Rules)
        {
            var candidates = context.SyntaxProvider
                .ForAttributeWithMetadataName(
                    fullyQualifiedMetadataName: rule.AttributeFullName,
                    predicate: (syntax, token) => rule.IsSyntaxValid(syntax) && spec.IsSyntaxValid(syntax, token),
                    transform: static (generatorContext, _) => generatorContext);

            var provider = candidates
                .Combine(compilationFlags)
                .Select((pair, token) =>
                {
                    var (generatorContext, flags) = pair;
                    if (generatorContext.TargetSymbol is not INamedTypeSymbol symbol ||
                        generatorContext.Attributes.IsEmpty ||
                        (!rule.AllowsMultiple && generatorContext.Attributes.Length != 1) ||
                        !rule.IsCompilationValid(flags.AllowUnsafe, flags.HasDisableRuntimeMarshalling) ||
                        !rule.IsSymbolValid(symbol))
                    {
                        return default;
                    }

                    if (rule.AllowsMultiple &&
                        generatorContext.Attributes[0].AttributeClass?.OriginalDefinition is { } expectedAttrDef &&
                        !IsPrimaryAttributedDeclaration(symbol, generatorContext.TargetNode, expectedAttrDef, token))
                    {
                        return default;
                    }

                    var target = TargetStructInfo.From(symbol, flags.AllowUnsafe, token);
                    var model = spec.CreateContext(generatorContext, target, token);

                    return spec.IsSemanticValid(generatorContext, in model, token)
                        ? (IsValid: true, target.HintName, Context: model)
                        : default;
                })
                .Where(static item => item.IsValid)
                .Select(static (item, _) => (item.HintName, item.Context));

            context.RegisterSourceOutput(
                provider,
                (productionContext, item) => productionContext.AddSource(item.HintName, SourceText.From(GenerateSource(item.Context), Encoding.UTF8)));
        }
    }

    protected abstract string GenerateSource(TContext context);
}
