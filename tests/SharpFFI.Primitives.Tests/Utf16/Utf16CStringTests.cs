using System.Globalization;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class Utf16CStringTests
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

    private static bool CrossEqualityOperators<TLeft, TRight>(TLeft left, TRight equalRight, TRight differentRight)
        where TLeft : IEqualityOperators<TLeft, TRight, bool> =>
        left == equalRight &&
        !(left != equalRight) &&
        left != differentRight &&
        !(left == differentRight);

    [Fact]
    public void SizeOf_MatchesNativePointerSize()
    {
        // Arrange & Act
        var size = sizeof(Utf16CString);

        // Assert
        Assert.Equal(sizeof(nint), size);
    }

    [Fact]
    public void Default_HasNullAndEmptyState()
    {
        // Arrange & Act
        Utf16CString cstr = default;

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
        var cstr = Utf16CString.Null;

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
        var fromRaw = Utf16CString.FromPointer(rawNull);
        var fromTyped = Utf16CString.FromPointer(Ptr<char>.Null);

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
        var cstr = Utf16CString.FromPointer(&terminator);

        // Assert
        Assert.False(cstr.IsNull);
        Assert.True(cstr.IsEmpty);
        Assert.Equal(0, cstr.AsReadOnlyView().Length);
        Assert.Empty(cstr.ToString());
    }

    [Fact]
    public void FromPointer_BufferWithTrailingDataAfterTerminator_StopsAtFirstNull()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'W', 'i', 'd', 'e', '\0', 'X', 'Y' };

        // Act
        var cstr = Utf16CString.FromPointer(buffer);

        // Assert
        Assert.False(cstr.IsNull);
        Assert.False(cstr.IsEmpty);
        Assert.Equal("Wide", cstr.ToString());
    }

    [Fact]
    public void Indexer_MutateCharacter_ModifiesUnderlyingMemory()
    {
        // Arrange
        char* buffer = stackalloc char[] { 't', 'e', 's', 't', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        cstr[1] = 'o';

        // Assert
        Assert.Equal('t', cstr[0]);
        Assert.Equal('o', cstr[1]);
        Assert.Equal("tost", cstr.ToString());
    }

    [Fact]
    public void Indexer_WriteEarlyNullTerminator_TruncatesStringLength()
    {
        // Arrange
        char* buffer = stackalloc char[] { 't', 'o', 's', 't', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        cstr[2] = '\0';

        // Assert
        Assert.Equal(2, cstr.AsView().Length);
        Assert.Equal("to", cstr.ToString());
        Assert.Equal('\0', buffer[2]);
    }

    [Fact]
    public void AsSpan_NullAndNonNull_ReturnsMutablePayloadSpan()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'x', 'y', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var nullSpan = Utf16CString.Null.AsSpan();
        var span = cstr.AsSpan();
        span[0] = 'X';

        // Assert
        Assert.True(nullSpan.IsEmpty);
        Assert.Equal(2, span.Length);
        Assert.Equal("Xy", cstr.ToString());
    }

    [Fact]
    public void AsReadOnlySpan_NullAndNonNull_ReturnsCharactersBeforeTerminator()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'a', 'b', 'c', '\0', 'z' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var nullSpan = Utf16CString.Null.AsReadOnlySpan();
        var span = cstr.AsReadOnlySpan();

        // Assert
        Assert.True(nullSpan.IsEmpty);
        Assert.True(span.SequenceEqual("abc"));
    }

    [Fact]
    public void AsView_NullAndNonNull_ReturnsMutableStringView()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'h', 'i', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var nullView = Utf16CString.Null.AsView();
        var view = cstr.AsView();
        view[1] = 'o';

        // Assert
        Assert.True(nullView.IsEmpty);
        Assert.Equal(2, view.Length);
        Assert.Equal("ho", cstr.ToString());
    }

    [Fact]
    public void AsReadOnlyView_NullAndNonNull_ReturnsReadOnlyStringView()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'o', 'k', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var nullView = Utf16CString.Null.AsReadOnlyView();
        var view = cstr.AsReadOnlyView();

        // Assert
        Assert.True(nullView.IsEmpty);
        Assert.Equal(2, view.Length);
        Assert.Equal("ok", view.ToString());
    }

    [Fact]
    public void ToUtf8String_Null_ReturnsEmptyUtf8String()
    {
        // Arrange
        var cstr = Utf16CString.Null;

        // Act
        var utf8 = cstr.ToUtf8String();

        // Assert
        Assert.Equal(Utf8String.Empty, utf8);
    }

    [Fact]
    public void ToUtf8String_UnicodeContent_EncodesMatchingUtf8String()
    {
        // Arrange
        const string sample = "SharpFFI 🚀 Мир";
        char* buffer = stackalloc char[sample.Length + 1];
        sample.AsSpan().CopyTo(new Span<char>(buffer, sample.Length));
        buffer[sample.Length] = '\0';
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var actual = cstr.ToUtf8String();

        // Assert
        Assert.Equal(Utf8String.FromString(sample), actual);
    }

    [Fact]
    public void GetHashCode_DistinctBuffersSamePrefix_MatchesNativeAndReadOnlyRepresentations()
    {
        // Arrange
        char* bufA = stackalloc char[] { 'a', 'b', '\0', 'X' };
        char* bufB = stackalloc char[] { 'a', 'b', '\0', 'Y' };
        var cstrA = Utf16CString.FromPointer(bufA);
        var cstrB = Utf16CString.FromPointer(bufB);
        using var native = NativeUtf16CString.FromString("ab");

        // Act
        var hashA = cstrA.GetHashCode();
        var hashB = cstrB.GetHashCode();
        var roHash = ((ReadOnlyUtf16CString)cstrA).GetHashCode();

        // Assert
        Assert.Equal(hashA, hashB);
        Assert.Equal(native.GetHashCode(), hashA);
        Assert.Equal(roHash, hashA);
    }

    [Fact]
    public void GetEnumerator_NullAndUnicode_DecodesExpectedRunes()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);
        var runes = new List<Rune>();

        // Act
        var nullHasItems = Utf16CString.Null.GetEnumerator().MoveNext();
        foreach (var rune in cstr)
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
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var runes = CollectRunes(cstr.EnumerateRunes());

        // Assert
        Assert.Equal(ExpectedUnicodeRunes, runes);
    }

    [Fact]
    public void EnumerateChars_NullAndUnicode_YieldsUtf16CodeUnits()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var nullHasChars = Utf16CString.Null.EnumerateChars().MoveNext();
        var chars = CollectChars(cstr.EnumerateChars());

        // Assert
        Assert.False(nullHasChars);
        Assert.Equal("AЯ🚀", chars);
    }

    [Fact]
    public void Equals_NullVsNonNullEmpty_ReturnsFalse()
    {
        // Arrange
        var zero = '\0';
        var nullCstr = Utf16CString.Null;
        var emptyCstr = Utf16CString.FromPointer(&zero);

        // Act
        var nullEqualsEmpty = nullCstr.Equals(emptyCstr);
        var emptyEqualsNull = emptyCstr.Equals(nullCstr);
        var viewsEqual = nullCstr.AsReadOnlyView().Equals(emptyCstr.AsReadOnlyView());

        // Assert
        Assert.False(nullEqualsEmpty);
        Assert.False(emptyEqualsNull);
        Assert.True(viewsEqual);
    }

    [Fact]
    public void Equals_SamePointerDistinctEqualAndDifferentContent_ReturnsExpected()
    {
        // Arrange
        char* buf1 = stackalloc char[] { 'h', 'e', 'l', 'l', 'o', '\0' };
        char* buf2 = stackalloc char[] { 'h', 'e', 'l', 'l', 'o', '\0' };
        char* bufDiff = stackalloc char[] { 'w', 'o', 'r', 'l', 'd', '\0' };
        var cstr1 = Utf16CString.FromPointer(buf1);
        var cstr2 = Utf16CString.FromPointer(buf2);
        var cstrDiff = Utf16CString.FromPointer(bufDiff);
        var cstrNull = Utf16CString.Null;

        // Act
        var samePtr = cstr1.Equals(cstr1);
        var bothNull = cstrNull.Equals(cstrNull);
        var distinctSame = cstr1.Equals(cstr2);
        var distinctDiff = cstr1.Equals(cstrDiff);

        // Assert
        Assert.True(samePtr);
        Assert.True(bothNull);
        Assert.True(distinctSame);
        Assert.False(distinctDiff);
    }

    [Fact]
    public void Equals_ReadOnlyUtf16CString_ComparesCharacterContent()
    {
        // Arrange
        char* bufMut = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* bufRoSame = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* bufRoDiff = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var mut = Utf16CString.FromPointer(bufMut);
        var roSame = ReadOnlyUtf16CString.FromPointer(bufRoSame);
        var roDiff = ReadOnlyUtf16CString.FromPointer(bufRoDiff);

        // Act
        var equalsSame = mut.Equals(roSame);
        var equalsDiff = mut.Equals(roDiff);

        // Assert
        Assert.True(equalsSame);
        Assert.False(equalsDiff);
    }

    [Fact]
    public void EqualsObject_MutableReadOnlyNullAndUnrelatedType_CoversAllBranches()
    {
        // Arrange
        char* buf1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* buf2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* bufBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var mut1 = Utf16CString.FromPointer(buf1);
        var mut2 = Utf16CString.FromPointer(buf2);
        var mutBeta = Utf16CString.FromPointer(bufBeta);
        var ro2 = ReadOnlyUtf16CString.FromPointer(buf2);
        var roBeta = ReadOnlyUtf16CString.FromPointer(bufBeta);

        // Act
        var eqMut = mut1.Equals((object)mut2);
        var eqMutDiff = mut1.Equals((object)mutBeta);
        var eqRo = mut1.Equals((object)ro2);
        var eqRoDiff = mut1.Equals((object)roBeta);
        var eqNull = mut1.Equals((object?)null);
        var eqString = mut1.Equals("Alpha");

        // Assert
        Assert.True(eqMut);
        Assert.False(eqMutDiff);
        Assert.True(eqRo);
        Assert.False(eqRoDiff);
        Assert.False(eqNull);
        Assert.False(eqString);
    }

    [Fact]
    public void LongAlignedStrings_EqualsAndCompareTo_MatchExpectedSemantics()
    {
        // Arrange
        const int length = 1024;
        var pA = (char*)NativeMemory.AlignedAlloc((length + 1) * sizeof(char), 64);
        var pB = (char*)NativeMemory.AlignedAlloc((length + 1) * sizeof(char), 64);
        bool initiallyEqual;
        int initialCompare;
        bool afterMutationEqual;
        bool lessAfterMutation;
        bool greaterAfterMutation;

        try
        {
            for (var i = 0; i < length; i++)
            {
                var ch = (char)('a' + (i % 26));
                pA[i] = ch;
                pB[i] = ch;
            }

            pA[length] = '\0';
            pB[length] = '\0';
            var sA = Utf16CString.FromPointer(pA);
            var sB = Utf16CString.FromPointer(pB);

            // Act
            initiallyEqual = sA.Equals(sB);
            initialCompare = sA.CompareTo(sB);
            pB[length - 1] = '~';
            afterMutationEqual = sA.Equals(sB);
            lessAfterMutation = sA < sB;
            greaterAfterMutation = sB > sA;
        }
        finally
        {
            NativeMemory.AlignedFree(pA);
            NativeMemory.AlignedFree(pB);
        }

        // Assert
        Assert.True(initiallyEqual);
        Assert.Equal(0, initialCompare);
        Assert.False(afterMutationEqual);
        Assert.True(lessAfterMutation);
        Assert.True(greaterAfterMutation);
    }

    [Fact]
    public void CompareTo_NullEmptyAndNonEmpty_OrdersNullBeforeEmptyBeforeText()
    {
        // Arrange
        char* pEmpty = stackalloc char[] { '\0' };
        char* pAlpha = stackalloc char[] { 'a', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'b', 'e', 't', 'a', '\0' };
        var cNull = Utf16CString.Null;
        var cEmpty = Utf16CString.FromPointer(pEmpty);
        var cAlpha = Utf16CString.FromPointer(pAlpha);
        var cBeta = Utf16CString.FromPointer(pBeta);

        // Act
        var nullVsEmpty = cNull.CompareTo(cEmpty);
        var emptyVsAlpha = cEmpty.CompareTo(cAlpha);
        var alphaVsBeta = cAlpha.CompareTo(cBeta);
        var betaVsAlpha = cBeta.CompareTo(cAlpha);
        var alphaVsReadOnlyBeta = cAlpha.CompareTo((ReadOnlyUtf16CString)cBeta);
        var alphaVsReadOnlyAlpha = cAlpha.CompareTo((ReadOnlyUtf16CString)cAlpha);

        // Assert
        Assert.True(nullVsEmpty < 0);
        Assert.True(emptyVsAlpha < 0);
        Assert.True(alphaVsBeta < 0);
        Assert.True(betaVsAlpha > 0);
        Assert.True(alphaVsReadOnlyBeta < 0);
        Assert.Equal(0, alphaVsReadOnlyAlpha);
    }

    [Fact]
    public void CompareToObject_NullAndUtf16CString_ReturnsExpectedOrder()
    {
        // Arrange
        char* pAlpha1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pAlpha2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var alpha1 = Utf16CString.FromPointer(pAlpha1);
        var alpha2 = Utf16CString.FromPointer(pAlpha2);
        var beta = Utf16CString.FromPointer(pBeta);

        // Act
        var vsNull = alpha1.CompareTo((object?)null);
        var vsEqual = alpha1.CompareTo((object)alpha2);
        var vsGreater = alpha1.CompareTo((object)beta);
        var vsLesser = beta.CompareTo((object)alpha1);
        var nullInstanceVsAlpha = Utf16CString.Null.CompareTo((object)alpha1);

        // Assert
        Assert.Equal(1, vsNull);
        Assert.Equal(0, vsEqual);
        Assert.True(vsGreater < 0);
        Assert.True(vsLesser > 0);
        Assert.True(nullInstanceVsAlpha < 0);
    }

    [Fact]
    public void CompareToObject_ReadOnlyCStringOrOtherType_ThrowsArgumentException()
    {
        // Arrange
        char* pAlpha = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        var mut = Utf16CString.FromPointer(pAlpha);
        object boxedReadOnly = ReadOnlyUtf16CString.FromPointer(pAlpha);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = mut.CompareTo(boxedReadOnly));
        Assert.Throws<ArgumentException>(() => _ = mut.CompareTo(99));
    }

    [Fact]
    public void TryFormat_CharAndUtf8Destinations_FormatsWhenSufficientAndFailsWhenTooSmall()
    {
        // Arrange
        char* pUnicode = stackalloc char[] { 'A', 'Я', '\uD83D', '\uDE80', '\0' };
        var cstr = Utf16CString.FromPointer(pUnicode);
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];

        // Act
        var charOk = cstr.TryFormat(charBuf, out var charsWritten);
        var charTooSmall = cstr.TryFormat(charBuf[..3], out var charsFailed);
        var utf8Ok = cstr.TryFormat(byteBuf, out var bytesWritten);
        var utf8TooSmall = cstr.TryFormat(byteBuf[..6], out var bytesFailed);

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
        var cstr = Utf16CString.FromPointer(pUnicode);
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];

        // Act
        var formattedString = FormatViaFormattable(cstr, "G", CultureInfo.InvariantCulture);
        var spanOk = TryFormatViaSpanFormattable(cstr, charBuf, out var charsWritten);
        var utf8Ok = TryFormatViaUtf8SpanFormattable(cstr, byteBuf, out var bytesWritten);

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
        char* buffer = stackalloc char[sample.Length + 1];
        sample.AsSpan().CopyTo(new Span<char>(buffer, sample.Length));
        buffer[sample.Length] = '\0';
        var cstr = Utf16CString.FromPointer(buffer);
        Span<byte> utf8Dest = stackalloc byte[64];

        // Act
        var utf16Interpolated = $"[{cstr}]";
        var nullInterpolated = $"[{Utf16CString.Null}]";
        var utf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Dest, $"[{cstr}]", out var utf8Written);

        // Assert
        Assert.Equal($"[{sample}]", utf16Interpolated);
        Assert.Equal("[]", nullInterpolated);
        Assert.True(utf8Ok);
        Assert.Equal($"[{sample}]", Encoding.UTF8.GetString(utf8Dest[..utf8Written]));
    }

    [Fact]
    public void ComparisonAndCrossEqualityOperators_DirectAndGenericInterfaces_CoverAllBranches()
    {
        // Arrange
        char* pAlpha1 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pAlpha2 = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        char* pBeta = stackalloc char[] { 'B', 'e', 't', 'a', '\0' };
        var mutAlpha1 = Utf16CString.FromPointer(pAlpha1);
        var mutAlpha2 = Utf16CString.FromPointer(pAlpha2);
        var mutBeta = Utf16CString.FromPointer(pBeta);
        var roAlpha2 = ReadOnlyUtf16CString.FromPointer(pAlpha2);
        var roBeta = ReadOnlyUtf16CString.FromPointer(pBeta);

        // Act
        var genericCompareOk = CompareAllOperators(mutAlpha1, mutBeta, mutAlpha2);
        var genericCrossEqOk = CrossEqualityOperators(mutAlpha1, roAlpha2, roBeta);
        var roEqMut = roAlpha2 == mutAlpha1;
        var roNeqMutSame = roAlpha2 != mutAlpha1;
        var roNeqMutDiff = roBeta != mutAlpha1;
        var roEqMutDiff = roBeta == mutAlpha1;
        var crossOrdering = mutAlpha1 <= roBeta && roBeta > mutAlpha1 && mutBeta >= roAlpha2;

        // Assert
        Assert.True(genericCompareOk);
        Assert.True(genericCrossEqOk);
        Assert.True(roEqMut);
        Assert.False(roNeqMutSame);
        Assert.True(roNeqMutDiff);
        Assert.False(roEqMutDiff);
        Assert.True(crossOrdering);
    }

    [Fact]
    public void EqualityOperators_ReadOnlySpanChar_RequireNonNullAndMatchingSequence()
    {
        // Arrange
        char* pAlpha = stackalloc char[] { 'A', 'l', 'p', 'h', 'a', '\0' };
        var mutAlpha = Utf16CString.FromPointer(pAlpha);
        var mutNull = Utf16CString.Null;
        var alphaSpan = "Alpha".AsSpan();
        var betaSpan = "Beta".AsSpan();

        // Act
        var leftEq = mutAlpha == alphaSpan;
        var leftNeq = mutAlpha != alphaSpan;
        var rightEq = alphaSpan == mutAlpha;
        var rightNeq = alphaSpan != mutAlpha;
        var mismatchNeq = mutAlpha != betaSpan && betaSpan != mutAlpha;
        var nullEqEmptySpan = mutNull == ReadOnlySpan<char>.Empty;
        var emptySpanNeqNull = ReadOnlySpan<char>.Empty != mutNull;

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
        var mutAlpha = Utf16CString.FromPointer(pAlpha);
        var mutNull = Utf16CString.Null;
        string? nullStr = null;

        // Act
        var matchLeft = mutAlpha == "Alpha";
        var matchLeftNeq = mutAlpha != "Alpha";
        var matchRight = "Alpha" == mutAlpha;
        var matchRightNeq = "Alpha" != mutAlpha;
        var diffNeq = mutAlpha != "Beta" && "Beta" != mutAlpha;
        var nullMatchesNull = mutNull == nullStr && nullStr == mutNull && !(mutNull != nullStr) && !(nullStr != mutNull);
        var nonNullVsNull = mutAlpha == nullStr || nullStr == mutAlpha;
        var nullVsEmptyStr = mutNull == string.Empty;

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

    [Fact]
    public void ImplicitConversion_ToReadOnlyUtf16CString_PreservesExactPointer()
    {
        // Arrange
        var zero = '\0';
        var mutable = Utf16CString.FromPointer(&zero);

        // Act
        ReadOnlyUtf16CString readOnly = mutable;
        ReadOnlyUtf16CString readOnlyNull = Utf16CString.Null;

        // Assert
        Assert.Equal((nint)mutable.Pointer, (nint)readOnly.Pointer);
        Assert.True(readOnlyNull.IsNull);
    }
}
