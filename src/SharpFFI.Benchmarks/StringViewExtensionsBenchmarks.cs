using System.Buffers;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class StringViewExtensionsBenchmarks
{
    private static readonly SearchValues<byte> SeparatorsSearchValues = SearchValues.Create(",;|"u8);

    private byte[] _utf8AsciiTrimInput = null!;
    private byte[] _utf8UnicodeTrimInput = null!;
    private string _utf16AsciiTrimInput = null!;
    private string _utf16UnicodeTrimInput = null!;

    private byte[] _utf8AsciiA = null!;
    private byte[] _utf8AsciiBEqual = null!;
    private byte[] _utf8AsciiBIgnoreCase = null!;
    private byte[] _utf8AsciiPrefixUpper = null!;
    private byte[] _utf8AsciiNeedleExact = null!;
    private byte[] _utf8AsciiNeedleUpper = null!;

    private string _strCyrillicA = null!;
    private string _strCyrillicBIgnoreCase = null!;
    private byte[] _utf8CyrillicA = null!;
    private byte[] _utf8CyrillicBIgnoreCase = null!;
    private byte[] _utf8CyrillicPrefixUpper = null!;
    private byte[] _utf8CyrillicNeedleUpper = null!;

    private byte[] _utf8CsvInput = null!;
    private string _utf16CsvInput = null!;

    private byte[] _utf8AsciiWsAtEnd = null!;
    private byte[] _utf8CyrillicWsAtEnd = null!;
    private byte[] _utf8MixedHttp512 = null!;
    private byte[] _destBytes = null!;

    [GlobalSetup]
    public void Setup()
    {
        var coreAscii = TestData.GetString(128, Charset.Ascii);
        var coreCyrillic = TestData.GetString(96, Charset.Cyrillic); // 96 chars = 192 UTF-8 bytes (<= 256B stackalloc threshold)

        _utf16AsciiTrimInput = "    \t\r\n " + coreAscii + " \r\n\t    ";
        _utf8AsciiTrimInput = Encoding.UTF8.GetBytes(_utf16AsciiTrimInput);

        _utf16UnicodeTrimInput = "\u00A0\u2003\u3000 " + coreCyrillic + " \u3000\u2003\u00A0";
        _utf8UnicodeTrimInput = Encoding.UTF8.GetBytes(_utf16UnicodeTrimInput);

        _utf8AsciiA = Encoding.UTF8.GetBytes(coreAscii);
        _utf8AsciiBEqual = (byte[])_utf8AsciiA.Clone();
        _utf8AsciiBIgnoreCase = Encoding.UTF8.GetBytes(coreAscii.ToUpperInvariant());
        _utf8AsciiPrefixUpper = Encoding.UTF8.GetBytes(coreAscii[..12].ToUpperInvariant());
        _utf8AsciiNeedleExact = Encoding.UTF8.GetBytes(coreAscii.Substring(96, 12));
        _utf8AsciiNeedleUpper = Encoding.UTF8.GetBytes(coreAscii.Substring(96, 12).ToUpperInvariant());

        _strCyrillicA = coreCyrillic;
        _strCyrillicBIgnoreCase = coreCyrillic.ToUpperInvariant();
        _utf8CyrillicA = Encoding.UTF8.GetBytes(_strCyrillicA);
        _utf8CyrillicBIgnoreCase = Encoding.UTF8.GetBytes(_strCyrillicBIgnoreCase);
        _utf8CyrillicPrefixUpper = Encoding.UTF8.GetBytes(coreCyrillic[..8].ToUpperInvariant());
        _utf8CyrillicNeedleUpper = Encoding.UTF8.GetBytes(coreCyrillic.Substring(64, 8).ToUpperInvariant());

        _utf16CsvInput = " alpha , beta , , gamma , delta , epsilon , zeta , eta , theta , iota , kappa ";
        _utf8CsvInput = Encoding.UTF8.GetBytes(_utf16CsvInput);

        _utf8AsciiWsAtEnd = Encoding.UTF8.GetBytes(coreAscii + "\u2003");
        _utf8CyrillicWsAtEnd = Encoding.UTF8.GetBytes(coreCyrillic + "\u2003");
        _utf8MixedHttp512 = Encoding.UTF8.GetBytes(
            "HTTP/1.1 200 OK\r\nContent-Type: application/json; charset=utf-8\r\nX-Payload: " + coreCyrillic + " \uD83D\uDE80\uD83D\uDD25\uD83C\uDF89 " + coreCyrillic);
        _destBytes = new byte[512];
    }

    // --- a) Trim: ASCII vs Unicode whitespace vs ReadOnlySpan<char>.Trim ---

    [Benchmark]
    public int Utf8_Trim_AsciiWhitespace()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiTrimInput).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_UnicodeWhitespace()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8UnicodeTrimInput).Trim().Length;

    [Benchmark]
    public int Utf16_Trim_UnicodeWhitespace()
        => ReadOnlyUtf16StringView.FromUtf16Span(_utf16UnicodeTrimInput).Trim().Length;

    [Benchmark]
    public int Baseline_SpanChar_Trim_AsciiWhitespace()
        => _utf16AsciiTrimInput.AsSpan().Trim().Length;

    [Benchmark]
    public int Baseline_SpanChar_Trim_UnicodeWhitespace()
        => _utf16UnicodeTrimInput.AsSpan().Trim().Length;

    // --- b) StringComparison: Ordinal vs OrdinalIgnoreCase (ASCII vs Cyrillic) ---

    [Benchmark]
    public bool Utf8_SequenceEqual_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).SequenceEqual(_utf8AsciiBEqual);

    [Benchmark]
    public bool Utf8_Equals_Ordinal_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).Equals(_utf8AsciiBEqual, StringComparison.Ordinal);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).Equals(_utf8AsciiBIgnoreCase, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).Equals(_utf8CyrillicBIgnoreCase, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf16_Equals_OrdinalIgnoreCase_Cyrillic()
        => ReadOnlyUtf16StringView.FromUtf16Span(_strCyrillicA).Equals(_strCyrillicBIgnoreCase.AsSpan(), StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).CompareTo(_utf8AsciiBIgnoreCase, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).StartsWith(_utf8AsciiPrefixUpper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).StartsWith(_utf8CyrillicPrefixUpper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_IndexOf_Ordinal_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).IndexOf(_utf8AsciiNeedleExact, StringComparison.Ordinal);

    [Benchmark]
    public int Utf8_IndexOf_OrdinalIgnoreCase_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).IndexOf(_utf8AsciiNeedleUpper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Contains_OrdinalIgnoreCase_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).Contains(_utf8CyrillicNeedleUpper, StringComparison.OrdinalIgnoreCase);

    // --- c) Split & SplitAny ---

    [Benchmark]
    public int Utf8_SplitEnumerator_Byte()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput);
        int totalLen = 0;
        foreach (Range r in view.Split((byte)','))
        {
            totalLen += r.End.Value - r.Start.Value;
        }
        return totalLen;
    }

    [Benchmark]
    public int Utf8_SplitRanges_TrimAndRemoveEmpty()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput)
            .Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    [Benchmark]
    public int Utf8_SplitAnyRanges_Separators()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput)
            .SplitAny(ranges, ",;|"u8, StringSplitOptions.RemoveEmptyEntries);
    }

    [Benchmark]
    public int Utf16_SplitRanges_TrimAndRemoveEmpty()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf16StringView.FromUtf16Span(_utf16CsvInput)
            .Split(ranges, ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    // --- d) Case Conversion & .NET 11 Specific APIs ---

    [Benchmark]
    public int Utf8_ToLowerInvariant_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).ToLowerInvariant(_destBytes);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).ToUpperInvariant(_destBytes);

#if NET11_0_OR_GREATER
    [Benchmark]
    public int Utf8_ToLowerOrdinal_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).ToLowerOrdinal(_destBytes);

    [Benchmark]
    public int Utf8_ToUpperOrdinal_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicA).ToUpperOrdinal(_destBytes);

    [Benchmark]
    public int Utf8_IndexOfAnyWhiteSpace_Ascii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiWsAtEnd).IndexOfAnyWhiteSpace();

    [Benchmark]
    public int Utf8_IndexOfAnyWhiteSpace_Cyrillic()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicWsAtEnd).IndexOfAnyWhiteSpace();

    [Benchmark]
    public int Utf8_MinMax_Ascii()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA);
        return view.Min() + view.Max();
    }
#endif

    // --- e) Copying Replace & ReplaceAny ---

    [Benchmark]
    public byte Utf8_Replace_CopyByte()
    {
        var dest = _destBytes.AsSpan(0, _utf8CsvInput.Length);
        ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput).Replace(dest, (byte)',', (byte)';');
        return dest[6];
    }

    [Benchmark]
    public byte Utf8_ReplaceAny_SearchValues()
    {
        var dest = _destBytes.AsSpan(0, _utf8CsvInput.Length);
        ReadOnlyUtf8StringView.FromUtf8Span(_utf8CsvInput).ReplaceAny(dest, SeparatorsSearchValues, (byte)'_');
        return dest[6];
    }

    // --- f) Clean-edge Trim & Mixed-UTF8 ASCII-prefix fast paths ---

    [Benchmark]
    public int Utf8_Trim_CleanAscii()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiA).Trim().Length;

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_MixedUtf8_AsciiPrefix()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8MixedHttp512).StartsWith("http/1.1"u8, StringComparison.OrdinalIgnoreCase);
}
