using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class ReadOnlyUtf16StringViewTests
{
    private static readonly int[] InsufficientUtf8Lengths = [0, 4, 7, 8, 12, 15];

    private static List<Rune> CollectRunes(Utf16RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list;
    }

    private static string CollectChars(Utf16CharEnumerator enumerator)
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
    public void Empty_AndDefault_HaveZeroLengthAndEmptyString()
    {
        // Arrange & Act
        ReadOnlyUtf16StringView defaultView = default;
        var emptyView = ReadOnlyUtf16StringView.Empty;

        // Assert
        Assert.True(defaultView.IsEmpty);
        Assert.Equal(0, defaultView.Length);
        Assert.Empty(defaultView.ToString());
        Assert.True(emptyView.IsEmpty);
        Assert.Equal(0, emptyView.Length);
        Assert.Empty(emptyView.ToString());
    }

    [Fact]
    public void FromString_NullAndNonNull_CreatesEmptyOrWrapsCharacters()
    {
        // Arrange
        string? nullInput = null;

        // Act
        var fromNull = ReadOnlyUtf16StringView.FromString(nullInput);
        var fromText = ReadOnlyUtf16StringView.FromString("SharpFFI");

        // Assert
        Assert.True(fromNull.IsEmpty);
        Assert.Equal(8, fromText.Length);
        Assert.Equal("SharpFFI", fromText.ToString());
    }

    [Fact]
    public void FromUtf16Span_AndFromPointerLength_PreserveEmbeddedNullCharacters()
    {
        // Arrange
        char* ptr = stackalloc char[] { 'a', '\0', 'b', '\0' };
        var roSpan = new ReadOnlySpan<char>(ptr, 3);

        // Act
        var fromSpan = ReadOnlyUtf16StringView.FromUtf16Span(roSpan);
        var fromPtrLen = ReadOnlyUtf16StringView.FromPointerLength(ptr, 3);
        var fromUntypedPtrLen = ReadOnlyUtf16StringView.FromPointerLength(ReadOnlyPtr.FromPointer(ptr).Cast<char>(), 4);

        // Assert
        Assert.Equal(3, fromSpan.Length);
        Assert.Equal('\0', fromSpan[1]);
        Assert.Equal(3, fromPtrLen.Length);
        Assert.Equal('\0', fromPtrLen[1]);
        Assert.Equal(4, fromUntypedPtrLen.Length);
        Assert.Equal('\0', fromUntypedPtrLen[3]);
    }

    [Fact]
    public void FromPointer_AndFromUtf16CString_ScanUpToFirstNullTerminatorAndHandleNull()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'h', 'e', 'l', 'l', 'o', '\0', 'X' };
        var mutCstr = Utf16CString.FromPointer(buffer);
        var roCstr = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var fromRawNull = ReadOnlyUtf16StringView.FromPointer((char*)null);
        var fromTypedNull = ReadOnlyUtf16StringView.FromPointer(ReadOnlyPtr<char>.Null);
        var fromNullCstr = ReadOnlyUtf16StringView.FromUtf16CString(ReadOnlyUtf16CString.Null);
        var fromPtr = ReadOnlyUtf16StringView.FromPointer(buffer);
        var fromRoCstr = ReadOnlyUtf16StringView.FromUtf16CString(roCstr);
        var fromMutCstr = ReadOnlyUtf16StringView.FromUtf16CString(mutCstr);

        // Assert
        Assert.True(fromRawNull.IsEmpty);
        Assert.True(fromTypedNull.IsEmpty);
        Assert.True(fromNullCstr.IsEmpty);
        Assert.Equal("hello", fromPtr.ToString());
        Assert.Equal("hello", fromRoCstr.ToString());
        Assert.Equal("hello", fromMutCstr.ToString());
    }

    [Fact]
    public void IsAscii_EmptyAsciiCyrillicAndEmoji_ReturnsExpected()
    {
        // Arrange
        var emptyView = ReadOnlyUtf16StringView.Empty;
        var asciiView = ReadOnlyUtf16StringView.FromUtf16Span("Hello_123!");
        var cyrillicView = ReadOnlyUtf16StringView.FromUtf16Span("Привет");
        var emojiView = ReadOnlyUtf16StringView.FromUtf16Span("🚀");

        // Act
        var emptyAscii = emptyView.IsAscii;
        var asciiOk = asciiView.IsAscii;
        var cyrillicOk = cyrillicView.IsAscii;
        var emojiOk = emojiView.IsAscii;

        // Assert
        Assert.True(emptyAscii);
        Assert.True(asciiOk);
        Assert.False(cyrillicOk);
        Assert.False(emojiOk);
    }

    [Fact]
    public void IsValidUtf16_WellFormedAndBrokenSurrogateSequences_DetectsAllInvalidCases()
    {
        // Arrange
        var validEmojiBurst = new string('a', 40) + "🚀🚀🚀🚀🚀x🚀yz🎯!" + new string('b', 40) + "🎉";
        var longPrefix = new string('x', 76);

        // Act
        var emptyValid = ReadOnlyUtf16StringView.Empty.IsValidUtf16;
        var burstValid = ReadOnlyUtf16StringView.FromString(validEmojiBurst).IsValidUtf16;
        var trailingHighValid = ReadOnlyUtf16StringView.FromUtf16Span((validEmojiBurst + "\uD83D").AsSpan()).IsValidUtf16;
        var loneLowAfterPairValid = ReadOnlyUtf16StringView.FromUtf16Span("🚀🚀\uDE80abc".AsSpan()).IsValidUtf16;
        var loneHighAfterPairValid = ReadOnlyUtf16StringView.FromUtf16Span("🚀🚀\uD83Dabc".AsSpan()).IsValidUtf16;
        var simdLoneHighValid = ReadOnlyUtf16StringView.FromUtf16Span((longPrefix + "\uD83D").AsSpan()).IsValidUtf16;

        // Assert
        Assert.True(emptyValid);
        Assert.True(burstValid);
        Assert.False(trailingHighValid);
        Assert.False(loneLowAfterPairValid);
        Assert.False(loneHighAfterPairValid);
        Assert.False(simdLoneHighValid);
    }

    [Fact]
    public void Indexers_AndSlice_ReturnExpectedCharactersAndSubViews()
    {
        // Arrange
        var view = ReadOnlyUtf16StringView.FromString("hello");

        // Act
        var first = view[0];
        var last = view[^1];
        var rangeSlice = view[1..3];
        var tailSlice = view.Slice(1);
        var midSlice = view.Slice(1, 2);
        var endEmptySlice = view.Slice(5, 0);

        // Assert
        Assert.Equal('h', first);
        Assert.Equal('o', last);
        Assert.Equal("el", rangeSlice.ToString());
        Assert.Equal(4, tailSlice.Length);
        Assert.Equal("el", midSlice.ToString());
        Assert.True(endEmptySlice.IsEmpty);
    }

    [Fact]
    public void Slice_InvalidBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        char[] array = ['h', 'e', 'l', 'l', 'o'];

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf16StringView.FromUtf16Span(array).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf16StringView.FromUtf16Span(array).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyUtf16StringView.FromUtf16Span(array).Slice(2, 4));
    }

    [Fact]
    public void CopyTo_AndTryCopyTo_SpanAndViewDestinations_CopyOrReturnFalseWhenTooSmall()
    {
        // Arrange
        char[] source = ['a', 'b', 'c'];
        var roSrc = ReadOnlyUtf16StringView.FromUtf16Span(source);
        var dstEqualView = new char[3];
        var dstEqualSpan = new char[3];
        var dstSmaller = new char[2];

        // Act
        var tryEqualOk = roSrc.TryCopyTo(Utf16StringView.FromUtf16Span(dstEqualView));
        roSrc.CopyTo(dstEqualSpan);
        var tryDefaultOk = roSrc.TryCopyTo(default);
        var trySmallerViewOk = roSrc.TryCopyTo(Utf16StringView.FromUtf16Span(dstSmaller));
        var trySmallerSpanOk = roSrc.TryCopyTo(dstSmaller);

        // Assert
        Assert.True(tryEqualOk);
        Assert.Equal(source, dstEqualView);
        Assert.Equal(source, dstEqualSpan);
        Assert.False(tryDefaultOk);
        Assert.False(trySmallerViewOk);
        Assert.False(trySmallerSpanOk);
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        char[] source = ['a', 'b', 'c'];
        char[] smaller = new char[2];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf16StringView.FromUtf16Span(source).CopyTo(Utf16StringView.FromUtf16Span(smaller)));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf16StringView.FromUtf16Span(source).CopyTo(smaller));
    }

    [Fact]
    public void ToArray_AllocatesIndependentCharacterArray()
    {
        // Arrange
        char[] original = ['a', 'b', 'c'];
        var roView = ReadOnlyUtf16StringView.FromUtf16Span(original);

        // Act
        var copy = roView.ToArray();
        copy[0] = 'z';

        // Assert
        Assert.Equal('a', roView[0]);
        Assert.Equal('z', copy[0]);
    }

    [Fact]
    public void GetPinnableReference_FixedStatement_PinsBufferOrReturnsNullPointerForEmpty()
    {
        // Arrange
        Span<char> buffer = ['H', 'i'];
        ReadOnlyUtf16StringView roView = buffer;
        nint expectedPtr;
        fixed (char* pBuf = buffer)
        {
            expectedPtr = (nint)pBuf;
        }

        // Act
        nint pinnedPtr;
        char firstChar;
        bool emptyIsNull;
        fixed (char* pRo = roView)
        fixed (char* pEmpty = ReadOnlyUtf16StringView.Empty)
        {
            pinnedPtr = (nint)pRo;
            firstChar = pRo[0];
            emptyIsNull = pEmpty is null;
        }

        // Assert
        Assert.Equal(expectedPtr, pinnedPtr);
        Assert.Equal('H', firstChar);
        Assert.True(emptyIsNull);
    }

    [Fact]
    public void StaticNullTerminatedAndHashHelpers_DelegateConsistentlyWithUtf16StringView()
    {
        // Arrange
        using var native = NativeUtf16CString.FromString("fixed_utf16");

        // Act
        var nullLen = ReadOnlyUtf16StringView.GetNullTerminatedLength(ReadOnlyPtr<char>.Null);
        var nullHash = ReadOnlyUtf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr<char>.Null);
        var ptrLen = ReadOnlyUtf16StringView.GetNullTerminatedLength(native.Pointer);
        var spanLen = ReadOnlyUtf16StringView.GetNullTerminatedLength("abc\0xyz".AsSpan());
        var spanHash = ReadOnlyUtf16StringView.GetHashCode("fixed_utf16".AsSpan());
        var ptrHash = ReadOnlyUtf16StringView.GetNullTerminatedHashCode(native.Pointer);

        // Assert
        Assert.Equal(0, nullLen);
        Assert.Equal(0, nullHash);
        Assert.Equal(11, ptrLen);
        Assert.Equal(3, spanLen);
        Assert.Equal(Utf16StringView.GetHashCode("fixed_utf16".AsSpan()), spanHash);
        Assert.Equal(spanHash, ptrHash);
    }

    [Fact]
    public void ToUtf8String_AndEnumerators_HandleUnicodeAndSurrogatePairs()
    {
        // Arrange
        const string sample = "AПривет€😀🚀";
        var roView = ReadOnlyUtf16StringView.FromString(sample);
        var foreachRunes = new List<Rune>();

        // Act
        var utf8 = roView.ToUtf8String();
        foreach (var rune in roView)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(roView.EnumerateRunes());
        var enumeratedChars = CollectChars(roView.EnumerateChars());

        // Assert
        Assert.Equal(Utf8String.FromString(sample), utf8);
        Assert.Equal(sample.EnumerateRunes().ToArray(), foreachRunes);
        Assert.Equal(sample.EnumerateRunes().ToArray(), enumeratedRunes);
        Assert.Equal(sample, enumeratedChars);
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatInUtf16AndUtf8()
    {
        // Arrange
        const string sample = "Привет🚀";
        var roView = ReadOnlyUtf16StringView.FromString(sample);
        Span<char> charDst = stackalloc char[32];
        Span<byte> utf8Dst = stackalloc byte[32];

        // Act
        var emptyUtf8Ok = ReadOnlyUtf16StringView.Empty.TryFormat(Span<byte>.Empty, out var emptyWritten);
        var charOk = roView.TryFormat(charDst, out var cw);
        var charFail = roView.TryFormat(charDst[..4], out var cwFail);
        var allUtf8FailuresZero = true;
        foreach (var tooSmall in InsufficientUtf8Lengths)
        {
            if (roView.TryFormat(utf8Dst[..tooSmall], out var failedBytes) || failedBytes != 0)
            {
                allUtf8FailuresZero = false;
            }
        }

        var utf8ExactOk = roView.TryFormat(utf8Dst[..16], out var utf8ExactWritten);
        var formattableStr = FormatViaFormattable(roView, null, null);
        var spanFormattableOk = TryFormatViaSpanFormattable(roView, charDst, out var scw, default, CultureInfo.InvariantCulture);
        var spanFormattableFail = TryFormatViaSpanFormattable(roView, charDst[..4], out var scwFail, default, null);
        var utf8FormattableOk = TryFormatViaUtf8SpanFormattable(roView, utf8Dst, out var sbw, default, CultureInfo.InvariantCulture);
        var utf8FormattableFail = TryFormatViaUtf8SpanFormattable(roView, utf8Dst[..6], out var sbwFail, default, null);
        var utf16Interp = $"[{roView}][{ReadOnlyUtf16StringView.Empty}]";
        var utf8InterpOk = System.Text.Unicode.Utf8.TryWrite(utf8Dst, $"[{roView}]", out var interpWritten);

        // Assert
        Assert.True(emptyUtf8Ok);
        Assert.Equal(0, emptyWritten);
        Assert.True(charOk);
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(charFail);
        Assert.Equal(0, cwFail);
        Assert.True(allUtf8FailuresZero);
        Assert.True(utf8ExactOk);
        Assert.Equal(16, utf8ExactWritten);
        Assert.Equal(sample, formattableStr);
        Assert.True(spanFormattableOk);
        Assert.Equal(sample.Length, scw);
        Assert.False(spanFormattableFail);
        Assert.Equal(0, scwFail);
        Assert.True(utf8FormattableOk);
        Assert.Equal(16, sbw);
        Assert.False(utf8FormattableFail);
        Assert.Equal(0, sbwFail);
        Assert.Equal($"[{sample}][]", utf16Interp);
        Assert.True(utf8InterpOk);
        Assert.Equal($"[{sample}]", Encoding.UTF8.GetString(utf8Dst[..interpWritten]));
    }

    [Fact]
    public void ImplicitConversions_ReadOnlySpanMutableSpanAndNullableString_RoundtripWithoutCopy()
    {
        // Arrange
        Span<char> mutSpan = "alpha".ToCharArray();
        ReadOnlySpan<char> roSpan = "alpha".AsSpan();
        string? nullStr = null;

        // Act
        ReadOnlyUtf16StringView fromMutSpan = mutSpan;
        ReadOnlyUtf16StringView fromRoSpan = roSpan;
        ReadOnlyUtf16StringView fromString = "beta";
        ReadOnlyUtf16StringView fromNullString = nullStr;
        ReadOnlySpan<char> roundtripSpan = fromRoSpan;

        // Assert
        Assert.Equal("alpha", fromMutSpan.ToString());
        Assert.Equal("alpha", fromRoSpan.ToString());
        Assert.Equal("beta", fromString.ToString());
        Assert.True(fromNullString.IsEmpty);
        Assert.Equal(5, roundtripSpan.Length);
    }

    [Fact]
    public void Equals_AndCompareTo_SameSpanDistinctContentAndAllowsRefStruct_ReturnExpected()
    {
        // Arrange
        ReadOnlyUtf16StringView alphaA = "alpha".AsSpan();
        ReadOnlyUtf16StringView alphaB = "alpha".ToCharArray();
        ReadOnlyUtf16StringView beta = "beta";

        // Act
        var selfEq = alphaA.Equals(alphaA);
        var distinctEq = alphaA.Equals(alphaB);
        var diffEq = alphaA.Equals(beta);
        var genericEq = GenericEquals(alphaA, alphaB);
        var genericCmp = GenericCompare(beta, alphaA);

        // Assert
        Assert.True(selfEq);
        Assert.True(distinctEq);
        Assert.False(diffEq);
        Assert.True(genericEq);
        Assert.True(genericCmp > 0);
    }

    [Fact]
    public void EqualityOperators_ReadOnlyViewsSpansAndManagedString_ReturnExpected()
    {
        // Arrange
        ReadOnlySpan<char> roSpan = "alpha".AsSpan();
        ReadOnlyUtf16StringView roFromRoSpan = roSpan;
        ReadOnlyUtf16StringView roFromMutSpan = "alpha".ToCharArray();
        ReadOnlyUtf16StringView roBeta = "beta";
        string? nullStr = null;

        // Act
        var viewAndSpanOps =
            (roFromRoSpan == roFromMutSpan) &&
            !(roFromRoSpan != roFromMutSpan) &&
            (roFromRoSpan != roBeta) &&
            !(roFromRoSpan == roBeta) &&
            (roFromRoSpan == roSpan) &&
            (roFromMutSpan == "alpha".AsSpan()) &&
            !(roFromMutSpan != "alpha".AsSpan()) &&
            ("alpha".AsSpan() == roFromMutSpan) &&
            !("alpha".AsSpan() != roFromMutSpan) &&
            (roFromMutSpan != "beta".AsSpan()) &&
            ("beta".AsSpan() != roFromMutSpan);

        var stringOps =
            (roFromMutSpan == "alpha") &&
            !(roFromMutSpan != "alpha") &&
            ("alpha" == roFromMutSpan) &&
            !("alpha" != roFromMutSpan) &&
            (roFromMutSpan != "beta") &&
            ("beta" != roFromMutSpan) &&
            !(roFromMutSpan == nullStr) &&
            (roFromMutSpan != nullStr) &&
            !(nullStr == roFromMutSpan) &&
            (nullStr != roFromMutSpan) &&
            !(ReadOnlyUtf16StringView.Empty == nullStr) &&
            (ReadOnlyUtf16StringView.Empty == string.Empty);

        // Assert
        Assert.True(viewAndSpanOps);
        Assert.True(stringOps);
    }

    [Fact]
    public void ComparisonOperators_RelationalOrdering_ReturnsExpected()
    {
        // Arrange
        ReadOnlyUtf16StringView alphaA = "alpha".AsSpan();
        ReadOnlyUtf16StringView alphaB = "alpha".ToCharArray();
        ReadOnlyUtf16StringView beta = "beta";

        // Act
        var less = (alphaA < beta) && !(beta < alphaA);
        var lessOrEqual = (alphaA <= beta) && (alphaA <= alphaB) && !(beta <= alphaA);
        var greater = (beta > alphaA) && !(alphaA > beta);
        var greaterOrEqual = (beta >= alphaA) && (alphaA >= alphaB) && !(alphaA >= beta);

        // Assert
        Assert.True(less);
        Assert.True(lessOrEqual);
        Assert.True(greater);
        Assert.True(greaterOrEqual);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupportedException()
    {
        // Arrange
        object? nullTarget = null;

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => _ = ReadOnlyUtf16StringView.Empty.Equals(nullTarget));
        Assert.Throws<NotSupportedException>(static () => _ = ReadOnlyUtf16StringView.Empty.GetHashCode());
    }
}
