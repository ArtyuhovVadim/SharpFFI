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

public sealed class InlineBufferGeneratedTests
{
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
                Assert.Equal((nint)(basePtr + index), (nint)Unsafe.AsPointer(in item));
                sum += item;
                index++;
            }

            return sum;
        }
    }

    [Fact]
    public void LengthAndSizeOf_ClosedGenericBuffers_MatchContiguousArrayLayout()
    {
        // Arrange & Act
        var intBufferLength = CustomBuffer12<int>.Length;
        var intBufferSize = Unsafe.SizeOf<CustomBuffer12<int>>();
        var handleBufferSize = Unsafe.SizeOf<CustomBuffer4<GlTexture>>();

        // Assert
        Assert.Equal(12, intBufferLength);
        Assert.Equal(12 * sizeof(int), intBufferSize);
        Assert.Equal(4 * sizeof(uint), handleBufferSize);
    }

    [Fact]
    public void FromSpan_PrefixElements_CopiesPrefixAndZeroesRemainingTail()
    {
        // Arrange
        ReadOnlySpan<int> source = [10, 20, 30];

        // Act
        var buffer = CustomBuffer12<int>.FromSpan(source);

        // Assert
        Assert.Equal(10, buffer[0]);
        Assert.Equal(20, buffer[1]);
        Assert.Equal(30, buffer[2]);
        Assert.All(buffer.AsReadOnlySpan(3).ToArray(), static x => Assert.Equal(0, x));
    }

    [Fact]
    public void FromSpan_InPlaceOutOverDirtyMemory_CopiesPrefixAndZeroesDirtyTail()
    {
        // Arrange
        Span<byte> dirtyStorage = stackalloc byte[Unsafe.SizeOf<CustomBuffer12<int>>()];
        dirtyStorage.Fill(0xEE);
        ref var inPlace = ref Unsafe.As<byte, CustomBuffer12<int>>(ref MemoryMarshal.GetReference(dirtyStorage));

        // Act
        CustomBuffer12<int>.FromSpan([400, 500], out inPlace);

        // Assert
        Assert.Equal(400, inPlace[0]);
        Assert.Equal(500, inPlace[1]);
        Assert.All(inPlace.AsReadOnlySpan(2).ToArray(), static x => Assert.Equal(0, x));
    }

    [Fact]
    public void Ctor_FromSpanOverDirtyMemory_CopiesPrefixAndZeroesDirtyTail()
    {
        // Arrange
        Span<byte> dirtyStorage = stackalloc byte[Unsafe.SizeOf<CustomBuffer12<int>>()];
        dirtyStorage.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, CustomBuffer12<int>>(ref MemoryMarshal.GetReference(dirtyStorage));

        // Act
        inPlace = new CustomBuffer12<int>([100, 200, 300]);

        // Assert
        Assert.Equal(100, inPlace[0]);
        Assert.Equal(200, inPlace[1]);
        Assert.Equal(300, inPlace[2]);
        Assert.All(inPlace.AsReadOnlySpan(3).ToArray(), static x => Assert.Equal(0, x));
    }

    [Fact]
    public void FromSpan_WhenSourceExceedsBufferLength_ThrowsArgumentException()
    {
        // Arrange
        var tooLong = new byte[13];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = CustomBuffer12<byte>.FromSpan(tooLong));
    }

    [Fact]
    public void FromSpan_OutOverloadWhenSourceExceedsBufferLength_ThrowsArgumentException()
    {
        // Arrange
        var tooLong = new int[13];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => CustomBuffer12<int>.FromSpan(tooLong, out _));
    }

    [Fact]
    public void Ctor_WhenSourceExceedsBufferLength_ThrowsArgumentException()
    {
        // Arrange
        int[] tooLong = [1, 2, 3, 4, 5];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = new CustomBuffer4<int>(tooLong));
    }

    [Fact]
    public void SpanProjections_FillSlicesAndClear_MutateAndProjectExpectedElements()
    {
        // Arrange
        var buffer = CustomBuffer12<int>.FromSpan([10, 20, 30]);
        InlineBuffer4<int> builtIn = new([1, 2, 3, 4]);

        // Act
        buffer.Fill(1);
        buffer.AsSpan(9).Fill(5);
        buffer.AsSpan(4, 3).Fill(7);
        var midSlice = buffer.AsReadOnlySpan(4, 3).ToArray();
        var tailSlice = buffer.AsReadOnlySpan(9).ToArray();
        buffer.Clear();
        foreach (ref var item in builtIn.AsSpan())
        {
            item *= 10;
        }

        // Assert
        Assert.Equal([7, 7, 7], midSlice);
        Assert.Equal([5, 5, 5], tailSlice);
        Assert.All(buffer.AsReadOnlySpan().ToArray(), static x => Assert.Equal(0, x));
        Assert.Equal([10, 20, 30, 40], builtIn.AsReadOnlySpan().ToArray());
    }

    [Fact]
    public void CopyToTryCopyToAndToArray_PopulatedBuffer_CopyElementsAndValidateDestinationLength()
    {
        // Arrange
        var buffer = CustomBuffer4<GlTexture>.FromSpan([new GlTexture(1), new GlTexture(2), new GlTexture(3), new GlTexture(4)]);
        Span<GlTexture> fullDst = stackalloc GlTexture[4];
        Span<GlTexture> shortDst = stackalloc GlTexture[2];

        // Act
        buffer.CopyTo(fullDst);
        var fits = buffer.TryCopyTo(fullDst);
        var rejected = buffer.TryCopyTo(shortDst);
        var array = buffer.ToArray();

        // Assert
        Assert.True(fits);
        Assert.False(rejected);
        Assert.Equal(new GlTexture(3), fullDst[2]);
        Assert.True(buffer.AsReadOnlySpan().SequenceEqual(array));
    }

    [Fact]
    public void ToString_TopLevelBuiltInAndNestedBuffers_FormatsDisplayNameAndLength()
    {
        // Arrange
        var intBuf = CustomBuffer12<int>.FromSpan([1]);
        var texBuf = new CustomBuffer4<GlTexture>([new GlTexture(1)]);
        var builtIn = new InlineBuffer4<int>([1, 2, 3, 4]);
        var nested = new NativeBufferInterop.VertexPacket.Position3<float>([1.5f, 2.5f, -3.0f]);

        // Act
        var intText = intBuf.ToString();
        var texText = texBuf.ToString();
        var builtInText = builtIn.ToString();
        var nestedText = nested.ToString();

        // Assert
        Assert.Equal("CustomBuffer12<Int32>[12]", intText);
        Assert.Equal("CustomBuffer4<GlTexture>[4]", texText);
        Assert.Equal("InlineBuffer4<Int32>[4]", builtInText);
        Assert.Equal(2.5f, nested[1]);
        Assert.Equal("Position3<Single>[3]", nestedText);
    }

    [Fact]
    public unsafe void GetPinnableReference_FixedStatement_PinsContiguousBufferStorage()
    {
        // Arrange
        var pad = CustomBuffer12<byte>.FromSpan([1, 2, 3, 4]);

        // Act & Assert
        fixed (byte* ptr = pad)
        {
            Assert.Equal((byte)1, ptr[0]);
            Assert.Equal((byte)4, ptr[3]);
            Assert.Equal((byte)0, ptr[4]);
        }
    }

    [Fact]
    public void GetEnumerator_RefReadOnlyForeachOnInParameter_AliasesCallerStorageWithoutDefensiveCopy()
    {
        // Arrange
        InlineBuffer4<int> builtIn = new([10, 20, 30, 40]);

        // Act
        var sum = SumReadOnlyBufferByRefReadOnlyForeach(in builtIn);

        // Assert
        Assert.Equal(100, sum);
    }

    [Fact]
    public void FromSpan_ReferenceTypeElements_ClearsUnusedTrailingSlotsToNull()
    {
        // Arrange & Act
        var strSlots = CustomBuffer3<string>.FromSpan(["hello"]);
        var nullableSlots = CustomBuffer12<string?>.FromSpan(["a", null]);

        // Assert
        Assert.Equal("hello", strSlots[0]);
        Assert.Null(strSlots[1]);
        Assert.Null(strSlots[2]);
        Assert.Equal("a", nullableSlots[0]);
        Assert.Null(nullableSlots[1]);
        Assert.Null(nullableSlots[2]);
    }

    [Fact]
    public void StringViewExtensions_MutableAndRefReadOnlyBuffers_ExposeUtf8AndUtf16Views()
    {
        // Arrange
        var byteBuf = CustomBuffer12<byte>.FromSpan("Hello"u8);
        var builtInByteBuf = InlineBuffer8<byte>.FromSpan("Vulkan"u8);
        var charBuf = CustomBuffer12<char>.FromSpan("World");
        var builtInCharBuf = InlineBuffer8<char>.FromSpan("Direct");
        var nestedByteBuf = NativeBufferInterop.VertexPacket.Position3<byte>.FromSpan("AB\0"u8);
        var nestedCharBuf = NativeBufferInterop.VertexPacket.Position3<char>.FromSpan("XY\0");

        // Act
        byteBuf.AsUtf8View()[0] = (byte)'h';
        charBuf.AsUtf16View()[0] = 'w';
        ref readonly var roCustomByteBuf = ref byteBuf;
        ref readonly var roBuiltInByteBuf = ref builtInByteBuf;
        ref readonly var roCustomCharBuf = ref charBuf;
        ref readonly var roBuiltInCharBuf = ref builtInCharBuf;

        // Assert
        Assert.Equal("hello", roCustomByteBuf.AsReadOnlyUtf8View().Slice(0, 5).ToString());
        Assert.Equal("Vulkan", roBuiltInByteBuf.AsReadOnlyUtf8View().Slice(0, 6).ToString());
        Assert.Equal("world", roCustomCharBuf.AsReadOnlyUtf16View().Slice(0, 5).ToString());
        Assert.Equal("Direct", roBuiltInCharBuf.AsReadOnlyUtf16View().Slice(0, 6).ToString());
        AssertInParameterViews(in nestedByteBuf, in nestedCharBuf);
    }

    [Fact]
    public void InlineListIntegration_GeneratedBufferAsStorage_SupportsCapacityAndAppending()
    {
        // Arrange
        var intList = new InlineList<int, CustomBuffer12<int>>([1, 2, 3, 4]);
        var texList = new InlineList<GlTexture, CustomBuffer4<GlTexture>>();

        // Act
        intList.Append(5);
        texList.Append(new GlTexture(42));

        // Assert
        Assert.Equal(12, InlineList<int, CustomBuffer12<int>>.Capacity);
        Assert.Equal(5, intList.Count);
        Assert.Equal([1, 2, 3, 4, 5], intList.AsReadOnlySpan().ToArray());
        Assert.Equal(new GlTexture(42), texList[0]);
    }
}

internal static partial class NativeBufferInterop
{
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial void MockBindTextures(
        CustomBuffer4<GlTexture> slots,
        CustomBuffer12<byte> padding,
        VertexPacket.Position3<float> position,
        Span<CustomBuffer4<GlTexture>> batchSlots);

    internal partial struct VertexPacket
    {
        [InlineBuffer(3)]
        public partial struct Position3<T>;
    }
}
