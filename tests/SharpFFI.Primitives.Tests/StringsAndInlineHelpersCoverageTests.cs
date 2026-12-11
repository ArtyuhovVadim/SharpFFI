using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe class StringsAndInlineHelpersCoverageTests
{
    [Fact]
    public static void Utf8String_PointerAndCStringFactories_CoverValidZeroNullAndInvalidLengths()
    {
        var rawBytes = "Hello\0Ignored"u8.ToArray();
        fixed (byte* pBytes = rawBytes)
        {
            var full = Utf8String.FromPointerLength(pBytes, rawBytes.Length);
            Assert.Equal("Hello", full.ToString());
            Assert.Equal(5, full.Length);

            var prefix = Utf8String.FromPointerLength(pBytes, 3);
            Assert.Equal("Hel", prefix.ToString());
            Assert.Equal(3, prefix.Length);

            var zeroFromValid = Utf8String.FromPointerLength(pBytes, 0);
            Assert.Equal(Utf8String.Empty, zeroFromValid);
            Assert.True(zeroFromValid.IsEmpty);

            var roCstr = ReadOnlyUtf8CString.FromPointer(pBytes);
            var fromCstr = Utf8String.FromUtf8CString(roCstr);
            Assert.Equal("Hello", fromCstr.ToString());
            Assert.Equal(5, fromCstr.Length);
        }

        byte emptyTerm8 = 0;
        var fromEmptyCstr = Utf8String.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(&emptyTerm8));
        Assert.Equal(Utf8String.Empty, fromEmptyCstr);
        Assert.True(fromEmptyCstr.IsEmpty);

        var fromNullCstr = Utf8String.FromUtf8CString(ReadOnlyUtf8CString.Null);
        Assert.Equal(Utf8String.Empty, fromNullCstr);
        Assert.True(fromNullCstr.IsEmpty);

        var zeroFromNullPtr = Utf8String.FromPointerLength(ReadOnlyPtr<byte>.Null, 0);
        Assert.Equal(Utf8String.Empty, zeroFromNullPtr);
        Assert.Throws<ArgumentNullException>(static () => _ = Utf8String.FromPointerLength(ReadOnlyPtr<byte>.Null, 1));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8String.FromPointerLength(ReadOnlyPtr<byte>.Null, -1));

        var rawChars = "Привет🚀\0Tail".ToCharArray();
        fixed (char* pChars = rawChars)
        {
            var full16 = Utf8String.FromUtf16PointerLength(pChars, rawChars.Length);
            Assert.Equal("Привет🚀", full16.ToString());
            Assert.Equal(16, full16.Length);

            var prefix16 = Utf8String.FromUtf16PointerLength(pChars, 6);
            Assert.Equal("Привет", prefix16.ToString());
            Assert.Equal(12, prefix16.Length);

            var zero16 = Utf8String.FromUtf16PointerLength(pChars, 0);
            Assert.Equal(Utf8String.Empty, zero16);

            var fromCstr16 = Utf8String.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(pChars));
            Assert.Equal("Привет🚀", fromCstr16.ToString());
        }

        Assert.Equal(Utf8String.Empty, Utf8String.FromUtf16CString(ReadOnlyUtf16CString.Null));
        Assert.Equal(Utf8String.Empty, Utf8String.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0));
        Assert.Throws<ArgumentNullException>(static () => _ = Utf8String.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 2));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8String.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, -1));
    }

    [Fact]
    public static void Utf8String_ComparisonsEqualityCopyToArrayEnumeratorsAndOperators_CoverAllBranches()
    {
        var alpha = Utf8String.FromString("Alpha");
        var alphaCopy = Utf8String.FromUtf8Span("Alpha"u8);
        var beta = Utf8String.FromString("Beta");

        Assert.Equal(0, alpha.CompareTo(ReadOnlyUtf8StringView.FromUtf8Span("Alpha"u8)));
        Assert.True(alpha.CompareTo(ReadOnlyUtf8StringView.FromUtf8Span("Beta"u8)) < 0);
        Assert.True(beta.CompareTo(ReadOnlyUtf8StringView.FromUtf8Span("Alpha"u8)) > 0);

        Assert.Equal(0, alpha.CompareTo("ALPHA"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(alpha.CompareTo("ALPHA"u8, StringComparison.Ordinal) > 0);
        Assert.True(alpha.CompareTo("beta"u8, StringComparison.OrdinalIgnoreCase) < 0);

        Assert.Equal(1, alpha.CompareTo((object?)null));
        Assert.Equal(0, alpha.CompareTo((object)alpha));
        Assert.Equal(0, alpha.CompareTo((object)alphaCopy));
        Assert.True(alpha.CompareTo((object)beta) < 0);
        Assert.True(beta.CompareTo((object)alpha) > 0);
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo("Alpha"));

        Assert.False(alpha.Equals((object?)null));
        Assert.False(alpha.Equals("Alpha"));
        Assert.True(alpha.Equals((object)alphaCopy));
        Assert.False(alpha.Equals((object)beta));

        Assert.True(alpha.Equals(ReadOnlyUtf8StringView.FromUtf8Span("Alpha"u8)));
        Assert.False(alpha.Equals(ReadOnlyUtf8StringView.FromUtf8Span("alpha"u8)));
        Assert.True(alpha.Equals("alpha"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(alpha.Equals("alpha"u8, StringComparison.Ordinal));
        Assert.True(alpha.Equals("Alpha"u8, StringComparison.Ordinal));

        Span<byte> viewBuf = stackalloc byte[5];
        alpha.CopyTo(Utf8StringView.FromUtf8Span(viewBuf));
        Assert.True(viewBuf.SequenceEqual("Alpha"u8));

        viewBuf.Clear();
        Assert.True(alpha.TryCopyTo(Utf8StringView.FromUtf8Span(viewBuf)));
        Assert.True(viewBuf.SequenceEqual("Alpha"u8));
        Assert.False(alpha.TryCopyTo(Utf8StringView.FromUtf8Span(viewBuf[..4])));

        Assert.Throws<ArgumentException>(static () =>
        {
            var src = Utf8String.FromString("Alpha");
            Span<byte> shortBuf = stackalloc byte[4];
            src.CopyTo(Utf8StringView.FromUtf8Span(shortBuf));
        });

        Assert.Equal("Alpha"u8.ToArray(), alpha.ToArray());
        Assert.Empty(Utf8String.Empty.ToArray());
        Assert.Empty(default(Utf8String).ToArray());

        var unicode = Utf8String.FromString("AЯ🚀");
        Assert.Equal("AЯ🚀", CollectChars(unicode.EnumerateChars()));

        Rune[] expectedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];
        Assert.Equal(expectedRunes, CollectRunes(unicode.EnumerateRunes()));

        var directRunes = new List<Rune>();
        foreach (var rune in unicode)
        {
            directRunes.Add(rune);
        }

        Assert.Equal(expectedRunes, directRunes);

        var lines = Utf8String.FromString("one\ntwo");
        var lineCount = 0;
        foreach (var line in lines.EnumerateLines())
        {
            Assert.False(line.IsEmpty);
            lineCount++;
        }

        Assert.Equal(2, lineCount);

        ReadOnlyUtf8StringView implicitView = alpha;
        ReadOnlySpan<byte> implicitSpan = alpha;
        Assert.Equal("Alpha", implicitView.ToString());
        Assert.True(implicitSpan.SequenceEqual("Alpha"u8));

        Assert.True(alpha == alphaCopy);
        Assert.False(alpha != alphaCopy);
        Assert.True(alpha != beta);
        Assert.False(alpha == beta);
        Assert.True(alpha == "Alpha"u8);
        Assert.False(alpha != "Alpha"u8);
        Assert.True("Alpha"u8 == alpha);
        Assert.False("Alpha"u8 != alpha);
        Assert.True(alpha != "Beta"u8);
        Assert.True("Beta"u8 != alpha);

        Assert.True(alpha < beta);
        Assert.True(alpha <= beta);
        Assert.True(alpha <= alphaCopy);
        Assert.False(beta < alpha);
        Assert.True(beta > alpha);
        Assert.True(beta >= alpha);
        Assert.True(alpha >= alphaCopy);
        Assert.False(alpha > beta);

        Assert.True(CompareOperators(alpha, beta, alphaCopy));
        Assert.Equal("AlphaBeta", (alpha + beta).ToString());
        Assert.Equal("Alpha", (alpha + Utf8String.Empty).ToString());
        Assert.Equal("Beta", (Utf8String.Empty + beta).ToString());
    }

    [Fact]
    public static void Utf8String_GenericFormattableAndParsableInterfaces_CoverValidNullAndInvalidUtf8()
    {
        var sample = Utf8String.FromString("Мир🚀");
        Assert.Equal("Мир🚀", FormatWithIFormattable(sample, "G", CultureInfo.InvariantCulture));

        Span<char> charDest = stackalloc char[8];
        Assert.True(FormatWithISpanFormattable(sample, charDest, out var charsWritten));
        Assert.Equal(5, charsWritten);
        Assert.Equal("Мир🚀", charDest[..charsWritten].ToString());
        Assert.False(FormatWithISpanFormattable(sample, charDest[..4], out _));

        Span<byte> byteDest = stackalloc byte[16];
        Assert.True(FormatWithIUtf8SpanFormattable(sample, byteDest, out var bytesWritten));
        Assert.Equal(10, bytesWritten);
        Assert.True(byteDest[..bytesWritten].SequenceEqual(sample.Span));
        Assert.False(FormatWithIUtf8SpanFormattable(sample, byteDest[..9], out _));

        var parsedFromStr = ParseWithIParsable<Utf8String>("Sharp\0Drop", CultureInfo.InvariantCulture);
        Assert.Equal("Sharp", parsedFromStr.ToString());
        Assert.Throws<ArgumentNullException>(static () => _ = ParseWithIParsable<Utf8String>(null!));

        Assert.False(TryParseWithIParsable<Utf8String>(null, out var nullParsed));
        Assert.Equal(Utf8String.Empty, nullParsed);
        Assert.True(TryParseWithIParsable<Utf8String>("Valid", out var validParsed));
        Assert.Equal("Valid", validParsed.ToString());

        var spanParsed = ParseWithISpanParsable<Utf8String>("SpanText\0Ignored".AsSpan());
        Assert.Equal("SpanText", spanParsed.ToString());
        Assert.True(TryParseWithISpanParsable<Utf8String>("SpanTry".AsSpan(), out var spanTryParsed));
        Assert.Equal("SpanTry", spanTryParsed.ToString());

        var utf8Parsed = ParseWithIUtf8SpanParsable<Utf8String>("Utf8Ok\0Tail"u8);
        Assert.True(utf8Parsed.IsValidUtf8);
        Assert.Equal("Utf8Ok", utf8Parsed.ToString());
        Assert.True(TryParseWithIUtf8SpanParsable<Utf8String>("Utf8Try"u8, out var utf8TryParsed));
        Assert.Equal("Utf8Try", utf8TryParsed.ToString());

        ReadOnlySpan<byte> invalidUtf8 = [0x41, 0xFF, 0x42];
        var invalidParsed = ParseWithIUtf8SpanParsable<Utf8String>(invalidUtf8);
        Assert.False(invalidParsed.IsValidUtf8);
        Assert.True(invalidParsed.Span.SequenceEqual(invalidUtf8));
        Assert.Equal("A\uFFFDB", invalidParsed.ToString());

        Assert.True(TryParseWithIUtf8SpanParsable<Utf8String>(invalidUtf8, out var invalidTryParsed));
        Assert.False(invalidTryParsed.IsValidUtf8);
        Assert.True(invalidTryParsed.Span.SequenceEqual(invalidUtf8));
    }

    [Fact]
    public static void NativeUtf8CString_FactoriesComparisonsEnumeratorsOperatorsAndGenerics_CoverAllBranches()
    {
        var rawBytes = "Native\0Extra"u8.ToArray();
        fixed (byte* pBytes = rawBytes)
        {
            using var fromPtrLen = NativeUtf8CString.FromPointerLength(pBytes, rawBytes.Length);
            Assert.Equal("Native", fromPtrLen.ToString());
            Assert.Equal(6, fromPtrLen.Length);

            using var fromZeroValid = NativeUtf8CString.FromPointerLength(pBytes, 0);
            Assert.True(fromZeroValid.IsEmpty);
            Assert.False(fromZeroValid.Pointer.IsNull);

            using var fromRoCstr = NativeUtf8CString.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(pBytes));
            Assert.Equal("Native", fromRoCstr.ToString());
        }

        using (var fromZeroNull = NativeUtf8CString.FromPointerLength(ReadOnlyPtr<byte>.Null, 0))
        {
            Assert.True(fromZeroNull.IsEmpty);
        }

        using (var fromNullCstr8 = NativeUtf8CString.FromUtf8CString(ReadOnlyUtf8CString.Null))
        {
            Assert.True(fromNullCstr8.IsEmpty);
            Assert.Equal(0, fromNullCstr8.Length);
        }

        Assert.Throws<ArgumentNullException>(static () => _ = NativeUtf8CString.FromPointerLength(ReadOnlyPtr<byte>.Null, 3));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = NativeUtf8CString.FromPointerLength(ReadOnlyPtr<byte>.Null, -1));

        var rawChars = "Юникод🚀\0Rest".ToCharArray();
        fixed (char* pChars = rawChars)
        {
            using var from16Len = NativeUtf8CString.FromUtf16PointerLength(pChars, rawChars.Length);
            Assert.Equal("Юникод🚀", from16Len.ToString());

            using var from16Zero = NativeUtf8CString.FromUtf16PointerLength(pChars, 0);
            Assert.True(from16Zero.IsEmpty);

            using var fromCstr16 = NativeUtf8CString.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(pChars));
            Assert.Equal("Юникод🚀", fromCstr16.ToString());
        }

        using (var from16NullZero = NativeUtf8CString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0))
        {
            Assert.True(from16NullZero.IsEmpty);
        }

        using (var fromNullCstr16 = NativeUtf8CString.FromUtf16CString(ReadOnlyUtf16CString.Null))
        {
            Assert.True(fromNullCstr16.IsEmpty);
        }

        Assert.Throws<ArgumentNullException>(static () => _ = NativeUtf8CString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 1));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = NativeUtf8CString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, -1));

        using var alpha = NativeUtf8CString.FromString("Alpha");
        using var alphaCopy = NativeUtf8CString.FromString("Alpha");
        using var beta = NativeUtf8CString.FromString("Beta");
        using var empty = NativeUtf8CString.FromString(string.Empty);

        var disposedA = NativeUtf8CString.FromString("DisposedA");
        var disposedB = NativeUtf8CString.FromString("DisposedB");
        disposedA.Dispose();
        disposedB.Dispose();

        NativeUtf8CString? nullLeft = null;
        NativeUtf8CString? nullRight = null;

        Assert.Equal(0, alpha.CompareTo(alpha));
        Assert.Equal(0, alpha.CompareTo(alphaCopy));
        Assert.True(alpha.CompareTo(beta) < 0);
        Assert.True(beta.CompareTo(alpha) > 0);
        Assert.True(empty.CompareTo(alpha) < 0);
        Assert.Equal(1, alpha.CompareTo((NativeUtf8CString?)null));
        Assert.Equal(0, disposedA.CompareTo(disposedB));
        Assert.True(disposedA.CompareTo(empty) < 0);
        Assert.True(empty.CompareTo(disposedA) > 0);
        Assert.Equal(0, disposedA.GetHashCode());

        Assert.Equal(1, alpha.CompareTo((object?)null));
        Assert.Equal(0, alpha.CompareTo((object)alphaCopy));
        Assert.True(alpha.CompareTo((object)beta) < 0);
        Assert.True(beta.CompareTo((object)alpha) > 0);
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo("NotNativeUtf8"));

        Assert.False(nullLeft < nullRight);
        Assert.True(nullLeft <= nullRight);
        Assert.False(nullLeft > nullRight);
        Assert.True(nullLeft >= nullRight);
        Assert.True(nullLeft < alpha);
        Assert.True(nullLeft <= alpha);
        Assert.True(alpha > nullRight);
        Assert.True(alpha >= nullRight);
        Assert.True(disposedA < alpha);
        Assert.False(disposedA > disposedB);
        Assert.True(CompareOperators(alpha, beta, alphaCopy));

        using var unicode = NativeUtf8CString.FromString("AЯ🚀");
        Assert.Equal("AЯ🚀", CollectChars(unicode.EnumerateChars()));
        Rune[] expectedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];
        Assert.Equal(expectedRunes, CollectRunes(unicode.EnumerateRunes()));

        var directRunes = new List<Rune>();
        foreach (var rune in unicode)
        {
            directRunes.Add(rune);
        }

        Assert.Equal(expectedRunes, directRunes);
        Assert.Equal((nuint)unicode.Length, unicode.AsReadOnlyPtrSpan().Length);

        var eqNativeSpan = alpha == "Alpha"u8;
        var neqNativeSpan = alpha != "Alpha"u8;
        var eqSpanNative = "Alpha"u8 == alpha;
        var neqSpanNative = "Alpha"u8 != alpha;
        var diffNativeSpan = alpha != "Beta"u8;
        var diffSpanNative = "Beta"u8 != alpha;
        var nullEqSpan = nullLeft == "Alpha"u8;
        var spanNeqNull = "Alpha"u8 != nullLeft;
        var disposedEqEmptySpan = disposedA == ReadOnlySpan<byte>.Empty;

        Assert.True(eqNativeSpan);
        Assert.False(neqNativeSpan);
        Assert.True(eqSpanNative);
        Assert.False(neqSpanNative);
        Assert.True(diffNativeSpan);
        Assert.True(diffSpanNative);
        Assert.False(nullEqSpan);
        Assert.True(spanNeqNull);
        Assert.False(disposedEqEmptySpan);

        Assert.Equal("Alpha", FormatWithIFormattable(alpha));
        Span<char> charBuf = stackalloc char[8];
        Assert.True(FormatWithISpanFormattable(alpha, charBuf, out var cw));
        Assert.Equal("Alpha", charBuf[..cw].ToString());
        Assert.False(FormatWithISpanFormattable(alpha, charBuf[..3], out _));

        Span<byte> byteBuf = stackalloc byte[8];
        Assert.True(FormatWithIUtf8SpanFormattable(alpha, byteBuf, out var bw));
        Assert.True(byteBuf[..bw].SequenceEqual("Alpha"u8));
        Assert.False(FormatWithIUtf8SpanFormattable(alpha, byteBuf[..3], out _));

        using (var parsed = ParseWithIParsable<NativeUtf8CString>("Parsed\0Tail"))
        {
            Assert.Equal("Parsed", parsed.ToString());
        }

        Assert.Throws<ArgumentNullException>(static () => _ = ParseWithIParsable<NativeUtf8CString>(null!));
        Assert.False(TryParseWithIParsable<NativeUtf8CString>(null, out var nullTry));
        Assert.Null(nullTry);

        Assert.True(TryParseWithIParsable<NativeUtf8CString>("TryOk", out var validTry));
        Assert.NotNull(validTry);
        using (validTry)
        {
            Assert.Equal("TryOk", validTry.ToString());
        }

        using (var spanParsed = ParseWithISpanParsable<NativeUtf8CString>("FromChars".AsSpan()))
        {
            Assert.Equal("FromChars", spanParsed.ToString());
        }

        Assert.True(TryParseWithISpanParsable<NativeUtf8CString>("TryChars".AsSpan(), out var spanTry));
        Assert.NotNull(spanTry);
        using (spanTry)
        {
            Assert.Equal("TryChars", spanTry.ToString());
        }

        ReadOnlySpan<byte> rawInvalid = [0x41, 0xFF];
        using (var utf8Parsed = ParseWithIUtf8SpanParsable<NativeUtf8CString>(rawInvalid))
        {
            Assert.True(utf8Parsed.AsReadOnlySpan().SequenceEqual(rawInvalid));
        }

        Assert.True(TryParseWithIUtf8SpanParsable<NativeUtf8CString>("Utf8Span"u8, out var utf8Try));
        Assert.NotNull(utf8Try);
        using (utf8Try)
        {
            Assert.Equal("Utf8Span", utf8Try.ToString());
        }
    }

    [Fact]
    public static void NativeUtf16CString_FactoriesComparisonsEnumeratorsOperatorsAndGenerics_CoverAllBranches()
    {
        var rawChars = "Wide\0Extra".ToCharArray();
        fixed (char* pChars = rawChars)
        {
            using var fromPtrLen = NativeUtf16CString.FromPointerLength(pChars, rawChars.Length);
            Assert.Equal("Wide", fromPtrLen.ToString());
            Assert.Equal(4, fromPtrLen.Length);

            using var fromZeroValid = NativeUtf16CString.FromPointerLength(pChars, 0);
            Assert.True(fromZeroValid.IsEmpty);
            Assert.False(fromZeroValid.Pointer.IsNull);

            using var fromCstr16 = NativeUtf16CString.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(pChars));
            Assert.Equal("Wide", fromCstr16.ToString());
        }

        using (var fromZeroNull = NativeUtf16CString.FromPointerLength(ReadOnlyPtr<char>.Null, 0))
        {
            Assert.True(fromZeroNull.IsEmpty);
        }

        using (var fromNullCstr16 = NativeUtf16CString.FromUtf16CString(ReadOnlyUtf16CString.Null))
        {
            Assert.True(fromNullCstr16.IsEmpty);
        }

        Assert.Throws<ArgumentNullException>(static () => _ = NativeUtf16CString.FromPointerLength(ReadOnlyPtr<char>.Null, 2));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = NativeUtf16CString.FromPointerLength(ReadOnlyPtr<char>.Null, -1));

        var rawUtf8 = "Привет🚀\0Drop"u8.ToArray();
        fixed (byte* pUtf8 = rawUtf8)
        {
            using var fromUtf8Len = NativeUtf16CString.FromUtf8PointerLength(pUtf8, rawUtf8.Length);
            Assert.Equal("Привет🚀", fromUtf8Len.ToString());
            Assert.Equal(8, fromUtf8Len.Length);

            using var fromUtf8Zero = NativeUtf16CString.FromUtf8PointerLength(pUtf8, 0);
            Assert.True(fromUtf8Zero.IsEmpty);

            using var fromCstr8 = NativeUtf16CString.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(pUtf8));
            Assert.Equal("Привет🚀", fromCstr8.ToString());
        }

        using (var fromUtf8NullZero = NativeUtf16CString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 0))
        {
            Assert.True(fromUtf8NullZero.IsEmpty);
        }

        using (var fromNullCstr8 = NativeUtf16CString.FromUtf8CString(ReadOnlyUtf8CString.Null))
        {
            Assert.True(fromNullCstr8.IsEmpty);
        }

        Assert.Throws<ArgumentNullException>(static () => _ = NativeUtf16CString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 2));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = NativeUtf16CString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, -1));

        using var alpha = NativeUtf16CString.FromString("Alpha");
        using var alphaCopy = NativeUtf16CString.FromString("Alpha");
        using var beta = NativeUtf16CString.FromString("Beta");
        using var empty = NativeUtf16CString.FromString(string.Empty);

        var disposedA = NativeUtf16CString.FromString("DisposedA");
        var disposedB = NativeUtf16CString.FromString("DisposedB");
        disposedA.Dispose();
        disposedB.Dispose();

        NativeUtf16CString? nullLeft = null;
        NativeUtf16CString? nullRight = null;

        Assert.Equal(0, alpha.CompareTo(alpha));
        Assert.Equal(0, alpha.CompareTo(alphaCopy));
        Assert.True(alpha.CompareTo(beta) < 0);
        Assert.True(beta.CompareTo(alpha) > 0);
        Assert.True(empty.CompareTo(alpha) < 0);
        Assert.Equal(1, alpha.CompareTo((NativeUtf16CString?)null));
        Assert.Equal(0, disposedA.CompareTo(disposedB));
        Assert.True(disposedA.CompareTo(empty) < 0);
        Assert.True(empty.CompareTo(disposedA) > 0);
        Assert.Equal(0, disposedA.GetHashCode());

        Assert.Equal(1, alpha.CompareTo((object?)null));
        Assert.Equal(0, alpha.CompareTo((object)alphaCopy));
        Assert.True(alpha.CompareTo((object)beta) < 0);
        Assert.True(beta.CompareTo((object)alpha) > 0);
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo(12345));

        Assert.False(nullLeft < nullRight);
        Assert.True(nullLeft <= nullRight);
        Assert.False(nullLeft > nullRight);
        Assert.True(nullLeft >= nullRight);
        Assert.True(nullLeft < alpha);
        Assert.True(alpha > nullRight);
        Assert.True(disposedA < alpha);
        Assert.True(CompareOperators(alpha, beta, alphaCopy));

        using var unicode = NativeUtf16CString.FromString("AЯ🚀");
        Assert.Equal("AЯ🚀", CollectChars(unicode.EnumerateChars()));
        Rune[] expectedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];
        Assert.Equal(expectedRunes, CollectRunes(unicode.EnumerateRunes()));

        var directRunes = new List<Rune>();
        foreach (var rune in unicode)
        {
            directRunes.Add(rune);
        }

        Assert.Equal(expectedRunes, directRunes);
        Assert.Equal((nuint)unicode.Length, unicode.AsReadOnlyPtrSpan().Length);

        var alphaSpan = "Alpha".AsSpan();
        var betaSpan = "Beta".AsSpan();
        Assert.True(alpha == alphaSpan);
        Assert.False(alpha != alphaSpan);
        Assert.True(alphaSpan == alpha);
        Assert.False(alphaSpan != alpha);
        Assert.True(alpha != betaSpan);
        Assert.True(betaSpan != alpha);
        Assert.False(nullLeft == alphaSpan);
        Assert.True(alphaSpan != nullLeft);
        Assert.False(disposedA == ReadOnlySpan<char>.Empty);

        string? nullStr = null;
        var eqNativeStr = alpha == "Alpha";
        var neqNativeStr = alpha != "Alpha";
        var eqStrNative = "Alpha" == alpha;
        var neqStrNative = "Alpha" != alpha;
        var diffNativeStr = alpha != "Beta";
        var diffStrNative = "Beta" != alpha;
        var bothNullEq = nullLeft == nullStr;
        var bothNullNeq = nullStr != nullLeft;
        var nativeEqNullStr = alpha == nullStr;
        var nullStrEqNative = nullStr == alpha;
        var nullNativeEqStr = nullLeft == "Alpha";
        var disposedEqEmptyStr = disposedA == string.Empty;

        Assert.True(eqNativeStr);
        Assert.False(neqNativeStr);
        Assert.True(eqStrNative);
        Assert.False(neqStrNative);
        Assert.True(diffNativeStr);
        Assert.True(diffStrNative);
        Assert.True(bothNullEq);
        Assert.False(bothNullNeq);
        Assert.False(nativeEqNullStr);
        Assert.False(nullStrEqNative);
        Assert.False(nullNativeEqStr);
        Assert.False(disposedEqEmptyStr);

        Assert.Equal("Alpha", FormatWithIFormattable(alpha));
        Span<char> charBuf = stackalloc char[8];
        Assert.True(FormatWithISpanFormattable(alpha, charBuf, out var cw));
        Assert.Equal("Alpha", charBuf[..cw].ToString());
        Assert.False(FormatWithISpanFormattable(alpha, charBuf[..4], out _));

        Span<byte> byteBuf = stackalloc byte[8];
        Assert.True(FormatWithIUtf8SpanFormattable(alpha, byteBuf, out var bw));
        Assert.True(byteBuf[..bw].SequenceEqual("Alpha"u8));
        Assert.False(FormatWithIUtf8SpanFormattable(alpha, byteBuf[..4], out _));

        using (var parsed = ParseWithIParsable<NativeUtf16CString>("WideParse\0Cut"))
        {
            Assert.Equal("WideParse", parsed.ToString());
        }

        Assert.Throws<ArgumentNullException>(static () => _ = ParseWithIParsable<NativeUtf16CString>(null!));
        Assert.False(TryParseWithIParsable<NativeUtf16CString>(null, out var nullTry));
        Assert.Null(nullTry);

        Assert.True(TryParseWithIParsable<NativeUtf16CString>("WideTry", out var validTry));
        Assert.NotNull(validTry);
        using (validTry)
        {
            Assert.Equal("WideTry", validTry.ToString());
        }

        using (var spanParsed = ParseWithISpanParsable<NativeUtf16CString>("SpanWide".AsSpan()))
        {
            Assert.Equal("SpanWide", spanParsed.ToString());
        }

        Assert.True(TryParseWithISpanParsable<NativeUtf16CString>("SpanWideTry".AsSpan(), out var spanTry));
        Assert.NotNull(spanTry);
        using (spanTry)
        {
            Assert.Equal("SpanWideTry", spanTry.ToString());
        }

        ReadOnlySpan<byte> invalidUtf8 = [0x41, 0xFF, 0x42];
        using (var utf8Parsed = ParseWithIUtf8SpanParsable<NativeUtf16CString>(invalidUtf8))
        {
            Assert.Equal("A\uFFFDB", utf8Parsed.ToString());
        }

        Assert.True(TryParseWithIUtf8SpanParsable<NativeUtf16CString>("Мир"u8, out var utf8Try));
        Assert.NotNull(utf8Try);
        using (utf8Try)
        {
            Assert.Equal("Мир", utf8Try.ToString());
        }
    }

    [Fact]
    public static void Utf8CStringsAndScoped_ComparisonsEnumeratorsSymmetricOperatorsAndFormatting_CoverAllBranches()
    {
        var bufAlpha1 = "Alpha\0"u8.ToArray();
        var bufAlpha2 = "Alpha\0"u8.ToArray();
        var bufBeta = "Beta\0"u8.ToArray();
        var bufUnicode = "AЯ🚀\0"u8.ToArray();

        fixed (byte* pAlpha1 = bufAlpha1, pAlpha2 = bufAlpha2, pBeta = bufBeta, pUnicode = bufUnicode)
        {
            var roAlpha1 = ReadOnlyUtf8CString.FromPointer(pAlpha1);
            var roAlpha2 = ReadOnlyUtf8CString.FromPointer(pAlpha2);
            var roBeta = ReadOnlyUtf8CString.FromPointer(pBeta);
            var roNull = ReadOnlyUtf8CString.Null;

            var mutAlpha1 = Utf8CString.FromPointer(pAlpha1);
            var mutAlpha2 = Utf8CString.FromPointer(pAlpha2);
            var mutBeta = Utf8CString.FromPointer(pBeta);
            var mutNull = Utf8CString.Null;

            Assert.Equal(1, roAlpha1.CompareTo((object?)null));
            Assert.Equal(0, roAlpha1.CompareTo((object)roAlpha2));
            Assert.True(roAlpha1.CompareTo((object)roBeta) < 0);
            Assert.True(roBeta.CompareTo((object)roAlpha1) > 0);
            Assert.True(roNull.CompareTo((object)roAlpha1) < 0);
            Assert.Throws<ArgumentException>(() => _ = roAlpha1.CompareTo((object)mutAlpha1));
            Assert.Throws<ArgumentException>(() => _ = roAlpha1.CompareTo("Alpha"));

            Assert.Equal(1, mutAlpha1.CompareTo((object?)null));
            Assert.Equal(0, mutAlpha1.CompareTo((object)mutAlpha2));
            Assert.True(mutAlpha1.CompareTo((object)mutBeta) < 0);
            Assert.True(mutBeta.CompareTo((object)mutAlpha1) > 0);
            Assert.True(mutNull.CompareTo((object)mutAlpha1) < 0);
            Assert.Throws<ArgumentException>(() => _ = mutAlpha1.CompareTo((object)roAlpha1));
            Assert.Throws<ArgumentException>(() => _ = mutAlpha1.CompareTo(42));

            Assert.Equal(0, mutAlpha1.CompareTo(roAlpha2));
            Assert.True(mutAlpha1.CompareTo(roBeta) < 0);

            Assert.True(roAlpha1.Equals((object)roAlpha2));
            Assert.True(roAlpha1.Equals((object)mutAlpha2));
            Assert.False(roAlpha1.Equals((object)mutBeta));
            Assert.False(roAlpha1.Equals((object?)null));
            Assert.False(roAlpha1.Equals("Alpha"));

            Assert.True(mutAlpha1.Equals((object)mutAlpha2));
            Assert.True(mutAlpha1.Equals((object)roAlpha2));
            Assert.False(mutAlpha1.Equals((object)roBeta));
            Assert.False(mutAlpha1.Equals((object?)null));
            Assert.False(mutAlpha1.Equals("Alpha"));

            var roUnicode = ReadOnlyUtf8CString.FromPointer(pUnicode);
            var mutUnicode = Utf8CString.FromPointer(pUnicode);
            Rune[] expectedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];

            Assert.Equal("AЯ🚀", CollectChars(roUnicode.EnumerateChars()));
            Assert.Equal("AЯ🚀", CollectChars(mutUnicode.EnumerateChars()));
            Assert.Equal(expectedRunes, CollectRunes(roUnicode.EnumerateRunes()));
            Assert.Equal(expectedRunes, CollectRunes(mutUnicode.EnumerateRunes()));

            var roDirectRunes = new List<Rune>();
            foreach (var r in roUnicode)
            {
                roDirectRunes.Add(r);
            }

            var mutDirectRunes = new List<Rune>();
            foreach (var r in mutUnicode)
            {
                mutDirectRunes.Add(r);
            }

            Assert.Equal(expectedRunes, roDirectRunes);
            Assert.Equal(expectedRunes, mutDirectRunes);
            Assert.Empty(CollectRunes(roNull.EnumerateRunes()));

            Assert.True(CompareOperators(roAlpha1, roBeta, roAlpha2));
            Assert.True(CompareOperators(mutAlpha1, mutBeta, mutAlpha2));
            Assert.True(CrossEqualityOperators(mutAlpha1, roAlpha2, roBeta));
            Assert.True(roAlpha1 == mutAlpha2);
            Assert.False(roAlpha1 != mutAlpha2);
            Assert.True(roAlpha1 != mutBeta);
            Assert.False(roAlpha1 == mutBeta);
            Assert.True(roAlpha1 < mutBeta);
            Assert.True(mutAlpha1 <= roBeta);
            Assert.True(roBeta > mutAlpha1);
            Assert.True(mutBeta >= roAlpha1);

            Assert.True(roAlpha1 == "Alpha"u8);
            Assert.False(roAlpha1 != "Alpha"u8);
            Assert.True("Alpha"u8 == roAlpha1);
            Assert.False("Alpha"u8 != roAlpha1);
            Assert.False(roNull == ReadOnlySpan<byte>.Empty);
            Assert.True(ReadOnlySpan<byte>.Empty != roNull);

            Assert.True(mutAlpha1 == "Alpha"u8);
            Assert.False(mutAlpha1 != "Alpha"u8);
            Assert.True("Alpha"u8 == mutAlpha1);
            Assert.False("Alpha"u8 != mutAlpha1);
            Assert.False(mutNull == ReadOnlySpan<byte>.Empty);
            Assert.True(ReadOnlySpan<byte>.Empty != mutNull);

            Span<char> cBuf = stackalloc char[8];
            Span<byte> bBuf = stackalloc byte[16];

            Assert.True(roUnicode.TryFormat(cBuf, out var cw) && cw == 4 && cBuf[..cw].SequenceEqual("AЯ🚀"));
            Assert.False(roUnicode.TryFormat(cBuf[..3], out _));
            Assert.True(roUnicode.TryFormat(bBuf, out var bw) && bw == 7);
            Assert.False(roUnicode.TryFormat(bBuf[..6], out _));
            Assert.Equal("AЯ🚀", FormatWithIFormattable(roUnicode));
            Assert.True(FormatWithISpanFormattable(roUnicode, cBuf, out cw) && cw == 4);
            Assert.True(FormatWithIUtf8SpanFormattable(roUnicode, bBuf, out bw) && bw == 7);

            Assert.True(mutUnicode.TryFormat(cBuf, out cw) && cw == 4);
            Assert.False(mutUnicode.TryFormat(cBuf[..3], out _));
            Assert.True(mutUnicode.TryFormat(bBuf, out bw) && bw == 7);
            Assert.False(mutUnicode.TryFormat(bBuf[..6], out _));
            Assert.Equal("AЯ🚀", FormatWithIFormattable(mutUnicode));
            Assert.True(FormatWithISpanFormattable(mutUnicode, cBuf, out cw) && cw == 4);
            Assert.True(FormatWithIUtf8SpanFormattable(mutUnicode, bBuf, out bw) && bw == 7);
        }

        Span<byte> stackAlpha1 = stackalloc byte[16];
        Span<byte> stackAlpha2 = stackalloc byte[16];
        Span<byte> stackBeta = stackalloc byte[16];
        Span<byte> stackUnicode = stackalloc byte[16];

        using var scopedAlpha1 = Utf8ScopedCString.FromString("Alpha", stackAlpha1);
        using var scopedAlpha2 = Utf8ScopedCString.FromString("Alpha", stackAlpha2);
        using var scopedBeta = Utf8ScopedCString.FromString("Beta", stackBeta);
        using var scopedUnicode = Utf8ScopedCString.FromString("AЯ🚀", stackUnicode);
        var scopedNull1 = Utf8ScopedCString.Null;
        var scopedNull2 = Utf8ScopedCString.Null;

        Assert.Equal("AЯ🚀", CollectChars(scopedUnicode.EnumerateChars()));
        Rune[] scopedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];
        Assert.Equal(scopedRunes, CollectRunes(scopedUnicode.EnumerateRunes()));

        var scopedDirectRunes = new List<Rune>();
        foreach (var r in scopedUnicode)
        {
            scopedDirectRunes.Add(r);
        }

        Assert.Equal(scopedRunes, scopedDirectRunes);

        Assert.True(scopedNull1 == scopedNull2);
        Assert.False(scopedNull1 != scopedNull2);
        Assert.Equal(0, scopedNull1.CompareTo(scopedNull2));
        Assert.True(scopedNull1 < scopedAlpha1);
        Assert.True(scopedAlpha1 > scopedNull1);
        Assert.False(scopedNull1 == scopedAlpha1);
        Assert.True(scopedAlpha1 == scopedAlpha2);
        Assert.False(scopedAlpha1 != scopedAlpha2);
        Assert.True(scopedAlpha1 != scopedBeta);
        Assert.True(scopedAlpha1 < scopedBeta);
        Assert.True(scopedAlpha1 <= scopedBeta);
        Assert.True(scopedAlpha1 <= scopedAlpha2);
        Assert.True(scopedBeta > scopedAlpha1);
        Assert.True(scopedBeta >= scopedAlpha1);
        Assert.True(scopedAlpha1 >= scopedAlpha2);

        Assert.True(scopedAlpha1 == "Alpha"u8);
        Assert.False(scopedAlpha1 != "Alpha"u8);
        Assert.True("Alpha"u8 == scopedAlpha1);
        Assert.False("Alpha"u8 != scopedAlpha1);
        Assert.False(scopedNull1 == ReadOnlySpan<byte>.Empty);
        Assert.True(ReadOnlySpan<byte>.Empty != scopedNull1);

        Span<char> scopedChars = stackalloc char[8];
        Span<byte> scopedBytes = stackalloc byte[16];
        Assert.True(scopedUnicode.TryFormat(scopedChars, out var scw) && scw == 4);
        Assert.False(scopedUnicode.TryFormat(scopedChars[..2], out _));
        Assert.True(scopedUnicode.TryFormat(scopedBytes, out var sbw) && sbw == 7);
        Assert.False(scopedUnicode.TryFormat(scopedBytes[..5], out _));
        Assert.Equal("AЯ🚀", FormatWithIFormattable(scopedUnicode));
        Assert.True(FormatWithISpanFormattable(scopedUnicode, scopedChars, out scw) && scw == 4);
        Assert.True(FormatWithIUtf8SpanFormattable(scopedUnicode, scopedBytes, out sbw) && sbw == 7);

        Span<byte> tinyPinned = stackalloc byte[5];
        using var remainderScoped = Utf8ScopedCString.FromUtf16Span("AЯБ".AsSpan(), tinyPinned);
        Assert.Equal("AЯБ", remainderScoped.ToString());
    }

    [Fact]
    public static void Utf16CStringsAndScoped_ComparisonsEnumeratorsSymmetricOperatorsAndFormatting_CoverAllBranches()
    {
        var bufAlpha1 = "Alpha\0".ToCharArray();
        var bufAlpha2 = "Alpha\0".ToCharArray();
        var bufBeta = "Beta\0".ToCharArray();
        var bufUnicode = "AЯ🚀\0".ToCharArray();

        fixed (char* pAlpha1 = bufAlpha1, pAlpha2 = bufAlpha2, pBeta = bufBeta, pUnicode = bufUnicode)
        {
            var roAlpha1 = ReadOnlyUtf16CString.FromPointer(pAlpha1);
            var roAlpha2 = ReadOnlyUtf16CString.FromPointer(pAlpha2);
            var roBeta = ReadOnlyUtf16CString.FromPointer(pBeta);
            var roNull = ReadOnlyUtf16CString.Null;

            var mutAlpha1 = Utf16CString.FromPointer(pAlpha1);
            var mutAlpha2 = Utf16CString.FromPointer(pAlpha2);
            var mutBeta = Utf16CString.FromPointer(pBeta);
            var mutNull = Utf16CString.Null;

            Assert.Equal(1, roAlpha1.CompareTo((object?)null));
            Assert.Equal(0, roAlpha1.CompareTo((object)roAlpha2));
            Assert.True(roAlpha1.CompareTo((object)roBeta) < 0);
            Assert.True(roBeta.CompareTo((object)roAlpha1) > 0);
            Assert.True(roNull.CompareTo((object)roAlpha1) < 0);
            Assert.Throws<ArgumentException>(() => _ = roAlpha1.CompareTo((object)mutAlpha1));
            Assert.Throws<ArgumentException>(() => _ = roAlpha1.CompareTo("Alpha"));

            Assert.Equal(1, mutAlpha1.CompareTo((object?)null));
            Assert.Equal(0, mutAlpha1.CompareTo((object)mutAlpha2));
            Assert.True(mutAlpha1.CompareTo((object)mutBeta) < 0);
            Assert.True(mutBeta.CompareTo((object)mutAlpha1) > 0);
            Assert.True(mutNull.CompareTo((object)mutAlpha1) < 0);
            Assert.Throws<ArgumentException>(() => _ = mutAlpha1.CompareTo((object)roAlpha1));
            Assert.Throws<ArgumentException>(() => _ = mutAlpha1.CompareTo(99));

            Assert.Equal(0, mutAlpha1.CompareTo(roAlpha2));
            Assert.True(mutAlpha1.CompareTo(roBeta) < 0);

            Assert.True(roAlpha1.Equals((object)roAlpha2));
            Assert.True(roAlpha1.Equals((object)mutAlpha2));
            Assert.False(roAlpha1.Equals((object)mutBeta));
            Assert.False(roAlpha1.Equals((object?)null));
            Assert.False(roAlpha1.Equals("Alpha"));

            Assert.True(mutAlpha1.Equals((object)mutAlpha2));
            Assert.True(mutAlpha1.Equals((object)roAlpha2));
            Assert.False(mutAlpha1.Equals((object)roBeta));
            Assert.False(mutAlpha1.Equals((object?)null));
            Assert.False(mutAlpha1.Equals("Alpha"));

            var roUnicode = ReadOnlyUtf16CString.FromPointer(pUnicode);
            var mutUnicode = Utf16CString.FromPointer(pUnicode);
            Rune[] expectedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];

            Assert.Equal("AЯ🚀", CollectChars(roUnicode.EnumerateChars()));
            Assert.Equal("AЯ🚀", CollectChars(mutUnicode.EnumerateChars()));
            Assert.Equal(expectedRunes, CollectRunes(roUnicode.EnumerateRunes()));
            Assert.Equal(expectedRunes, CollectRunes(mutUnicode.EnumerateRunes()));

            var roDirectRunes = new List<Rune>();
            foreach (var r in roUnicode)
            {
                roDirectRunes.Add(r);
            }

            var mutDirectRunes = new List<Rune>();
            foreach (var r in mutUnicode)
            {
                mutDirectRunes.Add(r);
            }

            Assert.Equal(expectedRunes, roDirectRunes);
            Assert.Equal(expectedRunes, mutDirectRunes);

            Assert.True(CompareOperators(roAlpha1, roBeta, roAlpha2));
            Assert.True(CompareOperators(mutAlpha1, mutBeta, mutAlpha2));
            Assert.True(CrossEqualityOperators(mutAlpha1, roAlpha2, roBeta));
            Assert.True(roAlpha1 == mutAlpha2);
            Assert.False(roAlpha1 != mutAlpha2);
            Assert.True(roAlpha1 != mutBeta);
            Assert.False(roAlpha1 == mutBeta);
            Assert.True(roAlpha1 < mutBeta);
            Assert.True(mutAlpha1 <= roBeta);
            Assert.True(roBeta > mutAlpha1);
            Assert.True(mutBeta >= roAlpha1);

            var alphaSpan = "Alpha".AsSpan();
            string? nullStr = null;

            Assert.True(roAlpha1 == alphaSpan);
            Assert.False(roAlpha1 != alphaSpan);
            Assert.True(alphaSpan == roAlpha1);
            Assert.False(alphaSpan != roAlpha1);
            Assert.False(roNull == ReadOnlySpan<char>.Empty);
            Assert.True(roAlpha1 == "Alpha");
            Assert.False(roAlpha1 != "Alpha");
            Assert.True("Alpha" == roAlpha1);
            Assert.False("Alpha" != roAlpha1);
            Assert.True(roNull == nullStr);
            Assert.True(nullStr == roNull);
            Assert.False(roNull != nullStr);
            Assert.False(roAlpha1 == nullStr);
            Assert.False(roNull == string.Empty);

            Assert.True(mutAlpha1 == alphaSpan);
            Assert.False(mutAlpha1 != alphaSpan);
            Assert.True(alphaSpan == mutAlpha1);
            Assert.False(alphaSpan != mutAlpha1);
            Assert.False(mutNull == ReadOnlySpan<char>.Empty);
            Assert.True(mutAlpha1 == "Alpha");
            Assert.False(mutAlpha1 != "Alpha");
            Assert.True("Alpha" == mutAlpha1);
            Assert.False("Alpha" != mutAlpha1);
            Assert.True(mutNull == nullStr);
            Assert.True(nullStr == mutNull);
            Assert.False(mutNull != nullStr);
            Assert.False(mutAlpha1 == nullStr);
            Assert.False(mutNull == string.Empty);

            Span<char> cBuf = stackalloc char[8];
            Span<byte> bBuf = stackalloc byte[16];

            Assert.True(roUnicode.TryFormat(cBuf, out var cw) && cw == 4 && cBuf[..cw].SequenceEqual("AЯ🚀"));
            Assert.False(roUnicode.TryFormat(cBuf[..3], out _));
            Assert.True(roUnicode.TryFormat(bBuf, out var bw) && bw == 7);
            Assert.False(roUnicode.TryFormat(bBuf[..6], out _));
            Assert.Equal("AЯ🚀", FormatWithIFormattable(roUnicode));
            Assert.True(FormatWithISpanFormattable(roUnicode, cBuf, out cw) && cw == 4);
            Assert.True(FormatWithIUtf8SpanFormattable(roUnicode, bBuf, out bw) && bw == 7);

            Assert.True(mutUnicode.TryFormat(cBuf, out cw) && cw == 4);
            Assert.False(mutUnicode.TryFormat(cBuf[..3], out _));
            Assert.True(mutUnicode.TryFormat(bBuf, out bw) && bw == 7);
            Assert.False(mutUnicode.TryFormat(bBuf[..6], out _));
            Assert.Equal("AЯ🚀", FormatWithIFormattable(mutUnicode));
            Assert.True(FormatWithISpanFormattable(mutUnicode, cBuf, out cw) && cw == 4);
            Assert.True(FormatWithIUtf8SpanFormattable(mutUnicode, bBuf, out bw) && bw == 7);
        }

        Span<char> stackAlpha1 = stackalloc char[16];
        Span<char> stackAlpha2 = stackalloc char[16];
        Span<char> stackBeta = stackalloc char[16];
        Span<char> stackUnicode = stackalloc char[16];

        using var scopedAlpha1 = Utf16ScopedCString.FromString("Alpha", stackAlpha1);
        using var scopedAlpha2 = Utf16ScopedCString.FromString("Alpha", stackAlpha2);
        using var scopedBeta = Utf16ScopedCString.FromString("Beta", stackBeta);
        using var scopedUnicode = Utf16ScopedCString.FromString("AЯ🚀", stackUnicode);
        var scopedNull1 = Utf16ScopedCString.Null;
        var scopedNull2 = Utf16ScopedCString.Null;

        Assert.Equal("AЯ🚀", CollectChars(scopedUnicode.EnumerateChars()));
        Rune[] scopedRunes = [new Rune('A'), new Rune('Я'), new Rune(0x1F680)];
        Assert.Equal(scopedRunes, CollectRunes(scopedUnicode.EnumerateRunes()));

        var scopedDirectRunes = new List<Rune>();
        foreach (var r in scopedUnicode)
        {
            scopedDirectRunes.Add(r);
        }

        Assert.Equal(scopedRunes, scopedDirectRunes);

        Assert.True(scopedNull1 == scopedNull2);
        Assert.False(scopedNull1 != scopedNull2);
        Assert.Equal(0, scopedNull1.CompareTo(scopedNull2));
        Assert.True(scopedNull1 < scopedAlpha1);
        Assert.True(scopedAlpha1 > scopedNull1);
        Assert.True(scopedAlpha1 == scopedAlpha2);
        Assert.False(scopedAlpha1 != scopedAlpha2);
        Assert.True(scopedAlpha1 != scopedBeta);
        Assert.True(scopedAlpha1 < scopedBeta);
        Assert.True(scopedAlpha1 <= scopedBeta);
        Assert.True(scopedAlpha1 <= scopedAlpha2);
        Assert.True(scopedBeta > scopedAlpha1);
        Assert.True(scopedBeta >= scopedAlpha1);
        Assert.True(scopedAlpha1 >= scopedAlpha2);

        var spanAlpha = "Alpha".AsSpan();
        string? nullManaged = null;
        Assert.True(scopedAlpha1 == spanAlpha);
        Assert.False(scopedAlpha1 != spanAlpha);
        Assert.True(spanAlpha == scopedAlpha1);
        Assert.False(spanAlpha != scopedAlpha1);
        Assert.False(scopedNull1 == ReadOnlySpan<char>.Empty);

        Assert.True(scopedAlpha1 == "Alpha");
        Assert.False(scopedAlpha1 != "Alpha");
        Assert.True("Alpha" == scopedAlpha1);
        Assert.False("Alpha" != scopedAlpha1);
        Assert.True(scopedNull1 == nullManaged);
        Assert.True(nullManaged == scopedNull1);
        Assert.False(scopedNull1 != nullManaged);
        Assert.False(scopedAlpha1 == nullManaged);
        Assert.False(scopedNull1 == string.Empty);

        Span<char> scopedChars = stackalloc char[8];
        Span<byte> scopedBytes = stackalloc byte[16];
        Assert.True(scopedUnicode.TryFormat(scopedChars, out var scw) && scw == 4);
        Assert.False(scopedUnicode.TryFormat(scopedChars[..2], out _));
        Assert.True(scopedUnicode.TryFormat(scopedBytes, out var sbw) && sbw == 7);
        Assert.False(scopedUnicode.TryFormat(scopedBytes[..5], out _));
        Assert.Equal("AЯ🚀", FormatWithIFormattable(scopedUnicode));
        Assert.True(FormatWithISpanFormattable(scopedUnicode, scopedChars, out scw) && scw == 4);
        Assert.True(FormatWithIUtf8SpanFormattable(scopedUnicode, scopedBytes, out sbw) && sbw == 7);

        Span<char> tinyPinned16 = stackalloc char[3];
        using var remainderScoped16 = Utf16ScopedCString.FromUtf8Span("abcdef"u8, tinyPinned16);
        Assert.Equal("abcdef", remainderScoped16.ToString());
    }

    [Fact]
    public static void InlineCStringHelper_Utf8AndUtf16PointerWriteAndTruncate_RespectRuneAndSurrogateBoundaries()
    {
        InlineBuffer16<byte> utf8Buf = default;
        var srcUtf8 = "A🚀Я\0Extra"u8.ToArray();

        fixed (byte* pUtf8 = srcUtf8)
        {
            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointer(pUtf8, utf8Buf.AsSpan());
            Assert.Equal("A🚀Я", utf8Buf.AsNullTerminatedUtf8View().ToString());
            Assert.Equal((byte)0, utf8Buf[7]);
            Assert.Equal((byte)0, utf8Buf[15]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointer(ReadOnlyPtr<byte>.Null, utf8Buf.AsSpan());
            Assert.True(utf8Buf.AsNullTerminatedUtf8View().IsEmpty);
            Assert.Equal((byte)0, utf8Buf[0]);
            Assert.Equal((byte)0, utf8Buf[15]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLength(pUtf8, 5, utf8Buf.AsSpan());
            Assert.Equal("A🚀", utf8Buf.AsNullTerminatedUtf8View().ToString());

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLength(pUtf8, 0, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);

            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, 0, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);

            // Multi-byte UTF-8 rune boundary truncation: "A🚀" is [0x41, 0xF0, 0x9F, 0x9A, 0x80].
            // In a 4-byte buffer (maxByteLength == 3), incomplete 4-byte rune [0xF0, 0x9F] must NOT be split.
            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(pUtf8, utf8Buf.AsSpan(0, 4));
            Assert.Equal((byte)'A', utf8Buf[0]);
            Assert.Equal((byte)0, utf8Buf[1]);
            Assert.Equal((byte)0, utf8Buf[2]);
            Assert.Equal((byte)0, utf8Buf[3]);

            // 2-byte buffer (maxByteLength == 1) with leading 4-byte rune -> empty '\0' without split byte.
            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(pUtf8 + 1, utf8Buf.AsSpan(0, 2));
            Assert.Equal((byte)0, utf8Buf[0]);
            Assert.Equal((byte)0, utf8Buf[1]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte>.Null, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(pUtf8, 5, utf8Buf.AsSpan(0, 4));
            Assert.Equal((byte)'A', utf8Buf[0]);
            Assert.Equal((byte)0, utf8Buf[1]);
            Assert.Equal((byte)0, utf8Buf[3]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(pUtf8, 0, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);

            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, 0, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);
        }

        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, 2, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLength(ReadOnlyPtr<byte>.Null, -1, dst.AsSpan());
        });
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, 2, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<byte> dst = default;
            InlineCStringHelper.WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte>.Null, -1, dst.AsSpan());
        });
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointer(ReadOnlyPtr<byte>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte>.Null, Span<byte>.Empty));

        InlineBuffer16<char> utf16Buf = default;
        var srcUtf16 = "AB🚀Z\0Extra".ToCharArray();

        fixed (char* pUtf16 = srcUtf16)
        {
            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointer(pUtf16, utf16Buf.AsSpan());
            Assert.Equal("AB🚀Z", utf16Buf.AsNullTerminatedUtf16View().ToString());
            Assert.Equal('\0', utf16Buf[5]);
            Assert.Equal('\0', utf16Buf[15]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointer(ReadOnlyPtr<char>.Null, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);
            Assert.Equal('\0', utf16Buf[15]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLength(pUtf16, 4, utf16Buf.AsSpan());
            Assert.Equal("AB🚀", utf16Buf.AsNullTerminatedUtf16View().ToString());

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLength(pUtf16, 0, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, 0, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            // High-surrogate boundary truncation: "AB🚀" is ['A', 'B', '\uD83D', '\uDE80'].
            // In a 4-char buffer (maxCharLength == 3), unpaired high surrogate '\uD83D' must NOT remain.
            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(pUtf16, utf16Buf.AsSpan(0, 4));
            Assert.Equal('A', utf16Buf[0]);
            Assert.Equal('B', utf16Buf[1]);
            Assert.Equal('\0', utf16Buf[2]);
            Assert.Equal('\0', utf16Buf[3]);

            // 2-char buffer (maxCharLength == 1) starting at surrogate pair -> empty '\0'.
            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(pUtf16 + 2, utf16Buf.AsSpan(0, 2));
            Assert.Equal('\0', utf16Buf[0]);
            Assert.Equal('\0', utf16Buf[1]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerTruncated(ReadOnlyPtr<char>.Null, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pUtf16, 5, utf16Buf.AsSpan(0, 4));
            Assert.Equal('A', utf16Buf[0]);
            Assert.Equal('B', utf16Buf[1]);
            Assert.Equal('\0', utf16Buf[2]);
            Assert.Equal('\0', utf16Buf[3]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(pUtf16, 0, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, 0, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            // Cross-encoding pointer helpers: UTF-16 pointer -> UTF-8 buffer
            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16Pointer(pUtf16, utf8Buf.AsSpan());
            Assert.Equal("AB🚀Z", utf8Buf.AsNullTerminatedUtf8View().ToString());

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char>.Null, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(pUtf16, utf8Buf.AsSpan(0, 5));
            Assert.True(utf8Buf.AsReadOnlySpan(0, 2).SequenceEqual("AB"u8));
            Assert.Equal((byte)0, utf8Buf[2]);
            Assert.Equal((byte)0, utf8Buf[4]);

            utf8Buf.Fill(0xCC);
            InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char>.Null, utf8Buf.AsSpan());
            Assert.Equal((byte)0, utf8Buf[0]);
        }

        // Cross-encoding pointer helpers: UTF-8 pointer -> UTF-16 buffer
        var crossUtf8 = "AB🚀Z\0"u8.ToArray();
        fixed (byte* pCross8 = crossUtf8)
        {
            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8Pointer(pCross8, utf16Buf.AsSpan());
            Assert.Equal("AB🚀Z", utf16Buf.AsNullTerminatedUtf16View().ToString());

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte>.Null, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);

            // 4-char buffer (maxCharLength == 3): "AB🚀" requires 4 UTF-16 chars, so 🚀 is omitted cleanly.
            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(pCross8, utf16Buf.AsSpan(0, 4));
            Assert.Equal('A', utf16Buf[0]);
            Assert.Equal('B', utf16Buf[1]);
            Assert.Equal('\0', utf16Buf[2]);
            Assert.Equal('\0', utf16Buf[3]);

            utf16Buf.Fill('X');
            InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte>.Null, utf16Buf.AsSpan());
            Assert.Equal('\0', utf16Buf[0]);
        }

        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, 2, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLength(ReadOnlyPtr<char>.Null, -1, dst.AsSpan());
        });
        Assert.Throws<ArgumentNullException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, 2, dst.AsSpan());
        });
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            InlineBuffer16<char> dst = default;
            InlineCStringHelper.WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char>.Null, -1, dst.AsSpan());
        });
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointer(ReadOnlyPtr<char>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromPointerTruncated(ReadOnlyPtr<char>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char>.Null, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte>.Null, Span<char>.Empty));
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte>.Null, Span<char>.Empty));
    }

    [Fact]
    public static void InlineCStringHelper_CrossEncodingWriteTryWriteAndAtomicOverwrite_PreserveBufferOnFailure()
    {
        // WriteUtf16FromUtf8 (-> WriteUtf16FromUtf8NoEmbeddedNull) & WriteUtf16FromUtf8Truncated (-> WriteUtf16FromUtf8TruncatedNoEmbeddedNull)
        InlineBuffer16<char> charBuf16 = default;
        charBuf16.Fill('Z');
        InlineCStringHelper.WriteUtf16FromUtf8("Мир🚀\0Tail"u8, charBuf16.AsSpan());
        Assert.Equal("Мир🚀", charBuf16.AsNullTerminatedUtf16View().ToString());
        Assert.Equal('\0', charBuf16[5]);
        Assert.Equal('\0', charBuf16[15]);

        charBuf16.Fill('Z');
        InlineCStringHelper.WriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, charBuf16.AsSpan());
        Assert.Equal('\0', charBuf16[0]);

        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8("a"u8, Span<char>.Empty));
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

        charBuf16.Fill('Z');
        InlineCStringHelper.WriteUtf16FromUtf8Truncated("AB🚀CD"u8, charBuf16.AsSpan(0, 4));
        Assert.Equal('A', charBuf16[0]);
        Assert.Equal('B', charBuf16[1]);
        Assert.Equal('\0', charBuf16[2]);
        Assert.Equal('\0', charBuf16[3]);

        // 1-char destination (maxCharLength == 0) clears cleanly to '\0'.
        charBuf16.Fill('Z');
        InlineCStringHelper.WriteUtf16FromUtf8Truncated("ABC"u8, charBuf16.AsSpan(0, 1));
        Assert.Equal('\0', charBuf16[0]);
        Assert.Throws<ArgumentException>(static () => InlineCStringHelper.WriteUtf16FromUtf8Truncated("a"u8, Span<char>.Empty));

        // TryWriteUtf16FromUtf8
        Assert.False(InlineCStringHelper.TryWriteUtf16FromUtf8("a"u8, Span<char>.Empty));
        charBuf16.Fill('Z');
        Assert.True(InlineCStringHelper.TryWriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, charBuf16.AsSpan()));
        Assert.Equal('\0', charBuf16[0]);
        Assert.True(InlineCStringHelper.TryWriteUtf16FromUtf8("Привет\0Cut"u8, charBuf16.AsSpan()));
        Assert.Equal("Привет", charBuf16.AsNullTerminatedUtf16View().ToString());
        Assert.False(InlineCStringHelper.TryWriteUtf16FromUtf8("ABCD"u8, charBuf16.AsSpan(0, 4)));
        Assert.False(InlineCStringHelper.TryWriteUtf16FromUtf8("0123456789"u8, charBuf16.AsSpan(0, 3)));

        // TryOverwriteUtf16FromUtf8 & OverwriteUtf16FromUtf8: fast path, scratch path, and >128 large path, preserving contents on failure!
        InlineBuffer8<char> charBuf8 = default;
        InlineCStringHelper.WriteUtf16("KEEPME!", charBuf8.AsSpan());
        Assert.Equal("KEEPME!", charBuf8.AsNullTerminatedUtf16View().ToString());

        // Scratch failure (8 ASCII bytes > maxCharLength 7, <= 7 * 3) -> returns false, "KEEPME!" remains intact!
        Assert.False(InlineCStringHelper.TryOverwriteUtf16FromUtf8("12345678"u8, charBuf8.AsSpan()));
        Assert.Equal("KEEPME!", charBuf8.AsNullTerminatedUtf16View().ToString());

        // Fast-reject failure (> maxCharLength * 3) -> returns false, "KEEPME!" remains intact!
        Assert.False(InlineCStringHelper.TryOverwriteUtf16FromUtf8("0123456789012345678901234"u8, charBuf8.AsSpan()));
        Assert.Equal("KEEPME!", charBuf8.AsNullTerminatedUtf16View().ToString());

        // OverwriteUtf16FromUtf8 throws on overflow and preserves prior content!
        var overwrite16Threw = false;
        try
        {
            InlineCStringHelper.OverwriteUtf16FromUtf8("12345678"u8, charBuf8.AsSpan());
        }
        catch (ArgumentException)
        {
            overwrite16Threw = true;
        }

        Assert.True(overwrite16Threw);
        Assert.Equal("KEEPME!", charBuf8.AsNullTerminatedUtf16View().ToString());

        // Scratch success (12 UTF-8 bytes "Привет" -> 6 UTF-16 chars <= maxCharLength 7, with 12 > 7)
        Assert.True(InlineCStringHelper.TryOverwriteUtf16FromUtf8("Привет"u8, charBuf8.AsSpan()));
        Assert.Equal("Привет", charBuf8.AsNullTerminatedUtf16View().ToString());
        Assert.Equal('\0', charBuf8[6]);
        Assert.Equal('\0', charBuf8[7]);

        // Fast path success (utf8Value.Length <= maxCharLength)
        InlineCStringHelper.OverwriteUtf16FromUtf8("Hi!"u8, charBuf8.AsSpan());
        Assert.Equal("Hi!", charBuf8.AsNullTerminatedUtf16View().ToString());

        // Empty input & empty buffer on TryOverwriteUtf16FromUtf8
        Assert.False(InlineCStringHelper.TryOverwriteUtf16FromUtf8("a"u8, Span<char>.Empty));
        Assert.True(InlineCStringHelper.TryOverwriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, charBuf8.AsSpan()));
        Assert.Equal('\0', charBuf8[0]);

        // Large buffer path (maxCharLength > 128) on TryOverwriteUtf16FromUtf8
        InlineBuffer256<char> charBuf256 = default;
        InlineCStringHelper.WriteUtf16("PRESERVED_LARGE", charBuf256.AsSpan(0, 140));
        var ascii150 = Encoding.UTF8.GetBytes(new string('A', 150));
        Assert.False(InlineCStringHelper.TryOverwriteUtf16FromUtf8(ascii150, charBuf256.AsSpan(0, 140)));
        Assert.Equal("PRESERVED_LARGE", charBuf256.AsReadOnlySpan(0, 15).ToString());

        var cyrillic100 = Encoding.UTF8.GetBytes(new string('Я', 100));
        Assert.True(InlineCStringHelper.TryOverwriteUtf16FromUtf8(cyrillic100, charBuf256.AsSpan(0, 140)));
        Assert.Equal(new string('Я', 100), charBuf256.AsReadOnlySpan(0, 100).ToString());
        Assert.Equal('\0', charBuf256[100]);

        // TryOverwriteUtf8FromUtf16 & OverwriteUtf8FromUtf16: fast path, scratch path, and >256 large path, preserving contents on failure!
        InlineBuffer8<byte> byteBuf8 = default;
        InlineCStringHelper.WriteUtf8("STAY_OK"u8, byteBuf8.AsSpan());
        Assert.Equal("STAY_OK", byteBuf8.AsNullTerminatedUtf8View().ToString());

        // Scratch failure: 4 Cyrillic chars "ЯЯЯЯ" -> 8 UTF-8 bytes > maxByteLength 7 (while 4 <= 7 and 4 * 3 > 7)
        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromUtf16("ЯЯЯЯ".AsSpan(), byteBuf8.AsSpan()));
        Assert.Equal("STAY_OK", byteBuf8.AsNullTerminatedUtf8View().ToString());

        // Fast-reject failure: value.Length > maxByteLength
        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromUtf16("12345678".AsSpan(), byteBuf8.AsSpan()));
        Assert.Equal("STAY_OK", byteBuf8.AsNullTerminatedUtf8View().ToString());

        var overwrite8Threw = false;
        try
        {
            InlineCStringHelper.OverwriteUtf8FromUtf16("ЯЯЯЯ".AsSpan(), byteBuf8.AsSpan());
        }
        catch (ArgumentException)
        {
            overwrite8Threw = true;
        }

        Assert.True(overwrite8Threw);
        Assert.Equal("STAY_OK", byteBuf8.AsNullTerminatedUtf8View().ToString());

        // Scratch success: "ABCDEF" (6 chars <= 7, 6 * 3 = 18 > 7, 6 bytes <= 7)
        Assert.True(InlineCStringHelper.TryOverwriteUtf8FromUtf16("ABCDEF".AsSpan(), byteBuf8.AsSpan()));
        Assert.Equal("ABCDEF", byteBuf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal((byte)0, byteBuf8[6]);

        // Fast path success: value.Length * 3 <= maxByteLength (2 chars * 3 <= 7)
        InlineCStringHelper.OverwriteUtf8FromString("Я!", byteBuf8.AsSpan());
        Assert.Equal("Я!", byteBuf8.AsNullTerminatedUtf8View().ToString());

        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromUtf16("a".AsSpan(), Span<byte>.Empty));
        Assert.True(InlineCStringHelper.TryOverwriteUtf8FromString(null, byteBuf8.AsSpan()));
        Assert.Equal((byte)0, byteBuf8[0]);

        // Large buffer path (maxByteLength > 256) on TryOverwriteUtf8FromUtf16
        Span<byte> largeUtf8Buf = stackalloc byte[300];
        InlineCStringHelper.WriteUtf8("LARGE_INTACT"u8, largeUtf8Buf);
        Assert.False(InlineCStringHelper.TryOverwriteUtf8FromUtf16(new string('Я', 160).AsSpan(), largeUtf8Buf));
        Assert.True(largeUtf8Buf[..12].SequenceEqual("LARGE_INTACT"u8));

        Assert.True(InlineCStringHelper.TryOverwriteUtf8FromUtf16(new string('A', 120).AsSpan(), largeUtf8Buf));
        Assert.Equal((byte)'A', largeUtf8Buf[119]);
        Assert.Equal((byte)0, largeUtf8Buf[120]);
    }

    [Fact]
    public static void InlineUtf8InterpolatedStringHandler_AllOverloadsCustomFormatterFallbacksAndOverflow_WorkCorrectly()
    {
        // 1. Direct exercise of literal, int, formatted int, aligned int, aligned+formatted int
        TestUtf8Buffer32 bufA = default;
        bufA.Storage.Fill(0xFE);
        var handlerA = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 4, formattedCount: 4, ref bufA, out var shouldAppendA);
        Assert.True(shouldAppendA);
        Assert.True(handlerA.AppendLiteral("v="));
        Assert.True(handlerA.AppendFormatted<int>(7));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(0x2A, "X4"));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(42, alignment: 6));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(0x2A, alignment: -6, "X2"));
        Assert.True(handlerA.Complete(out var writtenA));
        Assert.Equal("v=7|002A|    42|2A    ", bufA.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(22, writtenA);
        Assert.Equal((byte)0, bufA.Storage[writtenA]);
        Assert.Equal((byte)0, bufA.Storage[31]);

        // 2. Direct exercise of ReadOnlySpan<char>, ReadOnlySpan<byte>, string, and object overloads (with alignment & format)
        TestUtf8Buffer32 bufB = default;
        var handlerB = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 8, ref bufB, CultureInfo.InvariantCulture, out var shouldAppendB);
        Assert.True(shouldAppendB);
        Assert.True(handlerB.AppendFormatted("ab".AsSpan()));
        Assert.True(handlerB.AppendFormatted("c".AsSpan(), alignment: 3, format: "G"));
        Assert.True(handlerB.AppendFormatted("u8"u8));
        Assert.True(handlerB.AppendFormatted("z"u8, alignment: -3, format: "G"));
        Assert.True(handlerB.AppendFormatted("S"));
        Assert.True(handlerB.AppendFormatted((string?)null));
        Assert.True(handlerB.AppendFormatted("T", alignment: 2, format: null));
        Assert.True(handlerB.AppendFormatted((object)new PlainLabel("Obj"), alignment: 4, format: "F"));
        Assert.True(handlerB.AppendFormatted((object?)null, alignment: 2, format: null));
        Assert.True(handlerB.Complete(out var writtenB));
        Assert.Equal("ab  cu8z  S T Obj  ", bufB.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(19, writtenB);

        // 3. Custom ICustomFormatter IFormatProvider across overloads
        TestUtf8Buffer32 bufCustom = default;
        var customProvider = new BracketCustomFormatter();
        var handlerCustom = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 4, ref bufCustom, customProvider, out var shouldAppendCustom);
        Assert.True(shouldAppendCustom);
        Assert.True(handlerCustom.AppendFormatted<int>(15, "X"));
        Assert.True(handlerCustom.AppendFormatted("sp".AsSpan(), alignment: 0, format: "C"));
        Assert.True(handlerCustom.AppendFormatted("st", alignment: 0, format: "S"));
        Assert.True(handlerCustom.AppendFormatted((object)new PlainLabel("ob"), alignment: 0, format: "O"));
        Assert.True(handlerCustom.Complete(out var writtenCustom));
        Assert.Equal("[X:15][C:sp][S:st][O:ob]", bufCustom.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(24, writtenCustom);

        // 4. Non-IUtf8SpanFormattable fallbacks: ISpanFormattable-only (stack & ArrayPool >256), IFormattable-only, and NullToStringLabel
        TestUtf8Buffer32 bufFallback = default;
        var handlerFallback = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 3, ref bufFallback, out _);
        Assert.True(handlerFallback.AppendFormatted(new SpanOnlyLabel("sp"), "F1"));
        Assert.True(handlerFallback.AppendLiteral("/"));
        Assert.True(handlerFallback.AppendFormatted(new FormattableOnlyLabel("fm"), "F2"));
        Assert.True(handlerFallback.AppendFormatted(new NullToStringLabel()));
        Assert.True(handlerFallback.Complete(out var writtenFallback));
        Assert.Equal("sp:F1/fm(F2)", bufFallback.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(12, writtenFallback);

        var buf600 = new TestUtf8Buffer600(600);
        var longText300 = new string('Q', 300);
        var handlerPool = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer600>(literalLength: 0, formattedCount: 1, ref buf600, out var shouldAppendPool);
        Assert.True(shouldAppendPool);
        Assert.True(handlerPool.AppendFormatted(new SpanOnlyLabel(longText300)));
        Assert.True(handlerPool.Complete(out var writtenPool));
        Assert.Equal(300, writtenPool);
        Assert.Equal((byte)'Q', buf600.AsBufferSpan()[299]);
        Assert.Equal((byte)0, buf600.AsBufferSpan()[300]);

        // Embedded null truncation on Complete
        TestUtf8Buffer16 bufEmbeddedNull = default;
        var handlerNull = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 7, formattedCount: 0, ref bufEmbeddedNull, out _);
        Assert.True(handlerNull.AppendLiteral("abc\0def"));
        Assert.True(handlerNull.Complete(out var writtenNull));
        Assert.Equal(3, writtenNull);
        Assert.Equal("abc", bufEmbeddedNull.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal((byte)0, bufEmbeddedNull.Storage[3]);
        Assert.Equal((byte)0, bufEmbeddedNull.Storage[4]);

        // 5. Empty buffer, initial literal overflow, and mid-interpolation overflow returning false & clearing buffer
        TestUtf8EmptyBuffer emptyBuf = default;
        var emptyHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8EmptyBuffer>(0, 0, ref emptyBuf, out var shouldAppendEmpty);
        Assert.False(shouldAppendEmpty);
        Assert.False(emptyHandler.Complete(out var emptyWritten));
        Assert.Equal(0, emptyWritten);

        TestUtf8EmptyBuffer emptyBufWithProvider = default;
        var emptyProviderHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8EmptyBuffer>(0, 0, ref emptyBufWithProvider, customProvider, out var shouldAppendEmptyProvider);
        Assert.False(shouldAppendEmptyProvider);
        Assert.False(emptyProviderHandler.Complete(out _));

        TestUtf8Buffer16 initOverflowBuf = default;
        initOverflowBuf.Storage.Fill(0xAA);
        var initOverflowHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 16, formattedCount: 0, ref initOverflowBuf, out var shouldAppendInitOverflow);
        Assert.False(shouldAppendInitOverflow);
        Assert.False(initOverflowHandler.Complete(out var initOverflowWritten));
        Assert.Equal(0, initOverflowWritten);
        Assert.Equal((byte)0, initOverflowBuf.Storage[0]);

        TestUtf8Buffer16 midOverflowBuf = default;
        midOverflowBuf.Storage.Fill(0xBB);
        var midHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 10, formattedCount: 2, ref midOverflowBuf, out var shouldAppendMid);
        Assert.True(shouldAppendMid);
        Assert.True(midHandler.AppendLiteral("0123456789"));
        Assert.False(midHandler.AppendFormatted<int>(123456789));
        Assert.False(midHandler.AppendLiteral("ignored"));
        Assert.False(midHandler.AppendFormatted("ignored"));
        Assert.False(midHandler.AppendFormatted("ignored"u8));
        Assert.False(midHandler.Complete(out var midWritten));
        Assert.Equal(0, midWritten);
        Assert.Equal((byte)0, midOverflowBuf.Storage[0]);
        Assert.Equal((byte)0, midOverflowBuf.Storage[15]);

        // Alignment padding overflow mid-interpolation
        TestUtf8Buffer16 alignOverflowBuf = default;
        var alignHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 1, ref alignOverflowBuf, out _);
        Assert.False(alignHandler.AppendFormatted("abc"u8, alignment: 20));
        Assert.False(alignHandler.Complete(out var alignWritten));
        Assert.Equal(0, alignWritten);

        // Extension TryWrite integration (with & without provider)
        TestUtf8Buffer32 extBuf = default;
        Assert.True(extBuf.TryWrite($"Hex={0x2A:X4}", out var extWritten));
        Assert.Equal(8, extWritten);
        Assert.Equal("Hex=002A", extBuf.Storage.AsNullTerminatedUtf8View().ToString());

        Assert.True(extBuf.TryWrite(customProvider, $"P={7:D}", out var extProvWritten));
        Assert.Equal(7, extProvWritten);
        Assert.Equal("P=[D:7]", extBuf.Storage.AsNullTerminatedUtf8View().ToString());
    }

    [Fact]
    public static void InlineUtf16InterpolatedStringHandler_AllOverloadsCustomFormatterFallbacksAndOverflow_WorkCorrectly()
    {
        // 1. Direct exercise of literal, int, formatted int, aligned int, aligned+formatted int
        TestUtf16Buffer32 bufA = default;
        bufA.Storage.Fill('~');
        var handlerA = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 4, formattedCount: 4, ref bufA, out var shouldAppendA);
        Assert.True(shouldAppendA);
        Assert.True(handlerA.AppendLiteral("v="));
        Assert.True(handlerA.AppendFormatted<int>(7));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(0x2A, "X4"));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(42, alignment: 6));
        Assert.True(handlerA.AppendLiteral("|"));
        Assert.True(handlerA.AppendFormatted<int>(0x2A, alignment: -6, "X2"));
        Assert.True(handlerA.Complete(out var writtenA));
        Assert.Equal("v=7|002A|    42|2A    ", bufA.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(22, writtenA);
        Assert.Equal('\0', bufA.Storage[writtenA]);
        Assert.Equal('\0', bufA.Storage[31]);

        // 2. Direct exercise of ReadOnlySpan<char>, string, and object overloads (with alignment & format)
        TestUtf16Buffer32 bufB = default;
        var handlerB = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 0, formattedCount: 7, ref bufB, CultureInfo.InvariantCulture, out var shouldAppendB);
        Assert.True(shouldAppendB);
        Assert.True(handlerB.AppendFormatted("ab".AsSpan()));
        Assert.True(handlerB.AppendFormatted("c".AsSpan(), alignment: 3, format: null));
        Assert.True(handlerB.AppendFormatted("S"));
        Assert.True(handlerB.AppendFormatted((string?)null));
        Assert.True(handlerB.AppendFormatted("T", alignment: -3, format: null));
        Assert.True(handlerB.AppendFormatted((object)new PlainLabel("Obj"), alignment: 4, format: "F"));
        Assert.True(handlerB.AppendFormatted((object)0x2A, alignment: -4, format: "X2"));
        Assert.True(handlerB.Complete(out var writtenB));
        Assert.Equal("ab  cST   Obj2A  ", bufB.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(17, writtenB);

        // 3. Custom ICustomFormatter IFormatProvider
        TestUtf16Buffer32 bufCustom = default;
        var customProvider = new BracketCustomFormatter();
        var handlerCustom = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 0, formattedCount: 3, ref bufCustom, customProvider, out var shouldAppendCustom);
        Assert.True(shouldAppendCustom);
        Assert.True(handlerCustom.AppendFormatted<int>(15, "X"));
        Assert.True(handlerCustom.AppendFormatted("st", alignment: 0, format: "S"));
        Assert.True(handlerCustom.AppendFormatted((object)new PlainLabel("ob"), alignment: 0, format: "O"));
        Assert.True(handlerCustom.Complete(out var writtenCustom));
        Assert.Equal("[X:15][S:st][O:ob]", bufCustom.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(18, writtenCustom);

        // 4. Embedded null truncation on Complete
        TestUtf16Buffer16 bufEmbeddedNull = default;
        var handlerNull = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 7, formattedCount: 0, ref bufEmbeddedNull, out _);
        Assert.True(handlerNull.AppendLiteral("abc\0def"));
        Assert.True(handlerNull.Complete(out var writtenNull));
        Assert.Equal(3, writtenNull);
        Assert.Equal("abc", bufEmbeddedNull.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal('\0', bufEmbeddedNull.Storage[3]);
        Assert.Equal('\0', bufEmbeddedNull.Storage[4]);

        // 5. Empty buffer, initial literal overflow, and mid-interpolation overflow returning false & clearing buffer
        TestUtf16EmptyBuffer emptyBuf = default;
        var emptyHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16EmptyBuffer>(0, 0, ref emptyBuf, out var shouldAppendEmpty);
        Assert.False(shouldAppendEmpty);
        Assert.False(emptyHandler.Complete(out var emptyWritten));
        Assert.Equal(0, emptyWritten);

        TestUtf16EmptyBuffer emptyBufWithProvider = default;
        var emptyProviderHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16EmptyBuffer>(0, 0, ref emptyBufWithProvider, customProvider, out var shouldAppendEmptyProvider);
        Assert.False(shouldAppendEmptyProvider);
        Assert.False(emptyProviderHandler.Complete(out _));

        TestUtf16Buffer16 initOverflowBuf = default;
        initOverflowBuf.Storage.Fill('Z');
        var initOverflowHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 16, formattedCount: 0, ref initOverflowBuf, out var shouldAppendInitOverflow);
        Assert.False(shouldAppendInitOverflow);
        Assert.False(initOverflowHandler.Complete(out var initOverflowWritten));
        Assert.Equal(0, initOverflowWritten);
        Assert.Equal('\0', initOverflowBuf.Storage[0]);

        TestUtf16Buffer16 midOverflowBuf = default;
        midOverflowBuf.Storage.Fill('Y');
        var midHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 10, formattedCount: 2, ref midOverflowBuf, out var shouldAppendMid);
        Assert.True(shouldAppendMid);
        Assert.True(midHandler.AppendLiteral("0123456789"));
        Assert.False(midHandler.AppendFormatted<int>(123456789));
        Assert.False(midHandler.AppendLiteral("ignored"));
        Assert.False(midHandler.AppendFormatted("ignored"));
        Assert.False(midHandler.AppendFormatted("ignored".AsSpan()));
        Assert.False(midHandler.Complete(out var midWritten));
        Assert.Equal(0, midWritten);
        Assert.Equal('\0', midOverflowBuf.Storage[0]);
        Assert.Equal('\0', midOverflowBuf.Storage[15]);

        // Extension TryWrite integration (with & without provider)
        TestUtf16Buffer32 extBuf = default;
        Assert.True(extBuf.TryWrite($"Hex={0x2A:X4}", out var extWritten));
        Assert.Equal(8, extWritten);
        Assert.Equal("Hex=002A", extBuf.Storage.AsNullTerminatedUtf16View().ToString());

        Assert.True(extBuf.TryWrite(customProvider, $"P={7:D}", out var extProvWritten));
        Assert.Equal(7, extProvWritten);
        Assert.Equal("P=[D:7]", extBuf.Storage.AsNullTerminatedUtf16View().ToString());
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

    private static string CollectChars(Utf16CharEnumerator enumerator)
    {
        var builder = new StringBuilder();
        foreach (var ch in enumerator)
        {
            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static Rune[] CollectRunes(Utf8RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list.ToArray();
    }

    private static Rune[] CollectRunes(Utf16RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list.ToArray();
    }

    private static string FormatWithIFormattable<T>(T value, string? format = null, IFormatProvider? provider = null) where T : IFormattable, allows ref struct => value.ToString(format, provider);

    private static bool FormatWithISpanFormattable<T>(T value, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, format, provider);

    private static bool FormatWithIUtf8SpanFormattable<T>(T value, Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(utf8Destination, out bytesWritten, format, provider);

    private static T ParseWithIParsable<T>(string s, IFormatProvider? provider = null) where T : IParsable<T> => T.Parse(s, provider);

    private static bool TryParseWithIParsable<T>(string? s, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null) where T : IParsable<T> => T.TryParse(s, provider, out result);

    private static T ParseWithISpanParsable<T>(ReadOnlySpan<char> s, IFormatProvider? provider = null) where T : ISpanParsable<T> => T.Parse(s, provider);

    private static bool TryParseWithISpanParsable<T>(ReadOnlySpan<char> s, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null) where T : ISpanParsable<T> => T.TryParse(s, provider, out result);

    private static T ParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider = null) where T : IUtf8SpanParsable<T> => T.Parse(utf8Text, provider);

    private static bool TryParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, [MaybeNullWhen(false)] out T result, IFormatProvider? provider = null) where T : IUtf8SpanParsable<T> => T.TryParse(utf8Text, provider, out result);

    private static bool CompareOperators<T>(T lesser, T greater, T lesserCopy) where T : IComparisonOperators<T, T, bool> => lesser < greater &&
        lesser <= greater &&
        lesser <= lesserCopy &&
        greater > lesser &&
        greater >= lesser &&
        greater >= lesserCopy &&
        lesser == lesserCopy &&
        lesser != greater;

    private static bool CrossEqualityOperators<TLeft, TRight>(TLeft left, TRight equalRight, TRight differentRight) where TLeft : IEqualityOperators<TLeft, TRight, bool> => left == equalRight &&
        !(left != equalRight) &&
        left != differentRight &&
        !(left == differentRight);

    private struct TestUtf8EmptyBuffer : IInlineUtf8Buffer
    {
        public Span<byte> AsBufferSpan() => default;
    }

    private struct TestUtf8Buffer16 : IInlineUtf8Buffer
    {
        public InlineBuffer16<byte> Storage;

        [UnscopedRef]
        public Span<byte> AsBufferSpan() => Storage.AsSpan();
    }

    private struct TestUtf8Buffer32 : IInlineUtf8Buffer
    {
        public InlineBuffer32<byte> Storage;

        [UnscopedRef]
        public Span<byte> AsBufferSpan() => Storage.AsSpan();
    }

    private readonly struct TestUtf8Buffer600 : IInlineUtf8Buffer
    {
        private readonly byte[] _storage;

        public TestUtf8Buffer600(int capacity) => _storage = new byte[capacity];

        public Span<byte> AsBufferSpan() => _storage;
    }

    private struct TestUtf16EmptyBuffer : IInlineUtf16Buffer
    {
        public Span<char> AsBufferSpan() => default;
    }

    private struct TestUtf16Buffer16 : IInlineUtf16Buffer
    {
        public InlineBuffer16<char> Storage;

        [UnscopedRef]
        public Span<char> AsBufferSpan() => Storage.AsSpan();
    }

    private struct TestUtf16Buffer32 : IInlineUtf16Buffer
    {
        public InlineBuffer32<char> Storage;

        [UnscopedRef]
        public Span<char> AsBufferSpan() => Storage.AsSpan();
    }

    private readonly struct SpanOnlyLabel : ISpanFormattable
    {
        private readonly string _text;

        public SpanOnlyLabel(string text) => _text = text;

        public override string ToString() => _text;

        public string ToString(string? format, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"{_text}:{format}" : _text;

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var formatted = format.IsEmpty ? _text : $"{_text}:{format}";
            if (!formatted.AsSpan().TryCopyTo(destination))
            {
                charsWritten = 0;
                return false;
            }

            charsWritten = formatted.Length;
            return true;
        }
    }

    private readonly struct FormattableOnlyLabel : IFormattable
    {
        private readonly string _text;

        public FormattableOnlyLabel(string text) => _text = text;

        public override string ToString() => _text;

        public string ToString(string? format, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"{_text}({format})" : _text;
    }

    private sealed class PlainLabel
    {
        private readonly string _text;

        public PlainLabel(string text) => _text = text;

        public override string ToString() => _text;
    }

    private sealed class NullToStringLabel
    {
        public override string? ToString() => null;
    }

    private sealed class BracketCustomFormatter : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string? format, object? arg, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"[{format}:{arg}]" : $"[{arg}]";
    }
}
