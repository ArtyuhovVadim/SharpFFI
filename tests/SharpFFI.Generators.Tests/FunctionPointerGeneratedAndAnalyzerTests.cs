using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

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
    unsafe partial void Invoke(int* sum);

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
    protected struct ProtectedPayload
    {
        public int Value;
    }

    [FunctionPointer]
    public readonly partial struct PublicFnWithProtectedParam
    {
        private partial int Invoke(ProtectedPayload payload);

        public static unsafe PublicFnWithProtectedParam CreateDefault()
        {
            [UnmanagedCallersOnly]
            static int DoublePayload(ProtectedPayload p) => p.Value * 2;

            return FromPointer(&DoublePayload);
        }

        public int Call(int x) => Invoke(new ProtectedPayload { Value = x });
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

internal static unsafe class FunctionPointerNativeTargets
{
    [UnmanagedCallersOnly]
    public static int Add(int a, int b) => a + b;

    [UnmanagedCallersOnly]
    public static int Multiply(int a, int b) => a * b;

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static int FastLeaf(int* input, int* doubled)
    {
        var v = *input;
        *doubled = v * 2;
        return v + 1;
    }

    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    public static int PinnedProcess(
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
    public static int AccumulateInt(int value, Ptr<int> acc)
    {
        acc.AsRef() += value;
        return acc.AsRef();
    }

    public static TestBinaryOpFn CreateAdd() => new(&Add);

    public static TestBinaryOpFn CreateMultiply() => TestBinaryOpFn.FromPointer(&Multiply);

    public static TestInOutCdeclFn CreateInOut() => TestInOutCdeclFn.FromPointer(&FastLeaf);

    public static TestPinnedProcessFn CreatePinnedProcess() => TestPinnedProcessFn.FromPointer(&PinnedProcess);

    public static TestGenericTransformFn<int> CreateIntAccumulator() => TestGenericTransformFn<int>.FromPointer(&AccumulateInt);
}

public partial class FunctionPointerGeneratedAndAnalyzerTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial TestBinaryOpFn MockLibraryImportSignature(
        TestBinaryOpFn byValue,
        ref TestBinaryOpFn byRef,
        out TestBinaryOpFn byOut,
        Span<TestBinaryOpFn> spanOfFnPtrs,
        TestGenericTransformFn<int> genericByValue);

    [Fact]
    public void PureFunctionPointer_WorksInSpansInlineBuffersOperatorsAndNullChecks_WithoutUnsafeAtCallSite()
    {
        static bool LessThan<T>(T a, T b) where T : IComparisonOperators<T, T, bool> => a < b;

        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<TestBinaryOpFn>());

        var nullFn = TestBinaryOpFn.Null;
        Assert.True(nullFn.IsNull);
        Assert.True(!nullFn);
        Assert.False(nullFn ? true : false);
        Assert.Equal(Ptr.Null, nullFn.Address);
        Assert.Equal("TestBinaryOpFn(int left, int right) -> int @ 0x0", nullFn.ToString());
        Assert.Throws<NullReferenceException>(() => nullFn.Invoke(1, 2));

        var add = FunctionPointerNativeTargets.CreateAdd();
        var mul = FunctionPointerNativeTargets.CreateMultiply();

        Assert.False(add.IsNull);
        Assert.True(add ? true : false);
        Assert.Equal(15, add.Invoke(5));
        Assert.Equal(12, add.Invoke(5, 7));
        Assert.Equal(35, mul.InvokeUnchecked(5, 7));

        var table = new InlineBuffer4<TestBinaryOpFn>();
        Span<TestBinaryOpFn> span = table;
        span[0] = add;
        span[1] = mul;
        Assert.Equal(9, span[0].Invoke(4, 5));
        Assert.Equal(20, span[1].Invoke(4, 5));

        var roundtrip = (TestBinaryOpFn)(Ptr)add;
        Assert.Equal(add, roundtrip);
        Assert.True(add == roundtrip);
        Assert.True(add != mul);
        Assert.Equal(add.GetHashCode(), roundtrip.GetHashCode());

        var min = LessThan(add, mul) ? add : mul;
        var max = LessThan(add, mul) ? mul : add;
        Assert.True(min.CompareTo(max) < 0);
        Assert.True(max > min);

        Span<char> chars = stackalloc char[128];
        Assert.True(add.TryFormat(chars, out var cw));
        Assert.Equal(add.ToString(), new string(chars[..cw]));

        Span<byte> utf8 = stackalloc byte[128];
        Assert.True(add.TryFormat(utf8, out var bw));
        Assert.Equal(add.ToString(), Encoding.UTF8.GetString(utf8[..bw]));
    }

    [Fact]
    public void FixedPinningSuppressGcTransitionAndGenericPointers_ExecuteWithZeroGcAllocations()
    {
        var inOutFn = FunctionPointerNativeTargets.CreateInOut();
        var x = 21;
        Assert.Equal(22, inOutFn.Invoke(in x, out var doubled));
        Assert.Equal(42, doubled);

        if (OperatingSystem.IsWindows())
        {
            var ucrt = NativeLibrary.Load("ucrtbase");
            var nativeAbs = TestNativeAbsSuppressGcFn.FromPointer(Ptr.FromPointer(NativeLibrary.GetExport(ucrt, "abs")));
            Assert.Equal(77, nativeAbs.Invoke(-77));
            Assert.Equal(99, nativeAbs.InvokeUnchecked(-99));
        }

        var process = FunctionPointerNativeTargets.CreatePinnedProcess();
        var genericAcc = FunctionPointerNativeTargets.CreateIntAccumulator();

        using var targetBuf = NativeBuffer.Allocate<int>(3);
        var prefix = Utf8String.FromString("Sharp");

        [MethodImpl(MethodImplOptions.NoInlining)]
        static int RunAllHotPaths(
            TestInOutCdeclFn leaf,
            TestPinnedProcessFn proc,
            NativeBuffer<int> buf,
            Utf8String pref)
        {
            Span<int> weights = stackalloc int[3];
            weights[0] = 2;
            weights[1] = 3;
            weights[2] = 4;

            var suffix = ReadOnlyUtf8StringView.FromUtf8Span("A"u8); // 'A' == 65
            var sum = proc.Invoke(weights, weights.Length, buf, pref, suffix, out var bytes);
            var leafRes = leaf.InvokeUnchecked(in sum, out var dbl);
            return sum + bytes + leafRes + dbl;
        }

        _ = RunAllHotPaths(inOutFn, process, targetBuf, prefix);
        Assert.Equal(20, targetBuf[0]);
        Assert.Equal(30, targetBuf[1]);
        Assert.Equal(40, targetBuf[2]);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var total = RunAllHotPaths(inOutFn, process, targetBuf, prefix);
        var after = GC.GetAllocatedBytesForCurrentThread();

        // sum=9, bytes=5+65=70, leafRes=10, dbl=18 -> 9+70+10+18 = 107
        Assert.Equal(107, total);
        Assert.Equal(0L, after - before);

        Assert.StartsWith("TestGenericTransformFn<Int32>(Int32 value, Ptr<Int32> accumulator) -> Int32 @ 0x", genericAcc.ToString());
        Span<int> accStorage = stackalloc int[1];
        accStorage[0] = 100;
        unsafe
        {
            fixed (int* pAcc = accStorage)
            {
                Assert.Equal(125, genericAcc.Invoke(25, Ptr.FromPointer(pAcc)));
            }
        }

        Assert.Equal(125, accStorage[0]);
    }

    [Fact]
    public async Task Analyzer_ReportsEnvironmentAndSignatureDiagnostics_AndGeneratorSkipsSafely()
    {
        const string badEnvSource = """
            using SharpFFI.Primitives.Annotations;

            namespace BadEnvNs;

            [FunctionPointer]
            public readonly partial struct MyCallback
            {
                public partial int Invoke(int x);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var badEnvComp = CreateCompilation(badEnvSource, allowUnsafe: false);
        var badEnvDiags = await badEnvComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);

        Assert.Contains(badEnvDiags, static d => d.Id == "FFI0023");
        Assert.Contains(badEnvDiags, static d => d.Id == "FFI0024");

        GeneratorDriver badEnvDriver = CSharpGeneratorDriver.Create([new FunctionPointerGenerator().AsSourceGenerator()]);
        Assert.Empty(badEnvDriver.RunGenerators(badEnvComp, ct).GetRunResult().GeneratedTrees);

        const string badDefsSource = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public partial struct MissingReadonlyFn
            {
                public partial void Invoke();
            }

            [FunctionPointer]
            public readonly ref partial struct ForbiddenRefFn
            {
                public partial void Invoke();
            }

            [FunctionPointer]
            public readonly partial struct EmptyNoInvokeFn;

            [FunctionPointer]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct ManualFieldAndLayoutFn
            {
                public readonly nint ManualPtr;
                public partial void Invoke();
            }

            [FunctionPointer]
            public readonly partial struct StaticAndGenericInvokeFn
            {
                public static partial void Invoke<T>(T value);
            }

            [FunctionPointer]
            public readonly partial struct MultipleInvokeOverloadsFn
            {
                public partial void Invoke(int a);
                public partial void Invoke(int a, int b);
            }

            [FunctionPointer]
            public readonly partial struct UnsupportedParamFn
            {
                public partial void Invoke(object unmarshalled);
            }

            public struct Int128Holder
            {
                public System.Int128 Value;
            }

            public unsafe struct PointerThenByValueInt128
            {
                public Int128Holder* PtrFirst;
                public Int128Holder EmbeddedSecond;
            }

            [FunctionPointer]
            public readonly partial struct SneakyInt128ByValueFn
            {
                public partial void Invoke(PointerThenByValueInt128 arg);
            }
            """;

        var diags = await GetAnalyzerDiagnosticsAsync(badDefsSource);

        Assert.Contains(diags, static d => d.Id == "FFI0003"); // MissingReadonlyFn
        Assert.Contains(diags, static d => d.Id == "FFI0002"); // ForbiddenRefFn
        Assert.Equal(2, diags.Count(static d => d.Id == "FFI0026")); // [StructLayout] + ManualPtr
        Assert.Equal(5, diags.Count(static d => d.Id == "FFI0027")); // EmptyNoInvokeFn (1) + static + generic (2) + 2 duplicate overloads (2)
        Assert.Equal(2, diags.Count(static d => d.Id == "FFI0025")); // object unmarshalled + PointerThenByValueInt128

        Assert.Empty(RunGenerators(badDefsSource, new FunctionPointerGenerator()).GeneratedTrees);
    }

    [Fact]
    public unsafe void CustomPinnableCollisionsModifiersParamsAndFormattingEdgeCases_WorkEndToEnd()
    {
        [UnmanagedCallersOnly]
        static int NativeCollisionTarget(int* firstElem, int dblUnderscore, int* optPtr, int throwName, int unsafeName, int evt)
        {
            var ptrVal = optPtr != null ? *optPtr : 10;
            return *firstElem + dblUnderscore + ptrVal + throwName + unsafeName + evt;
        }

        [UnmanagedCallersOnly]
        static void NativeWrite42(int* sum) => *sum = 42;

        [UnmanagedCallersOnly]
        static int NativeSumParams(int count, int* items)
        {
            var acc = 0;
            for (var i = 0; i < count; i++)
            {
                acc += items[i];
            }

            return acc;
        }

        // 1. Custom GetPinnableReference() struct + variable collision torture + pointer default null + InvokeUnchecked defaults
        var collisionFn = new TestCollisionAndModifiersFn(&NativeCollisionTarget);
        Assert.True(collisionFn == &NativeCollisionTarget);
        Assert.False(collisionFn != &NativeCollisionTarget);

        var slice = new TestCustomPinnableSlice([100]);
        Assert.Equal(130, collisionFn.Invoke(slice, 3)); // 100 + 3 + 10 (optPtr == null) + 4 + 6 + 7 = 130
        var cell = 5;
        Assert.Equal(125, collisionFn.InvokeUnchecked(slice, 3, &cell)); // 100 + 3 + 5 + 4 + 6 + 7 = 125

        // 2. Implicit private partial void Invoke + params ReadOnlySpan<int>
        var privFn = new TestImplicitPrivateFn(&NativeWrite42);
        Assert.Equal(42, privFn.Call(useUnchecked: false));
        Assert.Equal(42, privFn.Call(useUnchecked: true));

        var paramsFn = new TestParamsSpanFn(&NativeSumParams);
        Assert.Equal(60, paramsFn.Invoke(3, 10, 20, 30));

        // 3. Nested type inside generic outer ToString() + small TryFormat buffer + "X" format
        var nestedNull = TestGenericOuter<int>.NodeFn.Null;
        Assert.Equal("NodeFn(NestedNode node) -> NestedNode @ 0x0", nestedNull.ToString());

        Span<char> tinyChars = stackalloc char[4];
        Assert.False(collisionFn.TryFormat(tinyChars, out var tinyCw));
        Assert.Equal(0, tinyCw);

        Span<byte> tinyUtf8 = stackalloc byte[4];
        Assert.False(collisionFn.TryFormat(tinyUtf8, out var tinyBw));
        Assert.Equal(0, tinyBw);

        var hexOnly = collisionFn.ToString("X");
        Assert.Equal(((nuint)collisionFn.Address).ToString("X"), hexOnly);

        // 4. nint / nuint default parameters in Invoke and InvokeUnchecked + protected nested parameter accessibility
        [UnmanagedCallersOnly]
        static nint NativeAddPtrInts(nint a, nuint b) => a + (nint)b;

        var nintFn = new TestNativeIntDefaultsFn(&NativeAddPtrInts);
        Assert.Equal((nint)37, nintFn.Invoke());
        Assert.Equal((nint)37, nintFn.InvokeUnchecked());
        Assert.Equal((nint)52, nintFn.InvokeUnchecked(10));

        var protFn = TestProtectedScopeHost.PublicFnWithProtectedParam.CreateDefault();
        Assert.Equal(46, protFn.Call(23));
    }

    [Fact]
    public void CheckedOverflowContext_HighBitAddressesDoNotThrowOverflowException()
    {
        const string checkedSource = """
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace CheckedNs;

            [FunctionPointer]
            public readonly partial struct CheckedFn
            {
                public partial int Invoke(int x);
            }

            public static class CheckedProbe
            {
                public static bool VerifyHighBitAddress()
                {
                    nuint high = ((nuint)1 << (System.Runtime.CompilerServices.Unsafe.SizeOf<nuint>() * 8 - 1)) | 0x12345u;
                    nint signedHigh = unchecked((nint)high);
                    var ptrFromSigned = Ptr.FromPointer(signedHigh);
                    var ptrFromUnsigned = Ptr.FromPointer(high);

                    var fn1 = CheckedFn.FromPointer(ptrFromSigned);
                    var fn2 = new CheckedFn(ptrFromUnsigned);
                    var castBack = (Ptr)fn1;
                    var castFrom = (CheckedFn)ptrFromSigned;

                    return !fn1.IsNull &&
                           fn1 == fn2 &&
                           fn1 == castFrom &&
                           fn1.Equals(fn2) &&
                           fn1.GetHashCode() == fn2.GetHashCode() &&
                           fn1.Address == ptrFromSigned &&
                           castBack == ptrFromUnsigned;
                }
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var baseComp = CSharpCompilation.Create(
            "CheckedTestAsm",
            [CSharpSyntaxTree.ParseText(checkedSource, cancellationToken: ct)],
            References,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                allowUnsafe: true,
                checkOverflow: true,
                nullableContextOptions: NullableContextOptions.Enable));

        GeneratorDriver driver = CSharpGeneratorDriver.Create([new FunctionPointerGenerator().AsSourceGenerator()]);
        driver.RunGeneratorsAndUpdateCompilation(baseComp, out var updatedComp, out var genDiags, ct);
        Assert.Empty(genDiags);

        using var pe = new MemoryStream();
        var emit = updatedComp.Emit(pe, cancellationToken: ct);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));

        var asm = Assembly.Load(pe.ToArray());
        var ok = (bool)asm.GetType("CheckedNs.CheckedProbe")!.GetMethod("VerifyHighBitAddress")!.Invoke(null, null)!;
        Assert.True(ok);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesFunctionPointerGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct StepFn
            {
                public partial int Invoke(float dt);
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct StepFn
            {
                public partial int Invoke(float dt);
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<FunctionPointerGenerator>(initialSource, updatedSource);
    }
}
