using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed class Utf8StringViewExtensionsTests
{
    private static readonly string[] AsciiBoundaryTokens = ["@", "A", "Z", "[", "\\", "_", "`", "a", "z", "{", "~"];

#if NET11_0_OR_GREATER
    private static readonly int[] NonAsciiWhiteSpaceCodePoints =
    [
        0x0085, 0x00A0, 0x1680,
        0x2000, 0x2001, 0x2002, 0x2003, 0x2004, 0x2005, 0x2006, 0x2007, 0x2008, 0x2009, 0x200A,
        0x2028, 0x2029, 0x202F, 0x205F, 0x3000
    ];
#endif

    private static bool MatchesBclOrdinalIgnoreCaseComparison(string left, string right)
    {
        var leftBytes = Encoding.UTF8.GetBytes(left);
        var rightBytes = Encoding.UTF8.GetBytes(right);
        var expectedCmp = Math.Sign(left.AsSpan().CompareTo(right.AsSpan(), StringComparison.OrdinalIgnoreCase));
        var expectedEq = left.AsSpan().Equals(right.AsSpan(), StringComparison.OrdinalIgnoreCase);

        var roView = ReadOnlyUtf8StringView.FromUtf8Span(leftBytes);
        var mutView = Utf8StringView.FromUtf8Span(leftBytes);

        return Math.Sign(roView.CompareTo(rightBytes, StringComparison.OrdinalIgnoreCase)) == expectedCmp
            && Math.Sign(mutView.CompareTo(rightBytes, StringComparison.OrdinalIgnoreCase)) == expectedCmp
            && roView.Equals(rightBytes, StringComparison.OrdinalIgnoreCase) == expectedEq
            && mutView.Equals(rightBytes, StringComparison.OrdinalIgnoreCase) == expectedEq;
    }

    private static bool MatchesBclOrdinalIgnoreCaseAffixes(string haystack, string needle)
    {
        var haystackUtf8 = Encoding.UTF8.GetBytes(haystack);
        var needleUtf8 = Encoding.UTF8.GetBytes(needle);
        var roView = ReadOnlyUtf8StringView.FromUtf8Span(haystackUtf8);
        var mutView = Utf8StringView.FromUtf8Span(haystackUtf8);

        var expectedStarts = haystack.AsSpan().StartsWith(needle.AsSpan(), StringComparison.OrdinalIgnoreCase);
        var expectedEnds = haystack.AsSpan().EndsWith(needle.AsSpan(), StringComparison.OrdinalIgnoreCase);

        return roView.StartsWith(needleUtf8, StringComparison.OrdinalIgnoreCase) == expectedStarts
            && mutView.StartsWith(needleUtf8, StringComparison.OrdinalIgnoreCase) == expectedStarts
            && roView.EndsWith(needleUtf8, StringComparison.OrdinalIgnoreCase) == expectedEnds
            && mutView.EndsWith(needleUtf8, StringComparison.OrdinalIgnoreCase) == expectedEnds;
    }

    private static List<string> CollectSplitRanges(ReadOnlyUtf8StringView view, MemoryExtensions.SpanSplitEnumerator<byte> splitEnumerator)
    {
        var items = new List<string>();
        foreach (var range in splitEnumerator)
        {
            items.Add(view[range].ToString());
        }

        return items;
    }

    [Fact]
    public void IndexOf_ByteAndSequenceWithAndWithoutComparer_FindsFirstOccurrence()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "Alpha_Beta_Alpha"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;

        // Act
        var roByte = ro.IndexOf((byte)'B');
        var mutByte = mut.IndexOf((byte)'B');
        var roByteCmp = ro.IndexOf((byte)'b', comparer);
        var mutByteCmp = mut.IndexOf((byte)'b', comparer);
        var roSeq = ro.IndexOf("Beta"u8);
        var mutSeq = mut.IndexOf("Beta"u8);
        var roSeqCmp = ro.IndexOf("BETA"u8, comparer);
        var mutSeqCmp = mut.IndexOf("BETA"u8, comparer);

        // Assert
        Assert.Equal(6, roByte);
        Assert.Equal(6, mutByte);
        Assert.Equal(6, roByteCmp);
        Assert.Equal(6, mutByteCmp);
        Assert.Equal(6, roSeq);
        Assert.Equal(6, mutSeq);
        Assert.Equal(6, roSeqCmp);
        Assert.Equal(6, mutSeqCmp);
    }

    [Fact]
    public void LastIndexOf_ByteAndSequenceWithAndWithoutComparer_HandlesAllSearchBranches()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "Alpha_Beta_Alpha_ax"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var shortView = ReadOnlyUtf8StringView.FromUtf8Span("ax"u8);

        // Act
        var roLastByte = ro.LastIndexOf((byte)'a');
        var mutLastByte = mut.LastIndexOf((byte)'a');
        var roLastByteCmp = ro.LastIndexOf((byte)'A', comparer);
        var mutLastByteCmp = mut.LastIndexOf((byte)'A', comparer);
        var roLastSeq = ro.LastIndexOf("Alpha"u8);
        var mutLastSeq = mut.LastIndexOf("Alpha"u8);
        var lastSeqNullCmp = ro.LastIndexOf("Alpha"u8, (IEqualityComparer<byte>?)null);
        var lastSeqDefaultCmp = mut.LastIndexOf("Alpha"u8, EqualityComparer<byte>.Default);
        var roLastSeqBacktracked = ro.LastIndexOf("ALPHA"u8, comparer);
        var mutLastSeqBacktracked = mut.LastIndexOf("ALPHA"u8, comparer);
        var emptyNeedleIdx = ro.LastIndexOf(ReadOnlySpan<byte>.Empty, comparer);
        var longerNeedleIdx = shortView.LastIndexOf("ALPHA"u8, comparer);
        var missingHeadIdx = ro.LastIndexOf("ZZ"u8, comparer);
        var headAtZeroTailMismatchIdx = shortView.LastIndexOf("AB"u8, comparer);

        // Assert
        Assert.Equal(17, roLastByte);
        Assert.Equal(17, mutLastByte);
        Assert.Equal(17, roLastByteCmp);
        Assert.Equal(17, mutLastByteCmp);
        Assert.Equal(11, roLastSeq);
        Assert.Equal(11, mutLastSeq);
        Assert.Equal(11, lastSeqNullCmp);
        Assert.Equal(11, lastSeqDefaultCmp);
        Assert.Equal(11, roLastSeqBacktracked);
        Assert.Equal(11, mutLastSeqBacktracked);
        Assert.Equal(buffer.Length, emptyNeedleIdx);
        Assert.Equal(-1, longerNeedleIdx);
        Assert.Equal(-1, missingHeadIdx);
        Assert.Equal(-1, headAtZeroTailMismatchIdx);
    }

    [Fact]
    public void IndexOfAny_TwoThreeSpanAndSearchValues_FindsFirstMatchingByte()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svDigits = SearchValues.Create("123"u8);

        // Act
        var twoBytes = (ro.IndexOfAny((byte)'b', (byte)'c'), mut.IndexOfAny((byte)'b', (byte)'c'));
        var twoBytesCmp = (ro.IndexOfAny((byte)'B', (byte)'C', comparer), mut.IndexOfAny((byte)'B', (byte)'C', comparer));
        var threeBytes = (ro.IndexOfAny((byte)'x', (byte)'c', (byte)'3'), mut.IndexOfAny((byte)'x', (byte)'c', (byte)'3'));
        var threeBytesCmp = (ro.IndexOfAny((byte)'X', (byte)'C', (byte)'3', comparer), mut.IndexOfAny((byte)'X', (byte)'C', (byte)'3', comparer));
        var spanBytes = (ro.IndexOfAny("xyz12"u8), mut.IndexOfAny("xyz12"u8));
        var spanBytesCmp = (ro.IndexOfAny("XYZC"u8, comparer), mut.IndexOfAny("XYZC"u8, comparer));
        var searchVals = (ro.IndexOfAny(svDigits), mut.IndexOfAny(svDigits));

        // Assert
        Assert.Equal((2, 2), twoBytes);
        Assert.Equal((2, 2), twoBytesCmp);
        Assert.Equal((4, 4), threeBytes);
        Assert.Equal((4, 4), threeBytesCmp);
        Assert.Equal((6, 6), spanBytes);
        Assert.Equal((4, 4), spanBytesCmp);
        Assert.Equal((6, 6), searchVals);
    }

    [Fact]
    public void LastIndexOfAny_TwoThreeSpanAndSearchValues_FindsLastMatchingByte()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svDigits = SearchValues.Create("123"u8);

        // Act
        var twoBytes = (ro.LastIndexOfAny((byte)'b', (byte)'c'), mut.LastIndexOfAny((byte)'b', (byte)'c'));
        var twoBytesCmp = (ro.LastIndexOfAny((byte)'B', (byte)'C', comparer), mut.LastIndexOfAny((byte)'B', (byte)'C', comparer));
        var threeBytes = (ro.LastIndexOfAny((byte)'x', (byte)'c', (byte)'1'), mut.LastIndexOfAny((byte)'x', (byte)'c', (byte)'1'));
        var threeBytesCmp = (ro.LastIndexOfAny((byte)'X', (byte)'C', (byte)'1', comparer), mut.LastIndexOfAny((byte)'X', (byte)'C', (byte)'1', comparer));
        var spanBytes = (ro.LastIndexOfAny("xyz23"u8), mut.LastIndexOfAny("xyz23"u8));
        var spanBytesCmp = (ro.LastIndexOfAny("XYZC"u8, comparer), mut.LastIndexOfAny("XYZC"u8, comparer));
        var searchVals = (ro.LastIndexOfAny(svDigits), mut.LastIndexOfAny(svDigits));

        // Assert
        Assert.Equal((12, 12), twoBytes);
        Assert.Equal((12, 12), twoBytesCmp);
        Assert.Equal((10, 10), threeBytes);
        Assert.Equal((10, 10), threeBytesCmp);
        Assert.Equal((8, 8), spanBytes);
        Assert.Equal((10, 10), spanBytesCmp);
        Assert.Equal((8, 8), searchVals);
    }

    [Fact]
    public void IndexOfAnyExcept_AllOverloads_FindsFirstNonMatchingByte()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC"u8);

        // Act
        var one = (ro.IndexOfAnyExcept((byte)'a'), mut.IndexOfAnyExcept((byte)'a'));
        var oneCmp = (ro.IndexOfAnyExcept((byte)'A', comparer), mut.IndexOfAnyExcept((byte)'A', comparer));
        var two = (ro.IndexOfAnyExcept((byte)'a', (byte)'b'), mut.IndexOfAnyExcept((byte)'a', (byte)'b'));
        var twoCmp = (ro.IndexOfAnyExcept((byte)'A', (byte)'B', comparer), mut.IndexOfAnyExcept((byte)'A', (byte)'B', comparer));
        var three = (ro.IndexOfAnyExcept((byte)'a', (byte)'b', (byte)'c'), mut.IndexOfAnyExcept((byte)'a', (byte)'b', (byte)'c'));
        var threeCmp = (ro.IndexOfAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer), mut.IndexOfAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer));
        var span = (ro.IndexOfAnyExcept("abc1"u8), mut.IndexOfAnyExcept("abc1"u8));
        var spanCmp = (ro.IndexOfAnyExcept("ABC1"u8, comparer), mut.IndexOfAnyExcept("ABC1"u8, comparer));
        var sv = (ro.IndexOfAnyExcept(svLetters), mut.IndexOfAnyExcept(svLetters));

        // Assert
        Assert.Equal((2, 2), one);
        Assert.Equal((2, 2), oneCmp);
        Assert.Equal((4, 4), two);
        Assert.Equal((4, 4), twoCmp);
        Assert.Equal((6, 6), three);
        Assert.Equal((6, 6), threeCmp);
        Assert.Equal((7, 7), span);
        Assert.Equal((7, 7), spanCmp);
        Assert.Equal((6, 6), sv);
    }

    [Fact]
    public void LastIndexOfAnyExcept_AllOverloads_FindsLastNonMatchingByte()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC"u8);

        // Act
        var one = (ro.LastIndexOfAnyExcept((byte)'A'), mut.LastIndexOfAnyExcept((byte)'A'));
        var oneCmp = (ro.LastIndexOfAnyExcept((byte)'a', comparer), mut.LastIndexOfAnyExcept((byte)'a', comparer));
        var two = (ro.LastIndexOfAnyExcept((byte)'A', (byte)'b'), mut.LastIndexOfAnyExcept((byte)'A', (byte)'b'));
        var twoCmp = (ro.LastIndexOfAnyExcept((byte)'a', (byte)'B', comparer), mut.LastIndexOfAnyExcept((byte)'a', (byte)'B', comparer));
        var three = (ro.LastIndexOfAnyExcept((byte)'A', (byte)'b', (byte)'c'), mut.LastIndexOfAnyExcept((byte)'A', (byte)'b', (byte)'c'));
        var threeCmp = (ro.LastIndexOfAnyExcept((byte)'a', (byte)'B', (byte)'C', comparer), mut.LastIndexOfAnyExcept((byte)'a', (byte)'B', (byte)'C', comparer));
        var span = (ro.LastIndexOfAnyExcept("Abc3"u8), mut.LastIndexOfAnyExcept("Abc3"u8));
        var spanCmp = (ro.LastIndexOfAnyExcept("abc3"u8, comparer), mut.LastIndexOfAnyExcept("abc3"u8, comparer));
        var sv = (ro.LastIndexOfAnyExcept(svLetters), mut.LastIndexOfAnyExcept(svLetters));

        // Assert
        Assert.Equal((12, 12), one);
        Assert.Equal((12, 12), oneCmp);
        Assert.Equal((10, 10), two);
        Assert.Equal((10, 10), twoCmp);
        Assert.Equal((8, 8), three);
        Assert.Equal((8, 8), threeCmp);
        Assert.Equal((7, 7), span);
        Assert.Equal((7, 7), spanCmp);
        Assert.Equal((8, 8), sv);
    }

    [Fact]
    public void IndexOfAnyInRange_AndLastIndexOfAnyInRange_FindInRangeAndOutOfRangeBytes()
    {
        // Arrange
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;

        // Act
        var firstInRange = (ro.IndexOfAnyInRange((byte)'0', (byte)'9'), mut.IndexOfAnyInRange((byte)'0', (byte)'9'));
        var firstExceptRange = (ro.IndexOfAnyExceptInRange((byte)'a', (byte)'z'), mut.IndexOfAnyExceptInRange((byte)'a', (byte)'z'));
        var lastInRange = (ro.LastIndexOfAnyInRange((byte)'0', (byte)'9'), mut.LastIndexOfAnyInRange((byte)'0', (byte)'9'));
        var lastExceptRange = (ro.LastIndexOfAnyExceptInRange((byte)'a', (byte)'z'), mut.LastIndexOfAnyExceptInRange((byte)'a', (byte)'z'));

        // Assert
        Assert.Equal((6, 6), firstInRange);
        Assert.Equal((6, 6), firstExceptRange);
        Assert.Equal((8, 8), lastInRange);
        Assert.Equal((14, 14), lastExceptRange);
    }

    [Fact]
    public void Contains_AndContainsAny_AllOverloads_DetectMatchingBytesAndSequences()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svDigits = SearchValues.Create("123"u8);

        // Act
        var directOk =
            ro.Contains((byte)'1') && mut.Contains((byte)'1')
            && ro.Contains((byte)'B', comparer) && mut.Contains((byte)'B', comparer)
            && ro.Contains("CC123"u8, StringComparison.OrdinalIgnoreCase)
            && mut.Contains("CC123"u8, StringComparison.OrdinalIgnoreCase);

        var anyOk =
            ro.ContainsAny((byte)'1', (byte)'9') && mut.ContainsAny((byte)'1', (byte)'9')
            && ro.ContainsAny((byte)'B', (byte)'Z', comparer) && mut.ContainsAny((byte)'B', (byte)'Z', comparer)
            && ro.ContainsAny((byte)'x', (byte)'y', (byte)'3') && mut.ContainsAny((byte)'x', (byte)'y', (byte)'3')
            && ro.ContainsAny((byte)'X', (byte)'Y', (byte)'C', comparer) && mut.ContainsAny((byte)'X', (byte)'Y', (byte)'C', comparer)
            && ro.ContainsAny("xyz2"u8) && mut.ContainsAny("xyz2"u8)
            && ro.ContainsAny("XYZC"u8, comparer) && mut.ContainsAny("XYZC"u8, comparer)
            && ro.ContainsAny(svDigits) && mut.ContainsAny(svDigits);

        // Assert
        Assert.True(directOk);
        Assert.True(anyOk);
    }

    [Fact]
    public void ContainsAnyExcept_AndContainsInRange_AllOverloads_DetectNonMatchingAndInRangeBytes()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC"u8);

        // Act
        var exceptOk =
            ro.ContainsAnyExcept((byte)'a') && mut.ContainsAnyExcept((byte)'a')
            && ro.ContainsAnyExcept((byte)'A', comparer) && mut.ContainsAnyExcept((byte)'A', comparer)
            && ro.ContainsAnyExcept((byte)'a', (byte)'b') && mut.ContainsAnyExcept((byte)'a', (byte)'b')
            && ro.ContainsAnyExcept((byte)'A', (byte)'B', comparer) && mut.ContainsAnyExcept((byte)'A', (byte)'B', comparer)
            && ro.ContainsAnyExcept((byte)'a', (byte)'b', (byte)'c') && mut.ContainsAnyExcept((byte)'a', (byte)'b', (byte)'c')
            && ro.ContainsAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer) && mut.ContainsAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer)
            && ro.ContainsAnyExcept("abc1"u8) && mut.ContainsAnyExcept("abc1"u8)
            && !ro.ContainsAnyExcept("ABC123"u8, comparer) && !mut.ContainsAnyExcept("ABC123"u8, comparer)
            && ro.ContainsAnyExcept(svLetters) && mut.ContainsAnyExcept(svLetters);

        var rangeOk =
            ro.ContainsAnyInRange((byte)'0', (byte)'9') && mut.ContainsAnyInRange((byte)'0', (byte)'9')
            && ro.ContainsAnyExceptInRange((byte)'a', (byte)'z') && mut.ContainsAnyExceptInRange((byte)'a', (byte)'z');

        // Assert
        Assert.True(exceptOk);
        Assert.True(rangeOk);
    }

    [Fact]
    public void IsWhiteSpace_EmptyAsciiUnicodeAndNonWhiteSpace_ReturnsExpectedFlags()
    {
        // Arrange
        Span<byte> unicodeWs = " \t\u00A0\u2003\u3000 "u8.ToArray();
        Span<byte> unicodeWsThenAsciiLetter = "\u00A0\t a"u8.ToArray();
        Span<byte> unicodeWsThenInvalid = [0xC2, 0xA0, 0xFF];

        // Act
        var emptyIsWs = ReadOnlyUtf8StringView.Empty.IsWhiteSpace() && Utf8StringView.Empty.IsWhiteSpace();
        var asciiIsWs = ReadOnlyUtf8StringView.FromUtf8Span(" \t\r\n"u8).IsWhiteSpace();
        var roUniIsWs = ReadOnlyUtf8StringView.FromUtf8Span(unicodeWs).IsWhiteSpace();
        var mutUniIsWs = Utf8StringView.FromUtf8Span(unicodeWs).IsWhiteSpace();
        var mixedAsciiNonWs = ReadOnlyUtf8StringView.FromUtf8Span(unicodeWsThenAsciiLetter).IsWhiteSpace();
        var mixedCyrillicNonWs = Utf8StringView.FromUtf8Span(" \u00A0Я\u2003 "u8.ToArray()).IsWhiteSpace();
        var invalidNonWs = ReadOnlyUtf8StringView.FromUtf8Span(unicodeWsThenInvalid).IsWhiteSpace();

        // Assert
        Assert.True(emptyIsWs);
        Assert.True(asciiIsWs);
        Assert.True(roUniIsWs);
        Assert.True(mutUniIsWs);
        Assert.False(mixedAsciiNonWs);
        Assert.False(mixedCyrillicNonWs);
        Assert.False(invalidNonWs);
    }

    [Theory]
    [InlineData("", "")]
    [InlineData("clean", "clean")]
    [InlineData(" ", "")]
    [InlineData("  ", "")]
    [InlineData(" word ", "word")]
    [InlineData("\u00A0\u2000Привет\u2000\u00A0", "Привет")]
    [InlineData(" \u00A0 \t\u1680\u2000Привет, мир!\u2000\u3000 \t\u00A0 ", "Привет, мир!")]
    [InlineData("\u00A0 \tcore", "core")]
    [InlineData("core \t\u2000", "core")]
    [InlineData(" \t\r\ncore", "core")]
    [InlineData("core\t\r\n ", "core")]
    [InlineData("\u00A0 \t\u2000\u3000", "")]
    public void Trim_TrimStart_AndTrimEnd_WhiteSpaceOverloads_MatchStringTrimSemantics(string input, string expectedTrimmed)
    {
        // Arrange
        var raw = Encoding.UTF8.GetBytes(input);
        var mut = Utf8StringView.FromUtf8Span(raw);
        ReadOnlyUtf8StringView ro = mut;

        // Act
        var roTrim = ro.Trim().ToString();
        var mutTrim = mut.Trim().ToString();
        var roTrimStart = ro.TrimStart().ToString();
        var mutTrimStart = mut.TrimStart().ToString();
        var roTrimEnd = ro.TrimEnd().ToString();
        var mutTrimEnd = mut.TrimEnd().ToString();

        // Assert
        Assert.Equal(expectedTrimmed, roTrim);
        Assert.Equal(expectedTrimmed, mutTrim);
        Assert.Equal(input.TrimStart(), roTrimStart);
        Assert.Equal(input.TrimStart(), mutTrimStart);
        Assert.Equal(input.TrimEnd(), roTrimEnd);
        Assert.Equal(input.TrimEnd(), mutTrimEnd);
    }

    [Fact]
    public void Trim_TrimStart_AndTrimEnd_SingleByteByteSetAndMalformedPayload_TrimExpectedAffixes()
    {
        // Arrange
        Span<byte> symbolBuf = "--__token__--"u8.ToArray();
        var mutSym = Utf8StringView.FromUtf8Span(symbolBuf);
        ReadOnlyUtf8StringView roSym = mutSym;
        Span<byte> invalidSurroundedByWs = [0xC2, 0xA0, 0xFF, 0x20, 0xC2, 0xA0];

        // Act
        var singleByteOk =
            roSym.Trim((byte)'-').ToString() == "__token__" && mutSym.Trim((byte)'-').ToString() == "__token__"
            && roSym.TrimStart((byte)'-').ToString() == "__token__--" && mutSym.TrimStart((byte)'-').ToString() == "__token__--"
            && roSym.TrimEnd((byte)'-').ToString() == "--__token__" && mutSym.TrimEnd((byte)'-').ToString() == "--__token__";

        var spanSetOk =
            roSym.Trim("-_"u8).ToString() == "token" && mutSym.Trim("-_"u8).ToString() == "token"
            && roSym.TrimStart("-_"u8).ToString() == "token__--" && mutSym.TrimStart("-_"u8).ToString() == "token__--"
            && roSym.TrimEnd("-_"u8).ToString() == "--__token" && mutSym.TrimEnd("-_"u8).ToString() == "--__token";

        var invalidTrimmed = Utf8StringView.FromUtf8Span(invalidSurroundedByWs).Trim();

        // Assert
        Assert.True(singleByteOk);
        Assert.True(spanSetOk);
        Assert.Equal(1, invalidTrimmed.Length);
        Assert.Equal(0xFF, invalidTrimmed[0]);
    }

    [Fact]
    public void StartsWith_EndsWith_SequenceEqual_SequenceCompareTo_AndCommonPrefixLength_CoverAllOverloads()
    {
        // Arrange
        var eqComparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buffer = "Alpha_Beta_Alpha"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buffer);
        ReadOnlyUtf8StringView ro = mut;

        // Act
        var startsEndsOk =
            ro.StartsWith((byte)'A') && mut.StartsWith((byte)'A')
            && ro.StartsWith((byte)'a', eqComparer) && mut.StartsWith((byte)'a', eqComparer)
            && ro.StartsWith("Alpha"u8) && mut.StartsWith("Alpha"u8)
            && ro.StartsWith("ALPHA"u8, eqComparer) && mut.StartsWith("ALPHA"u8, eqComparer)
            && ro.EndsWith((byte)'a') && mut.EndsWith((byte)'a')
            && ro.EndsWith((byte)'A', eqComparer) && mut.EndsWith((byte)'A', eqComparer)
            && ro.EndsWith("Alpha"u8) && mut.EndsWith("Alpha"u8)
            && ro.EndsWith("ALPHA"u8, eqComparer) && mut.EndsWith("ALPHA"u8, eqComparer);

        var sequenceAndPrefixOk =
            ro.SequenceEqual("Alpha_Beta_Alpha"u8) && mut.SequenceEqual("Alpha_Beta_Alpha"u8)
            && ro.SequenceEqual("ALPHA_BETA_ALPHA"u8, eqComparer) && mut.SequenceEqual("ALPHA_BETA_ALPHA"u8, eqComparer)
            && ro.SequenceCompareTo("Alpha_Beta_Alpha"u8) == 0 && mut.SequenceCompareTo("Alpha_Beta_Alpha"u8) == 0
            && ro.SequenceCompareTo("Alpha_Beta_Alphb"u8, DescendingByteComparer.Instance) > 0
            && mut.SequenceCompareTo("Alpha_Beta_Alphb"u8, DescendingByteComparer.Instance) > 0
            && ro.CommonPrefixLength("Alpha_Other"u8) == 6 && mut.CommonPrefixLength("Alpha_Other"u8) == 6
            && ro.CommonPrefixLength("ALPHA_OTHER"u8, eqComparer) == 6 && mut.CommonPrefixLength("ALPHA_OTHER"u8, eqComparer) == 6;

        // Assert
        Assert.True(startsEndsOk);
        Assert.True(sequenceAndPrefixOk);
    }

    [Fact]
    public void StringComparisonOverloads_OrdinalAndInvariantCulture_CompareAndLocateUnicode()
    {
        // Arrange
        const string uniText = "ПриветÄÖÜ_приветäöü";
        Span<byte> uniBuf = Encoding.UTF8.GetBytes(uniText);
        var mutUni = Utf8StringView.FromUtf8Span(uniBuf);
        ReadOnlyUtf8StringView roUni = mutUni;
        var roEmoji = ReadOnlyUtf8StringView.FromUtf8Span("🚀Привет, МИР! привет!"u8);

        // Act
        var sensitiveOk =
            roUni.StartsWith("ПриветÄÖÜ"u8, StringComparison.Ordinal)
            && !mutUni.StartsWith("приветäöü"u8, StringComparison.InvariantCulture)
            && roUni.EndsWith("приветäöü"u8, StringComparison.InvariantCulture)
            && !mutUni.EndsWith("ПриветÄÖÜ"u8, StringComparison.Ordinal)
            && roUni.Equals("ПриветÄÖÜ_приветäöü"u8, StringComparison.InvariantCulture)
            && !mutUni.Equals("приветäöü_приветäöü"u8, StringComparison.Ordinal)
            && roUni.CompareTo("ПриветÄÖÜ_приветäöü"u8, StringComparison.InvariantCulture) == 0
            && roUni.Contains("ÄÖÜ_при"u8, StringComparison.InvariantCulture)
            && roUni.IndexOf("привет"u8, StringComparison.InvariantCulture) == 19
            && mutUni.IndexOf("привет"u8, StringComparison.InvariantCulture) == 19
            && mutUni.LastIndexOf("Привет"u8, StringComparison.InvariantCulture) == 0;

        var ignoreCaseOk =
            roUni.StartsWith("приветäöü"u8, StringComparison.InvariantCultureIgnoreCase)
            && mutUni.EndsWith("ПРИВЕТÄÖÜ"u8, StringComparison.InvariantCultureIgnoreCase)
            && roUni.Equals("приветäöü_ПРИВЕТÄÖÜ"u8, StringComparison.InvariantCultureIgnoreCase)
            && mutUni.CompareTo("приветäöü_ПРИВЕТÄÖÜ"u8, StringComparison.InvariantCultureIgnoreCase) == 0
            && roEmoji.IndexOf("ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase) == 4
            && roEmoji.LastIndexOf("ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase) == 26
            && roEmoji.IndexOf("отсутствует"u8, StringComparison.OrdinalIgnoreCase) == -1;

        // Assert
        Assert.True(sensitiveOk);
        Assert.True(ignoreCaseOk);
    }

    [Fact]
    public void IndexOf_AndLastIndexOf_OrdinalIgnoreCaseAsciiAndEmptyNeedles_CoverFastPaths()
    {
        // Arrange
        var mixed = ReadOnlyUtf8StringView.FromUtf8Span("HTTP/1.1 200 🚀Привет, Content-Type: json; X-End: OK"u8);
        var shortView = ReadOnlyUtf8StringView.FromUtf8Span("ab"u8);

        // Act
        var emptyChecks =
            mixed.StartsWith(ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase)
            && mixed.EndsWith(ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase)
            && mixed.IndexOf(ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase) == 0
            && mixed.LastIndexOf(ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase) == mixed.Length;

        var asciiNeedleChecks =
            mixed.IndexOf("CONTENT-TYPE"u8, StringComparison.OrdinalIgnoreCase) == 31
            && mixed.LastIndexOf("x-end"u8, StringComparison.OrdinalIgnoreCase) == 51
            && mixed.IndexOf(": JSON"u8, StringComparison.OrdinalIgnoreCase) == 43
            && mixed.LastIndexOf(": OK"u8, StringComparison.OrdinalIgnoreCase) == 56
            && mixed.IndexOf(": NOPE"u8, StringComparison.OrdinalIgnoreCase) == -1
            && mixed.LastIndexOf(": NOPE"u8, StringComparison.OrdinalIgnoreCase) == -1
            && shortView.IndexOf("abcd"u8, StringComparison.OrdinalIgnoreCase) == -1
            && shortView.LastIndexOf("abcd"u8, StringComparison.OrdinalIgnoreCase) == -1
            && !ReadOnlyUtf8StringView.Empty.StartsWith("Я"u8, StringComparison.OrdinalIgnoreCase)
            && !ReadOnlyUtf8StringView.Empty.EndsWith("Я"u8, StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.True(emptyChecks);
        Assert.True(asciiNeedleChecks);
    }

    [Fact]
    public void StringComparisonOverloads_InvalidComparisonValue_ThrowsArgumentException()
    {
        // Arrange
        const StringComparison invalidComparison = (StringComparison)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).Equals("a"u8, invalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).CompareTo("a"u8, invalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).StartsWith("a"u8, invalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).EndsWith("a"u8, invalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).IndexOf("a"u8, invalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).LastIndexOf("a"u8, invalidComparison));
    }

    [Fact]
    public void CompareTo_AndEquals_OrdinalIgnoreCase_MatchBclAcrossLongRunsPunctuationBoundariesAndUnicode()
    {
        // Arrange
        var lowerBlock = string.Concat(Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ", 5));
        var upperBlock = lowerBlock.ToUpperInvariant();
        var largeUnicodeA = new string('П', 280) + "🚀a";
        var largeUnicodeB = new string('п', 280) + "🚀B";

        // Act
        var allMatched =
            MatchesBclOrdinalIgnoreCaseComparison(lowerBlock, upperBlock)
            && MatchesBclOrdinalIgnoreCaseComparison(lowerBlock + "a", upperBlock + "b")
            && MatchesBclOrdinalIgnoreCaseComparison(lowerBlock + "z", upperBlock + "a")
            && MatchesBclOrdinalIgnoreCaseComparison(lowerBlock, upperBlock + "tail")
            && MatchesBclOrdinalIgnoreCaseComparison(lowerBlock + "tail", upperBlock)
            && MatchesBclOrdinalIgnoreCaseComparison("a-b--c", "A-B--C")
            && MatchesBclOrdinalIgnoreCaseComparison("a-b--c!", "A-B--C?")
            && MatchesBclOrdinalIgnoreCaseComparison("abcdefПриВЕт🚀Конец", "ABCDEFпривет🚀конец")
            && MatchesBclOrdinalIgnoreCaseComparison("abcdefПриВЕт🚀А", "ABCDEFпривет🚀Б")
            && MatchesBclOrdinalIgnoreCaseComparison("header-key: Kelvin_ɐ", "HEADER-KEY: kelvin_Ɐ")
            && MatchesBclOrdinalIgnoreCaseComparison("abcПри", "ABCПривет")
            && MatchesBclOrdinalIgnoreCaseComparison("k", "K")
            && MatchesBclOrdinalIgnoreCaseComparison(largeUnicodeA, largeUnicodeB);

        foreach (var t1 in AsciiBoundaryTokens)
        {
            foreach (var t2 in AsciiBoundaryTokens)
            {
                if (!MatchesBclOrdinalIgnoreCaseComparison("prefix" + t1, "PREFIX" + t2))
                {
                    allMatched = false;
                }
            }
        }

        // Assert
        Assert.True(allMatched);
    }

    [Fact]
    public void StartsWith_AndEndsWith_OrdinalIgnoreCaseNonAscii_MatchBclAcrossLargeBuffersSurrogatesAndArrayPool()
    {
        // Arrange
        var middlePayload = string.Concat(Enumerable.Repeat("Payload_Привет_世界_🚀🔥🎉_1234567890;", 120));
        var largeDoc = "🚀ПриветМир€K_" + middlePayload + "_КонецСтроки🎉Я";
        var exact256Upper = new string('П', 256);
        var exact256Haystack = new string('п', 256) + middlePayload + new string('п', 256);
        var longNeedleUpper = string.Concat(Enumerable.Repeat("ПРИВЕТ🚀МИР", 32));
        var longHaystack = longNeedleUpper.ToLowerInvariant() + middlePayload + longNeedleUpper.ToLowerInvariant();

        // Act
        var allMatched =
            MatchesBclOrdinalIgnoreCaseAffixes(largeDoc, "🚀ПРИВЕТМИР€k_")
            && MatchesBclOrdinalIgnoreCaseAffixes(largeDoc, "🚀ПРИВЕТМИР€x_")
            && MatchesBclOrdinalIgnoreCaseAffixes(largeDoc, "_КОНЕЦСТРОКИ🎉я")
            && MatchesBclOrdinalIgnoreCaseAffixes(largeDoc, "_КОНЕЦСТРОКИ🎉ю")
            && MatchesBclOrdinalIgnoreCaseAffixes("АБ🚀" + middlePayload, "абв")
            && MatchesBclOrdinalIgnoreCaseAffixes("АБ🚀" + middlePayload, "аб🚀")
            && MatchesBclOrdinalIgnoreCaseAffixes(middlePayload + "🚀АБ", "ваб")
            && MatchesBclOrdinalIgnoreCaseAffixes(middlePayload + "🚀АБ", "🚀аб")
            && MatchesBclOrdinalIgnoreCaseAffixes("k" + middlePayload + "k", "K")
            && MatchesBclOrdinalIgnoreCaseAffixes("K" + middlePayload + "K", "k")
            && MatchesBclOrdinalIgnoreCaseAffixes("ɐ" + middlePayload + "ɐ", "Ɐ")
            && MatchesBclOrdinalIgnoreCaseAffixes("straße_" + middlePayload + "_straße", "STRASSE")
            && MatchesBclOrdinalIgnoreCaseAffixes(exact256Haystack, exact256Upper)
            && MatchesBclOrdinalIgnoreCaseAffixes("Короткая", "КОРОТКАЯ_НО_ДЛИННЕЕ")
            && MatchesBclOrdinalIgnoreCaseAffixes(longHaystack, longNeedleUpper);

        var largeSearchIdx = ReadOnlyUtf8StringView.FromUtf8Span(Encoding.UTF8.GetBytes(longHaystack))
            .LastIndexOf(Encoding.UTF8.GetBytes(longNeedleUpper), StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.True(allMatched);
        Assert.True(largeSearchIdx > 0);
    }

    [Fact]
    public void Count_AndCountAny_CountByteSequenceAndSearchValuesOccurrences()
    {
        // Arrange
        var byteEq = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> utf8Buf = "abABab_cd"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(utf8Buf);
        ReadOnlyUtf8StringView ro = mut;
        var sv = SearchValues.Create("ac"u8);

        // Act
        var countsMatch =
            ro.Count((byte)'a') == 2 && mut.Count((byte)'a') == 2
            && ro.Count((byte)'a', byteEq) == 3 && mut.Count((byte)'a', byteEq) == 3
            && ro.Count("ab"u8) == 2 && mut.Count("ab"u8) == 2
            && ro.Count("ab"u8, byteEq) == 3 && mut.Count("ab"u8, byteEq) == 3
            && ro.CountAny(sv) == 3 && mut.CountAny(sv) == 3
            && ro.CountAny((byte)'a', (byte)'c') == 3 && mut.CountAny((byte)'a', (byte)'c') == 3
            && ro.CountAny("ac"u8, byteEq) == 4 && mut.CountAny("ac"u8, byteEq) == 4;

        // Assert
        Assert.True(countsMatch);
    }

    [Fact]
    public void BinarySearch_AndOverlaps_LocateSortedElementsAndDetectBufferOverlap()
    {
        // Arrange
        Span<byte> utf8Buf = "abcdefgh"u8.ToArray();
        var mutAsc = Utf8StringView.FromUtf8Span(utf8Buf);
        ReadOnlyUtf8StringView roAsc = mutAsc;
        Span<byte> sortedDesc = "hgfedcba"u8.ToArray();
        var mutDesc = Utf8StringView.FromUtf8Span(sortedDesc);
        ReadOnlyUtf8StringView roDesc = mutDesc;
        IComparable<byte> boxedTarget = (byte)'e';

        // Act
        var overlapsOk =
            roAsc.Overlaps(utf8Buf[2..6]) && mutAsc.Overlaps(utf8Buf[2..6])
            && !roAsc.Overlaps("disjoint"u8) && !mutAsc.Overlaps("disjoint"u8)
            && roAsc.Overlaps(utf8Buf[3..], out var offRo) && offRo == 3
            && mutAsc.Overlaps(utf8Buf[4..], out var offMut) && offMut == 4
            && !roAsc.Overlaps("disjoint"u8, out _) && !mutAsc.Overlaps("disjoint"u8, out _);

        var binarySearchOk =
            roAsc.BinarySearch(boxedTarget) == 4 && mutAsc.BinarySearch(boxedTarget) == 4
            && roAsc.BinarySearch(new RefByteComparable((byte)'e')) == 4
            && mutAsc.BinarySearch(new RefByteComparable((byte)'e')) == 4
            && roDesc.BinarySearch((byte)'c', DescendingByteComparer.Instance) == 5
            && mutDesc.BinarySearch((byte)'c', DescendingByteComparer.Instance) == 5;

        // Assert
        Assert.True(overlapsOk);
        Assert.True(binarySearchOk);
    }

    [Fact]
    public void Split_AndSplitAny_SpanSplitEnumerators_YieldExpectedSegments()
    {
        // Arrange
        Span<byte> csvBuf = " one , , two ; three "u8.ToArray();
        var mutCsv = Utf8StringView.FromUtf8Span(csvBuf);
        ReadOnlyUtf8StringView roCsv = mutCsv;
        Span<byte> seqBuf = "a::b::::c"u8.ToArray();
        var mutSeq = Utf8StringView.FromUtf8Span(seqBuf);
        ReadOnlyUtf8StringView roSeq = mutSeq;
        var svSeparators = SearchValues.Create(",;"u8);
        string[] expectedByteSplit = [" one ", " ", " two ; three "];
        string[] expectedSeqSplit = ["a", "b", "", "c"];
        string[] expectedAnySplit = [" one ", " ", " two ", " three "];

        // Act
        var roByteSplit = CollectSplitRanges(roCsv, roCsv.Split((byte)','));
        var mutByteSplit = CollectSplitRanges(roCsv, mutCsv.Split((byte)','));
        var roSeqSplit = CollectSplitRanges(roSeq, roSeq.Split("::"u8));
        var mutSeqSplit = CollectSplitRanges(roSeq, mutSeq.Split("::"u8));
        var roAnySpanSplit = CollectSplitRanges(roCsv, roCsv.SplitAny((byte)',', (byte)';'));
        var mutAnySpanSplit = CollectSplitRanges(roCsv, mutCsv.SplitAny((byte)',', (byte)';'));
        var roAnySvSplit = CollectSplitRanges(roCsv, roCsv.SplitAny(svSeparators));
        var mutAnySvSplit = CollectSplitRanges(roCsv, mutCsv.SplitAny(svSeparators));

        // Assert
        Assert.Equal(expectedByteSplit, roByteSplit);
        Assert.Equal(expectedByteSplit, mutByteSplit);
        Assert.Equal(expectedSeqSplit, roSeqSplit);
        Assert.Equal(expectedSeqSplit, mutSeqSplit);
        Assert.Equal(expectedAnySplit, roAnySpanSplit);
        Assert.Equal(expectedAnySplit, mutAnySpanSplit);
        Assert.Equal(expectedAnySplit, roAnySvSplit);
        Assert.Equal(expectedAnySplit, mutAnySvSplit);
    }

    [Fact]
    public void Split_SplitAny_IntoDestinationRangesAndEnumerateLines_ApplyOptionsTruncationAndWhiteSpaceSplitting()
    {
        // Arrange
        Span<byte> csvBuf = " one , ,  , \t\u00A0two\u2003 ; three ,  \u3000 "u8.ToArray();
        var mutCsv = Utf8StringView.FromUtf8Span(csvBuf);
        ReadOnlyUtf8StringView roCsv = mutCsv;
        var seqView = Utf8StringView.FromUtf8Span("a::b::::c"u8.ToArray());
        var wsView = Utf8StringView.FromUtf8Span("alpha \u00A0beta\u2003gamma"u8.ToArray());
        Span<Range> ranges = stackalloc Range[16];
        Span<Range> r2 = stackalloc Range[2];
        string[] expectedLines = ["l1", "l2", "l3"];

        // Act
        var emptyDestCount = roCsv.Split(Span<Range>.Empty, (byte)',');
        var truncNoRemove = roCsv.Split(r2, (byte)',', StringSplitOptions.TrimEntries);
        var truncFirst = roCsv[r2[0]].ToString();
        var truncWithRemove = mutCsv.Split(r2, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var truncSecond = mutCsv[r2[1]].ToString();
        var fullTrimRemoveCount = roCsv.Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var emptySepCount = roCsv.Split(ranges, ReadOnlySpan<byte>.Empty, StringSplitOptions.TrimEntries);
        var singleByteSpanSepCount = mutCsv.Split(ranges, ","u8, StringSplitOptions.None);
        var multiByteSpanSepCount = seqView.Split(ranges, "::"u8, StringSplitOptions.RemoveEmptyEntries);
        var wsSplitCount = wsView.SplitAny(ranges, ReadOnlySpan<byte>.Empty, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var wsTokens = (wsView[ranges[0]].ToString(), wsView[ranges[1]].ToString(), wsView[ranges[2]].ToString());
        var singleAnyCount = roCsv.SplitAny(ranges, ","u8, StringSplitOptions.TrimEntries);
        var multiAnyCount = mutCsv.SplitAny(ranges, ",;"u8, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        var lineBuf = "l1\r\nl2\nl3"u8.ToArray();
        var roLines = new List<string>();
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(lineBuf).EnumerateLines())
        {
            roLines.Add(line.ToString());
        }

        var mutLines = new List<string>();
        foreach (var line in Utf8StringView.FromUtf8Span(lineBuf).EnumerateLines())
        {
            mutLines.Add(line.ToString());
        }

        // Assert
        Assert.Equal(0, emptyDestCount);
        Assert.Equal(2, truncNoRemove);
        Assert.Equal("one", truncFirst);
        Assert.Equal(2, truncWithRemove);
        Assert.StartsWith("two", truncSecond, StringComparison.Ordinal);
        Assert.Equal(2, fullTrimRemoveCount);
        Assert.Equal(1, emptySepCount);
        Assert.Equal(5, singleByteSpanSepCount);
        Assert.Equal(3, multiByteSpanSepCount);
        Assert.Equal(3, wsSplitCount);
        Assert.Equal(("alpha", "beta", "gamma"), wsTokens);
        Assert.Equal(5, singleAnyCount);
        Assert.Equal(3, multiAnyCount);
        Assert.Equal(expectedLines, roLines);
        Assert.Equal(expectedLines, mutLines);
    }

    [Fact]
    public void Split_InvalidStringSplitOptions_ThrowsArgumentException()
    {
        // Arrange
        const StringSplitOptions invalidOptions = (StringSplitOptions)128;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => _ = ReadOnlyUtf8StringView.FromUtf8Span("a,b"u8).Split(new Range[4], (byte)',', invalidOptions));
    }

    [Fact]
    public void ToLower_AndToUpper_AsciiAndOverlappingBuffers_ConvertCaseInPlaceAndAcrossSlices()
    {
        // Arrange
        Span<byte> asciiSrc = "Hello, World! 123"u8.ToArray();
        var mutAscii = Utf8StringView.FromUtf8Span(asciiSrc);
        ReadOnlyUtf8StringView roAscii = mutAscii;
        Span<byte> dst = stackalloc byte[64];
        Span<byte> inPlaceAscii = "AbCdEf"u8.ToArray();
        Span<byte> shiftedOverlap = stackalloc byte[16];
        "  AbCdEf"u8.CopyTo(shiftedOverlap);

        // Act
        var emptyLen = ReadOnlyUtf8StringView.Empty.ToLowerInvariant(dst);
        var roLow = Encoding.UTF8.GetString(dst[..roAscii.ToLower(dst, CultureInfo.InvariantCulture)]);
        var mutLow = Encoding.UTF8.GetString(dst[..mutAscii.ToLower(dst, CultureInfo.InvariantCulture)]);
        var roLowInv = Encoding.UTF8.GetString(dst[..roAscii.ToLowerInvariant(dst)]);
        var mutLowInv = Encoding.UTF8.GetString(dst[..mutAscii.ToLowerInvariant(dst)]);
        var roUp = Encoding.UTF8.GetString(dst[..roAscii.ToUpper(dst, CultureInfo.InvariantCulture)]);
        var mutUp = Encoding.UTF8.GetString(dst[..mutAscii.ToUpper(dst, CultureInfo.InvariantCulture)]);
        var roUpInv = Encoding.UTF8.GetString(dst[..roAscii.ToUpperInvariant(dst)]);
        var mutUpInv = Encoding.UTF8.GetString(dst[..mutAscii.ToUpperInvariant(dst)]);

        var inPlaceTooSmall = Utf8StringView.FromUtf8Span(inPlaceAscii).ToUpperInvariant(inPlaceAscii[..3]);
        var inPlaceUpWritten = Utf8StringView.FromUtf8Span(inPlaceAscii).ToUpperInvariant(inPlaceAscii);
        var inPlaceUpStr = Encoding.UTF8.GetString(inPlaceAscii);
        var inPlaceLowWritten = Utf8StringView.FromUtf8Span(inPlaceAscii).ToLowerInvariant(inPlaceAscii);
        var inPlaceLowStr = Encoding.UTF8.GetString(inPlaceAscii);
        var shiftedWritten = ReadOnlyUtf8StringView.FromUtf8Span(shiftedOverlap.Slice(2, 6)).ToLowerInvariant(shiftedOverlap);
        var shiftedStr = Encoding.UTF8.GetString(shiftedOverlap[..shiftedWritten]);

        // Assert
        Assert.Equal(0, emptyLen);
        Assert.Equal("hello, world! 123", roLow);
        Assert.Equal("hello, world! 123", mutLow);
        Assert.Equal("hello, world! 123", roLowInv);
        Assert.Equal("hello, world! 123", mutLowInv);
        Assert.Equal("HELLO, WORLD! 123", roUp);
        Assert.Equal("HELLO, WORLD! 123", mutUp);
        Assert.Equal("HELLO, WORLD! 123", roUpInv);
        Assert.Equal("HELLO, WORLD! 123", mutUpInv);
        Assert.Equal(-1, inPlaceTooSmall);
        Assert.Equal(6, inPlaceUpWritten);
        Assert.Equal("ABCDEF", inPlaceUpStr);
        Assert.Equal(6, inPlaceLowWritten);
        Assert.Equal("abcdef", inPlaceLowStr);
        Assert.Equal("abcdef", shiftedStr);
    }

    [Fact]
    public void ToLower_AndToUpper_TurkishGermanGreekAndLargeUnicode_ConvertCaseAccurately()
    {
        // Arrange
        var trCulture = CultureInfo.GetCultureInfo("tr-TR");
        var deCulture = CultureInfo.GetCultureInfo("de-DE");
        var elCulture = CultureInfo.GetCultureInfo("el-GR");
        Span<byte> dst = stackalloc byte[64];
        Span<byte> trBuf = stackalloc byte[8];
        "iI"u8.CopyTo(trBuf);
        var eszettInput = new string('ß', 200);
        var eszettExpected = Encoding.UTF8.GetBytes(eszettInput.ToUpper(deCulture));
        var eszettDst = new byte[eszettExpected.Length];
        var greekInput = new string('ΐ', 100);
        var greekExpected = Encoding.UTF8.GetBytes(greekInput.ToUpper(elCulture));
        var greekDst = new byte[greekExpected.Length];
        var largeCyrillic = new string('я', 300);
        var largeCyrillicBytes = Encoding.UTF8.GetBytes(largeCyrillic);
        var largeExactDst = new byte[largeCyrillicBytes.Length];
        var largeUndersizedDst = new byte[500];

        // Act
        var trUpWritten = Utf8StringView.FromUtf8Span(trBuf[..2]).ToUpper(trBuf, trCulture);
        var trUpStr = Encoding.UTF8.GetString(trBuf[..trUpWritten]);
        var trLowWritten = ReadOnlyUtf8StringView.FromUtf8Span("İI"u8).ToLower(dst, trCulture);
        var trLowStr = Encoding.UTF8.GetString(dst[..trLowWritten]);
        var eszettWritten = ReadOnlyUtf8StringView.FromUtf8Span(Encoding.UTF8.GetBytes(eszettInput)).ToUpper(eszettDst, deCulture);
        var greekWritten = ReadOnlyUtf8StringView.FromUtf8Span(Encoding.UTF8.GetBytes(greekInput)).ToUpper(greekDst, elCulture);
        var largeExactWritten = ReadOnlyUtf8StringView.FromUtf8Span(largeCyrillicBytes).ToUpperInvariant(largeExactDst);
        var largeUndersizedResult = ReadOnlyUtf8StringView.FromUtf8Span(largeCyrillicBytes).ToUpperInvariant(largeUndersizedDst);

        // Assert
        Assert.Equal("İI", trUpStr);
        Assert.Equal("iı", trLowStr);
        Assert.Equal(eszettExpected.Length, eszettWritten);
        Assert.Equal(eszettExpected, eszettDst);
        Assert.Equal(greekExpected.Length, greekWritten);
        Assert.Equal(greekExpected, greekDst);
        Assert.Equal(600, largeExactWritten);
        Assert.Equal(largeCyrillic.ToUpperInvariant(), Encoding.UTF8.GetString(largeExactDst));
        Assert.Equal(-1, largeUndersizedResult);
    }

    [Fact]
    public void ToLower_AndToUpper_NullCulture_ThrowsArgumentNullException()
    {
        // Arrange
        CultureInfo? nullCulture = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).ToLower(new byte[4], nullCulture));
        Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyUtf8StringView.FromUtf8Span("a"u8).ToUpper(new byte[4], nullCulture));
    }

    [Fact]
    public void CaseConversion_DestinationTooSmall_ReturnsMinusOneWithoutModifyingDestination()
    {
        // Arrange
        var asciiView = ReadOnlyUtf8StringView.FromUtf8Span("Hello!"u8);
        var cyr95Utf8 = Encoding.UTF8.GetBytes(new string('я', 95));
        var cyrView = ReadOnlyUtf8StringView.FromUtf8Span(cyr95Utf8);
        var trCulture = CultureInfo.GetCultureInfo("tr-TR");
        var turkishAsciiView = ReadOnlyUtf8StringView.FromUtf8Span("iiiiiiiiiiiiiiii"u8);
        Span<byte> dest120 = stackalloc byte[120];
        dest120.Fill(0xAA);
        Span<byte> dest80 = stackalloc byte[80];
        dest80.Fill(0xBB);
        Span<byte> dest24 = stackalloc byte[24];
        dest24.Fill(0xCC);
        Span<byte> tinyAsciiDest = stackalloc byte[3];
        tinyAsciiDest.Fill(0xDD);

        // Act
        var asciiFail = asciiView.ToUpperInvariant(tinyAsciiDest);
        var emptyFail = cyrView.ToUpperInvariant(Span<byte>.Empty);
        var cyrUp120 = cyrView.ToUpperInvariant(dest120);
        var cyrLow120 = cyrView.ToLowerInvariant(dest120);
        var cyrCul120 = cyrView.ToUpper(dest120, CultureInfo.InvariantCulture);
        var cyrUp80 = cyrView.ToUpperInvariant(dest80);
        var trFail24 = turkishAsciiView.ToUpper(dest24, trCulture);

        // Assert
        Assert.Equal(-1, asciiFail);
        Assert.Equal(-1, emptyFail);
        Assert.Equal(-1, cyrUp120);
        Assert.Equal(-1, cyrLow120);
        Assert.Equal(-1, cyrCul120);
        Assert.Equal(-1, cyrUp80);
        Assert.Equal(-1, trFail24);
        Assert.All(tinyAsciiDest.ToArray(), static b => Assert.Equal((byte)0xDD, b));
        Assert.All(dest120.ToArray(), static b => Assert.Equal((byte)0xAA, b));
        Assert.All(dest80.ToArray(), static b => Assert.Equal((byte)0xBB, b));
        Assert.All(dest24.ToArray(), static b => Assert.Equal((byte)0xCC, b));
    }

    [Fact]
    public void Replace_ReplaceAny_ReplaceAnyExcept_Reverse_AndToImmutableArray_CoverCopyingAndInPlaceOverloads()
    {
        // Arrange
        var byteEq = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> src = "aAbBcC"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(src);
        ReadOnlyUtf8StringView ro = mut;
        Span<byte> dst = stackalloc byte[6];
        var sv = SearchValues.Create("aB"u8);
        var expectedImmutable = "aAbBcC"u8.ToArray();

        // Act
        ro.Replace(dst, (byte)'a', (byte)'x');
        var roRep = Encoding.UTF8.GetString(dst);
        mut.Replace(dst, (byte)'b', (byte)'y');
        var mutRep = Encoding.UTF8.GetString(dst);
        ro.Replace(dst, (byte)'a', (byte)'z', byteEq);
        var roRepCmp = Encoding.UTF8.GetString(dst);
        mut.Replace(dst, (byte)'c', (byte)'w', byteEq);
        var mutRepCmp = Encoding.UTF8.GetString(dst);
        ro.ReplaceAny(dst, sv, (byte)'_');
        var roRepAny = Encoding.UTF8.GetString(dst);
        mut.ReplaceAny(dst, sv, (byte)'-');
        var mutRepAny = Encoding.UTF8.GetString(dst);
        ro.ReplaceAnyExcept(dst, sv, (byte)'*');
        var roRepExc = Encoding.UTF8.GetString(dst);
        mut.ReplaceAnyExcept(dst, sv, (byte)'#');
        var mutRepExc = Encoding.UTF8.GetString(dst);

        ImmutableArray<byte> immRo = ro.ToImmutableArray();
        ImmutableArray<byte> immMut = mut.ToImmutableArray();

        mut.Replace((byte)'A', (byte)'q');
        mut.Replace((byte)'b', (byte)'p', byteEq);
        mut.ReplaceAny(SearchValues.Create("qp"u8), (byte)'1');
        mut.ReplaceAnyExcept(SearchValues.Create("1"u8), (byte)'0');
        mut.Reverse();
        var afterInPlaceAndReverse = mut.ToString();

        // Assert
        Assert.Equal("xAbBcC", roRep);
        Assert.Equal("aAyBcC", mutRep);
        Assert.Equal("zzbBcC", roRepCmp);
        Assert.Equal("aAbBww", mutRepCmp);
        Assert.Equal("_Ab_cC", roRepAny);
        Assert.Equal("-Ab-cC", mutRepAny);
        Assert.Equal("a**B**", roRepExc);
        Assert.Equal("a##B##", mutRepExc);
        Assert.Equal(expectedImmutable, immRo.AsSpan().ToArray());
        Assert.Equal(expectedImmutable, immMut.AsSpan().ToArray());
        Assert.Equal("001110", afterInPlaceAndReverse);
    }

    [Fact]
    public void Sort_AndTryWrite_AllOverloads_SortInPlaceAndFormatInterpolatedUtf8()
    {
        // Arrange
        var sortView = Utf8StringView.FromUtf8Span("dbca"u8.ToArray());
        var kvView = Utf8StringView.FromUtf8Span("cba"u8.ToArray());
        int[] values = [30, 20, 10];
        int[] expectedAscValues = [10, 20, 30];
        int[] expectedDescValues = [30, 20, 10];
        Span<byte> writeBuf = stackalloc byte[32];
        var writeView = Utf8StringView.FromUtf8Span(writeBuf);
        var tinyWriteView = Utf8StringView.FromUtf8Span(writeBuf[..2]);

        // Act
        sortView.Sort();
        var sortedDefault = sortView.ToString();
        sortView.Sort(DescendingByteComparer.Instance);
        var sortedDesc = sortView.ToString();
        sortView.Sort(static (a, b) => a.CompareTo(b));
        var sortedDelegate = sortView.ToString();

        kvView.Sort(values.AsSpan());
        var kvAscKeys = kvView.ToString();
        var kvAscVals = values.ToArray();
        kvView.Sort(values.AsSpan(), DescendingByteComparer.Instance);
        var kvDescKeys = kvView.ToString();
        var kvDescVals = values.ToArray();
        kvView.Sort(values.AsSpan(), static (a, b) => a.CompareTo(b));
        var kvDelegateKeys = kvView.ToString();
        var kvDelegateVals = values.ToArray();

        var writeOk1 = writeView.TryWrite($"Val={42}", out var bw1);
        var writtenStr1 = writeView[..bw1].ToString();
        var writeOk2 = writeView.TryWrite(CultureInfo.InvariantCulture, $"Pi={3.5:F1}", out var bw2);
        var writtenStr2 = writeView[..bw2].ToString();
        var writeFail1 = tinyWriteView.TryWrite($"TooLong={12345}", out _);
        var writeFail2 = tinyWriteView.TryWrite(CultureInfo.InvariantCulture, $"TooLong={12345}", out _);

        // Assert
        Assert.Equal("abcd", sortedDefault);
        Assert.Equal("dcba", sortedDesc);
        Assert.Equal("abcd", sortedDelegate);
        Assert.Equal("abc", kvAscKeys);
        Assert.Equal(expectedAscValues, kvAscVals);
        Assert.Equal("cba", kvDescKeys);
        Assert.Equal(expectedDescValues, kvDescVals);
        Assert.Equal("abc", kvDelegateKeys);
        Assert.Equal(expectedAscValues, kvDelegateVals);
        Assert.True(writeOk1);
        Assert.Equal("Val=42", writtenStr1);
        Assert.True(writeOk2);
        Assert.Equal("Pi=3.5", writtenStr2);
        Assert.False(writeFail1);
        Assert.False(writeFail2);
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void Net11Extensions_MinMaxWhiteSpaceSearchAndOrdinalCase_CoverAllBranchesOnReadOnlyAndMutableViews()
    {
        // Arrange
        Span<byte> buf = "abABab_cd"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);
        ReadOnlyUtf8StringView ro = mut;
        Span<byte> wsBuf = "\u00A0ab \u2003"u8.ToArray();
        var mutWs = Utf8StringView.FromUtf8Span(wsBuf);
        ReadOnlyUtf8StringView roWs = mutWs;
        var falsePositivesOnly = ReadOnlyUtf8StringView.FromUtf8Span("«Привет»—ᚁ“€100”©ぁ🚀"u8);
        var mixedWsAndFalsePositives = ReadOnlyUtf8StringView.FromUtf8Span("«А»\u00A0—\u202F“Б”€"u8);
        ReadOnlySpan<byte> truncatedTail = [(byte)'a', (byte)' ', 0xE2, 0x80];
        ReadOnlySpan<byte> invalidBeforeUnicodeWs = [0xFF, 0xC2, 0xA0];
        Span<byte> caseDst = stackalloc byte[32];
        Span<byte> cyrBuf = "ПрИвЕтÄÖÜ"u8.ToArray();
        var mutCyr = Utf8StringView.FromUtf8Span(cyrBuf);
        ReadOnlyUtf8StringView roCyr = mutCyr;

        // Act
        var minMaxOk =
            ro.Min() == (byte)'A' && mut.Min() == (byte)'A'
            && ro.Max() == (byte)'d' && mut.Max() == (byte)'d'
            && ro.Min(DescendingByteComparer.Instance) == (byte)'d' && mut.Min(DescendingByteComparer.Instance) == (byte)'d'
            && ro.Max(DescendingByteComparer.Instance) == (byte)'A' && mut.Max(DescendingByteComparer.Instance) == (byte)'A';

        var wsSearchOk =
            roWs.ContainsAnyWhiteSpace() && mutWs.ContainsAnyWhiteSpace()
            && !falsePositivesOnly.ContainsAnyWhiteSpace()
            && roWs.IndexOfAnyWhiteSpace() == 0 && mutWs.IndexOfAnyWhiteSpace() == 0
            && roWs.IndexOfAnyExceptWhiteSpace() == 2 && mutWs.IndexOfAnyExceptWhiteSpace() == 2
            && roWs.LastIndexOfAnyWhiteSpace() == 5 && mutWs.LastIndexOfAnyWhiteSpace() == 5
            && roWs.LastIndexOfAnyExceptWhiteSpace() == 3 && mutWs.LastIndexOfAnyExceptWhiteSpace() == 3
            && falsePositivesOnly.IndexOfAnyWhiteSpace() == -1 && falsePositivesOnly.LastIndexOfAnyWhiteSpace() == -1
            && mixedWsAndFalsePositives.IndexOfAnyWhiteSpace() == 6 && mixedWsAndFalsePositives.LastIndexOfAnyWhiteSpace() == 11
            && ReadOnlyUtf8StringView.FromUtf8Span(truncatedTail).IndexOfAnyWhiteSpace() == 1
            && ReadOnlyUtf8StringView.FromUtf8Span(truncatedTail).LastIndexOfAnyWhiteSpace() == 1
            && ReadOnlyUtf8StringView.FromUtf8Span(invalidBeforeUnicodeWs).LastIndexOfAnyExceptWhiteSpace() == 0;

        var all19NonAsciiWsDetected = true;
        foreach (var cp in NonAsciiWhiteSpaceCodePoints)
        {
            var encoded = Encoding.UTF8.GetBytes($"X{(char)cp}Y");
            var cpView = ReadOnlyUtf8StringView.FromUtf8Span(encoded);
            if (cpView.IndexOfAnyWhiteSpace() != 1 || cpView.LastIndexOfAnyWhiteSpace() != 1)
            {
                all19NonAsciiWsDetected = false;
            }
        }

        var roAsciiLowOrd = Encoding.UTF8.GetString(caseDst[..ro.ToLowerOrdinal(caseDst)]);
        var mutAsciiLowOrd = Encoding.UTF8.GetString(caseDst[..mut.ToLowerOrdinal(caseDst)]);
        var roAsciiUpOrd = Encoding.UTF8.GetString(caseDst[..ro.ToUpperOrdinal(caseDst)]);
        var mutAsciiUpOrd = Encoding.UTF8.GetString(caseDst[..mut.ToUpperOrdinal(caseDst)]);
        var roCyrLowOrd = Encoding.UTF8.GetString(caseDst[..roCyr.ToLowerOrdinal(caseDst)]);
        var mutCyrLowOrd = Encoding.UTF8.GetString(caseDst[..mutCyr.ToLowerOrdinal(caseDst)]);
        var roCyrUpOrd = Encoding.UTF8.GetString(caseDst[..roCyr.ToUpperOrdinal(caseDst)]);
        var mutCyrUpOrd = Encoding.UTF8.GetString(caseDst[..mutCyr.ToUpperOrdinal(caseDst)]);
        var ordTooSmall = roCyr.ToUpperOrdinal(caseDst[..4]);

        // Assert
        Assert.True(minMaxOk);
        Assert.True(wsSearchOk);
        Assert.True(all19NonAsciiWsDetected);
        Assert.Equal("ababab_cd", roAsciiLowOrd);
        Assert.Equal("ababab_cd", mutAsciiLowOrd);
        Assert.Equal("ABABAB_CD", roAsciiUpOrd);
        Assert.Equal("ABABAB_CD", mutAsciiUpOrd);
        Assert.Equal("приветäöü", roCyrLowOrd);
        Assert.Equal("приветäöü", mutCyrLowOrd);
        Assert.Equal("ПРИВЕТÄÖÜ", roCyrUpOrd);
        Assert.Equal("ПРИВЕТÄÖÜ", mutCyrUpOrd);
        Assert.Equal(-1, ordTooSmall);
    }

    [Fact]
    public void Net11MinMax_EmptyView_ThrowsInvalidOperationException()
    {
        // Arrange
        Action callMin = static () => _ = ReadOnlyUtf8StringView.Empty.Min();
        Action callMax = static () => _ = ReadOnlyUtf8StringView.Empty.Max();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(callMin);
        Assert.Throws<InvalidOperationException>(callMax);
    }
#endif

    [Fact]
    public void IndexOf_ByteSequenceWithComparerAndStringComparison_FindsFirstMatchOnMutableAndReadOnlyViews()
    {
        // Arrange
        Span<byte> storage = stackalloc byte[16];
        "prefix_AbC_end"u8.CopyTo(storage);
        var mutableView = Utf8StringView.FromUtf8Span(storage[..14]);
        ReadOnlyUtf8StringView readOnlyView = mutableView;

        // Act
        var mutableComparerIndex = mutableView.IndexOf("abc"u8, CaseInsensitiveAsciiByteComparer.Instance);
        var readOnlyComparisonIndex = readOnlyView.IndexOf("abc"u8, StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.Equal(7, mutableComparerIndex);
        Assert.Equal(7, readOnlyComparisonIndex);
    }

    private readonly ref struct RefByteComparable : IComparable<byte>
    {
        private readonly byte _target;

        public RefByteComparable(byte target) => _target = target;

        public int CompareTo(byte other) => _target.CompareTo(other);
    }

    private sealed class CaseInsensitiveAsciiByteComparer : IEqualityComparer<byte>
    {
        public static readonly CaseInsensitiveAsciiByteComparer Instance = new();

        private CaseInsensitiveAsciiByteComparer()
        {
        }

        private static byte ToLowerAscii(byte value) => value is >= (byte)'A' and <= (byte)'Z' ? (byte)(value | 0x20) : value;

        public bool Equals(byte x, byte y) => ToLowerAscii(x) == ToLowerAscii(y);

        public int GetHashCode(byte obj) => ToLowerAscii(obj);
    }

    private sealed class DescendingByteComparer : IComparer<byte>
    {
        public static readonly DescendingByteComparer Instance = new();

        private DescendingByteComparer()
        {
        }

        public int Compare(byte x, byte y) => y.CompareTo(x);
    }
}
