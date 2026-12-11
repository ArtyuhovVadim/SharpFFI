using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static partial class BufferTests
{
    public struct SampleCommand
    {
        public int Id;
        public float Value;
    }

    [LibraryImport("ucrtbase", EntryPoint = "memcpy")]
    private static partial Ptr<int> UcrtMemCpy(Ptr<int> dest, ReadOnlyPtr<int> src, nuint byteCount);

    [Fact]
    public static unsafe void ScopedBuffer_StackAndNativeFallbackPaths_PreserveDataAndAllocateZeroGcBytes()
    {
        // Empty / zero-length cases + custom fixed pinning returning null on empty
        using var emptyDefault = ScopedBuffer<int>.Empty;
        Assert.Equal(0, emptyDefault.Length);
        Assert.Equal((nuint)0, emptyDefault.ByteLength);
        Assert.True(emptyDefault.IsEmpty);
        Assert.True(emptyDefault.Pointer.IsNull);
        Assert.False(emptyDefault.IsHeapAllocated);
        Assert.True(emptyDefault.AsSpan().IsEmpty);
        Assert.True(emptyDefault.AsReadOnlySpan().IsEmpty);
        fixed (int* pEmpty = emptyDefault)
        {
            Assert.True(pEmpty == null);
        }

        using var zeroCreated = ScopedBuffer.Create(0, stackalloc int[4]);
        Assert.True(zeroCreated.IsEmpty);
        Assert.False(zeroCreated.IsHeapAllocated);
        fixed (int* pZero = zeroCreated)
        {
            Assert.True(pZero == null);
        }

        using var emptyFromSpan = ScopedBuffer.FromSpan(ReadOnlySpan<int>.Empty, stackalloc int[4]);
        Assert.True(emptyFromSpan.IsEmpty);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using var _ = ScopedBuffer<int>.Create(-1);
        });

        // Stack fast path (length <= pinnedBuffer.Length) with clear: true
        Span<int> dirtyStack = [99, 88, 77, 66, 55, 44];
        fixed (int* pDirty = dirtyStack)
        {
            using var stackBuf = ScopedBuffer.Create(4, dirtyStack, clear: true);
            Assert.Equal(4, stackBuf.Length);
            Assert.Equal((nuint)(4 * sizeof(int)), stackBuf.ByteLength);
            Assert.False(stackBuf.IsEmpty);
            Assert.False(stackBuf.Pointer.IsNull);
            Assert.False(stackBuf.IsHeapAllocated);
            Assert.True(stackBuf.Pointer == pDirty);
            Assert.Equal([0, 0, 0, 0], stackBuf.AsReadOnlySpan().ToArray());

            stackBuf.Fill(7);
            stackBuf[1] = 42;
            stackBuf.AsSpan(2, 2).Fill(100);
            Assert.Equal([7, 42, 100, 100], stackBuf.AsReadOnlySpan().ToArray());
            Assert.Equal([7, 42, 100, 100], stackBuf.ToArray());
            Assert.Equal([42, 100], stackBuf.AsReadOnlySpan(1, 2).ToArray());
            Assert.Equal([42, 100], stackBuf[1..3].ToArray());
            Assert.Equal([100, 100], stackBuf.AsReadOnlySpan(2).ToArray());
            Assert.Equal([100, 100], stackBuf.AsSpan(2).ToArray());
            Assert.Equal([100, 100], stackBuf[2..].ToArray());
            Assert.Equal(100, stackBuf[^1]);

            Span<int> copyDst = stackalloc int[4];
            Assert.False(stackBuf.TryCopyTo(copyDst[..2]));
            var copyThrew = false;
            try
            {
                stackBuf.CopyTo(copyDst[..2]);
            }
            catch (ArgumentException)
            {
                copyThrew = true;
            }
            Assert.True(copyThrew);
            Assert.True(stackBuf.TryCopyTo(copyDst));
            Assert.Equal([7, 42, 100, 100], copyDst.ToArray());
            copyDst.Clear();
            stackBuf.CopyTo(copyDst);
            Assert.Equal([7, 42, 100, 100], copyDst.ToArray());

            var sum = 0;
            foreach (var item in stackBuf)
            {
                sum += item;
            }
            Assert.Equal(7 + 42 + 100 + 100, sum);

            // Explicit projections & custom fixed pinning
            Ptr<int> mutPtr = stackBuf.Pointer;
            ReadOnlyPtr<int> roPtr = stackBuf.Pointer;
            Span<int> mutSpan = stackBuf.AsSpan();
            ReadOnlySpan<int> roSpan = stackBuf.AsReadOnlySpan();
            Assert.Equal(42, mutPtr[1]);
            Assert.Equal(42, roPtr[1]);
            Assert.Equal(4, mutSpan.Length);
            Assert.Equal(4, roSpan.Length);

            fixed (int* pinned = stackBuf)
            {
                Assert.True(pinned == pDirty);
            }

            stackBuf.Clear();
            Assert.Equal([0, 0, 0, 0], stackBuf.AsReadOnlySpan().ToArray());
        }

        // NativeMemory fallback path (length > pinnedBuffer.Length) + idempotent Dispose
        var fallbackBuf = ScopedBuffer.Create(16, stackalloc int[4], clear: true);
        Assert.Equal(16, fallbackBuf.Length);
        Assert.True(fallbackBuf.IsHeapAllocated);
        Assert.False(fallbackBuf.Pointer.IsNull);
        Assert.All(fallbackBuf.AsReadOnlySpan().ToArray(), static v => Assert.Equal(0, v));

        fallbackBuf[15] = 777;
        Assert.Equal(777, fallbackBuf.Pointer[15]);

        fallbackBuf.Dispose();
        Assert.True(fallbackBuf.Pointer.IsNull);
        Assert.True(fallbackBuf.IsEmpty);
        Assert.False(fallbackBuf.IsHeapAllocated);
        fallbackBuf.Dispose(); // idempotent second Dispose

        // FromSpan on both stack and fallback paths
        ReadOnlySpan<int> sample = [10, 20, 30, 40, 50];
        using (var copiedStack = ScopedBuffer.FromSpan(sample, stackalloc int[8]))
        {
            Assert.False(copiedStack.IsHeapAllocated);
            Assert.True(copiedStack.AsReadOnlySpan().SequenceEqual(sample));
        }

        using (var copiedNative = ScopedBuffer.FromSpan(sample, stackalloc int[2]))
        {
            Assert.True(copiedNative.IsHeapAllocated);
            Assert.True(copiedNative.AsReadOnlySpan().SequenceEqual(sample));
        }

        // Utf8ScopedCString & Utf16ScopedCString integration over ScopedBuffer
        using (var s8 = Utf8ScopedCString.FromString("ScopedPtr8", stackalloc byte[32]))
        using (var s16 = Utf16ScopedCString.FromString("ScopedPtr16", stackalloc char[32]))
        {
            Assert.Equal("ScopedPtr8", s8.Pointer.AsReadOnlyUtf8CString().ToString());
            Assert.Equal("ScopedPtr16", s16.Pointer.AsReadOnlyUtf16CString().ToString());
        }

        // Zero GC allocation check across both stack and NativeMemory fallback paths
        _ = RunZeroGcScopedWork(); // JIT warmup
        var before = GC.GetAllocatedBytesForCurrentThread();
        var resultSum = RunZeroGcScopedWork();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.Equal(128 * 3, resultSum);
        Assert.Equal(0L, allocated);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunZeroGcScopedWork()
    {
        using var onStack = ScopedBuffer.Create(8, stackalloc int[8]);
        onStack.Fill(1);

        using var onNative = ScopedBuffer.Create(128, stackalloc int[8]);
        onNative.Fill(3);

        var total = 0;
        foreach (var x in onNative)
            total += x;

        return total;
    }

    [Fact]
    public static unsafe void NativeBuffer_AlignmentResizeInlineListViewAndInterop_WorkDeterministically()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => NativeBuffer.Allocate<int>(-1));
        Assert.Throws<ArgumentException>(() => NativeBuffer.Allocate<byte>(16, alignment: 3));
        Assert.Throws<ArgumentException>(() => NativeBuffer.Allocate<byte>(16, alignment: 24));

        // Zero-length buffer lifecycle & growth via Resize
        using (var empty = NativeBuffer.Allocate<int>(0))
        {
            Assert.Equal(0, empty.Length);
            Assert.Equal((nuint)0, empty.ByteLength);
            Assert.True(empty.IsEmpty);
            Assert.False(empty.IsDisposed);
            Assert.True(empty.Pointer.IsNull);
            Assert.True(empty.AsSpan().IsEmpty);
            fixed (int* pEmptyNative = empty)
            {
                Assert.True(pEmptyNative == null);
            }

            empty.Clear(); // safe no-op on null

            empty.Resize(4, clear: true);
            Assert.Equal(4, empty.Length);
            Assert.False(empty.Pointer.IsNull);
            Assert.Equal([0, 0, 0, 0], empty.AsReadOnlySpan().ToArray());
        }

        // Default uninitialized allocation + explicit Fill
        using (var uninit = NativeBuffer.Allocate<int>(8))
        {
            Assert.Equal(8, uninit.Length);
            uninit.Fill(33);
            Assert.Equal([33, 33, 33, 33, 33, 33, 33, 33], uninit.ToArray());
            uninit.Resize(12); // default clear: false preserves prefix
            for (var i = 0; i < 8; i++)
                Assert.Equal(33, uninit[i]);
        }

        // Hardware alignments (including < sizeof(nint) normalization for POSIX posix_memalign safety, up to 256 B)
        foreach (nuint requestedAlignment in new nuint[] { 2, 4, 8, 16, 32, 64, 128, 256 })
        {
            using var aligned = NativeBuffer.Allocate<long>(12, clear: true, alignment: requestedAlignment);
            Assert.True(aligned.Alignment >= requestedAlignment);
            Assert.Equal((nuint)0, (nuint)aligned.Pointer % aligned.Alignment);
            Assert.All(aligned.AsReadOnlySpan().ToArray(), static v => Assert.Equal(0L, v));

            for (var i = 0; i < aligned.Length; i++)
            {
                aligned[i] = i + 100L;
            }

            // Grow preserving data, alignment, and zeroing tail
            aligned.Resize(28, clear: true);
            Assert.Equal(28, aligned.Length);
            Assert.Equal((nuint)0, (nuint)aligned.Pointer % aligned.Alignment);
            for (var i = 0; i < 12; i++)
            {
                Assert.Equal(i + 100L, aligned[i]);
            }
            for (var i = 12; i < 28; i++)
            {
                Assert.Equal(0L, aligned[i]);
            }

            // Shrink preserving prefix and alignment
            aligned.Resize(6);
            Assert.Equal(6, aligned.Length);
            Assert.Equal((nuint)0, (nuint)aligned.Pointer % aligned.Alignment);
            Assert.Equal([100L, 101L, 102L, 103L, 104L, 105L], aligned.AsReadOnlySpan().ToArray());

            // Same-size no-op, shrink to 0, and re-grow from 0
            aligned.Resize(6);
            aligned.Resize(0);
            Assert.True(aligned.IsEmpty);
            Assert.True(aligned.Pointer.IsNull);

            aligned.Resize(5, clear: true);
            Assert.Equal(5, aligned.Length);
            Assert.Equal((nuint)0, (nuint)aligned.Pointer % aligned.Alignment);
            Assert.Equal([0L, 0L, 0L, 0L, 0L], aligned.AsReadOnlySpan().ToArray());
        }

        // FromSpan + slicing + InlineListView synergy + [LibraryImport] memcpy
        ReadOnlySpan<int> initial = [11, 22, 33, 44, 55];
        using (var native = NativeBuffer.FromSpan(initial, alignment: 64))
        {
            Assert.Equal((nuint)64, native.Alignment);
            Assert.Equal([11, 22, 33, 44, 55], native.ToArray());
            Assert.Equal([22, 33], native.AsReadOnlySpan(1, 2).ToArray());
            Assert.Equal([22, 33, 44], native[1..4].ToArray());
            Assert.Equal([44, 55], native.AsReadOnlySpan(3).ToArray());
            Assert.Equal([44, 55], native.AsSpan(3).ToArray());
            Assert.Equal([44, 55], native[3..].ToArray());
            Assert.Equal(55, native[^1]);

            Span<int> nativeCopy = stackalloc int[5];
            Assert.False(native.TryCopyTo(nativeCopy[..3]));
            Assert.Throws<ArgumentException>(() => native.CopyTo(stackalloc int[3]));
            Assert.True(native.TryCopyTo(nativeCopy));
            Assert.True(nativeCopy.SequenceEqual(initial));
            nativeCopy.Clear();
            native.CopyTo(nativeCopy);
            Assert.True(nativeCopy.SequenceEqual(initial));

            fixed (int* pinned = native)
            {
                Assert.True(pinned == native.Pointer);
            }

            if (OperatingSystem.IsWindows())
            {
                using var scopedDest = ScopedBuffer.Create(initial.Length, stackalloc int[8]);
                UcrtMemCpy(scopedDest.Pointer, native.Pointer, native.ByteLength);
                Assert.True(scopedDest.AsReadOnlySpan().SequenceEqual(initial));
                GC.KeepAlive(native);
            }
        }

        // InlineListView directly over NativeBuffer<SampleCommand>
        using (var cmdMem = NativeBuffer.Allocate<SampleCommand>(8, alignment: 32))
        {
            var count = 0;
            var queue = InlineListView.Create(cmdMem.AsSpan(), ref count);
            queue.Append(new SampleCommand { Id = 1, Value = 0.5f });
            queue.Append(new SampleCommand { Id = 2, Value = 1.25f });

            Assert.Equal(2, count);
            Assert.Equal(2, cmdMem.Pointer[1].Id);
            Assert.Equal(1.25f, cmdMem.Pointer[1].Value);
        }

        // Idempotent Dispose & ObjectDisposedException on Resize + finalizer smoke test
        var disposable = NativeBuffer.Allocate<int>(16, alignment: 64);
        disposable.Fill(9);
        Assert.Equal(9, disposable[0]);
        disposable.Dispose();
        Assert.True(disposable.IsDisposed);
        Assert.True(disposable.Pointer.IsNull);
        Assert.Equal(0, disposable.Length);
        disposable.Dispose(); // safe second call
        Assert.Throws<ObjectDisposedException>(() => disposable.Resize(8));

        Assert.Equal([1, 2, 3, 4], EphemeralToArrayWithLastUse());
        AllocateUnreferencedForFinalizer();
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }

    [Fact]
    public static void BufferUtf8AndUtf16Extensions_ProjectFullLengthSlicedAndNullTerminatedViews()
    {
        // ScopedBuffer<byte> UTF-8 projections
        using (var scopedUtf8 = ScopedBuffer.FromSpan("sharp\0garbage"u8, stackalloc byte[16]))
        {
            Assert.Equal("sharp\0garbage", scopedUtf8.AsReadOnlyUtf8View().ToString());
            Assert.Equal("sharp", scopedUtf8.AsNullTerminatedUtf8View().ToString());
            Assert.Equal("sha", scopedUtf8.AsReadOnlyUtf8View(3).ToString());

            scopedUtf8.AsUtf8View(5)[0] = (byte)'S';
            Assert.Equal("Sharp", scopedUtf8.AsNullTerminatedUtf8View().ToString());
            Assert.Equal("Sharp", scopedUtf8.AsUtf8View(5).ToString());

            var exNeg = false;
            try
            {
                _ = scopedUtf8.AsReadOnlyUtf8View(-1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exNeg = ex.ParamName == "length";
            }
            Assert.True(exNeg);

            var exOver = false;
            try
            {
                _ = scopedUtf8.AsUtf8View(scopedUtf8.Length + 1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exOver = ex.ParamName == "length";
            }
            Assert.True(exOver);
        }

        using (var scopedNoNull8 = ScopedBuffer.FromSpan("exact8"u8, stackalloc byte[8]))
        {
            Assert.Equal("exact8", scopedNoNull8.AsNullTerminatedUtf8View().ToString());
        }

        // NativeBuffer<byte> UTF-8 projections
        NativeBuffer<byte>? nullNative8 = null;
        Assert.Throws<ArgumentNullException>(() => _ = nullNative8!.AsUtf8View());
        Assert.Throws<ArgumentNullException>(() => _ = nullNative8!.AsUtf8View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullNative8!.AsReadOnlyUtf8View());
        Assert.Throws<ArgumentNullException>(() => _ = nullNative8!.AsReadOnlyUtf8View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullNative8!.AsNullTerminatedUtf8View());

        using (var nativeUtf8 = NativeBuffer.FromSpan("ffi_core\0tail"u8))
        {
            Assert.Equal("ffi_core\0tail", nativeUtf8.AsReadOnlyUtf8View().ToString());
            Assert.Equal("ffi_core\0tail", nativeUtf8.AsUtf8View().ToString());
            Assert.Equal("ffi_core", nativeUtf8.AsNullTerminatedUtf8View().ToString());
            Assert.Equal("ffi", nativeUtf8.AsReadOnlyUtf8View(3).ToString());

            nativeUtf8.AsUtf8View(8)[0] = (byte)'F';
            Assert.Equal("Ffi_core", nativeUtf8.AsNullTerminatedUtf8View().ToString());

            var ex1 = Assert.Throws<ArgumentOutOfRangeException>(() => _ = nativeUtf8.AsUtf8View(-1));
            Assert.Equal("length", ex1.ParamName);
            var ex2 = Assert.Throws<ArgumentOutOfRangeException>(() => _ = nativeUtf8.AsReadOnlyUtf8View(nativeUtf8.Length + 1));
            Assert.Equal("length", ex2.ParamName);
        }

        using (var nativeNoNull8 = NativeBuffer.FromSpan("unterminated"u8))
        {
            Assert.Equal("unterminated", nativeNoNull8.AsNullTerminatedUtf8View().ToString());
        }

        // ScopedBuffer<char> UTF-16 projections
        using (var scopedUtf16 = ScopedBuffer.FromSpan("wide\0junk", stackalloc char[16]))
        {
            Assert.Equal("wide\0junk", scopedUtf16.AsReadOnlyUtf16View().ToString());
            Assert.Equal("wide", scopedUtf16.AsNullTerminatedUtf16View().ToString());
            Assert.Equal("wi", scopedUtf16.AsReadOnlyUtf16View(2).ToString());

            scopedUtf16.AsUtf16View(4)[0] = 'W';
            Assert.Equal("Wide", scopedUtf16.AsNullTerminatedUtf16View().ToString());

            var exOver16 = false;
            try
            {
                _ = scopedUtf16.AsReadOnlyUtf16View(scopedUtf16.Length + 1);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                exOver16 = ex.ParamName == "length";
            }
            Assert.True(exOver16);
        }

        using (var scopedNoNull16 = ScopedBuffer.FromSpan("full16", stackalloc char[8]))
        {
            Assert.Equal("full16", scopedNoNull16.AsNullTerminatedUtf16View().ToString());
        }

        // NativeBuffer<char> UTF-16 projections
        NativeBuffer<char>? nullNative16 = null;
        Assert.Throws<ArgumentNullException>(() => _ = nullNative16!.AsUtf16View());
        Assert.Throws<ArgumentNullException>(() => _ = nullNative16!.AsUtf16View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullNative16!.AsReadOnlyUtf16View());
        Assert.Throws<ArgumentNullException>(() => _ = nullNative16!.AsReadOnlyUtf16View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullNative16!.AsNullTerminatedUtf16View());

        using (var nativeUtf16 = NativeBuffer.FromSpan<char>("win32\0garbage"))
        {
            Assert.Equal("win32\0garbage", nativeUtf16.AsReadOnlyUtf16View().ToString());
            Assert.Equal("win32\0garbage", nativeUtf16.AsUtf16View().ToString());
            Assert.Equal("win32", nativeUtf16.AsNullTerminatedUtf16View().ToString());
            Assert.Equal("win", nativeUtf16.AsReadOnlyUtf16View(3).ToString());

            nativeUtf16.AsUtf16View(5)[0] = 'W';
            Assert.Equal("Win32", nativeUtf16.AsNullTerminatedUtf16View().ToString());

            var ex3 = Assert.Throws<ArgumentOutOfRangeException>(() => _ = nativeUtf16.AsUtf16View(-1));
            Assert.Equal("length", ex3.ParamName);
            var ex4 = Assert.Throws<ArgumentOutOfRangeException>(() => _ = nativeUtf16.AsReadOnlyUtf16View(nativeUtf16.Length + 1));
            Assert.Equal("length", ex4.ParamName);
        }

        using (var nativeNoNull16 = NativeBuffer.FromSpan<char>("raw_wide"))
        {
            Assert.Equal("raw_wide", nativeNoNull16.AsNullTerminatedUtf16View().ToString());
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int[] EphemeralToArrayWithLastUse() => NativeBuffer.FromSpan<int>([1, 2, 3, 4]).ToArray();

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void AllocateUnreferencedForFinalizer()
    {
        var unaligned = NativeBuffer.Allocate<byte>(128, alignment: 0);
        unaligned[0] = 1;
        var aligned = NativeBuffer.Allocate<byte>(128, alignment: 64);
        aligned[0] = 2;
    }
}
