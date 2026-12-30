using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Marshalling;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Marshalling;

public sealed class InteropMarshallingTests
{
    private const string ForwardSignaturesSource = """
        using System;
        using SharpFFI.Primitives;
        using SharpFFI.Primitives.Collections;
        using SharpFFI.Primitives.Utf8;

        [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

        namespace StubProbeNs;

        public static partial class Signatures
        {
            public static partial int PurePtrSpan(PtrSpan<int> unmanagedWithGetPinnable);

            public static partial int ReverseByRefCollision(
                int __p0,
                in int inVal,
                ref int refVal,
                out int outVal,
                ref readonly int refRoVal);

            public static partial void ReverseVoidSimple(int x);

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

    private const string EdgeCasesSource = """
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

        public sealed class AutoLayoutGetPinnable
        {
            private AutoLayoutStruct _a;
            public ref AutoLayoutStruct GetPinnableReference() => ref _a;
        }

        public sealed class PrivateGetPinnable
        {
            private int _x;
            private ref int GetPinnableReference() => ref _x;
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
            public static partial void BadGetPinnableAutoElem(AutoLayoutGetPinnable p);
            public static partial void BadGetPinnablePrivate(PrivateGetPinnable p);
            public static partial void StringArrayNotUnmanaged(string[] items);
            public static partial void AutoLayoutArray(AutoLayoutStruct[] items);

            public static partial unsafe void ValidInteropEdgeCases(
                in Int128 a,
                ref UInt128 b,
                ReadOnlySpan<Int128> span128,
                byte*[] ptrArray,
                GCHandle<string> typedGcHandle);
        }
        """;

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

    private static AttributeRule CreateUnsafeMarshallingRule() =>
        new AttributeRule("SharpFFI.Primitives.Annotations.HandleAttribute")
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword)
            .RequireAllowUnsafe()
            .RequireDisableRuntimeMarshalling();

    private static MethodMarshalPlan ResolveForwardMethodPlan(string methodName)
    {
        var ct = TestContext.Current.CancellationToken;
        var sigComp = CreateCompilation(ForwardSignaturesSource, allowUnsafe: true);
        var sigType = sigComp.GetTypeByMetadataName("StubProbeNs.Signatures")!;
        var diags = new List<Diagnostic>();
        var method = (IMethodSymbol)sigType.GetMembers(methodName).Single();
        var ok = InteropMarshallerResolver.TryBuildMethodPlan(method, sigComp, diags.Add, ct, out var plan);
        Assert.True(ok, $"Failed {methodName}: {string.Join("; ", diags)}");
        Assert.Empty(diags);
        return plan;
    }

    [Fact]
    public void IsCompilationValid_AllowUnsafeDisabled_ReturnsFalseEvenWithDisableRuntimeMarshalling()
    {
        // Arrange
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

        var rule = CreateUnsafeMarshallingRule();
        var unsafeOffNoAttr = CreateCompilation(sourceWithoutAttr, allowUnsafe: false);
        var unsafeOffWithAttr = CreateCompilation(sourceWithAttr, allowUnsafe: false);

        // Act
        var hasAttrWhenMissing = AttributeRule.HasDisableRuntimeMarshalling(unsafeOffNoAttr);
        var validWithoutBoth = rule.IsCompilationValid(unsafeOffNoAttr);
        var validWithoutUnsafe = rule.IsCompilationValid(unsafeOffWithAttr);

        // Assert
        Assert.False(hasAttrWhenMissing);
        Assert.False(validWithoutBoth);
        Assert.False(validWithoutUnsafe);
    }

    [Fact]
    public void IsCompilationValid_AllowUnsafeEnabledWithoutDisableRuntimeMarshalling_ReturnsFalse()
    {
        // Arrange
        const string sourceWithoutAttr = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [Handle]
            public readonly partial struct TestPtr;
            """;

        var rule = CreateUnsafeMarshallingRule();
        var unsafeOnNoAttr = CreateCompilation(sourceWithoutAttr, allowUnsafe: true);

        // Act
        var isValid = rule.IsCompilationValid(unsafeOnNoAttr);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void IsCompilationValid_AllowUnsafeAndDisableRuntimeMarshallingEnabled_ReturnsTrue()
    {
        // Arrange
        const string sourceWithAttr = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace TestNs;

            [Handle]
            public readonly partial struct TestPtr;
            """;

        var rule = CreateUnsafeMarshallingRule();
        var validComp = CreateCompilation(sourceWithAttr, allowUnsafe: true);

        // Act
        var hasAttr = AttributeRule.HasDisableRuntimeMarshalling(validComp);
        var isValid = rule.IsCompilationValid(validComp);

        // Assert
        Assert.True(hasAttr);
        Assert.True(isValid);
    }

    [Fact]
    public void TryBuildMethodPlan_UnmanagedStructWithGetPinnableReference_SelectsBlittableDirectStrategy()
    {
        // Arrange & Act
        var purePlan = ResolveForwardMethodPlan("PurePtrSpan");

        // Assert
        Assert.True(purePlan.IsPureBlittable);
        Assert.Equal(MarshalStrategyKind.BlittableDirect, purePlan.Parameters[0].Strategy);
    }

    [Fact]
    public unsafe void EmitCallBody_PinnedSpanUtf8StringAndOutParam_OmitsKeepAliveAndExecutesEndToEnd()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var pinPlan = ResolveForwardMethodPlan("SumAndAsciiLen");
        var pinFnType = InteropCallStubEmitter.FormatFunctionPointerType(
            in pinPlan,
            UnmanagedCallingConventionKind.Cdecl,
            suppressGcTransition: false);
        var pinParams = InteropCallStubEmitter.FormatFullParameterList(in pinPlan);
        var pinBody = InteropCallStubEmitter.EmitCallBody(in pinPlan, "_fn", "throw new NullReferenceException()");

        var executableSource = $$"""
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Utf8;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace CompiledPinStubNs;

            public static unsafe class PinRunner
            {
                private static {{pinFnType}} _fn;

                public static void Bind(nint fn) => _fn = ({{pinFnType}})fn;

                public static int CallSumAndAsciiLen({{pinParams}})
                {
                    {{pinBody}}
                }

                public static (int Result, int First) ExecuteProbe()
                {
                    Span<int> nums = stackalloc int[3] { 10, 20, 30 };
                    var label = Utf8String.FromString("hello");
                    var res = CallSumAndAsciiLen(nums, nums.Length, label, out var first);
                    return (res, first);
                }
            }
            """;

        var comp = CreateCompilation(executableSource, allowUnsafe: true);
        using var pe = new MemoryStream();
        var emit = comp.Emit(pe, cancellationToken: ct);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));

        var asm = Assembly.Load(pe.ToArray());
        var runnerType = asm.GetType("CompiledPinStubNs.PinRunner")!;
        delegate* unmanaged[Cdecl]<int*, int, byte*, int*, int> pFn = &NativeSumAndAsciiLen;
        runnerType.GetMethod("Bind")!.Invoke(null, [(nint)pFn]);

        // Act
        var (pinRes, firstElem) = ((int, int))runnerType.GetMethod("ExecuteProbe")!.Invoke(null, null)!;

        // Assert
        Assert.False(pinPlan.IsPureBlittable);
        Assert.DoesNotContain("GC.KeepAlive", pinBody);
        Assert.Equal(65, pinRes);
        Assert.Equal(10, firstElem);
    }

    [Fact]
    public unsafe void EmitCallBody_NativeBufferArrayAndString_EmitsKeepAliveOnlyForCustomClassAndExecutesEndToEnd()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var bufPlan = ResolveForwardMethodPlan("BufferArrayAndUtf16");
        var bufFnType = InteropCallStubEmitter.FormatFunctionPointerType(
            in bufPlan,
            UnmanagedCallingConventionKind.PlatformDefault,
            suppressGcTransition: false);
        var bufParams = InteropCallStubEmitter.FormatFullParameterList(in bufPlan);
        var bufBody = InteropCallStubEmitter.EmitCallBody(in bufPlan, "_bufFn");

        var executableSource = $$"""
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Collections;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace CompiledBufStubNs;

            public static unsafe class BufRunner
            {
                private static {{bufFnType}} _bufFn;

                public static void Bind(nint fn) => _bufFn = ({{bufFnType}})fn;

                public static int CallBufferArrayAndUtf16({{bufParams}})
                {
                    {{bufBody}}
                }

                public static int ExecuteProbe()
                {
                    using var buf = NativeBuffer.FromSpan<int>([100, 200]);
                    int[] arr = [5, 15];
                    return CallBufferArrayAndUtf16(buf, buf.Length, arr, arr.Length, "UTF16");
                }
            }
            """;

        var comp = CreateCompilation(executableSource, allowUnsafe: true);
        using var pe = new MemoryStream();
        var emit = comp.Emit(pe, cancellationToken: ct);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));

        var asm = Assembly.Load(pe.ToArray());
        var runnerType = asm.GetType("CompiledBufStubNs.BufRunner")!;
        delegate* unmanaged<int*, int, int*, int, char*, int> pFn = &NativeBufferArrayAndUtf16;
        runnerType.GetMethod("Bind")!.Invoke(null, [(nint)pFn]);

        // Act
        var bufRes = (int)runnerType.GetMethod("ExecuteProbe")!.Invoke(null, null)!;

        // Assert
        Assert.Contains("GC.KeepAlive(buffer)", bufBody);
        Assert.DoesNotContain("GC.KeepAlive(array)", bufBody);
        Assert.DoesNotContain("GC.KeepAlive(text)", bufBody);
        Assert.Equal(325, bufRes);
    }

    [Theory]
    [InlineData(UnmanagedCallingConventionKind.PlatformDefault, false, "delegate* unmanaged<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.PlatformDefault, true, "delegate* unmanaged[SuppressGCTransition]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.Cdecl, false, "delegate* unmanaged[Cdecl]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.Cdecl, true, "delegate* unmanaged[Cdecl, SuppressGCTransition]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.Stdcall, false, "delegate* unmanaged[Stdcall]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.Thiscall, true, "delegate* unmanaged[Thiscall, SuppressGCTransition]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    [InlineData(UnmanagedCallingConventionKind.Fastcall, false, "delegate* unmanaged[Fastcall]<global::SharpFFI.Primitives.PtrSpan<int>, int>")]
    public void FormatFunctionPointerType_ConventionAndSuppressGcTransition_FormatsExpectedSignature(
        UnmanagedCallingConventionKind convention,
        bool suppressGcTransition,
        string expected)
    {
        // Arrange
        var plan = ResolveForwardMethodPlan("PurePtrSpan");

        // Act
        var formatted = InteropCallStubEmitter.FormatFunctionPointerType(in plan, convention, suppressGcTransition);

        // Assert
        Assert.Equal(expected, formatted);
    }

    [Theory]
    [InlineData("ManagedStringReturn")]
    [InlineData("RefReturnNotAllowed")]
    [InlineData("ObjectParam")]
    [InlineData("NullableByVal")]
    [InlineData("ValueTupleByVal")]
    [InlineData("AutoLayoutByRef")]
    [InlineData("AutoLayoutPtr")]
    [InlineData("Int128Return")]
    [InlineData("Int128ByVal")]
    [InlineData("SpanReturn")]
    [InlineData("SpanByRef")]
    [InlineData("MarshalUsingParam")]
    [InlineData("MarshalAsParam")]
    [InlineData("MarshalUsingReturn")]
    [InlineData("BadGetPinnableNonRef")]
    [InlineData("BadGetPinnableElem")]
    [InlineData("BadGetPinnableAutoElem")]
    [InlineData("BadGetPinnablePrivate")]
    [InlineData("StringArrayNotUnmanaged")]
    [InlineData("AutoLayoutArray")]
    public void TryBuildMethodPlan_NonBlittableEdgeCaseOrUnsupportedAttribute_ReportsFFI0025(string methodName)
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var comp = CreateCompilation(EdgeCasesSource, allowUnsafe: true);
        var type = comp.GetTypeByMetadataName("AbiEdgeNs.Signatures")!;
        var method = (IMethodSymbol)type.GetMembers(methodName).Single();
        var diags = new List<Diagnostic>();

        // Act
        var succeeded = InteropMarshallerResolver.TryBuildMethodPlan(method, comp, diags.Add, ct, out _);

        // Assert
        Assert.False(succeeded);
        Assert.NotEmpty(diags);
        Assert.All(diags, static d => Assert.Equal("FFI0025", d.Id));
    }

    [Fact]
    public void TryBuildMethodPlan_ValidByRefInt128SpanPointerArrayAndTypedGcHandle_SucceedsWithZeroDiagnostics()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var comp = CreateCompilation(EdgeCasesSource, allowUnsafe: true);
        var type = comp.GetTypeByMetadataName("AbiEdgeNs.Signatures")!;
        var validMethod = (IMethodSymbol)type.GetMembers("ValidInteropEdgeCases").Single();
        var okDiags = new List<Diagnostic>();

        // Act
        var succeeded = InteropMarshallerResolver.TryBuildMethodPlan(validMethod, comp, okDiags.Add, ct, out var plan);

        // Assert
        Assert.True(succeeded);
        Assert.Empty(okDiags);
        Assert.Equal(5, plan.Parameters.Length);
    }

    [Fact]
    public void TryBuildReverseMethodPlan_MarshalAsAndNonUnmanagedParameter_ReportsFFI0025()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var comp = CreateCompilation(EdgeCasesSource, allowUnsafe: true);
        var type = comp.GetTypeByMetadataName("AbiEdgeNs.Signatures")!;
        var marshalAsMethod = (IMethodSymbol)type.GetMembers("MarshalAsParam").Single();
        var spanMethod = (IMethodSymbol)type.GetMembers("SpanByRef").Single();
        var int128ByValMethod = (IMethodSymbol)type.GetMembers("Int128ByVal").Single();
        var marshalDiags = new List<Diagnostic>();
        var spanDiags = new List<Diagnostic>();
        var int128Diags = new List<Diagnostic>();

        // Act
        var marshalOk = InteropMarshallerResolver.TryBuildReverseMethodPlan(
            marshalAsMethod,
            ownerName: "ProbeCallback",
            locationOverride: null,
            marshalDiags.Add,
            ct,
            out _);
        var spanOk = InteropMarshallerResolver.TryBuildReverseMethodPlan(
            spanMethod,
            ownerName: "ProbeCallback",
            locationOverride: null,
            spanDiags.Add,
            ct,
            out _);
        var int128Ok = InteropMarshallerResolver.TryBuildReverseMethodPlan(
            int128ByValMethod,
            ownerName: "ProbeCallback",
            locationOverride: null,
            int128Diags.Add,
            ct,
            out _);

        // Assert
        Assert.False(marshalOk);
        Assert.Equal("FFI0025", Assert.Single(marshalDiags).Id);
        Assert.False(spanOk);
        Assert.Equal("FFI0025", Assert.Single(spanDiags).Id);
        Assert.False(int128Ok);
        Assert.Equal("FFI0025", Assert.Single(int128Diags).Id);
    }

    [Fact]
    public void EmitReverseCallbackBody_ByRefModesPrefixCollisionAndVoidReturn_FormatsExpectedTrampolineCode()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var sigComp = CreateCompilation(ForwardSignaturesSource, allowUnsafe: true);
        var sigType = sigComp.GetTypeByMetadataName("StubProbeNs.Signatures")!;
        var byRefMethod = (IMethodSymbol)sigType.GetMembers("ReverseByRefCollision").Single();
        var voidMethod = (IMethodSymbol)sigType.GetMembers("ReverseVoidSimple").Single();
        Assert.True(InteropMarshallerResolver.TryBuildReverseMethodPlan(byRefMethod, "Cb", null, null, ct, out var byRefPlan));
        Assert.True(InteropMarshallerResolver.TryBuildReverseMethodPlan(voidMethod, "Cb", null, null, ct, out var voidPlan));

        // Act
        var reverseFnType = InteropCallStubEmitter.FormatReverseFunctionPointerType(in byRefPlan, UnmanagedCallingConventionKind.Stdcall);
        var reverseParams = InteropCallStubEmitter.FormatReverseUnmanagedParameterList(in byRefPlan);
        var reverseBody = InteropCallStubEmitter.EmitReverseCallbackBody(in byRefPlan, "MyCb.Invoke");
        var voidBody = InteropCallStubEmitter.EmitReverseCallbackBody(in voidPlan, "MyCb.InvokeVoid");

        // Assert
        Assert.Equal("delegate* unmanaged[Stdcall]<int, int*, int*, int*, int*, int>", reverseFnType);
        Assert.Equal("int ___p0, int* ___p1, int* ___p2, int* ___p3, int* ___p4", reverseParams);
        Assert.Equal("return MyCb.Invoke(___p0, in *___p1, ref *___p2, out *___p3, in *___p4);", reverseBody);
        Assert.Equal("MyCb.InvokeVoid(__p0);", voidBody);
    }

    [Theory]
    [InlineData(UnmanagedCallingConventionKind.PlatformDefault, "[global::System.Runtime.InteropServices.UnmanagedCallersOnly]")]
    [InlineData(UnmanagedCallingConventionKind.Cdecl, "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvCdecl)])]")]
    [InlineData(UnmanagedCallingConventionKind.Stdcall, "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvStdcall)])]")]
    [InlineData(UnmanagedCallingConventionKind.Thiscall, "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvThiscall)])]")]
    [InlineData(UnmanagedCallingConventionKind.Fastcall, "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvFastcall)])]")]
    public void FormatUnmanagedCallersOnlyAttribute_CallingConvention_ReturnsExpectedAttribute(
        UnmanagedCallingConventionKind convention,
        string expected)
    {
        // Arrange & Act
        var formatted = InteropCallStubEmitter.FormatUnmanagedCallersOnlyAttribute(convention);

        // Assert
        Assert.Equal(expected, formatted);
    }
}
