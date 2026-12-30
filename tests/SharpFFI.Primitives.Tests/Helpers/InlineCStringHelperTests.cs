using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Tests.Helpers;

public sealed unsafe class InlineCStringHelperTests
{
    [Fact]
    public void EmptyBuffer_AllTryWriteAndTryOverwriteOverloads_ReturnFalseWithoutUnderflow()
    {
        // Arrange
        var emptyBytes = Span<byte>.Empty;
        var emptyChars = Span<char>.Empty;

        // Act & Assert
        Assert.False(InlineCStringHelper.TryWriteUtf8(ReadOnlySpan<byte>.Empty, emptyBytes));
        Assert.False(InlineCStringHelper.TryWriteUtf8("a"u8, emptyBytes));
        Assert.False(InlineCStringHelper.TryWriteUtf8FromString(null, emptyBytes));
        Assert.False(InlineCStringHelper.TryWriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, emptyBytes));
        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromString(null, emptyBytes));
        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, emptyBytes));
        Assert.False(InlineCStringHelper.TryWriteUtf16(ReadOnlySpan<char>.Empty, emptyChars));
        Assert.False(InlineCStringHelper.TryWriteUtf16("a", emptyChars));
        Assert.False(InlineCStringHelper.TryWriteUtf16FromString(null, emptyChars));
        Assert.False(InlineCStringHelper.TryWriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, emptyChars));
        Assert.False(InlineCStringHelper.TryOverwriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, emptyChars));
    }

    [Fact]
    public void EmptyBuffer_AllUtf8WriteOverloads_ThrowArgumentException()
    {
        // Arrange
        const int ZeroLength = 0;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8(ReadOnlySpan<byte>.Empty, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromString(null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.OverwriteUtf8FromString(null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8Truncated("abc"u8, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromStringTruncated("abc", Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointer(ReadOnlyPtr<byte>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, ZeroLength, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, ZeroLength, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char>.Null, Span<byte>.Empty));
    }

    [Fact]
    public void EmptyBuffer_AllUtf16WriteOverloads_ThrowArgumentException()
    {
        // Arrange
        const int ZeroLength = 0;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16(ReadOnlySpan<char>.Empty, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromString(null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.OverwriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16Truncated("abc", Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromStringTruncated("abc", Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8Truncated("abc"u8, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointer(ReadOnlyPtr<char>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, ZeroLength, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointerTruncated(ReadOnlyPtr<char>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, ZeroLength, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte>.Null, Span<char>.Empty));
    }

    [Fact]
    public void WriteUtf8AndWriteUtf8FromString_ValidNullAndEmbeddedNullInputs_EncodeAndClearTail()
    {
        // Arrange
        InlineBuffer8<byte> bufFromStr = default;
        InlineBuffer8<byte> bufNull = default;
        InlineBuffer8<byte> bufEmbeddedLong = default;
        InlineBuffer8<byte> bufFromBytes = default;
        bufFromStr.Fill(0xCC);
        bufNull.Fill(0xCC);
        bufEmbeddedLong.Fill(0xCC);
        bufFromBytes.Fill(0xCC);

        // Act
        InlineCStringHelper.WriteUtf8FromString("Я!\0tail", bufFromStr.AsSpan());
        InlineCStringHelper.WriteUtf8FromString(null, bufNull.AsSpan());
        InlineCStringHelper.WriteUtf8FromUtf16("abcdef\0_very_long_tail", bufEmbeddedLong.AsSpan());
        InlineCStringHelper.WriteUtf8("abcdef\0_very_long_tail"u8, bufFromBytes.AsSpan());

        // Assert
        Assert.Equal("Я!", bufFromStr.AsNullTerminatedUtf8View().ToString());
        Assert.Equal((byte)0, bufFromStr[7]);
        Assert.Equal((byte)0, bufNull[0]);
        Assert.Equal("abcdef", bufEmbeddedLong.AsNullTerminatedUtf8View().ToString());
        Assert.Equal("abcdef", bufFromBytes.AsNullTerminatedUtf8View().ToString());
    }

    [Fact]
    public void WriteUtf8AndWriteUtf8FromUtf16_ExceedingCapacity_ThrowArgumentException()
    {
        // Arrange
        const string OversizedAscii = "abcd";
        const string OversizedCyrillic = "ЯЯ";

        // Act & Assert
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer4<byte> small = default;
            InlineCStringHelper.WriteUtf8("abcd"u8, small.AsSpan());
        });
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer4<byte> small = default;
            InlineCStringHelper.WriteUtf8FromUtf16(OversizedAscii, small.AsSpan());
        });
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer4<byte> small = default;
            InlineCStringHelper.WriteUtf8FromUtf16(OversizedCyrillic, small.AsSpan());
        });
    }

    [Fact]
    public void TryWriteUtf8AndTryWriteUtf8FromString_ValidEmbeddedNullAndOverflow_ReturnExpectedBoolean()
    {
        // Arrange
        InlineBuffer8<byte> buffer = default;

        // Act
        var okNull = InlineCStringHelper.TryWriteUtf8FromString(null, buffer.AsSpan());
        var firstAfterNull = buffer[0];
        var okLongEmbedded = InlineCStringHelper.TryWriteUtf8FromUtf16("abcdef\0_extra_chars", buffer.AsSpan());
        var strAfterEmbedded = buffer.AsNullTerminatedUtf8View().ToString();
        var failAsciiOverflow = InlineCStringHelper.TryWriteUtf8FromUtf16("12345678", buffer.AsSpan());
        var failMultiByteOverflow = InlineCStringHelper.TryWriteUtf8FromUtf16("ЯЯЯЯ", buffer.AsSpan());
        var okBytesLongEmbedded = InlineCStringHelper.TryWriteUtf8("abcdef\0_extra_bytes"u8, buffer.AsSpan());
        var failBytesOverflow = InlineCStringHelper.TryWriteUtf8("12345678"u8, buffer.AsSpan());

        // Assert
        Assert.True(okNull);
        Assert.Equal((byte)0, firstAfterNull);
        Assert.True(okLongEmbedded);
        Assert.Equal("abcdef", strAfterEmbedded);
        Assert.False(failAsciiOverflow);
        Assert.False(failMultiByteOverflow);
        Assert.True(okBytesLongEmbedded);
        Assert.False(failBytesOverflow);
    }

    [Fact]
    public void OverwriteUtf8AndTryOverwriteUtf8_SmallBufferBranches_PreserveExistingContentOnFailure()
    {
        // Arrange
        InlineBuffer8<byte> buffer = default;
        InlineCStringHelper.WriteUtf8("STAY_OK"u8, buffer.AsSpan());

        // Act
        var scratchFail = InlineCStringHelper.TryOverwriteUtf8FromUtf16("ЯЯЯЯ".AsSpan(), buffer.AsSpan());
        var afterScratchFail = buffer.AsNullTerminatedUtf8View().ToString();
        var fastRejectFail = InlineCStringHelper.TryOverwriteUtf8FromUtf16("12345678".AsSpan(), buffer.AsSpan());
        var afterFastReject = buffer.AsNullTerminatedUtf8View().ToString();

        var overwriteThrew = false;
        try
        {
            InlineCStringHelper.OverwriteUtf8FromUtf16("ЯЯЯЯ".AsSpan(), buffer.AsSpan());
        }
        catch (ArgumentException)
        {
            overwriteThrew = true;
        }

        var afterThrow = buffer.AsNullTerminatedUtf8View().ToString();
        var longWithNullOk = InlineCStringHelper.TryOverwriteUtf8FromUtf16("ok\0_123456789".AsSpan(), buffer.AsSpan());
        var afterLongWithNull = buffer.AsNullTerminatedUtf8View().ToString();
        var scratchOk = InlineCStringHelper.TryOverwriteUtf8FromUtf16("ABCDEF".AsSpan(), buffer.AsSpan());
        var afterScratchOk = buffer.AsNullTerminatedUtf8View().ToString();
        InlineCStringHelper.OverwriteUtf8FromString("Я!", buffer.AsSpan());
        var afterFastOk = buffer.AsNullTerminatedUtf8View().ToString();
        var clearNullOk = InlineCStringHelper.TryOverwriteUtf8FromString(null, buffer.AsSpan());

        // Assert
        Assert.False(scratchFail);
        Assert.Equal("STAY_OK", afterScratchFail);
        Assert.False(fastRejectFail);
        Assert.Equal("STAY_OK", afterFastReject);
        Assert.True(overwriteThrew);
        Assert.Equal("STAY_OK", afterThrow);
        Assert.True(longWithNullOk);
        Assert.Equal("ok", afterLongWithNull);
        Assert.True(scratchOk);
        Assert.Equal("ABCDEF", afterScratchOk);
        Assert.Equal("Я!", afterFastOk);
        Assert.True(clearNullOk);
        Assert.Equal((byte)0, buffer[0]);
    }

    [Fact]
    public void TryOverwriteUtf8FromUtf16_LargeBufferSinglePassAndMultiPassBranches_PreserveExistingContentOnFailure()
    {
        // Arrange
        Span<byte> buffer = stackalloc byte[300];
        InlineCStringHelper.WriteUtf8("LARGE_INTACT"u8, buffer);
        var failSinglePassChars = new string('Я', 160);
        var okSinglePassChars = new string('A', 120);
        var failMultiPassChars = new string('Я', 280);
        var okMultiPassChars = new string('B', 280);

        // Act
        var singlePassRejected = InlineCStringHelper.TryOverwriteUtf8FromUtf16(failSinglePassChars, buffer);
        var preservedAfterSinglePass = buffer[..12].SequenceEqual("LARGE_INTACT"u8);
        var multiPassRejected = InlineCStringHelper.TryOverwriteUtf8FromUtf16(failMultiPassChars, buffer);
        var preservedAfterMultiPass = buffer[..12].SequenceEqual("LARGE_INTACT"u8);
        var singlePassSucceeded = InlineCStringHelper.TryOverwriteUtf8FromUtf16(okSinglePassChars, buffer);
        var byte119 = buffer[119];
        var term120 = buffer[120];
        var multiPassSucceeded = InlineCStringHelper.TryOverwriteUtf8FromUtf16(okMultiPassChars, buffer);

        // Assert
        Assert.False(singlePassRejected);
        Assert.True(preservedAfterSinglePass);
        Assert.False(multiPassRejected);
        Assert.True(preservedAfterMultiPass);
        Assert.True(singlePassSucceeded);
        Assert.Equal((byte)'A', byte119);
        Assert.Equal((byte)0, term120);
        Assert.True(multiPassSucceeded);
        Assert.Equal((byte)'B', buffer[279]);
        Assert.Equal((byte)0, buffer[280]);
    }

    [Fact]
    public void WriteUtf8TruncatedAndFromStringTruncated_RuneBoundariesAndOneByteBuffer_TruncateWithoutSplittingRune()
    {
        // Arrange
        InlineBuffer8<byte> utf8FromBytes = default;
        InlineBuffer8<byte> utf8FromStr = default;
        InlineBuffer2<byte> oneByte = default;
        utf8FromBytes.Fill(0xCC);
        utf8FromStr.Fill(0xCC);
        oneByte.Fill(0xCC);

        // Act
        InlineCStringHelper.WriteUtf8Truncated("A🚀BCD"u8, utf8FromBytes.AsSpan(0, 4));
        InlineCStringHelper.WriteUtf8FromStringTruncated("A🚀BCD", utf8FromStr.AsSpan(0, 4));
        InlineCStringHelper.WriteUtf8FromStringTruncated("ABC", oneByte.AsSpan(0, 1));

        // Assert
        Assert.Equal((byte)'A', utf8FromBytes[0]);
        Assert.Equal((byte)0, utf8FromBytes[1]);
        Assert.Equal((byte)0, utf8FromBytes[3]);
        Assert.Equal((byte)'A', utf8FromStr[0]);
        Assert.Equal((byte)0, utf8FromStr[1]);
        Assert.Equal((byte)0, oneByte[0]);
    }

    [Fact]
    public void WriteUtf8FromPointerAndLength_ValidNullAndZeroLength_CopyNullTerminatedOrClear()
    {
        // Arrange
        InlineBuffer16<byte> buffer = default;
        var source = "A🚀Я\0Extra"u8.ToArray();

        // Act & Assert
        fixed (byte* pUtf8 = source)
        {
            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointer(pUtf8, buffer.AsSpan());
            Assert.Equal("A🚀Я", buffer.AsNullTerminatedUtf8View().ToString());
            Assert.Equal((byte)0, buffer[7]);
            Assert.Equal((byte)0, buffer[15]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointer(ReadOnlyPtr<byte>.Null, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLength(pUtf8, 5, buffer.AsSpan());
            Assert.Equal("A🚀", buffer.AsNullTerminatedUtf8View().ToString());

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLength(pUtf8, 0, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);

            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, 0, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf8FromPointerTruncatedAndLengthTruncated_RuneBoundaries_OmitIncompleteRune()
    {
        // Arrange
        InlineBuffer16<byte> buffer = default;
        var source = "A🚀Я\0Extra"u8.ToArray();

        // Act & Assert
        fixed (byte* pUtf8 = source)
        {
            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(pUtf8, buffer.AsSpan(0, 4));
            Assert.Equal((byte)'A', buffer[0]);
            Assert.Equal((byte)0, buffer[1]);
            Assert.Equal((byte)0, buffer[3]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(pUtf8 + 1, buffer.AsSpan(0, 2));
            Assert.Equal((byte)0, buffer[0]);
            Assert.Equal((byte)0, buffer[1]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte>.Null, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(pUtf8, 5, buffer.AsSpan(0, 4));
            Assert.Equal((byte)'A', buffer[0]);
            Assert.Equal((byte)0, buffer[1]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(pUtf8, 0, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);

            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, 0, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf8FromPointerLengthOverloads_InvalidArguments_ThrowExpectedExceptions()
    {
        // Arrange
        const int PositiveLength = 2;
        const int NegativeLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, PositiveLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, NegativeLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, PositiveLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, NegativeLength, dst.AsSpan());
        });
    }

    [Fact]
    public void WriteUtf8FromUtf16PointerOverloads_ValidNullAndTruncated_TranscodeAndRespectRuneBoundaries()
    {
        // Arrange
        InlineBuffer16<byte> buffer = default;
        var srcUtf16 = "AB🚀Z_tail\0Extra".ToCharArray();

        // Act & Assert
        fixed (char* pUtf16 = srcUtf16)
        {
            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16Pointer(pUtf16, buffer.AsSpan());
            Assert.Equal("AB🚀Z_tail", buffer.AsNullTerminatedUtf8View().ToString());

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char>.Null, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(pUtf16, buffer.AsSpan(0, 5));
            Assert.Equal("AB"u8, buffer.AsReadOnlySpan(0, 2));
            Assert.Equal((byte)0, buffer[2]);
            Assert.Equal((byte)0, buffer[4]);

            buffer.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char>.Null, buffer.AsSpan());
            Assert.Equal((byte)0, buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf16TryWriteUtf16AndFromString_ValidEmbeddedNullAndOverflow_BehaveCorrectly()
    {
        // Arrange
        InlineBuffer8<char> buffer = default;
        buffer.Fill('X');

        // Act
        InlineCStringHelper.WriteUtf16FromString("Hi\0tail", buffer.AsSpan());
        var writtenShort = buffer.AsNullTerminatedUtf16View().ToString();
        InlineCStringHelper.WriteUtf16FromString(null, buffer.AsSpan());
        var firstAfterNull = buffer[0];
        InlineCStringHelper.WriteUtf16("abcdef\0_long_extra", buffer.AsSpan());
        var writtenLongEmbedded = buffer.AsNullTerminatedUtf16View().ToString();
        var tryNullOk = InlineCStringHelper.TryWriteUtf16FromString(null, buffer.AsSpan());
        var tryLongEmbeddedOk = InlineCStringHelper.TryWriteUtf16("abcdef\0_long_extra", buffer.AsSpan());
        var tryOverflow = InlineCStringHelper.TryWriteUtf16("12345678", buffer.AsSpan());

        // Assert
        Assert.Equal("Hi", writtenShort);
        Assert.Equal('\0', firstAfterNull);
        Assert.Equal("abcdef", writtenLongEmbedded);
        Assert.True(tryNullOk);
        Assert.True(tryLongEmbeddedOk);
        Assert.False(tryOverflow);
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer4<char> small = default;
            InlineCStringHelper.WriteUtf16("ABCD", small.AsSpan());
        });
    }

    [Fact]
    public void WriteUtf16FromUtf8AndTryWriteUtf16FromUtf8_ValidEmptyEmbeddedNullAndOverflow_DecodeOrReject()
    {
        // Arrange
        InlineBuffer16<char> buffer = default;
        buffer.Fill('Z');

        // Act
        InlineCStringHelper.WriteUtf16FromUtf8("Мир🚀\0Tail"u8, buffer.AsSpan());
        var decoded = buffer.AsNullTerminatedUtf16View().ToString();
        var zeroAt5 = buffer[5];
        var zeroAt15 = buffer[15];

        buffer.Fill('Z');
        InlineCStringHelper.WriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, buffer.AsSpan());
        var zeroAfterEmpty = buffer[0];

        InlineCStringHelper.WriteUtf16FromUtf8("hi\0_01234567890123456789"u8, buffer.AsSpan(0, 4));
        var decodedLongEmbedded = buffer.AsReadOnlySpan(0, 2).ToString();

        var tryEmptyOk = InlineCStringHelper.TryWriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, buffer.AsSpan());
        var tryCyrillicOk = InlineCStringHelper.TryWriteUtf16FromUtf8("Привет\0Cut"u8, buffer.AsSpan());
        var tryDecoded = buffer.AsNullTerminatedUtf16View().ToString();
        var tryLongEmbeddedOk = InlineCStringHelper.TryWriteUtf16FromUtf8("ok\0_01234567890123456789"u8, buffer.AsSpan(0, 4));
        var tryOverflowExact = InlineCStringHelper.TryWriteUtf16FromUtf8("ABCD"u8, buffer.AsSpan(0, 4));
        var tryOverflowFast = InlineCStringHelper.TryWriteUtf16FromUtf8("0123456789"u8, buffer.AsSpan(0, 3));

        // Assert
        Assert.Equal("Мир🚀", decoded);
        Assert.Equal('\0', zeroAt5);
        Assert.Equal('\0', zeroAt15);
        Assert.Equal('\0', zeroAfterEmpty);
        Assert.Equal("hi", decodedLongEmbedded);
        Assert.True(tryEmptyOk);
        Assert.True(tryCyrillicOk);
        Assert.Equal("Привет", tryDecoded);
        Assert.True(tryLongEmbeddedOk);
        Assert.False(tryOverflowExact);
        Assert.False(tryOverflowFast);
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer16<char> small = default;
            InlineCStringHelper.WriteUtf16FromUtf8("TooManyAsciiChars!"u8, small.AsSpan(0, 4));
        });
        Assert.Throws<ArgumentException>(static () =>
        {
            InlineBuffer16<char> small = default;
            InlineCStringHelper.WriteUtf16FromUtf8("ABCD"u8, small.AsSpan(0, 4));
        });
    }

    [Fact]
    public void OverwriteUtf16FromUtf8AndTryOverwrite_SmallBufferBranches_PreserveExistingContentOnFailure()
    {
        // Arrange
        InlineBuffer8<char> buffer = default;
        InlineCStringHelper.WriteUtf16("KEEPME!", buffer.AsSpan());

        // Act
        var scratchFail = InlineCStringHelper.TryOverwriteUtf16FromUtf8("12345678"u8, buffer.AsSpan());
        var afterScratchFail = buffer.AsNullTerminatedUtf16View().ToString();
        var fastRejectFail = InlineCStringHelper.TryOverwriteUtf16FromUtf8("0123456789012345678901234"u8, buffer.AsSpan());
        var afterFastReject = buffer.AsNullTerminatedUtf16View().ToString();

        var overwriteThrew = false;
        try
        {
            InlineCStringHelper.OverwriteUtf16FromUtf8("12345678"u8, buffer.AsSpan());
        }
        catch (ArgumentException)
        {
            overwriteThrew = true;
        }

        var afterThrow = buffer.AsNullTerminatedUtf16View().ToString();
        var longEmbeddedOk = InlineCStringHelper.TryOverwriteUtf16FromUtf8("ab\0_0123456789012345678901234"u8, buffer.AsSpan());
        var afterLongEmbedded = buffer.AsNullTerminatedUtf16View().ToString();
        var scratchOk = InlineCStringHelper.TryOverwriteUtf16FromUtf8("Привет"u8, buffer.AsSpan());
        var afterScratchOk = buffer.AsNullTerminatedUtf16View().ToString();
        InlineCStringHelper.OverwriteUtf16FromUtf8("Hi!"u8, buffer.AsSpan());
        var afterFastOk = buffer.AsNullTerminatedUtf16View().ToString();
        var emptyOk = InlineCStringHelper.TryOverwriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, buffer.AsSpan());

        // Assert
        Assert.False(scratchFail);
        Assert.Equal("KEEPME!", afterScratchFail);
        Assert.False(fastRejectFail);
        Assert.Equal("KEEPME!", afterFastReject);
        Assert.True(overwriteThrew);
        Assert.Equal("KEEPME!", afterThrow);
        Assert.True(longEmbeddedOk);
        Assert.Equal("ab", afterLongEmbedded);
        Assert.True(scratchOk);
        Assert.Equal("Привет", afterScratchOk);
        Assert.Equal("Hi!", afterFastOk);
        Assert.True(emptyOk);
        Assert.Equal('\0', buffer[0]);
    }

    [Fact]
    public void TryOverwriteUtf16FromUtf8_LargeBufferSinglePassAndMultiPassBranches_PreserveExistingContentOnFailure()
    {
        // Arrange
        InlineBuffer256<char> buffer = default;
        InlineCStringHelper.WriteUtf16("PRESERVED_LARGE", buffer.AsSpan(0, 140));
        var ascii150 = Encoding.UTF8.GetBytes(new string('A', 150));
        var cyrillic100 = Encoding.UTF8.GetBytes(new string('Я', 100));
        var ascii260 = Encoding.UTF8.GetBytes(new string('B', 260));
        var cyrillic150 = Encoding.UTF8.GetBytes(new string('Я', 150));

        // Act
        var singlePassRejected = InlineCStringHelper.TryOverwriteUtf16FromUtf8(ascii150, buffer.AsSpan(0, 140));
        var preservedAfterSinglePass = buffer.AsReadOnlySpan(0, 15).ToString();
        var multiPassRejected = InlineCStringHelper.TryOverwriteUtf16FromUtf8(ascii260, buffer.AsSpan(0, 200));
        var preservedAfterMultiPass = buffer.AsReadOnlySpan(0, 15).ToString();
        var singlePassSucceeded = InlineCStringHelper.TryOverwriteUtf16FromUtf8(cyrillic100, buffer.AsSpan(0, 140));
        var decoded100 = buffer.AsReadOnlySpan(0, 100).ToString();
        var term100 = buffer[100];
        var multiPassSucceeded = InlineCStringHelper.TryOverwriteUtf16FromUtf8(cyrillic150, buffer.AsSpan(0, 200));

        // Assert
        Assert.False(singlePassRejected);
        Assert.Equal("PRESERVED_LARGE", preservedAfterSinglePass);
        Assert.False(multiPassRejected);
        Assert.Equal("PRESERVED_LARGE", preservedAfterMultiPass);
        Assert.True(singlePassSucceeded);
        Assert.Equal(new string('Я', 100), decoded100);
        Assert.Equal('\0', term100);
        Assert.True(multiPassSucceeded);
        Assert.Equal('Я', buffer[149]);
        Assert.Equal('\0', buffer[150]);
    }

    [Fact]
    public void WriteUtf16TruncatedAndFromUtf8Truncated_SurrogateBoundariesAndOneCharBuffer_NeverLeaveUnpairedHighSurrogate()
    {
        // Arrange
        InlineBuffer16<char> fromUtf8 = default;
        InlineBuffer16<char> fromStr = default;
        InlineBuffer2<char> oneChar = default;
        fromUtf8.Fill('Z');
        fromStr.Fill('Z');
        oneChar.Fill('Z');

        // Act
        InlineCStringHelper.WriteUtf16FromUtf8Truncated("AB🚀CD_01234567890123456789"u8, fromUtf8.AsSpan(0, 4));
        InlineCStringHelper.WriteUtf16FromStringTruncated("AB🚀CD", fromStr.AsSpan(0, 4));
        InlineCStringHelper.WriteUtf16FromUtf8Truncated("ABC"u8, oneChar.AsSpan(0, 1));

        // Assert
        Assert.Equal('A', fromUtf8[0]);
        Assert.Equal('B', fromUtf8[1]);
        Assert.Equal('\0', fromUtf8[2]);
        Assert.Equal('\0', fromUtf8[3]);
        Assert.Equal('A', fromStr[0]);
        Assert.Equal('B', fromStr[1]);
        Assert.Equal('\0', fromStr[2]);
        Assert.Equal('\0', oneChar[0]);
    }

    [Fact]
    public void WriteUtf16FromPointerAndLength_ValidNullAndZeroLength_CopyNullTerminatedOrClear()
    {
        // Arrange
        InlineBuffer16<char> buffer = default;
        var srcUtf16 = "AB🚀Z\0Extra".ToCharArray();

        // Act & Assert
        fixed (char* pUtf16 = srcUtf16)
        {
            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointer(pUtf16, buffer.AsSpan());
            Assert.Equal("AB🚀Z", buffer.AsNullTerminatedUtf16View().ToString());
            Assert.Equal('\0', buffer[5]);
            Assert.Equal('\0', buffer[15]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointer(ReadOnlyPtr<char>.Null, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLength(pUtf16, 4, buffer.AsSpan());
            Assert.Equal("AB🚀", buffer.AsNullTerminatedUtf16View().ToString());

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLength(pUtf16, 0, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);

            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, 0, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf16FromPointerTruncatedAndLengthTruncated_SurrogateBoundaries_OmitUnpairedHighSurrogate()
    {
        // Arrange
        InlineBuffer16<char> buffer = default;
        var srcUtf16 = "AB🚀Z\0Extra".ToCharArray();

        // Act & Assert
        fixed (char* pUtf16 = srcUtf16)
        {
            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(pUtf16, buffer.AsSpan(0, 4));
            Assert.Equal('A', buffer[0]);
            Assert.Equal('B', buffer[1]);
            Assert.Equal('\0', buffer[2]);
            Assert.Equal('\0', buffer[3]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(pUtf16 + 2, buffer.AsSpan(0, 2));
            Assert.Equal('\0', buffer[0]);
            Assert.Equal('\0', buffer[1]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(ReadOnlyPtr<char>.Null, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pUtf16, 5, buffer.AsSpan(0, 4));
            Assert.Equal('A', buffer[0]);
            Assert.Equal('B', buffer[1]);
            Assert.Equal('\0', buffer[2]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pUtf16, 0, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);

            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, 0, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf16FromUtf8PointerOverloads_ValidNullAndTruncated_DecodeAndRespectSurrogateBoundaries()
    {
        // Arrange
        InlineBuffer16<char> buffer = default;
        var shortUtf8 = "AB🚀Z\0"u8.ToArray();
        var longUtf8 = "AB🚀Z_01234567890123456789\0"u8.ToArray();

        // Act & Assert
        fixed (byte* pShort = shortUtf8)
        fixed (byte* pLong = longUtf8)
        {
            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8Pointer(pShort, buffer.AsSpan());
            Assert.Equal("AB🚀Z", buffer.AsNullTerminatedUtf16View().ToString());

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte>.Null, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(pLong, buffer.AsSpan(0, 4));
            Assert.Equal('A', buffer[0]);
            Assert.Equal('B', buffer[1]);
            Assert.Equal('\0', buffer[2]);
            Assert.Equal('\0', buffer[3]);

            buffer.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte>.Null, buffer.AsSpan());
            Assert.Equal('\0', buffer[0]);
        }
    }

    [Fact]
    public void WriteUtf16FromPointerLengthOverloads_InvalidArguments_ThrowExpectedExceptions()
    {
        // Arrange
        const int PositiveLength = 2;
        const int NegativeLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, PositiveLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, NegativeLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, PositiveLength, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, NegativeLength, dst.AsSpan());
        });
    }
}
