using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe class PointersBooleansAndCollectionsCoverageTests
{
    [Fact]
    public static void InlineListView_FromPointers_ValidatesArgumentsAndBindsSignedAndUnsignedCounts()
    {
        Span<int> storage = stackalloc int[4];
        storage[0] = 10;
        storage[1] = 20;

        fixed (int* rawStorage = storage)
        {
            var bufferPtr = Ptr<int>.FromPointer(rawStorage);

            var signedCount = 2;
            var signedCountPtr = Ptr<int>.FromPointer(&signedCount);
            var signedView = InlineListView.FromPointers(bufferPtr, 4, signedCountPtr);

            Assert.Equal(2, signedView.Count);
            Assert.Equal(4, signedView.Capacity);
            Assert.Equal(2, signedView.RemainingCapacity);
            Assert.False(signedView.IsEmpty);
            Assert.False(signedView.IsFull);
            Assert.Equal(10, signedView[0]);
            Assert.Equal(20, signedView[1]);

            signedView.Append(30);
            Assert.Equal(3, signedCount);
            Assert.Equal(30, storage[2]);

            uint unsignedCount = 1u;
            var unsignedCountPtr = Ptr<uint>.FromPointer(&unsignedCount);
            var unsignedView = InlineListView.FromPointers(bufferPtr, 4, unsignedCountPtr);

            Assert.Equal(1, unsignedView.Count);
            Assert.Equal(4, unsignedView.Capacity);
            Assert.Equal(3, unsignedView.RemainingCapacity);
            Assert.Equal(10, unsignedView[0]);

            unsignedView.Append(40);
            Assert.Equal(2u, unsignedCount);
            Assert.Equal(40, storage[1]);

            var zeroSigned = 0;
            var zeroCapSignedView = InlineListView.FromPointers(Ptr<int>.Null, 0, Ptr<int>.FromPointer(&zeroSigned));
            Assert.True(zeroCapSignedView.IsEmpty);
            Assert.True(zeroCapSignedView.IsFull);
            Assert.Equal(0, zeroCapSignedView.Capacity);

            uint zeroUnsigned = 0u;
            var zeroCapUnsignedView = InlineListView.FromPointers(Ptr<int>.Null, 0, Ptr<uint>.FromPointer(&zeroUnsigned));
            Assert.True(zeroCapUnsignedView.IsEmpty);
            Assert.True(zeroCapUnsignedView.IsFull);
            Assert.Equal(0, zeroCapUnsignedView.Capacity);
        }

        Assert.Equal(
            "capacity",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var cell = 0;
                var count = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), -1, Ptr<int>.FromPointer(&count));
            }).ParamName);

        Assert.Equal(
            "capacity",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var cell = 0;
                uint count = 0u;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), -1, Ptr<uint>.FromPointer(&count));
            }).ParamName);

        Assert.Equal(
            "buffer",
            Assert.Throws<ArgumentNullException>(() =>
            {
                var count = 0;
                _ = InlineListView.FromPointers(Ptr<int>.Null, 2, Ptr<int>.FromPointer(&count));
            }).ParamName);

        Assert.Equal(
            "buffer",
            Assert.Throws<ArgumentNullException>(() =>
            {
                uint count = 0u;
                _ = InlineListView.FromPointers(Ptr<int>.Null, 2, Ptr<uint>.FromPointer(&count));
            }).ParamName);

        Assert.Equal(
            "count",
            Assert.Throws<ArgumentNullException>(() =>
            {
                var cell = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), 1, Ptr<int>.Null);
            }).ParamName);

        Assert.Equal(
            "count",
            Assert.Throws<ArgumentNullException>(() =>
            {
                var cell = 0;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), 1, Ptr<uint>.Null);
            }).ParamName);

        Assert.Equal(
            "count",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var cell = 0;
                var badCount = 2;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), 1, Ptr<int>.FromPointer(&badCount));
            }).ParamName);

        Assert.Equal(
            "count",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var cell = 0;
                uint badCount = 2u;
                _ = InlineListView.FromPointers(Ptr<int>.FromPointer(&cell), 1, Ptr<uint>.FromPointer(&badCount));
            }).ParamName);
    }

    [Fact]
    public static void InlineListView_ValueAndReferenceTypes_CoverPropertiesIndexersMutationsAndProjections()
    {
        Assert.Throws<ArgumentNullException>(() => _ = new InlineListView<int>([], ref Unsafe.NullRef<int>()));
        Assert.Throws<ArgumentNullException>(() => _ = new InlineListView<string>([], ref Unsafe.NullRef<uint>()));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            var backing = new string[2];
            uint badCount = 3u;
            _ = new InlineListView<string>(backing, ref badCount);
        });

        var intBacking = new int[6];
        var intCount = 0;
        var intView = new InlineListView<int>(intBacking, ref intCount);

        Assert.True(intView.IsEmpty);
        Assert.False(intView.IsFull);
        Assert.False(intView.IsDefault);
        Assert.Equal(6, intView.Capacity);
        Assert.Equal(6, intView.RemainingCapacity);
        Assert.False(intView.TryPop(out var emptyIntPop));
        Assert.Equal(0, emptyIntPop);

        intView.Append() = 10;
        var secondInt = 20;
        intView.Append(in secondInt);
        var thirdInt = 30;
        Assert.True(intView.TryAppend(in thirdInt));

        var zeroReserved = intView.AppendUninitialized(0);
        Assert.True(zeroReserved.IsEmpty);
        Assert.Equal(3, intView.Count);

        var twoReserved = intView.AppendUninitialized(2);
        twoReserved[0] = 40;
        twoReserved[1] = 50;
        Assert.Equal(5, intView.Count);
        Assert.Equal(1, intView.RemainingCapacity);

        var sixthInt = 60;
        Assert.True(intView.TryAppend(in sixthInt));
        Assert.True(intView.IsFull);
        Assert.Equal(0, intView.RemainingCapacity);

        var overflowInt = 70;
        Assert.False(intView.TryAppend(in overflowInt));

        Assert.Equal(60, intView[^1]);
        Assert.Equal(20, intView[new Index(1)]);
        Assert.Equal([20, 30], intView[1..3].ToArray());
        intView.GetMutRef(1) = 25;
        Assert.Equal(25, intView[1]);
        Assert.Equal("InlineListView<Int32>[6/6]", intView.ToString());

        intView.AsSpan(4)[0] = 45;
        intView.AsSpan(2, 2)[1] = 42;
        Assert.Equal([30, 42, 45, 60], intView.AsReadOnlySpan(2).ToArray());
        Assert.Equal([25, 30, 42], intView.AsReadOnlySpan(1, 3).ToArray());

        Span<int> implicitMutInt = intView;
        ReadOnlySpan<int> implicitRoInt = intView;
        Assert.Equal(6, implicitMutInt.Length);
        Assert.Equal(6, implicitRoInt.Length);

        Span<int> intCopyDst = stackalloc int[6];
        Assert.False(intView.TryCopyTo(intCopyDst[..3]));
        Assert.True(intView.TryCopyTo(intCopyDst));
        Assert.Equal([10, 25, 30, 42, 45, 60], intCopyDst.ToArray());

        intCopyDst.Clear();
        intView.CopyTo(intCopyDst);
        Assert.Equal([10, 25, 30, 42, 45, 60], intView.ToArray());

        var intSum = 0;
        foreach (ref readonly var item in intView)
        {
            intSum += item;
        }

        Assert.Equal(10 + 25 + 30 + 42 + 45 + 60, intSum);

        Assert.Equal(60, intView.Pop());
        intView.Pop(0);
        Assert.Equal(5, intView.Count);
        intView.Pop(1);
        Assert.Equal(4, intView.Count);
        Assert.True(intView.TryPop(out var poppedInt));
        Assert.Equal(42, poppedInt);
        Assert.Equal([10, 25, 30], intView.ToArray());

        var insertStartInt = 5;
        var insertMidInt = 15;
        var insertEndInt = 35;
        intView.Insert(0, in insertStartInt);
        intView.Insert(2, in insertMidInt);
        intView.Insert(intView.Count, in insertEndInt);
        Assert.Equal([5, 10, 15, 25, 30, 35], intView.ToArray());

        intView.RemoveAt(1);
        Assert.Equal([5, 15, 25, 30, 35], intView.ToArray());
        intView.RemoveAt(intView.Count - 1);
        Assert.Equal([5, 15, 25, 30], intView.ToArray());

        intView.RemoveRange(1, 0);
        Assert.Equal(4, intView.Count);
        intView.RemoveRange(1, 2);
        Assert.Equal([5, 30], intView.ToArray());

        intView.Append([40, 50]);
        Assert.Equal(5, intView.RemoveSwap(0));
        Assert.Equal([50, 30, 40], intView.ToArray());
        Assert.Equal(40, intView.RemoveSwap(intView.Count - 1));
        Assert.Equal([50, 30], intView.ToArray());

        intView.Clear();
        Assert.True(intView.IsEmpty);
        Assert.Equal(0, intCount);

        uint uintIntCount = 1u;
        intBacking[0] = 99;
        var uintIntView = new InlineListView<int>(intBacking, ref uintIntCount);
        Assert.Equal(99, uintIntView.Pop());
        Assert.Equal(0u, uintIntCount);

        var strBacking = new string[8];
        uint strUintCount = 0u;
        var strView = new InlineListView<string>(strBacking, ref strUintCount);

        Assert.True(strView.IsEmpty);
        Assert.False(strView.IsFull);
        Assert.Equal(8, strView.RemainingCapacity);
        Assert.False(strView.TryPop(out var emptyStrPop));
        Assert.Null(emptyStrPop);

        strView.Append() = "b";
        var itemD = "d";
        strView.Append(in itemD);
        var itemStart = "a";
        var itemMid = "c";
        var itemEnd = "e";
        strView.Insert(0, in itemStart);
        strView.Insert(2, in itemMid);
        strView.Insert(strView.Count, in itemEnd);
        Assert.Equal(["a", "b", "c", "d", "e"], strView.ToArray());

        var itemF = "f";
        var itemG = "g";
        var itemH = "h";
        var itemOverflow = "overflow";
        Assert.True(strView.TryAppend(in itemF));
        Assert.True(strView.TryAppend(in itemG));
        Assert.True(strView.TryAppend(in itemH));
        Assert.True(strView.IsFull);
        Assert.Equal(0, strView.RemainingCapacity);
        Assert.False(strView.TryAppend(in itemOverflow));

        Assert.Equal("h", strView[^1]);
        Assert.Equal(["b", "c"], strView[1..3].ToArray());
        strView.GetMutRef(1) = "B";
        Assert.Equal("B", strView[1]);

        strView.AsSpan(6)[0] = "G";
        strView.AsSpan(2, 2)[0] = "C";
        Assert.Equal(["G", "h"], strView.AsReadOnlySpan(6).ToArray());
        Assert.Equal(["C", "d"], strView.AsReadOnlySpan(2, 2).ToArray());

        var strCopyDst = new string[8];
        Assert.False(strView.TryCopyTo(strCopyDst.AsSpan(0, 4)));
        Assert.True(strView.TryCopyTo(strCopyDst));
        Assert.Equal(["a", "B", "C", "d", "e", "f", "G", "h"], strCopyDst);

        Array.Clear(strCopyDst);
        strView.CopyTo(strCopyDst);
        Assert.Equal(["a", "B", "C", "d", "e", "f", "G", "h"], strCopyDst);

        var joined = new StringBuilder();
        foreach (ref readonly var s in strView)
        {
            joined.Append(s);
        }

        Assert.Equal("aBCdefGh", joined.ToString());

        Assert.Equal("h", strView.Pop());
        Assert.Equal(7, strView.Count);
        Assert.Null(strBacking[7]);

        Assert.True(strView.TryPop(out var poppedStr));
        Assert.Equal("G", poppedStr);
        Assert.Equal(6, strView.Count);
        Assert.Null(strBacking[6]);

        strView.Pop(0);
        Assert.Equal(6, strView.Count);
        strView.Pop(1);
        Assert.Equal(5, strView.Count);
        Assert.Null(strBacking[5]);

        strView.RemoveAt(1);
        Assert.Equal(["a", "C", "d", "e"], strView.ToArray());
        Assert.Null(strBacking[4]);

        strView.RemoveRange(0, 0);
        strView.RemoveRange(1, 2);
        Assert.Equal(["a", "e"], strView.ToArray());
        Assert.Null(strBacking[2]);
        Assert.Null(strBacking[3]);

        strView.Append(["x", "y"]);
        Assert.Equal("a", strView.RemoveSwap(0));
        Assert.Equal(["y", "e", "x"], strView.ToArray());
        Assert.Null(strBacking[3]);

        Assert.Equal("x", strView.RemoveSwap(strView.Count - 1));
        Assert.Equal(["y", "e"], strView.ToArray());
        Assert.Null(strBacking[2]);

        var strSignedCount = 2;
        var strSignedView = new InlineListView<string>(strBacking, ref strSignedCount);
        strSignedView.Clear();
        Assert.True(strSignedView.IsEmpty);
        Assert.Equal(0, strSignedCount);
        Assert.Null(strBacking[0]);
        Assert.Null(strBacking[1]);

        Assert.Throws<InvalidOperationException>(() =>
        {
            var buf = new int[2];
            var count = 1;
            var view = new InlineListView<int>(buf, ref count);
            _ = view.AppendUninitialized(2);
        });

        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var buf = new string[2];
            var count = 0;
            var view = new InlineListView<string>(buf, ref count);
            _ = view.Pop();
        });

        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var buf = new string[2];
            var count = 1;
            buf[0] = "only";
            var view = new InlineListView<string>(buf, ref count);
            view.Pop(2);
        });

        Assert.Throws<IndexOutOfRangeException>(() =>
        {
            var buf = new int[] { 10, 20 };
            var count = 2;
            var view = new InlineListView<int>(buf, ref count);
            _ = view[^0];
        });

        Assert.Throws<ArgumentException>(() =>
        {
            var buf = new int[] { 1, 2, 3 };
            var count = 3;
            var view = new InlineListView<int>(buf, ref count);
            var shortDst = new int[2];
            view.CopyTo(shortDst);
        });
    }

    [Fact]
    public static void InlineList_EmptyAppendSpanSlicingAndRemovals_CoverAllBranches()
    {
        var list = InlineList<int, InlineBuffer8<int>>.Empty;
        Assert.True(list.IsEmpty);
        Assert.False(list.IsFull);
        Assert.Equal(0, list.Count);
        Assert.Equal(8, list.RemainingCapacity);

        list.Append(ReadOnlySpan<int>.Empty);
        Assert.True(list.IsEmpty);

        list.Append([10, 20, 30, 40]);
        list.Append([50, 60]);
        Assert.Equal(6, list.Count);
        Assert.Equal([10, 20, 30, 40, 50, 60], list.ToArray());

        Assert.Throws<InvalidOperationException>(() =>
        {
            var overflowCopy = list;
            overflowCopy.Append([70, 80, 90]);
        });

        var tailSpan = list.AsSpan(2);
        Assert.Equal(4, tailSpan.Length);
        tailSpan[0] = 35;
        list.AsSpan(3, 2).Fill(99);
        Assert.Equal([10, 20, 35, 99, 99, 60], list.ToArray());

        VerifyIInlineListGeneric(ref list, expectedCapacity: 8, expectedCount: 6);

        Assert.Equal(20, list.RemoveSwap(1));
        Assert.Equal([10, 60, 35, 99, 99], list.ToArray());
        Assert.Equal(99, list.RemoveSwap(list.Count - 1));
        Assert.Equal([10, 60, 35, 99], list.ToArray());

        list.RemoveRange(1, 0);
        list.RemoveRange(1, 2);
        Assert.Equal([10, 99], list.ToArray());
        list.RemoveAt(1);
        Assert.Equal([10], list.ToArray());
        list.Clear();
        Assert.True(list.IsEmpty);
        Assert.False(list.TryPop(out _));

        var strList = InlineList<string, InlineBuffer4<string>>.Empty;
        strList.Append(["s0", "s1", "s2"]);
        Assert.True(strList.TryPop(out var poppedStr));
        Assert.Equal("s2", poppedStr);
        Assert.Equal("s1", strList.RemoveSwap(strList.Count - 1));
        strList.Clear();
        Assert.False(strList.TryPop(out var emptyStr));
        Assert.Null(emptyStr);
    }

    [Fact]
    public static void PredefinedInlineBuffers_AllEightCapacitiesAndStringViewExtensions_WorkEndToEnd()
    {
        ExerciseInlineBuffer2();
        ExerciseInlineBuffer4();
        ExerciseInlineBuffer8();
        ExerciseInlineBuffer16();
        ExerciseInlineBuffer32();
        ExerciseInlineBuffer64();
        ExerciseInlineBuffer128();
        ExerciseInlineBuffer256();
    }

    [Fact]
    public static void NativeBufferAndScopedBuffer_PtrSpanSlicesEnumerationClearAndUtf16Views_CoverAllBranches()
    {
        using (var emptyNative = NativeBuffer<int>.Allocate(0))
        {
            emptyNative.Clear();
            Assert.True(emptyNative.AsPtrSpan(0).IsEmpty);
            Assert.True(emptyNative.AsReadOnlyPtrSpan(0).IsEmpty);

            var emptyIterations = 0;
            foreach (ref var _ in emptyNative)
            {
                emptyIterations++;
            }

            Assert.Equal(0, emptyIterations);
        }

        using (var emptyFromSpan = NativeBuffer<int>.FromSpan([]))
        {
            Assert.True(emptyFromSpan.IsEmpty);
            emptyFromSpan.Clear();
        }

        var native = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        try
        {
            var ptrTail = native.AsPtrSpan(2);
            Assert.Equal((nuint)3, ptrTail.Length);
            Assert.Equal([30, 40, 50], ptrTail.ToArray());
            ptrTail[1] = 44;
            Assert.Equal(44, native[3]);

            var roPtrTail = native.AsReadOnlyPtrSpan(1);
            Assert.Equal((nuint)4, roPtrTail.Length);
            Assert.Equal([20, 30, 44, 50], roPtrTail.ToArray());

            Assert.Throws<ArgumentOutOfRangeException>(() => _ = native.AsPtrSpan(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = native.AsPtrSpan(6));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = native.AsReadOnlyPtrSpan(-1));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = native.AsReadOnlyPtrSpan(6));

            var enumSum = 0;
            foreach (ref var item in native)
            {
                item += 1;
                enumSum += item;
            }

            Assert.Equal(11 + 21 + 31 + 45 + 51, enumSum);
            Assert.Equal([11, 21, 31, 45, 51], native.ToArray());

            native.Clear();
            Assert.Equal([0, 0, 0, 0, 0], native.ToArray());
        }
        finally
        {
            native.Dispose();
        }

        Assert.True(native.IsDisposed);
        native.Clear();
        Assert.True(native.Pointer.IsNull);

        using var scopedChars = ScopedBuffer<char>.FromSpan("SharpFFI", stackalloc char[16]);
        var scopedPtrTail = scopedChars.AsPtrSpan(5);
        Assert.Equal((nuint)3, scopedPtrTail.Length);
        scopedPtrTail[0] = 'f';

        var scopedRoPtrTail = scopedChars.AsReadOnlyPtrSpan(5);
        Assert.Equal((nuint)3, scopedRoPtrTail.Length);
        Assert.Equal("fFI", scopedRoPtrTail.AsReadOnlyUtf16View().ToString());

        Utf16StringView prefixView = scopedChars.AsUtf16View(5);
        Assert.Equal("Sharp", prefixView.ToString());
        prefixView[0] = 's';
        Assert.Equal("sharpfFI", scopedChars.AsUtf16View().ToString());

        var threwNegative = false;
        try
        {
            _ = scopedChars.AsUtf16View(-1);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            threwNegative = ex.ParamName == "length";
        }

        Assert.True(threwNegative);

        var threwOverflow = false;
        try
        {
            _ = scopedChars.AsUtf16View(scopedChars.Length + 1);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            threwOverflow = ex.ParamName == "length";
        }

        Assert.True(threwOverflow);
    }

    [Fact]
    public static void UntypedPtrAndReadOnlyPtr_ConversionsOperatorsCompareToAndFormatting_CoverAllBranches()
    {
        Span<int> cells = [100, 200, 300];
        fixed (int* rawCells = cells)
        {
            void* rawVoid0 = rawCells;
            void* rawVoid1 = rawCells + 1;

            Ptr ptr0 = rawVoid0;
            Ptr ptr1 = rawVoid1;
            void* unwrappedVoid = ptr0;
            Assert.True(unwrappedVoid == rawVoid0);

            ReadOnlyPtr ro0 = rawVoid0;
            ReadOnlyPtr ro1 = rawVoid1;
            var roSignedAddr = (nint)ro0;
            Assert.Equal((nint)rawVoid0, roSignedAddr);

            var roShifted = ro0.AddByteOffset(sizeof(int) * 2);
            Assert.Equal(300, roShifted.AsRef<int>());
            Assert.Equal(ro0, roShifted.SubtractByteOffset(sizeof(int) * 2));

            Assert.Equal(1, ptr0 ? 1 : 0);
            Assert.Equal(0, Ptr.Null ? 1 : 0);
            Assert.Equal(1, ro0 ? 1 : 0);
            Assert.Equal(0, ReadOnlyPtr.Null ? 1 : 0);
            AssertOperatorTrueAndFalse(typeof(Ptr), ptr0, Ptr.Null);
            AssertOperatorTrueAndFalse(typeof(ReadOnlyPtr), ro0, ReadOnlyPtr.Null);

            var ptr0Copy = Ptr.FromPointer(rawVoid0);
            var ro0Copy = ReadOnlyPtr.FromPointer(rawVoid0);

            Assert.True(ptr0 == ptr0Copy);
            Assert.False(ptr0 == ptr1);
            Assert.True(ptr0 != ptr1);
            Assert.False(ptr0 != ptr0Copy);

            Assert.True(ro0 == ro0Copy);
            Assert.False(ro0 == ro1);
            Assert.True(ro0 != ro1);
            Assert.False(ro0 != ro0Copy);

            Assert.True(ptr0 == ro0);
            Assert.False(ptr0 == ro1);
            Assert.True(ptr0 != ro1);
            Assert.False(ptr0 != ro0);

            Assert.True(ro0 == ptr0);
            Assert.False(ro0 == ptr1);
            Assert.True(ro0 != ptr1);
            Assert.False(ro0 != ptr0);

            Assert.True(ptr0.Equals((object)ptr0Copy));
            Assert.False(ptr0.Equals((object)ptr1));
            Assert.True(ro0.Equals((object)ro0Copy));
            Assert.False(ro0.Equals((object)ro1));

            Assert.Equal(1, ptr0.CompareTo((object?)null));
            Assert.Equal(1, ro0.CompareTo((object?)null));
            Assert.Equal(0, ptr0.CompareTo((object)ptr0Copy));
            Assert.True(ptr0.CompareTo((object)ptr1) < 0);
            Assert.True(ptr1.CompareTo((object)ptr0) > 0);
            Assert.Equal(0, ro0.CompareTo((object)ro0Copy));
            Assert.True(ro0.CompareTo((object)ro1) < 0);
            Assert.True(ro1.CompareTo((object)ro0) > 0);
            Assert.True(ptr0.CompareTo((object)ro1) < 0);
            Assert.True(ro0.CompareTo((object)ptr1) < 0);
            Assert.Throws<ArgumentException>(() => _ = ptr0.CompareTo(123));
            Assert.Throws<ArgumentException>(() => _ = ro0.CompareTo(123));
        }

        var fixedMut = Ptr.FromPointer((nuint)0x1A2B);
        var fixedRo = ReadOnlyPtr.FromPointer((nuint)0x1A2B);
        Span<char> charDest = stackalloc char[16];
        Span<byte> utf8Dest = stackalloc byte[16];

        Assert.True(fixedMut.TryFormat(charDest, out var cw));
        Assert.Equal("0x1A2B", new string(charDest[..cw]));
        Assert.True(fixedRo.TryFormat(charDest, out cw));
        Assert.Equal("0x1A2B", new string(charDest[..cw]));

        Assert.True(fixedMut.TryFormat(charDest, out cw, "X", CultureInfo.InvariantCulture));
        Assert.Equal("1A2B", new string(charDest[..cw]));
        Assert.True(fixedRo.TryFormat(charDest, out cw, "X8", CultureInfo.InvariantCulture));
        Assert.Equal("00001A2B", new string(charDest[..cw]));

        Assert.True(fixedMut.TryFormat(utf8Dest, out var bw));
        Assert.Equal("0x1A2B", Encoding.UTF8.GetString(utf8Dest[..bw]));
        Assert.True(fixedRo.TryFormat(utf8Dest, out bw));
        Assert.Equal("0x1A2B", Encoding.UTF8.GetString(utf8Dest[..bw]));

        Assert.True(fixedMut.TryFormat(utf8Dest, out bw, "X", CultureInfo.InvariantCulture));
        Assert.Equal("1A2B", Encoding.UTF8.GetString(utf8Dest[..bw]));
        Assert.True(fixedRo.TryFormat(utf8Dest, out bw, "X8", CultureInfo.InvariantCulture));
        Assert.Equal("00001A2B", Encoding.UTF8.GetString(utf8Dest[..bw]));

        Assert.False(fixedMut.TryFormat(charDest[..2], out cw));
        Assert.Equal(0, cw);
        Assert.False(fixedMut.TryFormat(charDest[..5], out cw));
        Assert.Equal(0, cw);
        Assert.False(fixedRo.TryFormat(charDest[..3], out cw, "X8", CultureInfo.InvariantCulture));
        Assert.Equal(0, cw);

        Assert.False(fixedMut.TryFormat(utf8Dest[..2], out bw));
        Assert.Equal(0, bw);
        Assert.False(fixedRo.TryFormat(utf8Dest[..5], out bw));
        Assert.Equal(0, bw);
        Assert.False(fixedMut.TryFormat(utf8Dest[..3], out bw, "X8", CultureInfo.InvariantCulture));
        Assert.Equal(0, bw);
    }

    [Fact]
    public static void TypedPtrAndReadOnlyPtr_FactoriesCastsSpansOperatorsCompareToAndFormatting_CoverAllBranches()
    {
        Span<int> items = [10, 20, 30, 40];
        fixed (int* raw0 = items)
        {
            var raw1 = raw0 + 1;
            void* void0 = raw0;

            var p0 = Ptr<int>.FromPointer(raw0);
            var p0FromVoid = Ptr<int>.FromPointer(void0);
            var p1 = Ptr<int>.FromPointer(raw1);

            var ro0 = ReadOnlyPtr<int>.FromPointer(raw0);
            var ro0FromVoid = ReadOnlyPtr<int>.FromPointer(void0);
            var ro1 = ReadOnlyPtr<int>.FromPointer(raw1);

            Assert.Equal(p0, p0FromVoid);
            Assert.Equal(ro0, ro0FromVoid);

            Ptr untypedMut = p1;
            ReadOnlyPtr untypedRo = ro1;
            var castRoFromUntypedMut = (ReadOnlyPtr<int>)untypedMut;
            var castRoFromUntypedRo = (ReadOnlyPtr<int>)untypedRo;
            Assert.Equal(ro1, castRoFromUntypedMut);
            Assert.Equal(ro1, castRoFromUntypedRo);
            Assert.Equal(20, castRoFromUntypedMut.AsRef());

            Assert.Equal([10, 20, 30], p0.AsReadOnlyPtrSpan(3).ToArray());
            Assert.Equal([10, 20, 30], p0.AsReadOnlyPtrSpan((nuint)3).ToArray());
            Assert.Equal([10, 20, 30], ro0.AsReadOnlyPtrSpan(3).ToArray());
            Assert.Equal([10, 20, 30], ro0.AsReadOnlyPtrSpan((nuint)3).ToArray());
            Assert.Equal([10, 20], p0.AsPtrSpan(2).ToArray());
            Assert.Equal([10, 20], p0.AsPtrSpan((nuint)2).ToArray());

            Assert.Equal(0, p0.CompareTo(ro0));
            Assert.True(p0.CompareTo(ro1) < 0);
            Assert.True(p1.CompareTo(ro0) > 0);
            Assert.Equal(0, ro0.CompareTo(ro0FromVoid));
            Assert.True(ro0.CompareTo(ro1) < 0);
            Assert.True(ro1.CompareTo(ro0) > 0);
            Assert.Equal(0, ro0.CompareTo(p0));
            Assert.True(ro0.CompareTo(p1) < 0);
            Assert.True(ro1.CompareTo(p0) > 0);

            Assert.Equal(1, p0.CompareTo((object?)null));
            Assert.Equal(1, ro0.CompareTo((object?)null));
            Assert.Equal(0, p0.CompareTo((object)p0FromVoid));
            Assert.True(p0.CompareTo((object)p1) < 0);
            Assert.Equal(0, ro0.CompareTo((object)ro0FromVoid));
            Assert.True(ro0.CompareTo((object)ro1) < 0);
            Assert.Equal(0, p0.CompareTo((object)ro0));
            Assert.Equal(0, ro0.CompareTo((object)p0));
            Assert.Throws<ArgumentException>(() => _ = p0.CompareTo(999));
            Assert.Throws<ArgumentException>(() => _ = ro0.CompareTo(999));

            Assert.True(p0.Equals(p0FromVoid));
            Assert.False(p0.Equals(p1));
            Assert.True(p0.Equals(ro0));
            Assert.False(p0.Equals(ro1));
            Assert.True(ro0.Equals(ro0FromVoid));
            Assert.False(ro0.Equals(ro1));
            Assert.True(ro0.Equals(p0));
            Assert.False(ro0.Equals(p1));
            Assert.True(p0.Equals((object)p0FromVoid));
            Assert.True(ro0.Equals((object)ro0FromVoid));
            Assert.False(ro0.Equals((object?)null));
            Assert.False(ro0.Equals((object)"wrong"));

            AssertOperatorTrueAndFalse(typeof(Ptr<int>), p0, Ptr<int>.Null);
            AssertOperatorTrueAndFalse(typeof(ReadOnlyPtr<int>), ro0, ReadOnlyPtr<int>.Null);

            Assert.True(p0 != p1);
            Assert.False(p0 != p0FromVoid);
            Assert.True(ro0 != ro1);
            Assert.False(ro0 != ro0FromVoid);
            Assert.True(p0 != ro1);
            Assert.False(p0 != ro0);
            Assert.True(ro0 != p1);
            Assert.False(ro0 != p0);
            Assert.True(raw0 != p1);
            Assert.False(raw0 != p0);
            Assert.True(p0 != raw1);
            Assert.False(p0 != raw0);
            Assert.True(raw0 != ro1);
            Assert.False(raw0 != ro0);
            Assert.True(ro0 != raw1);
            Assert.False(ro0 != raw0);

            Assert.True(p0 <= p0FromVoid);
            Assert.True(p0 <= p1);
            Assert.False(p1 <= p0);
            Assert.True(p0 >= p0FromVoid);
            Assert.True(p1 >= p0);
            Assert.False(p0 >= p1);

            Assert.True(ro0 <= ro0FromVoid);
            Assert.True(ro0 <= ro1);
            Assert.False(ro1 <= ro0);
            Assert.True(ro0 >= ro0FromVoid);
            Assert.True(ro1 >= ro0);
            Assert.False(ro0 >= ro1);

            Assert.True(p0 <= ro1);
            Assert.False(p1 <= ro0);
            Assert.True(p1 >= ro0);
            Assert.False(p0 >= ro1);
            Assert.True(ro0 <= p1);
            Assert.False(ro1 <= p0);
            Assert.True(ro1 >= p0);
            Assert.False(ro0 >= p1);

            Assert.True(p0 <= raw1);
            Assert.False(p1 <= raw0);
            Assert.True(p1 >= raw0);
            Assert.False(p0 >= raw1);
            Assert.True(raw0 <= p1);
            Assert.False(raw1 <= p0);
            Assert.True(raw1 >= p0);
            Assert.False(raw0 >= p1);

            Assert.True(ro0 <= raw1);
            Assert.False(ro1 <= raw0);
            Assert.True(ro1 >= raw0);
            Assert.False(ro0 >= raw1);
            Assert.True(raw0 <= ro1);
            Assert.False(raw1 <= ro0);
            Assert.True(raw1 >= ro0);
            Assert.False(raw0 >= ro1);

            Assert.Equal(p0, p1 - 1);
            Assert.Equal(p0, p1 - (nint)1);
            Assert.Equal(p0, p1 - (nuint)1);
            Assert.Equal(ro0, ro1 - 1);
            Assert.Equal(ro0, ro1 - (nint)1);
            Assert.Equal(ro0, ro1 - (nuint)1);
        }

        var sampleMut = Ptr<int>.FromPointer((nuint)0xBEEF);
        var sampleRo = ReadOnlyPtr<int>.FromPointer((nuint)0xBEEF);
        Span<byte> utf8 = stackalloc byte[16];
        Span<char> chars = stackalloc char[16];

        Assert.True(sampleMut.TryFormat(utf8, out var bw));
        Assert.Equal("0xBEEF", Encoding.UTF8.GetString(utf8[..bw]));
        Assert.True(sampleMut.TryFormat(utf8, out bw, "X", CultureInfo.InvariantCulture));
        Assert.Equal("BEEF", Encoding.UTF8.GetString(utf8[..bw]));
        Assert.False(sampleMut.TryFormat(utf8[..2], out bw));
        Assert.Equal(0, bw);
        Assert.False(sampleMut.TryFormat(utf8[..5], out bw));
        Assert.Equal(0, bw);

        Assert.True(sampleRo.TryFormat(utf8, out bw, "X6", CultureInfo.InvariantCulture));
        Assert.Equal("00BEEF", Encoding.UTF8.GetString(utf8[..bw]));
        Assert.True(sampleRo.TryFormat(chars, out var cw));
        Assert.Equal("0xBEEF", new string(chars[..cw]));
        Assert.True(sampleRo.TryFormat(chars, out cw, "X6", CultureInfo.InvariantCulture));
        Assert.Equal("00BEEF", new string(chars[..cw]));
        Assert.False(sampleRo.TryFormat(chars[..2], out cw));
        Assert.Equal(0, cw);
    }

    [Fact]
    public static void PtrSpanAndReadOnlyPtrSpan_BytesPinningEnumerationSlicingCopyingFormattingAndViews_CoverAllBranches()
    {
        using var native = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var mutSpan = native.AsPtrSpan();
        var roSpan = native.AsReadOnlyPtrSpan();

        var bytesFromMut = mutSpan.AsReadOnlyBytes();
        var bytesFromRo = roSpan.AsReadOnlyBytes();
        Assert.Equal((nuint)(5 * sizeof(int)), bytesFromMut.Length);
        Assert.Equal(bytesFromMut, bytesFromRo);

        var mutSum = 0;
        foreach (ref var item in mutSpan)
        {
            mutSum += item;
        }

        var roSum = 0;
        foreach (ref readonly var item in roSpan)
        {
            roSum += item;
        }

        Assert.Equal(150, mutSum);
        Assert.Equal(150, roSum);

        fixed (int* pEmptyMut = PtrSpan<int>.Empty)
        fixed (int* pEmptyRo = ReadOnlyPtrSpan<int>.Empty)
        fixed (int* pMut = mutSpan)
        fixed (int* pRo = roSpan)
        {
            Assert.True(pEmptyMut is null);
            Assert.True(pEmptyRo is null);
            Assert.True(pMut == native.Pointer);
            Assert.True(pRo == native.Pointer);
            Assert.Equal(10, pMut[0]);
            Assert.Equal(50, pRo[4]);
        }

        Assert.Equal(20, mutSpan[new Index(1)]);
        Assert.Equal(30, roSpan[new Index(2)]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = mutSpan[new Index(10)]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = roSpan[new Index(10)]);

        Assert.Equal([30, 40, 50], mutSpan.Slice(2).ToArray());
        Assert.Equal([20, 30], mutSpan.Slice(1, 2).ToArray());
        Assert.Equal([30, 40, 50], mutSpan.Slice((nuint)2).ToArray());
        Assert.Equal([20, 30], mutSpan.Slice((nuint)1, (nuint)2).ToArray());

        Assert.Equal([30, 40, 50], roSpan.Slice(2).ToArray());
        Assert.Equal([20, 30], roSpan.Slice(1, 2).ToArray());
        Assert.Equal([30, 40, 50], roSpan.Slice((nuint)2).ToArray());
        Assert.Equal([20, 30], roSpan.Slice((nuint)1, (nuint)2).ToArray());

        Assert.Throws<ArgumentOutOfRangeException>(() => _ = mutSpan.Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = mutSpan.Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = mutSpan.Slice((nuint)6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = mutSpan.Slice((nuint)6, (nuint)0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = mutSpan.Slice((nuint)3, (nuint)3));

        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice((nuint)6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice((nuint)6, (nuint)0));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = roSpan.Slice((nuint)3, (nuint)3));

        Span<int> spanDest = stackalloc int[5];
        using var ptrDestBuffer = NativeBuffer<int>.Allocate(5, clear: true);
        var ptrDest = ptrDestBuffer.AsPtrSpan();

        PtrSpan<int>.Empty.CopyTo(Span<int>.Empty);
        ReadOnlyPtrSpan<int>.Empty.CopyTo(Span<int>.Empty);
        Assert.True(PtrSpan<int>.Empty.TryCopyTo(Span<int>.Empty));
        Assert.True(ReadOnlyPtrSpan<int>.Empty.TryCopyTo(Span<int>.Empty));

        mutSpan.CopyTo(spanDest);
        Assert.Equal([10, 20, 30, 40, 50], spanDest.ToArray());
        spanDest.Clear();
        roSpan.CopyTo(spanDest);
        Assert.Equal([10, 20, 30, 40, 50], spanDest.ToArray());

        mutSpan.CopyTo(ptrDest);
        Assert.Equal([10, 20, 30, 40, 50], ptrDest.ToArray());
        ptrDest.Clear();
        roSpan.CopyTo(ptrDest);
        Assert.Equal([10, 20, 30, 40, 50], ptrDest.ToArray());

        spanDest.Clear();
        Assert.True(mutSpan.TryCopyTo(spanDest));
        Assert.Equal([10, 20, 30, 40, 50], spanDest.ToArray());
        spanDest.Clear();
        Assert.True(roSpan.TryCopyTo(spanDest));
        Assert.Equal([10, 20, 30, 40, 50], spanDest.ToArray());

        ptrDest.Clear();
        Assert.True(mutSpan.TryCopyTo(ptrDest));
        Assert.Equal([10, 20, 30, 40, 50], ptrDest.ToArray());
        ptrDest.Clear();
        Assert.True(roSpan.TryCopyTo(ptrDest));
        Assert.Equal([10, 20, 30, 40, 50], ptrDest.ToArray());

        Assert.False(mutSpan.TryCopyTo(spanDest[..4]));
        Assert.False(roSpan.TryCopyTo(spanDest[..4]));
        Assert.False(mutSpan.TryCopyTo(ptrDest[..4]));
        Assert.False(roSpan.TryCopyTo(ptrDest[..4]));

        var shortManaged = new int[4];
        Assert.Throws<ArgumentException>(() => mutSpan.CopyTo(shortManaged.AsSpan()));
        Assert.Throws<ArgumentException>(() => roSpan.CopyTo(shortManaged.AsSpan()));
        Assert.Throws<ArgumentException>(() => mutSpan.CopyTo(ptrDest[..4]));
        Assert.Throws<ArgumentException>(() => roSpan.CopyTo(ptrDest[..4]));

        Assert.True(mutSpan.Equals((object)mutSpan));
        Assert.True(roSpan.Equals((object)roSpan));
        Assert.False(mutSpan.Equals((object?)null));
        Assert.False(roSpan.Equals((object)"invalid"));
        Assert.True(mutSpan != mutSpan[..2]);
        Assert.True(roSpan != roSpan[..2]);
        Assert.True(mutSpan != roSpan[..2]);
        Assert.True(roSpan != mutSpan[..2]);

        var sampleRoSpan = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer((nuint)0x2A), 123);
        var sampleMutSpan = PtrSpan.Create(Ptr<int>.FromPointer((nuint)0x2A), 123);
        Span<char> charBuf = stackalloc char[32];
        Span<byte> utf8Buf = stackalloc byte[32];

        Assert.True(sampleRoSpan.TryFormat(charBuf, out var cw));
        Assert.Equal("0x2A[123]", new string(charBuf[..cw]));
        Assert.True(sampleRoSpan.TryFormat(charBuf, out cw, "X4", CultureInfo.InvariantCulture));
        Assert.Equal("002A[123]", new string(charBuf[..cw]));
        Assert.False(sampleRoSpan.TryFormat(charBuf[..2], out cw));
        Assert.Equal(0, cw);
        Assert.False(sampleRoSpan.TryFormat(charBuf[..6], out cw));
        Assert.Equal(0, cw);
        Assert.False(sampleRoSpan.TryFormat(charBuf[..7], out cw));
        Assert.Equal(0, cw);

        Assert.True(sampleMutSpan.TryFormat(utf8Buf, out var bw, "X4", CultureInfo.InvariantCulture));
        Assert.Equal("002A[123]", Encoding.UTF8.GetString(utf8Buf[..bw]));
        Assert.False(sampleRoSpan.TryFormat(utf8Buf[..2], out bw));
        Assert.Equal(0, bw);
        Assert.False(sampleRoSpan.TryFormat(utf8Buf[..6], out bw));
        Assert.Equal(0, bw);
        Assert.False(sampleRoSpan.TryFormat(utf8Buf[..7], out bw));
        Assert.Equal(0, bw);

        using var scopedUtf8 = ScopedBuffer<byte>.FromSpan("PtrSpanUtf8"u8, stackalloc byte[16]);
        ReadOnlyUtf8StringView utf8View = scopedUtf8.AsPtrSpan().AsReadOnlyUtf8View();
        Assert.Equal("PtrSpanUtf8", utf8View.ToString());

        using var scopedUtf16 = ScopedBuffer<char>.FromSpan("PtrSpanUtf16", stackalloc char[16]);
        ReadOnlyUtf16StringView utf16View = scopedUtf16.AsPtrSpan().AsReadOnlyUtf16View();
        Assert.Equal("PtrSpanUtf16", utf16View.ToString());
    }

    [Fact]
    public static void Bool8AndBool32_SpanTryParseObjectCompareToTinyUtf8BuffersAndGenericInterfaces_CoverAllBranches()
    {
        Assert.True(Bool32.TryParse("True".AsSpan(), out var parsed32));
        Assert.Equal(Bool32.True, parsed32);

        Assert.True(Bool32.TryParse("false".AsSpan(), out parsed32));
        Assert.Equal(Bool32.False, parsed32);

        Assert.True(Bool32.TryParse(" \t\r\n\0tRuE\0 ".AsSpan(), out parsed32));
        Assert.Equal(Bool32.True, parsed32);

        Assert.True(Bool32.TryParse("\0  fAlSe \t\0".AsSpan(), out parsed32));
        Assert.Equal(Bool32.False, parsed32);

        parsed32 = Bool32.True;
        Assert.False(Bool32.TryParse(ReadOnlySpan<char>.Empty, out parsed32));
        Assert.Equal(Bool32.False, parsed32);

        parsed32 = Bool32.True;
        Assert.False(Bool32.TryParse("not_a_bool".AsSpan(), out parsed32));
        Assert.Equal(Bool32.False, parsed32);

        Assert.True(Bool8.TryParse(" \0True\0 ".AsSpan(), out var parsed8));
        Assert.Equal(Bool8.True, parsed8);
        Assert.True(Bool8.TryParse(" \0False\0 ".AsSpan(), out parsed8));
        Assert.Equal(Bool8.False, parsed8);

        Assert.True(Bool8.TryParse("True", out parsed8));
        Assert.Equal(Bool8.True, parsed8);
        Assert.True(Bool32.TryParse("False", out parsed32));
        Assert.Equal(Bool32.False, parsed32);

        Assert.Equal(1, Bool8.False.CompareTo((object?)null));
        Assert.True(Bool8.False.CompareTo((object)Bool8.True) < 0);
        Assert.Equal(0, Bool8.True.CompareTo((object)Bool8.FromRaw((byte)99)));
        Assert.True(Bool8.True.CompareTo((object)Bool8.False) > 0);
        Assert.Throws<ArgumentException>(() => _ = Bool8.True.CompareTo((object)Bool32.True));

        Assert.Equal(1, Bool32.False.CompareTo((object?)null));
        Assert.True(Bool32.False.CompareTo((object)Bool32.True) < 0);
        Assert.Equal(0, Bool32.True.CompareTo((object)Bool32.FromRaw(99u)));
        Assert.True(Bool32.True.CompareTo((object)Bool32.False) > 0);
        Assert.Throws<ArgumentException>(() => _ = Bool32.True.CompareTo((object)Bool8.True));

        var scratch = new byte[6];
        for (var len = 0; len <= 3; len++)
        {
            Assert.False(Bool8.True.TryFormat(scratch.AsSpan(0, len), out var bw));
            Assert.Equal(0, bw);
            Assert.False(Bool8.False.TryFormat(scratch.AsSpan(0, len), out bw));
            Assert.Equal(0, bw);
            Assert.False(Bool32.True.TryFormat(scratch.AsSpan(0, len), out bw));
            Assert.Equal(0, bw);
            Assert.False(Bool32.False.TryFormat(scratch.AsSpan(0, len), out bw));
            Assert.Equal(0, bw);
        }

        Assert.True(Bool8.True.TryFormat(scratch.AsSpan(0, 4), out var exactTrue8));
        Assert.Equal(4, exactTrue8);
        Assert.True(scratch.AsSpan(0, 4).SequenceEqual("True"u8));

        Array.Clear(scratch);
        Assert.True(Bool32.True.TryFormat(scratch.AsSpan(0, 4), out var exactTrue32));
        Assert.Equal(4, exactTrue32);
        Assert.True(scratch.AsSpan(0, 4).SequenceEqual("True"u8));

        Assert.False(Bool8.False.TryFormat(scratch.AsSpan(0, 4), out var shortFalse8));
        Assert.Equal(0, shortFalse8);
        Assert.False(Bool32.False.TryFormat(scratch.AsSpan(0, 4), out var shortFalse32));
        Assert.Equal(0, shortFalse32);

        Assert.True(Bool8.True.TryFormat(scratch.AsSpan(0, 5), out var fiveTrue8));
        Assert.Equal(4, fiveTrue8);
        Assert.True(scratch.AsSpan(0, 4).SequenceEqual("True"u8));

        Assert.True(Bool8.False.TryFormat(scratch.AsSpan(0, 5), out var fiveFalse8));
        Assert.Equal(5, fiveFalse8);
        Assert.True(scratch.AsSpan(0, 5).SequenceEqual("False"u8));

        Assert.True(Bool32.True.TryFormat(scratch.AsSpan(0, 5), out var fiveTrue32));
        Assert.Equal(4, fiveTrue32);
        Assert.True(scratch.AsSpan(0, 4).SequenceEqual("True"u8));

        Assert.True(Bool32.False.TryFormat(scratch.AsSpan(0, 5), out var fiveFalse32));
        Assert.Equal(5, fiveFalse32);
        Assert.True(scratch.AsSpan(0, 5).SequenceEqual("False"u8));

        VerifyBooleanGenericInterfaces(Bool8.True, Bool8.False);
        VerifyBooleanGenericInterfaces(Bool32.True, Bool32.False);
    }

    private static void VerifyPredefinedInlineBuffer<TBuffer>(int expectedLength)
        where TBuffer : unmanaged, IInlineBuffer<TBuffer, byte>
    {
        Assert.Equal(expectedLength, TBuffer.Length);
        Assert.Equal(expectedLength, Unsafe.SizeOf<TBuffer>());

        TBuffer buffer = default;
        for (var i = 0; i < expectedLength; i++)
        {
            TBuffer.GetItemRef(ref buffer, i) = (byte)('A' + (i % 26));
        }

        Assert.Equal((byte)'A', TBuffer.GetReadOnlyItemRef(in buffer, 0));
        Assert.Equal((byte)('A' + ((expectedLength - 1) % 26)), TBuffer.GetReadOnlyItemRef(in buffer, expectedLength - 1));

        var fullMut = TBuffer.AsSpan(ref buffer, expectedLength);
        Assert.Equal(expectedLength, fullMut.Length);

        var tailMut = TBuffer.AsSpan(ref buffer, 1, expectedLength - 1);
        tailMut[0] = (byte)'Z';
        Assert.Equal((byte)'Z', TBuffer.GetReadOnlyItemRef(in buffer, 1));

        var fullRo = TBuffer.AsReadOnlySpan(in buffer, expectedLength);
        Assert.Equal(expectedLength, fullRo.Length);
        Assert.Equal((byte)'Z', TBuffer.AsReadOnlySpan(in buffer, 1, expectedLength - 1)[0]);

        var mutUtf8 = buffer.AsUtf8View();
        Assert.Equal(expectedLength, mutUtf8.Length);
        mutUtf8[0] = (byte)'X';
        Assert.Equal("XZ", buffer.AsUtf8View(2).ToString());
        Assert.Equal(expectedLength, buffer.AsReadOnlyUtf8View().Length);
        Assert.Equal("XZ", buffer.AsReadOnlyUtf8View(2).ToString());
        Assert.Equal(expectedLength, buffer.AsNullTerminatedUtf8View().Length);

        TBuffer.GetItemRef(ref buffer, 1) = 0;
        Assert.Equal("X", buffer.AsNullTerminatedUtf8View().ToString());

        var identical = buffer;
        Assert.True(TBuffer.AsReadOnlySpan(in buffer, expectedLength).SequenceEqual(TBuffer.AsReadOnlySpan(in identical, expectedLength)));
        Assert.Throws<NotSupportedException>(() => _ = buffer.Equals((object)identical));
        Assert.Throws<NotSupportedException>(() => _ = buffer.GetHashCode());
        Assert.Equal($"InlineBuffer{expectedLength}<Byte>[{expectedLength}]", buffer.ToString());
    }

    private static void ExerciseInlineBuffer2()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer2<byte>>(2);

        var pattern = CreatePatternBytes(2);
        var emptyFromSpan = InlineBuffer2<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer2<byte>.FromSpan([7]);
        var buf = InlineBuffer2<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer2<byte>([]);
        var partialCtor = new InlineBuffer2<byte>([7]);
        var same = new InlineBuffer2<byte>(pattern);

        Assert.Equal(2, InlineBuffer2<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[1]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[1]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[1]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer2<byte>.FromSpan(new byte[3]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer2<byte>(new byte[3]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer2<Byte>[2]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(2, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[2];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..1]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(55, sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[1]);

        var utf8Buf = InlineBuffer2<byte>.FromSpan("A\0"u8);
        var utf16Buf = InlineBuffer2<char>.FromSpan("W\0");
        VerifyInViews2(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews2(in InlineBuffer2<byte> utf8, in InlineBuffer2<char> utf16)
    {
        Assert.Equal(2, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("A", utf8.AsReadOnlyUtf8View(1).ToString());
        Assert.Equal("A", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(2, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("W", utf16.AsReadOnlyUtf16View(1).ToString());
        Assert.Equal("W", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer4()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer4<byte>>(4);

        var pattern = CreatePatternBytes(4);
        var emptyFromSpan = InlineBuffer4<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer4<byte>.FromSpan([7]);
        var buf = InlineBuffer4<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer4<byte>([]);
        var partialCtor = new InlineBuffer4<byte>([7]);
        var same = new InlineBuffer4<byte>(pattern);

        Assert.Equal(4, InlineBuffer4<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[3]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[3]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[3]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer4<byte>.FromSpan(new byte[5]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer4<byte>(new byte[5]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer4<Byte>[4]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(4, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[4];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..3]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (2 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[3]);

        var utf8Buf = InlineBuffer4<byte>.FromSpan("AB\0"u8);
        var utf16Buf = InlineBuffer4<char>.FromSpan("WX\0");
        VerifyInViews4(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews4(in InlineBuffer4<byte> utf8, in InlineBuffer4<char> utf16)
    {
        Assert.Equal(4, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("AB", utf8.AsReadOnlyUtf8View(2).ToString());
        Assert.Equal("AB", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(4, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("WX", utf16.AsReadOnlyUtf16View(2).ToString());
        Assert.Equal("WX", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer8()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer8<byte>>(8);

        var pattern = CreatePatternBytes(8);
        var emptyFromSpan = InlineBuffer8<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer8<byte>.FromSpan([7]);
        var buf = InlineBuffer8<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer8<byte>([]);
        var partialCtor = new InlineBuffer8<byte>([7]);
        var same = new InlineBuffer8<byte>(pattern);

        Assert.Equal(8, InlineBuffer8<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[7]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[7]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[7]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer8<byte>.FromSpan(new byte[9]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer8<byte>(new byte[9]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer8<Byte>[8]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(8, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[8];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..7]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (6 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[7]);

        var utf8Buf = InlineBuffer8<byte>.FromSpan("ABC\0"u8);
        var utf16Buf = InlineBuffer8<char>.FromSpan("WXY\0");
        VerifyInViews8(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews8(in InlineBuffer8<byte> utf8, in InlineBuffer8<char> utf16)
    {
        Assert.Equal(8, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("ABC", utf8.AsReadOnlyUtf8View(3).ToString());
        Assert.Equal("ABC", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(8, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("WXY", utf16.AsReadOnlyUtf16View(3).ToString());
        Assert.Equal("WXY", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer16()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer16<byte>>(16);

        var pattern = CreatePatternBytes(16);
        var emptyFromSpan = InlineBuffer16<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer16<byte>.FromSpan([7]);
        var buf = InlineBuffer16<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer16<byte>([]);
        var partialCtor = new InlineBuffer16<byte>([7]);
        var same = new InlineBuffer16<byte>(pattern);

        Assert.Equal(16, InlineBuffer16<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[15]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[15]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[15]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer16<byte>.FromSpan(new byte[17]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer16<byte>(new byte[17]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer16<Byte>[16]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(16, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[16];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..15]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (14 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[15]);

        var utf8Buf = InlineBuffer16<byte>.FromSpan("ABCD\0"u8);
        var utf16Buf = InlineBuffer16<char>.FromSpan("WXYZ\0");
        VerifyInViews16(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews16(in InlineBuffer16<byte> utf8, in InlineBuffer16<char> utf16)
    {
        Assert.Equal(16, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("ABCD", utf8.AsReadOnlyUtf8View(4).ToString());
        Assert.Equal("ABCD", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(16, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("WXYZ", utf16.AsReadOnlyUtf16View(4).ToString());
        Assert.Equal("WXYZ", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer32()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer32<byte>>(32);

        var pattern = CreatePatternBytes(32);
        var emptyFromSpan = InlineBuffer32<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer32<byte>.FromSpan([7]);
        var buf = InlineBuffer32<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer32<byte>([]);
        var partialCtor = new InlineBuffer32<byte>([7]);
        var same = new InlineBuffer32<byte>(pattern);

        Assert.Equal(32, InlineBuffer32<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[31]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[31]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[31]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer32<byte>.FromSpan(new byte[33]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer32<byte>(new byte[33]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer32<Byte>[32]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(32, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[32];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..31]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (30 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[31]);

        var utf8Buf = InlineBuffer32<byte>.FromSpan("Buf32\0"u8);
        var utf16Buf = InlineBuffer32<char>.FromSpan("Wide32\0");
        VerifyInViews32(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews32(in InlineBuffer32<byte> utf8, in InlineBuffer32<char> utf16)
    {
        Assert.Equal(32, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("Buf32", utf8.AsReadOnlyUtf8View(5).ToString());
        Assert.Equal("Buf32", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(32, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("Wide32", utf16.AsReadOnlyUtf16View(6).ToString());
        Assert.Equal("Wide32", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer64()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer64<byte>>(64);

        var pattern = CreatePatternBytes(64);
        var emptyFromSpan = InlineBuffer64<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer64<byte>.FromSpan([7]);
        var buf = InlineBuffer64<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer64<byte>([]);
        var partialCtor = new InlineBuffer64<byte>([7]);
        var same = new InlineBuffer64<byte>(pattern);

        Assert.Equal(64, InlineBuffer64<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[63]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[63]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[63]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer64<byte>.FromSpan(new byte[65]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer64<byte>(new byte[65]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer64<Byte>[64]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(64, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[64];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..63]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (62 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[63]);

        var utf8Buf = InlineBuffer64<byte>.FromSpan("Buf64\0"u8);
        var utf16Buf = InlineBuffer64<char>.FromSpan("Wide64\0");
        VerifyInViews64(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews64(in InlineBuffer64<byte> utf8, in InlineBuffer64<char> utf16)
    {
        Assert.Equal(64, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("Buf64", utf8.AsReadOnlyUtf8View(5).ToString());
        Assert.Equal("Buf64", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(64, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("Wide64", utf16.AsReadOnlyUtf16View(6).ToString());
        Assert.Equal("Wide64", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer128()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer128<byte>>(128);

        var pattern = CreatePatternBytes(128);
        var emptyFromSpan = InlineBuffer128<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer128<byte>.FromSpan([7]);
        var buf = InlineBuffer128<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer128<byte>([]);
        var partialCtor = new InlineBuffer128<byte>([7]);
        var same = new InlineBuffer128<byte>(pattern);

        Assert.Equal(128, InlineBuffer128<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[127]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[127]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[127]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer128<byte>.FromSpan(new byte[129]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer128<byte>(new byte[129]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer128<Byte>[128]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(128, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[128];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..127]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (126 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[127]);

        var utf8Buf = InlineBuffer128<byte>.FromSpan("Buf128\0"u8);
        var utf16Buf = InlineBuffer128<char>.FromSpan("Wide128\0");
        VerifyInViews128(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews128(in InlineBuffer128<byte> utf8, in InlineBuffer128<char> utf16)
    {
        Assert.Equal(128, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("Buf128", utf8.AsReadOnlyUtf8View(6).ToString());
        Assert.Equal("Buf128", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(128, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("Wide128", utf16.AsReadOnlyUtf16View(7).ToString());
        Assert.Equal("Wide128", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static void ExerciseInlineBuffer256()
    {
        VerifyPredefinedInlineBuffer<InlineBuffer256<byte>>(256);

        var pattern = CreatePatternBytes(256);
        var emptyFromSpan = InlineBuffer256<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer256<byte>.FromSpan([7]);
        var buf = InlineBuffer256<byte>.FromSpan(pattern);
        var emptyCtor = new InlineBuffer256<byte>([]);
        var partialCtor = new InlineBuffer256<byte>([7]);
        var same = new InlineBuffer256<byte>(pattern);

        Assert.Equal(256, InlineBuffer256<byte>.Length);
        Assert.Equal((byte)0, emptyFromSpan[0]);
        Assert.Equal((byte)0, emptyCtor[255]);
        Assert.Equal((byte)7, partialFromSpan[0]);
        Assert.Equal((byte)0, partialFromSpan[255]);
        Assert.Equal((byte)7, partialCtor[0]);
        Assert.Equal((byte)0, partialCtor[255]);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer256<byte>.FromSpan(new byte[257]));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer256<byte>(new byte[257]));

        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));
        Assert.False(buf.AsReadOnlySpan().SequenceEqual(emptyFromSpan.AsReadOnlySpan()));
        Assert.Equal("InlineBuffer256<Byte>[256]", buf.ToString());
        Assert.Equal(pattern, buf.ToArray());

        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal(256, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);

        Span<byte> copyDst = stackalloc byte[256];
        buf.CopyTo(copyDst);
        Assert.Equal((byte)33, copyDst[0]);
        Assert.True(buf.TryCopyTo(copyDst));
        Assert.False(buf.TryCopyTo(copyDst[..255]));

        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        Assert.Equal(33 + 22 + (254 * 5), sum);
        buf.Clear();
        Assert.Equal((byte)0, buf[0]);
        Assert.Equal((byte)0, buf[255]);

        var utf8Buf = InlineBuffer256<byte>.FromSpan("Buf256\0"u8);
        var utf16Buf = InlineBuffer256<char>.FromSpan("Wide256\0");
        VerifyInViews256(in utf8Buf, in utf16Buf);
    }

    private static void VerifyInViews256(in InlineBuffer256<byte> utf8, in InlineBuffer256<char> utf16)
    {
        Assert.Equal(256, utf8.AsReadOnlyUtf8View().Length);
        Assert.Equal("Buf256", utf8.AsReadOnlyUtf8View(6).ToString());
        Assert.Equal("Buf256", utf8.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(256, utf16.AsReadOnlyUtf16View().Length);
        Assert.Equal("Wide256", utf16.AsReadOnlyUtf16View(7).ToString());
        Assert.Equal("Wide256", utf16.AsNullTerminatedUtf16View().ToString());
    }

    private static byte[] CreatePatternBytes(int length)
    {
        var result = new byte[length];
        for (var i = 0; i < length; i++)
        {
            result[i] = (byte)((i % 200) + 1);
        }

        return result;
    }

    private static void AssertOperatorTrueAndFalse(
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] Type pointerType,
        object nonNullInstance,
        object nullInstance)
    {
        var opTrue = pointerType.GetMethod("op_True", BindingFlags.Public | BindingFlags.Static)!;
        var opFalse = pointerType.GetMethod("op_False", BindingFlags.Public | BindingFlags.Static)!;

        Assert.True((bool)opTrue.Invoke(null, [nonNullInstance])!);
        Assert.False((bool)opTrue.Invoke(null, [nullInstance])!);
        Assert.False((bool)opFalse.Invoke(null, [nonNullInstance])!);
        Assert.True((bool)opFalse.Invoke(null, [nullInstance])!);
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

    private static void VerifyBooleanGenericInterfaces<TBool>(TBool trueValue, TBool falseValue)
        where TBool : struct, IEquatable<TBool>, IFormattable, ISpanFormattable, IUtf8SpanFormattable, IParsable<TBool>, ISpanParsable<TBool>, IUtf8SpanParsable<TBool>
    {
        Assert.Equal("True", FormatViaFormattable(trueValue, null, CultureInfo.InvariantCulture));
        Assert.Equal("False", FormatViaFormattable(falseValue, "G", CultureInfo.InvariantCulture));

        Span<char> chars = stackalloc char[8];
        Assert.True(TryFormatCharsViaInterface(trueValue, chars, out var cw));
        Assert.Equal("True", new string(chars[..cw]));
        Assert.False(TryFormatCharsViaInterface(falseValue, chars[..4], out cw));
        Assert.Equal(0, cw);

        Span<byte> utf8 = stackalloc byte[8];
        Assert.True(TryFormatUtf8ViaInterface(falseValue, utf8, out var bw));
        Assert.Equal("False", Encoding.UTF8.GetString(utf8[..bw]));
        Assert.False(TryFormatUtf8ViaInterface(trueValue, utf8[..3], out bw));
        Assert.Equal(0, bw);

        Assert.Equal(trueValue, ParseStringViaInterface<TBool>("True", CultureInfo.InvariantCulture));
        Assert.Equal(falseValue, ParseStringViaInterface<TBool>("False", CultureInfo.InvariantCulture));
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringViaInterface<TBool>(null!, CultureInfo.InvariantCulture));
        Assert.Throws<FormatException>(() => _ = ParseStringViaInterface<TBool>("invalid", CultureInfo.InvariantCulture));

        Assert.True(TryParseStringViaInterface<TBool>("true", CultureInfo.InvariantCulture, out var parsedStr));
        Assert.Equal(trueValue, parsedStr);
        Assert.True(TryParseStringViaInterface<TBool>("false", CultureInfo.InvariantCulture, out parsedStr));
        Assert.Equal(falseValue, parsedStr);
        Assert.False(TryParseStringViaInterface<TBool>(null, CultureInfo.InvariantCulture, out parsedStr));
        Assert.Equal(falseValue, parsedStr);
        Assert.False(TryParseStringViaInterface<TBool>("bad", CultureInfo.InvariantCulture, out parsedStr));
        Assert.Equal(falseValue, parsedStr);

        Assert.Equal(trueValue, ParseSpanViaInterface<TBool>(" true ".AsSpan(), CultureInfo.InvariantCulture));
        Assert.Equal(falseValue, ParseSpanViaInterface<TBool>(" false ".AsSpan(), CultureInfo.InvariantCulture));
        Assert.Throws<FormatException>(() => _ = ParseSpanViaInterface<TBool>("bad".AsSpan(), CultureInfo.InvariantCulture));

        Assert.True(TryParseSpanViaInterface<TBool>(" True\0 ".AsSpan(), CultureInfo.InvariantCulture, out var parsedSpan));
        Assert.Equal(trueValue, parsedSpan);
        Assert.True(TryParseSpanViaInterface<TBool>(" False\0 ".AsSpan(), CultureInfo.InvariantCulture, out parsedSpan));
        Assert.Equal(falseValue, parsedSpan);
        Assert.False(TryParseSpanViaInterface<TBool>("bad".AsSpan(), CultureInfo.InvariantCulture, out parsedSpan));
        Assert.Equal(falseValue, parsedSpan);

        Assert.Equal(trueValue, ParseUtf8ViaInterface<TBool>(" True\0"u8, CultureInfo.InvariantCulture));
        Assert.Equal(falseValue, ParseUtf8ViaInterface<TBool>(" False\0"u8, CultureInfo.InvariantCulture));
        Assert.Throws<FormatException>(() => _ = ParseUtf8ViaInterface<TBool>("bad"u8, CultureInfo.InvariantCulture));

        Assert.True(TryParseUtf8ViaInterface<TBool>(" true\0"u8, CultureInfo.InvariantCulture, out var parsedUtf8));
        Assert.Equal(trueValue, parsedUtf8);
        Assert.True(TryParseUtf8ViaInterface<TBool>(" false\0"u8, CultureInfo.InvariantCulture, out parsedUtf8));
        Assert.Equal(falseValue, parsedUtf8);
        Assert.False(TryParseUtf8ViaInterface<TBool>("bad"u8, CultureInfo.InvariantCulture, out parsedUtf8));
        Assert.Equal(falseValue, parsedUtf8);
    }

    private static string FormatViaFormattable<T>(T value, string? format, IFormatProvider? provider) where T : struct, IFormattable => value.ToString(format, provider);

    private static bool TryFormatCharsViaInterface<T>(T value, Span<char> destination, out int charsWritten) where T : struct, ISpanFormattable => value.TryFormat(destination, out charsWritten, default, CultureInfo.InvariantCulture);

    private static bool TryFormatUtf8ViaInterface<T>(T value, Span<byte> utf8Destination, out int bytesWritten) where T : struct, IUtf8SpanFormattable => value.TryFormat(utf8Destination, out bytesWritten, default, CultureInfo.InvariantCulture);

    private static T ParseStringViaInterface<T>(string value, IFormatProvider? provider) where T : struct, IParsable<T> => T.Parse(value, provider);

    private static bool TryParseStringViaInterface<T>(string? value, IFormatProvider? provider, out T result) where T : struct, IParsable<T> => T.TryParse(value, provider, out result);

    private static T ParseSpanViaInterface<T>(ReadOnlySpan<char> value, IFormatProvider? provider) where T : struct, ISpanParsable<T> => T.Parse(value, provider);

    private static bool TryParseSpanViaInterface<T>(ReadOnlySpan<char> value, IFormatProvider? provider, out T result) where T : struct, ISpanParsable<T> => T.TryParse(value, provider, out result);

    private static T ParseUtf8ViaInterface<T>(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider) where T : struct, IUtf8SpanParsable<T> => T.Parse(utf8Text, provider);

    private static bool TryParseUtf8ViaInterface<T>(ReadOnlySpan<byte> utf8Text, IFormatProvider? provider, out T result) where T : struct, IUtf8SpanParsable<T> => T.TryParse(utf8Text, provider, out result);
}
