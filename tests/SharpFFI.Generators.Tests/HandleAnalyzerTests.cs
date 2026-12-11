using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives.Annotations;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class HandleAnalyzerTests
{
    [Fact]
    public void HandleCtorKind_MatchesAnnotationsDefaultHandleCtorValues()
    {
        Assert.Equal(Enum.GetNames<DefaultHandleCtor>(), Enum.GetNames<HandleCtorKind>());
        Assert.Equal(Enum.GetValues<DefaultHandleCtor>().Select(static x => (int)x), Enum.GetValues<HandleCtorKind>().Select(static x => (int)x));
    }

    [Fact]
    public async Task MissingReadOnlyModifier_ReportsFFI0003()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<uint>]
            public partial struct MissingReadOnlyHandle;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);
        Assert.Contains("readonly", diag.GetMessage());
    }

    [Fact]
    public async Task RefStructMissingReadOnly_ReportsFFI0003()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public ref partial struct RefMissingReadOnly;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);
    }

    [Fact]
    public async Task NonPartialEnclosingClass_ReportsFFI0004()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static class NativeLib
            {
                [Handle<ulong>]
                public readonly partial struct BufferHandle;
            }
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0004", diag.Id);
    }

    [Fact]
    public async Task UnsupportedUnderlyingHandleType_ReportsFFI0005_AndGeneratorSkipsSafely()
    {
        const string source = """
            using System;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<Int128>]
            public readonly partial struct UnsupportedBigHandle;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal("FFI0005", Assert.Single(diagnostics).Id);

        Assert.Empty(RunGenerators(source, new HandleGenerator()).GeneratedTrees);
    }

    [Fact]
    public async Task InlineSizeZeroOrNegative_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(0)]
            public partial struct ZeroBuf<T>;

            [InlineList(-4)]
            public partial struct NegList<T>;

            [InlineUtf8CString(0)]
            public partial struct ZeroUtf8Str;

            [InlineUtf16CString(-1)]
            public partial struct NegUtf16Str;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(4, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0001", d.Id));
    }

    [Fact]
    public async Task ConflictingAttributesRecordStructMultiPartAndOutOfRangeCtor_AreHandledCleanly()
    {
        const string conflictSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            [Handle<uint>]
            public readonly partial struct DoubleHandle;
            """;

        var conflictDiagnostics = await GetAnalyzerDiagnosticsAsync(conflictSource);
        Assert.Equal("FFI0007", Assert.Single(conflictDiagnostics).Id);

        var conflictCompilation = CreateCompilation(conflictSource);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        driver.RunGeneratorsAndUpdateCompilation(conflictCompilation, out _, out var genDiagnostics, TestContext.Current.CancellationToken);
        Assert.Empty(genDiagnostics);

        const string recordSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public readonly partial record struct BadRecordHandle;
            """;

        var recordDiag = Assert.Single(await GetAnalyzerDiagnosticsAsync(recordSource));
        Assert.Equal("FFI0002", recordDiag.Id);
        Assert.Contains("record", recordDiag.GetMessage());

        var tree1 = CSharpSyntaxTree.ParseText("""
            namespace TestNs;
            public partial struct MultiFileHandle
            {
                public bool HasValue => !IsNull;
            }
            """, cancellationToken: TestContext.Current.CancellationToken);

        var tree2 = CSharpSyntaxTree.ParseText("""
            using SharpFFI.Primitives.Annotations;
            namespace TestNs;
            [Handle]
            public readonly partial struct MultiFileHandle;
            """, cancellationToken: TestContext.Current.CancellationToken);

        var multiFileComp = CSharpCompilation.Create(
            "MultiFileTest",
            [tree1, tree2],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        var multiFileAnalyzerDiags = await multiFileComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
        Assert.Empty(multiFileAnalyzerDiags);

        const string invalidCtorSource = """
            using SharpFFI.Primitives.Annotations;
            namespace TestNs;
            [Handle(Ctor = (DefaultHandleCtor)99)]
            public readonly partial struct OutOfRangeCtorHandle;
            """;

        var invalidCtorComp = CreateCompilation(invalidCtorSource);
        driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        driver.RunGeneratorsAndUpdateCompilation(invalidCtorComp, out var updatedInvalidCtorComp, out var ctorGenDiags, TestContext.Current.CancellationToken);
        Assert.Empty(ctorGenDiags);
        Assert.Empty(updatedInvalidCtorComp.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(static d => d.Severity == DiagnosticSeverity.Error));

        const string missingBothSource = """
            using SharpFFI.Primitives.Annotations;
            namespace TestNs;
            [Handle]
            public struct MissingBothModifiers;
            """;

        var missingBothDiags = await GetAnalyzerDiagnosticsAsync(missingBothSource);
        Assert.Equal(2, missingBothDiags.Length);
        Assert.All(missingBothDiags, static d => Assert.Equal("FFI0003", d.Id));
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesHandleGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Gl
            {
                [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                public readonly partial struct Texture;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Gl
            {
                [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                public readonly partial struct Texture;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<HandleGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public void GeneratedSourceFormatting_IndentsConstructorAndMembersCleanly()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
            public readonly partial struct GlTexture;
            """;

        var generated = Assert.Single(RunGenerators(source, new HandleGenerator())
            .GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString()
            .Replace("\r\n", "\n");

        Assert.Contains("""
            namespace TestNs;

            /// <remarks>
            /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
            /// <c>sizeof == sizeof(uint)</c>, <c>alignof == alignof(uint)</c>, single field <c>[0..sizeof(uint)): uint Value</c>.
            /// </remarks>
            [DebuggerDisplay("{ToString(),raw}")]
            [StructLayout(LayoutKind.Sequential)]
            [SkipLocalsInit]
            public readonly partial struct GlTexture :
                IEquatable<GlTexture>,
                IComparable<GlTexture>,
                IComparable,
                IComparisonOperators<GlTexture, GlTexture, bool>,
                ISpanFormattable,
                IUtf8SpanFormattable
            {
                public readonly uint Value;

                public static GlTexture Null => default;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public GlTexture(uint value) => Value = value;

                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Value == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override bool Equals(object? obj) => obj is GlTexture other && Equals(other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override int GetHashCode() => Value.GetHashCode();

                public override string ToString() => $"GlTexture({Value})";

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals(GlTexture other) => Value == other.Value;
            """.Replace("\r\n", "\n"), generated);

        var inheritDocSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            /// <inheritdoc />
            [Handle<uint>]
            public readonly partial struct InheritedDocTexture;
            """;

        var inheritDocGenerated = Assert.Single(RunGenerators(inheritDocSource, new HandleGenerator())
            .GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString();

        Assert.DoesNotContain("<remarks>", inheritDocGenerated);
    }

    [Fact]
    public async Task ConflictingAttributes_RegardlessOfOrder_ReportOnlyFFI0007WithoutCascadingDiagnostics()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            [Handle]
            public readonly partial struct UnionThenHandle;

            [Handle]
            [CUnion]
            public readonly partial struct HandleThenUnion;

            [FunctionPointer]
            [Handle]
            public readonly partial struct FnPtrThenHandle;

            [Handle]
            [FunctionPointer]
            public readonly partial struct HandleThenFnPtr;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(4, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0007", d.Id));
    }

    [Fact]
    public void EnclosingRefStruct_KeywordIdentifiers_AndGlobalNamespace_GenerateCompilableCode()
    {
        var ct = TestContext.Current.CancellationToken;

        const string refEnclosingAndKeywordSource = """
            using SharpFFI.Primitives.Annotations;

            namespace @event.@operator
            {
                public ref partial struct @struct
                {
                    [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                    public readonly partial struct @class;
                }
            }

            [Handle]
            internal readonly partial struct GlobalHandle;
            """;

        var compilation = CreateCompilation(refEnclosingAndKeywordSource);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var genDiagnostics, ct);

        Assert.Empty(genDiagnostics);
        Assert.Empty(updatedCompilation.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));

        var allGenerated = string.Join("\n", updatedCompilation.SyntaxTrees.Skip(1).Select(t => t.GetText(ct).ToString()));
        Assert.Contains("namespace @event.@operator;", allGenerated);
        Assert.Contains("public ref partial struct @struct", allGenerated);
    }

    [Fact]
    public void HasAutoLayout_DetectsDirectAndTransitiveAutoLayoutTypes()
    {
        const string source = """
            using System;
            using System.Runtime.InteropServices;

            namespace TestNs;

            [StructLayout(LayoutKind.Auto)]
            public struct DirectAuto
            {
                public int X;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct TransitiveAuto
            {
                public DirectAuto Inner;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct TupleHolder
            {
                public (int A, int B) Pair;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct DateTimeHolder
            {
                public DateTime Timestamp;
            }

            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct PointerToAutoOnly
            {
                public DateTime* Ptr;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct PureSequential
            {
                public int X;
                public long Y;
            }
            """;

        var compilation = CreateCompilation(source);
        Assert.True(compilation.GetTypeByMetadataName("TestNs.DirectAuto")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.TransitiveAuto")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.TupleHolder")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.DateTimeHolder")!.HasAutoLayout());
        Assert.False(compilation.GetTypeByMetadataName("TestNs.PointerToAutoOnly")!.HasAutoLayout());
        Assert.False(compilation.GetTypeByMetadataName("TestNs.PureSequential")!.HasAutoLayout());
    }
}
