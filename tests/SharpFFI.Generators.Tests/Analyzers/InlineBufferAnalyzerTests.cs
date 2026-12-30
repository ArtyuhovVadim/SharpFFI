using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class InlineBufferAnalyzerTests
{
    [Fact]
    public async Task Analyzer_MissingTypeParameter_ReportsFFI0006AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer(8)]
            public partial struct MissingTypeParamBuffer;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineBufferGenerator());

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

            [InlineBuffer(8)]
            public partial struct TooManyTypeParamsBuffer<T1, T2>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineBufferGenerator());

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

            [InlineBuffer(16)]
            public readonly partial struct ReadOnlyBuffer<T>;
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

            [InlineBuffer(8)]
            public ref partial struct RefBuffer<T>;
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
    [InlineData(-3)]
    public async Task Analyzer_ZeroOrNegativeLength_ReportsFFI0001AndGeneratorSkips(int length)
    {
        // Arrange
        var source = $$"""
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [InlineBuffer({{length}})]
            public partial struct InvalidSizeBuffer<T>;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineBufferGenerator());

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

            [InlineBuffer(4)]
            public partial struct InvalidRefStructBuffer<T> where T : allows ref struct;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new InlineBufferGenerator());

        // Assert
        Assert.Equal("FFI0031", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task InProcessGeneration_GlobalNamespaceNestedAndEscapedKeywordTypeParameter_GeneratesStringViewExtensionsAndCompilesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [InlineBuffer(4)]
            public partial struct GlobalBuffer4<T>;

            namespace TestNs
            {
                [InlineBuffer(4)]
                public partial struct KeywordParamBuffer<@in>;

                internal static partial class OuterPacket
                {
                    [InlineBuffer(6)]
                    public partial struct NestedBuffer6<T>;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new InlineBufferGenerator());
        var allGenerated = string.Join("\n", runResult.GeneratedTrees.Select(t => t.GetText(TestContext.Current.CancellationToken).ToString()));

        // Assert
        Assert.Equal(3, runResult.GeneratedTrees.Length);
        Assert.Contains("public static class GlobalBuffer4StringViewExtensions", allGenerated, StringComparison.Ordinal);
        Assert.Contains("internal static class OuterPacket_NestedBuffer6StringViewExtensions", allGenerated, StringComparison.Ordinal);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcessGeneration_ConstrainedTypeParamsGenericEnclosingAndSafeMode_OmitsStringViewExtensionsAndCompilesCleanly()
    {
        // Arrange
        const string source = """
            using System;
            using SharpFFI.Primitives.Annotations;

            namespace SafeBufferNs;

            /// <remarks>Custom remarks.</remarks>
            [InlineBuffer(4)]
            public partial struct DisposableStructBuffer<T> where T : struct, IDisposable;

            [InlineBuffer(4)]
            public partial struct ReferenceOnlyBuffer<T> where T : class;

            public partial class GenericHolder<TOuter>
            {
                [InlineBuffer(2)]
                public partial struct EnclosedBuffer<TInner>;
            }

            public partial class PrivateContainer
            {
                [InlineBuffer(2)]
                private partial struct PrivateBuffer<T>;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new InlineBufferGenerator());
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
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesInlineBufferGeneration()
    {
        // Arrange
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

        // Act & Assert
        AssertIncrementalCaching<InlineBufferGenerator>(initialSource, updatedSource);
    }
}
