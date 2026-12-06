using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class Utf8StringBenchmarks
{
    private const int BatchSize = 64;

    private string _strAscii29 = null!;
    private string _strMixed95 = null!;
    private string _halfStr129 = null!;
    private string _halfStr128 = null!;

    private byte[] _utf8Bytes29 = null!;
    private byte[] _utf8Bytes257 = null!;
    private byte[] _utf8Bytes257LateDiff = null!;

    private byte* _rawUtf8Alloc;
    private byte* _unalignedUtf8Ptr95;
    private char* _rawUtf16Alloc;
    private char* _unalignedUtf16Ptr95;

    private Utf8String _utf8Str257;
    private Utf8String _utf8Str257SameRef;
    private Utf8String _utf8Str257Copy;
    private Utf8String _utf8Str257LateMismatch;
    private Utf8String _utf8Str33;
    private Utf8String _utf8StrMixed95;
    private Utf8String _halfUtf8_129;
    private Utf8String _halfUtf8_128;

    private Utf8String[] _eqLeftBatch64 = null!;
    private Utf8String[] _eqRightBatch64 = null!;
    private Utf8String[] _hashBatch64 = null!;

    [GlobalSetup]
    public void Setup()
    {
        // Awkward non-power-of-two lengths hitting SIMD lane tails (29 < 32, 33 = 32+1, 95 = 96-1, 257 = 256+1)
        _strAscii29 = TestData.GetString(29, Charset.Ascii);
        _strMixed95 = TestData.GetString(95, Charset.MixedUnicode);

        var str257 = TestData.GetString(257, Charset.Ascii);
        _halfStr129 = str257[..129];
        _halfStr128 = str257[129..];

        _utf8Bytes29 = Encoding.UTF8.GetBytes(_strAscii29);
        _utf8Bytes257 = Encoding.UTF8.GetBytes(str257);
        _utf8Bytes257LateDiff = (byte[])_utf8Bytes257.Clone();
        _utf8Bytes257LateDiff[^1] ^= 0x01; // Late mismatch at final byte [256]

        // Unaligned (+1) null-terminated UTF-8 pointer of awkward length 95 B
        var utf8Ascii95 = TestData.GetUtf8Bytes(95, Charset.Ascii);
        _rawUtf8Alloc = (byte*)NativeMemory.Alloc((nuint)(utf8Ascii95.Length + 8));
        _unalignedUtf8Ptr95 = _rawUtf8Alloc + 1;
        utf8Ascii95.AsSpan().CopyTo(new Span<byte>(_unalignedUtf8Ptr95, utf8Ascii95.Length));
        _unalignedUtf8Ptr95[utf8Ascii95.Length] = 0;

        // Unaligned (+1 char = +2 bytes) null-terminated UTF-16 pointer of 95 mixed Unicode chars
        _rawUtf16Alloc = (char*)NativeMemory.Alloc((nuint)((_strMixed95.Length + 8) * sizeof(char)));
        _unalignedUtf16Ptr95 = _rawUtf16Alloc + 1;
        _strMixed95.AsSpan().CopyTo(new Span<char>(_unalignedUtf16Ptr95, _strMixed95.Length));
        _unalignedUtf16Ptr95[_strMixed95.Length] = '\0';

        _utf8Str257 = Utf8String.FromUtf8Span(_utf8Bytes257);
        _utf8Str257SameRef = _utf8Str257;
        _utf8Str257Copy = Utf8String.FromUtf8Span(_utf8Bytes257);
        _utf8Str257LateMismatch = Utf8String.FromUtf8Span(_utf8Bytes257LateDiff);
        _utf8Str33 = Utf8String.FromUtf8Span(TestData.GetUtf8Bytes(33, Charset.Ascii));
        _utf8StrMixed95 = Utf8String.FromString(_strMixed95);

        _halfUtf8_129 = Utf8String.FromString(_halfStr129);
        _halfUtf8_128 = Utf8String.FromString(_halfStr128);

        // Deterministic shuffled 64-item batches to defeat branch prediction on length/switch/outcomes
        int[] awkwardLengths = [0, 1, 3, 4, 7, 8, 9, 13, 16, 17, 24, 29, 32, 33, 63, 65, 95, 129, 257];
        _hashBatch64 = new Utf8String[BatchSize];
        _eqLeftBatch64 = new Utf8String[BatchSize];
        _eqRightBatch64 = new Utf8String[BatchSize];

        uint rng = 0x9E3779B9u;
        for (int i = 0; i < BatchSize; i++)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            int len = awkwardLengths[(int)(rng % (uint)awkwardLengths.Length)];
            if (len == 0)
            {
                _hashBatch64[i] = (i & 1) == 0 ? default : Utf8String.Empty;
                _eqLeftBatch64[i] = default;
                _eqRightBatch64[i] = Utf8String.Empty;
                continue;
            }

            var raw = TestData.GetUtf8Bytes(len, (i & 3) == 0 ? Charset.Cyrillic : Charset.Ascii);
            raw[0] = (byte)('A' + (i % 26));
            var left = Utf8String.FromUtf8Span(raw);
            _hashBatch64[i] = left;
            _eqLeftBatch64[i] = left;

            switch (rng & 3)
            {
                case 0: // Same backing reference
                    _eqRightBatch64[i] = left;
                    break;
                case 1: // Distinct backing array, full match
                    _eqRightBatch64[i] = Utf8String.FromUtf8Span(raw);
                    break;
                case 2: // Distinct backing array, late mismatch at [N-1]
                    var lateDiff = (byte[])raw.Clone();
                    lateDiff[^1] ^= 0x01;
                    _eqRightBatch64[i] = Utf8String.FromUtf8Span(lateDiff);
                    break;
                default: // Different length
                    _eqRightBatch64[i] = Utf8String.FromUtf8Span(raw.AsSpan(0, raw.Length - 1));
                    break;
            }
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_rawUtf8Alloc != null)
        {
            NativeMemory.Free(_rawUtf8Alloc);
            _rawUtf8Alloc = null;
            _unalignedUtf8Ptr95 = null;
        }

        if (_rawUtf16Alloc != null)
        {
            NativeMemory.Free(_rawUtf16Alloc);
            _rawUtf16Alloc = null;
            _unalignedUtf16Ptr95 = null;
        }
    }

    [Benchmark]
    public Utf8String FromString_Ascii_29() => Utf8String.FromString(_strAscii29);

    [Benchmark]
    public byte[] Baseline_EncodingUtf8_GetBytes_Ascii_29() => Encoding.UTF8.GetBytes(_strAscii29);

    [Benchmark]
    public Utf8String FromString_MixedUnicode_95() => Utf8String.FromString(_strMixed95);

    [Benchmark]
    public byte[] Baseline_EncodingUtf8_GetBytes_MixedUnicode_95() => Encoding.UTF8.GetBytes(_strMixed95);

    [Benchmark]
    public Utf8String FromUtf8Span_29() => Utf8String.FromUtf8Span(_utf8Bytes29);

    [Benchmark]
    public Utf8String FromUtf8Span_257() => Utf8String.FromUtf8Span(_utf8Bytes257);

    [Benchmark]
    public Utf8String FromPointer_Unaligned_95() => Utf8String.FromPointer(_unalignedUtf8Ptr95);

    [Benchmark]
    public Utf8String FromUtf16Pointer_Unaligned_Mixed95() => Utf8String.FromUtf16Pointer(_unalignedUtf16Ptr95);

    [Benchmark]
    public Utf8String ToUtf8String_FromUtf16View_Mixed95()
        => ReadOnlyUtf16StringView.FromUtf16Span(_strMixed95).ToUtf8String();

    [Benchmark]
    public Utf8String Create_SpanAction_257()
        => Utf8String.Create(_utf8Bytes257.Length, _utf8Bytes257, static (span, src) => src.AsSpan().CopyTo(span));

    [Benchmark]
    public Utf8String Concat_Utf8String_Odd_129_128() => Utf8String.Concat(_halfUtf8_129, _halfUtf8_128);

    [Benchmark]
    public string Baseline_StringConcat_Odd_129_128() => string.Concat(_halfStr129, _halfStr128);

    [Benchmark]
    public int Span_PropertyAccess()
    {
        var span = _utf8Str257.Span;
        return span.Length + span[^1];
    }

    [Benchmark]
    public int Pin_Fixed_GetPinnableReference()
    {
        var s = _utf8Str257;
        fixed (byte* p = s)
        {
            return *p + p[s.Length];
        }
    }

    [Benchmark]
    public bool Equals_SameReference() => _utf8Str257.Equals(_utf8Str257SameRef);

    [Benchmark]
    public bool Equals_DifferentRef_FullMatch_257() => _utf8Str257.Equals(_utf8Str257Copy);

    [Benchmark]
    public bool Equals_DifferentRef_LateMismatch_257() => _utf8Str257.Equals(_utf8Str257LateMismatch);

    [Benchmark]
    public int CompareTo_DifferentRef_LateMismatch_257() => _utf8Str257.CompareTo(_utf8Str257LateMismatch);

    [Benchmark]
    public int Equals_Batch64_Heterogeneous()
    {
        var left = _eqLeftBatch64;
        var right = _eqRightBatch64;
        int matches = 0;
        for (int i = 0; i < left.Length; i++)
        {
            if (left[i].Equals(right[i]))
                matches++;
        }

        return matches;
    }

    [Benchmark]
    public int TryFormat_ToUtf16_RetrySmallBuffer_Mixed95()
    {
        Span<char> small = stackalloc char[16];
        if (_utf8StrMixed95.TryFormat(small, out var written))
            return written;

        Span<char> full = stackalloc char[128];
        return _utf8StrMixed95.TryFormat(full, out written) ? written : -1;
    }

    [Benchmark]
    public int GetHashCode_Boundary_33() => _utf8Str33.GetHashCode();

    [Benchmark]
    public int GetHashCode_Batch64_Heterogeneous()
    {
        var batch = _hashBatch64;
        int acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            acc ^= batch[i].GetHashCode();
        }

        return acc;
    }
}
