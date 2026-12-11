using System.Diagnostics;

namespace SharpFFI.Primitives.Annotations;

/// <summary>
/// Specifies the unmanaged calling convention for a <see cref="FunctionPointerAttribute"/> wrapper.
/// </summary>
public enum UnmanagedCallingConvention
{
    /// <summary>
    /// Platform default unmanaged calling convention (<c>delegate* unmanaged&lt;...&gt;</c>), matching <see cref="System.Runtime.InteropServices.LibraryImportAttribute"/> and <see cref="System.Runtime.InteropServices.UnmanagedCallersOnlyAttribute"/> without explicit <c>CallConvs</c>.
    /// </summary>
    PlatformDefault = 0,

    /// <summary>
    /// C declaration calling convention (<c>delegate* unmanaged[Cdecl]&lt;...&gt;</c>).
    /// </summary>
    Cdecl = 1,

    /// <summary>
    /// Standard Win32 calling convention (<c>delegate* unmanaged[Stdcall]&lt;...&gt;</c>).
    /// </summary>
    Stdcall = 2,

    /// <summary>
    /// C++ member function <c>thiscall</c> calling convention (<c>delegate* unmanaged[Thiscall]&lt;...&gt;</c>).
    /// </summary>
    Thiscall = 3,

    /// <summary>
    /// Fastcall register calling convention (<c>delegate* unmanaged[Fastcall]&lt;...&gt;</c>).
    /// </summary>
    Fastcall = 4
}

/// <summary>
/// Generates a zero-overhead, blittable (<c>sizeof(nint)</c>) unmanaged function pointer struct around a single <see langword="partial"/> <c>Invoke</c> method declaration.
/// </summary>
/// <remarks>
/// <para>
/// Unlike raw <c>delegate* unmanaged</c>, the generated struct can be stored in <see cref="Span{T}"/>, generic collections, and FFI structs,
/// preserves parameter names and XML documentation, checks for <see langword="null"/> in <c>Invoke</c> (with zero-branch <c>InvokeUnchecked</c> for hot loops),
/// and supports <see langword="unmanaged"/> parameters/returns (including <see langword="in"/>, <see langword="ref"/>, and <see langword="out"/>) as well as zero-allocation <see langword="fixed"/> pinning (<c>GetPinnableReference()</c> and 1D arrays) without requiring <see langword="unsafe"/> at call sites.
/// </para>
/// <para>
/// Requires <c>&lt;AllowUnsafeBlocks&gt;true&lt;/AllowUnsafeBlocks&gt;</c> and <c>[assembly: DisableRuntimeMarshalling]</c> on the defining assembly.
/// </para>
/// </remarks>
[Conditional("SHARPFFI_COMPILE_TIME")]
[AttributeUsage(AttributeTargets.Struct)]
public sealed class FunctionPointerAttribute : TypeGeneratorAttribute
{
    /// <summary>
    /// Gets or sets the unmanaged calling convention (defaults to <see cref="UnmanagedCallingConvention.PlatformDefault"/>).
    /// </summary>
    public UnmanagedCallingConvention CallingConvention { get; set; } = UnmanagedCallingConvention.PlatformDefault;

    /// <summary>
    /// Gets or sets whether the GC transition is suppressed when invoking the unmanaged function (defaults to <see langword="false"/>).
    /// </summary>
    public bool SuppressGCTransition { get; set; }
}
