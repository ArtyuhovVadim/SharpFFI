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
        Enum.GetNames<HandleCtorKind>().ShouldBe(Enum.GetNames<DefaultHandleCtor>());
        Enum.GetValues<HandleCtorKind>().Select(static x => (int)x)
            .ShouldBe(Enum.GetValues<DefaultHandleCtor>().Select(static x => (int)x));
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
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0003");
        diag.GetMessage().ShouldContain("readonly");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("public readonly partial struct MissingReadOnlyHandle;");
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
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0003");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("public readonly ref partial struct RefMissingReadOnly;");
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
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0004");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("internal static partial class NativeLib");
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
        diagnostics.ShouldHaveSingleItem().Id.ShouldBe("FFI0005");

        RunGenerators(source, new HandleGenerator()).GeneratedTrees.ShouldBeEmpty();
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
        diagnostics.Length.ShouldBe(4);
        diagnostics.ShouldAllBe(static d => d.Id == "FFI0001");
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
        conflictDiagnostics.ShouldHaveSingleItem().Id.ShouldBe("FFI0007");

        var conflictCompilation = CreateCompilation(conflictSource);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        driver.RunGeneratorsAndUpdateCompilation(conflictCompilation, out _, out var genDiagnostics, TestContext.Current.CancellationToken);
        genDiagnostics.ShouldBeEmpty();

        const string recordSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [Handle]
            public readonly partial record struct BadRecordHandle;
            """;

        var recordDiag = (await GetAnalyzerDiagnosticsAsync(recordSource)).ShouldHaveSingleItem();
        recordDiag.Id.ShouldBe("FFI0002");
        recordDiag.GetMessage().ShouldContain("record");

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
        multiFileAnalyzerDiags.ShouldBeEmpty();

        const string invalidCtorSource = """
            using SharpFFI.Annotations;
            namespace TestNs;
            [Handle(Ctor = (DefaultHandleCtor)99)]
            public readonly partial struct OutOfRangeCtorHandle;
            """;

        var invalidCtorComp = CreateCompilation(invalidCtorSource);
        driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        driver.RunGeneratorsAndUpdateCompilation(invalidCtorComp, out var updatedInvalidCtorComp, out var ctorGenDiags, TestContext.Current.CancellationToken);
        ctorGenDiags.ShouldBeEmpty();
        updatedInvalidCtorComp.GetDiagnostics(TestContext.Current.CancellationToken)
            .Where(static d => d.Severity == DiagnosticSeverity.Error)
            .ShouldBeEmpty();

        const string missingBothSource = """
            using SharpFFI.Annotations;
            namespace TestNs;
            [Handle]
            public struct MissingBothModifiers;
            """;

        var missingBothDiags = await GetAnalyzerDiagnosticsAsync(missingBothSource);
        missingBothDiags.Length.ShouldBe(2);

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
        actions.Count.ShouldBe(2);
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

        var generated = RunGenerators(source, new HandleGenerator())
            .GeneratedTrees.ShouldHaveSingleItem()
            .GetText(TestContext.Current.CancellationToken)
            .ToString()
            .Replace("\r\n", "\n");

        generated.ShouldContain("""
            namespace TestNs;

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
                public static GlTexture Null => default;

                public readonly uint Handle;

                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Handle == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public GlTexture(uint handle) => Handle = handle;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals(GlTexture other) => Handle == other.Handle;
            """.Replace("\r\n", "\n"));
    }
}
