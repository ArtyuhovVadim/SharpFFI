using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public readonly record struct InlineUtf16CStringContext(
    TargetStructInfo Target,
    int Capacity);

public sealed class InlineUtf16CStringSpec : TypeGenerationSpec<InlineUtf16CStringContext>
{
    public static readonly InlineUtf16CStringSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.InlineUtf16CStringAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        if (attribute.ConstructorArguments is not { Length: > 0 } args || args[0].Value is not int capacity || capacity > 0)
            return;

        var symbol = (INamedTypeSymbol)context.Symbol;
        context.ReportDiagnostic(Diagnostic.Create(
            DiagnosticDescriptors.InvalidInlineSizeError,
            attribute.GetArgumentLocation(0, symbol, context.CancellationToken),
            symbol.Name,
            attribute.AttributeClass!.GetShortName(),
            capacity));
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in InlineUtf16CStringContext context, CancellationToken token) => context.Capacity > 0;

    public override InlineUtf16CStringContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target) => new(target, generatorContext.Attributes[0].GetIntArgument());
}

[Generator(LanguageNames.CSharp)]
public sealed class InlineUtf16CStringGenerator() : TypeGenerator<InlineUtf16CStringContext>(InlineUtf16CStringSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.ComponentModel;
        using System.Diagnostics;
        using System.Diagnostics.CodeAnalysis;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        using System.Text;
        using SharpFFI.Primitives;
        using SharpFFI.Primitives.Helpers;
        using SharpFFI.Primitives.Utf16;
        using SharpFFI.Primitives.Utf8;
        """;

    private static string GenerateReadOnlySourceCode(TargetStructInfo target, int capacity)
    {
        var name = target.DeclarationName;

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: GetLayoutDocComment(capacity),
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"""
                {target.Accessibility} readonly partial struct {name} :
                    IEquatable<{name}>,
                    IComparable<{name}>,
                    IComparable,
                    IComparisonOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable,
                    ISpanParsable<{name}>,
                    IUtf8SpanParsable<{name}>
                """,
            members:
            [
                "private readonly __InlineBuffer _buffer;",
                GetPredefinedInstancesAndFactories(name),
                GetPropertiesAndIndexer(capacity, isReadOnly: true),
                GetStaticMethods(name, capacity),
                GetInstanceMethods(target.RawName, name, capacity, isReadOnly: true),
                GetOperatorMembers(name),
                GetInlineBufferDefinition(capacity)
            ]);
    }

    private static string GenerateMutableSourceCode(TargetStructInfo target, int capacity)
    {
        var name = target.DeclarationName;

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: GetLayoutDocComment(capacity),
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"""
                {target.Accessibility} partial struct {name} :
                    IInlineUtf16Buffer,
                    IEquatable<{name}>,
                    IComparable<{name}>,
                    IComparable,
                    IComparisonOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable,
                    ISpanParsable<{name}>,
                    IUtf8SpanParsable<{name}>
                """,
            members:
            [
                "private __InlineBuffer _buffer;",
                GetPredefinedInstancesAndFactories(name),
                GetPropertiesAndIndexer(capacity, isReadOnly: false),
                GetStaticMethods(name, capacity),
                GetInstanceMethods(target.RawName, name, capacity, isReadOnly: false),
                GetOperatorMembers(name),
                GetInlineBufferDefinition(capacity)
            ]);
    }

    private static string GetLayoutDocComment(int capacity) => $"""
        /// <remarks>
        /// <b>Memory layout (<see cref="LayoutKind.Sequential"/> + <see cref="InlineArrayAttribute"/>, blittable):</b>
        /// <c>sizeof == {capacity * 2}</c> bytes, <c>alignof == 2</c> bytes, storage <c>[0..{capacity * 2}): ushort[{capacity}]</c> (<c>MaxCharLength == {capacity - 1}</c> + trailing <c>'\0'</c>, C ABI equivalent: <c>char16_t value[{capacity}]</c> / Windows <c>WCHAR value[{capacity}]</c>).
        /// </remarks>
        """;

    private static string GetPredefinedInstancesAndFactories(string name) => $$"""
                public static {{name}} Empty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromString(string? value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromString(value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromString(string? value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromString(value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf16Span(scoped ReadOnlySpan<char> value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16(value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf16Span(scoped ReadOnlySpan<char> value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16(value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf8Span(scoped ReadOnlySpan<byte> utf8Value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromUtf8(utf8Value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf8Span(scoped ReadOnlySpan<byte> utf8Value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromUtf8(utf8Value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromPointer(ReadOnlyPtr<char> pointer)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromPointer(pointer, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromPointer(ReadOnlyPtr<char> pointer, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromPointer(pointer, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromPointerLength(ReadOnlyPtr<char> pointer, int length)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromPointerLength(pointer, length, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromPointerLength(ReadOnlyPtr<char> pointer, int length, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromPointerLength(pointer, length, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf16CString(ReadOnlyUtf16CString value) => FromPointer(value.Pointer);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf16CString(ReadOnlyUtf16CString value, out {{name}} result) => FromPointer(value.Pointer, out result);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf8CString(ReadOnlyUtf8CString value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromUtf8Pointer(value.Pointer, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf8CString(ReadOnlyUtf8CString value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromUtf8Pointer(value.Pointer, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool TryFromString(string? value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    if (InlineCStringHelper.TryWriteUtf16FromString(value, GetWritableBuffer(ref result)))
                        return true;

                    result = default;
                    return false;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool TryFromUtf16Span(scoped ReadOnlySpan<char> value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    if (InlineCStringHelper.TryWriteUtf16(value, GetWritableBuffer(ref result)))
                        return true;

                    result = default;
                    return false;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool TryFromUtf8Span(scoped ReadOnlySpan<byte> utf8Value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    if (InlineCStringHelper.TryWriteUtf16FromUtf8(utf8Value, GetWritableBuffer(ref result)))
                        return true;

                    result = default;
                    return false;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromStringTruncated(string? value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromStringTruncated(value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromStringTruncated(string? value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromStringTruncated(value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf16SpanTruncated(scoped ReadOnlySpan<char> value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16Truncated(value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf16SpanTruncated(scoped ReadOnlySpan<char> value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16Truncated(value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf8SpanTruncated(scoped ReadOnlySpan<byte> utf8Value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromUtf8Truncated(utf8Value, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf8SpanTruncated(scoped ReadOnlySpan<byte> utf8Value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromUtf8Truncated(utf8Value, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromPointerTruncated(ReadOnlyPtr<char> pointer)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromPointerTruncated(pointer, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromPointerTruncated(ReadOnlyPtr<char> pointer, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromPointerTruncated(pointer, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromPointerLengthTruncated(ReadOnlyPtr<char> pointer, int length)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pointer, length, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromPointerLengthTruncated(ReadOnlyPtr<char> pointer, int length, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pointer, length, GetWritableBuffer(ref result));
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf16CStringTruncated(ReadOnlyUtf16CString value) => FromPointerTruncated(value.Pointer);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf16CStringTruncated(ReadOnlyUtf16CString value, out {{name}} result) => FromPointerTruncated(value.Pointer, out result);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {{name}} FromUtf8CStringTruncated(ReadOnlyUtf8CString value)
                {
                    Unsafe.SkipInit(out {{name}} result);
                    InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(value.Pointer, GetWritableBuffer(ref result));
                    return result;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static void FromUtf8CStringTruncated(ReadOnlyUtf8CString value, out {{name}} result)
                {
                    Unsafe.SkipInit(out result);
                    InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(value.Pointer, GetWritableBuffer(ref result));
                }
                """;

    private static string GetPropertiesAndIndexer(int capacity, bool isReadOnly)
    {
        var maxCharLength = capacity - 1;
        var ro = isReadOnly ? string.Empty : "readonly ";
        var indexer = isReadOnly
            ? $$"""
                [UnscopedRef]
                public ref readonly char this[int index]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => ref SpanBufferHelper.AsReadOnlySpan(in Unsafe.As<ushort, char>(ref Unsafe.AsRef(in _buffer._item0)), {{maxCharLength}})[index];
                }
                """
            : $$"""
                [UnscopedRef]
                public ref char this[int index]
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => ref SpanBufferHelper.AsSpan(ref Unsafe.As<ushort, char>(ref _buffer._item0), {{maxCharLength}})[index];
                }
                """;

        return $$"""
                public static int Capacity
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{capacity}};
                }

                public static int MaxCharLength
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => {{maxCharLength}};
                }

                public {{ro}}int Length
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Utf16StringView.GetNullTerminatedLength(SpanBufferHelper.AsReadOnlySpan(in Unsafe.As<ushort, char>(ref Unsafe.AsRef(in _buffer._item0)), {{maxCharLength}}));
                }

                public {{ro}}bool IsEmpty
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => _buffer._item0 == 0;
                }

                public {{ro}}bool IsAscii
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => AsReadOnlyView().IsAscii;
                }

                public {{ro}}bool IsValidUtf16
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => AsReadOnlyView().IsValidUtf16;
                }

                {{indexer}}
                """;
    }

    private static string GetStaticMethods(string name, int capacity) => $$"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static {{name}} IParsable<{{name}}>.Parse(string s, IFormatProvider? provider)
                {
                    ArgumentNullException.ThrowIfNull(s);
                    return FromString(s);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static bool IParsable<{{name}}>.TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out {{name}} result)
                {
                    if (s is null)
                    {
                        result = default;
                        return false;
                    }

                    return TryFromString(s, out result);
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static {{name}} ISpanParsable<{{name}}>.Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => FromUtf16Span(s);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static bool ISpanParsable<{{name}}>.TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out {{name}} result) => TryFromUtf16Span(s, out result);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static {{name}} IUtf8SpanParsable<{{name}}>.Parse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) => FromUtf8Span(utf8Text);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                static bool IUtf8SpanParsable<{{name}}>.TryParse(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out {{name}} result) => TryFromUtf8Span(utf8Text, out result);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                private static Span<char> GetWritableBuffer(ref {{name}} target) => SpanBufferHelper.AsSpan(ref Unsafe.As<ushort, char>(ref Unsafe.AsRef(in target._buffer._item0)), {{capacity}});
                """;

    private static string GetInstanceMethods(string rawName, string name, int capacity, bool isReadOnly)
    {
        var ro = isReadOnly ? string.Empty : "readonly ";

        var mutationBlock = isReadOnly
            ? string.Empty
            : """
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void Clear() => AsBufferSpan().Clear();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetString(string? value) => InlineCStringHelper.WriteUtf16FromString(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetUtf16Span(scoped ReadOnlySpan<char> value) => InlineCStringHelper.WriteUtf16(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetUtf8Span(scoped ReadOnlySpan<byte> utf8Value) => InlineCStringHelper.OverwriteUtf16FromUtf8(utf8Value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TrySetString(string? value) => InlineCStringHelper.TryWriteUtf16FromString(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TrySetUtf16Span(scoped ReadOnlySpan<char> value) => InlineCStringHelper.TryWriteUtf16(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool TrySetUtf8Span(scoped ReadOnlySpan<byte> utf8Value) => InlineCStringHelper.TryOverwriteUtf16FromUtf8(utf8Value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetStringTruncated(string? value) => InlineCStringHelper.WriteUtf16FromStringTruncated(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetUtf16SpanTruncated(scoped ReadOnlySpan<char> value) => InlineCStringHelper.WriteUtf16Truncated(value, AsBufferSpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public void SetUtf8SpanTruncated(scoped ReadOnlySpan<byte> utf8Value) => InlineCStringHelper.WriteUtf16FromUtf8Truncated(utf8Value, AsBufferSpan());


                """;

        var mutableSpanProjections = isReadOnly
            ? string.Empty
            : $"""
                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<char> AsSpan() => SpanBufferHelper.AsSpan(ref Unsafe.As<ushort, char>(ref _buffer._item0), Length);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<char> AsSpan(int start) => AsSpan()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<char> AsSpan(int start, int length) => AsSpan().Slice(start, length);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Span<char> AsBufferSpan() => SpanBufferHelper.AsSpan(ref Unsafe.As<ushort, char>(ref _buffer._item0), {capacity});


                """;

        var mutableViewProjection = isReadOnly
            ? string.Empty
            : """
                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Utf16StringView AsView() => Utf16StringView.FromUtf16Span(AsSpan());

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Utf16StringView AsView(int start) => AsView()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public Utf16StringView AsView(int start, int length) => AsView().Slice(start, length);


                """;

        return $$"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}override bool Equals(object? obj) => obj is {{name}} other && Equals(in other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}override int GetHashCode() => Utf16StringView.GetHashCode(AsReadOnlySpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}override string ToString() => AsReadOnlyView().ToString();

                {{mutationBlock}}{{mutableSpanProjections}}[UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlySpan<char> AsReadOnlySpan() => SpanBufferHelper.AsReadOnlySpan(in Unsafe.As<ushort, char>(ref Unsafe.AsRef(in _buffer._item0)), Length);

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlySpan<char> AsReadOnlySpan(int start) => AsReadOnlySpan()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlySpan<char> AsReadOnlySpan(int start, int length) => AsReadOnlySpan().Slice(start, length);

                {{mutableViewProjection}}[UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlyUtf16StringView AsReadOnlyView() => ReadOnlyUtf16StringView.FromUtf16Span(AsReadOnlySpan());

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlyUtf16StringView AsReadOnlyView(int start) => AsReadOnlyView()[start..];

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ReadOnlyUtf16StringView AsReadOnlyView(int start, int length) => AsReadOnlyView().Slice(start, length);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}void CopyTo(scoped Span<char> destination) => AsReadOnlySpan().CopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool TryCopyTo(scoped Span<char> destination) => AsReadOnlySpan().TryCopyTo(destination);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}char[] ToArray() => AsReadOnlySpan().ToArray();

                [UnscopedRef]
                [EditorBrowsable(EditorBrowsableState.Never)]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}ref readonly char GetPinnableReference() => ref Unsafe.As<ushort, char>(ref Unsafe.AsRef(in _buffer._item0));

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}Utf16RuneEnumerator GetEnumerator() => AsReadOnlyView().GetEnumerator();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}Utf16RuneEnumerator EnumerateRunes() => AsReadOnlyView().EnumerateRunes();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}Utf16CharEnumerator EnumerateChars() => AsReadOnlyView().EnumerateChars();

                [UnscopedRef]
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}SpanLineEnumerator EnumerateLines() => AsReadOnlySpan().EnumerateLines();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool Equals(in {{name}} other) => _buffer._item0 == other._buffer._item0 && AsReadOnlyView().Equals(other.AsReadOnlyView());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool Equals(ReadOnlyUtf16StringView other) => AsReadOnlySpan().SequenceEqual(other.Span);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool Equals(scoped ReadOnlySpan<char> other, StringComparison comparisonType) => AsReadOnlyView().Equals(other, comparisonType);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}int CompareTo(in {{name}} other)
                {
                    var diff = _buffer._item0 - other._buffer._item0;
                    return diff != 0 ? diff : AsReadOnlyView().CompareTo(other.AsReadOnlyView());
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}int CompareTo(ReadOnlyUtf16StringView other) => AsReadOnlySpan().SequenceCompareTo(other.Span);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}int CompareTo(scoped ReadOnlySpan<char> other, StringComparison comparisonType) => AsReadOnlyView().CompareTo(other, comparisonType);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}int CompareTo(object? obj) => obj switch
                {
                    null => 1,
                    {{name}} other => CompareTo(in other),
                    _ => throw new ArgumentException("Object must be of type {{rawName}}", nameof(obj))
                };

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}Utf8String ToUtf8String() => Utf8String.FromUtf16Span(AsReadOnlySpan());

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool TryFormat(Span<char> destination, out int charsWritten) => AsReadOnlyView().TryFormat(destination, out charsWritten);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {{ro}}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten) => AsReadOnlyView().TryFormat(utf8Destination, out bytesWritten);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{ro}}bool IEquatable<{{name}}>.Equals({{name}} other) => Equals(in other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{ro}}int IComparable<{{name}}>.CompareTo({{name}} other) => CompareTo(in other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{ro}}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{ro}}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                {{ro}}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten);
                """;
    }

    private static string GetOperatorMembers(string name) => $"""
            [OverloadResolutionPriority(1)]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, in {name} right) => left.Equals(in right);

            [OverloadResolutionPriority(1)]
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, in {name} right) => !left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, scoped ReadOnlySpan<char> right) => left.AsReadOnlySpan().SequenceEqual(right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, scoped ReadOnlySpan<char> right) => !(left == right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(scoped ReadOnlySpan<char> left, in {name} right) => right == left;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(scoped ReadOnlySpan<char> left, in {name} right) => !(right == left);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(in {name} left, string? right) => right is not null && left.AsReadOnlySpan().SequenceEqual(right.AsSpan());

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(in {name} left, string? right) => !(left == right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==(string? left, in {name} right) => right == left;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=(string? left, in {name} right) => !(right == left);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator <(in {name} left, in {name} right) => left.CompareTo(in right) < 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator >(in {name} left, in {name} right) => left.CompareTo(in right) > 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator <=(in {name} left, in {name} right) => left.CompareTo(in right) <= 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator >=(in {name} left, in {name} right) => left.CompareTo(in right) >= 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator ==({name} left, {name} right) => left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IEqualityOperators<{name}, {name}, bool>.operator !=({name} left, {name} right) => !left.Equals(in right);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IComparisonOperators<{name}, {name}, bool>.operator <({name} left, {name} right) => left.CompareTo(in right) < 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IComparisonOperators<{name}, {name}, bool>.operator >({name} left, {name} right) => left.CompareTo(in right) > 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IComparisonOperators<{name}, {name}, bool>.operator <=({name} left, {name} right) => left.CompareTo(in right) <= 0;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            static bool IComparisonOperators<{name}, {name}, bool>.operator >=({name} left, {name} right) => left.CompareTo(in right) >= 0;
            """;

    private static string GetInlineBufferDefinition(int capacity) => $$"""
            [InlineArray({{capacity}})]
            private struct __InlineBuffer
            {
                public ushort _item0;
            }
            """;

    protected override string GenerateSource(InlineUtf16CStringContext context) => context.Target.IsReadOnly ? GenerateReadOnlySourceCode(context.Target, context.Capacity) : GenerateMutableSourceCode(context.Target, context.Capacity);
}
