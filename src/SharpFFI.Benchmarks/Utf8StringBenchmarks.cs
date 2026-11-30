using System.Buffers;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class Utf8StringBenchmarks
{
    [Params(16, 256)]
    public int Length;

    private string _str = null!;
    private string _halfStrA = null!;
    private string _halfStrB = null!;

    private byte[] _utf8Bytes = null!;
    private byte* _nullTermPtr;

    private Utf8String _utf8Str1;
    private Utf8String _utf8StrSameRef;
    private Utf8String _utf8Str2;
    private Utf8String _halfUtf8A;
    private Utf8String _halfUtf8B;

    [GlobalSetup]
    public void Setup()
    {
        _str = TestData.GetString(Length, Charset.Ascii);
        int half = Length / 2;
        _halfStrA = _str[..half];
        _halfStrB = _str[half..];

        _utf8Bytes = Encoding.UTF8.GetBytes(_str);

        _nullTermPtr = (byte*)NativeMemory.Alloc((nuint)(_utf8Bytes.Length + 1));
        _utf8Bytes.AsSpan().CopyTo(new Span<byte>(_nullTermPtr, _utf8Bytes.Length));
        _nullTermPtr[_utf8Bytes.Length] = 0;

        _utf8Str1 = Utf8String.FromUtf8Span(_utf8Bytes);
        _utf8StrSameRef = _utf8Str1;
        _utf8Str2 = Utf8String.FromUtf8Span(_utf8Bytes);

        _halfUtf8A = Utf8String.FromString(_halfStrA);
        _halfUtf8B = Utf8String.FromString(_halfStrB);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_nullTermPtr != null)
        {
            NativeMemory.Free(_nullTermPtr);
            _nullTermPtr = null;
        }
    }

    [Benchmark]
    public Utf8String FromString() => Utf8String.FromString(_str);

    [Benchmark]
    public byte[] Baseline_EncodingUtf8_GetBytes() => Encoding.UTF8.GetBytes(_str);

    [Benchmark]
    public Utf8String FromUtf8Span() => Utf8String.FromUtf8Span(_utf8Bytes);

    [Benchmark]
    public Utf8String FromPointer() => Utf8String.FromPointer(_nullTermPtr);

    [Benchmark]
    public Utf8String Create_SpanAction()
        => Utf8String.Create(_utf8Bytes.Length, _utf8Bytes, static (span, src) => src.AsSpan().CopyTo(span));

    [Benchmark]
    public Utf8String Concat_Utf8String() => Utf8String.Concat(_halfUtf8A, _halfUtf8B);

    [Benchmark]
    public string Baseline_StringConcat() => string.Concat(_halfStrA, _halfStrB);

    [Benchmark]
    public int Span_PropertyAccess()
    {
        var span = _utf8Str1.Span;
        return span.Length + span[0];
    }

    [Benchmark]
    public int Pin_Fixed_GetPinnableReference()
    {
        var s = _utf8Str1;
        fixed (byte* p = s)
        {
            return *p + p[s.Length];
        }
    }

    [Benchmark]
    public bool Equals_SameReference() => _utf8Str1.Equals(_utf8StrSameRef);

    [Benchmark]
    public bool Equals_DifferentReference() => _utf8Str1.Equals(_utf8Str2);

    [Benchmark]
    public int GetHashCode_Utf8String() => _utf8Str1.GetHashCode();
}
