using SharpFFI.Generators.C;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineUtf16CStringAnalyzerTests
{
    [Fact]
    public async Task GenericInlineUtf16CString_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly partial struct UnexpectedGenericWideCString<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.ShouldHaveSingleItem().Id.ShouldBe("FFI0006");

        RunGenerators(source, new InlineUtf16CStringGenerator()).GeneratedTrees.ShouldBeEmpty();
    }

    [Fact]
    public async Task RefModifierAndConflictingUtf8AndUtf16Attributes_ReportExpectedDiagnostics()
    {
        const string refSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly ref partial struct RefWideCString;
            """;

        var refDiagnostics = await GetAnalyzerDiagnosticsAsync(refSource);
        var refDiag = refDiagnostics.ShouldHaveSingleItem();
        refDiag.Id.ShouldBe("FFI0002");
        refDiag.GetMessage().ShouldContain("ref");

        var fixedSource = await ApplyCodeFixAsync(refSource, refDiag);
        fixedSource.ShouldContain("public readonly partial struct RefWideCString;");

        const string conflictSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            [InlineUtf16CString(16)]
            public readonly partial struct ConflictingCString;
            """;

        var conflictDiags = await GetAnalyzerDiagnosticsAsync(conflictSource);
        conflictDiags.ShouldHaveSingleItem().Id.ShouldBe("FFI0007");

        RunGenerators(conflictSource, new InlineUtf8CStringGenerator(), new InlineUtf16CStringGenerator())
            .GeneratedTrees.ShouldBeEmpty();
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineUtf16CStringGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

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
            using SharpFFI.Annotations;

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
