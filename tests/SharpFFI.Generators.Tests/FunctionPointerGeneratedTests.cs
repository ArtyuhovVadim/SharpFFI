using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Generators.Tests;

[FunctionPointer]
public readonly partial struct TestBinaryOpFn
{
    public partial int Invoke(int left, int right = 10);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct TestInOutCdeclFn
{
    public partial int Invoke(in int input, out int doubled);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = true)]
public readonly partial struct TestNativeAbsSuppressGcFn
{
    public partial int Invoke(int value);
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct TestPinnedProcessFn
{
    public partial int Invoke(
        scoped ReadOnlySpan<int> weights,
        int weightCount,
        NativeBuffer<int> targetBuffer,
        Utf8String prefix,
        ReadOnlyUtf8StringView suffix,
        out int writtenBytes);
}

[FunctionPointer]
public readonly partial struct TestGenericTransformFn<T> where T : unmanaged
{
    public partial T Invoke(T value, Ptr<T> accumulator);
}

public readonly struct TestCustomPinnableSlice(int[] backing)
{
    public ref readonly int GetPinnableReference() => ref MemoryMarshal.GetArrayDataReference(backing);
}

[FunctionPointer]
public readonly partial struct TestCollisionAndModifiersFn
{
    public readonly unsafe partial int Invoke(
        TestCustomPinnableSlice __p0,
        int __retVal,
        int* _pointer = null,
        int ThrowNullFunctionPointer = 4,
        int Unsafe = 6,
        int @event = 7);
}

[FunctionPointer]
public readonly partial struct TestImplicitPrivateFn
{
    public unsafe int Call(bool useUnchecked)
    {
        var value = 0;
        if (useUnchecked)
        {
            InvokeUnchecked(&value);
            return value;
        }

        Invoke(&value);
        return value;
    }

    unsafe partial void Invoke(int* sum);
}

[FunctionPointer]
public readonly partial struct TestParamsSpanFn
{
    public partial int Invoke(int count, params ReadOnlySpan<int> items);
}

[FunctionPointer]
public readonly partial struct TestNativeIntDefaultsFn
{
    public partial nint Invoke(nint left = -5, nuint right = 42);
}

public partial class TestProtectedScopeHost
{
    [FunctionPointer]
    public readonly partial struct PublicFnWithProtectedParam
    {
        public static unsafe PublicFnWithProtectedParam CreateDefault() => FromPointer(&DoublePayload);

        [UnmanagedCallersOnly]
        private static int DoublePayload(ProtectedPayload payload) => payload.Value * 2;

        public int Call(int x) => Invoke(new ProtectedPayload { Value = x });

        private partial int Invoke(ProtectedPayload payload);
    }

    protected struct ProtectedPayload
    {
        public int Value;
    }
}

public static partial class TestGenericOuter<T> where T : unmanaged
{
    public struct NestedNode
    {
        public T Item;
    }

    [FunctionPointer]
    public readonly partial struct NodeFn
    {
        public partial NestedNode Invoke(NestedNode node);
    }
}

public sealed partial class FunctionPointerGeneratedTests
{
    private static readonly int[] SingleElementBacking = [100];

    [LibraryImport("SharpFFI_MockNative")]
    private static partial TestBinaryOpFn MockLibraryImportSignature(
        TestBinaryOpFn byValue,
        ref TestBinaryOpFn byRef,
        out TestBinaryOpFn byOut,
        Span<TestBinaryOpFn> spanOfFnPtrs,
        TestGenericTransformFn<int> genericByValue);

    private static bool LessThan<T>(T left, T right)
        where T : IComparisonOperators<T, T, bool> =>
        left < right;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunAllHotPaths(
        TestInOutCdeclFn leaf,
        TestPinnedProcessFn proc,
        NativeBuffer<int> buf,
        Utf8String pref)
    {
        Span<int> weights = stackalloc int[3];
        weights[0] = 2;
        weights[1] = 3;
        weights[2] = 4;

        var suffix = ReadOnlyUtf8StringView.FromUtf8Span("A"u8);
        var sum = proc.Invoke(weights, weights.Length, buf, pref, suffix, out var bytes);
        var leafRes = leaf.InvokeUnchecked(in sum, out var dbl);
        return sum + bytes + leafRes + dbl;
    }

    [Fact]
    public void SizeOf_GeneratedFunctionPointer_MatchesNativePointerWidth()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<TestBinaryOpFn>();

        // Assert
        Assert.Equal(Unsafe.SizeOf<nint>(), size);
    }

    [Fact]
    public void LibraryImport_FunctionPointerParametersAndReturn_GeneratesSourceStub()
    {
        // Arrange & Act
        var importMethod = typeof(FunctionPointerGeneratedTests).GetMethod(
            nameof(MockLibraryImportSignature),
            BindingFlags.NonPublic | BindingFlags.Static);

        // Assert
        Assert.NotNull(importMethod);
        Assert.Equal(typeof(TestBinaryOpFn), importMethod.ReturnType);
    }

    [Fact]
    public void Null_DefaultInstance_ReportsIsNullLogicalFalseAndZeroAddress()
    {
        // Arrange
        var nullFn = TestBinaryOpFn.Null;

        // Act
        var logicalNot = !nullFn;
        var truthyBranch = nullFn ? 1 : 0;
        var text = nullFn.ToString();

        // Assert
        Assert.True(nullFn.IsNull);
        Assert.True(logicalNot);
        Assert.Equal(0, truthyBranch);
        Assert.Equal(Ptr.Null, nullFn.Address);
        Assert.Equal("TestBinaryOpFn(int left, int right) -> int @ 0x0", text);
    }

    [Fact]
    public void Invoke_NullFunctionPointer_ThrowsNullReferenceException()
    {
        // Arrange
        var nullFn = TestBinaryOpFn.Null;

        // Act & Assert
        Assert.Throws<NullReferenceException>(() => nullFn.Invoke(1, 2));
    }

    [Fact]
    public void InvokeAndInvokeUnchecked_ValidTargetsAndDefaultParameter_ReturnExpectedValues()
    {
        // Arrange
        var add = FunctionPointerNativeTargets.CreateAdd();
        var mul = FunctionPointerNativeTargets.CreateMultiply();

        // Act
        var truthyBranch = add ? 1 : 0;
        var withDefault = add.Invoke(5);
        var withExplicit = add.Invoke(5, 7);
        var product = mul.InvokeUnchecked(5, 7);

        // Assert
        Assert.False(add.IsNull);
        Assert.Equal(1, truthyBranch);
        Assert.Equal(15, withDefault);
        Assert.Equal(12, withExplicit);
        Assert.Equal(35, product);
    }

    [Fact]
    public void InlineBufferAndSpan_FunctionPointerDispatchTable_InvokesEntriesWithoutUnsafe()
    {
        // Arrange
        var add = FunctionPointerNativeTargets.CreateAdd();
        var mul = FunctionPointerNativeTargets.CreateMultiply();
        var table = new InlineBuffer4<TestBinaryOpFn>();
        Span<TestBinaryOpFn> span = table;
        span[0] = add;
        span[1] = mul;

        // Act
        var sum = span[0].Invoke(4, 5);
        var product = span[1].Invoke(4, 5);

        // Assert
        Assert.Equal(9, sum);
        Assert.Equal(20, product);
    }

    [Fact]
    public void ExplicitPtrConversionAndEquality_SameAndDistinctAddresses_RoundTripCleanly()
    {
        // Arrange
        var add = FunctionPointerNativeTargets.CreateAdd();
        var mul = FunctionPointerNativeTargets.CreateMultiply();

        // Act
        var ptr = (Ptr)add;
        var roundTrip = (TestBinaryOpFn)ptr;

        // Assert
        Assert.Equal(add, roundTrip);
        Assert.True(add == roundTrip);
        Assert.True(add != mul);
        Assert.True(add.Equals((object)roundTrip));
        Assert.Equal(add.GetHashCode(), roundTrip.GetHashCode());
    }

    [Fact]
    public void ComparisonOperatorsAndCompareTo_DistinctFunctionAddresses_OrderByUnsignedAddress()
    {
        // Arrange
        var add = FunctionPointerNativeTargets.CreateAdd();
        var mul = FunctionPointerNativeTargets.CreateMultiply();

        // Act
        var min = LessThan(add, mul) ? add : mul;
        var max = LessThan(add, mul) ? mul : add;
        var compareToNull = min.CompareTo((object?)null);
        var compareToBoxed = min.CompareTo((object)max);

        // Assert
        Assert.True(min.CompareTo(max) < 0);
        Assert.True(max > min);
        Assert.True(min <= max);
        Assert.True(max >= min);
        Assert.Equal(1, compareToNull);
        Assert.True(compareToBoxed < 0);
        Assert.Throws<ArgumentException>(() => min.CompareTo("invalid"));
    }

    [Fact]
    public void TryFormat_CharAndUtf8Spans_FormatsDisplaySignatureAndAddress()
    {
        // Arrange
        var add = FunctionPointerNativeTargets.CreateAdd();
        Span<char> chars = stackalloc char[128];
        Span<byte> utf8 = stackalloc byte[128];

        // Act
        var charOk = add.TryFormat(chars, out var cw);
        var utf8Ok = add.TryFormat(utf8, out var bw);

        // Assert
        Assert.True(charOk);
        Assert.Equal(add.ToString(), new string(chars[..cw]));
        Assert.True(utf8Ok);
        Assert.Equal(add.ToString(), Encoding.UTF8.GetString(utf8[..bw]));
    }

    [Fact]
    public void ToStringAndTryFormat_HexFormatAndInsufficientBuffer_FormatAddressOrReturnFalse()
    {
        // Arrange
        var fn = FunctionPointerNativeTargets.CreateCollisionTarget();
        Span<char> tinyChars = stackalloc char[4];
        Span<byte> tinyUtf8 = stackalloc byte[4];

        // Act
        var hexOnly = fn.ToString("X");
        var charOk = fn.TryFormat(tinyChars, out var tinyCw);
        var utf8Ok = fn.TryFormat(tinyUtf8, out var tinyBw);

        // Assert
        Assert.Equal(((nuint)fn.Address).ToString("X"), hexOnly);
        Assert.False(charOk);
        Assert.Equal(0, tinyCw);
        Assert.False(utf8Ok);
        Assert.Equal(0, tinyBw);
    }

    [Fact]
    public void ToString_NestedFunctionPointerInsideGenericOuterType_FormatsShortDisplayName()
    {
        // Arrange
        var nestedNull = TestGenericOuter<int>.NodeFn.Null;

        // Act
        var formatted = nestedNull.ToString();

        // Assert
        Assert.Equal("NodeFn(NestedNode node) -> NestedNode @ 0x0", formatted);
    }

    [Fact]
    public void Invoke_InAndOutByRefParameters_PinsAndReturnsExpectedValues()
    {
        // Arrange
        var inOutFn = FunctionPointerNativeTargets.CreateInOut();
        var input = 21;

        // Act
        var result = inOutFn.Invoke(in input, out var doubled);

        // Assert
        Assert.Equal(22, result);
        Assert.Equal(42, doubled);
    }

    [Fact]
    public void Invoke_SuppressGcTransitionNativeExport_CallsUcrtAbsOnWindows()
    {
        // Arrange
        if (!OperatingSystem.IsWindows())
        {
            return;
        }

        var ucrt = NativeLibrary.Load("ucrtbase");
        var nativeAbs = TestNativeAbsSuppressGcFn.FromPointer(Ptr.FromPointer(NativeLibrary.GetExport(ucrt, "abs")));

        // Act
        var checkedResult = nativeAbs.Invoke(-77);
        var uncheckedResult = nativeAbs.InvokeUnchecked(-99);

        // Assert
        Assert.Equal(77, checkedResult);
        Assert.Equal(99, uncheckedResult);
    }

    [Fact]
    public void Invoke_FixedPinningAndByRefHotPath_ExecutesWithZeroGcAllocations()
    {
        // Arrange
        var inOutFn = FunctionPointerNativeTargets.CreateInOut();
        var process = FunctionPointerNativeTargets.CreatePinnedProcess();
        using var targetBuf = NativeBuffer.Allocate<int>(3);
        var prefix = Utf8String.FromString("Sharp");
        _ = RunAllHotPaths(inOutFn, process, targetBuf, prefix);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        var total = RunAllHotPaths(inOutFn, process, targetBuf, prefix);
        var after = GC.GetAllocatedBytesForCurrentThread();

        // Assert
        Assert.Equal(20, targetBuf[0]);
        Assert.Equal(30, targetBuf[1]);
        Assert.Equal(40, targetBuf[2]);
        Assert.Equal(107, total);
        Assert.Equal(0L, after - before);
    }

    [Fact]
    public unsafe void Invoke_GenericFunctionPointerStruct_MutatesTargetAndFormatsTypeArgument()
    {
        // Arrange
        var genericAcc = FunctionPointerNativeTargets.CreateIntAccumulator();
        Span<int> accStorage = stackalloc int[1];
        accStorage[0] = 100;

        // Act
        int result;
        fixed (int* pAcc = accStorage)
        {
            result = genericAcc.Invoke(25, Ptr.FromPointer(pAcc));
        }

        // Assert
        Assert.StartsWith("TestGenericTransformFn<Int32>(Int32 value, Ptr<Int32> accumulator) -> Int32 @ 0x", genericAcc.ToString(), StringComparison.Ordinal);
        Assert.Equal(125, result);
        Assert.Equal(125, accStorage[0]);
    }

    [Fact]
    public unsafe void Invoke_CustomPinnableAndIdentifierCollisions_ResolvesDefaultsAndRawPointerEquality()
    {
        // Arrange
        var collisionFn = FunctionPointerNativeTargets.CreateCollisionTarget();
        var slice = new TestCustomPinnableSlice(SingleElementBacking);
        var cell = 5;

        // Act
        var matchesRawPtr = FunctionPointerNativeTargets.EqualsCollisionTarget(collisionFn);
        var defaultPtrResult = collisionFn.Invoke(slice, 3);
        var explicitPtrResult = collisionFn.InvokeUnchecked(slice, 3, &cell);

        // Assert
        Assert.True(matchesRawPtr);
        Assert.Equal(130, defaultPtrResult);
        Assert.Equal(125, explicitPtrResult);
    }

    [Fact]
    public void Invoke_ImplicitPrivatePartialVoidMethod_ExecutesCheckedAndUncheckedPaths()
    {
        // Arrange
        var privFn = FunctionPointerNativeTargets.CreateImplicitPrivate();

        // Act
        var checkedValue = privFn.Call(useUnchecked: false);
        var uncheckedValue = privFn.Call(useUnchecked: true);

        // Assert
        Assert.Equal(42, checkedValue);
        Assert.Equal(42, uncheckedValue);
    }

    [Fact]
    public void Invoke_ParamsReadOnlySpan_PinsInlineVariadicArguments()
    {
        // Arrange
        var paramsFn = FunctionPointerNativeTargets.CreateParamsSpan();

        // Act
        var sum = paramsFn.Invoke(3, 10, 20, 30);

        // Assert
        Assert.Equal(60, sum);
    }

    [Fact]
    public void Invoke_NativeIntDefaultParameters_AppliesDefaultsInCheckedAndUncheckedCalls()
    {
        // Arrange
        var nintFn = FunctionPointerNativeTargets.CreateNativeIntDefaults();

        // Act
        var checkedDefault = nintFn.Invoke();
        var uncheckedDefault = nintFn.InvokeUnchecked();
        var uncheckedPartialOverride = nintFn.InvokeUnchecked(10);

        // Assert
        Assert.Equal((nint)37, checkedDefault);
        Assert.Equal((nint)37, uncheckedDefault);
        Assert.Equal((nint)52, uncheckedPartialOverride);
    }

    [Fact]
    public void Invoke_PublicFunctionPointerWithProtectedParameter_DispatchesThroughScopedWrapper()
    {
        // Arrange
        var protFn = TestProtectedScopeHost.PublicFnWithProtectedParam.CreateDefault();

        // Act
        var result = protFn.Call(23);

        // Assert
        Assert.Equal(46, result);
    }
}

internal static unsafe class FunctionPointerNativeTargets
{
    public static TestBinaryOpFn CreateAdd() => new(&Add);

    public static TestBinaryOpFn CreateMultiply() => TestBinaryOpFn.FromPointer(&Multiply);

    public static TestInOutCdeclFn CreateInOut() => TestInOutCdeclFn.FromPointer(&FastLeaf);

    public static TestPinnedProcessFn CreatePinnedProcess() => TestPinnedProcessFn.FromPointer(&PinnedProcess);

    public static TestGenericTransformFn<int> CreateIntAccumulator() => TestGenericTransformFn<int>.FromPointer(&AccumulateInt);

    public static TestCollisionAndModifiersFn CreateCollisionTarget() => new(&NativeCollisionTarget);

    public static bool EqualsCollisionTarget(TestCollisionAndModifiersFn fn) =>
        fn == &NativeCollisionTarget && !(fn != &NativeCollisionTarget);

    public static TestImplicitPrivateFn CreateImplicitPrivate() => new(&NativeWrite42);

    public static TestParamsSpanFn CreateParamsSpan() => new(&NativeSumParams);

    public static TestNativeIntDefaultsFn CreateNativeIntDefaults() => new(&NativeAddPtrInts);

    [UnmanagedCallersOnly]
    private static int Add(int a, int b) => a + b;

    [UnmanagedCallersOnly]
    private static int Multiply(int a, int b) => a * b;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int FastLeaf(int* input, int* doubled)
    {
        var v = *input;
        *doubled = v * 2;
        return v + 1;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static int PinnedProcess(
        int* weights,
        int weightCount,
        int* targetBuffer,
        byte* prefix,
        byte* suffix,
        int* writtenBytes)
    {
        var sum = 0;
        for (var i = 0; i < weightCount; i++)
        {
            sum += weights[i];
            targetBuffer[i] = weights[i] * 10;
        }

        var prefixLen = 0;
        if (prefix != null)
        {
            while (prefix[prefixLen] != 0)
            {
                prefixLen++;
            }
        }

        var suffixFirst = suffix != null ? suffix[0] : (byte)0;
        *writtenBytes = prefixLen + suffixFirst;
        return sum;
    }

    [UnmanagedCallersOnly]
    private static int AccumulateInt(int value, Ptr<int> acc)
    {
        acc.AsRef() += value;
        return acc.AsRef();
    }

    [UnmanagedCallersOnly]
    private static int NativeCollisionTarget(int* firstElem, int dblUnderscore, int* optPtr, int throwName, int unsafeName, int evt)
    {
        var ptrVal = optPtr != null ? *optPtr : 10;
        return *firstElem + dblUnderscore + ptrVal + throwName + unsafeName + evt;
    }

    [UnmanagedCallersOnly]
    private static void NativeWrite42(int* sum) => *sum = 42;

    [UnmanagedCallersOnly]
    private static int NativeSumParams(int count, int* items)
    {
        var acc = 0;
        for (var i = 0; i < count; i++)
        {
            acc += items[i];
        }

        return acc;
    }

    [UnmanagedCallersOnly]
    private static nint NativeAddPtrInts(nint a, nuint b) => a + (nint)b;
}
