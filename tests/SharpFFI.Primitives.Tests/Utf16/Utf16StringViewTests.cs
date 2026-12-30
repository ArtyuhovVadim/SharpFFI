using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class Utf16StringViewTests
{
    private static readonly int[] HashLengthBuckets =
    [
        0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 12, 15, 16, 17, 24, 31, 32, 33, 40, 48, 63, 64, 65, 96, 127, 128
    ];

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
        Utf16StringView defaultView = default;
        var emptyView = Utf16StringView.Empty;

        // Assert
        Assert.True(defaultView.IsEmpty);
        Assert.Equal(0, defaultView.Length);
        Assert.Empty(defaultView.ToString());
        Assert.True(emptyView.IsEmpty);
        Assert.Equal(0, emptyView.Length);
        Assert.Empty(emptyView.ToString());
    }

    [Fact]
    public void FromUtf16Span_AndFromPointerLength_PreserveEmbeddedNullCharacters()
    {
        // Arrange
        char* ptr = stackalloc char[] { 'a', '\0', 'b', '\0' };
        var span = new Span<char>(ptr, 3);

        // Act
        var fromSpan = Utf16StringView.FromUtf16Span(span);
        var fromPtrLen = Utf16StringView.FromPointerLength(ptr, 3);
        var fromUntypedPtrLen = Utf16StringView.FromPointerLength(Ptr.FromPointer(ptr).Cast<char>(), 3);

        // Assert
        Assert.Equal(3, fromSpan.Length);
        Assert.Equal('\0', fromSpan[1]);
        Assert.Equal(3, fromPtrLen.Length);
        Assert.Equal('\0', fromPtrLen[1]);
        Assert.Equal(3, fromUntypedPtrLen.Length);
        Assert.Equal('b', fromUntypedPtrLen[2]);
    }

    [Fact]
    public void FromPointer_AndFromUtf16CString_ScanUpToFirstNullTerminatorAndHandleNull()
    {
        // Arrange
        char* buffer = stackalloc char[] { 'a', '\0', 'b', '\0' };
        var cstr = Utf16CString.FromPointer(buffer);

        // Act
        var fromRawNull = Utf16StringView.FromPointer((char*)null);
        var fromTypedNull = Utf16StringView.FromPointer(Ptr<char>.Null);
        var fromNullCstr = Utf16StringView.FromUtf16CString(Utf16CString.Null);
        var fromPtr = Utf16StringView.FromPointer(buffer);
        var fromCstr = Utf16StringView.FromUtf16CString(cstr);

        // Assert
        Assert.True(fromRawNull.IsEmpty);
        Assert.True(fromTypedNull.IsEmpty);
        Assert.True(fromNullCstr.IsEmpty);
        Assert.Equal(1, fromPtr.Length);
        Assert.Equal('a', fromPtr[0]);
        Assert.Equal(1, fromCstr.Length);
        Assert.Equal('a', fromCstr[0]);
    }

    [Fact]
    public void IsAscii_EmptyAsciiCyrillicAndEmoji_ReturnsExpected()
    {
        // Arrange
        Span<char> asciiBuf = "Hello_123!".ToCharArray();
        Span<char> cyrillicBuf = "Привет".ToCharArray();
        Span<char> emojiBuf = "🚀".ToCharArray();

        // Act
        var emptyAscii = Utf16StringView.Empty.IsAscii;
        var asciiValid = Utf16StringView.FromUtf16Span(asciiBuf).IsAscii;
        var cyrillicValid = Utf16StringView.FromUtf16Span(cyrillicBuf).IsAscii;
        var emojiValid = Utf16StringView.FromUtf16Span(emojiBuf).IsAscii;

        // Assert
        Assert.True(emptyAscii);
        Assert.True(asciiValid);
        Assert.False(cyrillicValid);
        Assert.False(emojiValid);
    }

    [Fact]
    public void IsValidUtf16_WellFormedShortAndSimdBuffersWithSurrogateRuns_ReturnsTrue()
    {
        // Arrange
        string[] validInputs =
        [
            "",
            "abc",
            "😀🚀🔥",
            new string('a', 10) + "😀🚀",
            new string('b', 20) + "😀🚀🔥xy",
            new string('c', 75) + "😀🚀🔥short_gap😀🚀" + new string('d', 75) + "🔥",
            new string('e', 80) + "😀🚀🔥" + new string('f', 80)
        ];

        // Act
        var allValid = Utf16StringView.Empty.IsValidUtf16;
        foreach (var input in validInputs)
        {
            var chars = input.ToCharArray();
            if (!Utf16StringView.FromUtf16Span(chars).IsValidUtf16)
            {
                allValid = false;
            }
        }

        // Assert
        Assert.True(allValid);
    }

    [Fact]
    public void IsValidUtf16_UnpairedSurrogatesAcrossShortAndSimdBuffers_ReturnsFalse()
    {
        // Arrange
        var longPrefix = new string('x', 76);
        var longSuffix = new string('y', 40);
        char[][] invalidBuffers =
        [
            ['\uD83D'],
            ['\uDE00'],
            ['A', '\uD83D'],
            ['\uDE80', 'B'],
            ['\uD83D', 'A'],
            ['\uDE00', '\uD83D'],
            ['\uD83D', '\uD83D', '\uDE00'],
            ['\uD83D', '\uDE80', '\uDC00'],
            (new string('a', 10) + "\uD83D").ToCharArray(),
            (new string('b', 22) + "\uDE80tail").ToCharArray(),
            (longPrefix + "\uD83D").ToCharArray(),
            (longPrefix + "\uD83D" + longSuffix).ToCharArray(),
            (longPrefix + "\uDE80" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥\uD83D" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥\uDE80" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥" + longPrefix + "\uD83D").ToCharArray(),
            (longPrefix + "😀🚀🔥" + longPrefix + "\uDE80end").ToCharArray()
        ];

        // Act
        var anyValid = false;
        foreach (var invalid in invalidBuffers)
        {
            if (Utf16StringView.FromUtf16Span(invalid).IsValidUtf16)
            {
                anyValid = true;
            }
        }

        // Assert
        Assert.False(anyValid);
    }

    [Fact]
    public void Indexers_Fill_AndClear_MutateUnderlyingBuffer()
    {
        // Arrange
        char[] array = ['a', 'b', 'c', 'd'];
        var view = Utf16StringView.FromUtf16Span(array);

        // Act
        view[0] = 'z';
        view[^1] = '!';
        var mutatedSnapshot = view.ToString();
        var rangeSlice = view[1..3].ToString();
        view.Fill('x');
        var filledSnapshot = view.ToString();
        view.Clear();

        // Assert
        Assert.Equal("zbc!", mutatedSnapshot);
        Assert.Equal("bc", rangeSlice);
        Assert.Equal("xxxx", filledSnapshot);
        Assert.All(array, static ch => Assert.Equal('\0', ch));
    }

    [Fact]
    public void Slice_ValidStartAndLength_ReturnsExpectedSubViews()
    {
        // Arrange
        char[] array = ['h', 'e', 'l', 'l', 'o'];
        var view = Utf16StringView.FromUtf16Span(array);

        // Act
        var tail = view.Slice(1);
        var middle = view.Slice(1, 2);
        var emptyAtEnd = view.Slice(5, 0);

        // Assert
        Assert.Equal(4, tail.Length);
        Assert.Equal("ello", tail.ToString());
        Assert.Equal("el", middle.ToString());
        Assert.True(emptyAtEnd.IsEmpty);
    }

    [Fact]
    public void Slice_InvalidBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        char[] array = ['h', 'e', 'l', 'l', 'o'];

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf16StringView.FromUtf16Span(array).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf16StringView.FromUtf16Span(array).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf16StringView.FromUtf16Span(array).Slice(2, 4));
    }

    [Fact]
    public void CopyTo_AndTryCopyTo_SpanAndViewDestinations_CopyOrReturnFalseWhenTooSmall()
    {
        // Arrange
        char[] source = ['a', 'b', 'c'];
        var srcView = Utf16StringView.FromUtf16Span(source);
        var dstLarger = new char[5];
        var dstEqualView = new char[3];
        var dstEqualSpan = new char[3];
        var dstSmaller = new char[2];

        // Act
        var tryLargerOk = srcView.TryCopyTo(Utf16StringView.FromUtf16Span(dstLarger));
        srcView.CopyTo(Utf16StringView.FromUtf16Span(dstEqualView));
        srcView.CopyTo(dstEqualSpan);
        var tryDefaultOk = srcView.TryCopyTo(default);
        var trySmallerViewOk = srcView.TryCopyTo(Utf16StringView.FromUtf16Span(dstSmaller));
        var trySmallerSpanOk = srcView.TryCopyTo(dstSmaller);

        // Assert
        Assert.True(tryLargerOk);
        Assert.True(dstLarger.AsSpan(0, 3).SequenceEqual(source));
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
        Assert.Throws<ArgumentException>(() => Utf16StringView.FromUtf16Span(source).CopyTo(Utf16StringView.FromUtf16Span(smaller)));
        Assert.Throws<ArgumentException>(() => Utf16StringView.FromUtf16Span(source).CopyTo(smaller));
    }

    [Fact]
    public void ToArray_AllocatesIndependentCharacterArray()
    {
        // Arrange
        char[] original = ['a', 'b', 'c'];
        var view = Utf16StringView.FromUtf16Span(original);

        // Act
        var copy = view.ToArray();
        copy[0] = 'z';

        // Assert
        Assert.Equal('a', view[0]);
        Assert.Equal('z', copy[0]);
    }

    [Fact]
    public void GetPinnableReference_FixedStatement_PinsBufferOrReturnsNullPointerForEmpty()
    {
        // Arrange
        Span<char> buffer = ['H', 'i'];
        var view = Utf16StringView.FromUtf16Span(buffer);
        nint expectedPtr;
        fixed (char* pBuf = buffer)
        {
            expectedPtr = (nint)pBuf;
        }

        // Act
        nint pinnedPtr;
        char firstChar;
        bool emptyIsNull;
        fixed (char* pView = view)
        fixed (char* pEmpty = Utf16StringView.Empty)
        {
            pinnedPtr = (nint)pView;
            firstChar = pView[0];
            pView[1] = 'o';
            emptyIsNull = pEmpty is null;
        }

        // Assert
        Assert.Equal(expectedPtr, pinnedPtr);
        Assert.Equal('H', firstChar);
        Assert.Equal("Ho", view.ToString());
        Assert.True(emptyIsNull);
    }

    [Fact]
    public void GetNullTerminatedLength_AndGetNullTerminatedHashCode_HandleNullTerminatedAndUnterminatedInputs()
    {
        // Arrange
        var zero = '\0';
        const string terminatedText = "Hello, World!\0Extra";
        char* pTerminated = stackalloc char[terminatedText.Length];
        terminatedText.AsSpan().CopyTo(new Span<char>(pTerminated, terminatedText.Length));
        var terminatedSpan = new ReadOnlySpan<char>(pTerminated, terminatedText.Length);
        var roPtr = ReadOnlyPtr.FromPointer(pTerminated).Cast<char>();
        var unterminatedSpan = "NoTerminator".AsSpan();

        // Act
        var nullRawLen = Utf16StringView.GetNullTerminatedLength((char*)null);
        var nullTypedLen = Utf16StringView.GetNullTerminatedLength(ReadOnlyPtr<char>.Null);
        var nullRawHash = Utf16StringView.GetNullTerminatedHashCode((char*)null);
        var nullTypedHash = Utf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr<char>.Null);
        var emptySpanLen = Utf16StringView.GetNullTerminatedLength(ReadOnlySpan<char>.Empty);
        var emptySpanHash = Utf16StringView.GetHashCode(ReadOnlySpan<char>.Empty);
        var emptyPtrHash = Utf16StringView.GetNullTerminatedHashCode(&zero);
        var ptrLen = Utf16StringView.GetNullTerminatedLength(pTerminated);
        var roPtrLen = Utf16StringView.GetNullTerminatedLength(roPtr);
        var spanTermLen = Utf16StringView.GetNullTerminatedLength(terminatedSpan);
        var expectedHash = Utf16CString.FromPointer(pTerminated).GetHashCode();
        var ptrHash = Utf16StringView.GetNullTerminatedHashCode(pTerminated);
        var roPtrHash = Utf16StringView.GetNullTerminatedHashCode(roPtr);
        var prefixSpanHash = Utf16StringView.GetHashCode(terminatedSpan[..13]);
        var unterminatedLen = Utf16StringView.GetNullTerminatedLength(unterminatedSpan);

        // Assert
        Assert.Equal(0, nullRawLen);
        Assert.Equal(0, nullTypedLen);
        Assert.Equal(0, nullRawHash);
        Assert.Equal(0, nullTypedHash);
        Assert.Equal(0, emptySpanLen);
        Assert.Equal(emptySpanHash, emptyPtrHash);
        Assert.Equal(13, ptrLen);
        Assert.Equal(13, roPtrLen);
        Assert.Equal(13, spanTermLen);
        Assert.Equal(expectedHash, ptrHash);
        Assert.Equal(expectedHash, roPtrHash);
        Assert.Equal(expectedHash, prefixSpanHash);
        Assert.Equal(unterminatedSpan.Length, unterminatedLen);
    }

    [Fact]
    public void GetHashCode_AcrossAllLengthBuckets_IsDeterministicCharSensitiveAndDistinguishesZeroRuns()
    {
        // Arrange
        var zeroHashes = new HashSet<int>();

        // Act
        var allSensitive = true;
        foreach (var len in HashLengthBuckets)
        {
            var bufA = new char[len];
            var bufB = new char[len];
            for (var i = 0; i < len; i++)
            {
                bufA[i] = (char)((i * 31 + 7) & 0x7FFF);
                bufB[i] = bufA[i];
            }

            var baseHash = Utf16StringView.GetHashCode(bufA);
            if (Utf16StringView.GetHashCode(bufB) != baseHash)
            {
                allSensitive = false;
            }

            for (var pos = 0; pos < len; pos++)
            {
                bufB[pos] ^= (char)1;
                if (Utf16StringView.GetHashCode(bufB) == baseHash)
                {
                    allSensitive = false;
                }

                bufB[pos] ^= (char)1;
            }

            zeroHashes.Add(Utf16StringView.GetHashCode(new char[len]));
        }

        // Assert
        Assert.True(allSensitive);
        Assert.Equal(HashLengthBuckets.Length, zeroHashes.Count);
    }

    [Fact]
    public void ToUtf8String_AndEnumerators_HandleUnicodeAndSurrogatePairs()
    {
        // Arrange
        const string sample = "AПривет€😀🚀";
        Span<char> buffer = sample.ToCharArray();
        var view = Utf16StringView.FromUtf16Span(buffer);
        var foreachRunes = new List<Rune>();

        // Act
        var utf8 = view.ToUtf8String();
        foreach (var rune in view)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(view.EnumerateRunes());
        var enumeratedChars = CollectChars(view.EnumerateChars());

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
        Span<char> chars = sample.ToCharArray();
        var view = Utf16StringView.FromUtf16Span(chars);
        Span<char> charDst = stackalloc char[32];
        Span<byte> utf8Dst = stackalloc byte[32];

        // Act
        var emptyUtf8Ok = Utf16StringView.Empty.TryFormat(Span<byte>.Empty, out var emptyWritten);
        var charOk = view.TryFormat(charDst, out var cw);
        var charFail = view.TryFormat(charDst[..4], out var cwFail);
        var allUtf8FailuresZero = true;
        foreach (var tooSmall in InsufficientUtf8Lengths)
        {
            if (view.TryFormat(utf8Dst[..tooSmall], out var failedBytes) || failedBytes != 0)
            {
                allUtf8FailuresZero = false;
            }
        }

        var utf8ExactOk = view.TryFormat(utf8Dst[..16], out var utf8ExactWritten);
        var formattableStr = FormatViaFormattable(view, "G", CultureInfo.InvariantCulture);
        var spanFormattableOk = TryFormatViaSpanFormattable(view, charDst, out var scw, default, CultureInfo.InvariantCulture);
        var spanFormattableFail = TryFormatViaSpanFormattable(view, charDst[..4], out var scwFail, default, null);
        var utf8FormattableOk = TryFormatViaUtf8SpanFormattable(view, utf8Dst, out var sbw, "G", CultureInfo.InvariantCulture);
        var utf8FormattableFail = TryFormatViaUtf8SpanFormattable(view, utf8Dst[..6], out var sbwFail, default, null);
        var utf16Interp = $"[{view}]";
        var utf8InterpOk = System.Text.Unicode.Utf8.TryWrite(utf8Dst, $"[{view}]", out var interpWritten);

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
        Assert.Equal($"[{sample}]", utf16Interp);
        Assert.True(utf8InterpOk);
        Assert.Equal($"[{sample}]", Encoding.UTF8.GetString(utf8Dst[..interpWritten]));
    }

    [Fact]
    public void ImplicitConversions_SpanReadOnlySpanAndReadOnlyView_RoundtripWithoutCopy()
    {
        // Arrange
        Span<char> span = stackalloc char[4];
        span[0] = 'k';

        // Act
        Utf16StringView view = span;
        Span<char> roundtripSpan = view;
        ReadOnlySpan<char> roSpan = view;
        ReadOnlyUtf16StringView roView = view;

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal('k', view[0]);
        Assert.Equal(4, roundtripSpan.Length);
        Assert.Equal('k', roundtripSpan[0]);
        Assert.Equal(4, roSpan.Length);
        Assert.Equal(4, roView.Length);
    }

    [Fact]
    public void Equals_AndCompareTo_MutableAndReadOnlyViewsAndAllowsRefStruct_ReturnExpected()
    {
        // Arrange
        Span<char> alphaA = "alpha".ToCharArray();
        Span<char> alphaB = "alpha".ToCharArray();
        Span<char> beta = "beta".ToCharArray();
        var mutAlphaA = Utf16StringView.FromUtf16Span(alphaA);
        var mutAlphaB = Utf16StringView.FromUtf16Span(alphaB);
        var mutBeta = Utf16StringView.FromUtf16Span(beta);
        ReadOnlyUtf16StringView roAlphaA = mutAlphaA;
        var roAlphaB = ReadOnlyUtf16StringView.FromUtf16Span(alphaB);
        ReadOnlyUtf16StringView roBeta = "beta";

        // Act
        var selfEq = mutAlphaA.Equals(mutAlphaA);
        var distinctEq = mutAlphaA.Equals(mutAlphaB);
        var diffEq = mutAlphaA.Equals(mutBeta);
        var roSameSpanEq = mutAlphaA.Equals(roAlphaA);
        var roDistinctEq = mutAlphaA.Equals(roAlphaB);
        var roDiffEq = mutAlphaA.Equals(roBeta);
        var genericEq = GenericEquals(mutAlphaA, mutAlphaB);
        var genericCmp = GenericCompare(mutAlphaA, mutBeta);
        var roLessCmp = mutAlphaA.CompareTo(roBeta);
        var roEqualCmp = mutAlphaA.CompareTo(roAlphaA);

        // Assert
        Assert.True(selfEq);
        Assert.True(distinctEq);
        Assert.False(diffEq);
        Assert.True(roSameSpanEq);
        Assert.True(roDistinctEq);
        Assert.False(roDiffEq);
        Assert.True(genericEq);
        Assert.True(genericCmp < 0);
        Assert.True(roLessCmp < 0);
        Assert.Equal(0, roEqualCmp);
    }

    [Fact]
    public void EqualityOperators_ViewsSpansAndManagedString_ReturnExpected()
    {
        // Arrange
        Span<char> alphaA = "alpha".ToCharArray();
        Span<char> alphaB = "alpha".ToCharArray();
        Span<char> beta = "beta".ToCharArray();
        var mutAlphaA = Utf16StringView.FromUtf16Span(alphaA);
        var mutAlphaB = Utf16StringView.FromUtf16Span(alphaB);
        var mutBeta = Utf16StringView.FromUtf16Span(beta);
        ReadOnlySpan<char> roSpanSame = mutAlphaA;
        ReadOnlyUtf16StringView roAlphaA = mutAlphaA;
        ReadOnlyUtf16StringView roBeta = "beta";
        string? nullStr = null;

        // Act
        var viewOps =
            (mutAlphaA == mutAlphaB) &&
            !(mutAlphaA != mutAlphaB) &&
            (mutAlphaA != mutBeta) &&
            !(mutAlphaA == mutBeta) &&
            (mutAlphaA == roAlphaA) &&
            !(mutAlphaA != roAlphaA) &&
            (roAlphaA == mutAlphaB) &&
            !(roAlphaA != mutAlphaB) &&
            (mutAlphaA != roBeta) &&
            (roBeta != mutAlphaA);

        var spanOps =
            (mutAlphaA == alphaA) &&
            (mutAlphaA == alphaB) &&
            !(mutAlphaA != alphaB) &&
            (alphaB == mutAlphaA) &&
            !(alphaB != mutAlphaA) &&
            (mutAlphaA != beta) &&
            (beta != mutAlphaA) &&
            (mutAlphaA == roSpanSame) &&
            (mutAlphaA == "alpha".AsSpan()) &&
            !(mutAlphaA != "alpha".AsSpan()) &&
            ("alpha".AsSpan() == mutAlphaA) &&
            !("alpha".AsSpan() != mutAlphaA) &&
            (mutAlphaA != "beta".AsSpan()) &&
            ("beta".AsSpan() != mutAlphaA);

        var stringOps =
            (mutAlphaA == "alpha") &&
            !(mutAlphaA != "alpha") &&
            ("alpha" == mutAlphaA) &&
            !("alpha" != mutAlphaA) &&
            (mutAlphaA != "beta") &&
            ("beta" != mutAlphaA) &&
            !(mutAlphaA == nullStr) &&
            (mutAlphaA != nullStr) &&
            !(nullStr == mutAlphaA) &&
            (nullStr != mutAlphaA) &&
            !(Utf16StringView.Empty == nullStr) &&
            (Utf16StringView.Empty == string.Empty);

        // Assert
        Assert.True(viewOps);
        Assert.True(spanOps);
        Assert.True(stringOps);
    }

    [Fact]
    public void ComparisonOperators_RelationalOrdering_ReturnsExpected()
    {
        // Arrange
        var alphaA = Utf16StringView.FromUtf16Span("alpha".ToCharArray());
        var alphaB = Utf16StringView.FromUtf16Span("alpha".ToCharArray());
        var beta = Utf16StringView.FromUtf16Span("beta".ToCharArray());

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
        Assert.Throws<NotSupportedException>(() => _ = Utf16StringView.Empty.Equals(nullTarget));
        Assert.Throws<NotSupportedException>(static () => _ = Utf16StringView.Empty.GetHashCode());
    }
}
