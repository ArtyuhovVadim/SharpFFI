using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static class ScopedArenaTests
{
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

    [Fact]
    public static void FastPathGraphAndAlignment_BuildComplexStructGraphWithZeroGcAllocations()
    {
        // Warm up JIT before GC allocation measurement
        _ = RunFastPathGraphProbe();

        var before = GC.GetAllocatedBytesForCurrentThread();
        var ok = RunFastPathGraphProbe();
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.True(ok);
        Assert.Equal(0, after - before);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunFastPathGraphProbe()
    {
        Span<byte> dirtyScratch = stackalloc byte[1024];
        dirtyScratch.Fill(0xFE);
        using var arena = new ScopedArena(dirtyScratch);

        // Unaligned 1-byte allocation followed by types of natural alignments 2, 4 (sizeof 12), 8, 16, and explicit 64
        var b = arena.Copy<byte>(0x7F);
        var s = arena.Copy<short>(0x1234);
        var v = arena.Copy(new Vec3 { X = 1f, Y = 2f, Z = 3f });
        var l = arena.Copy<long>(0x0102_0304_0506_0708L);
        var u128 = arena.Copy(new UInt128(0xAA, 0xBB));
        var simdBlock = arena.AllocSpan<float>(8, clear: true, alignment: 64);

        if (((nuint)s % 2) != 0 || ((nuint)v % 4) != 0 || ((nuint)l % 8) != 0 || ((nuint)u128 % 16) != 0 || ((nuint)simdBlock.Pointer % 64) != 0)
            return false;

        // Verify separated Alloc<T>(bool clear) vs Copy<T>(in T value) on bool, Bool8, and Bool32 over dirty scratch memory
        var boolCopiedTrue = arena.Copy(true);
        var boolClearedPositional = arena.Alloc<bool>(true);
        var bool8CopiedTrue = arena.Copy<Bool8>(true);
        var bool8ClearedPositional = arena.Alloc<Bool8>(true);
        var bool32CopiedTrue = arena.Copy<Bool32>(true);
        var bool32ClearedPositional = arena.Alloc<Bool32>(true);

        if (!boolCopiedTrue.AsRef() || boolClearedPositional.AsRef()
            || !bool8CopiedTrue.AsRef().Value || bool8ClearedPositional.AsRef().Value
            || !bool32CopiedTrue.AsRef().Value || bool32ClearedPositional.AsRef().Value)
        {
            return false;
        }

        // Build pNext chain + nested queue spans + extension C-string tables without heap allocations
        var ext2 = arena.Copy(new MockExtensionNode { SType = 1002, PNext = ReadOnlyPtr.Null, Enabled = true });
        var ext1 = arena.Copy(new MockExtensionNode { SType = 1001, PNext = ext2, Enabled = true });

        ReadOnlySpan<float> q0Prio = stackalloc float[] { 1.0f, 0.5f };
        ReadOnlySpan<float> q1Prio = stackalloc float[] { 0.75f };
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

        return b.AsRef() == 0x7F
            && s.AsRef() == 0x1234
            && v.AsRef().Z == 3f
            && node1.SType == 1001
            && node2.SType == 1002
            && (bool)node2.Enabled
            && root.Queues.Length == 2
            && root.Queues[0].Priorities[1] == 0.5f
            && root.Queues[1].Priorities[0] == 0.75f
            && root.EnabledLayers[0].AsReadOnlySpan().SequenceEqual("VK_LAYER_KHRONOS_validation"u8)
            && root.EnabledExtensions.IsEmpty;
    }

    [Fact]
    public static void OverflowSpillJumboPreservationAndReset_KeepEarlierPointersStable()
    {
        // Start with 128 B stack scratch:
        // 1) allocate an int in stack scratch (leaves ~124 B)
        // 2) allocate a jumbo 16 KB block (spills to dedicated native page, leaving 0 B in that page -> stack scratch remains active!)
        // 3) allocate another long -> must still land in the remaining stack scratch without allocating a 2nd page!
        Span<byte> scratch = stackalloc byte[128];
        var arena = new ScopedArena(scratch);
        try
        {
            var pFirst = arena.Copy(0x11223344);
            Assert.False(arena.IsHeapAllocated);

            var jumbo = arena.AllocSpan<byte>(16 * 1024, clear: true, alignment: 128);
            Assert.True(arena.IsHeapAllocated);
            Assert.Equal((nuint)0, (nuint)jumbo.Pointer % 128);
            jumbo[0] = 0xAA;
            jumbo[jumbo.Length - 1] = 0xBB;

            var pInRemainingScratch = arena.Copy(0x5566_7788_99AA_BBCCL);
            var scratchStart = GetSpanAddress(scratch);
            var scratchEnd = scratchStart + (nuint)scratch.Length;
            Assert.InRange((nuint)pFirst, scratchStart, scratchEnd - sizeof(int));
            Assert.InRange((nuint)pInRemainingScratch, scratchStart, scratchEnd - sizeof(long));

            // Now force multiple standard page spills (4 KB -> 8 KB) and verify EVERY earlier pointer stays intact
            var ptrs = new Ptr<long>[1200];
            for (var i = 0; i < ptrs.Length; i++)
            {
                ptrs[i] = arena.Copy((long)i * 7 + 3);
            }

            Assert.Equal(0x11223344, pFirst.AsRef());
            Assert.Equal(0x5566_7788_99AA_BBCCL, pInRemainingScratch.AsRef());
            Assert.Equal((byte)0xAA, jumbo[0]);
            Assert.Equal((byte)0xBB, jumbo[jumbo.Length - 1]);
            for (var i = 0; i < ptrs.Length; i++)
            {
                Assert.Equal((long)i * 7 + 3, ptrs[i].AsRef());
            }

            // Reset frees all native pages and rewinds back into stack scratch
            arena.Reset();
            Assert.False(arena.IsHeapAllocated);
            Assert.Equal((nuint)0, arena.BytesAllocated);

            for (var iter = 0; iter < 500; iter++)
            {
                var slot = arena.Copy(iter);
                var text = arena.AllocUtf8("cycle_ok");
                Assert.Equal(iter, slot.AsRef());
                Assert.Equal("cycle_ok", text.ToString());
                Assert.False(arena.IsHeapAllocated);
                arena.Reset();
            }
        }
        finally
        {
            arena.Dispose();
            arena.Dispose(); // idempotent second dispose
        }

        // Default / empty arena lazily allocates native page on first non-empty request
        using var defaultArena = new ScopedArena();
        Assert.True(defaultArena.AllocSpan<int>(0).IsEmpty);
        Assert.True(defaultArena.CopySpan(ReadOnlySpan<int>.Empty).IsEmpty);
        Assert.False(defaultArena.IsHeapAllocated);

        var lazyVal = defaultArena.Copy(42);
        Assert.True(defaultArena.IsHeapAllocated);
        Assert.Equal(42, lazyVal.AsRef());
    }

    private static unsafe nuint GetSpanAddress(Span<byte> span) => (nuint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(span));

    [Fact]
    public static void Utf8AndUtf16StringsAndStringArrays_HandleFastSlowNullSentinelAndEmbeddedNulls()
    {
        const string UnicodeSample = "Привет 🚀 世界";
        const string EmbeddedNullSample = "head\0ignored_tail";

        // Tiny 24-byte scratch buffer forces both fast-path (short strings) and slow-path (page spill) transcoding
        using var arena = new ScopedArena(stackalloc byte[24]);

        // Null string vs empty string handling in C# 14
        string? nullString = null;
        var nullUtf8Var = arena.AllocUtf8(nullString);
        var nullUtf8Literal = arena.AllocUtf8(null);
        var nullUtf16Var = arena.AllocUtf16(nullString);
        var nullUtf16Literal = arena.AllocUtf16(null);
        Assert.True(nullUtf8Var.IsNull);
        Assert.True(nullUtf8Literal.IsNull);
        Assert.True(nullUtf16Var.IsNull);
        Assert.True(nullUtf16Literal.IsNull);
        Assert.Equal((nuint)0, arena.BytesAllocated);

        var emptyStrUtf8 = arena.AllocUtf8(string.Empty);
        var emptyStrUtf16 = arena.AllocUtf16(string.Empty);
        Assert.False(emptyStrUtf8.IsNull);
        Assert.False(emptyStrUtf16.IsNull);
        Assert.Equal(string.Empty, emptyStrUtf8.ToString());
        Assert.Equal(string.Empty, emptyStrUtf16.ToString());

        var fastUtf8 = arena.AllocUtf8("vk");
        var fastUtf8Bytes = arena.AllocUtf8("gl\0extra"u8);
        Assert.False(arena.IsHeapAllocated);
        Assert.Equal("vk", fastUtf8.ToString());
        Assert.Equal("gl", fastUtf8Bytes.ToString());

        // Spills onto 4 KB native page
        var slowUtf8 = arena.AllocUtf8(UnicodeSample);
        var truncatedUtf8 = arena.AllocUtf8(EmbeddedNullSample);
        var emptyUtf8 = arena.AllocUtf8(ReadOnlySpan<char>.Empty);
        Assert.True(arena.IsHeapAllocated);
        Assert.Equal(UnicodeSample, slowUtf8.ToString());
        Assert.Equal("head", truncatedUtf8.ToString());
        Assert.Equal(string.Empty, emptyUtf8.ToString());
        Assert.False(emptyUtf8.IsNull);

        var utf16FromChars = arena.AllocUtf16(UnicodeSample);
        var utf16Truncated = arena.AllocUtf16(EmbeddedNullSample);
        var utf16FromUtf8Fast = arena.AllocUtf16(System.Text.Encoding.UTF8.GetBytes(UnicodeSample));
        var utf16FromUtf8Trunc = arena.AllocUtf16("wide\0drop"u8);
        Assert.Equal(UnicodeSample, utf16FromChars.ToString());
        Assert.Equal("head", utf16Truncated.ToString());
        Assert.Equal(UnicodeSample, utf16FromUtf8Fast.ToString());
        Assert.Equal("wide", utf16FromUtf8Trunc.ToString());

        // Test slow-path UTF-8 -> UTF-16 transcoding across tight buffer boundary
        using (var tight16 = new ScopedArena(stackalloc byte[6]))
        {
            var spilled16 = tight16.AllocUtf16(System.Text.Encoding.UTF8.GetBytes(UnicodeSample));
            Assert.True(tight16.IsHeapAllocated);
            Assert.Equal(UnicodeSample, spilled16.ToString());
        }

        // String arrays (const char* const* and LPCWSTR*) with null entries and trailing NULL sentinel + AsNullTerminatedSpan
        string?[] items = ["VK_KHR_surface", null, UnicodeSample, ""];
        var utf8Table = arena.AllocUtf8Strings(items, nullTerminatedArray: false);
        Assert.Equal((nuint)4, utf8Table.Length);
        Assert.Equal("VK_KHR_surface", utf8Table[0].ToString());
        Assert.True(utf8Table[1].IsNull);
        Assert.Equal(UnicodeSample, utf8Table[2].ToString());
        Assert.False(utf8Table[3].IsNull);
        Assert.Equal(string.Empty, utf8Table[3].ToString());

        string?[] argvInput = ["app", "--lang=ru", UnicodeSample];
        var argv8 = arena.AllocUtf8Strings(argvInput, nullTerminatedArray: true);
        Assert.Equal((nuint)3, argv8.Length);
        Assert.True(argv8.Pointer[3].IsNull);
        Assert.Equal(3, argv8.Pointer.AsReadOnly().AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, argv8.Pointer.AsNullTerminatedSpan()[2].ToString());

        var argv16 = arena.AllocUtf16Strings(argvInput, nullTerminatedArray: true);
        Assert.Equal((nuint)3, argv16.Length);
        Assert.True(argv16.Pointer[3].IsNull);
        Assert.Equal(3, argv16.Pointer.AsReadOnly().AsNullTerminatedSpan().Length);
        Assert.Equal("--lang=ru", argv16.Pointer.AsNullTerminatedSpan()[1].ToString());

        var utf16WithNulls = arena.AllocUtf16Strings(items, nullTerminatedArray: false);
        Assert.Equal((nuint)4, utf16WithNulls.Length);
        Assert.True(utf16WithNulls[1].IsNull);
        Assert.Equal(UnicodeSample, utf16WithNulls[2].ToString());

        // Utf8String[] overloads
        Utf8String[] u8Source = [Utf8String.FromString("alpha"), Utf8String.FromString(UnicodeSample)];
        var u8Table8 = arena.AllocUtf8Strings(u8Source, nullTerminatedArray: true);
        Assert.Equal(2, u8Table8.Pointer.AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, u8Table8[1].ToString());

        var u8Table16 = arena.AllocUtf16Strings(u8Source, nullTerminatedArray: true);
        Assert.Equal(2, u8Table16.Pointer.AsNullTerminatedSpan().Length);
        Assert.Equal(UnicodeSample, u8Table16[1].ToString());

        // Empty string arrays with and without trailing NULL sentinel
        Assert.True(arena.AllocUtf8Strings([]).IsEmpty);
        Assert.True(arena.AllocUtf8Strings([]).Pointer.IsNull);
        var emptySentinel8 = arena.AllocUtf8Strings([], nullTerminatedArray: true);
        Assert.True(emptySentinel8.IsEmpty);
        Assert.False(emptySentinel8.Pointer.IsNull);
        Assert.True(emptySentinel8.Pointer[0].IsNull);
        Assert.True(emptySentinel8.Pointer.AsNullTerminatedSpan().IsEmpty);

        Assert.True(arena.AllocUtf16Strings([]).Pointer.IsNull);
        var emptySentinel16 = arena.AllocUtf16Strings([], nullTerminatedArray: true);
        Assert.True(emptySentinel16.IsEmpty);
        Assert.False(emptySentinel16.Pointer.IsNull);
        Assert.True(emptySentinel16.Pointer[0].IsNull);
        Assert.True(emptySentinel16.Pointer.AsNullTerminatedSpan().IsEmpty);
    }

    [Fact]
    public static void InvalidArguments_ThrowExpectedExceptions()
    {
        Assert.Throws<ArgumentOutOfRangeException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocSpan<int>(-1);
        });

        Assert.Throws<ArgumentException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.Alloc<int>(alignment: 3);
        });

        Assert.Throws<ArgumentException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.Copy(42, alignment: 6);
        });

        Assert.Throws<ArgumentException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocSpan<int>(0, alignment: 12);
        });

        Assert.Throws<ArgumentException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.CopySpan<int>([1, 2], alignment: 5);
        });

        Assert.Throws<ArgumentException>(static () =>
        {
            using var arena = new ScopedArena();
            _ = arena.AllocBytes(16, alignment: 3);
        });
    }

    [Fact]
    public static unsafe void AllocBytes_HandlesZeroLengthAlignmentAndZeroInit()
    {
        using var arena = new ScopedArena(stackalloc byte[256]);

        Assert.Equal(Ptr.Null, arena.AllocBytes(0));

        _ = arena.Copy<byte>(0xFF);
        var defaultAligned = arena.AllocBytes(16, clear: true);
        Assert.False(defaultAligned.IsNull);
        Assert.Equal(0UL, (nuint)defaultAligned % (nuint)sizeof(nint));
        Assert.True(defaultAligned.Cast<byte>().AsReadOnlySpan(16).IndexOfAnyExcept((byte)0) < 0);

        var simdAligned = arena.AllocBytes(32, clear: false, alignment: 32);
        Assert.Equal(0UL, (nuint)simdAligned % 32);
    }
}
