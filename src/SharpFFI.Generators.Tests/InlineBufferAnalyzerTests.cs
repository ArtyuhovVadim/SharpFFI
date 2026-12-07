using SharpFFI.Generators.C;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineBufferAnalyzerTests
{
    [Fact]
    public async Task InvalidArity_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Annotations;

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
    public async Task ForbiddenReadOnlyOrRefModifiers_ReportFFI0002_AndCodeFixRemovesModifier()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineBuffer(16)]
            public readonly partial struct ReadOnlyBuffer<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("readonly", diag.GetMessage());

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("public partial struct ReadOnlyBuffer<T>;", fixedSource);

        const string refSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineBuffer(8)]
            public ref partial struct RefBuffer<T>;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = Assert.Single(refDiagnostics);
        Assert.Equal("FFI0002", refDiag.Id);
        Assert.Contains("ref", refDiag.GetMessage());

        var fixedRefSource = await ApplyCodeFixAsync(refSource, refDiag);
        Assert.Contains("public partial struct RefBuffer<T>;", fixedRefSource);
    }

    [Fact]
    public async Task InlineBufferZeroOrNegativeLength_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
}
