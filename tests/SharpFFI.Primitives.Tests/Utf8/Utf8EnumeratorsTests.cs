using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed class Utf8EnumeratorsTests
{
    private static readonly string[] AllUnicodeLineBreaks = ["\n", "\r\n", "\r", "\f", "\u0085", "\u2028", "\u2029"];

    private static List<string> CollectBclLines(string text)
    {
        var lines = new List<string>();
        foreach (var line in text.AsSpan().EnumerateLines())
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    private static List<string> CollectUtf8Lines(ReadOnlySpan<byte> utf8Bytes)
    {
        var lines = new List<string>();
        foreach (var line in new Utf8LineEnumerator(utf8Bytes))
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    [Fact]
    public void Utf8RuneEnumerator_EmptyBuffer_DoesNotAdvanceAndResetsCurrent()
    {
        // Arrange
        var enumerator = new Utf8RuneEnumerator(ReadOnlySpan<byte>.Empty);

        // Act
        var advanced = enumerator.MoveNext();
        var current = enumerator.Current;
        var loopCount = 0;
        foreach (var _ in enumerator.GetEnumerator())
        {
            loopCount++;
        }

        // Assert
        Assert.False(advanced);
        Assert.Equal(default, current);
        Assert.Equal(0, loopCount);
    }

    [Theory]
    [InlineData("AЯé中€TestТест")]
    [InlineData("🔥")]
    [InlineData("🎉")]
    [InlineData("\U0001D11E")]
    [InlineData("A🔥Б🚀C")]
    public void Utf8RuneEnumerator_BmpAndSupplementaryCharacters_MatchesStringEnumerateRunes(string text)
    {
        // Arrange
        var utf8Bytes = Encoding.UTF8.GetBytes(text);
        var expectedRunes = text.EnumerateRunes().ToArray();

        // Act
        var actualRunes = new List<Rune>();
        foreach (var rune in new Utf8RuneEnumerator(utf8Bytes))
        {
            actualRunes.Add(rune);
        }

        // Assert
        Assert.Equal(expectedRunes, actualRunes);
    }

    [Theory]
    [InlineData("80")]
    [InlineData("FF")]
    [InlineData("C2")]
    [InlineData("C220")]
    [InlineData("E282")]
    [InlineData("E28220")]
    [InlineData("E08080")]
    [InlineData("EDA080")]
    [InlineData("F09F94")]
    [InlineData("F09F9420")]
    [InlineData("F0808080")]
    public void Utf8RuneEnumerator_MalformedLeadingSequence_YieldsReplacementCharAtFirstStep(string hexSequence)
    {
        // Arrange
        var invalidSequence = Convert.FromHexString(hexSequence);
        var enumerator = new Utf8RuneEnumerator(invalidSequence);

        // Act
        var firstMoved = enumerator.MoveNext();
        var firstRune = enumerator.Current;

        // Assert
        Assert.True(firstMoved);
        Assert.Equal(Rune.ReplacementChar, firstRune);
    }

    [Fact]
    public void Utf8RuneEnumerator_MalformedBytesMixedWithValidAscii_RecoversAndTerminatesCleanly()
    {
        // Arrange
        byte[] mixedBytes = [0xFF, (byte)'A', 0x80, (byte)'B'];
        Rune[] expectedRunes = [Rune.ReplacementChar, new('A'), Rune.ReplacementChar, new('B')];
        var enumerator = new Utf8RuneEnumerator(mixedBytes);

        // Act
        var decoded = new List<Rune>();
        while (enumerator.MoveNext())
        {
            decoded.Add(enumerator.Current);
        }

        var extraMove = enumerator.MoveNext();
        var currentAfterEnd = enumerator.Current;

        // Assert
        Assert.Equal(expectedRunes, decoded);
        Assert.False(extraMove);
        Assert.Equal(default, currentAfterEnd);
    }

    [Fact]
    public void Utf8CharEnumerator_EmptyBuffer_DoesNotAdvanceAndCurrentIsNullChar()
    {
        // Arrange
        var enumerator = new Utf8CharEnumerator(ReadOnlySpan<byte>.Empty);

        // Act
        var advanced = enumerator.MoveNext();
        var current = enumerator.Current;

        // Assert
        Assert.False(advanced);
        Assert.Equal('\0', current);
    }

    [Fact]
    public void Utf8CharEnumerator_AsciiBmpAndSupplementaryCodePoints_ExpandsSurrogatePairs()
    {
        // Arrange
        const string sample = "AЯ€🚀𝄞Z";
        var utf8Bytes = Encoding.UTF8.GetBytes(sample);
        var expectedChars = sample.ToCharArray();

        // Act
        var actualChars = new List<char>();
        foreach (var ch in new Utf8CharEnumerator(utf8Bytes))
        {
            actualChars.Add(ch);
        }

        // Assert
        Assert.Equal(expectedChars, actualChars);
    }

    [Fact]
    public void Utf8CharEnumerator_MalformedUtf8Byte_YieldsReplacementCharAndContinues()
    {
        // Arrange
        byte[] malformed = [0xFF, (byte)'X'];
        var enumerator = new Utf8CharEnumerator(malformed);

        // Act
        var firstMoved = enumerator.MoveNext();
        var firstChar = enumerator.Current;
        var secondMoved = enumerator.MoveNext();
        var secondChar = enumerator.Current;
        var thirdMoved = enumerator.MoveNext();
        var endChar = enumerator.Current;

        // Assert
        Assert.True(firstMoved);
        Assert.Equal('\uFFFD', firstChar);
        Assert.True(secondMoved);
        Assert.Equal('X', secondChar);
        Assert.False(thirdMoved);
        Assert.Equal('\0', endChar);
    }

    [Fact]
    public void Utf8LineEnumerator_DefaultInstance_IsInactiveAndDoesNotAdvance()
    {
        // Arrange
        Utf8LineEnumerator defaultEnumerator = default;

        // Act
        var advanced = defaultEnumerator.MoveNext();

        // Assert
        Assert.False(advanced);
        Assert.True(defaultEnumerator.Current.IsEmpty);
    }

    [Fact]
    public void Utf8LineEnumerator_EmptySpan_YieldsSingleEmptyLineThenStops()
    {
        // Arrange
        string[] expected = [string.Empty];

        // Act
        var lines = CollectUtf8Lines(ReadOnlySpan<byte>.Empty);

        // Assert
        Assert.Equal(expected, lines);
    }

    [Fact]
    public void Utf8LineEnumerator_ScalarShortInputs_RecognizesAllSevenLineBreaksAndIgnoresFalsePositiveLeads()
    {
        // Arrange
        const string falsePositiveShort = "©\u2000€\ra\fb\r";
        byte[] truncatedC2Tail = [(byte)'a', (byte)'b', 0xC2];
        byte[] truncatedE2Tail = [(byte)'a', (byte)'b', 0xE2, 0x80];

        // Act
        var allBreaksMatchedBcl = true;
        foreach (var lineBreak in AllUnicodeLineBreaks)
        {
            var shortText = $"ab{lineBreak}cd{lineBreak}";
            var shortBytes = Encoding.UTF8.GetBytes(shortText);
            if (!CollectUtf8Lines(shortBytes).SequenceEqual(CollectBclLines(shortText)))
            {
                allBreaksMatchedBcl = false;
            }
        }

        var fpActual = CollectUtf8Lines(Encoding.UTF8.GetBytes(falsePositiveShort));
        var fpExpected = CollectBclLines(falsePositiveShort);
        var truncatedC2Lines = CollectUtf8Lines(truncatedC2Tail);
        var truncatedE2Lines = CollectUtf8Lines(truncatedE2Tail);

        // Assert
        Assert.True(allBreaksMatchedBcl);
        Assert.Equal(fpExpected, fpActual);
        Assert.Single(truncatedC2Lines);
        Assert.Single(truncatedE2Lines);
    }

    [Theory]
    [InlineData(20)]
    [InlineData(26)]
    [InlineData(36)]
    public void Utf8LineEnumerator_Vector128AndVector256Windows_MatchesBclAcrossBreaksAndFalsePositives(int segmentLength)
    {
        // Arrange
        var allMatched = true;

        // Act
        foreach (var lineBreak in AllUnicodeLineBreaks)
        {
            var cleanWindow = new string('m', segmentLength) + lineBreak + "tail";
            var fpWindow = "©\u00A0\u2000€_" + new string('k', segmentLength - 12) + lineBreak + "end";

            if (!CollectUtf8Lines(Encoding.UTF8.GetBytes(cleanWindow)).SequenceEqual(CollectBclLines(cleanWindow))
                || !CollectUtf8Lines(Encoding.UTF8.GetBytes(fpWindow)).SequenceEqual(CollectBclLines(fpWindow)))
            {
                allMatched = false;
            }
        }

        // Assert
        Assert.True(allMatched);
    }

    [Theory]
    [InlineData(61)]
    [InlineData(62)]
    [InlineData(63)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(95)]
    [InlineData(127)]
    [InlineData(128)]
    [InlineData(129)]
    [InlineData(192)]
    public void Utf8LineEnumerator_Vector512BoundaryCrossings_MatchesBclAcrossAllSevenLineBreaks(int prefixLength)
    {
        // Arrange
        var line1 = new string('a', prefixLength);
        var line2 = new string('b', 70);
        var allMatched = true;

        // Act
        foreach (var lineBreak in AllUnicodeLineBreaks)
        {
            var text = string.Concat(line1, lineBreak, line2, lineBreak, "tail");
            var utf8Bytes = Encoding.UTF8.GetBytes(text);
            if (!CollectUtf8Lines(utf8Bytes).SequenceEqual(CollectBclLines(text)))
            {
                allMatched = false;
            }
        }

        // Assert
        Assert.True(allMatched);
    }

    [Fact]
    public void Utf8LineEnumerator_DenseTypographyAndMixedOrderingIn64ByteWindows_MatchesBcl()
    {
        // Arrange
        var denseTypography = string.Concat(Enumerable.Repeat("«Цена — €100»©“Тест”", 6));
        var boundary63Prefix = new string('x', 63);
        var document =
            $"lead\nquote_”_copy_©_padding_0123456789_0123456789_0123456789_0123456789\n" +
            $"©_and_”_before_lf_0123456789_0123456789\n" +
            $"{denseTypography}\r\n{denseTypography}\u2028{denseTypography}\u0085" +
            $"nel_split\u0085ls_split\u2028ps_split\u2029" +
            $"{boundary63Prefix}\u2028tail_end\n";
        var utf8Document = Encoding.UTF8.GetBytes(document);
        var expectedLines = CollectBclLines(document);

        // Act
        var actualLines = CollectUtf8Lines(utf8Document);

        // Assert
        Assert.Equal(expectedLines, actualLines);
    }
}
