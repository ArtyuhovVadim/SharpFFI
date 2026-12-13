using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class HashingAndEqualityBenchmarks
{
    private const int BatchSize = 64;

    // Odd & boundary lengths avoiding power-of-two bias:
    // 13 (9..16B 2x ulong), 29 (17..32B 4x ulong), 33 (first byte of GetHashCodeLong with 31B overlap tail),
    // 95 (2 stripes + 31B tail), 257 (8 stripes + 1B tail; crosses 4x AVX-512 64B vectors + 1 trailing byte)
    [Params(13, 29, 33, 95, 257)]
    public int ByteLength;

    private string _str = null!;
    private NativeUtf8CString _nativeUtf8 = null!;

    private byte* _alignedBlock1;
    private byte* _alignedBlock2;
    private byte* _alignedBlockLastDiff;
    private byte* _unalignedBlock1;
    private byte* _unalignedBlock3;

    private ReadOnlyUtf8CString _cstrAligned1;
    private ReadOnlyUtf8CString _cstrAligned2;
    private ReadOnlyUtf8CString _cstrAlignedLastDiff;
    private ReadOnlyUtf8CString _cstrUnalignedPlus1;
    private ReadOnlyUtf8CString _cstrUnalignedPlus3;

    private byte[][] _heterogeneousUtf8Batch64 = null!;

    [GlobalSetup]
    public void Setup()
    {
        _str = TestData.GetString(ByteLength, Charset.Ascii);
        _nativeUtf8 = NativeUtf8CString.FromString(_str);

        byte[] bytes = Encoding.UTF8.GetBytes(_str);

        _alignedBlock1 = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes.Length + 1), 64);
        bytes.AsSpan().CopyTo(new Span<byte>(_alignedBlock1, bytes.Length));
        _alignedBlock1[bytes.Length] = 0;
        _cstrAligned1 = ReadOnlyUtf8CString.FromPointer(_alignedBlock1);

        _alignedBlock2 = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes.Length + 1), 64);
        bytes.AsSpan().CopyTo(new Span<byte>(_alignedBlock2, bytes.Length));
        _alignedBlock2[bytes.Length] = 0;
        _cstrAligned2 = ReadOnlyUtf8CString.FromPointer(_alignedBlock2);

        _alignedBlockLastDiff = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes.Length + 1), 64);
        bytes.AsSpan().CopyTo(new Span<byte>(_alignedBlockLastDiff, bytes.Length));
        _alignedBlockLastDiff[bytes.Length - 1] = (byte)'~';
        _alignedBlockLastDiff[bytes.Length] = 0;
        _cstrAlignedLastDiff = ReadOnlyUtf8CString.FromPointer(_alignedBlockLastDiff);

        // Misaligned native pointers (64B-aligned base + 1 and base + 3)
        _unalignedBlock1 = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes.Length + 16), 64);
        bytes.AsSpan().CopyTo(new Span<byte>(_unalignedBlock1 + 1, bytes.Length));
        _unalignedBlock1[1 + bytes.Length] = 0;
        _cstrUnalignedPlus1 = ReadOnlyUtf8CString.FromPointer(_unalignedBlock1 + 1);

        _unalignedBlock3 = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes.Length + 16), 64);
        bytes.AsSpan().CopyTo(new Span<byte>(_unalignedBlock3 + 3, bytes.Length));
        _unalignedBlock3[3 + bytes.Length] = 0;
        _cstrUnalignedPlus3 = ReadOnlyUtf8CString.FromPointer(_unalignedBlock3 + 3);

        // Heterogeneous 64-slice batch spanning all SpanHashHelper regimes up to ByteLength
        // (0B, 1..3B, 4..8B, 9..16B, 17..32B, 33..ByteLength) in pseudo-random order to defeat TAGE branch prediction
        var rng = new Random(9700 + ByteLength);
        _heterogeneousUtf8Batch64 = new byte[BatchSize][];
        int[] candidateLengths =
        [
            0, 1, 2, 3, 5, 7, 8, 9, 13, 16,
            Math.Min(17, ByteLength),
            Math.Min(24, ByteLength),
            Math.Min(29, ByteLength),
            Math.Min(32, ByteLength),
            ByteLength,
            Math.Max(1, ByteLength - 3)
        ];

        for (int i = 0; i < BatchSize; i++)
        {
            int len = candidateLengths[rng.Next(candidateLengths.Length)];
            _heterogeneousUtf8Batch64[i] = Encoding.UTF8.GetBytes(TestData.GetString(len, Charset.Ascii));
        }
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        _nativeUtf8?.Dispose();
        _nativeUtf8 = null!;

        if (_alignedBlock1 != null)
        {
            NativeMemory.AlignedFree(_alignedBlock1);
            _alignedBlock1 = null;
        }

        if (_alignedBlock2 != null)
        {
            NativeMemory.AlignedFree(_alignedBlock2);
            _alignedBlock2 = null;
        }

        if (_alignedBlockLastDiff != null)
        {
            NativeMemory.AlignedFree(_alignedBlockLastDiff);
            _alignedBlockLastDiff = null;
        }

        if (_unalignedBlock1 != null)
        {
            NativeMemory.AlignedFree(_unalignedBlock1);
            _unalignedBlock1 = null;
        }

        if (_unalignedBlock3 != null)
        {
            NativeMemory.AlignedFree(_unalignedBlock3);
            _unalignedBlock3 = null;
        }
    }

    [Benchmark]
    public int NativeUtf8_GetHashCode() => _nativeUtf8.GetHashCode();

    [Benchmark]
    public int ReadOnlyUtf8CString_GetHashCode_UnalignedPtrPlus1() => _cstrUnalignedPlus1.GetHashCode();

    [Benchmark]
    public int Baseline_ManagedString_GetHashCode() => _str.GetHashCode();

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int SpanHash_GetHashCode_HeterogeneousBatch64()
    {
        byte[][] batch = _heterogeneousUtf8Batch64;
        int acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            acc ^= ReadOnlyUtf8StringView.GetHashCode(batch[i]);
        }

        return acc;
    }

    [Benchmark]
    public bool CString_Equals_Aligned_SameContent() => _cstrAligned1.Equals(_cstrAligned2);

    [Benchmark]
    public bool CString_Equals_Aligned_LastByteMismatch() => _cstrAligned1.Equals(_cstrAlignedLastDiff);

    [Benchmark]
    public bool CString_Equals_UnalignedPtrPlus1And3_SameContent() => _cstrUnalignedPlus1.Equals(_cstrUnalignedPlus3);
}
