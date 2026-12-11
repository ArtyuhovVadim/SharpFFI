using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Marshalling;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public class InteropMarshallingCoreTests
{
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    private static unsafe int NativeSumAndAsciiLen(int* data, int count, byte* utf8, int* outFirst)
    {
        var sum = 0;
        for (var i = 0; i < count; i++)
        {
            sum += data[i];
        }

        *outFirst = count > 0 ? data[0] : -1;

        var len = 0;
        if (utf8 != null)
        {
            while (utf8[len] != 0)
            {
                len++;
            }
        }

        return sum + len;
    }

    [UnmanagedCallersOnly]
    private static unsafe int NativeBufferArrayAndUtf16(int* buffer, int bufferCount, int* array, int arrayCount, char* utf16)
    {
        var total = 0;
        for (var i = 0; i < bufferCount; i++)
        {
            total += buffer[i];
        }

        for (var i = 0; i < arrayCount; i++)
        {
            total += array[i];
        }

        if (utf16 != null)
        {
            while (*utf16 != 0)
            {
                total++;
                utf16++;
            }
        }

        return total;
    }

    [Fact]
    public void RequireAllowUnsafeAndDisableRuntimeMarshalling_ValidatesCompilation()
    {
        const string sourceWithoutAttr = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public readonly partial struct TestPtr;
            """;

        const string sourceWithAttr = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [Handle]
            public readonly partial struct TestPtr;
            """;

        var rule = new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute")
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword)
            .RequireAllowUnsafe()
            .RequireDisableRuntimeMarshalling();

        var unsafeOffComp = CreateCompilation(sourceWithoutAttr, allowUnsafe: false);
        Assert.False(AttributeRule.HasDisableRuntimeMarshalling(unsafeOffComp));
        Assert.False(rule.IsCompilationValid(unsafeOffComp));

        var unsafeOnNoAttrComp = CreateCompilation(sourceWithoutAttr, allowUnsafe: true);
        Assert.False(rule.IsCompilationValid(unsafeOnNoAttrComp));

        var validComp = CreateCompilation(sourceWithAttr, allowUnsafe: true);
        Assert.True(AttributeRule.HasDisableRuntimeMarshalling(validComp));
        Assert.True(rule.IsCompilationValid(validComp));
        Assert.False(rule.IsCompilationValid(CreateCompilation(sourceWithAttr, allowUnsafe: false)));
    }

    [Fact]
    public unsafe void ResolverAndEmitter_EndToEndExecution_HandlesBlittableByRefAndFixedPinning()
    {
        const string signaturesSource = """
            using System;
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Utf8;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace StubProbeNs;

            public static partial class Signatures
            {
                public static partial int PurePtrSpan(PtrSpan<int> unmanagedWithGetPinnable);

                public static partial int SumAndAsciiLen(
                    scoped ReadOnlySpan<int> data,
                    int count,
                    Utf8String label,
                    out int firstElement);

                public static partial int BufferArrayAndUtf16(
                    NativeBuffer<int> buffer,
                    int bufferCount,
                    int[] array,
                    int arrayCount,
                    string text);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var sigComp = CreateCompilation(signaturesSource, allowUnsafe: true);
        var sigType = sigComp.GetTypeByMetadataName("StubProbeNs.Signatures")!;

        MethodMarshalPlan Resolve(string methodName)
        {
            var diags = new List<Diagnostic>();
            var method = (IMethodSymbol)sigType.GetMembers(methodName).Single();
            var ok = InteropMarshallerResolver.TryBuildMethodPlan(method, sigComp, diags.Add, ct, out var plan);
            Assert.True(ok, $"Failed {methodName}: {string.Join("; ", diags)}");
            Assert.Empty(diags);
            return plan;
        }

        // Unmanaged struct that happens to have GetPinnableReference() (PtrSpan<int>) stays 1-to-1 BlittableDirect!
        var purePlan = Resolve("PurePtrSpan");
        Assert.True(purePlan.IsPureBlittable);
        Assert.Equal(MarshalStrategyKind.BlittableDirect, purePlan.Parameters[0].Strategy);

        var pinPlan = Resolve("SumAndAsciiLen");
        Assert.False(pinPlan.IsPureBlittable);
        var pinFnType = InteropCallStubEmitter.FormatFunctionPointerType(in pinPlan, UnmanagedCallingConventionKind.Cdecl, suppressGcTransition: false);
        var pinParams = InteropCallStubEmitter.FormatFullParameterList(in pinPlan);
        var pinBody = InteropCallStubEmitter.EmitCallBody(in pinPlan, "_fn", "throw new NullReferenceException()");
        Assert.DoesNotContain("GC.KeepAlive", pinBody);

        var bufPlan = Resolve("BufferArrayAndUtf16");
        var bufFnType = InteropCallStubEmitter.FormatFunctionPointerType(in bufPlan, UnmanagedCallingConventionKind.PlatformDefault, suppressGcTransition: false);
        var bufParams = InteropCallStubEmitter.FormatFullParameterList(in bufPlan);
        var bufBody = InteropCallStubEmitter.EmitCallBody(in bufPlan, "_bufFn");

        // NativeBuffer<int> (custom reference class wrapping NativeMemory) gets GC.KeepAlive; int[] and string do not
        Assert.Contains("GC.KeepAlive(buffer)", bufBody);
        Assert.DoesNotContain("GC.KeepAlive(array)", bufBody);
        Assert.DoesNotContain("GC.KeepAlive(text)", bufBody);

        var executableSource = $$"""
            using System;
            using System.Runtime.CompilerServices;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace CompiledStubsNs;

            public static unsafe class Runner
            {
                private static {{pinFnType}} _fn;
                private static {{bufFnType}} _bufFn;

                public static void Bind(nint fn1, nint fn2)
                {
                    _fn = ({{pinFnType}})fn1;
                    _bufFn = ({{bufFnType}})fn2;
                }

                public static int CallSumAndAsciiLen({{pinParams}})
                {
                    {{pinBody}}
                }

                public static int CallBufferArrayAndUtf16({{bufParams}})
                {
                    {{bufBody}}
                }
            }
            """;

        const string helperSource = """
            using System;
            using SharpFFI.Primitives.Collections;
            using SharpFFI.Primitives.Utf8;
            using CompiledStubsNs;

            namespace HelperNs;

            public static class Entry
            {
                public static (int Result, int First) RunPin()
                {
                    Span<int> nums = stackalloc int[3] { 10, 20, 30 };
                    var label = Utf8String.FromString("hello");
                    var res = Runner.CallSumAndAsciiLen(nums, nums.Length, label, out var first);
                    return (res, first);
                }

                public static int RunBuf()
                {
                    using var buf = NativeBuffer.FromSpan<int>([100, 200]);
                    int[] arr = [5, 15];
                    return Runner.CallBufferArrayAndUtf16(buf, buf.Length, arr, arr.Length, "UTF16");
                }
            }
            """;

        var fullComp = CSharpCompilation.Create(
            "FullExecAssembly",
            [
                CSharpSyntaxTree.ParseText(executableSource, cancellationToken: ct),
                CSharpSyntaxTree.ParseText(helperSource, cancellationToken: ct)
            ],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: true, nullableContextOptions: NullableContextOptions.Enable));

        using var fullPe = new MemoryStream();
        var fullEmit = fullComp.Emit(fullPe, cancellationToken: ct);
        Assert.True(fullEmit.Success, string.Join("\n", fullEmit.Diagnostics));

        var fullAsm = Assembly.Load(fullPe.ToArray());
        delegate* unmanaged[Cdecl]<int*, int, byte*, int*, int> pFn1 = &NativeSumAndAsciiLen;
        delegate* unmanaged<int*, int, int*, int, char*, int> pFn2 = &NativeBufferArrayAndUtf16;
        fullAsm.GetType("CompiledStubsNs.Runner")!.GetMethod("Bind")!.Invoke(null, [(nint)pFn1, (nint)pFn2]);

        var entryType = fullAsm.GetType("HelperNs.Entry")!;
        var (pinRes, firstElem) = ((int, int))entryType.GetMethod("RunPin")!.Invoke(null, null)!;
        Assert.Equal(65, pinRes);
        Assert.Equal(10, firstElem);

        var bufRes = (int)entryType.GetMethod("RunBuf")!.Invoke(null, null)!;
        Assert.Equal(325, bufRes); // 100 + 200 + 5 + 15 + "UTF16".Length (5) = 325
    }

    [Fact]
    public void Resolver_ReportsFFI0025_ForNonBlittableClrEdgeCasesAndUnsupportedAttributes()
    {
        const string edgeCasesSource = """
            using System;
            using System.Runtime.InteropServices;
            using System.Runtime.InteropServices.Marshalling;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace AbiEdgeNs;

            [StructLayout(LayoutKind.Auto)]
            public struct AutoLayoutStruct
            {
                public int X;
            }

            public sealed class NonRefGetPinnable
            {
                public int GetPinnableReference() => 0;
            }

            public sealed class NonUnmanagedGetPinnable
            {
                private string _s = "";
                public ref string GetPinnableReference() => ref _s;
            }

            public static partial class Signatures
            {
                public static partial string ManagedStringReturn();
                public static partial ref int RefReturnNotAllowed();
                public static partial void ObjectParam(object x);
                public static partial void NullableByVal(int? x);
                public static partial void ValueTupleByVal((int A, int B) pair);
                public static partial void AutoLayoutByRef(ref AutoLayoutStruct s);
                public static partial unsafe void AutoLayoutPtr(DateTime* dt);
                public static partial Int128 Int128Return();
                public static partial void Int128ByVal(UInt128 v);
                public static partial Span<int> SpanReturn();
                public static partial void SpanByRef(ref ReadOnlySpan<int> s);
                public static partial void MarshalUsingParam([MarshalUsing(typeof(Utf8StringMarshaller))] string s);
                public static partial void MarshalAsParam([MarshalAs(UnmanagedType.Bool)] bool flag);
                [return: MarshalUsing(typeof(Utf8StringMarshaller))]
                public static partial string MarshalUsingReturn();
                public static partial void BadGetPinnableNonRef(NonRefGetPinnable p);
                public static partial void BadGetPinnableElem(NonUnmanagedGetPinnable p);
                public static partial void StringArrayNotUnmanaged(string[] items);

                public static partial unsafe void ValidInteropEdgeCases(
                    in Int128 a,
                    ref UInt128 b,
                    ReadOnlySpan<Int128> span128,
                    byte*[] ptrArray,
                    GCHandle<string> typedGcHandle);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var comp = CreateCompilation(edgeCasesSource, allowUnsafe: true);
        var type = comp.GetTypeByMetadataName("AbiEdgeNs.Signatures")!;

        string[] expectedFfi0025 =
        [
            "ManagedStringReturn",
            "RefReturnNotAllowed",
            "ObjectParam",
            "NullableByVal",
            "ValueTupleByVal",
            "AutoLayoutByRef",
            "AutoLayoutPtr",
            "Int128Return",
            "Int128ByVal",
            "SpanReturn",
            "SpanByRef",
            "MarshalUsingParam",
            "MarshalAsParam",
            "MarshalUsingReturn",
            "BadGetPinnableNonRef",
            "BadGetPinnableElem",
            "StringArrayNotUnmanaged"
        ];

        foreach (var name in expectedFfi0025)
        {
            var diags = new List<Diagnostic>();
            var m = (IMethodSymbol)type.GetMembers(name).Single();
            Assert.False(InteropMarshallerResolver.TryBuildMethodPlan(m, comp, diags.Add, ct, out _));
            Assert.NotEmpty(diags);
            Assert.All(diags, static d => Assert.Equal("FFI0025", d.Id));
        }

        var okDiags = new List<Diagnostic>();
        var validMethod = (IMethodSymbol)type.GetMembers("ValidInteropEdgeCases").Single();
        Assert.True(InteropMarshallerResolver.TryBuildMethodPlan(validMethod, comp, okDiags.Add, ct, out _));
        Assert.Empty(okDiags);
    }
}
