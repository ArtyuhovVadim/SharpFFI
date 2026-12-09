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
