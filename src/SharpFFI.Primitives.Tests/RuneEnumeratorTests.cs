using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public class RuneEnumeratorTests
{
    [Fact]
    public void Utf8_Enumerate_EmptyView_DoesNotIterate()
    {
        // Arrange
        var view = ReadOnlyUtf8StringView.Empty;
        var enumerator = view.GetEnumerator();

        // Act
        var hasNext = enumerator.MoveNext();
        var loopCount = 0;
        foreach (var _ in view)
        {
            loopCount++;
        }

        // Assert
        Assert.False(hasNext);
        Assert.Equal(default, enumerator.Current);
        Assert.Equal(0, loopCount);
    }

    [Fact]
    public void Utf8_Enumerate_BmpAndSupplementaryCharacters_DecodesRunes()
    {
        // Arrange
        string[] testStrings = [
            "AЯé中€TestТест",
            "🔥",
            "🎉",
            "\U0001D11E", // 𝄞
            "A🔥Б🚀C"
        ];

        // Act & Assert
        foreach (var text in testStrings)
        {
            var utf8Bytes = Encoding.UTF8.GetBytes(text);
            var view = ReadOnlyUtf8StringView.FromUtf8Span(utf8Bytes);
            var runes = new List<Rune>();

            foreach (var r in view)
            {
                runes.Add(r);
            }

            Assert.Equal(text.EnumerateRunes().ToArray(), runes);
        }
    }

    [Fact]
    public void Utf8_Enumerate_MalformedSequences_ReplacesWithReplacementCharAndProgresses()
    {
        // 1. Standalone continuation byte [0x80]
        var enumerator1 = ReadOnlyUtf8StringView.FromUtf8Span([0x80]).GetEnumerator();
        Assert.True(enumerator1.MoveNext());
        Assert.Equal(Rune.ReplacementChar, enumerator1.Current);
        Assert.False(enumerator1.MoveNext());
        Assert.Equal(default, enumerator1.Current);

        // 2. Forbidden byte [0xFF]
        var enumerator2 = ReadOnlyUtf8StringView.FromUtf8Span([0xFF]).GetEnumerator();
        Assert.True(enumerator2.MoveNext());
        Assert.Equal(Rune.ReplacementChar, enumerator2.Current);
        Assert.False(enumerator2.MoveNext());

        // 3. Truncated 3-byte sequence [0xE2, 0x82]
        var enumerator3 = ReadOnlyUtf8StringView.FromUtf8Span([0xE2, 0x82]).GetEnumerator();
        Assert.True(enumerator3.MoveNext());
        Assert.Equal(Rune.ReplacementChar, enumerator3.Current);
        Assert.False(enumerator3.MoveNext());

        // 4. Truncated 4-byte sequence [0xF0, 0x9F, 0x94]
        var enumerator4 = ReadOnlyUtf8StringView.FromUtf8Span([0xF0, 0x9F, 0x94]).GetEnumerator();
        Assert.True(enumerator4.MoveNext());
        Assert.Equal(Rune.ReplacementChar, enumerator4.Current);
        Assert.False(enumerator4.MoveNext());

        // 5. Invalid bytes mixed with valid ASCII: [0xFF, 'A', 0x80, 'B']
        var view5 = ReadOnlyUtf8StringView.FromUtf8Span([0xFF, (byte)'A', 0x80, (byte)'B']);
        var runes = new List<Rune>();
        foreach (var r in view5)
        {
            runes.Add(r);
        }

        Assert.Equal([Rune.ReplacementChar, new Rune('A'), Rune.ReplacementChar, new Rune('B')], runes);
    }

    [Fact]
    public void Utf8_Enumerate_InvalidEdgeCases_YieldsReplacementChar()
    {
        byte[][] edgeCases = [
            [0xC2],                     // 1 byte when 2 needed
            [0xC2, 0x20],               // 2nd byte not continuation
            [0xE0, 0x80, 0x80],         // Overlong 3-byte
            [0xED, 0xA0, 0x80],         // UTF-16 surrogate in UTF-8
            [0xF0, 0x80, 0x80, 0x80],   // Overlong 4-byte
            [0xE2, 0x82, 0x20],         // 3rd byte not continuation
            [0xF0, 0x9F, 0x94, 0x20]    // 4th byte not continuation
        ];

        foreach (var invalidSeq in edgeCases)
        {
            var enumerator = ReadOnlyUtf8StringView.FromUtf8Span(invalidSeq).GetEnumerator();
            Assert.True(enumerator.MoveNext());
            Assert.Equal(Rune.ReplacementChar, enumerator.Current);
        }
    }

    [Fact]
    public void Utf16_Enumerate_EmptyAndSupplementaryAndUnpairedSurrogates_WorksCorrectly()
    {
        // Empty
        var emptyEnum = ReadOnlyUtf16StringView.Empty.GetEnumerator();
        Assert.False(emptyEnum.MoveNext());
        Assert.Equal(default, emptyEnum.Current);

        // BMP + surrogate pairs
        var text = "AЯ🔥𝄞🚀Z";
        var view = ReadOnlyUtf16StringView.FromUtf16Span(text.AsSpan());
        var runes = new List<Rune>();
        foreach (var r in view)
        {
            runes.Add(r);
        }
        Assert.Equal(text.EnumerateRunes().ToArray(), runes);

        // Unpaired high and low surrogates mixed with valid chars
        char[] malformed = ['\uD83D', 'A', '\uDE80', 'B'];
        var malformedView = ReadOnlyUtf16StringView.FromUtf16Span(malformed);
        var malformedRunes = new List<Rune>();
        foreach (var r in malformedView)
        {
            malformedRunes.Add(r);
        }
        Assert.Equal([Rune.ReplacementChar, new Rune('A'), Rune.ReplacementChar, new Rune('B')], malformedRunes);
    }
}
