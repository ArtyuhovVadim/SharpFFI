using System.Collections.Immutable;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace SharpFFI.Generators.Core.Marshalling;

public static class InteropMarshallerResolver
{
    private const string MarshalUsingAttributeFullName = "System.Runtime.InteropServices.Marshalling.MarshalUsingAttribute";
    private const string MarshalAsAttributeFullName = "System.Runtime.InteropServices.MarshalAsAttribute";
    private const string GetPinnableReferenceMethodName = "GetPinnableReference";

    public static bool TryBuildMethodPlan(
        IMethodSymbol method,
        Compilation compilation,
        Action<Diagnostic>? reportDiagnostic,
        CancellationToken cancellationToken,
        out MethodMarshalPlan plan)
    {
        var ownerName = method.ContainingType is { } containing ? $"{containing.Name}.{method.Name}" : method.Name;
        var allValid = true;

        if (!TryResolveUnmanagedReturn(method, ownerName, locationOverride: null, reportDiagnostic, cancellationToken, out var returnTypeFullName))
        {
            allValid = false;
        }

        var paramsBuilder = ImmutableArray.CreateBuilder<ParameterMarshalPlan>(method.Parameters.Length);
        foreach (var parameter in method.Parameters)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (TryResolveForwardParameter(parameter, method.ContainingType, compilation, ownerName, reportDiagnostic, cancellationToken, out var paramPlan))
            {
                paramsBuilder.Add(paramPlan);
            }
            else
            {
                allValid = false;
            }
        }

        if (!allValid)
        {
            plan = default;
            return false;
        }

        var (partialPrefix, uncheckedPrefix) = BuildInvokeModifierPrefixes(method, cancellationToken);
        plan = new MethodMarshalPlan(
            MethodName: method.Name,
            Accessibility: method.DeclaredAccessibility.FormatAccessibility(),
            PartialModifiersPrefix: partialPrefix,
            UncheckedModifiersPrefix: uncheckedPrefix,
            DisplaySignature: BuildDisplaySignature(method),
            ReturnsVoid: method.ReturnsVoid,
            ReturnTypeFullName: returnTypeFullName,
            Parameters: new EquatableArray<ParameterMarshalPlan>(paramsBuilder.ToImmutable()));
        return true;
    }

    public static bool TryBuildReverseMethodPlan(
        IMethodSymbol method,
        string ownerName,
        Location? locationOverride,
        Action<Diagnostic>? reportDiagnostic,
        CancellationToken cancellationToken,
        out ReverseMethodMarshalPlan plan)
    {
        var allValid = true;

        if (!TryResolveUnmanagedReturn(method, ownerName, locationOverride, reportDiagnostic, cancellationToken, out var returnTypeFullName))
        {
            allValid = false;
        }

        var paramsBuilder = ImmutableArray.CreateBuilder<ReverseParameterMarshalPlan>(method.Parameters.Length);
        foreach (var parameter in method.Parameters)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (TryResolveReverseParameter(parameter, ownerName, locationOverride, reportDiagnostic, out var paramPlan))
            {
                paramsBuilder.Add(paramPlan);
            }
            else
            {
                allValid = false;
            }
        }

        if (!allValid)
        {
            plan = default;
            return false;
        }

        plan = new ReverseMethodMarshalPlan(
            ReturnsVoid: method.ReturnsVoid,
            ReturnTypeFullName: returnTypeFullName,
            Parameters: new EquatableArray<ReverseParameterMarshalPlan>(paramsBuilder.ToImmutable()));
        return true;
    }

    private static bool TryResolveUnmanagedReturn(
        IMethodSymbol method,
        string ownerName,
        Location? locationOverride,
        Action<Diagnostic>? reportDiagnostic,
        CancellationToken cancellationToken,
        out string returnTypeFullName)
    {
        returnTypeFullName = "void";
        var returnLocation = reportDiagnostic is not null
            ? (locationOverride ?? GetReturnLocation(method, cancellationToken))
            : Location.None;

        if (method.ReturnsByRef || method.ReturnsByRefReadonly)
        {
            ReportUnsupported(reportDiagnostic, returnLocation, ownerName, "return", method.ReturnType, "ref return is not supported in unmanaged interop");
            return false;
        }

        if (HasForbiddenMarshalAttribute(method.GetReturnTypeAttributes(), out var forbiddenAttr))
        {
            ReportUnsupported(reportDiagnostic, returnLocation, ownerName, "return", method.ReturnType, $"[{forbiddenAttr}] is not supported; use unmanaged SharpFFI primitives");
            return false;
        }

        if (method.ReturnsVoid)
        {
            return true;
        }

        var returnType = method.ReturnType;
        if (!returnType.IsUnmanagedType)
        {
            ReportUnsupported(reportDiagnostic, returnLocation, ownerName, "return", returnType, "return type must be an unmanaged C ABI type");
            return false;
        }

        if (!ValidateClrUnmanagedAbiType(returnType, isByValue: true, out var abiError))
        {
            ReportUnsupported(reportDiagnostic, returnLocation, ownerName, "return", returnType, abiError);
            return false;
        }

        returnTypeFullName = returnType.GetFullyQualifiedName();
        return true;
    }

    private static bool TryResolveForwardParameter(
        IParameterSymbol parameter,
        INamedTypeSymbol? containingType,
        Compilation compilation,
        string ownerName,
        Action<Diagnostic>? reportDiagnostic,
        CancellationToken cancellationToken,
        out ParameterMarshalPlan plan)
    {
        plan = default;
        var location = reportDiagnostic is not null
            ? (parameter.Locations.FirstOrDefault() ?? Location.None)
            : Location.None;

        if (HasForbiddenMarshalAttribute(parameter.GetAttributes(), out var forbiddenAttr))
        {
            ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, parameter.Type, $"[{forbiddenAttr}] is not supported; use unmanaged SharpFFI primitives or fixed-pinnable buffers");
            return false;
        }

        var paramType = parameter.Type;
        var refMode = MapRefMode(parameter.RefKind);
        var escapedName = SymbolExtensions.EscapeIdentifier(parameter.Name);
        var (partialSig, fullSig) = FormatParameterSignatures(parameter, escapedName, cancellationToken);

        if (paramType.IsUnmanagedType)
        {
            var isDirect = refMode == ParameterRefMode.None;
            if (!ValidateClrUnmanagedAbiType(paramType, isByValue: isDirect, out var abiError))
            {
                ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, paramType, abiError);
                return false;
            }

            var managedFull = paramType.GetFullyQualifiedName();
            plan = new ParameterMarshalPlan(
                Name: parameter.Name,
                EscapedName: escapedName,
                PartialSignatureDeclaration: partialSig,
                FullSignatureDeclaration: fullSig,
                RefMode: refMode,
                UnmanagedTypeFullName: isDirect ? managedFull : $"{managedFull}*",
                Strategy: isDirect ? MarshalStrategyKind.BlittableDirect : MarshalStrategyKind.BlittableByRefPin,
                RequiresKeepAlive: false);
            return true;
        }

        if (refMode != ParameterRefMode.None)
        {
            ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, paramType, "only unmanaged types can be passed by reference (in, ref, out)");
            return false;
        }

        if (TryResolveFixedPinnable(paramType, containingType, compilation, out var pinnedElementType, out var requiresKeepAlive, out var pinError) &&
            pinnedElementType is not null)
        {
            plan = new ParameterMarshalPlan(
                Name: parameter.Name,
                EscapedName: escapedName,
                PartialSignatureDeclaration: partialSig,
                FullSignatureDeclaration: fullSig,
                RefMode: ParameterRefMode.None,
                UnmanagedTypeFullName: $"{pinnedElementType.GetFullyQualifiedName()}*",
                Strategy: MarshalStrategyKind.FixedPinnable,
                RequiresKeepAlive: requiresKeepAlive);
            return true;
        }

        ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, paramType, pinError);
        return false;
    }

    private static bool TryResolveReverseParameter(
        IParameterSymbol parameter,
        string ownerName,
        Location? locationOverride,
        Action<Diagnostic>? reportDiagnostic,
        out ReverseParameterMarshalPlan plan)
    {
        plan = default;
        var location = reportDiagnostic is not null
            ? (locationOverride ?? parameter.Locations.FirstOrDefault() ?? Location.None)
            : Location.None;

        if (HasForbiddenMarshalAttribute(parameter.GetAttributes(), out var forbiddenAttr))
        {
            ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, parameter.Type, $"[{forbiddenAttr}] is not supported in [FunctionCallback]");
            return false;
        }

        var paramType = parameter.Type;
        if (!paramType.IsUnmanagedType)
        {
            ReportUnsupported(
                reportDiagnostic,
                location,
                ownerName,
                parameter.Name,
                paramType,
                "[FunctionCallback] requires strictly unmanaged parameter types (use Ptr<T>, ReadOnlyPtr<T>, or ReadOnlyUtf8CString)");
            return false;
        }

        var refMode = MapRefMode(parameter.RefKind);
        var isDirect = refMode == ParameterRefMode.None;
        if (!ValidateClrUnmanagedAbiType(paramType, isByValue: isDirect, out var abiError))
        {
            ReportUnsupported(reportDiagnostic, location, ownerName, parameter.Name, paramType, abiError);
            return false;
        }

        var managedFull = paramType.GetFullyQualifiedName();
        plan = new ReverseParameterMarshalPlan(
            Name: parameter.Name,
            RefMode: refMode,
            UnmanagedTypeFullName: isDirect ? managedFull : $"{managedFull}*");
        return true;
    }

    private static bool TryResolveFixedPinnable(
        ITypeSymbol type,
        INamedTypeSymbol? containingType,
        Compilation compilation,
        out ITypeSymbol? pinnedElementType,
        out bool requiresKeepAlive,
        out string errorReason)
    {
        pinnedElementType = null;
        requiresKeepAlive = false;
        errorReason = "parameter type must be unmanaged, a 1D unmanaged array, or implement 'ref [readonly] T GetPinnableReference()' where T is unmanaged";

        if (type is IArrayTypeSymbol { IsSZArray: true, ElementType: var arrayElement })
        {
            if (!arrayElement.IsUnmanagedType)
            {
                errorReason = $"array element type '{arrayElement.GetShortName()}' is not unmanaged";
                return false;
            }

            if (!ValidateClrUnmanagedAbiType(arrayElement, isByValue: false, out errorReason))
            {
                return false;
            }

            pinnedElementType = arrayElement;
            return true;
        }

        if (type is not INamedTypeSymbol { TypeKind: TypeKind.Struct or TypeKind.Class, IsStatic: false } named)
        {
            return false;
        }

        for (var current = named; current is not null; current = current.BaseType)
        {
            foreach (var member in current.GetMembers(GetPinnableReferenceMethodName))
            {
                if (member is not IMethodSymbol { MethodKind: MethodKind.Ordinary, IsStatic: false, Arity: 0, Parameters.Length: 0 } method)
                {
                    continue;
                }

                var isAccessible = containingType is not null
                    ? compilation.IsSymbolAccessibleWithin(method, containingType)
                    : method.DeclaredAccessibility == Accessibility.Public;

                if (!isAccessible)
                {
                    continue;
                }

                if (!method.ReturnsByRef && !method.ReturnsByRefReadonly)
                {
                    errorReason = $"'{named.GetShortName()}.GetPinnableReference()' must return 'ref T' or 'ref readonly T'";
                    return false;
                }

                if (!method.ReturnType.IsUnmanagedType)
                {
                    errorReason = $"'{named.GetShortName()}.GetPinnableReference()' element type '{method.ReturnType.GetShortName()}' is not unmanaged";
                    return false;
                }

                if (!ValidateClrUnmanagedAbiType(method.ReturnType, isByValue: false, out errorReason))
                {
                    return false;
                }

                pinnedElementType = method.ReturnType;
                requiresKeepAlive = named.IsReferenceType && named.SpecialType != SpecialType.System_String;
                return true;
            }
        }

        return false;
    }

    private static bool ValidateClrUnmanagedAbiType(ITypeSymbol type, bool isByValue, out string reason)
    {
        var visited = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
        return ValidateClrUnmanagedAbiTypeCore(type, isByValue, visited, out reason);
    }

    private static bool ValidateClrUnmanagedAbiTypeCore(
        ITypeSymbol type,
        bool isByValue,
        HashSet<ITypeSymbol> visited,
        out string reason)
    {
        reason = string.Empty;

        if (type is IPointerTypeSymbol ptr)
        {
            return ValidateClrUnmanagedAbiTypeCore(ptr.PointedAtType, isByValue: false, visited, out reason);
        }

        if (type.TypeKind is TypeKind.FunctionPointer or TypeKind.Enum or TypeKind.TypeParameter)
        {
            return true;
        }

        if (type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
        {
            reason = "Nullable<T> is non-blittable under [DisableRuntimeMarshalling]";
            return false;
        }

        if (type is not INamedTypeSymbol named)
        {
            return true;
        }

        if (IsInt128OrUInt128(named))
        {
            if (isByValue)
            {
                reason = $"'{named.Name}' cannot be passed or returned by value in unmanaged interop under [DisableRuntimeMarshalling]; pass by reference (in, ref, out) or pointer instead";
                return false;
            }

            return true;
        }

        if (HasAutoLayout(named))
        {
            reason = $"type '{named.GetShortName()}' uses LayoutKind.Auto, which is forbidden in unmanaged interop under [DisableRuntimeMarshalling]";
            return false;
        }

        if (!visited.Add(named))
        {
            return true;
        }

        foreach (var member in named.GetMembers())
        {
            if (member is IFieldSymbol { IsStatic: false, IsConst: false } field &&
                !ValidateClrUnmanagedAbiTypeCore(field.Type, isByValue, visited, out reason))
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsInt128OrUInt128(INamedTypeSymbol named) =>
        named.Name is "Int128" or "UInt128" &&
        named.ContainingNamespace is { IsGlobalNamespace: false } ns &&
        ns.ToDisplayString() == "System";

    private static bool HasAutoLayout(INamedTypeSymbol named)
    {
        if (named.IsTupleType || named.SpecialType == SpecialType.System_DateTime)
        {
            return true;
        }

        if (named.ContainingNamespace is { IsGlobalNamespace: false } ns &&
            ns.ToDisplayString() == "System" &&
            named.Name is "ValueTuple" or "DateTimeOffset")
        {
            return true;
        }

        foreach (var attr in named.OriginalDefinition.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == SymbolExtensions.StructLayoutAttributeFullName &&
                attr.ConstructorArguments.Length >= 1 &&
                attr.ConstructorArguments[0].Value is int kind &&
                kind == (int)LayoutKind.Auto)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasForbiddenMarshalAttribute(ImmutableArray<AttributeData> attributes, out string shortName)
    {
        foreach (var attr in attributes)
        {
            var fullName = attr.AttributeClass?.ToDisplayString();
            if (fullName == MarshalUsingAttributeFullName)
            {
                shortName = "MarshalUsing";
                return true;
            }

            if (fullName == MarshalAsAttributeFullName)
            {
                shortName = "MarshalAs";
                return true;
            }
        }

        shortName = string.Empty;
        return false;
    }

    private static ParameterRefMode MapRefMode(RefKind refKind) => refKind switch
    {
        RefKind.In => ParameterRefMode.In,
        RefKind.Ref => ParameterRefMode.Ref,
        RefKind.Out => ParameterRefMode.Out,
        RefKind.RefReadOnlyParameter => ParameterRefMode.RefReadOnly,
        _ => ParameterRefMode.None
    };

    private static (string PartialPrefix, string UncheckedPrefix) BuildInvokeModifierPrefixes(IMethodSymbol method, CancellationToken cancellationToken)
    {
        var syntax = method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) as MethodDeclarationSyntax;
        var hasExplicitAccessibility = syntax is null || syntax.Modifiers.Any(static m =>
            m.IsKind(SyntaxKind.PublicKeyword) ||
            m.IsKind(SyntaxKind.InternalKeyword) ||
            m.IsKind(SyntaxKind.ProtectedKeyword) ||
            m.IsKind(SyntaxKind.PrivateKeyword));

        var isReadOnly = syntax?.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) == true;
        var isUnsafe = syntax?.Modifiers.Any(SyntaxKind.UnsafeKeyword) == true;
        var accessibilityText = method.DeclaredAccessibility.FormatAccessibility();

        var partialParts = new List<string>(4);
        if (hasExplicitAccessibility)
        {
            partialParts.Add(accessibilityText);
        }

        if (isReadOnly)
        {
            partialParts.Add("readonly");
        }

        if (isUnsafe)
        {
            partialParts.Add("unsafe");
        }

        partialParts.Add("partial");

        var uncheckedParts = new List<string>(2) { accessibilityText };
        if (isReadOnly)
        {
            uncheckedParts.Add("readonly");
        }

        return (string.Join(" ", partialParts), string.Join(" ", uncheckedParts));
    }

    private static string BuildDisplaySignature(IMethodSymbol method)
    {
        var formattedParams = string.Join(", ", method.Parameters.Select(static p =>
        {
            var paramsPrefix = p.IsParams ? "params " : string.Empty;
            var refPrefix = p.RefKind switch
            {
                RefKind.In => "in ",
                RefKind.Ref => "ref ",
                RefKind.Out => "out ",
                RefKind.RefReadOnlyParameter => "ref readonly ",
                _ => string.Empty
            };

            return $"{paramsPrefix}{refPrefix}{FormatDisplayType(p.Type)} {p.Name}";
        }));

        var returnDisplay = method.ReturnsVoid ? "void" : FormatDisplayType(method.ReturnType);
        return $"({formattedParams}) -> {returnDisplay}";
    }

    private static string FormatDisplayType(ITypeSymbol type) =>
        string.Concat(type.ToDisplayParts(SymbolDisplayFormat.MinimallyQualifiedFormat).Select(static part =>
            part.Kind == SymbolDisplayPartKind.TypeParameterName
                ? $"{{typeof({SymbolExtensions.EscapeIdentifier(part.ToString())}).Name}}"
                : part.ToString()));

    private static (string PartialSignature, string FullSignature) FormatParameterSignatures(
        IParameterSymbol parameter,
        string escapedName,
        CancellationToken cancellationToken)
    {
        var syntax = parameter.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) as ParameterSyntax;
        var scopedPrefix = syntax?.Modifiers.Any(SyntaxKind.ScopedKeyword) == true ? "scoped " : string.Empty;
        var paramsPrefix = parameter.IsParams ? "params " : string.Empty;
        var refPrefix = parameter.RefKind switch
        {
            RefKind.In => "in ",
            RefKind.Ref => "ref ",
            RefKind.Out => "out ",
            RefKind.RefReadOnlyParameter => "ref readonly ",
            _ => string.Empty
        };

        var partialSig = $"{scopedPrefix}{paramsPrefix}{refPrefix}{parameter.Type.GetFullyQualifiedName()} {escapedName}";
        if (!parameter.HasExplicitDefaultValue)
        {
            return (partialSig, partialSig);
        }

        return (partialSig, $"{partialSig}{FormatDefaultValueClause(parameter)}");
    }

    private static string FormatDefaultValueClause(IParameterSymbol parameter)
    {
        var val = parameter.ExplicitDefaultValue;
        if (val is null)
        {
            var useDefault = parameter.Type.IsValueType || parameter.Type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer;
            return useDefault ? " = default" : " = default!";
        }

        if (parameter.Type.TypeKind == TypeKind.Enum)
        {
            return $" = unchecked(({parameter.Type.GetFullyQualifiedName()})({FormatPrimitiveConstant(val)}))";
        }

        return $" = {FormatPrimitiveConstant(val)}";
    }

    private static string FormatPrimitiveConstant(object value) => value switch
    {
        float f when float.IsNaN(f) => "float.NaN",
        float f when float.IsPositiveInfinity(f) => "float.PositiveInfinity",
        float f when float.IsNegativeInfinity(f) => "float.NegativeInfinity",
        float f => $"{f.ToString("R", CultureInfo.InvariantCulture)}f",
        double d when double.IsNaN(d) => "double.NaN",
        double d when double.IsPositiveInfinity(d) => "double.PositiveInfinity",
        double d when double.IsNegativeInfinity(d) => "double.NegativeInfinity",
        double d => $"{d.ToString("R", CultureInfo.InvariantCulture)}d",
        decimal m => $"{m.ToString(CultureInfo.InvariantCulture)}m",
        uint u => $"{u.ToString(CultureInfo.InvariantCulture)}u",
        long l => $"{l.ToString(CultureInfo.InvariantCulture)}L",
        ulong ul => $"{ul.ToString(CultureInfo.InvariantCulture)}UL",
        _ => SymbolDisplay.FormatPrimitive(value, quoteStrings: true, useHexadecimalNumbers: false) ?? "default"
    };

    private static Location GetReturnLocation(IMethodSymbol method, CancellationToken cancellationToken)
    {
        if (method.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) is MethodDeclarationSyntax syntax)
        {
            return syntax.ReturnType.GetLocation();
        }

        return method.Locations.FirstOrDefault() ?? Location.None;
    }

    private static void ReportUnsupported(
        Action<Diagnostic>? reportDiagnostic,
        Location location,
        string ownerName,
        string targetName,
        ITypeSymbol type,
        string reason) =>
        reportDiagnostic?.Invoke(Diagnostic.Create(
            DiagnosticDescriptors.UnsupportedInteropTypeError,
            location,
            ownerName,
            targetName,
            type.GetShortName(),
            reason));
}
