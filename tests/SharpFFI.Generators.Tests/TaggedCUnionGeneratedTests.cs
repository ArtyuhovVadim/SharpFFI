using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Generators.Tests;

public enum TestSdlEventType : uint
{
    Quit = 0x100,
    KeyDown = 0x300,
    KeyUp = 0x301,
    MouseMove = 0x400
}

public enum TestZeroBasedKind : byte
{
    ZeroItem = 0,
    FirstItem = 1
}

[TaggedCUnion]
public readonly partial struct TestServiceMessage
{
    public readonly partial struct SyncRequest;

    public readonly partial record struct SyncResponse(uint ReceiveTimeMs, uint SendTimeMs);

    public readonly partial struct Connect;

    public readonly partial struct ConnectAck;
}

[TaggedCUnion]
public readonly partial struct TestPayloadNamedVariantUnion
{
    public readonly partial struct Ping;

    public readonly partial record struct Payload(int Code);
}

[TaggedCUnion<uint>(EnumName = "ScalarKind", HasNone = false)]
public readonly partial struct TestExhaustiveScalarUnion
{
    public readonly partial struct IntValue : IEquatable<IntValue>, ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly int Value;

        public IntValue(int value) => Value = value;

        public override bool Equals(object? obj) => obj is IntValue other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();

        public bool Equals(IntValue other) => Value == other.Value;

        public string ToString(string? format, IFormatProvider? formatProvider) => Value.ToString(format, formatProvider);

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(destination, out charsWritten, format, provider);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(utf8Destination, out bytesWritten, format, provider);
    }

    public readonly partial struct FloatValue : IEquatable<FloatValue>, ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly float Value;

        public FloatValue(float value) => Value = value;

        public override bool Equals(object? obj) => obj is FloatValue other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();

        public bool Equals(FloatValue other) => Value.Equals(other.Value);

        public string ToString(string? format, IFormatProvider? formatProvider) => Value.ToString(format, formatProvider);

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(destination, out charsWritten, format, provider);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(utf8Destination, out bytesWritten, format, provider);
    }
}

[TaggedCUnion<TestSdlEventType>(Layout = TaggedCUnionLayout.Overlay, Size = 24)]
public readonly partial struct TestOverlaySdlEvent
{
    public readonly partial struct Quit;

    public readonly partial struct KeyDown
    {
        public readonly TestSdlEventType EventType;
        public readonly uint Scancode;

        public KeyDown(uint scancode)
        {
            EventType = TestSdlEventType.KeyDown;
            Scancode = scancode;
        }
    }

    [UnionVariant(TestSdlEventType.KeyUp)]
    public readonly partial struct KeyReleased
    {
        public readonly TestSdlEventType EventType;
        public readonly uint Scancode;

        public KeyReleased(uint scancode)
        {
            EventType = 0;
            Scancode = scancode;
        }
    }
}

[TaggedCUnion]
public partial struct TestMutableTaggedCUnion
{
    public readonly partial struct Empty;

    public partial struct Pair
    {
        public int First;
        public int Second;
    }
}

[TaggedCUnion]
public readonly partial struct TestAllEmptyUnion
{
    public readonly partial struct Alpha;

    public readonly partial struct Beta;
}

[TaggedCUnion(Layout = TaggedCUnionLayout.Overlay, Size = 16)]
public readonly partial struct TestAutoEnumOverlayUnion
{
    public readonly partial struct Idle;

    public readonly partial struct Packet
    {
        public readonly VariantType Type;
        public readonly int Code;

        public Packet(int code)
        {
            Type = default;
            Code = code;
        }
    }

    public readonly partial record struct PositionalPacket(VariantType Type, uint Flags);
}

[TaggedCUnion<TestZeroBasedKind>(HasNone = false)]
public readonly partial struct TestExternalZeroVariantUnion
{
    public readonly partial struct ZeroItem;

    public readonly partial record struct FirstItem(int Payload);
}

public sealed class TaggedCUnionGeneratedTests
{
    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, IEqualityOperators<T, T, bool> =>
        left.Equals(right) && left == right && !(left != right);

    private static bool GenericFormatUtf8<T>(T value, Span<byte> destination, out int written)
        where T : IUtf8SpanFormattable =>
        value.TryFormat(destination, out written, default, null);

#if NET11_0_OR_GREATER
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ProbeService(TestServiceMessage msg) => msg switch
    {
        TestServiceMessage.SyncRequest => 1,
        TestServiceMessage.SyncResponse r => (int)(r.ReceiveTimeMs + r.SendTimeMs),
        TestServiceMessage.Connect => 2,
        TestServiceMessage.ConnectAck => 3,
        null => -1
    };

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ProbeExhaustive(TestExhaustiveScalarUnion union) => union switch
    {
        TestExhaustiveScalarUnion.IntValue i => i.Value,
        TestExhaustiveScalarUnion.FloatValue f => (int)f.Value
    };
#endif

    [Fact]
    public void SizeOf_AdjacentUnionWithEmptyVariants_OmitsStorageForEmptyVariants()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<TestServiceMessage>();

        // Assert
        Assert.Equal(12, size);
    }

    [Fact]
    public void SizeOf_AllEmptyVariantsUnion_EqualsSingleDiscriminatorByte()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<TestAllEmptyUnion>();

        // Assert
        Assert.Equal(1, size);
    }

    [Fact]
    public void SizeOf_ExplicitSizedOverlayUnions_MatchesConfiguredSize()
    {
        // Arrange & Act
        var sdlSize = Unsafe.SizeOf<TestOverlaySdlEvent>();
        var autoOverlaySize = Unsafe.SizeOf<TestAutoEnumOverlayUnion>();

        // Assert
        Assert.Equal(24, sdlSize);
        Assert.Equal(16, autoOverlaySize);
    }

    [Fact]
    public void None_DefaultUnionWithHasNoneTrue_ReportsIsNoneAndFormatsNone()
    {
        // Arrange & Act
        var none = TestServiceMessage.None;

        // Assert
        Assert.Equal(TestServiceMessage.VariantType.None, none.Type);
        Assert.True(none.IsNone);
        Assert.False(none.HasValue);
        Assert.Equal("TestServiceMessage.None", none.ToString());
    }

    [Fact]
    public void FromEmptyVariant_ServiceMessage_SetsDiscriminatorAndTryGetValue()
    {
        // Arrange & Act
        var connect = TestServiceMessage.FromConnect();
        TestServiceMessage implicitConnect = new TestServiceMessage.Connect();
        var matchedConnect = connect.TryGetValue(out TestServiceMessage.Connect _);
        var matchedSync = connect.TryGetValue(out TestServiceMessage.SyncResponse _);

        // Assert
        Assert.Equal(connect, implicitConnect);
        Assert.Equal(TestServiceMessage.VariantType.Connect, connect.Type);
        Assert.True(connect.HasValue);
        Assert.True(connect.IsConnect);
        Assert.False(connect.IsSyncResponse);
        Assert.True(matchedConnect);
        Assert.False(matchedSync);
        Assert.Equal("TestServiceMessage.Connect", connect.ToString());
    }

    [Fact]
    public void AsVariantRef_InactiveVariant_ThrowsInvalidOperationException()
    {
        // Arrange
        var connect = TestServiceMessage.FromConnect();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => _ = connect.AsSyncResponseRef());
    }

    [Fact]
    public void ConstructorAndImplicitConversion_PayloadVariant_ExposesCheckedAndUncheckedRefs()
    {
        // Arrange
        var payload = new TestServiceMessage.SyncResponse(100, 250);

        // Act
        var sync = new TestServiceMessage(payload);
        TestServiceMessage implicitSync = payload;
        var extracted = sync.TryGetValue(out TestServiceMessage.SyncResponse parsed);

        // Assert
        Assert.Equal(sync, implicitSync);
        Assert.Equal(TestServiceMessage.VariantType.SyncResponse, sync.Type);
        Assert.True(sync.IsSyncResponse);
        Assert.True(extracted);
        Assert.Equal(100u, parsed.ReceiveTimeMs);
        Assert.Equal(250u, parsed.SendTimeMs);
        Assert.Equal(100u, sync.AsSyncResponseRef().ReceiveTimeMs);
        Assert.Equal(250u, sync.AsSyncResponseUnchecked().SendTimeMs);
    }

    [Fact]
    public void EqualityAndGetHashCode_EquatablePayloadVariants_CompareTagAndActivePayload()
    {
        // Arrange
        var sync1 = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 250));
        var sync2 = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 250));
        var sync3 = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 999));
        var connect = TestServiceMessage.FromConnect();

        // Act
        var equalsSame = sync1 == sync2;
        var notEqualsSame = sync1 != sync2;
        var notEqualsDifferentPayload = sync1 != sync3;
        var notEqualsDifferentTag = sync1 != connect;

        // Assert
        Assert.True(equalsSame);
        Assert.False(notEqualsSame);
        Assert.True(sync1.Equals((object)sync2));
        Assert.Equal(sync1.GetHashCode(), sync2.GetHashCode());
        Assert.True(notEqualsDifferentPayload);
        Assert.True(notEqualsDifferentTag);
    }

    [Fact]
    public void TryFormat_CharSpan_MatchesToStringOutput()
    {
        // Arrange
        var sync = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 250));
        Span<char> chars = stackalloc char[128];

        // Act
        var ok = sync.TryFormat(chars, out var charsWritten);

        // Assert
        Assert.True(ok);
        Assert.Equal(sync.ToString(), new string(chars[..charsWritten]));
    }

    [Fact]
    public void VariantNamedPayload_AdjacentLayout_DoesNotCollideWithInternalPayloadStruct()
    {
        // Arrange
        var variant = new TestPayloadNamedVariantUnion.Payload(99);

        // Act
        TestPayloadNamedVariantUnion msg = variant;
        var ok = msg.TryGetValue(out TestPayloadNamedVariantUnion.Payload payload);

        // Assert
        Assert.Equal(TestPayloadNamedVariantUnion.VariantType.Payload, msg.Type);
        Assert.True(ok);
        Assert.Equal(99, payload.Code);
    }

    [Fact]
    public void OverlayExternalEnumUnion_NoneAndEmptyVariant_TrackHasValueAndFormatting()
    {
        // Arrange
        var none = TestOverlaySdlEvent.None;

        // Act
        var quit = TestOverlaySdlEvent.FromQuit();

        // Assert
        Assert.True(none.IsNone);
        Assert.False(none.HasValue);
        Assert.Equal("TestOverlaySdlEvent.None", none.ToString());

        Assert.False(quit.IsNone);
        Assert.Equal(TestSdlEventType.Quit, quit.Type);
        Assert.True(quit.HasValue);
        Assert.True(quit.IsQuit);
        Assert.Equal("TestOverlaySdlEvent.Quit", quit.ToString());
    }

    [Fact]
    public void OverlayExternalEnumUnion_PayloadConstructors_StampDiscriminatorAtOffsetZero()
    {
        // Arrange
        var rawKeyDown = new TestOverlaySdlEvent.KeyDown(42);
        var rawKeyReleasedWithZeroTag = new TestOverlaySdlEvent.KeyReleased(77);

        // Act
        TestOverlaySdlEvent keyDown = rawKeyDown;
        var keyUp = new TestOverlaySdlEvent(rawKeyReleasedWithZeroTag);

        // Assert
        Assert.False(keyDown.IsNone);
        Assert.Equal(TestSdlEventType.KeyDown, keyDown.Type);
        Assert.True(keyDown.IsKeyDown);
        Assert.Equal(42u, keyDown.AsKeyDownRef().Scancode);
        Assert.Equal(TestSdlEventType.KeyDown, keyDown.AsKeyDownRef().EventType);

        Assert.Equal(TestSdlEventType.KeyUp, keyUp.Type);
        Assert.True(keyUp.IsKeyReleased);
        Assert.Equal(TestSdlEventType.KeyUp, keyUp.AsKeyReleasedRef().EventType);
        Assert.Equal(77u, keyUp.AsKeyReleasedRef().Scancode);
    }

    [Fact]
    public void EqualityAndGetHashCode_NonEquatableOverlayVariant_ComparesActiveVariantBytes()
    {
        // Arrange
        var keyUp1 = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(77));
        var keyUp2 = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(77));
        var keyUpOther = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(88));

        // Act
        var same = keyUp1 == keyUp2;
        var different = keyUp1 != keyUpOther;

        // Assert
        Assert.True(same);
        Assert.Equal(keyUp1.GetHashCode(), keyUp2.GetHashCode());
        Assert.True(different);
    }

    [Fact]
    public void TryFormat_AllEmptyUnionUtf8_FormatsActiveVariantName()
    {
        // Arrange
        var alpha = TestAllEmptyUnion.FromAlpha();
        Span<byte> utf8Buf = stackalloc byte[64];

        // Act
        var ok = alpha.TryFormat(utf8Buf, out var bytesWritten);

        // Assert
        Assert.Equal(TestAllEmptyUnion.VariantType.Alpha, alpha.Type);
        Assert.True(alpha.IsAlpha);
        Assert.True(ok);
        Assert.Equal("TestAllEmptyUnion.Alpha", Encoding.UTF8.GetString(utf8Buf[..bytesWritten]));
    }

    [Fact]
    public void MutableTaggedUnion_SetMutateByRefAndClear_TransitionsVariantsInPlace()
    {
        // Arrange
        TestMutableTaggedCUnion union = default;
        Assert.True(union.IsNone);

        // Act
        union.Set(new TestMutableTaggedCUnion.Pair { First = 10, Second = 20 });
        union.AsPairRef().Second = 99;
        var mutatedSecond = union.AsPairUnchecked().Second;
        var wasPair = union.IsPair;

        union.Set(new TestMutableTaggedCUnion.Empty());
        var wasEmpty = union.IsEmpty;

        union.Clear();

        // Assert
        Assert.True(wasPair);
        Assert.Equal(99, mutatedSecond);
        Assert.True(wasEmpty);
        Assert.True(union.IsNone);
    }

    [Fact]
    public void ExhaustiveScalarUnion_DefaultValue_MapsToZeroBasedFirstVariant()
    {
        // Arrange & Act
        TestExhaustiveScalarUnion def = default;

        // Assert
        Assert.Equal(TestExhaustiveScalarUnion.ScalarKind.IntValue, def.Type);
        Assert.True(def.IsIntValue);
        Assert.Equal(0, def.AsIntValueRef().Value);
    }

    [Fact]
    public void ExhaustiveScalarUnion_GenericEqualityAndUtf8Formatting_FormatAndCompareCleanly()
    {
        // Arrange
        var a = new TestExhaustiveScalarUnion(new TestExhaustiveScalarUnion.IntValue(42));
        var b = new TestExhaustiveScalarUnion(new TestExhaustiveScalarUnion.IntValue(42));
        Span<byte> utf8 = stackalloc byte[64];

        // Act
        var equal = GenericEquals(a, b);
        var formatted = GenericFormatUtf8(a, utf8, out var bytesWritten);

        // Assert
        Assert.True(equal);
        Assert.True(formatted);
        Assert.Equal("TestExhaustiveScalarUnion.IntValue(42)", Encoding.UTF8.GetString(utf8[..bytesWritten]));
    }

    [Fact]
    public void ExhaustiveScalarUnion_UnknownRawDiscriminator_FormatsRawNumberConsistently()
    {
        // Arrange
        Span<byte> rawBytes = stackalloc byte[Unsafe.SizeOf<TestExhaustiveScalarUnion>()];
        rawBytes.Clear();
        Unsafe.WriteUnaligned(ref rawBytes[0], 99u);
        var unknown = Unsafe.ReadUnaligned<TestExhaustiveScalarUnion>(ref rawBytes[0]);
        Span<char> chars = stackalloc char[64];
        Span<byte> utf8 = stackalloc byte[64];

        // Act
        var text = unknown.ToString();
        var charOk = unknown.TryFormat(chars, out var cw);
        var utf8Ok = unknown.TryFormat(utf8, out var bw);

        // Assert
        Assert.Equal("TestExhaustiveScalarUnion(99)", text);
        Assert.True(charOk);
        Assert.True(utf8Ok);
        Assert.Equal(text, new string(chars[..cw]));
        Assert.Equal(text, Encoding.UTF8.GetString(utf8[..bw]));
    }

    [Fact]
    public void AutoEnumOverlayUnion_RegularAndPositionalRecordVariants_StampGeneratedEnumAtOffsetZero()
    {
        // Arrange
        var none = TestAutoEnumOverlayUnion.None;

        // Act
        TestAutoEnumOverlayUnion pkt = new TestAutoEnumOverlayUnion.Packet(777);
        TestAutoEnumOverlayUnion pos = new TestAutoEnumOverlayUnion.PositionalPacket(default, 0xCAFEu);

        // Assert
        Assert.True(none.IsNone);
        Assert.False(none.HasValue);

        Assert.Equal(TestAutoEnumOverlayUnion.VariantType.Packet, pkt.Type);
        Assert.Equal(TestAutoEnumOverlayUnion.VariantType.Packet, pkt.AsPacketRef().Type);
        Assert.Equal(777, pkt.AsPacketRef().Code);

        Assert.Equal(TestAutoEnumOverlayUnion.VariantType.PositionalPacket, pos.Type);
        Assert.Equal(TestAutoEnumOverlayUnion.VariantType.PositionalPacket, pos.AsPositionalPacketRef().Type);
        Assert.Equal(0xCAFEu, pos.AsPositionalPacketRef().Flags);
    }

    [Fact]
    public void ExternalZeroVariantUnion_HasNoneFalse_MapsDefaultToZeroEnumMember()
    {
        // Arrange & Act
        TestExternalZeroVariantUnion zeroDefault = default;

        // Assert
        Assert.Equal(TestZeroBasedKind.ZeroItem, zeroDefault.Type);
        Assert.True(zeroDefault.IsZeroItem);
    }

    [Fact]
    public void EscapedTypeFieldAndScopedVariants_KeywordAndPrivateFactory_WorkCorrectly()
    {
        // Arrange & Act
        var escaped = TestEscapedAndScopedTaggedUnion.Fromdefault();
        var priv = TestEscapedAndScopedTaggedUnion.CreatePrivateSignal();

        // Assert
        Assert.Equal(TestEscapedAndScopedTaggedUnion.VariantType.@default, escaped.@event);
        Assert.True(escaped.Isdefault);
        Assert.True(priv.CheckPrivateSignal());
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void CSharp15NativeUnion_SwitchAndImplicitConversion_HaveZeroGcAllocations()
    {
        // Arrange
        TestServiceMessage m1 = new TestServiceMessage.SyncResponse(10, 20);
        TestServiceMessage m2 = new TestServiceMessage.Connect();
        TestServiceMessage mNone = default;
        TestExhaustiveScalarUnion s1 = new TestExhaustiveScalarUnion.IntValue(77);
        TestExhaustiveScalarUnion s2 = new TestExhaustiveScalarUnion.FloatValue(3.5f);

        _ = ProbeService(m1);
        _ = ProbeService(m2);
        _ = ProbeService(mNone);
        _ = ProbeExhaustive(s1);
        _ = ProbeExhaustive(s2);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        var r1 = ProbeService(m1);
        var r2 = ProbeService(m2);
        var r3 = ProbeService(mNone);
        var r4 = ProbeExhaustive(s1);
        var r5 = ProbeExhaustive(s2);
        var isMatch = m1 is TestServiceMessage.SyncResponse { SendTimeMs: 20 };
        var after = GC.GetAllocatedBytesForCurrentThread();

        // Assert
        Assert.Equal(30, r1);
        Assert.Equal(2, r2);
        Assert.Equal(-1, r3);
        Assert.Equal(77, r4);
        Assert.Equal(3, r5);
        Assert.True(isMatch);
        Assert.Equal(0L, after - before);
    }
#endif
}

[TaggedCUnion(TypeFieldName = "event")]
internal partial struct TestEscapedAndScopedTaggedUnion
{
    public static TestEscapedAndScopedTaggedUnion CreatePrivateSignal() => FromPrivateSignal();

    public readonly bool CheckPrivateSignal() => IsPrivateSignal && TryGetValue(out PrivateSignal _);

    public readonly partial struct @default;

    internal readonly partial record struct InternalData(int Code);

    private readonly partial struct PrivateSignal;
}
