using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

[CUnion]
public partial struct TestIpAddressUnion
{
    public partial uint V4 { readonly get; set; }

    public partial InlineBuffer16<byte> V6 { get; set; }

    public partial ref ulong Low64 { get; }

    public partial ref readonly ulong Low64ReadOnly { get; }

    public readonly bool IsZero => V4 == 0;
}

[CUnion(Size = 32, Pack = 1)]
public readonly partial struct TestReadOnlySizedUnion
{
    public partial uint Code { get; init; }

    public partial double Ratio { get; }

    public partial ref readonly InlineBuffer8<byte> Bytes8 { get; }

    internal partial ushort InternalTag { get; }

    private partial byte PrivateFirstByte { get; }

    public static TestReadOnlySizedUnion FromPrivateByte(byte value) => FromPrivateFirstByte(value);

    public byte ReadPrivateFirstByte() => PrivateFirstByte;
}

[CUnion]
public unsafe partial struct TestPointerUnion
{
    public partial void* RawPointer { get; set; }

    public partial nint Address { get; set; }

    public partial delegate* unmanaged[Cdecl]<int, int> Callback { get; set; }
}

[CUnion]
public readonly unsafe partial struct TestReadOnlyPointerUnion
{
    public partial void* RawPointer { get; }

    public partial ulong RawBits { get; }
}

[CUnion]
public partial struct TestScalarUnion
{
    public partial int IntValue { get; set; }

    public partial float FloatValue { get; set; }

    public partial Bool8 Flag { get; set; }
}

[StructLayout(LayoutKind.Sequential)]
public struct TestStruct24
{
    public ulong A;
    public ulong B;
    public ulong C;
}

[CUnion(Size = 64)]
public partial struct TestCacheLineUnion64
{
    public partial byte ByteVal { readonly get; set; }

    public partial ushort UShortVal { readonly get; set; }

    public partial uint UIntVal { readonly get; set; }

    public partial ulong ULongVal { readonly get; set; }

    public partial Int128 Header128 { readonly get; set; }

    public partial TestStruct24 Payload24 { readonly get; set; }

    public partial InlineBuffer32<byte> Half32 { readonly get; set; }

    public partial InlineBuffer64<byte> Full64 { readonly get; set; }
}

[CUnion]
internal partial struct TestKeywordAndAccessorUnion
{
    public partial int @int { get; private set; }

    internal partial uint Raw { get; set; }

    public void SetInt(int value) => @int = value;
}

public class CUnionGeneratedAndAnalyzerTests
{
    [Fact]
    public void MutableUnion_OverlaySizeFactoriesAndRefAccess_WorkCorrectly()
    {
        Assert.Equal(16, Unsafe.SizeOf<TestIpAddressUnion>());

        var full = default(InlineBuffer16<byte>);
        for (var i = 0; i < 16; i++)
            full[i] = (byte)(0xA0 + i);

        var union = TestIpAddressUnion.FromV6(in full);
        Assert.Equal(0xA3A2A1A0u, union.V4);
        Assert.Equal(0xA7A6A5A4A3A2A1A0UL, union.Low64);
        Assert.Equal(0xA7A6A5A4A3A2A1A0UL, union.Low64ReadOnly);
        Assert.False(union.IsZero);

        // Mutate through ref property and AsV6Ref()
        union.Low64 = 0x1122334455667788UL;
        Assert.Equal(0x55667788u, union.V4);

        union.AsV6Ref()[15] = 0xFE;
        Assert.Equal((byte)0xFE, union.AsReadOnlyBytes()[15]);

        union.AsBytes()[0] = 0x00;
        Assert.Equal((byte)0x00, union.V6[0]);

        // Factory for smaller member zeroes trailing bytes
        var v4Only = TestIpAddressUnion.FromV4(0x7F000001u);
        Assert.Equal(0x7F000001u, v4Only.V4);
        var tailBytes = v4Only.AsReadOnlyBytes()[4..];
        foreach (var b in tailBytes)
            Assert.Equal((byte)0, b);

        Assert.Equal(
            $"TestIpAddressUnion(V4: {0x7F000001u}, V6: {v4Only.V6}, Low64: {0x7F000001UL}, Low64ReadOnly: {0x7F000001UL})",
            v4Only.ToString());
    }

    [Fact]
    public void ReadOnlySizedUnion_ExplicitSizeInitAndVisibility_WorkCorrectly()
    {
        Assert.Equal(32, Unsafe.SizeOf<TestReadOnlySizedUnion>());
        Assert.True(TestReadOnlySizedUnion.Zero.IsZero);

        var byCode = TestReadOnlySizedUnion.FromCode(0xDEAD_BEEFu);
        Assert.False(byCode.IsZero);
        Assert.Equal(0xDEAD_BEEFu, byCode.Code);
        Assert.Equal((ushort)0xBEEFu, byCode.InternalTag);
        Assert.Equal((byte)0xEF, byCode.ReadPrivateFirstByte());
        Assert.Equal((byte)0xDE, byCode.Bytes8[3]);
        Assert.Equal(0xDEAD_BEEFu, byCode.AsCodeRef());

        for (var i = 4; i < 32; i++)
            Assert.Equal((byte)0, byCode.AsReadOnlyBytes()[i]);

        var byInit = new TestReadOnlySizedUnion { Code = 0x1234_5678u };
        Assert.Equal(0x1234_5678u, byInit.Code);

        var byPrivate = TestReadOnlySizedUnion.FromPrivateByte(0x5A);
        Assert.Equal((byte)0x5A, byPrivate.ReadPrivateFirstByte());
        Assert.Equal(0x5Au, byPrivate.Code);

        Assert.Equal(
            $"TestReadOnlySizedUnion(Code: {0xDEAD_BEEFu}, Ratio: {byCode.Ratio}, Bytes8: {byCode.Bytes8}, InternalTag: {byCode.InternalTag}, PrivateFirstByte: {byCode.ReadPrivateFirstByte()})",
            byCode.ToString());
    }

    [Fact]
    public unsafe void PointerAndFunctionPointerUnions_CompileAndOverlayCorrectly()
    {
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<TestPointerUnion>());
        Assert.Equal(sizeof(ulong), Unsafe.SizeOf<TestReadOnlyPointerUnion>());

        int local = 42;
        var ptrUnion = TestPointerUnion.FromRawPointer(&local);
        Assert.Equal((nint)(&local), ptrUnion.Address);
        Assert.Equal(42, *(int*)ptrUnion.RawPointer);

        Assert.Equal(
            $"TestPointerUnion(RawPointer: 0x{(nuint)(&local):X}, Address: {(nint)(&local)}, Callback: 0x{(nuint)ptrUnion.Callback:X})",
            ptrUnion.ToString());

        var roPtrUnion = TestReadOnlyPointerUnion.FromRawPointer(&local);
        Assert.Equal((ulong)(nuint)(&local), roPtrUnion.RawBits);
        Assert.Equal(42, *(int*)roPtrUnion.RawPointer);
        Assert.Equal(
            $"TestReadOnlyPointerUnion(RawPointer: 0x{(nuint)(&local):X}, RawBits: {(ulong)(nuint)(&local)})",
            roPtrUnion.ToString());
    }

    [Fact]
    public void EqualityHashCodeBytesClearAndFormatting_WorkAcrossUnionVariants()
    {
        static bool GenericEquals<T>(T left, T right) where T : IEquatable<T>, System.Numerics.IEqualityOperators<T, T, bool> =>
            left.Equals(right) && left == right && !(left != right);

        static bool GenericFormatUtf8<T>(T value, Span<byte> dest, out int written) where T : IUtf8SpanFormattable =>
            value.TryFormat(dest, out written, default, null);

        var a = TestIpAddressUnion.FromV4(0x11223344u);
        var b = TestIpAddressUnion.FromV4(0x11223344u);
        var c = TestIpAddressUnion.FromV4(0x55667788u);

        Assert.True(a.Equals(in b));
        Assert.True(a.Equals((object)b));
        Assert.True(GenericEquals(a, b));
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.True(a != c);
        Assert.False(a == c);
        Assert.NotEqual(a.GetHashCode(), c.GetHashCode());

        // CopyTo / TryCopyTo / FromBytes / TryFromBytes / Clear / Zero
        Span<byte> bytes = stackalloc byte[16];
        a.CopyTo(bytes);
        Assert.True(a.TryCopyTo(bytes));
        Assert.False(a.TryCopyTo(bytes[..4]));

        var roundTrip = TestIpAddressUnion.FromBytes(bytes);
        Assert.Equal(a, roundTrip);
        Assert.True(TestIpAddressUnion.TryFromBytes(bytes, out var parsed));
        Assert.Equal(a, parsed);
        Assert.False(TestIpAddressUnion.TryFromBytes(bytes[..8], out var tooShort));
        Assert.Equal(TestIpAddressUnion.Zero, tooShort);

        a.Clear();
        Assert.Equal(TestIpAddressUnion.Zero, a);
        Assert.True(a.IsZero);

        // ISpanFormattable on union containing non-IUtf8SpanFormattable member (InlineBuffer16<byte>)
        Span<char> charBuf = stackalloc char[128];
        Assert.True(b.TryFormat(charBuf, out var cw));
        Assert.Equal(b.ToString(), new string(charBuf[..cw]));
        Assert.False(b.TryFormat(charBuf[..4], out _));

        // Both ISpanFormattable and IUtf8SpanFormattable on scalar union
        Assert.True(TestScalarUnion.Zero.IsZero);
        var scalar = TestScalarUnion.FromIntValue(42);
        Assert.False(scalar.IsZero);
        Assert.True(scalar.TryFormat(charBuf, out cw));
        Assert.Equal(scalar.ToString(), new string(charBuf[..cw]));

        Span<byte> utf8Buf = stackalloc byte[128];
        Assert.True(scalar.TryFormat(utf8Buf, out var bw));
        Assert.Equal(scalar.ToString(), System.Text.Encoding.UTF8.GetString(utf8Buf[..bw]));
        Assert.True(GenericFormatUtf8(scalar, utf8Buf, out bw));
        Assert.Equal(scalar.ToString(), System.Text.Encoding.UTF8.GetString(utf8Buf[..bw]));
        Assert.False(scalar.TryFormat(utf8Buf[..4], out _));

        // Keyword identifier & private setter
        var kw = TestKeywordAndAccessorUnion.Zero;
        Assert.True(kw.IsZero);
        kw.SetInt(123);
        Assert.False(kw.IsZero);
        Assert.Equal(123, kw.@int);
        Assert.Equal(123u, kw.Raw);
    }

    [Fact]
    public async Task SafeCompilation_WithoutAllowUnsafeBlocks_SucceedsAndProducesNoAnalyzerDiagnostics()
    {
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

        var ct = TestContext.Current.CancellationToken;
        var compilation = CreateCompilation(source, allowUnsafe: false);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new CUnionGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var generatorDiagnostics, ct);

        Assert.Empty(generatorDiagnostics);
        Assert.Empty(updatedCompilation.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));

        var analyzerDiagnostics = await updatedCompilation
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Empty(analyzerDiagnostics);
    }

    [Fact]
    public async Task Analyzer_ReportsAllInvalidUnionDiagnostics_AndGeneratorSkipsSafely()
    {
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public partial struct EmptyUnion;

            [CUnion(Size = -4, Pack = 3)]
            public partial struct BadLayoutParamsUnion
            {
                public partial int Value { get; set; }
            }

            [CUnion]
            [StructLayout(LayoutKind.Sequential)]
            public partial struct ManualStructLayoutUnion
            {
                public partial int Value { get; set; }
            }

            [CUnion]
            public partial struct WithFieldsUnion
            {
                public int RawField;
                public int AutoProp { get; set; }
                public partial int ValidProp { get; set; }
            }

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

            [CUnion]
            public partial struct WriteOnlyUnion
            {
                public partial int WriteOnly { set; }
            }

            [CUnion]
            public ref partial struct RefUnion
            {
                public partial int Value { get; set; }
            }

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

            [CUnion]
            public readonly partial struct ReadOnlyInvalidAccessorsUnion
            {
                public partial int MutableSetter { get; set; }
                public partial ref int MutableRef { get; }
            }
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        Assert.Contains(diagnostics, static d => d.Id == "FFI0010"); // EmptyUnion
        Assert.Equal(7, diagnostics.Count(static d => d.Id == "FFI0008")); // Size=-4, Pack=3, manual [StructLayout], TupleMember, ExplicitAutoMember, MutableSetter, MutableRef
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "FFI0009")); // RawField, AutoProp
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "FFI0011")); // string, ManagedStruct
        Assert.Contains(diagnostics, static d => d.Id == "FFI0012"); // WriteOnly
        Assert.Contains(diagnostics, static d => d.Id == "FFI0002"); // ref struct
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "FFI0006")); // GenericUnion<T> + NestedInsideGenericUnion

        Assert.Empty(RunGenerators(source, new CUnionGenerator()).GeneratedTrees);

        const string unsafeWithoutFlagSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [CUnion]
            public unsafe partial struct PointerWithoutAllowUnsafeUnion
            {
                public partial void* Ptr { get; set; }
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var safeComp = CreateCompilation(unsafeWithoutFlagSource, allowUnsafe: false);
        var safeDiags = await safeComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);

        Assert.Contains(safeDiags, static d => d.Id == "FFI0023");

        GeneratorDriver safeDriver = CSharpGeneratorDriver.Create(new CUnionGenerator());
        safeDriver = safeDriver.RunGenerators(safeComp, ct);
        Assert.Empty(safeDriver.GetRunResult().GeneratedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesCUnionGeneration()
    {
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

        AssertIncrementalCaching<CUnionGenerator>(initialSource, updatedSource);
    }

    [Fact]
    [SkipLocalsInit]
    public unsafe void WideUnions_VectorZeroExtensionAndOutFactories_ZeroEveryTrailingByteOverDirtyMemory()
    {
        static void AssertTailZero(ReadOnlySpan<byte> bytes, int payloadSize)
        {
            for (var i = payloadSize; i < bytes.Length; i++)
            {
                Assert.Equal((byte)0, bytes[i]);
            }
        }

        // Pre-dirty target storage with 0xEE to catch any uninitialized tail byte
        Span<byte> dirty64 = stackalloc byte[64];
        ref var inPlace64 = ref Unsafe.As<byte, TestCacheLineUnion64>(ref MemoryMarshal.GetReference(dirty64));

        // 1 B member in 64 B union
        dirty64.Fill(0xEE);
        var byVal1 = TestCacheLineUnion64.FromByteVal(0xAB);
        TestCacheLineUnion64.FromByteVal(0xAB, out inPlace64);
        Assert.Equal(byVal1, inPlace64);
        Assert.Equal((byte)0xAB, inPlace64.ByteVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(byte));

        // 2 B member in 64 B union
        dirty64.Fill(0xEE);
        var byVal2 = TestCacheLineUnion64.FromUShortVal(0xCAFE);
        TestCacheLineUnion64.FromUShortVal(0xCAFE, out inPlace64);
        Assert.Equal(byVal2, inPlace64);
        Assert.Equal((ushort)0xCAFE, inPlace64.UShortVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(ushort));

        // 4 B member in 64 B union
        dirty64.Fill(0xEE);
        var byVal4 = TestCacheLineUnion64.FromUIntVal(0xDEAD_BEEFu);
        TestCacheLineUnion64.FromUIntVal(0xDEAD_BEEFu, out inPlace64);
        Assert.Equal(byVal4, inPlace64);
        Assert.Equal(0xDEAD_BEEFu, inPlace64.UIntVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(uint));

        // 8 B member in 64 B union
        dirty64.Fill(0xEE);
        var byVal8 = TestCacheLineUnion64.FromULongVal(0x0123_4567_89AB_CDEFUL);
        TestCacheLineUnion64.FromULongVal(0x0123_4567_89AB_CDEFUL, out inPlace64);
        Assert.Equal(byVal8, inPlace64);
        Assert.Equal(0x0123_4567_89AB_CDEFUL, inPlace64.ULongVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(ulong));

        // 16 B member (Int128) in 64 B union
        var h128 = new Int128(0x1122_3344_5566_7788UL, 0x99AA_BBCC_DDEE_FF11UL);
        dirty64.Fill(0xEE);
        var byVal16 = TestCacheLineUnion64.FromHeader128(in h128);
        TestCacheLineUnion64.FromHeader128(in h128, out inPlace64);
        Assert.Equal(byVal16, inPlace64);
        Assert.Equal(h128, inPlace64.Header128);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), 16);

        // 24 B non-power-of-2 fallback member in 64 B union
        var s24 = new TestStruct24 { A = 11UL, B = 22UL, C = 33UL };
        dirty64.Fill(0xEE);
        var byVal24 = TestCacheLineUnion64.FromPayload24(in s24);
        TestCacheLineUnion64.FromPayload24(in s24, out inPlace64);
        Assert.Equal(byVal24, inPlace64);
        Assert.Equal(33UL, inPlace64.Payload24.C);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), 24);

        // 32 B member in 64 B union
        Span<byte> src32 = stackalloc byte[32];
        src32.Fill(0x5C);
        var half = InlineBuffer32<byte>.FromSpan(src32);
        dirty64.Fill(0xEE);
        var byVal32 = TestCacheLineUnion64.FromHalf32(in half);
        TestCacheLineUnion64.FromHalf32(in half, out inPlace64);
        Assert.Equal(byVal32, inPlace64);
        Assert.True(inPlace64.AsReadOnlyBytes()[..32].SequenceEqual(src32));
        AssertTailZero(inPlace64.AsReadOnlyBytes(), 32);

        // 64 B full member & FromBytes(..., out)
        Span<byte> src64 = stackalloc byte[64];
        for (var i = 0; i < 64; i++)
        {
            src64[i] = (byte)(i + 1);
        }

        var full = InlineBuffer64<byte>.FromSpan(src64);
        dirty64.Fill(0xEE);
        TestCacheLineUnion64.FromFull64(in full, out inPlace64);
        Assert.True(inPlace64.AsReadOnlyBytes().SequenceEqual(src64));

        dirty64.Fill(0xEE);
        TestCacheLineUnion64.FromBytes(src64, out inPlace64);
        Assert.True(inPlace64.AsReadOnlyBytes().SequenceEqual(src64));

        // 16 B and 32 B unions via out-factories over dirty stack
        Span<byte> dirty16 = stackalloc byte[16];
        dirty16.Fill(0xEE);
        ref var inPlace16 = ref Unsafe.As<byte, TestIpAddressUnion>(ref MemoryMarshal.GetReference(dirty16));
        TestIpAddressUnion.FromV4(0x7F00_0001u, out inPlace16);
        Assert.Equal(0x7F00_0001u, inPlace16.V4);
        AssertTailZero(inPlace16.AsReadOnlyBytes(), sizeof(uint));

        Span<byte> dirty32 = stackalloc byte[32];
        dirty32.Fill(0xEE);
        ref var inPlace32 = ref Unsafe.As<byte, TestReadOnlySizedUnion>(ref MemoryMarshal.GetReference(dirty32));
        TestReadOnlySizedUnion.FromCode(0x1357_2468u, out inPlace32);
        Assert.Equal(0x1357_2468u, inPlace32.Code);
        AssertTailZero(inPlace32.AsReadOnlyBytes(), sizeof(uint));

        // Pointer out-factory
        var local = 77;
        TestPointerUnion.FromRawPointer(&local, out var ptrOut);
        Assert.Equal((nint)(&local), ptrOut.Address);
    }
}
