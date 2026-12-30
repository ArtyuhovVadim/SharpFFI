using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe class InlineListTests
{
    private static readonly int[] RawTemplate = [100, 101, 102, 103, 104, 105, 106, 107];

    private static string[] CreateStringSequence(int length)
    {
        var items = new string[length];
        for (var i = 0; i < length; i++)
        {
            items[i] = $"item_{i}";
        }

        return items;
    }

    private static object[] CreateTrackedObjects(int length, List<WeakReference> tracker)
    {
        var array = new object[length];
        for (var i = 0; i < length; i++)
        {
            var obj = new object();
            array[i] = obj;
            tracker.Add(new WeakReference(obj));
        }

        return array;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference[] PopulateAndReinitializeInIsolatedFrame(
        ref InlineList<object, InlineBuffer8<object>> target8,
        ref InlineList<object, InlineBuffer32<object>> target32,
        ref InlineList<object, InlineBuffer64<object>> target64,
        ref InlineList<object, InlineBuffer64<object>> target64Full)
    {
        var stale = new List<WeakReference>();

        target8 = new InlineList<object, InlineBuffer8<object>>(CreateTrackedObjects(8, stale));
        target8 = new InlineList<object, InlineBuffer8<object>>([new object(), new object()]);

        target32 = new InlineList<object, InlineBuffer32<object>>(CreateTrackedObjects(32, stale));
        target32 = new InlineList<object, InlineBuffer32<object>>([new object(), new object(), new object()]);

        target64 = new InlineList<object, InlineBuffer64<object>>(CreateTrackedObjects(64, stale));
        target64 = new InlineList<object, InlineBuffer64<object>>([new object(), new object(), new object(), new object()]);

        target64Full = new InlineList<object, InlineBuffer64<object>>(CreateTrackedObjects(64, stale));
        var replacement64 = new object[64];
        for (var i = 0; i < replacement64.Length; i++)
        {
            replacement64[i] = new object();
        }

        target64Full = new InlineList<object, InlineBuffer64<object>>(replacement64);
        return stale.ToArray();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference RemoveAt, WeakReference RemoveSwap, WeakReference Clear, WeakReference Pop, WeakReference RemoveRange, WeakReference PopMany)
        PopulateAndRemoveInIsolatedFrame(ref InlineList<object, InlineBuffer8<object>> target)
    {
        var o0 = new object();
        var o1 = new object();
        var o2 = new object();
        var o3 = new object();
        var o4 = new object();
        var o5 = new object();
        var o6 = new object();

        target.Append(o0);
        target.Append(o1);
        target.Append(o2);
        target.Append(o3);
        target.Append(o4);
        target.Append(o5);
        target.Append(o6);

        _ = target.Pop();
        target.Pop(1);
        target.RemoveRange(3, 2);
        target.RemoveAt(0);
        _ = target.RemoveSwap(0);
        target.Clear();

        return (new WeakReference(o0), new WeakReference(o1), new WeakReference(o2), new WeakReference(o6), new WeakReference(o3), new WeakReference(o5));
    }

    private static void ForceGarbageCollection()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }

    private static void PinReadOnlyRef(in InlineList<int, InlineBuffer8<int>> readOnlyList, nint expectedAddress)
    {
        fixed (int* pList = readOnlyList)
        {
            Assert.Equal(expectedAddress, (nint)pList);
            Assert.Equal(42, pList[0]);
            Assert.Equal(126, pList[2]);
        }
    }

    private static void VerifyIInlineListGeneric<TList>(ref TList list, int expectedCapacity, int expectedCount)
        where TList : struct, IInlineList<TList, int>
    {
        Assert.Equal(expectedCapacity, TList.Capacity);
        Assert.Equal(expectedCount, TList.GetCount(in list));
        Assert.Equal(expectedCount, TList.AsSpan(ref list).Length);
        Assert.Equal(expectedCount, TList.AsReadOnlySpan(in list).Length);
        Assert.Equal(expectedCount, TList.AsView(ref list).Count);
    }

    private static string ReadConcreteListUtf8(in InlineList<byte, InlineBuffer16<byte>> list) => list.AsReadOnlyUtf8View().ToString();

    private static string ReadGenericListUtf8<TList>(ref TList list)
        where TList : struct, IInlineList<TList, byte> => list.AsReadOnlyUtf8View().ToString();

    private static string ReadConcreteListUtf16(in InlineList<char, InlineBuffer16<char>> list) => list.AsReadOnlyUtf16View().ToString();

    private static string ReadGenericListUtf16<TList>(ref TList list)
        where TList : struct, IInlineList<TList, char> => list.AsReadOnlyUtf16View().ToString();

    [Fact]
    public void Empty_DefaultInstance_HasZeroCountAndFullRemainingCapacity()
    {
        // Arrange & Act
        var empty = InlineList<int, InlineBuffer8<int>>.Empty;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.False(empty.IsFull);
        Assert.Equal(0, empty.Count);
        Assert.Equal(8, InlineList<int, InlineBuffer8<int>>.Capacity);
        Assert.Equal(8, empty.RemainingCapacity);
    }

    [Fact]
    public void ConstructorAndFromSpan_WithinCapacity_CopyInitialElements()
    {
        // Arrange
        ReadOnlySpan<int> initial = [10, 20, 30];

        // Act
        var constructed = new InlineList<int, InlineBuffer8<int>>(initial);
        var fromSpan = InlineList<int, InlineBuffer4<int>>.FromSpan([7, 8, 9]);

        // Assert
        Assert.Equal(3, constructed.Count);
        Assert.Equal(5, constructed.RemainingCapacity);
        Assert.Equal([10, 20, 30], constructed.AsReadOnlySpan());
        Assert.Equal((ReadOnlySpan<int>)[7, 8, 9], fromSpan.ToArray());
    }

    [Fact]
    public void FromSpan_ExceedingCapacity_ThrowsArgumentExceptionWithItemsParamName()
    {
        // Arrange
        var oversized = new int[5];

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() => _ = InlineList<int, InlineBuffer4<int>>.FromSpan(oversized));
        Assert.Equal("items", ex.ParamName);
    }

    [Fact]
    public void Constructor_ReferenceTypesAcrossCapacities_InitializesEmptyPartialAndFullLists()
    {
        // Arrange
        var template64 = CreateStringSequence(64);

        // Act
        InlineList<string, InlineBuffer8<string>> list8Full = new(template64.AsSpan(0, 8));
        InlineList<string, InlineBuffer32<string>> list32Partial = new(template64.AsSpan(0, 16));
        InlineList<string, InlineBuffer32<string>> list32Full = new(template64.AsSpan(0, 32));
        InlineList<string, InlineBuffer64<string>> list64Empty = new(default);
        InlineList<string, InlineBuffer64<string>> list64Partial = new(template64.AsSpan(0, 20));
        InlineList<string, InlineBuffer64<string>> list64Full = new(template64);

        // Assert
        Assert.True(list8Full.IsFull);
        Assert.Equal(template64.AsSpan(0, 8), list8Full.AsReadOnlySpan());
        Assert.Equal(template64.AsSpan(0, 16), list32Partial.AsReadOnlySpan());
        Assert.True(list32Full.IsFull);
        Assert.Equal(template64.AsSpan(0, 32), list32Full.AsReadOnlySpan());
        Assert.True(list64Empty.IsEmpty);
        Assert.Equal(template64.AsSpan(0, 20), list64Partial.AsReadOnlySpan());
        Assert.True(list64Full.IsFull);
        Assert.Equal(template64.AsSpan(), list64Full.AsReadOnlySpan());
    }

    [Fact]
    public void Constructor_ReferenceTypesExceedingCapacities_ThrowsArgumentException()
    {
        // Arrange
        var over64 = new string[65];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer8<string>>(over64.AsSpan(0, 9)));
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer32<string>>(over64.AsSpan(0, 33)));
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer64<string>>(over64));
    }

    [Fact]
    public void Constructor_ReinitializingReferenceTypeLists_ClearsStaleTailReferencesForGc()
    {
        // Arrange
        InlineList<object, InlineBuffer8<object>> buf8 = default;
        InlineList<object, InlineBuffer32<object>> buf32 = default;
        InlineList<object, InlineBuffer64<object>> buf64 = default;
        InlineList<object, InlineBuffer64<object>> buf64Full = default;

        // Act
        var weakRefs = PopulateAndReinitializeInIsolatedFrame(ref buf8, ref buf32, ref buf64, ref buf64Full);
        ForceGarbageCollection();

        // Assert
        Assert.Equal(2, buf8.Count);
        Assert.Equal(3, buf32.Count);
        Assert.Equal(4, buf64.Count);
        Assert.Equal(64, buf64Full.Count);
        Assert.All(weakRefs, static wr => Assert.False(wr.IsAlive));
    }

    [Fact]
    public void IndexersAndGetMutRef_ValidIndicesAndRanges_ReadAndMutateActiveElements()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30, 40]);

        // Act
        list.GetMutRef(1) = 25;

        // Assert
        Assert.Equal(10, list[0]);
        Assert.Equal(25, list[1]);
        Assert.Equal(40, list[^1]);
        Assert.Equal([25, 30], list[1..3]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void IndexerAndGetMutRef_OutOfRangeIndex_ThrowIndexOutOfRangeException(int invalidIndex)
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy[invalidIndex];
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy.GetMutRef(invalidIndex);
        });
    }

    [Fact]
    public void IndexAndRangeIndexers_OutOfBounds_ThrowExpectedExceptions()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy[^0];
        });
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy[1..4];
        });
    }

    [Fact]
    public void AppendAndTryAppend_SingleAndSpanOverloads_FillListUpToCapacity()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 25, 30]);

        // Act
        list.Append() = 40;
        list.Append(50);
        var singleAdded = list.TryAppend(60);
        var overflowSpanRejected = list.TryAppend([70, 80, 90]);
        var exactSpanAdded = list.TryAppend([70, 80]);
        var fullSingleRejected = list.TryAppend(90);
        var emptySpanAddedWhenFull = list.TryAppend(ReadOnlySpan<int>.Empty);
        list.Append(ReadOnlySpan<int>.Empty);

        // Assert
        Assert.True(singleAdded);
        Assert.False(overflowSpanRejected);
        Assert.True(exactSpanAdded);
        Assert.True(list.IsFull);
        Assert.Equal(0, list.RemainingCapacity);
        Assert.False(fullSingleRejected);
        Assert.True(emptySpanAddedWhenFull);
        Assert.Equal([10, 25, 30, 40, 50, 60, 70, 80], list.AsReadOnlySpan());
        Assert.Equal("InlineList<Int32>[8/8]", list.ToString());
    }

    [Fact]
    public void Append_WhenFullOrInsufficientRemainingCapacity_ThrowsInvalidOperationException()
    {
        // Arrange
        InlineList<int, InlineBuffer4<int>> full = new([1, 2, 3, 4]);
        InlineList<int, InlineBuffer4<int>> partial = new([1, 2, 3]);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = full;
            _ = copy.Append();
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = full;
            copy.Append(5);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = partial;
            copy.Append([4, 5]);
        });
    }

    [Fact]
    public void AppendUninitialized_ValidAndZeroCounts_ReservesMutableSlice()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 25, 30, 40]);

        // Act
        var zero = list.AppendUninitialized(0);
        var reserved = list.AppendUninitialized(2);
        reserved[0] = 500;
        reserved[1] = 600;

        // Assert
        Assert.True(zero.IsEmpty);
        Assert.Equal([10, 25, 30, 40, 500, 600], list.AsReadOnlySpan());
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void AppendUninitialized_NegativeOrExceedingRemainingCapacity_ThrowsInvalidOperationException(int invalidCount)
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([1, 2, 3, 4, 5, 6]);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = list;
            _ = copy.AppendUninitialized(invalidCount);
        });
    }

    [Fact]
    public void Insert_SingleItemAtStartMiddleEndAndSelfAliased_ShiftsElementsRight()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30, 40]);

        // Act
        list.Insert(0, 5);
        list.Insert(list.Count, 50);
        list.Insert(2, in list[4]);

        // Assert
        Assert.Equal([5, 10, 40, 20, 30, 40, 50], list.AsReadOnlySpan());
    }

    [Fact]
    public void Insert_InvalidIndexOrFullCapacity_ThrowsExpectedExceptions()
    {
        // Arrange
        InlineList<int, InlineBuffer4<int>> full = new([1, 2, 3, 4]);
        InlineList<int, InlineBuffer4<int>> partial = new([1, 2]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = partial;
            copy.Insert(3, 99);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = full;
            copy.Insert(0, 99);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = partial;
            copy.Insert(-1, [99]);
        });
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = partial;
            copy.Insert(1, [7, 8, 9]);
        });
    }

    [Fact]
    public void Insert_NonOverlappingAndEmptySpans_InsertsAtRequestedPosition()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 40]);

        // Act
        list.Insert(1, ReadOnlySpan<int>.Empty);
        list.Insert(1, [20, 30]);
        list.Insert(4, [50]);

        // Assert
        Assert.Equal([10, 20, 30, 40, 50], list.AsReadOnlySpan());
    }

    [Fact]
    public void Insert_SelfOverlappingActiveAndUnusedTailSpans_PreservesAllElements()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> beforeIdx = new([1, 2, 3, 4]);
        InlineList<int, InlineBuffer8<int>> afterIdx = new([1, 2, 3, 4]);
        InlineList<int, InlineBuffer8<int>> straddleIdx = new([10, 20, 30, 40]);
        InlineList<int, InlineBuffer8<int>> tailOverlap = new([10, 20, 30, 40, 99, 88]);
        tailOverlap.Pop(2);

        // Act
        beforeIdx.Insert(3, beforeIdx.AsReadOnlySpan(0, 2));
        afterIdx.Insert(1, afterIdx.AsReadOnlySpan(1, 2));
        straddleIdx.Insert(2, straddleIdx.AsReadOnlySpan(1, 2));
        var fullBackingSpan = MemoryMarshal.CreateReadOnlySpan(in tailOverlap[0], 6);
        tailOverlap.Insert(1, fullBackingSpan.Slice(4, 2));

        // Assert
        Assert.Equal([1, 2, 3, 1, 2, 4], beforeIdx.AsReadOnlySpan());
        Assert.Equal([1, 2, 3, 2, 3, 4], afterIdx.AsReadOnlySpan());
        Assert.Equal([10, 20, 20, 30, 30, 40], straddleIdx.AsReadOnlySpan());
        Assert.Equal([10, 99, 88, 20, 30, 40], tailOverlap.AsReadOnlySpan());
    }

    [Fact]
    public void Insert_CombinatorialOverlappingSlicesWithinBackingBuffer_MatchesReferenceList()
    {
        // Arrange
        var expected = new List<int>(8);

        // Act & Assert
        for (var count = 0; count <= 8; count++)
        {
            for (var index = 0; index <= count; index++)
            {
                for (var len = 0; len <= 8 - count; len++)
                {
                    for (var start = 0; start + len <= 8; start++)
                    {
                        expected.Clear();
                        for (var i = 0; i < count; i++)
                        {
                            expected.Add(RawTemplate[i]);
                        }

                        expected.InsertRange(index, RawTemplate.AsSpan(start, len));

                        InlineList<int, InlineBuffer8<int>> list = new(RawTemplate);
                        list.Pop(8 - count);
                        var backing = MemoryMarshal.CreateReadOnlySpan(
                            ref Unsafe.Add(ref Unsafe.As<InlineList<int, InlineBuffer8<int>>, int>(ref list), 1),
                            8);
                        list.Insert(index, backing.Slice(start, len));

                        Assert.Equal(CollectionsMarshal.AsSpan(expected), list.AsReadOnlySpan());
                    }
                }
            }
        }
    }

    [Fact]
    public void PeekPeekMutAndTryPeek_ValidAndInvalidOffsets_AccessFromEndOrReject()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> empty = default;
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30]);

        // Act
        var emptyPeek = empty.TryPeek(out _);
        list.PeekMut(1) = 22;
        var hasTop = list.TryPeek(out var top);
        var hasBottom = list.TryPeek(2, out var bottom);
        var pastEnd = list.TryPeek(3, out _);
        var negative = list.TryPeek(-1, out _);

        // Assert
        Assert.False(emptyPeek);
        Assert.True(hasTop);
        Assert.Equal(30, top);
        Assert.Equal(30, list.Peek());
        Assert.Equal(22, list.Peek(1));
        Assert.True(hasBottom);
        Assert.Equal(10, bottom);
        Assert.False(pastEnd);
        Assert.False(negative);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void PeekAndPeekMut_OutOfRangeOffset_ThrowIndexOutOfRangeException(int invalidOffset)
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> empty = default;
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = empty;
            _ = copy.Peek();
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = empty;
            _ = copy.PeekMut();
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy.Peek(invalidOffset);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy.PeekMut(invalidOffset);
        });
    }

    [Fact]
    public void PopTryPopAndPopCount_ValueAndReferenceTypes_RemoveTrailingElements()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> intList = new([10, 20, 30, 40, 50]);
        InlineList<string, InlineBuffer4<string>> strList = new(["s0", "s1", "s2"]);

        // Act
        var poppedInt = intList.Pop();
        var tryPoppedIntOk = intList.TryPop(out var tryPoppedInt);
        intList.Pop(2);
        var tryPoppedStrOk = strList.TryPop(out var poppedStr);
        strList.Clear();
        var emptyStrPopOk = strList.TryPop(out var emptyStr);

        // Assert
        Assert.Equal(50, poppedInt);
        Assert.True(tryPoppedIntOk);
        Assert.Equal(40, tryPoppedInt);
        Assert.Equal([10], intList.AsReadOnlySpan());
        Assert.True(tryPoppedStrOk);
        Assert.Equal("s2", poppedStr);
        Assert.False(emptyStrPopOk);
        Assert.Null(emptyStr);
    }

    [Fact]
    public void Pop_EmptyListOrExcessiveCount_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        InlineList<int, InlineBuffer4<int>> empty = default;
        InlineList<int, InlineBuffer4<int>> single = new([1]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = empty;
            _ = copy.Pop();
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = single;
            copy.Pop(2);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = single;
            copy.Pop(-1);
        });
    }

    [Fact]
    public void RemoveAtRemoveRangeRemoveSwapAndClear_UpdateOrderAndCountCorrectly()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 35, 99, 99, 60]);
        InlineList<string, InlineBuffer4<string>> strList = new(["a", "b"]);

        // Act
        var swappedMiddle = list.RemoveSwap(1);
        var swappedLast = list.RemoveSwap(list.Count - 1);
        list.RemoveRange(1, 0);
        list.RemoveRange(1, 2);
        list.RemoveAt(1);
        var afterRemovals = list.ToArray();
        list.Clear();
        var swappedStrLast = strList.RemoveSwap(strList.Count - 1);

        // Assert
        Assert.Equal(20, swappedMiddle);
        Assert.Equal(99, swappedLast);
        Assert.Equal((ReadOnlySpan<int>)[10], afterRemovals);
        Assert.True(list.IsEmpty);
        Assert.Equal("b", swappedStrLast);
    }

    [Fact]
    public void RemoveAtRemoveRangeAndRemoveSwap_OutOfBounds_ThrowIndexOutOfRangeException()
    {
        // Arrange
        InlineList<int, InlineBuffer4<int>> list = new([10, 20]);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            copy.RemoveAt(2);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            copy.RemoveRange(1, 2);
        });
        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var copy = list;
            _ = copy.RemoveSwap(-1);
        });
    }

    [Fact]
    public void Removals_ReferenceTypes_ClearUnusedSlotsForGarbageCollection()
    {
        // Arrange
        InlineList<object, InlineBuffer8<object>> list = default;

        // Act
        var refs = PopulateAndRemoveInIsolatedFrame(ref list);
        ForceGarbageCollection();

        // Assert
        Assert.True(list.IsEmpty);
        Assert.False(refs.Pop.IsAlive);
        Assert.False(refs.PopMany.IsAlive);
        Assert.False(refs.RemoveRange.IsAlive);
        Assert.False(refs.RemoveAt.IsAlive);
        Assert.False(refs.RemoveSwap.IsAlive);
        Assert.False(refs.Clear.IsAlive);
    }

    [Fact]
    public void AsSpanAsReadOnlySpanCopyToAndEnumerator_OperateOnActiveSlice()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30, 40, 50, 60]);
        Span<int> destination = stackalloc int[6];
        var sum = 0;

        // Act
        list.AsSpan(2)[0] = 35;
        list.AsSpan(3, 2).Fill(99);
        var shortCopy = list.TryCopyTo(destination[..2]);
        var fullCopy = list.TryCopyTo(destination);
        Span<int> copyToDest = stackalloc int[6];
        list.CopyTo(copyToDest);
        foreach (ref readonly var item in list)
        {
            sum += item;
        }

        // Assert
        Assert.False(shortCopy);
        Assert.True(fullCopy);
        Assert.Equal([35, 99, 99, 60], list.AsReadOnlySpan(2));
        Assert.Equal([20, 35], list.AsReadOnlySpan(1, 2));
        Assert.Equal([10, 20, 35, 99, 99, 60], destination);
        Assert.Equal([10, 20, 35, 99, 99, 60], copyToDest);
        Assert.Equal(10 + 20 + 35 + 99 + 99 + 60, sum);
    }

    [Fact]
    public void GetPinnableReference_EmptyAndPopulatedLists_PinsNullOrFirstElementWithoutDefensiveCopy()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> empty = default;
        InlineList<int, InlineBuffer8<int>> list = new([42, 84, 126]);
        var listBaseAddr = (nint)(&list);
        var expectedFirstAddr = (nint)Unsafe.AsPointer(ref list.GetMutRef(0));

        // Act & Assert
        fixed (int* pEmpty = empty)
        {
            Assert.True(pEmpty == null);
        }

        Assert.Equal(3, *(int*)listBaseAddr);
        Assert.Equal(listBaseAddr + sizeof(int), expectedFirstAddr);
        PinReadOnlyRef(in list, expectedFirstAddr);
    }

    [Fact]
    public void AsViewAndIInlineListInterface_MutateThroughViewAndExposeGenericMembers()
    {
        // Arrange
        InlineList<int, InlineBuffer8<int>> list = new([1]);

        // Act
        var view = list.AsView();
        view.Append([100, 200, 300, 400]);
        view.RemoveAt(2);
        view.Insert(2, 150);
        _ = view.RemoveSwap(0);

        // Assert
        Assert.Equal(4, list.Count);
        Assert.Equal([400, 100, 150, 300], list.AsReadOnlySpan());
        VerifyIInlineListGeneric(ref list, expectedCapacity: 8, expectedCount: 4);
    }

    [Fact]
    public void CorruptedCount_ExceedingBufferCapacity_FailsSafelyWithoutOutOfBoundsAccess()
    {
        // Arrange
        InlineList<int, InlineBuffer4<int>> list = default;
        Unsafe.As<InlineList<int, InlineBuffer4<int>>, int>(ref list) = 99;

        // Act
        var peeked = list.TryPeek(0, out var item);

        // Assert
        Assert.False(peeked);
        Assert.Equal(0, item);
        Assert.Throws<InvalidOperationException>(() =>
        {
            var copy = list;
            _ = copy.AsReadOnlySpan();
        });
    }

    [Fact]
    public void Utf8AndUtf16ListExtensions_ConcreteAndGenericReceivers_ProjectAndMutateActiveViews()
    {
        // Arrange
        var utf8List = InlineList<byte, InlineBuffer16<byte>>.FromSpan("sharp_ffi"u8);
        var utf16List = InlineList<char, InlineBuffer16<char>>.FromSpan("wide_list");

        // Act
        utf8List.AsUtf8View()[0] = (byte)'S';
        utf16List.AsUtf16View()[0] = 'W';

        // Assert
        Assert.Equal("Sharp_ffi", ReadConcreteListUtf8(in utf8List));
        Assert.Equal("Sharp_ffi", ReadGenericListUtf8(ref utf8List));
        Assert.Equal("Wide_list", ReadConcreteListUtf16(in utf16List));
        Assert.Equal("Wide_list", ReadGenericListUtf16(ref utf16List));
    }
}
