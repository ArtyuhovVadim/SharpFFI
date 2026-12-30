using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed class Utf16StringViewExtensionsTests
{
    private static readonly string[] ExpectedThreeSplitParts = [" one ", " ", " two ; three "];
    private static readonly string[] ExpectedFourSeqParts = ["a", "b", "", "c"];
    private static readonly string[] ExpectedFourAnyParts = [" one ", " ", " two ", " three "];
    private static readonly string[] ExpectedThreeLines = ["l1", "l2", "l3"];
    private static readonly int[] ExpectedAscendingValues = [100, 200, 300];
    private static readonly int[] ExpectedDescendingValues = [300, 200, 100];

    private static List<string> CollectSplit(ReadOnlyUtf16StringView view, MemoryExtensions.SpanSplitEnumerator<char> enumerator)
    {
        var parts = new List<string>();
        foreach (var range in enumerator)
        {
            parts.Add(view[range].ToString());
        }

        return parts;
    }

    private static List<string> CollectLines(SpanLineEnumerator enumerator)
    {
        var lines = new List<string>();
        foreach (var line in enumerator)
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    [Fact]
    public void IndexOf_CharAndCharWithComparer_FindsFirstOccurrenceOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "Alpha_Beta_Alpha".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roExact = ro.IndexOf('B');
        var mutExact = mut.IndexOf('B');
        var roCmp = ro.IndexOf('a', comparer);
        var mutCmp = mut.IndexOf('a', comparer);

        // Assert
        Assert.Equal(6, roExact);
        Assert.Equal(6, mutExact);
        Assert.Equal(0, roCmp);
        Assert.Equal(0, mutCmp);
    }

    [Fact]
    public void IndexOf_SequenceAndSequenceWithComparer_FindsFirstOccurrenceOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "Alpha_Beta_Alpha".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roSeq = ro.IndexOf("Beta".AsSpan());
        var mutSeq = mut.IndexOf("Beta".AsSpan());
        var roCmp = ro.IndexOf("BETA".AsSpan(), comparer);
        var mutCmp = mut.IndexOf("BETA".AsSpan(), comparer);

        // Assert
        Assert.Equal(6, roSeq);
        Assert.Equal(6, mutSeq);
        Assert.Equal(6, roCmp);
        Assert.Equal(6, mutCmp);
    }

    [Theory]
    [InlineData(StringComparison.Ordinal, 10, -1)]
    [InlineData(StringComparison.InvariantCulture, 10, -1)]
    [InlineData(StringComparison.OrdinalIgnoreCase, 0, 10)]
    [InlineData(StringComparison.InvariantCultureIgnoreCase, 0, 10)]
    public void IndexOf_AndLastIndexOf_WithStringComparison_HandleUnicodeCasing(
        StringComparison comparison,
        int expectedIndexOfLower,
        int expectedLastIndexOfUpper)
    {
        // Arrange
        Span<char> buffer = "ПриветÄÖÜ_приветäöü".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roIdx = ro.IndexOf("привет".AsSpan(), comparison);
        var mutIdx = mut.IndexOf("привет".AsSpan(), comparison);
        var roLast = ro.LastIndexOf("ПРИВЕТ".AsSpan(), comparison);
        var mutLast = mut.LastIndexOf("ПРИВЕТ".AsSpan(), comparison);

        // Assert
        Assert.Equal(expectedIndexOfLower, roIdx);
        Assert.Equal(expectedIndexOfLower, mutIdx);
        Assert.Equal(expectedLastIndexOfUpper, roLast);
        Assert.Equal(expectedLastIndexOfUpper, mutLast);
    }

    [Fact]
    public void LastIndexOf_CharAndCharWithComparer_FindsLastOccurrenceOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "Alpha_Beta_Alpha".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roExact = ro.LastIndexOf('a');
        var mutExact = mut.LastIndexOf('a');
        var roCmp = ro.LastIndexOf('A', comparer);
        var mutCmp = mut.LastIndexOf('A', comparer);

        // Assert
        Assert.Equal(15, roExact);
        Assert.Equal(15, mutExact);
        Assert.Equal(15, roCmp);
        Assert.Equal(15, mutCmp);
    }

    [Fact]
    public void LastIndexOf_SequenceAndCustomComparer_CoversNullDefaultEmptyLongerBacktrackAndMiss()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "Abc_aBx_aBz".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roPlain = ro.LastIndexOf("aB".AsSpan());
        var mutPlain = mut.LastIndexOf("aB".AsSpan());
        var roNullCmp = ro.LastIndexOf("aB".AsSpan(), (IEqualityComparer<char>?)null);
        var mutDefaultCmp = mut.LastIndexOf("aB".AsSpan(), EqualityComparer<char>.Default);
        var roEmptyNeedle = ro.LastIndexOf(ReadOnlySpan<char>.Empty, comparer);
        var mutLongerNeedle = mut.LastIndexOf("Abc_aBx_aBz_extra".AsSpan(), comparer);
        var roHeadMiss = ro.LastIndexOf("zzz".AsSpan(), comparer);
        var mutBacktrackHit = mut.LastIndexOf("ABC".AsSpan(), comparer);
        var roBacktrackExhausted = ro.LastIndexOf("ABQ".AsSpan(), comparer);

        // Assert
        Assert.Equal(8, roPlain);
        Assert.Equal(8, mutPlain);
        Assert.Equal(8, roNullCmp);
        Assert.Equal(8, mutDefaultCmp);
        Assert.Equal(buffer.Length, roEmptyNeedle);
        Assert.Equal(-1, mutLongerNeedle);
        Assert.Equal(-1, roHeadMiss);
        Assert.Equal(0, mutBacktrackHit);
        Assert.Equal(-1, roBacktrackExhausted);
    }

    [Fact]
    public void IndexOfAny_TwoAndThreeChars_FindsFirstMatchOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var ro2 = ro.IndexOfAny('b', 'c');
        var mut2 = mut.IndexOfAny('b', 'c');
        var ro2Cmp = ro.IndexOfAny('B', 'C', comparer);
        var mut2Cmp = mut.IndexOfAny('B', 'C', comparer);
        var ro3 = ro.IndexOfAny('x', 'c', '3');
        var mut3 = mut.IndexOfAny('x', 'c', '3');
        var ro3Cmp = ro.IndexOfAny('X', 'C', '3', comparer);
        var mut3Cmp = mut.IndexOfAny('X', 'C', '3', comparer);

        // Assert
        Assert.Equal(2, ro2);
        Assert.Equal(2, mut2);
        Assert.Equal(2, ro2Cmp);
        Assert.Equal(2, mut2Cmp);
        Assert.Equal(4, ro3);
        Assert.Equal(4, mut3);
        Assert.Equal(4, ro3Cmp);
        Assert.Equal(4, mut3Cmp);
    }

    [Fact]
    public void IndexOfAny_SpanAndSearchValuesCharAndString_FindsFirstMatchOrMinusOne()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svDigits = SearchValues.Create("123");
        var svStringsHit = SearchValues.Create(["123", "xyz"], StringComparison.OrdinalIgnoreCase);
        var svStringsMiss = SearchValues.Create(["nope", "missing"], StringComparison.Ordinal);

        // Act
        var roSpan = ro.IndexOfAny("xyz12".AsSpan());
        var mutSpan = mut.IndexOfAny("xyz12".AsSpan());
        var roSpanCmp = ro.IndexOfAny("XYZC".AsSpan(), comparer);
        var mutSpanCmp = mut.IndexOfAny("XYZC".AsSpan(), comparer);
        var roSvChar = ro.IndexOfAny(svDigits);
        var mutSvChar = mut.IndexOfAny(svDigits);
        var roSvStrHit = ro.IndexOfAny(svStringsHit);
        var mutSvStrHit = mut.IndexOfAny(svStringsHit);
        var roSvStrMiss = ro.IndexOfAny(svStringsMiss);
        var mutSvStrMiss = mut.IndexOfAny(svStringsMiss);

        // Assert
        Assert.Equal(6, roSpan);
        Assert.Equal(6, mutSpan);
        Assert.Equal(4, roSpanCmp);
        Assert.Equal(4, mutSpanCmp);
        Assert.Equal(6, roSvChar);
        Assert.Equal(6, mutSvChar);
        Assert.Equal(6, roSvStrHit);
        Assert.Equal(6, mutSvStrHit);
        Assert.Equal(-1, roSvStrMiss);
        Assert.Equal(-1, mutSvStrMiss);
    }

    [Fact]
    public void LastIndexOfAny_AllOverloads_FindLastMatchOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svDigits = SearchValues.Create("123");

        // Act
        var ro2 = ro.LastIndexOfAny('b', 'c');
        var mut2 = mut.LastIndexOfAny('b', 'c');
        var ro2Cmp = ro.LastIndexOfAny('B', 'C', comparer);
        var mut2Cmp = mut.LastIndexOfAny('B', 'C', comparer);
        var ro3 = ro.LastIndexOfAny('x', 'c', '1');
        var mut3 = mut.LastIndexOfAny('x', 'c', '1');
        var ro3Cmp = ro.LastIndexOfAny('X', 'C', '1', comparer);
        var mut3Cmp = mut.LastIndexOfAny('X', 'C', '1', comparer);
        var roSpan = ro.LastIndexOfAny("xyz23".AsSpan());
        var mutSpan = mut.LastIndexOfAny("xyz23".AsSpan());
        var roSpanCmp = ro.LastIndexOfAny("XYZC".AsSpan(), comparer);
        var mutSpanCmp = mut.LastIndexOfAny("XYZC".AsSpan(), comparer);
        var roSv = ro.LastIndexOfAny(svDigits);
        var mutSv = mut.LastIndexOfAny(svDigits);

        // Assert
        Assert.Equal(12, ro2);
        Assert.Equal(12, mut2);
        Assert.Equal(12, ro2Cmp);
        Assert.Equal(12, mut2Cmp);
        Assert.Equal(10, ro3);
        Assert.Equal(10, mut3);
        Assert.Equal(10, ro3Cmp);
        Assert.Equal(10, mut3Cmp);
        Assert.Equal(8, roSpan);
        Assert.Equal(8, mutSpan);
        Assert.Equal(10, roSpanCmp);
        Assert.Equal(10, mutSpanCmp);
        Assert.Equal(8, roSv);
        Assert.Equal(8, mutSv);
    }

    [Fact]
    public void IndexOfAnyExcept_AllOverloads_FindFirstNonExcludedElementOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC");

        // Act
        var allMatch =
            ro.IndexOfAnyExcept('a') == 2 &&
            mut.IndexOfAnyExcept('a') == 2 &&
            ro.IndexOfAnyExcept('A', comparer) == 2 &&
            mut.IndexOfAnyExcept('A', comparer) == 2 &&
            ro.IndexOfAnyExcept('a', 'b') == 4 &&
            mut.IndexOfAnyExcept('a', 'b') == 4 &&
            ro.IndexOfAnyExcept('A', 'B', comparer) == 4 &&
            mut.IndexOfAnyExcept('A', 'B', comparer) == 4 &&
            ro.IndexOfAnyExcept('a', 'b', 'c') == 6 &&
            mut.IndexOfAnyExcept('a', 'b', 'c') == 6 &&
            ro.IndexOfAnyExcept('A', 'B', 'C', comparer) == 6 &&
            mut.IndexOfAnyExcept('A', 'B', 'C', comparer) == 6 &&
            ro.IndexOfAnyExcept("abc1".AsSpan()) == 7 &&
            mut.IndexOfAnyExcept("abc1".AsSpan()) == 7 &&
            ro.IndexOfAnyExcept("ABC1".AsSpan(), comparer) == 7 &&
            mut.IndexOfAnyExcept("ABC1".AsSpan(), comparer) == 7 &&
            ro.IndexOfAnyExcept(svLetters) == 6 &&
            mut.IndexOfAnyExcept(svLetters) == 6;

        // Assert
        Assert.True(allMatch);
    }

    [Fact]
    public void LastIndexOfAnyExcept_AllOverloads_FindLastNonExcludedElementOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC");

        // Act
        var allMatch =
            ro.LastIndexOfAnyExcept('A') == 12 &&
            mut.LastIndexOfAnyExcept('A') == 12 &&
            ro.LastIndexOfAnyExcept('a', comparer) == 12 &&
            mut.LastIndexOfAnyExcept('a', comparer) == 12 &&
            ro.LastIndexOfAnyExcept('A', 'b') == 10 &&
            mut.LastIndexOfAnyExcept('A', 'b') == 10 &&
            ro.LastIndexOfAnyExcept('a', 'B', comparer) == 10 &&
            mut.LastIndexOfAnyExcept('a', 'B', comparer) == 10 &&
            ro.LastIndexOfAnyExcept('A', 'b', 'c') == 8 &&
            mut.LastIndexOfAnyExcept('A', 'b', 'c') == 8 &&
            ro.LastIndexOfAnyExcept('a', 'B', 'C', comparer) == 8 &&
            mut.LastIndexOfAnyExcept('a', 'B', 'C', comparer) == 8 &&
            ro.LastIndexOfAnyExcept("Abc3".AsSpan()) == 7 &&
            mut.LastIndexOfAnyExcept("Abc3".AsSpan()) == 7 &&
            ro.LastIndexOfAnyExcept("abc3".AsSpan(), comparer) == 7 &&
            mut.LastIndexOfAnyExcept("abc3".AsSpan(), comparer) == 7 &&
            ro.LastIndexOfAnyExcept(svLetters) == 8 &&
            mut.LastIndexOfAnyExcept(svLetters) == 8;

        // Assert
        Assert.True(allMatch);
    }

    [Fact]
    public void RangeSearchExtensions_InRangeAndExceptInRange_FindIndicesAndMembershipOnBothViews()
    {
        // Arrange
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roFirstIn = ro.IndexOfAnyInRange('0', '9');
        var mutFirstIn = mut.IndexOfAnyInRange('0', '9');
        var roFirstOut = ro.IndexOfAnyExceptInRange('a', 'z');
        var mutFirstOut = mut.IndexOfAnyExceptInRange('a', 'z');
        var roLastIn = ro.LastIndexOfAnyInRange('0', '9');
        var mutLastIn = mut.LastIndexOfAnyInRange('0', '9');
        var roLastOut = ro.LastIndexOfAnyExceptInRange('a', 'z');
        var mutLastOut = mut.LastIndexOfAnyExceptInRange('a', 'z');
        var containsResults =
            ro.ContainsAnyInRange('0', '9') &&
            mut.ContainsAnyInRange('0', '9') &&
            ro.ContainsAnyExceptInRange('a', 'z') &&
            mut.ContainsAnyExceptInRange('a', 'z');

        // Assert
        Assert.Equal(6, roFirstIn);
        Assert.Equal(6, mutFirstIn);
        Assert.Equal(6, roFirstOut);
        Assert.Equal(6, mutFirstOut);
        Assert.Equal(8, roLastIn);
        Assert.Equal(8, mutLastIn);
        Assert.Equal(14, roLastOut);
        Assert.Equal(14, mutLastOut);
        Assert.True(containsResults);
    }

    [Fact]
    public void Contains_AndContainsAny_AllOverloads_DetectMatchesOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svDigits = SearchValues.Create("123");
        var svStringsHit = SearchValues.Create(["123", "xyz"], StringComparison.OrdinalIgnoreCase);
        var svStringsMiss = SearchValues.Create(["nope", "missing"], StringComparison.Ordinal);

        // Act
        var containsOk =
            ro.Contains('2') &&
            mut.Contains('2') &&
            ro.Contains('C', comparer) &&
            mut.Contains('C', comparer) &&
            ro.Contains("CC123".AsSpan(), StringComparison.OrdinalIgnoreCase) &&
            mut.Contains("CC123".AsSpan(), StringComparison.OrdinalIgnoreCase);

        var containsAnyOk =
            ro.ContainsAny('1', '9') &&
            mut.ContainsAny('1', '9') &&
            ro.ContainsAny('B', 'Z', comparer) &&
            mut.ContainsAny('B', 'Z', comparer) &&
            ro.ContainsAny('x', 'y', '3') &&
            mut.ContainsAny('x', 'y', '3') &&
            ro.ContainsAny('X', 'Y', 'C', comparer) &&
            mut.ContainsAny('X', 'Y', 'C', comparer) &&
            ro.ContainsAny("xyz2".AsSpan()) &&
            mut.ContainsAny("xyz2".AsSpan()) &&
            ro.ContainsAny("XYZC".AsSpan(), comparer) &&
            mut.ContainsAny("XYZC".AsSpan(), comparer) &&
            ro.ContainsAny(svDigits) &&
            mut.ContainsAny(svDigits) &&
            ro.ContainsAny(svStringsHit) &&
            mut.ContainsAny(svStringsHit) &&
            !ro.ContainsAny(svStringsMiss) &&
            !mut.ContainsAny(svStringsMiss);

        // Assert
        Assert.True(containsOk);
        Assert.True(containsAnyOk);
    }

    [Fact]
    public void ContainsAnyExcept_AllOverloads_DetectNonExcludedCharactersOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var svLetters = SearchValues.Create("abcABC");

        // Act
        var allExpected =
            ro.ContainsAnyExcept('a') &&
            mut.ContainsAnyExcept('a') &&
            ro.ContainsAnyExcept('A', comparer) &&
            mut.ContainsAnyExcept('A', comparer) &&
            ro.ContainsAnyExcept('a', 'b') &&
            mut.ContainsAnyExcept('a', 'b') &&
            ro.ContainsAnyExcept('A', 'B', comparer) &&
            mut.ContainsAnyExcept('A', 'B', comparer) &&
            ro.ContainsAnyExcept('a', 'b', 'c') &&
            mut.ContainsAnyExcept('a', 'b', 'c') &&
            ro.ContainsAnyExcept('A', 'B', 'C', comparer) &&
            mut.ContainsAnyExcept('A', 'B', 'C', comparer) &&
            ro.ContainsAnyExcept("abc1".AsSpan()) &&
            mut.ContainsAnyExcept("abc1".AsSpan()) &&
            !ro.ContainsAnyExcept("ABC123".AsSpan(), comparer) &&
            !mut.ContainsAnyExcept("ABC123".AsSpan(), comparer) &&
            ro.ContainsAnyExcept(svLetters) &&
            mut.ContainsAnyExcept(svLetters);

        // Assert
        Assert.True(allExpected);
    }

    [Fact]
    public void StartsWith_AndEndsWith_AllOverloads_MatchAffixesOnReadOnlyAndMutable()
    {
        // Arrange
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> asciiBuf = "Alpha_Beta_Alpha".ToCharArray();
        var mutAscii = Utf16StringView.FromUtf16Span(asciiBuf);
        ReadOnlyUtf16StringView roAscii = mutAscii;

        Span<char> uniBuf = "ПриветÄÖÜ_приветäöü".ToCharArray();
        var mutUni = Utf16StringView.FromUtf16Span(uniBuf);
        ReadOnlyUtf16StringView roUni = mutUni;

        // Act
        var startsOk =
            roAscii.StartsWith('A') &&
            mutAscii.StartsWith('A') &&
            roAscii.StartsWith('a', comparer) &&
            mutAscii.StartsWith('a', comparer) &&
            roAscii.StartsWith("Alpha".AsSpan()) &&
            mutAscii.StartsWith("Alpha".AsSpan()) &&
            roAscii.StartsWith("ALPHA".AsSpan(), comparer) &&
            mutAscii.StartsWith("ALPHA".AsSpan(), comparer) &&
            roUni.StartsWith("приветäöü".AsSpan(), StringComparison.OrdinalIgnoreCase) &&
            mutUni.StartsWith("приветäöü".AsSpan(), StringComparison.OrdinalIgnoreCase);

        var endsOk =
            roAscii.EndsWith('a') &&
            mutAscii.EndsWith('a') &&
            roAscii.EndsWith('A', comparer) &&
            mutAscii.EndsWith('A', comparer) &&
            roAscii.EndsWith("Alpha".AsSpan()) &&
            mutAscii.EndsWith("Alpha".AsSpan()) &&
            roAscii.EndsWith("ALPHA".AsSpan(), comparer) &&
            mutAscii.EndsWith("ALPHA".AsSpan(), comparer) &&
            roUni.EndsWith("ПРИВЕТÄÖÜ".AsSpan(), StringComparison.InvariantCultureIgnoreCase) &&
            mutUni.EndsWith("ПРИВЕТÄÖÜ".AsSpan(), StringComparison.InvariantCultureIgnoreCase);

        // Assert
        Assert.True(startsOk);
        Assert.True(endsOk);
    }

    [Fact]
    public void Equals_SequenceEqual_CompareTo_SequenceCompareTo_AndCommonPrefixLength_CoverAllOverloads()
    {
        // Arrange
        var charEq = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "abABab_cd".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var eqOk =
            ro.Equals("ABABAB_CD".AsSpan(), StringComparison.OrdinalIgnoreCase) &&
            mut.Equals("ABABAB_CD".AsSpan(), StringComparison.OrdinalIgnoreCase) &&
            ro.SequenceEqual("abABab_cd".AsSpan()) &&
            mut.SequenceEqual("abABab_cd".AsSpan()) &&
            ro.SequenceEqual("ABABAB_CD".AsSpan(), charEq) &&
            mut.SequenceEqual("ABABAB_CD".AsSpan(), charEq);

        var cmpOk =
            ro.CompareTo("ABABAB_CD".AsSpan(), StringComparison.OrdinalIgnoreCase) == 0 &&
            mut.CompareTo("ABABAB_CD".AsSpan(), StringComparison.OrdinalIgnoreCase) == 0 &&
            ro.SequenceCompareTo("abABab_cd".AsSpan()) == 0 &&
            mut.SequenceCompareTo("abABab_cd".AsSpan()) == 0 &&
            ro.SequenceCompareTo("abABab_ce".AsSpan(), DescendingCharComparer.Instance) > 0 &&
            mut.SequenceCompareTo("abABab_ce".AsSpan(), DescendingCharComparer.Instance) > 0;

        var roPrefixExact = ro.CommonPrefixLength("ab__xx".AsSpan());
        var mutPrefixExact = mut.CommonPrefixLength("ab__xx".AsSpan());
        var roPrefixCmp = ro.CommonPrefixLength("ababab!zz".AsSpan(), charEq);
        var mutPrefixCmp = mut.CommonPrefixLength("ababab!zz".AsSpan(), charEq);

        // Assert
        Assert.True(eqOk);
        Assert.True(cmpOk);
        Assert.Equal(2, roPrefixExact);
        Assert.Equal(2, mutPrefixExact);
        Assert.Equal(6, roPrefixCmp);
        Assert.Equal(6, mutPrefixCmp);
    }

    [Fact]
    public void Count_AndCountAny_AllOverloads_CountOccurrencesOnReadOnlyAndMutable()
    {
        // Arrange
        var charEq = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buffer = "abABab_cd".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;
        var sv = SearchValues.Create("ac");

        // Act
        var allMatch =
            ro.Count('a') == 2 &&
            mut.Count('a') == 2 &&
            ro.Count('a', charEq) == 3 &&
            mut.Count('a', charEq) == 3 &&
            ro.Count("ab".AsSpan()) == 2 &&
            mut.Count("ab".AsSpan()) == 2 &&
            ro.Count("ab".AsSpan(), charEq) == 3 &&
            mut.Count("ab".AsSpan(), charEq) == 3 &&
            ro.CountAny(sv) == 3 &&
            mut.CountAny(sv) == 3 &&
            ro.CountAny('a', 'c') == 3 &&
            mut.CountAny('a', 'c') == 3 &&
            ro.CountAny("ac".AsSpan(), charEq) == 4 &&
            mut.CountAny("ac".AsSpan(), charEq) == 4;

        // Assert
        Assert.True(allMatch);
    }

    [Fact]
    public void BinarySearch_BoxedComparableRefStructComparableAndCustomComparer_FindTargetIndices()
    {
        // Arrange
        Span<char> sortedAsc = "abcdefgh".ToCharArray();
        var mutAsc = Utf16StringView.FromUtf16Span(sortedAsc);
        ReadOnlyUtf16StringView roAsc = mutAsc;

        Span<char> sortedDesc = "hgfedcba".ToCharArray();
        var mutDesc = Utf16StringView.FromUtf16Span(sortedDesc);
        ReadOnlyUtf16StringView roDesc = mutDesc;

        // Act
        var roBoxed = roAsc.BinarySearch((IComparable<char>)'e');
        var mutBoxed = mutAsc.BinarySearch((IComparable<char>)'e');
        var roRefStruct = roAsc.BinarySearch(new RefCharComparable('e'));
        var mutRefStruct = mutAsc.BinarySearch(new RefCharComparable('e'));
        var roComparer = roDesc.BinarySearch('c', DescendingCharComparer.Instance);
        var mutComparer = mutDesc.BinarySearch('c', DescendingCharComparer.Instance);

        // Assert
        Assert.Equal(4, roBoxed);
        Assert.Equal(4, mutBoxed);
        Assert.Equal(4, roRefStruct);
        Assert.Equal(4, mutRefStruct);
        Assert.Equal(5, roComparer);
        Assert.Equal(5, mutComparer);
    }

    [Fact]
    public void Overlaps_WithAndWithoutOffset_DetectsSharedAndDisjointMemory()
    {
        // Arrange
        Span<char> buffer = "abABab_cd".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buffer);
        ReadOnlyUtf16StringView ro = mut;

        // Act
        var roOverlaps = ro.Overlaps(buffer[2..6]);
        var mutOverlaps = mut.Overlaps(buffer[2..6]);
        var roDisjoint = ro.Overlaps("disjoint".AsSpan());
        var mutDisjoint = mut.Overlaps("disjoint".AsSpan());
        var roWithOffset = ro.Overlaps(buffer[3..], out var offRo);
        var mutWithOffset = mut.Overlaps(buffer[4..], out var offMut);
        var roDisjointOffset = ro.Overlaps("disjoint".AsSpan(), out _);
        var mutDisjointOffset = mut.Overlaps("disjoint".AsSpan(), out _);

        // Assert
        Assert.True(roOverlaps);
        Assert.True(mutOverlaps);
        Assert.False(roDisjoint);
        Assert.False(mutDisjoint);
        Assert.True(roWithOffset);
        Assert.Equal(3, offRo);
        Assert.True(mutWithOffset);
        Assert.Equal(4, offMut);
        Assert.False(roDisjointOffset);
        Assert.False(mutDisjointOffset);
    }

    [Fact]
    public void Trim_TrimStart_AndTrimEnd_WhiteSpaceCharAndSpan_PreserveViewMutability()
    {
        // Arrange
        Span<char> wsBuf = " \t\u00A0\u2000Привет\u2000\u3000\r\n ".ToCharArray();
        var mutWs = Utf16StringView.FromUtf16Span(wsBuf);
        ReadOnlyUtf16StringView roWs = mutWs;

        Span<char> symBuf = "--__token__--".ToCharArray();
        var mutSym = Utf16StringView.FromUtf16Span(symBuf);
        ReadOnlyUtf16StringView roSym = mutSym;

        // Act
        var emptyTrimmed = ReadOnlyUtf16StringView.Empty.Trim().IsEmpty && Utf16StringView.Empty.Trim().IsEmpty;
        var wsTrimmed =
            roWs.Trim().ToString() == "Привет" &&
            roWs.TrimStart().ToString() == "Привет\u2000\u3000\r\n " &&
            roWs.TrimEnd().ToString() == " \t\u00A0\u2000Привет" &&
            mutWs.Trim().ToString() == "Привет" &&
            mutWs.TrimStart().ToString() == "Привет\u2000\u3000\r\n " &&
            mutWs.TrimEnd().ToString() == " \t\u00A0\u2000Привет";

        var charTrimmed =
            roSym.Trim('-').ToString() == "__token__" &&
            roSym.TrimStart('-').ToString() == "__token__--" &&
            roSym.TrimEnd('-').ToString() == "--__token__" &&
            mutSym.Trim('-').ToString() == "__token__" &&
            mutSym.TrimStart('-').ToString() == "__token__--" &&
            mutSym.TrimEnd('-').ToString() == "--__token__";

        var spanTrimmed =
            roSym.Trim("-_".AsSpan()).ToString() == "token" &&
            roSym.TrimStart("-_".AsSpan()).ToString() == "token__--" &&
            roSym.TrimEnd("-_".AsSpan()).ToString() == "--__token" &&
            mutSym.Trim("-_".AsSpan()).ToString() == "token" &&
            mutSym.TrimStart("-_".AsSpan()).ToString() == "token__--" &&
            mutSym.TrimEnd("-_".AsSpan()).ToString() == "--__token";

        // Assert
        Assert.True(emptyTrimmed);
        Assert.True(wsTrimmed);
        Assert.True(charTrimmed);
        Assert.True(spanTrimmed);
    }

    [Fact]
    public void Split_AndSplitAny_EnumeratorsAndDestinationRanges_SplitOnReadOnlyAndMutable()
    {
        // Arrange
        Span<char> csvBuf = " one , , two ; three ".ToCharArray();
        var mutCsv = Utf16StringView.FromUtf16Span(csvBuf);
        ReadOnlyUtf16StringView roCsv = mutCsv;

        Span<char> seqBuf = "a::b::::c".ToCharArray();
        var mutSeq = Utf16StringView.FromUtf16Span(seqBuf);
        ReadOnlyUtf16StringView roSeq = mutSeq;

        Span<char> multiStrBuf = " alpha ::  || beta || gamma :: ".ToCharArray();
        var mutMultiStr = Utf16StringView.FromUtf16Span(multiStrBuf);
        ReadOnlyUtf16StringView roMultiStr = mutMultiStr;

        var svSep = SearchValues.Create(",;");
        ReadOnlySpan<string> stringSeparators = ["::", "||"];
        Span<Range> ranges = stackalloc Range[8];

        // Act
        var roSplitChar = CollectSplit(roCsv, roCsv.Split(','));
        var mutSplitChar = CollectSplit(mutCsv, mutCsv.Split(','));
        var roSplitSeq = CollectSplit(roSeq, roSeq.Split("::".AsSpan()));
        var mutSplitSeq = CollectSplit(mutSeq, mutSeq.Split("::".AsSpan()));
        var roSplitAnyParams = CollectSplit(roCsv, roCsv.SplitAny(',', ';'));
        var mutSplitAnyParams = CollectSplit(mutCsv, mutCsv.SplitAny(',', ';'));
        var roSplitAnySv = CollectSplit(roCsv, roCsv.SplitAny(svSep));
        var mutSplitAnySv = CollectSplit(mutCsv, mutCsv.SplitAny(svSep));

        var roRangeCharCount = roCsv.Split(ranges, ',', StringSplitOptions.None);
        var mutRangeCharCount = mutCsv.Split(ranges, ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var roRangeSeqCount = roSeq.Split(ranges, "::".AsSpan(), StringSplitOptions.None);
        var mutRangeSeqCount = mutSeq.Split(ranges, "::".AsSpan(), StringSplitOptions.RemoveEmptyEntries);
        var roRangeAnyCharCount = roCsv.SplitAny(ranges, ",;".AsSpan(), StringSplitOptions.TrimEntries);
        var mutRangeAnyCharCount = mutCsv.SplitAny(ranges, ",;".AsSpan(), StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var roRangeAnyStrCount = roMultiStr.SplitAny(ranges, stringSeparators, StringSplitOptions.TrimEntries);
        var mutRangeAnyStrCount = mutMultiStr.SplitAny(ranges, stringSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var firstStrToken = mutMultiStr[ranges[0]].ToString();
        var lastStrToken = mutMultiStr[ranges[2]].ToString();

        // Assert
        Assert.Equal(ExpectedThreeSplitParts, roSplitChar);
        Assert.Equal(ExpectedThreeSplitParts, mutSplitChar);
        Assert.Equal(ExpectedFourSeqParts, roSplitSeq);
        Assert.Equal(ExpectedFourSeqParts, mutSplitSeq);
        Assert.Equal(ExpectedFourAnyParts, roSplitAnyParams);
        Assert.Equal(ExpectedFourAnyParts, mutSplitAnyParams);
        Assert.Equal(ExpectedFourAnyParts, roSplitAnySv);
        Assert.Equal(ExpectedFourAnyParts, mutSplitAnySv);
        Assert.Equal(3, roRangeCharCount);
        Assert.Equal(2, mutRangeCharCount);
        Assert.Equal(4, roRangeSeqCount);
        Assert.Equal(3, mutRangeSeqCount);
        Assert.Equal(4, roRangeAnyCharCount);
        Assert.Equal(3, mutRangeAnyCharCount);
        Assert.Equal(5, roRangeAnyStrCount);
        Assert.Equal(3, mutRangeAnyStrCount);
        Assert.Equal("alpha", firstStrToken);
        Assert.Equal("gamma", lastStrToken);
    }

    [Fact]
    public void EnumerateLines_CrLfAndLfBreaks_IteratesLinesOnReadOnlyAndMutable()
    {
        // Arrange
        Span<char> linesBuf = "l1\r\nl2\nl3".ToCharArray();
        var mutLines = Utf16StringView.FromUtf16Span(linesBuf);
        ReadOnlyUtf16StringView roLines = mutLines;

        // Act
        var roCollected = CollectLines(roLines.EnumerateLines());
        var mutCollected = CollectLines(mutLines.EnumerateLines());

        // Assert
        Assert.Equal(ExpectedThreeLines, roCollected);
        Assert.Equal(ExpectedThreeLines, mutCollected);
    }

    [Fact]
    public void CaseConversionExtensions_ToLowerAndToUpperVariants_ConvertUnicodeAndReturnMinusOneWhenTooSmall()
    {
        // Arrange
        Span<char> upperUniBuf = "ПриветÄÖÜ".ToCharArray();
        var mutUpper = Utf16StringView.FromUtf16Span(upperUniBuf);
        ReadOnlyUtf16StringView roUpper = mutUpper;

        Span<char> lowerUniBuf = "приветäöü".ToCharArray();
        var mutLower = Utf16StringView.FromUtf16Span(lowerUniBuf);
        ReadOnlyUtf16StringView roLower = mutLower;
        Span<char> dstRoLower = stackalloc char[9];
        Span<char> dstMutLower = stackalloc char[9];
        Span<char> dstRoLowerInv = stackalloc char[9];
        Span<char> dstMutLowerInv = stackalloc char[9];
        Span<char> dstRoUpper = stackalloc char[9];
        Span<char> dstMutUpper = stackalloc char[9];
        Span<char> dstRoUpperInv = stackalloc char[9];
        Span<char> dstMutUpperInv = stackalloc char[9];

        // Act
        var w1 = roUpper.ToLower(dstRoLower, CultureInfo.InvariantCulture);
        var w2 = mutUpper.ToLower(dstMutLower, CultureInfo.InvariantCulture);
        var w3 = roUpper.ToLowerInvariant(dstRoLowerInv);
        var w4 = mutUpper.ToLowerInvariant(dstMutLowerInv);
        var w5 = roLower.ToUpper(dstRoUpper, CultureInfo.InvariantCulture);
        var w6 = mutLower.ToUpper(dstMutUpper, CultureInfo.InvariantCulture);
        var w7 = roLower.ToUpperInvariant(dstRoUpperInv);
        var w8 = mutLower.ToUpperInvariant(dstMutUpperInv);
        var failRo = roUpper.ToLowerInvariant(dstRoLower[..2]);
        var failMut = mutLower.ToUpperInvariant(dstRoUpper[..2]);

        // Assert
        Assert.Equal(9, w1);
        Assert.Equal("приветäöü", dstRoLower.ToString());
        Assert.Equal(9, w2);
        Assert.Equal("приветäöü", dstMutLower.ToString());
        Assert.Equal(9, w3);
        Assert.Equal("приветäöü", dstRoLowerInv.ToString());
        Assert.Equal(9, w4);
        Assert.Equal("приветäöü", dstMutLowerInv.ToString());
        Assert.Equal(9, w5);
        Assert.Equal("ПРИВЕТÄÖÜ", dstRoUpper.ToString());
        Assert.Equal(9, w6);
        Assert.Equal("ПРИВЕТÄÖÜ", dstMutUpper.ToString());
        Assert.Equal(9, w7);
        Assert.Equal("ПРИВЕТÄÖÜ", dstRoUpperInv.ToString());
        Assert.Equal(9, w8);
        Assert.Equal("ПРИВЕТÄÖÜ", dstMutUpperInv.ToString());
        Assert.Equal(-1, failRo);
        Assert.Equal(-1, failMut);
    }

    [Fact]
    public void Replace_DestinationSpanAndInPlaceAndReverse_TransformCharactersOnBothViews()
    {
        // Arrange
        var charEq = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> src = "aAbBcC".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(src);
        ReadOnlyUtf16StringView ro = mut;
        var sv = SearchValues.Create("aB");
        Span<char> dst1 = stackalloc char[6];
        Span<char> dst2 = stackalloc char[6];
        Span<char> dst3 = stackalloc char[6];
        Span<char> dst4 = stackalloc char[6];
        Span<char> dst5 = stackalloc char[6];
        Span<char> dst6 = stackalloc char[6];
        Span<char> dst7 = stackalloc char[6];
        Span<char> dst8 = stackalloc char[6];

        // Act
        ro.Replace(dst1, 'a', 'x');
        mut.Replace(dst2, 'b', 'y');
        ro.Replace(dst3, 'a', 'z', charEq);
        mut.Replace(dst4, 'c', 'w', charEq);
        ro.ReplaceAny(dst5, sv, '_');
        mut.ReplaceAny(dst6, sv, '-');
        ro.ReplaceAnyExcept(dst7, sv, '*');
        mut.ReplaceAnyExcept(dst8, sv, '#');

        mut.Replace('A', 'q');
        var afterReplace1 = mut.ToString();
        mut.Replace('b', 'p', charEq);
        var afterReplaceCmp = mut.ToString();
        mut.ReplaceAny(SearchValues.Create("qp"), '1');
        var afterReplaceAny = mut.ToString();
        mut.ReplaceAnyExcept(SearchValues.Create("1"), '0');
        var afterReplaceAnyExcept = mut.ToString();
        mut.Reverse();
        var afterReverse = mut.ToString();

        // Assert
        Assert.Equal("xAbBcC", dst1.ToString());
        Assert.Equal("aAyBcC", dst2.ToString());
        Assert.Equal("zzbBcC", dst3.ToString());
        Assert.Equal("aAbBww", dst4.ToString());
        Assert.Equal("_Ab_cC", dst5.ToString());
        Assert.Equal("-Ab-cC", dst6.ToString());
        Assert.Equal("a**B**", dst7.ToString());
        Assert.Equal("a##B##", dst8.ToString());
        Assert.Equal("aqbBcC", afterReplace1);
        Assert.Equal("aqppcC", afterReplaceCmp);
        Assert.Equal("a111cC", afterReplaceAny);
        Assert.Equal("011100", afterReplaceAnyExcept);
        Assert.Equal("001110", afterReverse);
    }

    [Fact]
    public void Sort_AllKeysOnlyAndKeyValueOverloads_SortInPlace()
    {
        // Arrange
        var sortView = Utf16StringView.FromUtf16Span("dbca".ToCharArray());
        var kvView = Utf16StringView.FromUtf16Span("cba".ToCharArray());
        Span<int> values = [300, 200, 100];

        // Act
        sortView.Sort();
        var ascDefault = sortView.ToString();
        sortView.Sort(DescendingCharComparer.Instance);
        var descComparer = sortView.ToString();
        sortView.Sort(static (a, b) => a.CompareTo(b));
        var ascDelegate = sortView.ToString();

        kvView.Sort(values);
        var kvAscKeys = kvView.ToString();
        var kvAscVals = values.ToArray();

        kvView.Sort(values, DescendingCharComparer.Instance);
        var kvDescKeys = kvView.ToString();
        var kvDescVals = values.ToArray();

        kvView.Sort(values, static (a, b) => a.CompareTo(b));
        var kvDelKeys = kvView.ToString();
        var kvDelVals = values.ToArray();

        // Assert
        Assert.Equal("abcd", ascDefault);
        Assert.Equal("dcba", descComparer);
        Assert.Equal("abcd", ascDelegate);
        Assert.Equal("abc", kvAscKeys);
        Assert.Equal(ExpectedAscendingValues, kvAscVals);
        Assert.Equal("cba", kvDescKeys);
        Assert.Equal(ExpectedDescendingValues, kvDescVals);
        Assert.Equal("abc", kvDelKeys);
        Assert.Equal(ExpectedAscendingValues, kvDelVals);
    }

    [Fact]
    public void IsWhiteSpace_Normalization_AndToImmutableArray_WorkOnReadOnlyAndMutable()
    {
        // Arrange
        Span<char> ws = " \t\u00A0\u2000 ".ToCharArray();
        Span<char> nonWs = " \u00A0x ".ToCharArray();
        Span<char> decomposed = "A\u0308O\u0308U\u0308".ToCharArray();
        var mutDecomposed = Utf16StringView.FromUtf16Span(decomposed);
        ReadOnlyUtf16StringView roDecomposed = mutDecomposed;
        Span<char> precomposed = "ÄÖÜ".ToCharArray();
        var mutPrecomposed = Utf16StringView.FromUtf16Span(precomposed);
        Span<char> normDstRo = stackalloc char[16];
        Span<char> normDstMut = stackalloc char[16];
        Span<char> normDstD = stackalloc char[16];

        // Act
        var wsCheck =
            ReadOnlyUtf16StringView.FromUtf16Span(ws).IsWhiteSpace() &&
            Utf16StringView.FromUtf16Span(ws).IsWhiteSpace() &&
            !ReadOnlyUtf16StringView.FromUtf16Span(nonWs).IsWhiteSpace() &&
            !Utf16StringView.FromUtf16Span(nonWs).IsWhiteSpace();

        var normFormsCheck =
            !roDecomposed.IsNormalized() &&
            !mutDecomposed.IsNormalized(NormalizationForm.FormC) &&
            roDecomposed.IsNormalized(NormalizationForm.FormD) &&
            mutDecomposed.IsNormalized(NormalizationForm.FormD) &&
            mutPrecomposed.IsNormalized();

        var roLenC = roDecomposed.GetNormalizedLength();
        var mutLenC = mutDecomposed.GetNormalizedLength(NormalizationForm.FormC);
        var mutLenD = mutPrecomposed.GetNormalizedLength(NormalizationForm.FormD);
        var roNormOk = roDecomposed.TryNormalize(normDstRo, out var writtenRo);
        var mutNormOk = mutDecomposed.TryNormalize(normDstMut, out var writtenMut, NormalizationForm.FormC);
        var roNormTooSmall = roDecomposed.TryNormalize(normDstRo[..1], out _);
        var mutNormDOk = mutPrecomposed.TryNormalize(normDstD, out var writtenD, NormalizationForm.FormD);

        ImmutableArray<char> immRo = ReadOnlyUtf16StringView.FromString("abc").ToImmutableArray();
        ImmutableArray<char> immMut = Utf16StringView.FromUtf16Span("abc".ToCharArray()).ToImmutableArray();

        // Assert
        Assert.True(wsCheck);
        Assert.True(normFormsCheck);
        Assert.True(roLenC >= 3);
        Assert.Equal(roLenC, mutLenC);
        Assert.True(mutLenD >= 6);
        Assert.True(roNormOk);
        Assert.Equal("ÄÖÜ", normDstRo[..writtenRo].ToString());
        Assert.True(mutNormOk);
        Assert.Equal("ÄÖÜ", normDstMut[..writtenMut].ToString());
        Assert.False(roNormTooSmall);
        Assert.True(mutNormDOk);
        Assert.Equal("A\u0308O\u0308U\u0308", normDstD[..writtenD].ToString());
        Assert.Equal("abc", new string(immRo.AsSpan()));
        Assert.Equal("abc", new string(immMut.AsSpan()));
    }

    [Fact]
    public void TryWrite_InterpolatedAndCompositeFormatAllOverloads_WriteOrReturnFalseWhenTooSmall()
    {
        // Arrange
        var fmt1 = CompositeFormat.Parse("One:{0}");
        var fmt2 = CompositeFormat.Parse("Two:{0}-{1}");
        var fmt3 = CompositeFormat.Parse("Three:{0}-{1}-{2}");
        var fmt4 = CompositeFormat.Parse("Four:{0}-{1}-{2}-{3}");
        object?[] objArray = [1, "two", 3, "four"];
        ReadOnlySpan<object?> objSpan = objArray;

        Span<char> bInterp = stackalloc char[16];
        Span<char> bInterpProv = stackalloc char[16];
        Span<char> b1 = stackalloc char[16];
        Span<char> b2 = stackalloc char[16];
        Span<char> b3 = stackalloc char[24];
        Span<char> bArr = stackalloc char[32];
        Span<char> bSpan = stackalloc char[32];
        Span<char> bInline = stackalloc char[32];
        Span<char> bTiny = stackalloc char[2];
        var tinyDest = Utf16StringView.FromUtf16Span(bTiny);

        // Act
        var okInterp = Utf16StringView.FromUtf16Span(bInterp).TryWrite($"A={7}", out var wInterp);
        var failInterp = tinyDest.TryWrite($"TooLong={12345}", out _);
        var okInterpProv = Utf16StringView.FromUtf16Span(bInterpProv).TryWrite(CultureInfo.InvariantCulture, $"B={4.25:F2}", out var wInterpProv);
        var failInterpProv = tinyDest.TryWrite(CultureInfo.InvariantCulture, $"TooLong={12345}", out _);
        var ok1 = Utf16StringView.FromUtf16Span(b1).TryWrite(CultureInfo.InvariantCulture, fmt1, out var w1, 42);
        var fail1 = tinyDest.TryWrite(CultureInfo.InvariantCulture, fmt1, out _, 42);
        var ok2 = Utf16StringView.FromUtf16Span(b2).TryWrite(CultureInfo.InvariantCulture, fmt2, out var w2, 10, "ok");
        var ok3 = Utf16StringView.FromUtf16Span(b3).TryWrite(CultureInfo.InvariantCulture, fmt3, out var w3, 1, 2.5, "end");
        var okArr = Utf16StringView.FromUtf16Span(bArr).TryWrite(CultureInfo.InvariantCulture, fmt4, out var wArr, args: objArray);
        var okSpan = Utf16StringView.FromUtf16Span(bSpan).TryWrite(CultureInfo.InvariantCulture, fmt4, out var wSpan, objSpan);
        var okInline = Utf16StringView.FromUtf16Span(bInline).TryWrite(CultureInfo.InvariantCulture, fmt4, out var wInline, 9, 8, 7, 6);
        var failSpan = tinyDest.TryWrite(CultureInfo.InvariantCulture, fmt4, out _, objSpan);

        // Assert
        Assert.True(okInterp);
        Assert.Equal("A=7", bInterp[..wInterp].ToString());
        Assert.False(failInterp);
        Assert.True(okInterpProv);
        Assert.Equal("B=4.25", bInterpProv[..wInterpProv].ToString());
        Assert.False(failInterpProv);
        Assert.True(ok1);
        Assert.Equal("One:42", b1[..w1].ToString());
        Assert.False(fail1);
        Assert.True(ok2);
        Assert.Equal("Two:10-ok", b2[..w2].ToString());
        Assert.True(ok3);
        Assert.Equal("Three:1-2.5-end", b3[..w3].ToString());
        Assert.True(okArr);
        Assert.Equal("Four:1-two-3-four", bArr[..wArr].ToString());
        Assert.True(okSpan);
        Assert.Equal("Four:1-two-3-four", bSpan[..wSpan].ToString());
        Assert.True(okInline);
        Assert.Equal("Four:9-8-7-6", bInline[..wInline].ToString());
        Assert.False(failSpan);
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void Net11Extensions_WhiteSpaceSearchMinMaxAndOrdinalCasing_WorkOnReadOnlyAndMutable()
    {
        // Arrange
        Span<char> wsBuf = "\u00A0ab\u2000".ToCharArray();
        var mutWs = Utf16StringView.FromUtf16Span(wsBuf);
        ReadOnlyUtf16StringView roWs = mutWs;

        Span<char> sampleBuf = "ПриветÄÖÜ_aBd".ToCharArray();
        var mutSample = Utf16StringView.FromUtf16Span(sampleBuf);
        ReadOnlyUtf16StringView roSample = mutSample;
        Span<char> dstRoLower = stackalloc char[13];
        Span<char> dstMutLower = stackalloc char[13];
        Span<char> dstRoUpper = stackalloc char[13];
        Span<char> dstMutUpper = stackalloc char[13];

        // Act
        var wsOk =
            roWs.ContainsAnyWhiteSpace() &&
            mutWs.ContainsAnyWhiteSpace() &&
            roWs.IndexOfAnyWhiteSpace() == 0 &&
            mutWs.IndexOfAnyWhiteSpace() == 0 &&
            roWs.IndexOfAnyExceptWhiteSpace() == 1 &&
            mutWs.IndexOfAnyExceptWhiteSpace() == 1 &&
            roWs.LastIndexOfAnyWhiteSpace() == 3 &&
            mutWs.LastIndexOfAnyWhiteSpace() == 3 &&
            roWs.LastIndexOfAnyExceptWhiteSpace() == 2 &&
            mutWs.LastIndexOfAnyExceptWhiteSpace() == 2;

        var minMaxOk =
            roSample.Min() == 'B' &&
            mutSample.Min() == 'B' &&
            roSample.Max() == 'т' &&
            mutSample.Max() == 'т' &&
            roSample.Min(DescendingCharComparer.Instance) == 'т' &&
            mutSample.Min(DescendingCharComparer.Instance) == 'т' &&
            roSample.Max(DescendingCharComparer.Instance) == 'B' &&
            mutSample.Max(DescendingCharComparer.Instance) == 'B';

        var w1 = roSample.ToLowerOrdinal(dstRoLower);
        var w2 = mutSample.ToLowerOrdinal(dstMutLower);
        var w3 = roSample.ToUpperOrdinal(dstRoUpper);
        var w4 = mutSample.ToUpperOrdinal(dstMutUpper);

        // Assert
        Assert.True(wsOk);
        Assert.True(minMaxOk);
        Assert.Equal(13, w1);
        Assert.Equal("приветäöü_abd", dstRoLower.ToString());
        Assert.Equal(13, w2);
        Assert.Equal("приветäöü_abd", dstMutLower.ToString());
        Assert.Equal(13, w3);
        Assert.Equal("ПРИВЕТÄÖÜ_ABD", dstRoUpper.ToString());
        Assert.Equal(13, w4);
        Assert.Equal("ПРИВЕТÄÖÜ_ABD", dstMutUpper.ToString());
    }

    [Fact]
    public void Net11Extensions_MinAndMaxOnEmptyViews_ThrowInvalidOperationException()
    {
        // Arrange
        IComparer<char> comparer = DescendingCharComparer.Instance;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf16StringView.Empty.Min());
        Assert.Throws<InvalidOperationException>(() => _ = ReadOnlyUtf16StringView.Empty.Min(comparer));
        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf16StringView.Empty.Max());
        Assert.Throws<InvalidOperationException>(() => _ = ReadOnlyUtf16StringView.Empty.Max(comparer));
        Assert.Throws<InvalidOperationException>(static () => _ = Utf16StringView.Empty.Min());
        Assert.Throws<InvalidOperationException>(() => _ = Utf16StringView.Empty.Min(comparer));
        Assert.Throws<InvalidOperationException>(static () => _ = Utf16StringView.Empty.Max());
        Assert.Throws<InvalidOperationException>(() => _ = Utf16StringView.Empty.Max(comparer));
    }
#endif

    [Fact]
    public void TryWrite_CompositeFormatWithExplicitObjectArray_FormatsIntoMutableView()
    {
        // Arrange
        Span<char> storage = stackalloc char[32];
        var view = Utf16StringView.FromUtf16Span(storage);
        var format = System.Text.CompositeFormat.Parse("{0}-{1}-{2}-{3}");
        object?[] args = ["vk", 1, 4, "core"];

        // Act
        var writtenOk = view.TryWrite(System.Globalization.CultureInfo.InvariantCulture, format, out var charsWritten, args);

        // Assert
        Assert.True(writtenOk);
        Assert.Equal("vk-1-4-core", view.Slice(0, charsWritten).ToString());
    }

    private readonly ref struct RefCharComparable : IComparable<char>
    {
        private readonly char _target;

        public RefCharComparable(char target) => _target = target;

        public int CompareTo(char other) => _target.CompareTo(other);
    }

    private sealed class CaseInsensitiveAsciiCharComparer : IEqualityComparer<char>
    {
        public static readonly CaseInsensitiveAsciiCharComparer Instance = new();

        private CaseInsensitiveAsciiCharComparer()
        {
        }

        public bool Equals(char x, char y) => char.ToLowerInvariant(x) == char.ToLowerInvariant(y);

        public int GetHashCode(char obj) => char.ToLowerInvariant(obj);
    }

    private sealed class DescendingCharComparer : IComparer<char>
    {
        public static readonly DescendingCharComparer Instance = new();

        private DescendingCharComparer()
        {
        }

        public int Compare(char x, char y) => y.CompareTo(x);
    }
}
