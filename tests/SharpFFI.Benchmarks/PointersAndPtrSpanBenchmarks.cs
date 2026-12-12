using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class PointersAndPtrSpanBenchmarks
{
    private const int ArenaIntCapacity = 1024;
    private const int BatchSize = 64;
    private const int OddLen53 = 53;
    private const int OddLen95 = 95;
    private const int OddLen135 = 135;
    private const int OddLen257 = 257;
    private const int OverlapCapacity = 270;

    private int _len53;
    private int _len95;
    private int _len135;
    private int _len257;

    private int* _arenaInts;
    private int** _rawPtrBatch64;
    private int** _rawRoPtrBatch64;
    private int** _cmpLeftRaw64;
    private int** _cmpRightRaw64;
    private void** _cmpLeftVoidRaw64;
    private void** _cmpRightVoidRaw64;

    private byte* _ntByteAlignedBlock;
    private byte* _ntByteUnalignedBlock;
    private char* _ntCharBlock;
    private int* _ntIntBlock;
    private int* _nativeInts257;
    private int* _overlapInts270;
    private byte* _unalignedUtf8Block95;

    private Ptr<byte> _ntByteAligned135;
    private Ptr<byte> _ntByteUnalignedPlus1_135;
    private ReadOnlyPtr<char> _ntCharOdd135;
    private Ptr<int> _ntIntOdd135;
    private PtrSpan<int> _ptrSpan53;
    private ReadOnlyPtrSpan<int> _roPtrSpan53;
    private PtrSpan<int> _ptrSpan257;
    private ReadOnlyPtrSpan<int> _roPtrSpan257;
    private PtrSpan<int> _overlapPtrSpan270;
    private Ptr _formatPtr;
    private Ptr<byte> _unalignedUtf8PtrPlus3_95;

    private Ptr<int>[] _mutPtrBatch64 = null!;
    private ReadOnlyPtr<int>[] _roPtrBatch64 = null!;
    private int[] _offsets64 = null!;
    private nuint[] _uOffsets64 = null!;
    private Ptr<int>[] _cmpLeftTyped64 = null!;
    private ReadOnlyPtr<int>[] _cmpRightTyped64 = null!;
    private Ptr[] _cmpLeftUntyped64 = null!;
    private ReadOnlyPtr[] _cmpRightUntyped64 = null!;
    private int[] _copyDest257 = null!;
    private byte[] _utf8FormatDest = null!;

    private CallbackState _callbackTarget = null!;
    private int[] _pinnedArray = null!;
    private string _pinnedString = null!;
    private BlittableObjectPayload _pinnedPayload = null!;

    private GCHandle<CallbackState> _strongHandle;
    private WeakGCHandle<CallbackState> _weakHandle;
    private PinnedGCHandle<int[]> _pinnedArrayHandle;
    private PinnedGCHandle<string> _pinnedStringHandle;
    private PinnedGCHandle<BlittableObjectPayload> _pinnedObjectHandle;

    private static byte[] BuildExactMixedUtf8Bytes(int exactByteLength)
    {
        string candidate = TestData.GetString(exactByteLength, Charset.MixedUnicode);
        var result = new byte[exactByteLength];
        int written = 0;
        foreach (Rune rune in candidate.EnumerateRunes())
        {
            int runeBytes = rune.Utf8SequenceLength;
            if (written + runeBytes > exactByteLength)
            {
                break;
            }

            _ = rune.EncodeToUtf8(result.AsSpan(written));
            written += runeBytes;
        }

        while (written < exactByteLength)
        {
            result[written] = (byte)('a' + (written % 26));
            written++;
        }

        return result;
    }

    private static nuint NextSyntheticAddress(Random rng) => rng.Next(10) switch
    {
        < 2 => 0,
        < 5 => ((nuint)1 << (sizeof(nuint) * 8 - 1)) | unchecked((nuint)rng.NextInt64(0x1000, 0x7FFF_FFFF_0000L)),
        _ => unchecked((nuint)rng.NextInt64(0x1000, 0x7FFF_FFFF_0000L))
    };

    [GlobalSetup]
    public void Setup()
    {
        _len53 = OddLen53;
        _len95 = OddLen95;
        _len135 = OddLen135;
        _len257 = OddLen257;

        _arenaInts = (int*)NativeMemory.AlignedAlloc(ArenaIntCapacity * sizeof(int), 64);
        for (int i = 0; i < ArenaIntCapacity; i++)
        {
            _arenaInts[i] = (i * 37) ^ 0x5A5A;
        }

        _rawPtrBatch64 = (int**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(int*), 64);
        _rawRoPtrBatch64 = (int**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(int*), 64);
        _cmpLeftRaw64 = (int**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(int*), 64);
        _cmpRightRaw64 = (int**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(int*), 64);
        _cmpLeftVoidRaw64 = (void**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(void*), 64);
        _cmpRightVoidRaw64 = (void**)NativeMemory.AlignedAlloc(BatchSize * (nuint)sizeof(void*), 64);

        _mutPtrBatch64 = new Ptr<int>[BatchSize];
        _roPtrBatch64 = new ReadOnlyPtr<int>[BatchSize];
        _offsets64 = new int[BatchSize];
        _uOffsets64 = new nuint[BatchSize];
        _cmpLeftTyped64 = new Ptr<int>[BatchSize];
        _cmpRightTyped64 = new ReadOnlyPtr<int>[BatchSize];
        _cmpLeftUntyped64 = new Ptr[BatchSize];
        _cmpRightUntyped64 = new ReadOnlyPtr[BatchSize];

        var rng = new Random(0x5054_5236);
        for (int i = 0; i < BatchSize; i++)
        {
            int idxMut = rng.Next(64, ArenaIntCapacity - 128);
            int idxRo = rng.Next(64, ArenaIntCapacity - 128);
            int offset = rng.Next(-31, 32);
            nuint uOffset = (nuint)rng.Next(0, 64);

            int* rawMut = _arenaInts + idxMut;
            int* rawRo = _arenaInts + idxRo;

            _rawPtrBatch64[i] = rawMut;
            _rawRoPtrBatch64[i] = rawRo;
            _mutPtrBatch64[i] = Ptr<int>.FromPointer(rawMut);
            _roPtrBatch64[i] = ReadOnlyPtr<int>.FromPointer(rawRo);
            _offsets64[i] = offset;
            _uOffsets64[i] = uOffset;

            nuint addrLt = NextSyntheticAddress(rng);
            nuint addrRt = rng.Next(5) == 0 ? addrLt : NextSyntheticAddress(rng);
            nuint addrLu = NextSyntheticAddress(rng);
            nuint addrRu = rng.Next(5) == 0 ? addrLu : NextSyntheticAddress(rng);

            Ptr<int> lt = Ptr<int>.FromPointer(addrLt);
            ReadOnlyPtr<int> rt = ReadOnlyPtr<int>.FromPointer(addrRt);
            Ptr lu = Ptr.FromPointer(addrLu);
            ReadOnlyPtr ru = ReadOnlyPtr.FromPointer(addrRu);

            _cmpLeftTyped64[i] = lt;
            _cmpRightTyped64[i] = rt;
            _cmpLeftUntyped64[i] = lu;
            _cmpRightUntyped64[i] = ru;
            _cmpLeftRaw64[i] = lt.Value;
            _cmpRightRaw64[i] = rt.Value;
            _cmpLeftVoidRaw64[i] = lu.Value;
            _cmpRightVoidRaw64[i] = ru.Value;
        }

        byte[] ascii135 = TestData.GetUtf8Bytes(OddLen135, Charset.Ascii);
        _ntByteAlignedBlock = (byte*)NativeMemory.AlignedAlloc((nuint)(OddLen135 + 16), 64);
        ascii135.AsSpan().CopyTo(new Span<byte>(_ntByteAlignedBlock, OddLen135));
        _ntByteAlignedBlock[OddLen135] = 0;
        _ntByteAligned135 = Ptr<byte>.FromPointer(_ntByteAlignedBlock);

        _ntByteUnalignedBlock = (byte*)NativeMemory.AlignedAlloc((nuint)(OddLen135 + 16), 64);
        ascii135.AsSpan().CopyTo(new Span<byte>(_ntByteUnalignedBlock + 1, OddLen135));
        _ntByteUnalignedBlock[1 + OddLen135] = 0;
        _ntByteUnalignedPlus1_135 = Ptr<byte>.FromPointer(_ntByteUnalignedBlock + 1);

        string mixed135 = TestData.GetString(OddLen135, Charset.MixedUnicode);
        _ntCharBlock = (char*)NativeMemory.AlignedAlloc((nuint)((OddLen135 + 8) * sizeof(char)), 64);
        mixed135.AsSpan().CopyTo(new Span<char>(_ntCharBlock + 1, OddLen135));
        _ntCharBlock[1 + OddLen135] = '\0';
        _ntCharOdd135 = ReadOnlyPtr<char>.FromPointer(_ntCharBlock + 1);

        _ntIntBlock = (int*)NativeMemory.AlignedAlloc((OddLen135 + 4) * sizeof(int), 64);
        for (int i = 0; i < OddLen135; i++)
        {
            _ntIntBlock[i] = (i + 1) * 17;
        }

        _ntIntBlock[OddLen135] = 0;
        _ntIntOdd135 = Ptr<int>.FromPointer(_ntIntBlock);

        _nativeInts257 = (int*)NativeMemory.AlignedAlloc(OddLen257 * sizeof(int), 64);
        for (int i = 0; i < OddLen257; i++)
        {
            _nativeInts257[i] = (i * 13) + 7;
        }

        Ptr<int> base257 = Ptr<int>.FromPointer(_nativeInts257);
        _ptrSpan53 = base257.AsPtrSpan(OddLen53);
        _roPtrSpan53 = base257.AsReadOnlyPtrSpan(OddLen53);
        _ptrSpan257 = base257.AsPtrSpan(OddLen257);
        _roPtrSpan257 = base257.AsReadOnlyPtrSpan(OddLen257);

        _overlapInts270 = (int*)NativeMemory.AlignedAlloc(OverlapCapacity * sizeof(int), 64);
        for (int i = 0; i < OverlapCapacity; i++)
        {
            _overlapInts270[i] = i + 1;
        }

        _overlapPtrSpan270 = Ptr<int>.FromPointer(_overlapInts270).AsPtrSpan(OverlapCapacity);
        _copyDest257 = new int[OddLen257];

        _formatPtr = Ptr.FromPointer(unchecked((nuint)0x7FFF_1234_ABCDUL));
        _utf8FormatDest = new byte[64];

        byte[] mixedUtf8_95 = BuildExactMixedUtf8Bytes(OddLen95);
        _unalignedUtf8Block95 = (byte*)NativeMemory.AlignedAlloc((nuint)(OddLen95 + 16), 64);
        mixedUtf8_95.AsSpan().CopyTo(new Span<byte>(_unalignedUtf8Block95 + 3, OddLen95));
        _unalignedUtf8Block95[3 + OddLen95] = 0;
        _unalignedUtf8PtrPlus3_95 = Ptr<byte>.FromPointer(_unalignedUtf8Block95 + 3);

        _callbackTarget = new CallbackState { Token = 0x1357_2468 };
        _pinnedArray = new int[OddLen53];
        for (int i = 0; i < OddLen53; i++)
        {
            _pinnedArray[i] = (i * 11) + 3;
        }

        _pinnedString = mixed135;
        _pinnedPayload = new BlittableObjectPayload
        {
            First = 42,
            Second = 99
        };
        if (_pinnedPayload.First == _pinnedPayload.Second)
        {
            throw new InvalidOperationException();
        }

        _strongHandle = new GCHandle<CallbackState>(_callbackTarget);
        _weakHandle = new WeakGCHandle<CallbackState>(_callbackTarget);
        _pinnedArrayHandle = new PinnedGCHandle<int[]>(_pinnedArray);
        _pinnedStringHandle = new PinnedGCHandle<string>(_pinnedString);
        _pinnedObjectHandle = new PinnedGCHandle<BlittableObjectPayload>(_pinnedPayload);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        if (_strongHandle.IsAllocated)
        {
            _strongHandle.Dispose();
            _strongHandle = default;
        }

        if (_weakHandle.IsAllocated)
        {
            _weakHandle.Dispose();
            _weakHandle = default;
        }

        if (_pinnedArrayHandle.IsAllocated)
        {
            _pinnedArrayHandle.Dispose();
            _pinnedArrayHandle = default;
        }

        if (_pinnedStringHandle.IsAllocated)
        {
            _pinnedStringHandle.Dispose();
            _pinnedStringHandle = default;
        }

        if (_pinnedObjectHandle.IsAllocated)
        {
            _pinnedObjectHandle.Dispose();
            _pinnedObjectHandle = default;
        }

        if (_arenaInts is not null)
        {
            NativeMemory.AlignedFree(_arenaInts);
            _arenaInts = null;
        }

        if (_rawPtrBatch64 is not null)
        {
            NativeMemory.AlignedFree(_rawPtrBatch64);
            _rawPtrBatch64 = null;
        }

        if (_rawRoPtrBatch64 is not null)
        {
            NativeMemory.AlignedFree(_rawRoPtrBatch64);
            _rawRoPtrBatch64 = null;
        }

        if (_cmpLeftRaw64 is not null)
        {
            NativeMemory.AlignedFree(_cmpLeftRaw64);
            _cmpLeftRaw64 = null;
        }

        if (_cmpRightRaw64 is not null)
        {
            NativeMemory.AlignedFree(_cmpRightRaw64);
            _cmpRightRaw64 = null;
        }

        if (_cmpLeftVoidRaw64 is not null)
        {
            NativeMemory.AlignedFree(_cmpLeftVoidRaw64);
            _cmpLeftVoidRaw64 = null;
        }

        if (_cmpRightVoidRaw64 is not null)
        {
            NativeMemory.AlignedFree(_cmpRightVoidRaw64);
            _cmpRightVoidRaw64 = null;
        }

        if (_ntByteAlignedBlock is not null)
        {
            NativeMemory.AlignedFree(_ntByteAlignedBlock);
            _ntByteAlignedBlock = null;
        }

        if (_ntByteUnalignedBlock is not null)
        {
            NativeMemory.AlignedFree(_ntByteUnalignedBlock);
            _ntByteUnalignedBlock = null;
        }

        if (_ntCharBlock is not null)
        {
            NativeMemory.AlignedFree(_ntCharBlock);
            _ntCharBlock = null;
        }

        if (_ntIntBlock is not null)
        {
            NativeMemory.AlignedFree(_ntIntBlock);
            _ntIntBlock = null;
        }

        if (_nativeInts257 is not null)
        {
            NativeMemory.AlignedFree(_nativeInts257);
            _nativeInts257 = null;
        }

        if (_overlapInts270 is not null)
        {
            NativeMemory.AlignedFree(_overlapInts270);
            _overlapInts270 = null;
        }

        if (_unalignedUtf8Block95 is not null)
        {
            NativeMemory.AlignedFree(_unalignedUtf8Block95);
            _unalignedUtf8Block95 = null;
        }
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Ptr_ArithmeticAndIndexing_Batch64()
    {
        ReadOnlySpan<Ptr<int>> mutPtrs = _mutPtrBatch64.AsSpan(0, BatchSize);
        ReadOnlySpan<ReadOnlyPtr<int>> roPtrs = _roPtrBatch64.AsSpan(0, BatchSize);
        ReadOnlySpan<int> offsets = _offsets64.AsSpan(0, BatchSize);
        ReadOnlySpan<nuint> uOffsets = _uOffsets64.AsSpan(0, BatchSize);

        int acc = 0;
        for (int i = 0; i < BatchSize; i++)
        {
            int off = offsets[i];
            Ptr<int> shiftedMut = mutPtrs[i] + off;
            ReadOnlyPtr<int> shiftedRo = roPtrs[i] - off;
            nint distance = shiftedMut - shiftedRo;
            acc += (int)distance + shiftedMut[0] + shiftedRo[uOffsets[i]];
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Baseline_RawPointer_ArithmeticAndIndexing_Batch64()
    {
        int** mutPtrs = _rawPtrBatch64;
        int** roPtrs = _rawRoPtrBatch64;
        ReadOnlySpan<int> offsets = _offsets64.AsSpan(0, BatchSize);
        ReadOnlySpan<nuint> uOffsets = _uOffsets64.AsSpan(0, BatchSize);

        int acc = 0;
        for (int i = 0; i < BatchSize; i++)
        {
            int off = offsets[i];
            int* shiftedMut = mutPtrs[i] + off;
            int* shiftedRo = roPtrs[i] - off;
            nint distance = (nint)(shiftedMut - shiftedRo);
            acc += (int)distance + shiftedMut[0] + shiftedRo[uOffsets[i]];
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Ptr_CrossTypeComparisons_WithNulls_Batch64()
    {
        ReadOnlySpan<Ptr<int>> leftTyped = _cmpLeftTyped64.AsSpan(0, BatchSize);
        ReadOnlySpan<ReadOnlyPtr<int>> rightTyped = _cmpRightTyped64.AsSpan(0, BatchSize);
        ReadOnlySpan<Ptr> leftUntyped = _cmpLeftUntyped64.AsSpan(0, BatchSize);
        ReadOnlySpan<ReadOnlyPtr> rightUntyped = _cmpRightUntyped64.AsSpan(0, BatchSize);

        int acc = 0;
        for (int i = 0; i < BatchSize; i++)
        {
            Ptr<int> lt = leftTyped[i];
            ReadOnlyPtr<int> rt = rightTyped[i];
            Ptr lu = leftUntyped[i];
            ReadOnlyPtr ru = rightUntyped[i];

            if (lt == rt)
            {
                acc += 1;
            }

            if (lt < rt)
            {
                acc += 2;
            }

            if (lu == ru)
            {
                acc += 4;
            }

            if (lu < ru)
            {
                acc += 8;
            }

            acc += lt.CompareTo(rt) + lu.CompareTo(ru);
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int Baseline_RawPointer_Comparisons_WithNulls_Batch64()
    {
        int** leftTyped = _cmpLeftRaw64;
        int** rightTyped = _cmpRightRaw64;
        void** leftUntyped = _cmpLeftVoidRaw64;
        void** rightUntyped = _cmpRightVoidRaw64;

        int acc = 0;
        for (int i = 0; i < BatchSize; i++)
        {
            int* lt = leftTyped[i];
            int* rt = rightTyped[i];
            void* lu = leftUntyped[i];
            void* ru = rightUntyped[i];

            if (lt == rt)
            {
                acc += 1;
            }

            if (lt < rt)
            {
                acc += 2;
            }

            if (lu == ru)
            {
                acc += 4;
            }

            if (lu < ru)
            {
                acc += 8;
            }

            int cmpTyped = (lt > rt ? 1 : 0) - (lt < rt ? 1 : 0);
            int cmpUntyped = (lu > ru ? 1 : 0) - (lu < ru ? 1 : 0);
            acc += cmpTyped + cmpUntyped;
        }

        return acc;
    }

    [Benchmark]
    public int GCHandle_Strong_Roundtrip_Target() => Ptr.FromGCHandle(_strongHandle).GetGCHandleTarget<CallbackState>().Token;

    [Benchmark]
    public int GCHandle_Weak_Roundtrip_TryGetTarget()
    {
        Ptr opaque = Ptr.FromGCHandle(_weakHandle);
        return opaque.TryGetWeakGCHandleTarget<CallbackState>(out CallbackState? target) ? target.Token : -1;
    }

    [Benchmark]
    public int PinnedGCHandle_FromPinnedArray_Sum53()
    {
        Ptr<int> ptr = Ptr<int>.FromPinnedArray(_pinnedArrayHandle);
        int len = _len53;
        int sum = 0;
        for (int i = 0; i < len; i++)
        {
            sum += ptr[i];
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_FixedArray_Sum53()
    {
        int len = _len53;
        int sum = 0;
        fixed (int* ptr = _pinnedArray)
        {
            for (int i = 0; i < len; i++)
            {
                sum += ptr[i];
            }
        }

        return sum;
    }

    [Benchmark]
    public int PinnedGCHandle_FromPinnedString_And_ObjectData()
    {
        ReadOnlyPtr<char> strPtr = ReadOnlyPtr.FromPinnedString(_pinnedStringHandle);
        Ptr<int> objPtr = Ptr<int>.FromPinnedObjectData(_pinnedObjectHandle);
        return strPtr[0] + strPtr[_len135 - 1] + objPtr[0] + objPtr[1];
    }

    [Benchmark]
    public int AsNullTerminatedSpan_Byte_Aligned64_Odd135()
    {
        Span<byte> span = _ntByteAligned135.AsNullTerminatedSpan();
        return span.Length + span[^1];
    }

    [Benchmark]
    public int AsNullTerminatedSpan_Byte_UnalignedPlus1_Odd135()
    {
        Span<byte> span = _ntByteUnalignedPlus1_135.AsNullTerminatedSpan();
        return span.Length + span[^1];
    }

    [Benchmark]
    public int AsNullTerminatedSpan_ReadOnlyChar_Odd135()
    {
        ReadOnlySpan<char> span = _ntCharOdd135.AsNullTerminatedSpan();
        return span.Length + span[^1];
    }

    [Benchmark]
    public int AsNullTerminatedSpan_Int32_SentinelLoop_Odd135()
    {
        Span<int> span = _ntIntOdd135.AsNullTerminatedSpan();
        return span.Length + span[^1];
    }

    [Benchmark]
    public int PtrSpan_ForeachSum_Odd53()
    {
        int sum = 0;
        foreach (int value in _roPtrSpan53)
        {
            sum += value;
        }

        return sum;
    }

    [Benchmark]
    public int PtrSpan_NuintIndexSum_Odd53()
    {
        ReadOnlyPtrSpan<int> span = _roPtrSpan53;
        int sum = 0;
        for (nuint i = 0; i < span.Length; i++)
        {
            sum += span[i];
        }

        return sum;
    }

    [Benchmark]
    public int PtrSpan_ForeachSum_Odd257()
    {
        int sum = 0;
        foreach (int value in _roPtrSpan257)
        {
            sum += value;
        }

        return sum;
    }

    [Benchmark]
    public int PtrSpan_NuintIndexSum_Odd257()
    {
        ReadOnlyPtrSpan<int> span = _roPtrSpan257;
        int sum = 0;
        for (nuint i = 0; i < span.Length; i++)
        {
            sum += span[i];
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_Span_ForeachSum_Odd257()
    {
        var span = new ReadOnlySpan<int>(_nativeInts257, _len257);
        int sum = 0;
        foreach (int value in span)
        {
            sum += value;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_RawIntPtr_Sum_Odd257()
    {
        int* ptr = _nativeInts257;
        int len = _len257;
        int sum = 0;
        for (int i = 0; i < len; i++)
        {
            sum += ptr[i];
        }

        return sum;
    }

    [Benchmark]
    public int PtrSpan_IndexFromEnd_And_RangeSlice_Odd257()
    {
        int fromEndItem = _ptrSpan257[^13];
        ReadOnlyPtrSpan<int> slice = _roPtrSpan257[7..^13];
        return fromEndItem + slice[0] + slice[^1] + (int)slice.Length;
    }

    [Benchmark]
    public int PtrSpan_CopyTo_Span_Odd257()
    {
        Span<int> destination = _copyDest257.AsSpan();
        _roPtrSpan257.CopyTo(destination);
        return destination[0] + destination[^1];
    }

    [Benchmark]
    public int PtrSpan_CopyTo_OverlappingPtrSpan_Odd257()
    {
        int len = _len257;
        PtrSpan<int> source = _overlapPtrSpan270.Slice(0, len);
        PtrSpan<int> destination = _overlapPtrSpan270.Slice(5, len);
        source.CopyTo(destination);
        return destination[0] + destination[len - 1];
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PtrSpan_TryCopyTo_TooSmall_False()
    {
        Span<int> smallSpan = stackalloc int[16];
        bool copiedSpan = _roPtrSpan257.TryCopyTo(smallSpan);
        bool copiedPtrSpan = _ptrSpan257.TryCopyTo(_ptrSpan53);
        return (copiedSpan ? 1 : 0) + (copiedPtrSpan ? 2 : 0);
    }

    [Benchmark]
    public int TryFormat_Utf8_Ptr_And_PtrSpan_Roomy()
    {
        Span<byte> dest = _utf8FormatDest.AsSpan();
        _ = _formatPtr.TryFormat(dest, out int ptrBytes);
        _ = _ptrSpan257.TryFormat(dest, out int spanBytes);
        return ptrBytes + spanBytes;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int TryFormat_Utf8_Ptr_And_PtrSpan_TooSmall_False()
    {
        Span<byte> tinyPtrDest = stackalloc byte[4];
        Span<byte> tinySpanDest = stackalloc byte[7];
        bool okPtr = _formatPtr.TryFormat(tinyPtrDest, out int ptrBytes);
        bool okSpan = _ptrSpan257.TryFormat(tinySpanDest, out int spanBytes);
        return (okPtr ? 1 : 0) + (okSpan ? 2 : 0) + ptrBytes + spanBytes;
    }

    [Benchmark]
    public int PtrUtf8_AsUtf8View_UnalignedPlus3_Odd95()
    {
        int len = _len95;
        Utf8StringView view = _unalignedUtf8PtrPlus3_95.AsUtf8View(len);
        ReadOnlyUtf8StringView spanView = _unalignedUtf8PtrPlus3_95.AsPtrSpan(len).AsReadOnlyUtf8View();
        return (view.IsValidUtf8 ? 1 : 0) + view[0] + spanView[^1] + spanView.Length;
    }

    [Benchmark]
    public string PtrUtf8_DecodeToString_UnalignedPlus3_Odd95() => _unalignedUtf8PtrPlus3_95.AsReadOnlyUtf8View(_len95).ToString();

    private sealed class CallbackState
    {
        public int Token;
    }

    [StructLayout(LayoutKind.Sequential)]
    private sealed class BlittableObjectPayload
    {
        public int First;
        public int Second;
    }
}
