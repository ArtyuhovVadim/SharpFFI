using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace SharpFFI.Generators.Core.Analyzers;

public abstract class TypeAttributeAnalyzerBase(params TypeGenerationSpec[] specs) : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => DiagnosticDescriptors.All;

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(compilationContext =>
        {
            if (compilationContext.Compilation.GetTypeByMetadataName(SymbolExtensions.TypeGeneratorBaseMetadataName) is null)
                return;

            var rulesBySymbol = new Dictionary<INamedTypeSymbol, (TypeGenerationSpec Spec, AttributeRule Rule)>(SymbolEqualityComparer.Default);
            foreach (var spec in specs)
            {
                foreach (var rule in spec.Rules)
                {
                    if (compilationContext.Compilation.GetTypeByMetadataName(rule.AttributeFullName) is { } attributeSymbol)
                        rulesBySymbol[attributeSymbol] = (spec, rule);
                }
            }

            if (rulesBySymbol.Count == 0)
                return;

            compilationContext.RegisterSymbolAction(ctx => Analyze(ctx, rulesBySymbol), SymbolKind.NamedType);
        });
    }

    private static void Analyze(
        SymbolAnalysisContext context,
        Dictionary<INamedTypeSymbol, (TypeGenerationSpec Spec, AttributeRule Rule)> rulesBySymbol)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        AttributeData? firstAttribute = null;

        foreach (var attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass is not { } attributeClass || !attributeClass.IsTypeGeneratorAttribute())
                continue;

            var isFirst = firstAttribute is null;
            firstAttribute ??= attribute;

            if (!rulesBySymbol.TryGetValue(attributeClass.OriginalDefinition, out var entry))
                continue;

            if (GetTargetDeclaration(attribute, symbol, context.CancellationToken) is not { } syntax)
                continue;

            var attributeName = attributeClass.GetShortName();

            if (!isFirst)
                ReportConflictingAttribute(context, attribute, syntax, symbol.Name, firstAttribute.AttributeClass!.GetShortName(), attributeName);

            CheckModifiers(context, syntax, symbol.Name, attributeName, entry.Rule);
            CheckEnclosingTypes(context, syntax, symbol.Name);

            if (entry.Rule.ExpectedArity is { } expectedArity)
                CheckArity(context, syntax, symbol, attributeName, expectedArity);

            entry.Spec.Analyze(context, attribute);
        }
    }

    private static void CheckModifiers(
        SymbolAnalysisContext context,
        TypeDeclarationSyntax syntax,
        string typeName,
        string attributeName,
        AttributeRule rule)
    {
        if (syntax is RecordDeclarationSyntax recordSyntax)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.ForbiddenModifierError,
                recordSyntax.Keyword.GetLocation(),
                typeName,
                attributeName,
                recordSyntax.Keyword.ValueText));
        }

        foreach (var modifier in syntax.Modifiers)
        {
            if (rule.ForbiddenModifiers.Contains(modifier.Kind()))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ForbiddenModifierError,
                    modifier.GetLocation(),
                    typeName,
                    attributeName,
                    modifier.ValueText));
            }
        }

        foreach (var required in rule.RequiredModifiers)
        {
            if (!syntax.Modifiers.Any(required))
            {
                var modifierText = SyntaxFacts.GetText(required);
                var properties = ImmutableDictionary<string, string?>.Empty.Add(AttributeRule.RequiredModifierPropertyName, modifierText);
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.RequiredModifierMissingError,
                    syntax.Identifier.GetLocation(),
                    properties,
                    typeName,
                    attributeName,
                    modifierText));
            }
        }
    }

    private static void CheckEnclosingTypes(SymbolAnalysisContext context, TypeDeclarationSyntax syntax, string typeName)
    {
        for (var parent = syntax.Parent as TypeDeclarationSyntax; parent is not null; parent = parent.Parent as TypeDeclarationSyntax)
        {
            if (!parent.Modifiers.Any(SyntaxKind.PartialKeyword))
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.EnclosingTypeMustBePartialError,
                    parent.Identifier.GetLocation(),
                    parent.Identifier.ValueText,
                    typeName));
            }
        }
    }

    private static void CheckArity(
        SymbolAnalysisContext context,
        TypeDeclarationSyntax syntax,
        INamedTypeSymbol symbol,
        string attributeName,
        int expectedArity)
    {
        var actualArity = symbol.TypeParameters.Length;
        if (actualArity == expectedArity)
            return;

        var location = syntax.TypeParameterList?.GetLocation() ?? syntax.Identifier.GetLocation();
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.InvalidTypeArityError,
            location,
            symbol.Name,
            attributeName,
            expectedArity,
            actualArity));
    }

    private static void ReportConflictingAttribute(
        SymbolAnalysisContext context,
        AttributeData attribute,
        TypeDeclarationSyntax syntax,
        string typeName,
        string firstAttributeName,
        string secondAttributeName)
    {
        var location = attribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken)?.GetLocation()
            ?? syntax.Identifier.GetLocation();

        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.ConflictingAttributesError,
            location,
            typeName,
            firstAttributeName,
            secondAttributeName));
    }

    private static TypeDeclarationSyntax? GetTargetDeclaration(AttributeData attribute, INamedTypeSymbol symbol, CancellationToken cancellationToken) =>
        attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken)?.FirstAncestorOrSelf<TypeDeclarationSyntax>()
        ?? symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) as TypeDeclarationSyntax;
}
