using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Text;
using SharpFFI.Annotations;
using SharpFFI.Generators.C;
using SharpFFI.Generators.C.Analyzers;
using SharpFFI.Generators.CodeFixes;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class HandleAnalyzerAndCodeFixTests
{
    [Fact]
    public void HandleCtorKind_MatchesAnnotationsDefaultHandleCtorValues()
    {
        Assert.Equal(Enum.GetNames<DefaultHandleCtor>(), Enum.GetNames<HandleCtorKind>());
        Assert.Equal(Enum.GetValues<DefaultHandleCtor>().Select(static x => (int)x), Enum.GetValues<HandleCtorKind>().Select(static x => (int)x));
    }

    [Fact]
    public async Task MissingReadOnlyAndPartial_ReportsFFI0003_AndCodeFixInsertsReadOnlyBeforePartial()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [Handle<uint>]
            public partial struct MissingReadOnlyHandle;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);
        Assert.Contains("readonly", diag.GetMessage());

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("public readonly partial struct MissingReadOnlyHandle;", fixedSource);
    }

    [Fact]
    public async Task RefStructMissingReadOnly_CodeFixInsertsReadOnlyBeforeRefPartial()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [Handle]
            public ref partial struct RefMissingReadOnly;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("public readonly ref partial struct RefMissingReadOnly;", fixedSource);
    }

    [Fact]
    public async Task NonPartialEnclosingClass_ReportsFFI0004_AndCodeFixAddsPartial()
    {
        const string source = """
            using SharpFFI.Annotations;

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

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("internal static partial class NativeLib", fixedSource);
    }

    [Fact]
    public async Task UnsupportedUnderlyingHandleType_ReportsFFI0005_AndGeneratorSkipsSafely()
    {
        const string source = """
            using System;
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;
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
            .WithAnalyzers([new CTypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(TestContext.Current.CancellationToken);
        Assert.Empty(multiFileAnalyzerDiags);

        const string invalidCtorSource = """
            using SharpFFI.Annotations;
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
            using SharpFFI.Annotations;
            namespace TestNs;
            [Handle]
            public struct MissingBothModifiers;
            """;

        var missingBothDiags = await GetAnalyzerDiagnosticsAsync(missingBothSource);
        Assert.Equal(2, missingBothDiags.Length);

        using var workspace = new AdhocWorkspace();
        var project = workspace.AddProject(ProjectInfo.Create(
            ProjectId.CreateNewId(),
            VersionStamp.Create(),
            "MultiDiagTest",
            "MultiDiagTest",
            LanguageNames.CSharp,
            metadataReferences: References));
        var doc = workspace.AddDocument(project.Id, "Test.cs", SourceText.From(missingBothSource));
        var actions = new List<CodeAction>();
        var fixProvider = new TypeModifierCodeFixProvider();
        await fixProvider.RegisterCodeFixesAsync(new CodeFixContext(doc, missingBothDiags[0].Location.SourceSpan, missingBothDiags, (a, _) => actions.Add(a), TestContext.Current.CancellationToken));
        Assert.Equal(2, actions.Count);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesHandleGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            /// <c>sizeof == sizeof(uint)</c>, <c>alignof == alignof(uint)</c>, single field <c>[0..sizeof(uint)): uint Handle</c>.
            /// </remarks>
            [DebuggerDisplay("{ToString(),raw}")]
            [StructLayout(LayoutKind.Sequential)]
            [SkipLocalsInit]
            readonly partial struct GlTexture :
                IEquatable<GlTexture>,
                IComparable<GlTexture>,
                IComparable,
                IComparisonOperators<GlTexture, GlTexture, bool>,
                ISpanFormattable,
                IUtf8SpanFormattable
            {
                public readonly uint Handle;

                public static GlTexture Null => default;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public GlTexture(uint handle) => Handle = handle;

                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Handle == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals(GlTexture other) => Handle == other.Handle;
            """.Replace("\r\n", "\n"), generated);

        var inheritDocSource = """
            using SharpFFI.Annotations;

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
}
