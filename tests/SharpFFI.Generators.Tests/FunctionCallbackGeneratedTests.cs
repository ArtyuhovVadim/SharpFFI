using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Generators.Tests;

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct TestCallbackByRefMathFn
{
    public partial int Invoke(in int input, ref int accumulator, out int product);
}

[FunctionCallback<TestCallbackByRefMathFn>]
public readonly partial struct TestByRefMathCallback
{
    public static int Invoke(in int input, ref int accumulator, out int product)
    {
        accumulator += input;
        product = input * accumulator;
        return accumulator;
    }
}

[FunctionPointer]
public readonly partial struct TestCallbackClampFn<T> where T : unmanaged
{
    public partial T Invoke(T value, in T min, in T max);
}

[FunctionCallback<TestCallbackClampFn<int>>]
[FunctionCallback<TestCallbackClampFn<double>>]
public readonly partial struct TestGenericClampCallback
{
    public static T Invoke<T>(T value, in T min, in T max) where T : unmanaged, IComparable<T> => value switch
    {
        _ when value.CompareTo(min) < 0 => min,
        _ when value.CompareTo(max) > 0 => max,
        _ => value
    };
}

public interface ITestAccumulatorState
{
    int Add(int delta);
}

public sealed class TestCallbackAccumulatorState : ITestAccumulatorState
{
    public int Total;

    public int Add(int delta)
    {
        Total += delta;
        return Total;
    }
}

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct TestGcHandleEventFn<TState> where TState : class
{
    public partial int Invoke(GCHandle<TState> userData, int __p0);
}

[FunctionCallback<TestGcHandleEventFn<TestCallbackAccumulatorState>>]
public readonly partial struct TestTypedGcHandleCallback
{
    public static int Invoke<TState>(GCHandle<TState> userData, int __p0) where TState : class, ITestAccumulatorState =>
        userData.Target.Add(__p0);
}

[Handle<uint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct TestCallbackEntityId;

[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
public readonly partial struct TestEntityCompareStdcallFn<T> where T : unmanaged
{
    public partial int Invoke(in T left, in T right);
}

[FunctionCallback<TestEntityCompareStdcallFn<TestCallbackEntityId>>]
public readonly partial struct TestSameAssemblyGeneratedHandleComparer
{
    public static int Invoke<T>(in T left, in T right) where T : IComparable<T> =>
        left.CompareTo(right);
}

[FunctionCallback<TestCallbackClampFn<int>>]
public readonly partial struct TestMultiPartClampCallback;

[FunctionCallback<TestCallbackClampFn<float>>]
public readonly partial struct TestMultiPartClampCallback
{
    public static T Invoke<T>(T value, in T min, in T max) where T : unmanaged, IComparable<T> => value switch
    {
        _ when value.CompareTo(min) < 0 => min,
        _ when value.CompareTo(max) > 0 => max,
        _ => value
    };
}

public static partial class TestPrivateParamInteropHost
{
    public static int RoundTrip(int x)
    {
        PublicSecretFn fn = SiblingSecretCallback.Instance;
        return fn.Execute(x);
    }

    [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
    public readonly partial struct PublicSecretFn
    {
        public int Execute(int x) => Invoke(new PrivatePacket { Value = x });

        private partial int Invoke(PrivatePacket packet);
    }

    private struct PrivatePacket
    {
        public int Value;
    }

    [FunctionCallback<PublicSecretFn>]
    private readonly partial struct SiblingSecretCallback
    {
        private static int Invoke(PrivatePacket packet) => packet.Value * 3;
    }
}

public sealed class FunctionCallbackGeneratedTests
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunHotLoop(TestCallbackByRefMathFn math, TestCallbackClampFn<int> clamp)
    {
        var accLocal = 1;
        var min = 0;
        var max = 50;
        for (var i = 1; i <= 8; i++)
        {
            _ = math.InvokeUnchecked(in i, ref accLocal, out var p);
            accLocal = clamp.InvokeUnchecked(p, in min, in max);
        }

        return accLocal;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int DispatchEvents(
        TestGcHandleEventFn<TestCallbackAccumulatorState> fn,
        GCHandle<TestCallbackAccumulatorState> handle)
    {
        _ = fn.Invoke(handle, 10);
        return fn.InvokeUnchecked(handle, 32);
    }

    [Fact]
    public void ImplicitConversion_ByRefMathCallback_DispatchesAndMutatesByRefArguments()
    {
        // Arrange
        TestCallbackByRefMathFn mathFn = TestByRefMathCallback.Instance;
        var input = 5;
        var accumulator = 10;

        // Act
        var result = mathFn.Invoke(in input, ref accumulator, out var product);

        // Assert
        Assert.False(mathFn.IsNull);
        Assert.Equal(15, result);
        Assert.Equal(15, accumulator);
        Assert.Equal(75, product);
    }

    [Fact]
    public void GenericInvoke_MultipleCallbackSpecializations_DispatchesEachTargetType()
    {
        // Arrange
        TestCallbackClampFn<int> clampInt = new TestGenericClampCallback();
        TestCallbackClampFn<double> clampDouble = TestGenericClampCallback.Instance;

        // Act
        var belowMin = clampInt.Invoke(3, 10, 20);
        var inRange = clampInt.Invoke(15, 10, 20);
        var aboveMax = clampInt.Invoke(99, 10, 20);
        var clampedDouble = clampDouble.Invoke(9.9, 0.5, 1.5);

        // Assert
        Assert.Equal(10, belowMin);
        Assert.Equal(15, inRange);
        Assert.Equal(20, aboveMax);
        Assert.Equal(1.5, clampedDouble);
    }

    [Fact]
    public void InvokeUnchecked_ByRefAndGenericCallbacksInLoop_ExecutesWithZeroGcAllocations()
    {
        // Arrange
        TestCallbackByRefMathFn mathFn = TestByRefMathCallback.Instance;
        TestCallbackClampFn<int> clampInt = TestGenericClampCallback.Instance;
        _ = RunHotLoop(mathFn, clampInt);

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        var finalVal = RunHotLoop(mathFn, clampInt);
        var after = GC.GetAllocatedBytesForCurrentThread();

        // Assert
        Assert.Equal(50, finalVal);
        Assert.Equal(0L, after - before);
    }

    [Fact]
    public void Invoke_TypedGcHandleCallback_UpdatesManagedTargetWithZeroGcAllocations()
    {
        // Arrange
        var state = new TestCallbackAccumulatorState();
        using var handle = new GCHandle<TestCallbackAccumulatorState>(state);
        TestGcHandleEventFn<TestCallbackAccumulatorState> eventFn = TestTypedGcHandleCallback.Instance;
        _ = DispatchEvents(eventFn, handle);
        state.Total = 0;

        // Act
        var before = GC.GetAllocatedBytesForCurrentThread();
        var total = DispatchEvents(eventFn, handle);
        var after = GC.GetAllocatedBytesForCurrentThread();

        // Assert
        Assert.Equal(42, total);
        Assert.Equal(42, state.Total);
        Assert.Equal(0L, after - before);
    }

    [Fact]
    public void Invoke_SameAssemblyGeneratedHandleCallback_SatisfiesIComparableConstraint()
    {
        // Arrange
        TestEntityCompareStdcallFn<TestCallbackEntityId> entityCmp = TestSameAssemblyGeneratedHandleComparer.Instance;
        var e1 = new TestCallbackEntityId(10);
        var e2 = new TestCallbackEntityId(25);

        // Act
        var comparison = entityCmp.Invoke(in e1, in e2);

        // Assert
        Assert.True(comparison < 0);
    }

    [Fact]
    public void EqualityHashCodeAndToString_StatelessCallbackStruct_BehaveAsSingletonMarker()
    {
        // Arrange
        var cbA = TestSameAssemblyGeneratedHandleComparer.Instance;
        var cbB = new TestSameAssemblyGeneratedHandleComparer();

        // Act
        var opEqual = cbA == cbB;
        var opNotEqual = cbA != cbB;

        // Assert
        Assert.True(opEqual);
        Assert.False(opNotEqual);
        Assert.True(cbA.Equals(cbB));
        Assert.True(cbA.Equals((object)cbB));
        Assert.False(cbA.Equals(null));
        Assert.Equal(0, cbA.GetHashCode());
        Assert.Equal("TestSameAssemblyGeneratedHandleComparer", cbA.ToString());
    }

    [Fact]
    public void MultiPartPartialDeclarations_AttributesSplitAcrossParts_SpecializeAllTargets()
    {
        // Arrange
        TestCallbackClampFn<int> multiInt = TestMultiPartClampCallback.Instance;
        TestCallbackClampFn<float> multiFloat = TestMultiPartClampCallback.Instance;

        // Act
        var clampedInt = multiInt.Invoke(2, 10, 20);
        var clampedFloat = multiFloat.Invoke(9.0f, 1.0f, 5.5f);

        // Assert
        Assert.Equal(10, clampedInt);
        Assert.Equal(5.5f, clampedFloat);
    }

    [Fact]
    public void PrivateSignatureParameter_SiblingCallbackAndFunctionPointer_RoundTripsViaUntypedPtrCtor()
    {
        // Arrange
        const int input = 14;

        // Act
        var result = TestPrivateParamInteropHost.RoundTrip(input);

        // Assert
        Assert.Equal(42, result);
    }
}
