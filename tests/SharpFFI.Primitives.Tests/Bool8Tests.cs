using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Tests;

public unsafe sealed partial class Bool8Tests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Bool8 MockBool8Interop(
        Bool8 input,
        ref Bool8 byRef,
        out Bool8 output,
        Span<Bool8> mutableElements,
        ReadOnlySpan<Bool8> elements);

    [LibraryImport("ucrtbase", EntryPoint = "memset")]
    private static partial void* UcrtMemSet(Span<Bool8> destination, int fillByte, nuint byteCount);

    private static bool AreEqualViaOperators<TLeft, TRight>(TLeft left, TRight right)
        where TLeft : IEqualityOperators<TLeft, TRight, bool> => left == right && !(left != right);

    private static bool IsStrictlyOrderedViaOperators<T>(T lesser, T greater)
        where T : IComparisonOperators<T, T, bool> => lesser < greater && lesser <= greater && greater > lesser && greater >= lesser;

    private static string FormatViaFormattable<T>(T value, string? format, IFormatProvider? provider)
        where T : struct, IFormattable => value.ToString(format, provider);

    private static bool TryFormatCharsViaInterface<T>(T value, Span<char> destination, out int charsWritten)
        where T : struct, ISpanFormattable => value.TryFormat(destination, out charsWritten, default, CultureInfo.InvariantCulture);

    private static bool TryFormatUtf8ViaInterface<T>(T value, Span<byte> utf8Destination, out int bytesWritten)
        where T : struct, IUtf8SpanFormattable => value.TryFormat(utf8Destination, out bytesWritten, default, CultureInfo.InvariantCulture);

    private static T ParseStringViaInterface<T>(string value)
        where T : struct, IParsable<T> => T.Parse(value, CultureInfo.InvariantCulture);

    private static bool TryParseStringViaInterface<T>(string? value, out T result)
        where T : struct, IParsable<T> => T.TryParse(value, CultureInfo.InvariantCulture, out result);

    private static T ParseSpanViaInterface<T>(ReadOnlySpan<char> value)
        where T : struct, ISpanParsable<T> => T.Parse(value, CultureInfo.InvariantCulture);

    private static bool TryParseSpanViaInterface<T>(ReadOnlySpan<char> value, out T result)
        where T : struct, ISpanParsable<T> => T.TryParse(value, CultureInfo.InvariantCulture, out result);

    private static T ParseUtf8ViaInterface<T>(ReadOnlySpan<byte> utf8Text)
        where T : struct, IUtf8SpanParsable<T> => T.Parse(utf8Text, CultureInfo.InvariantCulture);

    private static bool TryParseUtf8ViaInterface<T>(ReadOnlySpan<byte> utf8Text, out T result)
        where T : struct, IUtf8SpanParsable<T> => T.TryParse(utf8Text, CultureInfo.InvariantCulture, out result);

    [Fact]
    public void SizeOf_Bool8_ReturnsOneByte()
    {
        // Arrange & Act
        var size = sizeof(Bool8);

        // Assert
        Assert.Equal(1, size);
    }

    [Fact]
    public void DefaultAndFalse_Properties_HaveZeroRawValueAndFalseLogicalValue()
    {
        // Arrange & Act
        Bool8 defaultValue = default;
        var canonicalFalse = Bool8.False;

        // Assert
        Assert.False(defaultValue.Value);
        Assert.Equal((byte)0, defaultValue.RawValue);
        Assert.False(canonicalFalse.Value);
        Assert.Equal((byte)0, canonicalFalse.RawValue);
    }

    [Fact]
    public void True_StaticProperty_HasOneRawValueAndTrueLogicalValue()
    {
        // Arrange & Act
        var canonicalTrue = Bool8.True;

        // Assert
        Assert.True(canonicalTrue.Value);
        Assert.Equal((byte)1, canonicalTrue.RawValue);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(42, true)]
    [InlineData(100, true)]
    [InlineData(255, true)]
    public void FromRaw_Byte_PreservesExactRawByteAndComputesLogicalValue(byte rawByte, bool expectedLogicalValue)
    {
        // Arrange & Act
        var value = Bool8.FromRaw(rawByte);

        // Assert
        Assert.Equal(rawByte, value.RawValue);
        Assert.Equal(expectedLogicalValue, value.Value);
    }

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(1, 1, true)]
    [InlineData(-2, 254, true)]
    [InlineData(-42, 214, true)]
    [InlineData(sbyte.MinValue, 128, true)]
    public void FromRaw_SByte_PreservesExactBitPatternAndComputesLogicalValue(sbyte rawSByte, byte expectedRawByte, bool expectedLogicalValue)
    {
        // Arrange & Act
        var value = Bool8.FromRaw(rawSByte);

        // Assert
        Assert.Equal(expectedRawByte, value.RawValue);
        Assert.Equal(expectedLogicalValue, value.Value);
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 1)]
    public void Ctor_FromBool_NormalizesToZeroOrOne(bool input, byte expectedRawByte)
    {
        // Arrange & Act
        var value = new Bool8(input);

        // Assert
        Assert.Equal(input, value.Value);
        Assert.Equal(expectedRawByte, value.RawValue);
    }

    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(1, true, 1)]
    [InlineData(2, true, 1)]
    [InlineData(127, true, 1)]
    [InlineData(255, true, 1)]
    public void Ctor_FromByte_NormalizesNonZeroToOne(byte input, bool expectedLogicalValue, byte expectedRawByte)
    {
        // Arrange & Act
        var value = new Bool8(input);

        // Assert
        Assert.Equal(expectedLogicalValue, value.Value);
        Assert.Equal(expectedRawByte, value.RawValue);
    }

    [Theory]
    [InlineData(0, false, 0)]
    [InlineData(1, true, 1)]
    [InlineData(-1, true, 1)]
    [InlineData(-5, true, 1)]
    [InlineData(sbyte.MinValue, true, 1)]
    [InlineData(sbyte.MaxValue, true, 1)]
    public void Ctor_FromSByte_NormalizesNonZeroToOne(sbyte input, bool expectedLogicalValue, byte expectedRawByte)
    {
        // Arrange & Act
        var value = new Bool8(input);

        // Assert
        Assert.Equal(expectedLogicalValue, value.Value);
        Assert.Equal(expectedRawByte, value.RawValue);
    }

    [Theory]
    [InlineData(0u, false, 0)]
    [InlineData(1u, true, 1)]
    [InlineData(0xDEADBEEFu, true, 1)]
    public void Ctor_FromBool32_NormalizesCanonicalAndUnnormalizedValues(uint rawBool32, bool expectedLogicalValue, byte expectedRawByte)
    {
        // Arrange
        var source = Bool32.FromRaw(rawBool32);

        // Act
        var converted = new Bool8(source);

        // Assert
        Assert.Equal(expectedLogicalValue, converted.Value);
        Assert.Equal(expectedRawByte, converted.RawValue);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    [InlineData("true", true)]
    [InlineData("  FALSE  ", false)]
    public void Parse_ValidString_ReturnsExpectedBool8(string input, bool expectedValue)
    {
        // Arrange & Act
        var parsed = Bool8.Parse(input);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Fact]
    public void Parse_NullString_ThrowsArgumentNullException()
    {
        // Arrange
        string? input = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = Bool8.Parse(input!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("not_a_bool")]
    public void Parse_InvalidString_ThrowsFormatException(string input)
    {
        // Arrange
        Action parseAction = () => _ = Bool8.Parse(input);

        // Act & Assert
        Assert.Throws<FormatException>(parseAction);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("  false  ", false)]
    [InlineData(" \0True\0 ", true)]
    public void Parse_ValidCharSpan_ReturnsExpectedBool8(string text, bool expectedValue)
    {
        // Arrange
        var charSpan = text.AsSpan();

        // Act
        var parsed = Bool8.Parse(charSpan);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("yes")]
    public void Parse_InvalidCharSpan_ThrowsFormatException(string text)
    {
        // Arrange
        Action parseAction = () => _ = Bool8.Parse(text.AsSpan());

        // Act & Assert
        Assert.Throws<FormatException>(parseAction);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("true", true)]
    [InlineData("tRuE", true)]
    [InlineData("False", false)]
    [InlineData("FALSE", false)]
    [InlineData("fAlSe", false)]
    [InlineData(" True", true)]
    [InlineData("True ", true)]
    [InlineData("True\0", true)]
    [InlineData("\tTrue", true)]
    [InlineData("  false\0", false)]
    [InlineData(" \t\r\n\0 tRuE \0\r\n ", true)]
    [InlineData("\u00A0\u2003tRuE\u3000\0", true)]
    [InlineData("\u00A0\u2003fAlSe\u3000\0", false)]
    public void Parse_ValidUtf8Span_ReturnsExpectedBool8(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var parsed = Bool8.Parse(utf8Bytes.AsSpan());

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("Tru")]
    [InlineData("Trux")]
    [InlineData("Falsx")]
    [InlineData("Xalse")]
    [InlineData("Truex")]
    [InlineData(" Trux")]
    [InlineData("  Trux  ")]
    [InlineData("  Falsx  ")]
    [InlineData("      ")]
    [InlineData("\u200BTrue")]
    [InlineData("True\u200B")]
    public void Parse_InvalidUtf8Span_ThrowsFormatException(string text)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = Bool8.Parse(utf8Bytes.AsSpan()));
    }

    [Fact]
    public void Parse_MalformedLeadingUtf8Byte_ThrowsFormatException()
    {
        // Arrange
        byte[] malformedUtf8 = [0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e', (byte)' '];

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = Bool8.Parse(malformedUtf8.AsSpan()));
    }

    [Fact]
    public void Parse_MalformedTrailingUtf8Byte_ThrowsFormatException()
    {
        // Arrange
        byte[] malformedUtf8 = [(byte)' ', (byte)'T', (byte)'r', (byte)'u', (byte)'e', 0xFF];

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = Bool8.Parse(malformedUtf8.AsSpan()));
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("false", false)]
    [InlineData("  TrUe  ", true)]
    public void TryParse_ValidString_ReturnsTrueAndParsedValue(string input, bool expectedValue)
    {
        // Arrange & Act
        var succeeded = Bool8.TryParse(input, out var parsed);

        // Assert
        Assert.True(succeeded);
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("invalid")]
    public void TryParse_NullOrInvalidString_ReturnsFalseAndResetsResult(string? input)
    {
        // Arrange
        var result = Bool8.True;

        // Act
        var succeeded = Bool8.TryParse(input, out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("false", false)]
    [InlineData(" \0True\0 ", true)]
    [InlineData(" \0False\0 ", false)]
    public void TryParse_ValidCharSpan_ReturnsTrueAndParsedValue(string text, bool expectedValue)
    {
        // Arrange
        var charSpan = text.AsSpan();

        // Act
        var succeeded = Bool8.TryParse(charSpan, out var parsed);

        // Assert
        Assert.True(succeeded);
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("yes")]
    [InlineData("not_a_bool")]
    public void TryParse_EmptyOrInvalidCharSpan_ReturnsFalseAndResetsResult(string text)
    {
        // Arrange
        var charSpan = text.AsSpan();
        var result = Bool8.True;

        // Act
        var succeeded = Bool8.TryParse(charSpan, out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("true", true)]
    [InlineData("tRuE", true)]
    [InlineData("False", false)]
    [InlineData("FALSE", false)]
    [InlineData("fAlSe", false)]
    [InlineData(" True", true)]
    [InlineData("True ", true)]
    [InlineData("True\0", true)]
    [InlineData("\tTrue", true)]
    [InlineData(" \t\r\n\0 tRuE \0\r\n ", true)]
    [InlineData("\u00A0\u2003fAlSe\u3000\0", false)]
    public void TryParse_ValidUtf8Span_ReturnsTrueAndParsedValue(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var succeeded = Bool8.TryParse(utf8Bytes.AsSpan(), out var parsed);

        // Assert
        Assert.True(succeeded);
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("T")]
    [InlineData("Tru")]
    [InlineData("    ")]
    [InlineData("\0\0\0\0")]
    [InlineData("Tr\0e")]
    [InlineData("Falsx")]
    [InlineData("Xalse")]
    [InlineData("Truex")]
    [InlineData("     ")]
    [InlineData("      ")]
    [InlineData("True\0False")]
    [InlineData("\u200BTrue")]
    [InlineData("True\u200B")]
    public void TryParse_InvalidUtf8Span_ReturnsFalseAndResetsResult(string text)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);
        var result = Bool8.True;

        // Act
        var succeeded = Bool8.TryParse(utf8Bytes.AsSpan(), out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Fact]
    public void TryParse_MalformedUtf8Bytes_ReturnsFalseAndResetsResult()
    {
        // Arrange
        ReadOnlySpan<byte> fiveByteMalformed = [0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e'];
        ReadOnlySpan<byte> leadingMalformed = [0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e', (byte)' '];
        ReadOnlySpan<byte> trailingMalformed = [(byte)' ', (byte)'T', (byte)'r', (byte)'u', (byte)'e', 0xFF];
        var result1 = Bool8.True;
        var result2 = Bool8.True;
        var result3 = Bool8.True;

        // Act
        var ok1 = Bool8.TryParse(fiveByteMalformed, out result1);
        var ok2 = Bool8.TryParse(leadingMalformed, out result2);
        var ok3 = Bool8.TryParse(trailingMalformed, out result3);

        // Assert
        Assert.False(ok1);
        Assert.Equal(Bool8.False, result1);
        Assert.False(ok2);
        Assert.Equal(Bool8.False, result2);
        Assert.False(ok3);
        Assert.Equal(Bool8.False, result3);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    public void IParsable_ParseAndTryParse_ValidString_ReturnsExpectedBool8(string input, bool expectedValue)
    {
        // Arrange & Act
        var parsed = ParseStringViaInterface<Bool8>(input);
        var trySucceeded = TryParseStringViaInterface<Bool8>(input, out var tryParsed);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
        Assert.True(trySucceeded);
        Assert.Equal(expectedValue, tryParsed.Value);
    }

    [Fact]
    public void IParsable_Parse_NullOrInvalidString_ThrowsExpectedException()
    {
        // Arrange
        string? nullInput = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringViaInterface<Bool8>(nullInput!));
        Assert.Throws<FormatException>(() => _ = ParseStringViaInterface<Bool8>("invalid"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bad")]
    public void IParsable_TryParse_NullOrInvalidString_ReturnsFalse(string? input)
    {
        // Arrange & Act
        var succeeded = TryParseStringViaInterface<Bool8>(input, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Theory]
    [InlineData(" true ", true)]
    [InlineData(" False\0 ", false)]
    public void ISpanParsable_ParseAndTryParse_ValidSpan_ReturnsExpectedBool8(string text, bool expectedValue)
    {
        // Arrange
        var span = text.AsSpan();

        // Act
        var parsed = ParseSpanViaInterface<Bool8>(span);
        var trySucceeded = TryParseSpanViaInterface<Bool8>(span, out var tryParsed);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
        Assert.True(trySucceeded);
        Assert.Equal(expectedValue, tryParsed.Value);
    }

    [Fact]
    public void ISpanParsable_Parse_InvalidSpan_ThrowsFormatException()
    {
        // Arrange
        const string invalidText = "bad";

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = ParseSpanViaInterface<Bool8>(invalidText.AsSpan()));
    }

    [Fact]
    public void ISpanParsable_TryParse_InvalidSpan_ReturnsFalseAndDefault()
    {
        // Arrange
        var charSpan = "bad".AsSpan();

        // Act
        var succeeded = TryParseSpanViaInterface<Bool8>(charSpan, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Theory]
    [InlineData(" True\0", true)]
    [InlineData(" false\0", false)]
    public void IUtf8SpanParsable_ParseAndTryParse_ValidUtf8_ReturnsExpectedBool8(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var parsed = ParseUtf8ViaInterface<Bool8>(utf8Bytes);
        var trySucceeded = TryParseUtf8ViaInterface<Bool8>(utf8Bytes, out var tryParsed);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
        Assert.True(trySucceeded);
        Assert.Equal(expectedValue, tryParsed.Value);
    }

    [Fact]
    public void IUtf8SpanParsable_Parse_InvalidUtf8_ThrowsFormatException()
    {
        // Arrange
        byte[] invalidUtf8 = [(byte)'b', (byte)'a', (byte)'d'];

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = ParseUtf8ViaInterface<Bool8>(invalidUtf8));
    }

    [Fact]
    public void IUtf8SpanParsable_TryParse_InvalidUtf8_ReturnsFalseAndDefault()
    {
        // Arrange
        ReadOnlySpan<byte> invalidUtf8 = "bad"u8;

        // Act
        var succeeded = TryParseUtf8ViaInterface<Bool8>(invalidUtf8, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool8.False, result);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(1, 1, true)]
    [InlineData(100, 1, true)]
    [InlineData(254, 100, true)]
    [InlineData(0, 1, false)]
    [InlineData(42, 0, false)]
    public void Equals_Bool8_ComparesLogicalTruthIncludingUnnormalizedRawBytes(byte leftRaw, byte rightRaw, bool expectedEqual)
    {
        // Arrange
        var left = Bool8.FromRaw(leftRaw);
        var right = Bool8.FromRaw(rightRaw);

        // Act
        var isEqual = left.Equals(right);

        // Assert
        Assert.Equal(expectedEqual, isEqual);
    }

    [Theory]
    [InlineData(0, 0u, false, true)]
    [InlineData(214, 0xDEADBEEFu, true, true)]
    [InlineData(42, 0u, false, false)]
    [InlineData(0, 1u, true, false)]
    public void Equals_Bool32AndManagedBool_ComparesLogicalTruth(byte rawByte, uint rawBool32, bool managedBool, bool expectedEqual)
    {
        // Arrange
        var bool8 = Bool8.FromRaw(rawByte);
        var bool32 = Bool32.FromRaw(rawBool32);

        // Act
        var equalsBool32 = bool8.Equals(bool32);
        var equalsManaged = bool8.Equals(managedBool);

        // Assert
        Assert.Equal(expectedEqual, equalsBool32);
        Assert.Equal(expectedEqual, equalsManaged);
    }

    [Fact]
    public void Equals_Object_ReturnsTrueOnlyForBoxedBool8WithSameLogicalTruth()
    {
        // Arrange
        var unnormalizedTrue = Bool8.FromRaw((byte)100);
        object boxedTrue = Bool8.True;
        object boxedFalse = Bool8.False;
        object boxedBool32 = Bool32.True;

        // Act
        var equalsTrue = unnormalizedTrue.Equals(boxedTrue);
        var equalsFalse = unnormalizedTrue.Equals(boxedFalse);
        var equalsNull = unnormalizedTrue.Equals(null);
        var equalsOtherType = unnormalizedTrue.Equals(boxedBool32);

        // Assert
        Assert.True(equalsTrue);
        Assert.False(equalsFalse);
        Assert.False(equalsNull);
        Assert.False(equalsOtherType);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(100, 1)]
    [InlineData(255, 1)]
    public void GetHashCode_CanonicalAndUnnormalizedValues_ReturnsZeroOrOne(byte rawByte, int expectedHash)
    {
        // Arrange
        var value = Bool8.FromRaw(rawByte);

        // Act
        var hash = value.GetHashCode();

        // Assert
        Assert.Equal(expectedHash, hash);
    }

    [Theory]
    [InlineData(0, "False")]
    [InlineData(1, "True")]
    [InlineData(100, "True")]
    public void ToString_AndIFormattable_ReturnsCanonicalBooleanString(byte rawByte, string expectedText)
    {
        // Arrange
        var value = Bool8.FromRaw(rawByte);

        // Act
        var directText = value.ToString();
        var formattableText = FormatViaFormattable(value, "G", CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal(expectedText, directText);
        Assert.Equal(expectedText, formattableText);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, 1, -1)]
    [InlineData(1, 0, 1)]
    [InlineData(100, 1, 0)]
    public void CompareTo_Bool8_OrdersFalseBeforeTrue(byte leftRaw, byte rightRaw, int expectedOrder)
    {
        // Arrange
        var left = Bool8.FromRaw(leftRaw);
        var right = Bool8.FromRaw(rightRaw);

        // Act
        var comparison = left.CompareTo(right);

        // Assert
        Assert.Equal(expectedOrder, comparison);
    }

    [Fact]
    public void CompareTo_Object_NullAndBoxedBool8_ReturnsExpectedOrder()
    {
        // Arrange
        var falseValue = Bool8.False;
        var trueValue = Bool8.True;
        object boxedUnnormalizedTrue = Bool8.FromRaw((byte)99);

        // Act
        var vsNull = falseValue.CompareTo((object?)null);
        var falseVsTrue = falseValue.CompareTo((object)trueValue);
        var trueVsUnnormalized = trueValue.CompareTo(boxedUnnormalizedTrue);
        var trueVsFalse = trueValue.CompareTo((object)falseValue);

        // Assert
        Assert.Equal(1, vsNull);
        Assert.True(falseVsTrue < 0);
        Assert.Equal(0, trueVsUnnormalized);
        Assert.True(trueVsFalse > 0);
    }

    [Fact]
    public void CompareTo_InvalidObjectType_ThrowsArgumentException()
    {
        // Arrange
        var value = Bool8.True;
        object invalidObject = Bool32.True;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = value.CompareTo(invalidObject));
    }

    [Theory]
    [InlineData(true, 4, true, "True")]
    [InlineData(true, 3, false, "")]
    [InlineData(false, 5, true, "False")]
    [InlineData(false, 4, false, "")]
    public void TryFormat_CharSpan_DirectAndInterface_RespectsDestinationCapacity(
        bool logicalValue,
        int bufferLength,
        bool expectedSuccess,
        string expectedOutput)
    {
        // Arrange
        var value = logicalValue ? Bool8.FromRaw((byte)42) : Bool8.False;
        Span<char> directBuffer = stackalloc char[bufferLength];
        Span<char> interfaceBuffer = stackalloc char[bufferLength];

        // Act
        var directOk = value.TryFormat(directBuffer, out var directWritten);
        var interfaceOk = TryFormatCharsViaInterface(value, interfaceBuffer, out var interfaceWritten);

        // Assert
        Assert.Equal(expectedSuccess, directOk);
        Assert.Equal(expectedSuccess, interfaceOk);
        Assert.Equal(expectedOutput.Length, directWritten);
        Assert.Equal(expectedOutput.Length, interfaceWritten);
        Assert.Equal(expectedOutput, new string(directBuffer[..directWritten]));
    }

    [Theory]
    [InlineData(true, 0, false, "")]
    [InlineData(true, 3, false, "")]
    [InlineData(true, 4, true, "True")]
    [InlineData(true, 5, true, "True")]
    [InlineData(false, 0, false, "")]
    [InlineData(false, 3, false, "")]
    [InlineData(false, 4, false, "")]
    [InlineData(false, 5, true, "False")]
    public void TryFormat_Utf8Span_DirectAndInterface_CoversExactAndShortBuffers(
        bool logicalValue,
        int bufferLength,
        bool expectedSuccess,
        string expectedOutput)
    {
        // Arrange
        var value = logicalValue ? Bool8.FromRaw((byte)99) : Bool8.False;
        Span<byte> directBuffer = stackalloc byte[bufferLength];
        Span<byte> interfaceBuffer = stackalloc byte[bufferLength];

        // Act
        var directOk = value.TryFormat(directBuffer, out var directWritten);
        var interfaceOk = TryFormatUtf8ViaInterface(value, interfaceBuffer, out var interfaceWritten);

        // Assert
        Assert.Equal(expectedSuccess, directOk);
        Assert.Equal(expectedSuccess, interfaceOk);
        Assert.Equal(expectedOutput.Length, directWritten);
        Assert.Equal(expectedOutput.Length, interfaceWritten);
        Assert.Equal(expectedOutput, Encoding.UTF8.GetString(directBuffer[..directWritten]));
    }

    [Fact]
    public void StringInterpolation_Utf16AndUtf8_FormatsCanonicalBooleanStrings()
    {
        // Arrange
        var trueValue = Bool8.FromRaw((byte)7);
        var falseValue = Bool8.False;
        Span<byte> utf8Buffer = stackalloc byte[16];

        // Act
        var utf16Result = $"{trueValue}/{falseValue}";
        var utf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"{trueValue}/{falseValue}", out var bytesWritten);

        // Assert
        Assert.Equal("True/False", utf16Result);
        Assert.True(utf8Ok);
        Assert.True(utf8Buffer[..bytesWritten].SequenceEqual("True/False"u8));
    }

    [Fact]
    public void LogicalNotAndConditionals_EvaluateTruthinessAndShortCircuit()
    {
        // Arrange
        var trueValue = Bool8.FromRaw((byte)55);
        var falseValue = Bool8.False;
        var sideEffectExecuted = false;

        // Act
        var negatedTrue = !trueValue;
        var negatedFalse = !falseValue;
        var branchTaken = trueValue ? 1 : 0;
        var falseBranchTaken = falseValue ? 1 : 0;
        if (falseValue && RecordSideEffect())
        {
            sideEffectExecuted = true;
        }

        if (trueValue || RecordSideEffect())
        {
            // Short-circuits before calling RecordSideEffect
        }

        // Assert
        Assert.False(negatedTrue);
        Assert.True(negatedFalse);
        Assert.Equal(1, branchTaken);
        Assert.Equal(0, falseBranchTaken);
        Assert.False(sideEffectExecuted);

        bool RecordSideEffect()
        {
            sideEffectExecuted = true;
            return true;
        }
    }

    [Fact]
    public void TrueAndFalseOperators_DirectReflectionInvocation_ReturnExpectedTruthiness()
    {
        // Arrange
        var trueValue = Bool8.FromRaw((byte)42);
        var falseValue = Bool8.False;
        var opTrue = typeof(Bool8).GetMethod("op_True", BindingFlags.Public | BindingFlags.Static)!;
        var opFalse = typeof(Bool8).GetMethod("op_False", BindingFlags.Public | BindingFlags.Static)!;

        // Act
        var trueOnTrue = (bool)opTrue.Invoke(null, [trueValue])!;
        var trueOnFalse = (bool)opTrue.Invoke(null, [falseValue])!;
        var falseOnFalse = (bool)opFalse.Invoke(null, [falseValue])!;
        var falseOnTrue = (bool)opFalse.Invoke(null, [trueValue])!;

        // Assert
        Assert.True(trueOnTrue);
        Assert.False(trueOnFalse);
        Assert.True(falseOnFalse);
        Assert.False(falseOnTrue);
    }

    [Fact]
    public void EqualityOperators_Bool8_CompareLogicalTruth()
    {
        // Arrange
        var dirtyTrue = Bool8.FromRaw((sbyte)-42);
        var canonicalFalse = Bool8.False;

        // Act
        var equalsTrue = dirtyTrue == Bool8.True;
        var notEqualsTrue = dirtyTrue != Bool8.True;
        var notEqualsFalse = dirtyTrue != canonicalFalse;
        var equalsFalse = dirtyTrue == canonicalFalse;
        var genericEqual = AreEqualViaOperators(dirtyTrue, Bool8.True);

        // Assert
        Assert.True(equalsTrue);
        Assert.False(notEqualsTrue);
        Assert.True(notEqualsFalse);
        Assert.False(equalsFalse);
        Assert.True(genericEqual);
    }

    [Fact]
    public void EqualityOperators_WithBool32AndManagedBool_CompareLogicalTruth()
    {
        // Arrange
        var dirtyTrue8 = Bool8.FromRaw((sbyte)-42);
        var false8 = Bool8.False;
        var dirtyTrue32 = Bool32.FromRaw(-1);
        var false32 = Bool32.False;

        // Act
        var eqBool32True = dirtyTrue8 == dirtyTrue32;
        var neqBool32True = dirtyTrue8 != dirtyTrue32;
        var neqBool32False = dirtyTrue8 != false32;
        var eqBool32False = dirtyTrue8 == false32;
        var eqBoolRight = dirtyTrue8 == true;
        var eqBoolLeft = true == dirtyTrue8;
        var neqBoolRight = dirtyTrue8 != true;
        var neqBoolLeft = true != dirtyTrue8;
        var eqFalseRight = false8 == false;
        var eqFalseLeft = false == false8;
        var neqFalseRight = dirtyTrue8 != false;
        var neqFalseLeft = false != dirtyTrue8;
        var genericBool32 = AreEqualViaOperators(dirtyTrue8, dirtyTrue32);
        var genericBool = AreEqualViaOperators(dirtyTrue8, true);

        // Assert
        Assert.True(eqBool32True);
        Assert.False(neqBool32True);
        Assert.True(neqBool32False);
        Assert.False(eqBool32False);
        Assert.True(eqBoolRight);
        Assert.True(eqBoolLeft);
        Assert.False(neqBoolRight);
        Assert.False(neqBoolLeft);
        Assert.True(eqFalseRight);
        Assert.True(eqFalseLeft);
        Assert.True(neqFalseRight);
        Assert.True(neqFalseLeft);
        Assert.True(genericBool32);
        Assert.True(genericBool);
    }

    [Fact]
    public void ComparisonOperators_AllRelationalPairs_FollowBooleanOrdering()
    {
        // Arrange
        var falseValue = Bool8.False;
        var trueValue = Bool8.FromRaw((byte)128);

        // Act
        var falseLtTrue = falseValue < trueValue;
        var trueLtFalse = trueValue < falseValue;
        var falseLtFalse = falseValue < Bool8.False;
        var trueGtFalse = trueValue > falseValue;
        var falseGtTrue = falseValue > trueValue;
        var trueGtTrue = trueValue > Bool8.True;
        var falseLeTrue = falseValue <= trueValue;
        var falseLeFalse = falseValue <= Bool8.False;
        var trueLeFalse = trueValue <= falseValue;
        var trueGeFalse = trueValue >= falseValue;
        var trueGeTrue = trueValue >= Bool8.True;
        var falseGeTrue = falseValue >= trueValue;
        var genericOrdered = IsStrictlyOrderedViaOperators(falseValue, trueValue);

        // Assert
        Assert.True(falseLtTrue);
        Assert.False(trueLtFalse);
        Assert.False(falseLtFalse);
        Assert.True(trueGtFalse);
        Assert.False(falseGtTrue);
        Assert.False(trueGtTrue);
        Assert.True(falseLeTrue);
        Assert.True(falseLeFalse);
        Assert.False(trueLeFalse);
        Assert.True(trueGeFalse);
        Assert.True(trueGeTrue);
        Assert.False(falseGeTrue);
        Assert.True(genericOrdered);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ImplicitConversions_ManagedBoolAndBool32_RoundtripTruthiness(bool expectedTruth)
    {
        // Arrange
        var sourceBool32 = expectedTruth ? Bool32.FromRaw(0xCAFEBABEu) : Bool32.False;

        // Act
        Bool8 fromManagedBool = expectedTruth;
        bool backToManagedBool = fromManagedBool;
        Bool8 fromBool32 = sourceBool32;

        // Assert
        Assert.Equal(expectedTruth, fromManagedBool.Value);
        Assert.Equal(expectedTruth, backToManagedBool);
        Assert.Equal(expectedTruth, fromBool32.Value);
    }

    [Fact]
    public void ExplicitConversions_ByteAndSByteInCheckedContext_NormalizeToCanonicalZeroOrOne()
    {
        // Arrange
        var unnormalizedTrue = Bool8.FromRaw((sbyte)-42);
        var falseValue = Bool8.False;
        byte rawByte = 200;
        sbyte rawSByte = -5;

        // Act
        byte canonicalByteTrue;
        sbyte canonicalSByteTrue;
        byte canonicalByteFalse;
        sbyte canonicalSByteFalse;
        Bool8 fromByte;
        Bool8 fromSByte;
        Bool8 fromZeroByte;
        Bool8 fromZeroSByte;

        checked
        {
            canonicalByteTrue = (byte)unnormalizedTrue;
            canonicalSByteTrue = (sbyte)unnormalizedTrue;
            canonicalByteFalse = (byte)falseValue;
            canonicalSByteFalse = (sbyte)falseValue;
            fromByte = (Bool8)rawByte;
            fromSByte = (Bool8)rawSByte;
            fromZeroByte = (Bool8)(byte)0;
            fromZeroSByte = (Bool8)(sbyte)0;
        }

        // Assert
        Assert.Equal((byte)1, canonicalByteTrue);
        Assert.Equal((sbyte)1, canonicalSByteTrue);
        Assert.Equal((byte)0, canonicalByteFalse);
        Assert.Equal((sbyte)0, canonicalSByteFalse);
        Assert.Equal((byte)1, fromByte.RawValue);
        Assert.Equal((byte)1, fromSByte.RawValue);
        Assert.Equal((byte)0, fromZeroByte.RawValue);
        Assert.Equal((byte)0, fromZeroSByte.RawValue);
    }

    [Fact]
    public void LibraryImport_SpanPinningWithNativeMemset_WritesRawBytesInPlace()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        Span<Bool8> buffer = stackalloc Bool8[4];

        // Act
        _ = UcrtMemSet(buffer, 0x2A, (nuint)buffer.Length);

        // Assert
        Assert.True(buffer[0].Value);
        Assert.Equal((byte)0x2A, buffer[0].RawValue);
        Assert.Equal(Bool8.True, buffer[3]);
    }
}
