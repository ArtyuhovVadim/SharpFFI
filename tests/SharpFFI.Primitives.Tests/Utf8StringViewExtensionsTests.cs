using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public class Utf8StringViewExtensionsTests
{
    [Fact]
    public void SearchAndContains_WorksOnReadOnlyAndMutableUtf8Views()
    {
        Span<byte> buf = "  Hello, World! Hello!  "u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);
        ReadOnlyUtf8StringView ro = mut;

        Assert.Equal(2, ro.IndexOf((byte)'H'));
        Assert.Equal(2, mut.IndexOf((byte)'H'));
        Assert.Equal(16, ro.LastIndexOf((byte)'H'));
        Assert.Equal(16, mut.LastIndexOf((byte)'H'));

        Assert.Equal(2, ro.IndexOf("Hello"u8));
        Assert.Equal(16, mut.LastIndexOf("Hello"u8));

        var svBytes = SearchValues.Create(",!"u8);
        Assert.Equal(7, ro.IndexOfAny(svBytes));
        Assert.Equal(21, mut.LastIndexOfAny(svBytes));

        Assert.Equal(2, ro.IndexOfAnyExcept((byte)' '));
        Assert.Equal(21, mut.LastIndexOfAnyExcept((byte)' '));

        Assert.Equal(2, ro.IndexOfAnyInRange((byte)'A', (byte)'Z'));
        Assert.Equal(16, mut.LastIndexOfAnyInRange((byte)'A', (byte)'Z'));
        Assert.Equal(0, ro.IndexOfAnyExceptInRange((byte)'A', (byte)'z'));
        Assert.Equal(23, mut.LastIndexOfAnyExceptInRange((byte)'A', (byte)'z'));

        Assert.True(ro.Contains((byte)'W'));
        Assert.True(ro.ContainsAny((byte)'W', (byte)'Z'));
        Assert.True(mut.ContainsAny((byte)'X', (byte)'Y', (byte)'!'));
        Assert.True(ro.ContainsAnyExcept((byte)' '));
        Assert.True(mut.ContainsAnyInRange((byte)'0', (byte)'z'));
        Assert.True(ro.ContainsAnyExceptInRange((byte)'a', (byte)'z'));
    }

    [Fact]
    public void TrimBytesStartsWithEndsWithSplitAndComparison_WorkCorrectly()
    {
        Span<byte> buf = "///path/to/file.txt///"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);
        ReadOnlyUtf8StringView ro = mut;

        ReadOnlyUtf8StringView roTrimmed = ro.Trim((byte)'/');
        Utf8StringView mutTrimmed = mut.TrimStart((byte)'/').TrimEnd((byte)'/');

        Assert.Equal("path/to/file.txt", roTrimmed.ToString());
        Assert.Equal("path/to/file.txt", mutTrimmed.ToString());

        Assert.True(roTrimmed.StartsWith((byte)'p'));
        Assert.True(mutTrimmed.StartsWith("path/"u8));
        Assert.True(roTrimmed.EndsWith((byte)'t'));
        Assert.True(mutTrimmed.EndsWith(".txt"u8));

        Assert.True(mutTrimmed.SequenceEqual("path/to/file.txt"u8));
        Assert.Equal(0, mutTrimmed.SequenceCompareTo("path/to/file.txt"u8));
        Assert.Equal(8, roTrimmed.CommonPrefixLength("path/to/other"u8));
        Assert.Equal(2, roTrimmed.Count((byte)'/'));
        Assert.Equal(3, mutTrimmed.CountAny((byte)'/', (byte)'.'));
        Assert.True(mut.Overlaps(mutTrimmed, out var offset));
        Assert.Equal(3, offset);

        var parts = new List<string>();
        foreach (var range in roTrimmed.Split((byte)'/'))
        {
            parts.Add(roTrimmed[range].ToString());
        }
        Assert.Equal(["path", "to", "file.txt"], parts);

        ImmutableArray<byte> imm = roTrimmed.Slice(0, 4).ToImmutableArray();
        Assert.Equal("path"u8.ToArray(), imm.AsSpan().ToArray());
    }

    [Fact]
    public void MutableOperations_ReplaceReverseSortBinarySearchTryWrite_WorkCorrectly()
    {
        Span<byte> buf = "dcba"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);

        mut.Reverse();
        Assert.Equal("abcd", mut.ToString());
        Assert.Equal(2, mut.BinarySearch((byte)'c'));

        mut.Replace((byte)'b', (byte)'z');
        Assert.Equal("azcd", mut.ToString());

        mut.Sort();
        Assert.Equal("acdz", mut.ToString());

        var sv = SearchValues.Create("az"u8);
        mut.ReplaceAny(sv, (byte)'_');
        Assert.Equal("_cd_", mut.ToString());

        Span<byte> copyDest = stackalloc byte[4];
        ((ReadOnlyUtf8StringView)mut).ReplaceAnyExcept(copyDest, SearchValues.Create("_"u8), (byte)'*');
        Assert.Equal("_**_"u8, copyDest);

        Span<byte> writeBuf = stackalloc byte[32];
        var dest = Utf8StringView.FromUtf8Span(writeBuf);
        Assert.True(dest.TryWrite($"Val={42}", out var bytesWritten));
        Assert.Equal("Val=42", dest.Slice(0, bytesWritten).ToString());
        Assert.True(dest.TryWrite(CultureInfo.InvariantCulture, $"Pi={3.5:F1}", out bytesWritten));
        Assert.Equal("Pi=3.5", dest.Slice(0, bytesWritten).ToString());
    }

    [Fact]
    public void UnicodeWhiteSpaceAndTrim_WorksForAsciiAndMultiByteUtf8()
    {
        Assert.True(ReadOnlyUtf8StringView.Empty.IsWhiteSpace());
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span(" \t\r\n"u8).IsWhiteSpace());
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span(" \u00A0\u2003\u3000 "u8).IsWhiteSpace());
        Assert.False(ReadOnlyUtf8StringView.FromUtf8Span(" \u00A0Я\u2003 "u8).IsWhiteSpace());

        Span<byte> buf = " \t\u00A0Привет, мир!\u2003\u3000\n "u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);
        ReadOnlyUtf8StringView ro = mut;

        Assert.Equal("Привет, мир!", ro.Trim().ToString());
        Assert.Equal("Привет, мир!", mut.Trim().ToString());
        Assert.Equal("Привет, мир!\u2003\u3000\n ", ro.TrimStart().ToString());
        Assert.Equal(" \t\u00A0Привет, мир!", mut.TrimEnd().ToString());
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span(" \u00A0\u2003 "u8).Trim().IsEmpty);
    }

    [Fact]
    public void EnumerateLines_MatchesSpanLineEnumeratorSemantics()
    {
        static List<string> CollectLines(ReadOnlySpan<byte> utf8)
        {
            var list = new List<string>();
            foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(utf8).EnumerateLines())
            {
                list.Add(line.ToString());
            }
            return list;
        }

        Assert.Equal([""], CollectLines(default));
        Assert.Equal(["a", ""], CollectLines("a\n"u8));
        Assert.Equal(["a", "b", "c"], CollectLines("a\r\nb\rc"u8));
        Assert.Equal(["x", "y", "z", "w"], CollectLines("x\fy\u0085z\u2028w"u8));
        Assert.Equal(["©€", "Привет"], CollectLines("©€\u2029Привет"u8));

        // Heavy typography (0xC2 / 0xE2 false positives) across Vector128/Vector256 boundaries + CRLF / NEL / LS / PS
        var longTypography = string.Concat(Enumerable.Repeat("«Тест» — “Smart” €100 ©2026\u00A0OK", 4));
        var mixedText = $"{longTypography}\r\n{longTypography}\u0085{longTypography}\u2028{longTypography}\u2029end";
        var expectedLines = new List<string>();
        foreach (var l in mixedText.AsSpan().EnumerateLines())
            expectedLines.Add(l.ToString());
        Assert.Equal(expectedLines, CollectLines(System.Text.Encoding.UTF8.GetBytes(mixedText)));
    }

    [Fact]
    public void SplitToRanges_MatchesBclBehaviorWithOptionsAndTruncation()
    {
        var ro = ReadOnlyUtf8StringView.FromUtf8Span(" , a , , b , "u8);
        Span<Range> r2 = stackalloc Range[2];
        int count = ro.Split(r2, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(2, count);
        Assert.Equal("a", ro[r2[0]].ToString());
        Assert.Equal("b ,", ro[r2[1]].ToString());

        Span<Range> r4 = stackalloc Range[4];
        count = ro.Split(r4, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(2, count);
        Assert.Equal("a", ro[r4[0]].ToString());
        Assert.Equal("b", ro[r4[1]].ToString());

        var seqView = ReadOnlyUtf8StringView.FromUtf8Span("one::two::three"u8);
        count = seqView.Split(r4, "::"u8);
        Assert.Equal(3, count);
        Assert.Equal("two", seqView[r4[1]].ToString());

        var wsView = ReadOnlyUtf8StringView.FromUtf8Span("alpha\u00A0\tbeta\u2003gamma"u8);
        count = wsView.SplitAny(r4, default, StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, count);
        Assert.Equal("alpha", wsView[r4[0]].ToString());
        Assert.Equal("beta", wsView[r4[1]].ToString());
        Assert.Equal("gamma", wsView[r4[2]].ToString());
    }

    [Fact]
    public void CaseConversion_HandlesAsciiUnicodeCultureInPlaceAndBufferTooSmall()
    {
        var roAscii = ReadOnlyUtf8StringView.FromUtf8Span("Hello, World!"u8);
        Span<byte> dest = stackalloc byte[64];

        int written = roAscii.ToUpperInvariant(dest);
        Assert.Equal(13, written);
        Assert.Equal("HELLO, WORLD!"u8, dest[..written]);

        written = roAscii.ToLowerInvariant(dest);
        Assert.Equal(13, written);
        Assert.Equal("hello, world!"u8, dest[..written]);

        // In-place ASCII
        Span<byte> inPlaceAscii = "AbCdEf"u8.ToArray();
        var mutAscii = Utf8StringView.FromUtf8Span(inPlaceAscii);
        Assert.Equal(6, mutAscii.ToUpperInvariant(inPlaceAscii));
        Assert.Equal("ABCDEF"u8, inPlaceAscii);

        // Cyrillic Unicode
        var roCyr = ReadOnlyUtf8StringView.FromUtf8Span("Привет, Мир!"u8);
        written = roCyr.ToUpperInvariant(dest);
        Assert.Equal("ПРИВЕТ, МИР!", ReadOnlyUtf8StringView.FromUtf8Span(dest[..written]).ToString());
        written = roCyr.ToLowerInvariant(dest);
        Assert.Equal("привет, мир!", ReadOnlyUtf8StringView.FromUtf8Span(dest[..written]).ToString());

        // Turkish 'i' (1 byte -> 2 bytes U+0130 'İ') including overlapping buffer
        var tr = new CultureInfo("tr-TR");
        Span<byte> trBuf = new byte[8];
        "iI"u8.CopyTo(trBuf);
        var mutTr = Utf8StringView.FromUtf8Span(trBuf[..2]);
        written = mutTr.ToUpper(trBuf, tr);
        Assert.Equal(3, written);
        Assert.Equal("İI", ReadOnlyUtf8StringView.FromUtf8Span(trBuf[..written]).ToString());

        // Destination too small returns -1
        Span<byte> tiny = stackalloc byte[2];
        Assert.Equal(-1, roAscii.ToUpperInvariant(tiny));
        Assert.Equal(-1, roCyr.ToLowerInvariant(tiny));

        // In-place Cyrillic and >256-byte ArrayPool fallback
        byte[] inPlaceCyr = "ПрИвЕт, World!"u8.ToArray();
        var mutCyr = Utf8StringView.FromUtf8Span(inPlaceCyr);
        Assert.Equal(inPlaceCyr.Length, mutCyr.ToLowerInvariant(inPlaceCyr));
        Assert.Equal("привет, world!", mutCyr.ToString());

        var largeCyr = string.Concat(Enumerable.Repeat("ПрИвЕтМиР!", 30));
        byte[] largeUtf8 = System.Text.Encoding.UTF8.GetBytes(largeCyr);
        byte[] largeDest = new byte[largeUtf8.Length];
        written = ReadOnlyUtf8StringView.FromUtf8Span(largeUtf8).ToUpperInvariant(largeDest);
        Assert.Equal(largeCyr.ToUpperInvariant(), ReadOnlyUtf8StringView.FromUtf8Span(largeDest[..written]).ToString());
    }

    [Fact]
    public void StringComparisonOverloads_HandleAsciiMultiByteEmojiAndCultures()
    {
        // ASCII OrdinalIgnoreCase fast path
        Span<byte> asciiBuf = "Content-Type: Application/Json; type=json"u8.ToArray();
        var mutAscii = Utf8StringView.FromUtf8Span(asciiBuf);
        ReadOnlyUtf8StringView roAscii = mutAscii;

        Assert.True(roAscii.Equals("content-type: application/json; TYPE=JSON"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(roAscii.Equals("content-type: application/json; TYPE=JSON"u8, StringComparison.Ordinal));
        Assert.True(mutAscii.StartsWith("CONTENT-TYPE:"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roAscii.EndsWith("TYPE=JSON"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(mutAscii.Contains("APPLICATION/JSON"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(8, roAscii.IndexOf("type"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(32, mutAscii.LastIndexOf("TYPE"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, roAscii.CompareTo("CONTENT-TYPE: APPLICATION/JSON; TYPE=JSON"u8, StringComparison.OrdinalIgnoreCase));

        // Verify '_' (0x5F) vs 'a' (0x61 -> 'A' 0x41) ordering matches .NET OrdinalIgnoreCase
        var roA = ReadOnlyUtf8StringView.FromUtf8Span("a"u8);
        Assert.True(roA.CompareTo("_"u8, StringComparison.OrdinalIgnoreCase) < 0);

        // Multi-byte UTF-8 + 4-byte emoji (🚀 = 4 bytes in UTF-8, 2 chars in UTF-16)
        // "🚀Привет, МИР! привет!" -> 🚀(0..4), "Привет"(4..16), ", "(16..18), "МИР"(18..24), "! "(24..26), "привет"(26..38), "!"(38..39)
        var roUnicode = ReadOnlyUtf8StringView.FromUtf8Span("🚀Привет, МИР! привет!"u8);
        Assert.True(roUnicode.Equals("🚀привет, мир! ПРИВЕТ!"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roUnicode.StartsWith("🚀ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roUnicode.EndsWith("ПРИВЕТ!"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roUnicode.Contains("мир"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(4, roUnicode.IndexOf("ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(26, roUnicode.LastIndexOf("ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(18, roUnicode.IndexOf("мир"u8, StringComparison.InvariantCultureIgnoreCase));

        // Mixed ASCII + Cyrillic/Emoji: O(value.Length) ASCII needle fast-paths and UTF-8 lead-byte backup
        var roMixed = ReadOnlyUtf8StringView.FromUtf8Span("HTTP/1.1 200 🚀Привет, Content-Type: json; X-End: OK"u8);
        Assert.True(roMixed.StartsWith("http/1.1"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(roMixed.StartsWith("https/"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roMixed.EndsWith("x-end: ok"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(roMixed.EndsWith("x-end: no"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(31, roMixed.IndexOf("CONTENT-TYPE"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(51, roMixed.LastIndexOf("x-end"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(roMixed.Equals("HTTP/1.1 200 other"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roMixed.CompareTo("http/1.1 100 🚀Я"u8, StringComparison.OrdinalIgnoreCase) > 0);

        // Shared UTF-8 lead byte (0xD0) across case difference + 2-byte vs 3-byte UTF-8 OrdinalIgnoreCase ('ɐ' U+0250 vs 'Ɐ' U+2C6F)
        var roSharedLead = ReadOnlyUtf8StringView.FromUtf8Span("ПриВЕт"u8);
        Assert.True(roSharedLead.Equals("привет"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, roSharedLead.CompareTo("привет"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(roSharedLead.CompareTo("привеу"u8, StringComparison.OrdinalIgnoreCase) < 0);

        var roTurnedA = ReadOnlyUtf8StringView.FromUtf8Span("prefix_ɐ"u8);
        Assert.True(roTurnedA.Equals("PREFIX_Ɐ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, roTurnedA.CompareTo("PREFIX_Ɐ"u8, StringComparison.OrdinalIgnoreCase));

        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span("a"u8).Equals("a"u8, (StringComparison)999));
    }

    [Fact]
    public void CompareToOrdinalIgnoreCase_HandlesLongCaseDifferingRunsAlternatingPunctuationAndUnicodeBoundaries()
    {
        static void AssertMatchesBcl(string left, string right)
        {
            var leftBytes = System.Text.Encoding.UTF8.GetBytes(left);
            var rightBytes = System.Text.Encoding.UTF8.GetBytes(right);
            var expectedCmp = Math.Sign(left.AsSpan().CompareTo(right.AsSpan(), StringComparison.OrdinalIgnoreCase));
            var expectedEq = left.AsSpan().Equals(right.AsSpan(), StringComparison.OrdinalIgnoreCase);

            var roView = ReadOnlyUtf8StringView.FromUtf8Span(leftBytes);
            var mutView = Utf8StringView.FromUtf8Span(leftBytes);

            Assert.Equal(expectedCmp, Math.Sign(roView.CompareTo(rightBytes, StringComparison.OrdinalIgnoreCase)));
            Assert.Equal(expectedCmp, Math.Sign(mutView.CompareTo(rightBytes, StringComparison.OrdinalIgnoreCase)));
            Assert.Equal(expectedEq, roView.Equals(rightBytes, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(expectedEq, mutView.Equals(rightBytes, StringComparison.OrdinalIgnoreCase));
        }

        // Long consecutive opposite-case ASCII runs + shared SIMD blocks
        var lowerBlock = string.Concat(Enumerable.Repeat("abcdefghijklmnopqrstuvwxyz0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ", 5));
        var upperBlock = lowerBlock.ToUpperInvariant();
        AssertMatchesBcl(lowerBlock, upperBlock);
        AssertMatchesBcl(lowerBlock + "a", upperBlock + "b");
        AssertMatchesBcl(lowerBlock + "z", upperBlock + "a");
        AssertMatchesBcl(lowerBlock, upperBlock + "tail");
        AssertMatchesBcl(lowerBlock + "tail", upperBlock);

        // Alternating case and isolated single-byte punctuation (HTTP headers / kebab-case)
        const string alternatingA = "aBcDeFgHiJkLmNoPqRsTuVwXyZ-cOnTeNt-TyPe: aPpLiCaTiOn/JsOn; cHaRsEt=UtF-8";
        const string alternatingB = "AbCdEfGhIjKlMnOpQrStUvWxYz-CoNtEnT-tYpE: ApPlIcAtIoN/jSoN; ChArSeT=uTf-8";
        AssertMatchesBcl(alternatingA, alternatingB);
        AssertMatchesBcl(alternatingA + "!", alternatingB + "?");

        // ASCII bracket / underscore boundary characters around 'A'..'Z' (0x41..0x5A) and 'a'..'z' (0x61..0x7A)
        string[] boundaryTokens = ["@", "A", "Z", "[", "\\", "_", "`", "a", "z", "{", "~"];
        foreach (var t1 in boundaryTokens)
        {
            foreach (var t2 in boundaryTokens)
            {
                AssertMatchesBcl("prefix" + t1, "PREFIX" + t2);
            }
        }

        // Case-differing ASCII prefix transitioning directly into Cyrillic (shared 0xD0 lead byte), 3-byte BMP ('K' U+212A, 'Ɐ' U+2C6F), and 4-byte emoji
        AssertMatchesBcl("abcdefПриВЕт🚀Конец", "ABCDEFпривет🚀конец");
        AssertMatchesBcl("abcdefПриВЕт🚀А", "ABCDEFпривет🚀Б");
        AssertMatchesBcl("header-key: Kelvin_ɐ", "HEADER-KEY: kelvin_Ɐ");
        AssertMatchesBcl("abcПри", "ABCПривет");
    }

    [Fact]
    public void NonAsciiStartsWithAndEndsWithOrdinalIgnoreCase_HandleLargeMixedBuffersSurrogatesAndRuneBoundaries()
    {
        static void AssertAffixMatchesBcl(string haystack, string needle)
        {
            var haystackUtf8 = System.Text.Encoding.UTF8.GetBytes(haystack);
            var needleUtf8 = System.Text.Encoding.UTF8.GetBytes(needle);
            var view = ReadOnlyUtf8StringView.FromUtf8Span(haystackUtf8);
            var mutView = Utf8StringView.FromUtf8Span(haystackUtf8);

            var expectedStarts = haystack.AsSpan().StartsWith(needle.AsSpan(), StringComparison.OrdinalIgnoreCase);
            var expectedEnds = haystack.AsSpan().EndsWith(needle.AsSpan(), StringComparison.OrdinalIgnoreCase);

            Assert.Equal(expectedStarts, view.StartsWith(needleUtf8, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(expectedStarts, mutView.StartsWith(needleUtf8, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(expectedEnds, view.EndsWith(needleUtf8, StringComparison.OrdinalIgnoreCase));
            Assert.Equal(expectedEnds, mutView.EndsWith(needleUtf8, StringComparison.OrdinalIgnoreCase));
        }

        var middlePayload = string.Concat(Enumerable.Repeat("Payload_Привет_世界_🚀🔥🎉_1234567890;", 120)); // > 5 KB UTF-8
        var largeDoc = "🚀ПриветМир€K_" + middlePayload + "_КонецСтроки🎉Я";

        AssertAffixMatchesBcl(largeDoc, "🚀ПРИВЕТМИР€k_");
        AssertAffixMatchesBcl(largeDoc, "🚀ПРИВЕТМИР€x_");
        AssertAffixMatchesBcl(largeDoc, "_КОНЕЦСТРОКИ🎉я");
        AssertAffixMatchesBcl(largeDoc, "_КОНЕЦСТРОКИ🎉ю");

        // Surrogate pair straddling exact needle char length boundary (needle = 3 BMP chars, haystack has emoji at char index 2..3)
        AssertAffixMatchesBcl("АБ🚀" + middlePayload, "абв");
        AssertAffixMatchesBcl("АБ🚀" + middlePayload, "аб🚀");
        AssertAffixMatchesBcl(middlePayload + "🚀АБ", "ваб");
        AssertAffixMatchesBcl(middlePayload + "🚀АБ", "🚀аб");

        // Non-ASCII vs ASCII non-folding in Ordinal ('K' U+212A vs 'k' 0x6B), cross-byte-length BMP case folding ('ɐ' U+0250 vs 'Ɐ' U+2C6F), and 'ß'
        AssertAffixMatchesBcl("k" + middlePayload + "k", "K");
        AssertAffixMatchesBcl("K" + middlePayload + "K", "k");
        AssertAffixMatchesBcl("ɐ" + middlePayload + "ɐ", "Ɐ");
        AssertAffixMatchesBcl("straße_" + middlePayload + "_straße", "STRASSE");
        AssertAffixMatchesBcl("straße_" + middlePayload + "_straße", "straße");

        // Exact 256-char stack threshold needle, haystack shorter than needle, & large (> 256 char) Cyrillic needle exercising ArrayPool fallback
        var exact256NeedleUpper = new string('П', 256);
        var exact256Haystack = new string('п', 256) + middlePayload + new string('п', 256);
        AssertAffixMatchesBcl(exact256Haystack, exact256NeedleUpper);

        AssertAffixMatchesBcl("Короткая", "КОРОТКАЯ_НО_ДЛИННЕЕ");
        var longNeedleUpper = string.Concat(Enumerable.Repeat("ПРИВЕТ🚀МИР", 32)); // > 300 UTF-16 chars
        var longHaystack = longNeedleUpper.ToLowerInvariant() + middlePayload + longNeedleUpper.ToLowerInvariant();
        AssertAffixMatchesBcl(longHaystack, longNeedleUpper);
    }

    [Fact]
    public void SplitTrimEntries_HandlesSingleSpaceMultiSpaceTabsUnicodeAndEmptySegments()
    {
        var singleSpaceCsv = ReadOnlyUtf8StringView.FromUtf8Span(" alpha , beta , ,  ,   , gamma , delta "u8);
        Span<Range> ranges = stackalloc Range[16];

        var countRemoved = singleSpaceCsv.Split(ranges, (byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(4, countRemoved);
        Assert.Equal("alpha", singleSpaceCsv[ranges[0]].ToString());
        Assert.Equal("beta", singleSpaceCsv[ranges[1]].ToString());
        Assert.Equal("gamma", singleSpaceCsv[ranges[2]].ToString());
        Assert.Equal("delta", singleSpaceCsv[ranges[3]].ToString());

        var countKept = singleSpaceCsv.Split(ranges, (byte)',', StringSplitOptions.TrimEntries);
        Assert.Equal(7, countKept);
        Assert.True(singleSpaceCsv[ranges[2]].IsEmpty);
        Assert.True(singleSpaceCsv[ranges[3]].IsEmpty);
        Assert.True(singleSpaceCsv[ranges[4]].IsEmpty);

        var mixedWsCsv = ReadOnlyUtf8StringView.FromUtf8Span("  \talpha\u00A0 , \u2003beta  , clean , x ,  \u3000 "u8);
        var mixedCount = mixedWsCsv.Split(ranges, (byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(4, mixedCount);
        Assert.Equal("alpha", mixedWsCsv[ranges[0]].ToString());
        Assert.Equal("beta", mixedWsCsv[ranges[1]].ToString());
        Assert.Equal("clean", mixedWsCsv[ranges[2]].ToString());
        Assert.Equal("x", mixedWsCsv[ranges[3]].ToString());
    }

    [Fact]
    public void EnumerateLines_LongLinesCrossingVector512BoundariesAndCaseUndersizedDestination_MatchExpectedBehavior()
    {
        static void AssertLinesMatchBcl(string text)
        {
            var utf8 = System.Text.Encoding.UTF8.GetBytes(text);
            var view = ReadOnlyUtf8StringView.FromUtf8Span(utf8);

            var expected = new List<string>();
            foreach (var line in text.AsSpan().EnumerateLines())
                expected.Add(line.ToString());

            var actual = new List<string>();
            foreach (var line in view.EnumerateLines())
                actual.Add(line.ToString());

            Assert.Equal(expected, actual);
        }

        string[] breaks = ["\n", "\r", "\r\n", "\f", "\u0085", "\u2028", "\u2029"];
        int[] prefixLengths = [61, 62, 63, 64, 65, 66, 95, 126, 127, 128, 129, 192];

        foreach (var brk in breaks)
        {
            foreach (var prefixLen in prefixLengths)
            {
                var line1 = new string('a', prefixLen);
                var line2 = new string('b', 70);
                var line3 = "tail";
                AssertLinesMatchBcl(string.Concat(line1, brk, line2, brk, line3));
            }
        }

        // Dense 0xC2 / 0xE2 false-positive typography spanning multiple 64-byte Vector512 windows
        var denseTypography = string.Concat(Enumerable.Repeat("«Цена — €100»©“Тест”", 6)); // > 200 UTF-8 bytes
        AssertLinesMatchBcl($"{denseTypography}\r\n{denseTypography}\u2028{denseTypography}\u0085Конец\n");

        // Unicode case conversion returning -1 when destination is smaller than UTF-8 byte count (both < charCount and >= charCount)
        var cyrillic = ReadOnlyUtf8StringView.FromUtf8Span("привет"u8); // 6 chars, 12 UTF-8 bytes
        Span<byte> caseDst = stackalloc byte[16];
        Assert.Equal(-1, cyrillic.ToUpperInvariant(Span<byte>.Empty));
        Assert.Equal(-1, cyrillic.ToUpperInvariant(caseDst[..4]));
        Assert.Equal(-1, cyrillic.ToUpperInvariant(caseDst[..8]));
        Assert.Equal(12, cyrillic.ToUpperInvariant(caseDst[..12]));
        Assert.Equal("ПРИВЕТ"u8, caseDst[..12]);

        // Culture-sensitive case expansion exceeding StackCharBufferLength (256) and charCount ('ß' -> "SS" in de-DE, 'ΐ' -> 3 chars in el-GR)
        var deCulture = System.Globalization.CultureInfo.GetCultureInfo("de-DE");
        var eszettInput = new string('ß', 200);
        var eszettUtf8 = System.Text.Encoding.UTF8.GetBytes(eszettInput);
        var expectedUpperDe = System.Text.Encoding.UTF8.GetBytes(eszettInput.ToUpper(deCulture));
        var deDst = new byte[expectedUpperDe.Length];
        Assert.Equal(expectedUpperDe.Length, ReadOnlyUtf8StringView.FromUtf8Span(eszettUtf8).ToUpper(deDst, deCulture));
        Assert.Equal(expectedUpperDe, deDst);

        var elCulture = System.Globalization.CultureInfo.GetCultureInfo("el-GR");
        var greekInput = new string('ΐ', 100); // 200 UTF-8 bytes (<= 256 stack threshold), expands up to 300 chars in ICU
        var greekUtf8 = System.Text.Encoding.UTF8.GetBytes(greekInput);
        var expectedUpperEl = System.Text.Encoding.UTF8.GetBytes(greekInput.ToUpper(elCulture));
        var elDst = new byte[expectedUpperEl.Length];
        Assert.Equal(expectedUpperEl.Length, ReadOnlyUtf8StringView.FromUtf8Span(greekUtf8).ToUpper(elDst, elCulture));
        Assert.Equal(expectedUpperEl, elDst);
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void Net11MinMaxWhiteSpaceAndOrdinalCase_WorkCorrectly()
    {
        var ro = ReadOnlyUtf8StringView.FromUtf8Span("AbC"u8);
        Span<byte> buf = "AbC"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);

        Assert.Equal((byte)'A', ro.Min());
        Assert.Equal((byte)'b', ro.Max());
        Assert.Equal((byte)'A', mut.Min());
        Assert.Equal((byte)'b', mut.Max());

        var ws = ReadOnlyUtf8StringView.FromUtf8Span("\u00A0Я\u2003"u8);
        Assert.True(ws.ContainsAnyWhiteSpace());
        Assert.False(ReadOnlyUtf8StringView.FromUtf8Span("ЯБ"u8).ContainsAnyWhiteSpace());
        Assert.Equal(0, ws.IndexOfAnyWhiteSpace());
        Assert.Equal(2, ws.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(4, ws.LastIndexOfAnyWhiteSpace());
        Assert.Equal(2, ws.LastIndexOfAnyExceptWhiteSpace());

        // False-positive lead bytes (0xC2: «, », ©; 0xE1: ᚁ; 0xE2: —, “, ”, €; 0xE3: ぁ) and Cyrillic/Emoji
        var falsePositivesOnly = ReadOnlyUtf8StringView.FromUtf8Span("«Привет»—ᚁ“€100”©ぁ🚀"u8);
        Assert.False(falsePositivesOnly.ContainsAnyWhiteSpace());
        Assert.Equal(-1, falsePositivesOnly.IndexOfAnyWhiteSpace());
        Assert.Equal(-1, falsePositivesOnly.LastIndexOfAnyWhiteSpace());

        var mixedWsAndFalsePositives = ReadOnlyUtf8StringView.FromUtf8Span("«А»\u00A0—\u202F“Б”€"u8);
        // "«"(2) + "А"(2) + "»"(2) = 6 (\u00A0 len 2) + "—"(3) = 11 (\u202F len 3)
        Assert.Equal(6, mixedWsAndFalsePositives.IndexOfAnyWhiteSpace());
        Assert.Equal(11, mixedWsAndFalsePositives.LastIndexOfAnyWhiteSpace());

        // Truncated invalid UTF-8 lead byte after valid whitespace
        ReadOnlySpan<byte> truncatedTail = [(byte)'a', (byte)' ', 0xE2, 0x80];
        var truncatedView = ReadOnlyUtf8StringView.FromUtf8Span(truncatedTail);
        Assert.Equal(1, truncatedView.IndexOfAnyWhiteSpace());
        Assert.Equal(1, truncatedView.LastIndexOfAnyWhiteSpace());

        // All 19 non-ASCII Unicode White_Space code points
        int[] nonAsciiWhiteSpaces =
        [
            0x0085, 0x00A0, 0x1680,
            0x2000, 0x2001, 0x2002, 0x2003, 0x2004, 0x2005, 0x2006, 0x2007, 0x2008, 0x2009, 0x200A,
            0x2028, 0x2029, 0x202F, 0x205F, 0x3000
        ];
        foreach (int cp in nonAsciiWhiteSpaces)
        {
            byte[] encoded = System.Text.Encoding.UTF8.GetBytes($"X{(char)cp}Y");
            var view = ReadOnlyUtf8StringView.FromUtf8Span(encoded);
            Assert.Equal(1, view.IndexOfAnyWhiteSpace());
            Assert.Equal(1, view.LastIndexOfAnyWhiteSpace());
        }

        Span<byte> dest = stackalloc byte[32];
        int written = ro.ToLowerOrdinal(dest);
        Assert.Equal("abc"u8, dest[..written]);
        written = mut.ToUpperOrdinal(dest);
        Assert.Equal("ABC"u8, dest[..written]);

        var roCyr = ReadOnlyUtf8StringView.FromUtf8Span("ПрИвЕт"u8);
        written = roCyr.ToLowerOrdinal(dest);
        Assert.Equal("привет", ReadOnlyUtf8StringView.FromUtf8Span(dest[..written]).ToString());
        written = roCyr.ToUpperOrdinal(dest);
        Assert.Equal("ПРИВЕТ", ReadOnlyUtf8StringView.FromUtf8Span(dest[..written]).ToString());
    }
#endif

    [Fact]
    public void CaseConversion_WhenDestinationTooSmall_ReturnsMinusOneWithoutModifyingDestination()
    {
        // 95 Cyrillic chars = 190 UTF-8 bytes; destination of 120 B passes the initial length*3 >= 190 check and charCount (95) <= 120 check,
        // while destination of 80 B hits the early destination.Length < charCount cutoff. Both must leave destination 100% untouched.
        var cyr95Utf8 = Encoding.UTF8.GetBytes(new string('я', 95));
        var view = ReadOnlyUtf8StringView.FromUtf8Span(cyr95Utf8);
        var trCulture = CultureInfo.GetCultureInfo("tr-TR");

        Span<byte> dest120 = stackalloc byte[120];
        dest120.Fill(0xAA);
        Assert.Equal(-1, view.ToUpperInvariant(dest120));
        Assert.All(dest120.ToArray(), static b => Assert.Equal((byte)0xAA, b));

        Assert.Equal(-1, view.ToLowerInvariant(dest120));
        Assert.All(dest120.ToArray(), static b => Assert.Equal((byte)0xAA, b));

        Assert.Equal(-1, view.ToUpper(dest120, CultureInfo.InvariantCulture));
        Assert.All(dest120.ToArray(), static b => Assert.Equal((byte)0xAA, b));

        Span<byte> dest80 = stackalloc byte[80];
        dest80.Fill(0xBB);
        Assert.Equal(-1, view.ToUpperInvariant(dest80));
        Assert.All(dest80.ToArray(), static b => Assert.Equal((byte)0xBB, b));

        // Turkish 'i' (1 UTF-8 byte) -> 'İ' U+0130 (2 UTF-8 bytes): 16 ASCII 'i' bytes expand to 32 UTF-8 bytes, overflowing 24 B destination
        var turkishAsciiView = ReadOnlyUtf8StringView.FromUtf8Span("iiiiiiiiiiiiiiii"u8);
        Span<byte> dest24 = stackalloc byte[24];
        dest24.Fill(0xCC);
        Assert.Equal(-1, turkishAsciiView.ToUpper(dest24, trCulture));
        Assert.All(dest24.ToArray(), static b => Assert.Equal((byte)0xCC, b));

#if NET11_0_OR_GREATER
        Assert.Equal(-1, view.ToUpperOrdinal(dest120));
        Assert.All(dest120.ToArray(), static b => Assert.Equal((byte)0xAA, b));

        Assert.Equal(-1, view.ToUpperOrdinal(dest80));
        Assert.All(dest80.ToArray(), static b => Assert.Equal((byte)0xBB, b));
#endif
    }
}
