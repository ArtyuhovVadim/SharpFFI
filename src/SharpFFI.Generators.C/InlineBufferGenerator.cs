using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.C;

public enum InlineStringViewKind
{
    None,
    Utf8,
    Utf16
}

public readonly record struct InlineBufferContext(
    TargetStructInfo Target,
    int Length,
    string ElementTypeName,
    InlineStringViewKind StringViewKind);

public sealed class InlineBufferSpec : TypeGenerationSpec<InlineBufferContext>
{
    public static readonly InlineBufferSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Annotations.InlineBufferAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(1),

        new AttributeRule("SharpFFI.Annotations.InlineBufferAttribute`1")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        if (attribute.ConstructorArguments.Length == 0 || attribute.ConstructorArguments[0].Value is not int length || length > 0)
            return;

        var symbol = (INamedTypeSymbol)context.Symbol;
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.InvalidInlineSizeError,
            attribute.GetArgumentLocation(0, symbol, context.CancellationToken),
            symbol.Name,
            attribute.AttributeClass!.GetShortName(),
            length));
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in InlineBufferContext context, CancellationToken token) =>
        context.Length > 0 && !string.IsNullOrEmpty(context.ElementTypeName);

    public override InlineBufferContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var attribute = generatorContext.Attributes[0];
        var length = attribute.GetIntArgument();
        var targetType = (INamedTypeSymbol)generatorContext.TargetSymbol;

        if (attribute.AttributeClass is { IsGenericType: true, TypeArguments.Length: 1 } genericClass)
        {
            var elementType = genericClass.TypeArguments[0];
            var isValid = elementType.TypeKind is not (TypeKind.Error or TypeKind.Pointer or TypeKind.FunctionPointer) &&
                          elementType.SpecialType != SpecialType.System_Void &&
                          !elementType.IsRefLikeType;

            var viewKind = elementType.SpecialType switch
            {
                SpecialType.System_Byte => InlineStringViewKind.Utf8,
                SpecialType.System_Char => InlineStringViewKind.Utf16,
                _ => InlineStringViewKind.None
            };

            return new InlineBufferContext(target, length, isValid ? elementType.GetFullyQualifiedName() : string.Empty, viewKind);
        }

        if (targetType.TypeParameters.Length == 1 && !targetType.TypeParameters[0].AllowsRefLikeType)
            return new InlineBufferContext(target, length, targetType.TypeParameters[0].Name, InlineStringViewKind.None);

        return new InlineBufferContext(target, length, string.Empty, InlineStringViewKind.None);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class InlineBufferGenerator() : TypeGenerator<InlineBufferContext>(InlineBufferSpec.Instance)
{
    protected override string GenerateSource(InlineBufferContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var length = context.Length;
        var elementType = context.ElementTypeName;

        return target.FormatSourceFile(
            usings: GetUsings(context.StringViewKind),
            typeHeader: $$"""
                [DebuggerDisplay("{ToString(),raw}")]
                [InlineArray({{length}})]
                partial struct {{name}} : IInlineBuffer<{{name}}, {{elementType}}>
                """,
            members:
            [
                $$"""
                private {{elementType}} _item0;

                public static int Length
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{length}};
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{rawName}}(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    var count = items.Length;
                    if ((uint)count > {{length}}u)
                        ThrowLengthExceeded();

                    Unsafe.SkipInit(out _item0);
                    var destination = SpanBufferHelper.AsSpan(ref _item0, {{length}});
                    items.CopyTo(destination);

                    if (count < {{length}})
                        destination[count..].Clear();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromSpan(scoped ReadOnlySpan<{{elementType}}> items) => new(items);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan() => SpanBufferHelper.AsSpan(ref _item0, {{length}});

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan(int start) => AsSpan()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan(int start, int length) => AsSpan().Slice(start, length);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan() => SpanBufferHelper.AsReadOnlySpan(in _item0, {{length}});

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);
                """,
                GetStringViewMembers(context.StringViewKind),
                $$"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => AsSpan().Clear();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Fill({{elementType}} value) => AsSpan().Fill(value);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly void CopyTo(scoped Span<{{elementType}}> destination) => AsReadOnlySpan().CopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryCopyTo(scoped Span<{{elementType}}> destination) => AsReadOnlySpan().TryCopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly {{elementType}}[] ToArray() => AsReadOnlySpan().ToArray();

                [UnscopedRef]
                [EditorBrowsable(EditorBrowsableState.Never)]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ref readonly {{elementType}} GetPinnableReference() => ref _item0;

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}>.Enumerator GetEnumerator() => AsSpan().GetEnumerator();

                public readonly override string ToString() => $"{{target.DisplayName}}[{{length}}]";

                [DoesNotReturn]
                private static void ThrowLengthExceeded() => throw new ArgumentException("Source span exceeds the inline buffer length ({{length}}).");
                """
            ]);
    }

    private static string GetUsings(InlineStringViewKind viewKind) => viewKind switch
    {
        InlineStringViewKind.Utf8 => """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Helpers;
            using SharpFFI.Primitives.Utf8;
            """,
        InlineStringViewKind.Utf16 => """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Helpers;
            using SharpFFI.Primitives.Utf16;
            """,
        _ => """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Helpers;
            """
    };

    private static string GetStringViewMembers(InlineStringViewKind viewKind) => viewKind switch
    {
        InlineStringViewKind.Utf8 => """
            [UnscopedRef]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public Utf8StringView AsUtf8View() => Utf8StringView.FromUtf8Span(AsSpan());

            [UnscopedRef]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly ReadOnlyUtf8StringView AsReadOnlyUtf8View() => ReadOnlyUtf8StringView.FromUtf8Span(AsReadOnlySpan());
            """,
        InlineStringViewKind.Utf16 => """
            [UnscopedRef]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public Utf16StringView AsUtf16View() => Utf16StringView.FromUtf16Span(AsSpan());

            [UnscopedRef]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly ReadOnlyUtf16StringView AsReadOnlyUtf16View() => ReadOnlyUtf16StringView.FromUtf16Span(AsReadOnlySpan());
            """,
        _ => string.Empty
    };
}
