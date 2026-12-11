using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[InlineBuffer(64)]
public partial struct GenGenericBuffer64<TItem>;

[InlineList(64)]
public partial struct GenGenericList64<TItem>;

[Handle(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct GenNativeHandle;

[Handle<uint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct GenUInt32Handle;

[MemoryDiagnoser]
public class GeneratedTypesAndHandlesBenchmarks
{
    private int _seed;
    private int[] _int29 = null!;
    private string[] _string29 = null!;

    private GenGenericBuffer64<int> _filledGenIntBuf64;
    private GenGenericList64<int> _filledGenIntList53;
    private GenGenericList64<int> _workGenIntList29;
    private InlineList<int, InlineBuffer64<int>> _filledPrimIntList53;

    private GenGenericBuffer64<byte> _filledGenByteBuf64;
    private GenGenericList64<byte> _filledGenByteList64;
    private byte[] _expectedUtf8Payload = null!;
    private GenGenericList64<char> _filledGenCharList64;
    private char[] _expectedUtf16Payload = null!;

    private GenNativeHandle _sampleNativeHandle;
    private GenNativeHandle[] _nativeHandlesA = null!;
    private GenNativeHandle[] _nativeHandlesB = null!;
    private GenUInt32Handle[] _uintHandlesA = null!;
    private GenUInt32Handle[] _uintHandlesB = null!;
    private uint[] _rawUIntsA = null!;
    private uint[] _rawUIntsB = null!;
    private byte[] _utf8Dest = null!;

    [GlobalSetup]
    public void Setup()
    {
        _seed = 42;
        _int29 = new int[29];
        _string29 = new string[29];
        for (int i = 0; i < 29; i++)
        {
            _int29[i] = i + 10;
            _string29[i] = $"gen_{i}";
        }

        _filledGenIntBuf64 = default;
        for (int i = 0; i < 64; i++)
        {
            _filledGenIntBuf64[i] = i + 1;
        }

        _filledGenIntList53 = default;
        _filledPrimIntList53 = default;
        for (int i = 0; i < 53; i++)
        {
            _filledGenIntList53.Append(i + 1);
            _filledPrimIntList53.Append(i + 1);
        }

        _workGenIntList29 = default;
        for (int i = 0; i < 29; i++)
        {
            _workGenIntList29.Append(i + 1);
        }

        ReadOnlySpan<byte> utf8Sample = "vkGetPhysicalDeviceProperties2\0\0"u8;
        _filledGenByteBuf64 = GenGenericBuffer64<byte>.FromSpan(utf8Sample);

        _expectedUtf8Payload = "VkQueueFamily_07"u8.ToArray();
        _filledGenByteList64 = GenGenericList64<byte>.FromSpan(_expectedUtf8Payload);

        _expectedUtf16Payload = "Direct3D12_Adapter_0".ToCharArray();
        _filledGenCharList64 = GenGenericList64<char>.FromSpan(_expectedUtf16Payload);

        // "GenNativeHandle(0x7FFF1234ABCD)" = 31 bytes (exceeds 20-byte small buffer inside hex payload)
        _sampleNativeHandle = new GenNativeHandle(unchecked((nint)0x7FFF_1234_ABCDL));
        _utf8Dest = new byte[128];

        var rng = new Random(0x4A4D_1E64);
        _nativeHandlesA = new GenNativeHandle[64];
        _nativeHandlesB = new GenNativeHandle[64];
        _uintHandlesA = new GenUInt32Handle[64];
        _uintHandlesB = new GenUInt32Handle[64];
        _rawUIntsA = new uint[64];
        _rawUIntsB = new uint[64];

        for (int i = 0; i < 64; i++)
        {
            // Include ~20% Null handles and varied signed/unsigned magnitudes so branches are unpredictable
            nint na = rng.Next(5) == 0 ? 0 : (nint)rng.NextInt64(1, 0x7FFF_FFFF_FFFFL);
            nint nb = rng.Next(5) == 0 ? 0 : (nint)rng.NextInt64(1, 0x7FFF_FFFF_FFFFL);
            _nativeHandlesA[i] = new GenNativeHandle(na);
            _nativeHandlesB[i] = new GenNativeHandle(nb);

            uint ua = (uint)rng.NextInt64(0, 0x1_0000_0000L);
            uint ub = (uint)rng.NextInt64(0, 0x1_0000_0000L);
            _rawUIntsA[i] = ua;
            _rawUIntsB[i] = ub;
            _uintHandlesA[i] = new GenUInt32Handle(ua);
            _uintHandlesB[i] = new GenUInt32Handle(ub);
        }
    }

    // =========================================================================
    // 1. Generated [InlineBuffer] vs [InlineList] Partial Init (Odd 29) & SkipLocalsInit
    // =========================================================================

    [Benchmark]
    public int GenBuffer64_FromSpan_Odd29_Int32()
    {
        var buf = GenGenericBuffer64<int>.FromSpan(_int29);
        return ConsumeGenBuffer(in buf);
    }

    [Benchmark]
    public int GenList64_FromSpan_Odd29_Int32_NoSkipLocals()
    {
        var list = GenGenericList64<int>.FromSpan(_int29);
        return ConsumeGenList(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int GenList64_FromSpan_Odd29_Int32_SkipLocalsInit()
    {
        var list = GenGenericList64<int>.FromSpan(_int29);
        return ConsumeGenList(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PrimList64_FromSpan_Odd29_Int32_SkipLocalsInit()
    {
        var list = InlineList<int, InlineBuffer64<int>>.FromSpan(_int29);
        return ConsumePrimList(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int GenStringList64_FromSpanAndClear_Odd29()
    {
        var list = GenGenericList64<string>.FromSpan(_string29);
        int edgeLen = list[0].Length + list[28].Length;
        list.Clear();
        return edgeLen + ConsumeGenStringList(ref list);
    }

    // =========================================================================
    // 2. Generated [InlineList(64)] vs Runtime InlineList<int, InlineBuffer64<int>>
    // =========================================================================

    [Benchmark]
    [SkipLocalsInit]
    public int GenList64_Append53_And_Sum()
    {
        GenGenericList64<int> list = new(default);
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            list.Append(i + seed);
        }

        int sum = 0;
        foreach (int item in list)
        {
            sum += item;
        }

        return sum;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PrimList64_Append53_And_Sum()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            list.Append(i + seed);
        }

        int sum = 0;
        foreach (int item in list)
        {
            sum += item;
        }

        return sum;
    }

    [Benchmark]
    public int GenList64_InsertMid_OverlapStraddle_Odd13()
    {
        _workGenIntList29.Insert(11, _workGenIntList29.AsReadOnlySpan(5, 13));
        int res = _workGenIntList29[11] + _workGenIntList29.Count;
        _workGenIntList29.Pop(13);
        return res;
    }

    // =========================================================================
    // 3. Generic Dispatch: IInlineBuffer & IInlineList (static abstract in/ref)
    // =========================================================================

    [Benchmark]
    public int GenericDispatch_IInlineBuffer_Sum53_ByIn()
        => SumViaBufferInterface(in _filledGenIntBuf64, 53);

    [Benchmark]
    public int GenericDispatch_IInlineList_Sum53_ByIn()
        => SumViaListInterfaceByIn(in _filledGenIntList53);

    [Benchmark]
    public int GenericDispatch_IInlineList_ReadCount_ByIn_ZeroCopy()
        => ReadCountViaListInterfaceByIn(in _filledGenIntList53);

    [Benchmark]
    public int GenericDispatch_IInlineList_ReadCount_ByRef_ZeroCopy()
        => ReadCountViaListInterfaceByRef(ref _filledGenIntList53);

    // =========================================================================
    // 4. UTF-8 & UTF-16 View Projections on Generated [InlineList] & [InlineBuffer]
    // =========================================================================

    [Benchmark]
    public bool ViewProj_GenByteList64_ReadOnlyUtf8Equals()
    {
        ReadOnlyUtf8StringView view = _filledGenByteList64.AsReadOnlyUtf8View();
        return view.IsAscii && view.Equals(ReadOnlyUtf8StringView.FromUtf8Span(_expectedUtf8Payload));
    }

    [Benchmark]
    public bool ViewProj_GenCharList64_ReadOnlyUtf16Equals()
    {
        ReadOnlyUtf16StringView view = _filledGenCharList64.AsReadOnlyUtf16View();
        return view.IsAscii && view.Equals(ReadOnlyUtf16StringView.FromUtf16Span(_expectedUtf16Payload));
    }

    [Benchmark]
    public int ViewProj_GenByteBuffer64_ReadOnlyUtf8NullScan()
    {
        ReadOnlyUtf8StringView view = _filledGenByteBuf64.AsReadOnlyUtf8View();
        int len = ReadOnlyUtf8StringView.GetNullTerminatedLength(view.Span);
        return view.Slice(0, len).Length;
    }

    // =========================================================================
    // 5. Source-Generated [Handle] & [Handle<uint>]: Operators, CompareTo & TryFormat
    // =========================================================================

    [Benchmark]
    public int Handle_TruthinessAndEquality_Batch64()
    {
        ReadOnlySpan<GenNativeHandle> a = _nativeHandlesA;
        ReadOnlySpan<GenNativeHandle> b = _nativeHandlesB;
        int acc = 0;
        for (int i = 0; i < a.Length; i++)
        {
            GenNativeHandle ha = a[i];
            GenNativeHandle hb = b[i];
            if (ha)
                acc++;
            if (!hb)
                acc += 2;
            if (ha == hb)
                acc += 4;
        }

        return acc;
    }

    [Benchmark]
    public int Handle_LessThan_Batch64()
    {
        ReadOnlySpan<GenUInt32Handle> a = _uintHandlesA;
        ReadOnlySpan<GenUInt32Handle> b = _uintHandlesB;
        int count = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] < b[i])
                count++;
        }

        return count;
    }

    [Benchmark]
    public int Baseline_RawUInt32_LessThan_Batch64()
    {
        ReadOnlySpan<uint> a = _rawUIntsA;
        ReadOnlySpan<uint> b = _rawUIntsB;
        int count = 0;
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] < b[i])
                count++;
        }

        return count;
    }

    [Benchmark]
    public int Handle_CompareTo_Batch64()
    {
        ReadOnlySpan<GenNativeHandle> a = _nativeHandlesA;
        ReadOnlySpan<GenNativeHandle> b = _nativeHandlesB;
        int acc = 0;
        for (int i = 0; i < a.Length; i++)
        {
            acc += a[i].CompareTo(b[i]);
        }

        return acc;
    }

    [Benchmark]
    public int Handle_TryFormat_Utf8_DefaultWrapper()
    {
        _ = _sampleNativeHandle.TryFormat(_utf8Dest.AsSpan(), out int written);
        return written;
    }

    [Benchmark]
    public int Handle_TryFormat_Utf8_ExplicitHex()
    {
        _ = _sampleNativeHandle.TryFormat(_utf8Dest.AsSpan(), out int written, "X");
        return written;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Handle_TryFormat_Utf8_SmallBufRetry()
    {
        // 20 bytes fits prefix "GenNativeHandle(0x" (18B) then fails mid-hex -> retries into 128B destination
        Span<byte> small = stackalloc byte[20];
        if (!_sampleNativeHandle.TryFormat(small, out int written))
        {
            _ = _sampleNativeHandle.TryFormat(_utf8Dest.AsSpan(), out written);
        }

        return written;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeGenBuffer(in GenGenericBuffer64<int> buf)
        => buf[0] + buf[28] + buf[63];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeGenList(ref GenGenericList64<int> list)
        => list.Count + list[0] + list[28];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumePrimList(ref InlineList<int, InlineBuffer64<int>> list)
        => list.Count + list[0] + list[28];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeGenStringList(ref GenGenericList64<string> list)
        => list.Count;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int SumViaBufferInterface<TBuffer>(in TBuffer buffer, int activeLength)
        where TBuffer : struct, IInlineBuffer<TBuffer, int>
    {
        int sum = 0;
        foreach (int item in TBuffer.AsReadOnlySpan(in buffer, activeLength))
        {
            sum += item;
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int SumViaListInterfaceByIn<TList>(in TList list)
        where TList : struct, IInlineList<TList, int>
    {
        int sum = 0;
        foreach (int item in TList.AsReadOnlySpan(in list))
        {
            sum += item;
        }

        return sum;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadCountViaListInterfaceByIn<TList>(in TList list)
        where TList : struct, IInlineList<TList, int>
        => TList.GetCount(in list);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadCountViaListInterfaceByRef<TList>(ref TList list)
        where TList : struct, IInlineList<TList, int>
        => TList.GetCount(in list);
}
