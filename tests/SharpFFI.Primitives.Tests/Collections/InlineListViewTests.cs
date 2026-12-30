using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe class InlineListViewTests
{
    private static readonly int[] IntRawTemplate = [100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111];
    private static readonly string[] StrRawTemplate = ["s0", "s1", "s2", "s3", "s4", "s5", "s6", "s7", "s8", "s9", "s10", "s11"];

    [Fact]
    public void Default_UninitializedView_ReportsIsDefaultZeroCapacityAndFormattedToString()
    {
        // Arrange & Act
        InlineListView<int> view = default;

        // Assert
        Assert.True(view.IsDefault);
        Assert.Equal(0, view.Capacity);
        Assert.Equal("InlineListView<Int32>[default]", view.ToString());
    }

    [Fact]
    public void CreateAndConstructors_SignedAndUnsignedCount_BindBackingSpanAndCounter()
    {
        // Arrange
        Span<int> storage = [10, 20, 0, 0];
        var signedCount = 2;
        uint unsignedCount = 1u;

        // Act
        var signedView = InlineListView.Create(storage, ref signedCount);
        signedView.Append(30);
        var unsignedView = InlineListView.Create(storage, ref unsignedCount);
        unsignedView.Append(40);

        // Assert
        Assert.False(signedView.IsDefault);
        Assert.Equal(3, signedCount);
        Assert.Equal(30, storage[2]);
        Assert.Equal(2u, unsignedCount);
        Assert.Equal(40, storage[1]);
    }

    [Fact]
    public void Constructor_NullSignedOrUnsignedCountReference_ThrowsArgumentNullException()
    {
        // Arrange
        var backing = new int[2];

        // Act & Assert
        Assert.Equal("count", Assert.Throws<ArgumentNullException>(() => _ = new InlineListView<int>(backing, ref Unsafe.NullRef<int>())).ParamName);
        Assert.Equal("count", Assert.Throws<ArgumentNullException>(() => _ = new InlineListView<int>(backing, ref Unsafe.NullRef<uint>())).ParamName);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Create_SignedCountOutsideBufferCapacity_ThrowsArgumentOutOfRangeException(int invalidCount)
    {
        // Arrange
        var backing = new int[4];
        var badCount = invalidCount;

        // Act & Assert
        Assert.Equal("count", Assert.Throws<ArgumentOutOfRangeException>(() => _ = InlineListView.Create(backing, ref badCount)).ParamName);
    }

    [Fact]
    public void Constructor_UnsignedCountExceedingCapacity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var backing = new string[2];
        uint badCount = 3u;

        // Act & Assert
        Assert.Equal("count", Assert.Throws<ArgumentOutOfRangeException>(() => _ = new InlineListView<string>(backing, ref badCount)).ParamName);
    }

    [Fact]
    public void FromPointers_SignedAndUnsignedCountsAndZeroCapacity_BindUnmanagedStorage()
    {
        // Arrange
        Span<int> storage = [10, 20, 0, 0];
        var signedCount = 2;
        uint unsignedCount = 1u;
        var zeroSigned = 0;
        uint zeroUnsigned = 0u;

        // Act & Assert
        fixed (int* rawStorage = storage)
        {
            var bufferPtr = Ptr<int>.FromPointer(rawStorage);
            var signedView = InlineListView.FromPointers(bufferPtr, 4, Ptr<int>.FromPointer(&signedCount));
            signedView.Append(30);

            var unsignedView = InlineListView.FromPointers(bufferPtr, 4, Ptr<uint>.FromPointer(&unsignedCount));
            unsignedView.Append(40);

            var zeroSignedView = InlineListView.FromPointers(Ptr<int>.Null, 0, Ptr<int>.FromPointer(&zeroSigned));
            var zeroUnsignedView = InlineListView.FromPointers(Ptr<int>.Null, 0, Ptr<uint>.FromPointer(&zeroUnsigned));

            Assert.Equal(3, signedCount);
            Assert.Equal(30, storage[2]);
            Assert.Equal(2u, unsignedCount);
            Assert.Equal(40, storage[1]);
            Assert.True(zeroSignedView.IsEmpty);
            Assert.True(zeroSignedView.IsFull);
            Assert.True(zeroUnsignedView.IsEmpty);
            Assert.True(zeroUnsignedView.IsFull);
        }
    }

    [Fact]
    public void FromPointers_NegativeCapacity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        const int NegativeCapacity = -1;

        // Act & Assert
        Assert.Equal(
            "capacity",
            Assert.Throws<ArgumentOutOfRangeException>(static () =>
            {
                var cell = 0;
                var signedCount = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), NegativeCapacity, Ptr<int>.FromPointer(&signedCount));
            }).ParamName);
        Assert.Equal(
            "capacity",
            Assert.Throws<ArgumentOutOfRangeException>(static () =>
            {
                var cell = 0;
                uint unsignedCount = 0u;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), NegativeCapacity, Ptr<uint>.FromPointer(&unsignedCount));
            }).ParamName);
    }

    [Fact]
    public void FromPointers_NullBufferWithPositiveCapacity_ThrowsArgumentNullException()
    {
        // Arrange
        const int PositiveCapacity = 2;

        // Act & Assert
        Assert.Equal(
            "buffer",
            Assert.Throws<ArgumentNullException>(static () =>
            {
                var signedCount = 0;
                _ = InlineListView.FromPointers(Ptr<int>.Null, PositiveCapacity, Ptr<int>.FromPointer(&signedCount));
            }).ParamName);
        Assert.Equal(
            "buffer",
            Assert.Throws<ArgumentNullException>(static () =>
            {
                uint unsignedCount = 0u;
                _ = InlineListView.FromPointers(Ptr<int>.Null, PositiveCapacity, Ptr<uint>.FromPointer(&unsignedCount));
            }).ParamName);
    }

    [Fact]
    public void FromPointers_NullCountPointer_ThrowsArgumentNullException()
    {
        // Arrange
        const int Capacity = 1;

        // Act & Assert
        Assert.Equal(
            "count",
            Assert.Throws<ArgumentNullException>(static () =>
            {
                var cell = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), Capacity, Ptr<int>.Null);
            }).ParamName);
        Assert.Equal(
            "count",
            Assert.Throws<ArgumentNullException>(static () =>
            {
                var cell = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), Capacity, Ptr<uint>.Null);
            }).ParamName);
    }

    [Fact]
    public void FromPointers_CountExceedingCapacity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        const int Capacity = 1;

        // Act & Assert
        Assert.Equal(
            "count",
            Assert.Throws<ArgumentOutOfRangeException>(static () =>
            {
                var cell = 0;
                var badCount = 2;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), Capacity, Ptr<int>.FromPointer(&badCount));
            }).ParamName);
        Assert.Equal(
            "count",
            Assert.Throws<ArgumentOutOfRangeException>(static () =>
            {
                var cell = 0;
                uint badCount = 2u;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), Capacity, Ptr<uint>.FromPointer(&badCount));
            }).ParamName);
    }

    [Fact]
    public void ExternalCountMutation_BeyondCapacity_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var backing = new int[4];
        var count = 2;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var view = InlineListView.Create(backing, ref count);
            count = 99;
            _ = view[0];
        });
        count = 2;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var view = InlineListView.Create(backing, ref count);
            count = 99;
            view.Append(1);
        });
        count = 2;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var view = InlineListView.Create(backing, ref count);
            count = 99;
            _ = view.TryAppend(1);
        });
    }

    [Fact]
    public void ValueTypeOperations_AppendSliceImplicitConversionAndEnumeration_UpdateBackingStorage()
    {
        // Arrange
        var backing = new int[6];
        var count = 0;
        var view = new InlineListView<int>(backing, ref count);

        // Act
        var emptyPop = view.TryPop(out var emptyPopVal);
        view.Append() = 10;
        view.Append(20);
        var thirdOk = view.TryAppend(30);
        var zeroReserved = view.AppendUninitialized(0);
        var twoReserved = view.AppendUninitialized(2);
        twoReserved[0] = 40;
        twoReserved[1] = 50;
        var sixthOk = view.TryAppend(60);
        var overflowSingle = view.TryAppend(70);
        var overflowSpan = view.TryAppend([80, 90]);
        view.GetMutRef(1) = 25;
        view.AsSpan(4)[0] = 45;
        view.AsSpan(2, 2)[1] = 42;
        Span<int> implicitMut = view;
        ReadOnlySpan<int> implicitRo = view;
        var sum = 0;
        foreach (ref readonly var item in view)
        {
            sum += item;
        }

        // Assert
        Assert.False(emptyPop);
        Assert.Equal(0, emptyPopVal);
        Assert.True(thirdOk);
        Assert.True(zeroReserved.IsEmpty);
        Assert.True(sixthOk);
        Assert.True(view.IsFull);
        Assert.Equal(0, view.RemainingCapacity);
        Assert.False(overflowSingle);
        Assert.False(overflowSpan);
        Assert.Equal(60, view[^1]);
        Assert.Equal(25, view[new Index(1)]);
        Assert.Equal([25, 30], view[1..3]);
        Assert.Equal([30, 42, 45, 60], view.AsReadOnlySpan(2));
        Assert.Equal([25, 30, 42], view.AsReadOnlySpan(1, 3));
        Assert.Equal(6, implicitMut.Length);
        Assert.Equal(6, implicitRo.Length);
        Assert.Equal("InlineListView<Int32>[6/6]", view.ToString());
        Assert.Equal(10 + 25 + 30 + 42 + 45 + 60, sum);
    }

    [Fact]
    public void TryAppend_SpanWithinAndExceedingCapacity_AppendsAllOrLeavesListUnchanged()
    {
        // Arrange
        var backing = new int[4];
        var count = 1;
        backing[0] = 10;
        var view = InlineListView.Create(backing, ref count);

        // Act
        var appendedTwo = view.TryAppend([20, 30]);
        var rejectedTwo = view.TryAppend([40, 50]);

        // Assert
        Assert.True(appendedTwo);
        Assert.False(rejectedTwo);
        Assert.Equal(3, count);
        Assert.Equal([10, 20, 30], view.AsReadOnlySpan());
    }

    [Fact]
    public void ValueTypeRemovalsAndInserts_PopInsertRemoveAtRemoveRangeRemoveSwapAndClear_MaintainSequence()
    {
        // Arrange
        int[] backing = [10, 25, 30, 42, 45, 60];
        var count = 6;
        var view = new InlineListView<int>(backing, ref count);

        // Act
        var popped = view.Pop();
        view.Pop(0);
        view.Pop(1);
        var tryPopOk = view.TryPop(out var tryPopped);
        view.Insert(0, 5);
        view.Insert(2, 15);
        view.Insert(view.Count, 35);
        view.RemoveAt(1);
        view.RemoveAt(view.Count - 1);
        view.RemoveRange(1, 0);
        view.RemoveRange(1, 2);
        view.Append([40, 50]);
        var swappedFirst = view.RemoveSwap(0);
        var swappedLast = view.RemoveSwap(view.Count - 1);
        var beforeClear = view.ToArray();
        view.Clear();

        // Assert
        Assert.Equal(60, popped);
        Assert.True(tryPopOk);
        Assert.Equal(42, tryPopped);
        Assert.Equal(5, swappedFirst);
        Assert.Equal(40, swappedLast);
        Assert.Equal((ReadOnlySpan<int>)[50, 30], beforeClear);
        Assert.True(view.IsEmpty);
        Assert.Equal(0, count);
    }

    [Fact]
    public void ReferenceTypeAdditions_AppendInsertSliceAndEnumerate_PopulateUnsignedCountedView()
    {
        // Arrange
        var backing = new string[8];
        uint uintCount = 0u;
        var view = new InlineListView<string>(backing, ref uintCount);

        // Act
        var emptyPop = view.TryPop(out var emptyStr);
        view.Append() = "b";
        view.Append("d");
        view.Insert(0, "a");
        view.Insert(2, "c");
        view.Insert(view.Count, "e");
        _ = view.TryAppend("f");
        _ = view.TryAppend("g");
        _ = view.TryAppend("h");
        var fullRejected = view.TryAppend("overflow");
        view.GetMutRef(1) = "B";
        view.AsSpan(6)[0] = "G";
        view.AsSpan(2, 2)[0] = "C";
        var builder = new StringBuilder();
        foreach (ref readonly var item in view)
        {
            builder.Append(item);
        }

        // Assert
        Assert.False(emptyPop);
        Assert.Null(emptyStr);
        Assert.False(fullRejected);
        Assert.Equal(8u, uintCount);
        Assert.Equal("aBCdefGh", builder.ToString());
        Assert.Equal(["G", "h"], view.AsReadOnlySpan(6));
        Assert.Equal(["C", "d"], view.AsReadOnlySpan(2, 2));
    }

    [Fact]
    public void ReferenceTypePops_PopTryPopAndPopCount_ClearRemovedSlotsInBackingArray()
    {
        // Arrange
        string?[] backing = ["a", "b", "c", "d"];
        uint uintCount = 4u;
        var view = new InlineListView<string?>(backing, ref uintCount);

        // Act
        var popped = view.Pop();
        var tryPopOk = view.TryPop(out var tryPopped);
        view.Pop(0);
        view.Pop(1);

        // Assert
        Assert.Equal("d", popped);
        Assert.True(tryPopOk);
        Assert.Equal("c", tryPopped);
        Assert.Equal(1u, uintCount);
        Assert.Null(backing[3]);
        Assert.Null(backing[2]);
        Assert.Null(backing[1]);
    }

    [Fact]
    public void ReferenceTypeRemovals_RemoveAtRemoveRangeRemoveSwapAndClear_ClearRemovedSlotsInBackingArray()
    {
        // Arrange
        string?[] backing = ["a", "b", "c", "d", "e"];
        var count = 5;
        var view = new InlineListView<string?>(backing, ref count);

        // Act
        view.RemoveAt(1);
        var slot4AfterRemoveAt = backing[4];
        view.RemoveRange(0, 0);
        view.RemoveRange(1, 2);
        var slot2AfterRange = backing[2];
        var slot3AfterRange = backing[3];
        view.Append(["x", "y"]);
        var swappedFirst = view.RemoveSwap(0);
        var slot3AfterSwapFirst = backing[3];
        var swappedLast = view.RemoveSwap(view.Count - 1);
        var slot2AfterSwapLast = backing[2];
        view.Clear();

        // Assert
        Assert.Null(slot4AfterRemoveAt);
        Assert.Null(slot2AfterRange);
        Assert.Null(slot3AfterRange);
        Assert.Equal("a", swappedFirst);
        Assert.Null(slot3AfterSwapFirst);
        Assert.Equal("x", swappedLast);
        Assert.Null(slot2AfterSwapLast);
        Assert.Equal(0, count);
        Assert.Null(backing[0]);
        Assert.Null(backing[1]);
    }

    [Fact]
    public void PeekPeekMutAndTryPeek_OnView_AccessElementsFromEndAndValidateBounds()
    {
        // Arrange
        Span<int> stackBuf = [400, 150, 300, 500, 600, 0, 0, 0];
        var count = 5;
        var view = InlineListView.Create(stackBuf, ref count);

        // Act
        view.PeekMut(0) = 601;
        var mutatedTop = view.Peek();
        view.PeekMut(0) = 600;
        var hasTop = view.TryPeek(out var top);
        var hasBottom = view.TryPeek(4, out var bottom);
        var outHigh = view.TryPeek(5, out _);
        var outNeg = view.TryPeek(-1, out _);

        // Assert
        Assert.Equal(601, mutatedTop);
        Assert.Equal(500, view.Peek(1));
        Assert.Equal(400, view.Peek(4));
        Assert.True(hasTop);
        Assert.Equal(600, top);
        Assert.True(hasBottom);
        Assert.Equal(400, bottom);
        Assert.False(outHigh);
        Assert.False(outNeg);
    }

    [Fact]
    public void CopyToAndTryCopyTo_SufficientAndShortDestinations_CopyOrThrow()
    {
        // Arrange
        int[] backing = [1, 2, 3];
        var count = 3;
        var view = new InlineListView<int>(backing, ref count);
        Span<int> destination = stackalloc int[3];

        // Act
        var shortOk = view.TryCopyTo(destination[..2]);
        var fullOk = view.TryCopyTo(destination);
        Span<int> copyDest = stackalloc int[3];
        view.CopyTo(copyDest);

        // Assert
        Assert.False(shortOk);
        Assert.True(fullOk);
        Assert.Equal([1, 2, 3], destination);
        Assert.Equal([1, 2, 3], copyDest);
        Assert.Throws<ArgumentException>(() =>
        {
            var localCount = 3;
            var localView = new InlineListView<int>(backing, ref localCount);
            localView.CopyTo(stackalloc int[2]);
        });
    }

    [Fact]
    public void CapacityAndBoundsViolations_ThrowExpectedExceptions()
    {
        // Arrange
        var backing = new int[2];

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
        {
            var count = 2;
            var view = InlineListView.Create(backing, ref count);
            view.Append(1);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var count = 1;
            var view = InlineListView.Create(backing, ref count);
            _ = view.AppendUninitialized(2);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var count = 1;
            var view = InlineListView.Create(backing, ref count);
            _ = view.AppendUninitialized(-1);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var count = 0;
            var view = InlineListView.Create(backing, ref count);
            _ = view.Pop();
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var count = 1;
            var view = InlineListView.Create(backing, ref count);
            view.Pop(2);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var count = 2;
            var view = InlineListView.Create(backing, ref count);
            _ = view[^0];
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var count = 1;
            var view = InlineListView.Create(backing, ref count);
            view.Insert(2, 99);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var count = 1;
            var view = InlineListView.Create(backing, ref count);
            view.RemoveRange(0, 2);
        });
    }

    [Fact]
    public void Insert_CombinatorialOverlappingSlicesForValueAndReferenceTypes_PreservesNeighboringMemory()
    {
        // Arrange
        var expectedInt = new List<int>(8);
        var expectedStr = new List<string>(8);

        // Act & Assert
        for (var count = 0; count <= 8; count++)
        {
            for (var index = 0; index <= count; index++)
            {
                for (var len = 0; len <= 8 - count; len++)
                {
                    for (var rawStart = 0; rawStart + len <= 12; rawStart++)
                    {
                        expectedInt.Clear();
                        for (var i = 0; i < count; i++)
                        {
                            expectedInt.Add(IntRawTemplate[2 + i]);
                        }

                        expectedInt.InsertRange(index, IntRawTemplate.AsSpan(rawStart, len));

                        var raw = (int[])IntRawTemplate.Clone();
                        var viewCount = count;
                        var view = InlineListView.Create(raw.AsSpan(2, 8), ref viewCount);
                        view.Insert(index, raw.AsSpan(rawStart, len));

                        Assert.Equal(count + len, viewCount);
                        Assert.Equal(CollectionsMarshal.AsSpan(expectedInt), view.AsReadOnlySpan());
                        Assert.Equal(IntRawTemplate.AsSpan(0, 2), raw.AsSpan(0, 2));
                        Assert.Equal(IntRawTemplate.AsSpan(2 + count + len), raw.AsSpan(2 + count + len));

                        expectedStr.Clear();
                        for (var i = 0; i < count; i++)
                        {
                            expectedStr.Add(StrRawTemplate[2 + i]);
                        }

                        expectedStr.InsertRange(index, StrRawTemplate.AsSpan(rawStart, len));

                        var strRaw = (string[])StrRawTemplate.Clone();
                        var strCount = count;
                        var strView = InlineListView.Create(strRaw.AsSpan(2, 8), ref strCount);
                        strView.Insert(index, strRaw.AsSpan(rawStart, len));

                        Assert.Equal(CollectionsMarshal.AsSpan(expectedStr), strView.AsReadOnlySpan());
                    }
                }
            }
        }
    }

    [Fact]
    public void GetPinnableReference_EmptyAndPopulatedViews_PinsNullOrMutatesInPlace()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> empty = default;
        InlineList<int, InlineBuffer8<int>> list = new([42, 84, 126]);
        var expectedFirstAddr = (nint)Unsafe.AsPointer(ref list.GetMutRef(0));

        // Act
        fixed (int* pEmpty = empty.AsView())
        {
            Assert.True(pEmpty == null);
        }

        fixed (int* pView = list.AsView())
        {
            Assert.Equal(expectedFirstAddr, (nint)pView);
            pView[1] = 99;
        }

        // Assert
        Assert.Equal(99, list[1]);
    }

    [Fact]
    public void NativeStructInterop_UintCountAndInlineBuffer_MutatesThroughRefAndPointers()
    {
        // Arrange
        var batch = new NativeBatch { Count = 2 };
        batch.Items[0] = 7;
        batch.Items[1] = 8;

        // Act
        var uintView = InlineListView.Create((Span<int>)batch.Items, ref batch.Count);
        uintView.Append(9);
        var countAfterAppend = batch.Count;

        var pBatch = &batch;
        var ptrView = InlineListView.FromPointers<int>(&pBatch->Items[0], 8, &pBatch->Count);
        ptrView.RemoveRange(0, 2);

        // Assert
        Assert.Equal(3u, countAfterAppend);
        Assert.Equal(1u, batch.Count);
        Assert.Equal(9, ptrView[0]);
    }

    [Fact]
    public void Utf8AndUtf16ViewExtensions_OnInlineListView_ProjectAndMutateActiveSlice()
    {
        // Arrange
        var list8 = InlineList<byte, InlineBuffer16<byte>>.FromSpan("Sharp_ffi"u8);
        var list16 = InlineList<char, InlineBuffer16<char>>.FromSpan("Wide_list");
        var view8 = list8.AsView();
        var view16 = list16.AsView();

        // Act
        view8.AsUtf8View()[6] = (byte)'F';
        view16.AsUtf16View()[5] = 'L';

        // Assert
        Assert.Equal("Sharp_Ffi", view8.AsReadOnlyUtf8View().ToString());
        Assert.Equal("Wide_List", view16.AsReadOnlyUtf16View().ToString());
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeBatch
    {
        public uint Count;
        public InlineBuffer8<int> Items;
    }
}
