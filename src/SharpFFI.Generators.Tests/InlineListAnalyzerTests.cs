using SharpFFI.Generators.C;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineListAnalyzerTests
{
    [Fact]
    public async Task InvalidArity_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public partial struct MissingTypeParamList;

            [InlineList(8)]
            public partial struct TooManyTypeParamsList<T1, T2>;

            [InlineList<int>(8)]
            public partial struct UnexpectedGenericConcreteList<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.Length.ShouldBe(3);
        diagnostics.ShouldAllBe(static d => d.Id == "FFI0006");

        RunGenerators(source, new InlineListGenerator()).GeneratedTrees.ShouldBeEmpty();
    }

    [Fact]
    public async Task ForbiddenReadOnlyOrRefModifiers_ReportFFI0002_AndCodeFixRemovesModifier()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList<int>(8)]
            public readonly partial struct ReadOnlyIntList;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0002");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("public partial struct ReadOnlyIntList;");

        const string refSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public ref partial struct RefGenericList<T>;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = refDiagnostics.ShouldHaveSingleItem();
        refDiag.Id.ShouldBe("FFI0002");

        var fixedRefSource = await ApplyCodeFixAsync(refSource, refDiag);
        fixedRefSource.ShouldContain("public partial struct RefGenericList<T>;");
    }

    [Fact]
    public async Task GenericInlineListZeroOrNegativeCapacity_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList<int>(0)]
            public partial struct ZeroIntList;

            [InlineList<byte>(-8)]
            public partial struct NegativeByteList;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.Length.ShouldBe(2);
        diagnostics.ShouldAllBe(static d => d.Id == "FFI0001");
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineListGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Renderer
            {
                [InlineList<uint>(16)]
                public partial struct DrawQueue;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Renderer
            {
                [InlineList<uint>(16)]
                public partial struct DrawQueue;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<InlineListGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public void AllowsRefStruct_SkipsInvalidInlineListElementsSafely()
    {
        const string refStructConstraintSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            public readonly ref struct StackSpanToken;

            [InlineList(4)]
            public partial struct InvalidRefStructGenericList<T> where T : allows ref struct;

            [InlineList<StackSpanToken>(4)]
            public partial struct InvalidConcreteRefStructList;
            """;

        RunGenerators(refStructConstraintSource, new InlineListGenerator()).GeneratedTrees.ShouldBeEmpty();
    }
}
