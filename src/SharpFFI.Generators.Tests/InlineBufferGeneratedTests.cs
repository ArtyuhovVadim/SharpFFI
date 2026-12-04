using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Generators.Tests;

[InlineBuffer(12)]
public partial struct CustomBuffer12<TItem>;

[InlineBuffer<byte>(12)]
public partial struct Padding12;

[InlineBuffer<char>(12)]
public partial struct WidePadding12;

[InlineBuffer<GlTexture>(4)]
public partial struct TextureSlots;

[InlineBuffer<string>(3)]
public partial struct NonNullStringSlots;

internal static partial class NativeBufferInterop
{
    internal partial struct VertexPacket
    {
        [InlineBuffer<float>(3)]
        public partial struct Position3;
    }

    // Compile-time verification that non-generic [InlineBuffer<T>] structs are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial void MockBindTextures(TextureSlots slots, Padding12 padding, VertexPacket.Position3 position);
}

public class InlineBufferGeneratedTests
{
    [Fact]
    public void GenericAndBuiltInInlineBuffers_SupportSpanMethodsEqualityAndInlineList()
    {
        CustomBuffer12<int>.Length.ShouldBe(12);
        Unsafe.SizeOf<CustomBuffer12<int>>().ShouldBe(12 * sizeof(int));

        // FromSpan copies prefix and zeroes remaining tail
        var buf = CustomBuffer12<int>.FromSpan([10, 20, 30]);
        buf[0].ShouldBe(10);
        buf[1].ShouldBe(20);
        buf[2].ShouldBe(30);
        buf.AsReadOnlySpan(3).ToArray().ShouldAllBe(static x => x == 0);

        // AsSpan / AsReadOnlySpan slices, Fill, Clear, CopyTo, TryCopyTo, ToArray
        buf.AsSpan(4, 3).Fill(7);
        buf.AsReadOnlySpan(4, 3).ToArray().ShouldBe([7, 7, 7]);

        Span<int> copyDst = stackalloc int[12];
        buf.CopyTo(copyDst);
        copyDst[4].ShouldBe(7);

        buf.TryCopyTo(copyDst[..5]).ShouldBeFalse();
        buf.ToArray().Length.ShouldBe(12);

        // SequenceEqual via AsReadOnlySpan, then Clear
        var same = CustomBuffer12<int>.FromSpan(copyDst);
        buf.AsReadOnlySpan().SequenceEqual(same.AsReadOnlySpan()).ShouldBeTrue();

        buf.Clear();
        buf.AsReadOnlySpan().ToArray().ShouldAllBe(static x => x == 0);

        buf.ToString().ShouldBe("CustomBuffer12<Int32>[12]");

        // Built-in InlineBuffer4<T> in SharpFFI.Primitives shares the exact same generated surface
        InlineBuffer4<int> builtIn = new([1, 2, 3, 4]);
        foreach (ref var item in builtIn)
            item *= 10;
        builtIn.AsReadOnlySpan().ToArray().ShouldBe([10, 20, 30, 40]);
        builtIn.ToString().ShouldBe("InlineBuffer4<Int32>[4]");

        // UTF-8 & UTF-16 view extensions on generic and built-in InlineBuffers
        var byteBuf = CustomBuffer12<byte>.FromSpan("Hello"u8);
        byteBuf.AsUtf8View()[0] = (byte)'h';
        byteBuf.AsReadOnlyUtf8View().Slice(0, 5).ToString().ShouldBe("hello");

        var tmpByteBuf = InlineBuffer8<byte>.FromSpan("Vulkan"u8);
        ref readonly var roByteBuf = ref tmpByteBuf;
        roByteBuf.AsReadOnlyUtf8View().Slice(0, 6).ToString().ShouldBe("Vulkan");

        var charBuf = CustomBuffer12<char>.FromSpan("World");
        charBuf.AsUtf16View()[0] = 'w';
        charBuf.AsReadOnlyUtf16View().Slice(0, 5).ToString().ShouldBe("world");

        var tmpCharBuf = InlineBuffer8<char>.FromSpan("Direct");
        ref readonly var roCharBuf = ref tmpCharBuf;
        roCharBuf.AsReadOnlyUtf16View().Slice(0, 6).ToString().ShouldBe("Direct");

        // Works directly as TBuffer in InlineList<TItem, TBuffer>
        var list = new InlineList<int, CustomBuffer12<int>>([1, 2, 3, 4]);
        InlineList<int, CustomBuffer12<int>>.Capacity.ShouldBe(12);
        list.Count.ShouldBe(4);
        list.Append(5);
        list.AsReadOnlySpan().ToArray().ShouldBe([1, 2, 3, 4, 5]);
    }

    [Fact]
    public unsafe void ConcreteElementInlineBuffer_SupportsCollectionLiteralsPinningAndHandles()
    {
        Padding12.Length.ShouldBe(12);
        Unsafe.SizeOf<Padding12>().ShouldBe(12);
        var pad = Padding12.FromSpan([1, 2, 3, 4]);
        pad[0].ShouldBe((byte)1);
        pad[3].ShouldBe((byte)4);
        pad[4].ShouldBe((byte)0);
        pad.ToString().ShouldBe("Padding12[12]");
        pad.AsUtf8View()[0] = (byte)'A';
        pad.AsReadOnlyUtf8View()[0].ShouldBe((byte)'A');
        pad[0] = 1;

        var widePad = WidePadding12.FromSpan("Test");
        widePad.AsUtf16View()[0] = 'B';
        widePad.AsReadOnlyUtf16View().Slice(0, 4).ToString().ShouldBe("Best");

        fixed (byte* ptr = pad)
        {
            ptr[0].ShouldBe((byte)1);
            ptr[3].ShouldBe((byte)4);
        }

        // Span constructor and FromSpan on [InlineBuffer<GlTexture>(4)]
        TextureSlots slots = new([new GlTexture(1), new GlTexture(2), new GlTexture(3), new GlTexture(4)]);
        Unsafe.SizeOf<TextureSlots>().ShouldBe(4 * sizeof(uint));
        slots[2].ShouldBe(new GlTexture(3));
        slots.ToString().ShouldBe("TextureSlots[4]");

        var slotsCopy = TextureSlots.FromSpan([new GlTexture(1), new GlTexture(2), new GlTexture(3), new GlTexture(4)]);
        slots.AsReadOnlySpan().SequenceEqual(slotsCopy.AsReadOnlySpan()).ShouldBeTrue();

        // Works with InlineList<GlTexture, TextureSlots>
        var texList = new InlineList<GlTexture, TextureSlots>();
        texList.Append(new GlTexture(42));
        texList[0].ShouldBe(new GlTexture(42));

        // Nested buffer
        NativeBufferInterop.VertexPacket.Position3 pos = new([1.5f, 2.5f, -3.0f]);
        pos[1].ShouldBe(2.5f);
        pos.ToString().ShouldBe("Position3[3]");

        // Reference-type buffers clear unused slots cleanly
        var strSlots = NonNullStringSlots.FromSpan(["hello"]);
        strSlots[0].ShouldBe("hello");
        strSlots[1].ShouldBeNull();

        var nullableSlots = CustomBuffer12<string?>.FromSpan(["a", null]);
        nullableSlots[0].ShouldBe("a");
        nullableSlots[1].ShouldBeNull();
        nullableSlots[2].ShouldBeNull();
    }

    [Fact]
    public void FromSpan_WhenSourceSpanExceedsLength_ThrowsArgumentException()
    {
        Should.Throw<ArgumentException>(() =>
        {
            ReadOnlySpan<byte> tooLong = stackalloc byte[13];
            _ = Padding12.FromSpan(tooLong);
        });
    }
}
