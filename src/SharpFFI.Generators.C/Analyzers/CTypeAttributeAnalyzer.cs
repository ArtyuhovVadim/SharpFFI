using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Core.Analyzers;

namespace SharpFFI.Generators.C.Analyzers;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CTypeAttributeAnalyzer() : TypeAttributeAnalyzerBase(
    BitfieldSpec.Instance,
    CUnionSpec.Instance,
    FunctionCallbackSpec.Instance,
    FunctionPointerSpec.Instance,
    HandleSpec.Instance,
    InlineBufferSpec.Instance,
    InlineListSpec.Instance,
    InlineUtf8CStringSpec.Instance,
    InlineUtf16CStringSpec.Instance,
    TaggedCUnionSpec.Instance);
