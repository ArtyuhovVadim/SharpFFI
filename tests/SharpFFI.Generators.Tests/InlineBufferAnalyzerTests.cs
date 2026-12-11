using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineBufferAnalyzerTests
{
    [Fact]
    public async Task InvalidArity_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(8)]
            public partial struct MissingTypeParamBuffer;

            [InlineBuffer(8)]
            public partial struct TooManyTypeParamsBuffer<T1, T2>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0006", d.Id));

        Assert.Empty(RunGenerators(source, new InlineBufferGenerator()).GeneratedTrees);
    }

    [Fact]
    public async Task ForbiddenReadOnlyOrRefModifiers_ReportFFI0002()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(16)]
            public readonly partial struct ReadOnlyBuffer<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("readonly", diag.GetMessage());

        const string refSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(8)]
            public ref partial struct RefBuffer<T>;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = Assert.Single(refDiagnostics);
        Assert.Equal("FFI0002", refDiag.Id);
        Assert.Contains("ref", refDiag.GetMessage());
    }

    [Fact]
    public async Task InlineBufferZeroOrNegativeLength_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(0)]
            public partial struct ZeroBuffer<T>;

            [InlineBuffer(-3)]
            public partial struct NegativeBuffer<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0001", d.Id));
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineBufferGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Packet
            {
                [InlineBuffer(12)]
                public partial struct HeaderPadding<T>;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Packet
            {
                [InlineBuffer(12)]
                public partial struct HeaderPadding<T>;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<InlineBufferGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public async Task AllowsRefStruct_ReportsFFI0031_AndKeywordTypeParameterCompilesCleanly()
    {
        const string refStructConstraintSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(4)]
            public partial struct InvalidRefStructBuffer<T> where T : allows ref struct;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(refStructConstraintSource);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0031", diag.Id);
        Assert.Empty(RunGenerators(refStructConstraintSource, new InlineBufferGenerator()).GeneratedTrees);

        const string keywordTypeParamSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(4)]
            public partial struct KeywordParamBuffer<@in>;
            """;

        var ct = TestContext.Current.CancellationToken;
        var compilation = CreateCompilation(keywordTypeParamSource);
        Microsoft.CodeAnalysis.GeneratorDriver driver = Microsoft.CodeAnalysis.CSharp.CSharpGeneratorDriver.Create(new InlineBufferGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var genDiagnostics, ct);
        Assert.Empty(genDiagnostics);
        Assert.Empty(updatedCompilation.GetDiagnostics(ct).Where(static d => d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error));
    }
}
