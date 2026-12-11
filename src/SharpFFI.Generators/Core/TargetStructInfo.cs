using System.Text;
using Microsoft.CodeAnalysis;

namespace SharpFFI.Generators.Core;

public readonly record struct TargetStructInfo(
    string Namespace,
    string EnclosingScopes,
    string Accessibility,
    string RawName,
    string DeclarationName,
    string DisplayName,
    string HintName,
    bool IsReadOnly,
    bool IsRefLike,
    bool AllowUnsafe,
    bool HasUserRemarks)
{
    private static readonly SymbolDisplayFormat HintNameFormat = new(
        typeQualificationStyle: SymbolDisplayTypeQualificationStyle.NameAndContainingTypesAndNamespaces,
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters);

    public static TargetStructInfo From(INamedTypeSymbol symbol, bool allowUnsafe = false, CancellationToken cancellationToken = default) => new(
        Namespace: symbol.GetEscapedNamespace(),
        EnclosingScopes: BuildEnclosingScopes(symbol),
        Accessibility: symbol.DeclaredAccessibility.FormatAccessibility(),
        RawName: SymbolExtensions.EscapeIdentifier(symbol.Name),
        DeclarationName: symbol.GetShortName(),
        DisplayName: BuildInterpolatedDisplayName(symbol),
        HintName: BuildHintName(symbol),
        IsReadOnly: symbol.IsReadOnly,
        IsRefLike: symbol.IsRefLikeType,
        AllowUnsafe: allowUnsafe,
        HasUserRemarks: ContainsUserRemarks(symbol, cancellationToken));

    public string SkipLocalsInitAttribute => AllowUnsafe ? "[SkipLocalsInit]" : string.Empty;

    private static void AppendIndentedLines(StringBuilder sb, string text, int depth)
    {
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                sb.AppendLine();
            }
            else
            {
                sb.Append(' ', depth * 4).AppendLine(line);
            }
        }
    }

    private static void AppendClosingScopes(StringBuilder sb, int depth)
    {
        while (depth > 0)
        {
            depth--;
            sb.Append(' ', depth * 4).AppendLine("}");
        }
    }

    private static string BuildEnclosingScopes(INamedTypeSymbol symbol)
    {
        if (symbol.ContainingType is null)
        {
            return string.Empty;
        }

        var scopes = new Stack<string>();

        for (var parent = symbol.ContainingType; parent is not null; parent = parent.ContainingType)
        {
            var accessibility = parent.DeclaredAccessibility.FormatAccessibility();
            var refPrefix = parent.IsRefLikeType ? "ref " : string.Empty;
            var kind = parent switch
            {
                { IsRecord: true, IsValueType: true } => "record struct",
                { IsRecord: true } => "record class",
                { IsValueType: true } => "struct",
                { TypeKind: TypeKind.Interface } => "interface",
                _ => "class"
            };

            scopes.Push($"{accessibility} {refPrefix}partial {kind} {parent.GetShortName()}");
        }

        return string.Join("\n", scopes);
    }

    private static string BuildInterpolatedDisplayName(INamedTypeSymbol symbol)
    {
        if (symbol.TypeParameters.IsEmpty)
        {
            return symbol.Name;
        }

        var formattedParams = string.Join(", ", symbol.TypeParameters.Select(static p => $"{{typeof({SymbolExtensions.EscapeIdentifier(p.Name)}).Name}}"));
        return $"{symbol.Name}<{formattedParams}>";
    }

    private static string BuildHintName(INamedTypeSymbol symbol) => $"{symbol.ToDisplayString(HintNameFormat).Replace('<', '{').Replace('>', '}').Replace(" ", "")}.g.cs";

    private static bool ContainsUserRemarks(INamedTypeSymbol symbol, CancellationToken cancellationToken)
    {
        foreach (var syntaxRef in symbol.DeclaringSyntaxReferences)
        {
            var leading = syntaxRef.GetSyntax(cancellationToken).GetLeadingTrivia().ToFullString();
            if (leading.IndexOf("<remarks", StringComparison.OrdinalIgnoreCase) >= 0 ||
                leading.IndexOf("<inheritdoc", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }
        }

        return false;
    }

    public string FormatSourceFile(
        string usings,
        string[] attributes,
        string typeHeader,
        string[] members,
        string? docComment = null,
        string? extraDirectives = null,
        string? trailingDeclaration = null)
    {
        var sb = new StringBuilder(1024);
        AppendFilePreamble(sb, usings, extraDirectives);

        var depth = AppendOpeningScopes(sb);

        if (!HasUserRemarks && !string.IsNullOrWhiteSpace(docComment))
        {
            AppendIndentedLines(sb, docComment!, depth);
        }

        foreach (var attribute in attributes)
        {
            if (!string.IsNullOrWhiteSpace(attribute))
            {
                AppendIndentedLines(sb, attribute, depth);
            }
        }

        AppendIndentedLines(sb, typeHeader, depth);
        sb.Append(' ', depth * 4).AppendLine("{");

        var memberDepth = depth + 1;
        var hasWrittenBlock = false;

        foreach (var block in members)
        {
            if (string.IsNullOrWhiteSpace(block))
            {
                continue;
            }

            if (hasWrittenBlock)
            {
                sb.AppendLine();
            }

            AppendIndentedLines(sb, block, memberDepth);
            hasWrittenBlock = true;
        }

        sb.Append(' ', depth * 4).AppendLine("}");
        AppendClosingScopes(sb, depth);

        if (!string.IsNullOrWhiteSpace(trailingDeclaration))
        {
            sb.AppendLine();
            AppendIndentedLines(sb, trailingDeclaration!, 0);
        }

        return sb.ToString();
    }

    private void AppendFilePreamble(StringBuilder sb, string usings, string? extraDirectives)
    {
        sb.AppendLine("// <auto-generated />");
        sb.AppendLine("#pragma warning disable CS1591");
        sb.AppendLine("#nullable enable");
        sb.AppendLine();
        AppendIndentedLines(sb, usings, 0);

        if (!string.IsNullOrEmpty(extraDirectives))
        {
            sb.AppendLine();
            AppendIndentedLines(sb, extraDirectives!, 0);
        }

        if (!string.IsNullOrEmpty(Namespace))
        {
            sb.AppendLine();
            sb.Append("namespace ").Append(Namespace).AppendLine(";");
        }

        sb.AppendLine();
    }

    private int AppendOpeningScopes(StringBuilder sb)
    {
        if (string.IsNullOrEmpty(EnclosingScopes))
        {
            return 0;
        }

        var depth = 0;
        using var scopeReader = new StringReader(EnclosingScopes);
        while (scopeReader.ReadLine() is { } scopeHeader)
        {
            sb.Append(' ', depth * 4).AppendLine(scopeHeader);
            sb.Append(' ', depth * 4).AppendLine("{");
            depth++;
        }

        return depth;
    }
}
