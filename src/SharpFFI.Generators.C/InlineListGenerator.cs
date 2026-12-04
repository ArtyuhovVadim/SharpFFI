using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.C;

public readonly record struct InlineListContext(
    TargetStructInfo Target,
    int Capacity,
    string ElementTypeName,
    InlineStringViewKind StringViewKind);

public sealed class InlineListSpec : TypeGenerationSpec<InlineListContext>
{
    public static readonly InlineListSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Annotations.InlineListAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(1),

        new AttributeRule("SharpFFI.Annotations.InlineListAttribute`1")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword, SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        if (attribute.ConstructorArguments.Length == 0 || attribute.ConstructorArguments[0].Value is not int capacity || capacity > 0)
            return;

        var symbol = (INamedTypeSymbol)context.Symbol;
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.InvalidInlineSizeError,
            attribute.GetArgumentLocation(0, symbol, context.CancellationToken),
            symbol.Name,
            attribute.AttributeClass!.GetShortName(),
            capacity));
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in InlineListContext context, CancellationToken token) =>
        context.Capacity > 0 && !string.IsNullOrEmpty(context.ElementTypeName);

    public override InlineListContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var attribute = generatorContext.Attributes[0];
        var capacity = attribute.GetIntArgument();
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

            return new InlineListContext(target, capacity, isValid ? elementType.GetFullyQualifiedName() : string.Empty, viewKind);
        }

        if (targetType.TypeParameters.Length == 1 && !targetType.TypeParameters[0].AllowsRefLikeType)
            return new InlineListContext(target, capacity, targetType.TypeParameters[0].Name, InlineStringViewKind.None);

        return new InlineListContext(target, capacity, string.Empty, InlineStringViewKind.None);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class InlineListGenerator() : TypeGenerator<InlineListContext>(InlineListSpec.Instance)
{
    protected override string GenerateSource(InlineListContext context)
    {
        var target = context.Target;
        var rawName = target.RawName;
        var name = target.DeclarationName;
        var capacity = context.Capacity;
        var elementType = context.ElementTypeName;

        return target.FormatSourceFile(
            usings: GetUsings(context.StringViewKind),
            typeHeader: $$"""
                [DebuggerDisplay("{ToString(),raw}")]
                [StructLayout(LayoutKind.Sequential)]
                partial struct {{name}} : IInlineList<{{name}}, {{elementType}}>
                """,
            members:
            [
                $$"""
                private int _count;

                private __InlineBuffer _buffer;

                public static {{name}} Empty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{rawName}}(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    var count = items.Length;
                    if ((uint)count > {{capacity}}u)
                        ThrowCapacityExceeded();

                    Unsafe.SkipInit(out _buffer);
                    _count = count;
                    items.CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, count));

                    if (RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>() && count < {{capacity}})
                        SpanBufferHelper.AsSpan(ref _buffer._item0, count, {{capacity}} - count).Clear();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromSpan(scoped ReadOnlySpan<{{elementType}}> items) => new(items);

                public readonly int Count
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _count;
                }

                public static int Capacity
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{capacity}};
                }

                public readonly int RemainingCapacity
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{capacity}} - _count;
                }

                public readonly bool IsEmpty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _count == 0;
                }

                public readonly bool IsFull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _count >= {{capacity}};
                }

                [UnscopedRef]
                public readonly ref readonly {{elementType}} this[int index]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get
                    {
                        EnsureElementIndex(index);
                        return ref SpanBufferHelper.GetReadOnlyItemRef(in _buffer._item0, index);
                    }
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} GetMutRef(int index)
                {
                    EnsureElementIndex(index);
                    return ref SpanBufferHelper.GetItemRef(ref _buffer._item0, index);
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} Append()
                {
                    EnsureNotFull();

                    return ref SpanBufferHelper.GetItemRef(ref _buffer._item0, _count++);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Append(scoped in {{elementType}} item)
                {
                    EnsureNotFull();

                    SpanBufferHelper.GetItemRef(ref _buffer._item0, _count++) = item;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryAppend(scoped in {{elementType}} item)
                {
                    if (IsFull)
                        return false;

                    SpanBufferHelper.GetItemRef(ref _buffer._item0, _count++) = item;
                    return true;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Append(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    EnsureHasCapacityFor(items.Length);

                    items.CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, _count, items.Length));
                    _count += items.Length;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryAppend(scoped ReadOnlySpan<{{elementType}}> items)
                {
                    if ((long)(uint)items.Length + (uint)_count > {{capacity}})
                        return false;

                    items.CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, _count, items.Length));
                    _count += items.Length;
                    return true;
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AppendUninitialized(int count)
                {
                    EnsureHasCapacityFor(count);

                    var uninitialized = SpanBufferHelper.AsSpan(ref _buffer._item0, _count, count);
                    _count += count;

                    return uninitialized;
                }

                public void Insert(int index, scoped in {{elementType}} item)
                {
                    EnsureInsertionIndex(index);
                    EnsureNotFull();

                    var count = _count;
                    _count = count + 1;

                    if (index == count)
                    {
                        SpanBufferHelper.GetItemRef(ref _buffer._item0, count) = item;
                        return;
                    }

                    var itemCopy = item;
                    var moveCount = count - index;

                    SpanBufferHelper.AsSpan(ref _buffer._item0, index, moveCount).CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, index + 1, moveCount));
                    SpanBufferHelper.GetItemRef(ref _buffer._item0, index) = itemCopy;
                }

                public void Insert(int index, scoped ReadOnlySpan<{{elementType}}> items)
                {
                    EnsureInsertionIndex(index);

                    var length = items.Length;
                    if (length == 0)
                        return;

                    EnsureHasCapacityFor(length);

                    var count = _count;
                    var moveCount = count - index;
                    var work = SpanBufferHelper.AsSpan(ref _buffer._item0, index, moveCount + length);

                    if (moveCount > 0 && work.Overlaps(items, out var offset))
                    {
                        InlineInsertHelper.InsertOverlapping(work, moveCount, items, offset);
                    }
                    else
                    {
                        if (moveCount > 0)
                            work[..moveCount].CopyTo(work[length..]);

                        items.CopyTo(work[..length]);
                    }

                    _count = count + length;
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ref readonly {{elementType}} Peek(int offset = 0)
                {
                    EnsureElementIndex(offset);
                    return ref SpanBufferHelper.GetReadOnlyItemRef(in _buffer._item0, _count - 1 - offset);
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public ref {{elementType}} PeekMut(int offset = 0)
                {
                    EnsureElementIndex(offset);
                    return ref SpanBufferHelper.GetItemRef(ref _buffer._item0, _count - 1 - offset);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryPeek([MaybeNullWhen(false)] out {{elementType}} item) => TryPeek(0, out item);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryPeek(int offset, [MaybeNullWhen(false)] out {{elementType}} item)
                {
                    var count = _count;
                    if ((uint)offset >= (uint)count)
                    {
                        item = default!;
                        return false;
                    }

                    item = SpanBufferHelper.GetReadOnlyItemRef(in _buffer._item0, count - 1 - offset);
                    return true;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{elementType}} Pop()
                {
                    EnsureNotEmpty();

                    ref var item = ref SpanBufferHelper.GetItemRef(ref _buffer._item0, --_count);

                    if (!RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        return item;

                    var result = item;
                    item = default!;

                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TryPop([MaybeNullWhen(false)] out {{elementType}} item)
                {
                    if (IsEmpty)
                    {
                        item = default!;
                        return false;
                    }

                    ref var element = ref SpanBufferHelper.GetItemRef(ref _buffer._item0, --_count);
                    item = element;
                    if (RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        element = default!;

                    return true;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Pop(int count)
                {
                    EnsureCountForPop(count);

                    var newCount = _count - count;
                    _count = newCount;

                    if (!RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        return;

                    SpanBufferHelper.AsSpan(ref _buffer._item0, newCount, count).Clear();
                }

                public void RemoveAt(int index)
                {
                    EnsureElementIndex(index);

                    var moveCount = _count - index - 1;

                    if (moveCount > 0)
                        SpanBufferHelper.AsSpan(ref _buffer._item0, index + 1, moveCount).CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, index, moveCount));

                    var newCount = _count - 1;
                    _count = newCount;

                    if (!RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        return;

                    SpanBufferHelper.GetItemRef(ref _buffer._item0, newCount) = default!;
                }

                public void RemoveRange(int index, int count)
                {
                    EnsureRange(index, count);

                    if (count == 0)
                        return;

                    var moveCount = _count - index - count;

                    if (moveCount > 0)
                        SpanBufferHelper.AsSpan(ref _buffer._item0, index + count, moveCount).CopyTo(SpanBufferHelper.AsSpan(ref _buffer._item0, index, moveCount));

                    var newCount = _count - count;
                    _count = newCount;

                    if (!RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        return;

                    SpanBufferHelper.AsSpan(ref _buffer._item0, newCount, count).Clear();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{elementType}} RemoveSwap(int index)
                {
                    EnsureElementIndex(index);

                    var newCount = _count - 1;
                    _count = newCount;
                    ref var target = ref SpanBufferHelper.GetItemRef(ref _buffer._item0, index);
                    var removed = target;

                    if (index != newCount)
                    {
                        ref var last = ref SpanBufferHelper.GetItemRef(ref _buffer._item0, newCount);
                        target = last;

                        if (RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                            last = default!;
                    }
                    else if (RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                    {
                        target = default!;
                    }

                    return removed;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear()
                {
                    if (RuntimeHelpers.IsReferenceOrContainsReferences<{{elementType}}>())
                        AsSpan().Clear();

                    _count = 0;
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public InlineListView<{{elementType}}> AsView() => new(SpanBufferHelper.AsSpan(ref _buffer._item0, {{capacity}}), ref _count);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<{{elementType}}> AsSpan() => SpanBufferHelper.AsSpan(ref _buffer._item0, _count);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> AsReadOnlySpan() => SpanBufferHelper.AsReadOnlySpan(in _buffer._item0, _count);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> Slice(int start)
                {
                    EnsureStartIndex(start);
                    return SpanBufferHelper.AsReadOnlySpan(in _buffer._item0, start, _count - start);
                }

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}> Slice(int start, int length)
                {
                    EnsureRange(start, length);
                    return SpanBufferHelper.AsReadOnlySpan(in _buffer._item0, start, length);
                }
                """,
                GetStringViewMembers(context.StringViewKind),
                $$"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly void CopyTo(scoped Span<{{elementType}}> destination) => AsReadOnlySpan().CopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly bool TryCopyTo(scoped Span<{{elementType}}> destination) => AsReadOnlySpan().TryCopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly {{elementType}}[] ToArray() => AsReadOnlySpan().ToArray();

                [UnscopedRef]
                [EditorBrowsable(EditorBrowsableState.Never)]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ref readonly {{elementType}} GetPinnableReference() => ref AsReadOnlySpan().GetPinnableReference();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public readonly ReadOnlySpan<{{elementType}}>.Enumerator GetEnumerator() => AsReadOnlySpan().GetEnumerator();

                public readonly override string ToString() => $"{{target.DisplayName}}[{_count}/{{capacity}}]";

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureNotFull()
                {
                    if (IsFull)
                        ThrowCapacityExceeded();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureHasCapacityFor(int additionalCount)
                {
                    if ((long)(uint)additionalCount + (uint)_count > {{capacity}})
                        ThrowCapacityExceeded();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureElementIndex(int index)
                {
                    if ((uint)index >= (uint)_count)
                        ThrowIndexOutOfRange();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureInsertionIndex(int index)
                {
                    if ((uint)index > (uint)_count)
                        ThrowIndexOutOfRange();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureStartIndex(int start)
                {
                    if ((uint)start > (uint)_count)
                        ThrowIndexOutOfRange();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureRange(int start, int length)
                {
                    if ((ulong)(uint)start + (uint)length > (uint)_count)
                        ThrowIndexOutOfRange();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureNotEmpty()
                {
                    if (IsEmpty)
                        ThrowIndexOutOfRange();
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private readonly void EnsureCountForPop(int count)
                {
                    if ((uint)count > (uint)_count)
                        ThrowIndexOutOfRange();
                }

                [DoesNotReturn]
                private static void ThrowIndexOutOfRange() => throw new IndexOutOfRangeException("Index was outside the bounds of the {{name}}.");

                [DoesNotReturn]
                private static void ThrowCapacityExceeded() => throw new InvalidOperationException("Item count exceeds the capacity of {{name}}.");

                [InlineArray({{capacity}})]
                private struct __InlineBuffer
                {
                    public {{elementType}} _item0;
                }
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
            using System.Runtime.InteropServices;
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
            using System.Runtime.InteropServices;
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
            using System.Runtime.InteropServices;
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
