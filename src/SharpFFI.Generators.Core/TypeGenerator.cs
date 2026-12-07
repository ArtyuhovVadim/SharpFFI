using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace SharpFFI.Generators.Core;

public abstract class TypeGenerator<TContext>(TypeGenerationSpec<TContext> spec) : IIncrementalGenerator
    where TContext : struct, IEquatable<TContext>
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        foreach (var rule in spec.Rules)
        {
            var provider = context.SyntaxProvider
                .ForAttributeWithMetadataName(
                    fullyQualifiedMetadataName: rule.AttributeFullName,
                    predicate: (syntax, token) => rule.IsSyntaxValid(syntax) && spec.IsSyntaxValid(syntax, token),
                    transform: (generatorContext, token) =>
                    {
                        if (generatorContext.TargetSymbol is not INamedTypeSymbol symbol || generatorContext.Attributes.Length != 1 || !rule.IsSymbolValid(symbol))
                            return default;

                        var allowUnsafe = generatorContext.SemanticModel.Compilation.Options is CSharpCompilationOptions { AllowUnsafe: true };
                        var target = TargetStructInfo.From(symbol, allowUnsafe, token);
                        var model = spec.CreateContext(generatorContext, target);

                        return spec.IsSemanticValid(generatorContext, in model, token) ? (IsValid: true, target.HintName, Context: model) : default;
                    })
                .Where(static item => item.IsValid)
                .Select(static (item, _) => (item.HintName, item.Context));

            context.RegisterSourceOutput(provider, (productionContext, item) => productionContext.AddSource(item.HintName, SourceText.From(GenerateSource(item.Context), Encoding.UTF8)));
        }
    }

    protected abstract string GenerateSource(TContext context);
}
