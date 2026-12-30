using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Tests.Helpers;

public sealed unsafe class SpanAndBufferHelpersTests
{
    private static bool AreTrailingBytesZero<TUnion>(in TUnion union, int payloadByteCount)
        where TUnion : unmanaged
    {
        var bytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in union, 1));
        return bytes[payloadByteCount..].IndexOfAnyExcept((byte)0) < 0;
    }

    private static TUnion CreateDirtyUnion<TUnion>()
        where TUnion : unmanaged
    {
        TUnion dirty = default;
        MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref dirty, 1)).Fill(0xFF);
        return dirty;
    }

    [Fact]
    public void SpanSearchHelper_NullAndDefaultComparers_MatchBclLastIndexOf()
    {
        // Arrange
        var haystack = "alpha_beta_alpha"u8;
        var needle = "alpha"u8;

        // Act
        var withNull = SpanSearchHelper.LastIndexOf(haystack, needle, comparer: null);
        var withDefault = SpanSearchHelper.LastIndexOf(haystack, needle, EqualityComparer<byte>.Default);

        // Assert
        Assert.Equal(11, withNull);
        Assert.Equal(11, withDefault);
    }

    [Fact]
    public void SpanSearchHelper_CustomByteComparer_HandlesEmptyLongerBacktrackingAndCaseInsensitiveMatches()
    {
        // Arrange
        var comparer = new CaseInsensitiveAsciiByteComparer();
        var haystack = "AbC_aBx_aBc_AbZ"u8;

        // Act
        var emptyIdx = SpanSearchHelper.LastIndexOf(haystack, ReadOnlySpan<byte>.Empty, comparer);
        var tooLongIdx = SpanSearchHelper.LastIndexOf("ab"u8, "abcd"u8, comparer);
        var missingHeadIdx = SpanSearchHelper.LastIndexOf(haystack, "qwe"u8, comparer);
        var backtrackedIdx = SpanSearchHelper.LastIndexOf(haystack, "ABC"u8, comparer);
        var exhaustedBacktrackIdx = SpanSearchHelper.LastIndexOf("AbX_aBy"u8, "ABC"u8, comparer);
        var singleByteIdx = SpanSearchHelper.LastIndexOf(haystack, "z"u8, comparer);

        // Assert
        Assert.Equal(haystack.Length, emptyIdx);
        Assert.Equal(-1, tooLongIdx);
        Assert.Equal(-1, missingHeadIdx);
        Assert.Equal(8, backtrackedIdx);
        Assert.Equal(-1, exhaustedBacktrackIdx);
        Assert.Equal(14, singleByteIdx);
    }

    [Fact]
    public void SpanSearchHelper_CustomCharComparer_FindsLastCaseInsensitiveCharSubsequence()
    {
        // Arrange
        var comparer = new CaseInsensitiveCharComparer();
        var haystack = "KeyOne_KEYTWO_KeyOne_KeyThr".AsSpan();

        // Act
        var foundIdx = SpanSearchHelper.LastIndexOf(haystack, "keyone".AsSpan(), comparer);
        var notFoundIdx = SpanSearchHelper.LastIndexOf(haystack, "keyfour".AsSpan(), comparer);

        // Assert
        Assert.Equal(14, foundIdx);
        Assert.Equal(-1, notFoundIdx);
    }

    [Fact]
    public void SpanBufferHelper_RefAndSpanAccessors_ReadAndMutateUncheckedElementsAndSlices()
    {
        // Arrange
        Span<int> buffer = [10, 20, 30, 40, 50];
        ReadOnlySpan<int> roBuffer = buffer;
        ref var first = ref MemoryMarshal.GetReference(buffer);

        // Act
        SpanBufferHelper.GetItemRef(ref first, 1) = 22;
        SpanBufferHelper.AsSpan(ref first, 2)[0] = 11;
        SpanBufferHelper.AsSpan(ref first, 2, 2)[1] = 44;
        SpanBufferHelper.GetItemRef(buffer, 4) = 55;
        SpanBufferHelper.AsSpan(buffer, 3)[2] = 33;
        SpanBufferHelper.AsSpan(buffer, 1, 2)[0] = 25;

        var roRefVal = SpanBufferHelper.GetReadOnlyItemRef(in first, 3);
        var roPrefix = SpanBufferHelper.AsReadOnlySpan(in first, 3);
        var roSub = SpanBufferHelper.AsReadOnlySpan(in first, 1, 3);
        var roSpanItem = SpanBufferHelper.GetReadOnlyItemRef(roBuffer, 4);
        var roSpanPrefix = SpanBufferHelper.AsReadOnlySpan(roBuffer, 2);
        var roSpanSub = SpanBufferHelper.AsReadOnlySpan(roBuffer, 2, 3);

        // Assert
        Assert.Equal(44, roRefVal);
        Assert.Equal([11, 25, 33], roPrefix);
        Assert.Equal([25, 33, 44], roSub);
        Assert.Equal(55, roSpanItem);
        Assert.Equal([11, 25], roSpanPrefix);
        Assert.Equal([33, 44, 55], roSpanSub);
    }

    [Fact]
    public void SpanBufferHelper_CreateAndInitUnionWhenMemberLargerThanUnion_ThrowsArgumentException()
    {
        // Arrange
        const ulong LargeMember = 0x0102_0304_0506_0708UL;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => _ = SpanBufferHelper.CreateUnionFromMember<uint, ulong>(LargeMember));
        Assert.Throws<ArgumentException>(static () => SpanBufferHelper.InitUnionFromMember<uint, ulong>(LargeMember, out _));
    }

    [Fact]
    public void SpanBufferHelper_CreateAndInitUnion16_AllMemberSizes_StorePayloadAndZeroExtendTail()
    {
        // Arrange
        byte member1 = 0xAB;
        ushort member2 = 0x1234;
        var member4 = 0x89AB_CDEFu;
        var member8 = 0x0102_0304_0506_0708UL;
        var member12 = new Bytes12 { A = 11, B = 22, C = 33 };
        var member16 = new UInt128(0x1122_3344_5566_7788UL, 0x99AA_BBCC_DDEE_FF00UL);

        // Act
        var c1 = SpanBufferHelper.CreateUnionFromMember<Union16, byte>(in member1);
        var c2 = SpanBufferHelper.CreateUnionFromMember<Union16, ushort>(in member2);
        var c4 = SpanBufferHelper.CreateUnionFromMember<Union16, uint>(in member4);
        var c8 = SpanBufferHelper.CreateUnionFromMember<Union16, ulong>(in member8);
        var c12 = SpanBufferHelper.CreateUnionFromMember<Union16, Bytes12>(in member12);
        var c16 = SpanBufferHelper.CreateUnionFromMember<Union16, UInt128>(in member16);

        var i1 = CreateDirtyUnion<Union16>();
        var i2 = CreateDirtyUnion<Union16>();
        var i4 = CreateDirtyUnion<Union16>();
        var i8 = CreateDirtyUnion<Union16>();
        var i12 = CreateDirtyUnion<Union16>();
        var i16 = CreateDirtyUnion<Union16>();
        SpanBufferHelper.InitUnionFromMember(in member1, out i1);
        SpanBufferHelper.InitUnionFromMember(in member2, out i2);
        SpanBufferHelper.InitUnionFromMember(in member4, out i4);
        SpanBufferHelper.InitUnionFromMember(in member8, out i8);
        SpanBufferHelper.InitUnionFromMember(in member12, out i12);
        SpanBufferHelper.InitUnionFromMember(in member16, out i16);

        // Assert
        Assert.Equal(member1, Unsafe.As<Union16, byte>(ref c1));
        Assert.True(AreTrailingBytesZero(in c1, sizeof(byte)));
        Assert.Equal(member1, Unsafe.As<Union16, byte>(ref i1));
        Assert.True(AreTrailingBytesZero(in i1, sizeof(byte)));

        Assert.Equal(member2, Unsafe.As<Union16, ushort>(ref c2));
        Assert.True(AreTrailingBytesZero(in c2, sizeof(ushort)));
        Assert.Equal(member2, Unsafe.As<Union16, ushort>(ref i2));
        Assert.True(AreTrailingBytesZero(in i2, sizeof(ushort)));

        Assert.Equal(member4, Unsafe.As<Union16, uint>(ref c4));
        Assert.True(AreTrailingBytesZero(in c4, sizeof(uint)));
        Assert.Equal(member4, Unsafe.As<Union16, uint>(ref i4));
        Assert.True(AreTrailingBytesZero(in i4, sizeof(uint)));

        Assert.Equal(member8, Unsafe.As<Union16, ulong>(ref c8));
        Assert.True(AreTrailingBytesZero(in c8, sizeof(ulong)));
        Assert.Equal(member8, Unsafe.As<Union16, ulong>(ref i8));
        Assert.True(AreTrailingBytesZero(in i8, sizeof(ulong)));

        Assert.Equal(33u, Unsafe.As<Union16, Bytes12>(ref c12).C);
        Assert.True(AreTrailingBytesZero(in c12, sizeof(Bytes12)));
        Assert.Equal(33u, Unsafe.As<Union16, Bytes12>(ref i12).C);
        Assert.True(AreTrailingBytesZero(in i12, sizeof(Bytes12)));

        Assert.Equal(member16, Unsafe.As<Union16, UInt128>(ref c16));
        Assert.Equal(member16, Unsafe.As<Union16, UInt128>(ref i16));
    }

    [Fact]
    public void SpanBufferHelper_CreateAndInitUnion32Union64AndNonSimdUnion12_ZeroExtendTrailingBytes()
    {
        // Arrange
        var member16 = new UInt128(0xAAAA_BBBB_CCCC_DDDDUL, 0x1111_2222_3333_4444UL);
        var member12 = new Bytes12 { A = 1, B = 2, C = 3 };
        var member24 = new Bytes24 { A = 7, B = 8, C = 9 };
        var member32 = new Union32 { Low = member16, High = new UInt128(5, 6) };
        var member4 = 0xCAFE_BABEu;

        // Act
        var c32From16 = SpanBufferHelper.CreateUnionFromMember<Union32, UInt128>(in member16);
        var c32From12 = SpanBufferHelper.CreateUnionFromMember<Union32, Bytes12>(in member12);
        var c64From32 = SpanBufferHelper.CreateUnionFromMember<Union64, Union32>(in member32);
        var c64From16 = SpanBufferHelper.CreateUnionFromMember<Union64, UInt128>(in member16);
        var c64From24 = SpanBufferHelper.CreateUnionFromMember<Union64, Bytes24>(in member24);
        var c12From4 = SpanBufferHelper.CreateUnionFromMember<Bytes12, uint>(in member4);

        var i32From16 = CreateDirtyUnion<Union32>();
        var i32From12 = CreateDirtyUnion<Union32>();
        var i64From32 = CreateDirtyUnion<Union64>();
        var i64From16 = CreateDirtyUnion<Union64>();
        var i64From24 = CreateDirtyUnion<Union64>();
        var i12From4 = CreateDirtyUnion<Bytes12>();
        SpanBufferHelper.InitUnionFromMember(in member16, out i32From16);
        SpanBufferHelper.InitUnionFromMember(in member12, out i32From12);
        SpanBufferHelper.InitUnionFromMember(in member32, out i64From32);
        SpanBufferHelper.InitUnionFromMember(in member16, out i64From16);
        SpanBufferHelper.InitUnionFromMember(in member24, out i64From24);
        SpanBufferHelper.InitUnionFromMember(in member4, out i12From4);

        // Assert
        Assert.Equal(member16, c32From16.Low);
        Assert.True(AreTrailingBytesZero(in c32From16, 16));
        Assert.Equal(member16, i32From16.Low);
        Assert.True(AreTrailingBytesZero(in i32From16, 16));

        Assert.Equal(3u, Unsafe.As<Union32, Bytes12>(ref c32From12).C);
        Assert.True(AreTrailingBytesZero(in c32From12, 12));
        Assert.Equal(3u, Unsafe.As<Union32, Bytes12>(ref i32From12).C);
        Assert.True(AreTrailingBytesZero(in i32From12, 12));

        Assert.Equal(member32.High, c64From32.Low.High);
        Assert.True(AreTrailingBytesZero(in c64From32, 32));
        Assert.Equal(member32.High, i64From32.Low.High);
        Assert.True(AreTrailingBytesZero(in i64From32, 32));

        Assert.Equal(member16, c64From16.Low.Low);
        Assert.True(AreTrailingBytesZero(in c64From16, 16));
        Assert.Equal(member16, i64From16.Low.Low);
        Assert.True(AreTrailingBytesZero(in i64From16, 16));

        Assert.Equal(9UL, Unsafe.As<Union64, Bytes24>(ref c64From24).C);
        Assert.True(AreTrailingBytesZero(in c64From24, 24));
        Assert.Equal(9UL, Unsafe.As<Union64, Bytes24>(ref i64From24).C);
        Assert.True(AreTrailingBytesZero(in i64From24, 24));

        Assert.Equal(member4, c12From4.A);
        Assert.True(AreTrailingBytesZero(in c12From4, 4));
        Assert.Equal(member4, i12From4.A);
        Assert.True(AreTrailingBytesZero(in i12From4, 4));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(32)]
    [InlineData(33)]
    [InlineData(64)]
    [InlineData(75)]
    public void SpanHashHelper_AllLengthRegimes_ProducesDeterministicHashesSensitiveToContent(int length)
    {
        // Arrange
        var primary = new byte[length];
        var duplicate = new byte[length];
        for (var i = 0; i < length; i++)
        {
            var value = (byte)((i * 31) + 7);
            primary[i] = value;
            duplicate[i] = value;
        }

        // Act
        var hashA = SpanHashHelper.GetHashCode(primary);
        var hashB = SpanHashHelper.GetHashCode(duplicate);

        // Assert
        Assert.Equal(hashA, hashB);
        if (length > 0)
        {
            duplicate[length - 1] ^= 0x01;
            var mutatedHash = SpanHashHelper.GetHashCode(duplicate);
            Assert.NotEqual(hashA, mutatedHash);
        }
    }

    [Fact]
    public void InlineInsertHelper_ActiveTailSubset_ShiftsAndCopiesInPlace()
    {
        // Arrange
        Span<int> work = [10, 20, 30, 40, 0, 0];

        // Act
        InlineInsertHelper.InsertOverlapping(work, moveCount: 4, items: work.Slice(1, 2), offset: 1);

        // Assert
        Assert.Equal([20, 30, 10, 20, 30, 40], work);
    }

    [Fact]
    public void InlineInsertHelper_NegativeOffsetShortAndLongOverlaps_PreservesPrefixAndShiftedTail()
    {
        // Arrange
        Span<int> shortOverlap = [1, 2, 3, 4, 5, 0, 0];
        Span<int> longOverlap = [1, 2, 3, 4, 99, 0, 0, 0];

        // Act
        InlineInsertHelper.InsertOverlapping(shortOverlap.Slice(1, 6), moveCount: 4, items: shortOverlap.Slice(0, 2), offset: -1);
        InlineInsertHelper.InsertOverlapping(longOverlap.Slice(1, 6), moveCount: 2, items: longOverlap.Slice(0, 4), offset: -1);

        // Assert
        Assert.Equal([1, 1, 2, 2, 3, 4, 5], shortOverlap);
        Assert.Equal([1, 1, 2, 3, 4, 2, 3, 0], longOverlap);
    }

    [Fact]
    public void InlineInsertHelper_ActiveIntoUnusedTailAndExternalRightOverlaps_RotatesAndCopiesCleanly()
    {
        // Arrange
        Span<int> zeroOffset = [10, 20, 88, 99, 0];
        Span<int> midOffset = [10, 20, 30, 88, 0, 0];
        Span<int> atCount = [10, 20, 77, 88];
        Span<int> externalRight = [10, 20, 50, 60, 70, 80];

        // Act
        InlineInsertHelper.InsertOverlapping(zeroOffset, moveCount: 2, items: zeroOffset.Slice(0, 3), offset: 0);
        InlineInsertHelper.InsertOverlapping(midOffset, moveCount: 3, items: midOffset.Slice(1, 3), offset: 1);
        InlineInsertHelper.InsertOverlapping(atCount, moveCount: 2, items: atCount.Slice(2, 2), offset: 2);
        InlineInsertHelper.InsertOverlapping(externalRight[..4], moveCount: 1, items: externalRight.Slice(2, 3), offset: 2);

        // Assert
        Assert.Equal([10, 20, 88, 10, 20], zeroOffset);
        Assert.Equal([20, 30, 88, 10, 20, 30], midOffset);
        Assert.Equal([77, 88, 10, 20], atCount);
        Assert.Equal([50, 60, 70, 10], externalRight[..4]);
    }

    [Fact]
    public void IndexRangeHelper_ValidIndicesAndRanges_ResolveOffsetsAndLengths()
    {
        // Arrange
        const nuint NuintLen = 5;
        const int IntLen = 5;

        // Act
        var nuintStart = new Index(2).GetCheckedOffset(NuintLen);
        var nuintEnd = (^1).GetCheckedOffset(NuintLen);
        var intStart = new Index(3).GetCheckedOffset(IntLen);
        var intEnd = (^2).GetCheckedOffset(IntLen);
        var range1 = (1..4).GetCheckedOffsetAndLength(NuintLen);
        var range2 = (^4..^1).GetCheckedOffsetAndLength(NuintLen);
        var rangeEmpty = (5..5).GetCheckedOffsetAndLength(NuintLen);

        // Assert
        Assert.Equal((nuint)2, nuintStart);
        Assert.Equal((nuint)4, nuintEnd);
        Assert.Equal(3, intStart);
        Assert.Equal(3, intEnd);
        Assert.Equal(((nuint)1, (nuint)3), range1);
        Assert.Equal(((nuint)1, (nuint)3), range2);
        Assert.Equal(((nuint)5, (nuint)0), rangeEmpty);
    }

    [Fact]
    public void IndexRangeHelper_OutOfBoundsIndicesAndRanges_ThrowExpectedExceptions()
    {
        // Arrange
        const nuint NuintLen = 5;

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(static () => _ = new Index(5).GetCheckedOffset(NuintLen));
        Assert.Throws<IndexOutOfRangeException>(static () => _ = (^0).GetCheckedOffset(NuintLen));
        Assert.Throws<IndexOutOfRangeException>(static () => _ = (^6).GetCheckedOffset(NuintLen));
        Assert.Throws<IndexOutOfRangeException>(static () => _ = new Index(5).GetCheckedOffset(5));
        Assert.Throws<IndexOutOfRangeException>(static () => _ = (^0).GetCheckedOffset(5));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = (3..2).GetCheckedOffsetAndLength(NuintLen));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = (1..6).GetCheckedOffsetAndLength(NuintLen));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = (^6..2).GetCheckedOffsetAndLength(NuintLen));
    }

    [Fact]
    public void PtrHelper_GetNullTerminatedLength_HandlesNullAndElementSizes1To16AndArbitraryStructs()
    {
        // Arrange
        Span<byte> bytes = [(byte)'a', (byte)'b', 0, (byte)'c'];
        Span<char> chars = ['x', 'y', 'z', '\0'];
        Span<uint> uints = [10u, 20u, 0u, 30u];
        Span<ulong> ulongs = [1UL, 0UL];
        Span<UInt128> u128s = [new UInt128(0, 1), new UInt128(2, 0), default];
        Span<Bytes12> s12s = [new Bytes12 { C = 1 }, default];

        // Act & Assert
        Assert.Equal(0, PtrHelper.GetNullTerminatedLength<byte>(null));
        Assert.Equal(0, PtrHelper.GetNullTerminatedLength<UInt128>(null));

        fixed (byte* p1 = bytes)
        fixed (char* p2 = chars)
        fixed (uint* p4 = uints)
        fixed (ulong* p8 = ulongs)
        fixed (UInt128* p16 = u128s)
        fixed (Bytes12* p12 = s12s)
        {
            Assert.Equal(2, PtrHelper.GetNullTerminatedLength(p1));
            Assert.Equal(3, PtrHelper.GetNullTerminatedLength(p2));
            Assert.Equal(2, PtrHelper.GetNullTerminatedLength(p4));
            Assert.Equal(1, PtrHelper.GetNullTerminatedLength(p8));
            Assert.Equal(2, PtrHelper.GetNullTerminatedLength(p16));
            Assert.Equal(1, PtrHelper.GetNullTerminatedLength(p12));
        }
    }

    [Fact]
    public void PtrHelper_FormatAndTryFormatAddress_FormatsDefaultHexAndCustomOrFailsWhenTooShort()
    {
        // Arrange
        const nuint Address = 0x2A;
        Span<char> charBuf = stackalloc char[16];
        Span<byte> utf8Buf = stackalloc byte[16];

        // Act
        var strDefault = PtrHelper.Format(Address, null, CultureInfo.InvariantCulture);
        var strCustom = PtrHelper.Format(Address, "X4", CultureInfo.InvariantCulture);
        var okCharDefault = PtrHelper.TryFormat(Address, charBuf, out var cwDefault, default, CultureInfo.InvariantCulture);
        var charDefaultText = charBuf[..cwDefault].ToString();
        var okCharCustom = PtrHelper.TryFormat(Address, charBuf, out var cwCustom, "X4", CultureInfo.InvariantCulture);
        var charCustomText = charBuf[..cwCustom].ToString();
        var failCharTiny = PtrHelper.TryFormat(Address, charBuf[..2], out var cwFail1, default, CultureInfo.InvariantCulture);
        var failCharDigits = PtrHelper.TryFormat(0x1234, charBuf[..4], out var cwFail2, default, CultureInfo.InvariantCulture);

        var okUtf8Default = PtrHelper.TryFormat(Address, utf8Buf, out var bwDefault, default, CultureInfo.InvariantCulture);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Buf[..bwDefault]);
        var okUtf8Custom = PtrHelper.TryFormat(Address, utf8Buf, out var bwCustom, "X4", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Buf[..bwCustom]);
        var failUtf8Tiny = PtrHelper.TryFormat(Address, utf8Buf[..2], out _, default, CultureInfo.InvariantCulture);
        var failUtf8Digits = PtrHelper.TryFormat(0x1234, utf8Buf[..4], out _, default, CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal("0x2A", strDefault);
        Assert.Equal("002A", strCustom);
        Assert.True(okCharDefault);
        Assert.Equal("0x2A", charDefaultText);
        Assert.True(okCharCustom);
        Assert.Equal("002A", charCustomText);
        Assert.False(failCharTiny || failCharDigits);
        Assert.Equal(0, cwFail1 + cwFail2);

        Assert.True(okUtf8Default);
        Assert.Equal("0x2A", utf8DefaultText);
        Assert.True(okUtf8Custom);
        Assert.Equal("002A", utf8CustomText);
        Assert.False(failUtf8Tiny || failUtf8Digits);
    }

    [Fact]
    public void PtrHelper_FormatSpanAndTryFormatSpan_FormatsAddressAndBracketedLengthOrRejectsTightDestinations()
    {
        // Arrange
        const nuint Address = 0x2A;
        const nuint Length = 123;
        Span<char> charBuf = stackalloc char[16];
        Span<byte> utf8Buf = stackalloc byte[16];

        // Act
        var spanStr = PtrHelper.FormatSpan(Address, Length, null, CultureInfo.InvariantCulture);
        var okSpanChar = PtrHelper.TryFormatSpan(Address, Length, charBuf, out var scw, default, CultureInfo.InvariantCulture);
        var spanCharText = charBuf[..scw].ToString();
        var failSpanCharAddr = PtrHelper.TryFormatSpan(Address, Length, charBuf[..2], out _, default, CultureInfo.InvariantCulture);
        var failSpanCharBracketRoom = PtrHelper.TryFormatSpan(Address, Length, charBuf[..6], out _, default, CultureInfo.InvariantCulture);
        var failSpanCharLenDigits = PtrHelper.TryFormatSpan(Address, Length, charBuf[..8], out _, default, CultureInfo.InvariantCulture);

        var okSpanUtf8 = PtrHelper.TryFormatSpan(Address, Length, utf8Buf, out var sbw, default, CultureInfo.InvariantCulture);
        var spanUtf8Text = Encoding.UTF8.GetString(utf8Buf[..sbw]);
        var failSpanUtf8Addr = PtrHelper.TryFormatSpan(Address, Length, utf8Buf[..2], out _, default, CultureInfo.InvariantCulture);
        var failSpanUtf8BracketRoom = PtrHelper.TryFormatSpan(Address, Length, utf8Buf[..6], out _, default, CultureInfo.InvariantCulture);
        var failSpanUtf8LenDigits = PtrHelper.TryFormatSpan(Address, Length, utf8Buf[..8], out _, default, CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal("0x2A[123]", spanStr);
        Assert.True(okSpanChar);
        Assert.Equal("0x2A[123]", spanCharText);
        Assert.False(failSpanCharAddr || failSpanCharBracketRoom || failSpanCharLenDigits);
        Assert.True(okSpanUtf8);
        Assert.Equal("0x2A[123]", spanUtf8Text);
        Assert.False(failSpanUtf8Addr || failSpanUtf8BracketRoom || failSpanUtf8LenDigits);
    }

    [Theory]
    [InlineData(true, 0, false, "")]
    [InlineData(true, 3, false, "")]
    [InlineData(true, 4, true, "True")]
    [InlineData(true, 5, true, "True")]
    [InlineData(false, 0, false, "")]
    [InlineData(false, 4, false, "")]
    [InlineData(false, 5, true, "False")]
    [InlineData(false, 8, true, "False")]
    public void BoolFormatHelper_TryFormatUtf8_FormatsPascalCaseOrFailsWhenTooShort(bool value, int bufferLength, bool expectedSuccess, string expectedText)
    {
        // Arrange
        Span<byte> buffer = stackalloc byte[bufferLength];

        // Act
        var formatted = BoolFormatHelper.TryFormatUtf8(value, buffer, out var bytesWritten);

        // Assert
        Assert.Equal(expectedSuccess, formatted);
        Assert.Equal(expectedText.Length, bytesWritten);
        Assert.Equal(expectedText, Encoding.UTF8.GetString(buffer[..bytesWritten]));
    }

    [Theory]
    [InlineData("", -1)]
    [InlineData("t", -1)]
    [InlineData("tru", -1)]
    [InlineData("true", 1)]
    [InlineData("TRUE", 1)]
    [InlineData("TrUe", 1)]
    [InlineData("fals", -1)]
    [InlineData("false", 0)]
    [InlineData("FALSE", 0)]
    [InlineData("FaLsE", 0)]
    [InlineData("true ", 1)]
    [InlineData("True\0", 1)]
    [InlineData("TRUE\t", 1)]
    [InlineData(" true", 1)]
    [InlineData("\0TRUE", 1)]
    [InlineData("\rTrue", 1)]
    [InlineData("trues", -1)]
    [InlineData("xtrue", -1)]
    [InlineData("falsx", -1)]
    [InlineData("  \t\r\n\0 True \0\n ", 1)]
    [InlineData(" \u00A0\u2003False\u3000\0 ", 0)]
    [InlineData("      ", -1)]
    [InlineData("  Яtrue  ", -1)]
    [InlineData("  trueЯ  ", -1)]
    public void BoolParseHelper_TryParseUtf8_HandlesFastAndUnicodeTrimmedInputs(string text, int expectedResult)
    {
        // Arrange
        var utf8 = Encoding.UTF8.GetBytes(text);

        // Act
        var parsed = BoolParseHelper.TryParseUtf8(utf8);

        // Assert
        Assert.Equal(expectedResult, parsed);
    }

    [Fact]
    public void BoolParseHelper_InvalidUtf8BytesAroundToken_ReturnsMinusOne()
    {
        // Arrange
        ReadOnlySpan<byte> invalidLead = [0xFF, (byte)'t', (byte)'r', (byte)'u', (byte)'e', (byte)' '];
        ReadOnlySpan<byte> invalidTail = [(byte)' ', (byte)'t', (byte)'r', (byte)'u', (byte)'e', 0xFF];

        // Act
        var leadResult = BoolParseHelper.TryParseUtf8(invalidLead);
        var tailResult = BoolParseHelper.TryParseUtf8(invalidTail);

        // Assert
        Assert.Equal(-1, leadResult);
        Assert.Equal(-1, tailResult);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Bytes12
    {
        public uint A;
        public uint B;
        public uint C;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Bytes24
    {
        public ulong A;
        public ulong B;
        public ulong C;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Union16
    {
        public UInt128 Raw;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Union32
    {
        public UInt128 Low;
        public UInt128 High;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Union64
    {
        public Union32 Low;
        public Union32 High;
    }

    private sealed class CaseInsensitiveAsciiByteComparer : IEqualityComparer<byte>
    {
        private static byte ToLowerAscii(byte value) => value is >= (byte)'A' and <= (byte)'Z' ? (byte)(value | 0x20) : value;

        public bool Equals(byte x, byte y) => ToLowerAscii(x) == ToLowerAscii(y);

        public int GetHashCode(byte obj) => ToLowerAscii(obj);
    }

    private sealed class CaseInsensitiveCharComparer : IEqualityComparer<char>
    {
        public bool Equals(char x, char y) => char.ToUpperInvariant(x) == char.ToUpperInvariant(y);

        public int GetHashCode(char obj) => char.ToUpperInvariant(obj);
    }
}
