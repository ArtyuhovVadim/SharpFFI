using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class BuffersAndArenaBenchmarks
{
    private const int BatchSize = 64;
    private const int ReuseIterations = 16;

    private static readonly int[] HeterogeneousSizes = [0, 13, 29, 53, 63, 64, 65, 135, 257];

    private int _len29;
    private int _len63;
    private int _len64;
    private int _len65;
    private int _len135;
    private int _len257;
    private int _seedInt;
    private Int128 _sampleInt128;

    private int[] _sourceInts13 = null!;
    private int[] _sourceInts53 = null!;
    private byte[] _nullTerminatedUtf8Buf64 = null!;
    private int[] _scopedBatchSizes64 = null!;

    private NativeBuffer<byte> _preallocNativeByte257 = null!;
    private NativeBuffer<int> _preallocNativeInt257 = null!;
    private NativeBuffer<int> _resizableNativeInt = null!;

    private string _strMixed95 = null!;
    private string _strMixed95EmbeddedNull = null!;
    private string?[] _posixArgv16 = null!;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeScopedBytes(PtrSpan<byte> span)
    {
        if (span.IsEmpty)
        {
            return 0;
        }

        span[0] ^= 0x5A;
        return span[0] + span[span.Length - 1] + (int)span.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeScopedInts(PtrSpan<int> span)
    {
        if (span.IsEmpty)
        {
            return 0;
        }

        span[0] ^= 0x5A5A;
        return span[0] + span[span.Length - 1] + (int)span.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeArenaFastPath(
        Ptr<byte> pByte,
        Ptr<int> pInt,
        Ptr<long> pLong,
        Ptr<Int128> pInt128,
        Ptr pAligned64,
        PtrSpan<int> span13,
        nuint bytesAllocated)
    {
        Ptr<byte> alignedBytes = pAligned64.Cast<byte>();
        alignedBytes[0] = 0x7F;
        alignedBytes[28] = 0x3C;

        int low128 = (int)(ulong)pInt128.AsRef();
        return pByte.AsRef()
            + pInt.AsRef()
            + (int)pLong.AsRef()
            + low128
            + alignedBytes[0]
            + alignedBytes[28]
            + span13[0]
            + span13[12]
            + (int)bytesAllocated;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeUtf8CString(Utf8CString value, nuint bytesAllocated) => (value.IsEmpty ? 0 : value[0]) + (int)bytesAllocated;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeUtf16CString(Utf16CString value) => value.IsEmpty ? 0 : value[0];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumePosixArgv(PtrSpan<ReadOnlyUtf8CString> argv)
    {
        Ptr<ReadOnlyUtf8CString> table = argv.Pointer;
        int count = (int)argv.Length;
        int acc = table[count].IsNull ? 1 : 0;
        for (int i = 0; i < count; i++)
        {
            ReadOnlyUtf8CString entry = table[i];
            if (!entry.IsNull)
            {
                acc += *entry.Pointer.Value;
            }
        }

        return acc;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeWin32Argv(PtrSpan<ReadOnlyUtf16CString> argv)
    {
        Ptr<ReadOnlyUtf16CString> table = argv.Pointer;
        int count = (int)argv.Length;
        int acc = table[count].IsNull ? 1 : 0;
        for (int i = 0; i < count; i++)
        {
            ReadOnlyUtf16CString entry = table[i];
            if (!entry.IsNull)
            {
                acc += *entry.Pointer.Value;
            }
        }

        return acc;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeRawArgv(nint* argv, int count)
    {
        int acc = argv[count] == 0 ? 1 : 0;
        for (int i = 0; i < count; i++)
        {
            byte* entry = (byte*)argv[i];
            if (entry is not null)
            {
                acc += *entry;
            }
        }

        return acc;
    }

    [GlobalSetup]
    public void Setup()
    {
        _len29 = 29;
        _len63 = 63;
        _len64 = 64;
        _len65 = 65;
        _len135 = 135;
        _len257 = 257;
        _seedInt = 0x1357_9BDF;
        _sampleInt128 = new Int128(0x0102_0304_0506_0708UL, 0x1122_3344_5566_7788UL);

        _sourceInts13 = new int[13];
        for (int i = 0; i < _sourceInts13.Length; i++)
        {
            _sourceInts13[i] = (i * 19) + 5;
        }

        _sourceInts53 = new int[53];
        for (int i = 0; i < _sourceInts53.Length; i++)
        {
            _sourceInts53[i] = (i * 23) + 11;
        }

        _nullTerminatedUtf8Buf64 = new byte[64];
        ReadOnlySpan<byte> payload = "VK_KHR_cooperative_matrix_2_ext"u8;
        payload.CopyTo(_nullTerminatedUtf8Buf64);
        _nullTerminatedUtf8Buf64[payload.Length] = 0;
        _nullTerminatedUtf8Buf64[63] = 0xFF;

        var rng = new Random(0x4152_454E);
        _scopedBatchSizes64 = new int[BatchSize];
        for (int i = 0; i < BatchSize; i++)
        {
            _scopedBatchSizes64[i] = HeterogeneousSizes[i % HeterogeneousSizes.Length];
        }

        rng.Shuffle(_scopedBatchSizes64);

        _preallocNativeByte257 = NativeBuffer<byte>.Allocate(257, clear: true, alignment: 64);
        _preallocNativeByte257[0] = 0x42;
        _preallocNativeByte257[256] = 0x7E;

        _preallocNativeInt257 = NativeBuffer<int>.Allocate(257, clear: false, alignment: 64);
        for (int i = 0; i < 257; i++)
        {
            _preallocNativeInt257[i] = (i * 7) + 3;
        }

        _resizableNativeInt = NativeBuffer<int>.Allocate(63, clear: true, alignment: 64);

        _strMixed95 = TestData.GetString(95, Charset.MixedUnicode);
        char[] embeddedChars = _strMixed95.ToCharArray();
        embeddedChars[89] = '\0';
        _strMixed95EmbeddedNull = new string(embeddedChars);

        _posixArgv16 =
        [
            null,
            string.Empty,
            "--headless",
            "--threads=16",
            "VK_KHR_swapchain",
            "VK_EXT_descriptor_buffer",
            "--устройство=ГП_0",
            "Датчик_Температуры_Активен",
            "--title=Привет \uD83D\uDE80 Мир",
            "Shader_\uD83C\uDF89_Compute_\uD83D\uDCBB_v2",
            "--log-path=/var/log/sharpffi\0ignored_tail_bytes",
            null,
            string.Empty,
            "LANG=ru_RU.UTF-8",
            "профиль_\uD83D\uDD25_漢_07",
            "opt_flag\0drop_me"
        ];
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _preallocNativeByte257?.Dispose();
        _preallocNativeByte257 = null!;

        _preallocNativeInt257?.Dispose();
        _preallocNativeInt257 = null!;

        _resizableNativeInt?.Dispose();
        _resizableNativeInt = null!;
    }

    [Benchmark]
    public int ScopedBuffer_Byte_Stack29_NoClear_NoSkipLocals()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer<byte>.Create(_len29, scratch, clear: false);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_Stack29_NoClear_SkipLocalsInit()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer<byte>.Create(_len29, scratch, clear: false);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_Stack64_NoClear_SkipLocalsInit()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer<byte>.Create(_len64, scratch, clear: false);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_Stack64_Clear_SkipLocalsInit()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer<byte>.Create(_len64, scratch, clear: true);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_NativeFallback65_SkipLocalsInit()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer<byte>.Create(_len65, scratch, clear: false);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Int32_NativeFallback257_Clear_SkipLocalsInit()
    {
        Span<int> scratch = stackalloc int[64];
        using var buffer = ScopedBuffer<int>.Create(_len257, scratch, clear: true);
        return ConsumeScopedInts(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Int32_FromSpan_Odd53_SkipLocalsInit()
    {
        Span<int> scratch = stackalloc int[64];
        using var buffer = ScopedBuffer.FromSpan<int>(_sourceInts53, scratch);
        return ConsumeScopedInts(buffer.AsPtrSpan());
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Int32_TryCopyTo_TooSmall_False()
    {
        Span<int> scratch = stackalloc int[64];
        Span<int> tooSmall = stackalloc int[16];
        using var buffer = ScopedBuffer.FromSpan<int>(_sourceInts53, scratch);
        return buffer.TryCopyTo(tooSmall) ? 1 : 0;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_AsNullTerminatedUtf8View()
    {
        Span<byte> scratch = stackalloc byte[64];
        using var buffer = ScopedBuffer.FromSpan<byte>(_nullTerminatedUtf8Buf64, scratch);
        ReadOnlyUtf8StringView view = buffer.AsNullTerminatedUtf8View();
        return view.Length + view[0] + view[^1];
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    [SkipLocalsInit]
    public int ScopedBuffer_Byte_Batch64_Heterogeneous()
    {
        Span<byte> scratch = stackalloc byte[64];
        ReadOnlySpan<int> sizes = _scopedBatchSizes64.AsSpan(0, BatchSize);
        int acc = 0;
        for (int i = 0; i < BatchSize; i++)
        {
            using var buffer = ScopedBuffer<byte>.Create(sizes[i], scratch, clear: (i & 1) != 0);
            acc += ConsumeScopedBytes(buffer.AsPtrSpan());
        }

        return acc;
    }

    [Benchmark]
    public int NativeBuffer_Byte_Allocate257_NoClear_Align0()
    {
        using var buffer = NativeBuffer<byte>.Allocate(_len257, clear: false, alignment: 0);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    public int NativeBuffer_Byte_Allocate257_Clear_Align0()
    {
        using var buffer = NativeBuffer<byte>.Allocate(_len257, clear: true, alignment: 0);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    public int NativeBuffer_Byte_Allocate257_NoClear_Align64()
    {
        using var buffer = NativeBuffer<byte>.Allocate(_len257, clear: false, alignment: 64);
        return ConsumeScopedBytes(buffer.AsPtrSpan());
    }

    [Benchmark]
    public int Baseline_NativeMemory_Byte_AlignedAlloc257_Align64()
    {
        int length = _len257;
        byte* pointer = (byte*)NativeMemory.AlignedAlloc((nuint)length, 64);
        try
        {
            return ConsumeScopedBytes(new PtrSpan<byte>(pointer, length));
        }
        finally
        {
            NativeMemory.AlignedFree(pointer);
        }
    }

    [Benchmark]
    public int NativeBuffer_Int32_Allocate257_Clear_Align64()
    {
        using var buffer = NativeBuffer<int>.Allocate(_len257, clear: true, alignment: 64);
        return ConsumeScopedInts(buffer.AsPtrSpan());
    }

    [Benchmark]
    public int NativeBuffer_Int32_Resize_63_To_257_Clear_And_Back()
    {
        NativeBuffer<int> buffer = _resizableNativeInt;
        buffer.Resize(_len257, clear: true);
        int grownSample = buffer[63] + buffer[256] + buffer.Length;
        buffer.Resize(_len63, clear: false);
        return grownSample + buffer.Length;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int NativeBuffer_Int32_AsPtrSpan_Range_And_TryCopyToFalse()
    {
        PtrSpan<int> slice = _preallocNativeInt257.AsPtrSpan()[13..^29];
        Span<int> tooSmall = stackalloc int[16];
        bool copied = _preallocNativeInt257.TryCopyTo(tooSmall);
        return slice[0] + slice[^1] + (int)slice.Length + (copied ? 1 : 0);
    }

    [Benchmark]
    public int NativeBufferMarshaller_Byte_ConvertToUnmanaged()
    {
        byte* elementPtr = NativeBufferMarshaller<byte>.ElementIn.ConvertToUnmanaged(_preallocNativeByte257);
        NativeBufferMarshaller<byte>.ManagedToUnmanagedIn marshaller = default;
        try
        {
            marshaller.FromManaged(_preallocNativeByte257);
            byte* inPtr = marshaller.ToUnmanaged();
            return *elementPtr + *inPtr;
        }
        finally
        {
            marshaller.Free();
        }
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_Stack1024_HeterogeneousAlignments()
    {
        Span<byte> scratch = stackalloc byte[1024];
        using var arena = new ScopedArena(scratch);
        Ptr<byte> pByte = arena.Alloc<byte>(clear: true);
        Ptr<int> pInt = arena.Copy(_seedInt);
        Ptr<long> pLong = arena.Alloc<long>(clear: true);
        Ptr<Int128> pInt128 = arena.Copy(in _sampleInt128);
        Ptr pAligned64 = arena.AllocBytes((nuint)_len29, clear: false, alignment: 64);
        PtrSpan<int> span13 = arena.CopySpan<int>(_sourceInts13);
        return ConsumeArenaFastPath(pByte, pInt, pLong, pInt128, pAligned64, span13, arena.BytesAllocated);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_OverflowSpill_Stack256_To_Native4K_OddChunks()
    {
        Span<byte> scratch = stackalloc byte[256];
        using var arena = new ScopedArena(scratch);
        PtrSpan<byte> chunk65 = arena.AllocSpan<byte>(_len65);
        PtrSpan<byte> chunk135A = arena.AllocSpan<byte>(_len135);
        PtrSpan<byte> spilled257A = arena.AllocSpan<byte>(_len257);
        PtrSpan<byte> page135B = arena.AllocSpan<byte>(_len135);
        PtrSpan<byte> page257B = arena.AllocSpan<byte>(_len257);

        return ConsumeScopedBytes(chunk65)
            + ConsumeScopedBytes(chunk135A)
            + ConsumeScopedBytes(spilled257A)
            + ConsumeScopedBytes(page135B)
            + ConsumeScopedBytes(page257B)
            + (arena.IsHeapAllocated ? 1 : 0);
    }

    [Benchmark(OperationsPerInvoke = ReuseIterations)]
    [SkipLocalsInit]
    public int ScopedArena_Reset_ReuseLoop16_Stack256()
    {
        Span<byte> scratch = stackalloc byte[256];
        using var arena = new ScopedArena(scratch);
        int len65 = _len65;
        int len135 = _len135;
        int seed = _seedInt;
        int acc = 0;

        for (int i = 0; i < ReuseIterations; i++)
        {
            PtrSpan<byte> a = arena.AllocSpan<byte>(len65);
            PtrSpan<byte> b = arena.AllocSpan<byte>(len135);
            Ptr<int> slot = arena.Copy(seed + i);
            acc += ConsumeScopedBytes(a) + ConsumeScopedBytes(b) + slot.AsRef() + (int)arena.BytesAllocated;
            arena.Reset();
        }

        return acc;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_AllocUtf8_MixedUnicode95_Stack512()
    {
        Span<byte> scratch = stackalloc byte[512];
        using var arena = new ScopedArena(scratch);
        Utf8CString cstr = arena.AllocUtf8(_strMixed95);
        return ConsumeUtf8CString(cstr, arena.BytesAllocated);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_AllocUtf8_EmbeddedNullNearTail_Stack512()
    {
        Span<byte> scratch = stackalloc byte[512];
        using var arena = new ScopedArena(scratch);
        Utf8CString cstr = arena.AllocUtf8(_strMixed95EmbeddedNull);
        return ConsumeUtf8CString(cstr, arena.BytesAllocated);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_AllocUtf16_MixedUnicode95_And_EmbeddedNull_Stack512()
    {
        Span<byte> scratch = stackalloc byte[512];
        using var arena = new ScopedArena(scratch);
        Utf16CString full = arena.AllocUtf16(_strMixed95);
        Utf16CString truncated = arena.AllocUtf16(_strMixed95EmbeddedNull);
        return ConsumeUtf16CString(full) + ConsumeUtf16CString(truncated) + (int)arena.BytesAllocated;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_AllocUtf8Strings_PosixArgv16_Stack1024()
    {
        Span<byte> scratch = stackalloc byte[1024];
        using var arena = new ScopedArena(scratch);
        PtrSpan<ReadOnlyUtf8CString> argv = arena.AllocUtf8Strings(_posixArgv16, nullTerminatedArray: true);
        return ConsumePosixArgv(argv);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int ScopedArena_AllocUtf16Strings_Win32Argv16_Stack1024()
    {
        Span<byte> scratch = stackalloc byte[1024];
        using var arena = new ScopedArena(scratch);
        PtrSpan<ReadOnlyUtf16CString> argv = arena.AllocUtf16Strings(_posixArgv16, nullTerminatedArray: true);
        return ConsumeWin32Argv(argv);
    }

    [Benchmark]
    public int Baseline_Marshal_CoTaskMemUTF8_PosixArgv16()
    {
        string?[] values = _posixArgv16;
        int count = values.Length;
        nint* table = (nint*)Marshal.AllocCoTaskMem((count + 1) * sizeof(nint));
        int initialized = 0;
        try
        {
            for (int i = 0; i < count; i++)
            {
                table[i] = Marshal.StringToCoTaskMemUTF8(values[i]);
                initialized = i + 1;
            }

            table[count] = 0;
            return ConsumeRawArgv(table, count);
        }
        finally
        {
            for (int i = 0; i < initialized; i++)
            {
                Marshal.FreeCoTaskMem(table[i]);
            }

            Marshal.FreeCoTaskMem((nint)table);
        }
    }
}
