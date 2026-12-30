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

[InlineUtf8CString(512)]
public partial struct BenchMutableInlineUtf8Str512;

[InlineUtf16CString(64)]
public readonly partial struct BenchInlineUtf16Str64;

[InlineUtf16CString(64)]
public partial struct BenchMutableInlineUtf16Str64;

[MemoryDiagnoser]
public unsafe class InlineCStringBenchmarks
{
    private const int BatchSize = 64;
    private const int Inline55Length = 55;

    private string? _nullString;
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

    private BenchMutableInlineUtf8Str64 _mutUtf8Str64;
    private BenchMutableInlineUtf8Str256 _mutUtf8Str256;
    private BenchMutableInlineUtf8Str512 _mutUtf8Str512;
    private BenchMutableInlineUtf16Str64 _mutUtf16Str64;

    private BenchInlineUtf8Str64 _roInlineUtf8Str55A;
    private BenchInlineUtf8Str64 _roInlineUtf8Str55Mismatch0;
    private BenchInlineUtf8Str64 _roInlineUtf8Str55MismatchLast;
    private BenchInlineUtf16Str64 _roInlineUtf16Str24Cyrillic;

    private SpanFormattablePayload _spanOnlyShort24;
    private SpanFormattablePayload _spanOnlyPooled280;

    private string[] _heterogeneousBatch64 = null!;
    private int _id;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte Consume64(in BenchInlineUtf8Str64 value) => value.GetPinnableReference();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte Consume256(in BenchInlineUtf8Str256 value) => value.GetPinnableReference();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static char ConsumeUtf16Str64(in BenchInlineUtf16Str64 value) => value.GetPinnableReference();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryParseUtf8Span<T>(ReadOnlySpan<byte> utf8Text, out T result) where T : struct, IUtf8SpanParsable<T> => T.TryParse(utf8Text, null, out result);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryParseUtf16Span<T>(ReadOnlySpan<char> text, out T result) where T : struct, ISpanParsable<T> => T.TryParse(text, null, out result);

    [GlobalSetup]
    public void Setup()
    {
        _nullString = null;
        _str12Ascii = TestData.GetString(12, Charset.Ascii);
        _str20Ascii = TestData.GetString(20, Charset.Ascii);
        _str24Ascii = TestData.GetString(24, Charset.Ascii);
        _str24Cyrillic = TestData.GetString(24, Charset.Cyrillic);
        _str36CyrillicOverflow64 = TestData.GetString(36, Charset.Cyrillic);
        _str95Mixed = TestData.GetString(95, Charset.MixedUnicode);

        _utf8Bytes29Odd = Encoding.UTF8.GetBytes(TestData.GetString(29, Charset.Ascii));
        _utf8Bytes72Cyrillic = Encoding.UTF8.GetBytes(_str36CyrillicOverflow64);

        var boundaryBuilder = new StringBuilder(80);
        boundaryBuilder.Append('a', 61);
        boundaryBuilder.Append("\uD83D\uDE80");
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

        string str55 = TestData.GetString(Inline55Length, Charset.Ascii);
        char[] mismatch0Chars = str55.ToCharArray();
        mismatch0Chars[0] = '~';
        char[] mismatchLastChars = str55.ToCharArray();
        mismatchLastChars[Inline55Length - 1] = '~';

        _roInlineUtf8Str55A = BenchInlineUtf8Str64.FromString(str55);
        _roInlineUtf8Str55Mismatch0 = BenchInlineUtf8Str64.FromUtf16Span(mismatch0Chars);
        _roInlineUtf8Str55MismatchLast = BenchInlineUtf8Str64.FromUtf16Span(mismatchLastChars);
        _roInlineUtf16Str24Cyrillic = BenchInlineUtf16Str64.FromString(_str24Cyrillic);

        _spanOnlyShort24 = new SpanFormattablePayload(_str24Cyrillic);
        _spanOnlyPooled280 = new SpanFormattablePayload(TestData.GetString(240, Charset.Ascii) + TestData.GetString(40, Charset.Cyrillic));

        var rng = new Random(20260412);
        _heterogeneousBatch64 = new string[BatchSize];
        for (int i = 0; i < BatchSize; i++)
        {
            _heterogeneousBatch64[i] = (i % 8) switch
            {
                0 => string.Empty,
                1 => TestData.GetString(5 + (i % 15), Charset.Ascii),
                2 => TestData.GetString(22 + (i % 35), Charset.Ascii),
                3 => TestData.GetString(10 + (i % 18), Charset.Cyrillic),
                4 => TestData.GetString(12 + (i % 14), Charset.MixedUnicode),
                5 => TestData.GetString(14, Charset.Ascii) + "\0ignored_tail",
                6 => TestData.GetString(34 + (i % 12), Charset.Cyrillic),
                _ => TestData.GetString(65 + (i % 30), Charset.Ascii)
            };
        }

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
    public byte Utf8_256_FromString_Out_Short12_Ascii()
    {
        BenchInlineUtf8Str256.FromString(_str12Ascii, out var s);
        return Consume256(in s);
    }

    [Benchmark]
    [SkipLocalsInit]
    public byte Utf8_256_FromString_Short12_Ascii_SkipLocalsInit()
    {
        var s = BenchInlineUtf8Str256.FromString(_str12Ascii);
        return Consume256(in s);
    }

    [Benchmark]
    public byte Utf8_256_Mutable_SetString_Short12_Ascii()
    {
        _mutUtf8Str256.SetString(_str12Ascii);
        return _mutUtf8Str256.GetPinnableReference();
    }

    [Benchmark]
    public byte Utf8_64_FromString_Null_Empty()
    {
        var s = BenchInlineUtf8Str64.FromString(_nullString);
        return Consume64(in s);
    }

    [Benchmark]
    public char Utf16_64_FromString_Null_Empty()
    {
        var s = BenchInlineUtf16Str64.FromString(_nullString);
        return ConsumeUtf16Str64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromString_20Ascii_FastBound()
    {
        var s = BenchInlineUtf8Str64.FromString(_str20Ascii);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromString_24Ascii_ScratchPath()
    {
        var s = BenchInlineUtf8Str64.FromString(_str24Ascii);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromString_24Cyrillic_ScratchPath()
    {
        var s = BenchInlineUtf8Str64.FromString(_str24Cyrillic);
        return Consume64(in s);
    }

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

    [Benchmark]
    public byte Utf8_64_FromUtf8Span_29B_OddLength()
    {
        var s = BenchInlineUtf8Str64.FromUtf8Span(_utf8Bytes29Odd);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromUtf8CString_29B()
    {
        var s = BenchInlineUtf8Str64.FromUtf8CString(_roUtf8CString29);
        return Consume64(in s);
    }

    [Benchmark]
    public byte Utf8_64_FromUtf16CString_24Ascii()
    {
        var s = BenchInlineUtf8Str64.FromUtf16CString(_roUtf16CString24);
        return Consume64(in s);
    }

    [Benchmark]
    public char Utf16_64_FromString_Short12_Ascii()
    {
        var s = BenchInlineUtf16Str64.FromString(_str12Ascii);
        return ConsumeUtf16Str64(in s);
    }

    [Benchmark]
    public char Utf16_64_FromUtf8Span_72BCyrillic_ScratchPath()
    {
        var s = BenchInlineUtf16Str64.FromUtf8Span(_utf8Bytes72Cyrillic);
        return ConsumeUtf16Str64(in s);
    }

    [Benchmark]
    public byte Utf8_64_TryParse_Utf8Span_29B() => TryParseUtf8Span<BenchInlineUtf8Str64>(_utf8Bytes29Odd, out var parsed) ? Consume64(in parsed) : (byte)0;

    [Benchmark]
    public byte Utf8_64_TryParse_Utf16Span_24Cyrillic() => TryParseUtf16Span<BenchInlineUtf8Str64>(_str24Cyrillic.AsSpan(), out var parsed) ? Consume64(in parsed) : (byte)0;

    [Benchmark]
    public int Utf8_64_Interpolated_TryWrite_Fits()
    {
        ReadOnlySpan<byte> tag = _tagUtf8;
        _mutUtf8Str64.TryWrite(CultureInfo.InvariantCulture, $"dev_{_id}_{tag}", out int written);
        return written;
    }

    [Benchmark]
    public int Utf8_64_Interpolated_TryWrite_OverflowFalse()
    {
        _mutUtf8Str64.TryWrite(CultureInfo.InvariantCulture, $"overflow_{_str95Mixed}_{_id}", out int written);
        return written + _mutUtf8Str64.GetPinnableReference();
    }

    [Benchmark]
    public int Utf8_64_Interpolated_TryWrite_SpanFormattableOnly_StackScratch()
    {
        _mutUtf8Str64.TryWrite(CultureInfo.InvariantCulture, $"tag_{_id}_{_spanOnlyShort24}", out int written);
        return written + _mutUtf8Str64.GetPinnableReference();
    }

    [Benchmark]
    public int Utf8_512_Interpolated_TryWrite_SpanFormattableOnly_ArrayPoolFallback()
    {
        _mutUtf8Str512.TryWrite(CultureInfo.InvariantCulture, $"item_{_id}_{_spanOnlyPooled280}", out int written);
        return written + _mutUtf8Str512.GetPinnableReference();
    }

    [Benchmark]
    public int Utf16_64_Interpolated_TryWrite_Fits()
    {
        _mutUtf16Str64.TryWrite(CultureInfo.InvariantCulture, $"slot_{_id}_{_str12Ascii}", out int written);
        return written;
    }

    [Benchmark]
    public bool Utf8_64_TryFormat_Utf8_DestinationTooSmall()
    {
        Span<byte> small = stackalloc byte[16];
        return _roInlineUtf8Str55A.TryFormat(small, out int written) ^ (written == 0);
    }

    [Benchmark]
    public bool Utf8_64_TryFormat_Utf16_DestinationTooSmall()
    {
        Span<char> small = stackalloc char[24];
        return _roInlineUtf8Str55A.TryFormat(small, out int written) ^ (written == 0);
    }

    [Benchmark]
    public bool Utf16_64_TryFormat_Utf16_DestinationTooSmall()
    {
        Span<char> small = stackalloc char[8];
        return _roInlineUtf16Str24Cyrillic.TryFormat(small, out int written) ^ (written == 0);
    }

    [Benchmark]
    public bool Utf16_64_TryFormat_Utf8_DestinationTooSmall()
    {
        Span<byte> small = stackalloc byte[32];
        return _roInlineUtf16Str24Cyrillic.TryFormat(small, out int written) ^ (written == 0);
    }

    [Benchmark]
    public int Utf8_64_Indexer_O1_Edges() => _roInlineUtf8Str55A[0]
        + _roInlineUtf8Str55A[Inline55Length - 1]
        + _roInlineUtf8Str55A[BenchInlineUtf8Str64.MaxByteLength - 1]
        + _roInlineUtf16Str24Cyrillic[0]
        + _roInlineUtf16Str24Cyrillic[BenchInlineUtf16Str64.MaxCharLength - 1];

    [Benchmark]
    public int Utf8_64_Indexer_O1_ReadLoop_55B()
    {
        int sum = 0;
        for (int i = 0; i < Inline55Length; i++)
        {
            sum += _roInlineUtf8Str55A[i];
        }

        return sum;
    }

    [Benchmark]
    public int Utf8_64_LengthScan_55B() => _roInlineUtf8Str55A.Length;

    [Benchmark]
    public bool Utf8_64_Equals_FirstByteMismatch_55B() => _roInlineUtf8Str55A.Equals(in _roInlineUtf8Str55Mismatch0);

    [Benchmark]
    public bool Utf8_64_Equals_LastByteMismatch_55B() => _roInlineUtf8Str55A.Equals(in _roInlineUtf8Str55MismatchLast);

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Utf8_64_Batch_Heterogeneous_TrySetUtf16()
    {
        string[] batch = _heterogeneousBatch64;
        int succeeded = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            if (_mutUtf8Str64.TrySetUtf16Span(batch[i]))
            {
                succeeded++;
            }
        }

        return succeeded + _mutUtf8Str64.GetPinnableReference();
    }

    private readonly struct SpanFormattablePayload : ISpanFormattable
    {
        private readonly string _payload;

        public SpanFormattablePayload(string payload) => _payload = payload;

        public override string ToString() => _payload;

        public string ToString(string? format, IFormatProvider? formatProvider) => _payload;

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (!_payload.AsSpan().TryCopyTo(destination))
            {
                charsWritten = 0;
                return false;
            }

            charsWritten = _payload.Length;
            return true;
        }
    }
}
