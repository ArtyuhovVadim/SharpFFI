using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public readonly record struct InlineListContext(
    TargetStructInfo Target,
    int Capacity,
    string ElementTypeName,
    string ExtensionAccessibility,
    string ExtensionClassPrefix,
    string ExtensionTargetTypeName);

public sealed class InlineListSpec : TypeGenerationSpec<InlineListContext>
{
    public static readonly InlineListSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.InlineListAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(1)
    ];

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var attributeName = attribute.AttributeClass!.GetShortName();

        if (attribute.ConstructorArguments is { Length: > 0 } args && args[0].Value is int capacity && capacity <= 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidInlineSizeError,
                attribute.GetArgumentLocation(0, symbol, context.CancellationToken),
                symbol.Name,
                attributeName,
                capacity));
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

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in InlineListContext context, CancellationToken token) => context.Capacity > 0 && !string.IsNullOrEmpty(context.ElementTypeName);

    public override InlineListContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var attribute = generatorContext.Attributes[0];
        var capacity = attribute.GetIntArgument();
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

            return new InlineListContext(target, capacity, SymbolExtensions.EscapeIdentifier(typeParam.Name), extensionAccessibility, extensionClassPrefix, extensionTargetTypeName);
        }

        return new InlineListContext(target, capacity, string.Empty, string.Empty, string.Empty, string.Empty);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class InlineListGenerator() : TypeGenerator<InlineListContext>(InlineListSpec.Instance)
{
    private static string GetUsings(bool hasExtensions) => hasExtensions
        ? """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Utf16;
            using SharpFFI.Primitives.Utf8;
            """
        : """
            using System;
            using System.ComponentModel;
            using System.Diagnostics;
            using System.Diagnostics.CodeAnalysis;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Collections;
            """;

    private static string GetExtensionClass(string accessibility, string classPrefix, string targetTypeName) => $$"""
        [EditorBrowsable(EditorBrowsableState.Never)]
        {{accessibility}} static class {{classPrefix}}StringViewExtensions
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf8StringView AsReadOnlyUtf8View([UnscopedRef] this ref readonly {{targetTypeName}}<byte> list) => ReadOnlyUtf8StringView.FromUtf8Span(list.AsReadOnlySpan());

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ReadOnlyUtf16StringView AsReadOnlyUtf16View([UnscopedRef] this ref readonly {{targetTypeName}}<char> list) => ReadOnlyUtf16StringView.FromUtf16Span(list.AsReadOnlySpan());
        }
        """;

    protected override string GenerateSource(InlineListContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var capacity = context.Capacity;
        var elementType = context.ElementTypeName;
        var rawElementType = elementType.TrimStart('@');
        var hasExtensions = !string.IsNullOrEmpty(context.ExtensionAccessibility);

        return target.FormatSourceFile(
            usings: GetUsings(hasExtensions),
            docComment: $$"""
                /// <remarks>
                /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable when <typeparamref name="{{rawElementType}}"/> is blittable):</b>
                /// <c>[0..4): int _count</c> followed at <c>align_up(4, alignof({{rawElementType}}))</c> by <c>{{rawElementType}}[{{capacity}}]</c> (C ABI equivalent: <c>struct { int32_t count; {{rawElementType}} items[{{capacity}}]; }</c>).
                /// </remarks>
                """,
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"{target.Accessibility} partial struct {name} : IInlineList<{name}, {elementType}>",
            members:
            [
                $$"""
                private InlineList<{{elementType}}, __InlineBuffer> _inner;

                public static {{name}} Empty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromSpan(scoped ReadOnlySpan<{{elementType}}> items) => new(items);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{rawName}}(scoped ReadOnlySpan<{{elementType}}> items) => _inner = new(items);

                public static int Capacity
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{capacity}};
                }

                public readonly int Count
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _inner.Count;
                }

                public readonly int RemainingCapacity
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _inner.RemainingCapacity;
                }

                public readonly bool IsEmpty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _inner.IsEmpty;
                }

                public readonly bool IsFull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _inner.IsFull;
                }

                [UnscopedRef]
                public readonly ref readonly {{elementType}} this[int index]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => ref _inner[index];
                }

                [UnscopedRef]
                public readonly ref readonly {{elementType}} this[Index index]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => ref _inner[index];
                }

                [UnscopedRef]
                public readonly ReadOnlySpan<{{elementType}}> this[Range range]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _inner[range];
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static int IInlineList<{{name}}, {{elementType}}>.GetCount(in {{name}} self) => self._inner.Count;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static Span<{{elementType}}> IInlineList<{{name}}, {{elementType}}>.AsSpan([UnscopedRef] ref {{name}} self) => self._inner.AsSpan();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static ReadOnlySpan<{{elementType}}> IInlineList<{{name}}, {{elementType}}>.AsReadOnlySpan([UnscopedRef] ref readonly {{name}} self) => self._inner.AsReadOnlySpan();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static InlineListView<{{elementType}}> IInlineList<{{name}}, {{elementType}}>.AsView([UnscopedRef] ref {{name}} self) => self._inner.AsView();

                public readonly override string ToString() => $"{{target.DisplayName}}[{_inner.Count}/{{capacity}}]";

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} GetMutRef(int index) => ref _inner.GetMutRef(index);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} Append() => ref _inner.Append();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Append(scoped in {{elementType}} item) => _inner.Append(in item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryAppend(scoped in {{elementType}} item) => _inner.TryAppend(in item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Append(scoped ReadOnlySpan<{{elementType}}> items) => _inner.Append(items);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryAppend(scoped ReadOnlySpan<{{elementType}}> items) => _inner.TryAppend(items);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AppendUninitialized(int count) => _inner.AppendUninitialized(count);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Insert(int index, scoped in {{elementType}} item) => _inner.Insert(index, in item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Insert(int index, scoped ReadOnlySpan<{{elementType}}> items) => _inner.Insert(index, items);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ref readonly {{elementType}} Peek(int offset = 0) => ref _inner.Peek(offset);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} PeekMut(int offset = 0) => ref _inner.PeekMut(offset);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryPeek([MaybeNullWhen(false)] out {{elementType}} item) => _inner.TryPeek(out item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryPeek(int offset, [MaybeNullWhen(false)] out {{elementType}} item) => _inner.TryPeek(offset, out item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{elementType}} Pop() => _inner.Pop();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryPop([MaybeNullWhen(false)] out {{elementType}} item) => _inner.TryPop(out item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Pop(int count) => _inner.Pop(count);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void RemoveAt(int index) => _inner.RemoveAt(index);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void RemoveRange(int index, int count) => _inner.RemoveRange(index, count);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{elementType}} RemoveSwap(int index) => _inner.RemoveSwap(index);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => _inner.Clear();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public InlineListView<{{elementType}}> AsView() => _inner.AsView();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan() => _inner.AsSpan();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan(int start) => _inner.AsSpan(start);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan(int start, int length) => _inner.AsSpan(start, length);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan() => _inner.AsReadOnlySpan();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan(int start) => _inner.AsReadOnlySpan(start);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan(int start, int length) => _inner.AsReadOnlySpan(start, length);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly void CopyTo(scoped Span<{{elementType}}> destination) => _inner.CopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryCopyTo(scoped Span<{{elementType}}> destination) => _inner.TryCopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly {{elementType}}[] ToArray() => _inner.ToArray();

                [UnscopedRef]
                [EditorBrowsable(EditorBrowsableState.Never)]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ref readonly {{elementType}} GetPinnableReference() => ref _inner.GetPinnableReference();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}>.Enumerator GetEnumerator() => _inner.GetEnumerator();

                [InlineArray({{capacity}})]
                private struct __InlineBuffer : IInlineBuffer<__InlineBuffer, {{elementType}}>
                {
                    private {{elementType}} _item0;

                    public static int Length
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        get => {{capacity}};
                    }
                }
                """
            ],
            trailingDeclaration: hasExtensions ? GetExtensionClass(context.ExtensionAccessibility, context.ExtensionClassPrefix, context.ExtensionTargetTypeName) : null);
    }
}
