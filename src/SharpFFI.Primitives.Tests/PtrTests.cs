using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static partial class PtrTests
{
    public struct Vec3
    {
        public float X;
        public float Y;
        public float Z;
    }

    // Compile-time verification that Ptr<T> and ReadOnlyPtr<T> (including Ptr<char> and Ptr<Vec3>)
    // work directly in [LibraryImport] across value, ref, out, return, and Span<Ptr<T>> positions.
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Ptr<Vec3> MockProcessVectors(
        ReadOnlyPtr<Vec3> source,
        Ptr<Vec3> destination,
        ref Ptr<int> cursor,
        out ReadOnlyPtr<char> wideOut,
        Span<Ptr<int>> outputTable,
        ReadOnlySpan<ReadOnlyPtr<byte>> inputChunks);

    [LibraryImport("ucrtbase", EntryPoint = "memcpy")]
    private static partial Ptr<int> UcrtMemCpy(Ptr<int> dest, ReadOnlyPtr<int> src, nuint byteCount);

    [LibraryImport("ucrtbase", EntryPoint = "strtol")]
    private static partial int UcrtStrTol(ReadOnlyPtr<byte> str, Span<Ptr<byte>> endPtr, int radix);

    [LibraryImport("ucrtbase", EntryPoint = "wcstol")]
    private static partial int UcrtWcsTol(ReadOnlyPtr<char> str, Span<Ptr<char>> endPtr, int radix);

    [Fact]
    public static void LayoutAndNullSemantics_MatchNativePointerAbi()
    {
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<Ptr<byte>>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<Ptr<char>>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<Ptr<Vec3>>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<ReadOnlyPtr<byte>>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<ReadOnlyPtr<char>>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<ReadOnlyPtr<Vec3>>());

        var nullMut = Ptr<int>.Null;
        var nullRo = ReadOnlyPtr<int>.Null;

        Assert.True(nullMut.IsNull);
        Assert.True(nullRo.IsNull);
        Assert.True(!nullMut);
        Assert.True(!nullRo);
        Assert.Equal(0, nullMut ? 1 : 0);
        Assert.Equal(0, nullRo ? 1 : 0);
        Assert.True(nullMut == nullRo);
        Assert.True(nullRo == nullMut);
        Assert.True(nullMut.AsSpan(0).IsEmpty);
        Assert.True(nullMut.AsReadOnlySpan(0).IsEmpty);
        Assert.True(nullRo.AsReadOnlySpan(0).IsEmpty);
    }

    [Fact]
    public static unsafe void DereferenceIndexingArithmeticAndSafeCollections_WorkWithoutHeapAllocations()
    {
        Span<Vec3> storage = stackalloc Vec3[4];
        storage[0] = new Vec3 { X = 1, Y = 2, Z = 3 };
        storage[1] = new Vec3 { X = 4, Y = 5, Z = 6 };
        storage[2] = new Vec3 { X = 7, Y = 8, Z = 9 };
        storage[3] = new Vec3 { X = 10, Y = 11, Z = 12 };

        fixed (Vec3* rawBase = storage)
        {
            Ptr<Vec3> basePtr = rawBase;
            var inferredMut = Ptr.FromPointer(rawBase);
            var inferredRo = ReadOnlyPtr.FromPointer(rawBase);

            Assert.Equal(basePtr, inferredMut);
            Assert.True(basePtr == inferredRo);
            Assert.True(basePtr == rawBase);
            Assert.True(rawBase == basePtr);
            Assert.True(basePtr != (Vec3*)null);
            Assert.True(inferredRo == rawBase);
            Assert.True(inferredRo != (Vec3*)null);

            Vec3* unwrapped = basePtr;
            Assert.True(unwrapped == rawBase);
            Assert.True(basePtr.Value == rawBase);
            Assert.True(inferredRo.Value == rawBase);

            // Mixed arithmetic and relational comparisons with raw T* pointers
            Assert.Equal((nint)2, (basePtr + 2) - rawBase);
            Assert.Equal((nint)(-2), rawBase - (basePtr + 2));
            Assert.Equal((nint)2, (inferredRo + 2) - rawBase);
            Assert.Equal((nint)(-2), rawBase - (inferredRo + 2));
            Assert.True(rawBase == inferredRo);
            Assert.True((Vec3*)null != inferredRo);
            Assert.True(basePtr < rawBase + 2);
            Assert.True(rawBase < basePtr + 2);
            Assert.True(basePtr + 2 > rawBase);
            Assert.True(rawBase + 2 > basePtr);
            Assert.True(basePtr <= rawBase);
            Assert.True(rawBase <= basePtr);
            Assert.True(basePtr >= rawBase);
            Assert.True(rawBase >= basePtr);
            Assert.True(inferredRo < rawBase + 2);
            Assert.True(rawBase < inferredRo + 2);
            Assert.True(inferredRo + 2 > rawBase);
            Assert.True(rawBase + 2 > inferredRo);
            Assert.True(inferredRo <= rawBase);
            Assert.True(rawBase <= inferredRo);
            Assert.True(inferredRo >= rawBase);
            Assert.True(rawBase >= inferredRo);

            // Safe code helper consumes Ptr<T> and ReadOnlyPtr<T> inside generic InlineList & Dictionary without unsafe
            ExerciseSafeGenericContainersAndMutation(basePtr, storage.Length);

            Assert.Equal(99f, storage[0].X);
            Assert.Equal(50f, storage[2].Y);

            // Element pointer arithmetic (+, -, ++, --, ptrdiff_t)
            var p2 = basePtr + 2;
            var p2Alt = 2 + basePtr;
            var p2Nint = basePtr + (nint)2;
            var p2NintAlt = (nint)2 + basePtr;
            var p2Nuint = basePtr + (nuint)2;
            var p2NuintAlt = (nuint)2 + basePtr;
            Assert.Equal(p2, p2Alt);
            Assert.Equal(p2, p2Nint);
            Assert.Equal(p2, p2NintAlt);
            Assert.Equal(p2, p2Nuint);
            Assert.Equal(p2, p2NuintAlt);
            Assert.Equal(basePtr, p2 - (nuint)2);
            Assert.Equal((nint)2, p2 - basePtr);
            Assert.Equal((nint)(-2), basePtr - p2);

            ReadOnlyPtr<Vec3> roBase = basePtr;
            ReadOnlyPtr<Vec3> ro2 = roBase + 2;
            Assert.Equal(ro2, 2 + roBase);
            Assert.Equal(ro2, roBase + (nint)2);
            Assert.Equal(ro2, (nint)2 + roBase);
            Assert.Equal(ro2, roBase + (nuint)2);
            Assert.Equal(ro2, (nuint)2 + roBase);
            Assert.Equal(roBase, ro2 - 2);
            Assert.Equal(roBase, ro2 - (nint)2);
            Assert.Equal(roBase, ro2 - (nuint)2);
            Assert.Equal((nint)2, ro2 - roBase);
            Assert.Equal((nint)2, p2 - roBase);
            Assert.Equal((nint)2, ro2 - basePtr);

            var cursor = basePtr;
            cursor++;
            Assert.Equal(basePtr + 1, cursor);
            cursor--;
            Assert.Equal(basePtr, cursor);

            var roCursor = roBase;
            roCursor++;
            Assert.Equal(roBase + 1, roCursor);
            roCursor--;
            Assert.Equal(roBase, roCursor);

            // Byte-offset arithmetic & Cast<TOther>()
            var yFloatPtr = (basePtr + 1).Cast<float>() + 1;
            Assert.Equal(5f, yFloatPtr.AsRef());

            var roZFloatPtr = (roBase + 1).Cast<float>() + 2;
            Assert.Equal(6f, roZFloatPtr.AsRef());

            var byteShifted = basePtr.AddByteOffset(Unsafe.SizeOf<Vec3>() * 3);
            Assert.Equal(77f, byteShifted.AsRef().Z);
            Assert.Equal(basePtr, byteShifted.SubtractByteOffset(Unsafe.SizeOf<Vec3>() * 3));

            var roByteShifted = roBase.AddByteOffset(Unsafe.SizeOf<Vec3>() * 3);
            Assert.Equal(77f, roByteShifted.AsRef().Z);
            Assert.Equal(roBase, roByteShifted.SubtractByteOffset(Unsafe.SizeOf<Vec3>() * 3));
        }
    }

    // Intentionally NOT marked unsafe: verifies clean safe-code ergonomics of Ptr<T> & ReadOnlyPtr<T>
    private static void ExerciseSafeGenericContainersAndMutation(Ptr<Vec3> ptr, int count)
    {
        Assert.False(ptr.IsNull);
        if (ptr)
        {
            ptr.AsRef().X = 99f;
            ptr[2].Y = 50f;
            ptr[(nint)3].Z = 77f;
            ptr[(nuint)1].X = 42f;
        }

        ReadOnlyPtr<Vec3> ro = ptr;
        Assert.Equal(99f, ro.AsRef().X);
        Assert.Equal(42f, ro[(nuint)1].X);
        Assert.Equal(50f, ro[2].Y);
        Assert.Equal(77f, ro[(nint)3].Z);
        Assert.Equal((nuint)ptr, (nuint)ro);
        Assert.Equal((nint)ptr, (nint)ro);

        InlineList<ReadOnlyPtr<Vec3>, InlineBuffer8<ReadOnlyPtr<Vec3>>> ptrList = default;
        for (var i = 0; i < count; i++)
            ptrList.Append(ro + i);

        Assert.Equal(count, ptrList.Count);
        Assert.Equal(50f, ptrList[2].AsRef().Y);

        var dict = new Dictionary<ReadOnlyPtr<Vec3>, int>
        {
            [ro] = 100,
            [ro + 2] = 200
        };
        Assert.Equal(200, dict[(ptr + 2).AsReadOnly()]);

        var span = ptr.AsSpan(count);
        Assert.Equal(77f, span[3].Z);
        Assert.Equal(99f, ro.AsReadOnlySpan(count)[0].X);
    }

    [Fact]
    public static void UnsignedAddressComparisonAndFormatting_HandleHighBitAddressesWithZeroAllocations()
    {
        // High-bit address has negative signed nint representation, but must sort AFTER low positive address
        var low = Ptr<byte>.FromPointer((nuint)0x0000_1000);
        var high = Ptr<byte>.FromPointer(unchecked((nint)0xFFFF_0000_0000_0000UL));
        var roLow = ReadOnlyPtr<byte>.FromPointer((nuint)0x0000_1000);
        var roHigh = ReadOnlyPtr<byte>.FromPointer(unchecked((nuint)0xFFFF_0000_0000_0000UL));

        Assert.Equal(low, Ptr<byte>.FromPointer(0x0000_1000));
        Assert.True(low == roLow);
        Assert.True(high == roHigh);

        Assert.True(low < high);
        Assert.True(high > low);
        Assert.True(low < roHigh);
        Assert.True(roLow < high);
        Assert.True(high > roLow);
        Assert.True(roHigh > low);
        Assert.True(low <= roLow);
        Assert.True(roLow <= low);
        Assert.True(low <= roHigh);
        Assert.True(roLow <= high);
        Assert.True(high >= roLow);
        Assert.True(roHigh >= low);
        Assert.True(roLow >= low);
        Assert.True(roLow < roHigh);
        Assert.True(roHigh > roLow);
        Assert.True(low.CompareTo(high) < 0);
        Assert.True(high.CompareTo(low) > 0);
        Assert.True(low.CompareTo(roHigh) < 0);
        Assert.True(roHigh.CompareTo(low) > 0);

        // Object Equals & CompareTo symmetry across Ptr<T> and ReadOnlyPtr<T>
        Assert.True(low.Equals((object)roLow));
        Assert.True(roLow.Equals((object)low));
        Assert.False(low.Equals((object)"invalid"));
        Assert.Equal(roLow.GetHashCode(), low.GetHashCode());
        Assert.Equal(0, low.CompareTo((object)roLow));
        Assert.Equal(0, roLow.CompareTo((object)low));
        Assert.True(low.CompareTo((object?)null) > 0);
        Assert.True(roLow.CompareTo((object?)null) > 0);
        Assert.Throws<ArgumentException>(() => low.CompareTo("invalid"));
        Assert.Throws<ArgumentException>(() => roLow.CompareTo("invalid"));

        var arr = new[] { high, Ptr<byte>.Null, low };
        Array.Sort(arr);
        Assert.Equal([Ptr<byte>.Null, low, high], arr);

        // Formatting: default "0x..." and custom format specifiers
        var sample = Ptr<int>.FromPointer(0x1A2B3C);
        ReadOnlyPtr<int> roSample = sample;
        Assert.Equal("0x0", Ptr<int>.Null.ToString());
        Assert.Equal("0x0", ReadOnlyPtr<int>.Null.ToString());
        Assert.Equal("0x1A2B3C", sample.ToString());
        Assert.Equal("0x1A2B3C", roSample.ToString());
        Assert.Equal("001a2b3c", sample.ToString("x8", CultureInfo.InvariantCulture));
        Assert.Equal("001a2b3c", roSample.ToString("x8", CultureInfo.InvariantCulture));

        // Zero-allocation TryFormat (UTF-16 & UTF-8)
        _ = RunZeroAllocFormatting(sample, roSample); // warmup
        var before = GC.GetAllocatedBytesForCurrentThread();
        var ok = RunZeroAllocFormatting(sample, roSample);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.True(ok);
        Assert.Equal(0L, allocated);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocFormatting(Ptr<int> mut, ReadOnlyPtr<int> ro)
    {
        Span<char> chars = stackalloc char[32];
        Span<byte> utf8 = stackalloc byte[32];

        if (!mut.TryFormat(chars, out var cw) || !chars[..cw].SequenceEqual("0x1A2B3C"))
            return false;
        if (!ro.TryFormat(utf8, out var bw) || !utf8[..bw].SequenceEqual("0x1A2B3C"u8))
            return false;
        if (mut.TryFormat(chars[..3], out _) || ro.TryFormat(utf8[..3], out _))
            return false;

        return true;
    }

    [Fact]
    public static unsafe void StringBridgesAndLibraryImport_RoundtripAndMutatePtrSpansInPlace()
    {
        using var mutBuf8 = ScopedBuffer.FromSpan("4567_tail\0"u8, stackalloc byte[16]);
        using var mutBuf16 = ScopedBuffer.FromSpan("8910_wide\0", stackalloc char[16]);
        using var native8 = NativeUtf8CString.FromString("4567_tail");
        using var native16 = NativeUtf16CString.FromString("8910_wide");

        // CString <-> Ptr<byte> / Ptr<char> bridges
        Utf8CString mut8 = Utf8CString.FromPointer(mutBuf8.Pointer);
        ReadOnlyUtf8CString ro8 = native8.AsCString();
        Assert.Equal("4567_tail", mut8.Pointer.AsUtf8CString().ToString());
        Assert.Equal("4567_tail", mut8.Pointer.AsReadOnlyUtf8CString().ToString());
        Assert.Equal("4567_tail", ro8.Pointer.AsReadOnlyUtf8CString().ToString());
        Assert.Equal("4567", mut8.Pointer.AsUtf8View(4).ToString());
        Assert.Equal("4567", mut8.Pointer.AsReadOnlyUtf8View(4).ToString());
        Assert.Equal("4567", ro8.Pointer.AsReadOnlyUtf8View(4).ToString());

        Utf16CString mut16 = Utf16CString.FromPointer(mutBuf16.Pointer);
        ReadOnlyUtf16CString ro16 = native16.AsCString();
        Assert.Equal("8910_wide", mut16.Pointer.AsUtf16CString().ToString());
        Assert.Equal("8910_wide", mut16.Pointer.AsReadOnlyUtf16CString().ToString());
        Assert.Equal("8910_wide", ro16.Pointer.AsReadOnlyUtf16CString().ToString());
        Assert.Equal("8910", mut16.Pointer.AsUtf16View(4).ToString());
        Assert.Equal("8910", mut16.Pointer.AsReadOnlyUtf16View(4).ToString());
        Assert.Equal("8910", ro16.Pointer.AsReadOnlyUtf16View(4).ToString());

        if (!OperatingSystem.IsWindows())
            return;

        // End-to-end [LibraryImport] with Ptr<int> / ReadOnlyPtr<int>
        Span<int> src = [11, 22, 33, 44];
        Span<int> dst = stackalloc int[4];
        fixed (int* pSrc = src)
        fixed (int* pDst = dst)
        {
            var ret = UcrtMemCpy(pDst, pSrc, (nuint)(src.Length * sizeof(int)));
            Assert.True(ret == pDst);
            Assert.True(dst.SequenceEqual(src));
        }

        // Zero-copy in-place Span<Ptr<byte>> and Span<Ptr<char>> mutation across [LibraryImport]
        Span<Ptr<byte>> end8 = stackalloc Ptr<byte>[1];
        Assert.Equal(4567, UcrtStrTol(ro8.Pointer, end8, 10));
        Assert.False(end8[0].IsNull);
        Assert.Equal("_tail", end8[0].AsReadOnlyUtf8CString().ToString());

        Span<Ptr<char>> end16 = stackalloc Ptr<char>[1];
        Assert.Equal(8910, UcrtWcsTol(ro16.Pointer, end16, 10));
        Assert.False(end16[0].IsNull);
        Assert.Equal("_wide", end16[0].AsReadOnlyUtf16CString().ToString());
    }

    private struct Reg16
    {
        public ReadOnlyUtf8CString Name;
        public nint Callback;
    }

    private struct Entry24
    {
        public long A;
        public long B;
        public long C;
    }

    [Fact]
    public static unsafe void AsNullTerminatedSpan_HandlesNullBytesCharsPointersAndStructSentinels()
    {
        Assert.True(Ptr<byte>.Null.AsNullTerminatedSpan().IsEmpty);
        Assert.True(ReadOnlyPtr<byte>.Null.AsNullTerminatedSpan().IsEmpty);
        Assert.True(Ptr<ReadOnlyUtf8CString>.Null.AsNullTerminatedSpan().IsEmpty);
        Assert.True(ReadOnlyPtr<ReadOnlyUtf8CString>.Null.AsNullTerminatedSpan().IsEmpty);

        // 1-byte (byte) and 2-byte (char) SIMD paths
        using var mut8Buf = ScopedBuffer.FromSpan("vulkan\0"u8, stackalloc byte[8]);
        using var mut16Buf = ScopedBuffer.FromSpan("direct3d\0", stackalloc char[16]);
        using var s8 = NativeUtf8CString.FromString("vulkan");
        using var s16 = NativeUtf16CString.FromString("direct3d");
        Assert.True(Utf8CString.FromPointer(mut8Buf.Pointer).Pointer.AsNullTerminatedSpan().SequenceEqual("vulkan"u8));
        Assert.True(s8.Pointer.AsNullTerminatedSpan().SequenceEqual("vulkan"u8));
        Assert.True(Utf16CString.FromPointer(mut16Buf.Pointer).Pointer.AsNullTerminatedSpan().SequenceEqual("direct3d"));
        Assert.True(s16.Pointer.AsNullTerminatedSpan().SequenceEqual("direct3d"));

        // 4-byte sentinel (uint)
        Span<uint> attrs = [0x10, 0x20, 0x30, 0, 0x99];
        fixed (uint* pAttrs = attrs)
        {
            Ptr<uint> mutAttrs = pAttrs;
            ReadOnlyPtr<uint> roAttrs = pAttrs;
            Assert.Equal([0x10u, 0x20u, 0x30u], mutAttrs.AsNullTerminatedSpan().ToArray());
            Assert.Equal([0x10u, 0x20u, 0x30u], roAttrs.AsNullTerminatedSpan().ToArray());
        }

        // Value-sized (argv / environ const char* const*)
        using var arg0 = NativeUtf8CString.FromString("--headless");
        using var arg1 = NativeUtf8CString.FromString("--threads=8");
        Span<ReadOnlyUtf8CString> argv = [arg0.AsCString(), arg1.AsCString(), ReadOnlyUtf8CString.Null, arg0.AsCString()];
        fixed (ReadOnlyUtf8CString* pArgv = argv)
        {
            ReadOnlyPtr<ReadOnlyUtf8CString> roArgv = pArgv;
            var parsed = roArgv.AsNullTerminatedSpan();
            Assert.Equal(2, parsed.Length);
            Assert.Equal("--headless", parsed[0].ToString());
            Assert.Equal("--threads=8", parsed[1].ToString());
        }

        // 16-byte C registration table sentinel ({ NULL, NULL }) and 24-byte struct sentinel
        Span<Reg16> regs =
        [
            new Reg16 { Name = arg0.AsCString(), Callback = 1 },
            new Reg16 { Name = arg1.AsCString(), Callback = 2 },
            default,
            new Reg16 { Name = arg0.AsCString(), Callback = 3 }
        ];
        fixed (Reg16* pRegs = regs)
        {
            ReadOnlyPtr<Reg16> roRegs = pRegs;
            Assert.Equal(2, roRegs.AsNullTerminatedSpan().Length);
        }

        Span<Entry24> entries24 =
        [
            new Entry24 { A = 1, B = 2 },
            new Entry24 { C = 5 },
            default
        ];
        fixed (Entry24* pEntries = entries24)
        {
            Ptr<Entry24> mutEntries = pEntries;
            Assert.Equal(2, mutEntries.AsNullTerminatedSpan().Length);
        }
    }

    [Fact]
    public static unsafe void UntypedPtrAndReadOnlyPtr_SupportConversionsByteOffsetsComparisonsAndFormatting()
    {
        Assert.Equal(sizeof(nint), sizeof(Ptr));
        Assert.Equal(sizeof(nint), sizeof(ReadOnlyPtr));

        var nullPtr = Ptr.Null;
        var nullRo = ReadOnlyPtr.Null;
        Assert.True(nullPtr.IsNull);
        Assert.True(nullRo.IsNull);
        Assert.True(!nullPtr);
        Assert.True(!nullRo);
        Assert.False(nullPtr ? true : false);
        Assert.False(nullRo ? true : false);
        Assert.Equal("0x0", nullPtr.ToString());
        Assert.Equal("0x0", nullRo.ToString());

        Span<int> items = [10, 20, 30];
        fixed (int* rawBase = items)
        {
            // Generic inference Ptr.FromPointer(T*) still returns typed Ptr<int>, while typed Ptr<int> implicitly widens to untyped Ptr / ReadOnlyPtr
            Ptr<int> typedMut = Ptr.FromPointer(rawBase);
            ReadOnlyPtr<int> typedRo = ReadOnlyPtr.FromPointer(rawBase);

            Ptr untypedMut = typedMut;
            ReadOnlyPtr untypedRoFromMut = typedMut;
            ReadOnlyPtr untypedRoFromTypedRo = typedRo;
            ReadOnlyPtr untypedRoFromUntypedMut = untypedMut;

            Assert.Equal(untypedMut, Ptr.FromPointer((void*)rawBase));
            Assert.True(untypedMut == untypedRoFromMut);
            Assert.True(untypedRoFromTypedRo == untypedRoFromUntypedMut);
            Assert.True(untypedMut == (void*)rawBase);

            // Byte-offset shifting + Cast<T>() / explicit cast back to typed Ptr<int>
            var secondUntyped = untypedMut.AddByteOffset(sizeof(int));
            Assert.True(secondUntyped > untypedMut);
            Assert.Equal(20, secondUntyped.Cast<int>().AsRef());
            Assert.Equal(20, ((Ptr<int>)secondUntyped).AsRef());
            Assert.Equal(10, secondUntyped.SubtractByteOffset(sizeof(int)).AsReadOnly().Cast<int>().AsRef());
            Assert.Equal(20, ((ReadOnlyPtr<int>)secondUntyped.AsReadOnly()).AsRef());

            // High-bit address roundtrip in checked mode across typed and untyped pointers
            checked
            {
                nuint high = ((nuint)1 << (sizeof(nuint) * 8 - 1)) | 0xABCDu;
                nint signedHigh = unchecked((nint)high);

                var typedP1 = Ptr<byte>.FromPointer(signedHigh);
                var typedP2 = (Ptr<byte>)signedHigh;
                var typedP3 = (Ptr<byte>)high;
                var typedRo1 = ReadOnlyPtr<byte>.FromPointer(signedHigh);
                var typedRo2 = (ReadOnlyPtr<byte>)signedHigh;
                var typedRo3 = (ReadOnlyPtr<byte>)high;
                Assert.Equal(typedP1, typedP2);
                Assert.Equal(typedP1, typedP3);
                Assert.Equal(typedRo1, typedRo2);
                Assert.Equal(typedRo1, typedRo3);
                Assert.True(typedP1 == typedRo1);
                Assert.Equal(signedHigh, (nint)typedP1);
                Assert.Equal(high, (nuint)typedP1);
                Assert.Equal(signedHigh, (nint)typedRo1);
                Assert.Equal(high, (nuint)typedRo1);

                var p1 = Ptr.FromPointer(signedHigh);
                var p2 = (Ptr)high;
                var p3 = (Ptr)signedHigh;
                var ro1 = ReadOnlyPtr.FromPointer(signedHigh);
                var ro2 = (ReadOnlyPtr)high;
                var ro3 = (ReadOnlyPtr)signedHigh;
                Assert.Equal(p1, p2);
                Assert.Equal(p1, p3);
                Assert.Equal(ro1, ro2);
                Assert.Equal(ro1, ro3);
                Assert.True(p1.Equals(ro1));
                Assert.True(ro1.Equals(p1));
                Assert.True(p1.Equals((object)ro1));
                Assert.True(ro1.Equals((object)p1));
                Assert.False(p1.Equals((object)"invalid"));
                Assert.False(ro1.Equals((object)"invalid"));
                Assert.Equal(p1.GetHashCode(), ro1.GetHashCode());
                Assert.Equal(signedHigh, (nint)p1);
                Assert.Equal(high, (nuint)ro1);

                var lowUntyped = (Ptr)(nuint)0x1000u;
                var roLowUntyped = (ReadOnlyPtr)(nuint)0x1000u;
                Assert.True(lowUntyped < p1);
                Assert.True(p1 > lowUntyped);
                Assert.True(lowUntyped <= p1);
                Assert.True(p1 >= lowUntyped);
                Assert.True(lowUntyped < ro1);
                Assert.True(p1 > roLowUntyped);
                Assert.True(lowUntyped <= roLowUntyped);
                Assert.True(p1 >= ro1);
                Assert.True(roLowUntyped < ro1);
                Assert.True(ro1 > roLowUntyped);
                Assert.True(roLowUntyped <= ro1);
                Assert.True(ro1 >= roLowUntyped);
                Assert.True(roLowUntyped < p1);
                Assert.True(ro1 > lowUntyped);
                Assert.True(roLowUntyped <= lowUntyped);
                Assert.True(ro1 >= p1);

                Assert.True(lowUntyped.CompareTo(p1) < 0);
                Assert.True(p1.CompareTo(lowUntyped) > 0);
                Assert.True(lowUntyped.CompareTo(ro1) < 0);
                Assert.True(roLowUntyped.CompareTo(ro1) < 0);
                Assert.True(ro1.CompareTo(roLowUntyped) > 0);
                Assert.True(ro1.CompareTo(lowUntyped) > 0);
                Assert.Equal(0, p1.CompareTo((object)ro1));
                Assert.Equal(0, ro1.CompareTo((object)p1));
                Assert.True(p1.CompareTo((object?)null) > 0);
                Assert.True(ro1.CompareTo((object?)null) > 0);
                Assert.Throws<ArgumentException>(() => p1.CompareTo("invalid"));
                Assert.Throws<ArgumentException>(() => ro1.CompareTo("invalid"));

                Span<char> chars = stackalloc char[32];
                Span<byte> utf8 = stackalloc byte[32];
                Assert.True(p1.TryFormat(chars, out var cw));
                Assert.True(ro1.TryFormat(utf8, out var bw));
                Assert.Equal(p1.ToString(), new string(chars[..cw]));
                Assert.Equal(p1.ToString(), Encoding.UTF8.GetString(utf8[..bw]));
                Assert.Equal(ro1.ToString("x", CultureInfo.InvariantCulture), p1.ToString("x", CultureInfo.InvariantCulture));
                Assert.False(p1.TryFormat(chars[..2], out var shortCw));
                Assert.Equal(0, shortCw);
                Assert.False(ro1.TryFormat(utf8[..2], out var shortBw));
                Assert.Equal(0, shortBw);
                Assert.True(Ptr.Null.TryFormat(chars[..3], out var nullCw));
                Assert.Equal(3, nullCw);
            }

            // Mixed comparisons with raw void*, AsRef<T>(), and DangerousAsMutable()
            void* rawVoid0 = rawBase;
            void* rawVoid1 = rawBase + 1;
            Assert.True(untypedMut.Value == rawVoid0);
            Assert.True(untypedRoFromTypedRo.Value == rawVoid0);
            Assert.True(rawVoid0 == untypedMut);
            Assert.True(untypedMut != (void*)null);
            Assert.True((void*)null != untypedMut);
            Assert.True(untypedRoFromTypedRo == rawVoid0);
            Assert.True(rawVoid0 == untypedRoFromTypedRo);
            Assert.True(untypedRoFromTypedRo != (void*)null);
            Assert.True((void*)null != untypedRoFromTypedRo);

            Assert.True(untypedMut < rawVoid1);
            Assert.True(rawVoid0 < secondUntyped);
            Assert.True(secondUntyped > rawVoid0);
            Assert.True(rawVoid1 > untypedMut);
            Assert.True(untypedMut <= rawVoid0);
            Assert.True(rawVoid0 <= untypedMut);
            Assert.True(untypedMut >= rawVoid0);
            Assert.True(rawVoid0 >= untypedMut);

            var secondUntypedRo = secondUntyped.AsReadOnly();
            Assert.True(untypedRoFromTypedRo < rawVoid1);
            Assert.True(rawVoid0 < secondUntypedRo);
            Assert.True(secondUntypedRo > rawVoid0);
            Assert.True(rawVoid1 > untypedRoFromTypedRo);
            Assert.True(untypedRoFromTypedRo <= rawVoid0);
            Assert.True(rawVoid0 <= untypedRoFromTypedRo);
            Assert.True(untypedRoFromTypedRo >= rawVoid0);
            Assert.True(rawVoid0 >= untypedRoFromTypedRo);

            Assert.Equal(10, untypedRoFromTypedRo.AsRef<int>());
            untypedMut.AsRef<int>() = 111;
            Assert.Equal(111, items[0]);

            Ptr<int> castConstTyped = typedRo.DangerousAsMutable();
            castConstTyped[1] = 222;
            Assert.Equal(222, items[1]);

            Ptr castConstUntyped = secondUntypedRo.DangerousAsMutable();
            castConstUntyped.AsRef<int>() = 333;
            Assert.Equal(333, items[1]);
        }
    }

    private sealed class CallbackState
    {
        public int Counter { get; set; }
    }

    [StructLayout(LayoutKind.Sequential)]
    private sealed class BlittablePayload
    {
        public int Id;
        public float Weight;
    }

    [Fact]
    public static void TypedGCHandleBridges_RoundtripStrongWeakAndPinnedHandles()
    {
        // 1. Strong GCHandle<T> <-> Ptr / ReadOnlyPtr
        var state = new CallbackState { Counter = 42 };
        using (var strong = new GCHandle<CallbackState>(state))
        {
            Ptr opaqueMut = Ptr.FromGCHandle(strong);
            ReadOnlyPtr opaqueRo = ReadOnlyPtr.FromGCHandle(strong);

            Assert.False(opaqueMut.IsNull);
            Assert.Equal(opaqueMut, opaqueRo);
            Assert.Same(state, opaqueMut.GetGCHandleTarget<CallbackState>());
            Assert.Same(state, opaqueRo.GetGCHandleTarget<CallbackState>());
            Assert.Equal(strong, opaqueMut.ToGCHandle<CallbackState>());
            Assert.Equal(strong, opaqueRo.ToGCHandle<CallbackState>());
        }

        // 2. WeakGCHandle<T> <-> Ptr / ReadOnlyPtr (live and collected targets)
        using (var liveWeak = new WeakGCHandle<CallbackState>(state))
        {
            Ptr weakMut = Ptr.FromGCHandle(liveWeak);
            ReadOnlyPtr weakRo = ReadOnlyPtr.FromGCHandle(liveWeak);

            Assert.True(weakMut.TryGetWeakGCHandleTarget<CallbackState>(out var target1));
            Assert.Same(state, target1);
            Assert.True(weakRo.TryGetWeakGCHandleTarget<CallbackState>(out var target2));
            Assert.Same(state, target2);
            Assert.Equal(liveWeak, weakMut.ToWeakGCHandle<CallbackState>());
            Assert.Equal(liveWeak, weakRo.ToWeakGCHandle<CallbackState>());
        }

        using (var deadWeak = CreateCollectibleWeakHandle(out var deadMut, out var deadRo))
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();

            Assert.False(deadMut.TryGetWeakGCHandleTarget<CallbackState>(out var collected1));
            Assert.Null(collected1);
            Assert.False(deadRo.TryGetWeakGCHandleTarget<CallbackState>(out var collected2));
            Assert.Null(collected2);
        }

        GC.KeepAlive(state);

        // 3. PinnedGCHandle<T[]> -> Ptr<T> / ReadOnlyPtr<T>
        var array = new[] { 10, 20, 30, 40 };
        using (var pinArray = new PinnedGCHandle<int[]>(array))
        {
            Ptr<int> pArr = Ptr.FromPinnedArray(pinArray);
            ReadOnlyPtr<int> roArr = ReadOnlyPtr.FromPinnedArray(pinArray);

            Assert.Equal(Ptr<int>.FromPinnedArray(pinArray), pArr);
            Assert.Equal(ReadOnlyPtr<int>.FromPinnedArray(pinArray), roArr);
            Assert.True(pArr == roArr);
            Assert.Equal(30, roArr[2]);

            pArr[2] = 777;
            Assert.Equal(777, array[2]);
            Assert.Equal(777, roArr[2]);
        }

        using (var pinNullArray = new PinnedGCHandle<int[]>(null!))
        {
            Assert.True(Ptr.FromPinnedArray(pinNullArray).IsNull);
            Assert.True(ReadOnlyPtr.FromPinnedArray(pinNullArray).IsNull);
        }

        // 4. PinnedGCHandle<string> -> ReadOnlyPtr<char>
        const string text = "SharpFFI_Pinned";
        using (var pinStr = new PinnedGCHandle<string>(text))
        {
            ReadOnlyPtr<char> pChars = ReadOnlyPtr.FromPinnedString(pinStr);
            Assert.False(pChars.IsNull);
            Assert.True(pChars.AsNullTerminatedSpan().SequenceEqual(text));
        }

        using (var pinNullStr = new PinnedGCHandle<string>(null!))
        {
            Assert.True(ReadOnlyPtr.FromPinnedString(pinNullStr).IsNull);
        }

        // 5. PinnedGCHandle<object> (boxed unmanaged struct) & sequential blittable class -> FromPinnedObjectData
        object boxedVec = new Vec3 { X = 1.5f, Y = 2.5f, Z = 3.5f };
        using (var pinBox = new PinnedGCHandle<object>(boxedVec))
        {
            Ptr<Vec3> pVec = Ptr<Vec3>.FromPinnedObjectData(pinBox);
            ReadOnlyPtr<Vec3> roVec = ReadOnlyPtr<Vec3>.FromPinnedObjectData(pinBox);
            Ptr untypedBox = Ptr.FromPinnedObjectData(pinBox);
            ReadOnlyPtr roUntypedBox = ReadOnlyPtr.FromPinnedObjectData(pinBox);

            Assert.True(pVec == roVec);
            Assert.True(untypedBox == roUntypedBox);
            Assert.Equal(1.5f, roVec.AsRef().X);
            Assert.Equal(3.5f, roUntypedBox.AsRef<Vec3>().Z);

            pVec.AsRef().Y = 99.5f;
            Assert.Equal(99.5f, ((Vec3)boxedVec).Y);
            Assert.Equal(99.5f, untypedBox.AsRef<Vec3>().Y);
        }

        var payload = new BlittablePayload { Id = 7, Weight = 12.25f };
        using (var pinClass = new PinnedGCHandle<BlittablePayload>(payload))
        {
            Ptr pPayload = Ptr.FromPinnedObjectData(pinClass);
            Assert.Equal(7, pPayload.AsRef<int>());
            pPayload.AddByteOffset(sizeof(int)).AsRef<float>() = 64.5f;
            Assert.Equal(64.5f, payload.Weight);
        }
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakGCHandle<CallbackState> CreateCollectibleWeakHandle(out Ptr mutPtr, out ReadOnlyPtr roPtr)
    {
        var ephemeral = new CallbackState { Counter = 99 };
        var handle = new WeakGCHandle<CallbackState>(ephemeral);
        mutPtr = Ptr.FromGCHandle(handle);
        roPtr = ReadOnlyPtr.FromGCHandle(handle);
        return handle;
    }
}
