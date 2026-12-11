using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public sealed unsafe class StringViewsAndExtensionsCoverageTests
{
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

    private static List<string> CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView view)
    {
        var lines = new List<string>();
        foreach (var line in view.EnumerateLines())
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    private static List<string> CollectMutableUtf8Lines(Utf8StringView view)
    {
        var lines = new List<string>();
        foreach (var line in view.EnumerateLines())
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    private static List<string> CollectBclLines(string text)
    {
        var lines = new List<string>();
        foreach (var line in text.AsSpan().EnumerateLines())
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    [Fact]
    public void Utf8TrimExtensions_AsciiUnicodeByteAndSpan_WorkOnReadOnlyAndMutableViews()
    {
        Assert.True(ReadOnlyUtf8StringView.Empty.Trim().IsEmpty);
        Assert.True(ReadOnlyUtf8StringView.Empty.TrimStart().IsEmpty);
        Assert.True(ReadOnlyUtf8StringView.Empty.TrimEnd().IsEmpty);
        Assert.True(Utf8StringView.Empty.Trim().IsEmpty);
        Assert.True(Utf8StringView.Empty.TrimStart().IsEmpty);
        Assert.True(Utf8StringView.Empty.TrimEnd().IsEmpty);

        Span<byte> cleanBuf = "clean"u8.ToArray();
        var mutClean = Utf8StringView.FromUtf8Span(cleanBuf);
        ReadOnlyUtf8StringView roClean = mutClean;
        Assert.Equal("clean", roClean.Trim().ToString());
        Assert.Equal("clean", roClean.TrimStart().ToString());
        Assert.Equal("clean", roClean.TrimEnd().ToString());
        Assert.Equal("clean", mutClean.Trim().ToString());
        Assert.Equal("clean", mutClean.TrimStart().ToString());
        Assert.Equal("clean", mutClean.TrimEnd().ToString());

        Span<byte> oneSpaceBuf = " "u8.ToArray();
        var mutOneSpace = Utf8StringView.FromUtf8Span(oneSpaceBuf);
        ReadOnlyUtf8StringView roOneSpace = mutOneSpace;
        Assert.True(roOneSpace.Trim().IsEmpty);
        Assert.True(roOneSpace.TrimStart().IsEmpty);
        Assert.True(roOneSpace.TrimEnd().IsEmpty);
        Assert.True(mutOneSpace.Trim().IsEmpty);
        Assert.True(mutOneSpace.TrimStart().IsEmpty);
        Assert.True(mutOneSpace.TrimEnd().IsEmpty);

        Span<byte> twoSpacesBuf = "  "u8.ToArray();
        var mutTwoSpaces = Utf8StringView.FromUtf8Span(twoSpacesBuf);
        ReadOnlyUtf8StringView roTwoSpaces = mutTwoSpaces;
        Assert.True(roTwoSpaces.Trim().IsEmpty);
        Assert.True(mutTwoSpaces.Trim().IsEmpty);

        Span<byte> singlePadBuf = " word "u8.ToArray();
        var mutSinglePad = Utf8StringView.FromUtf8Span(singlePadBuf);
        ReadOnlyUtf8StringView roSinglePad = mutSinglePad;
        Assert.Equal("word", roSinglePad.Trim().ToString());
        Assert.Equal("word ", roSinglePad.TrimStart().ToString());
        Assert.Equal(" word", roSinglePad.TrimEnd().ToString());
        Assert.Equal("word", mutSinglePad.Trim().ToString());
        Assert.Equal("word ", mutSinglePad.TrimStart().ToString());
        Assert.Equal(" word", mutSinglePad.TrimEnd().ToString());

        // Non-ASCII UTF-8 whitespace (\u00A0, \u1680, \u2000, \u3000) mixed with ASCII spaces/tabs at start and end
        string[] unicodeTrimInputs =
        [
            "\u00A0\u2000Привет\u2000\u00A0",
            " \u00A0 \t\u1680\u2000Привет, мир!\u2000\u3000 \t\u00A0 ",
            "\u00A0 \tcore",
            "core \t\u2000",
            " \t\r\ncore",
            "core\t\r\n "
        ];
        string[] expectedTrimmed =
        [
            "Привет",
            "Привет, мир!",
            "core",
            "core",
            "core",
            "core"
        ];

        for (var i = 0; i < unicodeTrimInputs.Length; i++)
        {
            var raw = Encoding.UTF8.GetBytes(unicodeTrimInputs[i]);
            var mut = Utf8StringView.FromUtf8Span(raw);
            ReadOnlyUtf8StringView ro = mut;

            Assert.Equal(expectedTrimmed[i], ro.Trim().ToString());
            Assert.Equal(expectedTrimmed[i], mut.Trim().ToString());
            Assert.Equal(unicodeTrimInputs[i].TrimStart(), ro.TrimStart().ToString());
            Assert.Equal(unicodeTrimInputs[i].TrimStart(), mut.TrimStart().ToString());
            Assert.Equal(unicodeTrimInputs[i].TrimEnd(), ro.TrimEnd().ToString());
            Assert.Equal(unicodeTrimInputs[i].TrimEnd(), mut.TrimEnd().ToString());
        }

        Span<byte> allUnicodeWsBuf = "\u00A0 \t\u2000\u3000"u8.ToArray();
        var mutAllWs = Utf8StringView.FromUtf8Span(allUnicodeWsBuf);
        ReadOnlyUtf8StringView roAllWs = mutAllWs;
        Assert.True(roAllWs.Trim().IsEmpty);
        Assert.True(roAllWs.TrimStart().IsEmpty);
        Assert.True(roAllWs.TrimEnd().IsEmpty);
        Assert.True(mutAllWs.Trim().IsEmpty);
        Assert.True(mutAllWs.TrimStart().IsEmpty);
        Assert.True(mutAllWs.TrimEnd().IsEmpty);

        // Single byte and ReadOnlySpan<byte> overloads
        Span<byte> symBuf = "--__token__--"u8.ToArray();
        var mutSym = Utf8StringView.FromUtf8Span(symBuf);
        ReadOnlyUtf8StringView roSym = mutSym;

        Assert.Equal("__token__", roSym.Trim((byte)'-').ToString());
        Assert.Equal("__token__--", roSym.TrimStart((byte)'-').ToString());
        Assert.Equal("--__token__", roSym.TrimEnd((byte)'-').ToString());
        Assert.Equal("__token__", mutSym.Trim((byte)'-').ToString());
        Assert.Equal("__token__--", mutSym.TrimStart((byte)'-').ToString());
        Assert.Equal("--__token__", mutSym.TrimEnd((byte)'-').ToString());

        Assert.Equal("token", roSym.Trim("-_"u8).ToString());
        Assert.Equal("token__--", roSym.TrimStart("-_"u8).ToString());
        Assert.Equal("--__token", roSym.TrimEnd("-_"u8).ToString());
        Assert.Equal("token", mutSym.Trim("-_"u8).ToString());
        Assert.Equal("token__--", mutSym.TrimStart("-_"u8).ToString());
        Assert.Equal("--__token", mutSym.TrimEnd("-_"u8).ToString());
    }

    [Fact]
    public void Utf16TrimExtensions_WhiteSpaceCharAndSpan_WorkOnReadOnlyAndMutableViews()
    {
        Assert.True(ReadOnlyUtf16StringView.Empty.Trim().IsEmpty);
        Assert.True(Utf16StringView.Empty.Trim().IsEmpty);

        Span<char> wsBuf = " \t\u00A0\u2000Привет\u2000\u3000\r\n ".ToCharArray();
        var mutWs = Utf16StringView.FromUtf16Span(wsBuf);
        ReadOnlyUtf16StringView roWs = mutWs;

        Assert.Equal("Привет", roWs.Trim().ToString());
        Assert.Equal("Привет\u2000\u3000\r\n ", roWs.TrimStart().ToString());
        Assert.Equal(" \t\u00A0\u2000Привет", roWs.TrimEnd().ToString());
        Assert.Equal("Привет", mutWs.Trim().ToString());
        Assert.Equal("Привет\u2000\u3000\r\n ", mutWs.TrimStart().ToString());
        Assert.Equal(" \t\u00A0\u2000Привет", mutWs.TrimEnd().ToString());

        Span<char> symBuf = "--__token__--".ToCharArray();
        var mutSym = Utf16StringView.FromUtf16Span(symBuf);
        ReadOnlyUtf16StringView roSym = mutSym;

        Assert.Equal("__token__", roSym.Trim('-').ToString());
        Assert.Equal("__token__--", roSym.TrimStart('-').ToString());
        Assert.Equal("--__token__", roSym.TrimEnd('-').ToString());
        Assert.Equal("__token__", mutSym.Trim('-').ToString());
        Assert.Equal("__token__--", mutSym.TrimStart('-').ToString());
        Assert.Equal("--__token__", mutSym.TrimEnd('-').ToString());

        Assert.Equal("token", roSym.Trim("-_".AsSpan()).ToString());
        Assert.Equal("token__--", roSym.TrimStart("-_".AsSpan()).ToString());
        Assert.Equal("--__token", roSym.TrimEnd("-_".AsSpan()).ToString());
        Assert.Equal("token", mutSym.Trim("-_".AsSpan()).ToString());
        Assert.Equal("token__--", mutSym.TrimStart("-_".AsSpan()).ToString());
        Assert.Equal("--__token", mutSym.TrimEnd("-_".AsSpan()).ToString());
    }

    [Fact]
    public void CaseConversionExtensions_AsciiAndUnicode_WorkOnAllFourViews()
    {
        Span<byte> utf8AsciiSrc = "Hello, World! 123"u8.ToArray();
        var mutUtf8Ascii = Utf8StringView.FromUtf8Span(utf8AsciiSrc);
        ReadOnlyUtf8StringView roUtf8Ascii = mutUtf8Ascii;
        Span<byte> utf8Dst = stackalloc byte[64];

        var w = roUtf8Ascii.ToLower(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToLower(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);

        w = roUtf8Ascii.ToLowerInvariant(utf8Dst);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToLowerInvariant(utf8Dst);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);

        w = roUtf8Ascii.ToUpper(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToUpper(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);

        w = roUtf8Ascii.ToUpperInvariant(utf8Dst);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToUpperInvariant(utf8Dst);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);

        // Shifted overlapping ASCII buffer (elementOffset != 0) & empty source
        Assert.Equal(0, ReadOnlyUtf8StringView.Empty.ToLowerInvariant(utf8Dst));
        Span<byte> overlapBuf = stackalloc byte[16];
        "  AbCdEf"u8.CopyTo(overlapBuf);
        Assert.Equal(6, ReadOnlyUtf8StringView.FromUtf8Span(overlapBuf.Slice(2, 6)).ToLowerInvariant(overlapBuf));
        Assert.Equal("abcdef"u8, overlapBuf[..6]);

        // Non-ASCII Unicode ("ПриветÄÖÜ" / "приветäöü") on UTF-8
        Span<byte> utf8UniSrc = "ПриветÄÖÜ"u8.ToArray();
        var mutUtf8Uni = Utf8StringView.FromUtf8Span(utf8UniSrc);
        ReadOnlyUtf8StringView roUtf8Uni = mutUtf8Uni;

        w = roUtf8Uni.ToLower(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8Uni.ToLower(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = roUtf8Uni.ToLowerInvariant(utf8Dst);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8Uni.ToLowerInvariant(utf8Dst);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));

        Span<byte> utf8UniLower = "приветäöü"u8.ToArray();
        var mutUtf8UniLower = Utf8StringView.FromUtf8Span(utf8UniLower);
        ReadOnlyUtf8StringView roUtf8UniLower = mutUtf8UniLower;

        w = roUtf8UniLower.ToUpper(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8UniLower.ToUpper(utf8Dst, CultureInfo.InvariantCulture);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = roUtf8UniLower.ToUpperInvariant(utf8Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8UniLower.ToUpperInvariant(utf8Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));

        Assert.Equal(-1, roUtf8Uni.ToLowerInvariant(utf8Dst[..3]));
        Assert.Throws<ArgumentNullException>(() => ReadOnlyUtf8StringView.FromUtf8Span("a"u8).ToLower(new byte[4], null));
        Assert.Throws<ArgumentNullException>(() => ReadOnlyUtf8StringView.FromUtf8Span("a"u8).ToUpper(new byte[4], null));

        // UTF-16 ASCII and Unicode ("ПриветÄÖÜ")
        Span<char> utf16AsciiSrc = "Hello, World! 123".ToCharArray();
        var mutUtf16Ascii = Utf16StringView.FromUtf16Span(utf16AsciiSrc);
        ReadOnlyUtf16StringView roUtf16Ascii = mutUtf16Ascii;
        Span<char> utf16Dst = stackalloc char[32];

        var cw = roUtf16Ascii.ToLower(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToLower(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());
        cw = roUtf16Ascii.ToLowerInvariant(utf16Dst);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToLowerInvariant(utf16Dst);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());

        cw = roUtf16Ascii.ToUpper(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToUpper(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());
        cw = roUtf16Ascii.ToUpperInvariant(utf16Dst);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToUpperInvariant(utf16Dst);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());

        Span<char> utf16UniSrc = "ПриветÄÖÜ".ToCharArray();
        var mutUtf16Uni = Utf16StringView.FromUtf16Span(utf16UniSrc);
        ReadOnlyUtf16StringView roUtf16Uni = mutUtf16Uni;

        cw = roUtf16Uni.ToLower(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());
        cw = mutUtf16Uni.ToLower(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());
        cw = roUtf16Uni.ToLowerInvariant(utf16Dst);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());
        cw = mutUtf16Uni.ToLowerInvariant(utf16Dst);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());

        Span<char> utf16UniLower = "приветäöü".ToCharArray();
        var mutUtf16UniLower = Utf16StringView.FromUtf16Span(utf16UniLower);
        ReadOnlyUtf16StringView roUtf16UniLower = mutUtf16UniLower;

        cw = roUtf16UniLower.ToUpper(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
        cw = mutUtf16UniLower.ToUpper(utf16Dst, CultureInfo.InvariantCulture);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
        cw = roUtf16UniLower.ToUpperInvariant(utf16Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
        cw = mutUtf16UniLower.ToUpperInvariant(utf16Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
        Assert.Equal(-1, roUtf16Uni.ToLowerInvariant(utf16Dst[..2]));

#if NET11_0_OR_GREATER
        w = roUtf8Ascii.ToLowerOrdinal(utf8Dst);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToLowerOrdinal(utf8Dst);
        Assert.Equal("hello, world! 123"u8, utf8Dst[..w]);
        w = roUtf8Ascii.ToUpperOrdinal(utf8Dst);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);
        w = mutUtf8Ascii.ToUpperOrdinal(utf8Dst);
        Assert.Equal("HELLO, WORLD! 123"u8, utf8Dst[..w]);

        w = roUtf8Uni.ToLowerOrdinal(utf8Dst);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8Uni.ToLowerOrdinal(utf8Dst);
        Assert.Equal("приветäöü", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = roUtf8UniLower.ToUpperOrdinal(utf8Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));
        w = mutUtf8UniLower.ToUpperOrdinal(utf8Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", Encoding.UTF8.GetString(utf8Dst[..w]));
        Assert.Equal(-1, roUtf8Uni.ToUpperOrdinal(utf8Dst[..4]));

        cw = roUtf16Ascii.ToLowerOrdinal(utf16Dst);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToLowerOrdinal(utf16Dst);
        Assert.Equal("hello, world! 123", utf16Dst[..cw].ToString());
        cw = roUtf16Ascii.ToUpperOrdinal(utf16Dst);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());
        cw = mutUtf16Ascii.ToUpperOrdinal(utf16Dst);
        Assert.Equal("HELLO, WORLD! 123", utf16Dst[..cw].ToString());

        cw = roUtf16Uni.ToLowerOrdinal(utf16Dst);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());
        cw = mutUtf16Uni.ToLowerOrdinal(utf16Dst);
        Assert.Equal("приветäöü", utf16Dst[..cw].ToString());
        cw = roUtf16UniLower.ToUpperOrdinal(utf16Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
        cw = mutUtf16UniLower.ToUpperOrdinal(utf16Dst);
        Assert.Equal("ПРИВЕТÄÖÜ", utf16Dst[..cw].ToString());
#endif
    }

    [Fact]
    public void Utf8AffixEqualsCompareContainsAndIndexOf_AllOverloads_WorkOnReadOnlyAndMutableViews()
    {
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> asciiBuf = "Alpha_Beta_Alpha"u8.ToArray();
        var mutAscii = Utf8StringView.FromUtf8Span(asciiBuf);
        ReadOnlyUtf8StringView roAscii = mutAscii;

        Assert.True(roAscii.StartsWith((byte)'A'));
        Assert.True(mutAscii.StartsWith((byte)'A'));
        Assert.True(roAscii.StartsWith((byte)'a', comparer));
        Assert.True(mutAscii.StartsWith((byte)'a', comparer));
        Assert.True(roAscii.StartsWith("Alpha"u8));
        Assert.True(mutAscii.StartsWith("Alpha"u8));
        Assert.True(roAscii.StartsWith("ALPHA"u8, comparer));
        Assert.True(mutAscii.StartsWith("ALPHA"u8, comparer));

        Assert.True(roAscii.EndsWith((byte)'a'));
        Assert.True(mutAscii.EndsWith((byte)'a'));
        Assert.True(roAscii.EndsWith((byte)'A', comparer));
        Assert.True(mutAscii.EndsWith((byte)'A', comparer));
        Assert.True(roAscii.EndsWith("Alpha"u8));
        Assert.True(mutAscii.EndsWith("Alpha"u8));
        Assert.True(roAscii.EndsWith("ALPHA"u8, comparer));
        Assert.True(mutAscii.EndsWith("ALPHA"u8, comparer));

        Assert.True(roAscii.Contains((byte)'B'));
        Assert.True(mutAscii.Contains((byte)'B'));
        Assert.True(roAscii.Contains((byte)'b', comparer));
        Assert.True(mutAscii.Contains((byte)'b', comparer));

        Assert.Equal(0, roAscii.IndexOf((byte)'A'));
        Assert.Equal(0, mutAscii.IndexOf((byte)'A'));
        Assert.Equal(0, roAscii.IndexOf((byte)'a', comparer));
        Assert.Equal(0, mutAscii.IndexOf((byte)'a', comparer));
        Assert.Equal(6, roAscii.IndexOf("Beta"u8));
        Assert.Equal(6, mutAscii.IndexOf("Beta"u8));
        Assert.Equal(6, roAscii.IndexOf("BETA"u8, comparer));
        Assert.Equal(6, mutAscii.IndexOf("BETA"u8, comparer));

        Assert.Equal(15, roAscii.LastIndexOf((byte)'a'));
        Assert.Equal(15, mutAscii.LastIndexOf((byte)'a'));
        Assert.Equal(15, roAscii.LastIndexOf((byte)'A', comparer));
        Assert.Equal(15, mutAscii.LastIndexOf((byte)'A', comparer));
        Assert.Equal(11, roAscii.LastIndexOf("Alpha"u8));
        Assert.Equal(11, mutAscii.LastIndexOf("Alpha"u8));
        Assert.Equal(11, roAscii.LastIndexOf("ALPHA"u8, comparer));
        Assert.Equal(11, mutAscii.LastIndexOf("ALPHA"u8, comparer));

        // StringComparison: Ordinal, OrdinalIgnoreCase, InvariantCulture, InvariantCultureIgnoreCase
        // "ПриветÄÖÜ_приветäöü" -> "ПриветÄÖÜ" (18 B), "_" (1 B at 18), "приветäöü" (18 B at 19)
        const string uniText = "ПриветÄÖÜ_приветäöü";
        Span<byte> uniBuf = Encoding.UTF8.GetBytes(uniText);
        var mutUni = Utf8StringView.FromUtf8Span(uniBuf);
        ReadOnlyUtf8StringView roUni = mutUni;

        StringComparison[] caseSensitiveModes = [StringComparison.Ordinal, StringComparison.InvariantCulture];
        foreach (var mode in caseSensitiveModes)
        {
            Assert.True(roUni.StartsWith("ПриветÄÖÜ"u8, mode));
            Assert.False(mutUni.StartsWith("приветäöü"u8, mode));
            Assert.True(roUni.EndsWith("приветäöü"u8, mode));
            Assert.False(mutUni.EndsWith("ПриветÄÖÜ"u8, mode));
            Assert.True(roUni.Equals("ПриветÄÖÜ_приветäöü"u8, mode));
            Assert.False(mutUni.Equals("приветäöü_приветäöü"u8, mode));
            Assert.Equal(0, roUni.CompareTo("ПриветÄÖÜ_приветäöü"u8, mode));
            Assert.Equal(Math.Sign(uniText.AsSpan().CompareTo("приветäöü_приветäöü".AsSpan(), mode)), Math.Sign(mutUni.CompareTo("приветäöü_приветäöü"u8, mode)));
            Assert.True(roUni.Contains("ÄÖÜ_при"u8, mode));
            Assert.False(mutUni.Contains("äöü_ПРИ"u8, mode));
            Assert.Equal(19, roUni.IndexOf("привет"u8, mode));
            Assert.Equal(19, mutUni.IndexOf("привет"u8, mode));
            Assert.Equal(0, roUni.LastIndexOf("Привет"u8, mode));
            Assert.Equal(0, mutUni.LastIndexOf("Привет"u8, mode));
        }

        StringComparison[] ignoreCaseModes = [StringComparison.OrdinalIgnoreCase, StringComparison.InvariantCultureIgnoreCase];
        foreach (var mode in ignoreCaseModes)
        {
            Assert.True(roUni.StartsWith("приветäöü"u8, mode));
            Assert.True(mutUni.StartsWith("приветäöü"u8, mode));
            Assert.True(roUni.EndsWith("ПРИВЕТÄÖÜ"u8, mode));
            Assert.True(mutUni.EndsWith("ПРИВЕТÄÖÜ"u8, mode));
            Assert.True(roUni.Equals("приветäöü_ПРИВЕТÄÖÜ"u8, mode));
            Assert.True(mutUni.Equals("приветäöü_ПРИВЕТÄÖÜ"u8, mode));
            Assert.Equal(0, roUni.CompareTo("приветäöü_ПРИВЕТÄÖÜ"u8, mode));
            Assert.Equal(0, mutUni.CompareTo("приветäöü_ПРИВЕТÄÖÜ"u8, mode));
            Assert.True(roUni.Contains("äöü_ПРИ"u8, mode));
            Assert.True(mutUni.Contains("äöü_ПРИ"u8, mode));
            Assert.Equal(0, roUni.IndexOf("привет"u8, mode));
            Assert.Equal(0, mutUni.IndexOf("привет"u8, mode));
            Assert.Equal(19, roUni.LastIndexOf("ПРИВЕТ"u8, mode));
            Assert.Equal(19, mutUni.LastIndexOf("ПРИВЕТ"u8, mode));
        }
    }

    [Fact]
    public void Utf16AffixEqualsCompareContainsAndIndexOf_AllOverloads_WorkOnReadOnlyAndMutableViews()
    {
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> asciiBuf = "Alpha_Beta_Alpha".ToCharArray();
        var mutAscii = Utf16StringView.FromUtf16Span(asciiBuf);
        ReadOnlyUtf16StringView roAscii = mutAscii;

        Assert.True(roAscii.StartsWith('A'));
        Assert.True(mutAscii.StartsWith('A'));
        Assert.True(roAscii.StartsWith('a', comparer));
        Assert.True(mutAscii.StartsWith('a', comparer));
        Assert.True(roAscii.StartsWith("Alpha".AsSpan()));
        Assert.True(mutAscii.StartsWith("Alpha".AsSpan()));
        Assert.True(roAscii.StartsWith("ALPHA".AsSpan(), comparer));
        Assert.True(mutAscii.StartsWith("ALPHA".AsSpan(), comparer));

        Assert.True(roAscii.EndsWith('a'));
        Assert.True(mutAscii.EndsWith('a'));
        Assert.True(roAscii.EndsWith('A', comparer));
        Assert.True(mutAscii.EndsWith('A', comparer));
        Assert.True(roAscii.EndsWith("Alpha".AsSpan()));
        Assert.True(mutAscii.EndsWith("Alpha".AsSpan()));
        Assert.True(roAscii.EndsWith("ALPHA".AsSpan(), comparer));
        Assert.True(mutAscii.EndsWith("ALPHA".AsSpan(), comparer));

        Assert.True(roAscii.Contains('B'));
        Assert.True(mutAscii.Contains('B'));
        Assert.True(roAscii.Contains('b', comparer));
        Assert.True(mutAscii.Contains('b', comparer));

        Assert.Equal(0, roAscii.IndexOf('A'));
        Assert.Equal(0, mutAscii.IndexOf('A'));
        Assert.Equal(0, roAscii.IndexOf('a', comparer));
        Assert.Equal(0, mutAscii.IndexOf('a', comparer));
        Assert.Equal(6, roAscii.IndexOf("Beta".AsSpan()));
        Assert.Equal(6, mutAscii.IndexOf("Beta".AsSpan()));
        Assert.Equal(6, roAscii.IndexOf("BETA".AsSpan(), comparer));
        Assert.Equal(6, mutAscii.IndexOf("BETA".AsSpan(), comparer));

        Assert.Equal(15, roAscii.LastIndexOf('a'));
        Assert.Equal(15, mutAscii.LastIndexOf('a'));
        Assert.Equal(15, roAscii.LastIndexOf('A', comparer));
        Assert.Equal(15, mutAscii.LastIndexOf('A', comparer));
        Assert.Equal(11, roAscii.LastIndexOf("Alpha".AsSpan()));
        Assert.Equal(11, mutAscii.LastIndexOf("Alpha".AsSpan()));
        Assert.Equal(11, roAscii.LastIndexOf("ALPHA".AsSpan(), comparer));
        Assert.Equal(11, mutAscii.LastIndexOf("ALPHA".AsSpan(), comparer));

        const string uniText = "ПриветÄÖÜ_приветäöü";
        Span<char> uniBuf = uniText.ToCharArray();
        var mutUni = Utf16StringView.FromUtf16Span(uniBuf);
        ReadOnlyUtf16StringView roUni = mutUni;

        StringComparison[] caseSensitiveModes = [StringComparison.Ordinal, StringComparison.InvariantCulture];
        foreach (var mode in caseSensitiveModes)
        {
            Assert.True(roUni.StartsWith("ПриветÄÖÜ".AsSpan(), mode));
            Assert.False(mutUni.StartsWith("приветäöü".AsSpan(), mode));
            Assert.True(roUni.EndsWith("приветäöü".AsSpan(), mode));
            Assert.False(mutUni.EndsWith("ПриветÄÖÜ".AsSpan(), mode));
            Assert.True(roUni.Equals("ПриветÄÖÜ_приветäöü".AsSpan(), mode));
            Assert.False(mutUni.Equals("приветäöü_приветäöü".AsSpan(), mode));
            Assert.Equal(0, roUni.CompareTo("ПриветÄÖÜ_приветäöü".AsSpan(), mode));
            Assert.Equal(Math.Sign(uniText.AsSpan().CompareTo("приветäöü_приветäöü".AsSpan(), mode)), Math.Sign(mutUni.CompareTo("приветäöü_приветäöü".AsSpan(), mode)));
            Assert.True(roUni.Contains("ÄÖÜ_при".AsSpan(), mode));
            Assert.False(mutUni.Contains("äöü_ПРИ".AsSpan(), mode));
            Assert.Equal(10, roUni.IndexOf("привет".AsSpan(), mode));
            Assert.Equal(10, mutUni.IndexOf("привет".AsSpan(), mode));
            Assert.Equal(0, roUni.LastIndexOf("Привет".AsSpan(), mode));
            Assert.Equal(0, mutUni.LastIndexOf("Привет".AsSpan(), mode));
        }

        StringComparison[] ignoreCaseModes = [StringComparison.OrdinalIgnoreCase, StringComparison.InvariantCultureIgnoreCase];
        foreach (var mode in ignoreCaseModes)
        {
            Assert.True(roUni.StartsWith("приветäöü".AsSpan(), mode));
            Assert.True(mutUni.StartsWith("приветäöü".AsSpan(), mode));
            Assert.True(roUni.EndsWith("ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.True(mutUni.EndsWith("ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.True(roUni.Equals("приветäöü_ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.True(mutUni.Equals("приветäöü_ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.Equal(0, roUni.CompareTo("приветäöü_ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.Equal(0, mutUni.CompareTo("приветäöü_ПРИВЕТÄÖÜ".AsSpan(), mode));
            Assert.True(roUni.Contains("äöü_ПРИ".AsSpan(), mode));
            Assert.True(mutUni.Contains("äöü_ПРИ".AsSpan(), mode));
            Assert.Equal(0, roUni.IndexOf("привет".AsSpan(), mode));
            Assert.Equal(0, mutUni.IndexOf("привет".AsSpan(), mode));
            Assert.Equal(10, roUni.LastIndexOf("ПРИВЕТ".AsSpan(), mode));
            Assert.Equal(10, mutUni.LastIndexOf("ПРИВЕТ".AsSpan(), mode));
        }
    }

    [Fact]
    public void Utf8AnyExceptAndRangeSearch_AllOverloads_WorkOnReadOnlyAndMutableViews()
    {
        var comparer = CaseInsensitiveAsciiByteComparer.Instance;
        Span<byte> buf = "aabbcc123ccbbAA"u8.ToArray();
        var mut = Utf8StringView.FromUtf8Span(buf);
        ReadOnlyUtf8StringView ro = mut;

        var svDigits = SearchValues.Create("123"u8);
        var svLetters = SearchValues.Create("abcABC"u8);

        // ContainsAny
        Assert.True(ro.ContainsAny((byte)'1', (byte)'9'));
        Assert.True(mut.ContainsAny((byte)'1', (byte)'9'));
        Assert.True(ro.ContainsAny((byte)'B', (byte)'Z', comparer));
        Assert.True(mut.ContainsAny((byte)'B', (byte)'Z', comparer));
        Assert.True(ro.ContainsAny((byte)'x', (byte)'y', (byte)'3'));
        Assert.True(mut.ContainsAny((byte)'x', (byte)'y', (byte)'3'));
        Assert.True(ro.ContainsAny((byte)'X', (byte)'Y', (byte)'C', comparer));
        Assert.True(mut.ContainsAny((byte)'X', (byte)'Y', (byte)'C', comparer));
        Assert.True(ro.ContainsAny("xyz2"u8));
        Assert.True(mut.ContainsAny("xyz2"u8));
        Assert.True(ro.ContainsAny("XYZC"u8, comparer));
        Assert.True(mut.ContainsAny("XYZC"u8, comparer));
        Assert.True(ro.ContainsAny(svDigits));
        Assert.True(mut.ContainsAny(svDigits));

        // ContainsAnyExcept
        Assert.True(ro.ContainsAnyExcept((byte)'a'));
        Assert.True(mut.ContainsAnyExcept((byte)'a'));
        Assert.True(ro.ContainsAnyExcept((byte)'A', comparer));
        Assert.True(mut.ContainsAnyExcept((byte)'A', comparer));
        Assert.True(ro.ContainsAnyExcept((byte)'a', (byte)'b'));
        Assert.True(mut.ContainsAnyExcept((byte)'a', (byte)'b'));
        Assert.True(ro.ContainsAnyExcept((byte)'A', (byte)'B', comparer));
        Assert.True(mut.ContainsAnyExcept((byte)'A', (byte)'B', comparer));
        Assert.True(ro.ContainsAnyExcept((byte)'a', (byte)'b', (byte)'c'));
        Assert.True(mut.ContainsAnyExcept((byte)'a', (byte)'b', (byte)'c'));
        Assert.True(ro.ContainsAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer));
        Assert.True(mut.ContainsAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer));
        Assert.True(ro.ContainsAnyExcept("abc1"u8));
        Assert.True(mut.ContainsAnyExcept("abc1"u8));
        Assert.False(ro.ContainsAnyExcept("ABC123"u8, comparer));
        Assert.False(mut.ContainsAnyExcept("ABC123"u8, comparer));
        Assert.True(ro.ContainsAnyExcept(svLetters));
        Assert.True(mut.ContainsAnyExcept(svLetters));

        // IndexOfAny
        Assert.Equal(2, ro.IndexOfAny((byte)'b', (byte)'c'));
        Assert.Equal(2, mut.IndexOfAny((byte)'b', (byte)'c'));
        Assert.Equal(2, ro.IndexOfAny((byte)'B', (byte)'C', comparer));
        Assert.Equal(2, mut.IndexOfAny((byte)'B', (byte)'C', comparer));
        Assert.Equal(4, ro.IndexOfAny((byte)'x', (byte)'c', (byte)'3'));
        Assert.Equal(4, mut.IndexOfAny((byte)'x', (byte)'c', (byte)'3'));
        Assert.Equal(4, ro.IndexOfAny((byte)'X', (byte)'C', (byte)'3', comparer));
        Assert.Equal(4, mut.IndexOfAny((byte)'X', (byte)'C', (byte)'3', comparer));
        Assert.Equal(6, ro.IndexOfAny("xyz12"u8));
        Assert.Equal(6, mut.IndexOfAny("xyz12"u8));
        Assert.Equal(4, ro.IndexOfAny("XYZC"u8, comparer));
        Assert.Equal(4, mut.IndexOfAny("XYZC"u8, comparer));
        Assert.Equal(6, ro.IndexOfAny(svDigits));
        Assert.Equal(6, mut.IndexOfAny(svDigits));

        // LastIndexOfAny
        Assert.Equal(12, ro.LastIndexOfAny((byte)'b', (byte)'c'));
        Assert.Equal(12, mut.LastIndexOfAny((byte)'b', (byte)'c'));
        Assert.Equal(12, ro.LastIndexOfAny((byte)'B', (byte)'C', comparer));
        Assert.Equal(12, mut.LastIndexOfAny((byte)'B', (byte)'C', comparer));
        Assert.Equal(10, ro.LastIndexOfAny((byte)'x', (byte)'c', (byte)'1'));
        Assert.Equal(10, mut.LastIndexOfAny((byte)'x', (byte)'c', (byte)'1'));
        Assert.Equal(10, ro.LastIndexOfAny((byte)'X', (byte)'C', (byte)'1', comparer));
        Assert.Equal(10, mut.LastIndexOfAny((byte)'X', (byte)'C', (byte)'1', comparer));
        Assert.Equal(8, ro.LastIndexOfAny("xyz23"u8));
        Assert.Equal(8, mut.LastIndexOfAny("xyz23"u8));
        Assert.Equal(10, ro.LastIndexOfAny("XYZC"u8, comparer));
        Assert.Equal(10, mut.LastIndexOfAny("XYZC"u8, comparer));
        Assert.Equal(8, ro.LastIndexOfAny(svDigits));
        Assert.Equal(8, mut.LastIndexOfAny(svDigits));

        // IndexOfAnyExcept
        Assert.Equal(2, ro.IndexOfAnyExcept((byte)'a'));
        Assert.Equal(2, mut.IndexOfAnyExcept((byte)'a'));
        Assert.Equal(2, ro.IndexOfAnyExcept((byte)'A', comparer));
        Assert.Equal(2, mut.IndexOfAnyExcept((byte)'A', comparer));
        Assert.Equal(4, ro.IndexOfAnyExcept((byte)'a', (byte)'b'));
        Assert.Equal(4, mut.IndexOfAnyExcept((byte)'a', (byte)'b'));
        Assert.Equal(4, ro.IndexOfAnyExcept((byte)'A', (byte)'B', comparer));
        Assert.Equal(4, mut.IndexOfAnyExcept((byte)'A', (byte)'B', comparer));
        Assert.Equal(6, ro.IndexOfAnyExcept((byte)'a', (byte)'b', (byte)'c'));
        Assert.Equal(6, mut.IndexOfAnyExcept((byte)'a', (byte)'b', (byte)'c'));
        Assert.Equal(6, ro.IndexOfAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer));
        Assert.Equal(6, mut.IndexOfAnyExcept((byte)'A', (byte)'B', (byte)'C', comparer));
        Assert.Equal(7, ro.IndexOfAnyExcept("abc1"u8));
        Assert.Equal(7, mut.IndexOfAnyExcept("abc1"u8));
        Assert.Equal(7, ro.IndexOfAnyExcept("ABC1"u8, comparer));
        Assert.Equal(7, mut.IndexOfAnyExcept("ABC1"u8, comparer));
        Assert.Equal(6, ro.IndexOfAnyExcept(svLetters));
        Assert.Equal(6, mut.IndexOfAnyExcept(svLetters));

        // LastIndexOfAnyExcept
        Assert.Equal(12, ro.LastIndexOfAnyExcept((byte)'A'));
        Assert.Equal(12, mut.LastIndexOfAnyExcept((byte)'A'));
        Assert.Equal(12, ro.LastIndexOfAnyExcept((byte)'a', comparer));
        Assert.Equal(12, mut.LastIndexOfAnyExcept((byte)'a', comparer));
        Assert.Equal(10, ro.LastIndexOfAnyExcept((byte)'A', (byte)'b'));
        Assert.Equal(10, mut.LastIndexOfAnyExcept((byte)'A', (byte)'b'));
        Assert.Equal(10, ro.LastIndexOfAnyExcept((byte)'a', (byte)'B', comparer));
        Assert.Equal(10, mut.LastIndexOfAnyExcept((byte)'a', (byte)'B', comparer));
        Assert.Equal(8, ro.LastIndexOfAnyExcept((byte)'A', (byte)'b', (byte)'c'));
        Assert.Equal(8, mut.LastIndexOfAnyExcept((byte)'A', (byte)'b', (byte)'c'));
        Assert.Equal(8, ro.LastIndexOfAnyExcept((byte)'a', (byte)'B', (byte)'C', comparer));
        Assert.Equal(8, mut.LastIndexOfAnyExcept((byte)'a', (byte)'B', (byte)'C', comparer));
        Assert.Equal(7, ro.LastIndexOfAnyExcept("Abc3"u8));
        Assert.Equal(7, mut.LastIndexOfAnyExcept("Abc3"u8));
        Assert.Equal(7, ro.LastIndexOfAnyExcept("abc3"u8, comparer));
        Assert.Equal(7, mut.LastIndexOfAnyExcept("abc3"u8, comparer));
        Assert.Equal(8, ro.LastIndexOfAnyExcept(svLetters));
        Assert.Equal(8, mut.LastIndexOfAnyExcept(svLetters));

        // InRange & ExceptInRange
        Assert.True(ro.ContainsAnyInRange((byte)'0', (byte)'9'));
        Assert.True(mut.ContainsAnyInRange((byte)'0', (byte)'9'));
        Assert.True(ro.ContainsAnyExceptInRange((byte)'a', (byte)'z'));
        Assert.True(mut.ContainsAnyExceptInRange((byte)'a', (byte)'z'));
        Assert.Equal(6, ro.IndexOfAnyInRange((byte)'0', (byte)'9'));
        Assert.Equal(6, mut.IndexOfAnyInRange((byte)'0', (byte)'9'));
        Assert.Equal(6, ro.IndexOfAnyExceptInRange((byte)'a', (byte)'z'));
        Assert.Equal(6, mut.IndexOfAnyExceptInRange((byte)'a', (byte)'z'));
        Assert.Equal(8, ro.LastIndexOfAnyInRange((byte)'0', (byte)'9'));
        Assert.Equal(8, mut.LastIndexOfAnyInRange((byte)'0', (byte)'9'));
        Assert.Equal(14, ro.LastIndexOfAnyExceptInRange((byte)'a', (byte)'z'));
        Assert.Equal(14, mut.LastIndexOfAnyExceptInRange((byte)'a', (byte)'z'));

#if NET11_0_OR_GREATER
        // "\u00A0ab\u2000" -> \u00A0 (0..2), 'a' (2), 'b' (3), \u2000 (4..7)
        Span<byte> wsBuf = "\u00A0ab\u2000"u8.ToArray();
        var mutWs = Utf8StringView.FromUtf8Span(wsBuf);
        ReadOnlyUtf8StringView roWs = mutWs;

        Assert.True(roWs.ContainsAnyWhiteSpace());
        Assert.True(mutWs.ContainsAnyWhiteSpace());
        Assert.Equal(0, roWs.IndexOfAnyWhiteSpace());
        Assert.Equal(0, mutWs.IndexOfAnyWhiteSpace());
        Assert.Equal(2, roWs.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(2, mutWs.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(4, roWs.LastIndexOfAnyWhiteSpace());
        Assert.Equal(4, mutWs.LastIndexOfAnyWhiteSpace());
        Assert.Equal(3, roWs.LastIndexOfAnyExceptWhiteSpace());
        Assert.Equal(3, mutWs.LastIndexOfAnyExceptWhiteSpace());
#endif
    }

    [Fact]
    public void Utf16AnyExceptRangeAndStringSearchValues_AllOverloads_WorkOnReadOnlyAndMutableViews()
    {
        var comparer = CaseInsensitiveAsciiCharComparer.Instance;
        Span<char> buf = "aabbcc123ccbbAA".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buf);
        ReadOnlyUtf16StringView ro = mut;

        var svDigits = SearchValues.Create("123");
        var svLetters = SearchValues.Create("abcABC");
        var svStrings = SearchValues.Create(["123", "xyz"], StringComparison.OrdinalIgnoreCase);
        var svMissingStrings = SearchValues.Create(["nope", "missing"], StringComparison.Ordinal);

        // SearchValues<string>
        Assert.True(ro.ContainsAny(svStrings));
        Assert.True(mut.ContainsAny(svStrings));
        Assert.False(ro.ContainsAny(svMissingStrings));
        Assert.False(mut.ContainsAny(svMissingStrings));
        Assert.Equal(6, ro.IndexOfAny(svStrings));
        Assert.Equal(6, mut.IndexOfAny(svStrings));
        Assert.Equal(-1, ro.IndexOfAny(svMissingStrings));
        Assert.Equal(-1, mut.IndexOfAny(svMissingStrings));

        // ContainsAny
        Assert.True(ro.ContainsAny('1', '9'));
        Assert.True(mut.ContainsAny('1', '9'));
        Assert.True(ro.ContainsAny('B', 'Z', comparer));
        Assert.True(mut.ContainsAny('B', 'Z', comparer));
        Assert.True(ro.ContainsAny('x', 'y', '3'));
        Assert.True(mut.ContainsAny('x', 'y', '3'));
        Assert.True(ro.ContainsAny('X', 'Y', 'C', comparer));
        Assert.True(mut.ContainsAny('X', 'Y', 'C', comparer));
        Assert.True(ro.ContainsAny("xyz2".AsSpan()));
        Assert.True(mut.ContainsAny("xyz2".AsSpan()));
        Assert.True(ro.ContainsAny("XYZC".AsSpan(), comparer));
        Assert.True(mut.ContainsAny("XYZC".AsSpan(), comparer));
        Assert.True(ro.ContainsAny(svDigits));
        Assert.True(mut.ContainsAny(svDigits));

        // ContainsAnyExcept
        Assert.True(ro.ContainsAnyExcept('a'));
        Assert.True(mut.ContainsAnyExcept('a'));
        Assert.True(ro.ContainsAnyExcept('A', comparer));
        Assert.True(mut.ContainsAnyExcept('A', comparer));
        Assert.True(ro.ContainsAnyExcept('a', 'b'));
        Assert.True(mut.ContainsAnyExcept('a', 'b'));
        Assert.True(ro.ContainsAnyExcept('A', 'B', comparer));
        Assert.True(mut.ContainsAnyExcept('A', 'B', comparer));
        Assert.True(ro.ContainsAnyExcept('a', 'b', 'c'));
        Assert.True(mut.ContainsAnyExcept('a', 'b', 'c'));
        Assert.True(ro.ContainsAnyExcept('A', 'B', 'C', comparer));
        Assert.True(mut.ContainsAnyExcept('A', 'B', 'C', comparer));
        Assert.True(ro.ContainsAnyExcept("abc1".AsSpan()));
        Assert.True(mut.ContainsAnyExcept("abc1".AsSpan()));
        Assert.False(ro.ContainsAnyExcept("ABC123".AsSpan(), comparer));
        Assert.False(mut.ContainsAnyExcept("ABC123".AsSpan(), comparer));
        Assert.True(ro.ContainsAnyExcept(svLetters));
        Assert.True(mut.ContainsAnyExcept(svLetters));

        // IndexOfAny & LastIndexOfAny
        Assert.Equal(2, ro.IndexOfAny('b', 'c'));
        Assert.Equal(2, mut.IndexOfAny('b', 'c'));
        Assert.Equal(2, ro.IndexOfAny('B', 'C', comparer));
        Assert.Equal(2, mut.IndexOfAny('B', 'C', comparer));
        Assert.Equal(4, ro.IndexOfAny('x', 'c', '3'));
        Assert.Equal(4, mut.IndexOfAny('x', 'c', '3'));
        Assert.Equal(4, ro.IndexOfAny('X', 'C', '3', comparer));
        Assert.Equal(4, mut.IndexOfAny('X', 'C', '3', comparer));
        Assert.Equal(6, ro.IndexOfAny("xyz12".AsSpan()));
        Assert.Equal(6, mut.IndexOfAny("xyz12".AsSpan()));
        Assert.Equal(4, ro.IndexOfAny("XYZC".AsSpan(), comparer));
        Assert.Equal(4, mut.IndexOfAny("XYZC".AsSpan(), comparer));
        Assert.Equal(6, ro.IndexOfAny(svDigits));
        Assert.Equal(6, mut.IndexOfAny(svDigits));

        Assert.Equal(12, ro.LastIndexOfAny('b', 'c'));
        Assert.Equal(12, mut.LastIndexOfAny('b', 'c'));
        Assert.Equal(12, ro.LastIndexOfAny('B', 'C', comparer));
        Assert.Equal(12, mut.LastIndexOfAny('B', 'C', comparer));
        Assert.Equal(10, ro.LastIndexOfAny('x', 'c', '1'));
        Assert.Equal(10, mut.LastIndexOfAny('x', 'c', '1'));
        Assert.Equal(10, ro.LastIndexOfAny('X', 'C', '1', comparer));
        Assert.Equal(10, mut.LastIndexOfAny('X', 'C', '1', comparer));
        Assert.Equal(8, ro.LastIndexOfAny("xyz23".AsSpan()));
        Assert.Equal(8, mut.LastIndexOfAny("xyz23".AsSpan()));
        Assert.Equal(10, ro.LastIndexOfAny("XYZC".AsSpan(), comparer));
        Assert.Equal(10, mut.LastIndexOfAny("XYZC".AsSpan(), comparer));
        Assert.Equal(8, ro.LastIndexOfAny(svDigits));
        Assert.Equal(8, mut.LastIndexOfAny(svDigits));

        // IndexOfAnyExcept & LastIndexOfAnyExcept
        Assert.Equal(2, ro.IndexOfAnyExcept('a'));
        Assert.Equal(2, mut.IndexOfAnyExcept('a'));
        Assert.Equal(2, ro.IndexOfAnyExcept('A', comparer));
        Assert.Equal(2, mut.IndexOfAnyExcept('A', comparer));
        Assert.Equal(4, ro.IndexOfAnyExcept('a', 'b'));
        Assert.Equal(4, mut.IndexOfAnyExcept('a', 'b'));
        Assert.Equal(4, ro.IndexOfAnyExcept('A', 'B', comparer));
        Assert.Equal(4, mut.IndexOfAnyExcept('A', 'B', comparer));
        Assert.Equal(6, ro.IndexOfAnyExcept('a', 'b', 'c'));
        Assert.Equal(6, mut.IndexOfAnyExcept('a', 'b', 'c'));
        Assert.Equal(6, ro.IndexOfAnyExcept('A', 'B', 'C', comparer));
        Assert.Equal(6, mut.IndexOfAnyExcept('A', 'B', 'C', comparer));
        Assert.Equal(7, ro.IndexOfAnyExcept("abc1".AsSpan()));
        Assert.Equal(7, mut.IndexOfAnyExcept("abc1".AsSpan()));
        Assert.Equal(7, ro.IndexOfAnyExcept("ABC1".AsSpan(), comparer));
        Assert.Equal(7, mut.IndexOfAnyExcept("ABC1".AsSpan(), comparer));
        Assert.Equal(6, ro.IndexOfAnyExcept(svLetters));
        Assert.Equal(6, mut.IndexOfAnyExcept(svLetters));

        Assert.Equal(12, ro.LastIndexOfAnyExcept('A'));
        Assert.Equal(12, mut.LastIndexOfAnyExcept('A'));
        Assert.Equal(12, ro.LastIndexOfAnyExcept('a', comparer));
        Assert.Equal(12, mut.LastIndexOfAnyExcept('a', comparer));
        Assert.Equal(10, ro.LastIndexOfAnyExcept('A', 'b'));
        Assert.Equal(10, mut.LastIndexOfAnyExcept('A', 'b'));
        Assert.Equal(10, ro.LastIndexOfAnyExcept('a', 'B', comparer));
        Assert.Equal(10, mut.LastIndexOfAnyExcept('a', 'B', comparer));
        Assert.Equal(8, ro.LastIndexOfAnyExcept('A', 'b', 'c'));
        Assert.Equal(8, mut.LastIndexOfAnyExcept('A', 'b', 'c'));
        Assert.Equal(8, ro.LastIndexOfAnyExcept('a', 'B', 'C', comparer));
        Assert.Equal(8, mut.LastIndexOfAnyExcept('a', 'B', 'C', comparer));
        Assert.Equal(7, ro.LastIndexOfAnyExcept("Abc3".AsSpan()));
        Assert.Equal(7, mut.LastIndexOfAnyExcept("Abc3".AsSpan()));
        Assert.Equal(7, ro.LastIndexOfAnyExcept("abc3".AsSpan(), comparer));
        Assert.Equal(7, mut.LastIndexOfAnyExcept("abc3".AsSpan(), comparer));
        Assert.Equal(8, ro.LastIndexOfAnyExcept(svLetters));
        Assert.Equal(8, mut.LastIndexOfAnyExcept(svLetters));

        // InRange & ExceptInRange
        Assert.True(ro.ContainsAnyInRange('0', '9'));
        Assert.True(mut.ContainsAnyInRange('0', '9'));
        Assert.True(ro.ContainsAnyExceptInRange('a', 'z'));
        Assert.True(mut.ContainsAnyExceptInRange('a', 'z'));
        Assert.Equal(6, ro.IndexOfAnyInRange('0', '9'));
        Assert.Equal(6, mut.IndexOfAnyInRange('0', '9'));
        Assert.Equal(6, ro.IndexOfAnyExceptInRange('a', 'z'));
        Assert.Equal(6, mut.IndexOfAnyExceptInRange('a', 'z'));
        Assert.Equal(8, ro.LastIndexOfAnyInRange('0', '9'));
        Assert.Equal(8, mut.LastIndexOfAnyInRange('0', '9'));
        Assert.Equal(14, ro.LastIndexOfAnyExceptInRange('a', 'z'));
        Assert.Equal(14, mut.LastIndexOfAnyExceptInRange('a', 'z'));

#if NET11_0_OR_GREATER
        Span<char> wsBuf = "\u00A0ab\u2000".ToCharArray();
        var mutWs = Utf16StringView.FromUtf16Span(wsBuf);
        ReadOnlyUtf16StringView roWs = mutWs;

        Assert.True(roWs.ContainsAnyWhiteSpace());
        Assert.True(mutWs.ContainsAnyWhiteSpace());
        Assert.Equal(0, roWs.IndexOfAnyWhiteSpace());
        Assert.Equal(0, mutWs.IndexOfAnyWhiteSpace());
        Assert.Equal(1, roWs.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(1, mutWs.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(3, roWs.LastIndexOfAnyWhiteSpace());
        Assert.Equal(3, mutWs.LastIndexOfAnyWhiteSpace());
        Assert.Equal(2, roWs.LastIndexOfAnyExceptWhiteSpace());
        Assert.Equal(2, mutWs.LastIndexOfAnyExceptWhiteSpace());
#endif
    }

    [Fact]
    public void CountSequencePrefixOverlapsBinarySearchAndMinMax_WorkOnAllFourViews()
    {
        var byteEq = CaseInsensitiveAsciiByteComparer.Instance;
        var charEq = CaseInsensitiveAsciiCharComparer.Instance;

        // UTF-8 Count, CountAny, CommonPrefixLength, SequenceEqual, SequenceCompareTo, Overlaps
        Span<byte> utf8Buf = "abABab_cd"u8.ToArray();
        var mut8 = Utf8StringView.FromUtf8Span(utf8Buf);
        ReadOnlyUtf8StringView ro8 = mut8;
        var sv8 = SearchValues.Create("ac"u8);

        Assert.Equal(2, ro8.Count((byte)'a'));
        Assert.Equal(2, mut8.Count((byte)'a'));
        Assert.Equal(3, ro8.Count((byte)'a', byteEq));
        Assert.Equal(3, mut8.Count((byte)'a', byteEq));
        Assert.Equal(2, ro8.Count("ab"u8));
        Assert.Equal(2, mut8.Count("ab"u8));
        Assert.Equal(3, ro8.Count("ab"u8, byteEq));
        Assert.Equal(3, mut8.Count("ab"u8, byteEq));

        Assert.Equal(3, ro8.CountAny(sv8));
        Assert.Equal(3, mut8.CountAny(sv8));
        Assert.Equal(3, ro8.CountAny((byte)'a', (byte)'c'));
        Assert.Equal(3, mut8.CountAny((byte)'a', (byte)'c'));
        Assert.Equal(4, ro8.CountAny("ac"u8, byteEq));
        Assert.Equal(4, mut8.CountAny("ac"u8, byteEq));

        Assert.Equal(2, ro8.CommonPrefixLength("ab__xx"u8));
        Assert.Equal(2, mut8.CommonPrefixLength("ab__xx"u8));
        Assert.Equal(6, ro8.CommonPrefixLength("ababab!zz"u8, byteEq));
        Assert.Equal(6, mut8.CommonPrefixLength("ababab!zz"u8, byteEq));

        Assert.True(ro8.SequenceEqual("abABab_cd"u8));
        Assert.True(mut8.SequenceEqual("abABab_cd"u8));
        Assert.True(ro8.SequenceEqual("ABABAB_CD"u8, byteEq));
        Assert.True(mut8.SequenceEqual("ABABAB_CD"u8, byteEq));

        Assert.Equal(0, ro8.SequenceCompareTo("abABab_cd"u8));
        Assert.Equal(0, mut8.SequenceCompareTo("abABab_cd"u8));
        Assert.True(ro8.SequenceCompareTo("abABab_ce"u8, DescendingByteComparer.Instance) > 0);
        Assert.True(mut8.SequenceCompareTo("abABab_ce"u8, DescendingByteComparer.Instance) > 0);

        Assert.True(ro8.Overlaps(utf8Buf[2..6]));
        Assert.True(mut8.Overlaps(utf8Buf[2..6]));
        Assert.False(ro8.Overlaps("disjoint"u8));
        Assert.False(mut8.Overlaps("disjoint"u8));
        Assert.True(ro8.Overlaps(utf8Buf[3..], out var off8Ro));
        Assert.Equal(3, off8Ro);
        Assert.True(mut8.Overlaps(utf8Buf[4..], out var off8Mut));
        Assert.Equal(4, off8Mut);
        Assert.False(ro8.Overlaps("disjoint"u8, out _));
        Assert.False(mut8.Overlaps("disjoint"u8, out _));

        // UTF-8 BinarySearch (IComparable<byte>, TComparable allows ref struct, and TComparer)
        Span<byte> sortedAsc8 = "abcdefgh"u8.ToArray();
        var mutAsc8 = Utf8StringView.FromUtf8Span(sortedAsc8);
        ReadOnlyUtf8StringView roAsc8 = mutAsc8;
        IComparable<byte> boxedByteTarget = (byte)'e';

        Assert.Equal(4, roAsc8.BinarySearch(boxedByteTarget));
        Assert.Equal(4, mutAsc8.BinarySearch(boxedByteTarget));
        Assert.Equal(4, roAsc8.BinarySearch(new RefByteComparable((byte)'e')));
        Assert.Equal(4, mutAsc8.BinarySearch(new RefByteComparable((byte)'e')));

        Span<byte> sortedDesc8 = "hgfedcba"u8.ToArray();
        var mutDesc8 = Utf8StringView.FromUtf8Span(sortedDesc8);
        ReadOnlyUtf8StringView roDesc8 = mutDesc8;
        Assert.Equal(5, roDesc8.BinarySearch((byte)'c', DescendingByteComparer.Instance));
        Assert.Equal(5, mutDesc8.BinarySearch((byte)'c', DescendingByteComparer.Instance));

        // UTF-16 Count, CountAny, CommonPrefixLength, SequenceEqual, SequenceCompareTo, Overlaps
        Span<char> utf16Buf = "abABab_cd".ToCharArray();
        var mut16 = Utf16StringView.FromUtf16Span(utf16Buf);
        ReadOnlyUtf16StringView ro16 = mut16;
        var sv16 = SearchValues.Create("ac");

        Assert.Equal(2, ro16.Count('a'));
        Assert.Equal(2, mut16.Count('a'));
        Assert.Equal(3, ro16.Count('a', charEq));
        Assert.Equal(3, mut16.Count('a', charEq));
        Assert.Equal(2, ro16.Count("ab".AsSpan()));
        Assert.Equal(2, mut16.Count("ab".AsSpan()));
        Assert.Equal(3, ro16.Count("ab".AsSpan(), charEq));
        Assert.Equal(3, mut16.Count("ab".AsSpan(), charEq));

        Assert.Equal(3, ro16.CountAny(sv16));
        Assert.Equal(3, mut16.CountAny(sv16));
        Assert.Equal(3, ro16.CountAny('a', 'c'));
        Assert.Equal(3, mut16.CountAny('a', 'c'));
        Assert.Equal(4, ro16.CountAny("ac".AsSpan(), charEq));
        Assert.Equal(4, mut16.CountAny("ac".AsSpan(), charEq));

        Assert.Equal(2, ro16.CommonPrefixLength("ab__xx".AsSpan()));
        Assert.Equal(2, mut16.CommonPrefixLength("ab__xx".AsSpan()));
        Assert.Equal(6, ro16.CommonPrefixLength("ababab!zz".AsSpan(), charEq));
        Assert.Equal(6, mut16.CommonPrefixLength("ababab!zz".AsSpan(), charEq));

        Assert.True(ro16.SequenceEqual("abABab_cd".AsSpan()));
        Assert.True(mut16.SequenceEqual("abABab_cd".AsSpan()));
        Assert.True(ro16.SequenceEqual("ABABAB_CD".AsSpan(), charEq));
        Assert.True(mut16.SequenceEqual("ABABAB_CD".AsSpan(), charEq));

        Assert.Equal(0, ro16.SequenceCompareTo("abABab_cd".AsSpan()));
        Assert.Equal(0, mut16.SequenceCompareTo("abABab_cd".AsSpan()));
        Assert.True(ro16.SequenceCompareTo("abABab_ce".AsSpan(), DescendingCharComparer.Instance) > 0);
        Assert.True(mut16.SequenceCompareTo("abABab_ce".AsSpan(), DescendingCharComparer.Instance) > 0);

        Assert.True(ro16.Overlaps(utf16Buf[2..6]));
        Assert.True(mut16.Overlaps(utf16Buf[2..6]));
        Assert.False(ro16.Overlaps("disjoint".AsSpan()));
        Assert.False(mut16.Overlaps("disjoint".AsSpan()));
        Assert.True(ro16.Overlaps(utf16Buf[3..], out var off16Ro));
        Assert.Equal(3, off16Ro);
        Assert.True(mut16.Overlaps(utf16Buf[4..], out var off16Mut));
        Assert.Equal(4, off16Mut);
        Assert.False(ro16.Overlaps("disjoint".AsSpan(), out _));
        Assert.False(mut16.Overlaps("disjoint".AsSpan(), out _));

        // UTF-16 BinarySearch
        Span<char> sortedAsc16 = "abcdefgh".ToCharArray();
        var mutAsc16 = Utf16StringView.FromUtf16Span(sortedAsc16);
        ReadOnlyUtf16StringView roAsc16 = mutAsc16;
        IComparable<char> boxedCharTarget = 'e';

        Assert.Equal(4, roAsc16.BinarySearch(boxedCharTarget));
        Assert.Equal(4, mutAsc16.BinarySearch(boxedCharTarget));
        Assert.Equal(4, roAsc16.BinarySearch(new RefCharComparable('e')));
        Assert.Equal(4, mutAsc16.BinarySearch(new RefCharComparable('e')));

        Span<char> sortedDesc16 = "hgfedcba".ToCharArray();
        var mutDesc16 = Utf16StringView.FromUtf16Span(sortedDesc16);
        ReadOnlyUtf16StringView roDesc16 = mutDesc16;
        Assert.Equal(5, roDesc16.BinarySearch('c', DescendingCharComparer.Instance));
        Assert.Equal(5, mutDesc16.BinarySearch('c', DescendingCharComparer.Instance));

#if NET11_0_OR_GREATER
        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf8StringView.Empty.Min());
        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf8StringView.Empty.Max());
        Assert.Equal((byte)'A', ro8.Min());
        Assert.Equal((byte)'A', mut8.Min());
        Assert.Equal((byte)'d', ro8.Max());
        Assert.Equal((byte)'d', mut8.Max());
        Assert.Equal((byte)'d', ro8.Min(DescendingByteComparer.Instance));
        Assert.Equal((byte)'d', mut8.Min(DescendingByteComparer.Instance));
        Assert.Equal((byte)'A', ro8.Max(DescendingByteComparer.Instance));
        Assert.Equal((byte)'A', mut8.Max(DescendingByteComparer.Instance));

        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf16StringView.Empty.Min());
        Assert.Throws<InvalidOperationException>(static () => _ = ReadOnlyUtf16StringView.Empty.Max());
        Assert.Equal('A', ro16.Min());
        Assert.Equal('A', mut16.Min());
        Assert.Equal('d', ro16.Max());
        Assert.Equal('d', mut16.Max());
        Assert.Equal('d', ro16.Min(DescendingCharComparer.Instance));
        Assert.Equal('d', mut16.Min(DescendingCharComparer.Instance));
        Assert.Equal('A', ro16.Max(DescendingCharComparer.Instance));
        Assert.Equal('A', mut16.Max(DescendingCharComparer.Instance));
#endif
    }

    [Fact]
    public void ReplaceReverseAndSort_AllOverloads_WorkOnReadOnlyAndMutableViews()
    {
        var byteEq = CaseInsensitiveAsciiByteComparer.Instance;
        var charEq = CaseInsensitiveAsciiCharComparer.Instance;

        // UTF-8 Replace / ReplaceAny / ReplaceAnyExcept (destination span on ReadOnly & Mutable, plus in-place on Mutable)
        Span<byte> src8 = "aAbBcC"u8.ToArray();
        var mut8 = Utf8StringView.FromUtf8Span(src8);
        ReadOnlyUtf8StringView ro8 = mut8;
        Span<byte> dst8 = stackalloc byte[6];
        var sv8 = SearchValues.Create("aB"u8);

        ro8.Replace(dst8, (byte)'a', (byte)'x');
        Assert.Equal("xAbBcC"u8, dst8);
        mut8.Replace(dst8, (byte)'b', (byte)'y');
        Assert.Equal("aAyBcC"u8, dst8);

        ro8.Replace(dst8, (byte)'a', (byte)'z', byteEq);
        Assert.Equal("zzbBcC"u8, dst8);
        mut8.Replace(dst8, (byte)'c', (byte)'w', byteEq);
        Assert.Equal("aAbBww"u8, dst8);

        ro8.ReplaceAny(dst8, sv8, (byte)'_');
        Assert.Equal("_Ab_cC"u8, dst8);
        mut8.ReplaceAny(dst8, sv8, (byte)'-');
        Assert.Equal("-Ab-cC"u8, dst8);

        ro8.ReplaceAnyExcept(dst8, sv8, (byte)'*');
        Assert.Equal("a**B**"u8, dst8);
        mut8.ReplaceAnyExcept(dst8, sv8, (byte)'#');
        Assert.Equal("a##B##"u8, dst8);

        mut8.Replace((byte)'A', (byte)'q');
        Assert.Equal("aqbBcC", mut8.ToString());
        mut8.Replace((byte)'b', (byte)'p', byteEq);
        Assert.Equal("aqppcC", mut8.ToString());
        mut8.ReplaceAny(SearchValues.Create("qp"u8), (byte)'1');
        Assert.Equal("a111cC", mut8.ToString());
        mut8.ReplaceAnyExcept(SearchValues.Create("1"u8), (byte)'0');
        Assert.Equal("011100", mut8.ToString());
        mut8.Reverse();
        Assert.Equal("001110", mut8.ToString());

        // UTF-8 Sort (all 6 overloads)
        var sortView8 = Utf8StringView.FromUtf8Span("dbca"u8.ToArray());
        sortView8.Sort();
        Assert.Equal("abcd", sortView8.ToString());
        sortView8.Sort(DescendingByteComparer.Instance);
        Assert.Equal("dcba", sortView8.ToString());
        sortView8.Sort(static (a, b) => a.CompareTo(b));
        Assert.Equal("abcd", sortView8.ToString());

        var kvView8 = Utf8StringView.FromUtf8Span("cba"u8.ToArray());
        Span<int> values8 = [30, 20, 10];
        kvView8.Sort(values8);
        Assert.Equal("abc", kvView8.ToString());
        Assert.Equal([10, 20, 30], values8.ToArray());

        kvView8.Sort(values8, DescendingByteComparer.Instance);
        Assert.Equal("cba", kvView8.ToString());
        Assert.Equal([30, 20, 10], values8.ToArray());

        kvView8.Sort(values8, static (a, b) => a.CompareTo(b));
        Assert.Equal("abc", kvView8.ToString());
        Assert.Equal([10, 20, 30], values8.ToArray());

        // UTF-16 Replace / ReplaceAny / ReplaceAnyExcept (destination span on ReadOnly & Mutable, plus in-place on Mutable)
        Span<char> src16 = "aAbBcC".ToCharArray();
        var mut16 = Utf16StringView.FromUtf16Span(src16);
        ReadOnlyUtf16StringView ro16 = mut16;
        Span<char> dst16 = stackalloc char[6];
        var sv16 = SearchValues.Create("aB");

        ro16.Replace(dst16, 'a', 'x');
        Assert.Equal("xAbBcC", dst16.ToString());
        mut16.Replace(dst16, 'b', 'y');
        Assert.Equal("aAyBcC", dst16.ToString());

        ro16.Replace(dst16, 'a', 'z', charEq);
        Assert.Equal("zzbBcC", dst16.ToString());
        mut16.Replace(dst16, 'c', 'w', charEq);
        Assert.Equal("aAbBww", dst16.ToString());

        ro16.ReplaceAny(dst16, sv16, '_');
        Assert.Equal("_Ab_cC", dst16.ToString());
        mut16.ReplaceAny(dst16, sv16, '-');
        Assert.Equal("-Ab-cC", dst16.ToString());

        ro16.ReplaceAnyExcept(dst16, sv16, '*');
        Assert.Equal("a**B**", dst16.ToString());
        mut16.ReplaceAnyExcept(dst16, sv16, '#');
        Assert.Equal("a##B##", dst16.ToString());

        mut16.Replace('A', 'q');
        Assert.Equal("aqbBcC", mut16.ToString());
        mut16.Replace('b', 'p', charEq);
        Assert.Equal("aqppcC", mut16.ToString());
        mut16.ReplaceAny(SearchValues.Create("qp"), '1');
        Assert.Equal("a111cC", mut16.ToString());
        mut16.ReplaceAnyExcept(SearchValues.Create("1"), '0');
        Assert.Equal("011100", mut16.ToString());
        mut16.Reverse();
        Assert.Equal("001110", mut16.ToString());

        // UTF-16 Sort (all 6 overloads)
        var sortView16 = Utf16StringView.FromUtf16Span("dbca".ToCharArray());
        sortView16.Sort();
        Assert.Equal("abcd", sortView16.ToString());
        sortView16.Sort(DescendingCharComparer.Instance);
        Assert.Equal("dcba", sortView16.ToString());
        sortView16.Sort(static (a, b) => a.CompareTo(b));
        Assert.Equal("abcd", sortView16.ToString());

        var kvView16 = Utf16StringView.FromUtf16Span("cba".ToCharArray());
        Span<int> values16 = [300, 200, 100];
        kvView16.Sort(values16);
        Assert.Equal("abc", kvView16.ToString());
        Assert.Equal([100, 200, 300], values16.ToArray());

        kvView16.Sort(values16, DescendingCharComparer.Instance);
        Assert.Equal("cba", kvView16.ToString());
        Assert.Equal([300, 200, 100], values16.ToArray());

        kvView16.Sort(values16, static (a, b) => a.CompareTo(b));
        Assert.Equal("abc", kvView16.ToString());
        Assert.Equal([100, 200, 300], values16.ToArray());
    }

    [Fact]
    public void SplitAndSplitAny_EnumeratorsAndRanges_WorkOnAllFourViews()
    {
        // UTF-8 Split & SplitAny enumerators on ReadOnly & Mutable views
        Span<byte> utf8CsvBuf = " one , , two ; three "u8.ToArray();
        var mutCsv8 = Utf8StringView.FromUtf8Span(utf8CsvBuf);
        ReadOnlyUtf8StringView roCsv8 = mutCsv8;

        var enumSingle8 = new List<string>();
        foreach (var r in mutCsv8.Split((byte)','))
        {
            enumSingle8.Add(mutCsv8[r].ToString());
        }

        Assert.Equal([" one ", " ", " two ; three "], enumSingle8);

        Span<byte> utf8SeqBuf = "a::b::::c"u8.ToArray();
        var mutSeq8 = Utf8StringView.FromUtf8Span(utf8SeqBuf);
        ReadOnlyUtf8StringView roSeq8 = mutSeq8;
        var enumSeqRo8 = new List<string>();
        var enumSeqMut8 = new List<string>();
        foreach (var r in roSeq8.Split("::"u8))
        {
            enumSeqRo8.Add(roSeq8[r].ToString());
        }

        foreach (var r in mutSeq8.Split("::"u8))
        {
            enumSeqMut8.Add(mutSeq8[r].ToString());
        }

        Assert.Equal(["a", "b", "", "c"], enumSeqRo8);
        Assert.Equal(enumSeqRo8, enumSeqMut8);

        var svSep8 = SearchValues.Create(",;"u8);
        var enumAnySpan8 = new List<string>();
        var enumAnySv8 = new List<string>();
        foreach (var r in roCsv8.SplitAny((byte)',', (byte)';'))
        {
            enumAnySpan8.Add(roCsv8[r].ToString());
        }

        foreach (var r in mutCsv8.SplitAny(svSep8))
        {
            enumAnySv8.Add(mutCsv8[r].ToString());
        }

        Assert.Equal([" one ", " ", " two ", " three "], enumAnySpan8);
        Assert.Equal(enumAnySpan8, enumAnySv8);

        // UTF-8 Split & SplitAny into Span<Range>
        Span<Range> ranges = stackalloc Range[8];
        Assert.Equal(0, roCsv8.Split(Span<Range>.Empty, (byte)','));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span("a,b"u8).Split(new Range[4], (byte)',', (StringSplitOptions)128));

        var n = mutCsv8.Split(ranges, (byte)',', StringSplitOptions.None);
        Assert.Equal(3, n);
        Assert.Equal(" one ", mutCsv8[ranges[0]].ToString());

        n = mutCsv8.Split(ranges, (byte)',', StringSplitOptions.TrimEntries);
        Assert.Equal(3, n);
        Assert.Equal("one", mutCsv8[ranges[0]].ToString());
        Assert.True(mutCsv8[ranges[1]].IsEmpty);

        n = mutCsv8.Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(2, n);
        Assert.Equal("one", mutCsv8[ranges[0]].ToString());
        Assert.Equal("two ; three", mutCsv8[ranges[1]].ToString());

        // Span separator: empty (SplitMode.None), 1-byte (SplitMode.SingleByte), multi-byte (SplitMode.Sequence)
        Assert.Equal(1, roCsv8.Split(ranges, ReadOnlySpan<byte>.Empty, StringSplitOptions.TrimEntries));
        Assert.Equal("one , , two ; three", roCsv8[ranges[0]].ToString());
        Assert.Equal(3, mutCsv8.Split(ranges, ","u8, StringSplitOptions.None));
        Assert.Equal(3, mutSeq8.Split(ranges, "::"u8, StringSplitOptions.RemoveEmptyEntries));

        // SplitAny into Span<Range>: empty (Unicode WhiteSpace: ASCII, \u00A0, \u2000), 1-byte, multi-byte
        Span<byte> utf8WsSplit = "alpha \u00A0beta\u2000 gamma"u8.ToArray();
        var mutWsSplit8 = Utf8StringView.FromUtf8Span(utf8WsSplit);
        n = mutWsSplit8.SplitAny(ranges, ReadOnlySpan<byte>.Empty, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(3, n);
        Assert.Equal("alpha", mutWsSplit8[ranges[0]].ToString());
        Assert.Equal("beta", mutWsSplit8[ranges[1]].ToString());
        Assert.Equal("gamma", mutWsSplit8[ranges[2]].ToString());

        Assert.Equal(3, roCsv8.SplitAny(ranges, ","u8, StringSplitOptions.TrimEntries));
        n = mutCsv8.SplitAny(ranges, ",;"u8, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(3, n);
        Assert.Equal("three", mutCsv8[ranges[2]].ToString());

        // UTF-16 Split & SplitAny enumerators and Span<Range> (including ReadOnlySpan<string>)
        Span<char> utf16CsvBuf = " one , , two ; three ".ToCharArray();
        var mutCsv16 = Utf16StringView.FromUtf16Span(utf16CsvBuf);
        ReadOnlyUtf16StringView roCsv16 = mutCsv16;

        var enumSingle16 = new List<string>();
        foreach (var r in mutCsv16.Split(','))
        {
            enumSingle16.Add(mutCsv16[r].ToString());
        }

        Assert.Equal([" one ", " ", " two ; three "], enumSingle16);

        Span<char> utf16SeqBuf = "a::b::::c".ToCharArray();
        var mutSeq16 = Utf16StringView.FromUtf16Span(utf16SeqBuf);
        ReadOnlyUtf16StringView roSeq16 = mutSeq16;
        var enumSeqRo16 = new List<string>();
        var enumSeqMut16 = new List<string>();
        foreach (var r in roSeq16.Split("::".AsSpan()))
        {
            enumSeqRo16.Add(roSeq16[r].ToString());
        }

        foreach (var r in mutSeq16.Split("::".AsSpan()))
        {
            enumSeqMut16.Add(mutSeq16[r].ToString());
        }

        Assert.Equal(["a", "b", "", "c"], enumSeqRo16);
        Assert.Equal(enumSeqRo16, enumSeqMut16);

        var svSep16 = SearchValues.Create(",;");
        var enumAnySpan16 = new List<string>();
        var enumAnySv16 = new List<string>();
        foreach (var r in roCsv16.SplitAny(',', ';'))
        {
            enumAnySpan16.Add(roCsv16[r].ToString());
        }

        foreach (var r in mutCsv16.SplitAny(svSep16))
        {
            enumAnySv16.Add(mutCsv16[r].ToString());
        }

        Assert.Equal([" one ", " ", " two ", " three "], enumAnySpan16);
        Assert.Equal(enumAnySpan16, enumAnySv16);

        Assert.Equal(3, roCsv16.Split(ranges, ',', StringSplitOptions.None));
        Assert.Equal(2, mutCsv16.Split(ranges, ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
        Assert.Equal(4, roSeq16.Split(ranges, "::".AsSpan(), StringSplitOptions.None));
        Assert.Equal(3, mutSeq16.Split(ranges, "::".AsSpan(), StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(4, roCsv16.SplitAny(ranges, ",;".AsSpan(), StringSplitOptions.TrimEntries));
        Assert.Equal(3, mutCsv16.SplitAny(ranges, ",;".AsSpan(), StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        Span<char> multiStrBuf = " alpha ::  || beta || gamma :: ".ToCharArray();
        var mutMultiStr16 = Utf16StringView.FromUtf16Span(multiStrBuf);
        ReadOnlyUtf16StringView roMultiStr16 = mutMultiStr16;
        ReadOnlySpan<string> stringSeparators = ["::", "||"];

        Assert.Equal(5, roMultiStr16.SplitAny(ranges, stringSeparators, StringSplitOptions.None));
        Assert.Equal(5, roMultiStr16.SplitAny(ranges, stringSeparators, StringSplitOptions.TrimEntries));
        n = mutMultiStr16.SplitAny(ranges, stringSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Assert.Equal(3, n);
        Assert.Equal("alpha", mutMultiStr16[ranges[0]].ToString());
        Assert.Equal("beta", mutMultiStr16[ranges[1]].ToString());
        Assert.Equal("gamma", mutMultiStr16[ranges[2]].ToString());
    }

    [Fact]
    public void MiscExtensions_WhiteSpaceImmutableArrayNormalizationAndTryWrite_WorkCorrectly()
    {
        // IsWhiteSpace & ToImmutableArray & EnumerateLines across all 4 views
        Span<byte> ws8 = " \t\u00A0\u2000 "u8.ToArray();
        Span<byte> nonWs8 = " \u00A0x "u8.ToArray();
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span(ws8).IsWhiteSpace());
        Assert.True(Utf8StringView.FromUtf8Span(ws8).IsWhiteSpace());
        Assert.False(ReadOnlyUtf8StringView.FromUtf8Span(nonWs8).IsWhiteSpace());
        Assert.False(Utf8StringView.FromUtf8Span(nonWs8).IsWhiteSpace());

        Span<char> ws16 = " \t\u00A0\u2000 ".ToCharArray();
        Span<char> nonWs16 = " \u00A0x ".ToCharArray();
        Assert.True(ReadOnlyUtf16StringView.FromUtf16Span(ws16).IsWhiteSpace());
        Assert.True(Utf16StringView.FromUtf16Span(ws16).IsWhiteSpace());
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(nonWs16).IsWhiteSpace());
        Assert.False(Utf16StringView.FromUtf16Span(nonWs16).IsWhiteSpace());

        Span<byte> immSrc8 = "abc"u8.ToArray();
        ImmutableArray<byte> immRo8 = ReadOnlyUtf8StringView.FromUtf8Span(immSrc8).ToImmutableArray();
        ImmutableArray<byte> immMut8 = Utf8StringView.FromUtf8Span(immSrc8).ToImmutableArray();
        Assert.Equal("abc"u8.ToArray(), immRo8.AsSpan().ToArray());
        Assert.Equal("abc"u8.ToArray(), immMut8.AsSpan().ToArray());

        Span<char> immSrc16 = "abc".ToCharArray();
        ImmutableArray<char> immRo16 = ReadOnlyUtf16StringView.FromUtf16Span(immSrc16).ToImmutableArray();
        ImmutableArray<char> immMut16 = Utf16StringView.FromUtf16Span(immSrc16).ToImmutableArray();
        Assert.Equal("abc", new string(immRo16.AsSpan()));
        Assert.Equal("abc", new string(immMut16.AsSpan()));

        Span<char> lines16Buf = "l1\r\nl2\nl3".ToCharArray();
        var mutLines16 = Utf16StringView.FromUtf16Span(lines16Buf);
        ReadOnlyUtf16StringView roLines16 = mutLines16;
        var collectedRo16 = new List<string>();
        var collectedMut16 = new List<string>();
        foreach (var line in roLines16.EnumerateLines())
        {
            collectedRo16.Add(line.ToString());
        }

        foreach (var line in mutLines16.EnumerateLines())
        {
            collectedMut16.Add(line.ToString());
        }

        Assert.Equal(["l1", "l2", "l3"], collectedRo16);
        Assert.Equal(collectedRo16, collectedMut16);

        // UTF-16 Normalization (FormC and FormD) on ReadOnlyUtf16StringView and Utf16StringView
        Span<char> decomposedBuf = "A\u0308O\u0308U\u0308".ToCharArray();
        var mutDecomposed = Utf16StringView.FromUtf16Span(decomposedBuf);
        ReadOnlyUtf16StringView roDecomposed = mutDecomposed;

        Assert.False(roDecomposed.IsNormalized());
        Assert.False(mutDecomposed.IsNormalized(NormalizationForm.FormC));
        Assert.True(roDecomposed.IsNormalized(NormalizationForm.FormD));
        Assert.True(mutDecomposed.IsNormalized(NormalizationForm.FormD));

        var lenCFromRo = roDecomposed.GetNormalizedLength();
        var lenCFromMut = mutDecomposed.GetNormalizedLength(NormalizationForm.FormC);
        Assert.True(lenCFromRo >= 3);
        Assert.Equal(lenCFromRo, lenCFromMut);

        Span<char> normDst = stackalloc char[16];
        Assert.True(roDecomposed.TryNormalize(normDst, out var normWritten));
        Assert.Equal("ÄÖÜ", normDst[..normWritten].ToString());
        Assert.True(mutDecomposed.TryNormalize(normDst, out normWritten, NormalizationForm.FormC));
        Assert.Equal("ÄÖÜ", normDst[..normWritten].ToString());
        Assert.False(roDecomposed.TryNormalize(normDst[..1], out _));

        Span<char> precomposedBuf = "ÄÖÜ".ToCharArray();
        var mutPrecomposed = Utf16StringView.FromUtf16Span(precomposedBuf);
        Assert.True(mutPrecomposed.IsNormalized());
        Assert.True(mutPrecomposed.GetNormalizedLength(NormalizationForm.FormD) >= 6);
        Assert.True(mutPrecomposed.TryNormalize(normDst, out normWritten, NormalizationForm.FormD));
        Assert.Equal("A\u0308O\u0308U\u0308", normDst[..normWritten].ToString());

        // UTF-8 TryWrite
        Span<byte> writeBuf8 = stackalloc byte[32];
        var dest8 = Utf8StringView.FromUtf8Span(writeBuf8);
        Assert.True(dest8.TryWrite($"N={123}", out var bw));
        Assert.Equal("N=123", dest8[..bw].ToString());
        Assert.True(dest8.TryWrite(CultureInfo.InvariantCulture, $"D={2.5:F1}", out bw));
        Assert.Equal("D=2.5", dest8[..bw].ToString());

        var tinyDest8 = Utf8StringView.FromUtf8Span(writeBuf8[..2]);
        Assert.False(tinyDest8.TryWrite($"TooLong={12345}", out _));
        Assert.False(tinyDest8.TryWrite(CultureInfo.InvariantCulture, $"TooLong={12345}", out _));

        // UTF-16 TryWrite (interpolated, provider + interpolated, CompositeFormat 1 arg, 2 args, 3 args, object?[], ReadOnlySpan<object?>)
        Span<char> writeBuf16 = stackalloc char[64];
        var dest16 = Utf16StringView.FromUtf16Span(writeBuf16);
        var tinyDest16 = Utf16StringView.FromUtf16Span(writeBuf16[..2]);

        Assert.True(dest16.TryWrite($"A={7}", out var cw));
        Assert.Equal("A=7", dest16[..cw].ToString());
        Assert.False(tinyDest16.TryWrite($"TooLong={12345}", out _));

        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, $"B={4.25:F2}", out cw));
        Assert.Equal("B=4.25", dest16[..cw].ToString());
        Assert.False(tinyDest16.TryWrite(CultureInfo.InvariantCulture, $"TooLong={12345}", out _));

        var fmt1 = CompositeFormat.Parse("One:{0}");
        var fmt2 = CompositeFormat.Parse("Two:{0}-{1}");
        var fmt3 = CompositeFormat.Parse("Three:{0}-{1}-{2}");
        var fmt4 = CompositeFormat.Parse("Four:{0}-{1}-{2}-{3}");

        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt1, out cw, 42));
        Assert.Equal("One:42", dest16[..cw].ToString());
        Assert.False(tinyDest16.TryWrite(CultureInfo.InvariantCulture, fmt1, out _, 42));

        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt2, out cw, 10, "ok"));
        Assert.Equal("Two:10-ok", dest16[..cw].ToString());

        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt3, out cw, 1, 2.5, "end"));
        Assert.Equal("Three:1-2.5-end", dest16[..cw].ToString());

        object?[] objArray = [1, "two", 3, "four"];
        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt4, out cw, args: objArray));
        Assert.Equal("Four:1-two-3-four", dest16[..cw].ToString());

        ReadOnlySpan<object?> objSpan = objArray;
        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt4, out cw, objSpan));
        Assert.Equal("Four:1-two-3-four", dest16[..cw].ToString());

        Assert.True(dest16.TryWrite(CultureInfo.InvariantCulture, fmt4, out cw, 9, 8, 7, 6));
        Assert.Equal("Four:9-8-7-6", dest16[..cw].ToString());
        Assert.False(tinyDest16.TryWrite(CultureInfo.InvariantCulture, fmt4, out _, objSpan));
    }

    [Fact]
    public void ViewMembers_CopyToTryCopyToEnumeratorsAndNullTerminatedHelpers_WorkOnAllFourViews()
    {
        // CopyTo and TryCopyTo (Span and implicit StringView -> Span, success & destination-too-small)
        byte[] srcBytes = "hello"u8.ToArray();
        var mutSrc8 = Utf8StringView.FromUtf8Span(srcBytes);
        ReadOnlyUtf8StringView roSrc8 = mutSrc8;

        Span<byte> dstBytesA = stackalloc byte[6];
        Span<byte> dstBytesB = stackalloc byte[5];
        Span<byte> smallBytes = stackalloc byte[3];

        mutSrc8.CopyTo(Utf8StringView.FromUtf8Span(dstBytesA));
        Assert.Equal("hello"u8, dstBytesA[..5]);
        roSrc8.CopyTo(Utf8StringView.FromUtf8Span(dstBytesB));
        Assert.Equal("hello"u8, dstBytesB);

        dstBytesA.Clear();
        dstBytesB.Clear();
        Assert.True(mutSrc8.TryCopyTo(Utf8StringView.FromUtf8Span(dstBytesA)));
        Assert.Equal("hello"u8, dstBytesA[..5]);
        Assert.True(roSrc8.TryCopyTo(Utf8StringView.FromUtf8Span(dstBytesB)));
        Assert.Equal("hello"u8, dstBytesB);
        Assert.False(mutSrc8.TryCopyTo(Utf8StringView.FromUtf8Span(smallBytes)));
        Assert.False(roSrc8.TryCopyTo(Utf8StringView.FromUtf8Span(smallBytes)));
        Assert.False(mutSrc8.TryCopyTo(smallBytes));
        Assert.False(roSrc8.TryCopyTo(smallBytes));
        Assert.Throws<ArgumentException>(() => Utf8StringView.FromUtf8Span(srcBytes).CopyTo(Utf8StringView.FromUtf8Span(new byte[2])));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span(srcBytes).CopyTo(Utf8StringView.FromUtf8Span(new byte[2])));

        char[] srcChars = "hello".ToCharArray();
        var mutSrc16 = Utf16StringView.FromUtf16Span(srcChars);
        ReadOnlyUtf16StringView roSrc16 = mutSrc16;

        Span<char> dstCharsA = stackalloc char[6];
        Span<char> dstCharsB = stackalloc char[5];
        Span<char> smallChars = stackalloc char[3];

        mutSrc16.CopyTo(Utf16StringView.FromUtf16Span(dstCharsA));
        Assert.Equal("hello", dstCharsA[..5].ToString());
        roSrc16.CopyTo(Utf16StringView.FromUtf16Span(dstCharsB));
        Assert.Equal("hello", dstCharsB.ToString());

        dstCharsA.Clear();
        dstCharsB.Clear();
        Assert.True(mutSrc16.TryCopyTo(Utf16StringView.FromUtf16Span(dstCharsA)));
        Assert.Equal("hello", dstCharsA[..5].ToString());
        Assert.True(roSrc16.TryCopyTo(Utf16StringView.FromUtf16Span(dstCharsB)));
        Assert.Equal("hello", dstCharsB.ToString());
        Assert.False(mutSrc16.TryCopyTo(Utf16StringView.FromUtf16Span(smallChars)));
        Assert.False(roSrc16.TryCopyTo(Utf16StringView.FromUtf16Span(smallChars)));
        Assert.False(mutSrc16.TryCopyTo(smallChars));
        Assert.False(roSrc16.TryCopyTo(smallChars));
        Assert.Throws<ArgumentException>(() => Utf16StringView.FromUtf16Span(srcChars).CopyTo(Utf16StringView.FromUtf16Span(new char[2])));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf16StringView.FromUtf16Span(srcChars).CopyTo(Utf16StringView.FromUtf16Span(new char[2])));

        // EnumerateChars, EnumerateRunes, GetEnumerator, and ToUtf8String across all 4 views
        const string sample = "AПривет€😀🚀";
        var expectedChars = sample.ToCharArray();
        var expectedRunes = sample.EnumerateRunes().ToArray();

        Span<byte> sampleUtf8 = Encoding.UTF8.GetBytes(sample);
        var mutSample8 = Utf8StringView.FromUtf8Span(sampleUtf8);
        ReadOnlyUtf8StringView roSample8 = mutSample8;

        Span<char> sampleUtf16 = sample.ToCharArray();
        var mutSample16 = Utf16StringView.FromUtf16Span(sampleUtf16);
        ReadOnlyUtf16StringView roSample16 = mutSample16;

        Assert.Equal(sample, mutSample8.ToUtf8String().ToString());
        Assert.Equal(sample, roSample8.ToUtf8String().ToString());
        Assert.Equal(sample, mutSample16.ToUtf8String().ToString());
        Assert.Equal(sample, roSample16.ToUtf8String().ToString());

        var charsMut8 = new List<char>();
        foreach (var c in mutSample8.EnumerateChars())
        {
            charsMut8.Add(c);
        }

        var charsRo8 = new List<char>();
        foreach (var c in roSample8.EnumerateChars())
        {
            charsRo8.Add(c);
        }

        var charsMut16 = new List<char>();
        foreach (var c in mutSample16.EnumerateChars())
        {
            charsMut16.Add(c);
        }

        var charsRo16 = new List<char>();
        foreach (var c in roSample16.EnumerateChars())
        {
            charsRo16.Add(c);
        }

        Assert.Equal(expectedChars, charsMut8);
        Assert.Equal(expectedChars, charsRo8);
        Assert.Equal(expectedChars, charsMut16);
        Assert.Equal(expectedChars, charsRo16);

        var runesMut8 = new List<Rune>();
        foreach (var r in mutSample8.EnumerateRunes())
        {
            runesMut8.Add(r);
        }

        var runesRo8 = new List<Rune>();
        foreach (var r in roSample8.EnumerateRunes())
        {
            runesRo8.Add(r);
        }

        var runesForEachRo8 = new List<Rune>();
        foreach (var r in roSample8)
        {
            runesForEachRo8.Add(r);
        }

        var runesMut16 = new List<Rune>();
        foreach (var r in mutSample16.EnumerateRunes())
        {
            runesMut16.Add(r);
        }

        var runesRo16 = new List<Rune>();
        foreach (var r in roSample16.EnumerateRunes())
        {
            runesRo16.Add(r);
        }

        Assert.Equal(expectedRunes, runesMut8);
        Assert.Equal(expectedRunes, runesRo8);
        Assert.Equal(expectedRunes, runesForEachRo8);
        Assert.Equal(expectedRunes, runesMut16);
        Assert.Equal(expectedRunes, runesRo16);

        Assert.False(Utf8StringView.Empty.EnumerateChars().MoveNext());
        Assert.False(ReadOnlyUtf16StringView.Empty.EnumerateChars().MoveNext());

        // GetNullTerminatedLength & GetNullTerminatedHashCode (via Native*CString.Pointer, fixed pointers, and Null)
        using var native8 = NativeUtf8CString.FromString(sample);
        using var native16 = NativeUtf16CString.FromString(sample);

        Assert.Equal(0, Utf8StringView.GetNullTerminatedLength(ReadOnlyPtr<byte>.Null));
        Assert.Equal(0, ReadOnlyUtf8StringView.GetNullTerminatedLength(ReadOnlyPtr<byte>.Null));
        Assert.Equal(0, Utf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr<byte>.Null));
        Assert.Equal(0, ReadOnlyUtf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr<byte>.Null));

        Assert.Equal(sampleUtf8.Length, Utf8StringView.GetNullTerminatedLength(native8.Pointer));
        Assert.Equal(sampleUtf8.Length, ReadOnlyUtf8StringView.GetNullTerminatedLength(native8.Pointer));
        Assert.Equal(sampleUtf8.Length, Utf8StringView.GetNullTerminatedLength(sampleUtf8));
        Assert.Equal(3, ReadOnlyUtf8StringView.GetNullTerminatedLength("abc\0xyz"u8));

        var expectedHash8 = Utf8StringView.GetHashCode(sampleUtf8);
        Assert.Equal(expectedHash8, ReadOnlyUtf8StringView.GetHashCode(sampleUtf8));
        Assert.Equal(expectedHash8, Utf8StringView.GetNullTerminatedHashCode(native8.Pointer));
        Assert.Equal(expectedHash8, ReadOnlyUtf8StringView.GetNullTerminatedHashCode(native8.Pointer));

        byte[] pinnedUtf8 = "fixed_utf8\0ignored"u8.ToArray();
        fixed (byte* p8 = pinnedUtf8)
        {
            ReadOnlyPtr<byte> roPtr8 = p8;
            Assert.Equal(10, Utf8StringView.GetNullTerminatedLength(roPtr8));
            Assert.Equal(Utf8StringView.GetHashCode("fixed_utf8"u8), Utf8StringView.GetNullTerminatedHashCode(roPtr8));
        }

        Assert.Equal(0, Utf16StringView.GetNullTerminatedLength(ReadOnlyPtr<char>.Null));
        Assert.Equal(0, ReadOnlyUtf16StringView.GetNullTerminatedLength(ReadOnlyPtr<char>.Null));
        Assert.Equal(0, Utf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr<char>.Null));
        Assert.Equal(0, ReadOnlyUtf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr<char>.Null));

        Assert.Equal(sampleUtf16.Length, Utf16StringView.GetNullTerminatedLength(native16.Pointer));
        Assert.Equal(sampleUtf16.Length, ReadOnlyUtf16StringView.GetNullTerminatedLength(native16.Pointer));
        Assert.Equal(sampleUtf16.Length, Utf16StringView.GetNullTerminatedLength(sampleUtf16));
        Assert.Equal(3, ReadOnlyUtf16StringView.GetNullTerminatedLength("abc\0xyz".AsSpan()));

        var expectedHash16 = Utf16StringView.GetHashCode(sampleUtf16);
        Assert.Equal(expectedHash16, ReadOnlyUtf16StringView.GetHashCode(sampleUtf16));
        Assert.Equal(expectedHash16, Utf16StringView.GetNullTerminatedHashCode(native16.Pointer));
        Assert.Equal(expectedHash16, ReadOnlyUtf16StringView.GetNullTerminatedHashCode(native16.Pointer));

        char[] pinnedUtf16 = "fixed_utf16\0ignored".ToCharArray();
        fixed (char* p16 = pinnedUtf16)
        {
            ReadOnlyPtr<char> roPtr16 = p16;
            Assert.Equal(11, Utf16StringView.GetNullTerminatedLength(roPtr16));
            Assert.Equal(Utf16StringView.GetHashCode("fixed_utf16".AsSpan()), Utf16StringView.GetNullTerminatedHashCode(roPtr16));
        }
    }

    [Fact]
    public void ViewOperators_EqualityInequalityAndRelational_WorkAcrossViewsSpansStringsAndUtf8Strings()
    {
        // UTF-8 views, Span<byte>, ReadOnlySpan<byte>, Utf8String
        Span<byte> alpha8A = "alpha"u8.ToArray();
        Span<byte> alpha8B = "alpha"u8.ToArray();
        Span<byte> beta8 = "beta"u8.ToArray();

        var mutAlpha8A = Utf8StringView.FromUtf8Span(alpha8A);
        var mutAlpha8B = Utf8StringView.FromUtf8Span(alpha8B);
        var mutBeta8 = Utf8StringView.FromUtf8Span(beta8);

        ReadOnlyUtf8StringView roAlpha8A = mutAlpha8A;
        ReadOnlyUtf8StringView roAlpha8B = alpha8B;
        ReadOnlyUtf8StringView roBeta8 = "beta"u8;

        var u8StrAlpha = Utf8String.FromString("alpha");
        var u8StrBeta = Utf8String.FromString("beta");

        Assert.True(mutAlpha8A == mutAlpha8B);
        Assert.False(mutAlpha8A != mutAlpha8B);
        Assert.True(mutAlpha8A != mutBeta8);
        Assert.False(mutAlpha8A == mutBeta8);

        Assert.True(mutAlpha8A == roAlpha8B);
        Assert.False(mutAlpha8A != roAlpha8B);
        Assert.True(roAlpha8B == mutAlpha8A);
        Assert.False(roAlpha8B != mutAlpha8A);
        Assert.True(mutAlpha8A != roBeta8);
        Assert.True(roBeta8 != mutAlpha8A);

        Assert.True(mutAlpha8A == alpha8B);
        Assert.False(mutAlpha8A != alpha8B);
        Assert.True(alpha8B == mutAlpha8A);
        Assert.False(alpha8B != mutAlpha8A);
        Assert.True(mutAlpha8A != beta8);
        Assert.True(beta8 != mutAlpha8A);

        Assert.True(mutAlpha8A == "alpha"u8);
        Assert.False(mutAlpha8A != "alpha"u8);
        Assert.True("alpha"u8 == mutAlpha8A);
        Assert.False("alpha"u8 != mutAlpha8A);
        Assert.True(mutAlpha8A != "beta"u8);
        Assert.True("beta"u8 != mutAlpha8A);

        Assert.True(mutAlpha8A == u8StrAlpha);
        Assert.False(mutAlpha8A != u8StrAlpha);
        Assert.True(u8StrAlpha == mutAlpha8A);
        Assert.False(u8StrAlpha != mutAlpha8A);
        Assert.True(mutAlpha8A != u8StrBeta);
        Assert.True(u8StrBeta != mutAlpha8A);

        Assert.True(roAlpha8A == roAlpha8B);
        Assert.False(roAlpha8A != roAlpha8B);
        Assert.True(roAlpha8A != roBeta8);
        Assert.True(roAlpha8A == "alpha"u8);
        Assert.False(roAlpha8A != "alpha"u8);
        Assert.True("alpha"u8 == roAlpha8A);
        Assert.False("alpha"u8 != roAlpha8A);
        Assert.True("beta"u8 != roAlpha8A);
        Assert.True(roAlpha8A == u8StrAlpha);
        Assert.False(roAlpha8A != u8StrAlpha);
        Assert.True(u8StrAlpha == roAlpha8A);
        Assert.False(u8StrAlpha != roAlpha8A);
        Assert.True(roAlpha8A != u8StrBeta);
        Assert.True(u8StrBeta != roAlpha8A);

        // UTF-8 relational (<, <=, >, >=)
        Assert.True(mutAlpha8A < mutBeta8);
        Assert.False(mutBeta8 < mutAlpha8A);
        Assert.True(mutAlpha8A <= mutBeta8);
        Assert.True(mutAlpha8A <= mutAlpha8B);
        Assert.False(mutBeta8 <= mutAlpha8A);
        Assert.True(mutBeta8 > mutAlpha8A);
        Assert.False(mutAlpha8A > mutBeta8);
        Assert.True(mutBeta8 >= mutAlpha8A);
        Assert.True(mutAlpha8A >= mutAlpha8B);
        Assert.False(mutAlpha8A >= mutBeta8);

        Assert.True(mutAlpha8A < beta8);
        Assert.True(alpha8A < mutBeta8);
        Assert.True(mutAlpha8A < roBeta8);
        Assert.True(roAlpha8A < mutBeta8);

        Assert.True(roAlpha8A < roBeta8);
        Assert.False(roBeta8 < roAlpha8A);
        Assert.True(roAlpha8A <= roBeta8);
        Assert.True(roAlpha8A <= roAlpha8B);
        Assert.False(roBeta8 <= roAlpha8A);
        Assert.True(roBeta8 > roAlpha8A);
        Assert.False(roAlpha8A > roBeta8);
        Assert.True(roBeta8 >= roAlpha8A);
        Assert.True(roAlpha8A >= roAlpha8B);
        Assert.False(roAlpha8A >= roBeta8);

        Assert.True(roAlpha8A < "beta"u8);
        Assert.True("alpha"u8 < roBeta8);
        Assert.True(roAlpha8A < u8StrBeta);
        Assert.True(u8StrAlpha < roBeta8);

        // UTF-16 views, Span<char>, ReadOnlySpan<char>, string
        Span<char> alpha16A = "alpha".ToCharArray();
        Span<char> alpha16B = "alpha".ToCharArray();
        Span<char> beta16 = "beta".ToCharArray();

        var mutAlpha16A = Utf16StringView.FromUtf16Span(alpha16A);
        var mutAlpha16B = Utf16StringView.FromUtf16Span(alpha16B);
        var mutBeta16 = Utf16StringView.FromUtf16Span(beta16);

        ReadOnlyUtf16StringView roAlpha16A = mutAlpha16A;
        ReadOnlyUtf16StringView roAlpha16B = alpha16B;
        ReadOnlyUtf16StringView roBeta16 = "beta";
        ReadOnlyUtf16StringView roFromNull = (string?)null;
        Assert.True(roFromNull.IsEmpty);

        string? nullStr = null;

        Assert.True(mutAlpha16A == mutAlpha16B);
        Assert.False(mutAlpha16A != mutAlpha16B);
        Assert.True(mutAlpha16A != mutBeta16);
        Assert.False(mutAlpha16A == mutBeta16);

        Assert.True(mutAlpha16A == roAlpha16B);
        Assert.False(mutAlpha16A != roAlpha16B);
        Assert.True(roAlpha16B == mutAlpha16A);
        Assert.False(roAlpha16B != mutAlpha16A);
        Assert.True(mutAlpha16A != roBeta16);
        Assert.True(roBeta16 != mutAlpha16A);

        Assert.True(mutAlpha16A == alpha16B);
        Assert.False(mutAlpha16A != alpha16B);
        Assert.True(alpha16B == mutAlpha16A);
        Assert.False(alpha16B != mutAlpha16A);
        Assert.True(mutAlpha16A != beta16);
        Assert.True(beta16 != mutAlpha16A);

        Assert.True(mutAlpha16A == "alpha".AsSpan());
        Assert.False(mutAlpha16A != "alpha".AsSpan());
        Assert.True("alpha".AsSpan() == mutAlpha16A);
        Assert.False("alpha".AsSpan() != mutAlpha16A);
        Assert.True(mutAlpha16A != "beta".AsSpan());
        Assert.True("beta".AsSpan() != mutAlpha16A);

        Assert.True(mutAlpha16A == "alpha");
        Assert.False(mutAlpha16A != "alpha");
        Assert.True("alpha" == mutAlpha16A);
        Assert.False("alpha" != mutAlpha16A);
        Assert.True(mutAlpha16A != "beta");
        Assert.True("beta" != mutAlpha16A);
        Assert.False(mutAlpha16A == nullStr);
        Assert.True(mutAlpha16A != nullStr);
        Assert.False(nullStr == mutAlpha16A);
        Assert.True(nullStr != mutAlpha16A);

        Assert.True(roAlpha16A == roAlpha16B);
        Assert.False(roAlpha16A != roAlpha16B);
        Assert.True(roAlpha16A != roBeta16);
        Assert.True(roAlpha16A == "alpha".AsSpan());
        Assert.False(roAlpha16A != "alpha".AsSpan());
        Assert.True("alpha".AsSpan() == roAlpha16A);
        Assert.False("alpha".AsSpan() != roAlpha16A);
        Assert.True("beta".AsSpan() != roAlpha16A);
        Assert.True(roAlpha16A == "alpha");
        Assert.False(roAlpha16A != "alpha");
        Assert.True("alpha" == roAlpha16A);
        Assert.False("alpha" != roAlpha16A);
        Assert.True(roAlpha16A != "beta");
        Assert.True("beta" != roAlpha16A);
        Assert.False(roAlpha16A == nullStr);
        Assert.True(roAlpha16A != nullStr);
        Assert.False(nullStr == roAlpha16A);
        Assert.True(nullStr != roAlpha16A);

        // UTF-16 relational (<, <=, >, >=)
        Assert.True(mutAlpha16A < mutBeta16);
        Assert.False(mutBeta16 < mutAlpha16A);
        Assert.True(mutAlpha16A <= mutBeta16);
        Assert.True(mutAlpha16A <= mutAlpha16B);
        Assert.False(mutBeta16 <= mutAlpha16A);
        Assert.True(mutBeta16 > mutAlpha16A);
        Assert.False(mutAlpha16A > mutBeta16);
        Assert.True(mutBeta16 >= mutAlpha16A);
        Assert.True(mutAlpha16A >= mutAlpha16B);
        Assert.False(mutAlpha16A >= mutBeta16);

        Assert.True(mutAlpha16A < beta16);
        Assert.True(alpha16A < mutBeta16);
        Assert.True(mutAlpha16A < roBeta16);
        Assert.True(roAlpha16A < mutBeta16);

        Assert.True(roAlpha16A < roBeta16);
        Assert.False(roBeta16 < roAlpha16A);
        Assert.True(roAlpha16A <= roBeta16);
        Assert.True(roAlpha16A <= roAlpha16B);
        Assert.False(roBeta16 <= roAlpha16A);
        Assert.True(roBeta16 > roAlpha16A);
        Assert.False(roAlpha16A > roBeta16);
        Assert.True(roBeta16 >= roAlpha16A);
        Assert.True(roAlpha16A >= roAlpha16B);
        Assert.False(roAlpha16A >= roBeta16);

        Assert.True(roAlpha16A < "beta".AsSpan());
        Assert.True("alpha".AsSpan() < roBeta16);
        Assert.True(roAlpha16A < "beta");
        Assert.True("alpha" < roBeta16);
    }

    [Fact]
    public void ViewFormatting_DirectTryFormatAndExplicitFormattableInterfaces_WorkOnAllFourViews()
    {
        const string sample = "Привет🚀";
        Span<byte> sampleBytes = Encoding.UTF8.GetBytes(sample);
        Span<char> sampleChars = sample.ToCharArray();

        var mut8 = Utf8StringView.FromUtf8Span(sampleBytes);
        ReadOnlyUtf8StringView ro8 = mut8;
        var mut16 = Utf16StringView.FromUtf16Span(sampleChars);
        ReadOnlyUtf16StringView ro16 = mut16;

        Span<char> charDst = stackalloc char[32];
        Span<byte> byteDst = stackalloc byte[32];
        Span<char> smallCharDst = stackalloc char[4];
        Span<byte> smallByteDst = stackalloc byte[6];

        // Direct TryFormat (Span<char> and Span<byte>)
        Assert.True(mut8.TryFormat(charDst, out var cw));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(mut8.TryFormat(smallCharDst, out cw));
        Assert.Equal(0, cw);

        Assert.True(ro8.TryFormat(charDst, out cw));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(ro8.TryFormat(smallCharDst, out cw));
        Assert.Equal(0, cw);

        Assert.True(mut8.TryFormat(byteDst, out var bw));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(mut8.TryFormat(smallByteDst, out bw));
        Assert.Equal(0, bw);

        Assert.True(ro8.TryFormat(byteDst, out bw));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(ro8.TryFormat(smallByteDst, out bw));
        Assert.Equal(0, bw);

        Assert.True(mut16.TryFormat(charDst, out cw));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(mut16.TryFormat(smallCharDst, out cw));
        Assert.Equal(0, cw);

        Assert.True(ro16.TryFormat(charDst, out cw));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(ro16.TryFormat(smallCharDst, out cw));
        Assert.Equal(0, cw);

        Assert.True(mut16.TryFormat(byteDst, out bw));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(mut16.TryFormat(smallByteDst, out bw));
        Assert.Equal(0, bw);

        Assert.True(ro16.TryFormat(byteDst, out bw));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(ro16.TryFormat(smallByteDst, out bw));
        Assert.Equal(0, bw);

        // Explicit IFormattable, ISpanFormattable, IUtf8SpanFormattable via allows ref struct helpers
        Assert.Equal(sample, FormatViaFormattable(mut8, "G", CultureInfo.InvariantCulture));
        Assert.Equal(sample, FormatViaFormattable(ro8, null, null));
        Assert.Equal(sample, FormatViaFormattable(mut16, "G", CultureInfo.InvariantCulture));
        Assert.Equal(sample, FormatViaFormattable(ro16, null, null));

        Assert.True(TryFormatViaSpanFormattable(mut8, charDst, out cw, "G", CultureInfo.InvariantCulture));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(TryFormatViaSpanFormattable(mut8, smallCharDst, out cw, default, null));
        Assert.Equal(0, cw);

        Assert.True(TryFormatViaSpanFormattable(ro8, charDst, out cw, default, CultureInfo.InvariantCulture));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(TryFormatViaSpanFormattable(ro8, smallCharDst, out cw, default, null));
        Assert.Equal(0, cw);

        Assert.True(TryFormatViaSpanFormattable(mut16, charDst, out cw, default, CultureInfo.InvariantCulture));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(TryFormatViaSpanFormattable(mut16, smallCharDst, out cw, default, null));
        Assert.Equal(0, cw);

        Assert.True(TryFormatViaSpanFormattable(ro16, charDst, out cw, default, CultureInfo.InvariantCulture));
        Assert.Equal(sample, charDst[..cw].ToString());
        Assert.False(TryFormatViaSpanFormattable(ro16, smallCharDst, out cw, default, null));
        Assert.Equal(0, cw);

        Assert.True(TryFormatViaUtf8SpanFormattable(mut8, byteDst, out bw, "G", CultureInfo.InvariantCulture));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(TryFormatViaUtf8SpanFormattable(mut8, smallByteDst, out bw, default, null));
        Assert.Equal(0, bw);

        Assert.True(TryFormatViaUtf8SpanFormattable(ro8, byteDst, out bw, default, CultureInfo.InvariantCulture));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(TryFormatViaUtf8SpanFormattable(ro8, smallByteDst, out bw, default, null));
        Assert.Equal(0, bw);

        Assert.True(TryFormatViaUtf8SpanFormattable(mut16, byteDst, out bw, default, CultureInfo.InvariantCulture));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(TryFormatViaUtf8SpanFormattable(mut16, smallByteDst, out bw, default, null));
        Assert.Equal(0, bw);

        Assert.True(TryFormatViaUtf8SpanFormattable(ro16, byteDst, out bw, default, CultureInfo.InvariantCulture));
        Assert.True(byteDst[..bw].SequenceEqual(sampleBytes));
        Assert.False(TryFormatViaUtf8SpanFormattable(ro16, smallByteDst, out bw, default, null));
        Assert.Equal(0, bw);
    }

    [Fact]
    public void Utf8EnumerateLines_ScalarVector128Vector256AndVector512Paths_HandleAllUnicodeLineBreaks()
    {
        string[] lineBreaks = ["\n", "\r\n", "\r", "\f", "\u0085", "\u2028", "\u2029"];

        // 1. Scalar path (< 16 UTF-8 bytes) with all 7 line breaks, trailing CR, and 0xC2/0xE2 non-break false positives
        foreach (var brk in lineBreaks)
        {
            var shortText = $"ab{brk}cd{brk}";
            var shortBytes = Encoding.UTF8.GetBytes(shortText);
            Assert.True(shortBytes.Length < 16);

            var expected = CollectBclLines(shortText);
            Assert.Equal(expected, CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(shortBytes)));
            Assert.Equal(expected, CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(shortBytes)));
        }

        const string scalarFalsePositives = "©\u2000€\ra\fb";
        var scalarFpBytes = Encoding.UTF8.GetBytes(scalarFalsePositives);
        Assert.True(scalarFpBytes.Length < 16);
        Assert.Equal(CollectBclLines(scalarFalsePositives), CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(scalarFpBytes)));

        // 2. Vector128 (20..30 bytes) and Vector256 (35..40 bytes) windows with clean ASCII, false-positive 0xC2/0xE2 leads, and all 7 line breaks
        int[] mediumSegmentLengths = [20, 26, 36];
        foreach (var segLen in mediumSegmentLengths)
        {
            foreach (var brk in lineBreaks)
            {
                var singleWindowText = new string('m', segLen) + brk + "tail";
                var singleWindowBytes = Encoding.UTF8.GetBytes(singleWindowText);
                var expectedSingle = CollectBclLines(singleWindowText);

                Assert.Equal(expectedSingle, CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(singleWindowBytes)));
                Assert.Equal(expectedSingle, CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(singleWindowBytes)));

                // False-positive 0xC2 ('\u00A0', '©') and 0xE2 ('\u2000' = E2 80 80, '€' = E2 82 AC) inside the vector window
                var fpWindowText = "©\u00A0\u2000€_" + new string('k', segLen - 12) + brk + "end";
                var fpWindowBytes = Encoding.UTF8.GetBytes(fpWindowText);
                var expectedFp = CollectBclLines(fpWindowText);

                Assert.Equal(expectedFp, CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(fpWindowBytes)));
                Assert.Equal(expectedFp, CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(fpWindowBytes)));
            }
        }

        // 3. Long buffers (> 80 bytes) exercising Vector512 / multi-window Vector256 + Vector128 + scalar tail across all 7 breaks
        foreach (var brk in lineBreaks)
        {
            var segA = new string('x', 85);
            var segB = "©\u2000€_false_positives_" + new string('y', 75);
            var segC = new string('z', 24);
            var longDoc = string.Concat(segA, brk, segB, brk, segC, brk, "final");
            var longBytes = Encoding.UTF8.GetBytes(longDoc);
            Assert.True(longBytes.Length > 180);

            var expectedLong = CollectBclLines(longDoc);
            Assert.Equal(expectedLong, CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(longBytes)));
            Assert.Equal(expectedLong, CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(longBytes)));
        }

        // Combined multi-break > 100-byte stream containing every break kind in one document
        var allBreaksDoc =
            new string('A', 84) + "\n" +
            new string('B', 84) + "\r\n" +
            "©\u2000€" + new string('C', 78) + "\r" +
            new string('D', 32) + "\f" +
            new string('E', 82) + "\u0085" +
            new string('F', 82) + "\u2028" +
            new string('G', 82) + "\u2029" +
            "done";
        var allBreaksBytes = Encoding.UTF8.GetBytes(allBreaksDoc);
        Assert.Equal(CollectBclLines(allBreaksDoc), CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(allBreaksBytes)));
        Assert.Equal(CollectBclLines(allBreaksDoc), CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(allBreaksBytes)));
    }

    [Fact]
    public void Utf16Validation_SimdAndScalarPaths_HandleLongBuffersSurrogateRunsAndLoneSurrogates()
    {
        // Short (< 8), Vector128 (8..15), Vector256 (16..31), and Vector512 (> 70) valid buffers with emoji runs ("😀🚀🔥")
        string[] validInputs =
        [
            "",
            "abc",
            "😀🚀🔥",
            new string('a', 10) + "😀🚀",
            new string('b', 20) + "😀🚀🔥" + "xy",
            new string('c', 75) + "😀🚀🔥" + "short_gap" + "😀🚀" + new string('d', 75) + "🔥",
            new string('e', 80) + "😀🚀🔥" + new string('f', 80)
        ];

        Span<char> scratch = stackalloc char[16];

        foreach (var valid in validInputs)
        {
            char[] mutableBuf = valid.ToCharArray();
            Assert.True(Utf16StringView.FromUtf16Span(mutableBuf).IsValidUtf16);
            Assert.True(ReadOnlyUtf16StringView.FromUtf16Span(mutableBuf).IsValidUtf16);

            using var scoped = Utf16ScopedCString.FromString(valid, scratch);
            Assert.True(scoped.AsReadOnlyView().IsValidUtf16);
        }

        // Invalid buffers (> 70 chars and short/medium) with lone high, lone low, double high, high+BMP, and reversed pairs
        string longPrefix = new string('x', 76);
        string longSuffix = new string('y', 40);

        char[][] invalidBuffers =
        [
            ['\uD83D'],
            ['\uDE00'],
            ['\uD83D', 'A'],
            ['\uDE00', '\uD83D'],
            ['\uD83D', '\uD83D', '\uDE00'],
            (new string('a', 10) + "\uD83D").ToCharArray(),
            (new string('b', 22) + "\uDE80" + "tail").ToCharArray(),
            (longPrefix + "\uD83D").ToCharArray(),
            (longPrefix + "\uD83D" + longSuffix).ToCharArray(),
            (longPrefix + "\uDE80" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥\uD83D" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥\uDE80" + longSuffix).ToCharArray(),
            (longPrefix + "😀🚀🔥" + longPrefix + "\uD83D").ToCharArray(),
            (longPrefix + "😀🚀🔥" + longPrefix + "\uDE80" + "end").ToCharArray()
        ];

        foreach (var invalid in invalidBuffers)
        {
            Assert.False(Utf16StringView.FromUtf16Span(invalid).IsValidUtf16);
            Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(invalid).IsValidUtf16);

            using var scoped = Utf16ScopedCString.FromUtf16Span(invalid, scratch);
            Assert.False(scoped.AsReadOnlyView().IsValidUtf16);
        }
    }

    private readonly ref struct RefByteComparable : IComparable<byte>
    {
        private readonly byte _target;

        public RefByteComparable(byte target) => _target = target;

        public int CompareTo(byte other) => _target.CompareTo(other);
    }

    private readonly ref struct RefCharComparable : IComparable<char>
    {
        private readonly char _target;

        public RefCharComparable(char target) => _target = target;

        public int CompareTo(char other) => _target.CompareTo(other);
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

    private sealed class CaseInsensitiveAsciiCharComparer : IEqualityComparer<char>
    {
        public static readonly CaseInsensitiveAsciiCharComparer Instance = new();

        private CaseInsensitiveAsciiCharComparer()
        {
        }

        public bool Equals(char x, char y) => char.ToLowerInvariant(x) == char.ToLowerInvariant(y);

        public int GetHashCode(char obj) => char.ToLowerInvariant(obj);
    }

    private sealed class DescendingByteComparer : IComparer<byte>
    {
        public static readonly DescendingByteComparer Instance = new();

        private DescendingByteComparer()
        {
        }

        public int Compare(byte x, byte y) => y.CompareTo(x);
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
