using System.Collections.Immutable;
using System.Composition;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Editing;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.CodeFixes;

[Shared]
[ExportCodeFixProvider(LanguageNames.CSharp, Name = nameof(TypeModifierCodeFixProvider))]
public class TypeModifierCodeFixProvider : CodeFixProvider
{
    public override ImmutableArray<string> FixableDiagnosticIds { get; } =
    [
        DiagnosticDescriptors.ForbiddenModifierError.Id,
        DiagnosticDescriptors.RequiredModifierMissingError.Id,
        DiagnosticDescriptors.EnclosingTypeMustBePartialError.Id
    ];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        if (root is null)
            return;

        foreach (var diagnostic in context.Diagnostics)
        {
            var token = root.FindToken(diagnostic.Location.SourceSpan.Start);
            if (token.Parent?.AncestorsAndSelf().OfType<TypeDeclarationSyntax>().FirstOrDefault() is not { } typeDeclaration)
                continue;

            if (diagnostic.Id == DiagnosticDescriptors.ForbiddenModifierError.Id)
            {
                if (typeDeclaration.Modifiers.IndexOf(token) < 0)
                    continue;

                var forbidden = ToDeclarationModifier(token.ValueText);
                if (forbidden == DeclarationModifiers.None)
                    continue;

                var title = $"Remove '{token.ValueText}' modifier";
                context.RegisterCodeFix(
                    CodeAction.Create(title, ct => UpdateModifiersAsync(context.Document, typeDeclaration, forbidden, add: false, ct), title),
                    diagnostic);
                continue;
            }

            var requiredText = diagnostic.Properties.TryGetValue(AttributeRule.RequiredModifierPropertyName, out var prop) && !string.IsNullOrEmpty(prop)
                ? prop!
                : "partial";
            var required = ToDeclarationModifier(requiredText);
            var addTitle = $"Add '{requiredText}' modifier";

            context.RegisterCodeFix(
                CodeAction.Create(addTitle, ct => UpdateModifiersAsync(context.Document, typeDeclaration, required, add: true, ct), addTitle),
                diagnostic);
        }
    }

    private static async Task<Document> UpdateModifiersAsync(
        Document document,
        TypeDeclarationSyntax typeDeclaration,
        DeclarationModifiers modifier,
        bool add,
        CancellationToken cancellationToken)
    {
        var editor = await DocumentEditor.CreateAsync(document, cancellationToken).ConfigureAwait(false);
        var current = editor.Generator.GetModifiers(typeDeclaration);
        editor.SetModifiers(typeDeclaration, add ? current + modifier : current - modifier);
        return editor.GetChangedDocument();
    }

    private static DeclarationModifiers ToDeclarationModifier(string modifierText) => modifierText switch
    {
        "partial" => DeclarationModifiers.Partial,
        "readonly" => DeclarationModifiers.ReadOnly,
        "ref" => DeclarationModifiers.Ref,
        "static" => DeclarationModifiers.Static,
        "unsafe" => DeclarationModifiers.Unsafe,
        _ => DeclarationModifiers.None
    };
}
