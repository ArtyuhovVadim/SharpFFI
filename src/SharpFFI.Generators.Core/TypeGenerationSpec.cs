using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.Core;

public abstract class TypeGenerationSpec
{
    public abstract IReadOnlyList<AttributeRule> Rules { get; }

    public virtual void Analyze(SymbolAnalysisContext context, AttributeData attribute) { }
}

public abstract class TypeGenerationSpec<TContext> : TypeGenerationSpec where TContext : struct, IEquatable<TContext>
{
    public virtual bool IsSyntaxValid(SyntaxNode syntax, CancellationToken token) => true;

    public virtual bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in TContext context, CancellationToken token) => true;

    public virtual TContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target, CancellationToken token) =>
        CreateContext(generatorContext, target);

    public virtual TContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target) => default;
}
