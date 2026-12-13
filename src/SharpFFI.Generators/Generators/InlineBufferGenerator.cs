using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public readonly record struct InlineBufferContext(
    TargetStructInfo Target,
    int Length,
    string ElementTypeName,
    string ExtensionAccessibility,
    string ExtensionClassPrefix,
    string ExtensionTargetTypeName);

public sealed class InlineBufferSpec : TypeGenerationSpec<InlineBufferContext>
{
    public static readonly InlineBufferSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.InlineBufferAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(1)
    ];

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var attributeName = attribute.AttributeClass!.GetShortName();

        if (attribute.ConstructorArguments is { Length: > 0 } args && args[0].Value is int length && length <= 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidInlineSizeError,
                attribute.GetArgumentLocation(0, symbol, context.CancellationToken),
                symbol.Name,
                attributeName,
                length));
        }

        if (symbol.TypeParameters is { Length: 1 } typeParams && typeParams[0] is { AllowsRefLikeType: true } typeParam)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.RefLikeElementTypeNotAllowedError,
                typeParam.Locations.FirstOrDefault() ?? symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                typeParam.Name,
                attributeName));
        }
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in InlineBufferContext context, CancellationToken token) => context.Length > 0 && !string.IsNullOrEmpty(context.ElementTypeName);

    public override InlineBufferContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var attribute = generatorContext.Attributes[0];
        var length = attribute.GetIntArgument();
        var targetType = (INamedTypeSymbol)generatorContext.TargetSymbol;

        if (targetType.TypeParameters.Length == 1 && !targetType.TypeParameters[0].AllowsRefLikeType)
        {
            var typeParam = targetType.TypeParameters[0];
            var extensionAccessibility = string.Empty;
            var extensionClassPrefix = string.Empty;
            var extensionTargetTypeName = string.Empty;

            if (!typeParam.HasReferenceTypeConstraint &&
                typeParam.ConstraintTypes.IsEmpty &&
                targetType.TryGetTopLevelExtensionTarget(out var acc, out var prefix, out var qualifiedName))
            {
                extensionAccessibility = acc;
                extensionClassPrefix = prefix;
                extensionTargetTypeName = qualifiedName;
            }

            return new InlineBufferContext(target, length, SymbolExtensions.EscapeIdentifier(typeParam.Name), extensionAccessibility, extensionClassPrefix, extensionTargetTypeName);
        }

        return new InlineBufferContext(target, length, string.Empty, string.Empty, string.Empty, string.Empty);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class InlineBufferGenerator() : TypeGenerator<InlineBufferContext>(InlineBufferSpec.Instance)
{
    private static string GetUsings(bool hasExtensions) => hasExtensions
        ? """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Helpers;
            using SharpFFI.Primitives.Utf16;
            using SharpFFI.Primitives.Utf8;
            """
        : """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Helpers;
            """;

    private static string GetExtensionClass(string accessibility, string classPrefix, string targetTypeName) => $$"""
        [EditorBrowsable(EditorBrowsableState.Never)]
        {{accessibility}} static class {{classPrefix}}StringViewExtensions
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf8StringView AsReadOnlyUtf8View([UnscopedRef] this ref readonly {{targetTypeName}}<byte> buffer) => InlineBufferUtf8Extensions.AsReadOnlyUtf8View(ref Unsafe.AsRef(in buffer));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf8StringView AsReadOnlyUtf8View([UnscopedRef] this ref readonly {{targetTypeName}}<byte> buffer, int length) => InlineBufferUtf8Extensions.AsReadOnlyUtf8View(ref Unsafe.AsRef(in buffer), length);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf8StringView AsNullTerminatedUtf8View([UnscopedRef] this ref readonly {{targetTypeName}}<byte> buffer) => InlineBufferUtf8Extensions.AsNullTerminatedUtf8View(ref Unsafe.AsRef(in buffer));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly {{targetTypeName}}<char> buffer) => InlineBufferUtf16Extensions.AsReadOnlyUtf16View(ref Unsafe.AsRef(in buffer));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly {{targetTypeName}}<char> buffer, int length) => InlineBufferUtf16Extensions.AsReadOnlyUtf16View(ref Unsafe.AsRef(in buffer), length);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf16StringView AsNullTerminatedUtf16View([UnscopedRef] this ref readonly {{targetTypeName}}<char> buffer) => InlineBufferUtf16Extensions.AsNullTerminatedUtf16View(ref Unsafe.AsRef(in buffer));
        }
        """;

    protected override string GenerateSource(InlineBufferContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var length = context.Length;
        var elementType = context.ElementTypeName;
        var rawElementType = elementType.TrimStart('@');
        var hasExtensions = !string.IsNullOrEmpty(context.ExtensionAccessibility);

        return target.FormatSourceFile(
            usings: GetUsings(hasExtensions),
            docComment: $"""
                /// <remarks>
                /// <b>Memory layout (<see cref="InlineArrayAttribute"/>, blittable when <typeparamref name="{rawElementType}"/> is blittable):</b>
                /// <c>sizeof == {length} * sizeof({rawElementType})</c>, <c>alignof == alignof({rawElementType})</c>, contiguous storage <c>[0..{length} * sizeof({rawElementType})): {rawElementType}[{length}]</c> (C ABI equivalent: <c>{rawElementType} items[{length}]</c>).
                /// </remarks>
                """,
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                $"[InlineArray({length})]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"{target.Accessibility} partial struct {name} : IInlineBuffer<{name}, {elementType}>",
            members:
            [
                $$"""
                private {{elementType}} _item0;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromSpan(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    FromSpan(items, out var result);
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromSpan(scoped ReadOnlySpan<{{elementType}}> items, out {{name}} result)
                {
                    var count = items.Length;
                    if ((uint)count > {{length}}u)
                        ThrowLengthExceeded();

                    Unsafe.SkipInit(out result);
                    var destination = SpanBufferHelper.AsSpan(ref result._item0, {{length}});
                    if (count != 0)
                        items.CopyTo(destination);

                    if (count < {{length}})
                        destination[count..].Clear();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{rawName}}(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    var count = items.Length;
                    if ((uint)count > {{length}}u)
                        ThrowLengthExceeded();

                    Unsafe.SkipInit(out _item0);
                    var destination = SpanBufferHelper.AsSpan(ref _item0, {{length}});
                    if (count != 0)
                        items.CopyTo(destination);

                    if (count < {{length}})
                        destination[count..].Clear();
                }

                public static int Length
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{length}};
                }

                [DoesNotReturn]
                private static void ThrowLengthExceeded() => throw new ArgumentException("Source span exceeds the inline buffer length ({{length}}).");

                public readonly override string ToString() => $"{{target.DisplayName}}[{{length}}]";

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => AsSpan().Clear();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Fill({{elementType}} value) => AsSpan().Fill(value);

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
                public readonly ReadOnlySpan<{{elementType}}>.Enumerator GetEnumerator() => AsReadOnlySpan().GetEnumerator();
                """
            ],
            trailingDeclaration: hasExtensions ? GetExtensionClass(context.ExtensionAccessibility, context.ExtensionClassPrefix, context.ExtensionTargetTypeName) : null);
    }
}
