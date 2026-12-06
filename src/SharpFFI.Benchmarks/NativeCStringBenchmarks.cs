using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class NativeCStringBenchmarks
{
    // Odd non-power-of-two lengths hitting SIMD tails across short, medium, and 1KB+ regimes
    [Params(29, 135, 1031)]
    public int Length;

    private string _strAscii = null!;
    private string _strMixed = null!;
    private byte[] _utf8BytesMixed = null!;
    private string _embeddedNullNearTailStr = null!;

    private byte* _nativeUtf8MixedPtr;
    private char* _nativeUtf16MixedPtr;
    private ReadOnlyUtf8CString _roUtf8MixedCString;
    private ReadOnlyUtf16CString _roUtf16MixedCString;

    [GlobalSetup]
    public void Setup()
    {
        _strAscii = TestData.GetString(Length, Charset.Ascii);
        _strMixed = TestData.GetString(Length, Charset.MixedUnicode);
        _utf8BytesMixed = Encoding.UTF8.GetBytes(_strMixed);

        // Place embedded '\0' near the END (Length - 5) rather than near index 16 so IndexOf('\0') + transcode does real work proportional to Length
        char[] chars = _strMixed.ToCharArray();
        chars[Math.Max(0, chars.Length - 5)] = '\0';
        _embeddedNullNearTailStr = new string(chars);

        _nativeUtf8MixedPtr = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8BytesMixed.Length + 1), 64);
        _utf8BytesMixed.AsSpan().CopyTo(new Span<byte>(_nativeUtf8MixedPtr, _utf8BytesMixed.Length));
        _nativeUtf8MixedPtr[_utf8BytesMixed.Length] = 0;
        _roUtf8MixedCString = ReadOnlyUtf8CString.FromPointer(_nativeUtf8MixedPtr);

        _nativeUtf16MixedPtr = (char*)NativeMemory.AlignedAlloc((nuint)((_strMixed.Length + 1) * sizeof(char)), 64);
        _strMixed.AsSpan().CopyTo(new Span<char>(_nativeUtf16MixedPtr, _strMixed.Length));
        _nativeUtf16MixedPtr[_strMixed.Length] = '\0';
        _roUtf16MixedCString = ReadOnlyUtf16CString.FromPointer(_nativeUtf16MixedPtr);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_nativeUtf8MixedPtr != null)
        {
            NativeMemory.AlignedFree(_nativeUtf8MixedPtr);
            _nativeUtf8MixedPtr = null;
        }

        if (_nativeUtf16MixedPtr != null)
        {
            NativeMemory.AlignedFree(_nativeUtf16MixedPtr);
            _nativeUtf16MixedPtr = null;
        }
    }

    [Benchmark]
    public int NativeUtf8_FromString_Ascii()
    {
        using var s = NativeUtf8CString.FromString(_strAscii);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf8_FromString_MixedUnicode()
    {
        using var s = NativeUtf8CString.FromString(_strMixed);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf8_FromUtf8Span_MixedUnicode()
    {
        using var s = NativeUtf8CString.FromUtf8Span(_utf8BytesMixed);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf8_FromUtf8CString_DoubleNullScan()
    {
        using var s = NativeUtf8CString.FromUtf8CString(_roUtf8MixedCString);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf8_FromUtf16CString_CrossEncode()
    {
        using var s = NativeUtf8CString.FromUtf16CString(_roUtf16MixedCString);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf16_FromUtf8CString_CrossDecode()
    {
        using var s = NativeUtf16CString.FromUtf8CString(_roUtf8MixedCString);
        return s.Length;
    }

    [Benchmark]
    public int NativeUtf8_EmbeddedNullNearTail()
    {
        using var s = NativeUtf8CString.FromString(_embeddedNullNearTailStr);
        return s.Length;
    }
}
