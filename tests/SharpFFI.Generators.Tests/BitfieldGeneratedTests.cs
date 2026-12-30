using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Annotations;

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
    public static TestHighBitAndKeywordBitfield CreateWithHighFlag()
    {
        var value = Zero;
        value.FullFlags = TestHighBitIntEnum.HighFlag;
        return value;
    }

    [Bits(32, Offset = 0)]
    public partial TestHighBitIntEnum FullFlags { get; private set; }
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

public sealed class BitfieldGeneratedTests
{
    private static T BitwiseAnd<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a & b;

    private static T BitwiseNot<T>(T a) where T : IBitwiseOperators<T, T, T> => ~a;

    private static T BitwiseOr<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a | b;

    private static T BitwiseXor<T>(T a, T b) where T : IBitwiseOperators<T, T, T> => a ^ b;

    private static bool GenericEquals<T>(T a, T b) where T : IEquatable<T>, IEqualityOperators<T, T, bool> => a.Equals(b) && a == b && !(a != b);

    private static bool GenericUtf8<T>(T value, Span<byte> destination, out int written) where T : IUtf8SpanFormattable => value.TryFormat(destination, out written, default, null);

    [Fact]
    public void SizeOf_ByteUShortUIntAndULongBitfields_MatchesBackingStorageSize()
    {
        // Arrange & Act
        var byteSize = Unsafe.SizeOf<TestAliasedByteRegister>();
        var ushortSize = Unsafe.SizeOf<TestTcpFlags>();
        var uintSize = Unsafe.SizeOf<TestD3D12SamplerFlags>();
        var ulongSize = Unsafe.SizeOf<TestWideBitfield64>();

        // Assert
        Assert.Equal(sizeof(byte), byteSize);
        Assert.Equal(sizeof(ushort), ushortSize);
        Assert.Equal(sizeof(uint), uintSize);
        Assert.Equal(sizeof(ulong), ulongSize);
    }

    [Fact]
    public void Zero_StaticProperty_HasZeroRawValueAndIsZeroTrue()
    {
        // Arrange & Act
        var samplerZero = TestD3D12SamplerFlags.Zero;
        var tcpZero = TestTcpFlags.Zero;

        // Assert
        Assert.Equal(0u, samplerZero.RawValue);
        Assert.True(samplerZero.IsZero);
        Assert.Equal((ushort)0, tcpZero.RawValue);
        Assert.True(tcpZero.IsZero);
    }

    [Fact]
    public void PackingAndSignExtension_MixedFieldsInCheckedContext_PackExpectedRawValueAndPreserveNeighbors()
    {
        // Arrange
        var flags = TestD3D12SamplerFlags.Zero;

        // Act
        checked
        {
            flags.IsAnisotropic = true;
            flags.Mode = TestFilterMode.Anisotropic;
            flags.BiasMode = TestSignedBiasMode.NegativeTwo;
            flags.MipLodBias = -1024;
            flags.MaxAnisotropy = 16;
        }

        var initialRaw = flags.RawValue;
        var minSignedBias = flags.MipLodBias;

        flags.MipLodBias = 1023;
        var maxSignedBias = flags.MipLodBias;

        flags.MipLodBias = -4;
        flags.IsAnisotropic = false;

        // Assert
        Assert.Equal(0x10008015u, initialRaw);
        Assert.Equal(-1024, minSignedBias);
        Assert.Equal(1023, maxSignedBias);
        Assert.Equal(-4, flags.MipLodBias);
        Assert.False(flags.IsAnisotropic);
        Assert.False(flags.IsZero);
        Assert.Equal(TestFilterMode.Anisotropic, flags.Mode);
        Assert.Equal(TestSignedBiasMode.NegativeTwo, flags.BiasMode);
        Assert.Equal((byte)16, flags.MaxAnisotropy);
    }

    [Fact]
    public void HighBitSignedUnderlyingEnum_FullWidthInCheckedContext_RoundTripsWithoutOverflow()
    {
        // Arrange
        const uint rawHighBit = 0x80000000u;

        // Act
        TestHighBitAndKeywordBitfield created;
        TestHighBitAndKeywordBitfield fromRaw;
        checked
        {
            created = TestHighBitAndKeywordBitfield.CreateWithHighFlag();
            fromRaw = TestHighBitAndKeywordBitfield.FromRaw(rawHighBit);
        }

        // Assert
        Assert.False(created.IsZero);
        Assert.Equal(rawHighBit, created.RawValue);
        Assert.Equal(TestHighBitIntEnum.HighFlag, created.FullFlags);
        Assert.Equal(TestHighBitIntEnum.HighFlag, fromRaw.FullFlags);
    }

    [Fact]
    public void EscapedKeywordPropertyAndNestedGenericEnum_SetAndGet_RoundTripValues()
    {
        // Arrange
        var escaped = TestEscapedAndNestedEnumBitfield.Zero;

        // Act
        escaped.@event = 0xA;
        escaped.Mode = TestGenericEnumHolder<int>.NestedMode.On;

        // Assert
        Assert.False(escaped.IsZero);
        Assert.Equal((byte)0xA, escaped.@event);
        Assert.Equal(TestGenericEnumHolder<int>.NestedMode.On, escaped.Mode);
    }

    [Fact]
    public void ReadOnlyBitfield_InitAndWithExpression_ConstructAndCloneExpectedBits()
    {
        // Arrange
        var syn = new TestTcpFlags { Syn = true, DataOffset = 5 };
        var ack = new TestTcpFlags { Ack = true };

        // Act
        var synAck = BitwiseOr(syn, ack);
        var withFin = synAck with { Fin = true };

        // Assert
        Assert.True(synAck.Syn);
        Assert.True(synAck.Ack);
        Assert.False(synAck.Fin);
        Assert.Equal((byte)5, synAck.DataOffset);
        Assert.Equal((ushort)0x500A, (ushort)synAck);
        Assert.True(withFin.Fin);
        Assert.True(withFin.Syn);
        Assert.True(withFin.Ack);
        Assert.Equal((ushort)0x500B, withFin.RawValue);
    }

    [Fact]
    public void BitwiseAndConversionOperators_GenericBitwiseAndExplicitCasts_CombineInvertAndRoundTripInCheckedContext()
    {
        // Arrange
        var synAck = new TestTcpFlags { Syn = true, Ack = true, DataOffset = 5 };
        var ack = new TestTcpFlags { Ack = true };
        var withFin = synAck with { Fin = true };

        // Act
        var masked = BitwiseAnd(withFin, ack);
        var xored = BitwiseXor(withFin, synAck);
        TestTcpFlags invertedZero;
        checked
        {
            invertedZero = BitwiseNot(TestTcpFlags.Zero);
        }

        var fromRaw = TestTcpFlags.FromRaw(0x500B);
        var castFromRaw = (TestTcpFlags)0x500B;

        // Assert
        Assert.True(GenericEquals(masked, ack));
        Assert.True(GenericEquals(xored, new TestTcpFlags { Fin = true }));
        Assert.Equal((ushort)0xFFFF, invertedZero.RawValue);
        Assert.True(GenericEquals(withFin, fromRaw));
        Assert.True(GenericEquals(withFin, castFromRaw));
    }

    [Fact]
    public void EqualityAndHashCode_TypedBoxedAndOperators_CompareUnderlyingRawValue()
    {
        // Arrange
        var a = TestTcpFlags.FromRaw(0x500B);
        var b = new TestTcpFlags(0x500B);
        var c = TestTcpFlags.FromRaw(0x0002);

        // Act
        var typedEquals = GenericEquals(a, b);
        var boxedEquals = a.Equals((object)b);
        var boxedDifferent = a.Equals((object)c);
        var wrongType = a.Equals((object)"not flags");

        // Assert
        Assert.True(typedEquals);
        Assert.True(boxedEquals);
        Assert.False(boxedDifferent);
        Assert.False(wrongType);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.True(a != c);
    }

    [Fact]
    public void WideBitfield64_UnsignedAndSignedFieldsAcross64Bits_PackAndUnpackAccurately()
    {
        // Arrange & Act
        var wide = new TestWideBitfield64
        {
            Active = true,
            Index = 0xABCDEu,
            SignedDelta = -123456L,
            HighTag = 0xF0E1D2UL
        };

        // Assert
        Assert.True(wide.Active);
        Assert.Equal(0xABCDEu, wide.Index);
        Assert.Equal(-123456L, wide.SignedDelta);
        Assert.Equal(0xF0E1D2UL, wide.HighTag);
    }

    [Fact]
    public void OverlappingBitfield_AliasedViews_ReflectMutationsAcrossSharedBitsAndInvertInCheckedContext()
    {
        // Arrange
        var reg = TestAliasedByteRegister.FromRaw(0xF5);

        // Act
        var initialFull = reg.FullByte;
        var initialLow = reg.LowNibble;
        var initialHighSigned = reg.HighSignedNibble;
        reg.HighSignedNibble = -8;
        byte invertedRaw;
        checked
        {
            invertedRaw = (~reg).RawValue;
        }

        // Assert
        Assert.Equal((byte)0xF5, initialFull);
        Assert.Equal((byte)0x5, initialLow);
        Assert.Equal((sbyte)-1, initialHighSigned);
        Assert.Equal((byte)0x85, reg.FullByte);
        Assert.Equal((sbyte)-8, reg.HighSignedNibble);
        Assert.Equal((byte)0x5, reg.LowNibble);
        Assert.Equal((byte)0x7A, invertedRaw);
    }

    [Fact]
    public void Formatting_ToStringAndUtf16AndUtf8TryFormat_FormatAllFieldNamesAndValues()
    {
        // Arrange
        var sampler = new TestD3D12SamplerFlags
        {
            IsAnisotropic = false,
            Mode = TestFilterMode.Anisotropic,
            BiasMode = TestSignedBiasMode.NegativeTwo,
            MipLodBias = -4,
            MaxAnisotropy = 16
        };
        var synAck = new TestTcpFlags { Syn = true, Ack = true, DataOffset = 5 };
        Span<char> charBuf = stackalloc char[256];
        Span<byte> samplerUtf8 = stackalloc byte[256];
        Span<byte> tcpUtf8 = stackalloc byte[128];

        // Act
        var samplerText = sampler.ToString();
        var formattableText = ((IFormattable)synAck).ToString(null, CultureInfo.InvariantCulture);
        var charOk = sampler.TryFormat(charBuf, out var cw);
        var samplerUtf8Ok = sampler.TryFormat(samplerUtf8, out var bw);
        var tcpUtf8Ok = GenericUtf8(synAck, tcpUtf8, out var tcpBw);

        // Assert
        Assert.Equal(
            "TestD3D12SamplerFlags(IsAnisotropic: False, Mode: Anisotropic, BiasMode: NegativeTwo, MipLodBias: -4, MaxAnisotropy: 16)",
            samplerText);
        Assert.True(charOk);
        Assert.Equal(samplerText, new string(charBuf[..cw]));
        Assert.True(samplerUtf8Ok);
        Assert.Equal(samplerText, Encoding.UTF8.GetString(samplerUtf8[..bw]));
        Assert.True(tcpUtf8Ok);
        Assert.Equal(
            "TestTcpFlags(Fin: False, Syn: True, Rst: False, Ack: True, DataOffset: 5)",
            Encoding.UTF8.GetString(tcpUtf8[..tcpBw]));
        Assert.Equal("TestTcpFlags(Fin: False, Syn: True, Rst: False, Ack: True, DataOffset: 5)", formattableText);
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
