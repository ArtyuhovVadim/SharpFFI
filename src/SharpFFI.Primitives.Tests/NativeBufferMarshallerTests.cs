using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests;

public static unsafe partial class NativeBufferMarshallerTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockPlanarBuffers(
        ReadOnlySpan<NativeBuffer<float>> nonNullableChannels,
        ReadOnlySpan<NativeBuffer<float>?> nullableChannels,
        NativeBuffer<float>?[] arrayChannels);

    [LibraryImport("ucrtbase", EntryPoint = "memcpy")]
    private static partial nint UcrtMemCpyNative(NativeBuffer<int>? dest, NativeBuffer<int>? src, nuint byteCount);

    [LibraryImport("ucrtbase", EntryPoint = "memcmp")]
    private static partial int UcrtMemCmpNative(NativeBuffer<int>? left, NativeBuffer<int>? right, nuint byteCount);

    [Fact]
    public static void LibraryImport_EndToEndExecution_MarshalsNativeBufferWithZeroGcAllocations()
    {
        if (!OperatingSystem.IsWindows())
            return;

        using var src = NativeBuffer.FromSpan<int>([10, 20, 30, 40]);
        using var dest = NativeBuffer.Allocate<int>(4);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int CopyAndCompare(NativeBuffer<int> dst, NativeBuffer<int> source, nuint bytes)
        {
            _ = UcrtMemCpyNative(dst, source, bytes);
            return UcrtMemCmpNative(dst, source, bytes);
        }

        // Warmup
        Assert.Equal(0, CopyAndCompare(dest, src, src.ByteLength));
        Assert.True(dest.AsReadOnlySpan().SequenceEqual([10, 20, 30, 40]));

        var before = GC.GetAllocatedBytesForCurrentThread();
        var cmp = CopyAndCompare(dest, src, src.ByteLength);
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(0, cmp);
        Assert.Equal(0L, after - before);

        // Null and disposed instances marshal cleanly as null pointer (0)
        var marshaller = new NativeBufferMarshaller<int>.ManagedToUnmanagedIn();
        marshaller.FromManaged(null);
        Assert.Equal(0, (nint)marshaller.ToUnmanaged());
        marshaller.Free();

        var disposed = NativeBuffer.Allocate<int>(2);
        disposed.Dispose();
        marshaller.FromManaged(disposed);
        Assert.Equal(0, (nint)marshaller.ToUnmanaged());
        marshaller.Free();
    }

    [Fact]
    public static void NativeBufferMarshaller_ElementIn_ForwardsPointerAndRejectsReverseConversion()
    {
        Assert.Equal(0, (nint)NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(null));

        using (var active = NativeBuffer.FromSpan<double>([1.5, 2.5, 3.5]))
        {
            var ptr = NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(active);
            Assert.Equal((nint)active.Pointer, (nint)ptr);
            Assert.Equal(2.5, ptr[1]);
        }

        var disposed = NativeBuffer.Allocate<double>(4);
        disposed.Dispose();
        Assert.Equal(0, (nint)NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(disposed));

        Assert.Throws<NotSupportedException>(static () =>
        {
            double sample = 42.0;
            _ = NativeBufferMarshaller<double>.ElementIn.ConvertToManaged(&sample);
        });
    }
}
