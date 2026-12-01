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
    private string _str16 = null!;
    private string _str96 = null!;
    private string _str256 = null!;

    private Utf8String _u8Str16;
    private Utf8String _u8Str256;

    private byte[] _utf8Bytes96 = null!;
    private byte[] _utf8Bytes256 = null!;

    private byte* _nativeUtf8Ptr16;
    private byte* _nativeUtf8Ptr256;
    private byte* _nativeUtf8MismatchPtr256;
    private char* _nativeUtf16Ptr16;

    private Utf8CString _utf8CString16;
    private ReadOnlyUtf8CString _roUtf8CString16;
    private ReadOnlyUtf8CString _roUtf8CString256;
    private ReadOnlyUtf8CString _roUtf8CString256Mismatch0;
    private Utf16CString _utf16CString16;

    private NativeUtf8CString _native16B = null!;
    private NativeUtf8CString _native17B = null!;
    private NativeUtf8CString _native33B = null!;
    private NativeUtf16CString _nativeUtf16_16 = null!;

    [GlobalSetup]
    public void Setup()
    {
        _str16 = TestData.GetString(16, Charset.Ascii);
        _str96 = TestData.GetString(96, Charset.Ascii);
        _str256 = TestData.GetString(256, Charset.Ascii);

        _u8Str16 = Utf8String.FromString(_str16);
        _u8Str256 = Utf8String.FromString(_str256);

        _utf8Bytes96 = Encoding.UTF8.GetBytes(_str96);
        _utf8Bytes256 = Encoding.UTF8.GetBytes(_str256);

        var bytes16 = Encoding.UTF8.GetBytes(_str16);
        _nativeUtf8Ptr16 = (byte*)NativeMemory.Alloc((nuint)(bytes16.Length + 1));
        bytes16.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr16, bytes16.Length));
        _nativeUtf8Ptr16[bytes16.Length] = 0;

        _nativeUtf8Ptr256 = (byte*)NativeMemory.Alloc((nuint)(_utf8Bytes256.Length + 1));
        _utf8Bytes256.AsSpan().CopyTo(new Span<byte>(_nativeUtf8Ptr256, _utf8Bytes256.Length));
        _nativeUtf8Ptr256[_utf8Bytes256.Length] = 0;

        _nativeUtf8MismatchPtr256 = (byte*)NativeMemory.Alloc((nuint)(_utf8Bytes256.Length + 1));
        _utf8Bytes256.AsSpan().CopyTo(new Span<byte>(_nativeUtf8MismatchPtr256, _utf8Bytes256.Length));
        _nativeUtf8MismatchPtr256[0] = (byte)'~';
        _nativeUtf8MismatchPtr256[_utf8Bytes256.Length] = 0;

        _nativeUtf16Ptr16 = (char*)NativeMemory.Alloc((nuint)((_str16.Length + 1) * sizeof(char)));
        _str16.AsSpan().CopyTo(new Span<char>(_nativeUtf16Ptr16, _str16.Length));
        _nativeUtf16Ptr16[_str16.Length] = '\0';

        _utf8CString16 = Utf8CString.FromPointer(_nativeUtf8Ptr16);
        _roUtf8CString16 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr16);
        _roUtf8CString256 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8Ptr256);
        _roUtf8CString256Mismatch0 = ReadOnlyUtf8CString.FromPointer(_nativeUtf8MismatchPtr256);
        _utf16CString16 = Utf16CString.FromPointer(_nativeUtf16Ptr16);

        _native16B = NativeUtf8CString.FromString(TestData.GetString(16, Charset.Ascii));
        _native17B = NativeUtf8CString.FromString(TestData.GetString(17, Charset.Ascii));
        _native33B = NativeUtf8CString.FromString(TestData.GetString(33, Charset.Ascii));
        _nativeUtf16_16 = NativeUtf16CString.FromString(_str16);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        NativeMemory.Free(_nativeUtf8Ptr16);
        _nativeUtf8Ptr16 = null;

        NativeMemory.Free(_nativeUtf8Ptr256);
        _nativeUtf8Ptr256 = null;

        NativeMemory.Free(_nativeUtf8MismatchPtr256);
        _nativeUtf8MismatchPtr256 = null;

        NativeMemory.Free(_nativeUtf16Ptr16);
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
    public byte SharpUtf8String_PinFastPath_256()
    {
        fixed (byte* ptr = &SharpUtf8StringMarshaller.GetPinnableReference(_u8Str256))
        {
            return ConsumeUtf8(ptr);
        }
    }

    // 2. Input marshalling from UTF-16 string: BCL stateful Utf8StringMarshaller.ManagedToUnmanagedIn vs Utf8ScopedCString
#pragma warning disable CS9080 // Matches LibraryImportGenerator codegen for stateful Span-backed marshallers in unsafe context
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
    public byte BclUtf8StringMarshaller_In_96()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str96, buffer);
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
    public byte Utf8ScopedCString_In_96_HeuristicFallback()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str96, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

#pragma warning disable CS9080
    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public byte BclUtf8StringMarshaller_In_256_HeapFallback()
    {
        Span<byte> buffer = stackalloc byte[BclUtf8StringMarshaller.ManagedToUnmanagedIn.BufferSize];
        BclUtf8StringMarshaller.ManagedToUnmanagedIn marshaller = new();
        try
        {
            marshaller.FromManaged(_str256, buffer);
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
    public byte Utf8ScopedCString_In_256_HeapFallback()
    {
        Span<byte> buffer = stackalloc byte[256];
        using var scoped = Utf8ScopedCString.FromString(_str256, buffer);
        return ConsumeUtf8(Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

    // 3. SharpFFI Utf8StringMarshaller non-pinnable ElementIn (ConvertToUnmanaged + Free) & ReadOnlyUtf8CString -> Utf8String vs BCL
    [Benchmark]
    public byte SharpUtf8String_NonPinnable_AllocFree_16()
    {
        byte* ptr = SharpUtf8StringMarshaller.ElementIn.ConvertToUnmanaged(_u8Str16);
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
    public byte SharpUtf8String_NonPinnable_AllocFree_256()
    {
        byte* ptr = SharpUtf8StringMarshaller.ElementIn.ConvertToUnmanaged(_u8Str256);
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
    public Utf8String SharpUtf8String_FromReturnedCString_256()
        => Utf8CStringMarshaller.ReadOnly.ConvertToManaged(_nativeUtf8Ptr256).ToUtf8String();

    [Benchmark]
    public string? BclUtf8StringMarshaller_ConvertToManaged_256()
        => BclUtf8StringMarshaller.ConvertToManaged(_nativeUtf8Ptr256);

    // 4. Zero-overhead stateless CString pass-through marshallers & stateful Native*CString input marshallers (GC.KeepAlive)
    [Benchmark]
    public nint Utf8CStringMarshaller_RoundTrip()
    {
        byte* raw = Utf8CStringMarshaller.ConvertToUnmanaged(_utf8CString16);
        return (nint)Utf8CStringMarshaller.ConvertToManaged(raw).Pointer;
    }

    [Benchmark]
    public nint Utf8CStringMarshaller_ReadOnly_RoundTrip()
    {
        byte* raw = Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(_roUtf8CString16);
        return (nint)Utf8CStringMarshaller.ReadOnly.ConvertToManaged(raw).Pointer;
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

    // 5. Boundary cross-comparisons: GetHashCode 16B / 17B / 33B regimes, UTF-8 -> UTF-16 Scoped/Native, CString Equals/CompareTo mismatch
    [Benchmark]
    public int NativeUtf8_GetHashCode_16B_FastPath() => _native16B.GetHashCode();

    [Benchmark]
    public int NativeUtf8_GetHashCode_17B_LongPathCliff() => _native17B.GetHashCode();

    [Benchmark]
    public int NativeUtf8_GetHashCode_33B_LongPath() => _native33B.GetHashCode();

    [Benchmark]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public char Utf16ScopedCString_FromUtf8Span_96()
    {
        Span<char> buffer = stackalloc char[256];
        using var scoped = Utf16ScopedCString.FromUtf8Span(_utf8Bytes96, buffer);
        return ConsumeUtf16(Utf16CStringMarshaller.ReadOnly.ConvertToUnmanaged(scoped));
    }

    [Benchmark]
    public int NativeUtf16_FromUtf8Span_256()
    {
        using var native = NativeUtf16CString.FromUtf8Span(_utf8Bytes256);
        return native.Length;
    }

    [Benchmark]
    public bool ReadOnlyUtf8CString_Equals_FirstByteMismatch_256()
        => _roUtf8CString256.Equals(_roUtf8CString256Mismatch0);

    [Benchmark]
    public int ReadOnlyUtf8CString_CompareTo_FirstByteMismatch_256()
        => _roUtf8CString256.CompareTo(_roUtf8CString256Mismatch0);
}
