using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Generates a stateless <see cref="System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute"/> native callback trampoline
/// and an implicit zero-allocation conversion to <typeparamref name="TFunctionPointer"/> around a <see langword="static"/> <c>Invoke</c> method.
/// </summary>
/// <typeparam name="TFunctionPointer">The target <see cref="FunctionPointerAttribute"/> struct defining the unmanaged calling convention and ABI signature.</typeparam>
/// <remarks>
/// <para>
/// Multiple <see cref="FunctionCallbackAttribute{TFunctionPointer}"/> attributes can be applied to the same callback struct
/// to monomorphize a generic <c>static Invoke&lt;T&gt;(...)</c> implementation across multiple concrete unmanaged function pointer specializations at compile time.
/// </para>
/// <para>
/// Requires <c>&lt;AllowUnsafeBlocks&gt;true&lt;/AllowUnsafeBlocks&gt;</c> and <c>[assembly: DisableRuntimeMarshalling]</c> on the defining assembly.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct, AllowMultiple = true)]
public sealed class FunctionCallbackAttribute<TFunctionPointer> : TypeGeneratorAttribute
    where TFunctionPointer : struct;
