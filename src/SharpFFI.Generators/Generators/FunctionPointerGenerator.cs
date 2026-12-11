using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Marshalling;

namespace SharpFFI.Generators.Generators;

public readonly record struct FunctionPointerContext(
    TargetStructInfo Target,
    string FnPtrMemberAccessibility,
    bool EmitFnPtrOperators,
    UnmanagedCallingConventionKind CallingConvention,
    bool SuppressGcTransition,
    MethodMarshalPlan InvokePlan);

public sealed class FunctionPointerSpec : TypeGenerationSpec<FunctionPointerContext>
{
    public const string AttributeFullName = "SharpFFI.Primitives.Annotations.FunctionPointerAttribute";
    public const string InvokeMethodName = "Invoke";

    public static readonly FunctionPointerSpec Instance = new();

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule(AttributeFullName)
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireAllowUnsafe()
            .RequireDisableRuntimeMarshalling()
    ];

    internal static (UnmanagedCallingConventionKind Convention, bool SuppressGcTransition) ReadOptions(AttributeData attribute)
    {
        var convention = UnmanagedCallingConventionKind.PlatformDefault;
        var suppressGcTransition = false;

        foreach (var pair in attribute.NamedArguments)
        {
            switch (pair.Key)
            {
                case "CallingConvention" when pair.Value.Value is int c and >= 0 and <= (int)UnmanagedCallingConventionKind.Fastcall:
                    convention = (UnmanagedCallingConventionKind)c;
                    break;
                case "SuppressGCTransition" when pair.Value.Value is bool s:
                    suppressGcTransition = s;
                    break;
            }
        }

        return (convention, suppressGcTransition);
    }

    internal static bool IsSameOrNestedWithin(INamedTypeSymbol inner, INamedTypeSymbol outer)
    {
        var targetOuter = outer.OriginalDefinition;
        for (var current = inner; current is not null; current = current.ContainingType)
        {
            if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, targetOuter))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool IsTypeAtLeastAsAccessibleAs(ITypeSymbol candidate, INamedTypeSymbol referenceStruct, Compilation compilation)
    {
        var requiredDomain = AccessibilityDomain.ForNamedType(referenceStruct, compilation);
        return IsTypeSupersetOfDomain(candidate, in requiredDomain, compilation);
    }

    internal static bool AreSignatureTypesAccessibleWithin(IMethodSymbol method, INamedTypeSymbol callerType, Compilation compilation)
    {
        if (!method.ReturnsVoid && !IsTypeAccessibleWithin(method.ReturnType, callerType, compilation))
        {
            return false;
        }

        foreach (var parameter in method.Parameters)
        {
            if (!IsTypeAccessibleWithin(parameter.Type, callerType, compilation))
            {
                return false;
            }
        }

        return true;
    }

    internal static (string MemberAccessibility, bool EmitOperators) ResolveFnPtrAccessibilities(
        INamedTypeSymbol structSymbol,
        ImmutableArray<ITypeSymbol> unmanagedAbiTypes,
        Compilation compilation)
    {
        var structDomain = AccessibilityDomain.ForNamedType(structSymbol, compilation);
        if (AreAllTypesSupersetOfDomain(unmanagedAbiTypes, in structDomain, compilation))
        {
            return ("public", true);
        }

        var internalDomain = structDomain.WithRequiresAssembly();
        if (AreAllTypesSupersetOfDomain(unmanagedAbiTypes, in internalDomain, compilation))
        {
            return ("internal", false);
        }

        return ("private", false);
    }

    private static bool IsTypeAccessibleWithin(ITypeSymbol type, INamedTypeSymbol callerType, Compilation compilation)
    {
        switch (type)
        {
            case ITypeParameterSymbol:
                return true;
            case IPointerTypeSymbol ptr:
                return IsTypeAccessibleWithin(ptr.PointedAtType, callerType, compilation);
            case IArrayTypeSymbol arr:
                return IsTypeAccessibleWithin(arr.ElementType, callerType, compilation);
            case IFunctionPointerTypeSymbol fnPtr:
                if (!fnPtr.Signature.ReturnsVoid && !IsTypeAccessibleWithin(fnPtr.Signature.ReturnType, callerType, compilation))
                {
                    return false;
                }

                foreach (var param in fnPtr.Signature.Parameters)
                {
                    if (!IsTypeAccessibleWithin(param.Type, callerType, compilation))
                    {
                        return false;
                    }
                }

                return true;
            case INamedTypeSymbol named:
                if (!compilation.IsSymbolAccessibleWithin(named, callerType))
                {
                    return false;
                }

                for (var current = named; current is not null; current = current.ContainingType)
                {
                    foreach (var arg in current.TypeArguments)
                    {
                        if (!IsTypeAccessibleWithin(arg, callerType, compilation))
                        {
                            return false;
                        }
                    }
                }

                return true;
            default:
                return true;
        }
    }

    private static bool AreAllTypesSupersetOfDomain(
        ImmutableArray<ITypeSymbol> types,
        in AccessibilityDomain requiredDomain,
        Compilation compilation)
    {
        foreach (var type in types)
        {
            if (!IsTypeSupersetOfDomain(type, in requiredDomain, compilation))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsTypeSupersetOfDomain(
        ITypeSymbol type,
        in AccessibilityDomain requiredDomain,
        Compilation compilation)
    {
        switch (type)
        {
            case ITypeParameterSymbol:
                return true;
            case IPointerTypeSymbol ptr:
                return IsTypeSupersetOfDomain(ptr.PointedAtType, in requiredDomain, compilation);
            case IArrayTypeSymbol arr:
                return IsTypeSupersetOfDomain(arr.ElementType, in requiredDomain, compilation);
            case IFunctionPointerTypeSymbol fnPtr:
                if (!fnPtr.Signature.ReturnsVoid && !IsTypeSupersetOfDomain(fnPtr.Signature.ReturnType, in requiredDomain, compilation))
                {
                    return false;
                }

                foreach (var p in fnPtr.Signature.Parameters)
                {
                    if (!IsTypeSupersetOfDomain(p.Type, in requiredDomain, compilation))
                    {
                        return false;
                    }
                }

                return true;
            case INamedTypeSymbol named:
                var namedDomain = AccessibilityDomain.ForNamedType(named, compilation);
                if (!namedDomain.Contains(in requiredDomain))
                {
                    return false;
                }

                for (var current = named; current is not null; current = current.ContainingType)
                {
                    foreach (var arg in current.TypeArguments)
                    {
                        if (!IsTypeSupersetOfDomain(arg, in requiredDomain, compilation))
                        {
                            return false;
                        }
                    }
                }

                return true;
            default:
                return true;
        }
    }

    private static bool DerivesFromOrEquals(INamedTypeSymbol candidate, INamedTypeSymbol baseRoot)
    {
        var targetBase = baseRoot.OriginalDefinition;
        for (var current = candidate; current is not null; current = current.BaseType)
        {
            if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, targetBase))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsInsideProtectedScope(INamedTypeSymbol scope, INamedTypeSymbol protectedRoot)
    {
        for (var current = scope; current is not null; current = current.ContainingType)
        {
            if (DerivesFromOrEquals(current, protectedRoot))
            {
                return true;
            }
        }

        return false;
    }

    public override void Analyze(SymbolAnalysisContext context, AttributeData attribute)
    {
        var symbol = (INamedTypeSymbol)context.Symbol;
        var cancellationToken = context.CancellationToken;

        foreach (var attr in symbol.EnumerateStructLayoutAttributes())
        {
            var location = attr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.FunctionPointerMemberNotAllowedError,
                location,
                symbol.Name,
                "[StructLayout]"));
        }

        foreach (var member in symbol.EnumerateUserInstanceStateMembers())
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.FunctionPointerMemberNotAllowedError,
                member.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                member.Name));
        }

        var candidates = symbol.FindOrdinaryMethods(InvokeMethodName);
        if (candidates.Count == 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionPointerInvokeMethodError,
                symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                "no 'Invoke' method was found"));
            return;
        }

        if (candidates.Count > 1)
        {
            foreach (var duplicate in candidates)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionPointerInvokeMethodError,
                    duplicate.Locations.FirstOrDefault() ?? Location.None,
                    symbol.Name,
                    "multiple 'Invoke' overloads are not allowed; a function pointer wraps a single ABI signature"));
            }

            return;
        }

        var invoke = candidates[0];
        var invokeLoc = invoke.Locations.FirstOrDefault() ?? Location.None;
        var validMethodShape = true;

        if (invoke.IsStatic)
        {
            validMethodShape = false;
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionPointerInvokeMethodError,
                invokeLoc,
                symbol.Name,
                "'Invoke' cannot be static"));
        }

        var hasUserBody = !invoke.IsPartialDefinition ||
                          (invoke.PartialImplementationPart is { } implPart &&
                           implPart.DeclaringSyntaxReferences.Any(static r => !r.SyntaxTree.FilePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)));

        if (hasUserBody)
        {
            validMethodShape = false;
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionPointerInvokeMethodError,
                invokeLoc,
                symbol.Name,
                "'Invoke' must be declared as a 'partial' method without a body"));
        }

        if (invoke.Arity != 0)
        {
            validMethodShape = false;
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionPointerInvokeMethodError,
                invokeLoc,
                symbol.Name,
                "'Invoke' cannot declare method-level generic type parameters"));
        }

        if (!validMethodShape)
        {
            return;
        }

        _ = InteropMarshallerResolver.TryBuildMethodPlan(
            invoke,
            context.Compilation,
            context.ReportDiagnostic,
            cancellationToken,
            out _,
            out _);
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in FunctionPointerContext context, CancellationToken token)
    {
        if (string.IsNullOrEmpty(context.InvokePlan.MethodName))
        {
            return false;
        }

        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        return !symbol.HasStructLayoutAttribute() && !symbol.HasUserInstanceStateMembers();
    }

    public override FunctionPointerContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target, CancellationToken token)
    {
        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];
        var compilation = generatorContext.SemanticModel.Compilation;
        var (convention, suppressGcTransition) = ReadOptions(attribute);

        var candidates = symbol.FindOrdinaryMethods(InvokeMethodName);
        if (candidates.Count != 1)
        {
            return new FunctionPointerContext(target, "public", false, convention, suppressGcTransition, default);
        }

        var invoke = candidates[0];
        if (invoke.IsStatic || !invoke.IsPartialDefinition || invoke.PartialImplementationPart is not null || invoke.Arity != 0)
        {
            return new FunctionPointerContext(target, "public", false, convention, suppressGcTransition, default);
        }

        if (!InteropMarshallerResolver.TryBuildMethodPlan(
            invoke,
            compilation,
            reportDiagnostic: null,
            token,
            out var plan,
            out var unmanagedAbiTypes))
        {
            return new FunctionPointerContext(target, "public", false, convention, suppressGcTransition, default);
        }

        var (fnPtrVisibility, emitFnPtrOperators) = ResolveFnPtrAccessibilities(symbol, unmanagedAbiTypes, compilation);

        return new FunctionPointerContext(
            target,
            fnPtrVisibility,
            emitFnPtrOperators,
            convention,
            suppressGcTransition,
            plan);
    }

    private readonly struct AccessibilityDomain
    {
        private readonly bool _isInaccessible;
        private readonly bool _isFileLocal;
        private readonly bool _requiresAssembly;
        private readonly INamedTypeSymbol? _privateScope;
        private readonly ImmutableArray<(INamedTypeSymbol Root, bool OrInternal)> _protectedRoots;

        private static AccessibilityDomain Inaccessible => new(true, false, false, null, ImmutableArray<(INamedTypeSymbol, bool)>.Empty);

        private static AccessibilityDomain PublicEverywhere => new(false, false, false, null, ImmutableArray<(INamedTypeSymbol, bool)>.Empty);

        public static AccessibilityDomain ForNamedType(INamedTypeSymbol symbol, Compilation compilation)
        {
            if (!SymbolEqualityComparer.Default.Equals(symbol.ContainingAssembly, compilation.Assembly))
            {
                var allPublic = true;
                List<(INamedTypeSymbol Root, bool OrInternal)>? externalRoots = null;
                var accessibleToAssembly = compilation.IsSymbolAccessibleWithin(symbol, compilation.Assembly);

                for (var current = symbol; current is not null; current = current.ContainingType)
                {
                    if (current.DeclaredAccessibility == Accessibility.Public)
                    {
                        continue;
                    }

                    allPublic = false;
                    if (!accessibleToAssembly)
                    {
                        if (current.DeclaredAccessibility is Accessibility.Protected or Accessibility.ProtectedOrInternal &&
                            current.ContainingType is { } extParent)
                        {
                            (externalRoots ??= []).Add((extParent.OriginalDefinition, false));
                        }
                        else
                        {
                            return Inaccessible;
                        }
                    }
                }

                if (allPublic)
                {
                    return PublicEverywhere;
                }

                return externalRoots is null
                    ? new AccessibilityDomain(false, false, requiresAssembly: true, null, ImmutableArray<(INamedTypeSymbol, bool)>.Empty)
                    : new AccessibilityDomain(false, false, requiresAssembly: false, null, [.. externalRoots]);
            }

            var requiresAssembly = false;
            INamedTypeSymbol? innermostPrivateScope = null;
            List<(INamedTypeSymbol Root, bool OrInternal)>? roots = null;

            for (var current = symbol; current is not null; current = current.ContainingType)
            {
                if (current.IsFileLocal)
                {
                    return new AccessibilityDomain(
                        isInaccessible: false,
                        isFileLocal: true,
                        requiresAssembly: true,
                        privateScope: (current.ContainingType ?? current).OriginalDefinition,
                        protectedRoots: ImmutableArray<(INamedTypeSymbol, bool)>.Empty);
                }

                switch (current.DeclaredAccessibility)
                {
                    case Accessibility.Public:
                        break;
                    case Accessibility.Internal:
                        requiresAssembly = true;
                        break;
                    case Accessibility.ProtectedOrInternal:
                        if (current.ContainingType is { } poiParent)
                        {
                            (roots ??= []).Add((poiParent.OriginalDefinition, true));
                        }
                        else
                        {
                            requiresAssembly = true;
                        }

                        break;
                    case Accessibility.Protected:
                        if (current.ContainingType is { } protParent)
                        {
                            (roots ??= []).Add((protParent.OriginalDefinition, false));
                        }

                        break;
                    case Accessibility.ProtectedAndInternal:
                        requiresAssembly = true;
                        if (current.ContainingType is { } paiParent)
                        {
                            (roots ??= []).Add((paiParent.OriginalDefinition, false));
                        }

                        break;
                    case Accessibility.Private:
                        requiresAssembly = true;
                        innermostPrivateScope ??= (current.ContainingType ?? current).OriginalDefinition;
                        break;
                }
            }

            return new AccessibilityDomain(
                isInaccessible: false,
                isFileLocal: false,
                requiresAssembly: requiresAssembly,
                privateScope: innermostPrivateScope,
                protectedRoots: roots is null ? ImmutableArray<(INamedTypeSymbol, bool)>.Empty : [.. roots]);
        }

        private AccessibilityDomain(
            bool isInaccessible,
            bool isFileLocal,
            bool requiresAssembly,
            INamedTypeSymbol? privateScope,
            ImmutableArray<(INamedTypeSymbol Root, bool OrInternal)> protectedRoots)
        {
            _isInaccessible = isInaccessible;
            _isFileLocal = isFileLocal;
            _requiresAssembly = requiresAssembly;
            _privateScope = privateScope;
            _protectedRoots = protectedRoots;
        }

        public AccessibilityDomain WithRequiresAssembly() => new(_isInaccessible, _isFileLocal, requiresAssembly: true, _privateScope, _protectedRoots);

        public bool Contains(in AccessibilityDomain subset)
        {
            if (_isInaccessible || _isFileLocal || subset._isInaccessible)
            {
                return false;
            }

            if (_privateScope is { } supPriv &&
                (subset._privateScope is not { } subPriv || !IsSameOrNestedWithin(subPriv, supPriv)))
            {
                return false;
            }

            if (_requiresAssembly && !subset._requiresAssembly && subset._privateScope is null)
            {
                return false;
            }

            foreach (var (supRoot, supOrInternal) in _protectedRoots)
            {
                if (supOrInternal && (subset._requiresAssembly || subset._privateScope is not null))
                {
                    continue;
                }

                if (subset._privateScope is { } subScope && IsInsideProtectedScope(subScope, supRoot))
                {
                    continue;
                }

                var matched = false;
                foreach (var (subRoot, subOrInternal) in subset._protectedRoots)
                {
                    if ((!subOrInternal || supOrInternal) && DerivesFromOrEquals(subRoot, supRoot))
                    {
                        matched = true;
                        break;
                    }
                }

                if (!matched)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class FunctionPointerGenerator() : TypeGenerator<FunctionPointerContext>(FunctionPointerSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.Diagnostics;
        using System.Diagnostics.CodeAnalysis;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        """;

    private static string FormatFactoriesSection(string name, string fnPtrType, string fnPtrAccessibility)
    {
        var untypedFactory = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} FromPointer(global::SharpFFI.Primitives.Ptr pointer) => new(pointer);
            """;

        if (fnPtrAccessibility == "private")
        {
            return untypedFactory;
        }

        var typedFactory = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {fnPtrAccessibility} static {name} FromPointer({fnPtrType} pointer) => new(pointer);
            """;

        return fnPtrAccessibility == "public" ? $"{typedFactory}\n\n{untypedFactory}" : $"{untypedFactory}\n\n{typedFactory}";
    }

    private static string FormatPrivateFactorySection(string name, string fnPtrType, string fnPtrAccessibility) => fnPtrAccessibility switch
    {
        "private" => $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            private static {name} FromPointer({fnPtrType} pointer) => new(pointer);
            """,
        _ => string.Empty
    };

    private static string FormatConstructorsSection(string rawName, string fnPtrType, string fnPtrAccessibility)
    {
        var typedCtor = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {fnPtrAccessibility} {rawName}({fnPtrType} pointer) => _pointer = pointer;
            """;

        var untypedCtor = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {rawName}(global::SharpFFI.Primitives.Ptr pointer) => _pointer = ({fnPtrType})pointer.Value;
            """;

        return fnPtrAccessibility == "public" ? $"{typedCtor}\n\n{untypedCtor}" : $"{untypedCtor}\n\n{typedCtor}";
    }

    private static string FormatPropertiesSection(string fnPtrType, string fnPtrAccessibility)
    {
        var addressProp = """
            public global::SharpFFI.Primitives.Ptr Address
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => new(_pointer);
            }
            """;

        var pointerProp = $$"""
            {{fnPtrAccessibility}} {{fnPtrType}} Pointer
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => _pointer;
            }
            """;

        var isNullProp = """
            public bool IsNull
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => _pointer == null;
            }
            """;

        return fnPtrAccessibility == "public" ? $"{addressProp}\n\n{pointerProp}\n\n{isNullProp}" : $"{addressProp}\n\n{isNullProp}\n\n{pointerProp}";
    }

    private static string FormatStaticHelpersSection(string name, string displayName, string fnPtrType, string fnPtrAccessibility)
    {
        var throwHelper = $$"""
            [DoesNotReturn]
            private static void ThrowNullFunctionPointer() =>
                throw new global::System.NullReferenceException($"Cannot invoke null function pointer '{{displayName}}'.");
            """;

        var privateFactory = FormatPrivateFactorySection(name, fnPtrType, fnPtrAccessibility);
        return string.IsNullOrEmpty(privateFactory) ? throwHelper : $"{privateFactory}\n\n{throwHelper}";
    }

    private static string FormatInvokeMethods(string structDeclarationName, in MethodMarshalPlan plan)
    {
        var partialParameters = InteropCallStubEmitter.FormatPartialParameterList(in plan);
        var fullParameters = InteropCallStubEmitter.FormatFullParameterList(in plan);
        var returnType = plan.ReturnTypeFullName;
        var checkedBody = SymbolExtensions.IndentBlock(
            InteropCallStubEmitter.EmitCallBody(in plan, "this._pointer", $"{structDeclarationName}.ThrowNullFunctionPointer()"));
        var uncheckedBody = SymbolExtensions.IndentBlock(
            InteropCallStubEmitter.EmitCallBody(in plan, "this._pointer", nullCheckThrowExpression: null));

        return $$"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {{plan.PartialModifiersPrefix}} {{returnType}} {{plan.MethodName}}({{partialParameters}})
            {
            {{checkedBody}}
            }

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            {{plan.UncheckedModifiersPrefix}} {{returnType}} {{plan.MethodName}}Unchecked({{fullParameters}})
            {
            {{uncheckedBody}}
            }
            """;
    }

    private static string FormatInstanceMethodsSection(FunctionPointerContext context)
    {
        var name = context.Target.DeclarationName;
        var rawDisplayName = context.Target.RawName.TrimStart('@');
        var displayHeader = $"{context.Target.DisplayName}{context.InvokePlan.DisplaySignature}";
        var invokeBlock = FormatInvokeMethods(name, context.InvokePlan);
        var invokeVisibility = context.InvokePlan.Accessibility;

        var overrides = $$"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public override bool Equals(object? obj) => obj is {{name}} other && Equals(other);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public override int GetHashCode() => ((nuint)_pointer).GetHashCode();

            public override string ToString() => $"{{displayHeader}} @ 0x{(nuint)_pointer:X}";
            """;

        var publicRegular = $$"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool Equals({{name}} other) => (nuint)_pointer == (nuint)other._pointer;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public int CompareTo({{name}} other) => ((nuint)_pointer).CompareTo((nuint)other._pointer);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public int CompareTo(object? obj) => obj switch
            {
                null => 1,
                {{name}} other => CompareTo(other),
                _ => throw new global::System.ArgumentException("Object must be of type {{rawDisplayName}}.", nameof(obj))
            };

            public string ToString(string? format, IFormatProvider? formatProvider = null) => string.IsNullOrEmpty(format) ? ToString() : ((nuint)_pointer).ToString(format, formatProvider);

            public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => format.IsEmpty switch
            {
                true => global::System.MemoryExtensions.TryWrite(destination, provider, $"{{displayHeader}} @ 0x{(nuint)_pointer:X}", out charsWritten),
                false => ((nuint)_pointer).TryFormat(destination, out charsWritten, format, provider)
            };

            public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format = default, IFormatProvider? provider = null) => format.IsEmpty switch
            {
                true => global::System.Text.Unicode.Utf8.TryWrite(utf8Destination, provider, $"{{displayHeader}} @ 0x{(nuint)_pointer:X}", out bytesWritten),
                false => ((nuint)_pointer).TryFormat(utf8Destination, out bytesWritten, format, provider)
            };
            """;

        return invokeVisibility == "public" ? $"{overrides}\n\n{invokeBlock}\n\n{publicRegular}" : $"{overrides}\n\n{publicRegular}\n\n{invokeBlock}";
    }

    private static string FormatOperatorsSection(string name, string fnPtrType, bool emitFnPtrOperators)
    {
        var unary = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !({name} value) => value._pointer == null;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator true({name} value) => value._pointer != null;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator false({name} value) => value._pointer == null;
            """;

        var selfComparisons = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==({name} left, {name} right) => (nuint)left._pointer == (nuint)right._pointer;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=({name} left, {name} right) => (nuint)left._pointer != (nuint)right._pointer;
            """;

        var comparisons = emitFnPtrOperators switch
        {
            true => $"""
                {selfComparisons}

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator ==({name} left, {fnPtrType} right) => (nuint)left._pointer == (nuint)right;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !=({name} left, {fnPtrType} right) => (nuint)left._pointer != (nuint)right;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator ==({fnPtrType} left, {name} right) => (nuint)left == (nuint)right._pointer;

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static bool operator !=({fnPtrType} left, {name} right) => (nuint)left != (nuint)right._pointer;
                """,
            false => selfComparisons
        };

        var relational = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator <({name} left, {name} right) => (nuint)left._pointer < (nuint)right._pointer;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator >({name} left, {name} right) => (nuint)left._pointer > (nuint)right._pointer;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator <=({name} left, {name} right) => (nuint)left._pointer <= (nuint)right._pointer;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator >=({name} left, {name} right) => (nuint)left._pointer >= (nuint)right._pointer;
            """;

        var explicitConversions = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static explicit operator global::SharpFFI.Primitives.Ptr({name} value) => new(value._pointer);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static explicit operator {name}(global::SharpFFI.Primitives.Ptr pointer) => new(pointer);
            """;

        var conversions = emitFnPtrOperators switch
        {
            true => $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {name}({fnPtrType} pointer) => new(pointer);

                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {fnPtrType}({name} value) => value._pointer;

                {explicitConversions}
                """,
            false => explicitConversions
        };

        return $"{unary}\n\n{comparisons}\n\n{relational}\n\n{conversions}";
    }

    protected override string GenerateSource(FunctionPointerContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var rawName = target.RawName;
        var displayName = target.DisplayName;
        var plan = context.InvokePlan;

        var fnPtrType = InteropCallStubEmitter.FormatFunctionPointerType(in plan, context.CallingConvention, context.SuppressGcTransition);

        var docComment = $"""
            /// <remarks>
            /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, blittable):</b>
            /// <c>sizeof == sizeof(nint)</c>, <c>alignof == sizeof(nint)</c>, single field <c>[0..sizeof(nint)): {SymbolExtensions.EscapeXml(fnPtrType)} _pointer</c>.
            /// </remarks>
            """;

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: docComment,
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: $"""
                {target.Accessibility} readonly unsafe partial struct {name} :
                    IEquatable<{name}>,
                    IComparable<{name}>,
                    IComparable,
                    IComparisonOperators<{name}, {name}, bool>,
                    ISpanFormattable,
                    IUtf8SpanFormattable
                """,
            members:
            [
                $"private readonly {fnPtrType} _pointer;",
                $"public static {name} Null => default;",
                FormatFactoriesSection(name, fnPtrType, context.FnPtrMemberAccessibility),
                FormatConstructorsSection(rawName, fnPtrType, context.FnPtrMemberAccessibility),
                FormatPropertiesSection(fnPtrType, context.FnPtrMemberAccessibility),
                FormatStaticHelpersSection(name, displayName, fnPtrType, context.FnPtrMemberAccessibility),
                FormatInstanceMethodsSection(context),
                FormatOperatorsSection(name, fnPtrType, context.EmitFnPtrOperators)
            ]);
    }
}
