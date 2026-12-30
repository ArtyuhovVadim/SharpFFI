using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe sealed partial class PtrTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Ptr<Vec3> MockProcessVectors(
        ReadOnlyPtr<Vec3> source,
        Ptr<Vec3> destination,
        ref Ptr<int> cursor,
        out ReadOnlyPtr<char> wideOut,
        Span<Ptr<int>> outputTable,
        ReadOnlySpan<ReadOnlyPtr<byte>> inputChunks);

    [LibraryImport("ucrtbase", EntryPoint = "memcpy")]
    private static partial Ptr<int> UcrtMemCpy(Ptr<int> destination, ReadOnlyPtr<int> source, nuint byteCount);

    [LibraryImport("ucrtbase", EntryPoint = "strtol")]
    private static partial int UcrtStrTol(ReadOnlyPtr<byte> text, Span<Ptr<byte>> endPointer, int radix);

    [LibraryImport("ucrtbase", EntryPoint = "wcstol")]
    private static partial int UcrtWcsTol(ReadOnlyPtr<char> text, Span<Ptr<char>> endPointer, int radix);

    private static bool IsStrictlyOrderedViaOperators<T>(T lesser, T greater)
        where T : IComparisonOperators<T, T, bool> => lesser < greater && lesser <= greater && greater > lesser && greater >= lesser;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakGCHandle<CallbackState> CreateCollectibleWeakHandle(out Ptr opaquePointer)
    {
        var ephemeralTarget = new CallbackState { Counter = 99 };
        var weakHandle = new WeakGCHandle<CallbackState>(ephemeralTarget);
        opaquePointer = Ptr.FromGCHandle(weakHandle);
        return weakHandle;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocationFormatting(Ptr<int> typedPointer, Ptr untypedPointer)
    {
        Span<char> charBuffer = stackalloc char[32];
        Span<byte> utf8Buffer = stackalloc byte[32];

        if (!typedPointer.TryFormat(charBuffer, out var typedChars) || !charBuffer[..typedChars].SequenceEqual("0x1A2B3C"))
            return false;

        if (!typedPointer.TryFormat(utf8Buffer, out var typedBytes) || !utf8Buffer[..typedBytes].SequenceEqual("0x1A2B3C"u8))
            return false;

        if (!untypedPointer.TryFormat(charBuffer, out var untypedChars) || !charBuffer[..untypedChars].SequenceEqual("0x1A2B3C"))
            return false;

        if (!untypedPointer.TryFormat(utf8Buffer, out var untypedBytes) || !utf8Buffer[..untypedBytes].SequenceEqual("0x1A2B3C"u8))
            return false;

        return !typedPointer.TryFormat(charBuffer[..3], out _) && !untypedPointer.TryFormat(utf8Buffer[..3], out _);
    }

    private static void InvokeTrueAndFalseOperators<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicMethods)] TPointer>(
        TPointer nonNullPointer,
        TPointer nullPointer,
        out bool trueOnNonNull,
        out bool trueOnNull,
        out bool falseOnNonNull,
        out bool falseOnNull)
    {
        var opTrue = typeof(TPointer).GetMethod("op_True", BindingFlags.Public | BindingFlags.Static)!;
        var opFalse = typeof(TPointer).GetMethod("op_False", BindingFlags.Public | BindingFlags.Static)!;

        trueOnNonNull = (bool)opTrue.Invoke(null, [nonNullPointer])!;
        trueOnNull = (bool)opTrue.Invoke(null, [nullPointer])!;
        falseOnNonNull = (bool)opFalse.Invoke(null, [nonNullPointer])!;
        falseOnNull = (bool)opFalse.Invoke(null, [nullPointer])!;
    }

    [Fact]
    public void SizeOf_TypedAndUntypedPtr_MatchesNativePointerSize()
    {
        // Arrange & Act
        var untypedSize = sizeof(Ptr);
        var bytePtrSize = sizeof(Ptr<byte>);
        var charPtrSize = sizeof(Ptr<char>);
        var structPtrSize = sizeof(Ptr<Vec3>);

        // Assert
        Assert.Equal(sizeof(nint), untypedSize);
        Assert.Equal(sizeof(nint), bytePtrSize);
        Assert.Equal(sizeof(nint), charPtrSize);
        Assert.Equal(sizeof(nint), structPtrSize);
    }

    [Fact]
    public void Null_TypedAndUntypedPtr_HasZeroAddressAndIsNullTrue()
    {
        // Arrange & Act
        var typedNull = Ptr<int>.Null;
        Ptr<int> typedDefault = default;
        var untypedNull = Ptr.Null;
        Ptr untypedDefault = default;

        // Assert
        Assert.True(typedNull.IsNull);
        Assert.True(typedNull.Value is null);
        Assert.Equal(typedDefault, typedNull);
        Assert.True(untypedNull.IsNull);
        Assert.True(untypedNull.Value is null);
        Assert.Equal(untypedDefault, untypedNull);
    }

    [Fact]
    public void FromPointer_TypedRawAndVoidPointers_WrapSameAddress()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* rawPointer = items)
        {
            void* voidPointer = rawPointer;

            // Act
            var fromConstructor = new Ptr<int>(rawPointer);
            var fromTypedFactory = Ptr<int>.FromPointer(rawPointer);
            var fromInferredFactory = Ptr.FromPointer(rawPointer);
            var fromVoidFactory = Ptr<int>.FromPointer(voidPointer);

            // Assert
            Assert.False(fromConstructor.IsNull);
            Assert.True(fromConstructor.Value == rawPointer);
            Assert.Equal(fromConstructor, fromTypedFactory);
            Assert.Equal(fromConstructor, fromInferredFactory);
            Assert.Equal(fromConstructor, fromVoidFactory);
        }
    }

    [Fact]
    public void FromPointer_TypedSignedAndUnsignedAddressesInCheckedContext_PreserveHighBitAddress()
    {
        // Arrange
        var highUnsigned = ((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0xABCDu;
        var highSigned = unchecked((nint)highUnsigned);

        // Act
        Ptr<byte> fromSignedFactory;
        Ptr<byte> fromUnsignedFactory;
        Ptr<byte> fromSignedCast;
        Ptr<byte> fromUnsignedCast;
        nint roundtripSigned;
        nuint roundtripUnsigned;

        checked
        {
            fromSignedFactory = Ptr<byte>.FromPointer(highSigned);
            fromUnsignedFactory = Ptr<byte>.FromPointer(highUnsigned);
            fromSignedCast = (Ptr<byte>)highSigned;
            fromUnsignedCast = (Ptr<byte>)highUnsigned;
            roundtripSigned = (nint)fromSignedFactory;
            roundtripUnsigned = (nuint)fromUnsignedFactory;
        }

        // Assert
        Assert.Equal(fromSignedFactory, fromUnsignedFactory);
        Assert.Equal(fromSignedFactory, fromSignedCast);
        Assert.Equal(fromSignedFactory, fromUnsignedCast);
        Assert.Equal(highSigned, roundtripSigned);
        Assert.Equal(highUnsigned, roundtripUnsigned);
    }

    [Fact]
    public void FromPointer_UntypedVoidAndAddressesInCheckedContext_PreserveHighBitAddress()
    {
        // Arrange
        var highUnsigned = ((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0xABCDu;
        var highSigned = unchecked((nint)highUnsigned);
        var rawVoid = (void*)highUnsigned;

        // Act
        var fromConstructor = new Ptr(rawVoid);
        var fromVoidFactory = Ptr.FromPointer(rawVoid);
        Ptr fromSignedFactory;
        Ptr fromUnsignedFactory;
        Ptr fromSignedCast;
        Ptr fromUnsignedCast;
        nint roundtripSigned;
        nuint roundtripUnsigned;

        checked
        {
            fromSignedFactory = Ptr.FromPointer(highSigned);
            fromUnsignedFactory = Ptr.FromPointer(highUnsigned);
            fromSignedCast = (Ptr)highSigned;
            fromUnsignedCast = (Ptr)highUnsigned;
            roundtripSigned = (nint)fromSignedFactory;
            roundtripUnsigned = (nuint)fromUnsignedFactory;
        }

        // Assert
        Assert.False(fromConstructor.IsNull);
        Assert.True(fromConstructor.Value == rawVoid);
        Assert.Equal(fromConstructor, fromVoidFactory);
        Assert.Equal(fromConstructor, fromSignedFactory);
        Assert.Equal(fromConstructor, fromUnsignedFactory);
        Assert.Equal(fromConstructor, fromSignedCast);
        Assert.Equal(fromConstructor, fromUnsignedCast);
        Assert.Equal(highSigned, roundtripSigned);
        Assert.Equal(highUnsigned, roundtripUnsigned);
    }

    [Fact]
    public void FromPinnedArray_NonNullArray_PointsToFirstElementAndMutatesInPlace()
    {
        // Arrange
        int[] managedArray = [10, 20, 30, 40];
        using var pinnedHandle = new PinnedGCHandle<int[]>(managedArray);

        // Act
        var inferredPointer = Ptr.FromPinnedArray(pinnedHandle);
        var explicitPointer = Ptr<int>.FromPinnedArray(pinnedHandle);
        inferredPointer[2] = 777;

        // Assert
        Assert.Equal(explicitPointer, inferredPointer);
        Assert.Equal(777, managedArray[2]);
    }

    [Fact]
    public void FromPinnedArray_NullArrayHandle_ReturnsNullPtr()
    {
        // Arrange
        using var pinnedNullHandle = new PinnedGCHandle<int[]>(null!);

        // Act
        var inferredPointer = Ptr.FromPinnedArray(pinnedNullHandle);
        var explicitPointer = Ptr<int>.FromPinnedArray(pinnedNullHandle);

        // Assert
        Assert.True(inferredPointer.IsNull);
        Assert.True(explicitPointer.IsNull);
    }

    [Fact]
    public void FromPinnedObjectData_BoxedStructAndSequentialClass_MutatesPayloadInPlace()
    {
        // Arrange
        object boxedVector = new Vec3 { X = 1.5f, Y = 2.5f, Z = 3.5f };
        var payload = new BlittablePayload { Id = 7, Weight = 12.25f };
        using var pinnedBoxHandle = new PinnedGCHandle<object>(boxedVector);
        using var pinnedClassHandle = new PinnedGCHandle<BlittablePayload>(payload);
        using var pinnedNullHandle = new PinnedGCHandle<object>(null!);

        // Act
        var typedBoxPointer = Ptr<Vec3>.FromPinnedObjectData(pinnedBoxHandle);
        var untypedBoxPointer = Ptr.FromPinnedObjectData(pinnedBoxHandle);
        var untypedClassPointer = Ptr.FromPinnedObjectData(pinnedClassHandle);
        var nullTypedPointer = Ptr<Vec3>.FromPinnedObjectData(pinnedNullHandle);
        var nullUntypedPointer = Ptr.FromPinnedObjectData(pinnedNullHandle);

        typedBoxPointer.AsRef().Y = 99.5f;
        untypedClassPointer.AddByteOffset(sizeof(int)).AsRef<float>() = 64.5f;

        // Assert
        Assert.Equal(99.5f, ((Vec3)boxedVector).Y);
        Assert.Equal(99.5f, untypedBoxPointer.AsRef<Vec3>().Y);
        Assert.Equal(7, untypedClassPointer.AsRef<int>());
        Assert.Equal(64.5f, payload.Weight);
        Assert.True(nullTypedPointer.IsNull);
        Assert.True(nullUntypedPointer.IsNull);
    }

    [Fact]
    public void FromGCHandle_StrongHandle_RoundtripsHandleAndRetrievesTarget()
    {
        // Arrange
        var state = new CallbackState { Counter = 42 };
        using var strongHandle = new GCHandle<CallbackState>(state);

        // Act
        var opaquePointer = Ptr.FromGCHandle(strongHandle);
        var recoveredHandle = opaquePointer.ToGCHandle<CallbackState>();
        var recoveredTarget = opaquePointer.GetGCHandleTarget<CallbackState>();

        // Assert
        Assert.False(opaquePointer.IsNull);
        Assert.Equal(strongHandle, recoveredHandle);
        Assert.Same(state, recoveredTarget);
    }

    [Fact]
    public void FromGCHandle_LiveWeakHandle_RoundtripsHandleAndRetrievesLiveTarget()
    {
        // Arrange
        var state = new CallbackState { Counter = 42 };
        using var weakHandle = new WeakGCHandle<CallbackState>(state);

        // Act
        var opaquePointer = Ptr.FromGCHandle(weakHandle);
        var recoveredHandle = opaquePointer.ToWeakGCHandle<CallbackState>();
        var isAlive = opaquePointer.TryGetWeakGCHandleTarget<CallbackState>(out var recoveredTarget);

        // Assert
        Assert.Equal(weakHandle, recoveredHandle);
        Assert.True(isAlive);
        Assert.Same(state, recoveredTarget);
        GC.KeepAlive(state);
    }

    [Fact]
    public void TryGetWeakGCHandleTarget_CollectedObject_ReturnsFalseAndNullTarget()
    {
        // Arrange
        using var weakHandle = CreateCollectibleWeakHandle(out var opaquePointer);
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Act
        var isAlive = opaquePointer.TryGetWeakGCHandleTarget<CallbackState>(out var collectedTarget);

        // Assert
        Assert.False(isAlive);
        Assert.Null(collectedTarget);
    }

    [Fact]
    public void AsRefAndIndexers_TypedPtr_ReadAndMutateElementsAcrossIntNintAndNuintOffsets()
    {
        // Arrange
        Span<Vec3> vectors = stackalloc Vec3[4];
        vectors[0] = new Vec3 { X = 1f, Y = 2f, Z = 3f };
        vectors[1] = new Vec3 { X = 4f, Y = 5f, Z = 6f };
        vectors[2] = new Vec3 { X = 7f, Y = 8f, Z = 9f };
        vectors[3] = new Vec3 { X = 10f, Y = 11f, Z = 12f };

        fixed (Vec3* rawBase = vectors)
        {
            var pointer = Ptr.FromPointer(rawBase);

            // Act
            pointer.AsRef().X = 99f;
            pointer[(nuint)1].X = 42f;
            pointer[2].Y = 50f;
            pointer[(nint)3].Z = 77f;

            // Assert
            Assert.Equal(99f, vectors[0].X);
            Assert.Equal(42f, vectors[1].X);
            Assert.Equal(50f, vectors[2].Y);
            Assert.Equal(77f, vectors[3].Z);
        }
    }

    [Fact]
    public void AsRef_UntypedPtr_ReadsAndMutatesReinterpretedElement()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* rawBase = items)
        {
            Ptr untypedPointer = rawBase;

            // Act
            var original = untypedPointer.AsRef<int>();
            untypedPointer.AsRef<int>() = 111;

            // Assert
            Assert.Equal(10, original);
            Assert.Equal(111, items[0]);
        }
    }

    [Fact]
    public void CastAndByteOffsets_TypedPtr_ReinterpretFieldAndShiftByRawBytes()
    {
        // Arrange
        Span<Vec3> vectors = stackalloc Vec3[4];
        vectors[1] = new Vec3 { X = 4f, Y = 5f, Z = 6f };
        vectors[3] = new Vec3 { X = 10f, Y = 11f, Z = 77f };

        fixed (Vec3* rawBase = vectors)
        {
            var basePointer = Ptr.FromPointer(rawBase);

            // Act
            var yFloatPointer = (basePointer + 1).Cast<float>() + 1;
            var shiftedToThird = basePointer.AddByteOffset(sizeof(Vec3) * 3);
            var shiftedBack = shiftedToThird.SubtractByteOffset(sizeof(Vec3) * 3);

            // Assert
            Assert.Equal(5f, yFloatPointer.AsRef());
            Assert.Equal(77f, shiftedToThird.AsRef().Z);
            Assert.Equal(basePointer, shiftedBack);
        }
    }

    [Fact]
    public void CastByteOffsetsAndAsReadOnly_UntypedPtr_ShiftAndReinterpretAddress()
    {
        // Arrange
        Span<int> items = [10, 20, 30];

        fixed (int* rawBase = items)
        {
            Ptr basePointer = rawBase;

            // Act
            var secondPointer = basePointer.AddByteOffset(sizeof(int));
            var backToFirst = secondPointer.SubtractByteOffset(sizeof(int));
            var readOnlySecond = secondPointer.AsReadOnly();
            var castTypedSecond = secondPointer.Cast<int>();

            // Assert
            Assert.Equal(20, castTypedSecond.AsRef());
            Assert.Equal(10, backToFirst.Cast<int>().AsRef());
            Assert.Equal(20, readOnlySecond.AsRef<int>());
        }
    }

    [Fact]
    public void AsSpanAndAsReadOnlySpan_TypedPtr_ProjectContiguousAndEmptySpans()
    {
        // Arrange
        Span<int> items = [10, 20, 30];

        fixed (int* rawBase = items)
        {
            var pointer = Ptr.FromPointer(rawBase);

            // Act
            var mutableSpan = pointer.AsSpan(3);
            mutableSpan[1] = 200;
            var readOnlySpan = pointer.AsReadOnlySpan(3);
            var emptyMutableSpan = Ptr<int>.Null.AsSpan(0);
            var emptyReadOnlySpan = Ptr<int>.Null.AsReadOnlySpan(0);

            // Assert
            Assert.Equal(200, items[1]);
            Assert.True(readOnlySpan.SequenceEqual([10, 200, 30]));
            Assert.True(emptyMutableSpan.IsEmpty);
            Assert.True(emptyReadOnlySpan.IsEmpty);
        }
    }

    [Fact]
    public void AsPtrSpanAndAsReadOnlyPtrSpan_TypedPtr_ProjectIntAndNuintLengths()
    {
        // Arrange
        Span<int> items = [10, 20, 30, 40];

        fixed (int* rawBase = items)
        {
            var pointer = Ptr.FromPointer(rawBase);

            // Act
            var ptrSpanInt = pointer.AsPtrSpan(2);
            var ptrSpanNuint = pointer.AsPtrSpan((nuint)2);
            var roPtrSpanInt = pointer.AsReadOnlyPtrSpan(3);
            var roPtrSpanNuint = pointer.AsReadOnlyPtrSpan((nuint)3);

            // Assert
            Assert.Equal([10, 20], ptrSpanInt.ToArray());
            Assert.Equal([10, 20], ptrSpanNuint.ToArray());
            Assert.Equal([10, 20, 30], roPtrSpanInt.ToArray());
            Assert.Equal([10, 20, 30], roPtrSpanNuint.ToArray());
        }
    }

    [Fact]
    public void AsNullTerminatedSpan_NullTypedPointers_ReturnsEmptySpan()
    {
        // Arrange
        var nullBytePtr = Ptr<byte>.Null;
        var nullCStringPtr = Ptr<ReadOnlyUtf8CString>.Null;

        // Act
        var byteSpan = nullBytePtr.AsNullTerminatedSpan();
        var cStringSpan = nullCStringPtr.AsNullTerminatedSpan();

        // Assert
        Assert.True(byteSpan.IsEmpty);
        Assert.True(cStringSpan.IsEmpty);
    }

    [Fact]
    public void AsNullTerminatedSpan_ByteAndCharPointers_StopsAtFirstNullElement()
    {
        // Arrange
        using var utf8Buffer = ScopedBuffer.FromSpan("vulkan\0tail"u8, stackalloc byte[16]);
        using var utf16Buffer = ScopedBuffer.FromSpan("direct3d\0tail", stackalloc char[16]);

        // Act
        var utf8Span = utf8Buffer.Pointer.AsNullTerminatedSpan();
        var utf16Span = utf16Buffer.Pointer.AsNullTerminatedSpan();

        // Assert
        Assert.True(utf8Span.SequenceEqual("vulkan"u8));
        Assert.True(utf16Span.SequenceEqual("direct3d"));
    }

    [Fact]
    public void AsNullTerminatedSpan_UInt32AndUInt64Pointers_StopsAtFirstZeroElement()
    {
        // Arrange
        Span<uint> words32 = [0x10u, 0x20u, 0x30u, 0u, 0x99u];
        Span<ulong> words64 = [100UL, 200UL, 0UL, 999UL];

        fixed (uint* rawWords32 = words32)
        fixed (ulong* rawWords64 = words64)
        {
            var ptr32 = Ptr.FromPointer(rawWords32);
            var ptr64 = Ptr.FromPointer(rawWords64);

            // Act
            var span32 = ptr32.AsNullTerminatedSpan();
            var span64 = ptr64.AsNullTerminatedSpan();

            // Assert
            Assert.Equal([0x10u, 0x20u, 0x30u], span32.ToArray());
            Assert.Equal([100UL, 200UL], span64.ToArray());
        }
    }

    [Fact]
    public void AsNullTerminatedSpan_StructPointers_StopsAtZeroInitializedSixteenAndTwentyFourByteSentinels()
    {
        // Arrange
        Span<Pair16> pairs16 =
        [
            new Pair16 { First = 1, Second = 0 },
            new Pair16 { First = 0, Second = 2 },
            default,
            new Pair16 { First = 3, Second = 4 }
        ];
        Span<Entry24> entries24 =
        [
            new Entry24 { A = 1, B = 2 },
            new Entry24 { C = 5 },
            default,
            new Entry24 { A = 9 }
        ];

        fixed (Pair16* rawPairs = pairs16)
        fixed (Entry24* rawEntries = entries24)
        {
            var pairPtr = Ptr.FromPointer(rawPairs);
            var entryPtr = Ptr.FromPointer(rawEntries);

            // Act
            var pairSpan = pairPtr.AsNullTerminatedSpan();
            var entrySpan = entryPtr.AsNullTerminatedSpan();

            // Assert
            Assert.Equal(2, pairSpan.Length);
            Assert.Equal(2, entrySpan.Length);
        }
    }

    [Fact]
    public void ElementArithmetic_TypedPtr_SupportsIncrementDecrementOffsetsAndPtrDiff()
    {
        // Arrange
        Span<Vec3> storage = stackalloc Vec3[4];

        fixed (Vec3* rawBase = storage)
        {
            var basePtr = Ptr.FromPointer(rawBase);
            ReadOnlyPtr<Vec3> readOnlyBase = basePtr;
            var cursor = basePtr;

            // Act
            cursor++;
            var afterIncrement = cursor;
            cursor--;
            var afterDecrement = cursor;

            var plusIntRight = basePtr + 2;
            var plusIntLeft = 2 + basePtr;
            var plusNintRight = basePtr + (nint)2;
            var plusNintLeft = (nint)2 + basePtr;
            var plusNuintRight = basePtr + (nuint)2;
            var plusNuintLeft = (nuint)2 + basePtr;
            var minusInt = plusIntRight - 2;
            var minusNint = plusIntRight - (nint)2;
            var minusNuint = plusIntRight - (nuint)2;

            var diffPtrPtr = plusIntRight - basePtr;
            var negDiffPtrPtr = basePtr - plusIntRight;
            var diffPtrRo = plusIntRight - readOnlyBase;
            var diffPtrRaw = plusIntRight - rawBase;
            var diffRawPtr = rawBase - plusIntRight;

            // Assert
            Assert.Equal(basePtr + 1, afterIncrement);
            Assert.Equal(basePtr, afterDecrement);
            Assert.Equal(plusIntRight, plusIntLeft);
            Assert.Equal(plusIntRight, plusNintRight);
            Assert.Equal(plusIntRight, plusNintLeft);
            Assert.Equal(plusIntRight, plusNuintRight);
            Assert.Equal(plusIntRight, plusNuintLeft);
            Assert.Equal(basePtr, minusInt);
            Assert.Equal(basePtr, minusNint);
            Assert.Equal(basePtr, minusNuint);
            Assert.Equal((nint)2, diffPtrPtr);
            Assert.Equal((nint)(-2), negDiffPtrPtr);
            Assert.Equal((nint)2, diffPtrRo);
            Assert.Equal((nint)2, diffPtrRaw);
            Assert.Equal((nint)(-2), diffRawPtr);
        }
    }

    [Fact]
    public void ImplicitAndExplicitConversions_TypedAndUntypedPtr_WidenAndUnwrapAddresses()
    {
        // Arrange
        Span<int> items = [42];

        fixed (int* rawInt = items)
        {
            void* rawVoid = rawInt;

            // Act
            Ptr<int> typedFromRaw = rawInt;
            int* unwrappedRaw = typedFromRaw;
            Ptr untypedFromTyped = typedFromRaw;
            ReadOnlyPtr untypedRoFromTyped = typedFromRaw;
            ReadOnlyPtr<int> typedRoFromTyped = typedFromRaw;
            var typedReadOnlyViaMethod = typedFromRaw.AsReadOnly();
            var explicitTypedFromUntyped = (Ptr<int>)untypedFromTyped;

            Ptr untypedFromVoid = rawVoid;
            void* unwrappedVoid = untypedFromVoid;
            ReadOnlyPtr untypedRoFromUntyped = untypedFromVoid;

            // Assert
            Assert.True(unwrappedRaw == rawInt);
            Assert.True(unwrappedVoid == rawVoid);
            Assert.Equal(untypedFromVoid, untypedFromTyped);
            Assert.Equal(untypedRoFromUntyped, untypedRoFromTyped);
            Assert.Equal(typedReadOnlyViaMethod, typedRoFromTyped);
            Assert.Equal(typedFromRaw, explicitTypedFromUntyped);
        }
    }

    [Fact]
    public void LogicalAndTrueFalseOperators_TypedAndUntypedPtr_EvaluateNullability()
    {
        // Arrange
        var nonNullTyped = Ptr<int>.FromPointer(0x1000);
        var nullTyped = Ptr<int>.Null;
        var nonNullUntyped = Ptr.FromPointer(0x1000);
        var nullUntyped = Ptr.Null;

        // Act
        var notNonNullTyped = !nonNullTyped;
        var notNullTyped = !nullTyped;
        var notNonNullUntyped = !nonNullUntyped;
        var notNullUntyped = !nullUntyped;
        var typedBranch = nonNullTyped ? 1 : 0;
        var typedNullBranch = nullTyped ? 1 : 0;
        var untypedBranch = nonNullUntyped ? 1 : 0;
        var untypedNullBranch = nullUntyped ? 1 : 0;

        InvokeTrueAndFalseOperators(nonNullTyped, nullTyped, out var typedTrueNonNull, out var typedTrueNull, out var typedFalseNonNull, out var typedFalseNull);
        InvokeTrueAndFalseOperators(nonNullUntyped, nullUntyped, out var untypedTrueNonNull, out var untypedTrueNull, out var untypedFalseNonNull, out var untypedFalseNull);

        // Assert
        Assert.False(notNonNullTyped);
        Assert.True(notNullTyped);
        Assert.False(notNonNullUntyped);
        Assert.True(notNullUntyped);
        Assert.Equal(1, typedBranch);
        Assert.Equal(0, typedNullBranch);
        Assert.Equal(1, untypedBranch);
        Assert.Equal(0, untypedNullBranch);
        Assert.True(typedTrueNonNull);
        Assert.False(typedTrueNull);
        Assert.False(typedFalseNonNull);
        Assert.True(typedFalseNull);
        Assert.True(untypedTrueNonNull);
        Assert.False(untypedTrueNull);
        Assert.False(untypedFalseNonNull);
        Assert.True(untypedFalseNull);
    }

    [Fact]
    public void EqualsAndGetHashCode_TypedPtr_MatchAcrossPtrReadOnlyPtrObjectAndDictionary()
    {
        // Arrange
        var p0 = Ptr<int>.FromPointer(0x1000);
        var p0Copy = Ptr<int>.FromPointer((nuint)0x1000);
        var p1 = Ptr<int>.FromPointer(0x1004);
        var ro0 = p0.AsReadOnly();
        var ro1 = p1.AsReadOnly();
        var lookup = new Dictionary<Ptr<int>, int> { [p0] = 123 };

        // Act
        var eqCopy = p0.Equals(p0Copy);
        var eqOther = p0.Equals(p1);
        var eqRoSame = p0.Equals(ro0);
        var eqRoOther = p0.Equals(ro1);
        var eqObjCopy = p0.Equals((object)p0Copy);
        var eqObjOther = p0.Equals((object)p1);
        var eqObjRoSame = p0.Equals((object)ro0);
        var eqObjRoOther = p0.Equals((object)ro1);
        var eqNull = p0.Equals((object?)null);
        var eqInvalid = p0.Equals((object)"invalid");
        var foundValue = lookup[p0Copy];

        // Assert
        Assert.True(eqCopy);
        Assert.False(eqOther);
        Assert.True(eqRoSame);
        Assert.False(eqRoOther);
        Assert.True(eqObjCopy);
        Assert.False(eqObjOther);
        Assert.True(eqObjRoSame);
        Assert.False(eqObjRoOther);
        Assert.False(eqNull);
        Assert.False(eqInvalid);
        Assert.Equal(ro0.GetHashCode(), p0.GetHashCode());
        Assert.Equal(123, foundValue);
    }

    [Fact]
    public void EqualityOperators_TypedPtr_CompareWithPtrReadOnlyPtrAndRawPointer()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* raw0 = items)
        {
            var raw1 = raw0 + 1;
            var p0 = Ptr<int>.FromPointer(raw0);
            var p0Copy = Ptr<int>.FromPointer((void*)raw0);
            var p1 = Ptr<int>.FromPointer(raw1);
            var ro0 = p0.AsReadOnly();
            var ro1 = p1.AsReadOnly();

            // Act
            var eqPtr = (p0 == p0Copy) && !(p0 == p1) && (p0 != p1) && !(p0 != p0Copy);
            var eqRo = (p0 == ro0) && !(p0 == ro1) && (p0 != ro1) && !(p0 != ro0);
            var eqRawRight = (p0 == raw0) && !(p0 == raw1) && (p0 != raw1) && !(p0 != raw0);
            var eqRawLeft = (raw0 == p0) && !(raw0 == p1) && (raw0 != p1) && !(raw0 != p0);

            // Assert
            Assert.True(eqPtr);
            Assert.True(eqRo);
            Assert.True(eqRawRight);
            Assert.True(eqRawLeft);
        }
    }

    [Fact]
    public void EqualsAndGetHashCode_UntypedPtr_MatchAcrossPtrReadOnlyPtrAndObject()
    {
        // Arrange
        var ptr0 = Ptr.FromPointer(0x1000);
        var ptr0Copy = Ptr.FromPointer((nuint)0x1000);
        var ptr1 = Ptr.FromPointer(0x1004);
        var ro0 = ptr0.AsReadOnly();
        var ro1 = ptr1.AsReadOnly();

        // Act
        var eqCopy = ptr0.Equals(ptr0Copy);
        var eqOther = ptr0.Equals(ptr1);
        var eqRoSame = ptr0.Equals(ro0);
        var eqRoOther = ptr0.Equals(ro1);
        var eqObjCopy = ptr0.Equals((object)ptr0Copy);
        var eqObjOther = ptr0.Equals((object)ptr1);
        var eqObjRoSame = ptr0.Equals((object)ro0);
        var eqObjRoOther = ptr0.Equals((object)ro1);
        var eqNull = ptr0.Equals((object?)null);
        var eqInvalid = ptr0.Equals((object)"invalid");

        // Assert
        Assert.True(eqCopy);
        Assert.False(eqOther);
        Assert.True(eqRoSame);
        Assert.False(eqRoOther);
        Assert.True(eqObjCopy);
        Assert.False(eqObjOther);
        Assert.True(eqObjRoSame);
        Assert.False(eqObjRoOther);
        Assert.False(eqNull);
        Assert.False(eqInvalid);
        Assert.Equal(ro0.GetHashCode(), ptr0.GetHashCode());
    }

    [Fact]
    public void EqualityOperators_UntypedPtr_CompareWithPtrReadOnlyPtrAndVoidPointer()
    {
        // Arrange
        var rawVoid0 = (void*)0x1000;
        var rawVoid1 = (void*)0x1004;
        var ptr0 = Ptr.FromPointer(rawVoid0);
        var ptr0Copy = Ptr.FromPointer(rawVoid0);
        var ptr1 = Ptr.FromPointer(rawVoid1);
        var ro0 = ptr0.AsReadOnly();
        var ro1 = ptr1.AsReadOnly();

        // Act
        var eqPtr = (ptr0 == ptr0Copy) && !(ptr0 == ptr1) && (ptr0 != ptr1) && !(ptr0 != ptr0Copy);
        var eqRo = (ptr0 == ro0) && !(ptr0 == ro1) && (ptr0 != ro1) && !(ptr0 != ro0);
        var eqVoidRight = (ptr0 == rawVoid0) && !(ptr0 == rawVoid1) && (ptr0 != rawVoid1) && !(ptr0 != rawVoid0);
        var eqVoidLeft = (rawVoid0 == ptr0) && !(rawVoid0 == ptr1) && (rawVoid0 != ptr1) && !(rawVoid0 != ptr0);

        // Assert
        Assert.True(eqPtr);
        Assert.True(eqRo);
        Assert.True(eqVoidRight);
        Assert.True(eqVoidLeft);
    }

    [Fact]
    public void CompareTo_TypedPtr_OrdersUnsignedHighBitAddresses()
    {
        // Arrange
        var low = Ptr<byte>.FromPointer((nuint)0x0000_1000);
        var lowCopy = Ptr<byte>.FromPointer((nuint)0x0000_1000);
        var high = Ptr<byte>.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var roLow = low.AsReadOnly();
        var roHigh = high.AsReadOnly();
        Ptr<byte>[] unsorted = [high, Ptr<byte>.Null, low];

        // Act
        Array.Sort(unsorted);
        var cmpSame = low.CompareTo(lowCopy);
        var cmpLowHigh = low.CompareTo(high);
        var cmpHighLow = high.CompareTo(low);
        var cmpRoSame = low.CompareTo(roLow);
        var cmpLowRoHigh = low.CompareTo(roHigh);
        var cmpHighRoLow = high.CompareTo(roLow);
        var cmpObjNull = low.CompareTo((object?)null);
        var cmpObjSame = low.CompareTo((object)lowCopy);
        var cmpObjHigh = low.CompareTo((object)high);
        var cmpObjRoSame = low.CompareTo((object)roLow);
        var cmpObjRoHigh = low.CompareTo((object)roHigh);

        // Assert
        Assert.Equal([Ptr<byte>.Null, low, high], unsorted);
        Assert.Equal(0, cmpSame);
        Assert.True(cmpLowHigh < 0);
        Assert.True(cmpHighLow > 0);
        Assert.Equal(0, cmpRoSame);
        Assert.True(cmpLowRoHigh < 0);
        Assert.True(cmpHighRoLow > 0);
        Assert.Equal(1, cmpObjNull);
        Assert.Equal(0, cmpObjSame);
        Assert.True(cmpObjHigh < 0);
        Assert.Equal(0, cmpObjRoSame);
        Assert.True(cmpObjRoHigh < 0);
    }

    [Fact]
    public void RelationalOperators_TypedPtr_CompareWithPtrReadOnlyPtrAndRawPointer()
    {
        // Arrange
        var rawLow = (byte*)0x0000_1000;
        var rawHigh = (byte*)(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var low = Ptr<byte>.FromPointer(rawLow);
        var lowCopy = Ptr<byte>.FromPointer(rawLow);
        var high = Ptr<byte>.FromPointer(rawHigh);
        var roLow = low.AsReadOnly();
        var roHigh = high.AsReadOnly();

        // Act
        var ptrOrder = (low < high) && !(high < low) && (high > low) && !(low > high) &&
                       (low <= lowCopy) && (low <= high) && !(high <= low) &&
                       (low >= lowCopy) && (high >= low) && !(low >= high);
        var roOrder = (low < roHigh) && !(high < roLow) && (high > roLow) && !(low > roHigh) &&
                      (low <= roLow) && (low <= roHigh) && !(high <= roLow) &&
                      (low >= roLow) && (high >= roLow) && !(low >= roHigh);
        var rawRightOrder = (low < rawHigh) && !(high < rawLow) && (high > rawLow) && !(low > rawHigh) &&
                            (low <= rawLow) && (low <= rawHigh) && !(high <= rawLow) &&
                            (low >= rawLow) && (high >= rawLow) && !(low >= rawHigh);
        var rawLeftOrder = (rawLow < high) && !(rawHigh < low) && (rawHigh > low) && !(rawLow > high) &&
                           (rawLow <= low) && (rawLow <= high) && !(rawHigh <= low) &&
                           (rawLow >= low) && (rawHigh >= low) && !(rawLow >= high);
        var genericOrder = IsStrictlyOrderedViaOperators(low, high);

        // Assert
        Assert.True(ptrOrder);
        Assert.True(roOrder);
        Assert.True(rawRightOrder);
        Assert.True(rawLeftOrder);
        Assert.True(genericOrder);
    }

    [Fact]
    public void CompareTo_TypedPtrWithInvalidObject_ThrowsArgumentException()
    {
        // Arrange
        var pointer = Ptr<int>.FromPointer(0x1000);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = pointer.CompareTo("invalid"));
    }

    [Fact]
    public void CompareTo_UntypedPtr_OrdersUnsignedHighBitAddresses()
    {
        // Arrange
        var low = Ptr.FromPointer((nuint)0x0000_1000);
        var lowCopy = Ptr.FromPointer((nuint)0x0000_1000);
        var high = Ptr.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var roLow = low.AsReadOnly();
        var roHigh = high.AsReadOnly();

        // Act
        var cmpSame = low.CompareTo(lowCopy);
        var cmpLowHigh = low.CompareTo(high);
        var cmpHighLow = high.CompareTo(low);
        var cmpRoSame = low.CompareTo(roLow);
        var cmpLowRoHigh = low.CompareTo(roHigh);
        var cmpHighRoLow = high.CompareTo(roLow);
        var cmpObjNull = low.CompareTo((object?)null);
        var cmpObjSame = low.CompareTo((object)lowCopy);
        var cmpObjLowHigh = low.CompareTo((object)high);
        var cmpObjHighLow = high.CompareTo((object)low);
        var cmpObjRoSame = low.CompareTo((object)roLow);
        var cmpObjRoHigh = low.CompareTo((object)roHigh);

        // Assert
        Assert.Equal(0, cmpSame);
        Assert.True(cmpLowHigh < 0);
        Assert.True(cmpHighLow > 0);
        Assert.Equal(0, cmpRoSame);
        Assert.True(cmpLowRoHigh < 0);
        Assert.True(cmpHighRoLow > 0);
        Assert.Equal(1, cmpObjNull);
        Assert.Equal(0, cmpObjSame);
        Assert.True(cmpObjLowHigh < 0);
        Assert.True(cmpObjHighLow > 0);
        Assert.Equal(0, cmpObjRoSame);
        Assert.True(cmpObjRoHigh < 0);
    }

    [Fact]
    public void RelationalOperators_UntypedPtr_CompareWithPtrReadOnlyPtrAndVoidPointer()
    {
        // Arrange
        var rawLow = (void*)0x0000_1000;
        var rawHigh = (void*)(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var low = Ptr.FromPointer(rawLow);
        var lowCopy = Ptr.FromPointer(rawLow);
        var high = Ptr.FromPointer(rawHigh);
        var roLow = low.AsReadOnly();
        var roHigh = high.AsReadOnly();

        // Act
        var ptrOrder = (low < high) && !(high < low) && (high > low) && !(low > high) &&
                       (low <= lowCopy) && (low <= high) && !(high <= low) &&
                       (low >= lowCopy) && (high >= low) && !(low >= high);
        var roOrder = (low < roHigh) && !(high < roLow) && (high > roLow) && !(low > roHigh) &&
                      (low <= roLow) && (low <= roHigh) && !(high <= roLow) &&
                      (low >= roLow) && (high >= roLow) && !(low >= roHigh);
        var voidRightOrder = (low < rawHigh) && !(high < rawLow) && (high > rawLow) && !(low > rawHigh) &&
                             (low <= rawLow) && (low <= rawHigh) && !(high <= rawLow) &&
                             (low >= rawLow) && (high >= rawLow) && !(low >= rawHigh);
        var voidLeftOrder = (rawLow < high) && !(rawHigh < low) && (rawHigh > low) && !(rawLow > high) &&
                            (rawLow <= low) && (rawLow <= high) && !(rawHigh <= low) &&
                            (rawLow >= low) && (rawHigh >= low) && !(rawLow >= high);
        var genericOrder = IsStrictlyOrderedViaOperators(low, high);

        // Assert
        Assert.True(ptrOrder);
        Assert.True(roOrder);
        Assert.True(voidRightOrder);
        Assert.True(voidLeftOrder);
        Assert.True(genericOrder);
    }

    [Fact]
    public void CompareTo_UntypedPtrWithInvalidObject_ThrowsArgumentException()
    {
        // Arrange
        var pointer = Ptr.FromPointer(0x1000);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = pointer.CompareTo(123));
    }

    [Fact]
    public void ToString_TypedAndUntypedPtr_FormatsDefaultHexAndCustomSpecifiers()
    {
        // Arrange
        var typedSample = Ptr<int>.FromPointer(0x1A2B3C);
        var untypedSample = Ptr.FromPointer(0x1A2B3C);

        // Act
        var typedNullText = Ptr<int>.Null.ToString();
        var untypedNullText = Ptr.Null.ToString();
        var typedDefaultText = typedSample.ToString();
        var untypedDefaultText = untypedSample.ToString();
        var typedEmptyFormatText = typedSample.ToString("", CultureInfo.InvariantCulture);
        var typedCustomText = typedSample.ToString("x8", CultureInfo.InvariantCulture);
        var untypedCustomText = untypedSample.ToString("x8", CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal("0x0", typedNullText);
        Assert.Equal("0x0", untypedNullText);
        Assert.Equal("0x1A2B3C", typedDefaultText);
        Assert.Equal("0x1A2B3C", untypedDefaultText);
        Assert.Equal("0x1A2B3C", typedEmptyFormatText);
        Assert.Equal("001a2b3c", typedCustomText);
        Assert.Equal("001a2b3c", untypedCustomText);
    }

    [Fact]
    public void TryFormat_TypedPtrCharAndUtf8Spans_HandlesDefaultCustomAndShortBuffers()
    {
        // Arrange
        var pointer = Ptr<int>.FromPointer((nuint)0xBEEF);
        Span<char> charDest = stackalloc char[16];
        Span<byte> utf8Dest = stackalloc byte[16];

        // Act
        var charDefaultOk = pointer.TryFormat(charDest, out var charDefaultLen);
        var charDefaultText = new string(charDest[..charDefaultLen]);
        var charCustomOk = pointer.TryFormat(charDest, out var charCustomLen, "X6", CultureInfo.InvariantCulture);
        var charCustomText = new string(charDest[..charCustomLen]);
        var charNullExactOk = Ptr<int>.Null.TryFormat(charDest[..3], out var charNullLen);
        var charTooTinyOk = pointer.TryFormat(charDest[..2], out var charTinyLen);
        var charTooShortHexOk = pointer.TryFormat(charDest[..5], out var charShortHexLen);
        var charShortCustomOk = pointer.TryFormat(charDest[..3], out var charShortCustomLen, "X6", CultureInfo.InvariantCulture);

        var utf8DefaultOk = pointer.TryFormat(utf8Dest, out var utf8DefaultLen);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Dest[..utf8DefaultLen]);
        var utf8CustomOk = pointer.TryFormat(utf8Dest, out var utf8CustomLen, "X", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Dest[..utf8CustomLen]);
        var utf8TooTinyOk = pointer.TryFormat(utf8Dest[..2], out var utf8TinyLen);
        var utf8TooShortHexOk = pointer.TryFormat(utf8Dest[..5], out var utf8ShortHexLen);
        var utf8ShortCustomOk = pointer.TryFormat(utf8Dest[..3], out var utf8ShortCustomLen, "X6", CultureInfo.InvariantCulture);

        // Assert
        Assert.True(charDefaultOk);
        Assert.Equal("0xBEEF", charDefaultText);
        Assert.True(charCustomOk);
        Assert.Equal("00BEEF", charCustomText);
        Assert.True(charNullExactOk);
        Assert.Equal(3, charNullLen);
        Assert.False(charTooTinyOk);
        Assert.Equal(0, charTinyLen);
        Assert.False(charTooShortHexOk);
        Assert.Equal(0, charShortHexLen);
        Assert.False(charShortCustomOk);
        Assert.Equal(0, charShortCustomLen);

        Assert.True(utf8DefaultOk);
        Assert.Equal("0xBEEF", utf8DefaultText);
        Assert.True(utf8CustomOk);
        Assert.Equal("BEEF", utf8CustomText);
        Assert.False(utf8TooTinyOk);
        Assert.Equal(0, utf8TinyLen);
        Assert.False(utf8TooShortHexOk);
        Assert.Equal(0, utf8ShortHexLen);
        Assert.False(utf8ShortCustomOk);
        Assert.Equal(0, utf8ShortCustomLen);
    }

    [Fact]
    public void TryFormat_UntypedPtrCharAndUtf8Spans_HandlesDefaultCustomAndShortBuffers()
    {
        // Arrange
        var pointer = Ptr.FromPointer((nuint)0x1A2B);
        Span<char> charDest = stackalloc char[16];
        Span<byte> utf8Dest = stackalloc byte[16];

        // Act
        var charDefaultOk = pointer.TryFormat(charDest, out var charDefaultLen);
        var charDefaultText = new string(charDest[..charDefaultLen]);
        var charCustomOk = pointer.TryFormat(charDest, out var charCustomLen, "X", CultureInfo.InvariantCulture);
        var charCustomText = new string(charDest[..charCustomLen]);
        var charNullExactOk = Ptr.Null.TryFormat(charDest[..3], out var charNullLen);
        var charTooTinyOk = pointer.TryFormat(charDest[..2], out var charTinyLen);
        var charTooShortHexOk = pointer.TryFormat(charDest[..5], out var charShortHexLen);
        var charShortCustomOk = pointer.TryFormat(charDest[..3], out var charShortCustomLen, "X8", CultureInfo.InvariantCulture);

        var utf8DefaultOk = pointer.TryFormat(utf8Dest, out var utf8DefaultLen);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Dest[..utf8DefaultLen]);
        var utf8CustomOk = pointer.TryFormat(utf8Dest, out var utf8CustomLen, "X", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Dest[..utf8CustomLen]);
        var utf8TooTinyOk = pointer.TryFormat(utf8Dest[..2], out var utf8TinyLen);
        var utf8TooShortHexOk = pointer.TryFormat(utf8Dest[..5], out var utf8ShortHexLen);
        var utf8ShortCustomOk = pointer.TryFormat(utf8Dest[..3], out var utf8ShortCustomLen, "X8", CultureInfo.InvariantCulture);

        // Assert
        Assert.True(charDefaultOk);
        Assert.Equal("0x1A2B", charDefaultText);
        Assert.True(charCustomOk);
        Assert.Equal("1A2B", charCustomText);
        Assert.True(charNullExactOk);
        Assert.Equal(3, charNullLen);
        Assert.False(charTooTinyOk);
        Assert.Equal(0, charTinyLen);
        Assert.False(charTooShortHexOk);
        Assert.Equal(0, charShortHexLen);
        Assert.False(charShortCustomOk);
        Assert.Equal(0, charShortCustomLen);

        Assert.True(utf8DefaultOk);
        Assert.Equal("0x1A2B", utf8DefaultText);
        Assert.True(utf8CustomOk);
        Assert.Equal("1A2B", utf8CustomText);
        Assert.False(utf8TooTinyOk);
        Assert.Equal(0, utf8TinyLen);
        Assert.False(utf8TooShortHexOk);
        Assert.Equal(0, utf8ShortHexLen);
        Assert.False(utf8ShortCustomOk);
        Assert.Equal(0, utf8ShortCustomLen);
    }

    [Fact]
    public void TryFormat_TypedAndUntypedPtr_AllocatesZeroManagedBytes()
    {
        // Arrange
        var typedSample = Ptr<int>.FromPointer(0x1A2B3C);
        var untypedSample = Ptr.FromPointer(0x1A2B3C);
        _ = RunZeroAllocationFormatting(typedSample, untypedSample);

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var succeeded = RunZeroAllocationFormatting(typedSample, untypedSample);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Assert
        Assert.True(succeeded);
        Assert.Equal(0L, allocatedBytes);
    }

    [Fact]
    public void LibraryImport_UcrtMemCpy_CopiesElementsThroughTypedPointers()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        Span<int> source = [11, 22, 33, 44];
        Span<int> destination = stackalloc int[4];

        fixed (int* rawSource = source)
        fixed (int* rawDestination = destination)
        {
            // Act
            var returnedPointer = UcrtMemCpy(rawDestination, rawSource, (nuint)(source.Length * sizeof(int)));

            // Assert
            Assert.True(returnedPointer == rawDestination);
            Assert.True(destination.SequenceEqual(source));
        }
    }

    [Fact]
    public void LibraryImport_UcrtStrTolAndWcsTol_MutateSpanOfTypedPointersInPlace()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
            return;

        using var nativeUtf8 = NativeUtf8CString.FromString("4567_tail");
        using var nativeUtf16 = NativeUtf16CString.FromString("8910_wide");
        Span<Ptr<byte>> utf8End = stackalloc Ptr<byte>[1];
        Span<Ptr<char>> utf16End = stackalloc Ptr<char>[1];

        // Act
        var parsedUtf8 = UcrtStrTol(nativeUtf8.Pointer, utf8End, 10);
        var parsedUtf16 = UcrtWcsTol(nativeUtf16.Pointer, utf16End, 10);

        // Assert
        Assert.Equal(4567, parsedUtf8);
        Assert.False(utf8End[0].IsNull);
        Assert.Equal("_tail", utf8End[0].AsReadOnlyUtf8CString().ToString());
        Assert.Equal(8910, parsedUtf16);
        Assert.False(utf16End[0].IsNull);
        Assert.Equal("_wide", utf16End[0].AsReadOnlyUtf16CString().ToString());
    }

    private struct Entry24
    {
        public long A;
        public long B;
        public long C;
    }

    private struct Pair16
    {
        public long First;
        public long Second;
    }

    private struct Vec3
    {
        public float X;
        public float Y;
        public float Z;
    }

    [StructLayout(LayoutKind.Sequential)]
    private sealed class BlittablePayload
    {
        public int Id;
        public float Weight;
    }

    private sealed class CallbackState
    {
        public int Counter { get; set; }
    }
}
