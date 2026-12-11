using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[InlineUtf8CString(64)]
public readonly partial struct BenchInlineUtf8Str64;

[InlineUtf8CString(64)]
public partial struct BenchMutableInlineUtf8Str64;

[InlineUtf8CString(256)]
public readonly partial struct BenchInlineUtf8Str256;

[InlineUtf8CString(256)]
public partial struct BenchMutableInlineUtf8Str256;

[InlineUtf16CString(64)]
public readonly partial struct BenchInlineUtf16Str64;

[InlineUtf16CString(64)]
public partial struct BenchMutableInlineUtf16Str64;

[MemoryDiagnoser]
public unsafe class InlineCStringBenchmarks
{
    private const int BatchSize = 64;

    private string _str12Ascii = null!;
    private string _str20Ascii = null!;
    private string _str24Ascii = null!;
    private string _str24Cyrillic = null!;
    private string _str36CyrillicOverflow64 = null!;
    private string _str95Mixed = null!;

    private byte[] _utf8Bytes29Odd = null!;
    private byte[] _utf8Bytes72Cyrillic = null!;
    private byte[] _utf8Bytes95EmojiBoundary = null!;
    private byte[] _utf8Bytes300Overflow256 = null!;
    private byte[] _tagUtf8 = null!;

    private byte* _nativeUtf8Ptr29;
    private char* _nativeUtf16Ptr24;
    private ReadOnlyUtf8CString _roUtf8CString29;
    private ReadOnlyUtf16CString _roUtf16CString24;

    private BenchMutableInlineUtf8Str64 _mutUtf8_64;
    private BenchMutableInlineUtf8Str256 _mutUtf8_256;
    private BenchMutableInlineUtf16Str64 _mutUtf16_64 = default;

    private BenchInlineUtf8Str64 _roInlineUtf8_55A;
    private BenchInlineUtf8Str64 _roInlineUtf8_55Mismatch0;
    private BenchInlineUtf8Str64 _roInlineUtf8_55MismatchLast;

    private string[] _heterogeneousBatch64 = null!;
    private int _id;

    [GlobalSetup]
    public void Setup()
    {
        _str12Ascii = TestData.GetString(12, Charset.Ascii);
        _str20Ascii = TestData.GetString(20, Charset.Ascii); // 20 * 3 = 60 <= 63 (skips GetByteCount)
        _str24Ascii = TestData.GetString(24, Charset.Ascii); // 24 * 3 = 72 > 63 (triggers GetByteCount on pure ASCII!)
        _str24Cyrillic = TestData.GetString(24, Charset.Cyrillic); // 48 UTF-8 bytes <= 63, triggers GetByteCount
        _str36CyrillicOverflow64 = TestData.GetString(36, Charset.Cyrillic); // 36 <= 63 chars, 72 UTF-8 bytes > 63 (overflows after GetByteCount)
        _str95Mixed = TestData.GetString(95, Charset.MixedUnicode);

        _utf8Bytes29Odd = Encoding.UTF8.GetBytes(TestData.GetString(29, Charset.Ascii));
        _utf8Bytes72Cyrillic = Encoding.UTF8.GetBytes(_str36CyrillicOverflow64); // 72 UTF-8 bytes -> 36 chars <= 63 (72 > 63 triggers GetCharCount!)

        // Place a 4-byte emoji (F0 9F 9A 80) straddling index 61..64 so slicing at MaxByteLength = 63 splits the rune in half
        var boundaryBuilder = new StringBuilder(80);
        boundaryBuilder.Append('a', 61);
        boundaryBuilder.Append("\uD83D\uDE80"); // bytes 61, 62, 63, 64 -> [..63] leaves 2 incomplete lead/continuation bytes
        boundaryBuilder.Append(TestData.GetString(20, Charset.MixedUnicode));
        _utf8Bytes95EmojiBoundary = Encoding.UTF8.GetBytes(boundaryBuilder.ToString());

        _utf8Bytes300Overflow256 = Encoding.UTF8.GetBytes(TestData.GetString(300, Charset.Ascii));
        _tagUtf8 = "vk_1_4"u8.ToArray();
        _id = 42;

        _nativeUtf8Ptr29 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes29Odd.Length + 1), 64);
        _utf8Bytes29Odd.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr29, _utf8Bytes29Odd.Length));
        _nativeUtf8Ptr29[_utf8Bytes29Odd.Length] = 0;
        _roUtf8CString29 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr29);

        _nativeUtf16Ptr24 = (char*)NativeMemory.AlignedAlloc((nuint)((_str24Ascii.Length + 1) * sizeof(char)), 64);
        _str24Ascii.AsSpan().CopyTo(new Span<char>(_nativeUtf16Ptr24, _str24Ascii.Length));
        _nativeUtf16Ptr24[_str24Ascii.Length] = '\0';
        _roUtf16CString24 = ReadOnlyUtf16CString.FromPointer(_nativeUtf16Ptr24);

        string str55 = TestData.GetString(55, Charset.Ascii);
        char[] mismatch0Chars = str55.ToCharArray();
        mismatch0Chars[0] = '~';
        char[] mismatchLastChars = str55.ToCharArray();
        mismatchLastChars[54] = '~';

        _roInlineUtf8_55A = BenchInlineUtf8Str64.FromString(str55);
        _roInlineUtf8_55Mismatch0 = BenchInlineUtf8Str64.FromUtf16Span(mismatch0Chars);
        _roInlineUtf8_55MismatchLast = BenchInlineUtf8Str64.FromUtf16Span(mismatchLastChars);

        // Deterministic shuffled 64-element batch defeating branch predictors:
        // mixes empty, short ASCII (<=21), medium ASCII (>21 hitting GetByteCount), Cyrillic/Mixed fitting, embedded '\0', and overflows.
        var rng = new Random(20260412);
        _heterogeneousBatch64 = new string[BatchSize];
        for (int i = 0; i < BatchSize; i++)
        {
            _heterogeneousBatch64[i] = (i % 8) switch
            {
                0 => string.Empty,
                1 => TestData.GetString(5 + (i % 15), Charset.Ascii),               // 5..19 ASCII (fast path: len * 3 <= 63)
                2 => TestData.GetString(22 + (i % 35), Charset.Ascii),              // 22..56 ASCII (2-pass: len * 3 > 63)
                3 => TestData.GetString(10 + (i % 18), Charset.Cyrillic),           // 10..27 Cyrillic (20..54 B, fits)
                4 => TestData.GetString(12 + (i % 14), Charset.MixedUnicode),       // MixedUnicode with emojis (fits)
                5 => TestData.GetString(14, Charset.Ascii) + "\0" + "ignored_tail", // Embedded null truncation
                6 => TestData.GetString(34 + (i % 12), Charset.Cyrillic),           // 34..45 Cyrillic (68..90 B -> false overflow!)
                _ => TestData.GetString(65 + (i % 30), Charset.Ascii)               // 65..94 ASCII (len > 63 -> immediate false!)
            };
        }

        // Deterministic shuffle with fixed seed so branch pattern is aperiodic
        rng.Shuffle(_heterogeneousBatch64);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_nativeUtf8Ptr29 != null)
        {
            NativeMemory.AlignedFree(_nativeUtf8Ptr29);
            _nativeUtf8Ptr29 = null;
        }

        if (_nativeUtf16Ptr24 != null)
        {
            NativeMemory.AlignedFree(_nativeUtf16Ptr24);
            _nativeUtf16Ptr24 = null;
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte Consume64(in BenchInlineUtf8Str64 value) => value.GetPinnableReference();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte Consume256(in BenchInlineUtf8Str256 value) => value.GetPinnableReference();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static char ConsumeUtf16_64(in BenchInlineUtf16Str64 value) => value.GetPinnableReference();

    // 1. Tail-clearing tax (buffer[bytesWritten..].Clear()) & struct-return NRVO check (64B vs 256B vs in-place SetString)
    [Benchmark]
    public byte Utf8_64_FromString_Short12_Ascii()
    {
        var s = BenchInlineUtf8Str64.FromString(_str12Ascii);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_256_FromString_Short12_Ascii()
    {
        var s = BenchInlineUtf8Str256.FromString(_str12Ascii);
        return Consume256(in s);
    }

    [Benchmark]
    public byte Utf8_256_Mutable_SetString_Short12_Ascii()
    {
        _mutUtf8_256.SetString(_str12Ascii);
        return _mutUtf8_256.GetPinnableReference();
    }

    // 2. Pessimistic len * 3 > maxByteLength (63) threshold in InlineCStringHelper.WriteUtf8FromUtf16
    [Benchmark]
    public byte Utf8_64_FromString_20Ascii_FastBound()
    {
        var s = BenchInlineUtf8Str64.FromString(_str20Ascii);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromString_24Ascii_TwoPassCliff()
    {
        var s = BenchInlineUtf8Str64.FromString(_str24Ascii);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromString_24Cyrillic_TwoPass()
    {
        var s = BenchInlineUtf8Str64.FromString(_str24Cyrillic);
        return Consume64(in s);
    }

    // 3. Overflow failure cost (GetByteCount + result = default full-struct zeroing) & rune-safe Truncated factories
    [Benchmark]
    public bool Utf8_64_TryFromString_36Cyrillic_OverflowFalse()
    {
        bool ok = BenchInlineUtf8Str64.TryFromString(_str36CyrillicOverflow64, out var s);
        return ok ^ (Consume64(in s) != 0);
    }

    [Benchmark]
    public bool Utf8_256_TryFromUtf8Span_300B_OverflowFalse()
    {
        bool ok = BenchInlineUtf8Str256.TryFromUtf8Span(_utf8Bytes300Overflow256, out var s);
        return ok ^ (Consume256(in s) != 0);
    }

    [Benchmark]
    public byte Utf8_64_FromStringTruncated_95Mixed()
    {
        var s = BenchInlineUtf8Str64.FromStringTruncated(_str95Mixed);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromUtf8SpanTruncated_SplitEmojiBoundary()
    {
        var s = BenchInlineUtf8Str64.FromUtf8SpanTruncated(_utf8Bytes95EmojiBoundary);
        return Consume64(in s);
    }

    // 4. Odd-length UTF-8 spans, cross-encoding CString factories (redundant null-scans), and UTF-16 inline C-strings
    [Benchmark]
    public byte Utf8_64_FromUtf8Span_29B_OddLength()
    {
        var s = BenchInlineUtf8Str64.FromUtf8Span(_utf8Bytes29Odd);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromUtf8CString_29B_DoubleNullScan()
    {
        var s = BenchInlineUtf8Str64.FromUtf8CString(_roUtf8CString29);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromUtf16CString_24Ascii_QuadPass()
    {
        var s = BenchInlineUtf8Str64.FromUtf16CString(_roUtf16CString24);
        return Consume64(in s);
    }

    [Benchmark]
    public char Utf16_64_FromString_Short12_Ascii()
    {
        var s = BenchInlineUtf16Str64.FromString(_str12Ascii);
        return ConsumeUtf16_64(in s);
    }

    [Benchmark]
    public char Utf16_64_FromUtf8Span_72BCyrillic_TwoPassCliff()
    {
        var s = BenchInlineUtf16Str64.FromUtf8Span(_utf8Bytes72Cyrillic);
        return ConsumeUtf16_64(in s);
    }

    // 5. Zero-alloc InterpolatedStringHandlers (fitting vs overflow full-buffer Clear)
    [Benchmark]
    public int Utf8_64_Interpolated_TryWrite_Fits()
    {
        ReadOnlySpan<byte> tag = _tagUtf8;
        _mutUtf8_64.TryWrite(CultureInfo.InvariantCulture, $"dev_{_id}_{tag}", out int written);
        return written;
    }

    [Benchmark]
    public int Utf8_64_Interpolated_TryWrite_OverflowFalse()
    {
        _mutUtf8_64.TryWrite(CultureInfo.InvariantCulture, $"overflow_{_str95Mixed}_{_id}", out int written);
        return written + _mutUtf8_64.GetPinnableReference();
    }

    [Benchmark]
    public int Utf16_64_Interpolated_TryWrite_Fits()
    {
        _mutUtf16_64.TryWrite(CultureInfo.InvariantCulture, $"slot_{_id}_{_str12Ascii}", out int written);
        return written;
    }

    // 6. On-demand Length scan, Equals [0] short-circuit vs [N-1] tail mismatch, and anti-predictor heterogeneous batch
    [Benchmark]
    public int Utf8_64_LengthScan_55B() => _roInlineUtf8_55A.Length;

    [Benchmark]
    public bool Utf8_64_Equals_FirstByteMismatch_55B() => _roInlineUtf8_55A.Equals(in _roInlineUtf8_55Mismatch0);

    [Benchmark]
    public bool Utf8_64_Equals_LastByteMismatch_55B() => _roInlineUtf8_55A.Equals(in _roInlineUtf8_55MismatchLast);

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Utf8_64_Batch_Heterogeneous_TrySetUtf16()
    {
        string[] batch = _heterogeneousBatch64;
        int succeeded = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            if (_mutUtf8_64.TrySetUtf16Span(batch[i]))
                succeeded++;
        }

        return succeeded + _mutUtf8_64.GetPinnableReference();
    }
}
