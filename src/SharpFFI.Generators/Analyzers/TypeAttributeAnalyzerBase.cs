using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Analyzers;

public abstract class TypeAttributeAnalyzerBase(params TypeGenerationSpec[] specs) : DiagnosticAnalyzer
{
    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => DiagnosticDescriptors.All;

    private static void Analyze(
        SymbolAnalysisContext context,
        Dictionary<INamedTypeSymbol, (TypeGenerationSpec Spec, AttributeRule Rule)> rulesBySymbol,
        bool allowUnsafe,
        bool hasDisableRuntimeMarshalling)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        AttributeData? firstAttribute = null;
        var hasConflict = false;

        foreach (var attribute in symbol.GetAttributes())
        {
            if (attribute.AttributeClass is not { } attributeClass || !attributeClass.IsTypeGeneratorAttribute())
            {
                continue;
            }

            if (firstAttribute is null)
            {
                firstAttribute = attribute;
                continue;
            }

            var firstClass = firstAttribute.AttributeClass!;
            var isSameAllowMultiple =
                rulesBySymbol.TryGetValue(attributeClass.OriginalDefinition, out var conflictEntry) &&
                conflictEntry.Rule.AllowsMultiple &&
                SymbolEqualityComparer.Default.Equals(firstClass.OriginalDefinition, attributeClass.OriginalDefinition);

            if (!isSameAllowMultiple)
            {
                hasConflict = true;
                if (GetTargetDeclaration(attribute, symbol, context.CancellationToken) is { } conflictSyntax)
                {
                    ReportConflictingAttribute(context, attribute, conflictSyntax, symbol.Name, firstClass.GetShortName(), attributeClass.GetShortName());
                }
            }
        }

        if (firstAttribute is null || hasConflict)
        {
            return;
        }

        var primaryClass = firstAttribute.AttributeClass!;
        if (!rulesBySymbol.TryGetValue(primaryClass.OriginalDefinition, out var entry) ||
            GetTargetDeclaration(firstAttribute, symbol, context.CancellationToken) is not { } syntax)
        {
            return;
        }

        var attributeName = primaryClass.GetShortName();

        if (entry.Rule.RequiresAllowUnsafe && !allowUnsafe)
        {
            var location = firstAttribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken)?.GetLocation()
                ?? syntax.Identifier.GetLocation();
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.UnsafeBlocksRequiredError,
                location,
                symbol.Name,
                attributeName));
        }

        if (entry.Rule.RequiresDisableRuntimeMarshalling && !hasDisableRuntimeMarshalling)
        {
            var location = firstAttribute.ApplicationSyntaxReference?.GetSyntax(context.CancellationToken)?.GetLocation()
                ?? syntax.Identifier.GetLocation();
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.DisableRuntimeMarshallingRequiredError,
                location,
                symbol.Name,
                attributeName));
        }

        CheckModifiersAndDeclarations(context, symbol, syntax, attributeName, entry.Rule);

        if (entry.Rule.ExpectedArity is { } expectedArity)
        {
            CheckArity(context, syntax, symbol, attributeName, expectedArity);
        }

        entry.Spec.Analyze(context, firstAttribute);
    }

    private static void CheckModifiersAndDeclarations(
        SymbolAnalysisContext context,
        INamedTypeSymbol symbol,
        TypeDeclarationSyntax primarySyntax,
        string attributeName,
        AttributeRule rule)
    {
        var typeName = symbol.Name;
        var checkedParents = new HashSet<SyntaxNode>();

        foreach (var syntaxRef in symbol.DeclaringSyntaxReferences)
        {
            if (syntaxRef.GetSyntax(context.CancellationToken) is not TypeDeclarationSyntax partSyntax)
            {
                continue;
            }

            if (partSyntax is RecordDeclarationSyntax recordSyntax)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.ForbiddenModifierError,
                    recordSyntax.Keyword.GetLocation(),
                    typeName,
                    attributeName,
                    recordSyntax.Keyword.ValueText));
            }

            foreach (var modifier in partSyntax.Modifiers)
            {
                if (modifier.IsKind(SyntaxKind.FileKeyword) || rule.ForbiddenModifiers.Contains(modifier.Kind()))
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.ForbiddenModifierError,
                        modifier.GetLocation(),
                        typeName,
                        attributeName,
                        modifier.ValueText));
                }
            }

            if (rule.RequiredModifiers.Contains(SyntaxKind.PartialKeyword) && !partSyntax.Modifiers.Any(SyntaxKind.PartialKeyword))
            {
                ReportMissingModifier(context, partSyntax, typeName, attributeName, SyntaxKind.PartialKeyword);
            }

            for (var parent = partSyntax.Parent as TypeDeclarationSyntax; parent is not null; parent = parent.Parent as TypeDeclarationSyntax)
            {
                if (!checkedParents.Add(parent))
                {
                    continue;
                }

                if (!parent.Modifiers.Any(SyntaxKind.PartialKeyword))
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.EnclosingTypeMustBePartialError,
                        parent.Identifier.GetLocation(),
                        parent.Identifier.ValueText,
                        typeName));
                }

                foreach (var parentModifier in parent.Modifiers)
                {
                    if (parentModifier.IsKind(SyntaxKind.FileKeyword))
                    {
                        context.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.ForbiddenModifierError,
                            parentModifier.GetLocation(),
                            parent.Identifier.ValueText,
                            attributeName,
                            parentModifier.ValueText));
                    }
                }

                if (rule.ForbidsEnclosingTypeParameters && parent.TypeParameterList is { Parameters.Count: > 0 } parentTypeParams)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidTypeArityError,
                        parentTypeParams.GetLocation(),
                        parent.Identifier.ValueText,
                        attributeName,
                        0,
                        parentTypeParams.Parameters.Count));
                }
            }
        }

        foreach (var required in rule.RequiredModifiers)
        {
            if (required == SyntaxKind.PartialKeyword)
            {
                continue;
            }

            var isPresent = required switch
            {
                SyntaxKind.ReadOnlyKeyword => symbol.IsReadOnly,
                SyntaxKind.RefKeyword => symbol.IsRefLikeType,
                _ => primarySyntax.Modifiers.Any(required)
            };

            if (!isPresent)
            {
                ReportMissingModifier(context, primarySyntax, typeName, attributeName, required);
            }
        }
    }

    private static void ReportMissingModifier(
        SymbolAnalysisContext context,
        TypeDeclarationSyntax syntax,
        string typeName,
        string attributeName,
        SyntaxKind required)
    {
        var modifierText = SyntaxFacts.GetText(required);
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.RequiredModifierMissingError,
            syntax.Identifier.GetLocation(),
            typeName,
            attributeName,
            modifierText));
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
        {
            return;
        }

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

    private static TypeDeclarationSyntax? GetTargetDeclaration(AttributeData attribute, INamedTypeSymbol symbol, CancellationToken cancellationToken) => attribute.ApplicationSyntaxReference?.GetSyntax(cancellationToken)?.FirstAncestorOrSelf<TypeDeclarationSyntax>()
        ?? symbol.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) as TypeDeclarationSyntax;

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();

        context.RegisterCompilationStartAction(compilationContext =>
        {
            if (compilationContext.Compilation.GetTypeByMetadataName(SymbolExtensions.TypeGeneratorBaseMetadataName) is null)
            {
                return;
            }

            var rulesBySymbol = new Dictionary<INamedTypeSymbol, (TypeGenerationSpec Spec, AttributeRule Rule)>(SymbolEqualityComparer.Default);
            foreach (var spec in specs)
            {
                foreach (var rule in spec.Rules)
                {
                    if (compilationContext.Compilation.GetTypeByMetadataName(rule.AttributeFullName) is { } attributeSymbol)
                    {
                        rulesBySymbol[attributeSymbol] = (spec, rule);
                    }
                }
            }

            if (rulesBySymbol.Count == 0)
            {
                return;
            }

            var allowUnsafe = compilationContext.Compilation.Options is CSharpCompilationOptions { AllowUnsafe: true };
            var hasDisableRuntimeMarshalling = AttributeRule.HasDisableRuntimeMarshalling(compilationContext.Compilation);

            compilationContext.RegisterSymbolAction(
                ctx => Analyze(ctx, rulesBySymbol, allowUnsafe, hasDisableRuntimeMarshalling),
                SymbolKind.NamedType);
        });
    }
}
