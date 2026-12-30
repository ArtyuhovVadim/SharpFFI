using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class InlineUtf16CStringAnalyzerTests
{
    [Fact]
    public async Task Analyzer_GenericInlineUtf16CString_ReportsFFI0006AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly partial struct UnexpectedGenericWideCString<T>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineUtf16CStringGenerator());

        // Assert
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_RefModifierOnInlineUtf16CString_ReportsFFI0002()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf16CString(16)]
            public readonly ref partial struct RefWideCString;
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
    [InlineData(-1)]
    public async Task Analyzer_ZeroOrNegativeCapacity_ReportsFFI0001AndGeneratorSkips(int capacity)
    {
        // Arrange
        var source = $$"""
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf16CString({{capacity}})]
            public readonly partial struct InvalidUtf16Str;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineUtf16CStringGenerator());

        // Assert
        Assert.Equal("FFI0001", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_ConflictingUtf8AndUtf16Attributes_ReportsFFI0007AndBothGeneratorsSkip()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineUtf8CString(16)]
            [InlineUtf16CString(16)]
            public readonly partial struct ConflictingCString;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineUtf8CStringGenerator(), new InlineUtf16CStringGenerator());

        // Assert
        Assert.Equal("FFI0007", Assert.Single(diagnostics).Id);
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

            [InlineUtf16CString(16)]
            public readonly partial struct SafeReadOnlyWideTag;

            [InlineUtf16CString(24)]
            public partial struct SafeMutableWideTag;

            public static class Usage
            {
                public static string Exercise()
                {
                    var ro = SafeReadOnlyWideTag.FromString("WideSafe");
                    SafeReadOnlyWideTag.FromString("WideOut", out var roOut);
                    _ = roOut;
                    _ = SafeReadOnlyWideTag.FromPointer(ReadOnlyPtr<char>.Null);
                    _ = SafeReadOnlyWideTag.FromUtf16CString(ReadOnlyUtf16CString.Null);
                    _ = SafeReadOnlyWideTag.FromUtf8CString(ReadOnlyUtf8CString.Null);
                    var slice = ro.AsReadOnlyView(1, 4);

                    var mut = SafeMutableWideTag.FromString("Init");
                    mut.SetString("Updated");
                    _ = mut.TryWrite($"Val:{slice}", out _);
                    return mut.ToString();
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new InlineUtf16CStringGenerator());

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

            [InlineUtf16CString(16)]
            internal readonly partial struct GlobalWideId;

            namespace TestNs
            {
                /// <remarks>Custom UTF-16 remarks.</remarks>
                [InlineUtf16CString(32)]
                public partial struct @char;

                internal static partial class Win32Api
                {
                    [InlineUtf16CString(32)]
                    public readonly partial struct DeviceKey;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new InlineUtf16CStringGenerator());

        // Assert
        Assert.Equal(3, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineUtf16CStringGeneration()
    {
        // Arrange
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

        // Act & Assert
        AssertIncrementalCaching<InlineUtf16CStringGenerator>(initialSource, updatedSource);
    }
}
