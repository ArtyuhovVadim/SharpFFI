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
    private const int EmbeddedNullOffset = 250;

    private static readonly int[] AwkwardLengths = [0, 1, 3, 4, 7, 8, 9, 13, 16, 17, 24, 29, 32, 33, 63, 65, 95, 129, 257];

    private string _strAscii29 = null!;
    private string _strMixed95 = null!;
    private string _str257EmbeddedNullAt250 = null!;
    private string _halfStr129 = null!;
    private string _halfStr128 = null!;

    private byte[] _utf8Bytes29 = null!;
    private byte[] _utf8BytesMixed95 = null!;
    private byte[] _utf8Bytes257 = null!;
    private byte[] _utf8Bytes257LateDiff = null!;
    private byte[] _utf8Bytes257EmbeddedNullAt250 = null!;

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
    private Utf8String _halfUtf8Left129;
    private Utf8String _halfUtf8Right128;

    private Utf8String[] _eqLeftBatch64 = null!;
    private Utf8String[] _eqRightBatch64 = null!;
    private Utf8String[] _hashBatch64 = null!;

    private static Utf8String CreateLateMismatchUtf8String(byte[] raw)
    {
        var lateDiff = (byte[])raw.Clone();
        lateDiff[^1] ^= 0x01;
        return Utf8String.FromUtf8Span(lateDiff);
    }

    [GlobalSetup]
    public void Setup()
    {
        _strAscii29 = TestData.GetString(29, Charset.Ascii);
        _strMixed95 = TestData.GetString(95, Charset.MixedUnicode);

        var str257 = TestData.GetString(257, Charset.Ascii);
        _halfStr129 = str257[..129];
        _halfStr128 = str257[129..];

        char[] embeddedNullChars257 = str257.ToCharArray();
        embeddedNullChars257[EmbeddedNullOffset] = '\0';
        _str257EmbeddedNullAt250 = new string(embeddedNullChars257);

        _utf8Bytes29 = Encoding.UTF8.GetBytes(_strAscii29);
        _utf8BytesMixed95 = Encoding.UTF8.GetBytes(_strMixed95);
        _utf8Bytes257 = Encoding.UTF8.GetBytes(str257);
        _utf8Bytes257LateDiff = (byte[])_utf8Bytes257.Clone();
        _utf8Bytes257LateDiff[^1] ^= 0x01;

        _utf8Bytes257EmbeddedNullAt250 = (byte[])_utf8Bytes257.Clone();
        _utf8Bytes257EmbeddedNullAt250[EmbeddedNullOffset] = 0;

        var utf8Ascii95 = TestData.GetUtf8Bytes(95, Charset.Ascii);
        _rawUtf8Alloc = (byte*)NativeMemory.Alloc((nuint)(utf8Ascii95.Length + 8));
        _unalignedUtf8Ptr95 = _rawUtf8Alloc + 1;
        utf8Ascii95.AsSpan().CopyTo(new Span<byte>(_unalignedUtf8Ptr95, utf8Ascii95.Length));
        _unalignedUtf8Ptr95[utf8Ascii95.Length] = 0;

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

        _halfUtf8Left129 = Utf8String.FromString(_halfStr129);
        _halfUtf8Right128 = Utf8String.FromString(_halfStr128);

        _hashBatch64 = new Utf8String[BatchSize];
        _eqLeftBatch64 = new Utf8String[BatchSize];
        _eqRightBatch64 = new Utf8String[BatchSize];

        uint rng = 0x9E3779B9u;
        for (int i = 0; i < BatchSize; i++)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            int len = AwkwardLengths[(int)(rng % (uint)AwkwardLengths.Length)];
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

            _eqRightBatch64[i] = (rng & 3) switch
            {
                0 => left,
                1 => Utf8String.FromUtf8Span(raw),
                2 => CreateLateMismatchUtf8String(raw),
                _ => Utf8String.FromUtf8Span(raw.AsSpan(0, raw.Length - 1))
            };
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
    public Utf8String FromString_EmbeddedNullAt250_257() => Utf8String.FromString(_str257EmbeddedNullAt250);

    [Benchmark]
    public Utf8String FromUtf8Span_29() => Utf8String.FromUtf8Span(_utf8Bytes29);

    [Benchmark]
    public Utf8String FromUtf8Span_257() => Utf8String.FromUtf8Span(_utf8Bytes257);

    [Benchmark]
    public Utf8String FromUtf8Span_EmbeddedNullAt250_257() => Utf8String.FromUtf8Span(_utf8Bytes257EmbeddedNullAt250);

    [Benchmark]
    public Utf8String FromPointer_Unaligned_95() => Utf8String.FromPointer(_unalignedUtf8Ptr95);

    [Benchmark]
    public Utf8String FromUtf16Pointer_Unaligned_Mixed95() => Utf8String.FromUtf16Pointer(_unalignedUtf16Ptr95);

    [Benchmark]
    public Utf8String ToUtf8String_FromUtf16View_Mixed95() => ReadOnlyUtf16StringView.FromUtf16Span(_strMixed95).ToUtf8String();

    [Benchmark]
    public Utf8String Create_SpanAction_257() => Utf8String.Create(_utf8Bytes257.Length, _utf8Bytes257, static (span, src) => src.AsSpan().CopyTo(span));

    [Benchmark]
    public Utf8String Concat_Utf8String_Odd_129_128() => Utf8String.Concat(_halfUtf8Left129, _halfUtf8Right128);

    [Benchmark]
    public string Baseline_StringConcat_Odd_129_128() => string.Concat(_halfStr129, _halfStr128);

    [Benchmark]
    public int Span_PropertyAccess()
    {
        var span = _utf8Str257.Span;
        return span.Length + span[^1];
    }

    [Benchmark]
    public int RangeSlice_View_257()
    {
        ReadOnlyUtf8StringView slice = _utf8Str257[13..^29];
        return slice.Length + slice[0] + slice[^1];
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
    public bool OperatorEquals_ReadOnlySpanByte_LateMismatch_257() => _utf8Str257 == (ReadOnlySpan<byte>)_utf8Bytes257LateDiff;

    [Benchmark]
    public bool OperatorEquals_ReadOnlySpanByte_FullMatch_Mixed95() => _utf8StrMixed95 == (ReadOnlySpan<byte>)_utf8BytesMixed95;

    [Benchmark]
    public bool OperatorEquals_Utf16View_ReadOnlySpanChar_Mixed95() => ReadOnlyUtf16StringView.FromPointerLength(_unalignedUtf16Ptr95, _strMixed95.Length) == _strMixed95.AsSpan();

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
            {
                matches++;
            }
        }

        return matches;
    }

    [Benchmark]
    public int TryFormat_ToUtf16_RetrySmallBuffer_Mixed95()
    {
        Span<char> small = stackalloc char[16];
        if (_utf8StrMixed95.TryFormat(small, out var written))
        {
            return written;
        }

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
