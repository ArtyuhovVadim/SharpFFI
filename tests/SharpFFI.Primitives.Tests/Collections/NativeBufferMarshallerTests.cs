using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe partial class NativeBufferMarshallerTests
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

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int CopyAndCompare(NativeBuffer<int> destination, NativeBuffer<int> source, nuint byteCount)
    {
        _ = UcrtMemCpyNative(destination, source, byteCount);
        return UcrtMemCmpNative(destination, source, byteCount);
    }

    [Fact]
    public void ManagedToUnmanagedIn_ActiveBuffer_ForwardsUnderlyingPointer()
    {
        // Arrange
        using var active = NativeBuffer.FromSpan<int>([10, 20, 30]);
        var marshaller = new NativeBufferMarshaller<int>.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(active);
        var unmanagedPtr = marshaller.ToUnmanaged();
        var secondElement = unmanagedPtr[1];
        marshaller.Free();

        // Assert
        Assert.Equal((nint)active.Pointer, (nint)unmanagedPtr);
        Assert.Equal(20, secondElement);
    }

    [Fact]
    public void ManagedToUnmanagedIn_NullBuffer_ReturnsNullPointer()
    {
        // Arrange
        var marshaller = new NativeBufferMarshaller<int>.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(null);
        var unmanagedPtr = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ManagedToUnmanagedIn_DisposedBuffer_ReturnsNullPointer()
    {
        // Arrange
        var disposed = NativeBuffer.Allocate<int>(2);
        disposed.Dispose();
        var marshaller = new NativeBufferMarshaller<int>.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(disposed);
        var unmanagedPtr = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_ForwardsActivePointerAndReturnsNullForNullOrDisposed()
    {
        // Arrange
        using var active = NativeBuffer.FromSpan<double>([1.5, 2.5, 3.5]);
        var disposed = NativeBuffer.Allocate<double>(4);
        disposed.Dispose();

        // Act
        var activePtr = NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(active);
        var nullPtr = NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(null);
        var disposedPtr = NativeBufferMarshaller<double>.ElementIn.ConvertToUnmanaged(disposed);

        // Assert
        Assert.Equal((nint)active.Pointer, (nint)activePtr);
        Assert.Equal(2.5, activePtr[1]);
        Assert.Equal(0, (nint)nullPtr);
        Assert.Equal(0, (nint)disposedPtr);
    }

    [Fact]
    public void ElementIn_ConvertToManaged_ThrowsNotSupportedException()
    {
        // Arrange
        const double SampleValue = 42.0;

        // Act & Assert
        Assert.Throws<NotSupportedException>(static () =>
        {
            var sample = SampleValue;
            _ = NativeBufferMarshaller<double>.ElementIn.ConvertToManaged(&sample);
        });
    }

    [Fact]
    public void LibraryImport_EndToEndExecution_MarshalsNativeBufferWithZeroGcAllocations()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        using var src = NativeBuffer.FromSpan<int>([10, 20, 30, 40]);
        using var dest = NativeBuffer.Allocate<int>(4);
        _ = CopyAndCompare(dest, src, src.ByteLength);
        var before = GC.GetAllocatedBytesForCurrentThread();

        // Act
        var comparison = CopyAndCompare(dest, src, src.ByteLength);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.Equal(0, comparison);
        Assert.Equal([10, 20, 30, 40], dest.AsReadOnlySpan());
        Assert.Equal(0L, allocated);
    }
}
