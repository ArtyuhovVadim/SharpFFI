using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;
using BclUtf8StringMarshaller = System.Runtime.InteropServices.Marshalling.Utf8StringMarshaller;
using SharpUtf8StringMarshaller = SharpFFI.Primitives.Utf8.Utf8StringMarshaller;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public unsafe class MarshallersBenchmarks
{
    private const int BatchSize = 64;

    private string _str16 = null!;
    private string _str95 = null!;
    private string _str120MultibyteOverflow = null!;
    private string _str257 = null!;

    private Utf8String _u8Str16;
    private Utf8String _u8Str257;

    private byte[] _utf8Bytes95 = null!;
    private byte[] _utf8Bytes257 = null!;

    private byte* _nativeUtf8Ptr16;
    private byte* _nativeUtf8Ptr257;
    private byte* _nativeUtf8Mismatch0Ptr257;
    private byte* _nativeUtf8MismatchLastPtr257;
    private byte* _unalignedBlock1;
    private byte* _unalignedBlock2;
    private char* _nativeUtf16Ptr16;

    private Utf8CString _utf8CString16;
    private ReadOnlyUtf8CString _roUtf8CString16;
    private ReadOnlyUtf8CString _roUtf8CString257;
    private ReadOnlyUtf8CString _roUtf8CString257Mismatch0;
    private ReadOnlyUtf8CString _roUtf8CString257MismatchLast;
    private ReadOnlyUtf8CString _roUtf8UnalignedPlus1_257;
    private ReadOnlyUtf8CString _roUtf8UnalignedPlus3_257MismatchLast;
    private Utf16CString _utf16CString16;

    private NativeUtf8CString _native16B = null!;
    private NativeUtf8CString _native17B = null!;
    private NativeUtf8CString _native33B = null!;
    private NativeUtf16CString _nativeUtf16_16 = null!;

    private string[] _scopedMixedRegimesBatch64 = null!;

    [GlobalSetup]
    public void Setup()
    {
        _str16 = TestData.GetString(16, Charset.Ascii);
        _str95 = TestData.GetString(95, Charset.Ascii);
        _str257 = TestData.GetString(257, Charset.Ascii);

        // 120 UTF-16 chars (< 256, so it passes value.Length < pinnedBuffer.Length),
        // alternating 2-byte Cyrillic ('Ж') and 3-byte CJK ('漢') -> 60*2 + 60*3 = 300 UTF-8 bytes > 255!
        // Forces Utf8.FromUtf16 to return OperationStatus.DestinationTooSmall and enter AllocateFromUtf16Remainder!
        var mb = new StringBuilder(120);
        for (int i = 0; i < 60; i++)
        {
            mb.Append('Ж');
            mb.Append('漢');
        }
        _str120MultibyteOverflow = mb.ToString();

        _u8Str16 = Utf8String.FromString(_str16);
        _u8Str257 = Utf8String.FromString(_str257);

        _utf8Bytes95 = Encoding.UTF8.GetBytes(_str95);
        _utf8Bytes257 = Encoding.UTF8.GetBytes(_str257);

        var bytes16 = Encoding.UTF8.GetBytes(_str16);
        _nativeUtf8Ptr16 = (byte*)NativeMemory.AlignedAlloc((nuint)(bytes16.Length + 1), 64);
        bytes16.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr16, bytes16.Length));
        _nativeUtf8Ptr16[bytes16.Length] = 0;

        _nativeUtf8Ptr257 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes257.Length + 1), 64);
        _utf8Bytes257.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr257, _utf8Bytes257.Length));
        _nativeUtf8Ptr257[_utf8Bytes257.Length] = 0;

        _nativeUtf8Mismatch0Ptr257 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes257.Length + 1), 64);
        _utf8Bytes257.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Mismatch0Ptr257, _utf8Bytes257.Length));
        _nativeUtf8Mismatch0Ptr257[0] = (byte)'~';
        _nativeUtf8Mismatch0Ptr257[_utf8Bytes257.Length] = 0;

        _nativeUtf8MismatchLastPtr257 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes257.Length + 1), 64);
        _utf8Bytes257.AsSpan().CopyTo(new Span<byte>(_nativeUtf8MismatchLastPtr257, _utf8Bytes257.Length));
        _nativeUtf8MismatchLastPtr257[_utf8Bytes257.Length - 1] = (byte)'~';
        _nativeUtf8MismatchLastPtr257[_utf8Bytes257.Length] = 0;

        // Deliberately misaligned pointers (64B-aligned base + 1 vs base + 3) differing only at the very last byte [256]
        _unalignedBlock1 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes257.Length + 16), 64);
        _unalignedBlock2 = (byte*)NativeMemory.AlignedAlloc((nuint)(_utf8Bytes257.Length + 16), 64);
        _utf8Bytes257.AsSpan().CopyTo(new Span<byte>(_unalignedBlock1 + 1, _utf8Bytes257.Length));
        _unalignedBlock1[1 + _utf8Bytes257.Length] = 0;
        _utf8Bytes257.AsSpan().CopyTo(new Span<byte>(_unalignedBlock2 + 3, _utf8Bytes257.Length));
        _unalignedBlock2[3 + _utf8Bytes257.Length - 1] = (byte)'~';
        _unalignedBlock2[3 + _utf8Bytes257.Length] = 0;

        _nativeUtf16Ptr16 = (char*)NativeMemory.AlignedAlloc((nuint)((_str16.Length + 1) * sizeof(char)), 64);
        _str16.AsSpan().CopyTo(new Span<char>(_nativeUtf16Ptr16, _str16.Length));
        _nativeUtf16Ptr16[_str16.Length] = '\0';

        _utf8CString16 = Utf8CString.FromPointer(_nativeUtf8Ptr16);
        _roUtf8CString16 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr16);
        _roUtf8CString257 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr257);
        _roUtf8CString257Mismatch0 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Mismatch0Ptr257);
        _roUtf8CString257MismatchLast = ReadOnlyUtf8CString.FromPointer(_nativeUtf8MismatchLastPtr257);
        _roUtf8UnalignedPlus1_257 = ReadOnlyUtf8CString.FromPointer(_unalignedBlock1 + 1);
        _roUtf8UnalignedPlus3_257MismatchLast = ReadOnlyUtf8CString.FromPointer(_unalignedBlock2 + 3);
        _utf16CString16 = Utf16CString.FromPointer(_nativeUtf16Ptr16);

        _native16B = NativeUtf8CString.FromString(TestData.GetString(16, Charset.Ascii));
        _native17B = NativeUtf8CString.FromString(TestData.GetString(17, Charset.Ascii));
        _native33B = NativeUtf8CString.FromString(TestData.GetString(33, Charset.Ascii));
        _nativeUtf16_16 = NativeUtf16CString.FromString(_str16);

        // Heterogeneous 64-string batch mixing stack-fit ASCII, stack-fit Unicode, embedded '\0', multibyte remainder overflow, and >256 direct heap alloc
        var rng = new Random(1337);
        _scopedMixedRegimesBatch64 = new string[BatchSize];
        for (int i = 0; i < BatchSize; i++)
        {
            _scopedMixedRegimesBatch64[i] = (i % 6) switch
            {
                0 => TestData.GetString(7 + (i % 25), Charset.Ascii),
                1 => TestData.GetString(65 + (i % 40), Charset.Ascii),
                2 => TestData.GetString(35 + (i % 25), Charset.MixedUnicode),
                3 => TestData.GetString(29, Charset.Ascii) + "\0" + TestData.GetString(40, Charset.Ascii),
                4 => _str120MultibyteOverflow,
                _ => TestData.GetString(257 + (i % 60), Charset.MixedUnicode)
            };
        }

        rng.Shuffle(_scopedMixedRegimesBatch64);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        NativeMemory.AlignedFree(_nativeUtf8Ptr16);
        _nativeUtf8Ptr16 = null;

        NativeMemory.AlignedFree(_nativeUtf8Ptr257);
        _nativeUtf8Ptr257 = null;

        NativeMemory.AlignedFree(_nativeUtf8Mismatch0Ptr257);
        _nativeUtf8Mismatch0Ptr257 = null;

        NativeMemory.AlignedFree(_nativeUtf8MismatchLastPtr257);
        _nativeUtf8MismatchLastPtr257 = null;

        NativeMemory.AlignedFree(_unalignedBlock1);
        _unalignedBlock1 = null;

        NativeMemory.AlignedFree(_unalignedBlock2);
        _unalignedBlock2 = null;

        NativeMemory.AlignedFree(_nativeUtf16Ptr16);
        _nativeUtf16Ptr16 = null;

        _native16B?.Dispose();
        _native16B = null!;

        _native17B?.Dispose();
        _native17B = null!;

        _native33B?.Dispose();
        _native33B = null!;

        _nativeUtf16_16?.Dispose();
        _nativeUtf16_16 = null!;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static byte ConsumeUtf8(byte* ptr) => *ptr;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static char ConsumeUtf16(char* ptr) => *ptr;

    // 1. SharpFFI Utf8StringMarshaller pinning fast-path (zero-copy, zero-alloc, O(1))
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte SharpUtf8String_PinFastPath_16()
    {
        fixed (byte* ptr = &SharpUtf8StringMarshaller.GetPinnableReference(_u8Str16))
        {
            return ConsumeUtf8(ptr);
        }
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte SharpUtf8String_PinFastPath_257()
    {
        fixed (byte* ptr = &SharpUtf8StringMarshaller.GetPinnableReference(_u8Str257))
        {
            return ConsumeUtf8(ptr);
        }
    }

    // 2. Input marshalling from UTF-16 string: BCL stateful ManagedToUnmanagedIn vs Utf8ScopedCString across 16, 95, 120-multibyte-overflow, 257, and mixed batch
#pragma warning disable CS9080
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte BclUtf8StringMarshaller_In_16()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str16, buffer);
            return ConsumeUtf8(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }
#pragma warning restore CS9080

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte Utf8ScopedCString_In_16()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str16, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

#pragma warning disable CS9080
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte BclUtf8StringMarshaller_In_95()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str95, buffer);
            return ConsumeUtf8(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }
#pragma warning restore CS9080

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte Utf8ScopedCString_In_95_SinglePass()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str95, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

#pragma warning disable CS9080
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte BclUtf8StringMarshaller_In_120Multibyte_Overflow()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str120MultibyteOverflow, buffer);
            return ConsumeUtf8(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }
#pragma warning restore CS9080

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte Utf8ScopedCString_In_120Multibyte_RemainderFallback()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str120MultibyteOverflow, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

#pragma warning disable CS9080
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte BclUtf8StringMarshaller_In_257_HeapFallback()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str257, buffer);
            return ConsumeUtf8(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }
#pragma warning restore CS9080

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte Utf8ScopedCString_In_257_HeapFallback()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str257, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public int Utf8ScopedCString_Batch_MixedRegimes()
    {
        Span<byte> buffer = stackalloc byte[256];
        string[] batch = _scopedMixedRegimesBatch64;
        int acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            using var scoped = Utf8ScopedCString.FromString(batch[i], buffer);
            acc += ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
        }

        return acc;
    }

    // 3. SharpFFI Utf8StringMarshaller non-pinnable ElementIn & ReadOnlyUtf8CString -> Utf8String vs BCL
    [Benchmark]
    public byte SharpUtf8String_NonPinnable_AllocFree_257()
    {
        byte* ptr = SharpUtf8StringMarshaller.ElementIn.ConvertToUnmanaged(_u8Str257);
        try
        {
            return ConsumeUtf8(ptr);
        }
        finally
        {
            SharpUtf8StringMarshaller.ElementIn.Free(ptr);
        }
    }

    [Benchmark]
    public Utf8String SharpUtf8String_FromReturnedCString_16()
        => Utf8CStringMarshaller.ReadOnly.ConvertToManaged(_nativeUtf8Ptr16).ToUtf8String();

    [Benchmark]
    public string? BclUtf8StringMarshaller_ConvertToManaged_16()
        => BclUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr16);

    [Benchmark]
    public Utf8String SharpUtf8String_FromReturnedCString_257()
        => Utf8CStringMarshaller.ReadOnly.ConvertToManaged(_nativeUtf8Ptr257).ToUtf8String();

    [Benchmark]
    public string? BclUtf8StringMarshaller_ConvertToManaged_257()
        => BclUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr257);

    // 4. Stateless CString pass-through marshallers & stateful/ElementIn Native*CString marshallers
    [Benchmark]
    public nint Utf8CStringMarshaller_RoundTrip()
    {
        byte* raw = Utf8CStringMarshaller.ConvertToUnmanaged(_utf8CString16);
        return (nint)Utf8CStringMarshaller.ConvertToManaged(raw).Pointer;
    }

    [Benchmark]
    public nint Utf16CStringMarshaller_RoundTrip()
    {
        char* raw = Utf16CStringMarshaller.ConvertToUnmanaged(_utf16CString16);
        return (nint)Utf16CStringMarshaller.ConvertToManaged(raw).Pointer;
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte NativeUtf8CStringMarshaller_In_16()
    {
        NativeUtf8CStringMarshaller.ManagedToUnmanagedIn marshaller = default;
        try
        {
            marshaller.FromManaged(_native16B);
            return ConsumeUtf8(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte NativeUtf8CStringMarshaller_ElementIn_16()
        => ConsumeUtf8(NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(_native16B));

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public char NativeUtf16CStringMarshaller_In_16()
    {
        NativeUtf16CStringMarshaller.ManagedToUnmanagedIn marshaller = default;
        try
        {
            marshaller.FromManaged(_nativeUtf16_16);
            return ConsumeUtf16(marshaller.ToUnmanaged());
        }
        finally
        {
            marshaller.Free();
        }
    }

    // 5. Boundary cross-comparisons: GetHashCode 16B / 17B / 33B regimes, UTF-8 -> UTF-16 Scoped, and CString Equals [0] vs [N-1] vs Unaligned
    [Benchmark]
    public int NativeUtf8_GetHashCode_16B_FastPath() => _native16B.GetHashCode();

    [Benchmark]
    public int NativeUtf8_GetHashCode_17B_InlineFourUlong() => _native17B.GetHashCode();

    [Benchmark]
    public int NativeUtf8_GetHashCode_33B_LongPathBoundary() => _native33B.GetHashCode();

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public char Utf16ScopedCString_FromUtf8Span_95()
    {
        Span<char> buffer = stackalloc char[256];
        using var scoped = Utf16ScopedCString.FromUtf8Span(_utf8Bytes95, buffer);
        return ConsumeUtf16(Utf16CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

    [Benchmark]
    public bool ReadOnlyUtf8CString_Equals_FirstByteMismatch_257()
        => _roUtf8CString257.Equals(_roUtf8CString257Mismatch0);

    [Benchmark]
    public bool ReadOnlyUtf8CString_Equals_LastByteMismatch_257()
        => _roUtf8CString257.Equals(_roUtf8CString257MismatchLast);

    [Benchmark]
    public bool ReadOnlyUtf8CString_Equals_UnalignedPtrPlus1_LastByteMismatch_257()
        => _roUtf8UnalignedPlus1_257.Equals(_roUtf8UnalignedPlus3_257MismatchLast);
}
