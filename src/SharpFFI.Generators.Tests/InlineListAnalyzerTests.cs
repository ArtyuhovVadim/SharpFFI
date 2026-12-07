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
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0006", d.Id));

        Assert.Empty(RunGenerators(source, new InlineListGenerator()).GeneratedTrees);
    }

    [Fact]
    public async Task ForbiddenReadOnlyOrRefModifiers_ReportFFI0002_AndCodeFixRemovesModifier()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public readonly partial struct ReadOnlyGenericList<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("readonly", diag.GetMessage());

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("public partial struct ReadOnlyGenericList<T>;", fixedSource);

        const string refSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public ref partial struct RefGenericList<T>;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = Assert.Single(refDiagnostics);
        Assert.Equal("FFI0002", refDiag.Id);

        var fixedRefSource = await ApplyCodeFixAsync(refSource, refDiag);
        Assert.Contains("public partial struct RefGenericList<T>;", fixedRefSource);
    }

    [Fact]
    public async Task InlineListZeroOrNegativeCapacity_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineList(0)]
            public partial struct ZeroList<T>;

            [InlineList(-8)]
            public partial struct NegativeList<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0001", d.Id));
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineListGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Renderer
            {
                [InlineList(16)]
                public partial struct DrawQueue<T>;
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
                [InlineList(16)]
                public partial struct DrawQueue<T>;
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

            [InlineList(4)]
            public partial struct InvalidRefStructGenericList<T> where T : allows ref struct;
            """;

        Assert.Empty(RunGenerators(refStructConstraintSource, new InlineListGenerator()).GeneratedTrees);
    }
}
