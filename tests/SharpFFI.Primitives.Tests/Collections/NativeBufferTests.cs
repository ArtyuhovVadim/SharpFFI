using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe partial class NativeBufferTests
{
    [LibraryImport("ucrtbase", EntryPoint = "memcpy")]
    private static partial Ptr<int> UcrtMemCpy(Ptr<int> dest, ReadOnlyPtr<int> src, nuint byteCount);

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

    [Fact]
    public void Allocate_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var negativeLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = NativeBuffer.Allocate<int>(negativeLength));
    }

    [Theory]
    [InlineData(3UL)]
    [InlineData(6UL)]
    [InlineData(24UL)]
    public void AllocateAndFromSpan_NonPowerOfTwoAlignment_ThrowsArgumentException(ulong invalidAlignment)
    {
        // Arrange
        var alignment = (nuint)invalidAlignment;

        // Act & Assert
        Assert.Equal("alignment", Assert.Throws<ArgumentException>(() => _ = NativeBuffer.Allocate<byte>(16, alignment: alignment)).ParamName);
        Assert.Equal("alignment", Assert.Throws<ArgumentException>(() => _ = NativeBuffer.FromSpan<byte>([1, 2], alignment: alignment)).ParamName);
    }

    [Fact]
    public void AllocateAndFromSpan_ZeroLength_ReturnEmptyUndisposedBuffersWithSafeNoOpOperations()
    {
        // Arrange
        using var emptyAllocated = NativeBuffer<int>.Allocate(0);
        using var emptyFromSpan = NativeBuffer<int>.FromSpan([]);
        var iterations = 0;

        // Act
        emptyAllocated.Clear();
        emptyFromSpan.Clear();
        foreach (ref var _ in emptyAllocated)
        {
            iterations++;
        }

        // Assert
        Assert.Equal(0, emptyAllocated.Length);
        Assert.Equal((nuint)0, emptyAllocated.ByteLength);
        Assert.True(emptyAllocated.IsEmpty);
        Assert.False(emptyAllocated.IsDisposed);
        Assert.True(emptyAllocated.Pointer.IsNull);
        Assert.True(emptyAllocated.AsSpan().IsEmpty);
        Assert.True(emptyAllocated.AsPtrSpan(0).IsEmpty);
        Assert.True(emptyAllocated.AsReadOnlyPtrSpan(0).IsEmpty);
        Assert.True(emptyFromSpan.IsEmpty);
        Assert.Equal(0, iterations);
        fixed (int* pEmpty = emptyAllocated)
        {
            Assert.True(pEmpty == null);
        }
    }

    [Fact]
    public void Resize_ZeroLengthAndUninitializedUnaligned_GrowsAndPreservesExistingPrefix()
    {
        // Arrange
        using var fromEmpty = NativeBuffer.Allocate<int>(0);
        using var uninit = NativeBuffer.Allocate<int>(8);
        uninit.Fill(33);

        // Act
        fromEmpty.Resize(4, clear: true);
        uninit.Resize(12);
        uninit.Resize(16, clear: true);
        uninit.Resize(4);

        // Assert
        Assert.Equal(4, fromEmpty.Length);
        Assert.False(fromEmpty.Pointer.IsNull);
        Assert.Equal([0, 0, 0, 0], fromEmpty.AsReadOnlySpan());
        Assert.Equal([33, 33, 33, 33], uninit.AsReadOnlySpan());
    }

    [Theory]
    [InlineData(2UL)]
    [InlineData(4UL)]
    [InlineData(8UL)]
    [InlineData(16UL)]
    [InlineData(32UL)]
    [InlineData(64UL)]
    [InlineData(128UL)]
    [InlineData(256UL)]
    public void AllocateAndResize_PowerOfTwoAlignments_MaintainAlignmentDataAndZeroingLifecycle(ulong requested)
    {
        // Arrange
        var requestedAlignment = (nuint)requested;
        using var aligned = NativeBuffer.Allocate<long>(12, clear: true, alignment: requestedAlignment);
        var initiallyZeroed = aligned.AsReadOnlySpan().IndexOfAnyExcept(0L) < 0;
        for (var i = 0; i < aligned.Length; i++)
        {
            aligned[i] = i + 100L;
        }

        // Act
        aligned.Resize(28, clear: true);
        var alignedAfterGrow = (nuint)aligned.Pointer % aligned.Alignment == 0;
        var tailZeroedAfterGrow = aligned.AsReadOnlySpan(12).IndexOfAnyExcept(0L) < 0;
        var prefixIntactAfterGrow = aligned[0] == 100L && aligned[11] == 111L;

        aligned.Resize(6);
        var alignedAfterShrink = (nuint)aligned.Pointer % aligned.Alignment == 0;
        var shrunkSnapshot = aligned.ToArray();

        aligned.Resize(6);
        aligned.Resize(0);
        var emptyAfterZeroResize = aligned.IsEmpty && aligned.Pointer.IsNull;

        aligned.Resize(5, clear: true);

        // Assert
        Assert.True(aligned.Alignment >= requestedAlignment);
        Assert.True(initiallyZeroed);
        Assert.True(alignedAfterGrow);
        Assert.True(tailZeroedAfterGrow);
        Assert.True(prefixIntactAfterGrow);
        Assert.True(alignedAfterShrink);
        Assert.Equal((ReadOnlySpan<long>)[100L, 101L, 102L, 103L, 104L, 105L], shrunkSnapshot);
        Assert.True(emptyAfterZeroResize);
        Assert.Equal(5, aligned.Length);
        Assert.Equal((nuint)0, (nuint)aligned.Pointer % aligned.Alignment);
        Assert.Equal([0L, 0L, 0L, 0L, 0L], aligned.AsReadOnlySpan());
    }

    [Fact]
    public void Resize_NegativeNewLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        using var buffer = NativeBuffer.Allocate<int>(4);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => buffer.Resize(-1));
    }

    [Fact]
    public void FromSpan_IndexersSpanSlicesAndPinning_ReturnExpectedProjections()
    {
        // Arrange
        ReadOnlySpan<int> initial = [11, 22, 33, 44, 55];
        using var buffer = NativeBuffer.FromSpan(initial, alignment: 64);

        // Act
        int* pinnedAddress;
        fixed (int* pinned = buffer)
        {
            pinnedAddress = pinned;
        }

        // Assert
        Assert.Equal((nuint)64, buffer.Alignment);
        Assert.Equal((ReadOnlySpan<int>)[11, 22, 33, 44, 55], buffer.ToArray());
        Assert.Equal([22, 33], buffer.AsReadOnlySpan(1, 2));
        Assert.Equal([22, 33, 44], buffer[1..4]);
        Assert.Equal([44, 55], buffer.AsReadOnlySpan(3));
        Assert.Equal([44, 55], buffer.AsSpan(3));
        Assert.Equal([44, 55], buffer[3..]);
        Assert.Equal(55, buffer[^1]);
        Assert.True(pinnedAddress == buffer.Pointer);
    }

    [Fact]
    public void CopyToAndTryCopyTo_SufficientAndShortDestinations_CopyOrThrowArgumentException()
    {
        // Arrange
        ReadOnlySpan<int> initial = [11, 22, 33, 44, 55];
        using var buffer = NativeBuffer.FromSpan(initial);
        Span<int> tryCopyDst = stackalloc int[5];
        Span<int> copyToDst = stackalloc int[5];

        // Act
        var shortCopied = buffer.TryCopyTo(tryCopyDst[..3]);
        var fullCopied = buffer.TryCopyTo(tryCopyDst);
        buffer.CopyTo(copyToDst);

        // Assert
        Assert.False(shortCopied);
        Assert.True(fullCopied);
        Assert.Equal(initial, tryCopyDst);
        Assert.Equal(initial, copyToDst);
        Assert.Throws<ArgumentException>(() => buffer.CopyTo(stackalloc int[3]));
    }

    [Fact]
    public void AsPtrSpanAndAsReadOnlyPtrSpan_FullAndSliced_ProjectUnmanagedSpansAndValidateBounds()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);

        // Act
        var fullPtr = buffer.AsPtrSpan();
        var subPtr = buffer.AsPtrSpan(1, 2);
        var ptrTail = buffer.AsPtrSpan(2);
        ptrTail[1] = 44;
        var fullRoPtr = buffer.AsReadOnlyPtrSpan();
        var subRoPtr = buffer.AsReadOnlyPtrSpan(1, 2);
        var roTailCopy = buffer.AsReadOnlyPtrSpan(1).ToArray();

        // Assert
        Assert.Equal((nuint)5, fullPtr.Length);
        Assert.Equal((nuint)2, subPtr.Length);
        Assert.Equal((nuint)5, fullRoPtr.Length);
        Assert.Equal((nuint)2, subRoPtr.Length);
        Assert.Equal((ReadOnlySpan<int>)[20, 30, 44, 50], roTailCopy);
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = buffer.AsPtrSpan(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = buffer.AsPtrSpan(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = buffer.AsReadOnlyPtrSpan(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = buffer.AsReadOnlyPtrSpan(6));
    }

    [Fact]
    public void GetEnumeratorAndClear_MutateInPlaceAndZeroElements()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 44, 50]);
        var sum = 0;

        // Act
        foreach (ref var item in buffer)
        {
            item += 1;
            sum += item;
        }

        var mutatedSnapshot = buffer.ToArray();
        buffer.Clear();

        // Assert
        Assert.Equal(11 + 21 + 31 + 45 + 51, sum);
        Assert.Equal((ReadOnlySpan<int>)[11, 21, 31, 45, 51], mutatedSnapshot);
        Assert.Equal([0, 0, 0, 0, 0], buffer.AsReadOnlySpan());
    }

    [Fact]
    public void Pointer_PassedToUcrtMemCpy_CopiesBytesIntoScopedBuffer()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        ReadOnlySpan<int> initial = [11, 22, 33, 44, 55];
        using var native = NativeBuffer.FromSpan(initial, alignment: 64);
        using var scopedDest = ScopedBuffer.Create(initial.Length, stackalloc int[8]);

        // Act
        _ = UcrtMemCpy(scopedDest.Pointer, native.Pointer, native.ByteLength);
        GC.KeepAlive(native);

        // Assert
        Assert.Equal(initial, scopedDest.AsReadOnlySpan());
    }

    [Fact]
    public void AsSpan_BoundToInlineListView_WritesStructsDirectlyIntoNativeMemory()
    {
        // Arrange
        using var commandBuffer = NativeBuffer.Allocate<SampleCommand>(8, alignment: 32);
        var count = 0;
        var queue = InlineListView.Create(commandBuffer.AsSpan(), ref count);

        // Act
        queue.Append(new SampleCommand { Id = 1, Value = 0.5f });
        queue.Append(new SampleCommand { Id = 2, Value = 1.25f });

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, commandBuffer.Pointer[1].Id);
        Assert.Equal(1.25f, commandBuffer.Pointer[1].Value);
    }

    [Fact]
    public void DisposeAndFinalizer_IdempotentDisposeAndGarbageCollection_ReleaseMemoryCleanly()
    {
        // Arrange
        var buffer = NativeBuffer.Allocate<int>(16, alignment: 64);
        buffer.Fill(9);

        // Act
        buffer.Dispose();
        buffer.Dispose();
        buffer.Clear();
        var ephemeral = EphemeralToArrayWithLastUse();
        AllocateUnreferencedForFinalizer();
        GC.Collect();
        GC.WaitForPendingFinalizers();

        // Assert
        Assert.True(buffer.IsDisposed);
        Assert.True(buffer.Pointer.IsNull);
        Assert.Equal(0, buffer.Length);
        Assert.Throws<ObjectDisposedException>(() => buffer.Resize(8));
        Assert.Equal((ReadOnlySpan<int>)[1, 2, 3, 4], ephemeral);
    }

    [Fact]
    public void BufferUtf8Extensions_NullNativeBuffer_ThrowsArgumentNullException()
    {
        // Arrange
        NativeBuffer<byte>? nullBuffer = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsUtf8View());
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsUtf8View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsReadOnlyUtf8View());
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsReadOnlyUtf8View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsNullTerminatedUtf8View());
    }

    [Fact]
    public void BufferUtf8Extensions_ValidNativeBuffer_ProjectsFullSlicedAndNullTerminatedViews()
    {
        // Arrange
        using var withNull = NativeBuffer.FromSpan("ffi_core\0tail"u8);
        using var withoutNull = NativeBuffer.FromSpan("unterminated"u8);

        // Act
        var fullRo = withNull.AsReadOnlyUtf8View().ToString();
        var fullMut = withNull.AsUtf8View().ToString();
        var sliceRo = withNull.AsReadOnlyUtf8View(3).ToString();
        withNull.AsUtf8View(8)[0] = (byte)'F';
        var nullTerm = withNull.AsNullTerminatedUtf8View().ToString();
        var unterminatedNullTerm = withoutNull.AsNullTerminatedUtf8View().ToString();

        // Assert
        Assert.Equal("ffi_core\0tail", fullRo);
        Assert.Equal("ffi_core\0tail", fullMut);
        Assert.Equal("ffi", sliceRo);
        Assert.Equal("Ffi_core", nullTerm);
        Assert.Equal("unterminated", unterminatedNullTerm);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = withNull.AsUtf8View(-1)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = withNull.AsReadOnlyUtf8View(withNull.Length + 1)).ParamName);
    }

    [Fact]
    public void BufferUtf16Extensions_NullNativeBuffer_ThrowsArgumentNullException()
    {
        // Arrange
        NativeBuffer<char>? nullBuffer = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsUtf16View());
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsUtf16View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsReadOnlyUtf16View());
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsReadOnlyUtf16View(0));
        Assert.Throws<ArgumentNullException>(() => _ = nullBuffer!.AsNullTerminatedUtf16View());
    }

    [Fact]
    public void BufferUtf16Extensions_ValidNativeBuffer_ProjectsFullSlicedAndNullTerminatedViews()
    {
        // Arrange
        using var withNull = NativeBuffer.FromSpan<char>("win32\0garbage");
        using var withoutNull = NativeBuffer.FromSpan<char>("raw_wide");

        // Act
        var fullRo = withNull.AsReadOnlyUtf16View().ToString();
        var fullMut = withNull.AsUtf16View().ToString();
        var sliceRo = withNull.AsReadOnlyUtf16View(3).ToString();
        withNull.AsUtf16View(5)[0] = 'W';
        var nullTerm = withNull.AsNullTerminatedUtf16View().ToString();
        var unterminatedNullTerm = withoutNull.AsNullTerminatedUtf16View().ToString();

        // Assert
        Assert.Equal("win32\0garbage", fullRo);
        Assert.Equal("win32\0garbage", fullMut);
        Assert.Equal("win", sliceRo);
        Assert.Equal("Win32", nullTerm);
        Assert.Equal("raw_wide", unterminatedNullTerm);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = withNull.AsUtf16View(-1)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = withNull.AsReadOnlyUtf16View(withNull.Length + 1)).ParamName);
    }

    private struct SampleCommand
    {
        public int Id;
        public float Value;
    }
}
