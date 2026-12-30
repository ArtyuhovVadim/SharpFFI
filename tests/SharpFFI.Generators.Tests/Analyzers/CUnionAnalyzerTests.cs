using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class CUnionAnalyzerTests
{
    [Fact]
    public async Task EmptyUnion_WithoutPartialProperties_ReportsFFI0010AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct EmptyUnion;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0010", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NegativeSize_LayoutOption_ReportsFFI0008AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion(Size = -4)]
            public partial struct NegativeSizeUnion
            {
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0008", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NonPowerOfTwoPack_LayoutOption_ReportsFFI0008AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion(Pack = 3)]
            public partial struct InvalidPackUnion
            {
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0008", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ManualStructLayoutAttribute_OnUnionStruct_ReportsFFI0008AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            [StructLayout(LayoutKind.Sequential)]
            public partial struct ManualStructLayoutUnion
            {
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0008", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UserInstanceFieldAndAutoProperty_InUnionStruct_ReportFFI0009AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct WithFieldsUnion
            {
                public int RawField;
                public int AutoProp { get; set; }
                public partial int ValidProp { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0009", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NonUnmanagedMembers_ReferenceAndManagedStruct_ReportFFI0011AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            public struct ManagedStruct
            {
                public string Text;
            }

            [CUnion]
            public partial struct NonUnmanagedUnion
            {
                public partial string ManagedRef { get; set; }
                public partial ManagedStruct NestedManaged { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0011", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task WriteOnlyPartialProperty_MissingGetter_ReportsFFI0012AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct WriteOnlyUnion
            {
                public partial int WriteOnly { set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0012", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task RefStructModifier_OnUnionStruct_ReportsFFI0002AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public ref partial struct RefUnion
            {
                public partial int Value { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0002", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task GenericUnionAndNestedInsideGenericOuter_ReportFFI0006AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct GenericUnion<T> where T : unmanaged
            {
                public partial T Value { get; set; }
            }

            public partial class GenericOuter<T>
            {
                [CUnion]
                public partial struct NestedInsideGenericUnion
                {
                    public partial int Value { get; set; }
                }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0006", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task AutoLayoutMembers_ValueTupleAndExplicitAutoStruct_ReportFFI0008AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [StructLayout(LayoutKind.Auto)]
            public struct AutoLayoutPayload
            {
                public int X;
            }

            [CUnion]
            public partial struct AutoLayoutMemberUnion
            {
                public partial (int A, int B) TupleMember { get; set; }
                public partial AutoLayoutPayload ExplicitAutoMember { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0008", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ReadOnlyUnion_MutableSetAndMutableRefProperties_ReportFFI0008AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public readonly partial struct ReadOnlyInvalidAccessorsUnion
            {
                public partial int MutableSetter { get; set; }
                public partial ref int MutableRef { get; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new CUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0008", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task PointerMember_WithoutAllowUnsafeBlocks_ReportsFFI0023AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public unsafe partial struct PointerWithoutAllowUnsafeUnion
            {
                public partial void* Ptr { get; set; }
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var safeCompilation = CreateCompilation(source, allowUnsafe: false);

        // Act
        var diagnostics = await safeCompilation
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        GeneratorDriver safeDriver = CSharpGeneratorDriver.Create(new CUnionGenerator());
        safeDriver = safeDriver.RunGenerators(safeCompilation, ct);

        // Assert
        Assert.Contains(diagnostics, static d => d.Id == "FFI0023");
        Assert.Empty(safeDriver.GetRunResult().GeneratedTrees);
    }

    [Fact]
    public async Task SafeCompilation_NonPointerUnionsWithoutAllowUnsafe_CompilesWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Collections;

            namespace SafeTestNs;

            [CUnion]
            public partial struct SafeIpUnion
            {
                public partial uint V4 { readonly get; set; }
                public partial InlineBuffer16<byte> V6 { get; set; }
                public partial ref ulong Low64 { get; }
            }

            [CUnion(Size = 24)]
            public readonly partial struct SafeReadOnlyUnion
            {
                public partial int IntValue { get; init; }
                public partial double DoubleValue { get; }
                public partial ref readonly long LongRef { get; }
            }

            public static class SafeUsage
            {
                public static uint Exercise()
                {
                    SafeIpUnion.FromV4(0x7F00_0001u, out var ip);
                    SafeReadOnlyUnion.FromIntValue(42, out var ro);
                    return ip.V4 + (uint)ro.IntValue;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new CUnionGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesCUnionGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct PacketHeader
            {
                public partial uint Raw { get; set; }
                public partial float FloatValue { get; set; }
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct PacketHeader
            {
                public partial uint Raw { get; set; }
                public partial float FloatValue { get; set; }
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        // Act & Assert
        AssertIncrementalCaching<CUnionGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public async Task InProcess_SizeOnlyWithCustomIsZeroPrivateNonUtf8AndScopedAccessors_GeneratesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace CUnionInProcessNs;

            public struct NonUtf8Pair
            {
                public int First;
                public int Second;
            }

            [CUnion(Size = 16)]
            public partial struct SizeOnlyUnion
            {
                public partial int PublicWithPrivateSet { get; private set; }
                internal partial double InternalDouble { get; set; }
                private partial NonUtf8Pair PrivateNonUtf8 { get; set; }

                public readonly bool IsZero => AsReadOnlyBytes().IsEmpty;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new CUnionGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_PackOnlyWithRefReadOnlyPropertyAndGetterReadOnly_GeneratesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace CUnionInProcessNs;

            [CUnion(Pack = 4)]
            public partial struct PackOnlyRefUnion
            {
                public partial ref int MutableRef { get; }
                public partial ref readonly long ConstRef { get; }
                public readonly partial int ReadOnlyProp { get; }
                public partial int GetterReadOnlyProp { readonly get; internal set; }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new CUnionGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_SizeAndPackReadOnlyPointerAndFunctionPointerUnion_GeneratesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace CUnionInProcessNs;

            [CUnion(Size = 32, Pack = 8)]
            public readonly unsafe partial struct SizeAndPackReadOnlyPointerUnion
            {
                public partial int* RawIntPtr { get; }
                public partial delegate* unmanaged<int, int> RawFnPtr { get; }
                public partial ref readonly double ConstDoubleRef { get; }
                internal partial long InternalInitLong { get; init; }
                private partial ulong PrivateBits { get; }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new CUnionGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_DefaultMutablePointerUnionWithInternalGetter_GeneratesCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace CUnionInProcessNs;

            [CUnion]
            public unsafe partial struct DefaultMutablePointerUnion
            {
                public partial byte* BytePointer { internal get; set; }
                public partial uint Code { get; set; }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new CUnionGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }
}
