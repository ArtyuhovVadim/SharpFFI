using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class InlineListAnalyzerTests
{
    [Fact]
    public async Task Analyzer_MissingTypeParameter_ReportsFFI0006AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public partial struct MissingTypeParamList;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineListGenerator());

        // Assert
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_TooManyTypeParameters_ReportsFFI0006AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public partial struct TooManyTypeParamsList<T1, T2>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineListGenerator());

        // Assert
        Assert.Equal("FFI0006", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_ReadOnlyModifier_ReportsFFI0002()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public readonly partial struct ReadOnlyGenericList<T>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("readonly", diag.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Analyzer_RefModifier_ReportsFFI0002()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList(8)]
            public ref partial struct RefGenericList<T>;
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
    [InlineData(-8)]
    public async Task Analyzer_ZeroOrNegativeCapacity_ReportsFFI0001AndGeneratorSkips(int capacity)
    {
        // Arrange
        var source = $$"""
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList({{capacity}})]
            public partial struct InvalidCapacityList<T>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineListGenerator());

        // Assert
        Assert.Equal("FFI0001", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_AllowsRefStructConstraint_ReportsFFI0031AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineList(4)]
            public partial struct InvalidRefStructGenericList<T> where T : allows ref struct;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineListGenerator());

        // Assert
        Assert.Equal("FFI0031", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task InProcessGeneration_GlobalNamespaceNestedEscapedAndBufferTypeParam_GeneratesExtensionsAndCompilesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [InlineList(4)]
            public partial struct GlobalInlineVec4<T>;

            namespace TestNs
            {
                [InlineList(4)]
                public partial struct KeywordParamList<@in>;

                [InlineList(4)]
                public partial struct BufferNamedParamList<Buffer>;

                internal static partial class Renderer
                {
                    [InlineList(8)]
                    public partial struct DrawQueue<T>;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new InlineListGenerator());
        var allGenerated = string.Join("\n", runResult.GeneratedTrees.Select(t => t.GetText(TestContext.Current.CancellationToken).ToString()));

        // Assert
        Assert.Equal(4, runResult.GeneratedTrees.Length);
        Assert.Contains("public static class GlobalInlineVec4StringViewExtensions", allGenerated, StringComparison.Ordinal);
        Assert.Contains("internal static class Renderer_DrawQueueStringViewExtensions", allGenerated, StringComparison.Ordinal);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcessGeneration_ConstrainedTypeParamsGenericEnclosingAndSafeMode_OmitsStringViewExtensionsAndCompilesCleanly()
    {
        // Arrange
        const string source = """
            using System;
            using SharpFFI.Primitives.Annotations;

            namespace SafeListNs;

            /// <remarks>Custom list remarks.</remarks>
            [InlineList(4)]
            public partial struct DisposableStructList<T> where T : struct, IDisposable;

            [InlineList(4)]
            public partial struct ReferenceOnlyList<T> where T : class;

            public partial class GenericOuter<TOuter>
            {
                [InlineList(4)]
                public partial struct NestedList<TInner>;
            }

            public partial class PrivateOuter
            {
                [InlineList(4)]
                private partial struct PrivateList<T>;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new InlineListGenerator());
        var generatedTexts = runResult.GeneratedTrees
            .Select(t => t.GetText(TestContext.Current.CancellationToken).ToString())
            .ToArray();

        // Assert
        Assert.Equal(4, runResult.GeneratedTrees.Length);
        Assert.All(generatedTexts, static text =>
        {
            Assert.DoesNotContain("StringViewExtensions", text, StringComparison.Ordinal);
            Assert.DoesNotContain("[SkipLocalsInit]", text, StringComparison.Ordinal);
        });
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineListGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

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
            using SharpFFI.Primitives.Annotations;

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

        // Act & Assert
        AssertIncrementalCaching<InlineListGenerator>(initialSource, updatedSource);
    }
}
