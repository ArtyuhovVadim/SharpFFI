using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests;

public static unsafe class InlineListTests
{
    [StructLayout(LayoutKind.Sequential)]
    private struct NativeBatch
    {
        public uint Count;
        public InlineBuffer8<int> Items;
    }

    [Fact]
    public static void BuiltInInlineBuffers_HaveExpectedLengthsAndCapacities()
    {
        InlineBuffer2<int>.Length.ShouldBe(2);
        InlineBuffer4<int>.Length.ShouldBe(4);
        InlineBuffer8<int>.Length.ShouldBe(8);
        InlineBuffer16<int>.Length.ShouldBe(16);
        InlineBuffer32<int>.Length.ShouldBe(32);
        InlineBuffer64<int>.Length.ShouldBe(64);
        InlineBuffer128<int>.Length.ShouldBe(128);
        InlineBuffer256<int>.Length.ShouldBe(256);

        Unsafe.SizeOf<InlineBuffer16<int>>().ShouldBe(16 * sizeof(int));
    }

    [Fact]
    public static void InlineList_BasicOperations_AndSlicing_Work()
    {
        InlineList<int, InlineBuffer8<int>> empty = default;
        empty.IsEmpty.ShouldBeTrue();
        empty.IsFull.ShouldBeFalse();
        empty.Count.ShouldBe(0);
        InlineList<int, InlineBuffer8<int>>.Capacity.ShouldBe(8);
        empty.RemainingCapacity.ShouldBe(8);
        empty.TryPeek(out _).ShouldBeFalse();
        empty.TryPeek(0, out _).ShouldBeFalse();
        Should.Throw<IndexOutOfRangeException>(() => { var l = empty; _ = l.Peek(); });
        Should.Throw<IndexOutOfRangeException>(() => { var l = empty; _ = l.PeekMut(); });

        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30]);
        list.Count.ShouldBe(3);
        list.RemainingCapacity.ShouldBe(5);
        list[0].ShouldBe(10);
        list[^1].ShouldBe(30);
        list.Peek().ShouldBe(30);
        list.Peek(1).ShouldBe(20);
        list.Peek(2).ShouldBe(10);
        list.TryPeek(out var top).ShouldBeTrue();
        top.ShouldBe(30);
        list.TryPeek(2, out var bottom).ShouldBeTrue();
        bottom.ShouldBe(10);
        list.TryPeek(3, out _).ShouldBeFalse();
        list.TryPeek(-1, out _).ShouldBeFalse();
        Should.Throw<IndexOutOfRangeException>(() => { var l = list; _ = l.Peek(3); });
        Should.Throw<IndexOutOfRangeException>(() => { var l = list; _ = l.Peek(-1); });
        list.PeekMut(1) = 22;
        list[1].ShouldBe(22);
        list.PeekMut(1) = 20;
        list[1..3].ToArray().ShouldBe([20, 30]);

        list.GetMutRef(1) = 25;
        list[1].ShouldBe(25);

        list.Append() = 40;
        list.Append(50);
        list.TryAppend(60).ShouldBeTrue();
        list.TryAppend([70, 80, 90]).ShouldBeFalse();
        list.TryAppend([70, 80]).ShouldBeTrue();
        list.IsFull.ShouldBeTrue();
        list.RemainingCapacity.ShouldBe(0);
        list.TryAppend(90).ShouldBeFalse();
        list.TryAppend(ReadOnlySpan<int>.Empty).ShouldBeTrue();

        list.AsReadOnlySpan().ToArray().ShouldBe([10, 25, 30, 40, 50, 60, 70, 80]);
        list.ToString().ShouldBe("InlineList<Int32>[8/8]");

        list.Pop().ShouldBe(80);
        list.TryPop(out var popped).ShouldBeTrue();
        popped.ShouldBe(70);
        list.Pop(2);
        list.AsReadOnlySpan().ToArray().ShouldBe([10, 25, 30, 40]);

        var sum = 0;
        foreach (ref readonly var item in list)
            sum += item;
        sum.ShouldBe(105);

        Span<int> copyDest = stackalloc int[4];
        list.TryCopyTo(copyDest[..2]).ShouldBeFalse();
        list.CopyTo(copyDest);
        copyDest.ToArray().ShouldBe([10, 25, 30, 40]);
    }

    [Fact]
    public static void InlineList_And_View_SelfAliasingAndOverlappingInserts_WorkInAllPositions()
    {
        // 1. Single-item self-aliasing Insert (inserting element located after insertion index)
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30, 40]);
        list.Insert(1, in list[3]);
        list.AsReadOnlySpan().ToArray().ShouldBe([10, 40, 20, 30, 40]);

        // 2. Overlapping span Insert: source completely before index (offset + len <= index)
        list = new([1, 2, 3, 4]);
        list.Insert(3, list.Slice(0, 2));
        list.AsReadOnlySpan().ToArray().ShouldBe([1, 2, 3, 1, 2, 4]);

        // 3. Overlapping span Insert: source completely at/after index (offset >= index)
        list = new([1, 2, 3, 4]);
        list.Insert(1, list.Slice(1, 2));
        list.AsReadOnlySpan().ToArray().ShouldBe([1, 2, 3, 2, 3, 4]);

        // 4. Overlapping span Insert: source straddles index (offset < index < offset + len)
        list = new([10, 20, 30, 40]);
        list.Insert(2, list.Slice(1, 2));
        list.AsReadOnlySpan().ToArray().ShouldBe([10, 20, 20, 30, 30, 40]);

        // 5. Tail overlap directly on InlineList (previously bugged: items sits in [Count .. Count + len))
        list = new([10, 20, 30, 40, 99, 88]);
        list.Pop(2); // Count is now 4, [99, 88] remains in unused slots [4..6)
        var fullBufferSpan = MemoryMarshal.CreateReadOnlySpan(in list[0], 6);
        list.Insert(1, fullBufferSpan.Slice(4, 2));
        list.AsReadOnlySpan().ToArray().ShouldBe([10, 99, 88, 20, 30, 40]);

        // 6. Exhaustive combinatorial verification across all (count, index, rawStart, itemLen)
        // for InlineList<int>, InlineListView<int>, and GC reference types InlineListView<string>
        int[] rawTemplate = [100, 101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111];
        string[] strTemplate = ["s0", "s1", "s2", "s3", "s4", "s5", "s6", "s7", "s8", "s9", "s10", "s11"];

        // Backing view occupies raw[2..10] (capacity = 8), so rawStart in 0..12 tests:
        // external-left overlap (offset < 0), active-slice overlap, straddling index, straddling count,
        // pure unused-tail overlap, and external-right overlap (offset > moveCount)!
        for (var count = 0; count <= 8; count++)
        {
            for (var index = 0; index <= count; index++)
            {
                for (var len = 0; len <= 8 - count; len++)
                {
                    for (var rawStart = 0; rawStart + len <= 12; rawStart++)
                    {
                        var expected = new List<int>(8);
                        for (var i = 0; i < count; i++)
                            expected.Add(rawTemplate[2 + i]);
                        var insertedValues = rawTemplate.AsSpan(rawStart, len).ToArray();
                        expected.InsertRange(index, insertedValues);

                        var raw = (int[])rawTemplate.Clone();
                        var viewCount = count;
                        var view = InlineListView.Create(raw.AsSpan(2, 8), ref viewCount);
                        view.Insert(index, raw.AsSpan(rawStart, len));

                        viewCount.ShouldBe(count + len);
                        view.AsReadOnlySpan().ToArray().ShouldBe(expected.ToArray());
                        // Elements outside [2 .. 2 + count + len) must remain untouched
                        raw[..2].ShouldBe(rawTemplate[..2]);
                        raw[(2 + count + len)..].ShouldBe(rawTemplate[(2 + count + len)..]);

                        // Same check for GC reference type (string)
                        var strRaw = (string[])strTemplate.Clone();
                        var strCount = count;
                        var strView = InlineListView.Create(strRaw.AsSpan(2, 8), ref strCount);
                        var expectedStr = new List<string>(8);
                        for (var i = 0; i < count; i++)
                            expectedStr.Add(strTemplate[2 + i]);
                        expectedStr.InsertRange(index, strTemplate.AsSpan(rawStart, len).ToArray());

                        strView.Insert(index, strRaw.AsSpan(rawStart, len));
                        strView.AsReadOnlySpan().ToArray().ShouldBe(expectedStr.ToArray());

                        // Same check on InlineList<int, InlineBuffer8<int>> when slice lies inside [0..8)
                        if (rawStart >= 2 && rawStart + len <= 10)
                        {
                            InlineList<int, InlineBuffer8<int>> il = new(rawTemplate.AsSpan(2, 8));
                            il.Pop(8 - count);
                            var ilBacking = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref Unsafe.As<InlineList<int, InlineBuffer8<int>>, int>(ref il), 1), 8);
                            il.Insert(index, ilBacking.Slice(rawStart - 2, len));
                            il.AsReadOnlySpan().ToArray().ShouldBe(expected.ToArray());
                        }
                    }
                }
            }
        }
    }

    [Fact]
    public static void InlineListView_WritesThroughToInlineList_Stackalloc_AndNativeStruct()
    {
        static void Populate(InlineListView<int> target)
        {
            target.Append(100);
            target.Append([200, 300, 400]);
            target.RemoveAt(target.Count - 3); // removes 200 -> [..., 100, 300, 400]
            target.Insert(target.Count - 2, 150); // -> [..., 100, 150, 300, 400]
            _ = target.RemoveSwap(0); // moves 400 into index 0
        }

        // 1. Over InlineList (erases TBuffer)
        InlineList<int, InlineBuffer8<int>> inlineList = new([1]);
        Populate(inlineList.AsView());
        inlineList.Count.ShouldBe(4);
        inlineList.AsReadOnlySpan().ToArray().ShouldBe([400, 100, 150, 300]);

        // 2. Over stackalloc + local count
        var stackCount = 0;
        Span<int> stackBuf = stackalloc int[8];
        var stackView = InlineListView.Create(stackBuf, ref stackCount);
        stackView.TryPeek(out _).ShouldBeFalse();
        Populate(stackView);
        stackView.TryAppend([1, 2, 3, 4, 5, 6]).ShouldBeFalse();
        stackView.TryAppend([500, 600]).ShouldBeTrue();
        stackCount.ShouldBe(5);
        stackView.Peek().ShouldBe(600);
        stackView.Peek(1).ShouldBe(500);
        stackView.Peek(4).ShouldBe(400);
        stackView.TryPeek(out var viewTop).ShouldBeTrue();
        viewTop.ShouldBe(600);
        stackView.TryPeek(4, out var viewBottom).ShouldBeTrue();
        viewBottom.ShouldBe(400);
        stackView.TryPeek(5, out _).ShouldBeFalse();
        stackView.TryPeek(-1, out _).ShouldBeFalse();
        stackView.PeekMut(0) = 601;
        stackView.Peek().ShouldBe(601);
        stackView.PeekMut(0) = 600;
        stackView.AsReadOnlySpan().ToArray().ShouldBe([400, 150, 300, 500, 600]);

        // 3. Over C-style struct with uint32_t count (both safe ref uint and unsafe pointers)
        var batch = new NativeBatch { Count = 2 };
        batch.Items[0] = 7;
        batch.Items[1] = 8;

        var uintView = InlineListView.Create((Span<int>)batch.Items, ref batch.Count);
        uintView.Count.ShouldBe(2);
        uintView.Append(9);
        batch.Count.ShouldBe(3u);

        var pBatch = &batch;
        var ptrView = InlineListView.FromPointers(&pBatch->Items[0], 8, &pBatch->Count);
        ptrView.RemoveRange(0, 2);
        batch.Count.ShouldBe(1u);
        ptrView[0].ShouldBe(9);
    }

    [Fact]
    public static void ReferenceTypes_ClearRemovedSlots_ForGarbageCollection()
    {
        InlineList<object, InlineBuffer8<object>> list = default;
        var (wrRemoveAt, wrRemoveSwap, wrClear, wrPop) = PopulateAndRemoveInIsolatedFrame(ref list);

        ForceGc();

        list.IsEmpty.ShouldBeTrue();
        wrPop.IsAlive.ShouldBeFalse();
        wrRemoveAt.IsAlive.ShouldBeFalse();
        wrRemoveSwap.IsAlive.ShouldBeFalse();
        wrClear.IsAlive.ShouldBeFalse();

        [MethodImpl(MethodImplOptions.NoInlining)]
        static (WeakReference, WeakReference, WeakReference, WeakReference) PopulateAndRemoveInIsolatedFrame(ref InlineList<object, InlineBuffer8<object>> target)
        {
            var o0 = new object();
            var o1 = new object();
            var o2 = new object();
            var o3 = new object();

            target.Append(o0);
            target.Append(o1);
            target.Append(o2);
            target.Append(o3);

            _ = target.Pop();        // removes o3
            target.RemoveAt(0);      // removes o0 -> [o1, o2]
            _ = target.RemoveSwap(0);// removes o1 -> [o2]
            target.Clear();          // removes o2 -> []

            return (new WeakReference(o0), new WeakReference(o1), new WeakReference(o2), new WeakReference(o3));
        }

        static void ForceGc()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
        }
    }

    [Fact]
    public static void DefaultView_Validation_AndBoundsChecks_BehaveSafely()
    {
        InlineListView<int> defaultView = default;
        defaultView.IsDefault.ShouldBeTrue();
        defaultView.Capacity.ShouldBe(0);
        defaultView.ToString().ShouldBe("InlineListView<Int32>[default]");

        var arr = new int[4];
        var badCount = 5;
        Should.Throw<ArgumentOutOfRangeException>(() => _ = InlineListView.Create(arr, ref badCount));

        var negCount = -1;
        Should.Throw<ArgumentOutOfRangeException>(() => _ = InlineListView.Create(arr, ref negCount));

        // External mutation of count beyond capacity must be caught safely without out-of-bounds memory access
        var count = 2;
        arr[0] = 11;
        arr[1] = 22;
        count = 99;
        Should.Throw<ArgumentOutOfRangeException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            _ = v[0];
        });

        count = 2;
        Should.Throw<ArgumentOutOfRangeException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            count = 99;
            _ = v[50];
        });

        count = 2;
        Should.Throw<InvalidOperationException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            _ = v.AppendUninitialized(-1);
        });

        count = 4;
        Should.Throw<InvalidOperationException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            v.Append(1);
        });

        count = 0;
        Should.Throw<IndexOutOfRangeException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            _ = v.Pop();
        });
    }

    [Fact]
    public static void Pinning_ViaFixedStatement_WorksWithoutDefensiveCopy()
    {
        InlineList<int, InlineBuffer8<int>> empty = default;
        fixed (int* pEmpty = empty)
        fixed (int* pEmptyView = empty.AsView())
        {
            (pEmpty is null).ShouldBeTrue();
            (pEmptyView is null).ShouldBeTrue();
        }

        InlineList<int, InlineBuffer8<int>> list = new([42, 84, 126]);
        var listBaseAddr = (nint)(&list);
        (*(int*)listBaseAddr).ShouldBe(3);

        var expectedFirstAddr = (nint)Unsafe.AsPointer(ref list.GetMutRef(0));
        expectedFirstAddr.ShouldBe(listBaseAddr + sizeof(int));

        PinReadOnlyRef(in list, expectedFirstAddr);

        var view = list.AsView();
        fixed (int* pView = view)
        {
            ((nint)pView).ShouldBe(expectedFirstAddr);
            pView[1] = 99;
        }

        list[1].ShouldBe(99);

        static void PinReadOnlyRef(in InlineList<int, InlineBuffer8<int>> readOnlyList, nint expectedAddr)
        {
            fixed (int* pList = readOnlyList)
            {
                ((nint)pList).ShouldBe(expectedAddr);
                pList[0].ShouldBe(42);
                pList[2].ShouldBe(126);
            }
        }
    }
}
