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

public unsafe sealed partial class ReadOnlyPtrTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial ReadOnlyPtr<Vec3> MockInspectVectors(
        ReadOnlyPtr<Vec3> source,
        ReadOnlyPtr opaqueContext,
        ref ReadOnlyPtr<int> cursor,
        out ReadOnlyPtr<char> wideOut,
        Span<ReadOnlyPtr<int>> outputTable,
        ReadOnlySpan<ReadOnlyPtr<byte>> inputChunks);

    private static bool IsStrictlyOrderedViaOperators<T>(T lesser, T greater)
        where T : IComparisonOperators<T, T, bool> => lesser < greater && lesser <= greater && greater > lesser && greater >= lesser;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakGCHandle<CallbackState> CreateCollectibleWeakHandle(out ReadOnlyPtr opaquePointer)
    {
        var ephemeralTarget = new CallbackState { Counter = 99 };
        var weakHandle = new WeakGCHandle<CallbackState>(ephemeralTarget);
        opaquePointer = ReadOnlyPtr.FromGCHandle(weakHandle);
        return weakHandle;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocationFormatting(ReadOnlyPtr<int> typedPointer, ReadOnlyPtr untypedPointer)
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
    public void SizeOf_TypedAndUntypedReadOnlyPtr_MatchesNativePointerSize()
    {
        // Arrange & Act
        var untypedSize = sizeof(ReadOnlyPtr);
        var bytePtrSize = sizeof(ReadOnlyPtr<byte>);
        var charPtrSize = sizeof(ReadOnlyPtr<char>);
        var structPtrSize = sizeof(ReadOnlyPtr<Vec3>);

        // Assert
        Assert.Equal(sizeof(nint), untypedSize);
        Assert.Equal(sizeof(nint), bytePtrSize);
        Assert.Equal(sizeof(nint), charPtrSize);
        Assert.Equal(sizeof(nint), structPtrSize);
    }

    [Fact]
    public void Null_TypedAndUntypedReadOnlyPtr_HasZeroAddressAndIsNullTrue()
    {
        // Arrange & Act
        var typedNull = ReadOnlyPtr<int>.Null;
        ReadOnlyPtr<int> typedDefault = default;
        var untypedNull = ReadOnlyPtr.Null;
        ReadOnlyPtr untypedDefault = default;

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
            var fromConstructor = new ReadOnlyPtr<int>(rawPointer);
            var fromTypedFactory = ReadOnlyPtr<int>.FromPointer(rawPointer);
            var fromInferredFactory = ReadOnlyPtr.FromPointer(rawPointer);
            var fromVoidFactory = ReadOnlyPtr<int>.FromPointer(voidPointer);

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
        ReadOnlyPtr<byte> fromSignedFactory;
        ReadOnlyPtr<byte> fromUnsignedFactory;
        ReadOnlyPtr<byte> fromSignedCast;
        ReadOnlyPtr<byte> fromUnsignedCast;
        nint roundtripSigned;
        nuint roundtripUnsigned;

        checked
        {
            fromSignedFactory = ReadOnlyPtr<byte>.FromPointer(highSigned);
            fromUnsignedFactory = ReadOnlyPtr<byte>.FromPointer(highUnsigned);
            fromSignedCast = (ReadOnlyPtr<byte>)highSigned;
            fromUnsignedCast = (ReadOnlyPtr<byte>)highUnsigned;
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
        var fromConstructor = new ReadOnlyPtr(rawVoid);
        var fromVoidFactory = ReadOnlyPtr.FromPointer(rawVoid);
        ReadOnlyPtr fromSignedFactory;
        ReadOnlyPtr fromUnsignedFactory;
        ReadOnlyPtr fromSignedCast;
        ReadOnlyPtr fromUnsignedCast;
        nint roundtripSigned;
        nuint roundtripUnsigned;

        checked
        {
            fromSignedFactory = ReadOnlyPtr.FromPointer(highSigned);
            fromUnsignedFactory = ReadOnlyPtr.FromPointer(highUnsigned);
            fromSignedCast = (ReadOnlyPtr)highSigned;
            fromUnsignedCast = (ReadOnlyPtr)highUnsigned;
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
    public void FromPinnedArray_NonNullArray_ReadsPinnedElements()
    {
        // Arrange
        int[] managedArray = [10, 20, 30, 40];
        using var pinnedHandle = new PinnedGCHandle<int[]>(managedArray);

        // Act
        var inferredPointer = ReadOnlyPtr.FromPinnedArray(pinnedHandle);
        var explicitPointer = ReadOnlyPtr<int>.FromPinnedArray(pinnedHandle);

        // Assert
        Assert.Equal(explicitPointer, inferredPointer);
        Assert.Equal(30, inferredPointer[2]);
    }

    [Fact]
    public void FromPinnedArray_NullArrayHandle_ReturnsNullReadOnlyPtr()
    {
        // Arrange
        using var pinnedNullHandle = new PinnedGCHandle<int[]>(null!);

        // Act
        var inferredPointer = ReadOnlyPtr.FromPinnedArray(pinnedNullHandle);
        var explicitPointer = ReadOnlyPtr<int>.FromPinnedArray(pinnedNullHandle);

        // Assert
        Assert.True(inferredPointer.IsNull);
        Assert.True(explicitPointer.IsNull);
    }

    [Fact]
    public void FromPinnedString_NonNullString_PointsToNullTerminatedCharacters()
    {
        // Arrange
        const string pinnedText = "SharpFFI_Pinned";
        using var pinnedHandle = new PinnedGCHandle<string>(pinnedText);

        // Act
        var charPointer = ReadOnlyPtr.FromPinnedString(pinnedHandle);

        // Assert
        Assert.False(charPointer.IsNull);
        Assert.True(charPointer.AsNullTerminatedSpan().SequenceEqual(pinnedText));
    }

    [Fact]
    public void FromPinnedString_NullStringHandle_ReturnsNullReadOnlyPtr()
    {
        // Arrange
        using var pinnedNullHandle = new PinnedGCHandle<string>(null!);

        // Act
        var charPointer = ReadOnlyPtr.FromPinnedString(pinnedNullHandle);

        // Assert
        Assert.True(charPointer.IsNull);
    }

    [Fact]
    public void FromPinnedObjectData_BoxedStructAndSequentialClass_ReadsPayloadAndHandlesNull()
    {
        // Arrange
        object boxedVector = new Vec3 { X = 1.5f, Y = 2.5f, Z = 3.5f };
        var payload = new BlittablePayload { Id = 7, Weight = 12.25f };
        using var pinnedBoxHandle = new PinnedGCHandle<object>(boxedVector);
        using var pinnedClassHandle = new PinnedGCHandle<BlittablePayload>(payload);
        using var pinnedNullHandle = new PinnedGCHandle<object>(null!);

        // Act
        var typedBoxPointer = ReadOnlyPtr<Vec3>.FromPinnedObjectData(pinnedBoxHandle);
        var untypedBoxPointer = ReadOnlyPtr.FromPinnedObjectData(pinnedBoxHandle);
        var untypedClassPointer = ReadOnlyPtr.FromPinnedObjectData(pinnedClassHandle);
        var nullTypedPointer = ReadOnlyPtr<Vec3>.FromPinnedObjectData(pinnedNullHandle);
        var nullUntypedPointer = ReadOnlyPtr.FromPinnedObjectData(pinnedNullHandle);

        // Assert
        Assert.Equal(1.5f, typedBoxPointer.AsRef().X);
        Assert.Equal(3.5f, untypedBoxPointer.AsRef<Vec3>().Z);
        Assert.Equal(7, untypedClassPointer.AsRef<int>());
        Assert.Equal(12.25f, untypedClassPointer.AddByteOffset(sizeof(int)).AsRef<float>());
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
        var opaquePointer = ReadOnlyPtr.FromGCHandle(strongHandle);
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
        var opaquePointer = ReadOnlyPtr.FromGCHandle(weakHandle);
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
    public void AsRefAndIndexers_TypedReadOnlyPtr_ReadElementsAcrossIntNintAndNuintOffsets()
    {
        // Arrange
        Span<Vec3> vectors = stackalloc Vec3[4];
        vectors[0] = new Vec3 { X = 99f, Y = 2f, Z = 3f };
        vectors[1] = new Vec3 { X = 42f, Y = 5f, Z = 6f };
        vectors[2] = new Vec3 { X = 7f, Y = 50f, Z = 9f };
        vectors[3] = new Vec3 { X = 10f, Y = 11f, Z = 77f };

        fixed (Vec3* rawBase = vectors)
        {
            var readOnlyPointer = ReadOnlyPtr.FromPointer(rawBase);

            // Act
            ref readonly var first = ref readOnlyPointer.AsRef();
            ref readonly var second = ref readOnlyPointer[(nuint)1];
            ref readonly var third = ref readOnlyPointer[2];
            ref readonly var fourth = ref readOnlyPointer[(nint)3];

            // Assert
            Assert.Equal(99f, first.X);
            Assert.Equal(42f, second.X);
            Assert.Equal(50f, third.Y);
            Assert.Equal(77f, fourth.Z);
        }
    }

    [Fact]
    public void AsRef_UntypedReadOnlyPtr_ReadsReinterpretedElement()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* rawBase = items)
        {
            ReadOnlyPtr untypedPointer = rawBase;

            // Act
            ref readonly var valueRef = ref untypedPointer.AsRef<int>();

            // Assert
            Assert.Equal(10, valueRef);
        }
    }

    [Fact]
    public void CastAndByteOffsets_TypedReadOnlyPtr_ReinterpretFieldAndShiftByRawBytes()
    {
        // Arrange
        Span<Vec3> vectors = stackalloc Vec3[4];
        vectors[1] = new Vec3 { X = 4f, Y = 5f, Z = 6f };
        vectors[3] = new Vec3 { X = 10f, Y = 11f, Z = 77f };

        fixed (Vec3* rawBase = vectors)
        {
            var basePointer = ReadOnlyPtr.FromPointer(rawBase);

            // Act
            var zFloatPointer = (basePointer + 1).Cast<float>() + 2;
            var shiftedToThird = basePointer.AddByteOffset(sizeof(Vec3) * 3);
            var shiftedBack = shiftedToThird.SubtractByteOffset(sizeof(Vec3) * 3);

            // Assert
            Assert.Equal(6f, zFloatPointer.AsRef());
            Assert.Equal(77f, shiftedToThird.AsRef().Z);
            Assert.Equal(basePointer, shiftedBack);
        }
    }

    [Fact]
    public void CastAndByteOffsets_UntypedReadOnlyPtr_ShiftAndReinterpretAddress()
    {
        // Arrange
        Span<int> cells = [100, 200, 300];

        fixed (int* rawCells = cells)
        {
            ReadOnlyPtr basePointer = rawCells;

            // Act
            var shiftedPointer = basePointer.AddByteOffset(sizeof(int) * 2);
            var shiftedBack = shiftedPointer.SubtractByteOffset(sizeof(int) * 2);
            var castTyped = shiftedPointer.Cast<int>();

            // Assert
            Assert.Equal(300, shiftedPointer.AsRef<int>());
            Assert.Equal(300, castTyped.AsRef());
            Assert.Equal(basePointer, shiftedBack);
        }
    }

    [Fact]
    public void DangerousAsMutable_TypedAndUntypedReadOnlyPtr_StripsConstAndMutatesTarget()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* rawBase = items)
        {
            var typedReadOnly = ReadOnlyPtr.FromPointer(rawBase);
            var untypedReadOnly = ReadOnlyPtr.FromPointer((void*)(rawBase + 1));

            // Act
            var mutableTyped = typedReadOnly.DangerousAsMutable();
            var mutableUntyped = untypedReadOnly.DangerousAsMutable();
            mutableTyped[0] = 222;
            mutableUntyped.AsRef<int>() = 333;

            // Assert
            Assert.Equal(222, items[0]);
            Assert.Equal(333, items[1]);
        }
    }

    [Fact]
    public void AsReadOnlySpanAndAsReadOnlyPtrSpan_TypedReadOnlyPtr_ProjectSlicesAndEmptySpans()
    {
        // Arrange
        Span<int> items = [10, 20, 30, 40];

        fixed (int* rawBase = items)
        {
            var pointer = ReadOnlyPtr.FromPointer(rawBase);

            // Act
            var readOnlySpan = pointer.AsReadOnlySpan(3);
            var emptySpan = ReadOnlyPtr<int>.Null.AsReadOnlySpan(0);
            var ptrSpanInt = pointer.AsReadOnlyPtrSpan(3);
            var ptrSpanNuint = pointer.AsReadOnlyPtrSpan((nuint)3);

            // Assert
            Assert.True(readOnlySpan.SequenceEqual([10, 20, 30]));
            Assert.True(emptySpan.IsEmpty);
            Assert.Equal([10, 20, 30], ptrSpanInt.ToArray());
            Assert.Equal([10, 20, 30], ptrSpanNuint.ToArray());
        }
    }

    [Fact]
    public void AsNullTerminatedSpan_NullAndPrimitiveReadOnlyPointers_StopsAtZeroTerminator()
    {
        // Arrange
        using var nativeUtf8 = NativeUtf8CString.FromString("vulkan");
        using var nativeUtf16 = NativeUtf16CString.FromString("direct3d");
        Span<uint> attributes = [0x10u, 0x20u, 0x30u, 0u, 0x99u];
        Span<ulong> handles = [1UL, 2UL, 0UL, 9UL];

        fixed (uint* rawAttributes = attributes)
        fixed (ulong* rawHandles = handles)
        {
            var roAttributes = ReadOnlyPtr.FromPointer(rawAttributes);
            var roHandles = ReadOnlyPtr.FromPointer(rawHandles);

            // Act
            var nullByteSpan = ReadOnlyPtr<byte>.Null.AsNullTerminatedSpan();
            var nullCStringSpan = ReadOnlyPtr<ReadOnlyUtf8CString>.Null.AsNullTerminatedSpan();
            var utf8Span = nativeUtf8.Pointer.AsNullTerminatedSpan();
            var utf16Span = nativeUtf16.Pointer.AsNullTerminatedSpan();
            var attrSpan = roAttributes.AsNullTerminatedSpan();
            var handleSpan = roHandles.AsNullTerminatedSpan();

            // Assert
            Assert.True(nullByteSpan.IsEmpty);
            Assert.True(nullCStringSpan.IsEmpty);
            Assert.True(utf8Span.SequenceEqual("vulkan"u8));
            Assert.True(utf16Span.SequenceEqual("direct3d"));
            Assert.Equal([0x10u, 0x20u, 0x30u], attrSpan.ToArray());
            Assert.Equal([1UL, 2UL], handleSpan.ToArray());
        }
    }

    [Fact]
    public void AsNullTerminatedSpan_ArgvAndStructSentinels_StopsAtNullEntry()
    {
        // Arrange
        using var arg0 = NativeUtf8CString.FromString("--headless");
        using var arg1 = NativeUtf8CString.FromString("--threads=8");
        Span<ReadOnlyUtf8CString> argv = [arg0.AsCString(), arg1.AsCString(), ReadOnlyUtf8CString.Null, arg0.AsCString()];
        Span<Registration16> registrations =
        [
            new Registration16 { Name = arg0.AsCString(), Callback = 1 },
            new Registration16 { Name = arg1.AsCString(), Callback = 2 },
            default,
            new Registration16 { Name = arg0.AsCString(), Callback = 3 }
        ];
        Span<Entry24> entries24 =
        [
            new Entry24 { A = 1, B = 2 },
            new Entry24 { C = 5 },
            default
        ];

        fixed (ReadOnlyUtf8CString* rawArgv = argv)
        fixed (Registration16* rawRegs = registrations)
        fixed (Entry24* rawEntries = entries24)
        {
            var roArgv = ReadOnlyPtr.FromPointer(rawArgv);
            var roRegs = ReadOnlyPtr.FromPointer(rawRegs);
            var roEntries = ReadOnlyPtr.FromPointer(rawEntries);

            // Act
            var parsedArgv = roArgv.AsNullTerminatedSpan();
            var parsedRegs = roRegs.AsNullTerminatedSpan();
            var parsedEntries = roEntries.AsNullTerminatedSpan();

            // Assert
            Assert.Equal(2, parsedArgv.Length);
            Assert.Equal("--headless", parsedArgv[0].ToString());
            Assert.Equal("--threads=8", parsedArgv[1].ToString());
            Assert.Equal(2, parsedRegs.Length);
            Assert.Equal(2, parsedEntries.Length);
        }
    }

    [Fact]
    public void ElementArithmetic_TypedReadOnlyPtr_SupportsIncrementDecrementOffsetsAndPtrDiff()
    {
        // Arrange
        Span<Vec3> storage = stackalloc Vec3[4];

        fixed (Vec3* rawBase = storage)
        {
            var roBase = ReadOnlyPtr.FromPointer(rawBase);
            var mutBase = Ptr.FromPointer(rawBase);
            var cursor = roBase;

            // Act
            cursor++;
            var afterIncrement = cursor;
            cursor--;
            var afterDecrement = cursor;

            var plusIntRight = roBase + 2;
            var plusIntLeft = 2 + roBase;
            var plusNintRight = roBase + (nint)2;
            var plusNintLeft = (nint)2 + roBase;
            var plusNuintRight = roBase + (nuint)2;
            var plusNuintLeft = (nuint)2 + roBase;
            var minusInt = plusIntRight - 2;
            var minusNint = plusIntRight - (nint)2;
            var minusNuint = plusIntRight - (nuint)2;

            var diffRoRo = plusIntRight - roBase;
            var negDiffRoRo = roBase - plusIntRight;
            var diffRoMut = plusIntRight - mutBase;
            var diffRoRaw = plusIntRight - rawBase;
            var diffRawRo = rawBase - plusIntRight;

            // Assert
            Assert.Equal(roBase + 1, afterIncrement);
            Assert.Equal(roBase, afterDecrement);
            Assert.Equal(plusIntRight, plusIntLeft);
            Assert.Equal(plusIntRight, plusNintRight);
            Assert.Equal(plusIntRight, plusNintLeft);
            Assert.Equal(plusIntRight, plusNuintRight);
            Assert.Equal(plusIntRight, plusNuintLeft);
            Assert.Equal(roBase, minusInt);
            Assert.Equal(roBase, minusNint);
            Assert.Equal(roBase, minusNuint);
            Assert.Equal((nint)2, diffRoRo);
            Assert.Equal((nint)(-2), negDiffRoRo);
            Assert.Equal((nint)2, diffRoMut);
            Assert.Equal((nint)2, diffRoRaw);
            Assert.Equal((nint)(-2), diffRawRo);
        }
    }

    [Fact]
    public void ImplicitAndExplicitConversions_TypedAndUntypedReadOnlyPtr_WidenAndReinterpretAddresses()
    {
        // Arrange
        Span<int> items = [10, 20];

        fixed (int* rawBase = items)
        {
            var rawSecond = rawBase + 1;
            void* rawVoidSecond = rawSecond;
            Ptr untypedMutable = rawSecond;

            // Act
            ReadOnlyPtr<int> typedFromRaw = rawSecond;
            ReadOnlyPtr untypedFromTyped = typedFromRaw;
            ReadOnlyPtr untypedFromVoid = rawVoidSecond;
            var explicitTypedFromUntypedRo = (ReadOnlyPtr<int>)untypedFromTyped;
            var explicitTypedFromUntypedMut = (ReadOnlyPtr<int>)untypedMutable;

            // Assert
            Assert.Equal(untypedFromVoid, untypedFromTyped);
            Assert.Equal(typedFromRaw, explicitTypedFromUntypedRo);
            Assert.Equal(typedFromRaw, explicitTypedFromUntypedMut);
            Assert.Equal(20, explicitTypedFromUntypedMut.AsRef());
        }
    }

    [Fact]
    public void LogicalAndTrueFalseOperators_TypedAndUntypedReadOnlyPtr_EvaluateNullability()
    {
        // Arrange
        var nonNullTyped = ReadOnlyPtr<int>.FromPointer(0x1000);
        var nullTyped = ReadOnlyPtr<int>.Null;
        var nonNullUntyped = ReadOnlyPtr.FromPointer(0x1000);
        var nullUntyped = ReadOnlyPtr.Null;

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
    public void EqualsGetHashCodeAndGenericContainers_TypedReadOnlyPtr_MatchAcrossReadOnlyPtrPtrAndObject()
    {
        // Arrange
        Span<Vec3> storage = stackalloc Vec3[3];
        storage[2] = new Vec3 { X = 7f, Y = 50f, Z = 9f };

        fixed (Vec3* raw0 = storage)
        {
            var raw1 = raw0 + 1;
            var ro0 = ReadOnlyPtr<Vec3>.FromPointer(raw0);
            var ro0Copy = ReadOnlyPtr<Vec3>.FromPointer((void*)raw0);
            var ro1 = ReadOnlyPtr<Vec3>.FromPointer(raw1);
            var mut0 = Ptr<Vec3>.FromPointer(raw0);
            var mut1 = Ptr<Vec3>.FromPointer(raw1);
            InlineList<ReadOnlyPtr<Vec3>, InlineBuffer8<ReadOnlyPtr<Vec3>>> inlineList = default;
            var dictionary = new Dictionary<ReadOnlyPtr<Vec3>, int>
            {
                [ro0] = 100,
                [ro0 + 2] = 200
            };

            // Act
            inlineList.Append(ro0);
            inlineList.Append(ro1);
            inlineList.Append(ro0 + 2);
            var eqCopy = ro0.Equals(ro0Copy);
            var eqOther = ro0.Equals(ro1);
            var eqMutSame = ro0.Equals(mut0);
            var eqMutOther = ro0.Equals(mut1);
            var eqObjCopy = ro0.Equals((object)ro0Copy);
            var eqObjOther = ro0.Equals((object)ro1);
            var eqObjMutSame = ro0.Equals((object)mut0);
            var eqObjMutOther = ro0.Equals((object)mut1);
            var eqNull = ro0.Equals((object?)null);
            var eqInvalid = ro0.Equals((object)"wrong");
            var dictLookup = dictionary[(mut0 + 2).AsReadOnly()];

            // Assert
            Assert.Equal(3, inlineList.Count);
            Assert.Equal(50f, inlineList[2].AsRef().Y);
            Assert.Equal(200, dictLookup);
            Assert.True(eqCopy);
            Assert.False(eqOther);
            Assert.True(eqMutSame);
            Assert.False(eqMutOther);
            Assert.True(eqObjCopy);
            Assert.False(eqObjOther);
            Assert.True(eqObjMutSame);
            Assert.False(eqObjMutOther);
            Assert.False(eqNull);
            Assert.False(eqInvalid);
            Assert.Equal(mut0.GetHashCode(), ro0.GetHashCode());
        }
    }

    [Fact]
    public void EqualityOperators_TypedReadOnlyPtr_CompareWithReadOnlyPtrPtrAndRawPointer()
    {
        // Arrange
        Span<Vec3> storage = stackalloc Vec3[2];

        fixed (Vec3* raw0 = storage)
        {
            var raw1 = raw0 + 1;
            var ro0 = ReadOnlyPtr<Vec3>.FromPointer(raw0);
            var ro0Copy = ReadOnlyPtr<Vec3>.FromPointer((void*)raw0);
            var ro1 = ReadOnlyPtr<Vec3>.FromPointer(raw1);
            var mut0 = Ptr<Vec3>.FromPointer(raw0);
            var mut1 = Ptr<Vec3>.FromPointer(raw1);

            // Act
            var eqRo = (ro0 == ro0Copy) && !(ro0 == ro1) && (ro0 != ro1) && !(ro0 != ro0Copy);
            var eqMut = (ro0 == mut0) && !(ro0 == mut1) && (ro0 != mut1) && !(ro0 != mut0);
            var eqRawRight = (ro0 == raw0) && !(ro0 == raw1) && (ro0 != raw1) && !(ro0 != raw0);
            var eqRawLeft = (raw0 == ro0) && !(raw0 == ro1) && (raw0 != ro1) && !(raw0 != ro0);

            // Assert
            Assert.True(eqRo);
            Assert.True(eqMut);
            Assert.True(eqRawRight);
            Assert.True(eqRawLeft);
        }
    }

    [Fact]
    public void EqualsAndGetHashCode_UntypedReadOnlyPtr_MatchAcrossReadOnlyPtrPtrAndObject()
    {
        // Arrange
        var ro0 = ReadOnlyPtr.FromPointer(0x1000);
        var ro0Copy = ReadOnlyPtr.FromPointer((nuint)0x1000);
        var ro1 = ReadOnlyPtr.FromPointer(0x1004);
        var ptr0 = Ptr.FromPointer(0x1000);
        var ptr1 = Ptr.FromPointer(0x1004);

        // Act
        var eqCopy = ro0.Equals(ro0Copy);
        var eqOther = ro0.Equals(ro1);
        var eqMutSame = ro0.Equals(ptr0);
        var eqMutOther = ro0.Equals(ptr1);
        var eqObjCopy = ro0.Equals((object)ro0Copy);
        var eqObjOther = ro0.Equals((object)ro1);
        var eqObjMutSame = ro0.Equals((object)ptr0);
        var eqObjMutOther = ro0.Equals((object)ptr1);
        var eqNull = ro0.Equals((object?)null);
        var eqInvalid = ro0.Equals((object)"invalid");

        // Assert
        Assert.True(eqCopy);
        Assert.False(eqOther);
        Assert.True(eqMutSame);
        Assert.False(eqMutOther);
        Assert.True(eqObjCopy);
        Assert.False(eqObjOther);
        Assert.True(eqObjMutSame);
        Assert.False(eqObjMutOther);
        Assert.False(eqNull);
        Assert.False(eqInvalid);
        Assert.Equal(ptr0.GetHashCode(), ro0.GetHashCode());
    }

    [Fact]
    public void EqualityOperators_UntypedReadOnlyPtr_CompareWithReadOnlyPtrPtrAndVoidPointer()
    {
        // Arrange
        var rawVoid0 = (void*)0x1000;
        var rawVoid1 = (void*)0x1004;
        var ro0 = ReadOnlyPtr.FromPointer(rawVoid0);
        var ro0Copy = ReadOnlyPtr.FromPointer(rawVoid0);
        var ro1 = ReadOnlyPtr.FromPointer(rawVoid1);
        var ptr0 = Ptr.FromPointer(rawVoid0);
        var ptr1 = Ptr.FromPointer(rawVoid1);

        // Act
        var eqRo = (ro0 == ro0Copy) && !(ro0 == ro1) && (ro0 != ro1) && !(ro0 != ro0Copy);
        var eqMut = (ro0 == ptr0) && !(ro0 == ptr1) && (ro0 != ptr1) && !(ro0 != ptr0);
        var eqVoidRight = (ro0 == rawVoid0) && !(ro0 == rawVoid1) && (ro0 != rawVoid1) && !(ro0 != rawVoid0);
        var eqVoidLeft = (rawVoid0 == ro0) && !(rawVoid0 == ro1) && (rawVoid0 != ro1) && !(rawVoid0 != ro0);

        // Assert
        Assert.True(eqRo);
        Assert.True(eqMut);
        Assert.True(eqVoidRight);
        Assert.True(eqVoidLeft);
    }

    [Fact]
    public void CompareTo_TypedReadOnlyPtr_OrdersUnsignedHighBitAddresses()
    {
        // Arrange
        var roLow = ReadOnlyPtr<byte>.FromPointer((nuint)0x0000_1000);
        var roLowCopy = ReadOnlyPtr<byte>.FromPointer((nuint)0x0000_1000);
        var roHigh = ReadOnlyPtr<byte>.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var mutLow = Ptr<byte>.FromPointer((nuint)0x0000_1000);
        var mutHigh = Ptr<byte>.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);

        // Act
        var cmpSame = roLow.CompareTo(roLowCopy);
        var cmpLowHigh = roLow.CompareTo(roHigh);
        var cmpHighLow = roHigh.CompareTo(roLow);
        var cmpMutSame = roLow.CompareTo(mutLow);
        var cmpLowMutHigh = roLow.CompareTo(mutHigh);
        var cmpHighMutLow = roHigh.CompareTo(mutLow);
        var cmpObjNull = roLow.CompareTo((object?)null);
        var cmpObjSame = roLow.CompareTo((object)roLowCopy);
        var cmpObjHigh = roLow.CompareTo((object)roHigh);
        var cmpObjMutSame = roLow.CompareTo((object)mutLow);
        var cmpObjMutHigh = roLow.CompareTo((object)mutHigh);

        // Assert
        Assert.Equal(0, cmpSame);
        Assert.True(cmpLowHigh < 0);
        Assert.True(cmpHighLow > 0);
        Assert.Equal(0, cmpMutSame);
        Assert.True(cmpLowMutHigh < 0);
        Assert.True(cmpHighMutLow > 0);
        Assert.Equal(1, cmpObjNull);
        Assert.Equal(0, cmpObjSame);
        Assert.True(cmpObjHigh < 0);
        Assert.Equal(0, cmpObjMutSame);
        Assert.True(cmpObjMutHigh < 0);
    }

    [Fact]
    public void RelationalOperators_TypedReadOnlyPtr_CompareWithReadOnlyPtrPtrAndRawPointer()
    {
        // Arrange
        var rawLow = (byte*)0x0000_1000;
        var rawHigh = (byte*)(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var roLow = ReadOnlyPtr<byte>.FromPointer(rawLow);
        var roLowCopy = ReadOnlyPtr<byte>.FromPointer(rawLow);
        var roHigh = ReadOnlyPtr<byte>.FromPointer(rawHigh);
        var mutLow = Ptr<byte>.FromPointer(rawLow);
        var mutHigh = Ptr<byte>.FromPointer(rawHigh);

        // Act
        var roOrder = (roLow < roHigh) && !(roHigh < roLow) && (roHigh > roLow) && !(roLow > roHigh) &&
                      (roLow <= roLowCopy) && (roLow <= roHigh) && !(roHigh <= roLow) &&
                      (roLow >= roLowCopy) && (roHigh >= roLow) && !(roLow >= roHigh);
        var mutOrder = (roLow < mutHigh) && !(roHigh < mutLow) && (roHigh > mutLow) && !(roLow > mutHigh) &&
                       (roLow <= mutLow) && (roLow <= mutHigh) && !(roHigh <= mutLow) &&
                       (roLow >= mutLow) && (roHigh >= mutLow) && !(roLow >= mutHigh);
        var rawRightOrder = (roLow < rawHigh) && !(roHigh < rawLow) && (roHigh > rawLow) && !(roLow > rawHigh) &&
                            (roLow <= rawLow) && (roLow <= rawHigh) && !(roHigh <= rawLow) &&
                            (roLow >= rawLow) && (roHigh >= rawLow) && !(roLow >= rawHigh);
        var rawLeftOrder = (rawLow < roHigh) && !(rawHigh < roLow) && (rawHigh > roLow) && !(rawLow > roHigh) &&
                           (rawLow <= roLow) && (rawLow <= roHigh) && !(rawHigh <= roLow) &&
                           (rawLow >= roLow) && (rawHigh >= roLow) && !(rawLow >= roHigh);
        var genericOrder = IsStrictlyOrderedViaOperators(roLow, roHigh);

        // Assert
        Assert.True(roOrder);
        Assert.True(mutOrder);
        Assert.True(rawRightOrder);
        Assert.True(rawLeftOrder);
        Assert.True(genericOrder);
    }

    [Fact]
    public void CompareTo_TypedReadOnlyPtrWithInvalidObject_ThrowsArgumentException()
    {
        // Arrange
        var pointer = ReadOnlyPtr<int>.FromPointer(0x1000);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = pointer.CompareTo(999));
    }

    [Fact]
    public void CompareTo_UntypedReadOnlyPtr_OrdersUnsignedHighBitAddresses()
    {
        // Arrange
        var roLow = ReadOnlyPtr.FromPointer((nuint)0x0000_1000);
        var roLowCopy = ReadOnlyPtr.FromPointer((nuint)0x0000_1000);
        var roHigh = ReadOnlyPtr.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var mutLow = Ptr.FromPointer((nuint)0x0000_1000);
        var mutHigh = Ptr.FromPointer(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);

        // Act
        var cmpSame = roLow.CompareTo(roLowCopy);
        var cmpLowHigh = roLow.CompareTo(roHigh);
        var cmpHighLow = roHigh.CompareTo(roLow);
        var cmpMutSame = roLow.CompareTo(mutLow);
        var cmpLowMutHigh = roLow.CompareTo(mutHigh);
        var cmpHighMutLow = roHigh.CompareTo(mutLow);
        var cmpObjNull = roLow.CompareTo((object?)null);
        var cmpObjSame = roLow.CompareTo((object)roLowCopy);
        var cmpObjLowHigh = roLow.CompareTo((object)roHigh);
        var cmpObjHighLow = roHigh.CompareTo((object)roLow);
        var cmpObjMutSame = roLow.CompareTo((object)mutLow);
        var cmpObjMutHigh = roLow.CompareTo((object)mutHigh);

        // Assert
        Assert.Equal(0, cmpSame);
        Assert.True(cmpLowHigh < 0);
        Assert.True(cmpHighLow > 0);
        Assert.Equal(0, cmpMutSame);
        Assert.True(cmpLowMutHigh < 0);
        Assert.True(cmpHighMutLow > 0);
        Assert.Equal(1, cmpObjNull);
        Assert.Equal(0, cmpObjSame);
        Assert.True(cmpObjLowHigh < 0);
        Assert.True(cmpObjHighLow > 0);
        Assert.Equal(0, cmpObjMutSame);
        Assert.True(cmpObjMutHigh < 0);
    }

    [Fact]
    public void RelationalOperators_UntypedReadOnlyPtr_CompareWithReadOnlyPtrPtrAndVoidPointer()
    {
        // Arrange
        var rawLow = (void*)0x0000_1000;
        var rawHigh = (void*)(((nuint)1 << ((sizeof(nuint) * 8) - 1)) | 0x2000u);
        var roLow = ReadOnlyPtr.FromPointer(rawLow);
        var roLowCopy = ReadOnlyPtr.FromPointer(rawLow);
        var roHigh = ReadOnlyPtr.FromPointer(rawHigh);
        var mutLow = Ptr.FromPointer(rawLow);
        var mutHigh = Ptr.FromPointer(rawHigh);

        // Act
        var roOrder = (roLow < roHigh) && !(roHigh < roLow) && (roHigh > roLow) && !(roLow > roHigh) &&
                      (roLow <= roLowCopy) && (roLow <= roHigh) && !(roHigh <= roLow) &&
                      (roLow >= roLowCopy) && (roHigh >= roLow) && !(roLow >= roHigh);
        var mutOrder = (roLow < mutHigh) && !(roHigh < mutLow) && (roHigh > mutLow) && !(roLow > mutHigh) &&
                       (roLow <= mutLow) && (roLow <= mutHigh) && !(roHigh <= mutLow) &&
                       (roLow >= mutLow) && (roHigh >= mutLow) && !(roLow >= mutHigh);
        var voidRightOrder = (roLow < rawHigh) && !(roHigh < rawLow) && (roHigh > rawLow) && !(roLow > rawHigh) &&
                             (roLow <= rawLow) && (roLow <= rawHigh) && !(roHigh <= rawLow) &&
                             (roLow >= rawLow) && (roHigh >= rawLow) && !(roLow >= rawHigh);
        var voidLeftOrder = (rawLow < roHigh) && !(rawHigh < roLow) && (rawHigh > roLow) && !(rawLow > roHigh) &&
                            (rawLow <= roLow) && (rawLow <= roHigh) && !(rawHigh <= roLow) &&
                            (rawLow >= roLow) && (rawHigh >= roLow) && !(rawLow >= roHigh);
        var genericOrder = IsStrictlyOrderedViaOperators(roLow, roHigh);

        // Assert
        Assert.True(roOrder);
        Assert.True(mutOrder);
        Assert.True(voidRightOrder);
        Assert.True(voidLeftOrder);
        Assert.True(genericOrder);
    }

    [Fact]
    public void CompareTo_UntypedReadOnlyPtrWithInvalidObject_ThrowsArgumentException()
    {
        // Arrange
        var pointer = ReadOnlyPtr.FromPointer(0x1000);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = pointer.CompareTo("invalid"));
    }

    [Fact]
    public void ToString_TypedAndUntypedReadOnlyPtr_FormatsDefaultHexAndCustomSpecifiers()
    {
        // Arrange
        var typedSample = ReadOnlyPtr<int>.FromPointer(0x1A2B3C);
        var untypedSample = ReadOnlyPtr.FromPointer(0x1A2B3C);

        // Act
        var typedNullText = ReadOnlyPtr<int>.Null.ToString();
        var untypedNullText = ReadOnlyPtr.Null.ToString();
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
    public void TryFormat_TypedReadOnlyPtrCharAndUtf8Spans_HandlesDefaultCustomAndShortBuffers()
    {
        // Arrange
        var pointer = ReadOnlyPtr<int>.FromPointer((nuint)0xBEEF);
        Span<char> charDest = stackalloc char[16];
        Span<byte> utf8Dest = stackalloc byte[16];

        // Act
        var charDefaultOk = pointer.TryFormat(charDest, out var charDefaultLen);
        var charDefaultText = new string(charDest[..charDefaultLen]);
        var charCustomOk = pointer.TryFormat(charDest, out var charCustomLen, "X6", CultureInfo.InvariantCulture);
        var charCustomText = new string(charDest[..charCustomLen]);
        var charTooTinyOk = pointer.TryFormat(charDest[..2], out var charTinyLen);
        var charTooShortHexOk = pointer.TryFormat(charDest[..5], out var charShortHexLen);
        var charShortCustomOk = pointer.TryFormat(charDest[..3], out var charShortCustomLen, "X6", CultureInfo.InvariantCulture);

        var utf8DefaultOk = pointer.TryFormat(utf8Dest, out var utf8DefaultLen);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Dest[..utf8DefaultLen]);
        var utf8CustomOk = pointer.TryFormat(utf8Dest, out var utf8CustomLen, "X6", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Dest[..utf8CustomLen]);
        var utf8TooTinyOk = pointer.TryFormat(utf8Dest[..2], out var utf8TinyLen);
        var utf8TooShortHexOk = pointer.TryFormat(utf8Dest[..5], out var utf8ShortHexLen);
        var utf8ShortCustomOk = pointer.TryFormat(utf8Dest[..3], out var utf8ShortCustomLen, "X6", CultureInfo.InvariantCulture);

        // Assert
        Assert.True(charDefaultOk);
        Assert.Equal("0xBEEF", charDefaultText);
        Assert.True(charCustomOk);
        Assert.Equal("00BEEF", charCustomText);
        Assert.False(charTooTinyOk);
        Assert.Equal(0, charTinyLen);
        Assert.False(charTooShortHexOk);
        Assert.Equal(0, charShortHexLen);
        Assert.False(charShortCustomOk);
        Assert.Equal(0, charShortCustomLen);

        Assert.True(utf8DefaultOk);
        Assert.Equal("0xBEEF", utf8DefaultText);
        Assert.True(utf8CustomOk);
        Assert.Equal("00BEEF", utf8CustomText);
        Assert.False(utf8TooTinyOk);
        Assert.Equal(0, utf8TinyLen);
        Assert.False(utf8TooShortHexOk);
        Assert.Equal(0, utf8ShortHexLen);
        Assert.False(utf8ShortCustomOk);
        Assert.Equal(0, utf8ShortCustomLen);
    }

    [Fact]
    public void TryFormat_UntypedReadOnlyPtrCharAndUtf8Spans_HandlesDefaultCustomAndShortBuffers()
    {
        // Arrange
        var pointer = ReadOnlyPtr.FromPointer((nuint)0x1A2B);
        Span<char> charDest = stackalloc char[16];
        Span<byte> utf8Dest = stackalloc byte[16];

        // Act
        var charDefaultOk = pointer.TryFormat(charDest, out var charDefaultLen);
        var charDefaultText = new string(charDest[..charDefaultLen]);
        var charCustomOk = pointer.TryFormat(charDest, out var charCustomLen, "X8", CultureInfo.InvariantCulture);
        var charCustomText = new string(charDest[..charCustomLen]);
        var charTooTinyOk = pointer.TryFormat(charDest[..2], out var charTinyLen);
        var charTooShortHexOk = pointer.TryFormat(charDest[..5], out var charShortHexLen);
        var charShortCustomOk = pointer.TryFormat(charDest[..3], out var charShortCustomLen, "X8", CultureInfo.InvariantCulture);

        var utf8DefaultOk = pointer.TryFormat(utf8Dest, out var utf8DefaultLen);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Dest[..utf8DefaultLen]);
        var utf8CustomOk = pointer.TryFormat(utf8Dest, out var utf8CustomLen, "X8", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Dest[..utf8CustomLen]);
        var utf8TooTinyOk = pointer.TryFormat(utf8Dest[..2], out var utf8TinyLen);
        var utf8TooShortHexOk = pointer.TryFormat(utf8Dest[..5], out var utf8ShortHexLen);
        var utf8ShortCustomOk = pointer.TryFormat(utf8Dest[..3], out var utf8ShortCustomLen, "X8", CultureInfo.InvariantCulture);

        // Assert
        Assert.True(charDefaultOk);
        Assert.Equal("0x1A2B", charDefaultText);
        Assert.True(charCustomOk);
        Assert.Equal("00001A2B", charCustomText);
        Assert.False(charTooTinyOk);
        Assert.Equal(0, charTinyLen);
        Assert.False(charTooShortHexOk);
        Assert.Equal(0, charShortHexLen);
        Assert.False(charShortCustomOk);
        Assert.Equal(0, charShortCustomLen);

        Assert.True(utf8DefaultOk);
        Assert.Equal("0x1A2B", utf8DefaultText);
        Assert.True(utf8CustomOk);
        Assert.Equal("00001A2B", utf8CustomText);
        Assert.False(utf8TooTinyOk);
        Assert.Equal(0, utf8TinyLen);
        Assert.False(utf8TooShortHexOk);
        Assert.Equal(0, utf8ShortHexLen);
        Assert.False(utf8ShortCustomOk);
        Assert.Equal(0, utf8ShortCustomLen);
    }

    [Fact]
    public void TryFormat_TypedAndUntypedReadOnlyPtr_AllocatesZeroManagedBytes()
    {
        // Arrange
        var typedSample = ReadOnlyPtr<int>.FromPointer(0x1A2B3C);
        var untypedSample = ReadOnlyPtr.FromPointer(0x1A2B3C);
        _ = RunZeroAllocationFormatting(typedSample, untypedSample);

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var succeeded = RunZeroAllocationFormatting(typedSample, untypedSample);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Assert
        Assert.True(succeeded);
        Assert.Equal(0L, allocatedBytes);
    }

    private struct Entry24
    {
        public long A;
        public long B;
        public long C;
    }

    private struct Registration16
    {
        public ReadOnlyUtf8CString Name;
        public nint Callback;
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
