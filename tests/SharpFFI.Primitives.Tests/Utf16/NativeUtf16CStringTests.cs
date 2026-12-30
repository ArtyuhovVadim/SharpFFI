using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class NativeUtf16CStringTests
{
    private static readonly Rune[] ExpectedUnicodeRunes = [new('A'), new('Я'), new(0x1F680)];
    private static readonly int[] InsufficientUtf8Lengths = [0, 4, 7, 8, 12, 15];

    private static string CollectChars(Utf16CharEnumerator enumerator)
    {
        var builder = new StringBuilder();
        foreach (var ch in enumerator)
        {
            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static List<Rune> CollectRunes(Utf16RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list;
    }

    private static string FormatViaFormattable<T>(T value, string? format = null, IFormatProvider? provider = null)
        where T : IFormattable => value.ToString(format, provider);

    private static bool TryFormatViaSpanFormattable<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable => value.TryFormat(destination, out charsWritten, default, CultureInfo.InvariantCulture);

    private static bool TryFormatViaUtf8SpanFormattable<T>(T value, Span<byte> destination, out int bytesWritten)
        where T : IUtf8SpanFormattable => value.TryFormat(destination, out bytesWritten, default, CultureInfo.InvariantCulture);

    private static T ParseViaIParsable<T>(string s, IFormatProvider? provider = null)
        where T : IParsable<T> => T.Parse(s, provider);

    private static bool TryParseViaIParsable<T>(string? s, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null)
        where T : IParsable<T> => T.TryParse(s, provider, out result);

    private static T ParseViaISpanParsable<T>(ReadOnlySpan<char> s, IFormatProvider? provider = null)
        where T : ISpanParsable<T> => T.Parse(s, provider);

    private static bool TryParseViaISpanParsable<T>(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null)
        where T : ISpanParsable<T> => T.TryParse(s, provider, out result);

    private static T ParseViaIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = null)
        where T : IUtf8SpanParsable<T> => T.Parse(utf8Text, provider);

    private static bool TryParseViaIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null)
        where T : IUtf8SpanParsable<T> => T.TryParse(utf8Text, provider, out result);

    private static bool CompareAllOperators<T>(T lesser, T greater, T lesserCopy)
        where T : IComparisonOperators<T, T, bool> =>
        lesser < greater &&
        lesser <= greater &&
        lesser <= lesserCopy &&
        greater > lesser &&
        greater >= lesser &&
        greater >= lesserCopy &&
        lesser == lesserCopy &&
        lesser != greater;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void AllocateAndDropUnreferenced() => _ = NativeUtf16CString.FromString("finalizerCleanupPayload");

    [Fact]
    public void FromString_Null_AllocatesEmptyNullTerminatedString()
    {
        // Arrange
        string? input = null;

        // Act
        using var str = NativeUtf16CString.FromString(input);

        // Assert
        Assert.Equal(0, str.Length);
        Assert.True(str.IsEmpty);
        Assert.False(str.IsDisposed);
        Assert.Empty(str.ToString());
        Assert.NotEqual(0, (nint)str.Pointer);
        Assert.Equal('\0', str.Pointer[0]);
    }

    [Fact]
    public void FromString_AndFromUtf16Span_EmptyInput_AllocatesSingleNullTerminator()
    {
        // Arrange
        var emptySpan = ReadOnlySpan<char>.Empty;

        // Act
        using var fromStr = NativeUtf16CString.FromString(string.Empty);
        using var fromSpan = NativeUtf16CString.FromUtf16Span(emptySpan);
        var cstrFromStr = fromStr.AsCString();
        var cstrFromSpan = fromSpan.AsCString();

        // Assert
        Assert.Equal(0, fromStr.Length);
        Assert.True(fromStr.IsEmpty);
        Assert.Empty(fromStr.ToString());
        Assert.False(cstrFromStr.IsNull);
        Assert.Equal('\0', cstrFromStr.Pointer[0]);

        Assert.Equal(0, fromSpan.Length);
        Assert.True(fromSpan.IsEmpty);
        Assert.Empty(fromSpan.ToString());
        Assert.False(cstrFromSpan.IsNull);
        Assert.Equal('\0', cstrFromSpan.Pointer[0]);
    }

    [Theory]
    [InlineData("Hello", 5)]
    [InlineData("Привет", 6)]
    [InlineData("你好", 2)]
    [InlineData("🔥🚀", 4)]
    public void FromString_AndFromUtf16Span_UnicodeAndSurrogatePairs_CalculatesExactUtf16Length(string input, int expectedLength)
    {
        // Arrange
        var span = input.AsSpan();

        // Act
        using var fromStr = NativeUtf16CString.FromString(input);
        using var fromSpan = NativeUtf16CString.FromUtf16Span(span);
        var cstr = fromStr.AsCString();

        // Assert
        Assert.Equal(expectedLength, fromStr.Length);
        Assert.Equal(input, fromStr.ToString());
        Assert.Equal(expectedLength, fromSpan.Length);
        Assert.Equal(input, fromSpan.ToString());
        Assert.Equal('\0', cstr.Pointer[fromStr.Length]);
        Assert.True(cstr.Pointer.AsReadOnlySpan(fromStr.Length).SequenceEqual(span));
    }

    [Fact]
    public void FromString_AndFromUtf16Span_EmbeddedNullInMiddle_TruncatesAtFirstNull()
    {
        // Arrange
        const string input = "Hello\0World";

        // Act
        using var fromString = NativeUtf16CString.FromString(input);
        using var fromSpan = NativeUtf16CString.FromUtf16Span(input.AsSpan());

        // Assert
        Assert.Equal(5, fromString.Length);
        Assert.Equal("Hello", fromString.ToString());
        Assert.Equal(5, fromSpan.Length);
        Assert.Equal("Hello", fromSpan.ToString());
    }

    [Theory]
    [InlineData("\0Hello")]
    [InlineData("\0\0\0")]
    public void FromString_LeadingNull_TruncatesToEmpty(string input)
    {
        // Arrange & Act
        using var str = NativeUtf16CString.FromString(input);

        // Assert
        Assert.Equal(0, str.Length);
        Assert.True(str.IsEmpty);
        Assert.Empty(str.ToString());
        Assert.Equal('\0', str.Pointer[0]);
    }

    [Fact]
    public void FromString_TrailingNull_ExcludesTerminatorFromLength()
    {
        // Arrange
        const string input = "Test\0";

        // Act
        using var str = NativeUtf16CString.FromString(input);

        // Assert
        Assert.Equal(4, str.Length);
        Assert.Equal("Test", str.ToString());
    }

    [Fact]
    public void FromUtf8Span_EmptyAndEmbeddedZeroByte_AllocatesEmptyOrTruncatesAtTerminator()
    {
        // Arrange
        var emptyUtf8 = ReadOnlySpan<byte>.Empty;
        var withNullUtf8 = "Привет\0Tail"u8;

        // Act
        using var empty = NativeUtf16CString.FromUtf8Span(emptyUtf8);
        using var truncated = NativeUtf16CString.FromUtf8Span(withNullUtf8);

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
        Assert.Equal('\0', empty.Pointer[0]);
        Assert.Equal(6, truncated.Length);
        Assert.Equal("Привет", truncated.ToString());
    }

    [Fact]
    public void FromUtf8Span_ShortAsciiMixedUnicodeAndInvalidSequences_DecodesExpectedUtf16()
    {
        // Arrange
        ReadOnlySpan<byte> shortAscii = "ab"u8;
        ReadOnlySpan<byte> wordAscii = "Hello"u8;
        ReadOnlySpan<byte> asciiPrefixThenUnicode = "HelloПривет🚀"u8;
        ReadOnlySpan<byte> leadingUnicode = "Привет🚀"u8;
        ReadOnlySpan<byte> invalidUtf8 = [0x41, 0xFF, 0x42];

        // Act
        using var s1 = NativeUtf16CString.FromUtf8Span(shortAscii);
        using var s2 = NativeUtf16CString.FromUtf8Span(wordAscii);
        using var s3 = NativeUtf16CString.FromUtf8Span(asciiPrefixThenUnicode);
        using var s4 = NativeUtf16CString.FromUtf8Span(leadingUnicode);
        using var s5 = NativeUtf16CString.FromUtf8Span(invalidUtf8);

        // Assert
        Assert.Equal("ab", s1.ToString());
        Assert.Equal("Hello", s2.ToString());
        Assert.Equal("HelloПривет🚀", s3.ToString());
        Assert.Equal("Привет🚀", s4.ToString());
        Assert.Equal("A\uFFFDB", s5.ToString());
    }

    [Fact]
    public void FromUtf8Span_LongPureAscii_DecodesFullBuffer()
    {
        // Arrange
        var expected = new string('a', 300);
        var utf8Bytes = Encoding.UTF8.GetBytes(expected);

        // Act
        using var native = NativeUtf16CString.FromUtf8Span(utf8Bytes);

        // Assert
        Assert.Equal(300, native.Length);
        Assert.Equal(expected, native.ToString());
        Assert.Equal('\0', native.Pointer[300]);
    }

    [Fact]
    public void FromUtf8Span_LongSingleByteMalformedUtf8WithEqualCharCount_ReplacesInvalidBytesCleanly()
    {
        // Arrange
        var equalCountMalformedUtf8 = new byte[300];
        Array.Fill(equalCountMalformedUtf8, (byte)'a');
        equalCountMalformedUtf8[0] = 0xFF;
        equalCountMalformedUtf8[150] = 0xFE;
        equalCountMalformedUtf8[299] = 0xC2;
        var expected = Encoding.UTF8.GetString(equalCountMalformedUtf8);

        // Act
        using var native = NativeUtf16CString.FromUtf8Span(equalCountMalformedUtf8);

        // Assert
        Assert.Equal(equalCountMalformedUtf8.Length, expected.Length);
        Assert.Equal(expected.Length, native.Length);
        Assert.Equal(expected, native.ToString());
    }

    [Fact]
    public void FromUtf8Span_LongMultiScratchMalformedUtf8_MatchesEncodingUtf8Replacement()
    {
        // Arrange
        var longMalformedUtf8 = new byte[400];
        Array.Fill(longMalformedUtf8, (byte)'x');
        longMalformedUtf8[0] = 0xFF;
        longMalformedUtf8[127] = 0xE2;
        longMalformedUtf8[128] = 0x80;
        longMalformedUtf8[256] = 0xFE;
        longMalformedUtf8[399] = 0xC2;
        var expected = Encoding.UTF8.GetString(longMalformedUtf8);

        // Act
        using var native = NativeUtf16CString.FromUtf8Span(longMalformedUtf8);

        // Assert
        Assert.Equal(expected.Length, native.Length);
        Assert.Equal(expected, native.ToString());
    }

    [Fact]
    public void FromPointerLength_ValidZeroAndEmbeddedNull_CopiesUpToTerminator()
    {
        // Arrange
        char* pChars = stackalloc char[] { 'W', 'i', 'd', 'e', '\0', 'E', 'x', 't', 'r', 'a' };

        // Act
        using var fromPtrLen = NativeUtf16CString.FromPointerLength(pChars, 10);
        using var fromZeroValid = NativeUtf16CString.FromPointerLength(pChars, 0);
        using var fromZeroNull = NativeUtf16CString.FromPointerLength(ReadOnlyPtr<char>.Null, 0);

        // Assert
        Assert.Equal(4, fromPtrLen.Length);
        Assert.Equal("Wide", fromPtrLen.ToString());
        Assert.True(fromZeroValid.IsEmpty);
        Assert.False(fromZeroValid.Pointer.IsNull);
        Assert.True(fromZeroNull.IsEmpty);
        Assert.False(fromZeroNull.Pointer.IsNull);
    }

    [Fact]
    public void FromPointerLength_NegativeLengthOrNullPointerWithPositiveLength_ThrowsExpectedException()
    {
        // Arrange
        var nullPtr = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = NativeUtf16CString.FromPointerLength(nullPtr, -1));
        Assert.Throws<ArgumentNullException>(() => _ = NativeUtf16CString.FromPointerLength(nullPtr, 2));
    }

    [Fact]
    public void FromPointer_AndFromUtf16CString_NullAndNonNull_CopiesNullTerminatedContent()
    {
        // Arrange
        char* pChars = stackalloc char[] { 'W', 'i', 'd', 'e', '\0', 'X' };
        var roCstr = ReadOnlyUtf16CString.FromPointer(pChars);

        // Act
        using var fromNullPtr = NativeUtf16CString.FromPointer(ReadOnlyPtr<char>.Null);
        using var fromPtr = NativeUtf16CString.FromPointer(pChars);
        using var fromNullCstr = NativeUtf16CString.FromUtf16CString(ReadOnlyUtf16CString.Null);
        using var fromCstr = NativeUtf16CString.FromUtf16CString(roCstr);

        // Assert
        Assert.True(fromNullPtr.IsEmpty);
        Assert.False(fromNullPtr.Pointer.IsNull);
        Assert.Equal("Wide", fromPtr.ToString());
        Assert.True(fromNullCstr.IsEmpty);
        Assert.Equal("Wide", fromCstr.ToString());
    }

    [Fact]
    public void FromUtf8PointerLength_ValidZeroAndEmbeddedNull_DecodesUpToTerminator()
    {
        // Arrange
        var rawUtf8 = "Привет🚀\0Drop"u8;
        int decodedLen;
        string decodedText;
        bool zeroValidEmpty;
        bool zeroNullEmpty;

        // Act
        fixed (byte* pUtf8 = rawUtf8)
        {
            using var fromLen = NativeUtf16CString.FromUtf8PointerLength(pUtf8, rawUtf8.Length);
            using var fromZeroValid = NativeUtf16CString.FromUtf8PointerLength(pUtf8, 0);
            using var fromZeroNull = NativeUtf16CString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 0);
            decodedLen = fromLen.Length;
            decodedText = fromLen.ToString();
            zeroValidEmpty = fromZeroValid.IsEmpty;
            zeroNullEmpty = fromZeroNull.IsEmpty;
        }

        // Assert
        Assert.Equal(8, decodedLen);
        Assert.Equal("Привет🚀", decodedText);
        Assert.True(zeroValidEmpty);
        Assert.True(zeroNullEmpty);
    }

    [Fact]
    public void FromUtf8PointerLength_NegativeLengthOrNullPointerWithPositiveLength_ThrowsExpectedException()
    {
        // Arrange
        var nullPtr = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = NativeUtf16CString.FromUtf8PointerLength(nullPtr, -1));
        Assert.Throws<ArgumentNullException>(() => _ = NativeUtf16CString.FromUtf8PointerLength(nullPtr, 2));
    }

    [Fact]
    public void FromUtf8Pointer_AndFromUtf8CString_NullAndNonNull_DecodesNullTerminatedUtf8()
    {
        // Arrange
        using var sourceUtf8 = NativeUtf8CString.FromString("SharpFFI 🚀 Мир");

        // Act
        using var fromNullPtr = NativeUtf16CString.FromUtf8Pointer(ReadOnlyPtr<byte>.Null);
        using var fromPtr = NativeUtf16CString.FromUtf8Pointer(sourceUtf8.Pointer);
        using var fromNullCstr = NativeUtf16CString.FromUtf8CString(ReadOnlyUtf8CString.Null);
        using var fromCstr = NativeUtf16CString.FromUtf8CString(sourceUtf8.AsCString());

        // Assert
        Assert.True(fromNullPtr.IsEmpty);
        Assert.Equal("SharpFFI 🚀 Мир", fromPtr.ToString());
        Assert.True(fromNullCstr.IsEmpty);
        Assert.Equal("SharpFFI 🚀 Мир", fromCstr.ToString());
    }

    [Fact]
    public void Indexers_AndProjections_ReturnExpectedCharactersSlicesAndPtrSpan()
    {
        // Arrange
        using var str = NativeUtf16CString.FromString("Alpha");

        // Act
        var first = str[0];
        var last = str[^1];
        var middleView = str[1..^1];
        var fullSpan = str.AsReadOnlySpan();
        var tailSpan = str.AsReadOnlySpan(2);
        var sliceSpan = str.AsReadOnlySpan(1, 3);
        var fullView = str.AsReadOnlyView();
        var tailView = str.AsReadOnlyView(2);
        var sliceView = str.AsReadOnlyView(1, 3);
        var ptrSpan = str.AsReadOnlyPtrSpan();

        // Assert
        Assert.Equal('A', first);
        Assert.Equal('a', last);
        Assert.Equal("lph", middleView.ToString());
        Assert.True(fullSpan.SequenceEqual("Alpha"));
        Assert.True(tailSpan.SequenceEqual("pha"));
        Assert.True(sliceSpan.SequenceEqual("lph"));
        Assert.Equal("Alpha", fullView.ToString());
        Assert.Equal("pha", tailView.ToString());
        Assert.Equal("lph", sliceView.ToString());
        Assert.Equal((nuint)str.Length, ptrSpan.Length);
        Assert.Equal((nint)str.Pointer, (nint)ptrSpan.Pointer);
    }

    [Fact]
    public void Indexer_NegativeAtLengthOrDisposed_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        using var alive = NativeUtf16CString.FromString("Alpha");
        var disposed = NativeUtf16CString.FromString("Temp");
        disposed.Dispose();

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = alive[-1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = alive[alive.Length]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = disposed[0]);
    }

    [Fact]
    public void ToUtf8String_UnicodePayload_EncodesMatchingUtf8String()
    {
        // Arrange
        const string sample = "SharpFFI 🚀 Мир";
        using var native = NativeUtf16CString.FromString(sample);

        // Act
        var utf8 = native.ToUtf8String();

        // Assert
        Assert.Equal(Utf8String.FromString(sample), utf8);
    }

    [Fact]
    public void Enumerators_DirectForeachEnumerateRunesAndEnumerateChars_IterateExpectedElements()
    {
        // Arrange
        using var unicode = NativeUtf16CString.FromString("AЯ🚀");
        var directRunes = new List<Rune>();

        // Act
        foreach (var rune in unicode)
        {
            directRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(unicode.EnumerateRunes());
        var chars = CollectChars(unicode.EnumerateChars());

        // Assert
        Assert.Equal(ExpectedUnicodeRunes, directRunes);
        Assert.Equal(ExpectedUnicodeRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", chars);
    }

    [Fact]
    public void Parsable_ParseAndTryParseString_TruncatesEmbeddedNullAndReturnsFalseOnNull()
    {
        // Arrange
        const string inputWithNull = "WideParse\0Cut";

        // Act
        using var parsed = ParseViaIParsable<NativeUtf16CString>(inputWithNull);
        var nullTryResult = TryParseViaIParsable<NativeUtf16CString>(null, out var nullOut);
        var validTryResult = TryParseViaIParsable<NativeUtf16CString>("WideTry", out var validOut);

        // Assert
        using (validOut)
        {
            Assert.Equal("WideParse", parsed.ToString());
            Assert.False(nullTryResult);
            Assert.Null(nullOut);
            Assert.True(validTryResult);
            Assert.NotNull(validOut);
            Assert.Equal("WideTry", validOut.ToString());
        }
    }

    [Fact]
    public void Parsable_ParseNullString_ThrowsArgumentNullException()
    {
        // Arrange
        string? nullInput = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = ParseViaIParsable<NativeUtf16CString>(nullInput!));
    }

    [Fact]
    public void SpanParsable_ParseAndTryParseCharSpan_CreatesNativeUtf16CString()
    {
        // Arrange
        var parseInput = "SpanWide".AsSpan();
        var tryInput = "SpanWideTry".AsSpan();

        // Act
        using var parsed = ParseViaISpanParsable<NativeUtf16CString>(parseInput);
        var tryOk = TryParseViaISpanParsable<NativeUtf16CString>(tryInput, out var tryResult);

        // Assert
        using (tryResult)
        {
            Assert.Equal("SpanWide", parsed.ToString());
            Assert.True(tryOk);
            Assert.NotNull(tryResult);
            Assert.Equal("SpanWideTry", tryResult.ToString());
        }
    }

    [Fact]
    public void Utf8SpanParsable_ParseAndTryParseUtf8Span_DecodesValidMalformedAndNullTerminatedUtf8()
    {
        // Arrange
        ReadOnlySpan<byte> invalidUtf8 = [0x41, 0xFF, 0x42];
        ReadOnlySpan<byte> terminatedUtf8 = "Привет 🚀\0ignored"u8;

        // Act
        using var parsedInvalid = ParseViaIUtf8SpanParsable<NativeUtf16CString>(invalidUtf8);
        using var parsedTerminated = ParseViaIUtf8SpanParsable<NativeUtf16CString>(terminatedUtf8);
        var tryOk = TryParseViaIUtf8SpanParsable<NativeUtf16CString>("Мир"u8, out var tryResult);

        // Assert
        using (tryResult)
        {
            Assert.Equal("A\uFFFDB", parsedInvalid.ToString());
            Assert.Equal("Привет 🚀", parsedTerminated.ToString());
            Assert.True(tryOk);
            Assert.NotNull(tryResult);
            Assert.Equal("Мир", tryResult.ToString());
        }
    }

    [Fact]
    public void TryFormat_CharAndUtf8Destinations_MaintainsZeroWrittenOnFailureContract()
    {
        // Arrange
        using var native = NativeUtf16CString.FromString("Привет🚀");
        Span<char> charDst = stackalloc char[16];
        Span<byte> utf8Dst = stackalloc byte[24];

        // Act
        var charOk = native.TryFormat(charDst, out var charsWritten);
        var charFail = native.TryFormat(charDst[..7], out var charsFailedWritten);
        var allUtf8FailuresZero = true;
        foreach (var tooSmallLen in InsufficientUtf8Lengths)
        {
            if (native.TryFormat(utf8Dst[..tooSmallLen], out var failedBytes) || failedBytes != 0)
            {
                allUtf8FailuresZero = false;
            }
        }

        var utf8ExactOk = native.TryFormat(utf8Dst[..16], out var utf8ExactWritten);

        // Assert
        Assert.True(charOk);
        Assert.Equal(8, charsWritten);
        Assert.True(charDst[..charsWritten].SequenceEqual("Привет🚀"));
        Assert.False(charFail);
        Assert.Equal(0, charsFailedWritten);
        Assert.True(allUtf8FailuresZero);
        Assert.True(utf8ExactOk);
        Assert.Equal(16, utf8ExactWritten);
        Assert.True(utf8Dst[..16].SequenceEqual("Привет🚀"u8));
    }

    [Fact]
    public void FormattableInterfaces_AndInterpolation_FormatInUtf16AndUtf8()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];
        Span<byte> interpBuf = stackalloc byte[32];

        // Act
        var strFormatted = FormatViaFormattable(alpha);
        var spanOk = TryFormatViaSpanFormattable(alpha, charBuf, out var cw);
        var spanFail = TryFormatViaSpanFormattable(alpha, charBuf[..4], out _);
        var utf8Ok = TryFormatViaUtf8SpanFormattable(alpha, byteBuf, out var bw);
        var utf8Fail = TryFormatViaUtf8SpanFormattable(alpha, byteBuf[..4], out _);
        var utf16Interp = $"[{alpha}]";
        var utf8InterpOk = System.Text.Unicode.Utf8.TryWrite(interpBuf, $"[{alpha}]", out var interpWritten);

        // Assert
        Assert.Equal("Alpha", strFormatted);
        Assert.True(spanOk);
        Assert.Equal("Alpha", charBuf[..cw].ToString());
        Assert.False(spanFail);
        Assert.True(utf8Ok);
        Assert.True(byteBuf[..bw].SequenceEqual("Alpha"u8));
        Assert.False(utf8Fail);
        Assert.Equal("[Alpha]", utf16Interp);
        Assert.True(utf8InterpOk);
        Assert.True(interpBuf[..interpWritten].SequenceEqual("[Alpha]"u8));
    }

    [Fact]
    public void Equals_SameReferenceSameContentAndDifferentContent_MatchesHashCode()
    {
        // Arrange
        using var u1 = NativeUtf16CString.FromString("SameContent");
        using var u2 = NativeUtf16CString.FromString("SameContent");
        using var uDiff = NativeUtf16CString.FromString("Different");

        // Act
        var sameRef = u1.Equals(u1);
        var sameContent = u1.Equals(u2);
        var sameHash = u1.GetHashCode() == u2.GetHashCode();
        var diffContent = u1.Equals(uDiff);

        // Assert
        Assert.True(sameRef);
        Assert.True(sameContent);
        Assert.True(sameHash);
        Assert.False(diffContent);
    }

    [Fact]
    public void Equals_TypedNull_ReturnsFalse()
    {
        // Arrange
        using var u1 = NativeUtf16CString.FromString("Alive");
        NativeUtf16CString? nullOther = null;

        // Act
        var result = u1.Equals(nullOther);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void EqualsObject_SameDifferentUnrelatedAndNull_ReturnsExpected()
    {
        // Arrange
        using var u1 = NativeUtf16CString.FromString("abc");
        using var u2 = NativeUtf16CString.FromString("abc");
        using var uDiff = NativeUtf16CString.FromString("xyz");
        object? nullObject = null;

        // Act
        var vsSame = u1.Equals((object)u2);
        var vsDiff = u1.Equals((object)uDiff);
        var vsUnrelated = u1.Equals(new object());
        var vsNull = u1.Equals(nullObject);

        // Assert
        Assert.True(vsSame);
        Assert.False(vsDiff);
        Assert.False(vsUnrelated);
        Assert.False(vsNull);
    }

    [Fact]
    public void Equals_AndGetHashCode_DisposedInstances_DistinguishesDisposedFromAliveEmpty()
    {
        // Arrange
        using var emptyAlive = NativeUtf16CString.FromString(string.Empty);
        var disposed1 = NativeUtf16CString.FromString("temp1");
        var disposed2 = NativeUtf16CString.FromString("temp2");
        disposed1.Dispose();
        disposed2.Dispose();

        // Act
        var bothDisposedEqual = disposed1.Equals(disposed2);
        var disposedHash = disposed1.GetHashCode();
        var disposedVsEmptyAlive = disposed1.Equals(emptyAlive) || emptyAlive.Equals(disposed1);

        // Assert
        Assert.True(bothDisposedEqual);
        Assert.Equal(0, disposedHash);
        Assert.False(disposedVsEmptyAlive);
    }

    [Fact]
    public void CompareTo_TypedAndObject_OrdersNullDisposedEmptyAndLexicographicalContent()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");
        using var alphaCopy = NativeUtf16CString.FromString("Alpha");
        using var beta = NativeUtf16CString.FromString("Beta");
        using var empty = NativeUtf16CString.FromString(string.Empty);
        var disposedA = NativeUtf16CString.FromString("DisposedA");
        var disposedB = NativeUtf16CString.FromString("DisposedB");
        disposedA.Dispose();
        disposedB.Dispose();

        // Act
        var selfCmp = alpha.CompareTo(alpha);
        var copyCmp = alpha.CompareTo(alphaCopy);
        var lessCmp = alpha.CompareTo(beta);
        var greaterCmp = beta.CompareTo(alpha);
        var emptyVsAlpha = empty.CompareTo(alpha);
        var vsTypedNull = alpha.CompareTo(null);
        var bothDisposedCmp = disposedA.CompareTo(disposedB);
        var disposedVsEmpty = disposedA.CompareTo(empty);
        var emptyVsDisposed = empty.CompareTo(disposedA);
        var objNullCmp = alpha.CompareTo((object?)null);
        var objCopyCmp = alpha.CompareTo((object)alphaCopy);
        var objLessCmp = alpha.CompareTo((object)beta);
        var objGreaterCmp = beta.CompareTo((object)alpha);

        // Assert
        Assert.Equal(0, selfCmp);
        Assert.Equal(0, copyCmp);
        Assert.True(lessCmp < 0);
        Assert.True(greaterCmp > 0);
        Assert.True(emptyVsAlpha < 0);
        Assert.Equal(1, vsTypedNull);
        Assert.Equal(0, bothDisposedCmp);
        Assert.True(disposedVsEmpty < 0);
        Assert.True(emptyVsDisposed > 0);
        Assert.Equal(1, objNullCmp);
        Assert.Equal(0, objCopyCmp);
        Assert.True(objLessCmp < 0);
        Assert.True(objGreaterCmp > 0);
    }

    [Fact]
    public void CompareToObject_IncompatibleType_ThrowsArgumentException()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo(12345));
    }

    [Fact]
    public void EqualityAndComparisonOperators_NativeUtf16CString_CoverNullDisposedAndContent()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");
        using var alphaCopy = NativeUtf16CString.FromString("Alpha");
        using var beta = NativeUtf16CString.FromString("Beta");
        var disposed = NativeUtf16CString.FromString("Gone");
        disposed.Dispose();
        NativeUtf16CString? nullLeft = null;
        NativeUtf16CString? nullRight = null;

        // Act
        var bothNullEq = nullLeft == nullRight && !(nullLeft != nullRight);
        var oneNullEq = !(nullLeft == alpha) && !(alpha == nullRight) && (nullLeft != alpha) && (alpha != nullRight);
        var sameRefEq = alpha == alpha;
        var genericOpsOk = CompareAllOperators(alpha, beta, alphaCopy);
        var nullRelOps = !(nullLeft < nullRight) && (nullLeft <= nullRight) && !(nullLeft > nullRight) && (nullLeft >= nullRight);
        var nullAndDisposedOrder = (nullLeft < alpha) && (alpha > nullRight) && (disposed < alpha);

        // Assert
        Assert.True(bothNullEq);
        Assert.True(oneNullEq);
        Assert.True(sameRefEq);
        Assert.True(genericOpsOk);
        Assert.True(nullRelOps);
        Assert.True(nullAndDisposedOrder);
    }

    [Fact]
    public void EqualityOperators_ReadOnlySpanChar_HandleNullDisposedAndContent()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");
        var disposed = NativeUtf16CString.FromString("Gone");
        disposed.Dispose();
        NativeUtf16CString? nullInstance = null;
        var alphaSpan = "Alpha".AsSpan();
        var betaSpan = "Beta".AsSpan();

        // Act
        var matchLeft = (alpha == alphaSpan) && !(alpha != alphaSpan);
        var matchRight = (alphaSpan == alpha) && !(alphaSpan != alpha);
        var mismatch = (alpha != betaSpan) && (betaSpan != alpha);
        var nullVsSpan = !(nullInstance == alphaSpan) && (alphaSpan != nullInstance);
        var disposedVsEmpty = disposed == ReadOnlySpan<char>.Empty;

        // Assert
        Assert.True(matchLeft);
        Assert.True(matchRight);
        Assert.True(mismatch);
        Assert.True(nullVsSpan);
        Assert.False(disposedVsEmpty);
    }

    [Fact]
    public void EqualityOperators_ManagedString_HandleNullDisposedAndContent()
    {
        // Arrange
        using var alpha = NativeUtf16CString.FromString("Alpha");
        var disposed = NativeUtf16CString.FromString("Gone");
        disposed.Dispose();
        NativeUtf16CString? nullInstance = null;
        string? nullStr = null;

        // Act
        var matchLeft = (alpha == "Alpha") && !(alpha != "Alpha");
        var matchRight = ("Alpha" == alpha) && !("Alpha" != alpha);
        var mismatch = (alpha != "Beta") && ("Beta" != alpha);
        var bothNull = (nullInstance == nullStr) && !(nullStr != nullInstance);
        var oneNull = (alpha == nullStr) || (nullStr == alpha) || (nullInstance == "Alpha");
        var disposedVsEmpty = disposed == string.Empty;

        // Assert
        Assert.True(matchLeft);
        Assert.True(matchRight);
        Assert.True(mismatch);
        Assert.True(bothNull);
        Assert.False(oneNull);
        Assert.False(disposedVsEmpty);
    }

    [Fact]
    public void Dispose_SequentialAndConcurrentCalls_ResetsStateIdempotentlyAndThreadSafely()
    {
        // Arrange
        var sequential = NativeUtf16CString.FromString("DisposableUtf16");

        // Act
        sequential.Dispose();
        sequential.Dispose();
        var allConcurrentDisposed = true;
        for (var iter = 0; iter < 32; iter++)
        {
            var concurrent = NativeUtf16CString.FromString("concurrentDisposeTest");
            Parallel.For(0, 8, _ => concurrent.Dispose());
            if (!concurrent.IsDisposed || !concurrent.AsCString().IsNull)
            {
                allConcurrentDisposed = false;
            }
        }

        // Assert
        Assert.Equal(0, sequential.Length);
        Assert.True(sequential.IsEmpty);
        Assert.True(sequential.IsDisposed);
        Assert.Empty(sequential.ToString());
        Assert.True(sequential.Pointer.IsNull);
        Assert.True(sequential.AsCString().IsNull);
        Assert.True(sequential.AsReadOnlyView().IsEmpty);
        Assert.True(allConcurrentDisposed);
    }

    [Fact]
    public void Finalizer_UnreferencedInstance_ExecutesUnmanagedCleanupWithoutFault()
    {
        // Arrange & Act
        AllocateAndDropUnreferenced();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        Assert.False(Environment.HasShutdownStarted);
    }
}
