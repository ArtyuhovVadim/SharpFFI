using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe class ReadOnlyUtf8StringViewTests
{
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

    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, allows ref struct => left.Equals(right);

    private static int GenericCompare<T>(T left, T right)
        where T : IComparable<T>, allows ref struct => left.CompareTo(right);

    private static string FormatViaFormattable<T>(T value, string? format, IFormatProvider? provider)
        where T : IFormattable, allows ref struct => value.ToString(format, provider);

    private static bool TryFormatViaSpanFormattable<T>(
        T value,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, format, provider);

    private static bool TryFormatViaUtf8SpanFormattable<T>(
        T value,
        Span<byte> utf8Destination,
        out int bytesWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(utf8Destination, out bytesWritten, format, provider);

    [Fact]
    public void Empty_AndDefault_ReturnZeroLengthValidView()
    {
        // Arrange & Act
        var empty = ReadOnlyUtf8StringView.Empty;
        ReadOnlyUtf8StringView defaultView = default;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
        Assert.True(empty.IsAscii);
        Assert.True(empty.IsValidUtf8);
        Assert.Equal(string.Empty, empty.ToString());
        Assert.True(empty == defaultView);
    }

    [Fact]
    public void CreationFactories_SpanAndPointerLengthPreserveNullsWhilePointerAndCStringScanTerminator()
    {
        // Arrange
        var raw = "a\0b\0"u8.ToArray();

        // Act
        int spanLength;
        byte spanEmbeddedByte;
        int ptrLenLength;
        int castedPtrLenLength;
        int ptrLength;
        int roCStrLength;
        int mutCStrLength;
        fixed (byte* pRaw = raw)
        {
            var fromSpan = ReadOnlyUtf8StringView.FromUtf8Span(raw.AsSpan(0, 3));
            spanLength = fromSpan.Length;
            spanEmbeddedByte = fromSpan[1];

            var fromPtrLen = ReadOnlyUtf8StringView.FromPointerLength(pRaw, 3);
            ptrLenLength = fromPtrLen.Length;

            var fromCastedPtrLen = ReadOnlyUtf8StringView.FromPointerLength(ReadOnlyPtr.FromPointer(pRaw).Cast<byte>(), 3);
            castedPtrLenLength = fromCastedPtrLen.Length;

            var fromPtr = ReadOnlyUtf8StringView.FromPointer(pRaw);
            ptrLength = fromPtr.Length;

            var fromRoCStr = ReadOnlyUtf8StringView.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(pRaw));
            roCStrLength = fromRoCStr.Length;

            var fromMutCStr = ReadOnlyUtf8StringView.FromUtf8CString(Utf8CString.FromPointer(pRaw));
            mutCStrLength = fromMutCStr.Length;
        }

        // Assert
        Assert.Equal(3, spanLength);
        Assert.Equal((byte)0, spanEmbeddedByte);
        Assert.Equal(3, ptrLenLength);
        Assert.Equal(3, castedPtrLenLength);
        Assert.Equal(1, ptrLength);
        Assert.Equal(1, roCStrLength);
        Assert.Equal(1, mutCStrLength);
    }

    [Fact]
    public void FromPointer_AndFromUtf8CString_NullInputs_ReturnEmptyView()
    {
        // Arrange & Act
        var fromRawNull = ReadOnlyUtf8StringView.FromPointer((byte*)null);
        var fromTypedNull = ReadOnlyUtf8StringView.FromPointer(ReadOnlyPtr<byte>.Null);
        var fromNullCString = ReadOnlyUtf8StringView.FromUtf8CString(ReadOnlyUtf8CString.Null);

        // Assert
        Assert.True(fromRawNull.IsEmpty);
        Assert.Equal(0, fromRawNull.Length);
        Assert.True(fromTypedNull.IsEmpty);
        Assert.Equal(0, fromTypedNull.Length);
        Assert.True(fromNullCString.IsEmpty);
        Assert.Equal(0, fromNullCString.Length);
    }

    [Fact]
    public void IsAscii_AndIsValidUtf8_ClassifyAsciiUnicodeAndMalformedBytes()
    {
        // Arrange
        var asciiView = ReadOnlyUtf8StringView.FromUtf8Span("Hello_123!"u8);
        var unicodeView = ReadOnlyUtf8StringView.FromUtf8Span("Привет 🚀"u8);
        var invalidView = ReadOnlyUtf8StringView.FromUtf8Span([0xFF, 0x80]);

        // Act
        var asciiFlags = (asciiView.IsAscii, asciiView.IsValidUtf8);
        var unicodeFlags = (unicodeView.IsAscii, unicodeView.IsValidUtf8);
        var invalidFlags = (invalidView.IsAscii, invalidView.IsValidUtf8);

        // Assert
        Assert.Equal((true, true), asciiFlags);
        Assert.Equal((false, true), unicodeFlags);
        Assert.Equal((false, false), invalidFlags);
    }

    [Fact]
    public void Indexers_Slice_AndGetPinnableReference_ReturnExpectedBytesAndSubViews()
    {
        // Arrange
        var view = ReadOnlyUtf8StringView.FromUtf8Span("hello"u8);

        // Act
        var first = view[0];
        var last = view[^1];
        var sliceStart = view.Slice(1);
        var sliceStartLen = view.Slice(1, 2);
        var sliceEndEmpty = view.Slice(5, 0);
        var rangeSlice = view[1..3];
        byte pinnedFirst;
        bool emptyPinsToNull;
        fixed (byte* pView = view)
        fixed (byte* pEmpty = ReadOnlyUtf8StringView.Empty)
        {
            pinnedFirst = *pView;
            emptyPinsToNull = pEmpty == null;
        }

        // Assert
        Assert.Equal((byte)'h', first);
        Assert.Equal((byte)'o', last);
        Assert.Equal("ello", sliceStart.ToString());
        Assert.Equal("el", sliceStartLen.ToString());
        Assert.True(sliceEndEmpty.IsEmpty);
        Assert.Equal("el", rangeSlice.ToString());
        Assert.Equal((byte)'h', pinnedFirst);
        Assert.True(emptyPinsToNull);
    }

    [Fact]
    public void Slice_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var array = "hello"u8.ToArray();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf8StringView.FromUtf8Span(array).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf8StringView.FromUtf8Span(array).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf8StringView.FromUtf8Span(array).Slice(2, 4));
    }

    [Fact]
    public void CopyTo_TryCopyTo_ToArray_AndToUtf8String_CopyExpectedBytes()
    {
        // Arrange
        byte[] source = [(byte)'x', (byte)'y', 0, (byte)'z'];
        var view = ReadOnlyUtf8StringView.FromUtf8Span(source);
        var exactDestination = new byte[4];
        var viewDestination = new byte[4];
        var smallDestination = new byte[2];

        // Act
        view.CopyTo(exactDestination);
        var copiedToView = view.TryCopyTo(Utf8StringView.FromUtf8Span(viewDestination));
        var copiedToSmall = view.TryCopyTo(smallDestination);
        var copiedToEmpty = view.TryCopyTo(default);
        var arrayCopy = view.ToArray();
        arrayCopy[0] = (byte)'Q';
        var managedString = view.ToUtf8String();

        // Assert
        Assert.Equal(source, exactDestination);
        Assert.True(copiedToView);
        Assert.Equal(source, viewDestination);
        Assert.False(copiedToSmall);
        Assert.False(copiedToEmpty);
        Assert.Equal((byte)'x', view[0]);
        Assert.Equal("xy", managedString.ToString());
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        byte[] source = [1, 2, 3];
        var shortDestination = new byte[2];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span(source).CopyTo(shortDestination));
    }

    [Fact]
    public void StaticNullTerminatedHelpers_MatchUtf8StringViewResults()
    {
        // Arrange
        using var native = NativeUtf8CString.FromString("Sample🚀");
        var spanWithNull = "abc\0xyz"u8;

        // Act
        var nullPtrLen = ReadOnlyUtf8StringView.GetNullTerminatedLength(ReadOnlyPtr<byte>.Null);
        var nullPtrHash = ReadOnlyUtf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr<byte>.Null);
        var nativeLen = ReadOnlyUtf8StringView.GetNullTerminatedLength(native.Pointer);
        var spanLen = ReadOnlyUtf8StringView.GetNullTerminatedLength(spanWithNull);
        var spanHash = ReadOnlyUtf8StringView.GetHashCode(native.AsReadOnlySpan());
        var ptrHash = ReadOnlyUtf8StringView.GetNullTerminatedHashCode(native.Pointer);

        // Assert
        Assert.Equal(0, nullPtrLen);
        Assert.Equal(0, nullPtrHash);
        Assert.Equal(native.Length, nativeLen);
        Assert.Equal(3, spanLen);
        Assert.Equal(Utf8StringView.GetHashCode(native.AsReadOnlySpan()), spanHash);
        Assert.Equal(spanHash, ptrHash);
    }

    [Fact]
    public void EqualsObject_AndGetHashCode_ThrowNotSupportedException()
    {
        // Arrange
        Action callEquals = static () => _ = ReadOnlyUtf8StringView.Empty.Equals((object?)null);
        Action callGetHashCode = static () => _ = ReadOnlyUtf8StringView.Empty.GetHashCode();

        // Act & Assert
        Assert.Throws<NotSupportedException>(callEquals);
        Assert.Throws<NotSupportedException>(callGetHashCode);
    }

    [Fact]
    public void Enumerators_RunesAndChars_DecodeUnicodeScalarValuesAndCharacters()
    {
        // Arrange
        const string sample = "AПривет€😀🚀";
        var expectedRunes = sample.EnumerateRunes().ToArray();
        var utf8Bytes = Encoding.UTF8.GetBytes(sample);
        var view = ReadOnlyUtf8StringView.FromUtf8Span(utf8Bytes);

        // Act
        var foreachRunes = new List<Rune>();
        foreach (var rune in view)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(view.EnumerateRunes());
        var enumeratedChars = CollectChars(view.EnumerateChars());

        // Assert
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal(sample, enumeratedChars);
    }

    [Fact]
    public void ImplicitConversions_FromReadOnlySpanMutableSpanAndToReadOnlySpan_PreserveBytes()
    {
        // Arrange
        ReadOnlySpan<byte> roSpan = [10, 20, 30];
        Span<byte> mutSpan = [40, 50];

        // Act
        ReadOnlyUtf8StringView fromRoSpan = roSpan;
        ReadOnlyUtf8StringView fromMutSpan = mutSpan;
        ReadOnlySpan<byte> roundTripped = fromRoSpan;

        // Assert
        Assert.Equal(3, fromRoSpan.Length);
        Assert.Equal((byte)10, fromRoSpan[0]);
        Assert.Equal(2, fromMutSpan.Length);
        Assert.Equal((byte)40, fromMutSpan[0]);
        Assert.Equal(3, roundTripped.Length);
    }

    [Fact]
    public void Equals_CompareTo_Operators_AndAllowsRefStructGenerics_WorkAcrossViewsSpansAndUtf8Strings()
    {
        // Arrange
        var alphaBytes = "alpha"u8.ToArray();
        ReadOnlyUtf8StringView roAlphaA = "alpha"u8;
        ReadOnlyUtf8StringView roAlphaB = alphaBytes;
        ReadOnlyUtf8StringView roBeta = "beta"u8;
        var u8Alpha = Utf8String.FromString("alpha");
        var u8Beta = Utf8String.FromString("beta");

        // Act
        var eqSelf = GenericEquals(roAlphaA, roAlphaA);
        var eqDistinct = GenericEquals(roAlphaA, roAlphaB);
        var eqDiff = GenericEquals(roAlphaA, roBeta);
        var cmpGreater = GenericCompare(roBeta, roAlphaA);
        var cmpEqual = GenericCompare(roAlphaA, roAlphaB);
        var viewEqOk = roAlphaA == roAlphaB && !(roAlphaA != roAlphaB) && roAlphaA != roBeta && !(roAlphaA == roBeta);
        var spanEqOk = roAlphaA == "alpha"u8 && "alpha"u8 == roAlphaA && roAlphaB == alphaBytes.AsSpan() && !(roAlphaA != "alpha"u8) && !("alpha"u8 != roAlphaA) && roAlphaA != "beta"u8 && "beta"u8 != roAlphaA;
        var utf8StrEqOk = roAlphaA == u8Alpha && u8Alpha == roAlphaA && !(roAlphaA != u8Alpha) && !(u8Alpha != roAlphaA) && roAlphaA != u8Beta && u8Beta != roAlphaA;
        var relationalOk = roAlphaA < roBeta && !(roBeta < roAlphaA) && roAlphaA <= roBeta && roAlphaA <= roAlphaB && !(roBeta <= roAlphaA) && roBeta > roAlphaA && !(roAlphaA > roBeta) && roBeta >= roAlphaA && roAlphaA >= roAlphaB && !(roAlphaA >= roBeta);

        // Assert
        Assert.True(eqSelf);
        Assert.True(eqDistinct);
        Assert.False(eqDiff);
        Assert.True(cmpGreater > 0);
        Assert.Equal(0, cmpEqual);
        Assert.True(viewEqOk);
        Assert.True(spanEqOk);
        Assert.True(utf8StrEqOk);
        Assert.True(relationalOk);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(7)]
    public void TryFormat_UndersizedCharDestination_ReturnsFalseAndZeroCharsWritten(int destinationLength)
    {
        // Arrange
        var view = ReadOnlyUtf8StringView.FromUtf8Span("Привет🚀"u8);
        Span<char> destination = stackalloc char[8];

        // Act
        var formatted = view.TryFormat(destination[..destinationLength], out var charsWritten);

        // Assert
        Assert.False(formatted);
        Assert.Equal(0, charsWritten);
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatEmptyAndUnicodeViews()
    {
        // Arrange
        var sampleView = ReadOnlyUtf8StringView.FromUtf8Span("Привет🚀"u8);
        Span<char> charDst = stackalloc char[16];
        Span<byte> byteDst = stackalloc byte[32];

        // Act
        var emptyCharOk = ReadOnlyUtf8StringView.Empty.TryFormat(Span<char>.Empty, out var emptyCw);
        var exactCharOk = sampleView.TryFormat(charDst[..8], out var exactCw);
        var exactCharText = charDst[..exactCw].ToString();
        var directByteOk = sampleView.TryFormat(byteDst, out var bw);
        var directByteFail = sampleView.TryFormat(byteDst[..6], out var failedBw);
        var formattableStr = FormatViaFormattable(sampleView, null, null);
        var spanFormattableOk = TryFormatViaSpanFormattable(sampleView, charDst, out var spanCw, default, CultureInfo.InvariantCulture);
        var spanFormattableFail = TryFormatViaSpanFormattable(sampleView, charDst[..4], out _, default, null);
        var utf8FormattableOk = TryFormatViaUtf8SpanFormattable(sampleView, byteDst, out var spanBw, default, CultureInfo.InvariantCulture);
        var utf8FormattableFail = TryFormatViaUtf8SpanFormattable(sampleView, byteDst[..6], out _, default, null);
        var interpOk = System.Text.Unicode.Utf8.TryWrite(byteDst, $"[{sampleView}]", out var interpWritten);

        // Assert
        Assert.True(emptyCharOk);
        Assert.Equal(0, emptyCw);
        Assert.True(exactCharOk);
        Assert.Equal(8, exactCw);
        Assert.Equal("Привет🚀", exactCharText);
        Assert.True(directByteOk);
        Assert.Equal(16, bw);
        Assert.False(directByteFail);
        Assert.Equal(0, failedBw);
        Assert.Equal("Привет🚀", formattableStr);
        Assert.True(spanFormattableOk);
        Assert.Equal(8, spanCw);
        Assert.False(spanFormattableFail);
        Assert.True(utf8FormattableOk);
        Assert.Equal(16, spanBw);
        Assert.False(utf8FormattableFail);
        Assert.True(interpOk);
        Assert.True(byteDst[..interpWritten].SequenceEqual("[Привет🚀]"u8));
    }
}
