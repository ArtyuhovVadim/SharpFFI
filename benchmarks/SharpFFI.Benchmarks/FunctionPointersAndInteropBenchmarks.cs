using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[StructLayout(LayoutKind.Sequential)]
public struct BenchPayload64
{
    public long Lane0;
    public long Lane1;
    public long Lane2;
    public long Lane3;
    public long Lane4;
    public long Lane5;
    public long Lane6;
    public long Lane7;

    public static BenchPayload64 Create(long seed) => new()
    {
        Lane0 = seed,
        Lane1 = seed ^ 0x1111_2222_3333_4444L,
        Lane2 = seed + 0x0102_0304_0506_0708L,
        Lane3 = seed ^ 0x5555_6666_7777_8888L,
        Lane4 = seed * 3,
        Lane5 = seed ^ 0x3999_AAAA_BBBB_CCCCL,
        Lane6 = seed + 42,
        Lane7 = seed ^ 0x0DDD_EEEE_FFFF_1234L
    };
}

public sealed class BenchCallbackContext
{
    public int Accumulator;
    public int LastTagByte;
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchScalarMathFn
{
    public partial int Invoke(int value, int factor, int bias);
}

[FunctionCallback<BenchScalarMathFn>]
public readonly partial struct BenchScalarMathCallback
{
    public static int Invoke(int value, int factor, int bias) => (value * factor) ^ bias;
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchNativeLeafCdeclFn
{
    public partial int Invoke(int value);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = true)]
public readonly partial struct BenchNativeLeafSuppressGcFn
{
    public partial int Invoke(int value);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct GenTransformFn<T>
    where T : unmanaged
{
    public partial T Invoke(T value, in T scale, in T offset);
}

[FunctionCallback<GenTransformFn<int>>]
[FunctionCallback<GenTransformFn<long>>]
public readonly partial struct BenchMonomorphizedTransformCallback
{
    public static T Invoke<T>(T value, in T scale, in T offset)
        where T : unmanaged, IBinaryInteger<T> => ((value * scale) + offset) ^ (value >> 3);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchStruct64InRefOutFn
{
    public partial long Invoke(in BenchPayload64 source, ref BenchPayload64 accumulator, out BenchPayload64 snapshot);
}

[FunctionCallback<BenchStruct64InRefOutFn>]
public readonly partial struct BenchStruct64InRefOutCallback
{
    public static long Invoke(in BenchPayload64 source, ref BenchPayload64 accumulator, out BenchPayload64 snapshot)
    {
        accumulator.Lane0 += source.Lane0;
        accumulator.Lane3 ^= source.Lane3;
        accumulator.Lane7 += source.Lane7;
        snapshot = accumulator;
        return snapshot.Lane0 + snapshot.Lane3 + snapshot.Lane7;
    }
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchPinUtf8StringFn
{
    public partial nuint Invoke(Utf8String text);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchPinReadOnlySpanFn
{
    public partial uint Invoke(scoped ReadOnlySpan<byte> data, int length);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchPinByteArrayFn
{
    public partial uint Invoke(byte[] data, int length);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchPinNativeBufferFn
{
    public partial uint Invoke(NativeBuffer<byte> buffer, int length);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchReadOnlyCStringLenFn
{
    public partial int Invoke(ReadOnlyUtf8CString text);
}

[FunctionCallback<BenchReadOnlyCStringLenFn>]
public readonly partial struct BenchReadOnlyCStringLenCallback
{
    public static int Invoke(ReadOnlyUtf8CString text) => text.IsNull ? 0 : text.AsReadOnlySpan().Length;
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchPrimitivesAbiFn
{
    public partial GenNativeHandle Invoke(
        ReadOnlyUtf8CString label,
        GenNativeHandle handle,
        Bool8 enableFastPath,
        Bool32 previousState,
        out Bool8 wasNonEmpty,
        out Bool32 nextState);
}

[FunctionCallback<BenchPrimitivesAbiFn>]
public readonly partial struct BenchPrimitivesAbiCallback
{
    public static GenNativeHandle Invoke(
        ReadOnlyUtf8CString label,
        GenNativeHandle handle,
        Bool8 enableFastPath,
        Bool32 previousState,
        out Bool8 wasNonEmpty,
        out Bool32 nextState)
    {
        bool nonEmpty = !label.IsEmpty;
        wasNonEmpty = nonEmpty;
        bool active = nonEmpty && !handle.IsNull && (enableFastPath.Value || previousState.Value);
        nextState = active;
        return active ? new GenNativeHandle(handle.Value + label[0]) : GenNativeHandle.Null;
    }
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchGcHandleStateFn<TState>
    where TState : class
{
    public partial GCHandle<TState> Invoke(
        GCHandle<TState> context,
        int delta,
        ReadOnlyUtf8CString tagIn,
        out ReadOnlyUtf8CString tagOut);
}

[FunctionCallback<BenchGcHandleStateFn<BenchCallbackContext>>]
public readonly partial struct BenchGcHandleStateCallback
{
    public static GCHandle<BenchCallbackContext> Invoke(
        GCHandle<BenchCallbackContext> context,
        int delta,
        ReadOnlyUtf8CString tagIn,
        out ReadOnlyUtf8CString tagOut)
    {
        BenchCallbackContext state = context.Target;
        state.Accumulator += delta;
        state.LastTagByte = tagIn.IsEmpty ? 0 : tagIn[0];
        tagOut = tagIn;
        return context;
    }
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct BenchSliceDispatchFn
{
    public partial uint Invoke(ReadOnlyPtrSpan<byte> slice, uint seed);
}

[FunctionCallback<BenchSliceDispatchFn>]
public readonly partial struct BenchSliceFnvCallback
{
    public static uint Invoke(ReadOnlyPtrSpan<byte> slice, uint seed)
    {
        ReadOnlySpan<byte> span = slice.AsReadOnlySpan();
        uint hash = seed ^ 2166136261u;
        for (int i = 0; i < span.Length; i++)
        {
            hash = (hash ^ span[i]) * 16777619u;
        }

        return hash;
    }
}

[FunctionCallback<BenchSliceDispatchFn>]
public readonly partial struct BenchSliceRotateXorCallback
{
    public static uint Invoke(ReadOnlyPtrSpan<byte> slice, uint seed)
    {
        ReadOnlySpan<byte> span = slice.AsReadOnlySpan();
        uint acc = seed + (uint)span.Length;
        for (int i = 0; i < span.Length; i++)
        {
            acc = BitOperations.RotateLeft(acc, 5) ^ span[i];
        }

        return acc;
    }
}

[FunctionCallback<BenchSliceDispatchFn>]
public readonly partial struct BenchSliceDjb2Callback
{
    public static uint Invoke(ReadOnlyPtrSpan<byte> slice, uint seed)
    {
        ReadOnlySpan<byte> span = slice.AsReadOnlySpan();
        uint hash = seed + 5381u;
        for (int i = 0; i < span.Length; i++)
        {
            hash = ((hash << 5) + hash) + span[i];
        }

        return hash;
    }
}

[FunctionCallback<BenchSliceDispatchFn>]
public readonly partial struct BenchSliceStrideFoldCallback
{
    public static uint Invoke(ReadOnlyPtrSpan<byte> slice, uint seed)
    {
        ReadOnlySpan<byte> span = slice.AsReadOnlySpan();
        if (span.IsEmpty)
        {
            return seed ^ 0x9E37_79B9u;
        }

        uint acc = seed ^ span[0] ^ ((uint)span[^1] << 8);
        for (int i = 0; i < span.Length; i += 7)
        {
            acc = (acc * 0x45D9_F3Bu) + span[i];
        }

        return acc;
    }
}

[MemoryDiagnoser]
public unsafe class FunctionPointersAndInteropBenchmarks
{
    private const int BatchSize = 64;
    private const int DispatchArenaBytes = 1024;
    private const int InlineOddLen53 = 53;
    private const int OddLen95 = 95;
    private const int OddLen257 = 257;

    private static readonly int[] AwkwardSliceLengths = [0, 13, 29, 53, 63, 65, 257];

    private int _seed;
    private int _factor;
    private int _bias;
    private int _negativeSeed;
    private int _intScale;
    private int _intOffset;
    private long _longSeed;
    private long _longScale;
    private long _longOffset;
    private nuint _byteCount257;

    private nint _cRuntimeHandle;
    private delegate* unmanaged[Cdecl]<int, int, int, int> _rawScalarFn;

    private BenchScalarMathFn _scalarFn;
    private BenchNativeLeafCdeclFn _cRuntimeAbsNormalFn;
    private BenchNativeLeafSuppressGcFn _cRuntimeAbsSuppressGcFn;
    private GenTransformFn<int> _genTransformIntFn;
    private GenTransformFn<long> _genTransformLongFn;
    private BenchStruct64InRefOutFn _struct64Fn;
    private BenchPinUtf8StringFn _pinUtf8StringFn;
    private BenchPinReadOnlySpanFn _pinSpanFn;
    private BenchPinByteArrayFn _pinArrayFn;
    private BenchPinNativeBufferFn _pinNativeBufferFn;
    private BenchReadOnlyCStringLenFn _roCStringLenFn;
    private BenchPrimitivesAbiFn _primitivesAbiFn;
    private BenchGcHandleStateFn<BenchCallbackContext> _gcHandleStateFn;

    private BenchPayload64 _payload64Source;
    private BenchPayload64 _payload64Init;
    private GenNativeHandle _sampleHandle;
    private Bool8 _fastPathFlag;
    private Bool32 _previousStateFlag;
    private BenchInlineUtf8Str64 _inlineUtf8Str53;

    private string _str95Mixed = null!;
    private string _str257Mixed = null!;
    private Utf8String _utf8Str95;
    private Utf8String _utf8Str257;

    private byte[] _emptyBytes = null!;
    private byte[] _memCmpBytes257A = null!;
    private byte[] _memCmpBytes257B = null!;

    private NativeBuffer<byte> _nativeBuf257A = null!;
    private NativeBuffer<byte> _nativeBuf257B = null!;
    private NativeBuffer<byte> _dispatchArena = null!;
    private ReadOnlyPtr<byte> _roPtr257A;
    private ReadOnlyPtr<byte> _roPtr257B;

    private NativeUtf8CString _nativeUtf8Str95 = null!;
    private NativeUtf8CString _nativeUtf8Str257 = null!;
    private ReadOnlyUtf8CString _roUtf8CString95;
    private ReadOnlyUtf8CString _roUtf8CString257;

    private BenchCallbackContext _callbackContext = null!;
    private GCHandle<BenchCallbackContext> _gcHandleContext;

    private BenchSliceDispatchFn[] _shuffledCallbacks64 = null!;
    private ReadOnlyPtrSpan<byte>[] _heterogeneousSlices64 = null!;

    private static string BuildExactMixedUtf8String(int exactUtf8ByteLength)
    {
        ReadOnlySpan<string> multibyteTokens =
        [
            "Ж",
            "漢",
            "\uD83D\uDE80",
            "я"
        ];

        var sb = new StringBuilder(exactUtf8ByteLength);
        int utf8Bytes = 0;
        int step = 0;
        while (utf8Bytes < exactUtf8ByteLength)
        {
            int remaining = exactUtf8ByteLength - utf8Bytes;
            if ((step % 15) == 7)
            {
                string token = multibyteTokens[(step / 15) % multibyteTokens.Length];
                int tokenBytes = Encoding.UTF8.GetByteCount(token);
                if (tokenBytes <= remaining)
                {
                    sb.Append(token);
                    utf8Bytes += tokenBytes;
                    step++;
                    continue;
                }
            }

            sb.Append((char)('a' + (step % 26)));
            utf8Bytes++;
            step++;
        }

        return sb.ToString();
    }

    [GlobalSetup]
    public void Setup()
    {
        _seed = 0x1357_2468;
        _factor = 31;
        _bias = 0x5A5A_3C3C;
        _negativeSeed = -777_123;
        _intScale = 17;
        _intOffset = 1024;
        _longSeed = 0x0123_4567_89AB_CDEFL;
        _longScale = 13L;
        _longOffset = 0x0001_0002_0003_0004L;
        _byteCount257 = OddLen257;

        _scalarFn = BenchScalarMathCallback.Instance;
        _rawScalarFn = _scalarFn.Pointer;

        _cRuntimeHandle = CRuntimeNative.LoadCRuntime();
        Ptr absPtr = Ptr.FromPointer(NativeLibrary.GetExport(_cRuntimeHandle, "abs"));
        _cRuntimeAbsNormalFn = BenchNativeLeafCdeclFn.FromPointer(absPtr);
        _cRuntimeAbsSuppressGcFn = BenchNativeLeafSuppressGcFn.FromPointer(absPtr);

        _genTransformIntFn = BenchMonomorphizedTransformCallback.Instance;
        _genTransformLongFn = BenchMonomorphizedTransformCallback.Instance;
        _struct64Fn = BenchStruct64InRefOutCallback.Instance;

        _pinUtf8StringFn = BenchPinUtf8StringFn.FromPointer(&BenchNativeTargets.ScanNullTerminatedLength);
        _pinSpanFn = BenchPinReadOnlySpanFn.FromPointer(&BenchNativeTargets.FoldPinnedBuffer);
        _pinArrayFn = BenchPinByteArrayFn.FromPointer(&BenchNativeTargets.FoldPinnedBuffer);
        _pinNativeBufferFn = BenchPinNativeBufferFn.FromPointer(&BenchNativeTargets.FoldPinnedBuffer);

        _roCStringLenFn = BenchReadOnlyCStringLenCallback.Instance;
        _primitivesAbiFn = BenchPrimitivesAbiCallback.Instance;
        _gcHandleStateFn = BenchGcHandleStateCallback.Instance;

        _payload64Source = BenchPayload64.Create(0x0123_4567_89AB_0001L);
        _payload64Init = BenchPayload64.Create(0x0011_2233_4455_6677L);
        _sampleHandle = new GenNativeHandle(unchecked((nint)0x7FFF_1234_5678L));
        _fastPathFlag = Bool8.True;
        _previousStateFlag = Bool32.False;
        _inlineUtf8Str53 = BenchInlineUtf8Str64.FromString(TestData.GetString(InlineOddLen53, Charset.Ascii));

        _str95Mixed = BuildExactMixedUtf8String(OddLen95);
        _str257Mixed = BuildExactMixedUtf8String(OddLen257);
        _utf8Str95 = Utf8String.FromString(_str95Mixed);
        _utf8Str257 = Utf8String.FromString(_str257Mixed);

        _emptyBytes = [];
        _memCmpBytes257A = new byte[OddLen257];
        _memCmpBytes257B = new byte[OddLen257];
        for (int i = 0; i < OddLen257; i++)
        {
            byte b = (byte)((i * 37 + 19) | 1);
            _memCmpBytes257A[i] = b;
            _memCmpBytes257B[i] = b;
        }

        _memCmpBytes257B[OddLen257 - 1] = (byte)(_memCmpBytes257A[OddLen257 - 1] ^ 0x02);

        _nativeBuf257A = NativeBuffer<byte>.FromSpan(_memCmpBytes257A, alignment: 64);
        _nativeBuf257B = NativeBuffer<byte>.FromSpan(_memCmpBytes257B, alignment: 64);
        _roPtr257A = ReadOnlyPtr<byte>.FromPointer(_nativeBuf257A.Pointer.Value);
        _roPtr257B = ReadOnlyPtr<byte>.FromPointer(_nativeBuf257B.Pointer.Value);

        _nativeUtf8Str95 = NativeUtf8CString.FromString(_str95Mixed);
        _nativeUtf8Str257 = NativeUtf8CString.FromString(_str257Mixed);
        _roUtf8CString95 = _nativeUtf8Str95.AsCString();
        _roUtf8CString257 = _nativeUtf8Str257.AsCString();

        _callbackContext = new BenchCallbackContext
        {
            Accumulator = 100,
            LastTagByte = 0
        };
        _gcHandleContext = new GCHandle<BenchCallbackContext>(_callbackContext);

        _dispatchArena = NativeBuffer<byte>.Allocate(DispatchArenaBytes, clear: false, alignment: 64);
        Span<byte> arenaSpan = _dispatchArena.AsSpan();
        for (int i = 0; i < arenaSpan.Length; i++)
        {
            arenaSpan[i] = (byte)((i * 73) ^ 0xA5);
        }

        BenchSliceDispatchFn[] prototypes =
        [
            BenchSliceFnvCallback.Instance,
            BenchSliceRotateXorCallback.Instance,
            BenchSliceDjb2Callback.Instance,
            BenchSliceStrideFoldCallback.Instance
        ];

        _shuffledCallbacks64 = new BenchSliceDispatchFn[BatchSize];
        _heterogeneousSlices64 = new ReadOnlyPtrSpan<byte>[BatchSize];
        ReadOnlyPtrSpan<byte> arenaPtrSpan = _dispatchArena.AsReadOnlyPtrSpan();
        for (int i = 0; i < BatchSize; i++)
        {
            _shuffledCallbacks64[i] = prototypes[i & 3];
            int length = AwkwardSliceLengths[i % AwkwardSliceLengths.Length];
            int offset = (i * 11) % (DispatchArenaBytes - OddLen257);
            _heterogeneousSlices64[i] = length == 0 ? ReadOnlyPtrSpan<byte>.Empty : arenaPtrSpan.Slice(offset, length);
        }

        var rng = new Random(0x5F37_59DF);
        rng.Shuffle(_shuffledCallbacks64);
        rng.Shuffle(_heterogeneousSlices64);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_gcHandleContext.IsAllocated)
        {
            _gcHandleContext.Dispose();
            _gcHandleContext = default;
        }

        _nativeBuf257A?.Dispose();
        _nativeBuf257A = null!;

        _nativeBuf257B?.Dispose();
        _nativeBuf257B = null!;

        _dispatchArena?.Dispose();
        _dispatchArena = null!;

        _nativeUtf8Str95?.Dispose();
        _nativeUtf8Str95 = null!;

        _nativeUtf8Str257?.Dispose();
        _nativeUtf8Str257 = null!;

        if (_cRuntimeHandle != 0)
        {
            NativeLibrary.Free(_cRuntimeHandle);
            _cRuntimeHandle = 0;
        }
    }

    [Benchmark]
    public int FnPtr_Scalar_Cdecl_Invoke_Checked() => _scalarFn.Invoke(_seed, _factor, _bias);

    [Benchmark]
    public int FnPtr_Scalar_Cdecl_InvokeUnchecked() => _scalarFn.InvokeUnchecked(_seed, _factor, _bias);

    [Benchmark]
    public int FnPtr_Scalar_Cdecl_RawDelegatePtr_Baseline() => _rawScalarFn(_seed, _factor, _bias);

    [Benchmark]
    public int FnPtr_NativeAbs_Cdecl_WithGCTransition() => _cRuntimeAbsNormalFn.InvokeUnchecked(_negativeSeed);

    [Benchmark]
    public int FnPtr_NativeAbs_Cdecl_SuppressGCTransition() => _cRuntimeAbsSuppressGcFn.InvokeUnchecked(_negativeSeed);

    [Benchmark]
    public int FnPtr_GenericMonomorphized_Int32() => _genTransformIntFn.Invoke(_seed, in _intScale, in _intOffset);

    [Benchmark]
    public long FnPtr_GenericMonomorphized_Int64() => _genTransformLongFn.Invoke(_longSeed, in _longScale, in _longOffset);

    [Benchmark]
    public long FnPtr_Struct64_InRefOut_NoSkipLocalsInit()
    {
        BenchPayload64 state = _payload64Init;
        long sum = _struct64Fn.InvokeUnchecked(in _payload64Source, ref state, out BenchPayload64 snapshot);
        return sum ^ snapshot.Lane5;
    }

    [Benchmark]
    [SkipLocalsInit]
    public long FnPtr_Struct64_InRefOut_SkipLocalsInit()
    {
        BenchPayload64 state = _payload64Init;
        long sum = _struct64Fn.InvokeUnchecked(in _payload64Source, ref state, out BenchPayload64 snapshot);
        return sum ^ snapshot.Lane5;
    }

    [Benchmark]
    public nuint FnPtr_Pin_Utf8String_Odd95B() => _pinUtf8StringFn.Invoke(_utf8Str95);

    [Benchmark]
    public nuint FnPtr_Pin_Utf8String_Odd257B() => _pinUtf8StringFn.Invoke(_utf8Str257);

    [Benchmark]
    public uint FnPtr_Pin_ReadOnlySpan_Odd257B() => _pinSpanFn.Invoke(_memCmpBytes257A, _memCmpBytes257A.Length);

    [Benchmark]
    public uint FnPtr_Pin_ByteArray_Odd257B() => _pinArrayFn.Invoke(_memCmpBytes257A, _memCmpBytes257A.Length);

    [Benchmark]
    public uint FnPtr_Pin_EmptySpanAndEmptyArray_Edge() => _pinSpanFn.Invoke(ReadOnlySpan<byte>.Empty, 0) + _pinArrayFn.Invoke(_emptyBytes, _emptyBytes.Length);

    [Benchmark]
    public uint FnPtr_KeepAlive_NativeBuffer_Odd257B() => _pinNativeBufferFn.Invoke(_nativeBuf257A, _nativeBuf257A.Length);

    [Benchmark]
    public int FnPtr_KeepAlive_NativeUtf8CString_Odd257B()
    {
        int length = _roCStringLenFn.Invoke(_nativeUtf8Str257.AsCString());
        GC.KeepAlive(_nativeUtf8Str257);
        return length;
    }

    [Benchmark]
    public nint FnPtr_PrimitivesAbi_CString_Handle_Bool8_Bool32()
    {
        GenNativeHandle next = _primitivesAbiFn.Invoke(
            _roUtf8CString95,
            _sampleHandle,
            _fastPathFlag,
            _previousStateFlag,
            out Bool8 wasNonEmpty,
            out Bool32 nextState);
        return next.Value + (wasNonEmpty ? 1 : 0) + (nextState ? 2 : 0);
    }

    [Benchmark]
    public int FnPtr_GcHandleState_Callback_RoundTrip()
    {
        GCHandle<BenchCallbackContext> returned = _gcHandleStateFn.Invoke(
            _gcHandleContext,
            _intScale,
            _roUtf8CString95,
            out ReadOnlyUtf8CString tagOut);
        return returned.Target.LastTagByte + (tagOut.IsEmpty ? 0 : 1);
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public uint FnPtr_HeterogeneousBatch64_ShuffledCallbacks()
    {
        ReadOnlySpan<BenchSliceDispatchFn> callbacks = _shuffledCallbacks64;
        ReadOnlySpan<ReadOnlyPtrSpan<byte>> slices = _heterogeneousSlices64;
        uint acc = (uint)_seed;
        for (int i = 0; i < callbacks.Length; i++)
        {
            acc = callbacks[i].Invoke(slices[i], acc);
        }

        return acc;
    }

    [Benchmark]
    public nuint PInvoke_StrLen_Utf8String_ZeroCopy_257B() => CRuntimeNative.StrLenUtf8String(_utf8Str257);

    [Benchmark]
    public nuint PInvoke_StrLen_ReadOnlyUtf8CString_Blittable_257B() => CRuntimeNative.StrLenReadOnlyCString(_roUtf8CString257);

    [Benchmark]
    public nuint PInvoke_StrLen_NativeUtf8CString_KeepAlive_257B() => CRuntimeNative.StrLenNativeUtf8CString(_nativeUtf8Str257);

    [Benchmark]
    public nuint PInvoke_StrLen_InlineUtf8Str64_ByIn_53B() => CRuntimeNative.StrLenInlineUtf8Str64(in _inlineUtf8Str53);

    [Benchmark]
    [SkipLocalsInit]
    public nuint PInvoke_StrLen_Utf8ScopedCString_Odd95Mixed_Stack()
    {
        Span<byte> buffer = stackalloc byte[256];
        using Utf8ScopedCString scoped = Utf8ScopedCString.FromString(_str95Mixed, buffer);
        return CRuntimeNative.StrLenReadOnlyCString(scoped.AsCString());
    }

    [Benchmark]
    public nuint PInvoke_StrLen_BclStringUtf8_Odd95Mixed_Stack() => CRuntimeNative.StrLenBclUtf8(_str95Mixed);

    [Benchmark]
    [SkipLocalsInit]
    public nuint PInvoke_StrLen_Utf8ScopedCString_Odd257_Heap()
    {
        Span<byte> buffer = stackalloc byte[256];
        using Utf8ScopedCString scoped = Utf8ScopedCString.FromString(_str257Mixed, buffer);
        return CRuntimeNative.StrLenReadOnlyCString(scoped.AsCString());
    }

    [Benchmark]
    public nuint PInvoke_StrLen_BclStringUtf8_Odd257_Heap() => CRuntimeNative.StrLenBclUtf8(_str257Mixed);

    [Benchmark]
    public int PInvoke_MemCmp_NativeBuffer_LateDiff257B() => CRuntimeNative.MemCmpNativeBuffer(_nativeBuf257A, _nativeBuf257B, _byteCount257);

    [Benchmark]
    public int PInvoke_MemCmp_ReadOnlyPtr_LateDiff257B() => CRuntimeNative.MemCmpReadOnlyPtr(_roPtr257A, _roPtr257B, _byteCount257);

    [Benchmark]
    public int PInvoke_MemCmp_BclReadOnlySpan_LateDiff257B() => CRuntimeNative.MemCmpBclReadOnlySpan(_memCmpBytes257A, _memCmpBytes257B, _byteCount257);
}

internal static unsafe class BenchNativeTargets
{
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static nuint ScanNullTerminatedLength(byte* utf8) => utf8 is null ? 0 : (nuint)MemoryMarshal.CreateReadOnlySpanFromNullTerminated(utf8).Length;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static uint FoldPinnedBuffer(byte* data, int length)
    {
        if (data is null || length <= 0)
        {
            return 0u;
        }

        uint acc = (uint)length ^ data[0];
        for (int i = 0; i < length; i += 32)
        {
            acc = (acc * 33u) ^ data[i];
        }

        return acc ^ ((uint)data[length - 1] << 8);
    }
}

internal static partial class CRuntimeNative
{
    private const string CLibName = "clib";

    static CRuntimeNative() => NativeLibrary.SetDllImportResolver(typeof(CRuntimeNative).Assembly, ResolveCRuntime);

    internal static nint LoadCRuntime()
    {
        if (OperatingSystem.IsWindows())
        {
            return NativeLibrary.Load("ucrtbase");
        }

        if (OperatingSystem.IsMacOS())
        {
            return NativeLibrary.Load("libSystem.dylib");
        }

        return NativeLibrary.TryLoad("libc.so.6", out nint handle) ? handle : NativeLibrary.Load("c");
    }

    [LibraryImport(CLibName, EntryPoint = "strlen")]
    internal static partial nuint StrLenUtf8String(Utf8String str);

    [LibraryImport(CLibName, EntryPoint = "strlen")]
    internal static partial nuint StrLenReadOnlyCString(ReadOnlyUtf8CString str);

    [LibraryImport(CLibName, EntryPoint = "strlen")]
    internal static partial nuint StrLenNativeUtf8CString(NativeUtf8CString? str);

    [LibraryImport(CLibName, EntryPoint = "strlen")]
    internal static partial nuint StrLenInlineUtf8Str64(in BenchInlineUtf8Str64 str);

    [LibraryImport(CLibName, EntryPoint = "strlen", StringMarshalling = StringMarshalling.Utf8)]
    internal static partial nuint StrLenBclUtf8(string str);

    [LibraryImport(CLibName, EntryPoint = "memcmp")]
    internal static partial int MemCmpNativeBuffer(NativeBuffer<byte>? left, NativeBuffer<byte>? right, nuint byteCount);

    [LibraryImport(CLibName, EntryPoint = "memcmp")]
    internal static partial int MemCmpReadOnlyPtr(ReadOnlyPtr<byte> left, ReadOnlyPtr<byte> right, nuint byteCount);

    [LibraryImport(CLibName, EntryPoint = "memcmp")]
    internal static partial int MemCmpBclReadOnlySpan(ReadOnlySpan<byte> left, ReadOnlySpan<byte> right, nuint byteCount);

    private static nint ResolveCRuntime(string libraryName, Assembly assembly, DllImportSearchPath? searchPath) => libraryName == CLibName ? LoadCRuntime() : 0;
}
