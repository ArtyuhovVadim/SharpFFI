using SharpFFI.Generators.C;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InlineUtf8CStringAnalyzerTests
{
    [Fact]
    public async Task GenericInlineUtf8CString_ReportsFFI0006_AndGeneratorSkipsSafely()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            public readonly partial struct UnexpectedGenericCString<T>;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        diagnostics.ShouldHaveSingleItem().Id.ShouldBe("FFI0006");

        RunGenerators(source, new InlineUtf8CStringGenerator()).GeneratedTrees.ShouldBeEmpty();
    }

    [Fact]
    public async Task RefModifierOnInlineUtf8CString_ReportsFFI0002_AndCodeFixRemovesRef()
    {
        const string source = """
            using SharpFFI.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            public readonly ref partial struct RefCString;
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var diag = diagnostics.ShouldHaveSingleItem();
        diag.Id.ShouldBe("FFI0002");
        diag.GetMessage().ShouldContain("ref");

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        fixedSource.ShouldContain("public readonly partial struct RefCString;");
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineUtf8CStringGeneration()
    {
        const string initialSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Vk
            {
                [InlineUtf8CString(256)]
                public readonly partial struct DeviceName;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Annotations;

            namespace TestNs;

            internal static partial class Vk
            {
                [InlineUtf8CString(256)]
                public readonly partial struct DeviceName;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<InlineUtf8CStringGenerator>(initialSource, updatedSource);
    }
}
