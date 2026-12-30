using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Analyzers;

public sealed class FunctionCallbackAnalyzerTests
{
    private static PortableExecutableReference EmitExternalFunctionPointerLibrary(CancellationToken cancellationToken)
    {
        const string librarySource = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace ExternalLib;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct ExternalStepFn
            {
                public partial int Invoke(in int current, int delta);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault)]
            public readonly partial struct ExternalDefaultFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
            public readonly partial struct ExternalStdcallFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall)]
            public readonly partial struct ExternalThiscallFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall)]
            public readonly partial struct ExternalFastcallFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl, SuppressGCTransition = true)]
            public readonly partial struct ExternalNoGcFn
            {
                public partial int Invoke(int x);
            }

            public class ExternalBaseHost
            {
                protected struct ExternalProtectedData
                {
                    public int Value;
                }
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
        libDriver.RunGeneratorsAndUpdateCompilation(libComp, out var updatedLibComp, out var libGenDiags, cancellationToken);
        Assert.Empty(libGenDiags);

        using var peStream = new MemoryStream();
        var emitResult = updatedLibComp.Emit(peStream, cancellationToken: cancellationToken);
        Assert.True(emitResult.Success);
        return MetadataReference.CreateFromImage(peStream.ToArray());
    }

    [Fact]
    public async Task CrossAssemblyTarget_ValidExternalFunctionPointer_CompilesWithZeroDiagnostics()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var libRef = EmitExternalFunctionPointerLibrary(ct);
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

            [FunctionCallback<ExternalDefaultFn>]
            [FunctionCallback<ExternalFastcallFn>]
            public readonly partial struct AllExternalIntConventionsCallback
            {
                public static int Invoke(int x) => x + 1;
            }

            [FunctionCallback<ExternalThiscallFn>]
            public readonly partial struct ExternalThiscallCallback
            {
                public static int Invoke(nint self, int x) => (int)self + x;
            }

            [FunctionCallback<ExternalStdcallFn>]
            public readonly partial struct ExternalStdcallVoidCallback
            {
                public static void Invoke(int x)
                {
                }
            }

            public partial class ConsumerDerivedFromExternal : ExternalBaseHost
            {
                [FunctionPointer]
                protected readonly partial struct ConsumerProtectedFn
                {
                    public partial int Invoke(ExternalProtectedData data);
                }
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

        // Act
        var analyzerDiags = await consumerComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        GeneratorDriver consumerDriver = CSharpGeneratorDriver.Create(
            new FunctionPointerGenerator().AsSourceGenerator(),
            new FunctionCallbackGenerator().AsSourceGenerator());
        consumerDriver.RunGeneratorsAndUpdateCompilation(consumerComp, out var finalConsumerComp, out var genDiags, ct);

        // Assert
        Assert.Empty(analyzerDiags);
        Assert.Empty(genDiags);
        Assert.Empty(finalConsumerComp.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
    }

    [Fact]
    public async Task CrossAssemblyTarget_InaccessibleInternalInvokeSignature_ReportsFFI0029AndSkipsGeneration()
    {
        // Arrange
        var ct = TestContext.Current.CancellationToken;
        var libRef = EmitExternalFunctionPointerLibrary(ct);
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

            [FunctionCallback<ExternalNoGcFn>]
            public readonly partial struct BadExternalNoGcCallback
            {
                public static int Invoke(int x) => x;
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

        // Act
        var invalidDiags = await invalidConsumerComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        GeneratorDriver invalidDriver = CSharpGeneratorDriver.Create([new FunctionCallbackGenerator().AsSourceGenerator()]);
        var generatedTrees = invalidDriver.RunGenerators(invalidConsumerComp, ct).GetRunResult().GeneratedTrees;

        // Assert
        Assert.Contains(invalidDiags, static d => d.Id == "FFI0029");
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task MissingAllowUnsafeAndDisableRuntimeMarshalling_MultiAttributeCallback_ReportsOncePerType()
    {
        // Arrange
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

        // Act
        var badEnvDiags = await GetAnalyzerDiagnosticsAsync(badEnvSource, allowUnsafe: false);

        // Assert
        Assert.Equal(3, badEnvDiags.Count(static d => d.Id == "FFI0023"));
        Assert.Equal(3, badEnvDiags.Count(static d => d.Id == "FFI0024"));
    }

    [Fact]
    public async Task FileLocalCallbackStruct_ReportsFFI0002AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<ValidIntFn>]
            file readonly partial struct FileLocalCb
            {
                public static int Invoke(int x) => x;
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0002", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task MissingReadOnlyModifier_OnCallbackStruct_ReportsFFI0003AndSkipsGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<ValidIntFn>]
            public partial struct MissingReadonlyCb
            {
                public static int Invoke(int x) => x;
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal("FFI0003", Assert.Single(diags).Id);
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task GenericCallbackStructAndNestedInGenericOuter_ReportFFI0006AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct GenericStructCb<T>
            {
                public static int Invoke(int x) => x;
            }

            public partial class GenericOuter<T>
            {
                [FunctionCallback<ValidIntFn>]
                public readonly partial struct NestedInGenericCb
                {
                    public static int Invoke(int x) => x;
                }
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0006", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task ConflictingTypeGeneratorAttributes_ReportsFFI0007WithoutCascadingFFI0027()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [Handle]
            [FunctionPointer]
            public readonly partial struct ConflictingNoCascadeStruct;
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);

        // Assert
        Assert.Single(diags, static d => d.Id == "FFI0007");
        Assert.DoesNotContain(diags, static d => d.Id == "FFI0027");
    }

    [Fact]
    public async Task ManualStructLayoutAndInstanceField_OnCallbackStruct_ReportFFI0028AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<ValidIntFn>]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct StatefulFieldCb
            {
                public readonly int Captured;
                public static int Invoke(int x) => x;
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0028", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task InvalidTargets_PlainStructSuppressGcAndDuplicateTarget_ReportFFI0029AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            public readonly struct PlainNotFnPtr
            {
                public readonly int X;
            }

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(SuppressGCTransition = true)]
            public readonly partial struct SuppressGcFn
            {
                public partial int Invoke(int x);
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
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(3, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0029", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task TargetLessAccessibleThanCallback_InternalAndProtectedTargets_ReportFFI0029AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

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

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0029", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task NonUnmanagedReverseTargetParameters_SpanAndUtf8String_ReportFFI0025AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using System;
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Utf8;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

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
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(2, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0025", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task InvalidCallbackInvoke_MissingMultipleBodilessMismatchedAndPointerUnification_ReportFFI0030AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            [FunctionPointer]
            public readonly partial struct ValidIntFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer]
            public readonly partial struct OutIntFn
            {
                public partial void Invoke(out int x);
            }

            [FunctionPointer]
            public readonly partial struct VoidPtrFn
            {
                public unsafe partial void Invoke(void* raw);
            }

            [FunctionPointer]
            public readonly partial struct IntPtrFn
            {
                public unsafe partial void Invoke(int* raw);
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct EmptyNoInvokeCb;

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct MultipleOverloadsCb
            {
                public static int Invoke(int x) => x;
                public static int Invoke(int x, int y) => x + y;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct BodilessPartialInvokeCb
            {
                public static partial int Invoke(int x);
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct InstanceInvokeCb
            {
                public int Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct WrongParamCountCb
            {
                public static int Invoke(int a, int b) => a + b;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct VoidVsNonVoidReturnCb
            {
                public static void Invoke(int x) { }
            }

            [FunctionCallback<OutIntFn>]
            public readonly partial struct WrongRefKindCb
            {
                public static void Invoke(ref int x) { }
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct WrongReturnTypeCb
            {
                public static long Invoke(int x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct MismatchedSignatureCb
            {
                public static int Invoke(double wrongType) => 0;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly partial struct UninferredSecondTypeParamCb
            {
                public static T Invoke<T, U>(T x) => x;
            }

            [FunctionCallback<ValidIntFn>]
            public readonly unsafe partial struct GenericReturnUnifyFailCb
            {
                public static T* Invoke<T>(T x) where T : unmanaged => null;
            }

            [FunctionCallback<IntPtrFn>]
            public readonly partial struct PointerTypeArgInferredCb
            {
                public static void Invoke<T>(T raw) { }
            }

            [FunctionCallback<VoidPtrFn>]
            public readonly partial struct VoidUnificationCb
            {
                public static unsafe void Invoke<T>(T* ptr) where T : unmanaged { }
            }
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(14, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0030", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public async Task UnsatisfiedGenericConstraints_UnmanagedStructClassNotNullNewAndInterface_ReportFFI0030AndSkipGeneration()
    {
        // Arrange
        const string source = """
            using System;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: System.Runtime.CompilerServices.DisableRuntimeMarshalling]

            namespace BadCallbackDefsNs;

            public sealed class NoDefaultCtorState
            {
                public NoDefaultCtorState(int x) => X = x;
                public int X { get; }
            }

            public readonly struct UncomparableItem
            {
                public readonly int Value;
            }

            [FunctionPointer]
            public readonly partial struct UncomparableFn
            {
                public partial int Invoke(UncomparableItem a, UncomparableItem b);
            }

            [FunctionPointer]
            public readonly partial struct StringHandleFn
            {
                public partial void Invoke(GCHandle<string> handle);
            }

            [FunctionPointer]
            public readonly partial struct NullableHandleFn
            {
                public partial void Invoke(GCHandle<int?> handle);
            }

            [FunctionPointer]
            public readonly partial struct NoDefaultCtorHandleFn
            {
                public partial void Invoke(GCHandle<NoDefaultCtorState> handle);
            }

            [FunctionPointer]
            public readonly partial struct PlainIntFn
            {
                public partial void Invoke(int x);
            }

            [FunctionCallback<UncomparableFn>]
            public readonly partial struct UnsatisfiedConstraintCb
            {
                public static int Invoke<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b);
            }

            [FunctionCallback<StringHandleFn>]
            public readonly partial struct UnsatisfiedUnmanagedConstraintCb
            {
                public static void Invoke<T>(GCHandle<T> h) where T : unmanaged { }
            }

            [FunctionCallback<NullableHandleFn>]
            public readonly partial struct UnsatisfiedStructConstraintCb
            {
                public static void Invoke<T>(GCHandle<T> h) where T : struct { }
            }

            [FunctionCallback<PlainIntFn>]
            public readonly partial struct UnsatisfiedClassConstraintCb
            {
                public static void Invoke<T>(T x) where T : class { }
            }

            [FunctionCallback<NullableHandleFn>]
            public readonly partial struct UnsatisfiedNotNullConstraintCb
            {
                public static void Invoke<T>(GCHandle<T> h) where T : notnull { }
            }

            [FunctionCallback<NoDefaultCtorHandleFn>]
            public readonly partial struct UnsatisfiedNewConstraintCb
            {
                public static void Invoke<T>(GCHandle<T> h) where T : class, new() { }
            }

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
            """;

        // Act
        var diags = await GetAnalyzerDiagnosticsAsync(source);
        var generatedTrees = RunGenerators(source, new FunctionCallbackGenerator()).GeneratedTrees;

        // Assert
        Assert.Equal(7, diags.Length);
        Assert.All(diags, static d => Assert.Equal("FFI0030", d.Id));
        Assert.Empty(generatedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesFunctionCallbackGeneration()
    {
        // Arrange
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

        // Act & Assert
        AssertIncrementalCaching<FunctionCallbackGenerator>(initialSource, updatedSource);
    }

    [Fact]
    public async Task InProcess_AllCallingConventionsAndByRefReverseTrampolines_GenerateCleanly()
    {
        // Arrange
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace CallbackConventionsInProcessNs;

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.PlatformDefault)]
            public readonly partial struct PlatformDefaultFn
            {
                public partial int Invoke(int __p0, in int ___p0, ref int acc, out int prod, ref readonly int factor);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct CdeclFn
            {
                public partial int Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
            public readonly partial struct StdcallFn
            {
                public partial void Invoke(int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Thiscall)]
            public readonly partial struct ThiscallFn
            {
                public partial int Invoke(nint self, int x);
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Fastcall)]
            public readonly partial struct FastcallFn
            {
                public partial int Invoke(int x);
            }

            [FunctionCallback<PlatformDefaultFn>]
            public readonly partial struct PlatformDefaultByRefCallback
            {
                public static int Invoke(int __p0, in int ___p0, ref int acc, out int prod, ref readonly int factor)
                {
                    acc += __p0 + ___p0;
                    prod = acc * factor;
                    return prod;
                }
            }

            [FunctionCallback<CdeclFn>]
            public readonly partial struct CdeclAndFastcallCallback;

            [FunctionCallback<FastcallFn>]
            public readonly partial struct CdeclAndFastcallCallback
            {
                public static int Invoke(int x) => x * 2;
            }

            [FunctionCallback<StdcallFn>]
            public readonly partial struct StdcallVoidCallback
            {
                public static void Invoke(int x)
                {
                }
            }

            [FunctionCallback<ThiscallFn>]
            public readonly partial struct ThiscallCallback
            {
                public static int Invoke(nint self, int x) => (int)self + x;
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        // Assert
        Assert.Equal(9, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_NestedAccessibilityHierarchy_EmitsTypedAndUntypedPtrCallbackConversions()
    {
        // Arrange
        const string source = """
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace CallbackAccessibilityInProcessNs;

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

                [FunctionCallback<PublicFnUsingProt>]
                private readonly partial struct PrivCbTargetingPublicFnUsingProt
                {
                    private static int Invoke(ProtData data) => data.V + 1;
                }

                [FunctionPointer]
                public readonly partial struct PublicFnUsingProtInt
                {
                    internal partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<PublicFnUsingProtInt>]
                internal readonly partial struct IntCbTargetingPublicFnUsingProtInt
                {
                    public static int Invoke(ProtIntData data) => data.V + 2;
                }

                [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Stdcall)]
                public readonly partial struct PublicFnUsingPriv
                {
                    private partial int Invoke(PrivData data);
                }

                [FunctionCallback<PublicFnUsingPriv>]
                private readonly partial struct PrivCbTargetingPublicFnUsingPriv
                {
                    private static int Invoke(PrivData data) => data.V + 3;
                }

                [FunctionPointer]
                protected readonly partial struct ProtPureBlittableFn
                {
                    public partial int Invoke(ProtData data);
                }

                [FunctionCallback<ProtPureBlittableFn>]
                protected readonly partial struct ProtCbTargetingProtFn
                {
                    public static int Invoke(ProtData data) => data.V;
                }

                [FunctionPointer]
                protected internal readonly partial struct ProtIntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<ProtIntFnUsingProtInt>]
                protected internal readonly partial struct ProtIntCbTargetingProtIntFn
                {
                    public static int Invoke(ProtIntData data) => data.V;
                }

                [FunctionPointer]
                internal readonly partial struct IntFnUsingProtInt
                {
                    public partial int Invoke(ProtIntData data);
                }

                [FunctionCallback<IntFnUsingProtInt>]
                internal readonly partial struct IntCbTargetingIntFn
                {
                    public static int Invoke(ProtIntData data) => data.V;
                }

                [FunctionPointer]
                private protected readonly partial struct PrivProtFnUsingPrivProt
                {
                    public partial int Invoke(PrivProtData data);
                }

                [FunctionCallback<PrivProtFnUsingPrivProt>]
                private protected readonly partial struct PrivProtCbTargetingPrivProtFn
                {
                    public static int Invoke(PrivProtData data) => data.V;
                }

                [FunctionPointer]
                private readonly partial struct PrivFnUsingAllInherited
                {
                    public partial int Invoke(ProtData a, PrivProtData b, PrivData c);
                }

                [FunctionCallback<PrivFnUsingAllInherited>]
                private readonly partial struct PrivCbTargetingPrivFn
                {
                    public static int Invoke(ProtData a, PrivProtData b, PrivData c) => a.V + b.V + c.V;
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

                    [FunctionCallback<FnInDeeperScope>]
                    private readonly partial struct CbInDeeperScope
                    {
                        private static int Invoke(DeeperPrivData local, ProtData inherited) => local.V + inherited.V;
                    }
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());
        var allGenerated = string.Join(
            "\n",
            runResult.GeneratedTrees.Select(t => t.GetText(TestContext.Current.CancellationToken).ToString()));

        // Assert
        Assert.Equal(18, runResult.GeneratedTrees.Length);
        Assert.Contains("new(new global::SharpFFI.Primitives.Ptr((delegate* unmanaged[Cdecl]<", allGenerated);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }

    [Fact]
    public async Task InProcess_SharpFfiGeneratedTypesSatisfyingUtf8AndCollectionConstraints_GenerateCleanly()
    {
        // Arrange
        const string validSource = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives.Collections;

            [assembly: DisableRuntimeMarshalling]

            namespace Utf8ConstraintsValidNs;

            [Handle(Ctor = DefaultHandleCtor.Public)]
            public readonly partial struct Utf8Handle;

            [Bitfield<uint>]
            public partial struct Utf8Flags
            {
                [Bits(8)]
                public partial uint Mask { get; set; }
            }

            [InlineUtf8CString(16)]
            public partial struct FixedUtf8Name16;

            [InlineUtf16CString(16)]
            public partial struct FixedUtf16Name16;

            [InlineBuffer(4)]
            public partial struct FixedBuf4<T>;

            [InlineList(4)]
            public partial struct FixedList4<T>;

            [CUnion]
            public unsafe partial struct Utf8FormattableUnion
            {
                public partial int IntValue { get; set; }
                public partial double DoubleValue { get; set; }
                public partial byte* RawPointer { get; set; }
            }

            [TaggedCUnion]
            public partial struct Utf8FormattableTaggedUnion
            {
                public readonly partial struct EmptyPing;

                public readonly partial struct NumberPayload : IUtf8SpanFormattable
                {
                    public readonly int Code;

                    public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
                        Code.TryFormat(utf8Destination, out bytesWritten, format, provider);
                }
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly partial struct MeasureUtf8Fn<T> where T : unmanaged
            {
                public partial int Invoke(in T value);
            }

            [FunctionCallback<MeasureUtf8Fn<Utf8Handle>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8Flags>>]
            [FunctionCallback<MeasureUtf8Fn<FixedUtf8Name16>>]
            [FunctionCallback<MeasureUtf8Fn<FixedUtf16Name16>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8FormattableUnion>>]
            [FunctionCallback<MeasureUtf8Fn<Utf8FormattableTaggedUnion>>]
            [FunctionCallback<MeasureUtf8Fn<MeasureUtf8Fn<int>>>]
            public readonly partial struct GenericUtf8MeasureCallback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable
                {
                    Span<byte> scratch = stackalloc byte[128];
                    return value.TryFormat(scratch, out var written, default, null) ? written : -1;
                }
            }

            [FunctionCallback<MeasureUtf8Fn<FixedBuf4<int>>>]
            public readonly partial struct GenericInlineBufferCountCallback
            {
                public static int Invoke<TBuf>(in TBuf buffer) where TBuf : unmanaged, IInlineBuffer<TBuf, int> =>
                    TBuf.Length;
            }

            [FunctionCallback<MeasureUtf8Fn<FixedList4<int>>>]
            public readonly partial struct GenericInlineListCapacityCallback
            {
                public static int Invoke<TList>(in TList list) where TList : unmanaged, IInlineList<TList, int> =>
                    TList.Capacity;
            }

            [FunctionCallback<MeasureUtf8Fn<GenericInlineBufferCountCallback>>]
            public readonly partial struct GenericCallbackEquatableProbe
            {
                public static int Invoke<TCb>(in TCb cb) where TCb : unmanaged, IEquatable<TCb> =>
                    cb.Equals(cb) ? 1 : 0;
            }
            """;

        // Act
        var (updatedValid, validRunResult) = RunInProcessAndAssertZeroErrors(
            validSource,
            allowUnsafe: true,
            new HandleGenerator(),
            new BitfieldGenerator(),
            new InlineUtf8CStringGenerator(),
            new InlineUtf16CStringGenerator(),
            new InlineBufferGenerator(),
            new InlineListGenerator(),
            new CUnionGenerator(),
            new TaggedCUnionGenerator(),
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        // Assert
        Assert.Equal(13, validRunResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedValid);
    }

    [Fact]
    public async Task InProcess_NonUtf8FormattableGeneratedTypes_ReportFFI0030AndSkipCallbackGeneration()
    {
        // Arrange
        const string invalidSource = """
            using System;
            using System.Runtime.CompilerServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace Utf8ConstraintsInvalidNs;

            [InlineBuffer(4)]
            public partial struct RawBuf4<T>;

            public struct NonFormattableData
            {
                public int X;
            }

            [CUnion]
            public partial struct NonUtf8CUnion
            {
                public partial int ValidInt { get; set; }
                public partial NonFormattableData NonUtf8Member { get; set; }
            }

            [TaggedCUnion]
            public partial struct NonUtf8TaggedUnion
            {
                public readonly partial struct EmptyOk;

                public readonly partial struct BadPayload
                {
                    public readonly RawBuf4<byte> Buffer;
                }
            }

            [FunctionPointer]
            public readonly partial struct MeasureUtf8Fn<T> where T : unmanaged
            {
                public partial int Invoke(in T value);
            }

            [FunctionCallback<MeasureUtf8Fn<RawBuf4<byte>>>]
            public readonly partial struct RejectedInlineBufferUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }

            [FunctionCallback<MeasureUtf8Fn<NonUtf8CUnion>>]
            public readonly partial struct RejectedCUnionUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }

            [FunctionCallback<MeasureUtf8Fn<NonUtf8TaggedUnion>>]
            public readonly partial struct RejectedTaggedUnionUtf8Callback
            {
                public static int Invoke<T>(in T value) where T : unmanaged, IUtf8SpanFormattable => 0;
            }
            """;

        var ct = TestContext.Current.CancellationToken;
        var invalidComp = CreateCompilation(invalidSource, allowUnsafe: true);
        GeneratorDriver invalidDriver = CSharpGeneratorDriver.Create(
            new InlineBufferGenerator(),
            new CUnionGenerator(),
            new TaggedCUnionGenerator(),
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        // Act
        invalidDriver = invalidDriver.RunGeneratorsAndUpdateCompilation(invalidComp, out var updatedInvalidComp, out _, ct);
        var callbackOnlyTrees = RunGenerators(invalidSource, new FunctionCallbackGenerator()).GeneratedTrees;
        var postGenAnalyzerDiags = await updatedInvalidComp
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);

        // Assert
        Assert.Equal(4, invalidDriver.GetRunResult().GeneratedTrees.Length);
        Assert.Empty(callbackOnlyTrees);
        Assert.Equal(3, postGenAnalyzerDiags.Length);
        Assert.All(postGenAnalyzerDiags, static d => Assert.Equal("FFI0030", d.Id));
    }

    [Fact]
    public async Task InProcess_ComplexGenericUnificationAndConstraintSubstitution_GeneratesCleanly()
    {
        // Arrange
        const string source = """
            using System;
            using System.Runtime.CompilerServices;
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            [assembly: DisableRuntimeMarshalling]

            namespace ComplexUnificationInProcessNs;

            public struct Outer<TA>
            {
                public struct Inner<TB>
                {
                    public TA First;
                    public TB Second;
                }

                public struct PlainNested
                {
                    public TA Only;
                }
            }

            public sealed class CallbackBoxState
            {
                public int Counter;
            }

            public struct ComplexConstraintWitness :
                IComparable,
                IEquatable<byte[]>,
                IEquatable<Outer<int>.Inner<double>>,
                IEquatable<Outer<int>.PlainNested>,
                IEquatable<int[]>
            {
                public int CompareTo(object? obj) => 0;

                public bool Equals(byte[]? other) => other is not null;

                public bool Equals(Outer<int>.Inner<double> other) => other.First == 0;

                public bool Equals(Outer<int>.PlainNested other) => other.Only == 0;

                public bool Equals(int[]? other) => other is not null;
            }

            [FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
            public readonly unsafe partial struct ComplexUnifyTargetFn
            {
                public partial double Invoke(
                    int* itemPtr,
                    delegate* unmanaged<int, double> mapFn,
                    delegate* unmanaged<int, void> notifyFn,
                    Outer<int>.Inner<double> nestedPair,
                    GCHandle<int[]> arrayHandle,
                    GCHandle<CallbackBoxState> stateHandle,
                    ComplexConstraintWitness witness);
            }

            [FunctionCallback<ComplexUnifyTargetFn>]
            public readonly unsafe partial struct ComplexUnifyingCallback
            {
                public static U Invoke<T, U, V, TState>(
                    T* itemPtr,
                    delegate* unmanaged<T, U> mapFn,
                    delegate* unmanaged<T, void> notifyFn,
                    Outer<T>.Inner<U> nestedPair,
                    GCHandle<T[]> arrayHandle,
                    GCHandle<TState> stateHandle,
                    V witness)
                    where T : unmanaged, IEquatable<T>
                    where U : unmanaged, IComparable<U>
                    where V : struct, IComparable, IEquatable<byte[]>, IEquatable<Outer<T>.Inner<U>>, IEquatable<Outer<T>.PlainNested>, IEquatable<T[]>
                    where TState : class, new()
                {
                    notifyFn(*itemPtr);
                    return mapFn(*itemPtr);
                }
            }
            """;

        // Act
        var (updatedCompilation, runResult) = RunInProcessAndAssertZeroErrors(
            source,
            allowUnsafe: true,
            new FunctionPointerGenerator(),
            new FunctionCallbackGenerator());

        // Assert
        Assert.Equal(2, runResult.GeneratedTrees.Length);
        await AssertZeroAnalyzerDiagnosticsAsync(updatedCompilation);
    }
}
