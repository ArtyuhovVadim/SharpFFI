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
        Assert.Equal(2, InlineBuffer2<int>.Length);
        Assert.Equal(4, InlineBuffer4<int>.Length);
        Assert.Equal(8, InlineBuffer8<int>.Length);
        Assert.Equal(16, InlineBuffer16<int>.Length);
        Assert.Equal(32, InlineBuffer32<int>.Length);
        Assert.Equal(64, InlineBuffer64<int>.Length);
        Assert.Equal(128, InlineBuffer128<int>.Length);
        Assert.Equal(256, InlineBuffer256<int>.Length);

        Assert.Equal(16 * sizeof(int), Unsafe.SizeOf<InlineBuffer16<int>>());
    }

    [Fact]
    public static void InlineList_BasicOperations_AndSlicing_Work()
    {
        InlineList<int, InlineBuffer8<int>> empty = default;
        Assert.True(empty.IsEmpty);
        Assert.False(empty.IsFull);
        Assert.Equal(0, empty.Count);
        Assert.Equal(8, InlineList<int, InlineBuffer8<int>>.Capacity);
        Assert.Equal(8, empty.RemainingCapacity);
        Assert.False(empty.TryPeek(out _));
        Assert.False(empty.TryPeek(0, out _));
        Assert.Throws<IndexOutOfRangeException>(() => { var l = empty; _ = l.Peek(); });
        Assert.Throws<IndexOutOfRangeException>(() => { var l = empty; _ = l.PeekMut(); });

        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30]);
        Assert.Equal(3, list.Count);
        Assert.Equal(5, list.RemainingCapacity);
        Assert.Equal(10, list[0]);
        Assert.Equal(30, list[^1]);
        Assert.Equal(30, list.Peek());
        Assert.Equal(20, list.Peek(1));
        Assert.Equal(10, list.Peek(2));
        Assert.True(list.TryPeek(out var top));
        Assert.Equal(30, top);
        Assert.True(list.TryPeek(2, out var bottom));
        Assert.Equal(10, bottom);
        Assert.False(list.TryPeek(3, out _));
        Assert.False(list.TryPeek(-1, out _));
        Assert.Throws<IndexOutOfRangeException>(() => { var l = list; _ = l.Peek(3); });
        Assert.Throws<IndexOutOfRangeException>(() => { var l = list; _ = l.Peek(-1); });
        list.PeekMut(1) = 22;
        Assert.Equal(22, list[1]);
        list.PeekMut(1) = 20;
        Assert.Equal([20, 30], list[1..3].ToArray());
        Assert.Equal([20, 30], list.AsReadOnlySpan(1).ToArray());
        Assert.Equal([20, 30], list.AsReadOnlySpan(1, 2).ToArray());
        Assert.Equal(30, list[^1]);

        list.GetMutRef(1) = 25;
        Assert.Equal(25, list[1]);

        list.Append() = 40;
        list.Append(50);
        Assert.True(list.TryAppend(60));
        Assert.False(list.TryAppend([70, 80, 90]));
        Assert.True(list.TryAppend([70, 80]));
        Assert.True(list.IsFull);
        Assert.Equal(0, list.RemainingCapacity);
        Assert.False(list.TryAppend(90));
        Assert.True(list.TryAppend(ReadOnlySpan<int>.Empty));

        Assert.Equal([10, 25, 30, 40, 50, 60, 70, 80], list.AsReadOnlySpan().ToArray());
        Assert.Equal("InlineList<Int32>[8/8]", list.ToString());

        Assert.Equal(80, list.Pop());
        Assert.True(list.TryPop(out var popped));
        Assert.Equal(70, popped);
        list.Pop(2);
        Assert.Equal([10, 25, 30, 40], list.AsReadOnlySpan().ToArray());

        var sum = 0;
        foreach (ref readonly var item in list)
            sum += item;
        Assert.Equal(105, sum);

        Span<int> copyDest = stackalloc int[4];
        Assert.False(list.TryCopyTo(copyDest[..2]));
        list.CopyTo(copyDest);
        Assert.Equal([10, 25, 30, 40], copyDest.ToArray());

        var reserved = list.AppendUninitialized(2);
        reserved[0] = 500;
        reserved[1] = 600;
        Assert.Equal([10, 25, 30, 40, 500, 600], list.AsReadOnlySpan().ToArray());
        Assert.Throws<InvalidOperationException>(() => { var l = list; _ = l.AppendUninitialized(-1); });
        Assert.Throws<InvalidOperationException>(() => { var l = list; _ = l.AppendUninitialized(3); });

        var fromSpan = InlineList<int, InlineBuffer4<int>>.FromSpan([7, 8, 9]);
        Assert.Equal([7, 8, 9], fromSpan.ToArray());
        Assert.Equal("items", Assert.Throws<ArgumentException>(() => _ = InlineList<int, InlineBuffer4<int>>.FromSpan([1, 2, 3, 4, 5])).ParamName);
    }

    [Fact]
    public static void InlineList_And_View_SelfAliasingAndOverlappingInserts_WorkInAllPositions()
    {
        // 1. Single-item self-aliasing Insert (inserting element located after insertion index)
        InlineList<int, InlineBuffer8<int>> list = new([10, 20, 30, 40]);
        list.Insert(1, in list[3]);
        Assert.Equal([10, 40, 20, 30, 40], list.AsReadOnlySpan().ToArray());

        // 2. Overlapping span Insert: source completely before index (offset + len <= index)
        list = new([1, 2, 3, 4]);
        list.Insert(3, list.AsReadOnlySpan(0, 2));
        Assert.Equal([1, 2, 3, 1, 2, 4], list.AsReadOnlySpan().ToArray());

        // 3. Overlapping span Insert: source completely at/after index (offset >= index)
        list = new([1, 2, 3, 4]);
        list.Insert(1, list.AsReadOnlySpan(1, 2));
        Assert.Equal([1, 2, 3, 2, 3, 4], list.AsReadOnlySpan().ToArray());

        // 4. Overlapping span Insert: source straddles index (offset < index < offset + len)
        list = new([10, 20, 30, 40]);
        list.Insert(2, list.AsReadOnlySpan(1, 2));
        Assert.Equal([10, 20, 20, 30, 30, 40], list.AsReadOnlySpan().ToArray());

        // 5. Tail overlap directly on InlineList (previously bugged: items sits in [Count .. Count + len))
        list = new([10, 20, 30, 40, 99, 88]);
        list.Pop(2); // Count is now 4, [99, 88] remains in unused slots [4..6)
        var fullBufferSpan = MemoryMarshal.CreateReadOnlySpan(in list[0], 6);
        list.Insert(1, fullBufferSpan.Slice(4, 2));
        Assert.Equal([10, 99, 88, 20, 30, 40], list.AsReadOnlySpan().ToArray());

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

                        Assert.Equal(count + len, viewCount);
                        Assert.Equal(expected.ToArray(), view.AsReadOnlySpan().ToArray());
                        // Elements outside [2 .. 2 + count + len) must remain untouched
                        Assert.Equal(rawTemplate[..2], raw[..2]);
                        Assert.Equal(rawTemplate[(2 + count + len)..], raw[(2 + count + len)..]);

                        // Same check for GC reference type (string)
                        var strRaw = (string[])strTemplate.Clone();
                        var strCount = count;
                        var strView = InlineListView.Create(strRaw.AsSpan(2, 8), ref strCount);
                        var expectedStr = new List<string>(8);
                        for (var i = 0; i < count; i++)
                            expectedStr.Add(strTemplate[2 + i]);
                        expectedStr.InsertRange(index, strTemplate.AsSpan(rawStart, len).ToArray());

                        strView.Insert(index, strRaw.AsSpan(rawStart, len));
                        Assert.Equal(expectedStr.ToArray(), strView.AsReadOnlySpan().ToArray());

                        // Same check on InlineList<int, InlineBuffer8<int>> when slice lies inside [0..8)
                        if (rawStart >= 2 && rawStart + len <= 10)
                        {
                            InlineList<int, InlineBuffer8<int>> il = new(rawTemplate.AsSpan(2, 8));
                            il.Pop(8 - count);
                            var ilBacking = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.Add(ref Unsafe.As<InlineList<int, InlineBuffer8<int>>, int>(ref il), 1), 8);
                            il.Insert(index, ilBacking.Slice(rawStart - 2, len));
                            Assert.Equal(expected.ToArray(), il.AsReadOnlySpan().ToArray());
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
        Assert.Equal(4, inlineList.Count);
        Assert.Equal([400, 100, 150, 300], inlineList.AsReadOnlySpan().ToArray());

        // 2. Over stackalloc + local count
        var stackCount = 0;
        Span<int> stackBuf = stackalloc int[8];
        var stackView = InlineListView.Create(stackBuf, ref stackCount);
        Assert.False(stackView.TryPeek(out _));
        Populate(stackView);
        Assert.False(stackView.TryAppend([1, 2, 3, 4, 5, 6]));
        Assert.True(stackView.TryAppend([500, 600]));
        Assert.Equal(5, stackCount);
        Assert.Equal(600, stackView.Peek());
        Assert.Equal(500, stackView.Peek(1));
        Assert.Equal(400, stackView.Peek(4));
        Assert.True(stackView.TryPeek(out var viewTop));
        Assert.Equal(600, viewTop);
        Assert.True(stackView.TryPeek(4, out var viewBottom));
        Assert.Equal(400, viewBottom);
        Assert.False(stackView.TryPeek(5, out _));
        Assert.False(stackView.TryPeek(-1, out _));
        stackView.PeekMut(0) = 601;
        Assert.Equal(601, stackView.Peek());
        stackView.PeekMut(0) = 600;
        Assert.Equal([400, 150, 300, 500, 600], stackView.AsReadOnlySpan().ToArray());

        // 3. Over C-style struct with uint32_t count (both safe ref uint and unsafe pointers)
        var batch = new NativeBatch { Count = 2 };
        batch.Items[0] = 7;
        batch.Items[1] = 8;

        var uintView = InlineListView.Create((Span<int>)batch.Items, ref batch.Count);
        Assert.Equal(2, uintView.Count);
        uintView.Append(9);
        Assert.Equal(3u, batch.Count);

        var pBatch = &batch;
        var ptrView = InlineListView.FromPointers<int>(&pBatch->Items[0], 8, &pBatch->Count);
        ptrView.RemoveRange(0, 2);
        Assert.Equal(1u, batch.Count);
        Assert.Equal(9, ptrView[0]);
    }

    [Fact]
    public static void ReferenceTypes_ClearRemovedSlots_ForGarbageCollection()
    {
        InlineList<object, InlineBuffer8<object>> list = default;
        var (wrRemoveAt, wrRemoveSwap, wrClear, wrPop, wrRemoveRange, wrPopMany) = PopulateAndRemoveInIsolatedFrame(ref list);

        ForceGc();

        Assert.True(list.IsEmpty);
        Assert.False(wrPop.IsAlive);
        Assert.False(wrRemoveAt.IsAlive);
        Assert.False(wrRemoveSwap.IsAlive);
        Assert.False(wrClear.IsAlive);
        Assert.False(wrRemoveRange.IsAlive);
        Assert.False(wrPopMany.IsAlive);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static (WeakReference, WeakReference, WeakReference, WeakReference, WeakReference, WeakReference) PopulateAndRemoveInIsolatedFrame(ref InlineList<object, InlineBuffer8<object>> target)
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

            _ = target.Pop();        // removes o6
            target.Pop(1);           // removes o5
            target.RemoveRange(3, 2);// removes o3, o4 -> [o0, o1, o2]
            target.RemoveAt(0);      // removes o0 -> [o1, o2]
            _ = target.RemoveSwap(0);// removes o1 -> [o2]
            target.Clear();          // removes o2 -> []

            return (new WeakReference(o0), new WeakReference(o1), new WeakReference(o2), new WeakReference(o6), new WeakReference(o3), new WeakReference(o5));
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
        Assert.True(defaultView.IsDefault);
        Assert.Equal(0, defaultView.Capacity);
        Assert.Equal("InlineListView<Int32>[default]", defaultView.ToString());

        var arr = new int[4];
        var badCount = 5;
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = InlineListView.Create(arr, ref badCount));

        var negCount = -1;
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = InlineListView.Create(arr, ref negCount));

        // External mutation of count beyond capacity must be caught safely without out-of-bounds memory access
        var count = 2;
        arr[0] = 11;
        arr[1] = 22;
        count = 99;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            _ = v[0];
        });

        count = 2;
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            count = 99;
            _ = v[50];
        });

        count = 2;
        Assert.Throws<InvalidOperationException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            _ = v.AppendUninitialized(-1);
        });

        count = 4;
        Assert.Throws<InvalidOperationException>(() =>
        {
            var v = InlineListView.Create(arr, ref count);
            v.Append(1);
        });

        count = 0;
        Assert.Throws<IndexOutOfRangeException>(() =>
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
            Assert.True(pEmpty is null);
            Assert.True(pEmptyView is null);
        }

        InlineList<int, InlineBuffer8<int>> list = new([42, 84, 126]);
        var listBaseAddr = (nint)(&list);
        Assert.Equal(3, *(int*)listBaseAddr);

        var expectedFirstAddr = (nint)Unsafe.AsPointer(ref list.GetMutRef(0));
        Assert.Equal(listBaseAddr + sizeof(int), expectedFirstAddr);

        PinReadOnlyRef(in list, expectedFirstAddr);

        var view = list.AsView();
        fixed (int* pView = view)
        {
            Assert.Equal(expectedFirstAddr, (nint)pView);
            pView[1] = 99;
        }

        Assert.Equal(99, list[1]);

        static void PinReadOnlyRef(in InlineList<int, InlineBuffer8<int>> readOnlyList, nint expectedAddr)
        {
            fixed (int* pList = readOnlyList)
            {
                Assert.Equal(expectedAddr, (nint)pList);
                Assert.Equal(42, pList[0]);
                Assert.Equal(126, pList[2]);
            }
        }
    }

    [Fact]
    public static void ReferenceTypes_ConstructorFullPartialAndReinit_AcrossSmallAndLargeBuffers_ClearStaleReferences()
    {
        // 1. Partial, full, empty, and overflow construction across buffer capacities (Buffer8, Buffer32, Buffer64)
        var template64 = new string[64];
        for (var i = 0; i < template64.Length; i++)
            template64[i] = $"item_{i}";

        InlineList<string, InlineBuffer8<string>> list8Full = new(template64.AsSpan(0, 8));
        Assert.Equal(8, list8Full.Count);
        Assert.True(list8Full.IsFull);
        Assert.Equal(template64[..8], list8Full.AsReadOnlySpan().ToArray());

        InlineList<string, InlineBuffer32<string>> list32Partial = new(template64.AsSpan(0, 16));
        Assert.Equal(16, list32Partial.Count);
        Assert.Equal(template64[..16], list32Partial.AsReadOnlySpan().ToArray());

        InlineList<string, InlineBuffer32<string>> list32Full = new(template64.AsSpan(0, 32));
        Assert.Equal(32, list32Full.Count);
        Assert.True(list32Full.IsFull);
        Assert.Equal(template64[..32], list32Full.AsReadOnlySpan().ToArray());

        InlineList<string, InlineBuffer64<string>> list64Empty = new(default);
        Assert.True(list64Empty.IsEmpty);

        InlineList<string, InlineBuffer64<string>> list64Partial = new(template64.AsSpan(0, 20));
        Assert.Equal(20, list64Partial.Count);
        Assert.Equal(template64[..20], list64Partial.AsReadOnlySpan().ToArray());

        InlineList<string, InlineBuffer64<string>> list64Full = new(template64);
        Assert.Equal(64, list64Full.Count);
        Assert.True(list64Full.IsFull);
        Assert.Equal(template64, list64Full.AsReadOnlySpan().ToArray());

        var over64 = new string[65];
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer8<string>>(template64.AsSpan(0, 9)));
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer32<string>>(template64.AsSpan(0, 33)));
        Assert.Throws<ArgumentException>(() => _ = new InlineList<string, InlineBuffer64<string>>(over64));

        // 2. Re-initializing existing reference-type lists must clear stale tail references for GC
        InlineList<object, InlineBuffer8<object>> buf8 = default;
        InlineList<object, InlineBuffer32<object>> buf32 = default;
        InlineList<object, InlineBuffer64<object>> buf64 = default;
        InlineList<object, InlineBuffer64<object>> buf64ReusedFull = default;

        var weakRefs = PopulateAndReinitializeInIsolatedFrame(ref buf8, ref buf32, ref buf64, ref buf64ReusedFull);

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        Assert.Equal(2, buf8.Count);
        Assert.Equal(3, buf32.Count);
        Assert.Equal(4, buf64.Count);
        Assert.Equal(64, buf64ReusedFull.Count);

        foreach (var wr in weakRefs)
            Assert.False(wr.IsAlive);

        [MethodImpl(MethodImplOptions.NoInlining)]
        static WeakReference[] PopulateAndReinitializeInIsolatedFrame(
            ref InlineList<object, InlineBuffer8<object>> target8,
            ref InlineList<object, InlineBuffer32<object>> target32,
            ref InlineList<object, InlineBuffer64<object>> target64,
            ref InlineList<object, InlineBuffer64<object>> target64Full)
        {
            var stale = new List<WeakReference>();

            var init8 = CreateObjects(8, stale);
            target8 = new InlineList<object, InlineBuffer8<object>>(init8);
            target8 = new InlineList<object, InlineBuffer8<object>>([new object(), new object()]);

            var init32 = CreateObjects(32, stale);
            target32 = new InlineList<object, InlineBuffer32<object>>(init32);
            target32 = new InlineList<object, InlineBuffer32<object>>([new object(), new object(), new object()]);

            var init64 = CreateObjects(64, stale);
            target64 = new InlineList<object, InlineBuffer64<object>>(init64);
            target64 = new InlineList<object, InlineBuffer64<object>>([new object(), new object(), new object(), new object()]);

            var init64First = CreateObjects(64, stale);
            target64Full = new InlineList<object, InlineBuffer64<object>>(init64First);
            var replacement64 = new object[64];
            for (var i = 0; i < replacement64.Length; i++)
                replacement64[i] = new object();
            target64Full = new InlineList<object, InlineBuffer64<object>>(replacement64);

            return stale.ToArray();
        }

        static object[] CreateObjects(int length, List<WeakReference> tracker)
        {
            var arr = new object[length];
            for (var i = 0; i < length; i++)
            {
                var obj = new object();
                arr[i] = obj;
                tracker.Add(new WeakReference(obj));
            }

            return arr;
        }
    }

    [Fact]
    public static void InlineBufferAndListStringViewExtensions_SupportReadOnlyReceiversLengthSlicesAndNullTermination()
    {
        // 1. InlineBufferUtf8Extensions (including 'in' receivers, generic constraints, length slices, and bounded null-termination)
        InlineBuffer16<byte> buf8 = default;
        "hello\0GARBAGE!!!"u8.CopyTo(buf8.AsSpan());
        buf8.AsUtf8View(5)[0] = (byte)'H';

        Assert.Equal("Hello", ReadNullTerminatedConcreteUtf8(in buf8));
        Assert.Equal("Hello", ReadNullTerminatedGenericUtf8(ref buf8));
        Assert.Equal(16, ReadFullConcreteUtf8Length(in buf8));
        Assert.Equal(16, ReadFullGenericUtf8Length(ref buf8));
        Assert.Equal("Hell", ReadSlicedUtf8(in buf8, 4));
        Assert.Equal("Hell", ReadSlicedGenericUtf8(ref buf8, 4));
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf8; _ = b.AsUtf8View(-1); }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf8; _ = b.AsUtf8View(17); }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadSlicedUtf8(in buf8, -1)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadSlicedUtf8(in buf8, 17)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf8; _ = ReadSlicedGenericUtf8(ref b, 17); }).ParamName);

        // Full buffer WITHOUT null terminator must stop safely at buffer capacity (8)
        var fullNoNull8 = InlineBuffer8<byte>.FromSpan("01234567"u8);
        Assert.Equal("01234567", ReadNullTerminatedGenericUtf8(ref fullNoNull8));

        // 2. InlineBufferUtf16Extensions
        InlineBuffer16<char> buf16 = default;
        "world\0NOISE_DATA".AsSpan().CopyTo(buf16.AsSpan());
        buf16.AsUtf16View(5)[0] = 'W';

        Assert.Equal("World", ReadNullTerminatedConcreteUtf16(in buf16));
        Assert.Equal("World", ReadNullTerminatedGenericUtf16(ref buf16));
        Assert.Equal(16, ReadFullConcreteUtf16Length(in buf16));
        Assert.Equal(16, ReadFullGenericUtf16Length(ref buf16));
        Assert.Equal("Worl", ReadSlicedUtf16(in buf16, 4));
        Assert.Equal("Worl", ReadSlicedGenericUtf16(ref buf16, 4));
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf16; _ = b.AsUtf16View(-1); }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf16; _ = b.AsUtf16View(17); }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadSlicedUtf16(in buf16, 17)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => { var b = buf16; _ = ReadSlicedGenericUtf16(ref b, 17); }).ParamName);

        var fullNoNull16 = InlineBuffer8<char>.FromSpan("ABCDEFGH");
        Assert.Equal("ABCDEFGH", ReadNullTerminatedGenericUtf16(ref fullNoNull16));

        // 3. InlineListUtf8Extensions & InlineListUtf16Extensions (InlineList 'in', generic IInlineList 'ref', and InlineListView)
        var list8 = InlineList<byte, InlineBuffer16<byte>>.FromSpan("sharp_ffi"u8);
        list8.AsUtf8View()[0] = (byte)'S';
        Assert.Equal("Sharp_ffi", ReadConcreteListUtf8(in list8));
        Assert.Equal("Sharp_ffi", ReadGenericListUtf8(ref list8));

        var view8 = list8.AsView();
        view8.AsUtf8View()[6] = (byte)'F';
        Assert.Equal("Sharp_Ffi", view8.AsReadOnlyUtf8View().ToString());

        var list16 = InlineList<char, InlineBuffer16<char>>.FromSpan("wide_list");
        list16.AsUtf16View()[0] = 'W';
        Assert.Equal("Wide_list", ReadConcreteListUtf16(in list16));
        Assert.Equal("Wide_list", ReadGenericListUtf16(ref list16));

        var view16 = list16.AsView();
        view16.AsUtf16View()[5] = 'L';
        Assert.Equal("Wide_List", view16.AsReadOnlyUtf16View().ToString());

        static string ReadNullTerminatedConcreteUtf8(in InlineBuffer16<byte> buf) => buf.AsNullTerminatedUtf8View().ToString();
        static string ReadNullTerminatedGenericUtf8<TBuf>(ref TBuf buf) where TBuf : struct, IInlineBuffer<TBuf, byte> => buf.AsNullTerminatedUtf8View().ToString();
        static int ReadFullConcreteUtf8Length(in InlineBuffer16<byte> buf) => buf.AsReadOnlyUtf8View().Length;
        static int ReadFullGenericUtf8Length<TBuf>(ref TBuf buf) where TBuf : struct, IInlineBuffer<TBuf, byte> => buf.AsReadOnlyUtf8View().Length;
        static string ReadSlicedUtf8(in InlineBuffer16<byte> buf, int len) => buf.AsReadOnlyUtf8View(len).ToString();
        static string ReadSlicedGenericUtf8<TBuf>(ref TBuf buf, int len) where TBuf : struct, IInlineBuffer<TBuf, byte> => buf.AsReadOnlyUtf8View(len).ToString();

        static string ReadNullTerminatedConcreteUtf16(in InlineBuffer16<char> buf) => buf.AsNullTerminatedUtf16View().ToString();
        static string ReadNullTerminatedGenericUtf16<TBuf>(ref TBuf buf) where TBuf : struct, IInlineBuffer<TBuf, char> => buf.AsNullTerminatedUtf16View().ToString();
        static int ReadFullConcreteUtf16Length(in InlineBuffer16<char> buf) => buf.AsReadOnlyUtf16View().Length;
        static int ReadFullGenericUtf16Length<TBuf>(ref TBuf buf) where TBuf : struct, IInlineBuffer<TBuf, char> => buf.AsReadOnlyUtf16View().Length;
        static string ReadSlicedUtf16(in InlineBuffer16<char> buf, int len) => buf.AsReadOnlyUtf16View(len).ToString();
        static string ReadSlicedGenericUtf16<TBuf>(ref TBuf buf, int len) where TBuf : struct, IInlineBuffer<TBuf, char> => buf.AsReadOnlyUtf16View(len).ToString();

        static string ReadConcreteListUtf8(in InlineList<byte, InlineBuffer16<byte>> list) => list.AsReadOnlyUtf8View().ToString();
        static string ReadGenericListUtf8<TList>(ref TList list) where TList : struct, IInlineList<TList, byte> => list.AsReadOnlyUtf8View().ToString();

        static string ReadConcreteListUtf16(in InlineList<char, InlineBuffer16<char>> list) => list.AsReadOnlyUtf16View().ToString();
        static string ReadGenericListUtf16<TList>(ref TList list) where TList : struct, IInlineList<TList, char> => list.AsReadOnlyUtf16View().ToString();
    }
}
