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
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);

        Assert.Empty(RunGenerators(source, new InlineUtf8CStringGenerator()).GeneratedTrees);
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
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("ref", diag.GetMessage());

        var fixedSource = await ApplyCodeFixAsync(source, diag);
        Assert.Contains("public readonly partial struct RefCString;", fixedSource);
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
