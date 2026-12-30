using System.Reflection;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class FunctionPointerAnalyzerTests
{
    [Fact]
    public async Task MissingAllowUnsafeAndDisableRuntimeMarshalling_ReportsFFI0023AndFFI0024AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace BadEnvNs;

            [FunctionPointer]
            public readonly partial struct MyCallback
            {
                public partial int Invoke(int x);
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var badEnvComp = CreateCompilation(source, allowUnsafe: false);

        // Act
        var badEnvDiags = await badEnvComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        GeneratorDriver badEnvDriver = CSharpGeneratorDriver.Create([new FunctionPointerGenerator().AsSourceGenerator()]);
        var generatedTrees = badEnvDriver.RunGenerators(badEnvComp, ct).GetRunResult().GeneratedTrees;

        // Assert
        Assert.Contains(badEnvDiags, static d => d.Id == "FFI0023");
        Assert.Contains(badEnvDiags, static d => d.Id == "FFI0024");
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task MissingReadOnlyModifier_OnFunctionPointerStruct_ReportsFFI0003AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public partial struct MissingReadonlyFn
            {
                public partial void Invoke();
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0003", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task RefStructModifier_OnFunctionPointerStruct_ReportsFFI0002AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly ref partial struct ForbiddenRefFn
            {
                public partial void Invoke();
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0002", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ManualStructLayoutAndInstanceField_OnFunctionPointerStruct_ReportFFI0026AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct ManualFieldAndLayoutFn
            {
                public readonly nint ManualPtr;
                public partial void Invoke();
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0026", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task EmptyStruct_MissingInvokeMethod_ReportsFFI0027AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly partial struct EmptyNoInvokeFn;
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0027", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task StaticAndGenericInvokeMethod_ReportsFFI0027AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly partial struct StaticAndGenericInvokeFn
            {
                public static partial void Invoke<T>(T value);
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0027", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NonPartialInvokeWithUserBody_ReportsFFI0027AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly partial struct NonPartialBodyInvokeFn
            {
                public void Invoke(int x) { }
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0027", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task MultipleInvokeOverloads_ReportFFI0027AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly partial struct MultipleInvokeOverloadsFn
            {
                public partial void Invoke(int a);
                public partial void Invoke(int a, int b);
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0027", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UnsupportedObjectParameter_ReportsFFI0025AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

            [FunctionPointer]
            public readonly partial struct UnsupportedParamFn
            {
                public partial void Invoke(object unmarshalled);
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0025", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task EmbeddedByValueInt128AfterPointerField_ReportsFFI0025AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadDefsNs;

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

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionPointerGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0025", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public void CheckedOverflowContext_HighBitAddresses_DoNotThrowOverflowException()
    {
        // Arrange
        const string checkedSource = """
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Annotations;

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

        // Act
        driver.RunGeneratorsAndUpdateCompilation(baseComp, out var updatedComp, out var genDiags, ct);
        using var pe = new MemoryStream();
        var emit = updatedComp.Emit(pe, cancellationToken: ct);
        var asm = Assembly.Load(pe.ToArray());
        var ok = (bool)asm.GetType("CheckedNs.CheckedProbe")!.GetMethod("VerifyHighBitAddress")!.Invoke(null, null)!;

        // Assert
        Assert.Empty(genDiags);
        Assert.True(emit.Success, string.Join("\n", emit.Diagnostics));
        Assert.True(ok);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesFunctionPointerGeneration()
    {
        // Arrange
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

        // Act & Assert
        AssertIncrementalCaching<FunctionPointerGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public async Task InProcess_AllDefaultConstantKindsImplicitPrivateAndPrefixCollisions_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrDefaultsInProcessNs;

            public enum ExecutionMode : int
            {
                Default = 0,
                Turbo = 7
            }

            public struct BlittablePair
            {
                public int A;
                public int B;
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly unsafe partial struct AllConstantKindsAndPrefixCollisionFn
            {
                public partial int Invoke(
                    int __p0,
                    ref int ___p0,
                    out int computedOut,
                    float fNan = float.NaN,
                    float fPosInf = float.PositiveInfinity,
                    float fNegInf = float.NegativeInfinity,
                    float fVal = 1.5f,
                    double dNan = double.NaN,
                    double dPosInf = double.PositiveInfinity,
                    double dNegInf = double.NegativeInfinity,
                    double dVal = 2.5d,
                    decimal decVal = 3.25m,
                    uint uVal = 42u,
                    long lVal = 100L,
                    ulong ulVal = 200UL,
                    nint niVal = -5,
                    nuint nuiVal = 42,
                    bool flag = true,
                    int* optPtr = null,
                    string? nullText = null,
                    string literalText = "abc",
                    ExecutionMode mode = ExecutionMode.Turbo,
                    BlittablePair pair = default);
            }

            [FunctionPointer]
            public readonly partial struct ImplicitPrivateInvokeFn
            {
                unsafe partial void Invoke(int* target, params ReadOnlySpan<int> values);
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_KeepAliveAndVoidSpanPinnedFunctionPointers_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrKeepAliveInProcessNs;

            public sealed class CustomKeepAliveBuffer
            {
                private int _first;

                public ref int GetPinnableReference() => ref _first;
            }

            [FunctionPointer]
            public readonly partial struct VoidKeepAliveCollisionFn
            {
                public partial void Invoke(int __p0, CustomKeepAliveBuffer? ___p0 = null);
            }

            [FunctionPointer]
            public readonly partial struct IntKeepAliveReadOnlyFn
            {
                public readonly partial int Invoke(int __p0, CustomKeepAliveBuffer? ___p0 = null);
            }

            [FunctionPointer]
            public readonly partial struct VoidSpanPinnedFn
            {
                public partial void Invoke(scoped ReadOnlySpan<int> items);
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator());

        // Assert
        Assert.Equal(3, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_AllCallingConventionsAndSuppressGcTransitionFlags_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrConventionsInProcessNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault, SuppressGCTransition = false)]
            public readonly partial struct PlatformDefaultFn
            {
                public partial int Invoke(int __p0, in int ___p0, ref int acc, out int prod, ref readonly int factor);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault, SuppressGCTransition = true)]
            public readonly partial struct PlatformDefaultNoGcFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = false)]
            public readonly partial struct CdeclFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = true)]
            public readonly partial struct CdeclNoGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall, SuppressGCTransition = false)]
            public readonly partial struct StdcallFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall, SuppressGCTransition = true)]
            public readonly partial struct StdcallNoGcFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall, SuppressGCTransition = false)]
            public readonly partial struct ThiscallFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall, SuppressGCTransition = true)]
            public readonly partial struct ThiscallNoGcFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall, SuppressGCTransition = false)]
            public readonly partial struct FastcallFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall, SuppressGCTransition = true)]
            public readonly partial struct FastcallNoGcFn
            {
                public partial int Invoke(int x);
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator());

        // Assert
        Assert.Equal(10, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_NestedAccessibilityHierarchy_ResolvesPublicInternalAndPrivatePointerMembers()
    {
        // Arrange
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrAccessibilityInProcessNs;

            public partial class BaseHost
            {
                protected struct ProtData
                {
                    public int V;
                }

                protected internal struct ProtIntData
                {
                    public int V;
                }

                private protected struct PrivProtData
                {
                    public int V;
                }
            }

            public partial class DerivedHost : BaseHost
            {
                private struct PrivData
                {
                    public int V;
                }

                [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
                public readonly partial struct PublicFnUsingProt
                {
                    private partial int Invoke(ProtData data);
                }

                [FunctionPointer]
                public readonly partial struct PublicFnUsingProtInt
                {
                    internal partial int Invoke(ProtIntData data);
                }

                [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
                public readonly partial struct PublicFnUsingPriv
                {
                    private partial int Invoke(PrivData data);
                }

                [FunctionPointer]
                protected readonly unsafe partial struct ProtFnUsingProtPointers
                {
                    public partial int Invoke(
                        ProtData data,
                        ProtData* ptrData,
                        Ptr<ProtData> wrappedPtr,
                        delegate* unmanaged<ProtData, int> fnPtr,
                        ProtIntData[] pinnedArr);
                }

                [FunctionPointer]
                protected readonly partial struct ProtPureBlittableFn
                {
                    public partial int Invoke(ProtData data);
                }

                [FunctionPointer]
                protected internal readonly partial struct ProtIntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionPointer]
                protected internal readonly partial struct ProtIntFnUsingProt
                {
                    private partial int Invoke(ProtData data);
                }

                [FunctionPointer]
                internal readonly partial struct IntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionPointer]
                private protected readonly partial struct PrivProtFnUsingPrivProt
                {
                    public partial int Invoke(PrivProtData data);
                }

                [FunctionPointer]
                private readonly partial struct PrivFnUsingAllInherited
                {
                    public partial int Invoke(ProtData a, PrivProtData b, PrivData c);
                }

                private partial class DeeperPrivateContainer
                {
                    private struct DeeperPrivData
                    {
                        public int V;
                    }

                    [FunctionPointer]
                    public readonly partial struct FnInDeeperScope
                    {
                        private partial int Invoke(DeeperPrivData local, ProtData inherited);
                    }

                    [FunctionPointer]
                    public readonly unsafe partial struct FnReturningInnerRestrictedFnPtr
                    {
                        private partial int Invoke(delegate* unmanaged<int, DeeperPrivData> callback);
                    }
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator());

        // Assert
        Assert.Equal(12, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public void InProcess_FileLocalSignatureType_DowngradesPointerMembersToPrivateWithoutGeneratorErrors()
    {
        // Arrange
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace FnPtrFileScopeProbeNs;

            file struct FileScopedData
            {
                public int X;
            }

            [FunctionPointer]
            public readonly partial struct PublicFnUsingFileData
            {
                private partial int Invoke(FileScopedData data);
            }
            """;

        // Act
        var runResult = RunGenerators(source, new FunctionPointerGenerator());
        var generatedText = Assert.Single(runResult.GeneratedTrees)
            .GetText(TestContext.Current.CancellationToken)
            .ToString();

        // Assert
        Assert.Empty(runResult.Diagnostics);
        Assert.Contains("private delegate* unmanaged<", generatedText, StringComparison.Ordinal);
    }
}
