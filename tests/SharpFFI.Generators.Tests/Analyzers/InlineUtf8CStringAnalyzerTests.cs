using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class InlineUtf8CStringAnalyzerTests
{
    [Fact]
    public async Task Analyzer_GenericInlineUtf8CString_ReportsFFI0006AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            public readonly partial struct UnexpectedGenericCString<T>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineUtf8CStringGenerator());

        // Assert
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_RefModifierOnInlineUtf8CString_ReportsFFI0002()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            public readonly ref partial struct RefCString;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("ref", diag.GetMessage(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    public async Task Analyzer_ZeroOrNegativeCapacity_ReportsFFI0001AndGeneratorSkips(int capacity)
    {
        // Arrange
        var source = $$"""
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf8CString({{capacity}})]
            public readonly partial struct InvalidUtf8Str;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineUtf8CStringGenerator());

        // Assert
        Assert.Equal("FFI0001", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task InProcessGeneration_ReadOnlyAndMutableWithAllowUnsafeFalse_CompilesCleanlyWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Utf16;
            using SharpFFI.Primitives.Utf8;

            namespace SafeConsumer;

            [InlineUtf8CString(16)]
            public readonly partial struct SafeReadOnlyTag;

            [InlineUtf8CString(24)]
            public partial struct SafeMutableTag;

            public static class Usage
            {
                public static string Exercise()
                {
                    var ro = SafeReadOnlyTag.FromString("SafeTag");
                    SafeReadOnlyTag.FromString("SafeOut", out var roOut);
                    _ = roOut;
                    _ = SafeReadOnlyTag.FromPointer(ReadOnlyPtr<byte>.Null);
                    _ = SafeReadOnlyTag.FromUtf8CString(ReadOnlyUtf8CString.Null);
                    _ = SafeReadOnlyTag.FromUtf16CString(ReadOnlyUtf16CString.Null);
                    var slice = ro.AsReadOnlyView(1, 4);

                    var mut = SafeMutableTag.FromString("Init");
                    mut.SetString("Updated");
                    _ = mut.TryWrite($"Val:{slice}", out _);
                    return mut.ToString();
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new InlineUtf8CStringGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        Assert.Empty(updatedCompilation.GetDiagnostics(TestContext.Current.CancellationToken));
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcessGeneration_GlobalNamespaceNestedTypesCustomRemarksAndEscapedName_CompilesWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [InlineUtf8CString(16)]
            internal readonly partial struct GlobalUtf8Id;

            namespace TestNs
            {
                /// <remarks>Custom UTF-8 remarks.</remarks>
                [InlineUtf8CString(32)]
                public partial struct @string;

                internal static partial class VkPacket
                {
                    [InlineUtf8CString(64)]
                    public readonly partial struct ExtensionName;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new InlineUtf8CStringGenerator());

        // Assert
        Assert.Equal(3, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineUtf8CStringGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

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
            using SharpFFI.Primitives.Annotations;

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

        // Act & Assert
        AssertIncrementalCaching<InlineUtf8CStringGenerator>(initialSource, updatedSource);
    }
}
