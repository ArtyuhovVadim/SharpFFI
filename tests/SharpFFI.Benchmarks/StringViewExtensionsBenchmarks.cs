using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class StringViewExtensionsBenchmarks
{
    private const int BatchSize = 64;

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

    private byte[] _utf8SingleSpaceCsv = null!;
    private string _utf16MixedCsv = null!;
    private byte[] _utf8MixedCsv = null!;

    private byte[] _utf8CyrillicWsLate193 = null!;
    private byte[] _destBytes512 = null!;
    private byte[] _destBytes120 = null!;
    private byte[] _destBytes16 = null!;

    private char[] _utf16Ascii257 = null!;
    private char[] _utf16ValidSurrogates257 = null!;
    private char[] _utf16LoneSurrogateLate257 = null!;

    [GlobalSetup]
    public void Setup()
    {
        var coreAscii129 = TestData.GetString(129, Charset.Ascii);
        var coreCyrillic95 = TestData.GetString(95, Charset.Cyrillic); // 95 chars = 190 UTF-8 bytes

        _utf8CleanAscii129 = Encoding.UTF8.GetBytes(coreAscii129);
        _utf8AsciiTrim137 = Encoding.UTF8.GetBytes("   \t\n" + coreAscii129 + "\r\n ");
        _utf8UnicodeTrim195 = Encoding.UTF8.GetBytes("\u00A0\u2003" + coreCyrillic95[..93] + "\u3000 ");

        // 64-item shuffled heterogeneous Trim batch (clean, single-space, multi-ASCII-ws, Unicode-ws, all-ws, empty)
        _utf8TrimBatch64 = new byte[BatchSize][];
        _utf16TrimBatch64 = new string[BatchSize];
        uint rng = 0xA5A5F00Du;
        for (int i = 0; i < BatchSize; i++)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            int coreLen = 5 + (int)(rng % 67);
            string core = (rng & 4) == 0
                ? TestData.GetString(coreLen, Charset.Ascii)
                : TestData.GetString(coreLen / 2 + 1, Charset.Cyrillic);

            string item = (rng % 6) switch
            {
                0 => core, // Clean both ends
                1 => " " + core + " ", // Single ASCII space
                2 => "   \t\r\n" + core + " \n\t  ", // Multi-ASCII whitespace
                3 => "\u00A0\u2003" + core + "\u202F\u3000", // Multi-byte Unicode whitespace
                4 => "   " + core, // Leading whitespace only, clean tail
                _ => (i & 1) == 0 ? string.Empty : " \t\u00A0\u2003 ", // Empty or all-whitespace
            };

            _utf16TrimBatch64[i] = item;
            _utf8TrimBatch64[i] = Encoding.UTF8.GetBytes(item);
        }

        _utf8Ascii129 = Encoding.UTF8.GetBytes(coreAscii129);
        _utf8Ascii129Upper = Encoding.UTF8.GetBytes(coreAscii129.ToUpperInvariant());

        // 257-byte late mismatch [256]: 200 identical bytes + 56 opposite-case ASCII letters + final byte mismatch
        var prefix200 = TestData.GetString(200, Charset.Ascii);
        const string letters56 = "abcdefghijklmnopqrstuvwxyzabcdefghijklmnopqrstuvwxyzabcd";
        _utf8Ascii257A = Encoding.UTF8.GetBytes(prefix200 + letters56 + "x");
        _utf8Ascii257BLateMismatch = Encoding.UTF8.GetBytes(prefix200 + letters56.ToUpperInvariant() + "y");

        // HTTP/kebab-case header with frequent single-byte separators ('-', ':', ' ', ';', '=') + late mismatch
        const string kebabBase = "x-amz-server-side-encryption-customer-algorithm: aes256-gcm-sha384; x-request-mode=strict-validation-v2; cache-control=no-transform-";
        _utf8HttpKebabA = Encoding.UTF8.GetBytes(kebabBase + "a");
        _utf8HttpKebabBUpperLateDiff = Encoding.UTF8.GetBytes(kebabBase.ToUpperInvariant() + "b");

        // 250 shared identical bytes + 6 case-differing letters + mismatch at [256]
        var shared250 = TestData.GetString(250, Charset.Ascii);
        _utf8SharedPrefix257A = Encoding.UTF8.GetBytes(shared250 + "abcdefg");
        _utf8SharedPrefix257BLateDiff = Encoding.UTF8.GetBytes(shared250 + "ABCDEFz");

        // Cyrillic 95 chars (190 B): opposite case for 94 chars, mismatch at final [94]th char
        _strCyrillic95A = coreCyrillic95[..94] + "а";
        _strCyrillic95BLateMismatch = coreCyrillic95[..94].ToUpperInvariant() + "я";
        _utf8Cyrillic190A = Encoding.UTF8.GetBytes(_strCyrillic95A);
        _utf8Cyrillic190BLateMismatch = Encoding.UTF8.GetBytes(_strCyrillic95BLateMismatch);

        _utf8MixedHttp512 = Encoding.UTF8.GetBytes(
            "HTTP/1.1 200 OK\r\nContent-Type: application/json; charset=utf-8\r\nX-Payload: " + coreCyrillic95 + " \uD83D\uDE80\uD83D\uDD25\uD83C\uDF89 " + coreCyrillic95);

        // > 4 KB mixed UTF-8 document with 15-char Cyrillic+Emoji prefix & suffix failing on the final character
        var body4KB = string.Concat(Enumerable.Repeat("Segment_Привет_世界_\uD83D\uDE80\uD83D\uDD25_0123456789;", 90));
        const string docPrefix = "🚀ЗаголовокДок_А";
        const string docSuffix = "_ПодвалДок🎉Конец";
        _utf8LargeDoc4KB = Encoding.UTF8.GetBytes(docPrefix + body4KB + docSuffix);
        _utf8CyrillicPrefix15LateMismatch = Encoding.UTF8.GetBytes("🚀ЗАГОЛОВОКДОК_Б");
        _utf8CyrillicSuffix15LateMismatch = Encoding.UTF8.GetBytes("_ПОДВАЛДОК🎉КОНЕЧ");

        // IndexOf with frequent false-positive lead letters ('s'/'S') before matching at index 244 of 257
        var falseLeads = string.Concat(Enumerable.Repeat("s_skip_S_hit_", 19))[..244];
        _utf8AsciiFalseLeads257 = Encoding.UTF8.GetBytes(falseLeads + "sharpffi_end!");
        _utf8AsciiNeedle13Upper = Encoding.UTF8.GetBytes("SHARPFFI_END!");
        _utf8CyrillicNeedle9Upper = Encoding.UTF8.GetBytes(coreCyrillic95.Substring(80, 9).ToUpperInvariant());

        _utf8SingleSpaceCsv = Encoding.UTF8.GetBytes(" alpha , beta , , gamma , delta , epsilon , zeta , eta , theta , iota , kappa ");
        _utf16MixedCsv = "alpha, beta ,  ,\tgamma\u00A0,clean_token, \u2003delta ,epsilon,  zeta\r\n,eta,\u3000,theta_end";
        _utf8MixedCsv = Encoding.UTF8.GetBytes(_utf16MixedCsv);

        _utf8CyrillicWsLate193 = Encoding.UTF8.GetBytes(coreCyrillic95 + "\u2003");
        _destBytes512 = new byte[512];
        _destBytes120 = new byte[120]; // >= 95 chars, but < 190 UTF-8 bytes!
        _destBytes16 = new byte[16];   // < 95 chars

        _utf16Ascii257 = TestData.GetString(257, Charset.Ascii).ToCharArray();
        _utf16ValidSurrogates257 = TestData.GetString(257, Charset.MixedUnicode).ToCharArray();
        _utf16LoneSurrogateLate257 = (char[])_utf16ValidSurrogates257.Clone();
        // Place an unpaired high surrogate right near the end [254] followed by ASCII '!'
        _utf16LoneSurrogateLate257[253] = 'A';
        _utf16LoneSurrogateLate257[254] = '\uD83D';
        _utf16LoneSurrogateLate257[255] = '!';
        _utf16LoneSurrogateLate257[256] = 'Z';
    }

    // --- a) Trim: Clean vs Padded vs 64-Item Heterogeneous Batch ---

    [Benchmark]
    public int Utf8_Trim_CleanAscii_129()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CleanAscii129).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_AsciiWhitespace_137()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiTrim137).Trim().Length;

    [Benchmark]
    public int Utf8_Trim_UnicodeWhitespace_195()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8UnicodeTrim195).Trim().Length;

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

    // --- b) StringComparison: Full Match vs Late [N-1] Mismatch, Kebab Headers & 4KB Affixes ---

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Ascii_129()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).Equals(_utf8Ascii129Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_LateMismatch_257()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii257A).Equals(_utf8Ascii257BLateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Equals_OrdinalIgnoreCase_Cyrillic_LateMismatch()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).Equals(_utf8Cyrillic190BLateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf16_Equals_OrdinalIgnoreCase_Cyrillic_LateMismatch()
        => ReadOnlyUtf16StringView.FromUtf16Span(_strCyrillic95A).Equals(_strCyrillic95BLateMismatch.AsSpan(), StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_Ascii_Contiguous_129()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).CompareTo(_utf8Ascii129Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_HttpHeaders_Kebab_135()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8HttpKebabA).CompareTo(_utf8HttpKebabBUpperLateDiff, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_CompareTo_OrdinalIgnoreCase_SharedPrefix_LateDiff_257()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8SharedPrefix257A).CompareTo(_utf8SharedPrefix257BLateDiff, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_MixedUtf8_AsciiPrefix()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8MixedHttp512).StartsWith("http/1.1 200 "u8, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_StartsWith_OrdinalIgnoreCase_Large4KB_CyrillicLateMismatch()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LargeDoc4KB).StartsWith(_utf8CyrillicPrefix15LateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_EndsWith_OrdinalIgnoreCase_Large4KB_CyrillicLateMismatch()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8LargeDoc4KB).EndsWith(_utf8CyrillicSuffix15LateMismatch, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public int Utf8_IndexOf_OrdinalIgnoreCase_Ascii_FalseLeads_257()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8AsciiFalseLeads257).IndexOf(_utf8AsciiNeedle13Upper, StringComparison.OrdinalIgnoreCase);

    [Benchmark]
    public bool Utf8_Contains_OrdinalIgnoreCase_Cyrillic_NearEnd()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).Contains(_utf8CyrillicNeedle9Upper, StringComparison.OrdinalIgnoreCase);

    // --- c) Split & TrimEntries: Single-Space CSV vs Heterogeneous Mixed CSV ---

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

    // --- d) Case Conversion (Success vs DestinationTooSmall -1) & .NET 11 APIs ---

    [Benchmark]
    public int Utf8_ToLowerInvariant_Ascii_129()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Ascii129).ToLowerInvariant(_destBytes512);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_190()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes512);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_DestTooSmall_16()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes16);

    [Benchmark]
    public int Utf8_ToUpperInvariant_Cyrillic_DestTooSmall_120()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperInvariant(_destBytes120);

#if NET11_0_OR_GREATER
    [Benchmark]
    public int Utf8_ToUpperOrdinal_Cyrillic_190()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8Cyrillic190A).ToUpperOrdinal(_destBytes512);

    [Benchmark]
    public int Utf8_IndexOfAnyWhiteSpace_Cyrillic_Late_193()
        => ReadOnlyUtf8StringView.FromUtf8Span(_utf8CyrillicWsLate193).IndexOfAnyWhiteSpace();
#endif

    // --- e) UTF-16 Surrogate Validation (.NET 11 Utf16.IsValid vs .NET 10 Utf16ValidationHelper) ---

    [Benchmark]
    public bool Utf16_IsValidUtf16_Ascii_257()
        => ReadOnlyUtf16StringView.FromUtf16Span(_utf16Ascii257).IsValidUtf16;

    [Benchmark]
    public bool Utf16_IsValidUtf16_ValidSurrogates_Mixed_257()
        => ReadOnlyUtf16StringView.FromUtf16Span(_utf16ValidSurrogates257).IsValidUtf16;

    [Benchmark]
    public bool Utf16_IsValidUtf16_LoneSurrogate_Late_257()
        => ReadOnlyUtf16StringView.FromUtf16Span(_utf16LoneSurrogateLate257).IsValidUtf16;
}
