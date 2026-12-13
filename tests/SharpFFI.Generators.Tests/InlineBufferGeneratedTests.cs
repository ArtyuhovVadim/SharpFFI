using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Generators.Tests;

[InlineBuffer(12)]
public partial struct CustomBuffer12<TItem>;

[InlineBuffer(4)]
public partial struct CustomBuffer4<TItem>;

[InlineBuffer(3)]
public partial struct CustomBuffer3<TItem>;

internal static partial class NativeBufferInterop
{
    internal partial struct VertexPacket
    {
        [InlineBuffer(3)]
        public partial struct Position3<T>;
    }

    // Compile-time verification that closed generic [InlineBuffer] structs are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial void MockBindTextures(
        CustomBuffer4<GlTexture> slots,
        CustomBuffer12<byte> padding,
        VertexPacket.Position3<float> position,
        Span<CustomBuffer4<GlTexture>> batchSlots);
}

public class InlineBufferGeneratedTests
{
    [Fact]
    public void GenericAndBuiltInInlineBuffers_SupportSpanMethodsEqualityAndInlineList()
    {
        Assert.Equal(12, CustomBuffer12<int>.Length);
        Assert.Equal(12 * sizeof(int), Unsafe.SizeOf<CustomBuffer12<int>>());

        // FromSpan copies prefix and zeroes remaining tail
        var buf = CustomBuffer12<int>.FromSpan([10, 20, 30]);
        Assert.Equal(10, buf[0]);
        Assert.Equal(20, buf[1]);
        Assert.Equal(30, buf[2]);
        Assert.All(buf.AsReadOnlySpan(3).ToArray(), static x => Assert.Equal(0, x));

        // AsSpan / AsReadOnlySpan slices, Fill, Clear, CopyTo, TryCopyTo, ToArray
        buf.AsSpan(4, 3).Fill(7);
        Assert.Equal([7, 7, 7], buf.AsReadOnlySpan(4, 3).ToArray());

        Span<int> copyDst = stackalloc int[12];
        buf.CopyTo(copyDst);
        Assert.Equal(7, copyDst[4]);

        Assert.False(buf.TryCopyTo(copyDst[..5]));
        Assert.Equal(12, buf.ToArray().Length);

        // SequenceEqual via AsReadOnlySpan, then Clear
        var same = CustomBuffer12<int>.FromSpan(copyDst);
        Assert.True(buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()));

        buf.Clear();
        Assert.All(buf.AsReadOnlySpan().ToArray(), static x => Assert.Equal(0, x));

        Assert.Equal("CustomBuffer12<Int32>[12]", buf.ToString());

        // Built-in InlineBuffer4<T> in SharpFFI.Primitives shares the exact same generated surface
        InlineBuffer4<int> builtIn = new([1, 2, 3, 4]);
        foreach (ref var item in builtIn.AsSpan())
            item *= 10;
        Assert.Equal([10, 20, 30, 40], builtIn.AsReadOnlySpan().ToArray());
        Assert.Equal("InlineBuffer4<Int32>[4]", builtIn.ToString());

        // Read-only foreach (ref readonly var ...) over 'in' / ref readonly buffer avoids defensive copies
        Assert.Equal(100, SumReadOnlyBufferByRefReadOnlyForeach(in builtIn));

        // UTF-8 & UTF-16 view extensions on both mutable and ref readonly generic and built-in InlineBuffers
        var byteBuf = CustomBuffer12<byte>.FromSpan("Hello"u8);
        byteBuf.AsUtf8View()[0] = (byte)'h';
        ref readonly var roCustomByteBuf = ref byteBuf;
        Assert.Equal("hello", roCustomByteBuf.AsReadOnlyUtf8View().Slice(0, 5).ToString());

        var tmpByteBuf = InlineBuffer8<byte>.FromSpan("Vulkan"u8);
        ref readonly var roByteBuf = ref tmpByteBuf;
        Assert.Equal("Vulkan", roByteBuf.AsReadOnlyUtf8View().Slice(0, 6).ToString());

        var charBuf = CustomBuffer12<char>.FromSpan("World");
        charBuf.AsUtf16View()[0] = 'w';
        ref readonly var roCustomCharBuf = ref charBuf;
        Assert.Equal("world", roCustomCharBuf.AsReadOnlyUtf16View().Slice(0, 5).ToString());

        var tmpCharBuf = InlineBuffer8<char>.FromSpan("Direct");
        ref readonly var roCharBuf = ref tmpCharBuf;
        Assert.Equal("Direct", roCharBuf.AsReadOnlyUtf16View().Slice(0, 6).ToString());

        // Works directly as TBuffer in InlineList<TItem, TBuffer>
        var list = new InlineList<int, CustomBuffer12<int>>([1, 2, 3, 4]);
        Assert.Equal(12, InlineList<int, CustomBuffer12<int>>.Capacity);
        Assert.Equal(4, list.Count);
        list.Append(5);
        Assert.Equal([1, 2, 3, 4, 5], list.AsReadOnlySpan().ToArray());
    }

    [Fact]
    public unsafe void ClosedGenericInlineBuffer_SupportsCollectionLiteralsPinningAndHandles()
    {
        var pad = CustomBuffer12<byte>.FromSpan([1, 2, 3, 4]);
        Assert.Equal((byte)1, pad[0]);
        Assert.Equal((byte)4, pad[3]);
        Assert.Equal((byte)0, pad[4]);

        fixed (byte* ptr = pad)
        {
            Assert.Equal((byte)1, ptr[0]);
            Assert.Equal((byte)4, ptr[3]);
        }

        // Span constructor and FromSpan on CustomBuffer4<GlTexture>
        CustomBuffer4<GlTexture> slots = new([new GlTexture(1), new GlTexture(2), new GlTexture(3), new GlTexture(4)]);
        Assert.Equal(4 * sizeof(uint), Unsafe.SizeOf<CustomBuffer4<GlTexture>>());
        Assert.Equal(new GlTexture(3), slots[2]);
        Assert.Equal("CustomBuffer4<GlTexture>[4]", slots.ToString());

        var slotsCopy = CustomBuffer4<GlTexture>.FromSpan([new GlTexture(1), new GlTexture(2), new GlTexture(3), new GlTexture(4)]);
        Assert.True(slots.AsReadOnlySpan().SequenceEqual(slotsCopy.AsReadOnlySpan()));

        // Works with InlineList<GlTexture, CustomBuffer4<GlTexture>>
        var texList = new InlineList<GlTexture, CustomBuffer4<GlTexture>>();
        texList.Append(new GlTexture(42));
        Assert.Equal(new GlTexture(42), texList[0]);

        // Nested generic buffer
        NativeBufferInterop.VertexPacket.Position3<float> pos = new([1.5f, 2.5f, -3.0f]);
        Assert.Equal(2.5f, pos[1]);
        Assert.Equal("Position3<Single>[3]", pos.ToString());

        // Reference-type buffers clear unused slots cleanly
        var strSlots = CustomBuffer3<string>.FromSpan(["hello"]);
        Assert.Equal("hello", strSlots[0]);
        Assert.Null(strSlots[1]);

        var nullableSlots = CustomBuffer12<string?>.FromSpan(["a", null]);
        Assert.Equal("a", nullableSlots[0]);
        Assert.Null(nullableSlots[1]);
        Assert.Null(nullableSlots[2]);
    }

    [Fact]
    public void FromSpan_WhenSourceSpanExceedsLength_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
        {
            ReadOnlySpan<byte> tooLong = stackalloc byte[13];
            _ = CustomBuffer12<byte>.FromSpan(tooLong);
        });
    }

    [Fact]
    public void SpanConstructor_ZeroesTrailingElementsOverPrePopulatedMemory_AndInParametersSupportViewExtensions()
    {
        Span<byte> dirtyStorage = stackalloc byte[Unsafe.SizeOf<CustomBuffer12<int>>()];
        dirtyStorage.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, CustomBuffer12<int>>(ref MemoryMarshal.GetReference(dirtyStorage));
        inPlace = new CustomBuffer12<int>([100, 200, 300]);

        Assert.Equal(100, inPlace[0]);
        Assert.Equal(200, inPlace[1]);
        Assert.Equal(300, inPlace[2]);
        Assert.All(inPlace.AsReadOnlySpan(3).ToArray(), static x => Assert.Equal(0, x));

        dirtyStorage.Fill(0xEE);
        CustomBuffer12<int>.FromSpan([400, 500], out inPlace);
        Assert.Equal(400, inPlace[0]);
        Assert.Equal(500, inPlace[1]);
        Assert.All(inPlace.AsReadOnlySpan(2).ToArray(), static x => Assert.Equal(0, x));

        Assert.Throws<ArgumentException>(() =>
        {
            ReadOnlySpan<int> tooLong = stackalloc int[13];
            CustomBuffer12<int>.FromSpan(tooLong, out _);
        });

        var nestedByteBuf = NativeBufferInterop.VertexPacket.Position3<byte>.FromSpan("AB\0"u8);
        var nestedCharBuf = NativeBufferInterop.VertexPacket.Position3<char>.FromSpan("XY\0");
        AssertInParameterViews(in nestedByteBuf, in nestedCharBuf);
    }

    private static void AssertInParameterViews(
        in NativeBufferInterop.VertexPacket.Position3<byte> utf8Buf,
        in NativeBufferInterop.VertexPacket.Position3<char> utf16Buf)
    {
        Assert.Equal(3, utf8Buf.AsReadOnlyUtf8View().Length);
        Assert.Equal("AB", utf8Buf.AsReadOnlyUtf8View(2).ToString());
        Assert.Equal("AB", utf8Buf.AsNullTerminatedUtf8View().ToString());

        Assert.Equal(3, utf16Buf.AsReadOnlyUtf16View().Length);
        Assert.Equal("XY", utf16Buf.AsReadOnlyUtf16View(2).ToString());
        Assert.Equal("XY", utf16Buf.AsNullTerminatedUtf16View().ToString());
    }

    private static unsafe int SumReadOnlyBufferByRefReadOnlyForeach(in InlineBuffer4<int> buffer)
    {
        fixed (int* basePtr = buffer)
        {
            var sum = 0;
            var index = 0;
            foreach (ref readonly var item in buffer)
            {
                // Prove 'item' aliases the caller's original storage rather than a defensive stack copy
                Assert.Equal((nint)(basePtr + index), (nint)Unsafe.AsPointer(in item));
                sum += item;
                index++;
            }

            return sum;
        }
    }
}
