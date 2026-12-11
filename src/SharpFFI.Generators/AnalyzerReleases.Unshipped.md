; Unshipped analyzer release
; https://github.com/dotnet/roslyn-analyzers/blob/main/src/Microsoft.CodeAnalysis.Analyzers/ReleaseTrackingAnalyzers.Help.md

### New Rules

Rule ID | Category | Severity | Notes
--------|----------|----------|--------------------
FFI0001 | Design   | Error    | Invalid inline length or capacity
FFI0002 | Design   | Error    | Modifier is not allowed
FFI0003 | Design   | Error    | Required modifier is missing
FFI0004 | Design   | Error    | Enclosing type must be partial
FFI0005 | Design   | Error    | Invalid underlying handle type
FFI0006 | Design   | Error    | Invalid generic type parameter count
FFI0007 | Design   | Error    | Conflicting SharpFFI generator attributes
FFI0008 | Design   | Error    | Invalid union layout configuration
FFI0009 | Design   | Error    | Instance field is not allowed in union
FFI0010 | Design   | Error    | Union declares no members
FFI0011 | Design   | Error    | Union member type must be unmanaged
FFI0012 | Design   | Error    | Union member must declare a getter
FFI0013 | Design   | Error    | Invalid tagged union discriminator type
FFI0014 | Design   | Error    | Invalid or duplicate tagged union variant discriminator
FFI0015 | Design   | Error    | Tagged C-union declares no variants
FFI0016 | Design   | Error    | Overlay union variant must start with discriminator field
FFI0017 | Design   | Error    | Invalid bitfield storage type
FFI0018 | Design   | Error    | Manual field or layout attribute is not allowed in bitfield
FFI0019 | Design   | Error    | Bitfield declares no bit properties
FFI0020 | Design   | Error    | Invalid bitfield property declaration
FFI0021 | Design   | Error    | Invalid bitfield width or offset
FFI0022 | Design   | Error    | Overlapping bitfield ranges
FFI0023 | Design   | Error    | Unsafe code blocks must be enabled
FFI0024 | Design   | Error    | DisableRuntimeMarshalling assembly attribute is required
FFI0025 | Design   | Error    | Type is not supported for unmanaged interop
FFI0026 | Design   | Error    | Manual field or layout attribute is not allowed in function pointer
FFI0027 | Design   | Error    | Invalid or missing Invoke partial method in function pointer
FFI0028 | Design   | Error    | Manual field or layout attribute is not allowed in function callback
FFI0029 | Design   | Error    | Invalid target function pointer type in [FunctionCallback]
FFI0030 | Design   | Error    | Invalid or missing static Invoke method in function callback
FFI0031 | Design   | Error    | Ref-like element type is not allowed
