using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe class ScopedArenaTests
{
    private const string UnicodeSample = "Привет 🚀 世界";
    private const string EmbeddedNullSample = "head\0ignored_tail";

    private static nuint GetSpanAddress(Span<byte> span) => (nuint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(span));

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunFastPathGraphProbe(ReadOnlySpan<float> q0Prio, ReadOnlySpan<float> q1Prio)
    {
        Span<byte> dirtyScratch = stackalloc byte[1024];
        dirtyScratch.Fill(0xFE);
        using var arena = new ScopedArena(dirtyScratch);

        var b = arena.Copy<byte>(0x7F);
        var s = arena.Copy<short>(0x1234);
        var v = arena.Copy(new Vec3 { X = 1f, Y = 2f, Z = 3f });
        var l = arena.Copy<long>(0x0102_0304_0506_0708L);
        var u128 = arena.Copy(new UInt128(0xAA, 0xBB));
        var simdBlock = arena.AllocSpan<float>(8, clear: true, alignment: 64);

        if (((nuint)s % 2) != 0 || ((nuint)v % 4) != 0 || ((nuint)l % 8) != 0 || ((nuint)u128 % 16) != 0 || ((nuint)simdBlock.Pointer % 64) != 0)
            return false;

        var boolCopiedTrue = arena.Copy(true);
        var boolClearedPositional = arena.Alloc<bool>(true);
        var bool8CopiedTrue = arena.Copy<Bool8>(true);
        var bool8ClearedPositional = arena.Alloc<Bool8>(true);
        var bool32CopiedTrue = arena.Copy<Bool32>(true);
        var bool32ClearedPositional = arena.Alloc<Bool32>(true);

        if (!boolCopiedTrue.AsRef() || boolClearedPositional.AsRef() ||
            !bool8CopiedTrue.AsRef().Value || bool8ClearedPositional.AsRef().Value ||
            !bool32CopiedTrue.AsRef().Value || bool32ClearedPositional.AsRef().Value)
        {
            return false;
        }

        var ext2 = arena.Copy(new MockExtensionNode { SType = 1002, PNext = ReadOnlyPtr.Null, Enabled = true });
        var ext1 = arena.Copy(new MockExtensionNode { SType = 1001, PNext = ext2, Enabled = true });

        var queues = arena.AllocSpan<MockQueueCreateInfo>(2);
        queues[0] = new MockQueueCreateInfo { SType = 2, QueueFamilyIndex = 0, Priorities = arena.CopySpan(q0Prio) };
        queues[1] = new MockQueueCreateInfo { SType = 2, QueueFamilyIndex = 2, Priorities = arena.CopySpan(q1Prio) };

        var layers = arena.AllocUtf8("VK_LAYER_KHRONOS_validation"u8);
        var layerTable = arena.AllocSpan<ReadOnlyUtf8CString>(1);
        layerTable[0] = layers;

        Span<Utf8String> extNames = default;
        var createInfo = arena.Copy(new MockDeviceCreateInfo
        {
            SType = 1,
            PNext = ext1,
            Queues = queues,
            EnabledLayers = layerTable,
            EnabledExtensions = arena.AllocUtf8Strings(extNames)
        });

        if (arena.IsHeapAllocated || arena.BytesAllocated == 0)
            return false;

        ref readonly var root = ref createInfo.AsRef();
        ref readonly var node1 = ref root.PNext.Cast<MockExtensionNode>().AsRef();
        ref readonly var node2 = ref node1.PNext.Cast<MockExtensionNode>().AsRef();

        return b.AsRef() == 0x7F &&
            s.AsRef() == 0x1234 &&
            v.AsRef().Z == 3f &&
            node1.SType == 1001 &&
            node2.SType == 1002 &&
            (bool)node2.Enabled &&
            root.Queues.Length == 2 &&
            root.Queues[0].Priorities[1] == 0.5f &&
            root.Queues[1].Priorities[0] == 0.75f &&
            root.EnabledLayers[0].AsReadOnlySpan().SequenceEqual("VK_LAYER_KHRONOS_validation"u8) &&
            root.EnabledExtensions.IsEmpty;
    }

    [Fact]
    public void Constructor_DefaultEmpty_LazilyAllocatesNativePageOnlyOnNonEmptyRequest()
    {
        // Arrange
        using var arena = new ScopedArena();

        // Act
        var zeroSpan = arena.AllocSpan<int>(0);
        var emptyCopied = arena.CopySpan(ReadOnlySpan<int>.Empty);
        var heapBeforeNonEmpty = arena.IsHeapAllocated;
        var allocatedSlot = arena.Copy(42);

        // Assert
        Assert.True(zeroSpan.IsEmpty);
        Assert.True(emptyCopied.IsEmpty);
        Assert.False(heapBeforeNonEmpty);
        Assert.True(arena.IsHeapAllocated);
        Assert.Equal(42, allocatedSlot.AsRef());
    }

    [Fact]
    public void FastPathGraphAndAlignment_ComplexStructGraph_AllocatesZeroGcBytes()
    {
        // Arrange
        ReadOnlySpan<float> q0Prio = [1.0f, 0.5f];
        ReadOnlySpan<float> q1Prio = [0.75f];
        _ = RunFastPathGraphProbe(q0Prio, q1Prio);
        var before = GC.GetAllocatedBytesForCurrentThread();

        // Act
        var succeeded = RunFastPathGraphProbe(q0Prio, q1Prio);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.True(succeeded);
        Assert.Equal(0L, allocated);
    }

    [Fact]
    public void AllocBytes_ZeroDefaultUnalignedAndSimdAligned_ReturnsExpectedAlignedBlocks()
    {
        // Arrange
        using var arena = new ScopedArena(stackalloc byte[256]);

        // Act
        var zeroPtr = arena.AllocBytes(0);
        _ = arena.Copy<byte>(0xFF);
        var packedByte = arena.AllocBytes(1, clear: true, alignment: 1);
        var defaultAligned = arena.AllocBytes(16, clear: true);
        var simdAligned = arena.AllocBytes(32, clear: false, alignment: 32);
        var naturalUpgraded = arena.Alloc<long>(clear: true, alignment: 2);

        // Assert
        Assert.Equal(Ptr.Null, zeroPtr);
        Assert.Equal((byte)0, packedByte.Cast<byte>().AsRef());
        Assert.False(defaultAligned.IsNull);
        Assert.Equal(0UL, (nuint)defaultAligned % (nuint)sizeof(nint));
        Assert.True(defaultAligned.Cast<byte>().AsReadOnlySpan(16).IndexOfAnyExcept((byte)0) < 0);
        Assert.Equal(0UL, (nuint)simdAligned % 32);
        Assert.Equal(0UL, (nuint)naturalUpgraded % (nuint)sizeof(long));
    }

    [Fact]
    public void AllocSpan_JumboBlockExceedingScratch_SpillsDedicatedPageWhileKeepingRemainingScratchActive()
    {
        // Arrange
        Span<byte> scratch = stackalloc byte[128];
        var scratchStart = GetSpanAddress(scratch);
        var scratchEnd = scratchStart + (nuint)scratch.Length;
        using var arena = new ScopedArena(scratch);

        // Act
        var pFirst = arena.Copy(0x11223344);
        var heapBeforeJumbo = arena.IsHeapAllocated;
        var jumbo = arena.AllocSpan<byte>(16 * 1024, clear: true, alignment: 128);
        jumbo[0] = 0xAA;
        jumbo[jumbo.Length - 1] = 0xBB;
        var pInRemainingScratch = arena.Copy(0x5566_7788_99AA_BBCCL);

        // Assert
        Assert.False(heapBeforeJumbo);
        Assert.True(arena.IsHeapAllocated);
        Assert.Equal((nuint)0, (nuint)jumbo.Pointer % 128);
        Assert.InRange((nuint)pFirst, scratchStart, scratchEnd - sizeof(int));
        Assert.InRange((nuint)pInRemainingScratch, scratchStart, scratchEnd - sizeof(long));
        Assert.Equal(0x11223344, pFirst.AsRef());
        Assert.Equal(0x5566_7788_99AA_BBCCL, pInRemainingScratch.AsRef());
        Assert.Equal((byte)0xAA, jumbo[0]);
        Assert.Equal((byte)0xBB, jumbo[jumbo.Length - 1]);
    }

    [Fact]
    public void Copy_AcrossMultipleStandardPageSpills_KeepsAllEarlierPointersStable()
    {
        // Arrange
        using var arena = new ScopedArena(stackalloc byte[64]);
        var ptrs = new Ptr<long>[1200];

        // Act
        for (var i = 0; i < ptrs.Length; i++)
        {
            ptrs[i] = arena.Copy((long)i * 7 + 3);
        }

        // Assert
        Assert.True(arena.IsHeapAllocated);
        for (var i = 0; i < ptrs.Length; i++)
        {
            Assert.Equal((long)i * 7 + 3, ptrs[i].AsRef());
        }
    }

    [Fact]
    public void ResetAndDispose_AfterNativePageSpills_RewindToInitialScratchAndDisposeIdempotently()
    {
        // Arrange
        var arena = new ScopedArena(stackalloc byte[128]);
        _ = arena.AllocSpan<byte>(8192);

        // Act
        arena.Reset();
        var heapAfterReset = arena.IsHeapAllocated;
        var bytesAfterReset = arena.BytesAllocated;
        var slotAfterReset = arena.Copy(77);
        var textAfterReset = arena.AllocUtf8("cycle_ok");
        var slotValue = slotAfterReset.AsRef();
        var textValue = textAfterReset.ToString();
        var heapAfterReuse = arena.IsHeapAllocated;
        arena.Dispose();
        arena.Dispose();

        // Assert
        Assert.False(heapAfterReset);
        Assert.Equal((nuint)0, bytesAfterReset);
        Assert.Equal(77, slotValue);
        Assert.Equal("cycle_ok", textValue);
        Assert.False(heapAfterReuse);
        Assert.False(arena.IsHeapAllocated);
        Assert.Equal((nuint)0, arena.BytesAllocated);
    }

    [Fact]
    public void PageSpill_ReachingOneMegabyteStandardPageLimit_CapsStandardPageCapacity()
    {
        // Arrange
        using var arena = new ScopedArena();
        var markers = new Ptr<int>[11];

        // Act
        for (var i = 0; i < markers.Length; i++)
        {
            _ = arena.AllocBytes(1024 * 1024, alignment: 1);
            markers[i] = arena.Copy(i + 1000);
        }

        // Assert
        Assert.True(arena.IsHeapAllocated);
        for (var i = 0; i < markers.Length; i++)
        {
            Assert.Equal(i + 1000, markers[i].AsRef());
        }
    }

    [Fact]
    public void AllocUtf8_NullEmptyAndFastStackInputs_EncodeNullTerminatedCStringsWithoutHeapSpill()
    {
        // Arrange
        string? nullString = null;
        using var arena = new ScopedArena(stackalloc byte[32]);

        // Act
        var nullVar = arena.AllocUtf8(nullString);
        var nullLiteral = arena.AllocUtf8(null);
        var bytesAfterNull = arena.BytesAllocated;
        var emptyStr = arena.AllocUtf8(string.Empty);
        var fastStr = arena.AllocUtf8("vk");
        var fastBytes = arena.AllocUtf8("gl\0extra"u8);
        var emptyBytes = arena.AllocUtf8(ReadOnlySpan<byte>.Empty);

        // Assert
        Assert.True(nullVar.IsNull);
        Assert.True(nullLiteral.IsNull);
        Assert.Equal((nuint)0, bytesAfterNull);
        Assert.False(arena.IsHeapAllocated);
        Assert.False(emptyStr.IsNull);
        Assert.Equal(string.Empty, emptyStr.ToString());
        Assert.Equal("vk", fastStr.ToString());
        Assert.Equal("gl", fastBytes.ToString());
        Assert.Equal(string.Empty, emptyBytes.ToString());
    }

    [Fact]
    public void AllocUtf8_SlowSpillEmptyShortAndLargeUnicode_TranscodesIntoOverflowPages()
    {
        // Arrange
        var longUnicode = new string('Я', 300);
        using var tightArena = new ScopedArena(stackalloc byte[6]);
        using var deceptiveMultiByteArena = new ScopedArena(stackalloc byte[5]);
        using var emptyForEmptyStrArena = new ScopedArena();
        using var emptyForLargeStrArena = new ScopedArena();

        // Act
        var slowUnicode = tightArena.AllocUtf8(UnicodeSample);
        var truncated = tightArena.AllocUtf8(EmbeddedNullSample);
        var deceptiveSpill = deceptiveMultiByteArena.AllocUtf8("ЯЯЯ");
        var slowEmpty = emptyForEmptyStrArena.AllocUtf8(ReadOnlySpan<char>.Empty);
        var slowLarge = emptyForLargeStrArena.AllocUtf8(longUnicode);

        // Assert
        Assert.True(tightArena.IsHeapAllocated);
        Assert.True(deceptiveMultiByteArena.IsHeapAllocated);
        Assert.True(emptyForLargeStrArena.IsHeapAllocated);
        Assert.Equal(UnicodeSample, slowUnicode.ToString());
        Assert.Equal("head", truncated.ToString());
        Assert.Equal("ЯЯЯ", deceptiveSpill.ToString());
        Assert.False(slowEmpty.IsNull);
        Assert.Equal(string.Empty, slowEmpty.ToString());
        Assert.Equal(longUnicode, slowLarge.ToString());
    }

    [Fact]
    public void AllocUtf16_NullEmptyCharsAndUtf8FastAndSlow_EncodesAlignedWideCStrings()
    {
        // Arrange
        string? nullString = null;
        var unicodeUtf8 = Encoding.UTF8.GetBytes(UnicodeSample);
        var largeUnicode = new string('Я', 200);
        var largeUtf8 = Encoding.UTF8.GetBytes(largeUnicode);
        using var arena = new ScopedArena(stackalloc byte[256]);
        using var tightArena = new ScopedArena(stackalloc byte[6]);
        using var deceptiveAsciiArena = new ScopedArena(stackalloc byte[6]);
        using var emptyForEmptyBytesArena = new ScopedArena();
        using var emptyForLargeBytesArena = new ScopedArena();

        // Act
        var nullVar = arena.AllocUtf16(nullString);
        var nullLiteral = arena.AllocUtf16(null);
        var emptyStr = arena.AllocUtf16(string.Empty);
        _ = arena.Copy<byte>(1);
        var unalignedCursorFromUtf8 = arena.AllocUtf16(unicodeUtf8);
        var fromChars = arena.AllocUtf16(UnicodeSample);
        var truncatedChars = arena.AllocUtf16(EmbeddedNullSample);
        var truncatedUtf8 = arena.AllocUtf16("wide\0drop"u8);

        var spilledShort = tightArena.AllocUtf16(unicodeUtf8);
        var deceptiveAsciiSpill = deceptiveAsciiArena.AllocUtf16("abcdef"u8);
        var slowEmpty = emptyForEmptyBytesArena.AllocUtf16(ReadOnlySpan<byte>.Empty);
        var slowLarge = emptyForLargeBytesArena.AllocUtf16(largeUtf8);

        // Assert
        Assert.True(nullVar.IsNull);
        Assert.True(nullLiteral.IsNull);
        Assert.False(emptyStr.IsNull);
        Assert.Equal(string.Empty, emptyStr.ToString());
        Assert.Equal(UnicodeSample, unalignedCursorFromUtf8.ToString());
        Assert.Equal(UnicodeSample, fromChars.ToString());
        Assert.Equal("head", truncatedChars.ToString());
        Assert.Equal("wide", truncatedUtf8.ToString());
        Assert.True(tightArena.IsHeapAllocated);
        Assert.True(deceptiveAsciiArena.IsHeapAllocated);
        Assert.True(emptyForLargeBytesArena.IsHeapAllocated);
        Assert.Equal(UnicodeSample, spilledShort.ToString());
        Assert.Equal("abcdef", deceptiveAsciiSpill.ToString());
        Assert.False(slowEmpty.IsNull);
        Assert.Equal(string.Empty, slowEmpty.ToString());
        Assert.Equal(largeUnicode, slowLarge.ToString());
    }

    [Fact]
    public void AllocUtf8Strings_ManagedUtf8StringAndEmptyArrays_BuildAlignedPointerTablesWithOptionalSentinel()
    {
        // Arrange
        using var arena = new ScopedArena(stackalloc byte[512]);
        string?[] mixedItems = ["VK_KHR_surface", null, UnicodeSample, ""];
        string?[] argvItems = ["app", "--lang=ru", UnicodeSample];
        Utf8String[] u8Items = [Utf8String.FromString("alpha"), Utf8String.FromString(UnicodeSample)];

        // Act
        var utf8Table = arena.AllocUtf8Strings(mixedItems, nullTerminatedArray: false);
        var argv8 = arena.AllocUtf8Strings(argvItems, nullTerminatedArray: true);
        var u8Table8 = arena.AllocUtf8Strings(u8Items, nullTerminatedArray: true);
        var empty8 = arena.AllocUtf8Strings(ReadOnlySpan<string?>.Empty);
        var emptySentinel8 = arena.AllocUtf8Strings(ReadOnlySpan<string?>.Empty, nullTerminatedArray: true);

        // Assert
        Assert.Equal((nuint)4, utf8Table.Length);
        Assert.Equal("VK_KHR_surface", utf8Table[0].ToString());
        Assert.True(utf8Table[1].IsNull);
        Assert.Equal(UnicodeSample, utf8Table[2].ToString());
        Assert.False(utf8Table[3].IsNull);
        Assert.Equal(string.Empty, utf8Table[3].ToString());

        Assert.Equal((nuint)3, argv8.Length);
        Assert.True(argv8.Pointer[3].IsNull);
        Assert.Equal(3, argv8.Pointer.AsReadOnly().AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, argv8.Pointer.AsNullTerminatedSpan()[2].ToString());

        Assert.Equal(2, u8Table8.Pointer.AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, u8Table8[1].ToString());

        Assert.True(empty8.IsEmpty);
        Assert.True(empty8.Pointer.IsNull);
        Assert.True(emptySentinel8.IsEmpty);
        Assert.False(emptySentinel8.Pointer.IsNull);
        Assert.True(emptySentinel8.Pointer[0].IsNull);
        Assert.True(emptySentinel8.Pointer.AsNullTerminatedSpan().IsEmpty);
    }

    [Fact]
    public void AllocUtf16Strings_ManagedUtf8StringAndEmptyArrays_BuildAlignedWidePointerTablesWithOptionalSentinel()
    {
        // Arrange
        using var arena = new ScopedArena(stackalloc byte[512]);
        string?[] mixedItems = ["VK_KHR_surface", null, UnicodeSample, ""];
        string?[] argvItems = ["app", "--lang=ru", UnicodeSample];
        Utf8String[] u8Items = [Utf8String.FromString("alpha"), Utf8String.FromString(UnicodeSample)];

        // Act
        var utf16Table = arena.AllocUtf16Strings(mixedItems, nullTerminatedArray: false);
        var argv16 = arena.AllocUtf16Strings(argvItems, nullTerminatedArray: true);
        var u8Table16 = arena.AllocUtf16Strings(u8Items, nullTerminatedArray: true);
        var empty16 = arena.AllocUtf16Strings(ReadOnlySpan<string?>.Empty);
        var emptySentinel16 = arena.AllocUtf16Strings(ReadOnlySpan<string?>.Empty, nullTerminatedArray: true);

        // Assert
        Assert.Equal((nuint)4, utf16Table.Length);
        Assert.True(utf16Table[1].IsNull);
        Assert.Equal(UnicodeSample, utf16Table[2].ToString());

        Assert.Equal((nuint)3, argv16.Length);
        Assert.True(argv16.Pointer[3].IsNull);
        Assert.Equal(3, argv16.Pointer.AsReadOnly().AsNullTerminatedSpan().Length);
        Assert.Equal("--lang=ru", argv16.Pointer.AsNullTerminatedSpan()[1].ToString());

        Assert.Equal(2, u8Table16.Pointer.AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, u8Table16[1].ToString());

        Assert.True(empty16.Pointer.IsNull);
        Assert.True(emptySentinel16.IsEmpty);
        Assert.False(emptySentinel16.Pointer.IsNull);
        Assert.True(emptySentinel16.Pointer[0].IsNull);
        Assert.True(emptySentinel16.Pointer.AsNullTerminatedSpan().IsEmpty);
    }

    [Fact]
    public void AllocSpan_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var negativeLength = -1;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocSpan<int>(negativeLength);
        });
    }

    [Theory]
    [InlineData(3UL)]
    [InlineData(6UL)]
    [InlineData(12UL)]
    public void AllocationMethods_NonPowerOfTwoAlignment_ThrowArgumentException(ulong nonPow2)
    {
        // Arrange
        var invalidAlignment = (nuint)nonPow2;

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.Alloc<int>(alignment: invalidAlignment);
        });
        Assert.Throws<ArgumentException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.Copy(42, alignment: invalidAlignment);
        });
        Assert.Throws<ArgumentException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocSpan<int>(0, alignment: invalidAlignment);
        });
        Assert.Throws<ArgumentException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.CopySpan<int>([1, 2], alignment: invalidAlignment);
        });
        Assert.Throws<ArgumentException>(() =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocBytes(16, alignment: invalidAlignment);
        });
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Vec3
    {
        public float X;
        public float Y;
        public float Z;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MockExtensionNode
    {
        public uint SType;
        public ReadOnlyPtr PNext;
        public Bool32 Enabled;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MockQueueCreateInfo
    {
        public uint SType;
        public uint QueueFamilyIndex;
        public PtrSpan<float> Priorities;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MockDeviceCreateInfo
    {
        public uint SType;
        public ReadOnlyPtr PNext;
        public ReadOnlyPtrSpan<MockQueueCreateInfo> Queues;
        public ReadOnlyPtrSpan<ReadOnlyUtf8CString> EnabledLayers;
        public ReadOnlyPtrSpan<ReadOnlyUtf8CString> EnabledExtensions;
    }
}
