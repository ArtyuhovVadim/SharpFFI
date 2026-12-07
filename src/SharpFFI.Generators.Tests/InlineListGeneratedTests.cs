using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Annotations;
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
        SmallVec8<int>.Capacity.ShouldBe(8);
        Unsafe.SizeOf<SmallVec8<int>>().ShouldBe(sizeof(int) + (8 * sizeof(int)));

        var list = SmallVec8<int>.FromSpan([10, 20, 30]);
        list.Count.ShouldBe(3);
        list.RemainingCapacity.ShouldBe(5);
        list.IsEmpty.ShouldBeFalse();
        list.IsFull.ShouldBeFalse();

        // Bug fix 1: Self-aliasing Insert(int, scoped in T)
        list.Insert(0, in list[2]);
        list.ToArray().ShouldBe([30, 10, 20, 30]);

        // Bug fix 2: Self-overlapping slice Insert(int, ReadOnlySpan<T>)
        list.Insert(1, list.Slice(1, 2));
        list.ToArray().ShouldBe([30, 10, 20, 10, 20, 30]);

        // Peek / PeekMut / TryPeek / GetMutRef / ^index / Range a..b
        list.Peek().ShouldBe(30);
        list.Peek(1).ShouldBe(20);
        list.PeekMut() = 99;
        list[^1].ShouldBe(99);
        list[1..4].ToArray().ShouldBe([10, 20, 10]);

        list.GetMutRef(0) = 77;
        list[0].ShouldBe(77);

        list.TryPeek(out var last).ShouldBeTrue();
        last.ShouldBe(99);

        // TryAppend & capacity boundary
        list.TryAppend([1, 2]).ShouldBeTrue();
        list.IsFull.ShouldBeTrue();
        list.TryAppend(500).ShouldBeFalse();
        list.TryAppend([500]).ShouldBeFalse();

        // Pop / TryPop / RemoveRange / RemoveSwap
        list.Pop().ShouldBe(2);
        list.TryPop(out var popped).ShouldBeTrue();
        popped.ShouldBe(1);

        list.RemoveRange(1, 2);
        list.ToArray().ShouldBe([77, 10, 20, 99]);

        // Active span SequenceEqual ignores stale popped slots
        var cleanSame = new SmallVec8<int>([77, 10, 20, 99]);
        list.AsReadOnlySpan().SequenceEqual(cleanSame.AsReadOnlySpan()).ShouldBeTrue();

        // AsView() mutates underlying list directly and implicitly converts to Span / ReadOnlySpan
        InlineListView<int> view = list.AsView();
        view.Append(123);
        Span<int> viewSpan = view;
        ReadOnlySpan<int> viewRoSpan = view;
        viewSpan.Length.ShouldBe(5);
        viewRoSpan[^1].ShouldBe(123);
        list.Count.ShouldBe(5);
        list.Peek().ShouldBe(123);

        list.ToString().ShouldBe("SmallVec8<Int32>[5/8]");

        // Generic SmallVec8<byte/char> supports AsUtf8View / AsUtf16View on both mutable and ref readonly receivers
        var utf8Vec = SmallVec8<byte>.FromSpan("Rust"u8);
        utf8Vec.AsUtf8View()[0] = (byte)'D';
        ref readonly var roUtf8Vec = ref utf8Vec;
        roUtf8Vec.AsReadOnlyUtf8View().ToString().ShouldBe("Dust");

        var utf16Vec = SmallVec8<char>.FromSpan("Wide");
        utf16Vec.AsUtf16View()[0] = 'T';
        ref readonly var roUtf16Vec = ref utf16Vec;
        roUtf16Vec.AsReadOnlyUtf16View().ToString().ShouldBe("Tide");
    }

    [Fact]
    public void ReferenceTypeInlineList_ClearsUnusedAndRemovedSlotsSafely()
    {
        var list = new SmallVec8<string>(["a", "b", "c", "d"]);
        list.RemoveSwap(3).ShouldBe("d"); // index == lastIndex self-swap edge case
        list.RemoveSwap(0).ShouldBe("a");
        list.ToArray().ShouldBe(["c", "b"]);

        list.RemoveAt(0);
        list.ToArray().ShouldBe(["b"]);

        list.Clear();
        list.IsEmpty.ShouldBeTrue();
        list.TryPop(out var none).ShouldBeFalse();
        none.ShouldBeNull();
    }

    [Fact]
    public unsafe void ClosedGenericAndNestedInlineLists_SupportInteropLayoutAndPinning()
    {
        Unsafe.SizeOf<TypeParamBufferCollisionVec<GlTexture>>().ShouldBe(sizeof(int) + (4 * sizeof(uint)));

        var textures = new TypeParamBufferCollisionVec<GlTexture>([new GlTexture(10), new GlTexture(20)]);
        textures.Append(new GlTexture(30));
        textures.Count.ShouldBe(3);
        textures.ToString().ShouldBe("TypeParamBufferCollisionVec<GlTexture>[3/4]");

        fixed (GlTexture* ptr = textures)
        {
            ptr[0].ShouldBe(new GlTexture(10));
            ptr[2].ShouldBe(new GlTexture(30));
        }

        var nested = NativeListInterop.PacketBatch.BatchIds<int>.FromSpan([5, 6, 7]);
        nested.AppendUninitialized(2).Fill(9);
        nested.ToArray().ShouldBe([5, 6, 7, 9, 9]);
        nested.ToString().ShouldBe("BatchIds<Int32>[5/6]");

        // Runtime InlineList<TItem, TBuffer> FromSpan & ToArray parity check
        var runtimeA = InlineList<int, InlineBuffer8<int>>.FromSpan([1, 2, 3, 4]);
        runtimeA.Pop();
        var runtimeB = InlineList<int, InlineBuffer8<int>>.FromSpan([1, 2, 3]);
        runtimeA.AsReadOnlySpan().SequenceEqual(runtimeB.AsReadOnlySpan()).ShouldBeTrue();
        runtimeA.ToArray().ShouldBe([1, 2, 3]);
    }
}
