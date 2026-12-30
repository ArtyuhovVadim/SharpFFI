using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class LineAndUtf16EnumeratorBenchmarks
{
    private byte[] _utf8Tiny15BScalar = null!;

    private string _strShort11B = null!;
    private byte[] _utf8Short11B = null!;

    private byte[] _utf8Medium45BVec256 = null!;
    private byte[] _utf8Medium40BLines = null!;

    private string _strLong160B = null!;
    private byte[] _utf8Long160B = null!;

    private byte[] _utf8CrLfAtByte63Boundary = null!;
    private byte[] _utf8LsE2AtByte63Boundary = null!;

    private byte[] _utf8Latin1C2Long160B = null!;
    private string _strTypographyE2Long160B = null!;
    private byte[] _utf8TypographyE2Long160B = null!;

    private string _strMixedRealisticDoc = null!;
    private byte[] _utf8MixedRealisticDoc = null!;

    private char[] _utf16Ascii257 = null!;
    private char[] _utf16Emoji257 = null!;
    private char[] _utf16MixedUnpredictable257 = null!;

    [GlobalSetup]
    public void Setup()
    {
        // 1. Total length 15 B (< 18 B Vector128+MaxLookahead threshold): pure scalar path in Utf8LineHelper
        _utf8Tiny15BScalar = Encoding.UTF8.GetBytes("a=1\nb=22\nc=333!");

        // 2. Short 11 B lines x 32 (~383 B): Vector512 loads 64 B per 11 B line (read amplification) + tail cascade
        _strShort11B = TestData.GetMultiLineString(lineCount: 32, lineLength: 11, newLine: "\n", Charset.Ascii);
        _utf8Short11B = Encoding.UTF8.GetBytes(_strShort11B);

        // 3. Total length 45 B (34 <= 45 < 66): hits Vector256 path exclusively without entering Vector512
        _utf8Medium45BVec256 = Encoding.UTF8.GetBytes(TestData.GetString(22, Charset.Ascii) + "\r\n" + TestData.GetString(21, Charset.Ascii));

        // 4. Medium 40 B lines x 16
        _utf8Medium40BLines = TestData.GetMultiLineUtf8Bytes(lineCount: 16, lineLength: 40, newLine: "\n", Charset.Ascii);

        // 5. Long 160 B lines x 16 (~2,575 B): multi-iteration Vector512<byte> (64 B/iter) throughput
        _strLong160B = TestData.GetMultiLineString(lineCount: 16, lineLength: 160, newLine: "\n", Charset.Ascii);
        _utf8Long160B = Encoding.UTF8.GetBytes(_strLong160B);

        // 6. \r\n straddling exact Vector512 63..65 byte boundary:
        //    Line A = 63 ASCII bytes + \r (index 63, last lane of zmm0) + \n (index 64, first byte outside zmm0)
        //    Line B = 64 ASCII bytes + \r\n (exact 66 B = Vector512.Count + MaxLookaheadBytes boundary)
        var line63 = TestData.GetString(63, Charset.Ascii);
        var line64 = TestData.GetString(64, Charset.Ascii);
        var sbCrLfBoundary = new StringBuilder();
        for (var i = 0; i < 8; i++)
        {
            sbCrLfBoundary.Append(line63).Append("\r\n");
            sbCrLfBoundary.Append(line64).Append("\r\n");
        }

        _utf8CrLfAtByte63Boundary = Encoding.UTF8.GetBytes(sbCrLfBoundary.ToString());

        // 7. U+2028 (E2 80 A8) & U+2029 (E2 80 A9) & U+0085 (C2 85) straddling exact byte 63..65 boundary,
        //    preceded by false-positive 0xC2/0xE2 typography inside 0..62!
        var baseTypoBytes = Encoding.UTF8.GetBytes("«Quote» — “Price €99” ©2026\u00A0Status=");
        var exact63Prefix = new byte[63];
        baseTypoBytes.CopyTo(exact63Prefix, 0);
        for (var i = baseTypoBytes.Length; i < 63; i++)
        {
            exact63Prefix[i] = (byte)('a' + (i % 26));
        }

        var prefix63Str = Encoding.UTF8.GetString(exact63Prefix); // Guaranteed exact 63 UTF-8 bytes
        var sbLsBoundary = new StringBuilder();
        string[] unicodeBreaks = ["\u2028", "\u2029", "\u0085", "\u2028"];
        for (var i = 0; i < 16; i++)
        {
            sbLsBoundary.Append(prefix63Str).Append(unicodeBreaks[i & 3]);
        }

        _utf8LsE2AtByte63Boundary = Encoding.UTF8.GetBytes(sbLsBoundary.ToString());

        // 8. Long ~160 B lines rich in non-newline 0xC2 and 0xE2 lead bytes (exercises Vector512 unicodeLead lookahead)
        const string Latin1Chunk = "«Item\u00A0#01»\u00A0©2026\u00A0SharpFFI®\u00A0Temp=25°\u00A0±2%\u00A0";
        const string TypoE2Chunk = "“SharpFFI” — ‘UTF-8’ • Price: €199 → Ready… ";
        var latin1Line160 = Latin1Chunk + Latin1Chunk + Latin1Chunk;
        var typoE2Line160 = TypoE2Chunk + TypoE2Chunk + "“End—€1”";

        var sbLatin1Long = new StringBuilder();
        var sbTypoE2Long = new StringBuilder();
        for (var i = 0; i < 16; i++)
        {
            if (i > 0)
            {
                sbLatin1Long.Append('\n');
                sbTypoE2Long.Append('\n');
            }

            sbLatin1Long.Append(latin1Line160);
            sbTypoE2Long.Append(typoE2Line160);
        }

        _utf8Latin1C2Long160B = Encoding.UTF8.GetBytes(sbLatin1Long.ToString());
        _strTypographyE2Long160B = sbTypoE2Long.ToString();
        _utf8TypographyE2Long160B = Encoding.UTF8.GetBytes(_strTypographyE2Long160B);

        // 9. Heterogeneous realistic document: unpredictable line lengths (0..173 B), mixed charsets & all 7 newline kinds
        int[] mixedLengths = [0, 5, 13, 29, 37, 63, 64, 65, 95, 173, 11, 0, 48, 129, 19, 77];
        string[] allNewLines = ["\n", "\r\n", "\r", "\f", "\u0085", "\u2028", "\u2029"];
        var sbMixedDoc = new StringBuilder();
        for (var i = 0; i < 32; i++)
        {
            var len = mixedLengths[i & 15];
            var cs = (i & 3) switch
            {
                0 => Charset.Ascii,
                1 => Charset.Cyrillic,
                2 => Charset.MixedUnicode,
                _ => Charset.Ascii
            };
            if (len > 0)
            {
                sbMixedDoc.Append(i % 5 == 0 ? "«€—»" : string.Empty);
                sbMixedDoc.Append(TestData.GetString(len, cs));
            }

            sbMixedDoc.Append(allNewLines[i % allNewLines.Length]);
        }

        _strMixedRealisticDoc = sbMixedDoc.ToString();
        _utf8MixedRealisticDoc = Encoding.UTF8.GetBytes(_strMixedRealisticDoc);

        // 10. UTF-16 Rune & Char enumerators: 257 chars (ASCII, Emoji, and unpredictable mixed + lone surrogates)
        _utf16Ascii257 = TestData.GetString(257, Charset.Ascii).ToCharArray();
        _utf16Emoji257 = TestData.GetString(257, Charset.EmojiHeavy).ToCharArray();

        _utf16MixedUnpredictable257 = new char[257];
        var rng = 0xC0FFEE11u;
        var pos = 0;
        while (pos < _utf16MixedUnpredictable257.Length)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            var mode = rng & 3u;
            if (mode == 0)
            {
                _utf16MixedUnpredictable257[pos++] = (char)('a' + (rng % 26));
            }
            else if (mode == 1)
            {
                _utf16MixedUnpredictable257[pos++] = (char)(0x0410 + (rng % 32)); // Cyrillic BMP
            }
            else if (mode == 2 && pos + 1 < _utf16MixedUnpredictable257.Length)
            {
                // Valid astral emoji surrogate pair (🚀 U+1F680)
                _utf16MixedUnpredictable257[pos++] = '\uD83D';
                _utf16MixedUnpredictable257[pos++] = '\uDE80';
            }
            else
            {
                // Occasional unpaired high surrogate -> Rune.ReplacementChar fallback
                _utf16MixedUnpredictable257[pos++] = (rng & 8) != 0 ? '\uD83D' : (char)(0x4E00 + (rng % 64));
            }
        }
    }

    [Benchmark]
    public int Utf8LineEnumerator_TinyBuffer_15B_ScalarOnly()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Tiny15BScalar).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_ShortLines_11B()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Short11B).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_ShortLines_11B()
    {
        var total = 0;
        foreach (var line in _strShort11B.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_MediumBuffer_45B_Vector256Only()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Medium45BVec256).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_MediumLines_40B()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Medium40BLines).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_LongLines_160B_Vector512()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Long160B).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_LongLines_160B()
    {
        var total = 0;
        foreach (var line in _strLong160B.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_CrLf_AtByte63_Vector512Boundary()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8CrLfAtByte63Boundary).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_LS_0xE2_AtByte63_Vector512Boundary()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8LsE2AtByte63Boundary).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Latin1_0xC2_FalsePositives_Long160B()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Latin1C2Long160B).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Typography_0xE2_FalsePositives_Long160B()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8TypographyE2Long160B).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_Typography_Long160B()
    {
        var total = 0;
        foreach (var line in _strTypographyE2Long160B.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_MixedRealisticDoc_AllNewLines()
    {
        var total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8MixedRealisticDoc).EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_MixedRealisticDoc()
    {
        var total = 0;
        foreach (var line in _strMixedRealisticDoc.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }

        return total;
    }

    [Benchmark]
    public int Utf16RuneEnumerator_Ascii_257()
    {
        var sum = 0;
        foreach (var r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateRunes_Ascii_257()
    {
        var sum = 0;
        foreach (var r in ((ReadOnlySpan<char>)_utf16Ascii257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Utf16RuneEnumerator_Emoji_257()
    {
        var sum = 0;
        foreach (var r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Emoji257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateRunes_Emoji_257()
    {
        var sum = 0;
        foreach (var r in ((ReadOnlySpan<char>)_utf16Emoji257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Utf16RuneEnumerator_MixedUnpredictable_257()
    {
        var sum = 0;
        foreach (var r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16MixedUnpredictable257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateRunes_MixedUnpredictable_257()
    {
        var sum = 0;
        foreach (var r in ((ReadOnlySpan<char>)_utf16MixedUnpredictable257).EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Utf16CharEnumerator_Ascii_257()
    {
        var sum = 0;
        foreach (var c in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii257).EnumerateChars())
        {
            sum += c;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_Foreach_Ascii_257()
    {
        var sum = 0;
        foreach (var c in (ReadOnlySpan<char>)_utf16Ascii257)
        {
            sum += c;
        }

        return sum;
    }
}
