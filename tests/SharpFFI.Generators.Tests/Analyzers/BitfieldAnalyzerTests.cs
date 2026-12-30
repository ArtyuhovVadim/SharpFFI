using SharpFFI.Generators.Core;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class BitfieldAnalyzerTests
{
    [Theory]
    [InlineData("public", 0)]
    [InlineData("internal", 1)]
    [InlineData("protected internal", 2)]
    [InlineData("protected", 3)]
    [InlineData("private protected", 4)]
    [InlineData("private", 5)]
    public void GetVisibilitySortOrder_AllAccessibilities_ReturnsExpectedRank(string visibility, int expectedOrder)
    {
        // Arrange & Act
        var actualOrder = SymbolExtensions.GetVisibilitySortOrder(visibility);

        // Assert
        Assert.Equal(expectedOrder, actualOrder);
    }

    [Theory]
    [InlineData("int")]
    [InlineData("nuint")]
    public async Task Analyzer_InvalidStorageType_ReportsFFI0017AndGeneratorSkips(string storageType)
    {
        // Arrange
        var source = $$"""
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<{{storageType}}>]
            public partial struct InvalidStorageBitfield
            {
                [Bits(1)]
                public partial bool Flag { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal("FFI0017", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_ExplicitStructLayoutAndManualField_ReportFFI0018AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            [StructLayout(LayoutKind.Sequential)]
            public partial struct ManualLayoutAndFieldBitfield
            {
                [Bits(1)]
                public partial bool Flag { get; set; }

                public int ComputedReadOnly => 42;

                public uint ManualField;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0018", d.Id));
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_BitfieldWithNoBitsProperties_ReportsFFI0019AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct EmptyBitfield;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal("FFI0019", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_InvalidBitfieldPropertyDeclarations_ReportFFI0020AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct BadMembersBitfield
            {
                [Bits(1)]
                public partial string BadType { get; set; }

                [Bits(1)]
                public partial ref int RefProp { get; }

                [Bits(1)]
                public partial int NoGetter { set; }

                [Bits(1)]
                public partial bool RawValue { get; set; }

                [Bits(1)]
                public bool NotPartial { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal(5, diagnostics.Count(static d => d.Id == "FFI0020"));
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_MutableSetterInsideReadOnlyBitfield_ReportsFFI0020AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public readonly partial struct ReadOnlyWithMutableSetBitfield
            {
                [Bits(4)]
                public partial byte BadMutableProp { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal("FFI0020", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_InvalidWidthsAndOffsets_ReportFFI0021AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<byte>]
            public partial struct BadRangesBitfield
            {
                [Bits(0)]
                public partial byte ZeroWidth { get; set; }

                [Bits(2)]
                public partial bool WideBool { get; set; }

                [Bits(10)]
                public partial byte TooWideForByteProp { get; set; }

                [Bits(1, Offset = -2)]
                public partial bool NegativeOffset { get; set; }

                [Bits(4, Offset = 6)]
                public partial byte ExceedsStorage { get; set; }

                [Bits(4, Offset = int.MaxValue)]
                public partial byte OverflowOffset { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal(6, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0021", d.Id));
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_OverlappingRangesWithoutAllowOverlapping_ReportsFFI0022AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct OverlappingBitfield
            {
                [Bits(8, Offset = 0)]
                public partial byte First { get; set; }

                [Bits(4, Offset = 4)]
                public partial byte Second { get; set; }
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new BitfieldGenerator());

        // Assert
        Assert.Equal("FFI0022", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task InProcessGeneration_SafeCompilationWithAllowUnsafeFalse_CompilesWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace SafeBitfieldNs;

            [Bitfield<uint>]
            public readonly partial struct PacketHeader
            {
                [Bits(3)]
                public partial byte Version { get; init; }

                [Bits]
                public partial bool Compressed { get; init; }

                [Bits(12)]
                public partial short SequenceDelta { get; init; }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new BitfieldGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcessGeneration_AllStorageTypesOverlappingSignedUnsignedEnumsAndCustomIsZero_CompilesWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace BitfieldInProcessNs;

            public enum NegativeSByteMode : sbyte
            {
                NegTwo = -2,
                Zero = 0,
                PosOne = 1
            }

            public enum NonNegativeIntMode : int
            {
                Idle = 0,
                Active = 3
            }

            public enum UnsignedByteMode : byte
            {
                Off = 0,
                Full = 255
            }

            public static class GenericEnumContainer<T>
            {
                public enum NestedFlag : byte
                {
                    Clear = 0,
                    Set = 1
                }
            }

            [Bitfield<byte>(AllowOverlapping = false)]
            public partial struct SequentialByteBitfield
            {
                [Bits(1)]
                public partial bool Enabled { get; set; }

                [Bits(3)]
                internal partial NegativeSByteMode SignedEnumMode { get; set; }

                [Bits(4, Offset = 4)]
                private partial sbyte HighSignedNibble { get; set; }
            }

            [Bitfield<byte>(AllowOverlapping = true)]
            public partial struct OverlappingByteBitfield
            {
                [Bits(8, Offset = 0)]
                public partial byte FullRawByte { get; set; }

                [Bits(8, Offset = 0)]
                public partial UnsignedByteMode FullByteEnum { get; set; }

                [Bits(1, Offset = 0)]
                public partial GenericEnumContainer<int>.NestedFlag GenericNestedEnum { get; set; }

                [Bits(4, Offset = 4)]
                public partial byte HighUnsignedNibble { get; private set; }

                public readonly bool IsZero => RawValue == 0;
            }

            [Bitfield<ushort>(AllowOverlapping = true)]
            public readonly partial struct ReadOnlyUShortBitfield
            {
                [Bits(16, Offset = 0)]
                public partial ushort FullWord { get; init; }

                [Bits(8, Offset = 0)]
                internal partial byte LowByteGetOnly { get; }

                [Bits(8, Offset = 8)]
                private partial short HighSignedByte { get; init; }
            }

            [Bitfield<uint>(AllowOverlapping = true)]
            public partial struct OverlappingUIntBitfield
            {
                [Bits(32, Offset = 0)]
                public partial uint FullUInt { get; set; }

                [Bits(32, Offset = 0)]
                public partial int FullSignedInt { get; set; }

                [Bits(16, Offset = 16)]
                public partial short HighSigned16 { get; set; }

                [Bits(16, Offset = 16)]
                internal partial uint HighUnsigned16 { readonly get; set; }

                [Bits(4, Offset = 0)]
                public readonly partial NonNegativeIntMode ReadOnlyMode { get; }
            }

            [Bitfield<ulong>(AllowOverlapping = true)]
            public partial struct OverlappingULongBitfield
            {
                [Bits(64, Offset = 0)]
                public partial ulong FullULong { get; set; }

                [Bits(64, Offset = 0)]
                public partial long FullSignedLong { get; set; }

                [Bits(1, Offset = 0)]
                public partial bool Flag64 { get; set; }

                [Bits(31, Offset = 1)]
                internal partial int MidSigned31 { get; set; }

                [Bits(32, Offset = 32)]
                private partial ulong HighUnsigned32 { get; set; }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new BitfieldGenerator());

        // Assert
        Assert.Equal(5, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void InProcessGeneration_MixedPropertyVisibilities_EmitsMembersOrderedByVisibilityScale()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace BitfieldVisibilityOrderNs;

            [Bitfield<uint>]
            public partial struct VisibilitySortProbeBitfield
            {
                [Bits(1)]
                private partial bool PrivProp { get; set; }

                [Bits(1)]
                protected internal partial bool ProtIntProp { get; set; }

                [Bits(1)]
                internal partial bool IntProp { get; set; }

                [Bits(1)]
                public partial bool PubProp { get; set; }
            }
            """;

        // Act
        var generatedText = Assert.Single(RunGenerators(source, new BitfieldGenerator()).GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString();
        var pubIndex = generatedText.IndexOf("public partial bool PubProp", StringComparison.Ordinal);
        var intIndex = generatedText.IndexOf("internal partial bool IntProp", StringComparison.Ordinal);
        var protIntIndex = generatedText.IndexOf("protected internal partial bool ProtIntProp", StringComparison.Ordinal);
        var privIndex = generatedText.IndexOf("private partial bool PrivProp", StringComparison.Ordinal);

        // Assert
        Assert.True(pubIndex >= 0);
        Assert.True(pubIndex < intIndex);
        Assert.True(intIndex < protIntIndex);
        Assert.True(protIntIndex < privIndex);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesBitfieldGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct Flags
            {
                [Bits(1)]
                public partial bool Enabled { get; set; }

                [Bits(7)]
                public partial byte Level { get; set; }
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct Flags
            {
                [Bits(1)]
                public partial bool Enabled { get; set; }

                [Bits(7)]
                public partial byte Level { get; set; }
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        // Act & Assert
        AssertIncrementalCaching<BitfieldGenerator>(initialSource, updatedSource);
    }
}
