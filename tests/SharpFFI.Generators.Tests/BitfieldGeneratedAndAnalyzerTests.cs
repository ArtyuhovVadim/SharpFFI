using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives.Annotations;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public enum TestFilterMode : int
{
    Point = 0,
    Linear = 1,
    Anisotropic = 2,
    Cubic = 3
}

public enum TestSignedBiasMode : sbyte
{
    NegativeTwo = -2,
    NegativeOne = -1,
    Zero = 0,
    PositiveOne = 1
}

public enum TestHighBitIntEnum : int
{
    Zero = 0,
    HighFlag = unchecked((int)0x80000000u)
}

public static partial class TestGenericEnumHolder<T>
{
    public enum NestedMode : byte
    {
        Off = 0,
        On = 1
    }
}

[Bitfield<uint>]
public partial struct TestHighBitAndKeywordBitfield
{
    [Bits(32, Offset = 0)]
    public partial TestHighBitIntEnum FullFlags { get; private set; }

    public static TestHighBitAndKeywordBitfield CreateWithHighFlag()
    {
        var value = Zero;
        value.FullFlags = TestHighBitIntEnum.HighFlag;
        return value;
    }
}

[Bitfield<byte>]
internal partial struct TestEscapedAndNestedEnumBitfield
{
    [Bits(4)]
    public partial byte @event { get; set; }

    [Bits(1)]
    internal partial TestGenericEnumHolder<int>.NestedMode Mode { get; set; }
}

[Bitfield<uint>]
public partial struct TestD3D12SamplerFlags
{
    [Bits(1)]
    public partial bool IsAnisotropic { get; set; }

    [Bits(2)]
    public partial TestFilterMode Mode { get; set; }

    [Bits(2)]
    public partial TestSignedBiasMode BiasMode { get; set; }

    [Bits(11)]
    public partial int MipLodBias { get; set; }

    [Bits(8, Offset = 24)]
    public partial byte MaxAnisotropy { get; set; }
}

[Bitfield<ushort>]
public readonly partial struct TestTcpFlags
{
    [Bits]
    public partial bool Fin { get; init; }

    [Bits]
    public partial bool Syn { get; init; }

    [Bits]
    public partial bool Rst { get; init; }

    [Bits]
    public partial bool Ack { get; init; }

    [Bits(4, Offset = 12)]
    public partial byte DataOffset { get; init; }
}

[Bitfield<ulong>]
public partial struct TestWideBitfield64
{
    [Bits(1)]
    public partial bool Active { get; set; }

    [Bits(20)]
    public partial uint Index { get; set; }

    [Bits(19)]
    public partial long SignedDelta { get; set; }

    [Bits(24)]
    public partial ulong HighTag { get; set; }
}

[Bitfield<byte>(AllowOverlapping = true)]
public partial struct TestAliasedByteRegister
{
    [Bits(8)]
    public partial byte FullByte { get; set; }

    [Bits(4, Offset = 0)]
    public partial byte LowNibble { get; set; }

    [Bits(4, Offset = 4)]
    public partial sbyte HighSignedNibble { get; set; }
}

public class BitfieldGeneratedAndAnalyzerTests
{
    [Fact]
    public void D3D12SamplerFlags_PackingSignExtensionEnumsAndCheckedOverflow_WorkCorrectly()
    {
        Assert.Equal(4, Unsafe.SizeOf<TestD3D12SamplerFlags>());

        var flags = TestD3D12SamplerFlags.Zero;
        Assert.Equal(0u, flags.RawValue);
        Assert.True(flags.IsZero);

        // Verify setters work even inside checked { } blocks for negative signed values
        checked
        {
            flags.IsAnisotropic = true;
            flags.Mode = TestFilterMode.Anisotropic; // 2 in unsigned-behaving int enum must NOT sign-extend to -2!
            flags.BiasMode = TestSignedBiasMode.NegativeTwo; // -2 in signed enum MUST sign-extend!
            flags.MipLodBias = -1024; // min 11-bit signed
            flags.MaxAnisotropy = 16;
        }

        Assert.True(flags.IsAnisotropic);
        Assert.False(flags.IsZero);
        Assert.Equal(TestFilterMode.Anisotropic, flags.Mode);
        Assert.Equal(TestSignedBiasMode.NegativeTwo, flags.BiasMode);
        Assert.Equal(-1024, flags.MipLodBias);
        Assert.Equal((byte)16, flags.MaxAnisotropy);

        // Expected raw layout:
        // bit 0: 1 (0x1)
        // bits 1..2: 2 (0b10 << 1 = 0x4)
        // bits 3..4: -2 = 0b10 (0b10 << 3 = 0x10)
        // bits 5..15: -1024 = 0x400 (0x400 << 5 = 0x8000)
        // bits 24..31: 16 = 0x10 (0x10 << 24 = 0x10000000)
        Assert.Equal(0x10008015u, flags.RawValue);

        // Test positive max 11-bit signed (1023) and negative -4
        flags.MipLodBias = 1023;
        Assert.Equal(1023, flags.MipLodBias);
        flags.MipLodBias = -4;
        Assert.Equal(-4, flags.MipLodBias);

        // Other fields remain intact after overwriting MipLodBias
        Assert.True(flags.IsAnisotropic);
        Assert.False(flags.IsZero);
        Assert.Equal(TestFilterMode.Anisotropic, flags.Mode);
        Assert.Equal(TestSignedBiasMode.NegativeTwo, flags.BiasMode);
        Assert.Equal((byte)16, flags.MaxAnisotropy);

        // Clear bool bit
        flags.IsAnisotropic = false;
        Assert.False(flags.IsAnisotropic);
        Assert.Equal(TestFilterMode.Anisotropic, flags.Mode);

        // Formatting
        Assert.Equal(
            "TestD3D12SamplerFlags(IsAnisotropic: False, Mode: Anisotropic, BiasMode: NegativeTwo, MipLodBias: -4, MaxAnisotropy: 16)",
            flags.ToString());

        Span<char> buf = stackalloc char[256];
        Assert.True(flags.TryFormat(buf, out var cw));
        Assert.Equal(flags.ToString(), new string(buf[..cw]));

        Span<byte> utf8Buf = stackalloc byte[256];
        Assert.True(flags.TryFormat(utf8Buf, out var bw));
        Assert.Equal(flags.ToString(), Encoding.UTF8.GetString(utf8Buf[..bw]));
    }

    [Fact]
    public void HighBitSignedUnderlyingEnum_EscapedMembersAndAccessorVisibility_WorkInCheckedContext()
    {
        checked
        {
            var high = TestHighBitAndKeywordBitfield.CreateWithHighFlag();
            Assert.False(high.IsZero);
            Assert.Equal(0x80000000u, high.RawValue);
            Assert.Equal(TestHighBitIntEnum.HighFlag, high.FullFlags);

            var fromRaw = TestHighBitAndKeywordBitfield.FromRaw(0x80000000u);
            Assert.Equal(TestHighBitIntEnum.HighFlag, fromRaw.FullFlags);
        }

        var escaped = TestEscapedAndNestedEnumBitfield.Zero;
        Assert.True(escaped.IsZero);
        escaped.@event = 0xA;
        escaped.Mode = TestGenericEnumHolder<int>.NestedMode.On;
        Assert.False(escaped.IsZero);
        Assert.Equal((byte)0xA, escaped.@event);
        Assert.Equal(TestGenericEnumHolder<int>.NestedMode.On, escaped.Mode);
    }

    [Fact]
    public void ReadonlyTcpFlags_InitWithBitwiseAndUtf8Formatting_WorkCorrectly()
    {
        static T BitwiseOr<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a | b;
        static T BitwiseAnd<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a & b;
        static T BitwiseXor<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a ^ b;
        static T BitwiseNot<T>(T a) where T : IBitwiseOperators<T, T, T> => ~a;
        static bool GenericEquals<T>(T a, T b) where T : IEquatable<T>, IEqualityOperators<T, T, bool> => a.Equals(b) && a == b && !(a != b);
        static bool GenericUtf8<T>(T v, Span<byte> dest, out int written) where T : IUtf8SpanFormattable => v.TryFormat(dest, out written, default, null);

        Assert.Equal(2, Unsafe.SizeOf<TestTcpFlags>());

        var syn = new TestTcpFlags { Syn = true, DataOffset = 5 };
        var ack = new TestTcpFlags { Ack = true };
        var synAck = BitwiseOr(syn, ack);

        Assert.True(synAck.Syn);
        Assert.True(synAck.Ack);
        Assert.False(synAck.Fin);
        Assert.Equal((byte)5, synAck.DataOffset);
        Assert.Equal((ushort)0x500A, (ushort)synAck);

        var withFin = synAck with { Fin = true };
        Assert.True(withFin.Fin);
        Assert.True(withFin.Syn);
        Assert.True(withFin.Ack);
        Assert.Equal((ushort)0x500B, withFin.RawValue);

        Assert.True(GenericEquals(BitwiseAnd(withFin, ack), ack));
        Assert.True(GenericEquals(BitwiseXor(withFin, synAck), new TestTcpFlags { Fin = true }));
        checked
        {
            Assert.Equal((ushort)0xFFFF, BitwiseNot(TestTcpFlags.Zero).RawValue);
        }

        // Explicit conversion round-trip & FromRaw
        var fromRaw = TestTcpFlags.FromRaw(0x500B);
        Assert.True(GenericEquals(withFin, fromRaw));
        Assert.True(GenericEquals(withFin, (TestTcpFlags)0x500B));
        Assert.Equal(withFin.GetHashCode(), fromRaw.GetHashCode());

        // IUtf8SpanFormattable
        Span<byte> utf8 = stackalloc byte[128];
        Assert.True(GenericUtf8(synAck, utf8, out var bw));
        Assert.Equal(
            "TestTcpFlags(Fin: False, Syn: True, Rst: False, Ack: True, DataOffset: 5)",
            Encoding.UTF8.GetString(utf8[..bw]));
    }

    [Fact]
    public void WideBitfield64AndAliasedByteRegister_WorkCorrectly()
    {
        Assert.Equal(8, Unsafe.SizeOf<TestWideBitfield64>());
        Assert.Equal(1, Unsafe.SizeOf<TestAliasedByteRegister>());

        var wide = new TestWideBitfield64
        {
            Active = true,
            Index = 0xABCDEu,
            SignedDelta = -123456L,
            HighTag = 0xF0E1D2UL
        };

        Assert.True(wide.Active);
        Assert.Equal(0xABCDEu, wide.Index);
        Assert.Equal(-123456L, wide.SignedDelta);
        Assert.Equal(0xF0E1D2UL, wide.HighTag);

        // Aliased overlapping byte register
        var reg = TestAliasedByteRegister.FromRaw(0xF5);
        Assert.Equal((byte)0xF5, reg.FullByte);
        Assert.Equal((byte)0x5, reg.LowNibble);
        Assert.Equal((sbyte)-1, reg.HighSignedNibble);

        reg.HighSignedNibble = -8; // 0b1000
        Assert.Equal((byte)0x85, reg.FullByte);
        Assert.Equal((sbyte)-8, reg.HighSignedNibble);
        Assert.Equal((byte)0x5, reg.LowNibble);

        checked
        {
            Assert.Equal((byte)0x7A, (~reg).RawValue);
        }
    }

    [Fact]
    public async Task SafeCompilationAndAnalyzerZeroDiagnostics_WorkCleanly()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace SafeBitfieldNs;

            [Bitfield<uint>]
            public readonly partial struct PacketHeader
            {
                [Bits(3)] public partial byte Version { get; init; }
                [Bits]    public partial bool Compressed { get; init; }
                [Bits(12)] public partial short SequenceDelta { get; init; }
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var compilation = CreateCompilation(source, allowUnsafe: false);
        GeneratorDriver driver = CSharpGeneratorDriver.Create([new BitfieldGenerator().AsSourceGenerator()]);
        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out var updated, out var genDiags, ct);

        Assert.Empty(genDiags);
        Assert.Empty(updated.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
        Assert.Single(driver.GetRunResult().GeneratedTrees);

        var analyzerDiags = await updated
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Empty(analyzerDiags);
    }

    [Fact]
    public async Task Analyzer_ReportsAllInvalidBitfieldDiagnostics_AndGeneratorSkipsSafely()
    {
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<int>]
            public partial struct SignedStorageBitfield
            {
                [Bits(1)] public partial bool Flag { get; set; }
            }

            [Bitfield<uint>]
            public partial struct EmptyBitfield;

            [Bitfield<uint>]
            [StructLayout(LayoutKind.Sequential)]
            public partial struct ManualLayoutAndFieldBitfield
            {
                public uint ManualField;
                [Bits(1)] public partial bool Flag { get; set; }
            }

            [Bitfield<uint>]
            public partial struct BadMembersBitfield
            {
                [Bits(1)] public partial string BadType { get; set; }
                [Bits(1)] public partial ref int RefProp { get; }
                [Bits(1)] public partial int NoGetter { set; }
                [Bits(1)] public partial bool RawValue { get; set; }
                [Bits(1)] public bool NotPartial { get; set; }
            }

            [Bitfield<byte>]
            public partial struct BadRangesBitfield
            {
                [Bits(0)] public partial byte ZeroWidth { get; set; }
                [Bits(2)] public partial bool WideBool { get; set; }
                [Bits(10)] public partial byte TooWideForByteProp { get; set; }
                [Bits(1, Offset = -2)] public partial bool NegativeOffset { get; set; }
                [Bits(4, Offset = 6)] public partial byte ExceedsStorage { get; set; }
                [Bits(4, Offset = int.MaxValue)] public partial byte OverflowOffset { get; set; }
            }

            [Bitfield<uint>]
            public readonly partial struct ReadOnlyWithMutableSetBitfield
            {
                [Bits(4)] public partial byte BadMutableProp { get; set; }
            }

            [Bitfield<uint>]
            public partial struct OverlappingBitfield
            {
                [Bits(8, Offset = 0)] public partial byte First { get; set; }
                [Bits(4, Offset = 4)] public partial byte Second { get; set; }
            }
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        Assert.Contains(diagnostics, static d => d.Id == "FFI0017"); // SignedStorageBitfield
        Assert.Contains(diagnostics, static d => d.Id == "FFI0019"); // EmptyBitfield
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "FFI0018")); // [StructLayout] + ManualField
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "FFI0020")); // BadType, RefProp, NoGetter, RawValue, NotPartial, BadMutableProp
        Assert.Equal(6, diagnostics.Count(static d => d.Id == "FFI0021")); // ZeroWidth, WideBool, TooWideForByteProp, NegativeOffset, ExceedsStorage, OverflowOffset
        Assert.Contains(diagnostics, static d => d.Id == "FFI0022"); // OverlappingBitfield

        Assert.Empty(RunGenerators(source, new BitfieldGenerator()).GeneratedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesBitfieldGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Bitfield<uint>]
            public partial struct Flags
            {
                [Bits(1)] public partial bool Enabled { get; set; }
                [Bits(7)] public partial byte Level { get; set; }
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
                [Bits(1)] public partial bool Enabled { get; set; }
                [Bits(7)] public partial byte Level { get; set; }
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<BitfieldGenerator>(initialSource, updatedSource);
    }
}
