using System.Buffers.Text;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class BooleanAndFormattingBenchmarks
{
    private byte _rawByteDirty;
    private uint _rawUIntDirty;
    private bool _managedFalse;
    private bool _managedTrue;

    private Bool8 _b8False;
    private Bool8 _b8True;
    private Bool8 _b8Dirty;
    private Bool32 _b32False;
    private Bool32 _b32True;
    private Bool32 _b32Dirty;

    private byte[] _utf8True = null!;
    private byte[] _utf8False = null!;
    private byte[] _utf8PaddedNull = null!;
    private string _strPaddedFalse = null!;

    private Utf8String _utf8Str;
    private byte[] _utf8RawBytes = null!;
    private byte* _cstrPtr;
    private ReadOnlyUtf8CString _roCString;

    private byte[] _utf8Dest = null!;
    private char[] _charDest = null!;

    [GlobalSetup]
    public void Setup()
    {
        _rawByteDirty = 42;
        _rawUIntDirty = 0xDEADBEEFu;
        _managedFalse = false;
        _managedTrue = true;

        _b8False = Bool8.False;
        _b8True = Bool8.True;
        byte dirty8 = 42;
        _b8Dirty = Unsafe.As<byte, Bool8>(ref dirty8);

        _b32False = Bool32.False;
        _b32True = Bool32.True;
        uint dirty32 = 0xDEADBEEFu;
        _b32Dirty = Unsafe.As<uint, Bool32>(ref dirty32);

        _utf8True = "True"u8.ToArray();
        _utf8False = "False"u8.ToArray();
        _utf8PaddedNull = "  False  \0"u8.ToArray();
        _strPaddedFalse = "  False  ";

        const string sample = "Sensor_Привет_42";
        _utf8Str = Utf8String.FromString(sample);
        _utf8RawBytes = Encoding.UTF8.GetBytes(sample);

        _cstrPtr = (byte*)Marshal.AllocHGlobal(_utf8RawBytes.Length + 1);
        Marshal.Copy(_utf8RawBytes, 0, (IntPtr)_cstrPtr, _utf8RawBytes.Length);
        _cstrPtr[_utf8RawBytes.Length] = 0;
        _roCString = ReadOnlyUtf8CString.FromPointer(_cstrPtr);

        _utf8Dest = new byte[128];
        _charDest = new char[128];
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_cstrPtr != null)
        {
            Marshal.FreeHGlobal((IntPtr)_cstrPtr);
            _cstrPtr = null;
        }
    }

    // =========================================================================
    // 1. Bool8 & Bool32 Normalization, Equality, Comparison & Marshallers
    // =========================================================================

    [Benchmark]
    public byte Bool8_MarshalRoundtrip()
        => Bool8Marshaller.ConvertToUnmanaged(Bool8Marshaller.ConvertToManaged(_rawByteDirty));

    [Benchmark]
    public uint Bool32_MarshalRoundtrip()
        => Bool32Marshaller.ConvertToUnmanaged(Bool32Marshaller.ConvertToManaged(_rawUIntDirty));

    [Benchmark]
    public bool Bool8_Equals()
        => _b8Dirty == _b8True;

    [Benchmark]
    public bool Bool8_LessThan()
        => _b8False < _b8Dirty;

    [Benchmark]
    public int Bool8_CompareTo()
        => _b8Dirty.CompareTo(_b8False);

    [Benchmark]
    public int Bool32_CompareTo()
        => _b32Dirty.CompareTo(_b32False);

    [Benchmark]
    public int Baseline_ManagedBool_CompareTo()
        => _managedTrue.CompareTo(_managedFalse);

    // =========================================================================
    // 2. UTF-8 & UTF-16 Boolean Parsing (Rune Decode Loop vs ASCII Fast-Paths)
    // =========================================================================

    [Benchmark]
    public byte Bool8_TryParse_Utf8_TrueClean()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8True, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_FalseClean()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8False, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_PaddedAndNull()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8PaddedNull, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public uint Bool32_TryParse_Utf8_PaddedAndNull()
        => Bool32.TryParse((ReadOnlySpan<byte>)_utf8PaddedNull, out var result) ? result.Value : 255u;

    [Benchmark]
    public bool Baseline_Utf8Parser_TryParse_FalseClean()
        => Utf8Parser.TryParse(_utf8False, out bool value, out _) && !value;

    [Benchmark]
    public bool Baseline_Bool_TryParse_Chars_Padded()
        => bool.TryParse(_strPaddedFalse.AsSpan(), out bool value) && !value;

    // =========================================================================
    // 3. Zero-Allocation Formatting (IUtf8SpanFormattable / ISpanFormattable) vs Allocating
    // =========================================================================

    [Benchmark]
    public int Bool8_TryFormat_Utf8_False()
    {
        _ = _b8False.TryFormat(_utf8Dest.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    public int Format_Utf8TryWrite_Utf8String_And_Bool8()
    {
        _ = System.Text.Unicode.Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
        return written;
    }

    [Benchmark]
    public int Format_Utf8TryWrite_StringView_And_CString()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes);
        _ = System.Text.Unicode.Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{view}:{_roCString}]", out int written);
        return written;
    }

    [Benchmark]
    public int Format_CharSpanTryWrite_Utf8String_And_Bool8()
    {
        _ = MemoryExtensions.TryWrite(_charDest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
        return written;
    }

    [Benchmark]
    public int Format_CharSpanTryWrite_CString_And_Bool8()
    {
        _ = MemoryExtensions.TryWrite(_charDest.AsSpan(), $"[{_roCString}:{_b8True}]", out int written);
        return written;
    }

    [Benchmark]
    public int Format_ReadOnlyUtf8StringView_TryFormatChars()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes);
        _ = view.TryFormat(_charDest.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    public int Format_StringInterp_ISpanFormattable()
    {
        string formatted = $"[{_utf8Str}:{_b8True}]";
        return formatted.Length;
    }

    [Benchmark]
    public int Baseline_StringInterp_WithToString()
    {
        string formatted = $"[{_utf8Str.ToString()}:{_b8True.ToString()}]";
        return formatted.Length;
    }
}
