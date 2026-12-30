using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class ScopedCStringBenchmarks
{
    // 29: odd short length (unaligned SIMD tail, 29 * 3 <= 255)
    // 135: 135 < 256 passes O(1) char-length check; Ascii (135B) fits on stack, MixedUnicode (270B > 255B) triggers AllocateFromUtf16Remainder!
    // 257: odd >256 length triggering direct AllocateFromUtf16, while Utf16Scoped.FromUtf8CString (257..514B <= 3*255) triggers AllocateFromUtf8Remainder!
    [Params(29, 135, 257)]
    public int Length;

    [Params(Charset.Ascii, Charset.MixedUnicode)]
    public Charset Charset;

    private string _str = null!;
    private byte[] _utf8Bytes = null!;

    private byte* _nativeUtf8Ptr;
    private char* _nativeUtf16Ptr;
    private ReadOnlyUtf8CString _roUtf8CString;
    private ReadOnlyUtf16CString _roUtf16CString;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte ConsumeFirstByte(byte* ptr) => *ptr;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static char ConsumeFirstChar(char* ptr) => *ptr;

    [GlobalSetup]
    public void Setup()
    {
        _str = TestData.GetString(Length, Charset);
        _utf8Bytes = Encoding.UTF8.GetBytes(_str);

        _nativeUtf8Ptr = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes.Length + 1), 64);
        _utf8Bytes.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr, _utf8Bytes.Length));
        _nativeUtf8Ptr[_utf8Bytes.Length] = 0;
        _roUtf8CString = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr);

        _nativeUtf16Ptr = (char*)NativeMemory.AlignedAlloc((nuint)((_str.Length + 1) * sizeof(char)), 64);
        _str.AsSpan().CopyTo(new Span<char>(_nativeUtf16Ptr, _str.Length));
        _nativeUtf16Ptr[_str.Length] = '\0';
        _roUtf16CString = ReadOnlyUtf16CString.FromPointer(_nativeUtf16Ptr);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_nativeUtf8Ptr != null)
        {
            NativeMemory.AlignedFree(_nativeUtf8Ptr);
            _nativeUtf8Ptr = null;
        }

        if (_nativeUtf16Ptr != null)
        {
            NativeMemory.AlignedFree(_nativeUtf16Ptr);
            _nativeUtf16Ptr = null;
        }
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf8Scoped_FromString_StackBuffer()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var s = Utf8ScopedCString.FromString(_str, buffer);
        return s.Length;
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf8Scoped_FromUtf8Span_StackBuffer()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var s = Utf8ScopedCString.FromUtf8Span(_utf8Bytes, buffer);
        return s.Length;
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf8Scoped_FromUtf16CString_StackBuffer()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var s = Utf8ScopedCString.FromUtf16CString(_roUtf16CString, buffer);
        return s.Length;
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte Baseline_Marshal_Utf8()
    {
        IntPtr ptr = Marshal.StringToCoTaskMemUTF8(_str);
        try
        {
            return ConsumeFirstByte((byte*)ptr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf16Scoped_FromString_StackBuffer()
    {
        Span<char> buffer = stackalloc char[256];
        using var s = Utf16ScopedCString.FromString(_str, buffer);
        return s.Length;
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public char Baseline_Marshal_Utf16()
    {
        IntPtr ptr = Marshal.StringToCoTaskMemUni(_str);
        try
        {
            return ConsumeFirstChar((char*)ptr);
        }
        finally
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf16Scoped_FromUtf8CString_StackBuffer()
    {
        Span<char> buffer = stackalloc char[256];
        using var s = Utf16ScopedCString.FromUtf8CString(_roUtf8CString, buffer);
        return s.Length;
    }
}
