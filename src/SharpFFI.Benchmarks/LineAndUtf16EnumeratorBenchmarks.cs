using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class LineAndUtf16EnumeratorBenchmarks
{
    private string _strAsciiLf = null!;
    private byte[] _utf8AsciiLf = null!;
    private byte[] _utf8AsciiCrLf = null!;
    private byte[] _utf8CyrillicLf = null!;

    // 0xC2 Latin-1 supplement lead-byte false positives (« » © ® ° ± NBSP) without U+0085 NEL
    private byte[] _utf8Latin1C2Lf = null!;

    // 0xE2 General Punctuation / Currency lead-byte false positives (“ ” — ‘ ’ • € → …) without U+2028/U+2029
    private string _strTypographyE2Lf = null!;
    private byte[] _utf8TypographyE2Lf = null!;

    private string _utf16Ascii256 = null!;
    private string _utf16Emoji256 = null!;

    [GlobalSetup]
    public void Setup()
    {
        const int lineCount = 16;

        var asciiLine = TestData.GetString(64, Charset.Ascii);
        var cyrillicLine = TestData.GetString(32, Charset.Cyrillic); // 64 UTF-8 bytes per line

        // 8 non-newline 0xC2 lead bytes per line (~64 UTF-8 bytes/line)
        const string latin1C2Line = "«Item\u00A0#01»\u00A0©2026\u00A0SharpFFI®\u00A0Temp=25°\u00A0±2%\u00A0Status=OK_Verified";

        // 10 non-newline 0xE2 lead bytes per line (many starting with E2 80 xx!)
        const string typographyE2Line = "“SharpFFI” — ‘UTF-8’ • Price: €199 → Status: Ready… [Verified]";

        var sbAsciiLf = new StringBuilder();
        var sbAsciiCrLf = new StringBuilder();
        var sbCyrillicLf = new StringBuilder();
        var sbLatin1C2Lf = new StringBuilder();
        var sbTypographyE2Lf = new StringBuilder();

        for (int i = 0; i < lineCount; i++)
        {
            if (i > 0)
            {
                sbAsciiLf.Append('\n');
                sbAsciiCrLf.Append("\r\n");
                sbCyrillicLf.Append('\n');
                sbLatin1C2Lf.Append('\n');
                sbTypographyE2Lf.Append('\n');
            }

            sbAsciiLf.Append(asciiLine);
            sbAsciiCrLf.Append(asciiLine);
            sbCyrillicLf.Append(cyrillicLine);
            sbLatin1C2Lf.Append(latin1C2Line);
            sbTypographyE2Lf.Append(typographyE2Line);
        }

        _strAsciiLf = sbAsciiLf.ToString();
        _utf8AsciiLf = Encoding.UTF8.GetBytes(_strAsciiLf);
        _utf8AsciiCrLf = Encoding.UTF8.GetBytes(sbAsciiCrLf.ToString());
        _utf8CyrillicLf = Encoding.UTF8.GetBytes(sbCyrillicLf.ToString());
        _utf8Latin1C2Lf = Encoding.UTF8.GetBytes(sbLatin1C2Lf.ToString());

        _strTypographyE2Lf = sbTypographyE2Lf.ToString();
        _utf8TypographyE2Lf = Encoding.UTF8.GetBytes(_strTypographyE2Lf);

        _utf16Ascii256 = TestData.GetString(256, Charset.Ascii);
        _utf16Emoji256 = TestData.GetString(256, Charset.EmojiHeavy);
    }

    // --- Utf8LineEnumerator vs BCL SpanLineEnumerator / SpanSplitEnumerator ---

    [Benchmark]
    public int Utf8LineEnumerator_Ascii_LF()
    {
        int total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiLf).EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Ascii_CRLF()
    {
        int total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiCrLf).EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Cyrillic_LF()
    {
        int total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicLf).EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Latin1_0xC2_FalsePositives()
    {
        int total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8Latin1C2Lf).EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Utf8LineEnumerator_Typography_0xE2_FalsePositives()
    {
        int total = 0;
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(_utf8TypographyE2Lf).EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Baseline_Utf8SpanSplit_Typography_LF()
    {
        ReadOnlySpan<byte> span = _utf8TypographyE2Lf;
        int total = 0;
        foreach (Range r in span.Split((byte)'\n'))
        {
            total += r.End.Value - r.Start.Value;
        }
        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_Ascii_LF()
    {
        int total = 0;
        foreach (var line in _strAsciiLf.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateLines_Typography()
    {
        int total = 0;
        foreach (var line in _strTypographyE2Lf.AsSpan().EnumerateLines())
        {
            total += line.Length;
        }
        return total;
    }

    // --- Utf16RuneEnumerator & Utf16CharEnumerator vs BCL ReadOnlySpan<char> ---

    [Benchmark]
    public int Utf16RuneEnumerator_Ascii()
    {
        int sum = 0;
        foreach (Rune r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii256).EnumerateRunes())
        {
            sum += r.Value;
        }
        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateRunes_Ascii()
    {
        int sum = 0;
        foreach (Rune r in _utf16Ascii256.AsSpan().EnumerateRunes())
        {
            sum += r.Value;
        }
        return sum;
    }

    [Benchmark]
    public int Utf16RuneEnumerator_Emoji()
    {
        int sum = 0;
        foreach (Rune r in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Emoji256).EnumerateRunes())
        {
            sum += r.Value;
        }
        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_EnumerateRunes_Emoji()
    {
        int sum = 0;
        foreach (Rune r in _utf16Emoji256.AsSpan().EnumerateRunes())
        {
            sum += r.Value;
        }
        return sum;
    }

    [Benchmark]
    public int Utf16CharEnumerator_Ascii()
    {
        int sum = 0;
        foreach (char c in ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii256).EnumerateChars())
        {
            sum += c;
        }
        return sum;
    }

    [Benchmark]
    public int Baseline_SpanChar_Foreach_Ascii()
    {
        int sum = 0;
        foreach (char c in _utf16Ascii256.AsSpan())
        {
            sum += c;
        }
        return sum;
    }
}
