using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineUtf16CStringAnalyzerTests
{
    [Fact]
    public async Task GenericInlineUtf16CString_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly partial struct UnexpectedGenericWideCString<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);

        Assert.Empty(RunGenerators(source, new InlineUtf16CStringGenerator()).GeneratedTrees);
    }

    [Fact]
    public async Task RefModifierAndConflictingUtf8AndUtf16Attributes_ReportExpectedDiagnostics()
    {
        const string refSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly ref partial struct RefWideCString;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = Assert.Single(refDiagnostics);
        Assert.Equal("FFI0002", refDiag.Id);
        Assert.Contains("ref", refDiag.GetMessage());

        const string conflictSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            [InlineUtf16CString(16)]
            public readonly partial struct ConflictingCString;
            """;

        var conflictDiags = await GetAnalyzerDiagnosticsAsync(conflictSource);
        Assert.Equal("FFI0007", Assert.Single(conflictDiags).Id);

        Assert.Empty(RunGenerators(conflictSource, new InlineUtf8CStringGenerator(), new InlineUtf16CStringGenerator())
            .GeneratedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineUtf16CStringGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Win32
            {
                [InlineUtf16CString(260)]
                public readonly partial struct MaxPathString;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Win32
            {
                [InlineUtf16CString(260)]
                public readonly partial struct MaxPathString;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<InlineUtf16CStringGenerator>(initialSource, updatedSource);
    }
}
