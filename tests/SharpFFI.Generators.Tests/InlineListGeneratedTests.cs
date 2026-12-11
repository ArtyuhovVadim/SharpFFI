using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Generators.Tests;

[InlineList(8)]
public partial struct SmallVec8<TElement>;

// Regression: type parameter named 'Buffer' must not collide with internal storage struct
[InlineList(4)]
public partial struct TypeParamBufferCollisionVec<Buffer>;

internal static partial class NativeListInterop
{
    internal partial struct PacketBatch
    {
        [InlineList(6)]
        public partial struct BatchIds<T>;
    }

    // Compile-time verification that closed generic [InlineList] facade structs are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial void MockSubmitTextures(
        TypeParamBufferCollisionVec<GlTexture> textures,
        PacketBatch.BatchIds<int> ids,
        Span<SmallVec8<int>> batchLists);
}

public class InlineListGeneratedTests
{
    [Fact]
    public void GenericInlineList_SupportsFullApiParityAndFixesAllLegacyBugs()
    {
        Assert.Equal(8, SmallVec8<int>.Capacity);
        Assert.Equal(sizeof(int) + (8 * sizeof(int)), Unsafe.SizeOf<SmallVec8<int>>());

        var list = SmallVec8<int>.FromSpan([10, 20, 30]);
        Assert.Equal(3, list.Count);
        Assert.Equal(5, list.RemainingCapacity);
        Assert.False(list.IsEmpty);
        Assert.False(list.IsFull);

        // Bug fix 1: Self-aliasing Insert(int, scoped in T)
        list.Insert(0, in list[2]);
        Assert.Equal([30, 10, 20, 30], list.ToArray());

        // Bug fix 2: Self-overlapping slice Insert(int, ReadOnlySpan<T>)
        list.Insert(1, list.AsReadOnlySpan(1, 2));
        Assert.Equal([30, 10, 20, 10, 20, 30], list.ToArray());

        // Peek / PeekMut / TryPeek / GetMutRef / ^index / Range a..b / AsSpan(start, length)
        Assert.Equal(30, list.Peek());
        Assert.Equal(20, list.Peek(1));
        list.PeekMut() = 99;
        Assert.Equal(99, list[^1]);
        Assert.Equal([10, 20, 10], list[1..4].ToArray());
        Assert.Equal([20, 99], list.AsReadOnlySpan(4).ToArray());
        Assert.Equal([10, 20], list.AsSpan(1, 2).ToArray());

        list.GetMutRef(0) = 77;
        Assert.Equal(77, list[0]);

        Assert.True(list.TryPeek(out var last));
        Assert.Equal(99, last);

        // TryAppend & capacity boundary
        Assert.True(list.TryAppend([1, 2]));
        Assert.True(list.IsFull);
        Assert.False(list.TryAppend(500));
        Assert.False(list.TryAppend([500]));

        // Pop / TryPop / RemoveRange / RemoveSwap
        Assert.Equal(2, list.Pop());
        Assert.True(list.TryPop(out var popped));
        Assert.Equal(1, popped);

        list.RemoveRange(1, 2);
        Assert.Equal([77, 10, 20, 99], list.ToArray());

        // Active span SequenceEqual ignores stale popped slots
        var cleanSame = new SmallVec8<int>([77, 10, 20, 99]);
        Assert.True(list.AsReadOnlySpan().SequenceEqual(cleanSame.AsReadOnlySpan()));

        // AsView() mutates underlying list directly and implicitly converts to Span / ReadOnlySpan
        InlineListView<int> view = list.AsView();
        view.Append(123);
        Span<int> viewSpan = view;
        ReadOnlySpan<int> viewRoSpan = view;
        Assert.Equal(5, viewSpan.Length);
        Assert.Equal(123, viewRoSpan[^1]);
        Assert.Equal(5, list.Count);
        Assert.Equal(123, list.Peek());

        Assert.Equal("SmallVec8<Int32>[5/8]", list.ToString());

        // Generic SmallVec8<byte/char> supports AsUtf8View / AsUtf16View on both mutable and ref readonly receivers
        var utf8Vec = SmallVec8<byte>.FromSpan("Rust"u8);
        utf8Vec.AsUtf8View()[0] = (byte)'D';
        ref readonly var roUtf8Vec = ref utf8Vec;
        Assert.Equal("Dust", roUtf8Vec.AsReadOnlyUtf8View().ToString());

        var utf16Vec = SmallVec8<char>.FromSpan("Wide");
        utf16Vec.AsUtf16View()[0] = 'T';
        ref readonly var roUtf16Vec = ref utf16Vec;
        Assert.Equal("Tide", roUtf16Vec.AsReadOnlyUtf16View().ToString());
    }

    [Fact]
    public void ReferenceTypeInlineList_ClearsUnusedAndRemovedSlotsSafely()
    {
        var list = new SmallVec8<string>(["a", "b", "c", "d"]);
        Assert.Equal("d", list.RemoveSwap(3)); // index == lastIndex self-swap edge case
        Assert.Equal("a", list.RemoveSwap(0));
        Assert.Equal(["c", "b"], list.ToArray());

        list.RemoveAt(0);
        Assert.Equal(["b"], list.ToArray());

        list.Clear();
        Assert.True(list.IsEmpty);
        Assert.False(list.TryPop(out var none));
        Assert.Null(none);
    }

    [Fact]
    public unsafe void ClosedGenericAndNestedInlineLists_SupportInteropLayoutAndPinning()
    {
        Assert.Equal(sizeof(int) + (4 * sizeof(uint)), Unsafe.SizeOf<TypeParamBufferCollisionVec<GlTexture>>());

        var textures = new TypeParamBufferCollisionVec<GlTexture>([new GlTexture(10), new GlTexture(20)]);
        textures.Append(new GlTexture(30));
        Assert.Equal(3, textures.Count);
        Assert.Equal("TypeParamBufferCollisionVec<GlTexture>[3/4]", textures.ToString());

        fixed (GlTexture* ptr = textures)
        {
            Assert.Equal(new GlTexture(10), ptr[0]);
            Assert.Equal(new GlTexture(30), ptr[2]);
        }

        var nested = NativeListInterop.PacketBatch.BatchIds<int>.FromSpan([5, 6, 7]);
        nested.AppendUninitialized(2).Fill(9);
        Assert.Equal([5, 6, 7, 9, 9], nested.ToArray());
        Assert.Equal("BatchIds<Int32>[5/6]", nested.ToString());

        // Runtime InlineList<TItem, TBuffer> FromSpan & ToArray parity check
        var runtimeA = InlineList<int, InlineBuffer8<int>>.FromSpan([1, 2, 3, 4]);
        runtimeA.Pop();
        var runtimeB = InlineList<int, InlineBuffer8<int>>.FromSpan([1, 2, 3]);
        Assert.True(runtimeA.AsReadOnlySpan().SequenceEqual(runtimeB.AsReadOnlySpan()));
        Assert.Equal([1, 2, 3], runtimeA.ToArray());

        // Zero-copy generic IInlineList<TList, TItem> static abstract dispatch on 'in TList' and 'ref TList'
        fixed (int* runtimePtr = runtimeA)
        {
            Assert.Equal(6, VerifyZeroCopyGenericRead(in runtimeA, runtimePtr, expectedCount: 3));
        }

        AppendAndDoubleViaInterface(ref runtimeA, 10);
        Assert.Equal([2, 4, 6, 20], runtimeA.ToArray());

        var genVec = new SmallVec8<int>([5, 15]);
        fixed (int* genPtr = genVec)
        {
            Assert.Equal(20, VerifyZeroCopyGenericRead(in genVec, genPtr, expectedCount: 2));
        }

        AppendAndDoubleViaInterface(ref genVec, 25);
        Assert.Equal([10, 30, 50], genVec.ToArray());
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
            sum += item;

        return sum;
    }

    private static void AppendAndDoubleViaInterface<TList>(ref TList list, int extra)
        where TList : struct, IInlineList<TList, int>
    {
        TList.AsView(ref list).Append(extra);
        foreach (ref var item in TList.AsSpan(ref list))
            item *= 2;
    }
}
