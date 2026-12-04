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

            [InlineBuffer<byte>(8)]
            public partial struct UnexpectedGenericConcreteBuffer<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.Length.ShouldBe(3);
        diagnostics.ShouldAllBe(static d => d.Id == "FFI0006");

        RunGenerators(source, new InlineBufferGenerator()).GeneratedTrees.ShouldBeEmpty();
    }

    [Fact]
    public async Task ForbiddenReadOnlyOrRefModifiers_ReportFFI0002_AndCodeFixRemovesModifier()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineBuffer<byte>(16)]
            public readonly partial struct ReadOnlyPadding;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0002");
        diag.GetMessage().ShouldContain("readonly");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("public partial struct ReadOnlyPadding;");

        const string refSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineBuffer(8)]
            public ref partial struct RefBuffer<T>;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = refDiagnostics.ShouldHaveSingleItem();
        refDiag.Id.ShouldBe("FFI0002");
        refDiag.GetMessage().ShouldContain("ref");

        var fixedRefSource = await ApplyCodeFixAsync(refSource, refDiag);
        fixedRefSource.ShouldContain("public partial struct RefBuffer<T>;");
    }

    [Fact]
    public async Task GenericInlineBufferZeroOrNegativeLength_ReportsFFI0001()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineBuffer<byte>(0)]
            public partial struct ZeroByteBuffer;

            [InlineBuffer<int>(-3)]
            public partial struct NegativeIntBuffer;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.Length.ShouldBe(2);
        diagnostics.ShouldAllBe(static d => d.Id == "FFI0001");
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineBufferGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Packet
            {
                [InlineBuffer<byte>(12)]
                public partial struct HeaderPadding;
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
                [InlineBuffer<byte>(12)]
                public partial struct HeaderPadding;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<InlineBufferGenerator>(initialSource, updatedSource);
    }
}
