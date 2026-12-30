using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class ReadOnlyUtf16CStringTests
{
    private static readonly Rune[] ExpectedUnicodeRunes = [new('A'), new('Я'), new(0x1F680)];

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

    [Fact]
    public void SizeOf_MatchesNativePointerSize()
    {
        // Arrange & Act
        var size = sizeof(ReadOnlyUtf16CString);

        // Assert
        Assert.Equal(sizeof(nint), size);
    }

    [Fact]
    public void Default_HasNullAndEmptyState()
    {
        // Arrange & Act
        ReadOnlyUtf16CString cstr = default;

        // Assert
        Assert.True(cstr.IsNull);
        Assert.True(cstr.IsEmpty);
        Assert.Equal(0, (nint)cstr.Pointer);
        Assert.Empty(cstr.ToString());
        Assert.Equal(0, cstr.GetHashCode());
    }

    [Fact]
    public void Null_ReturnsNullAndEmptyInstance()
    {
        // Arrange & Act
        var cstr = ReadOnlyUtf16CString.Null;

        // Assert
        Assert.True(cstr.IsNull);
        Assert.True(cstr.IsEmpty);
        Assert.True(cstr.Pointer.IsNull);
        Assert.Empty(cstr.ToString());
    }

    [Fact]
    public void FromPointer_NullPointer_ReturnsNullAndEmptyInstance()
    {
        // Arrange
        char* rawNull = null;

        // Act
        var fromRaw = ReadOnlyUtf16CString.FromPointer(rawNull);
        var fromTyped = ReadOnlyUtf16CString.FromPointer(ReadOnlyPtr<char>.Null);

        // Assert
        Assert.True(fromRaw.IsNull);
        Assert.True(fromRaw.IsEmpty);
        Assert.True(fromTyped.IsNull);
        Assert.True(fromTyped.IsEmpty);
    }

    [Fact]
    public void FromPointer_NullTerminatorOnly_DistinguishesIsNullAndIsEmpty()
    {
        // Arrange
        var terminator = '\0';

        // Act
        var roCstr = ReadOnlyUtf16CString.FromPointer(&terminator);

        // Assert
        Assert.False(roCstr.IsNull);
        Assert.True(roCstr.IsEmpty);
        Assert.Equal(0, roCstr.AsReadOnlyView().Length);
        Assert.Empty(roCstr.ToString());
    }

    [Fact]
    public void FromPointer_BufferWithTrailingDataAfterTerminator_StopsAtFirstNull()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'a', 'b', '\0', 'X' };

        // Act
        var roCstr = ReadOnlyUtf16CString.FromPointer(buffer);

        // Assert
        Assert.False(roCstr.IsNull);
        Assert.False(roCstr.IsEmpty);
        Assert.Equal("ab", roCstr.ToString());
    }

    [Fact]
    public void Indexer_ValidOffsets_ReturnsReadOnlyCharReferenceIncludingTerminator()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'a', 'b', 'c', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var c0 = ro[0];
        var c1 = ro[1];
        var c2 = ro[2];
        var c3 = ro[3];

        // Assert
        Assert.Equal('a', c0);
        Assert.Equal('b', c1);
        Assert.Equal('c', c2);
        Assert.Equal('\0', c3);
    }

    [Fact]
    public void AsReadOnlySpan_NullAndNonNull_ReturnsCharactersBeforeTerminator()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'w', 'i', 'd', 'e', '\0', '!' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var nullSpan = ReadOnlyUtf16CString.Null.AsReadOnlySpan();
        var span = ro.AsReadOnlySpan();

        // Assert
        Assert.True(nullSpan.IsEmpty);
        Assert.True(span.SequenceEqual("wide"));
    }

    [Fact]
    public void AsReadOnlyView_NullAndNonNull_ReturnsReadOnlyStringView()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'v', 'i', 'e', 'w', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var nullView = ReadOnlyUtf16CString.Null.AsReadOnlyView();
        var view = ro.AsReadOnlyView();

        // Assert
        Assert.True(nullView.IsEmpty);
        Assert.Equal(4, view.Length);
        Assert.Equal("view", view.ToString());
    }

    [Fact]
    public void ToUtf8String_Null_ReturnsEmptyUtf8String()
    {
        // Arrange
        var ro = ReadOnlyUtf16CString.Null;

        // Act
        var utf8 = ro.ToUtf8String();

        // Assert
        Assert.Equal(Utf8String.Empty, utf8);
    }

    [Fact]
    public void ToUtf8String_UnicodeContent_EncodesMatchingUtf8String()
    {
        // Arrange
        const string sample = "SharpFFI 🚀 Мир";
        using var native = NativeUtf16CString.FromString(sample);
        var ro = native.AsCString();

        // Act
        var utf8 = ro.ToUtf8String();

        // Assert
        Assert.Equal(Utf8String.FromString(sample), utf8);
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("Hello, Мир! 🚀")]
    public void GetHashCode_AndViews_AreConsistentAcrossAllUtf16Representations(string text)
    {
        // Arrange
        using var native = NativeUtf16CString.FromString(text);
        using var scoped = Utf16ScopedCString.FromString(text, stackalloc char[64]);
        char* ptr = stackalloc char[text.Length + 1];
        text.AsSpan().CopyTo(new Span<char>(ptr, text.Length));
        ptr[text.Length] = '\0';
        var roCstr = ReadOnlyUtf16CString.FromPointer(ptr);
        var mutCstr = Utf16CString.FromPointer(ptr);

        // Act
        var roHash = roCstr.GetHashCode();
        var mutHash = mutCstr.GetHashCode();
        var roView = roCstr.AsReadOnlyView();
        var allViewsEqual =
            roView.Equals(native.AsReadOnlyView()) &&
            roView.Equals(scoped.AsReadOnlyView()) &&
            roView.Equals(mutCstr.AsReadOnlyView());

        // Assert
        Assert.Equal(native.GetHashCode(), roHash);
        Assert.Equal(native.GetHashCode(), mutHash);
        Assert.True(allViewsEqual);
    }

    [Fact]
    public void GetEnumerator_NullAndUnicode_DecodesExpectedRunes()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);
        var runes = new List<Rune>();

        // Act
        var nullHasItems = ReadOnlyUtf16CString.Null.GetEnumerator().MoveNext();
        foreach (var rune in ro)
        {
            runes.Add(rune);
        }

        // Assert
        Assert.False(nullHasItems);
        Assert.Equal(ExpectedUnicodeRunes, runes);
    }

    [Fact]
    public void EnumerateRunes_Unicode_DecodesBmpAndSurrogatePairs()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var runes = CollectRunes(ro.EnumerateRunes());

        // Assert
        Assert.Equal(ExpectedUnicodeRunes, runes);
    }

    [Fact]
    public void EnumerateChars_NullAndUnicode_YieldsUtf16CodeUnits()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(buffer);

        // Act
        var nullHasChars = ReadOnlyUtf16CString.Null.EnumerateChars().MoveNext();
        var chars = CollectChars(ro.EnumerateChars());

        // Assert
        Assert.False(nullHasChars);
        Assert.Equal("AЯ🚀", chars);
    }

    [Fact]
    public void Equals_NullSamePointerAndNullVsEmpty_CoversNullBranches()
    {
        // Arrange
        var zero = '\0';
        var nullRo = ReadOnlyUtf16CString.Null;
        var emptyRo = ReadOnlyUtf16CString.FromPointer(&zero);

        // Act
        var bothNull = nullRo.Equals(nullRo);
        var sameNonNull = emptyRo.Equals(emptyRo);
        var nullVsEmpty = nullRo.Equals(emptyRo);
        var emptyVsNull = emptyRo.Equals(nullRo);

        // Assert
        Assert.True(bothNull);
        Assert.True(sameNonNull);
        Assert.False(nullVsEmpty);
        Assert.False(emptyVsNull);
    }

    [Fact]
    public void Equals_FirstCharFastPath_HandlesEmptySingleCharPrefixAndMismatch()
    {
        // Arrange
        char* empty1 = stackalloc char[] { '\0' };
        char* empty2 = stackalloc char[] { '\0' };
        char* singleA1 = stackalloc char[] { 'a', '\0' };
        char* singleA2 = stackalloc char[] { 'a', '\0' };
        char* prefixAbX = stackalloc char[] { 'a', 'b', '\0', 'X' };
        char* prefixAbY = stackalloc char[] { 'a', 'b', '\0', 'Y' };
        char* highChar = stackalloc char[] { '\uFFFF', '\0' };

        var e1 = ReadOnlyUtf16CString.FromPointer(empty1);
        var e2 = ReadOnlyUtf16CString.FromPointer(empty2);
        var a1 = ReadOnlyUtf16CString.FromPointer(singleA1);
        var a2 = ReadOnlyUtf16CString.FromPointer(singleA2);
        var abX = ReadOnlyUtf16CString.FromPointer(prefixAbX);
        var abY = ReadOnlyUtf16CString.FromPointer(prefixAbY);
        var hi = ReadOnlyUtf16CString.FromPointer(highChar);

        // Act
        var distinctEmptyEqual = e1.Equals(e2);
        var emptyVsSingle = e1.Equals(a1);
        var singleEqual = a1.Equals(a2);
        var singleVsTwo = a1.Equals(abX);
        var samePrefixDifferentTail = abX.Equals(abY) && abX.GetHashCode() == abY.GetHashCode();
        var highVsLow = hi.Equals(a1);

        // Assert
        Assert.True(distinctEmptyEqual);
        Assert.False(emptyVsSingle);
        Assert.True(singleEqual);
        Assert.False(singleVsTwo);
        Assert.True(samePrefixDifferentTail);
        Assert.False(highVsLow);
    }

    [Fact]
    public void EqualsObject_ReadOnlyMutableNullAndUnrelatedType_CoversAllBranches()
    {
        // Arrange
        char* pAlpha1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pAlpha2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var ro1 = ReadOnlyUtf16CString.FromPointer(pAlpha1);
        var ro2 = ReadOnlyUtf16CString.FromPointer(pAlpha2);
        var roBeta = ReadOnlyUtf16CString.FromPointer(pBeta);
        var mut2 = Utf16CString.FromPointer(pAlpha2);
        var mutBeta = Utf16CString.FromPointer(pBeta);

        // Act
        var eqRo = ro1.Equals((object)ro2);
        var eqRoDiff = ro1.Equals((object)roBeta);
        var eqMut = ro1.Equals((object)mut2);
        var eqMutDiff = ro1.Equals((object)mutBeta);
        var eqNull = ro1.Equals((object?)null);
        var eqString = ro1.Equals("Alpha");

        // Assert
        Assert.True(eqRo);
        Assert.False(eqRoDiff);
        Assert.True(eqMut);
        Assert.False(eqMutDiff);
        Assert.False(eqNull);
        Assert.False(eqString);
    }

    [Fact]
    public void CompareTo_NullEmptySingleCharHighCharAndPrefix_CoversAllFastPathBranches()
    {
        // Arrange
        char* empty1 = stackalloc char[] { '\0' };
        char* empty2 = stackalloc char[] { '\0' };
        char* singleA1 = stackalloc char[] { 'a', '\0' };
        char* singleA2 = stackalloc char[] { 'a', '\0' };
        char* prefixAb = stackalloc char[] { 'a', 'b', '\0' };
        char* prefixAc = stackalloc char[] { 'a', 'c', '\0' };
        char* highChar = stackalloc char[] { '\uFFFF', '\0' };

        var nullRo = ReadOnlyUtf16CString.Null;
        var e1 = ReadOnlyUtf16CString.FromPointer(empty1);
        var e2 = ReadOnlyUtf16CString.FromPointer(empty2);
        var a1 = ReadOnlyUtf16CString.FromPointer(singleA1);
        var a2 = ReadOnlyUtf16CString.FromPointer(singleA2);
        var ab = ReadOnlyUtf16CString.FromPointer(prefixAb);
        var ac = ReadOnlyUtf16CString.FromPointer(prefixAc);
        var hi = ReadOnlyUtf16CString.FromPointer(highChar);

        // Act
        var nullVsNull = nullRo.CompareTo(nullRo);
        var nullVsEmpty = nullRo.CompareTo(e1);
        var emptyVsNull = e1.CompareTo(nullRo);
        var emptyVsEmpty = e1.CompareTo(e2);
        var emptyVsA = e1.CompareTo(a1);
        var aVsEmpty = a1.CompareTo(e1);
        var aVsA = a1.CompareTo(a2);
        var aVsAb = a1.CompareTo(ab);
        var abVsAc = ab.CompareTo(ac);
        var hiVsA = hi.CompareTo(a1);

        // Assert
        Assert.Equal(0, nullVsNull);
        Assert.Equal(-1, nullVsEmpty);
        Assert.Equal(1, emptyVsNull);
        Assert.Equal(0, emptyVsEmpty);
        Assert.True(emptyVsA < 0);
        Assert.True(aVsEmpty > 0);
        Assert.Equal(0, aVsA);
        Assert.True(aVsAb < 0);
        Assert.True(abVsAc < 0);
        Assert.True(hiVsA > 0);
    }

    [Theory]
    [InlineData(64, 0)]
    [InlineData(256, 0)]
    [InlineData(1024, 0)]
    [InlineData(1024, 1)]
    public void LongAlignedAndUnalignedStrings_EqualsAndCompareTo_PreserveExactSemantics(int length, int charOffset)
    {
        // Arrange
        var rawA = (char*)NativeMemory.AlignedAlloc((nuint)((length + charOffset + 4) * sizeof(char)), 64);
        var rawB = (char*)NativeMemory.AlignedAlloc((nuint)((length + charOffset + 4) * sizeof(char)), 64);
        bool equalMatch;
        bool tailMismatch;
        bool lengthMismatch;
        bool headMismatch;

        try
        {
            var pA = rawA + charOffset;
            var pB = rawB + charOffset;
            for (var i = 0; i < length; i++)
            {
                var ch = (char)('a' + (i % 26));
                pA[i] = ch;
                pB[i] = ch;
            }

            pA[length] = '\0';
            pB[length] = '\0';
            var sA = ReadOnlyUtf16CString.FromPointer(pA);
            var sB = ReadOnlyUtf16CString.FromPointer(pB);

            // Act
            equalMatch = sA.Equals(sB) && sA.CompareTo(sB) == 0;

            var savedLast = pB[length - 1];
            pB[length - 1] = '~';
            tailMismatch = !sA.Equals(sB) && sA.CompareTo(sB) < 0 && sB.CompareTo(sA) > 0;
            pB[length - 1] = savedLast;

            pA[length - 1] = '\0';
            lengthMismatch = !sA.Equals(sB) && sA.CompareTo(sB) < 0 && sB.CompareTo(sA) > 0;
            pA[length - 1] = savedLast;

            pB[0] = '~';
            headMismatch = !sA.Equals(sB) && sA.CompareTo(sB) < 0 && sB.CompareTo(sA) > 0;
        }
        finally
        {
            NativeMemory.AlignedFree(rawA);
            NativeMemory.AlignedFree(rawB);
        }

        // Assert
        Assert.True(equalMatch);
        Assert.True(tailMismatch);
        Assert.True(lengthMismatch);
        Assert.True(headMismatch);
    }

    [Fact]
    public void CompareToObject_NullAndReadOnlyUtf16CString_ReturnsExpectedOrder()
    {
        // Arrange
        char* pAlpha1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pAlpha2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var roAlpha1 = ReadOnlyUtf16CString.FromPointer(pAlpha1);
        var roAlpha2 = ReadOnlyUtf16CString.FromPointer(pAlpha2);
        var roBeta = ReadOnlyUtf16CString.FromPointer(pBeta);

        // Act
        var vsNull = roAlpha1.CompareTo((object?)null);
        var vsEqual = roAlpha1.CompareTo((object)roAlpha2);
        var vsGreater = roAlpha1.CompareTo((object)roBeta);
        var vsLesser = roBeta.CompareTo((object)roAlpha1);
        var nullInstanceVsAlpha = ReadOnlyUtf16CString.Null.CompareTo((object)roAlpha1);

        // Assert
        Assert.Equal(1, vsNull);
        Assert.Equal(0, vsEqual);
        Assert.True(vsGreater < 0);
        Assert.True(vsLesser > 0);
        Assert.True(nullInstanceVsAlpha < 0);
    }

    [Fact]
    public void CompareToObject_MutableCStringOrString_ThrowsArgumentException()
    {
        // Arrange
        char* pAlpha = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(pAlpha);
        object boxedMutable = Utf16CString.FromPointer(pAlpha);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = ro.CompareTo(boxedMutable));
        Assert.Throws<ArgumentException>(() => _ = ro.CompareTo("Alpha"));
    }

    [Fact]
    public void TryFormat_CharAndUtf8Destinations_FormatsWhenSufficientAndFailsWhenTooSmall()
    {
        // Arrange
        char* pUnicode = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(pUnicode);
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];

        // Act
        var charOk = ro.TryFormat(charBuf, out var charsWritten);
        var charTooSmall = ro.TryFormat(charBuf[..3], out var charsFailed);
        var utf8Ok = ro.TryFormat(byteBuf, out var bytesWritten);
        var utf8TooSmall = ro.TryFormat(byteBuf[..6], out var bytesFailed);

        // Assert
        Assert.True(charOk);
        Assert.Equal(4, charsWritten);
        Assert.True(charBuf[..charsWritten].SequenceEqual("AЯ🚀"));
        Assert.False(charTooSmall);
        Assert.Equal(0, charsFailed);
        Assert.True(utf8Ok);
        Assert.Equal(7, bytesWritten);
        Assert.True(byteBuf[..bytesWritten].SequenceEqual("AЯ🚀"u8));
        Assert.False(utf8TooSmall);
        Assert.Equal(0, bytesFailed);
    }

    [Fact]
    public void FormattableInterfaces_ExplicitImplementations_FormatUnicodeContent()
    {
        // Arrange
        char* pUnicode = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var ro = ReadOnlyUtf16CString.FromPointer(pUnicode);
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];

        // Act
        var formattedString = FormatViaFormattable(ro, "G", CultureInfo.InvariantCulture);
        var spanOk = TryFormatViaSpanFormattable(ro, charBuf, out var charsWritten);
        var utf8Ok = TryFormatViaUtf8SpanFormattable(ro, byteBuf, out var bytesWritten);

        // Assert
        Assert.Equal("AЯ🚀", formattedString);
        Assert.True(spanOk);
        Assert.Equal(4, charsWritten);
        Assert.True(utf8Ok);
        Assert.Equal(7, bytesWritten);
    }

    [Fact]
    public void Interpolation_Utf16AndUtf8Handlers_FormatsNullAndNonNullInstances()
    {
        // Arrange
        const string sample = "Привет 🚀 FFI";
        using var native = NativeUtf16CString.FromString(sample);
        var ro = native.AsCString();
        Span<byte> utf8Dest = stackalloc byte[64];

        // Act
        var utf16Interpolated = $"[{ro}]";
        var nullInterpolated = $"[{ReadOnlyUtf16CString.Null}]";
        var utf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Dest, $"[{ro}]", out var utf8Written);

        // Assert
        Assert.Equal($"[{sample}]", utf16Interpolated);
        Assert.Equal("[]", nullInterpolated);
        Assert.True(utf8Ok);
        Assert.Equal($"[{sample}]", Encoding.UTF8.GetString(utf8Dest[..utf8Written]));
    }

    [Fact]
    public void ComparisonAndEqualityOperators_SameType_CoverAllBranches()
    {
        // Arrange
        char* pAlpha1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pAlpha2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var roAlpha1 = ReadOnlyUtf16CString.FromPointer(pAlpha1);
        var roAlpha2 = ReadOnlyUtf16CString.FromPointer(pAlpha2);
        var roBeta = ReadOnlyUtf16CString.FromPointer(pBeta);
        var roNull = ReadOnlyUtf16CString.Null;

        // Act
        var genericCompareOk = CompareAllOperators(roAlpha1, roBeta, roAlpha2);
        var nullCompareOk = roNull == ReadOnlyUtf16CString.Null && !(roNull != ReadOnlyUtf16CString.Null) && roNull < roAlpha1;
        var nullNeqNonNull = roNull != roAlpha1 && roAlpha1 != roNull && !(roNull == roAlpha1) && !(roAlpha1 == roNull);

        // Assert
        Assert.True(genericCompareOk);
        Assert.True(nullCompareOk);
        Assert.True(nullNeqNonNull);
    }

    [Fact]
    public void EqualityOperators_ReadOnlySpanChar_RequireNonNullAndMatchingSequence()
    {
        // Arrange
        char* pAlpha = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        var roAlpha = ReadOnlyUtf16CString.FromPointer(pAlpha);
        var roNull = ReadOnlyUtf16CString.Null;
        var alphaSpan = "Alpha".AsSpan();
        var betaSpan = "Beta".AsSpan();

        // Act
        var leftEq = roAlpha == alphaSpan;
        var leftNeq = roAlpha != alphaSpan;
        var rightEq = alphaSpan == roAlpha;
        var rightNeq = alphaSpan != roAlpha;
        var mismatchNeq = roAlpha != betaSpan && betaSpan != roAlpha;
        var nullEqEmptySpan = roNull == ReadOnlySpan<char>.Empty;
        var emptySpanNeqNull = ReadOnlySpan<char>.Empty != roNull;

        // Assert
        Assert.True(leftEq);
        Assert.False(leftNeq);
        Assert.True(rightEq);
        Assert.False(rightNeq);
        Assert.True(mismatchNeq);
        Assert.False(nullEqEmptySpan);
        Assert.True(emptySpanNeqNull);
    }

    [Fact]
    public void EqualityOperators_ManagedString_MatchNullToNullAndContentToNonNull()
    {
        // Arrange
        char* pAlpha = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        var roAlpha = ReadOnlyUtf16CString.FromPointer(pAlpha);
        var roNull = ReadOnlyUtf16CString.Null;
        string? nullStr = null;

        // Act
        var matchLeft = roAlpha == "Alpha";
        var matchLeftNeq = roAlpha != "Alpha";
        var matchRight = "Alpha" == roAlpha;
        var matchRightNeq = "Alpha" != roAlpha;
        var diffNeq = roAlpha != "Beta" && "Beta" != roAlpha;
        var nullMatchesNull = roNull == nullStr && nullStr == roNull && !(roNull != nullStr) && !(nullStr != roNull);
        var nonNullVsNull = roAlpha == nullStr || nullStr == roAlpha;
        var nullVsEmptyStr = roNull == string.Empty;

        // Assert
        Assert.True(matchLeft);
        Assert.False(matchLeftNeq);
        Assert.True(matchRight);
        Assert.False(matchRightNeq);
        Assert.True(diffNeq);
        Assert.True(nullMatchesNull);
        Assert.False(nonNullVsNull);
        Assert.False(nullVsEmptyStr);
    }
}
