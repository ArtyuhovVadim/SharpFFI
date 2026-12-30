using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class TaggedCUnionAnalyzerTests
{
    [Fact]
    public async Task EmptyTaggedCUnion_WithoutNestedVariants_ReportsFFI0015AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct EmptyTagged;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0015", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UnsupportedDiscriminatorType_DoubleTypeArgument_ReportsFFI0013AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion<double>]
            public readonly partial struct InvalidTagTypeUnion
            {
                public readonly partial struct A;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0013", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NegativeSizeAndInvalidPack_LayoutOptions_ReportFFI0008AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion(Size = -1, Pack = 5)]
            public readonly partial struct BadLayoutTagged
            {
                public readonly partial struct A;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0008", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ManualStructLayoutAttribute_OnTaggedUnion_ReportsFFI0008AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct ManualLayoutTagged
            {
                public readonly partial struct A;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0008", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UserDeclaredInstanceField_OnTaggedUnion_ReportsFFI0009AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public partial struct WithFieldTagged
            {
                public int BadField;
                public readonly partial struct A;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0009", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UnionVariantMissingPartialModifier_ReportsFFI0003AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct MissingPartialVariantUnion
            {
                [UnionVariant]
                public readonly struct MissingPartial;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0003", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ManagedVariantField_DirectAndNestedStringInsideVariant_ReportsFFI0011AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            public struct NestedManagedHolder
            {
                public string Label;
            }

            [TaggedCUnion]
            public readonly partial struct ManagedVariantUnion
            {
                public readonly partial struct ManagedVariant
                {
                    public readonly string Text;
                }

                public readonly partial struct NestedManagedVariant
                {
                    public readonly NestedManagedHolder Inner;
                }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0011", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task GenericVariantAndNestedInGenericOuter_ReportFFI0006AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct GenericVariantUnion
            {
                public readonly partial struct GenericVariant<T>;
            }

            public partial class GenericOuter<T>
            {
                [TaggedCUnion]
                public readonly partial struct NestedInGenericTagged
                {
                    public readonly partial struct A;
                }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0006", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task RefStructVariant_ReportsFFI0002AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct RefVariantUnion
            {
                public readonly ref partial struct RefVariant;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0002", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ExternalEnumTags_UnknownNameDuplicateReservedZeroIncompatibleNullAndOutOfRange_ReportFFI0014AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            public enum ExternalTag : byte
            {
                Zero = 0,
                First = 1,
                Second = 2
            }

            [TaggedCUnion<ExternalTag>]
            public readonly partial struct BadExternalTags
            {
                public readonly partial struct UnknownName;

                [UnionVariant(ExternalTag.First)]
                public readonly partial struct One;

                [UnionVariant(ExternalTag.First)]
                public readonly partial struct DuplicateOne;

                public readonly partial struct Zero;

                public readonly partial struct None;

                [UnionVariant(null!)]
                public readonly partial struct NullTagVariant;

                [UnionVariant("bad_tag")]
                public readonly partial struct WrongTypeTagVariant;

                [UnionVariant(999)]
                public readonly partial struct OutOfRangeTagVariant;

                [UnionVariant(0)]
                public readonly partial struct ExplicitZeroTagVariant;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(8, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0014", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task GeneratedIntegerTags_ExplicitZeroOutOfRangeAndAutoIncrementOverflow_ReportFFI0014AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion<byte>(HasNone = true)]
            public readonly partial struct BadGeneratedByteTags
            {
                [UnionVariant(0)]
                public readonly partial struct ExplicitZero;

                [UnionVariant(300)]
                public readonly partial struct OutOfRangeByte;

                [UnionVariant(byte.MaxValue)]
                public readonly partial struct AtMaxByte;

                public readonly partial struct OverflowAfterMaxByte;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(3, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0014", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task OverlayVariant_MismatchedLeadingField_ReportsFFI0016AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            public enum ExternalTag : byte
            {
                First = 1
            }

            [TaggedCUnion<ExternalTag>(Layout = TaggedCUnionLayout.Overlay)]
            public readonly partial struct BadOverlayPrefix
            {
                public readonly partial struct First
                {
                    public readonly int WrongFirstField;
                }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0016", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task AutoLayoutVariant_ValueTupleField_ReportsFFI0008AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct AutoLayoutVariantTagged
            {
                public readonly partial struct TupleHolder
                {
                    public readonly (int X, int Y) Pair;
                }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0008", Assert.Single(diagnostics).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task SafeCompilation_PreviewLanguageVersionWithoutAllowUnsafe_GatesNativeUnionByTargetRuntime()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace SafeTaggedNs;

            [TaggedCUnion]
            public readonly partial struct Packet
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Id, ulong Payload);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var previewParse = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);
        var safeCompilation = CSharpCompilation.Create(
            assemblyName: "SafePreviewTest",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, previewParse, cancellationToken: ct)],
            references: References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: false,
                nullableContextOptions: NullableContextOptions.Enable));
        GeneratorDriver safeDriver = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: previewParse);

        // Act
        safeDriver = safeDriver.RunGeneratorsAndUpdateCompilation(safeCompilation, out var updatedSafe, out var genDiags, ct);
        var safeGeneratedText = Assert.Single(safeDriver.GetRunResult().GeneratedTrees).GetText(ct).ToString();

        // Assert
        Assert.Empty(genDiags);
        Assert.Empty(updatedSafe.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
#if NET11_0_OR_GREATER
        Assert.Contains("System.Runtime.CompilerServices.Union", safeGeneratedText);
        Assert.Contains("System.Runtime.CompilerServices.IUnion", safeGeneratedText);
#else
        Assert.DoesNotContain("System.Runtime.CompilerServices.Union", safeGeneratedText);
        Assert.DoesNotContain("System.Runtime.CompilerServices.IUnion", safeGeneratedText);
#endif
        await AssertZeroAnalyzerDiagnosticsAsync(updatedSafe);
    }

    [Fact]
    public void LanguageVersionGating_ExplicitCSharp14_DoesNotEmitUnionAttributeOrIUnion()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace SafeTaggedNs;

            [TaggedCUnion]
            public readonly partial struct Packet
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Id, ulong Payload);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var csharp14Parse = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp14);
        var csharp14Compilation = CSharpCompilation.Create(
            assemblyName: "CSharp14Test",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, csharp14Parse, cancellationToken: ct)],
            references: References,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: false,
                nullableContextOptions: NullableContextOptions.Enable));
        GeneratorDriver driver14 = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: csharp14Parse);

        // Act
        driver14 = driver14.RunGeneratorsAndUpdateCompilation(csharp14Compilation, out var updated14, out var genDiags14, ct);
        var generated14Text = Assert.Single(driver14.GetRunResult().GeneratedTrees).GetText(ct).ToString();

        // Assert
        Assert.Empty(genDiags14);
        Assert.Empty(updated14.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
        Assert.DoesNotContain("System.Runtime.CompilerServices.Union", generated14Text);
        Assert.DoesNotContain("System.Runtime.CompilerServices.IUnion", generated14Text);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesTaggedCUnionGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct Message
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Value);
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct Message
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Value);
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        // Act & Assert
        AssertIncrementalCaching<TaggedCUnionGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public async Task InProcess_OverlayFormsWithExplicitZeroOffsetNestedHeadersAndPrimitiveTags_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TaggedCUnionInProcessNs;

            [TaggedCUnion(Layout = TaggedCUnionLayout.Overlay, Size = 32, Pack = 4)]
            public partial struct MyOverlayUnion
            {
                public struct PrefixHeader
                {
                    public VariantType Type;
                    public byte Flags;
                }

                public readonly partial struct RegularFieldVariant
                {
                    public readonly VariantType Type;
                    public readonly int Value;
                }

                public readonly partial record struct PositionalRecordVariant(VariantType Type, int X);

                public partial struct AutoPropertyVariant
                {
                    public VariantType Type { get; init; }
                    public int Y { get; init; }
                }

                internal readonly partial struct QualifiedTagVariant
                {
                    public readonly MyOverlayUnion.VariantType Type;
                    public readonly float Weight;
                }

                [StructLayout(LayoutKind.Explicit)]
                public readonly partial struct ExplicitZeroOffsetVariant
                {
                    [FieldOffset(4)]
                    public readonly int Payload;

                    [FieldOffset(0)]
                    public readonly VariantType Type;
                }

                public readonly partial struct NestedPrefixVariant
                {
                    public readonly PrefixHeader Header;
                    public readonly int Extra;
                }

                [StructLayout(LayoutKind.Explicit)]
                private readonly partial struct ExplicitNestedPrefixVariant
                {
                    [FieldOffset(8)]
                    public readonly int Tail;

                    [FieldOffset(0)]
                    public readonly PrefixHeader Header;
                }

                internal readonly partial struct UnderlyingPrimitiveTagVariant
                {
                    public readonly byte RawTag;
                    public readonly int Code;
                }

                public readonly partial struct EmptyPublicOverlay;

                private readonly partial struct EmptyPrivateOverlay;
            }
            """;

        // Act
        var preAnalyzerDiags = await GetAnalyzerDiagnosticsAsync(source);
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new TaggedCUnionGenerator());

        // Assert
        Assert.Empty(preAnalyzerDiags);
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_AllEmptyOverlayAndAdjacentUnionsWithMixedVisibility_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TaggedCUnionInProcessNs;

            [TaggedCUnion(Layout = TaggedCUnionLayout.Overlay)]
            public readonly partial struct AllEmptyOverlayUnion
            {
                public readonly partial struct FirstEmpty;
                internal readonly partial struct SecondEmpty;
                private readonly partial struct ThirdEmpty;
            }

            [TaggedCUnion]
            public partial struct AllEmptyAdjacentUnion
            {
                public readonly partial struct Ping;
                internal readonly partial struct Pong;
                private readonly partial struct Done;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new TaggedCUnionGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_ExternalSignedAndZeroTagsWithNegativeAndPackOptions_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TaggedCUnionInProcessNs;

            public enum ExternalSignedTag : sbyte
            {
                MatchedByName = 1,
                KnownNegative = -5
            }

            public enum ExternalZeroTag : byte
            {
                ZeroMember = 0,
                Alpha = 1
            }

            [TaggedCUnion<ExternalSignedTag>(Size = 16, HasNone = true)]
            public partial struct ExternalSignedTagUnion
            {
                public readonly partial struct MatchedByName
                {
                    public readonly int Number;
                }

                [UnionVariant(ExternalSignedTag.KnownNegative)]
                internal readonly partial struct KnownNegativeVariant
                {
                    public readonly short Code;
                }

                [UnionVariant((sbyte)-2)]
                public readonly partial struct UnmatchedNegativeVariant
                {
                    public readonly int Data;
                }

                [UnionVariant((sbyte)3)]
                private readonly partial struct UnmatchedPositiveEmptyVariant;
            }

            [TaggedCUnion<ExternalZeroTag>(Pack = 2, HasNone = true)]
            public readonly partial struct PackOnlyExternalZeroUnion
            {
                public readonly partial struct Alpha
                {
                    public readonly int Count;
                }
            }
            """;

        // Act
        var preAnalyzerDiags = await GetAnalyzerDiagnosticsAsync(source);
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new TaggedCUnionGenerator());

        // Assert
        Assert.Empty(preAnalyzerDiags);
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_HasNoneFalseWithZeroMappedAndExplicitNonZeroTags_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TaggedCUnionInProcessNs;

            [TaggedCUnion<ushort>(Pack = 8, HasNone = false, TypeFieldName = "Kind", EnumName = "TagKind")]
            public readonly partial struct NoNoneZeroMappedUnion
            {
                public readonly partial struct ZeroFirstEmpty;
                internal readonly partial record struct SecondRecord(int Amount);
                private readonly partial struct PrivateThirdEmpty;
            }

            [TaggedCUnion<int>(Size = 24, Pack = 4, HasNone = false)]
            public partial struct NoNoneExplicitNonZeroUnion
            {
                [UnionVariant(10)]
                public readonly partial struct ExplicitTen
                {
                    public readonly long Timestamp;
                }

                public readonly partial struct AutoElevenEmpty;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new TaggedCUnionGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void InProcess_CSharp15PreviewWithUnionPolyfill_EmitsUnionAttributeAndIUnionValueProperty()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var previewOptions = new CSharpParseOptions(LanguageVersion.Preview);
        const string csharp15UnionSource = """
            using SharpFFI.Primitives.Annotations;

            namespace CSharp15UnionProbeNs;

            [TaggedCUnion]
            public readonly partial struct NativeUnionCandidate
            {
                public readonly partial struct EmptyCase;
                public readonly partial record struct ValueCase(int X);
            }
            """;

        var baseComp = CreateCompilation(csharp15UnionSource);
        var trees = new List<SyntaxTree>
        {
            CSharpSyntaxTree.ParseText(csharp15UnionSource, previewOptions, cancellationToken: ct)
        };

        if (baseComp.GetTypeByMetadataName("System.Runtime.CompilerServices.UnionAttribute") is null)
        {
            const string unionPolyfill = """
                using System;

                namespace System.Runtime.CompilerServices;

                [AttributeUsage(AttributeTargets.Struct | AttributeTargets.Class)]
                public sealed class UnionAttribute : Attribute;

                public interface IUnion
                {
                    object? Value { get; }
                }
                """;
            trees.Add(CSharpSyntaxTree.ParseText(unionPolyfill, previewOptions, cancellationToken: ct));
        }

        var previewComp = CSharpCompilation.Create(
            "CSharp15UnionProbeAssembly",
            trees,
            References,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: true,
                nullableContextOptions: NullableContextOptions.Enable));
        GeneratorDriver previewDriver = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: previewOptions);

        // Act
        previewDriver = previewDriver.RunGeneratorsAndUpdateCompilation(previewComp, out var updatedPreviewComp, out _, ct);
        var generatedText = Assert.Single(previewDriver.GetRunResult().GeneratedTrees).GetText(ct).ToString();

        // Assert
        Assert.Empty(updatedPreviewComp.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
        Assert.Contains("System.Runtime.CompilerServices.Union", generatedText);
        Assert.Contains("System.Runtime.CompilerServices.IUnion", generatedText);
    }
}
