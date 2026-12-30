using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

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
    public static TestReadOnlySizedUnion FromPrivateByte(byte value) => FromPrivateFirstByte(value);

    public partial uint Code { get; init; }

    public partial double Ratio { get; }

    public partial ref readonly InlineBuffer8<byte> Bytes8 { get; }

    internal partial ushort InternalTag { get; }

    private partial byte PrivateFirstByte { get; }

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

public sealed class CUnionGeneratedTests
{
    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, IEqualityOperators<T, T, bool> =>
        left.Equals(right) && left == right && !(left != right);

    private static bool GenericFormatUtf8<T>(T value, Span<byte> destination, out int written)
        where T : IUtf8SpanFormattable =>
        value.TryFormat(destination, out written, default, null);

    private static void AssertTailZero(ReadOnlySpan<byte> bytes, int payloadSize)
    {
        for (var i = payloadSize; i < bytes.Length; i++)
        {
            Assert.Equal((byte)0, bytes[i]);
        }
    }

    [Fact]
    public void SizeOf_ImplicitUnion_MatchesLargestMember()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<TestIpAddressUnion>();

        // Assert
        Assert.Equal(16, size);
    }

    [Fact]
    public void SizeOf_ExplicitSizeUnions_MatchesConfiguredSize()
    {
        // Arrange & Act
        var size32 = Unsafe.SizeOf<TestReadOnlySizedUnion>();
        var size64 = Unsafe.SizeOf<TestCacheLineUnion64>();

        // Assert
        Assert.Equal(32, size32);
        Assert.Equal(64, size64);
    }

    [Fact]
    public void SizeOf_PointerUnions_MatchesPointerAndUInt64Width()
    {
        // Arrange & Act
        var ptrUnionSize = Unsafe.SizeOf<TestPointerUnion>();
        var roPtrUnionSize = Unsafe.SizeOf<TestReadOnlyPointerUnion>();

        // Assert
        Assert.Equal(Unsafe.SizeOf<nint>(), ptrUnionSize);
        Assert.Equal(sizeof(ulong), roPtrUnionSize);
    }

    [Fact]
    public void FromMember_FullWidthBuffer_OverlaysAllPropertiesAtOffsetZero()
    {
        // Arrange
        var full = default(InlineBuffer16<byte>);
        for (var i = 0; i < 16; i++)
        {
            full[i] = (byte)(0xA0 + i);
        }

        // Act
        var union = TestIpAddressUnion.FromV6(in full);

        // Assert
        Assert.Equal(0xA3A2A1A0u, union.V4);
        Assert.Equal(0xA7A6A5A4A3A2A1A0UL, union.Low64);
        Assert.Equal(0xA7A6A5A4A3A2A1A0UL, union.Low64ReadOnly);
        Assert.False(union.IsZero);
    }

    [Fact]
    public void RefPropertyAndSpanAccessors_MutableUnion_ModifySharedMemoryInPlace()
    {
        // Arrange
        var union = TestIpAddressUnion.FromV4(0x7F00_0001u);

        // Act
        union.Low64 = 0x1122_3344_5566_7788UL;
        var v4AfterLow64Write = union.V4;
        union.AsV6Ref()[15] = 0xFE;
        union.AsBytes()[0] = 0x00;

        // Assert
        Assert.Equal(0x5566_7788u, v4AfterLow64Write);
        Assert.Equal(0x5566_7700u, union.V4);
        Assert.Equal((byte)0xFE, union.AsReadOnlyBytes()[15]);
        Assert.Equal((byte)0x00, union.V6[0]);
    }

    [Fact]
    public void FromMember_SmallerMember_ZeroesTrailingBytes()
    {
        // Arrange
        const uint ipv4 = 0x7F00_0001u;

        // Act
        var union = TestIpAddressUnion.FromV4(ipv4);

        // Assert
        Assert.Equal(ipv4, union.V4);
        AssertTailZero(union.AsReadOnlyBytes(), sizeof(uint));
    }

    [Fact]
    public void ReadOnlySizedUnion_FromCode_OverlaysPublicInternalAndPrivateViews()
    {
        // Arrange
        const uint code = 0xDEAD_BEEFu;

        // Act
        var union = TestReadOnlySizedUnion.FromCode(code);

        // Assert
        Assert.False(union.IsZero);
        Assert.Equal(code, union.Code);
        Assert.Equal((ushort)0xBEEFu, union.InternalTag);
        Assert.Equal((byte)0xEF, union.ReadPrivateFirstByte());
        Assert.Equal((byte)0xDE, union.Bytes8[3]);
        Assert.Equal(code, union.AsCodeRef());
        AssertTailZero(union.AsReadOnlyBytes(), sizeof(uint));
    }

    [Fact]
    public void ReadOnlySizedUnion_InitAccessor_InitializesOverlay()
    {
        // Arrange
        const uint expected = 0x1234_5678u;

        // Act
        var union = new TestReadOnlySizedUnion { Code = expected };

        // Assert
        Assert.Equal(expected, union.Code);
    }

    [Fact]
    public void ReadOnlySizedUnion_PrivateMemberFactory_ZeroExtendsToFullUnion()
    {
        // Arrange
        const byte expected = 0x5A;

        // Act
        var union = TestReadOnlySizedUnion.FromPrivateByte(expected);

        // Assert
        Assert.Equal(expected, union.ReadPrivateFirstByte());
        Assert.Equal((uint)expected, union.Code);
    }

    [Fact]
    public void ZeroAndIsZero_GeneratedProperty_DetectsZeroAndNonZeroPayloads()
    {
        // Arrange
        var zeroReadOnly = TestReadOnlySizedUnion.Zero;
        var zeroScalar = TestScalarUnion.Zero;

        // Act
        var nonZeroScalar = TestScalarUnion.FromIntValue(42);

        // Assert
        Assert.True(zeroReadOnly.IsZero);
        Assert.True(zeroScalar.IsZero);
        Assert.False(nonZeroScalar.IsZero);
    }

    [Fact]
    public void Clear_NonZeroMutableUnion_ResetsAllBytesToZero()
    {
        // Arrange
        var union = TestIpAddressUnion.FromV4(0x1122_3344u);

        // Act
        union.Clear();

        // Assert
        Assert.Equal(TestIpAddressUnion.Zero, union);
        Assert.True(union.IsZero);
    }

    [Fact]
    public unsafe void PointerUnion_FromRawPointerAndOutFactory_OverlaysAddressAndFormatsHex()
    {
        // Arrange
        var local = 42;
        var expectedText = $"TestPointerUnion(RawPointer: 0x{(nuint)(&local):X}, Address: {(nint)(&local)}, Callback: 0x{(nuint)(&local):X})";

        // Act
        var ptrUnion = TestPointerUnion.FromRawPointer(&local);
        TestPointerUnion.FromRawPointer(&local, out var ptrOut);

        // Assert
        Assert.Equal((nint)(&local), ptrUnion.Address);
        Assert.Equal(42, *(int*)ptrUnion.RawPointer);
        Assert.Equal((nint)(&local), ptrOut.Address);
        Assert.Equal(expectedText, ptrUnion.ToString());
    }

    [Fact]
    public unsafe void ReadOnlyPointerUnion_FromRawPointer_OverlaysRawBitsAndFormatsHex()
    {
        // Arrange
        var local = 99;
        var expectedText = $"TestReadOnlyPointerUnion(RawPointer: 0x{(nuint)(&local):X}, RawBits: {(ulong)(nuint)(&local)})";

        // Act
        var roPtrUnion = TestReadOnlyPointerUnion.FromRawPointer(&local);

        // Assert
        Assert.Equal((ulong)(nuint)(&local), roPtrUnion.RawBits);
        Assert.Equal(99, *(int*)roPtrUnion.RawPointer);
        Assert.Equal(expectedText, roPtrUnion.ToString());
    }

    [Fact]
    public void KeywordAndPrivateSetterUnion_MutationViaPrivateSetter_UpdatesEscapedAndInternalProperties()
    {
        // Arrange
        var union = TestKeywordAndAccessorUnion.Zero;
        Assert.True(union.IsZero);

        // Act
        union.SetInt(123);

        // Assert
        Assert.False(union.IsZero);
        Assert.Equal(123, union.@int);
        Assert.Equal(123u, union.Raw);
    }

    [Fact]
    public void EqualityAndGetHashCode_IdenticalAndDistinctPayloads_CompareFullByteRepresentation()
    {
        // Arrange
        var a = TestIpAddressUnion.FromV4(0x1122_3344u);
        var b = TestIpAddressUnion.FromV4(0x1122_3344u);
        var c = TestIpAddressUnion.FromV4(0x5566_7788u);

        // Act
        var byRefEqual = a.Equals(in b);
        var boxedEqual = a.Equals((object)b);
        var genericEqual = GenericEquals(a, b);

        // Assert
        Assert.True(byRefEqual);
        Assert.True(boxedEqual);
        Assert.True(genericEqual);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.True(a != c);
        Assert.False(a == c);
        Assert.NotEqual(a.GetHashCode(), c.GetHashCode());
        Assert.False(a.Equals(null));
    }

    [Fact]
    public void CopyToAndTryCopyTo_ExactAndShortBuffers_CopyBytesOrReturnFalse()
    {
        // Arrange
        var union = TestIpAddressUnion.FromV4(0x1122_3344u);
        Span<byte> copyDest = stackalloc byte[16];
        Span<byte> tryDest = stackalloc byte[16];
        Span<byte> shortDest = stackalloc byte[4];

        // Act
        union.CopyTo(copyDest);
        var copiedOk = union.TryCopyTo(tryDest);
        var copiedShort = union.TryCopyTo(shortDest);

        // Assert
        Assert.True(copiedOk);
        Assert.False(copiedShort);
        Assert.True(copyDest.SequenceEqual(union.AsReadOnlyBytes()));
        Assert.True(tryDest.SequenceEqual(union.AsReadOnlyBytes()));
    }

    [Fact]
    public void FromBytesAndTryFromBytes_ValidAndShortSpans_RoundTripOrReturnFalse()
    {
        // Arrange
        var original = TestIpAddressUnion.FromV4(0x1122_3344u);
        Span<byte> bytes = stackalloc byte[16];
        original.CopyTo(bytes);

        // Act
        var roundTrip = TestIpAddressUnion.FromBytes(bytes);
        var parsedOk = TestIpAddressUnion.TryFromBytes(bytes, out var parsed);
        var parsedShort = TestIpAddressUnion.TryFromBytes(bytes[..8], out var tooShort);

        // Assert
        Assert.Equal(original, roundTrip);
        Assert.True(parsedOk);
        Assert.Equal(original, parsed);
        Assert.False(parsedShort);
        Assert.Equal(TestIpAddressUnion.Zero, tooShort);
    }

    [Fact]
    public void ToString_MutableAndReadOnlyUnions_FormatsAllOverlaidMembers()
    {
        // Arrange
        var ip = TestIpAddressUnion.FromV4(0x7F00_0001u);
        var ro = TestReadOnlySizedUnion.FromCode(0xDEAD_BEEFu);

        // Act
        var ipText = ip.ToString();
        var roText = ro.ToString();

        // Assert
        Assert.Equal(
            $"TestIpAddressUnion(V4: {0x7F00_0001u}, V6: {ip.V6}, Low64: {0x7F00_0001UL}, Low64ReadOnly: {0x7F00_0001UL})",
            ipText);
        Assert.Equal(
            $"TestReadOnlySizedUnion(Code: {0xDEAD_BEEFu}, Ratio: {ro.Ratio}, Bytes8: {ro.Bytes8}, InternalTag: {ro.InternalTag}, PrivateFirstByte: {ro.ReadPrivateFirstByte()})",
            roText);
    }

    [Fact]
    public void TryFormat_CharSpanOnNonUtf8Union_FormatsOrRejectsShortDestination()
    {
        // Arrange
        var union = TestIpAddressUnion.FromV4(0x1122_3344u);
        Span<char> charBuf = stackalloc char[128];

        // Act
        var formatted = union.TryFormat(charBuf, out var charsWritten);
        var shortFormatted = union.TryFormat(charBuf[..4], out _);

        // Assert
        Assert.True(formatted);
        Assert.Equal(union.ToString(), new string(charBuf[..charsWritten]));
        Assert.False(shortFormatted);
    }

    [Fact]
    public void TryFormat_ScalarUnionCharAndUtf8Spans_FormatsOrRejectsShortDestination()
    {
        // Arrange
        var scalar = TestScalarUnion.FromIntValue(42);
        Span<char> charBuf = stackalloc char[128];
        Span<byte> utf8Buf = stackalloc byte[128];
        Span<byte> genericUtf8Buf = stackalloc byte[128];

        // Act
        var charOk = scalar.TryFormat(charBuf, out var cw);
        var utf8Ok = scalar.TryFormat(utf8Buf, out var bw);
        var genericUtf8Ok = GenericFormatUtf8(scalar, genericUtf8Buf, out var gbw);
        var shortUtf8Ok = scalar.TryFormat(utf8Buf[..4], out _);

        // Assert
        Assert.True(charOk);
        Assert.Equal(scalar.ToString(), new string(charBuf[..cw]));
        Assert.True(utf8Ok);
        Assert.Equal(scalar.ToString(), Encoding.UTF8.GetString(utf8Buf[..bw]));
        Assert.True(genericUtf8Ok);
        Assert.Equal(scalar.ToString(), Encoding.UTF8.GetString(genericUtf8Buf[..gbw]));
        Assert.False(shortUtf8Ok);
    }

    [Fact]
    [SkipLocalsInit]
    public void OutFactory_1ByteAnd2ByteMembersIn64ByteUnion_ZeroEveryTrailingByteOverDirtyStack()
    {
        // Arrange
        Span<byte> dirty64 = stackalloc byte[64];
        ref var inPlace64 = ref Unsafe.As<byte, TestCacheLineUnion64>(ref MemoryMarshal.GetReference(dirty64));

        // Act
        dirty64.Fill(0xEE);
        var byVal1 = TestCacheLineUnion64.FromByteVal(0xAB);
        TestCacheLineUnion64.FromByteVal(0xAB, out inPlace64);
        var byte1Snapshot = inPlace64;

        dirty64.Fill(0xEE);
        var byVal2 = TestCacheLineUnion64.FromUShortVal(0xCAFE);
        TestCacheLineUnion64.FromUShortVal(0xCAFE, out inPlace64);

        // Assert
        Assert.Equal(byVal1, byte1Snapshot);
        Assert.Equal((byte)0xAB, byte1Snapshot.ByteVal);
        AssertTailZero(byte1Snapshot.AsReadOnlyBytes(), sizeof(byte));

        Assert.Equal(byVal2, inPlace64);
        Assert.Equal((ushort)0xCAFE, inPlace64.UShortVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(ushort));
    }

    [Fact]
    [SkipLocalsInit]
    public void OutFactory_4ByteAnd8ByteMembersIn64ByteUnion_ZeroEveryTrailingByteOverDirtyStack()
    {
        // Arrange
        Span<byte> dirty64 = stackalloc byte[64];
        ref var inPlace64 = ref Unsafe.As<byte, TestCacheLineUnion64>(ref MemoryMarshal.GetReference(dirty64));

        // Act
        dirty64.Fill(0xEE);
        var byVal4 = TestCacheLineUnion64.FromUIntVal(0xDEAD_BEEFu);
        TestCacheLineUnion64.FromUIntVal(0xDEAD_BEEFu, out inPlace64);
        var uint4Snapshot = inPlace64;

        dirty64.Fill(0xEE);
        var byVal8 = TestCacheLineUnion64.FromULongVal(0x0123_4567_89AB_CDEFUL);
        TestCacheLineUnion64.FromULongVal(0x0123_4567_89AB_CDEFUL, out inPlace64);

        // Assert
        Assert.Equal(byVal4, uint4Snapshot);
        Assert.Equal(0xDEAD_BEEFu, uint4Snapshot.UIntVal);
        AssertTailZero(uint4Snapshot.AsReadOnlyBytes(), sizeof(uint));

        Assert.Equal(byVal8, inPlace64);
        Assert.Equal(0x0123_4567_89AB_CDEFUL, inPlace64.ULongVal);
        AssertTailZero(inPlace64.AsReadOnlyBytes(), sizeof(ulong));
    }

    [Fact]
    [SkipLocalsInit]
    public void OutFactory_16Byte24ByteAnd32ByteMembersIn64ByteUnion_ZeroEveryTrailingByteOverDirtyStack()
    {
        // Arrange
        Span<byte> dirty64 = stackalloc byte[64];
        ref var inPlace64 = ref Unsafe.As<byte, TestCacheLineUnion64>(ref MemoryMarshal.GetReference(dirty64));
        var h128 = new Int128(0x1122_3344_5566_7788UL, 0x99AA_BBCC_DDEE_FF11UL);
        var s24 = new TestStruct24 { A = 11UL, B = 22UL, C = 33UL };
        Span<byte> src32 = stackalloc byte[32];
        src32.Fill(0x5C);
        var half = InlineBuffer32<byte>.FromSpan(src32);

        // Act
        dirty64.Fill(0xEE);
        var byVal16 = TestCacheLineUnion64.FromHeader128(in h128);
        TestCacheLineUnion64.FromHeader128(in h128, out inPlace64);
        var snap16 = inPlace64;

        dirty64.Fill(0xEE);
        var byVal24 = TestCacheLineUnion64.FromPayload24(in s24);
        TestCacheLineUnion64.FromPayload24(in s24, out inPlace64);
        var snap24 = inPlace64;

        dirty64.Fill(0xEE);
        var byVal32 = TestCacheLineUnion64.FromHalf32(in half);
        TestCacheLineUnion64.FromHalf32(in half, out inPlace64);

        // Assert
        Assert.Equal(byVal16, snap16);
        Assert.Equal(h128, snap16.Header128);
        AssertTailZero(snap16.AsReadOnlyBytes(), 16);

        Assert.Equal(byVal24, snap24);
        Assert.Equal(33UL, snap24.Payload24.C);
        AssertTailZero(snap24.AsReadOnlyBytes(), 24);

        Assert.Equal(byVal32, inPlace64);
        Assert.True(inPlace64.AsReadOnlyBytes()[..32].SequenceEqual(src32));
        AssertTailZero(inPlace64.AsReadOnlyBytes(), 32);
    }

    [Fact]
    [SkipLocalsInit]
    public void OutFactory_Full64ByteMemberAndFromBytes_OverwriteAll64DirtyBytes()
    {
        // Arrange
        Span<byte> dirty64 = stackalloc byte[64];
        ref var inPlace64 = ref Unsafe.As<byte, TestCacheLineUnion64>(ref MemoryMarshal.GetReference(dirty64));
        Span<byte> src64 = stackalloc byte[64];
        for (var i = 0; i < 64; i++)
        {
            src64[i] = (byte)(i + 1);
        }

        var full = InlineBuffer64<byte>.FromSpan(src64);

        // Act
        dirty64.Fill(0xEE);
        TestCacheLineUnion64.FromFull64(in full, out inPlace64);
        var snapFull = inPlace64;

        dirty64.Fill(0xEE);
        TestCacheLineUnion64.FromBytes(src64, out inPlace64);

        // Assert
        Assert.True(snapFull.AsReadOnlyBytes().SequenceEqual(src64));
        Assert.True(inPlace64.AsReadOnlyBytes().SequenceEqual(src64));
    }

    [Fact]
    [SkipLocalsInit]
    public void OutFactory_16ByteAnd32ByteUnions_ZeroTrailingBytesOverDirtyStack()
    {
        // Arrange
        Span<byte> dirty16 = stackalloc byte[16];
        dirty16.Fill(0xEE);
        ref var inPlace16 = ref Unsafe.As<byte, TestIpAddressUnion>(ref MemoryMarshal.GetReference(dirty16));

        Span<byte> dirty32 = stackalloc byte[32];
        dirty32.Fill(0xEE);
        ref var inPlace32 = ref Unsafe.As<byte, TestReadOnlySizedUnion>(ref MemoryMarshal.GetReference(dirty32));

        // Act
        TestIpAddressUnion.FromV4(0x7F00_0001u, out inPlace16);
        TestReadOnlySizedUnion.FromCode(0x1357_2468u, out inPlace32);

        // Assert
        Assert.Equal(0x7F00_0001u, inPlace16.V4);
        AssertTailZero(inPlace16.AsReadOnlyBytes(), sizeof(uint));
        Assert.Equal(0x1357_2468u, inPlace32.Code);
        AssertTailZero(inPlace32.AsReadOnlyBytes(), sizeof(uint));
    }
}

[CUnion]
internal partial struct TestKeywordAndAccessorUnion
{
    public partial int @int { get; private set; }

    internal partial uint Raw { get; set; }

    public void SetInt(int value) => @int = value;
}
