using System.Collections;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public sealed class GeneratorsInProcessCoverageTests
{
    private static (CSharpCompilation UpdatedCompilation, GeneratorDriverRunResult RunResult) RunInProcessAndAssertZeroErrors(
        string source,
        bool allowUnsafe,
        params IIncrementalGenerator[] generators)
    {
        var ct = TestContext.Current.CancellationToken;
        var compilation = CreateCompilation(source, allowUnsafe);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(generators);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var generatorDiagnostics, ct);

        Assert.Empty(generatorDiagnostics.Where(static d => d.Severity == DiagnosticSeverity.Error));

        var runResult = driver.GetRunResult();
        Assert.NotEmpty(runResult.GeneratedTrees);

        var errors = updatedCompilation
            .GetDiagnostics(ct)
            .Where(static d => d.Severity == DiagnosticSeverity.Error)
            .ToArray();
        Assert.Empty(errors);

        return ((CSharpCompilation)updatedCompilation, runResult);
    }

    private static async Task AssertZeroAnalyzerDiagnosticsAsync(Compilation compilation)
    {
        var ct = TestContext.Current.CancellationToken;
        var diagnostics = await compilation
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Empty(diagnostics);
    }

    private static List<int> CollectFromNonGenericEnumerable(IEnumerable enumerable)
    {
        var items = new List<int>();
        var enumerator = enumerable.GetEnumerator();
        while (enumerator.MoveNext())
        {
            items.Add((int)enumerator.Current!);
        }

        return items;
    }

    [Fact]
    public void EquatableArray_And_IntegerTypeInfo_CoverAllEqualityParsingFormattingAndOverflowBranches()
    {
        EquatableArray<int> defaultArr = default;
        var ctorFromDefault = new EquatableArray<int>(default);
        var emptyArr = EquatableArray<int>.Empty;
        var arr12A = new EquatableArray<int>([1, 2]);
        var arr12B = new EquatableArray<int>([1, 2]);
        var arr13 = new EquatableArray<int>([1, 3]);
        var arr123 = new EquatableArray<int>([1, 2, 3]);

        Assert.Equal(0, defaultArr.Length);
        Assert.True(defaultArr.IsEmpty);
        Assert.True(emptyArr.IsEmpty);
        Assert.True(ctorFromDefault.IsEmpty);
        Assert.Empty(defaultArr.AsImmutableArray());
        Assert.Equal(2, arr12A.Length);
        Assert.False(arr12A.IsEmpty);
        Assert.Equal(1, arr12A[0]);
        Assert.Equal(2, arr12A[1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = defaultArr[0]);

        Assert.True(defaultArr.Equals(emptyArr));
        Assert.True(emptyArr.Equals(ctorFromDefault));
        Assert.True(arr12A.Equals(arr12B));
        Assert.False(arr12A.Equals(arr13));
        Assert.False(arr12A.Equals(arr123));
        Assert.False(arr12A.Equals(defaultArr));

        Assert.True(arr12A.Equals((object)arr12B));
        Assert.False(arr12A.Equals((object)arr13));
        Assert.False(arr12A.Equals("wrong"));
        Assert.False(arr12A.Equals(null));

        Assert.Equal(0, defaultArr.GetHashCode());
        Assert.Equal(0, emptyArr.GetHashCode());
        Assert.Equal(arr12A.GetHashCode(), arr12B.GetHashCode());
        Assert.NotEqual(0, arr12A.GetHashCode());
        Assert.NotEqual(arr12A.GetHashCode(), arr13.GetHashCode());

        var eqDefaultEmpty = defaultArr == emptyArr;
        var neqDefaultEmpty = defaultArr != emptyArr;
        var eq12 = arr12A == arr12B;
        var neq12 = arr12A != arr12B;
        var eq13 = arr12A == arr13;
        var neq13 = arr12A != arr13;
        var eq123 = arr12A == arr123;
        var neq123 = arr12A != arr123;
        Assert.True(eqDefaultEmpty);
        Assert.False(neqDefaultEmpty);
        Assert.True(eq12);
        Assert.False(neq12);
        Assert.False(eq13);
        Assert.True(neq13);
        Assert.False(eq123);
        Assert.True(neq123);

        var structEnumerated = new List<int>();
        foreach (var item in arr12A)
        {
            structEnumerated.Add(item);
        }

        Assert.Equal([1, 2], structEnumerated);
        Assert.Equal([1, 2], [.. (IEnumerable<int>)arr12A]);
        Assert.Equal([1, 2], CollectFromNonGenericEnumerable(arr12A));
        Assert.Empty(CollectFromNonGenericEnumerable(defaultArr));

        Assert.Equal(0, SymbolExtensions.GetVisibilitySortOrder("public"));
        Assert.Equal(1, SymbolExtensions.GetVisibilitySortOrder("internal"));
        Assert.Equal(2, SymbolExtensions.GetVisibilitySortOrder("protected internal"));
        Assert.Equal(3, SymbolExtensions.GetVisibilitySortOrder("protected"));
        Assert.Equal(4, SymbolExtensions.GetVisibilitySortOrder("private protected"));
        Assert.Equal(5, SymbolExtensions.GetVisibilitySortOrder("private"));

        var compilation = CreateCompilation(string.Empty);
        Assert.False(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_IntPtr), out _));
        Assert.False(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_Double), out _));
        Assert.False(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_String), out _));

        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_Byte), out var byteInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_SByte), out var sbyteInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_Int16), out var shortInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_UInt16), out var ushortInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_Int32), out var intInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_UInt32), out var uintInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_Int64), out var longInfo));
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(SpecialType.System_UInt64), out var ulongInfo));

        Assert.True(byteInfo.TryParse((byte)0, out var bZero));
        Assert.Equal(0UL, bZero);
        Assert.True(byteInfo.TryParse(byte.MaxValue, out var bMax));
        Assert.Equal(255UL, bMax);
        Assert.True(byteInfo.TryParse(255UL, out _));
        Assert.False(byteInfo.TryParse(-1, out _));
        Assert.False(byteInfo.TryParse(256, out _));
        Assert.False(byteInfo.TryParse(256UL, out _));
        Assert.False(byteInfo.TryParse("bad", out _));
        Assert.False(byteInfo.TryParse(null, out _));
        Assert.False(byteInfo.IsNegative(bMax));
        Assert.Equal("255", byteInfo.Format(bMax));
        Assert.True(byteInfo.TryIncrement(254UL, out var bNext));
        Assert.Equal(255UL, bNext);
        Assert.False(byteInfo.TryIncrement(byte.MaxValue, out var bOverflow));
        Assert.Equal(0UL, bOverflow);

        Assert.True(sbyteInfo.TryParse(sbyte.MinValue, out var sbMin));
        Assert.True(sbyteInfo.IsNegative(sbMin));
        Assert.Equal("-128", sbyteInfo.Format(sbMin));
        Assert.True(sbyteInfo.TryParse(sbyte.MaxValue, out var sbMax));
        Assert.False(sbyteInfo.IsNegative(sbMax));
        Assert.Equal("127", sbyteInfo.Format(sbMax));
        Assert.False(sbyteInfo.TryParse(-129, out _));
        Assert.False(sbyteInfo.TryParse(128, out _));
        Assert.False(sbyteInfo.TryParse(200UL, out _));
        Assert.True(sbyteInfo.TryIncrement(unchecked((ulong)-1L), out var sbZero));
        Assert.Equal(0UL, sbZero);
        Assert.False(sbyteInfo.TryIncrement((ulong)sbyte.MaxValue, out var sbOverflow));
        Assert.Equal(0UL, sbOverflow);

        Assert.True(shortInfo.TryParse(short.MinValue, out var shMin));
        Assert.True(shortInfo.IsNegative(shMin));
        Assert.Equal("-32768", shortInfo.Format(shMin));
        Assert.True(shortInfo.TryParse(short.MaxValue, out var shMax));
        Assert.False(shortInfo.TryIncrement(shMax, out _));
        Assert.False(shortInfo.TryParse(short.MinValue - 1, out _));
        Assert.False(shortInfo.TryParse(short.MaxValue + 1, out _));

        Assert.True(ushortInfo.TryParse(ushort.MaxValue, out var ushMax));
        Assert.False(ushortInfo.IsNegative(ushMax));
        Assert.Equal("65535", ushortInfo.Format(ushMax));
        Assert.False(ushortInfo.TryIncrement(ushMax, out _));
        Assert.False(ushortInfo.TryParse(-1, out _));
        Assert.False(ushortInfo.TryParse(ushort.MaxValue + 1, out _));

        Assert.True(intInfo.TryParse(int.MinValue, out var iMin));
        Assert.True(intInfo.IsNegative(iMin));
        Assert.Equal("-2147483648", intInfo.Format(iMin));
        Assert.True(intInfo.TryParse(int.MaxValue, out var iMax));
        Assert.False(intInfo.TryIncrement(iMax, out _));
        Assert.False(intInfo.TryParse((long)int.MinValue - 1L, out _));
        Assert.False(intInfo.TryParse((long)int.MaxValue + 1L, out _));

        Assert.True(uintInfo.TryParse(uint.MaxValue, out var uiMax));
        Assert.False(uintInfo.IsNegative(uiMax));
        Assert.Equal("4294967295", uintInfo.Format(uiMax));
        Assert.False(uintInfo.TryIncrement(uiMax, out _));
        Assert.False(uintInfo.TryParse(-1L, out _));
        Assert.False(uintInfo.TryParse((ulong)uint.MaxValue + 1UL, out _));

        Assert.True(longInfo.TryParse(long.MinValue, out var lMin));
        Assert.True(longInfo.IsNegative(lMin));
        Assert.Equal("-9223372036854775808", longInfo.Format(lMin));
        Assert.True(longInfo.TryParse(long.MaxValue, out var lMax));
        Assert.False(longInfo.IsNegative(lMax));
        Assert.Equal("9223372036854775807", longInfo.Format(lMax));
        Assert.False(longInfo.TryIncrement(lMax, out _));
        Assert.False(longInfo.TryParse((ulong)long.MaxValue + 1UL, out _));

        Assert.True(ulongInfo.TryParse(0UL, out var ulZero));
        Assert.Equal(0UL, ulZero);
        Assert.True(ulongInfo.TryParse(ulong.MaxValue, out var ulMax));
        Assert.False(ulongInfo.IsNegative(ulMax));
        Assert.Equal("18446744073709551615", ulongInfo.Format(ulMax));
        Assert.False(ulongInfo.TryParse(-1, out _));
        Assert.True(ulongInfo.TryIncrement(ulong.MaxValue - 1UL, out var ulStepped));
        Assert.Equal(ulong.MaxValue, ulStepped);
        Assert.False(ulongInfo.TryIncrement(ulong.MaxValue, out var ulOverflow));
        Assert.Equal(0UL, ulOverflow);
    }

    [Fact]
    public async Task HandleGenerator_InProcess_CoversRefStructAllIntegerPrimitivesCtorModesGlobalNamespaceAndEnclosingScopes()
    {
        const string globalSource = """
            using SharpFFI.Primitives.Annotations;

            [Handle]
            public readonly ref partial struct RefSpanHandle;

            /// <remarks>User remarks suppress auto layout remarks.</remarks>
            [Handle<int>(Ctor = DefaultHandleCtor.Public)]
            internal readonly ref partial struct GlobalIntRefHandle;

            [Handle(Ctor = DefaultHandleCtor.Internal)]
            public readonly partial struct GlobalPointerHandle;
            """;

        var (updatedGlobal, globalResult) = RunInProcessAndAssertZeroErrors(globalSource, allowUnsafe: false, new HandleGenerator());
        Assert.Equal(3, globalResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedGlobal);

        const string scopedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace HandleInProcessNs;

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
            }

            public partial interface IEnclosingInterface
            {
                [Handle<nint>(Ctor = DefaultHandleCtor.Public)]
                public readonly partial struct NIntHandle;

                [Handle<nuint>(Ctor = DefaultHandleCtor.Private)]
                public readonly partial struct NUIntHandle;
            }

            public ref partial struct EnclosingRefStruct
            {
                [Handle(Ctor = DefaultHandleCtor.Public)]
                public readonly ref partial struct NestedRefHandle;
            }
            """;

        var (updatedScoped, scopedResult) = RunInProcessAndAssertZeroErrors(scopedSource, allowUnsafe: true, new HandleGenerator());
        Assert.Equal(11, scopedResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedScoped);
    }

    [Fact]
    public async Task BitfieldGenerator_InProcess_CoversStoragesOverlappingNegativeEnumsFullAndHighWidthsAndVisibilities()
    {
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

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new BitfieldGenerator());
        Assert.Equal(5, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);

        const string visibilityOrderProbeSource = """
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

        var probeResult = RunGenerators(visibilityOrderProbeSource, new BitfieldGenerator());
        var generatedProbeText = Assert.Single(probeResult.GeneratedTrees).GetText(TestContext.Current.CancellationToken).ToString();
        Assert.True(generatedProbeText.IndexOf("public partial bool PubProp", StringComparison.Ordinal) < generatedProbeText.IndexOf("internal partial bool IntProp", StringComparison.Ordinal));
        Assert.True(generatedProbeText.IndexOf("internal partial bool IntProp", StringComparison.Ordinal) < generatedProbeText.IndexOf("protected internal partial bool ProtIntProp", StringComparison.Ordinal));
        Assert.True(generatedProbeText.IndexOf("protected internal partial bool ProtIntProp", StringComparison.Ordinal) < generatedProbeText.IndexOf("private partial bool PrivProp", StringComparison.Ordinal));
    }

    [Fact]
    public async Task CUnionGenerator_InProcess_CoversSizePackUserIsZeroReadOnlyPointersAndRefProperties()
    {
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

            [CUnion(Pack = 4)]
            public partial struct PackOnlyRefUnion
            {
                public partial ref int MutableRef { get; }
                public partial ref readonly long ConstRef { get; }
                public readonly partial int ReadOnlyProp { get; }
                public partial int GetterReadOnlyProp { readonly get; internal set; }
            }

            [CUnion(Size = 32, Pack = 8)]
            public readonly unsafe partial struct SizeAndPackReadOnlyPointerUnion
            {
                public partial int* RawIntPtr { get; }
                public partial delegate* unmanaged<int, int> RawFnPtr { get; }
                public partial ref readonly double ConstDoubleRef { get; }
                internal partial long InternalInitLong { get; init; }
                private partial ulong PrivateBits { get; }
            }

            [CUnion]
            public unsafe partial struct DefaultMutablePointerUnion
            {
                public partial byte* BytePointer { internal get; set; }
                public partial uint Code { get; set; }
            }
            """;

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new CUnionGenerator());
        Assert.Equal(4, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task TaggedCUnionGenerator_InProcess_CoversOverlayFormsExplicitZeroOffsetExternalSignedTagsAndLayouts()
    {
        const string source = """
            using System.Runtime.InteropServices;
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

        Assert.Empty(await GetAnalyzerDiagnosticsAsync(source));

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(source, allowUnsafe: true, new TaggedCUnionGenerator());
        Assert.Equal(7, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);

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

        var trees = new List<SyntaxTree>
        {
            CSharpSyntaxTree.ParseText(csharp15UnionSource, previewOptions, cancellationToken: ct)
        };

        if (updatedCompilation.GetTypeByMetadataName("System.Runtime.CompilerServices.UnionAttribute") is null)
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
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, nullableContextOptions: NullableContextOptions.Enable));

        GeneratorDriver previewDriver = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: previewOptions);
        previewDriver = previewDriver.RunGeneratorsAndUpdateCompilation(previewComp, out var updatedPreviewComp, out _, ct);
        Assert.Single(previewDriver.GetRunResult().GeneratedTrees);
        Assert.Empty(updatedPreviewComp.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
    }

    [Fact]
    public async Task FunctionPointer_And_InteropStubEmitter_InProcess_CoversDefaultConstantsPrefixesKeepAliveAndConventions()
    {
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrDefaultsAndConventionsNs;

            public enum ExecutionMode : int
            {
                Default = 0,
                Turbo = 7
            }

            public struct BlittablePair
            {
                public int A;
                public int B;
            }

            public sealed class CustomKeepAliveBuffer
            {
                private int _first;

                public ref int GetPinnableReference() => ref _first;
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly unsafe partial struct AllConstantKindsAndPrefixCollisionFn
            {
                public partial int Invoke(
                    int __p0,
                    ref int ___p0,
                    out int computedOut,
                    float fNan = float.NaN,
                    float fPosInf = float.PositiveInfinity,
                    float fNegInf = float.NegativeInfinity,
                    float fVal = 1.5f,
                    double dNan = double.NaN,
                    double dPosInf = double.PositiveInfinity,
                    double dNegInf = double.NegativeInfinity,
                    double dVal = 2.5d,
                    decimal decVal = 3.25m,
                    uint uVal = 42u,
                    long lVal = 100L,
                    ulong ulVal = 200UL,
                    nint niVal = -5,
                    nuint nuiVal = 42,
                    bool flag = true,
                    int* optPtr = null,
                    string? nullText = null,
                    string literalText = "abc",
                    ExecutionMode mode = ExecutionMode.Turbo,
                    BlittablePair pair = default);
            }

            [FunctionPointer]
            public readonly partial struct VoidKeepAliveCollisionFn
            {
                public partial void Invoke(int __p0, CustomKeepAliveBuffer? ___p0 = null);
            }

            [FunctionPointer]
            public readonly partial struct IntKeepAliveReadOnlyFn
            {
                public readonly partial int Invoke(int __p0, CustomKeepAliveBuffer? ___p0 = null);
            }

            [FunctionPointer]
            public readonly partial struct VoidSpanPinnedFn
            {
                public partial void Invoke(scoped ReadOnlySpan<int> items);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault, SuppressGCTransition = false)]
            public readonly partial struct PlatformDefaultFn
            {
                public partial int Invoke(int __p0, in int ___p0, ref int acc, out int prod, ref readonly int factor);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault, SuppressGCTransition = true)]
            public readonly partial struct PlatformDefaultNoGcFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = false)]
            public readonly partial struct CdeclFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = true)]
            public readonly partial struct CdeclNoGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall, SuppressGCTransition = false)]
            public readonly partial struct StdcallFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall, SuppressGCTransition = true)]
            public readonly partial struct StdcallNoGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall, SuppressGCTransition = false)]
            public readonly partial struct ThiscallFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall, SuppressGCTransition = true)]
            public readonly partial struct ThiscallNoGcFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall, SuppressGCTransition = false)]
            public readonly partial struct FastcallFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall, SuppressGCTransition = true)]
            public readonly partial struct FastcallNoGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<PlatformDefaultFn>]
            public readonly partial struct PlatformDefaultByRefCallback
            {
                public static int Invoke(int __p0, in int ___p0, ref int acc, out int prod, ref readonly int factor)
                {
                    acc += __p0 + ___p0;
                    prod = acc * factor;
                    return prod;
                }
            }

            [FunctionCallback<CdeclFn>]
            public readonly partial struct CdeclAndFastcallCallback;

            [FunctionCallback<FastcallFn>]
            public readonly partial struct CdeclAndFastcallCallback
            {
                public static int Invoke(int x) => x * 2;
            }

            [FunctionCallback<StdcallFn>]
            public readonly partial struct StdcallVoidCallback
            {
                public static void Invoke(int x)
                {
                }
            }

            [FunctionCallback<ThiscallFn>]
            public readonly partial struct ThiscallCallback
            {
                public static int Invoke(nint self, int x) => (int)self + x;
            }
            """;

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        Assert.Equal(18, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task NestedAccessibilityHierarchy_InProcess_CoversAccessibilityDomainsAndReverseFunctionPointerCast()
    {
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace AccessibilityHierarchyInProcessNs;

            public partial class BaseHost
            {
                protected struct ProtData
                {
                    public int V;
                }

                protected internal struct ProtIntData
                {
                    public int V;
                }

                private protected struct PrivProtData
                {
                    public int V;
                }
            }

            public partial class DerivedHost : BaseHost
            {
                private struct PrivData
                {
                    public int V;
                }

                [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
                public readonly partial struct PublicFnUsingProt
                {
                    private partial int Invoke(ProtData data);
                }

                [FunctionCallback<PublicFnUsingProt>]
                private readonly partial struct PrivCbTargetingPublicFnUsingProt
                {
                    private static int Invoke(ProtData data) => data.V + 1;
                }

                [FunctionPointer]
                public readonly partial struct PublicFnUsingProtInt
                {
                    internal partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<PublicFnUsingProtInt>]
                internal readonly partial struct IntCbTargetingPublicFnUsingProtInt
                {
                    public static int Invoke(ProtIntData data) => data.V + 2;
                }

                [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
                public readonly partial struct PublicFnUsingPriv
                {
                    private partial int Invoke(PrivData data);
                }

                [FunctionCallback<PublicFnUsingPriv>]
                private readonly partial struct PrivCbTargetingPublicFnUsingPriv
                {
                    private static int Invoke(PrivData data) => data.V + 3;
                }

                [FunctionPointer]
                protected readonly unsafe partial struct ProtFnUsingProtPointers
                {
                    public partial int Invoke(
                        ProtData data,
                        ProtData* ptrData,
                        Ptr<ProtData> wrappedPtr,
                        delegate* unmanaged<ProtData, int> fnPtr,
                        ProtIntData[] pinnedArr);
                }

                [FunctionPointer]
                protected readonly partial struct ProtPureBlittableFn
                {
                    public partial int Invoke(ProtData data);
                }

                [FunctionCallback<ProtPureBlittableFn>]
                protected readonly partial struct ProtCbTargetingProtFn
                {
                    public static int Invoke(ProtData data) => data.V;
                }

                [FunctionPointer]
                protected internal readonly partial struct ProtIntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<ProtIntFnUsingProtInt>]
                protected internal readonly partial struct ProtIntCbTargetingProtIntFn
                {
                    public static int Invoke(ProtIntData data) => data.V;
                }

                [FunctionPointer]
                protected internal readonly partial struct ProtIntFnUsingProt
                {
                    private partial int Invoke(ProtData data);
                }

                [FunctionPointer]
                internal readonly partial struct IntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<IntFnUsingProtInt>]
                internal readonly partial struct IntCbTargetingIntFn
                {
                    public static int Invoke(ProtIntData data) => data.V;
                }

                [FunctionPointer]
                private protected readonly partial struct PrivProtFnUsingPrivProt
                {
                    public partial int Invoke(PrivProtData data);
                }

                [FunctionCallback<PrivProtFnUsingPrivProt>]
                private protected readonly partial struct PrivProtCbTargetingPrivProtFn
                {
                    public static int Invoke(PrivProtData data) => data.V;
                }

                [FunctionPointer]
                private readonly partial struct PrivFnUsingAllInherited
                {
                    public partial int Invoke(ProtData a, PrivProtData b, PrivData c);
                }

                [FunctionCallback<PrivFnUsingAllInherited>]
                private readonly partial struct PrivCbTargetingPrivFn
                {
                    public static int Invoke(ProtData a, PrivProtData b, PrivData c) => a.V + b.V + c.V;
                }

                private partial class DeeperPrivateContainer
                {
                    private struct DeeperPrivData
                    {
                        public int V;
                    }

                    [FunctionPointer]
                    public readonly partial struct FnInDeeperScope
                    {
                        private partial int Invoke(DeeperPrivData local, ProtData inherited);
                    }

                    [FunctionCallback<FnInDeeperScope>]
                    private readonly partial struct CbInDeeperScope
                    {
                        private static int Invoke(DeeperPrivData local, ProtData inherited) => local.V + inherited.V;
                    }
                }
            }
            """;

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        Assert.Equal(20, runResult.GeneratedTrees.Length);
        var allGenerated = string.Join("\n", runResult.GeneratedTrees.Select(t => t.GetText(TestContext.Current.CancellationToken).ToString()));
        Assert.Contains("new(new global::SharpFFI.Primitives.Ptr((delegate* unmanaged[Cdecl]<", allGenerated);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task GenericFunctionCallback_Utf8SpanFormattableAndSharpFfiConstraints_InProcess_And_RejectsNonUtf8WithFFI0030()
    {
        const string validSource = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Collections;

            [assembly: DisableRuntimeMarshalling]

            namespace Utf8ConstraintsValidNs;

            [Handle(Ctor = DefaultHandleCtor.Public)]
            public readonly partial struct Utf8Handle;

            [Bitfield<uint>]
            public partial struct Utf8Flags
            {
                [Bits(8)]
                public partial uint Mask { get; set; }
            }

            [InlineUtf8CString(16)]
            public partial struct FixedUtf8Name16;

            [InlineUtf16CString(16)]
            public partial struct FixedUtf16Name16;

            [InlineBuffer(4)]
            public partial struct FixedBuf4<T>;

            [InlineList(4)]
            public partial struct FixedList4<T>;

            [CUnion]
            public unsafe partial struct Utf8FormattableUnion
            {
                public partial int IntValue { get; set; }
                public partial double DoubleValue { get; set; }
                public partial byte* RawPointer { get; set; }
            }

            [TaggedCUnion]
            public partial struct Utf8FormattableTaggedUnion
            {
                public readonly partial struct EmptyPing;

                public readonly partial struct NumberPayload : IUtf8SpanFormattable
                {
                    public readonly int Code;

                    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                        Code.TryFormat(utf8Destination, out bytesWritten, format, provider);
                }
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct MeasureUtf8Fn<T> where T : unmanaged
            {
                public partial int Invoke(in T value);
            }

            [FunctionCallback<MeasureUtf8Fn<Utf8Handle>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8Flags>>]
            [FunctionCallback<MeasureUtf8Fn<FixedUtf8Name16>>]
            [FunctionCallback<MeasureUtf8Fn<FixedUtf16Name16>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8FormattableUnion>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8FormattableTaggedUnion>>]
            [FunctionCallback<MeasureUtf8Fn<MeasureUtf8Fn<int>>>]
            public readonly partial struct GenericUtf8MeasureCallback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable
                {
                    Span<byte> scratch = stackalloc byte[128];
                    return value.TryFormat(scratch, out var written, default, null) ? written : -1;
                }
            }

            [FunctionCallback<MeasureUtf8Fn<FixedBuf4<int>>>]
            public readonly partial struct GenericInlineBufferCountCallback
            {
                public static int Invoke<TBuf>(in TBuf buffer) where TBuf : unmanaged, IInlineBuffer<TBuf, int> =>
                    TBuf.Length;
            }

            [FunctionCallback<MeasureUtf8Fn<FixedList4<int>>>]
            public readonly partial struct GenericInlineListCapacityCallback
            {
                public static int Invoke<TList>(in TList list) where TList : unmanaged, IInlineList<TList, int> =>
                    TList.Capacity;
            }

            [FunctionCallback<MeasureUtf8Fn<GenericInlineBufferCountCallback>>]
            public readonly partial struct GenericCallbackEquatableProbe
            {
                public static int Invoke<TCb>(in TCb cb) where TCb : unmanaged, IEquatable<TCb> =>
                    cb.Equals(cb) ? 1 : 0;
            }
            """;

        var (updatedValid, validRunResult) = RunInProcessAndAssertZeroErrors(
            validSource,
            allowUnsafe: true,
            new HandleGenerator(),
            new BitfieldGenerator(),
            new InlineUtf8CStringGenerator(),
            new InlineUtf16CStringGenerator(),
            new InlineBufferGenerator(),
            new InlineListGenerator(),
            new CUnionGenerator(),
            new TaggedCUnionGenerator(),
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        Assert.Equal(13, validRunResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedValid);

        const string invalidSource = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace Utf8ConstraintsInvalidNs;

            [InlineBuffer(4)]
            public partial struct RawBuf4<T>;

            public struct NonFormattableData
            {
                public int X;
            }

            [CUnion]
            public partial struct NonUtf8CUnion
            {
                public partial int ValidInt { get; set; }
                public partial NonFormattableData NonUtf8Member { get; set; }
            }

            [TaggedCUnion]
            public partial struct NonUtf8TaggedUnion
            {
                public readonly partial struct EmptyOk;

                public readonly partial struct BadPayload
                {
                    public readonly RawBuf4<byte> Buffer;
                }
            }

            [FunctionPointer]
            public readonly partial struct MeasureUtf8Fn<T> where T : unmanaged
            {
                public partial int Invoke(in T value);
            }

            [FunctionCallback<MeasureUtf8Fn<RawBuf4<byte>>>]
            public readonly partial struct RejectedInlineBufferUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }

            [FunctionCallback<MeasureUtf8Fn<NonUtf8CUnion>>]
            public readonly partial struct RejectedCUnionUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }

            [FunctionCallback<MeasureUtf8Fn<NonUtf8TaggedUnion>>]
            public readonly partial struct RejectedTaggedUnionUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var invalidComp = CreateCompilation(invalidSource, allowUnsafe: true);
        GeneratorDriver invalidDriver = CSharpGeneratorDriver.Create(
            new InlineBufferGenerator(),
            new CUnionGenerator(),
            new TaggedCUnionGenerator(),
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        invalidDriver = invalidDriver.RunGeneratorsAndUpdateCompilation(invalidComp, out var updatedInvalidComp, out _, ct);
        Assert.Equal(4, invalidDriver.GetRunResult().GeneratedTrees.Length);
        Assert.Empty(RunGenerators(invalidSource, new FunctionCallbackGenerator()).GeneratedTrees);

        var postGenAnalyzerDiags = await updatedInvalidComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Equal(3, postGenAnalyzerDiags.Length);
        Assert.All(postGenAnalyzerDiags, static d => Assert.Equal("FFI0030", d.Id));
    }

    [Fact]
    public async Task GenericFunctionCallback_ComplexUnificationAndConstraintSubstitution_InProcess_CompilesWithZeroErrors()
    {
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace ComplexUnificationInProcessNs;

            public struct Outer<TA>
            {
                public struct Inner<TB>
                {
                    public TA First;
                    public TB Second;
                }

                public struct PlainNested
                {
                    public TA Only;
                }
            }

            public sealed class CallbackBoxState
            {
                public int Counter;
            }

            public struct ComplexConstraintWitness :
                IComparable,
                IEquatable<byte[]>,
                IEquatable<Outer<int>.Inner<double>>,
                IEquatable<Outer<int>.PlainNested>,
                IEquatable<int[]>
            {
                public int CompareTo(object? obj) => 0;

                public bool Equals(byte[]? other) => other is not null;

                public bool Equals(Outer<int>.Inner<double> other) => other.First == 0;

                public bool Equals(Outer<int>.PlainNested other) => other.Only == 0;

                public bool Equals(int[]? other) => other is not null;
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly unsafe partial struct ComplexUnifyTargetFn
            {
                public partial double Invoke(
                    int* itemPtr,
                    delegate* unmanaged<int, double> mapFn,
                    delegate* unmanaged<int, void> notifyFn,
                    Outer<int>.Inner<double> nestedPair,
                    GCHandle<int[]> arrayHandle,
                    GCHandle<CallbackBoxState> stateHandle,
                    ComplexConstraintWitness witness);
            }

            [FunctionCallback<ComplexUnifyTargetFn>]
            public readonly unsafe partial struct ComplexUnifyingCallback
            {
                public static U Invoke<T, U, V, TState>(
                    T* itemPtr,
                    delegate* unmanaged<T, U> mapFn,
                    delegate* unmanaged<T, void> notifyFn,
                    Outer<T>.Inner<U> nestedPair,
                    GCHandle<T[]> arrayHandle,
                    GCHandle<TState> stateHandle,
                    V witness)
                    where T : unmanaged, IEquatable<T>
                    where U : unmanaged, IComparable<U>
                    where V : struct, IComparable, IEquatable<byte[]>, IEquatable<Outer<T>.Inner<U>>, IEquatable<Outer<T>.PlainNested>, IEquatable<T[]>
                    where TState : class, new()
                {
                    notifyFn(*itemPtr);
                    return mapFn(*itemPtr);
                }
            }
            """;

        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }
}
