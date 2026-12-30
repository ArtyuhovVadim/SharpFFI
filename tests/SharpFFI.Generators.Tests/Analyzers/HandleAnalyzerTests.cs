using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives.Annotations;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class HandleAnalyzerTests
{
    [Fact]
    public void HandleCtorKind_NamesAndUnderlyingValues_MatchDefaultHandleCtor()
    {
        // Arrange & Act
        var expectedNames = Enum.GetNames<DefaultHandleCtor>();
        var actualNames = Enum.GetNames<HandleCtorKind>();
        var expectedValues = Enum.GetValues<DefaultHandleCtor>().Select(static x => (int)x);
        var actualValues = Enum.GetValues<HandleCtorKind>().Select(static x => (int)x);

        // Assert
        Assert.Equal(expectedNames, actualNames);
        Assert.Equal(expectedValues, actualValues);
    }

    [Fact]
    public async Task Analyzer_MissingReadOnlyModifierOnStruct_ReportsFFI0003()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<uint>]
            public partial struct MissingReadOnlyHandle;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);
        Assert.Contains("readonly", diag.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Analyzer_MissingReadOnlyModifierOnRefStruct_ReportsFFI0003()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public ref partial struct RefMissingReadOnly;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0003", diag.Id);
    }

    [Fact]
    public async Task Analyzer_MissingBothReadOnlyAndPartialModifiers_ReportsTwoFFI0003Diagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public struct MissingBothModifiers;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0003", d.Id));
    }

    [Fact]
    public async Task Analyzer_RecordStructDeclaration_ReportsFFI0002()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public readonly partial record struct BadRecordHandle;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0002", diag.Id);
        Assert.Contains("record", diag.GetMessage(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Analyzer_FileLocalStructOrEnclosingFileClass_ReportsFFI0002AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            file readonly partial struct FileLocalHandle;

            file partial class FileOuter
            {
                [Handle]
                public readonly partial struct NestedInFileHandle;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new HandleGenerator());

        // Assert
        Assert.Equal(2, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0002", d.Id));
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_NonPartialEnclosingClass_ReportsFFI0004()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static class NativeLib
            {
                [Handle<ulong>]
                public readonly partial struct BufferHandle;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        var diag = Assert.Single(diagnostics);
        Assert.Equal("FFI0004", diag.Id);
    }

    [Fact]
    public async Task Analyzer_UnsupportedUnderlyingHandleType_ReportsFFI0005AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using System;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<Int128>]
            public readonly partial struct UnsupportedBigHandle;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new HandleGenerator());

        // Assert
        Assert.Equal("FFI0005", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_DuplicateHandleAttributes_ReportsFFI0007AndGeneratorSkipsCleanly()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            [Handle<uint>]
            public readonly partial struct DoubleHandle;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new HandleGenerator());

        // Assert
        Assert.Equal("FFI0007", Assert.Single(diagnostics).Id);
        Assert.Empty(runResult.Diagnostics);
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_ConflictingGeneratorAttributesRegardlessOfOrder_ReportsOnlyFFI0007()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            [Handle]
            public readonly partial struct UnionThenHandle;

            [Handle]
            [CUnion]
            public readonly partial struct HandleThenUnion;

            [FunctionPointer]
            [Handle]
            public readonly partial struct FnPtrThenHandle;

            [Handle]
            [FunctionPointer]
            public readonly partial struct HandleThenFnPtr;
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        Assert.Equal(4, diagnostics.Length);
        Assert.All(diagnostics, static d => Assert.Equal("FFI0007", d.Id));
    }

    [Fact]
    public async Task Analyzer_MultiPartPartialDeclarationAcrossSyntaxTrees_ReportsZeroDiagnostics()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var tree1 = CSharpSyntaxTree.ParseText("""
            namespace TestNs;
            public partial struct MultiFileHandle
            {
                public bool HasValue => !IsNull;
            }
            """, cancellationToken: ct);
        var tree2 = CSharpSyntaxTree.ParseText("""
            using SharpFFI.Primitives.Annotations;
            namespace TestNs;
            [Handle]
            public readonly partial struct MultiFileHandle;
            """, cancellationToken: ct);
        var compilation = CSharpCompilation.Create(
            "MultiFileTest",
            [tree1, tree2],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        // Act
        var diagnostics = await compilation
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new HandleGenerator());
        var generatedTrees = driver.RunGenerators(compilation, ct).GetRunResult().GeneratedTrees;

        // Assert
        Assert.Empty(diagnostics);
        Assert.Single(generatedTrees);
    }

    [Fact]
    public async Task Analyzer_MultiPartNestedPartialWithOnePartMissingPartial_ReportsFFI0003AndGeneratorSkips()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Reflection.AssemblyTitle("AnalyzerProbe")]

            namespace TestNs;

            public partial class EnclosingHost
            {
                [Handle]
                public readonly partial struct SplitBrokenHandle;

                public readonly struct SplitBrokenHandle;
            }
            """;

        // Act
        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);
        var runResult = RunGenerators(source, new HandleGenerator());

        // Assert
        Assert.Contains(diagnostics, static d => d.Id == "FFI0003");
        Assert.Empty(runResult.GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_CompilationWithoutSharpFfiPrimitivesReference_ExitsCleanlyWithZeroDiagnostics()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var coreReferences = References
            .Where(static r => r.Display is null || !r.Display.EndsWith("SharpFFI.Primitives.dll", StringComparison.OrdinalIgnoreCase))
            .ToArray();
        var compilation = CSharpCompilation.Create(
            "NoSharpFfiAssembly",
            [CSharpSyntaxTree.ParseText("namespace PlainNs; public struct PlainStruct { public int X; }", cancellationToken: ct)],
            coreReferences,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        // Act
        var diagnostics = await compilation
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);

        // Assert
        Assert.Empty(diagnostics);
    }

    [Fact]
    public void AttributeRule_SyntaxAndSymbolValidation_RejectsNonStructAndForbiddenModifiers()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace RuleProbeNs;

            public partial class NotAStruct;

            [Handle]
            public readonly partial struct ReadOnlyStruct;

            [Handle]
            public partial struct NonRefStruct;
            """;
        var compilation = CreateCompilation(source);
        var treeRoot = compilation.SyntaxTrees[0].GetRoot(ct);
        var classSyntax = treeRoot.DescendantNodes().OfType<Microsoft.CodeAnalysis.CSharp.Syntax.ClassDeclarationSyntax>().Single();
        var readOnlySymbol = compilation.GetTypeByMetadataName("RuleProbeNs.ReadOnlyStruct")!;
        var nonRefSymbol = compilation.GetTypeByMetadataName("RuleProbeNs.NonRefStruct")!;

        var forbidReadOnlyRule = new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.ReadOnlyKeyword);
        var requireRefRule = new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute")
            .Require(SyntaxKind.PartialKeyword, SyntaxKind.RefKeyword);

        // Act
        var classSyntaxValid = forbidReadOnlyRule.IsSyntaxValid(classSyntax);
        var readOnlySymbolValid = forbidReadOnlyRule.IsSymbolValid(readOnlySymbol);
        var nonRefSymbolValid = requireRefRule.IsSymbolValid(nonRefSymbol);

        // Assert
        Assert.False(classSyntaxValid);
        Assert.False(readOnlySymbolValid);
        Assert.False(nonRefSymbolValid);
    }

    [Fact]
    public async Task InProcessGeneration_OutOfRangeCtorEnumValue_FallsBackToNoneWithoutErrors()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle(Ctor = (DefaultHandleCtor)99)]
            public readonly partial struct OutOfRangeCtorHandle;
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new HandleGenerator());

        // Assert
        Assert.Single(runResult.GeneratedTrees);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void InProcessGeneration_GeneratedSourceFormatting_IndentsRemarksAttributesConstructorAndMembers()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
            public readonly partial struct GlTexture;
            """;

        // Act
        var generated = Assert.Single(RunGenerators(source, new HandleGenerator()).GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString()
            .Replace("\r\n", "\n", StringComparison.Ordinal);

        // Assert
        Assert.Contains("""
            namespace TestNs;

            /// <remarks>
            /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
            /// <c>sizeof == sizeof(uint)</c>, <c>alignof == alignof(uint)</c>, single field <c>[0..sizeof(uint)): uint Value</c>.
            /// </remarks>
            [DebuggerDisplay("{ToString(),raw}")]
            [StructLayout(LayoutKind.Sequential)]
            [SkipLocalsInit]
            public readonly partial struct GlTexture :
                IEquatable<GlTexture>,
                IComparable<GlTexture>,
                IComparable,
                IComparisonOperators<GlTexture, GlTexture, bool>,
                ISpanFormattable,
                IUtf8SpanFormattable
            {
                public readonly uint Value;

                public static GlTexture Null => default;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public GlTexture(uint value) => Value = value;

                public bool IsNull
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => Value == default;
                }

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override bool Equals(object? obj) => obj is GlTexture other && Equals(other);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public override int GetHashCode() => Value.GetHashCode();

                public override string ToString() => $"GlTexture({Value})";

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public bool Equals(GlTexture other) => Value == other.Value;
            """.Replace("\r\n", "\n", StringComparison.Ordinal), generated, StringComparison.Ordinal);
    }

    [Fact]
    public void InProcessGeneration_InheritDocComment_SuppressesAutoGeneratedRemarks()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            /// <inheritdoc />
            [Handle<uint>]
            public readonly partial struct InheritedDocTexture;
            """;

        // Act
        var generated = Assert.Single(RunGenerators(source, new HandleGenerator()).GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString();

        // Assert
        Assert.DoesNotContain("<remarks>", generated, StringComparison.Ordinal);
    }

    [Fact]
    public async Task InProcessGeneration_GlobalNamespaceRefStructsAndSafeMode_CompilesWithoutSkipLocalsInit()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [Handle]
            public readonly ref partial struct RefSpanHandle;

            /// <remarks>User remarks suppress auto layout remarks.</remarks>
            [Handle<int>(Ctor = DefaultHandleCtor.Public)]
            internal readonly ref partial struct GlobalIntRefHandle;

            [Handle(Ctor = DefaultHandleCtor.Internal)]
            public readonly partial struct GlobalPointerHandle;
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: false, new HandleGenerator());
        var generatedTexts = runResult.GeneratedTrees
            .Select(t => t.GetText(TestContext.Current.CancellationToken).ToString())
            .ToArray();

        // Assert
        Assert.Equal(3, runResult.GeneratedTrees.Length);
        Assert.All(generatedTexts, static text => Assert.DoesNotContain("[SkipLocalsInit]", text, StringComparison.Ordinal));
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcessGeneration_AllPrimitivesAllCtorModesEnclosingScopesAndEscapedKeywords_CompilesWithZeroDiagnostics()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace @event.@operator
            {
                public ref partial struct @struct
                {
                    [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                    public readonly ref partial struct @class;
                }

                public partial record struct EnclosingRecordStruct
                {
                    [Handle<byte>(Ctor = DefaultHandleCtor.None)]
                    public readonly partial struct ByteHandle;

                    [Handle<sbyte>(Ctor = DefaultHandleCtor.Private)]
                    public readonly partial struct SByteHandle;
                }

                public partial record class EnclosingRecordClass
                {
                    [Handle<short>(Ctor = DefaultHandleCtor.Internal)]
                    public readonly partial struct ShortHandle;

                    [Handle<ushort>(Ctor = DefaultHandleCtor.Public)]
                    public readonly partial struct UShortHandle;
                }

                internal partial struct EnclosingStruct
                {
                    [Handle<int>(Ctor = DefaultHandleCtor.Public)]
                    public readonly partial struct IntHandle;

                    [Handle<uint>(Ctor = DefaultHandleCtor.Internal)]
                    internal readonly partial struct UIntHandle;
                }

                public partial class EnclosingClass
                {
                    [Handle<long>(Ctor = DefaultHandleCtor.Private)]
                    protected internal readonly partial struct LongHandle;

                    [Handle<ulong>(Ctor = DefaultHandleCtor.None)]
                    private readonly partial struct ULongHandle;

                    protected partial class ProtectedNested
                    {
                        [Handle<nint>(Ctor = DefaultHandleCtor.Public)]
                        protected readonly partial struct ProtectedHandle;

                        [Handle<nuint>(Ctor = DefaultHandleCtor.Private)]
                        private protected readonly partial struct PrivateProtectedHandle;
                    }
                }

                public partial interface IEnclosingInterface
                {
                    [Handle<nint>(Ctor = DefaultHandleCtor.Public)]
                    public readonly partial struct NIntHandle;

                    [Handle<nuint>(Ctor = DefaultHandleCtor.Private)]
                    public readonly partial struct NUIntHandle;
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new HandleGenerator());
        var allGenerated = string.Join("\n", runResult.GeneratedTrees.Select(t => t.GetText(TestContext.Current.CancellationToken).ToString()));

        // Assert
        Assert.Equal(13, runResult.GeneratedTrees.Length);
        Assert.Contains("namespace @event.@operator;", allGenerated, StringComparison.Ordinal);
        Assert.Contains("public ref partial struct @struct", allGenerated, StringComparison.Ordinal);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesHandleGeneration()
    {
        // Arrange
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Gl
            {
                [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                public readonly partial struct Texture;
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            internal static partial class Gl
            {
                [Handle<uint>(Ctor = DefaultHandleCtor.Public)]
                public readonly partial struct Texture;
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        // Act & Assert
        AssertIncrementalCaching<HandleGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public void HasAutoLayout_DirectTransitiveBuiltInAndPointerTypes_DetectsAutoLayoutAccurately()
    {
        // Arrange
        const string source = """
            using System;
            using System.Runtime.InteropServices;

            namespace TestNs;

            [StructLayout(LayoutKind.Auto)]
            public struct DirectAuto
            {
                public int X;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct TransitiveAuto
            {
                public DirectAuto Inner;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct TupleHolder
            {
                public (int A, int B) Pair;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct DateTimeHolder
            {
                public DateTime Timestamp;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct NullableHolder
            {
                public int? Optional;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct DateTimeOffsetHolder
            {
                public DateTimeOffset Value;
            }

            [StructLayout(LayoutKind.Sequential)]
            public unsafe struct PointerToAutoOnly
            {
                public DateTime* Ptr;
            }

            [StructLayout(LayoutKind.Sequential)]
            public struct PureSequential
            {
                public int X;
                public long Y;
            }
            """;

        // Act
        var compilation = CreateCompilation(source);

        // Assert
        Assert.True(compilation.GetTypeByMetadataName("TestNs.DirectAuto")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.TransitiveAuto")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.TupleHolder")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.DateTimeHolder")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.NullableHolder")!.HasAutoLayout());
        Assert.True(compilation.GetTypeByMetadataName("TestNs.DateTimeOffsetHolder")!.HasAutoLayout());
        Assert.False(compilation.GetTypeByMetadataName("TestNs.PointerToAutoOnly")!.HasAutoLayout());
        Assert.False(compilation.GetTypeByMetadataName("TestNs.PureSequential")!.HasAutoLayout());
    }
}
