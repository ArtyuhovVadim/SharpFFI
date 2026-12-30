using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe class Utf8StringTests
{
    private static T AddViaOperators<T>(T left, T right)
        where T : IAdditionOperators<T, T, T> => left + right;

    private static bool AreOrderedViaOperators<T>(T smaller, T larger, T equalToSmaller)
        where T : IComparisonOperators<T, T, bool>
        => smaller < larger
            && smaller <= larger
            && smaller <= equalToSmaller
            && larger > smaller
            && larger >= smaller
            && equalToSmaller >= smaller
            && smaller == equalToSmaller
            && smaller != larger;

    private static List<Rune> CollectRunes(Utf8RuneEnumerator enumerator)
    {
        var runes = new List<Rune>();
        foreach (var rune in enumerator)
        {
            runes.Add(rune);
        }

        return runes;
    }

    private static string CollectChars(Utf8CharEnumerator enumerator)
    {
        var builder = new StringBuilder();
        foreach (var ch in enumerator)
        {
            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static List<string> CollectLines(Utf8LineEnumerator enumerator)
    {
        var lines = new List<string>();
        foreach (var line in enumerator)
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    private static string FormatWithIFormattable<T>(T value, string? format = null, IFormatProvider? provider = null)
        where T : IFormattable => value.ToString(format, provider);

    private static bool TryFormatWithISpanFormattable<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable => value.TryFormat(destination, out charsWritten, "G", CultureInfo.InvariantCulture);

    private static bool TryFormatWithIUtf8SpanFormattable<T>(T value, Span<byte> utf8Destination, out int bytesWritten)
        where T : IUtf8SpanFormattable => value.TryFormat(utf8Destination, out bytesWritten, "G", CultureInfo.InvariantCulture);

    private static T ParseWithIParsable<T>(string text, IFormatProvider? provider = null)
        where T : IParsable<T> => T.Parse(text, provider);

    private static bool TryParseWithIParsable<T>(string? text, out T? result)
        where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseWithISpanParsable<T>(ReadOnlySpan<char> text)
        where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseWithISpanParsable<T>(ReadOnlySpan<char> text, out T? result)
        where T : ISpanParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text)
        where T : IUtf8SpanParsable<T> => T.Parse(utf8Text, CultureInfo.InvariantCulture);

    private static bool TryParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, out T? result)
        where T : IUtf8SpanParsable<T> => T.TryParse(utf8Text, CultureInfo.InvariantCulture, out result);

    [Fact]
    public void SizeOf_Utf8String_MatchesPointerSize()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<Utf8String>();

        // Assert
        Assert.Equal(nint.Size, size);
    }

    [Fact]
    public void Default_PropertiesAndEquality_MatchEmpty()
    {
        // Arrange & Act
        Utf8String defaultValue = default;
        var emptyValue = Utf8String.Empty;

        // Assert
        Assert.True(defaultValue.IsEmpty);
        Assert.Equal(0, defaultValue.Length);
        Assert.True(defaultValue.Span.IsEmpty);
        Assert.True(defaultValue.IsAscii);
        Assert.True(defaultValue.IsValidUtf8);
        Assert.Equal(string.Empty, defaultValue.ToString());
        Assert.Equal(emptyValue, defaultValue);
        Assert.True(defaultValue == emptyValue);
        Assert.Equal(emptyValue.GetHashCode(), defaultValue.GetHashCode());
    }

    [Fact]
    public void Empty_Properties_ReportZeroLengthValidAsciiAndUtf8()
    {
        // Arrange & Act
        var emptyValue = Utf8String.Empty;

        // Assert
        Assert.True(emptyValue.IsEmpty);
        Assert.Equal(0, emptyValue.Length);
        Assert.True(emptyValue.Span.IsEmpty);
        Assert.True(emptyValue.IsAscii);
        Assert.True(emptyValue.IsValidUtf8);
        Assert.Equal(string.Empty, emptyValue.ToString());
    }

    [Fact]
    public void GetPinnableReference_DefaultAndEmpty_PointToNonNullZeroTerminator()
    {
        // Arrange
        Utf8String defaultValue = default;
        var emptyValue = Utf8String.Empty;

        // Act
        bool isDefaultNonNull;
        bool isEmptyNonNull;
        byte defaultByte;
        byte emptyByte;
        fixed (byte* pDefault = defaultValue)
        fixed (byte* pEmpty = emptyValue)
        {
            isDefaultNonNull = pDefault != null;
            isEmptyNonNull = pEmpty != null;
            defaultByte = *pDefault;
            emptyByte = *pEmpty;
        }

        // Assert
        Assert.True(isDefaultNonNull);
        Assert.True(isEmptyNonNull);
        Assert.Equal((byte)0, defaultByte);
        Assert.Equal((byte)0, emptyByte);
    }

    [Fact]
    public void GetPinnableReference_NonEmpty_PointsToFirstByteAndNullTerminator()
    {
        // Arrange
        var text = Utf8String.FromString("ABCDE");

        // Act
        byte firstByte;
        byte terminatorByte;
        fixed (byte* pointer = text)
        {
            firstByte = pointer[0];
            terminatorByte = pointer[text.Length];
        }

        // Assert
        Assert.Equal((byte)'A', firstByte);
        Assert.Equal((byte)0, terminatorByte);
    }

    [Fact]
    public void Create_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        const int invalidLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8String.Create(invalidLength, 0, static (_, _) => { }));
    }

    [Fact]
    public void Create_NullAction_ThrowsArgumentNullException()
    {
        // Arrange
        const int length = 4;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(static () => _ = Utf8String.Create(length, 0, null!));
    }

    [Fact]
    public void Create_ZeroLength_ReturnsEmptyWithoutInvokingCallback()
    {
        // Arrange
        var callbackInvoked = false;

        // Act
        var created = Utf8String.Create(0, 0, (_, _) => callbackInvoked = true);

        // Assert
        Assert.False(callbackInvoked);
        Assert.Equal(Utf8String.Empty, created);
        Assert.True(created.IsEmpty);
    }

    [Fact]
    public void Create_WithRefStructState_PopulatesNullTerminatedUtf8String()
    {
        // Arrange
        var sourceState = "SharpFFI"u8;

        // Act
        var created = Utf8String.Create(sourceState.Length, sourceState, static (destination, state) => state.CopyTo(destination));

        // Assert
        Assert.Equal(8, created.Length);
        Assert.Equal("SharpFFI", created.ToString());
    }

    [Fact]
    public void Create_CallbackWritesEmbeddedNull_TruncatesAtFirstNullByte()
    {
        // Arrange
        const int requestedLength = 6;

        // Act
        var created = Utf8String.Create(requestedLength, 0, static (span, _) => "hi\0zzz"u8.CopyTo(span));

        // Assert
        Assert.Equal(2, created.Length);
        Assert.Equal("hi", created.ToString());
    }

    [Fact]
    public void FromString_Null_ReturnsEmpty()
    {
        // Arrange
        string? input = null;

        // Act
        var result = Utf8String.FromString(input);

        // Assert
        Assert.True(result.IsEmpty);
        Assert.Equal(Utf8String.Empty, result);
    }

    [Theory]
    [InlineData("", 0, true)]
    [InlineData("ab", 2, true)]
    [InlineData("Hello", 5, true)]
    [InlineData("Я!", 3, false)]
    [InlineData("abcdПривет", 16, false)]
    [InlineData("Привет", 12, false)]
    [InlineData("你好", 6, false)]
    [InlineData("🔥🚀", 8, false)]
    public void FromString_AsciiAndUnicodeInputs_EncodesExpectedUtf8Bytes(string input, int expectedByteLength, bool expectedIsAscii)
    {
        // Arrange
        var expectedBytes = Encoding.UTF8.GetBytes(input);

        // Act
        var result = Utf8String.FromString(input);

        // Assert
        Assert.Equal(expectedByteLength, result.Length);
        Assert.Equal(expectedIsAscii, result.IsAscii);
        Assert.True(result.IsValidUtf8);
        Assert.Equal(input, result.ToString());
        Assert.True(result.Span.SequenceEqual(expectedBytes));
    }

    [Theory]
    [InlineData("abc\0ignored", "abc", 3)]
    [InlineData("\0leading", "", 0)]
    [InlineData("Test\0", "Test", 4)]
    public void FromString_EmbeddedNull_TruncatesAtFirstNullCharacter(string input, string expectedText, int expectedLength)
    {
        // Arrange
        var expectedEmpty = expectedLength == 0;

        // Act
        var result = Utf8String.FromString(input);

        // Assert
        Assert.Equal(expectedLength, result.Length);
        Assert.Equal(expectedEmpty, result.IsEmpty);
        Assert.Equal(expectedText, result.ToString());
    }

    [Fact]
    public void FromUtf16Span_LongAsciiExceedingSinglePassThreshold_EncodesAllBytes()
    {
        // Arrange
        var longAscii = new string('A', 300);

        // Act
        var result = Utf8String.FromUtf16Span(longAscii.AsSpan());

        // Assert
        Assert.Equal(300, result.Length);
        Assert.True(result.IsAscii);
        Assert.Equal(longAscii, result.ToString());
    }

    [Fact]
    public void FromUtf16Span_LongUnicodeExceedingSinglePassThreshold_EncodesAllBytes()
    {
        // Arrange
        var longUnicode = new string('Я', 300);
        var expectedBytes = Encoding.UTF8.GetBytes(longUnicode);

        // Act
        var result = Utf8String.FromUtf16Span(longUnicode.AsSpan());

        // Assert
        Assert.Equal(expectedBytes.Length, result.Length);
        Assert.False(result.IsAscii);
        Assert.True(result.IsValidUtf8);
        Assert.Equal(longUnicode, result.ToString());
    }

    [Fact]
    public void FromUtf16Span_ShortAndLongUnpairedSurrogates_ReplacesWithUtf8ReplacementChar()
    {
        // Arrange
        const string shortSlicedSurrogate = "hello_world_123456789012\uD83D";
        var longBrokenSurrogates = new string('A', 130) + "\uD800" + new string('Я', 80) + "\uDC00" + new string('Z', 150) + "\uD83D";
        var expectedShortBytes = Encoding.UTF8.GetBytes(shortSlicedSurrogate);
        var expectedLongBytes = Encoding.UTF8.GetBytes(longBrokenSurrogates);

        // Act
        var shortResult = Utf8String.FromUtf16Span(shortSlicedSurrogate.AsSpan());
        var longResult = Utf8String.FromUtf16Span(longBrokenSurrogates.AsSpan());

        // Assert
        Assert.True(shortResult.IsValidUtf8);
        Assert.True(shortResult.Span.SequenceEqual(expectedShortBytes));
        Assert.True(longResult.IsValidUtf8);
        Assert.True(longResult.Span.SequenceEqual(expectedLongBytes));
    }

    [Fact]
    public void FromUtf8Span_EmbeddedNullAndEmpty_TruncatesAtFirstNullByte()
    {
        // Arrange
        var middleNull = "xy\0tail"u8;
        var leadingNull = "\0leading"u8;

        // Act
        var fromMiddleNull = Utf8String.FromUtf8Span(middleNull);
        var fromLeadingNull = Utf8String.FromUtf8Span(leadingNull);
        var fromEmpty = Utf8String.FromUtf8Span(ReadOnlySpan<byte>.Empty);

        // Assert
        Assert.Equal(2, fromMiddleNull.Length);
        Assert.Equal("xy", fromMiddleNull.ToString());
        Assert.True(fromLeadingNull.IsEmpty);
        Assert.True(fromEmpty.IsEmpty);
    }

    [Fact]
    public void FromUtf8Span_MalformedUtf8Bytes_PreservesRawBytesAndReportsInvalidUtf8()
    {
        // Arrange
        ReadOnlySpan<byte> invalidBytes = [0x41, 0xFF, 0x42];

        // Act
        var result = Utf8String.FromUtf8Span(invalidBytes);

        // Assert
        Assert.False(result.IsAscii);
        Assert.False(result.IsValidUtf8);
        Assert.True(result.Span.SequenceEqual(invalidBytes));
        Assert.Equal("A\uFFFDB", result.ToString());
    }

    [Fact]
    public void FromPointerLength_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf8String.FromPointerLength(nullPointer, -1));
    }

    [Fact]
    public void FromPointerLength_NullPointerWithPositiveLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = Utf8String.FromPointerLength(nullPointer, 1));
    }

    [Fact]
    public void FromPointerLength_ZeroLengthAndValidSlices_CopiesPrefixOrTruncatesAtEmbeddedNull()
    {
        // Arrange
        var rawBytes = "Hello\0Ignored"u8.ToArray();

        // Act
        Utf8String fullTruncated;
        Utf8String prefix;
        Utf8String zeroFromValid;
        fixed (byte* pBytes = rawBytes)
        {
            fullTruncated = Utf8String.FromPointerLength(pBytes, rawBytes.Length);
            prefix = Utf8String.FromPointerLength(pBytes, 3);
            zeroFromValid = Utf8String.FromPointerLength(pBytes, 0);
        }

        var zeroFromNull = Utf8String.FromPointerLength(ReadOnlyPtr<byte>.Null, 0);

        // Assert
        Assert.Equal("Hello", fullTruncated.ToString());
        Assert.Equal(5, fullTruncated.Length);
        Assert.Equal("Hel", prefix.ToString());
        Assert.Equal(3, prefix.Length);
        Assert.Equal(Utf8String.Empty, zeroFromValid);
        Assert.Equal(Utf8String.Empty, zeroFromNull);
    }

    [Fact]
    public void FromPointer_NullAndTerminatedBuffer_ReturnsExpectedUtf8String()
    {
        // Arrange
        var rawBytes = "Hello\0Ignored"u8.ToArray();

        // Act
        var fromNullPointer = Utf8String.FromPointer(ReadOnlyPtr<byte>.Null);
        Utf8String fromValidPointer;
        fixed (byte* pBytes = rawBytes)
        {
            fromValidPointer = Utf8String.FromPointer(pBytes);
        }

        // Assert
        Assert.Equal(Utf8String.Empty, fromNullPointer);
        Assert.Equal("Hello", fromValidPointer.ToString());
    }

    [Fact]
    public void FromUtf8CString_NullEmptyAndNonEmpty_ReturnsExpectedUtf8String()
    {
        // Arrange
        var rawBytes = "Hello\0Ignored"u8.ToArray();
        byte emptyTerminator = 0;

        // Act
        var fromNullCString = Utf8String.FromUtf8CString(ReadOnlyUtf8CString.Null);
        var fromEmptyCString = Utf8String.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(&emptyTerminator));
        Utf8String fromValidCString;
        fixed (byte* pBytes = rawBytes)
        {
            fromValidCString = Utf8String.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(pBytes));
        }

        // Assert
        Assert.Equal(Utf8String.Empty, fromNullCString);
        Assert.Equal(Utf8String.Empty, fromEmptyCString);
        Assert.Equal("Hello", fromValidCString.ToString());
    }

    [Fact]
    public void FromUtf16PointerLength_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf8String.FromUtf16PointerLength(nullPointer, -1));
    }

    [Fact]
    public void FromUtf16PointerLength_NullPointerWithPositiveLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = Utf8String.FromUtf16PointerLength(nullPointer, 2));
    }

    [Fact]
    public void FromUtf16PointerLength_ZeroLengthAndValidSlices_EncodesPrefixOrTruncatesAtEmbeddedNull()
    {
        // Arrange
        var rawChars = "Привет🚀\0Tail".ToCharArray();

        // Act
        Utf8String fullTruncated;
        Utf8String prefix;
        Utf8String zeroFromValid;
        fixed (char* pChars = rawChars)
        {
            fullTruncated = Utf8String.FromUtf16PointerLength(pChars, rawChars.Length);
            prefix = Utf8String.FromUtf16PointerLength(pChars, 6);
            zeroFromValid = Utf8String.FromUtf16PointerLength(pChars, 0);
        }

        var zeroFromNull = Utf8String.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0);

        // Assert
        Assert.Equal("Привет🚀", fullTruncated.ToString());
        Assert.Equal(16, fullTruncated.Length);
        Assert.Equal("Привет", prefix.ToString());
        Assert.Equal(12, prefix.Length);
        Assert.Equal(Utf8String.Empty, zeroFromValid);
        Assert.Equal(Utf8String.Empty, zeroFromNull);
    }

    [Fact]
    public void FromUtf16Pointer_AndFromUtf16CString_NullAndNonEmpty_EncodeUtf16ToUtf8()
    {
        // Arrange
        var rawChars = "Привет🚀\0Tail".ToCharArray();

        // Act
        Utf8String fromPointer;
        Utf8String fromCString;
        fixed (char* pChars = rawChars)
        {
            fromPointer = Utf8String.FromUtf16Pointer(pChars);
            fromCString = Utf8String.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(pChars));
        }

        var fromNullPointer = Utf8String.FromUtf16Pointer(ReadOnlyPtr<char>.Null);
        var fromNullCString = Utf8String.FromUtf16CString(ReadOnlyUtf16CString.Null);

        // Assert
        Assert.Equal("Привет🚀", fromPointer.ToString());
        Assert.Equal("Привет🚀", fromCString.ToString());
        Assert.Equal(Utf8String.Empty, fromNullPointer);
        Assert.Equal(Utf8String.Empty, fromNullCString);
    }

    [Fact]
    public void Indexers_IntIndexAndRange_ReturnExpectedBytesAndView()
    {
        // Arrange
        var text = Utf8String.FromString("  Привет, SharpFFI!  ");

        // Act
        var firstByte = text[0];
        var lastByte = text[^1];
        var slicedView = text[^11..^3];

        // Assert
        Assert.Equal((byte)' ', firstByte);
        Assert.Equal((byte)' ', lastByte);
        Assert.Equal("SharpFFI", slicedView.ToString());
    }

    [Fact]
    public void Indexer_OutOfBounds_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        var text = Utf8String.FromString("abc");

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = text[3]);
    }

    [Fact]
    public void RangeIndexer_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var text = Utf8String.FromString("abc");

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = text[1..5]);
    }

    [Fact]
    public void Concat_Utf8Strings_HandlesEmptyAndNonEmptyOperands()
    {
        // Arrange
        var left = Utf8String.FromString("SharpFFI");
        var right = Utf8String.FromString("UTF8");

        // Act
        var bothEmpty = Utf8String.Concat(Utf8String.Empty, default);
        var leftEmpty = Utf8String.Concat(Utf8String.Empty, right);
        var rightEmpty = Utf8String.Concat(left, Utf8String.Empty);
        var combined = Utf8String.Concat(left, right);

        // Assert
        Assert.Equal(Utf8String.Empty, bothEmpty);
        Assert.Equal("UTF8", leftEmpty.ToString());
        Assert.Equal("SharpFFI", rightEmpty.ToString());
        Assert.Equal("SharpFFIUTF8", combined.ToString());
    }

    [Fact]
    public void AdditionOperator_DirectAndGenericIAdditionOperators_ConcatenatesStrings()
    {
        // Arrange
        var left = Utf8String.FromString("SharpFFI");
        var separator = Utf8String.FromUtf8Span("::"u8);
        var right = Utf8String.FromString("UTF8");

        // Act
        var directSum = left + separator + right;
        var genericSum = AddViaOperators(left, right);

        // Assert
        Assert.Equal("SharpFFI::UTF8", directSum.ToString());
        Assert.Equal("SharpFFIUTF8", genericSum.ToString());
    }

    [Fact]
    public void Concat_Utf8Spans_TruncatesEmbeddedNullsAndHandlesEmptyOperands()
    {
        // Arrange
        var leftWithNull = "left_\0drop"u8;
        var rightWithNull = "right\0drop"u8;
        var leadingNull = "\0drop"u8;

        // Act
        var combined = Utf8String.Concat(leftWithNull, rightWithNull);
        var leftEmpty = Utf8String.Concat(leadingNull, rightWithNull);
        var rightEmpty = Utf8String.Concat(leftWithNull, ReadOnlySpan<byte>.Empty);
        var bothEmpty = Utf8String.Concat(leadingNull, "\0"u8);

        // Assert
        Assert.Equal("left_right", combined.ToString());
        Assert.Equal("right", leftEmpty.ToString());
        Assert.Equal("left_", rightEmpty.ToString());
        Assert.Equal(Utf8String.Empty, bothEmpty);
    }

    [Fact]
    public void AsReadOnlySpan_AllOverloadsAndImplicitConversion_ReturnExpectedSlices()
    {
        // Arrange
        var text = Utf8String.FromString("SharpFFI!  ");

        // Act
        var fullSpan = text.AsReadOnlySpan();
        var startSpan = text.AsReadOnlySpan(8);
        var sliceSpan = text.AsReadOnlySpan(0, 8);
        ReadOnlySpan<byte> implicitSpan = text;

        // Assert
        Assert.True(fullSpan.SequenceEqual("SharpFFI!  "u8));
        Assert.True(startSpan.SequenceEqual("!  "u8));
        Assert.True(sliceSpan.SequenceEqual("SharpFFI"u8));
        Assert.True(implicitSpan.SequenceEqual("SharpFFI!  "u8));
    }

    [Fact]
    public void AsReadOnlyView_AllOverloadsAndImplicitConversion_ReturnExpectedViews()
    {
        // Arrange
        var text = Utf8String.FromString("SharpFFI!  ");

        // Act
        var fullView = text.AsReadOnlyView();
        var startView = text.AsReadOnlyView(8);
        var sliceView = text.AsReadOnlyView(0, 8);
        ReadOnlyUtf8StringView implicitView = text;

        // Assert
        Assert.Equal("SharpFFI!  ", fullView.ToString());
        Assert.Equal("!  ", startView.ToString());
        Assert.Equal("SharpFFI", sliceView.ToString());
        Assert.Equal("SharpFFI!  ", implicitView.ToString());
    }

    [Fact]
    public void CopyTo_TryCopyTo_AndToArray_CopyPayloadWithoutNullTerminator()
    {
        // Arrange
        var text = Utf8String.FromString("SharpFFI");
        var arrayDestination = new byte[8];
        InlineBuffer16<byte> inlineDestination = default;
        Span<byte> viewDestination = stackalloc byte[8];

        // Act
        text.CopyTo(arrayDestination);
        text.CopyTo(Utf8StringView.FromUtf8Span(viewDestination));
        var copiedToInline = text.TryCopyTo(inlineDestination);
        var copiedToTooShort = text.TryCopyTo(viewDestination[..4]);
        var copiedToEmpty = text.TryCopyTo(default);
        var toArray = text.ToArray();
        var emptyArray = Utf8String.Empty.ToArray();
        var defaultArray = default(Utf8String).ToArray();

        // Assert
        Assert.True(arrayDestination.AsSpan().SequenceEqual("SharpFFI"u8));
        Assert.True(viewDestination.SequenceEqual("SharpFFI"u8));
        Assert.True(copiedToInline);
        Assert.True(inlineDestination.AsReadOnlySpan(0, 8).SequenceEqual("SharpFFI"u8));
        Assert.False(copiedToTooShort);
        Assert.False(copiedToEmpty);
        Assert.True(toArray.AsSpan().SequenceEqual("SharpFFI"u8));
        Assert.Empty(emptyArray);
        Assert.Empty(defaultArray);
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        var text = Utf8String.FromString("Alpha");
        var shortDestination = new byte[4];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => text.CopyTo(shortDestination));
    }

    [Fact]
    public void GetEnumerator_AndEnumerateRunes_DecodeUnicodeScalarValues()
    {
        // Arrange
        var unicode = Utf8String.FromString("AЯ🚀");
        Rune[] expectedRunes = [new('A'), new('Я'), new(0x1F680)];

        // Act
        var foreachRunes = new List<Rune>();
        foreach (var rune in unicode)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(unicode.EnumerateRunes());

        // Assert
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
    }

    [Fact]
    public void EnumerateChars_UnicodeAndEmoji_DecodesUtf16Characters()
    {
        // Arrange
        var unicode = Utf8String.FromString("AЯ🚀");

        // Act
        var decodedChars = CollectChars(unicode.EnumerateChars());

        // Assert
        Assert.Equal("AЯ🚀", decodedChars);
    }

    [Fact]
    public void EnumerateLines_MultiLineText_YieldsLineViews()
    {
        // Arrange
        var multiLine = Utf8String.FromString("Hello\nWorld");
        string[] expectedLines = ["Hello", "World"];

        // Act
        var lines = CollectLines(multiLine.EnumerateLines());

        // Assert
        Assert.Equal(expectedLines, lines);
    }

    [Fact]
    public void Equals_TypedViewSpanComparisonAndObject_ReturnsExpectedResults()
    {
        // Arrange
        var alpha1 = Utf8String.FromString("Alpha");
        var alpha2 = Utf8String.FromUtf8Span("Alpha"u8);
        var beta = Utf8String.FromString("Beta");

        // Act
        var equalsSelf = alpha1.Equals(alpha1);
        var equalsCopy = alpha1.Equals(alpha2);
        var equalsDifferent = alpha1.Equals(beta);
        var equalsDefault = alpha1.Equals(default(Utf8String));
        var equalsObjectMatch = alpha1.Equals((object)alpha2);
        var equalsObjectMismatch = alpha1.Equals((object)beta);
        var equalsObjectNull = alpha1.Equals((object?)null);
        var equalsWrongType = alpha1.Equals("Alpha");
        var equalsViewMatch = alpha1.Equals(ReadOnlyUtf8StringView.FromUtf8Span("Alpha"u8));
        var equalsViewCaseMismatch = alpha1.Equals(ReadOnlyUtf8StringView.FromUtf8Span("alpha"u8));
        var equalsSpanIgnoreCase = alpha1.Equals("alpha"u8, StringComparison.OrdinalIgnoreCase);
        var equalsSpanOrdinalMismatch = alpha1.Equals("alpha"u8, StringComparison.Ordinal);

        // Assert
        Assert.True(equalsSelf);
        Assert.True(equalsCopy);
        Assert.False(equalsDifferent);
        Assert.False(equalsDefault);
        Assert.True(equalsObjectMatch);
        Assert.False(equalsObjectMismatch);
        Assert.False(equalsObjectNull);
        Assert.False(equalsWrongType);
        Assert.True(equalsViewMatch);
        Assert.False(equalsViewCaseMismatch);
        Assert.True(equalsSpanIgnoreCase);
        Assert.False(equalsSpanOrdinalMismatch);
    }

    [Fact]
    public void GetHashCode_EqualInstancesInDictionary_ResolvesKeysCorrectly()
    {
        // Arrange
        var lookup = new Dictionary<Utf8String, int>
        {
            [Utf8String.FromUtf8Span("alpha"u8)] = 1,
            [Utf8String.FromString("бета")] = 2
        };

        // Act
        var alphaValue = lookup[Utf8String.FromString("alpha")];
        var betaValue = lookup[Utf8String.FromUtf8Span("бета"u8)];

        // Assert
        Assert.Equal(1, alphaValue);
        Assert.Equal(2, betaValue);
    }

    [Fact]
    public void EqualityOperators_WithUtf8StringAndReadOnlySpan_ReturnExpectedResults()
    {
        // Arrange
        var alpha1 = Utf8String.FromString("SharpFFI");
        var alpha2 = Utf8String.FromUtf8Span("SharpFFI"u8);
        var beta = Utf8String.FromString("SharpFFJ");
        Utf8String defaultValue = default;

        // Act
        var strEqSame = alpha1 == alpha2;
        var strNeqSame = alpha1 != alpha2;
        var strNeqDiff = alpha1 != beta;
        var leftSpanEq = alpha1 == "SharpFFI"u8;
        var leftSpanNeq = alpha1 != "SharpFFJ"u8;
        var rightSpanEq = "SharpFFI"u8 == alpha1;
        var rightSpanNeq = "SharpFFJ"u8 != alpha1;
        var defaultEqEmptySpan = defaultValue == ""u8;

        // Assert
        Assert.True(strEqSame);
        Assert.False(strNeqSame);
        Assert.True(strNeqDiff);
        Assert.True(leftSpanEq);
        Assert.True(leftSpanNeq);
        Assert.True(rightSpanEq);
        Assert.True(rightSpanNeq);
        Assert.True(defaultEqEmptySpan);
    }

    [Fact]
    public void CompareTo_AndRelationalOperators_OrderLexicographically()
    {
        // Arrange
        var alpha1 = Utf8String.FromString("Alpha");
        var alpha2 = Utf8String.FromUtf8Span("Alpha"u8);
        var beta = Utf8String.FromString("Beta");

        // Act
        var sameRefComparison = alpha1.CompareTo(alpha1);
        var equalContentComparison = alpha1.CompareTo(alpha2);
        var lessComparison = alpha1.CompareTo(beta);
        var greaterComparison = beta.CompareTo(alpha1);
        var viewEqualComparison = alpha1.CompareTo(ReadOnlyUtf8StringView.FromUtf8Span("Alpha"u8));
        var viewLessComparison = alpha1.CompareTo(ReadOnlyUtf8StringView.FromUtf8Span("Beta"u8));
        var ignoreCaseComparison = alpha1.CompareTo("ALPHA"u8, StringComparison.OrdinalIgnoreCase);
        var ordinalCaseComparison = alpha1.CompareTo("ALPHA"u8, StringComparison.Ordinal);
        var objectNullComparison = alpha1.CompareTo((object?)null);
        var objectEqualComparison = alpha1.CompareTo((object)alpha2);
        var objectLessComparison = alpha1.CompareTo((object)beta);
        var operatorsValid = AreOrderedViaOperators(alpha1, beta, alpha2);

        // Assert
        Assert.Equal(0, sameRefComparison);
        Assert.Equal(0, equalContentComparison);
        Assert.True(lessComparison < 0);
        Assert.True(greaterComparison > 0);
        Assert.Equal(0, viewEqualComparison);
        Assert.True(viewLessComparison < 0);
        Assert.Equal(0, ignoreCaseComparison);
        Assert.True(ordinalCaseComparison > 0);
        Assert.Equal(1, objectNullComparison);
        Assert.Equal(0, objectEqualComparison);
        Assert.True(objectLessComparison < 0);
        Assert.True(operatorsValid);
    }

    [Fact]
    public void CompareTo_InvalidObjectType_ThrowsArgumentException()
    {
        // Arrange
        var alpha = Utf8String.FromString("Alpha");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo("Alpha"));
    }

    [Fact]
    public void TryFormat_CharDestinationSufficientAndTooSmall_WritesCharsOrResetsWritten()
    {
        // Arrange
        var sample = Utf8String.FromString("Мир🚀");
        Span<char> destination = stackalloc char[8];

        // Act
        var emptyOk = Utf8String.Empty.TryFormat(Span<char>.Empty, out var emptyWritten);
        var exactOk = sample.TryFormat(destination[..5], out var exactWritten);
        var decoded = destination[..exactWritten].ToString();
        var tooSmallOk = sample.TryFormat(destination[..4], out var failedWritten);

        // Assert
        Assert.True(emptyOk);
        Assert.Equal(0, emptyWritten);
        Assert.True(exactOk);
        Assert.Equal(5, exactWritten);
        Assert.Equal("Мир🚀", decoded);
        Assert.False(tooSmallOk);
        Assert.Equal(0, failedWritten);
    }

    [Fact]
    public void TryFormat_Utf8DestinationSufficientAndTooSmall_WritesBytesOrResetsWritten()
    {
        // Arrange
        var sample = Utf8String.FromString("Мир🚀");
        Span<byte> destination = stackalloc byte[16];

        // Act
        var fitOk = sample.TryFormat(destination, out var bytesWritten);
        var tooSmallOk = sample.TryFormat(destination[..9], out var failedWritten);

        // Assert
        Assert.True(fitOk);
        Assert.Equal(10, bytesWritten);
        Assert.True(destination[..bytesWritten].SequenceEqual(sample.Span));
        Assert.False(tooSmallOk);
        Assert.Equal(0, failedWritten);
    }

    [Fact]
    public void FormattableInterfaces_AndInterpolation_FormatIntoUtf16AndUtf8()
    {
        // Arrange
        var sample = Utf8String.FromString("Мир🚀");
        Span<char> charBuffer = stackalloc char[16];
        Span<byte> utf8Buffer = stackalloc byte[32];

        // Act
        var formattedString = FormatWithIFormattable(sample, "G", CultureInfo.InvariantCulture);
        var spanFormattableOk = TryFormatWithISpanFormattable(sample, charBuffer, out var charsWritten);
        var spanFormattableFail = TryFormatWithISpanFormattable(sample, charBuffer[..4], out _);
        var utf8FormattableOk = TryFormatWithIUtf8SpanFormattable(sample, utf8Buffer, out var bytesWritten);
        var utf8FormattableFail = TryFormatWithIUtf8SpanFormattable(sample, utf8Buffer[..9], out _);
        var interpolatedUtf16 = $"[{sample}]";
        var interpolatedUtf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"<{sample}>", out var interpolatedWritten);

        // Assert
        Assert.Equal("Мир🚀", formattedString);
        Assert.True(spanFormattableOk);
        Assert.Equal(5, charsWritten);
        Assert.False(spanFormattableFail);
        Assert.True(utf8FormattableOk);
        Assert.Equal(10, bytesWritten);
        Assert.False(utf8FormattableFail);
        Assert.Equal("[Мир🚀]", interpolatedUtf16);
        Assert.True(interpolatedUtf8Ok);
        Assert.True(utf8Buffer[..interpolatedWritten].SequenceEqual("<Мир🚀>"u8));
    }

    [Fact]
    public void IParsable_ParseAndTryParse_HandleValidEmbeddedNullAndNullInputs()
    {
        // Arrange
        const string inputWithNull = "Sharp\0Drop";

        // Act
        var parsed = ParseWithIParsable<Utf8String>(inputWithNull, CultureInfo.InvariantCulture);
        var nullTryOk = TryParseWithIParsable<Utf8String>(null, out var nullParsed);
        var validTryOk = TryParseWithIParsable<Utf8String>("Valid", out var validParsed);

        // Assert
        Assert.Equal("Sharp", parsed.ToString());
        Assert.False(nullTryOk);
        Assert.Equal(Utf8String.Empty, nullParsed);
        Assert.True(validTryOk);
        Assert.Equal("Valid", validParsed.ToString());
    }

    [Fact]
    public void IParsableParse_NullInput_ThrowsArgumentNullException()
    {
        // Arrange
        string? nullInput = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = ParseWithIParsable<Utf8String>(nullInput!));
    }

    [Fact]
    public void ISpanParsable_AndIUtf8SpanParsable_ParseAndTryParse_HandleValidAndInvalidSequences()
    {
        // Arrange
        ReadOnlySpan<byte> invalidUtf8 = [0x41, 0xFF, 0x42];

        // Act
        var parsedCharSpan = ParseWithISpanParsable<Utf8String>("SpanText\0Ignored".AsSpan());
        var tryCharSpanOk = TryParseWithISpanParsable<Utf8String>("SpanTry".AsSpan(), out var charSpanResult);
        var parsedUtf8Span = ParseWithIUtf8SpanParsable<Utf8String>("Utf8Ok\0Tail"u8);
        var parsedInvalidUtf8 = ParseWithIUtf8SpanParsable<Utf8String>(invalidUtf8);
        var tryInvalidUtf8Ok = TryParseWithIUtf8SpanParsable<Utf8String>(invalidUtf8, out var invalidTryResult);

        // Assert
        Assert.Equal("SpanText", parsedCharSpan.ToString());
        Assert.True(tryCharSpanOk);
        Assert.Equal("SpanTry", charSpanResult.ToString());
        Assert.Equal("Utf8Ok", parsedUtf8Span.ToString());
        Assert.False(parsedInvalidUtf8.IsValidUtf8);
        Assert.True(parsedInvalidUtf8.Span.SequenceEqual(invalidUtf8));
        Assert.True(tryInvalidUtf8Ok);
        Assert.False(invalidTryResult.IsValidUtf8);
        Assert.True(invalidTryResult.Span.SequenceEqual(invalidUtf8));
    }
}
