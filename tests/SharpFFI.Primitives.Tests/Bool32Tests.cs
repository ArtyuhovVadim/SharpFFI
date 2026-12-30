using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;

namespace SharpFFI.Primitives.Tests;

public unsafe sealed partial class Bool32Tests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Bool32 MockBool32Interop(
        Bool32 input,
        ref Bool32 byRef,
        out Bool32 output,
        Span<Bool32> mutableElements,
        ReadOnlySpan<Bool32> elements);

    [LibraryImport("ucrtbase", EntryPoint = "memset")]
    private static partial void* UcrtMemSet(Span<Bool32> destination, int fillByte, nuint byteCount);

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
    public void SizeOf_Bool32_ReturnsFourBytes()
    {
        // Arrange & Act
        var size = sizeof(Bool32);

        // Assert
        Assert.Equal(4, size);
    }

    [Fact]
    public void DefaultAndFalse_Properties_HaveZeroRawValueAndFalseLogicalValue()
    {
        // Arrange & Act
        Bool32 defaultValue = default;
        var canonicalFalse = Bool32.False;

        // Assert
        Assert.False(defaultValue.Value);
        Assert.Equal(0u, defaultValue.RawValue);
        Assert.False(canonicalFalse.Value);
        Assert.Equal(0u, canonicalFalse.RawValue);
    }

    [Fact]
    public void True_StaticProperty_HasOneRawValueAndTrueLogicalValue()
    {
        // Arrange & Act
        var canonicalTrue = Bool32.True;

        // Assert
        Assert.True(canonicalTrue.Value);
        Assert.Equal(1u, canonicalTrue.RawValue);
    }

    [Theory]
    [InlineData(0u, false)]
    [InlineData(1u, true)]
    [InlineData(100u, true)]
    [InlineData(0xDEADBEEFu, true)]
    [InlineData(uint.MaxValue, true)]
    public void FromRaw_UInt32_PreservesExactRawWordAndComputesLogicalValue(uint rawWord, bool expectedLogicalValue)
    {
        // Arrange & Act
        var value = Bool32.FromRaw(rawWord);

        // Assert
        Assert.Equal(rawWord, value.RawValue);
        Assert.Equal(expectedLogicalValue, value.Value);
    }

    [Theory]
    [InlineData(0, 0u, false)]
    [InlineData(1, 1u, true)]
    [InlineData(-1, uint.MaxValue, true)]
    [InlineData(-42, 0xFFFFFFD6u, true)]
    [InlineData(int.MinValue, 0x80000000u, true)]
    public void FromRaw_Int32_PreservesExactBitPatternAndComputesLogicalValue(int rawInt, uint expectedRawWord, bool expectedLogicalValue)
    {
        // Arrange & Act
        var value = Bool32.FromRaw(rawInt);

        // Assert
        Assert.Equal(expectedRawWord, value.RawValue);
        Assert.Equal(expectedLogicalValue, value.Value);
    }

    [Theory]
    [InlineData(false, 0u)]
    [InlineData(true, 1u)]
    public void Ctor_FromBool_NormalizesToZeroOrOne(bool input, uint expectedRawWord)
    {
        // Arrange & Act
        var value = new Bool32(input);

        // Assert
        Assert.Equal(input, value.Value);
        Assert.Equal(expectedRawWord, value.RawValue);
    }

    [Theory]
    [InlineData(0, false, 0u)]
    [InlineData(1, true, 1u)]
    [InlineData(-1, true, 1u)]
    [InlineData(-42, true, 1u)]
    [InlineData(int.MinValue, true, 1u)]
    [InlineData(int.MaxValue, true, 1u)]
    public void Ctor_FromInt32_NormalizesNonZeroToOne(int input, bool expectedLogicalValue, uint expectedRawWord)
    {
        // Arrange & Act
        var value = new Bool32(input);

        // Assert
        Assert.Equal(expectedLogicalValue, value.Value);
        Assert.Equal(expectedRawWord, value.RawValue);
    }

    [Theory]
    [InlineData(0u, false, 0u)]
    [InlineData(1u, true, 1u)]
    [InlineData(42u, true, 1u)]
    [InlineData((uint)int.MaxValue, true, 1u)]
    [InlineData(uint.MaxValue, true, 1u)]
    public void Ctor_FromUInt32_NormalizesNonZeroToOne(uint input, bool expectedLogicalValue, uint expectedRawWord)
    {
        // Arrange & Act
        var value = new Bool32(input);

        // Assert
        Assert.Equal(expectedLogicalValue, value.Value);
        Assert.Equal(expectedRawWord, value.RawValue);
    }

    [Theory]
    [InlineData(0, false, 0u)]
    [InlineData(1, true, 1u)]
    [InlineData(42, true, 1u)]
    public void Ctor_FromBool8_NormalizesCanonicalAndUnnormalizedValues(byte rawBool8, bool expectedLogicalValue, uint expectedRawWord)
    {
        // Arrange
        var source = Bool8.FromRaw(rawBool8);

        // Act
        var converted = new Bool32(source);

        // Assert
        Assert.Equal(expectedLogicalValue, converted.Value);
        Assert.Equal(expectedRawWord, converted.RawValue);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    [InlineData("TRUE", true)]
    [InlineData("  false  ", false)]
    public void Parse_ValidString_ReturnsExpectedBool32(string input, bool expectedValue)
    {
        // Arrange & Act
        var parsed = Bool32.Parse(input);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Fact]
    public void Parse_NullString_ThrowsArgumentNullException()
    {
        // Arrange
        string? input = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = Bool32.Parse(input!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("not_a_bool")]
    public void Parse_InvalidString_ThrowsFormatException(string input)
    {
        // Arrange
        Action parseAction = () => _ = Bool32.Parse(input);

        // Act & Assert
        Assert.Throws<FormatException>(parseAction);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("\tFalse\r\n", false)]
    [InlineData(" \0true\0 ", true)]
    public void Parse_ValidCharSpan_ReturnsExpectedBool32(string text, bool expectedValue)
    {
        // Arrange
        var charSpan = text.AsSpan();

        // Act
        var parsed = Bool32.Parse(charSpan);

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("no")]
    public void Parse_InvalidCharSpan_ThrowsFormatException(string text)
    {
        // Arrange
        Action parseAction = () => _ = Bool32.Parse(text.AsSpan());

        // Act & Assert
        Assert.Throws<FormatException>(parseAction);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("TRUE", true)]
    [InlineData("tRuE", true)]
    [InlineData("False", false)]
    [InlineData("false", false)]
    [InlineData("fAlSe", false)]
    [InlineData(" True", true)]
    [InlineData("True ", true)]
    [InlineData("True\0", true)]
    [InlineData("\nTrue", true)]
    [InlineData("  true\0", true)]
    [InlineData("\0\0fAlSe\0", false)]
    [InlineData(" \t\r\n\0 tRuE \0\r\n ", true)]
    [InlineData("\u00A0FaLsE\u2003", false)]
    public void Parse_ValidUtf8Span_ReturnsExpectedBool32(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var parsed = Bool32.Parse(utf8Bytes.AsSpan());

        // Assert
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("1")]
    [InlineData("Fals")]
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
        Assert.Throws<FormatException>(() => _ = Bool32.Parse(utf8Bytes.AsSpan()));
    }

    [Fact]
    public void Parse_MalformedUtf8Bytes_ThrowsFormatException()
    {
        // Arrange
        byte[] leadingMalformed = [0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e', (byte)' '];
        byte[] trailingMalformed = [(byte)' ', (byte)'T', (byte)'r', (byte)'u', (byte)'e', 0xFF];

        // Act & Assert
        Assert.Throws<FormatException>(() => _ = Bool32.Parse(leadingMalformed.AsSpan()));
        Assert.Throws<FormatException>(() => _ = Bool32.Parse(trailingMalformed.AsSpan()));
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    [InlineData("  fAlSe  ", false)]
    public void TryParse_ValidString_ReturnsTrueAndParsedValue(string input, bool expectedValue)
    {
        // Arrange & Act
        var succeeded = Bool32.TryParse(input, out var parsed);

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
        var result = Bool32.True;

        // Act
        var succeeded = Bool32.TryParse(input, out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("false", false)]
    [InlineData(" \t\r\n\0tRuE\0 ", true)]
    [InlineData("\0  fAlSe \t\0", false)]
    public void TryParse_ValidCharSpan_ReturnsTrueAndParsedValue(string text, bool expectedValue)
    {
        // Arrange
        var charSpan = text.AsSpan();

        // Act
        var succeeded = Bool32.TryParse(charSpan, out var parsed);

        // Assert
        Assert.True(succeeded);
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not_a_bool")]
    public void TryParse_EmptyOrInvalidCharSpan_ReturnsFalseAndResetsResult(string text)
    {
        // Arrange
        var charSpan = text.AsSpan();
        var result = Bool32.True;

        // Act
        var succeeded = Bool32.TryParse(charSpan, out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("TRUE", true)]
    [InlineData("tRuE", true)]
    [InlineData("False", false)]
    [InlineData("false", false)]
    [InlineData("fAlSe", false)]
    [InlineData(" True", true)]
    [InlineData("True ", true)]
    [InlineData("True\0", true)]
    [InlineData("\nTrue", true)]
    [InlineData(" \t\r\n\0 tRuE \0\r\n ", true)]
    [InlineData("\u00A0\u2003fAlSe\u3000\0", false)]
    public void TryParse_ValidUtf8Span_ReturnsTrueAndParsedValue(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var succeeded = Bool32.TryParse(utf8Bytes.AsSpan(), out var parsed);

        // Assert
        Assert.True(succeeded);
        Assert.Equal(expectedValue, parsed.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData("F")]
    [InlineData("Tru")]
    [InlineData("    ")]
    [InlineData("\0\0\0\0")]
    [InlineData("Tr\0e")]
    [InlineData("Falsx")]
    [InlineData("Truex")]
    [InlineData("invalid")]
    [InlineData("True\0False")]
    [InlineData("\u200BTrue")]
    public void TryParse_InvalidUtf8Span_ReturnsFalseAndResetsResult(string text)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);
        var result = Bool32.True;

        // Act
        var succeeded = Bool32.TryParse(utf8Bytes.AsSpan(), out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Fact]
    public void TryParse_MalformedUtf8Bytes_ReturnsFalseAndResetsResult()
    {
        // Arrange
        ReadOnlySpan<byte> malformedUtf8 = [0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e'];
        var result = Bool32.True;

        // Act
        var succeeded = Bool32.TryParse(malformedUtf8, out result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData("True", true)]
    [InlineData("False", false)]
    public void IParsable_ParseAndTryParse_ValidString_ReturnsExpectedBool32(string input, bool expectedValue)
    {
        // Arrange & Act
        var parsed = ParseStringViaInterface<Bool32>(input);
        var trySucceeded = TryParseStringViaInterface<Bool32>(input, out var tryParsed);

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
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringViaInterface<Bool32>(nullInput!));
        Assert.Throws<FormatException>(() => _ = ParseStringViaInterface<Bool32>("bad"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("bad")]
    public void IParsable_TryParse_NullOrInvalidString_ReturnsFalseAndDefault(string? input)
    {
        // Arrange & Act
        var succeeded = TryParseStringViaInterface<Bool32>(input, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData(" true ", true)]
    [InlineData(" False\0 ", false)]
    public void ISpanParsable_ParseAndTryParse_ValidSpan_ReturnsExpectedBool32(string text, bool expectedValue)
    {
        // Arrange
        var span = text.AsSpan();

        // Act
        var parsed = ParseSpanViaInterface<Bool32>(span);
        var trySucceeded = TryParseSpanViaInterface<Bool32>(span, out var tryParsed);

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
        Assert.Throws<FormatException>(() => _ = ParseSpanViaInterface<Bool32>(invalidText.AsSpan()));
    }

    [Fact]
    public void ISpanParsable_TryParse_InvalidSpan_ReturnsFalseAndDefault()
    {
        // Arrange
        var charSpan = "bad".AsSpan();

        // Act
        var succeeded = TryParseSpanViaInterface<Bool32>(charSpan, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData(" True\0", true)]
    [InlineData(" False\0", false)]
    public void IUtf8SpanParsable_ParseAndTryParse_ValidUtf8_ReturnsExpectedBool32(string text, bool expectedValue)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);

        // Act
        var parsed = ParseUtf8ViaInterface<Bool32>(utf8Bytes);
        var trySucceeded = TryParseUtf8ViaInterface<Bool32>(utf8Bytes, out var tryParsed);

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
        Assert.Throws<FormatException>(() => _ = ParseUtf8ViaInterface<Bool32>(invalidUtf8));
    }

    [Fact]
    public void IUtf8SpanParsable_TryParse_InvalidUtf8_ReturnsFalseAndDefault()
    {
        // Arrange
        ReadOnlySpan<byte> invalidUtf8 = "bad"u8;

        // Act
        var succeeded = TryParseUtf8ViaInterface<Bool32>(invalidUtf8, out var result);

        // Assert
        Assert.False(succeeded);
        Assert.Equal(Bool32.False, result);
    }

    [Theory]
    [InlineData(0u, 0u, true)]
    [InlineData(1u, 1u, true)]
    [InlineData(100u, 1u, true)]
    [InlineData(uint.MaxValue, 100u, true)]
    [InlineData(0u, 1u, false)]
    [InlineData(42u, 0u, false)]
    public void Equals_Bool32_ComparesLogicalTruthIncludingUnnormalizedRawWords(uint leftRaw, uint rightRaw, bool expectedEqual)
    {
        // Arrange
        var left = Bool32.FromRaw(leftRaw);
        var right = Bool32.FromRaw(rightRaw);

        // Act
        var isEqual = left.Equals(right);

        // Assert
        Assert.Equal(expectedEqual, isEqual);
    }

    [Theory]
    [InlineData(0u, 0, false, true)]
    [InlineData(0xDEADBEEFu, 77, true, true)]
    [InlineData(42u, 0, false, false)]
    [InlineData(0u, 1, true, false)]
    public void Equals_Bool8AndManagedBool_ComparesLogicalTruth(uint rawBool32, byte rawBool8, bool managedBool, bool expectedEqual)
    {
        // Arrange
        var bool32 = Bool32.FromRaw(rawBool32);
        var bool8 = Bool8.FromRaw(rawBool8);

        // Act
        var equalsBool8 = bool32.Equals(bool8);
        var equalsManaged = bool32.Equals(managedBool);

        // Assert
        Assert.Equal(expectedEqual, equalsBool8);
        Assert.Equal(expectedEqual, equalsManaged);
    }

    [Fact]
    public void Equals_Object_ReturnsTrueOnlyForBoxedBool32WithSameLogicalTruth()
    {
        // Arrange
        var unnormalizedTrue = Bool32.FromRaw(100u);
        object boxedTrue = Bool32.True;
        object boxedFalse = Bool32.False;
        object boxedBool8 = Bool8.True;

        // Act
        var equalsTrue = unnormalizedTrue.Equals(boxedTrue);
        var equalsFalse = unnormalizedTrue.Equals(boxedFalse);
        var equalsNull = unnormalizedTrue.Equals(null);
        var equalsOtherType = unnormalizedTrue.Equals(boxedBool8);

        // Assert
        Assert.True(equalsTrue);
        Assert.False(equalsFalse);
        Assert.False(equalsNull);
        Assert.False(equalsOtherType);
    }

    [Theory]
    [InlineData(0u, 0)]
    [InlineData(1u, 1)]
    [InlineData(100u, 1)]
    [InlineData(uint.MaxValue, 1)]
    public void GetHashCode_CanonicalAndUnnormalizedValues_ReturnsZeroOrOne(uint rawWord, int expectedHash)
    {
        // Arrange
        var value = Bool32.FromRaw(rawWord);

        // Act
        var hash = value.GetHashCode();

        // Assert
        Assert.Equal(expectedHash, hash);
    }

    [Theory]
    [InlineData(0u, "False")]
    [InlineData(1u, "True")]
    [InlineData(100u, "True")]
    public void ToString_AndIFormattable_ReturnsCanonicalBooleanString(uint rawWord, string expectedText)
    {
        // Arrange
        var value = Bool32.FromRaw(rawWord);

        // Act
        var directText = value.ToString();
        var formattableText = FormatViaFormattable(value, null, CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal(expectedText, directText);
        Assert.Equal(expectedText, formattableText);
    }

    [Theory]
    [InlineData(0u, 0u, 0)]
    [InlineData(0u, 1u, -1)]
    [InlineData(1u, 0u, 1)]
    [InlineData(100u, 1u, 0)]
    public void CompareTo_Bool32_OrdersFalseBeforeTrue(uint leftRaw, uint rightRaw, int expectedOrder)
    {
        // Arrange
        var left = Bool32.FromRaw(leftRaw);
        var right = Bool32.FromRaw(rightRaw);

        // Act
        var comparison = left.CompareTo(right);

        // Assert
        Assert.Equal(expectedOrder, comparison);
    }

    [Fact]
    public void CompareTo_Object_NullAndBoxedBool32_ReturnsExpectedOrder()
    {
        // Arrange
        var falseValue = Bool32.False;
        var trueValue = Bool32.True;
        object boxedUnnormalizedTrue = Bool32.FromRaw(99u);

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
        var value = Bool32.True;
        object invalidObject = Bool8.True;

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
        var value = logicalValue ? Bool32.FromRaw(42u) : Bool32.False;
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
        var value = logicalValue ? Bool32.FromRaw(99u) : Bool32.False;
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
        var trueValue = Bool32.FromRaw(-1);
        var falseValue = Bool32.False;
        Span<byte> utf8Buffer = stackalloc byte[16];

        // Act
        var utf16Result = $"{trueValue}-{falseValue}";
        var utf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"{trueValue}/{falseValue}", out var bytesWritten);

        // Assert
        Assert.Equal("True-False", utf16Result);
        Assert.True(utf8Ok);
        Assert.True(utf8Buffer[..bytesWritten].SequenceEqual("True/False"u8));
    }

    [Fact]
    public void LogicalNotAndConditionals_EvaluateTruthinessAndShortCircuit()
    {
        // Arrange
        var trueValue = Bool32.FromRaw(-1);
        var falseValue = Bool32.False;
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
        var trueValue = Bool32.FromRaw(99u);
        var falseValue = Bool32.False;
        var opTrue = typeof(Bool32).GetMethod("op_True", BindingFlags.Public | BindingFlags.Static)!;
        var opFalse = typeof(Bool32).GetMethod("op_False", BindingFlags.Public | BindingFlags.Static)!;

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
    public void EqualityOperators_Bool32_CompareLogicalTruth()
    {
        // Arrange
        var dirtyTrue = Bool32.FromRaw(-1);
        var canonicalFalse = Bool32.False;

        // Act
        var equalsTrue = dirtyTrue == Bool32.True;
        var notEqualsTrue = dirtyTrue != Bool32.True;
        var notEqualsFalse = dirtyTrue != canonicalFalse;
        var equalsFalse = dirtyTrue == canonicalFalse;
        var genericEqual = AreEqualViaOperators(dirtyTrue, Bool32.True);

        // Assert
        Assert.True(equalsTrue);
        Assert.False(notEqualsTrue);
        Assert.True(notEqualsFalse);
        Assert.False(equalsFalse);
        Assert.True(genericEqual);
    }

    [Fact]
    public void EqualityOperators_WithBool8AndManagedBool_CompareLogicalTruth()
    {
        // Arrange
        var dirtyTrue32 = Bool32.FromRaw(-1);
        var false32 = Bool32.False;
        var dirtyTrue8 = Bool8.FromRaw((byte)77);
        var false8 = Bool8.False;

        // Act
        var eqBool8True = dirtyTrue32 == dirtyTrue8;
        var neqBool8True = dirtyTrue32 != dirtyTrue8;
        var neqBool8False = dirtyTrue32 != false8;
        var eqBool8False = dirtyTrue32 == false8;
        var eqBoolRight = dirtyTrue32 == true;
        var eqBoolLeft = true == dirtyTrue32;
        var neqBoolRight = dirtyTrue32 != true;
        var neqBoolLeft = true != dirtyTrue32;
        var eqFalseRight = false32 == false;
        var eqFalseLeft = false == false32;
        var neqFalseRight = dirtyTrue32 != false;
        var neqFalseLeft = false != dirtyTrue32;
        var genericBool8 = AreEqualViaOperators(dirtyTrue32, dirtyTrue8);
        var genericBool = AreEqualViaOperators(dirtyTrue32, true);

        // Assert
        Assert.True(eqBool8True);
        Assert.False(neqBool8True);
        Assert.True(neqBool8False);
        Assert.False(eqBool8False);
        Assert.True(eqBoolRight);
        Assert.True(eqBoolLeft);
        Assert.False(neqBoolRight);
        Assert.False(neqBoolLeft);
        Assert.True(eqFalseRight);
        Assert.True(eqFalseLeft);
        Assert.True(neqFalseRight);
        Assert.True(neqFalseLeft);
        Assert.True(genericBool8);
        Assert.True(genericBool);
    }

    [Fact]
    public void ComparisonOperators_AllRelationalPairs_FollowBooleanOrdering()
    {
        // Arrange
        var falseValue = Bool32.False;
        var trueValue = Bool32.FromRaw(0x80000000u);

        // Act
        var falseLtTrue = falseValue < trueValue;
        var trueLtFalse = trueValue < falseValue;
        var falseLtFalse = falseValue < Bool32.False;
        var trueGtFalse = trueValue > falseValue;
        var falseGtTrue = falseValue > trueValue;
        var trueGtTrue = trueValue > Bool32.True;
        var falseLeTrue = falseValue <= trueValue;
        var falseLeFalse = falseValue <= Bool32.False;
        var trueLeFalse = trueValue <= falseValue;
        var trueGeFalse = trueValue >= falseValue;
        var trueGeTrue = trueValue >= Bool32.True;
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
    public void ImplicitConversions_ManagedBoolAndBool8_RoundtripTruthiness(bool expectedTruth)
    {
        // Arrange
        var sourceBool8 = expectedTruth ? Bool8.FromRaw((byte)200) : Bool8.False;

        // Act
        Bool32 fromManagedBool = expectedTruth;
        bool backToManagedBool = fromManagedBool;
        Bool32 fromBool8 = sourceBool8;

        // Assert
        Assert.Equal(expectedTruth, fromManagedBool.Value);
        Assert.Equal(expectedTruth, backToManagedBool);
        Assert.Equal(expectedTruth, fromBool8.Value);
    }

    [Fact]
    public void ExplicitConversions_Int32AndUInt32InCheckedContext_NormalizeToCanonicalZeroOrOne()
    {
        // Arrange
        var unnormalizedTrue = Bool32.FromRaw(-1);
        var falseValue = Bool32.False;
        uint rawUInt = 0xDEADBEEFu;
        int rawInt = -42;

        // Act
        int canonicalIntTrue;
        uint canonicalUIntTrue;
        int canonicalIntFalse;
        uint canonicalUIntFalse;
        Bool32 fromUInt;
        Bool32 fromInt;
        Bool32 fromZeroInt;
        Bool32 fromZeroUInt;

        checked
        {
            canonicalIntTrue = (int)unnormalizedTrue;
            canonicalUIntTrue = (uint)unnormalizedTrue;
            canonicalIntFalse = (int)falseValue;
            canonicalUIntFalse = (uint)falseValue;
            fromUInt = (Bool32)rawUInt;
            fromInt = (Bool32)rawInt;
            fromZeroInt = (Bool32)0;
            fromZeroUInt = (Bool32)0u;
        }

        // Assert
        Assert.Equal(1, canonicalIntTrue);
        Assert.Equal(1u, canonicalUIntTrue);
        Assert.Equal(0, canonicalIntFalse);
        Assert.Equal(0u, canonicalUIntFalse);
        Assert.Equal(1u, fromUInt.RawValue);
        Assert.Equal(1u, fromInt.RawValue);
        Assert.Equal(0u, fromZeroInt.RawValue);
        Assert.Equal(0u, fromZeroUInt.RawValue);
    }

    [Fact]
    public void LibraryImport_SpanPinningWithNativeMemset_WritesRawWordsInPlace()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        Span<Bool32> buffer = stackalloc Bool32[2];

        // Act
        _ = UcrtMemSet(buffer, 0x2A, (nuint)(buffer.Length * sizeof(uint)));

        // Assert
        Assert.True(buffer[0].Value);
        Assert.Equal(0x2A2A2A2Au, buffer[0].RawValue);
        Assert.Equal(1u, (uint)buffer[0]);
        Assert.Equal(Bool32.True, buffer[1]);
    }
}
