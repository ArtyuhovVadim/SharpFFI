using System.Buffers;
using System.Text;
using System.Text.Unicode;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class StringViewExtensionsBenchmarks
{
    private const int BatchSize = 64;
    private const string Letters56 = "abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcd";
    private const string KebabBase = "x-amz-server-side-encryption-customer-algorithm: aes256-gcm-sha384; x-request-mode=strict-validation-v2; cache-control=no-transform-";
    private const string DocPrefix = "🚀ЗаголовокДок_А";
    private const string DocSuffix = "_ПодвалДок🎉Конец";
    private const string MultiDelimiterCsvSample = " alpha , beta ; ; | gamma\u00A0| \u2003delta ;epsilon,  zeta\r\n|eta;\u3000|theta ; iota , kappa | lambda ";
    private const string TwelveTokenCsvSample = " alpha , beta , , gamma , delta , \u2003epsilon , zeta , , eta , theta , iota , kappa , lambda , mu_tail ";

    private byte[] _utf8CleanAscii129 = null!;
    private byte[] _utf8AsciiTrim137 = null!;
    private byte[] _utf8UnicodeTrim195 = null!;
    private byte[][] _utf8TrimBatch64 = null!;
    private string[] _utf16TrimBatch64 = null!;

    private byte[] _utf8Ascii129 = null!;
    private byte[] _utf8Ascii129Upper = null!;
    private byte[] _utf8Ascii257A = null!;
    private byte[] _utf8Ascii257BLateMismatch = null!;
    private byte[] _utf8HttpKebabA = null!;
    private byte[] _utf8HttpKebabBUpperLateDiff = null!;
    private byte[] _utf8SharedPrefix257A = null!;
    private byte[] _utf8SharedPrefix257BLateDiff = null!;

    private string _strCyrillic95A = null!;
    private string _strCyrillic95BLateMismatch = null!;
    private byte[] _utf8Cyrillic190A = null!;
    private byte[] _utf8Cyrillic190BLateMismatch = null!;

    private byte[] _utf8MixedHttp512 = null!;
    private byte[] _utf8LargeDoc4KB = null!;
    private byte[] _utf8CyrillicPrefix15LateMismatch = null!;
    private byte[] _utf8CyrillicSuffix15LateMismatch = null!;

    private byte[] _utf8AsciiFalseLeads257 = null!;
    private byte[] _utf8AsciiNeedle13Upper = null!;
    private byte[] _utf8CyrillicNeedle9Upper = null!;

    private byte[] _utf8LastIndexFalseLeads257 = null!;
    private byte[] _utf8LastIndexNeedle13Upper = null!;
    private char[] _utf16LastIndexFalseLeads257 = null!;
    private char[] _utf16LastIndexNeedle13Upper = null!;
    private byte[] _utf8CyrillicEarlyNeedle9Upper = null!;

    private byte[] _utf8SingleSpaceCsv = null!;
    private string _utf16MixedCsv = null!;
    private byte[] _utf8MixedCsv = null!;
    private byte[] _utf8MultiDelimCsv = null!;
    private byte[] _utf8Csv12Tokens = null!;

#if NET11_0_OR_GREATER
    private byte[] _utf8CyrillicWsLate193 = null!;
#endif
    private byte[] _destBytes512 = null!;
    private byte[] _destBytes120 = null!;
    private byte[] _destBytes16 = null!;

    private byte[] _utf8ValidMixed257 = null!;
    private byte[] _utf8MalformedLate257 = null!;

    private char[] _utf16Ascii257 = null!;
    private char[] _utf16ValidSurrogates257 = null!;
    private char[] _utf16LoneSurrogateLate257 = null!;

    [GlobalSetup]
    public void Setup()
    {
        var coreAscii129 = TestData.GetString(129, Charset.Ascii);
        var coreCyrillic95 = TestData.GetString(95, Charset.Cyrillic);

        _utf8CleanAscii129 = Encoding.UTF8.GetBytes(coreAscii129);
        _utf8AsciiTrim137 = Encoding.UTF8.GetBytes("   \t\n" + coreAscii129 + "\r\n ");
        _utf8UnicodeTrim195 = Encoding.UTF8.GetBytes("\u00A0\u2003" + coreCyrillic95[..93] + "\u3000 ");

        _utf8TrimBatch64 = new byte[BatchSize][];
        _utf16TrimBatch64 = new string[BatchSize];
        uint rng = 0xA5A5F00Du;
        for (int i = 0; i < BatchSize; i++)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            int coreLen = 5 + (int)(rng % 67);
            string core = (rng & 4) == 0 ? TestData.GetString(coreLen, Charset.Ascii) : TestData.GetString(coreLen / 2 + 1, Charset.Cyrillic);

            string item = (rng % 6) switch
            {
                0 => core,
                1 => " " + core + " ",
                2 => "   \t\r\n" + core + " \n\t  ",
                3 => "\u00A0\u2003" + core + "\u202F\u3000",
                4 => "   " + core,
                _ => (i & 1) == 0 ? string.Empty : " \t\u00A0\u2003 ",
            };

            _utf16TrimBatch64[i] = item;
            _utf8TrimBatch64[i] = Encoding.UTF8.GetBytes(item);
        }

        _utf8Ascii129 = Encoding.UTF8.GetBytes(coreAscii129);
        _utf8Ascii129Upper = Encoding.UTF8.GetBytes(coreAscii129.ToUpperInvariant());

        var prefix200 = TestData.GetString(200, Charset.Ascii);
        _utf8Ascii257A = Encoding.UTF8.GetBytes(prefix200 + Letters56 + "x");
        _utf8Ascii257BLateMismatch = Encoding.UTF8.GetBytes(prefix200 + Letters56.ToUpperInvariant() + "y");

        _utf8HttpKebabA = Encoding.UTF8.GetBytes(KebabBase + "a");
        _utf8HttpKebabBUpperLateDiff = Encoding.UTF8.GetBytes(KebabBase.ToUpperInvariant() + "b");

        var shared250 = TestData.GetString(250, Charset.Ascii);
        _utf8SharedPrefix257A = Encoding.UTF8.GetBytes(shared250 + "abcdefg");
        _utf8SharedPrefix257BLateDiff = Encoding.UTF8.GetBytes(shared250 + "ABCDEFz");

        _strCyrillic95A = coreCyrillic95[..94] + "а";
        _strCyrillic95BLateMismatch = coreCyrillic95[..94].ToUpperInvariant() + "я";
        _utf8Cyrillic190A = Encoding.UTF8.GetBytes(_strCyrillic95A);
        _utf8Cyrillic190BLateMismatch = Encoding.UTF8.GetBytes(_strCyrillic95BLateMismatch);

        _utf8MixedHttp512 = Encoding.UTF8.GetBytes(
            "HTTP/1.1 200 OK\r\nContent-Type: application/json; charset=utf-8\r\nX-Payload: " + coreCyrillic95 + " \uD83D\uDE80\uD83D\uDD25\uD83C\uDF89 " + coreCyrillic95);

        var body4KB = string.Concat(Enumerable.Repeat("Segment_Привет_世界_\uD83D\uDE80\uD83D\uDD25_0123456789;", 90));
        _utf8LargeDoc4KB = Encoding.UTF8.GetBytes(DocPrefix + body4KB + DocSuffix);
        _utf8CyrillicPrefix15LateMismatch = Encoding.UTF8.GetBytes("🚀ЗАГОЛОВОКДОК_Б");
        _utf8CyrillicSuffix15LateMismatch = Encoding.UTF8.GetBytes("_ПОДВАЛДОК🎉КОНЕЧ");

        var falseLeads = string.Concat(Enumerable.Repeat("s_skip_S_hit_", 19))[..244];
        _utf8AsciiFalseLeads257 = Encoding.UTF8.GetBytes(falseLeads + "sharpffi_end!");
        _utf8AsciiNeedle13Upper = Encoding.UTF8.GetBytes("SHARPFFI_END!");
        _utf8CyrillicNeedle9Upper = Encoding.UTF8.GetBytes(coreCyrillic95.Substring(80, 9).ToUpperInvariant());

        // 257-element LastIndexOf buffer: true match at index [5], followed by 239 elements of repeated 's'/'S' false leads
        var backwardFalseLeads239 = string.Concat(Enumerable.Repeat("_s_skip_S_lead", 18))[..239];
        string lastIndexText257 = "head_sharpffi_hit!" + backwardFalseLeads239;
        _utf8LastIndexFalseLeads257 = Encoding.UTF8.GetBytes(lastIndexText257);
        _utf8LastIndexNeedle13Upper = Encoding.UTF8.GetBytes("SHARPFFI_HIT!");
        _utf16LastIndexFalseLeads257 = lastIndexText257.ToCharArray();
        _utf16LastIndexNeedle13Upper = "SHARPFFI_HIT!".ToCharArray();
        _utf8CyrillicEarlyNeedle9Upper = Encoding.UTF8.GetBytes(coreCyrillic95.Substring(6, 9).ToUpperInvariant());

        _utf8SingleSpaceCsv = Encoding.UTF8.GetBytes(" alpha , beta , , gamma , delta , epsilon , zeta , eta , theta , iota , kappa ");
        _utf16MixedCsv = "alpha, beta ,  ,\tgamma\u00A0,clean_token, \u2003delta ,epsilon,  zeta\r\n,eta,\u3000,theta_end";
        _utf8MixedCsv = Encoding.UTF8.GetBytes(_utf16MixedCsv);
        _utf8MultiDelimCsv = Encoding.UTF8.GetBytes(MultiDelimiterCsvSample);
        _utf8Csv12Tokens = Encoding.UTF8.GetBytes(TwelveTokenCsvSample);

#if NET11_0_OR_GREATER
        _utf8CyrillicWsLate193 = Encoding.UTF8.GetBytes(coreCyrillic95 + "\u2003");
#endif
        _destBytes512 = new byte[512];
        _destBytes120 = new byte[120];
        _destBytes16 = new byte[16];

        // 257-byte valid MixedUnicode UTF-8 buffer & late malformed UTF-8 (truncated 3-byte 0xE2 0x80 at [254] = [N - 3])
        byte[] rawMixed = Encoding.UTF8.GetBytes(TestData.GetString(200, Charset.MixedUnicode));
        _utf8ValidMixed257 = new byte[257];
        rawMixed.AsSpan(0, 257).CopyTo(_utf8ValidMixed257);
        if (Rune.DecodeLastFromUtf8(_utf8ValidMixed257, out _, out int trailingIncomplete) == OperationStatus.NeedMoreData)
        {
            _utf8ValidMixed257.AsSpan(257 - trailingIncomplete).Fill((byte)'A');
        }

        _utf8MalformedLate257 = (byte[])_utf8ValidMixed257.Clone();
        if (Rune.DecodeLastFromUtf8(_utf8MalformedLate257.AsSpan(0, 254), out _, out int preMalformedIncomplete) == OperationStatus.NeedMoreData)
        {
            _utf8MalformedLate257.AsSpan(254 - preMalformedIncomplete, preMalformedIncomplete).Fill((byte)'A');
        }

        _utf8MalformedLate257[254] = 0xE2;
        _utf8MalformedLate257[255] = 0x80;
        _utf8MalformedLate257[256] = (byte)'Z';

        _utf16Ascii257 = TestData.GetString(257, Charset.Ascii).ToCharArray();
        _utf16ValidSurrogates257 = TestData.GetString(257, Charset.MixedUnicode).ToCharArray();
        _utf16LoneSurrogateLate257 = (char[])_utf16ValidSurrogates257.Clone();
        _utf16LoneSurrogateLate257[253] = 'A';
        _utf16LoneSurrogateLate257[254] = '\uD83D';
        _utf16LoneSurrogateLate257[255] = '!';
        _utf16LoneSurrogateLate257[256] = 'Z';
    }

    [Benchmark]
    public int Utf8_Trim_CleanAscii_129() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CleanAscii129).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_AsciiWhitespace_137() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiTrim137).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_UnicodeWhitespace_195() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8UnicodeTrim195).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_Batch64_Heterogeneous()
    {
        var batch = _utf8TrimBatch64;
        int total = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            total += ReadOnlyUtf8StringView.FromUtf8Span(batch[i]).Trim().Length;
        }

        return total;
    }

    [Benchmark]
    public int Baseline_SpanChar_Trim_Batch64_Heterogeneous()
    {
        var batch = _utf16TrimBatch64;
        int total = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            total += batch[i].AsSpan().Trim().Length;
        }

        return total;
    }

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Ascii_129() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).Equals(_utf8Ascii129Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_LateMismatch_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii257A).Equals(_utf8Ascii257BLateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Cyrillic_LateMismatch() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).Equals(_utf8Cyrillic190BLateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf16_Equals_OrdinalIgnoreCase_Cyrillic_LateMismatch() => ReadOnlyUtf16StringView.FromUtf16Span(_strCyrillic95A).Equals(_strCyrillic95BLateMismatch.AsSpan(), StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_Ascii_Contiguous_129() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).CompareTo(_utf8Ascii129Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_HttpHeaders_Kebab_135() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8HttpKebabA).CompareTo(_utf8HttpKebabBUpperLateDiff, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_SharedPrefix_LateDiff_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8SharedPrefix257A).CompareTo(_utf8SharedPrefix257BLateDiff, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_MixedUtf8_AsciiPrefix() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8MixedHttp512).StartsWith("http/1.1 200 "u8, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_Large4KB_CyrillicLateMismatch() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LargeDoc4KB).StartsWith(_utf8CyrillicPrefix15LateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_EndsWith_OrdinalIgnoreCase_Large4KB_CyrillicLateMismatch() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LargeDoc4KB).EndsWith(_utf8CyrillicSuffix15LateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_IndexOf_OrdinalIgnoreCase_Ascii_FalseLeads_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiFalseLeads257).IndexOf(_utf8AsciiNeedle13Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Contains_OrdinalIgnoreCase_Cyrillic_NearEnd() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).Contains(_utf8CyrillicNeedle9Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_LastIndexOf_CustomComparer_FalseLeads_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LastIndexFalseLeads257).LastIndexOf(_utf8LastIndexNeedle13Upper, AsciiIgnoreCaseByteComparer.Instance);

    [Benchmark]
    public int Utf16_LastIndexOf_CustomComparer_FalseLeads_257() => ReadOnlyUtf16StringView.FromUtf16Span(_utf16LastIndexFalseLeads257).LastIndexOf(_utf16LastIndexNeedle13Upper, AsciiIgnoreCaseCharComparer.Instance);

    [Benchmark]
    public int Utf8_LastIndexOf_OrdinalIgnoreCase_Ascii_FalseLeads_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LastIndexFalseLeads257).LastIndexOf(_utf8LastIndexNeedle13Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_LastIndexOf_OrdinalIgnoreCase_Cyrillic_NearStart() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).LastIndexOf(_utf8CyrillicEarlyNeedle9Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf16_LastIndexOf_OrdinalIgnoreCase_Ascii_FalseLeads_257() => ReadOnlyUtf16StringView.FromUtf16Span(_utf16LastIndexFalseLeads257).LastIndexOf(_utf16LastIndexNeedle13Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_SplitRanges_TrimAndRemoveEmpty_SingleSpaceCsv()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf8StringView.FromUtf8Span(_utf8SingleSpaceCsv)
            .Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    [Benchmark]
    public int Utf8_SplitRanges_TrimAndRemoveEmpty_MixedCsv()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf8StringView.FromUtf8Span(_utf8MixedCsv)
            .Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    [Benchmark]
    public int Utf16_SplitRanges_TrimAndRemoveEmpty_MixedCsv()
    {
        Span<Range> ranges = stackalloc Range[16];
        return ReadOnlyUtf16StringView.FromUtf16Span(_utf16MixedCsv)
            .Split(ranges, ',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }

    [Benchmark]
    public int Utf8_SplitAny_MultiDelimiters_TrimAndRemoveEmpty()
    {
        Span<Range> ranges = stackalloc Range[16];
        int count = ReadOnlyUtf8StringView.FromUtf8Span(_utf8MultiDelimCsv)
            .SplitAny(ranges, ",;|"u8, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return count + ranges[count - 1].End.Value;
    }

    [Benchmark]
    public int Utf8_SplitRanges_SmallDest4_ClampedRemainder_12Tokens()
    {
        Span<Range> ranges = stackalloc Range[4];
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Csv12Tokens);
        int count = view.Split(ranges, (byte)',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        Range remainder = ranges[count - 1];
        return count + view[remainder].Length;
    }

    [Benchmark]
    public int Utf8_ToLowerInvariant_Ascii_129() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).ToLowerInvariant(_destBytes512);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_190() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes512);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_DestTooSmall_16() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes16);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_DestTooSmall_120() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes120);

#if NET11_0_OR_GREATER
    [Benchmark]
    public int Utf8_ToUpperOrdinal_Cyrillic_190() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperOrdinal(_destBytes512);

    [Benchmark]
    public int Utf8_IndexOfAnyWhiteSpace_Cyrillic_Late_193() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicWsLate193).IndexOfAnyWhiteSpace();
#endif

    [Benchmark]
    public bool Utf8_IsValidUtf8_ValidMixed_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8ValidMixed257).IsValidUtf8;

    [Benchmark]
    public bool Baseline_BclUtf8_IsValid_ValidMixed_257() => Utf8.IsValid(_utf8ValidMixed257);

    [Benchmark]
    public bool Utf8_IsValidUtf8_MalformedTruncated_Late_257() => ReadOnlyUtf8StringView.FromUtf8Span(_utf8MalformedLate257).IsValidUtf8;

    [Benchmark]
    public bool Baseline_BclUtf8_IsValid_MalformedTruncated_Late_257() => Utf8.IsValid(_utf8MalformedLate257);

    [Benchmark]
    public bool Utf16_IsValidUtf16_Ascii_257() => ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii257).IsValidUtf16;

    [Benchmark]
    public bool Utf16_IsValidUtf16_ValidSurrogates_Mixed_257() => ReadOnlyUtf16StringView.FromUtf16Span(_utf16ValidSurrogates257).IsValidUtf16;

    [Benchmark]
    public bool Utf16_IsValidUtf16_LoneSurrogate_Late_257() => ReadOnlyUtf16StringView.FromUtf16Span(_utf16LoneSurrogateLate257).IsValidUtf16;

#if NET11_0_OR_GREATER
    [Benchmark]
    public bool Baseline_BclUtf16_IsValid_Ascii_257() => Utf16.IsValid(_utf16Ascii257);

    [Benchmark]
    public bool Baseline_BclUtf16_IsValid_ValidSurrogates_Mixed_257() => Utf16.IsValid(_utf16ValidSurrogates257);

    [Benchmark]
    public bool Baseline_BclUtf16_IsValid_LoneSurrogate_Late_257() => Utf16.IsValid(_utf16LoneSurrogateLate257);
#endif

    private sealed class AsciiIgnoreCaseByteComparer : IEqualityComparer<byte>
    {
        public static readonly AsciiIgnoreCaseByteComparer Instance = new();

        private AsciiIgnoreCaseByteComparer()
        {
        }

        private static byte FoldAsciiUpper(byte value) => (uint)(value - 'a') <= ('z' - 'a') ? (byte)(value - ('a' - 'A')) : value;

        public bool Equals(byte x, byte y) => FoldAsciiUpper(x) == FoldAsciiUpper(y);

        public int GetHashCode(byte obj) => FoldAsciiUpper(obj);
    }

    private sealed class AsciiIgnoreCaseCharComparer : IEqualityComparer<char>
    {
        public static readonly AsciiIgnoreCaseCharComparer Instance = new();

        private AsciiIgnoreCaseCharComparer()
        {
        }

        private static char FoldAsciiUpper(char value) => (uint)(value - 'a') <= ('z' - 'a') ? (char)(value - ('a' - 'A')) : value;

        public bool Equals(char x, char y) => FoldAsciiUpper(x) == FoldAsciiUpper(y);

        public int GetHashCode(char obj) => FoldAsciiUpper(obj);
    }
}
