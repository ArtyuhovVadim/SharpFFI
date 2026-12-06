using System.Buffers.Text;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class BooleanAndFormattingBenchmarks
{
    private byte _rawByteDirty;
    private bool _managedFalse;
    private bool _managedTrue;

    private Bool8 _b8False;
    private Bool8 _b8True;
    private Bool32 _b32False;
    private Bool32 _b32Dirty;

    private byte[] _rawBytesBatch64 = null!;
    private uint[] _rawUIntsBatch64 = null!;
    private Bool8[] _bool8BatchA = null!;
    private Bool8[] _bool8BatchB = null!;

    private byte[] _utf8True = null!;
    private byte[] _utf8False = null!;
    private byte[] _utf8TrueNull5 = null!;
    private byte[] _utf8PaddedNull = null!;
    private byte[] _utf8UnicodeWs = null!;
    private byte[][] _utf8ParseBatch64 = null!;
    private string[] _charParseBatch64 = null!;

    private Utf8String _utf8Str;
    private byte[] _utf8RawBytes22 = null!;
    private byte[] _utf8LongMixedBytes = null!;
    private byte* _cstrPtr;
    private ReadOnlyUtf8CString _roCString;

    private byte[] _utf8Dest = null!;
    private char[] _charDest = null!;
    private char[] _charDestTight18 = null!;

    [GlobalSetup]
    public void Setup()
    {
        _rawByteDirty = 42;
        _managedFalse = false;
        _managedTrue = true;

        _b8False = Bool8.False;
        _b8True = Bool8.True;

        _b32False = Bool32.False;
        uint dirty32 = 0xDEADBEEFu;
        _b32Dirty = Unsafe.As<uint, Bool32>(ref dirty32);

        var rng = new Random(unchecked((int)0xB001_8832));
        byte[] byteChoices = [0, 0, 0, 1, 2, 7, 42, 255];
        uint[] uintChoices = [0u, 0u, 0u, 1u, 2u, 0x8000_0000u, 0xDEAD_BEEFu, uint.MaxValue];

        _rawBytesBatch64 = new byte[64];
        _rawUIntsBatch64 = new uint[64];
        _bool8BatchA = new Bool8[64];
        _bool8BatchB = new Bool8[64];
        for (int i = 0; i < 64; i++)
        {
            byte ba = byteChoices[rng.Next(byteChoices.Length)];
            byte bb = byteChoices[rng.Next(byteChoices.Length)];
            _rawBytesBatch64[i] = ba;
            _rawUIntsBatch64[i] = uintChoices[rng.Next(uintChoices.Length)];
            _bool8BatchA[i] = Unsafe.As<byte, Bool8>(ref ba);
            _bool8BatchB[i] = Unsafe.As<byte, Bool8>(ref bb);
        }

        _utf8True = "True"u8.ToArray();
        _utf8False = "False"u8.ToArray();
        _utf8TrueNull5 = "True\0"u8.ToArray();
        _utf8PaddedNull = "  False  \0"u8.ToArray();
        _utf8UnicodeWs = "\u00A0False\u2003\0"u8.ToArray();

        // 16 diverse UTF-8 templates (clean mixed-case, C null-padded, ASCII/Unicode whitespace, and invalid lengths)
        byte[][] utf8Templates =
        [
            "True"u8.ToArray(),
            "False"u8.ToArray(),
            "true"u8.ToArray(),
            "false"u8.ToArray(),
            "TRUE"u8.ToArray(),
            "FaLsE"u8.ToArray(),
            "True\0"u8.ToArray(),
            "False\0"u8.ToArray(),
            "true\0\0\0\0"u8.ToArray(),
            "  True  "u8.ToArray(),
            "\tfalse\r\n"u8.ToArray(),
            "\u00A0True\u2003"u8.ToArray(),
            ""u8.ToArray(),
            "1"u8.ToArray(),
            "Trux"u8.ToArray(),
            "Falsx"u8.ToArray()
        ];

        // Corresponding UTF-16 templates (spaces instead of trailing '\0' so bool.TryParse sees the exact same valid/invalid & length mix)
        string[] charTemplates =
        [
            "True",
            "False",
            "true",
            "false",
            "TRUE",
            "FaLsE",
            "True ",
            "False ",
            "true    ",
            "  True  ",
            "\tfalse\r\n",
            "\u00A0True\u2003",
            "",
            "1",
            "Trux",
            "Falsx"
        ];

        _utf8ParseBatch64 = new byte[64][];
        _charParseBatch64 = new string[64];
        for (int i = 0; i < 64; i++)
        {
            int idx = rng.Next(utf8Templates.Length);
            _utf8ParseBatch64[i] = utf8Templates[idx];
            _charParseBatch64[i] = charTemplates[idx];
        }

        // 22 UTF-8 bytes, 16 UTF-16 chars -> exposes double pass in Utf8FormatHelper when 16 <= dest.Length (18) < 22
        const string sample = "Sensor_Привет_42";
        _utf8Str = Utf8String.FromString(sample);
        _utf8RawBytes22 = Encoding.UTF8.GetBytes(sample);
        _utf8LongMixedBytes = "Module_Датчик_Температуры_42_Статус_Активен_Проверка_Буфера"u8.ToArray();

        _cstrPtr = (byte*)Marshal.AllocHGlobal(_utf8RawBytes22.Length + 1);
        Marshal.Copy(_utf8RawBytes22, 0, (IntPtr)_cstrPtr, _utf8RawBytes22.Length);
        _cstrPtr[_utf8RawBytes22.Length] = 0;
        _roCString = ReadOnlyUtf8CString.FromPointer(_cstrPtr);

        _utf8Dest = new byte[128];
        _charDest = new char[128];
        _charDestTight18 = new char[18];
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
    // 1. Bool8 & Bool32 Normalization, Marshallers & Unpredictable Batch ALU
    // =========================================================================

    [Benchmark]
    public byte Bool8_MarshalRoundtrip_Single()
        => Bool8Marshaller.ConvertToUnmanaged(Bool8Marshaller.ConvertToManaged(_rawByteDirty));

    [Benchmark]
    public int Bool8_MarshalRoundtrip_HeterogeneousBatch64()
    {
        ReadOnlySpan<byte> src = _rawBytesBatch64;
        int sum = 0;
        for (int i = 0; i < src.Length; i++)
        {
            sum += Bool8Marshaller.ConvertToUnmanaged(Bool8Marshaller.ConvertToManaged(src[i]));
        }

        return sum;
    }

    [Benchmark]
    public uint Bool32_MarshalRoundtrip_HeterogeneousBatch64()
    {
        ReadOnlySpan<uint> src = _rawUIntsBatch64;
        uint sum = 0;
        for (int i = 0; i < src.Length; i++)
        {
            sum += Bool32Marshaller.ConvertToUnmanaged(Bool32Marshaller.ConvertToManaged(src[i]));
        }

        return sum;
    }

    [Benchmark]
    public int Bool8_OperatorsAndCompareTo_Batch64()
    {
        ReadOnlySpan<Bool8> a = _bool8BatchA;
        ReadOnlySpan<Bool8> b = _bool8BatchB;
        int acc = 0;
        for (int i = 0; i < a.Length; i++)
        {
            Bool8 x = a[i];
            Bool8 y = b[i];
            acc += (x == y ? 1 : 0) + (x < y ? 2 : 0) + x.CompareTo(y);
        }

        return acc;
    }

    [Benchmark]
    public int Bool32_CompareTo_Single()
        => _b32Dirty.CompareTo(_b32False);

    [Benchmark]
    public int Baseline_ManagedBool_CompareTo_Single()
        => _managedTrue.CompareTo(_managedFalse);

    // =========================================================================
    // 2. UTF-8 & UTF-16 Boolean Parsing (Clean vs 5B C-Null vs Unicode vs Shuffled Batch)
    // =========================================================================

    [Benchmark]
    public byte Bool8_TryParse_Utf8_TrueClean()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8True, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_FalseClean()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8False, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_TrueNull5B()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8TrueNull5, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_PaddedAndNull()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8PaddedNull, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public byte Bool8_TryParse_Utf8_UnicodeWhitespace()
        => Bool8.TryParse((ReadOnlySpan<byte>)_utf8UnicodeWs, out var result) ? result.Value : (byte)255;

    [Benchmark]
    public int Bool8_TryParse_Utf8_HeterogeneousBatch64()
    {
        byte[][] batch = _utf8ParseBatch64;
        int acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            if (Bool8.TryParse((ReadOnlySpan<byte>)batch[i], out var parsed))
            {
                acc += parsed.Value + 1;
            }
        }

        return acc;
    }

    [Benchmark]
    public int Baseline_Bool_TryParse_Chars_HeterogeneousBatch64()
    {
        string[] batch = _charParseBatch64;
        int acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            if (bool.TryParse(batch[i].AsSpan(), out bool parsed))
            {
                acc += parsed ? 2 : 1;
            }
        }

        return acc;
    }

    [Benchmark]
    public bool Baseline_Utf8Parser_TryParse_FalseClean()
        => Utf8Parser.TryParse(_utf8False, out bool value, out _) && !value;

    // =========================================================================
    // 3. Formatting: Shuffled Batch, Tight Non-ASCII Buffer & DestinationTooSmall Retry
    // =========================================================================

    [Benchmark]
    public int Bool8_TryFormat_Utf8_False_Single()
    {
        _ = _b8False.TryFormat(_utf8Dest.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    public int Bool8_TryFormat_Utf8_HeterogeneousBatch64()
    {
        ReadOnlySpan<Bool8> batch = _bool8BatchA;
        Span<byte> dest = _utf8Dest;
        int totalWritten = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            _ = batch[i].TryFormat(dest, out int written);
            totalWritten += written;
        }

        return totalWritten;
    }

    [Benchmark]
    public int Format_Utf8TryWrite_Utf8String_And_Bool8()
    {
        _ = Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
        return written;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Format_Utf8TryWrite_SmallBufRetry()
    {
        Span<byte> small = stackalloc byte[8];
        if (!Utf8.TryWrite(small, $"[{_utf8Str}:{_b8True}]", out int written))
        {
            _ = Utf8.TryWrite(_utf8Dest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out written);
        }

        return written;
    }

    [Benchmark]
    public int Format_CharSpanTryWrite_Utf8String_And_Bool8()
    {
        _ = MemoryExtensions.TryWrite(_charDest.AsSpan(), $"[{_utf8Str}:{_b8True}]", out int written);
        return written;
    }

    [Benchmark]
    public int Format_StringView_TryFormatChars_Roomy128()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes22);
        _ = view.TryFormat(_charDest.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    public int Format_StringView_TryFormatChars_Tight18()
    {
        // 22 UTF-8 bytes -> 16 UTF-16 chars into 18-char buffer: utf8Source.Length > dest.Length triggers extra GetCharCount pass
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8RawBytes22);
        _ = view.TryFormat(_charDestTight18.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Format_StringView_TryFormatChars_SmallBufRetry()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8LongMixedBytes);
        Span<char> small = stackalloc char[8];
        if (!view.TryFormat(small, out int written))
        {
            _ = view.TryFormat(_charDest.AsSpan(), out written);
        }

        return written;
    }

    [Benchmark]
    public int Format_StringInterp_ISpanFormattable()
    {
        string formatted = $"[{_utf8Str}:{_b8True}:{_roCString}]";
        return formatted.Length;
    }

    [Benchmark]
    public int Baseline_StringInterp_WithToString()
    {
        string formatted = $"[{_utf8Str.ToString()}:{_b8True.ToString()}:{_roCString.ToString()}]";
        return formatted.Length;
    }
}
