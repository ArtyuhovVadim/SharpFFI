using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static partial class PtrSpanTests
{
    [StructLayout(LayoutKind.Sequential)]
    public struct FfiPacket
    {
        public uint Id;
        public ReadOnlyPtrSpan<byte> Header;
        public PtrSpan<int> Values;
    }

    // Compile-time verification that PtrSpan<T>, ReadOnlyPtrSpan<T>, FfiPacket,
    // and scatter-gather Span<ReadOnlyPtrSpan<byte>> (POSIX iovec) are 100% blittable in [LibraryImport].
    [LibraryImport("SharpFFI_MockNative")]
    private static partial PtrSpan<byte> MockScatterGatherIo(
        FfiPacket packet,
        ReadOnlyPtrSpan<char> wideName,
        ref PtrSpan<int> mutableWindow,
        out ReadOnlyPtrSpan<byte> tail,
        Span<PtrSpan<byte>> readVectors,
        ReadOnlySpan<ReadOnlyPtrSpan<byte>> writeVectors);

    [Fact]
    public static unsafe void LayoutValidationAndErrorGuards_MatchCAbiAndRejectInvalidRanges()
    {
        Assert.Equal(2 * Unsafe.SizeOf<nint>(), Unsafe.SizeOf<PtrSpan<byte>>());
        Assert.Equal(2 * Unsafe.SizeOf<nint>(), Unsafe.SizeOf<PtrSpan<char>>());
        Assert.Equal(2 * Unsafe.SizeOf<nint>(), Unsafe.SizeOf<ReadOnlyPtrSpan<double>>());

        // Verify exact field offsets [0..sizeof(nint)) Pointer, [sizeof(nint)..2*sizeof(nint)) Length
        var rawAddr = (nint)0x1234_5678;
        var ptr = Ptr<int>.FromPointer(rawAddr);
        var span = ptr.AsPtrSpan((nuint)42);
        Assert.Equal(span, PtrSpan.Create(ptr, 42));
        Assert.Equal(ptr.AsReadOnlyPtrSpan(42), ReadOnlyPtrSpan.Create(ptr.AsReadOnly(), (nuint)42));

        var layoutProbe = span;
        var words = new ReadOnlySpan<nint>(&layoutProbe, 2);
        Assert.Equal(rawAddr, words[0]);
        Assert.Equal((nint)42, words[1]);

        var emptyMut = PtrSpan<int>.Empty;
        var emptyRo = ReadOnlyPtrSpan<int>.Empty;
        Assert.True(emptyMut.IsEmpty);
        Assert.True(emptyMut.IsNull);
        Assert.Equal((nuint)0, emptyMut.Length);
        Assert.Equal(0, emptyMut.IntLength);
        Assert.Equal((nuint)0, emptyMut.ByteLength);
        Assert.True(emptyMut == emptyRo);
        Assert.True(emptyRo == emptyMut);
        Assert.Equal("0x0[0]", emptyMut.ToString());
        Assert.Equal("0x0[0]", emptyRo.ToString());

        fixed (int* pEmptyMut = emptyMut)
        fixed (int* pEmptyRo = emptyRo)
        {
            Assert.True(pEmptyMut is null);
            Assert.True(pEmptyRo is null);
        }

        // Null pointer with length 0 is valid; null pointer with length > 0 throws ArgumentNullException
        Assert.True(PtrSpan.Create(Ptr<int>.Null, 0).IsEmpty);
        Assert.True(ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.Null, 0).IsEmpty);
        Assert.Throws<ArgumentNullException>(() => PtrSpan.Create(Ptr<int>.Null, 1));
        Assert.Throws<ArgumentNullException>(() => PtrSpan.Create(Ptr<int>.Null, (nuint)1));
        Assert.Throws<ArgumentNullException>(() => ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.Null, 1));
        Assert.Throws<ArgumentNullException>(() => ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.Null, (nuint)1));
        Assert.Throws<ArgumentOutOfRangeException>(() => PtrSpan.Create(ptr, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyPtrSpan.Create(ptr.AsReadOnly(), -1));

        // Indexing & Slice bounds guards (including nuint wraparound overflow resistance)
        ReadOnlyPtrSpan<int> roSpan = span;
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[-1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[42]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[(nuint)42]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = roSpan[-1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = roSpan[42]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = roSpan[(nuint)42]);

        Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(43));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)43));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(10, 33));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)10, nuint.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice(43));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice((nuint)43));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice(10, 33));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice((nuint)10, nuint.MaxValue));
    }

    [Fact]
    public static unsafe void SlicingBuffersStringsAndSafeUsage_WorkWithZeroGcAllocations()
    {
        using var nativeInts = NativeBuffer.FromSpan([10, 20, 30, 40, 50, 60]);
        var full = nativeInts.AsPtrSpan();
        ExerciseSafePtrSpanOperations(full);
        Assert.Equal([10, 200, 300, 40, 50, 999], nativeInts.ReadOnlySpan.ToArray());

        var subMut = nativeInts.AsPtrSpan(1, 3);
        var subRo = nativeInts.AsReadOnlyPtrSpan(1, 3);
        Assert.True(subMut == subRo);
        Assert.True(subMut.Equals((object)subRo));
        Assert.True(subRo.Equals((object)subMut));
        Assert.Equal(subRo.GetHashCode(), subMut.GetHashCode());
        Assert.Equal([200, 300, 40], subRo.ToArray());

        // AsBytes / AsReadOnlyBytes & Clear
        Assert.Equal((nuint)(3 * sizeof(int)), subMut.AsBytes().Length);
        Assert.Equal((nuint)(3 * sizeof(int)), subRo.AsReadOnlyBytes().Length);
        subMut.Clear();
        Assert.Equal([10, 0, 0, 0, 50, 999], nativeInts.ReadOnlySpan.ToArray());

        // CopyTo / TryCopyTo
        Span<int> smallDest = stackalloc int[2];
        Assert.False(full.TryCopyTo(smallDest));
        Assert.False(full.AsReadOnly().TryCopyTo(smallDest));
        Assert.Throws<ArgumentException>(() => NativeBuffer.FromSpan([1, 2, 3]).AsPtrSpan().CopyTo([0]));
        Assert.Throws<ArgumentException>(() => NativeBuffer.FromSpan([1, 2, 3]).AsReadOnlyPtrSpan().CopyTo([0]));

        Span<int> exactDest = stackalloc int[6];
        Assert.True(full.TryCopyTo(exactDest));
        Assert.Equal([10, 0, 0, 0, 50, 999], exactDest.ToArray());

        // Bridges with ScopedBuffer, Native*CString, *ScopedCString, and StringView extensions
        using var scopedBytes = ScopedBuffer.FromSpan("hello_world"u8, stackalloc byte[32]);
        scopedBytes.AsUtf8View()[0] = (byte)'H';
        Assert.Equal("Hello", scopedBytes.AsReadOnlyPtrSpan(0, 5).AsReadOnlyUtf8View().ToString());
        scopedBytes.AsPtrSpan(6, 5).AsUtf8View()[0] = (byte)'W';
        Assert.Equal("Hello_World", scopedBytes.AsReadOnlyUtf8View().ToString());

        using var scopedChars = ScopedBuffer.FromSpan("sharp_ffi", stackalloc char[32]);
        scopedChars.AsUtf16View()[0] = 'S';
        Assert.Equal("Sharp", scopedChars.AsReadOnlyPtrSpan(0, 5).AsReadOnlyUtf16View().ToString());
        scopedChars.AsPtrSpan(6, 3).AsUtf16View()[0] = 'F';
        Assert.Equal("Sharp_Ffi", scopedChars.AsReadOnlyUtf16View().ToString());

        using var native8 = NativeUtf8CString.FromString("WGPU_Shader");
        using var native16 = NativeUtf16CString.FromString("D3D12_Root");
        using var scoped8 = Utf8ScopedCString.FromString("RocksDB_Key", stackalloc byte[32]);
        using var scoped16 = Utf16ScopedCString.FromString("Win32_Slice", stackalloc char[32]);

        Assert.Equal("WGPU_Shader", native8.AsReadOnlyPtrSpan().AsReadOnlyUtf8View().ToString());
        Assert.Equal("D3D12_Root", native16.AsReadOnlyPtrSpan().AsReadOnlyUtf16View().ToString());
        Assert.Equal("RocksDB_Key", scoped8.AsReadOnlyPtrSpan().AsReadOnlyUtf8View().ToString());
        Assert.Equal("Win32_Slice", scoped16.AsReadOnlyPtrSpan().AsReadOnlyUtf16View().ToString());

        // Zero GC allocation check on slicing, indexing, scatter-gather packet construction, and UTF-8 views
        _ = RunZeroGcPtrSpanPipeline(native8, full); // warmup
        var before = GC.GetAllocatedBytesForCurrentThread();
        var ok = RunZeroGcPtrSpanPipeline(native8, full);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(ok);
        Assert.Equal(0L, allocated);
    }

    // Intentionally NOT marked unsafe: verifies safe-code ergonomics of PtrSpan<T> & ReadOnlyPtrSpan<T>
    private static void ExerciseSafePtrSpanOperations(PtrSpan<int> span)
    {
        var mid = span.Slice(1, 2);
        mid.Fill(100);
        mid[0] = 200;
        mid[(nuint)1] = 300;
        span[5] = 999;

        ReadOnlyPtrSpan<int> ro = span;
        Assert.Equal(200, ro[1]);
        Assert.Equal(300, ro[(nuint)2]);

        var sum = 0;
        foreach (var v in ro.Slice((nuint)1, (nuint)2))
            sum += v;
        Assert.Equal(500, sum);

        InlineList<ReadOnlyPtrSpan<int>, InlineBuffer4<ReadOnlyPtrSpan<int>>> chunks = new([ro.Slice(0, 2), ro.Slice(2)]);
        Assert.Equal(2, chunks.Count);
        Assert.Equal(4, chunks[1].IntLength);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroGcPtrSpanPipeline(NativeUtf8CString headerStr, PtrSpan<int> values)
    {
        var packet = new FfiPacket
        {
            Id = 7,
            Header = headerStr.AsReadOnlyPtrSpan(),
            Values = values.Slice(0, 4)
        };

        return packet.Header.Slice(0, 4).AsReadOnlyUtf8View().Equals("WGPU"u8) && packet.Values[0] == 10;
    }
}
