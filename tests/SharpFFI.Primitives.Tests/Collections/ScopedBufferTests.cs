using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe class ScopedBufferTests
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunZeroGcScopedWork()
    {
        using var onStack = ScopedBuffer.Create(8, stackalloc int[8]);
        onStack.Fill(1);

        using var onNative = ScopedBuffer.Create(128, stackalloc int[8]);
        onNative.Fill(3);

        var total = 0;
        foreach (var x in onNative)
        {
            total += x;
        }

        return total;
    }

    [Fact]
    public void Empty_DefaultInstance_HasZeroLengthNullPointerAndPinsToNull()
    {
        // Arrange & Act
        using var empty = ScopedBuffer<int>.Empty;

        // Assert
        Assert.Equal(0, empty.Length);
        Assert.Equal((nuint)0, empty.ByteLength);
        Assert.True(empty.IsEmpty);
        Assert.True(empty.Pointer.IsNull);
        Assert.False(empty.IsHeapAllocated);
        Assert.True(empty.AsSpan().IsEmpty);
        Assert.True(empty.AsReadOnlySpan().IsEmpty);
        fixed (int* pEmpty = empty)
        {
            Assert.True(pEmpty == null);
        }
    }

    [Fact]
    public void Create_ZeroLengthWithPinnedBuffer_ReturnsEmptyNonHeapBuffer()
    {
        // Arrange
        Span<int> scratch = stackalloc int[4];

        // Act
        using var buffer = ScopedBuffer.Create(0, scratch);

        // Assert
        Assert.True(buffer.IsEmpty);
        Assert.False(buffer.IsHeapAllocated);
        fixed (int* pZero = buffer)
        {
            Assert.True(pZero == null);
        }
    }

    [Fact]
    public void Create_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var negativeLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using var _ = ScopedBuffer<int>.Create(negativeLength);
        });
    }

    [Fact]
    public void Create_FittingPinnedBufferWithClearTrue_UsesStackPointerAndZeroesSlice()
    {
        // Arrange
        Span<int> dirtyStack = [99, 88, 77, 66, 55, 44];

        // Act & Assert
        fixed (int* pDirty = dirtyStack)
        {
            using var buffer = ScopedBuffer.Create(4, dirtyStack, clear: true);

            Assert.Equal(4, buffer.Length);
            Assert.Equal((nuint)(4 * sizeof(int)), buffer.ByteLength);
            Assert.False(buffer.IsEmpty);
            Assert.False(buffer.Pointer.IsNull);
            Assert.False(buffer.IsHeapAllocated);
            Assert.True(buffer.Pointer == pDirty);
            Assert.Equal([0, 0, 0, 0], buffer.AsReadOnlySpan());
            Assert.Equal(55, dirtyStack[4]);

            fixed (int* pinned = buffer)
            {
                Assert.True(pinned == pDirty);
            }
        }
    }

    [Fact]
    public void Create_ExceedingPinnedBufferAndDispose_AllocatesNativeMemoryAndFreesIdempotently()
    {
        // Arrange
        var buffer = ScopedBuffer.Create(16, stackalloc int[4], clear: true);

        // Act
        var wasHeapAllocated = buffer.IsHeapAllocated;
        var initialZeroed = buffer.AsReadOnlySpan().IndexOfAnyExcept(0) < 0;
        buffer[15] = 777;
        var readThroughPointer = buffer.Pointer[15];
        buffer.Dispose();
        buffer.Dispose();

        // Assert
        Assert.True(wasHeapAllocated);
        Assert.True(initialZeroed);
        Assert.Equal(777, readThroughPointer);
        Assert.True(buffer.Pointer.IsNull);
        Assert.True(buffer.IsEmpty);
        Assert.False(buffer.IsHeapAllocated);
    }

    [Fact]
    public void FromSpan_EmptyStackAndNativeFallbackPaths_CopyElementsCorrectly()
    {
        // Arrange
        ReadOnlySpan<int> sample = [10, 20, 30, 40, 50];

        // Act
        using var emptyFromSpan = ScopedBuffer.FromSpan(ReadOnlySpan<int>.Empty, stackalloc int[4]);
        using var copiedStack = ScopedBuffer.FromSpan(sample, stackalloc int[8]);
        using var copiedNative = ScopedBuffer.FromSpan(sample, stackalloc int[2]);

        // Assert
        Assert.True(emptyFromSpan.IsEmpty);
        Assert.False(copiedStack.IsHeapAllocated);
        Assert.Equal(sample, copiedStack.AsReadOnlySpan());
        Assert.True(copiedNative.IsHeapAllocated);
        Assert.Equal(sample, copiedNative.AsReadOnlySpan());
    }

    [Fact]
    public void FillClearIndexersAndSpanSlices_MutateAndProjectElements()
    {
        // Arrange
        using var buffer = ScopedBuffer.Create(4, stackalloc int[4]);

        // Act
        buffer.Fill(7);
        buffer[1] = 42;
        buffer.AsSpan(2, 2).Fill(100);
        Ptr<int> mutPtr = buffer.Pointer;
        ReadOnlyPtr<int> roPtr = buffer.Pointer;
        var snapshot = buffer.ToArray();
        var middleSlice = buffer[1..3].ToArray();
        var tailFromIndex = buffer[2..].ToArray();
        var lastItem = buffer[^1];
        var roSlice = buffer.AsReadOnlySpan(1, 2).ToArray();
        var roTail = buffer.AsReadOnlySpan(2).ToArray();
        var mutTail = buffer.AsSpan(2).ToArray();
        buffer.Clear();

        // Assert
        Assert.Equal((ReadOnlySpan<int>)[7, 42, 100, 100], snapshot);
        Assert.Equal((ReadOnlySpan<int>)[42, 100], middleSlice);
        Assert.Equal((ReadOnlySpan<int>)[100, 100], tailFromIndex);
        Assert.Equal(100, lastItem);
        Assert.Equal((ReadOnlySpan<int>)[42, 100], roSlice);
        Assert.Equal((ReadOnlySpan<int>)[100, 100], roTail);
        Assert.Equal((ReadOnlySpan<int>)[100, 100], mutTail);
        Assert.Equal(0, mutPtr[1]);
        Assert.Equal(0, roPtr[1]);
        Assert.Equal([0, 0, 0, 0], buffer.AsReadOnlySpan());
    }

    [Fact]
    public void AsPtrSpanAndAsReadOnlyPtrSpan_FullAndSliced_ProjectUnmanagedSpans()
    {
        // Arrange
        using var buffer = ScopedBuffer<char>.FromSpan("SharpFFI", stackalloc char[16]);

        // Act
        var fullPtr = buffer.AsPtrSpan();
        var tailPtr = buffer.AsPtrSpan(5);
        tailPtr[0] = 'f';
        var subPtr = buffer.AsPtrSpan(0, 5);
        subPtr[0] = 's';

        var fullRoPtr = buffer.AsReadOnlyPtrSpan();
        var tailRoPtr = buffer.AsReadOnlyPtrSpan(5);
        var subRoPtr = buffer.AsReadOnlyPtrSpan(0, 5);

        // Assert
        Assert.Equal((nuint)8, fullPtr.Length);
        Assert.Equal((nuint)8, fullRoPtr.Length);
        Assert.Equal("fFI", tailRoPtr.AsReadOnlyUtf16View().ToString());
        Assert.Equal("sharp", subRoPtr.AsReadOnlyUtf16View().ToString());
    }

    [Fact]
    public void CopyToTryCopyToAndEnumerator_CopyAndIterateElements()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan<int>([7, 42, 100, 100], stackalloc int[4]);
        Span<int> destination = stackalloc int[4];
        var sum = 0;

        // Act
        var shortCopied = buffer.TryCopyTo(destination[..2]);
        var fullCopied = buffer.TryCopyTo(destination);
        Span<int> copyDest = stackalloc int[4];
        buffer.CopyTo(copyDest);
        foreach (ref var item in buffer)
        {
            sum += item;
        }

        // Assert
        Assert.False(shortCopied);
        Assert.True(fullCopied);
        Assert.Equal([7, 42, 100, 100], destination);
        Assert.Equal([7, 42, 100, 100], copyDest);
        Assert.Equal(249, sum);
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        var threw = false;

        // Act
        using (var buffer = ScopedBuffer.FromSpan<int>([1, 2, 3, 4], stackalloc int[4]))
        {
            try
            {
                buffer.CopyTo(stackalloc int[2]);
            }
            catch (ArgumentException)
            {
                threw = true;
            }
        }

        // Assert
        Assert.True(threw);
    }

    [Fact]
    public void TrimLength_InternalMethod_PreservesPointerAndHeapOwnershipWithShorterLength()
    {
        // Arrange
        using var original = ScopedBuffer.FromSpan<int>([10, 20, 30, 40, 50], stackalloc int[2]);

        // Act
        var trimmed = original.TrimLength(3);

        // Assert
        Assert.True(trimmed.IsHeapAllocated);
        Assert.Equal(original.Pointer, trimmed.Pointer);
        Assert.Equal([10, 20, 30], trimmed.AsReadOnlySpan());
    }

    [Fact]
    public void ScopedCStringIntegration_OverScopedBuffer_RoundTripsUtf8AndUtf16()
    {
        // Arrange
        using var s8 = Utf8ScopedCString.FromString("ScopedPtr8", stackalloc byte[32]);
        using var s16 = Utf16ScopedCString.FromString("ScopedPtr16", stackalloc char[32]);

        // Act
        var decoded8 = s8.Pointer.AsReadOnlyUtf8CString().ToString();
        var decoded16 = s16.Pointer.AsReadOnlyUtf16CString().ToString();

        // Assert
        Assert.Equal("ScopedPtr8", decoded8);
        Assert.Equal("ScopedPtr16", decoded16);
    }

    [Fact]
    public void ZeroGcAllocations_StackAndNativeFallback_AllocateZeroManagedBytes()
    {
        // Arrange
        _ = RunZeroGcScopedWork();
        var before = GC.GetAllocatedBytesForCurrentThread();

        // Act
        var resultSum = RunZeroGcScopedWork();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.Equal(128 * 3, resultSum);
        Assert.Equal(0L, allocated);
    }

    [Fact]
    public void BufferUtf8Extensions_OnScopedBuffer_ProjectFullSlicedAndNullTerminatedViews()
    {
        // Arrange
        using var withNull = ScopedBuffer.FromSpan("sharp\0garbage"u8, stackalloc byte[16]);
        using var withoutNull = ScopedBuffer.FromSpan("exact8"u8, stackalloc byte[8]);

        // Act
        var fullRo = withNull.AsReadOnlyUtf8View().ToString();
        var sliceRo = withNull.AsReadOnlyUtf8View(3).ToString();
        withNull.AsUtf8View(5)[0] = (byte)'S';
        withNull.AsUtf8View()[6] = (byte)'G';
        var nullTerm = withNull.AsNullTerminatedUtf8View().ToString();
        var mutPrefix = withNull.AsUtf8View(5).ToString();
        var unterminatedNullTerm = withoutNull.AsNullTerminatedUtf8View().ToString();

        // Assert
        Assert.Equal("sharp\0garbage", fullRo);
        Assert.Equal("sha", sliceRo);
        Assert.Equal("Sharp", nullTerm);
        Assert.Equal("Sharp", mutPrefix);
        Assert.Equal("Sharp\0Garbage", withNull.AsReadOnlyUtf8View().ToString());
        Assert.Equal("exact8", unterminatedNullTerm);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void BufferUtf8Extensions_OnScopedBufferWithInvalidLength_ThrowArgumentOutOfRangeException(int invalidLength)
    {
        // Arrange
        string? roParamName = null;
        string? mutParamName = null;

        // Act
        using (var buffer = ScopedBuffer.FromSpan("hello"u8, stackalloc byte[8]))
        {
            try
            {
                _ = buffer.AsReadOnlyUtf8View(invalidLength);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                roParamName = ex.ParamName;
            }

            try
            {
                _ = buffer.AsUtf8View(invalidLength);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                mutParamName = ex.ParamName;
            }
        }

        // Assert
        Assert.Equal("length", roParamName);
        Assert.Equal("length", mutParamName);
    }

    [Fact]
    public void BufferUtf16Extensions_OnScopedBuffer_ProjectFullSlicedAndNullTerminatedViews()
    {
        // Arrange
        using var withNull = ScopedBuffer.FromSpan("wide\0junk", stackalloc char[16]);
        using var withoutNull = ScopedBuffer.FromSpan("full16", stackalloc char[8]);

        // Act
        var fullRo = withNull.AsReadOnlyUtf16View().ToString();
        var sliceRo = withNull.AsReadOnlyUtf16View(2).ToString();
        withNull.AsUtf16View(4)[0] = 'W';
        withNull.AsUtf16View()[5] = 'J';
        var nullTerm = withNull.AsNullTerminatedUtf16View().ToString();
        var mutPrefix = withNull.AsUtf16View(4).ToString();
        var unterminatedNullTerm = withoutNull.AsNullTerminatedUtf16View().ToString();

        // Assert
        Assert.Equal("wide\0junk", fullRo);
        Assert.Equal("wi", sliceRo);
        Assert.Equal("Wide", nullTerm);
        Assert.Equal("Wide", mutPrefix);
        Assert.Equal("Wide\0Junk", withNull.AsReadOnlyUtf16View().ToString());
        Assert.Equal("full16", unterminatedNullTerm);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void BufferUtf16Extensions_OnScopedBufferWithInvalidLength_ThrowArgumentOutOfRangeException(int invalidLength)
    {
        // Arrange
        string? roParamName = null;
        string? mutParamName = null;

        // Act
        using (var buffer = ScopedBuffer.FromSpan("wide", stackalloc char[8]))
        {
            try
            {
                _ = buffer.AsReadOnlyUtf16View(invalidLength);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                roParamName = ex.ParamName;
            }

            try
            {
                _ = buffer.AsUtf16View(invalidLength);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                mutParamName = ex.ParamName;
            }
        }

        // Assert
        Assert.Equal("length", roParamName);
        Assert.Equal("length", mutParamName);
    }
}
