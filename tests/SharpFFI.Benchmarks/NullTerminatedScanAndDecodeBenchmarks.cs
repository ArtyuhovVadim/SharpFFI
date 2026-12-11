using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class NullTerminatedScanAndDecodeBenchmarks
{
    // Odd non-power-of-two lengths hitting SIMD tails of 16B / 32B / 64B vectors
    [Params(29, 135, 1031)]
    public int Length;

    private byte* _utf8AlignedPtr;
    private byte* _utf8UnalignedBlock;
    private byte* _utf8MixedPtr;
    private char* _utf16AlignedPtr;

    private ReadOnlyUtf8CString _cstrAligned;
    private ReadOnlyUtf8CString _cstrUnalignedPlus1;
    private ReadOnlyUtf8CString _cstrMixed;
    private ReadOnlyUtf16CString _utf16CstrAligned;
    private NativeUtf8CString _nativeMixedStr = null!;

    [GlobalSetup]
    public void Setup()
    {
        string strAscii = TestData.GetString(Length, Charset.Ascii);
        byte[] utf8AsciiBytes = Encoding.UTF8.GetBytes(strAscii);

        string strMixed = TestData.GetString(Length, Charset.MixedUnicode);
        byte[] utf8MixedBytes = Encoding.UTF8.GetBytes(strMixed);

        // 64B-aligned UTF-8 native buffer
        _utf8AlignedPtr = (byte*)NativeMemory.AlignedAlloc((nuint)(utf8AsciiBytes.Length + 1), 64);
        utf8AsciiBytes.AsSpan().CopyTo(new Span<byte>(_utf8AlignedPtr, utf8AsciiBytes.Length));
        _utf8AlignedPtr[utf8AsciiBytes.Length] = 0;
        _cstrAligned = ReadOnlyUtf8CString.FromPointer(_utf8AlignedPtr);

        // Misaligned (base + 1) UTF-8 native buffer forcing scalar alignment prologue in IndexOfNullByte
        _utf8UnalignedBlock = (byte*)NativeMemory.AlignedAlloc((nuint)(utf8AsciiBytes.Length + 16), 64);
        utf8AsciiBytes.AsSpan().CopyTo(new Span<byte>(_utf8UnalignedBlock + 1, utf8AsciiBytes.Length));
        _utf8UnalignedBlock[1 + utf8AsciiBytes.Length] = 0;
        _cstrUnalignedPlus1 = ReadOnlyUtf8CString.FromPointer(_utf8UnalignedBlock + 1);

        // MixedUnicode UTF-8 native buffer (1B + 2B + 3B + 4B sequences) + cached-length NativeUtf8CString
        _utf8MixedPtr = (byte*)NativeMemory.AlignedAlloc((nuint)(utf8MixedBytes.Length + 1), 64);
        utf8MixedBytes.AsSpan().CopyTo(new Span<byte>(_utf8MixedPtr, utf8MixedBytes.Length));
        _utf8MixedPtr[utf8MixedBytes.Length] = 0;
        _cstrMixed = ReadOnlyUtf8CString.FromPointer(_utf8MixedPtr);
        _nativeMixedStr = NativeUtf8CString.FromUtf8Span(utf8MixedBytes);

        // 64B-aligned UTF-16 native buffer
        _utf16AlignedPtr = (char*)NativeMemory.AlignedAlloc((nuint)((strMixed.Length + 1) * sizeof(char)), 64);
        strMixed.AsSpan().CopyTo(new Span<char>(_utf16AlignedPtr, strMixed.Length));
        _utf16AlignedPtr[strMixed.Length] = '\0';
        _utf16CstrAligned = ReadOnlyUtf16CString.FromPointer(_utf16AlignedPtr);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_utf8AlignedPtr != null)
        {
            NativeMemory.AlignedFree(_utf8AlignedPtr);
            _utf8AlignedPtr = null;
        }

        if (_utf8UnalignedBlock != null)
        {
            NativeMemory.AlignedFree(_utf8UnalignedBlock);
            _utf8UnalignedBlock = null;
        }

        if (_utf8MixedPtr != null)
        {
            NativeMemory.AlignedFree(_utf8MixedPtr);
            _utf8MixedPtr = null;
        }

        _nativeMixedStr?.Dispose();
        _nativeMixedStr = null!;

        if (_utf16AlignedPtr != null)
        {
            NativeMemory.AlignedFree(_utf16AlignedPtr);
            _utf16AlignedPtr = null;
        }
    }

    [Benchmark]
    public int Utf8CString_AsReadOnlyView_Aligned() => _cstrAligned.AsReadOnlyView().Length;

    [Benchmark]
    public int Utf8CString_AsReadOnlyView_UnalignedPtrPlus1() => _cstrUnalignedPlus1.AsReadOnlyView().Length;

    [Benchmark]
    public int Utf16CString_AsReadOnlyView_Aligned() => _utf16CstrAligned.AsReadOnlyView().Length;

    [Benchmark]
    public string Utf8CString_ToString_Ascii_UnknownLength() => _cstrAligned.ToString();

    [Benchmark]
    public string Utf8CString_ToString_MixedUnicode_UnknownLength() => _cstrMixed.ToString();

    [Benchmark]
    public string NativeUtf8CString_ToString_MixedUnicode_KnownLength() => _nativeMixedStr.ToString();

    [Benchmark]
    public string? Baseline_Marshal_PtrToStringUTF8_MixedUnicode() => Marshal.PtrToStringUTF8((IntPtr)_cstrMixed.Pointer);

    [Benchmark]
    public string Utf16CString_ToString_MixedUnicode() => _utf16CstrAligned.ToString();

    [Benchmark]
    public string? Baseline_Marshal_PtrToStringUni_MixedUnicode() => Marshal.PtrToStringUni((IntPtr)_utf16CstrAligned.Pointer);
}
