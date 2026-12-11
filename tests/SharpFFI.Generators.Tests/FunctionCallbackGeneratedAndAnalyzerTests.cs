using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives.Annotations;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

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
    public static T Invoke<T>(T value, in T min, in T max) where T : unmanaged, IComparable<T>
    {
        if (value.CompareTo(min) < 0)
        {
            return min;
        }

        if (value.CompareTo(max) > 0)
        {
            return max;
        }

        return value;
    }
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
    private struct PrivatePacket
    {
        public int Value;
    }

    [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
    public readonly partial struct PublicSecretFn
    {
        private partial int Invoke(PrivatePacket packet);

        public int Execute(int x) => Invoke(new PrivatePacket { Value = x });
    }

    [FunctionCallback<PublicSecretFn>]
    private readonly partial struct SiblingSecretCallback
    {
        private static int Invoke(PrivatePacket packet) => packet.Value * 3;
    }

    public static int RoundTrip(int x)
    {
        PublicSecretFn fn = SiblingSecretCallback.Instance;
        return fn.Execute(x);
    }
}

public class FunctionCallbackGeneratedAndAnalyzerTests
{
    [Fact]
    public void BlittableAndGenericCallbacks_ExecuteWithoutUnsafeAndWithZeroGcAllocations()
    {
        TestCallbackByRefMathFn mathFn = TestByRefMathCallback.Instance;
        Assert.False(mathFn.IsNull);

        var x = 5;
        var acc = 10;
        var res = mathFn.Invoke(in x, ref acc, out var prod);
        Assert.Equal(15, res);
        Assert.Equal(15, acc);
        Assert.Equal(75, prod);

        TestCallbackClampFn<int> clampInt = new TestGenericClampCallback();
        TestCallbackClampFn<double> clampDouble = TestGenericClampCallback.Instance;

        Assert.Equal(10, clampInt.Invoke(3, 10, 20));
        Assert.Equal(15, clampInt.Invoke(15, 10, 20));
        Assert.Equal(20, clampInt.Invoke(99, 10, 20));
        Assert.Equal(1.5, clampDouble.Invoke(9.9, 0.5, 1.5));

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int RunHotLoop(TestCallbackByRefMathFn math, TestCallbackClampFn<int> clamp)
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

        _ = RunHotLoop(mathFn, clampInt);
        var before = GC.GetAllocatedBytesForCurrentThread();
        var finalVal = RunHotLoop(mathFn, clampInt);
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(50, finalVal);
        Assert.Equal(0L, after - before);
    }

    [Fact]
    public void TypedGcHandleAndSameAssemblyHandleCallbacks_ExecuteWithZeroGcAllocations()
    {
        var state = new TestCallbackAccumulatorState();
        using var handle = new GCHandle<TestCallbackAccumulatorState>(state);
        TestGcHandleEventFn<TestCallbackAccumulatorState> eventFn = TestTypedGcHandleCallback.Instance;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int DispatchEvents(TestGcHandleEventFn<TestCallbackAccumulatorState> fn, GCHandle<TestCallbackAccumulatorState> h)
        {
            _ = fn.Invoke(h, 10);
            return fn.InvokeUnchecked(h, 32);
        }

        _ = DispatchEvents(eventFn, handle);
        state.Total = 0;

        var before = GC.GetAllocatedBytesForCurrentThread();
        var total = DispatchEvents(eventFn, handle);
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(42, total);
        Assert.Equal(42, state.Total);
        Assert.Equal(0L, after - before);

        TestEntityCompareStdcallFn<TestCallbackEntityId> entityCmp = TestSameAssemblyGeneratedHandleComparer.Instance;
        var e1 = new TestCallbackEntityId(10);
        var e2 = new TestCallbackEntityId(25);
        Assert.True(entityCmp.Invoke(in e1, in e2) < 0);

        var cbA = TestSameAssemblyGeneratedHandleComparer.Instance;
        var cbB = new TestSameAssemblyGeneratedHandleComparer();
        Assert.True(cbA == cbB);
        Assert.False(cbA != cbB);
        Assert.True(cbA.Equals(cbB));
        Assert.True(cbA.Equals((object)cbB));
        Assert.Equal(0, cbA.GetHashCode());
        Assert.Equal("TestSameAssemblyGeneratedHandleComparer", cbA.ToString());

        // Multi-part partial [FunctionCallback] declarations + sibling private-ctor fallback
        TestCallbackClampFn<int> multiInt = TestMultiPartClampCallback.Instance;
        TestCallbackClampFn<float> multiFloat = TestMultiPartClampCallback.Instance;
        Assert.Equal(10, multiInt.Invoke(2, 10, 20));
        Assert.Equal(5.5f, multiFloat.Invoke(9.0f, 1.0f, 5.5f));
        Assert.Equal(42, TestPrivateParamInteropHost.RoundTrip(14));
    }

    [Fact]
    public async Task CrossAssemblyFunctionPointerTarget_WorksWhenConditionalAttributeIsStripped()
    {
        var ct = TestContext.Current.CancellationToken;

        const string librarySource = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace ExternalLib;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct ExternalStepFn
            {
                public partial int Invoke(in int current, int delta);
            }

            internal struct ExternalInternalPayload
            {
                public int Secret;
            }

            [FunctionPointer]
            public readonly partial struct ExternalHiddenInvokeFn
            {
                internal partial int Invoke(ExternalInternalPayload secret);
            }
            """;

        var libComp = CreateCompilation(librarySource);
        GeneratorDriver libDriver = CSharpGeneratorDriver.Create([new FunctionPointerGenerator().AsSourceGenerator()]);
        libDriver.RunGeneratorsAndUpdateCompilation(libComp, out var updatedLibComp, out var libGenDiags, ct);
        Assert.Empty(libGenDiags);

        using var peStream = new MemoryStream();
        var emitResult = updatedLibComp.Emit(peStream, cancellationToken: ct);
        Assert.True(emitResult.Success);
        peStream.Position = 0;
        var libRef = MetadataReference.CreateFromStream(peStream);

        const string consumerSource = """
            using ExternalLib;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace AppConsumer;

            [FunctionCallback<ExternalStepFn>]
            public readonly partial struct MyStepCallback
            {
                public static int Invoke(in int current, int delta) => current + delta;
            }
            """;

        var consumerComp = CSharpCompilation.Create(
            assemblyName: "ConsumerAssembly",
            syntaxTrees: [CSharpSyntaxTree.ParseText(consumerSource, cancellationToken: ct)],
            references: [.. References, libRef],
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: true,
                nullableContextOptions: NullableContextOptions.Enable));

        var analyzerDiags = await consumerComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Empty(analyzerDiags);

        GeneratorDriver consumerDriver = CSharpGeneratorDriver.Create([new FunctionCallbackGenerator().AsSourceGenerator()]);
        consumerDriver.RunGeneratorsAndUpdateCompilation(consumerComp, out var finalConsumerComp, out var genDiags, ct);
        Assert.Empty(genDiags);
        Assert.Empty(finalConsumerComp.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));

        const string invalidHiddenConsumerSource = """
            using ExternalLib;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace AppConsumer;

            [FunctionCallback<ExternalHiddenInvokeFn>]
            public readonly partial struct BadHiddenTargetCallback
            {
                public static int Invoke(int secret) => secret;
            }
            """;

        var invalidConsumerComp = CSharpCompilation.Create(
            assemblyName: "InvalidConsumerAssembly",
            syntaxTrees: [CSharpSyntaxTree.ParseText(invalidHiddenConsumerSource, cancellationToken: ct)],
            references: [.. References, libRef],
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: true,
                nullableContextOptions: NullableContextOptions.Enable));

        var invalidDiags = await invalidConsumerComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Contains(invalidDiags, static d => d.Id == "FFI0029");

        GeneratorDriver invalidDriver = CSharpGeneratorDriver.Create([new FunctionCallbackGenerator().AsSourceGenerator()]);
        Assert.Empty(invalidDriver.RunGenerators(invalidConsumerComp, ct).GetRunResult().GeneratedTrees);
    }

    [Fact]
    public async Task Analyzer_ReportsCallbackDiagnostics_AndGeneratorSkipsSafely()
    {
        var ct = TestContext.Current.CancellationToken;

        const string badEnvSource = """
            using SharpFFI.Primitives.Annotations;

            namespace BadCallbackEnvNs;

            [FunctionPointer]
            public readonly partial struct FnA
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer]
            public readonly partial struct FnB
            {
                public partial float Invoke(float x);
            }

            [FunctionCallback<FnA>]
            [FunctionCallback<FnB>]
            public readonly partial struct MultiCallback
            {
                public static T Invoke<T>(T x) => x;
            }
            """;

        var badEnvComp = CreateCompilation(badEnvSource, allowUnsafe: false);
        var badEnvDiags = await badEnvComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);

        Assert.Equal(3, badEnvDiags.Count(static d => d.Id == "FFI0023"));
        Assert.Equal(3, badEnvDiags.Count(static d => d.Id == "FFI0024"));

        const string badDefsSource = """
            using System;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Utf8;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            public readonly struct PlainNotFnPtr
            {
                public readonly int X;
            }

            public readonly struct UncomparableItem
            {
                public readonly int Value;
            }

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer]
            public readonly partial struct UncomparableFn
            {
                public partial int Invoke(UncomparableItem a, UncomparableItem b);
            }

            [FunctionPointer(SuppressGCTransition = true)]
            public readonly partial struct SuppressGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer]
            public readonly partial struct SpanParamFn
            {
                public partial void Invoke(ReadOnlySpan<int> items);
            }

            [FunctionPointer]
            public readonly partial struct OneWayUtf8StringFn
            {
                public partial void Invoke(Utf8String text);
            }

            [FunctionCallback<ValidIntFn>]
            public partial struct MissingReadonlyCb
            {
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct GenericStructCb<T>
            {
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct StatefulFieldCb
            {
                public readonly int Captured;
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<PlainNotFnPtr>]
            public readonly partial struct NonFnPtrTargetCb
            {
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<SuppressGcFn>]
            public readonly partial struct SuppressGcTargetCb
            {
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            [FunctionCallback<ValidIntFn>]
            public readonly partial struct DuplicateTargetCb
            {
                public static int Invoke(int x) => x;
            }

            [FunctionCallback<SpanParamFn>]
            public readonly partial struct UnsupportedSpanCb
            {
                public static void Invoke(ReadOnlySpan<int> items) { }
            }

            [FunctionCallback<OneWayUtf8StringFn>]
            public readonly partial struct UnsupportedUtf8StringCb
            {
                public static void Invoke(Utf8String text) { }
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct InstanceInvokeCb
            {
                public int Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct MismatchedSignatureCb
            {
                public static int Invoke(double wrongType) => 0;
            }

            [FunctionCallback<UncomparableFn>]
            public readonly partial struct UnsatisfiedConstraintCb
            {
                public static int Invoke<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b);
            }

            [FunctionPointer]
            internal readonly partial struct InternalOnlyFn
            {
                public partial void Invoke();
            }

            [FunctionCallback<InternalOnlyFn>]
            public readonly partial struct PublicCbTargetingInternalFn
            {
                public static void Invoke() { }
            }

            [FunctionPointer]
            public readonly partial struct VoidPtrFn
            {
                public unsafe partial void Invoke(void* raw);
            }

            [FunctionCallback<VoidPtrFn>]
            public readonly partial struct VoidUnificationCb
            {
                public static unsafe void Invoke<T>(T* ptr) where T : unmanaged { }
            }

            public partial class GenericOuter<T>
            {
                [FunctionCallback<ValidIntFn>]
                public readonly partial struct NestedInGenericCb
                {
                    public static int Invoke(int x) => x;
                }
            }

            [FunctionCallback<ValidIntFn>]
            file readonly partial struct FileLocalCb
            {
                public static int Invoke(int x) => x;
            }

            [Handle]
            [FunctionPointer]
            public readonly partial struct ConflictingNoCascadeStruct;

            [Handle<uint>]
            public readonly partial struct GeneratedHandleNotDisposable;

            [FunctionPointer]
            public readonly partial struct GeneratedHandleFn
            {
                public partial void Invoke(GeneratedHandleNotDisposable h);
            }

            [FunctionCallback<GeneratedHandleFn>]
            public readonly partial struct UnsatisfiedGeneratedConstraintCb
            {
                public static void Invoke<T>(T h) where T : IDisposable => h.Dispose();
            }

            public partial class ProtectedVsInternalHost
            {
                [FunctionPointer]
                protected readonly partial struct ProtectedOnlyFn
                {
                    public partial void Invoke();
                }

                [FunctionCallback<ProtectedOnlyFn>]
                internal readonly partial struct InternalCbTargetingProtectedFn
                {
                    public static void Invoke() { }
                }
            }
            """;

        var diags = await GetAnalyzerDiagnosticsAsync(badDefsSource);

        Assert.Contains(diags, static d => d.Id == "FFI0002"); // FileLocalCb ('file')
        Assert.Contains(diags, static d => d.Id == "FFI0003"); // MissingReadonlyCb
        Assert.Equal(2, diags.Count(static d => d.Id == "FFI0006")); // GenericStructCb<T> + GenericOuter<T>
        Assert.Single(diags, static d => d.Id == "FFI0007"); // ConflictingNoCascadeStruct (without cascading FFI0027!)
        Assert.DoesNotContain(diags, static d => d.Id == "FFI0027");
        Assert.Equal(2, diags.Count(static d => d.Id == "FFI0028")); // [StructLayout] + Captured
        Assert.Equal(5, diags.Count(static d => d.Id == "FFI0029")); // PlainNotFnPtr + SuppressGcFn + DuplicateTargetCb + PublicCbTargetingInternalFn + InternalCbTargetingProtectedFn
        Assert.Equal(2, diags.Count(static d => d.Id == "FFI0025")); // UnsupportedSpanCb + UnsupportedUtf8StringCb
        Assert.Equal(5, diags.Count(static d => d.Id == "FFI0030")); // InstanceInvokeCb + MismatchedSignatureCb + UnsatisfiedConstraintCb + VoidUnificationCb + UnsatisfiedGeneratedConstraintCb

        Assert.Empty(RunGenerators(badDefsSource, new FunctionCallbackGenerator()).GeneratedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesFunctionCallbackGeneration()
    {
        const string initialSource = """
            using System;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct CompareFn<T> where T : unmanaged
            {
                public partial int Invoke(in T a, in T b);
            }

            [FunctionCallback<CompareFn<int>>]
            [FunctionCallback<CompareFn<float>>]
            public readonly partial struct AscComparer
            {
                public static int Invoke<T>(in T a, in T b) where T : IComparable<T> => a.CompareTo(b);
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using System;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct CompareFn<T> where T : unmanaged
            {
                public partial int Invoke(in T a, in T b);
            }

            [FunctionCallback<CompareFn<int>>]
            [FunctionCallback<CompareFn<float>>]
            public readonly partial struct AscComparer
            {
                public static int Invoke<T>(in T a, in T b) where T : IComparable<T> => a.CompareTo(b);
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<FunctionCallbackGenerator>(initialSource, updatedSource);
    }
}
