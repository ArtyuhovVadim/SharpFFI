using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Generators.Tests;

[InlineList(8)]
public partial struct SmallVec8<TElement>;

[InlineList(4)]
public partial struct TypeParamBufferCollisionVec<Buffer>;

[InlineList(32)]
public partial struct InlineBuilder32<T>;

public sealed class InlineListGeneratedTests
{
    private static void AppendAndDoubleViaInterface<TList>(ref TList list, int extra)
        where TList : struct, IInlineList<TList, int>
    {
        TList.AsView(ref list).Append(extra);
        foreach (ref var item in TList.AsSpan(ref list))
        {
            item *= 2;
        }
    }

    private static unsafe int VerifyZeroCopyGenericRead<TList>(in TList list, int* expectedBasePtr, int expectedCount)
        where TList : struct, IInlineList<TList, int>
    {
        Assert.Equal(expectedCount, TList.GetCount(in list));
        var span = TList.AsReadOnlySpan(in list);
        Assert.Equal(expectedCount, span.Length);
        Assert.Equal((nint)expectedBasePtr, (nint)Unsafe.AsPointer(in span[0]));

        var sum = 0;
        foreach (var item in span)
        {
            sum += item;
        }

        return sum;
    }

    [Fact]
    public void CapacityAndSizeOf_GeneratedInlineLists_MatchSequentialCountAndStorageLayout()
    {
        // Arrange & Act
        var smallVecCapacity = SmallVec8<int>.Capacity;
        var smallVecSize = Unsafe.SizeOf<SmallVec8<int>>();
        var handleVecSize = Unsafe.SizeOf<TypeParamBufferCollisionVec<GlTexture>>();

        // Assert
        Assert.Equal(8, smallVecCapacity);
        Assert.Equal(sizeof(int) + (8 * sizeof(int)), smallVecSize);
        Assert.Equal(sizeof(int) + (4 * sizeof(uint)), handleVecSize);
    }

    [Fact]
    public void EmptyAndFromSpan_InitialState_ExposeExpectedCountsAndFlags()
    {
        // Arrange & Act
        var empty = SmallVec8<int>.Empty;
        var populated = SmallVec8<int>.FromSpan([10, 20, 30]);

        // Assert
        Assert.Equal(0, empty.Count);
        Assert.True(empty.IsEmpty);
        Assert.False(empty.IsFull);
        Assert.Equal(8, empty.RemainingCapacity);
        Assert.Equal(3, populated.Count);
        Assert.Equal(5, populated.RemainingCapacity);
        Assert.False(populated.IsEmpty);
        Assert.False(populated.IsFull);
    }

    [Fact]
    public void AppendTryAppendAndAppendUninitialized_UpToCapacity_RespectCapacityBoundary()
    {
        // Arrange
        var list = SmallVec8<int>.FromSpan([1, 2]);

        // Act
        list.Append() = 3;
        list.Append(4);
        list.Append([5, 6]);
        var fitsSpan = list.TryAppend([7, 8]);
        var rejectedSingle = list.TryAppend(500);
        var rejectedSpan = list.TryAppend([500]);
        var nested = NativeListInterop.PacketBatch.BatchIds<int>.FromSpan([5, 6, 7]);
        nested.AppendUninitialized(2).Fill(9);

        // Assert
        Assert.True(fitsSpan);
        Assert.True(list.IsFull);
        Assert.False(rejectedSingle);
        Assert.False(rejectedSpan);
        Assert.Equal([1, 2, 3, 4, 5, 6, 7, 8], list.ToArray());
        Assert.Equal([5, 6, 7, 9, 9], nested.ToArray());
    }

    [Fact]
    public void Insert_SelfAliasingElementAndOverlappingSlice_PreservesSourceElements()
    {
        // Arrange
        var list = SmallVec8<int>.FromSpan([10, 20, 30]);

        // Act
        list.Insert(0, in list[2]);
        list.Insert(1, list.AsReadOnlySpan(1, 2));

        // Assert
        Assert.Equal([30, 10, 20, 10, 20, 30], list.ToArray());
    }

    [Fact]
    public void IndexersPeekAndGetMutRef_ReadAndMutateAtOffsetsAndRanges()
    {
        // Arrange
        var list = SmallVec8<int>.FromSpan([30, 10, 20, 10, 20, 30]);

        // Act
        var lastBefore = list.Peek();
        var secondLast = list.Peek(1);
        list.PeekMut() = 99;
        list.GetMutRef(0) = 77;
        var tryPeekLastOk = list.TryPeek(out var lastAfter);
        var tryPeekOffsetOk = list.TryPeek(2, out var thirdFromEnd);

        // Assert
        Assert.Equal(30, lastBefore);
        Assert.Equal(20, secondLast);
        Assert.Equal(99, list[^1]);
        Assert.Equal(77, list[0]);
        Assert.Equal([10, 20, 10], list[1..4].ToArray());
        Assert.True(tryPeekLastOk);
        Assert.Equal(99, lastAfter);
        Assert.True(tryPeekOffsetOk);
        Assert.Equal(10, thirdFromEnd);
    }

    [Fact]
    public void PopAndTryPop_SingleAndBatch_ShrinkActiveSpanAndIgnoreStaleTrailingSlots()
    {
        // Arrange
        var list = new SmallVec8<int>([77, 10, 20, 99, 1, 2, 3]);
        var expected = new SmallVec8<int>([77, 10, 20, 99]);

        // Act
        var poppedSingle = list.Pop();
        var tryPopOk = list.TryPop(out var tryPopped);
        list.Pop(1);

        // Assert
        Assert.Equal(3, poppedSingle);
        Assert.True(tryPopOk);
        Assert.Equal(2, tryPopped);
        Assert.True(list.AsReadOnlySpan().SequenceEqual(expected.AsReadOnlySpan()));
    }

    [Fact]
    public void RemoveSwapRemoveAtRemoveRangeAndClear_ReferenceTypeElements_HandleSelfSwapAndEmptyPop()
    {
        // Arrange
        var list = new SmallVec8<string>(["a", "b", "c", "d", "e"]);

        // Act
        var selfSwapped = list.RemoveSwap(4);
        var headSwapped = list.RemoveSwap(0);
        list.RemoveAt(0);
        list.RemoveRange(0, 1);
        var remainingBeforeClear = list.ToArray();
        list.Clear();
        var popOnEmpty = list.TryPop(out var none);

        // Assert
        Assert.Equal("e", selfSwapped);
        Assert.Equal("a", headSwapped);
        Assert.Equal(["c"], remainingBeforeClear);
        Assert.True(list.IsEmpty);
        Assert.False(popOnEmpty);
        Assert.Null(none);
    }

    [Fact]
    public void SpanProjectionsCopyAndForeach_PopulatedList_SliceCopyAndEnumerateActiveItems()
    {
        // Arrange
        var list = new SmallVec8<int>([10, 20, 30, 40, 50]);
        Span<int> fullDst = stackalloc int[5];
        Span<int> shortDst = stackalloc int[2];
        var enumerated = new List<int>();

        // Act
        list.AsSpan(1, 2)[0] = 25;
        list.AsSpan(3)[1] = 55;
        list.CopyTo(fullDst);
        var fits = list.TryCopyTo(fullDst);
        var rejected = list.TryCopyTo(shortDst);
        foreach (var item in list)
        {
            enumerated.Add(item);
        }

        // Assert
        Assert.Equal([30, 40, 55], list.AsReadOnlySpan(2).ToArray());
        Assert.Equal([25, 30], list.AsReadOnlySpan(1, 2).ToArray());
        Assert.True(fits);
        Assert.False(rejected);
        Assert.Equal([10, 25, 30, 40, 55], fullDst.ToArray());
        Assert.Equal([10, 25, 30, 40, 55], enumerated);
    }

    [Fact]
    public void AsView_AppendingThroughInlineListView_MutatesOwnerAndConvertsToSpans()
    {
        // Arrange
        var list = new SmallVec8<int>([77, 10, 20, 99]);

        // Act
        InlineListView<int> view = list.AsView();
        view.Append(123);
        Span<int> viewSpan = view;
        ReadOnlySpan<int> viewRoSpan = view;

        // Assert
        Assert.Equal(5, viewSpan.Length);
        Assert.Equal(123, viewRoSpan[^1]);
        Assert.Equal(5, list.Count);
        Assert.Equal(123, list.Peek());
    }

    [Fact]
    public void ToString_TopLevelTypeParamCollisionAndNestedLists_FormatsDisplayNameCountAndCapacity()
    {
        // Arrange
        var ints = new SmallVec8<int>([1, 2, 3, 4, 5]);
        var textures = new TypeParamBufferCollisionVec<GlTexture>([new GlTexture(10), new GlTexture(20), new GlTexture(30)]);
        var nested = NativeListInterop.PacketBatch.BatchIds<int>.FromSpan([5, 6, 7, 9, 9]);

        // Act
        var intsText = ints.ToString();
        var texturesText = textures.ToString();
        var nestedText = nested.ToString();

        // Assert
        Assert.Equal("SmallVec8<Int32>[5/8]", intsText);
        Assert.Equal("TypeParamBufferCollisionVec<GlTexture>[3/4]", texturesText);
        Assert.Equal("BatchIds<Int32>[5/6]", nestedText);
    }

    [Fact]
    public unsafe void GetPinnableReference_FixedOnHandleInlineList_PinsElementsContiguously()
    {
        // Arrange
        var textures = new TypeParamBufferCollisionVec<GlTexture>([new GlTexture(10), new GlTexture(20)]);
        textures.Append(new GlTexture(30));

        // Act & Assert
        fixed (GlTexture* ptr = textures)
        {
            Assert.Equal(new GlTexture(10), ptr[0]);
            Assert.Equal(new GlTexture(20), ptr[1]);
            Assert.Equal(new GlTexture(30), ptr[2]);
        }
    }

    [Fact]
    public unsafe void IInlineListStaticAbstractDispatch_RuntimeAndGeneratedLists_ReadZeroCopyAndMutateByRef()
    {
        // Arrange
        var runtimeList = InlineList<int, InlineBuffer8<int>>.FromSpan([1, 2, 3, 4]);
        runtimeList.Pop();
        var generatedList = new SmallVec8<int>([5, 15]);

        // Act
        int runtimeSum;
        fixed (int* runtimePtr = runtimeList)
        {
            runtimeSum = VerifyZeroCopyGenericRead(in runtimeList, runtimePtr, expectedCount: 3);
        }

        AppendAndDoubleViaInterface(ref runtimeList, 10);

        int generatedSum;
        fixed (int* genPtr = generatedList)
        {
            generatedSum = VerifyZeroCopyGenericRead(in generatedList, genPtr, expectedCount: 2);
        }

        AppendAndDoubleViaInterface(ref generatedList, 25);

        // Assert
        Assert.Equal(6, runtimeSum);
        Assert.Equal([2, 4, 6, 20], runtimeList.ToArray());
        Assert.Equal(20, generatedSum);
        Assert.Equal([10, 30, 50], generatedList.ToArray());
    }

    [Fact]
    public void StringViewExtensions_ByteAndCharInlineLists_ExposeMutableAndReadOnlyViews()
    {
        // Arrange
        var utf8Vec = SmallVec8<byte>.FromSpan("Rust"u8);
        var utf16Vec = SmallVec8<char>.FromSpan("Wide");
        var utf8Builder = InlineBuilder32<byte>.FromSpan("ViewTest"u8);
        var utf16Builder = InlineBuilder32<char>.FromSpan("WideView");

        // Act
        utf8Vec.AsUtf8View()[0] = (byte)'D';
        utf16Vec.AsUtf16View()[0] = 'T';
        utf8Builder.AsUtf8View()[0] = (byte)'v';
        utf16Builder.AsUtf16View()[0] = 'w';
        ref readonly var roUtf8Vec = ref utf8Vec;
        ref readonly var roUtf16Vec = ref utf16Vec;

        // Assert
        Assert.Equal("Dust", roUtf8Vec.AsReadOnlyUtf8View().ToString());
        Assert.Equal("Tide", roUtf16Vec.AsReadOnlyUtf16View().ToString());
        Assert.Equal("viewTest", utf8Builder.AsReadOnlyUtf8View().ToString());
        Assert.Equal("wideView", utf16Builder.AsReadOnlyUtf16View().ToString());
    }
}

internal static partial class NativeListInterop
{
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial void MockSubmitTextures(
        TypeParamBufferCollisionVec<GlTexture> textures,
        PacketBatch.BatchIds<int> ids,
        Span<SmallVec8<int>> batchLists);

    internal partial struct PacketBatch
    {
        [InlineList(6)]
        public partial struct BatchIds<T>;
    }
}
