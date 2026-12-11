using System.Collections.Immutable;
using System.Reflection.Metadata;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;
using SharpFFI.Generators.Marshalling;

namespace SharpFFI.Generators.Generators;

public readonly record struct FunctionCallbackSpecialization(
    string TargetFunctionPointerFullName,
    string TargetFunctionPointerShortName,
    UnmanagedCallingConventionKind CallingConvention,
    bool UseTypedPointerConstructor,
    string ManagedInvokeTarget,
    ReverseMethodMarshalPlan ReversePlan);

public readonly record struct FunctionCallbackContext(
    TargetStructInfo Target,
    EquatableArray<FunctionCallbackSpecialization> Specializations);

public sealed class FunctionCallbackSpec : TypeGenerationSpec<FunctionCallbackContext>
{
    public static readonly FunctionCallbackSpec Instance = new();

    private const string FunctionCallbackAttributeMetadataName = "SharpFFI.Primitives.Annotations.FunctionCallbackAttribute`1";
    private const string UnionVariantAttributeFullName = "SharpFFI.Primitives.Annotations.UnionVariantAttribute";
    private const int CSharp15LanguageVersion = 1500;

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule(FunctionCallbackAttributeMetadataName)
            .Require(SyntaxKind.ReadOnlyKeyword, SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
            .ForbidEnclosingTypeParameters()
            .RequireAllowUnsafe()
            .RequireDisableRuntimeMarshalling()
            .AllowMultiple()
    ];

    private static List<AttributeData> GetCallbackAttributes(INamedTypeSymbol symbol)
    {
        var list = new List<AttributeData>();
        foreach (var attr in symbol.GetAttributes())
        {
            if (attr.AttributeClass is { IsGenericType: true, TypeArguments.Length: 1 } attrClass &&
                attrClass.Name == "FunctionCallbackAttribute" &&
                attrClass.ContainingNamespace?.ToDisplayString() == "SharpFFI.Primitives.Annotations")
            {
                list.Add(attr);
            }
        }

        return list;
    }

    private static bool TryExtractFunctionPointerContract(
        INamedTypeSymbol targetFnType,
        out UnmanagedCallingConventionKind callingConvention,
        out bool suppressGcTransition,
        out bool isSourceGeneratedTarget,
        out IMethodSymbol? targetInvoke)
    {
        callingConvention = UnmanagedCallingConventionKind.PlatformDefault;
        suppressGcTransition = false;
        isSourceGeneratedTarget = false;
        targetInvoke = null;

        if (!targetFnType.IsValueType || targetFnType.TypeKind != TypeKind.Struct || targetFnType.IsRefLikeType || targetFnType.IsFileLocal)
        {
            return false;
        }

        var invokeCandidates = targetFnType.FindOrdinaryMethods(FunctionPointerSpec.InvokeMethodName);
        if (invokeCandidates.Count != 1)
        {
            return false;
        }

        var invoke = invokeCandidates[0];
        if (invoke.IsStatic || invoke.Arity != 0)
        {
            return false;
        }

        // Case 1: targetFnType is in source compilation and carries [FunctionPointer]
        foreach (var attr in targetFnType.OriginalDefinition.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() != FunctionPointerSpec.AttributeFullName)
            {
                continue;
            }

            if (!targetFnType.IsReadOnly ||
                !invoke.OriginalDefinition.IsPartialDefinition ||
                targetFnType.OriginalDefinition.HasStructLayoutAttribute() ||
                targetFnType.OriginalDefinition.HasUserInstanceStateMembers())
            {
                return false;
            }

            (callingConvention, suppressGcTransition) = FunctionPointerSpec.ReadOptions(attr);
            isSourceGeneratedTarget = true;
            targetInvoke = invoke;
            return true;
        }

        // Case 2: targetFnType comes from a referenced compiled assembly (where [Conditional] stripped [FunctionPointer])
        IPropertySymbol? pointerProp = null;
        var hasFromPointer = false;
        foreach (var member in targetFnType.GetMembers())
        {
            if (member is IPropertySymbol { Name: "Pointer", IsStatic: false, Type: IFunctionPointerTypeSymbol } prop)
            {
                pointerProp = prop;
            }
            else if (member is IMethodSymbol { Name: "FromPointer", IsStatic: true })
            {
                hasFromPointer = true;
            }
        }

        if (pointerProp?.Type is not IFunctionPointerTypeSymbol { Signature: var sig } || !hasFromPointer)
        {
            return false;
        }

        switch (sig.CallingConvention)
        {
            case SignatureCallingConvention.Default:
            case SignatureCallingConvention.VarArgs:
                return false;
            case SignatureCallingConvention.CDecl:
                callingConvention = UnmanagedCallingConventionKind.Cdecl;
                break;
            case SignatureCallingConvention.StdCall:
                callingConvention = UnmanagedCallingConventionKind.Stdcall;
                break;
            case SignatureCallingConvention.ThisCall:
                callingConvention = UnmanagedCallingConventionKind.Thiscall;
                break;
            case SignatureCallingConvention.FastCall:
                callingConvention = UnmanagedCallingConventionKind.Fastcall;
                break;
            case SignatureCallingConvention.Unmanaged:
                foreach (var convType in sig.UnmanagedCallingConventionTypes)
                {
                    switch (convType.Name)
                    {
                        case "CallConvCdecl":
                            callingConvention = UnmanagedCallingConventionKind.Cdecl;
                            break;
                        case "CallConvStdcall":
                            callingConvention = UnmanagedCallingConventionKind.Stdcall;
                            break;
                        case "CallConvThiscall":
                            callingConvention = UnmanagedCallingConventionKind.Thiscall;
                            break;
                        case "CallConvFastcall":
                            callingConvention = UnmanagedCallingConventionKind.Fastcall;
                            break;
                        case "CallConvSuppressGCTransition":
                            suppressGcTransition = true;
                            break;
                        default:
                            return false;
                    }
                }

                break;
            default:
                return false;
        }

        targetInvoke = invoke;
        return true;
    }

    private static bool CanUseTypedPointerConstructor(
        INamedTypeSymbol targetFnType,
        IMethodSymbol targetInvoke,
        bool isSourceGeneratedTarget,
        INamedTypeSymbol callbackSymbol,
        Compilation compilation)
    {
        if (isSourceGeneratedTarget)
        {
            var origInvoke = targetInvoke.OriginalDefinition;
            var abiTypes = ImmutableArray.CreateBuilder<ITypeSymbol>(origInvoke.Parameters.Length + 1);
            if (!origInvoke.ReturnsVoid)
            {
                abiTypes.Add(origInvoke.ReturnType);
            }

            foreach (var p in origInvoke.Parameters)
            {
                abiTypes.Add(p.Type);
            }

            var (memberAcc, _) = FunctionPointerSpec.ResolveFnPtrAccessibilities(
                targetFnType.OriginalDefinition,
                abiTypes.ToImmutable(),
                compilation);

            return memberAcc is "public" or "internal" ||
                   FunctionPointerSpec.IsSameOrNestedWithin(callbackSymbol, targetFnType.OriginalDefinition);
        }

        foreach (var ctor in targetFnType.InstanceConstructors)
        {
            if (ctor.Parameters.Length == 1 &&
                ctor.Parameters[0].Type.TypeKind == TypeKind.FunctionPointer &&
                compilation.IsSymbolAccessibleWithin(ctor, callbackSymbol))
            {
                return true;
            }
        }

        return false;
    }

    private static bool AreRefKindsCompatible(RefKind callbackRef, RefKind targetRef) =>
        (callbackRef, targetRef) switch
        {
            (RefKind.None, RefKind.None) => true,
            (RefKind.Ref, RefKind.Ref) => true,
            (RefKind.Out, RefKind.Out) => true,
            (RefKind.In or RefKind.RefReadOnlyParameter, RefKind.In or RefKind.RefReadOnlyParameter) => true,
            _ => false
        };

    private static bool TryMatchCallbackInvoke(
        IMethodSymbol callbackInvoke,
        IMethodSymbol targetInvoke,
        INamedTypeSymbol targetFnType,
        Compilation compilation,
        bool isPreGenerationPass,
        out string managedInvokeTarget,
        out string mismatchReason)
    {
        managedInvokeTarget = string.Empty;
        mismatchReason = string.Empty;
        var targetFnShort = targetFnType.GetShortName();

        if (callbackInvoke.Parameters.Length != targetInvoke.Parameters.Length)
        {
            mismatchReason = $"'Invoke' declares {callbackInvoke.Parameters.Length} parameter(s), which does not match '{targetFnShort}.Invoke' ({targetInvoke.Parameters.Length})";
            return false;
        }

        if (callbackInvoke.ReturnsVoid != targetInvoke.ReturnsVoid)
        {
            mismatchReason = $"'Invoke' return type '{callbackInvoke.ReturnType.GetShortName()}' does not match '{targetFnShort}.Invoke' return type '{targetInvoke.ReturnType.GetShortName()}'";
            return false;
        }

        for (var i = 0; i < callbackInvoke.Parameters.Length; i++)
        {
            if (!AreRefKindsCompatible(callbackInvoke.Parameters[i].RefKind, targetInvoke.Parameters[i].RefKind))
            {
                mismatchReason = $"parameter '{callbackInvoke.Parameters[i].Name}' ref modifier does not match parameter '{targetInvoke.Parameters[i].Name}' in '{targetFnShort}.Invoke'";
                return false;
            }
        }

        var constructed = callbackInvoke;
        ITypeSymbol[]? resolvedArgs = null;

        if (callbackInvoke.Arity > 0)
        {
            var inferred = new ITypeSymbol?[callbackInvoke.Arity];
            for (var i = 0; i < callbackInvoke.Parameters.Length; i++)
            {
                if (!TryUnifyType(callbackInvoke.Parameters[i].Type, targetInvoke.Parameters[i].Type, callbackInvoke, inferred))
                {
                    mismatchReason = $"generic parameter '{callbackInvoke.Parameters[i].Name}' of type '{callbackInvoke.Parameters[i].Type.GetShortName()}' cannot match '{targetInvoke.Parameters[i].Type.GetShortName()}' in '{targetFnShort}.Invoke'";
                    return false;
                }
            }

            if (!callbackInvoke.ReturnsVoid &&
                !TryUnifyType(callbackInvoke.ReturnType, targetInvoke.ReturnType, callbackInvoke, inferred))
            {
                mismatchReason = $"generic return type '{callbackInvoke.ReturnType.GetShortName()}' cannot match '{targetInvoke.ReturnType.GetShortName()}' in '{targetFnShort}.Invoke'";
                return false;
            }

            resolvedArgs = new ITypeSymbol[callbackInvoke.Arity];
            for (var i = 0; i < inferred.Length; i++)
            {
                if (inferred[i] is not { } arg)
                {
                    mismatchReason = $"generic type parameter '{callbackInvoke.TypeParameters[i].Name}' on 'Invoke' could not be inferred from '{targetFnShort}.Invoke'";
                    return false;
                }

                var tp = callbackInvoke.TypeParameters[i];
                if (arg.SpecialType == SpecialType.System_Void ||
                    arg.IsStatic ||
                    arg.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer ||
                    (arg.IsRefLikeType && !tp.AllowsRefLikeType))
                {
                    mismatchReason = $"type argument '{arg.GetShortName()}' cannot be used for generic parameter '{tp.Name}' on 'Invoke'";
                    return false;
                }

                resolvedArgs[i] = arg;
            }

            constructed = callbackInvoke.Construct(resolvedArgs);
        }

        if (!constructed.ReturnsVoid &&
            !SymbolEqualityComparer.Default.Equals(constructed.ReturnType, targetInvoke.ReturnType))
        {
            mismatchReason = $"'Invoke' return type '{constructed.ReturnType.GetShortName()}' does not match '{targetFnShort}.Invoke' return type '{targetInvoke.ReturnType.GetShortName()}'";
            return false;
        }

        for (var i = 0; i < constructed.Parameters.Length; i++)
        {
            if (!SymbolEqualityComparer.Default.Equals(constructed.Parameters[i].Type, targetInvoke.Parameters[i].Type))
            {
                mismatchReason = $"parameter '{constructed.Parameters[i].Name}' of type '{constructed.Parameters[i].Type.GetShortName()}' does not match '{targetInvoke.Parameters[i].Type.GetShortName()}' in '{targetFnShort}.Invoke'";
                return false;
            }
        }

        if (resolvedArgs is not null)
        {
            if (!ValidateTypeParameterConstraints(callbackInvoke.TypeParameters, resolvedArgs, compilation, isPreGenerationPass, out mismatchReason))
            {
                return false;
            }

            managedInvokeTarget = $"{FunctionPointerSpec.InvokeMethodName}<{string.Join(", ", resolvedArgs.Select(static t => t.GetFullyQualifiedName()))}>";
            return true;
        }

        managedInvokeTarget = FunctionPointerSpec.InvokeMethodName;
        return true;
    }

    private static bool TryUnifyType(
        ITypeSymbol pattern,
        ITypeSymbol concrete,
        IMethodSymbol genericMethod,
        ITypeSymbol?[] inferred)
    {
        if (pattern is ITypeParameterSymbol typeParam &&
            SymbolEqualityComparer.Default.Equals(typeParam.ContainingSymbol, genericMethod))
        {
            var existing = inferred[typeParam.Ordinal];
            if (existing is null)
            {
                inferred[typeParam.Ordinal] = concrete;
                return true;
            }

            return SymbolEqualityComparer.Default.Equals(existing, concrete);
        }

        switch (pattern)
        {
            case IPointerTypeSymbol patPtr:
                return concrete is IPointerTypeSymbol concPtr &&
                       TryUnifyType(patPtr.PointedAtType, concPtr.PointedAtType, genericMethod, inferred);

            case IArrayTypeSymbol patArr:
                return concrete is IArrayTypeSymbol concArr &&
                       patArr.Rank == concArr.Rank &&
                       TryUnifyType(patArr.ElementType, concArr.ElementType, genericMethod, inferred);

            case IFunctionPointerTypeSymbol patFn:
                if (concrete is not IFunctionPointerTypeSymbol concFn ||
                    patFn.Signature.Parameters.Length != concFn.Signature.Parameters.Length ||
                    patFn.Signature.ReturnsVoid != concFn.Signature.ReturnsVoid)
                {
                    return false;
                }

                for (var i = 0; i < patFn.Signature.Parameters.Length; i++)
                {
                    if (!TryUnifyType(patFn.Signature.Parameters[i].Type, concFn.Signature.Parameters[i].Type, genericMethod, inferred))
                    {
                        return false;
                    }
                }

                return patFn.Signature.ReturnsVoid ||
                       TryUnifyType(patFn.Signature.ReturnType, concFn.Signature.ReturnType, genericMethod, inferred);

            case INamedTypeSymbol { IsGenericType: true } patNamed:
                if (concrete is not INamedTypeSymbol { IsGenericType: true } concNamed ||
                    !SymbolEqualityComparer.Default.Equals(patNamed.OriginalDefinition, concNamed.OriginalDefinition) ||
                    patNamed.TypeArguments.Length != concNamed.TypeArguments.Length)
                {
                    return false;
                }

                if (patNamed.ContainingType is { IsGenericType: true } patParent)
                {
                    if (concNamed.ContainingType is not { IsGenericType: true } concParent ||
                        !TryUnifyType(patParent, concParent, genericMethod, inferred))
                    {
                        return false;
                    }
                }

                for (var i = 0; i < patNamed.TypeArguments.Length; i++)
                {
                    if (!TryUnifyType(patNamed.TypeArguments[i], concNamed.TypeArguments[i], genericMethod, inferred))
                    {
                        return false;
                    }
                }

                return true;

            default:
                return SymbolEqualityComparer.Default.Equals(pattern, concrete);
        }
    }

    private static bool ValidateTypeParameterConstraints(
        ImmutableArray<ITypeParameterSymbol> typeParameters,
        ITypeSymbol[] typeArguments,
        Compilation compilation,
        bool isPreGenerationPass,
        out string failureReason)
    {
        failureReason = string.Empty;

        for (var i = 0; i < typeParameters.Length; i++)
        {
            var tp = typeParameters[i];
            var arg = typeArguments[i];

            if (tp.HasUnmanagedTypeConstraint && !arg.IsUnmanagedType)
            {
                failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy the 'unmanaged' constraint";
                return false;
            }

            if (tp.HasValueTypeConstraint && (!arg.IsValueType || arg.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T))
            {
                failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy the 'struct' constraint";
                return false;
            }

            if (tp.HasReferenceTypeConstraint && !arg.IsReferenceType)
            {
                failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy the 'class' constraint";
                return false;
            }

            if (tp.HasNotNullConstraint && arg.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
            {
                failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy the 'notnull' constraint";
                return false;
            }

            if (tp.HasConstructorConstraint && !HasPublicParameterlessConstructor(arg))
            {
                failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy the 'new()' constraint";
                return false;
            }

            foreach (var rawConstraint in tp.ConstraintTypes)
            {
                var constraint = SubstituteTypeParameters(rawConstraint, typeParameters, typeArguments, compilation);
                if (!SatisfiesTypeConstraint(arg, constraint, compilation, isPreGenerationPass))
                {
                    failureReason = $"type argument '{arg.GetShortName()}' for '{tp.Name}' on 'Invoke' does not satisfy constraint '{constraint.GetShortName()}'";
                    return false;
                }
            }
        }

        return true;
    }

    private static bool SatisfiesTypeConstraint(ITypeSymbol arg, ITypeSymbol constraint, Compilation compilation, bool isPreGenerationPass)
    {
        var conversion = compilation.ClassifyConversion(arg, constraint);
        if (conversion.IsImplicit && (conversion.IsIdentity || conversion.IsReference || conversion.IsBoxing))
        {
            return true;
        }

        return isPreGenerationPass &&
               constraint.TypeKind == TypeKind.Interface &&
               arg is INamedTypeSymbol namedArg &&
               IsConstraintGeneratedBySharpFfiAttribute(namedArg, constraint, compilation);
    }

    private static void TryAddGeneratedInterface(
        List<INamedTypeSymbol> target,
        Compilation compilation,
        string metadataName,
        params ITypeSymbol[] typeArgs)
    {
        if (compilation.GetTypeByMetadataName(metadataName) is { } def)
        {
            target.Add(typeArgs.Length == 0 ? def : def.Construct(typeArgs));
        }
    }

    private static string? TryGetSharpFfiGeneratorAttributeName(INamedTypeSymbol namedType)
    {
        if (!namedType.OriginalDefinition.HasValidGeneratorAttributes(allowMultipleSameKind: true))
        {
            return null;
        }

        foreach (var attr in namedType.OriginalDefinition.GetAttributes())
        {
            if (attr.AttributeClass.IsTypeGeneratorAttribute())
            {
                return attr.AttributeClass!.Name;
            }
        }

        return null;
    }

    private static bool WillImplementUtf8SpanFormattable(ITypeSymbol type, Compilation compilation, HashSet<ITypeSymbol>? visited = null)
    {
        if (type.TypeKind is TypeKind.Pointer or TypeKind.FunctionPointer)
        {
            return true;
        }

        if (compilation.GetTypeByMetadataName("System.IUtf8SpanFormattable") is { } utf8Iface)
        {
            var conv = compilation.ClassifyConversion(type, utf8Iface);
            if (conv.IsImplicit && (conv.IsIdentity || conv.IsReference || conv.IsBoxing))
            {
                return true;
            }
        }

        if (type is not INamedTypeSymbol named || TryGetSharpFfiGeneratorAttributeName(named) is not { } attrName)
        {
            return false;
        }

        switch (attrName)
        {
            case "HandleAttribute":
            case "FunctionPointerAttribute":
            case "InlineUtf8CStringAttribute":
            case "InlineUtf16CStringAttribute":
            case "BitfieldAttribute":
                return true;

            case "CUnionAttribute":
                visited ??= new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
                if (!visited.Add(named))
                {
                    return true;
                }

                foreach (var member in named.GetMembers())
                {
                    if (member is IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop &&
                        !WillImplementUtf8SpanFormattable(prop.Type, compilation, visited))
                    {
                        return false;
                    }
                }

                return true;

            case "TaggedCUnionAttribute":
                visited ??= new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);
                if (!visited.Add(named))
                {
                    return true;
                }

                foreach (var nested in named.GetTypeMembers())
                {
                    if (nested.TypeKind != TypeKind.Struct)
                    {
                        continue;
                    }

                    var isVariant = nested.DeclaringSyntaxReferences.Any(static r => r.GetSyntax() is TypeDeclarationSyntax d && d.Modifiers.Any(SyntaxKind.PartialKeyword)) ||
                                    nested.GetAttributes().Any(static a => a.AttributeClass?.ToDisplayString() == UnionVariantAttributeFullName);
                    if (!isVariant)
                    {
                        continue;
                    }

                    var hasFields = nested.GetMembers().Any(static m => m is IFieldSymbol { IsStatic: false, IsConst: false });
                    if (hasFields && !WillImplementUtf8SpanFormattable(nested, compilation, visited))
                    {
                        return false;
                    }
                }

                return true;

            default:
                return false;
        }
    }

    private static bool IsConstraintGeneratedBySharpFfiAttribute(
        INamedTypeSymbol namedArg,
        ITypeSymbol constraint,
        Compilation compilation)
    {
        if (TryGetSharpFfiGeneratorAttributeName(namedArg) is not { } attrName)
        {
            return false;
        }

        var boolType = compilation.GetSpecialType(SpecialType.System_Boolean);
        var generated = new List<INamedTypeSymbol>(10);

        switch (attrName)
        {
            case "HandleAttribute":
            case "FunctionPointerAttribute":
                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.IComparable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.IComparable");
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IComparisonOperators`3", namedArg, namedArg, boolType);
                TryAddGeneratedInterface(generated, compilation, "System.ISpanFormattable");
                TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanFormattable");
                break;

            case "InlineBufferAttribute":
                if (namedArg.TypeArguments.Length == 1)
                {
                    TryAddGeneratedInterface(generated, compilation, "SharpFFI.Primitives.Collections.IInlineBuffer`2", namedArg, namedArg.TypeArguments[0]);
                }

                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                break;

            case "InlineListAttribute":
                if (namedArg.TypeArguments.Length == 1)
                {
                    TryAddGeneratedInterface(generated, compilation, "SharpFFI.Primitives.Collections.IInlineList`2", namedArg, namedArg.TypeArguments[0]);
                }

                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                break;

            case "InlineUtf8CStringAttribute":
            case "InlineUtf16CStringAttribute":
                TryAddGeneratedInterface(generated, compilation, "SharpFFI.Primitives.ICString");
                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.IComparable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.IComparable");
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IComparisonOperators`3", namedArg, namedArg, boolType);
                TryAddGeneratedInterface(generated, compilation, "System.ISpanFormattable");
                TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanFormattable");
                TryAddGeneratedInterface(generated, compilation, "System.ISpanParsable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanParsable`1", namedArg);
                break;

            case "BitfieldAttribute":
                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IBitwiseOperators`3", namedArg, namedArg, namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.ISpanFormattable");
                TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanFormattable");
                break;

            case "CUnionAttribute":
                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                TryAddGeneratedInterface(generated, compilation, "System.ISpanFormattable");
                if (WillImplementUtf8SpanFormattable(namedArg, compilation))
                {
                    TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanFormattable");
                }

                break;

            case "TaggedCUnionAttribute":
                if (compilation is CSharpCompilation cs && (int)cs.LanguageVersion >= CSharp15LanguageVersion)
                {
                    TryAddGeneratedInterface(generated, compilation, "System.Runtime.CompilerServices.IUnion");
                }

                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                TryAddGeneratedInterface(generated, compilation, "System.ISpanFormattable");
                if (WillImplementUtf8SpanFormattable(namedArg, compilation))
                {
                    TryAddGeneratedInterface(generated, compilation, "System.IUtf8SpanFormattable");
                }

                break;

            case "FunctionCallbackAttribute":
                TryAddGeneratedInterface(generated, compilation, "System.IEquatable`1", namedArg);
                TryAddGeneratedInterface(generated, compilation, "System.Numerics.IEqualityOperators`3", namedArg, namedArg, boolType);
                break;
        }

        foreach (var genIface in generated)
        {
            var conv = compilation.ClassifyConversion(genIface, constraint);
            if (conv.IsImplicit && (conv.IsIdentity || conv.IsReference))
            {
                return true;
            }
        }

        return false;
    }

    private static ITypeSymbol SubstituteTypeParameters(
        ITypeSymbol type,
        ImmutableArray<ITypeParameterSymbol> typeParameters,
        ITypeSymbol[] typeArguments,
        Compilation compilation)
    {
        switch (type)
        {
            case ITypeParameterSymbol tp:
                for (var i = 0; i < typeParameters.Length; i++)
                {
                    if (SymbolEqualityComparer.Default.Equals(tp, typeParameters[i]))
                    {
                        return typeArguments[i];
                    }
                }

                return type;

            case IArrayTypeSymbol arr:
                var elem = SubstituteTypeParameters(arr.ElementType, typeParameters, typeArguments, compilation);
                if (SymbolEqualityComparer.Default.Equals(elem, arr.ElementType))
                {
                    return arr;
                }

                return arr.Rank == 1 ? compilation.CreateArrayTypeSymbol(elem) : compilation.CreateArrayTypeSymbol(elem, arr.Rank);

            case IPointerTypeSymbol ptr:
                var pointed = SubstituteTypeParameters(ptr.PointedAtType, typeParameters, typeArguments, compilation);
                return SymbolEqualityComparer.Default.Equals(pointed, ptr.PointedAtType) ? ptr : compilation.CreatePointerTypeSymbol(pointed);

            case INamedTypeSymbol { IsGenericType: true } named:
                var targetDefinition = named.OriginalDefinition;
                if (named.ContainingType is { IsGenericType: true } parent &&
                    SubstituteTypeParameters(parent, typeParameters, typeArguments, compilation) is INamedTypeSymbol substitutedParent &&
                    !SymbolEqualityComparer.Default.Equals(substitutedParent, parent) &&
                    substitutedParent.GetTypeMembers(named.Name, named.Arity).FirstOrDefault() is { } matchingMember)
                {
                    if (named.Arity == 0)
                    {
                        return matchingMember;
                    }

                    targetDefinition = matchingMember;
                }

                if (named.Arity == 0)
                {
                    return named;
                }

                var newArgs = new ITypeSymbol[named.TypeArguments.Length];
                var changed = !SymbolEqualityComparer.Default.Equals(targetDefinition, named.OriginalDefinition);
                for (var i = 0; i < named.TypeArguments.Length; i++)
                {
                    newArgs[i] = SubstituteTypeParameters(named.TypeArguments[i], typeParameters, typeArguments, compilation);
                    changed |= !SymbolEqualityComparer.Default.Equals(newArgs[i], named.TypeArguments[i]);
                }

                return changed ? targetDefinition.Construct(newArgs) : named;

            default:
                return type;
        }
    }

    private static bool HasPublicParameterlessConstructor(ITypeSymbol type) =>
        type.IsValueType ||
        (type is INamedTypeSymbol { IsAbstract: false } named &&
         named.InstanceConstructors.Any(static c => c.Parameters.IsEmpty && c.DeclaredAccessibility == Accessibility.Public));

    private static bool ValidateCallbackInvokeShape(
        INamedTypeSymbol symbol,
        List<IMethodSymbol> candidates,
        Action<Diagnostic>? reportDiagnostic,
        out IMethodSymbol? validInvoke)
    {
        validInvoke = null;

        if (candidates.Count == 0)
        {
            reportDiagnostic?.Invoke(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionCallbackInvokeMethodError,
                symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                "no 'static' method named 'Invoke' was found"));
            return false;
        }

        if (candidates.Count > 1)
        {
            foreach (var duplicate in candidates)
            {
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackInvokeMethodError,
                    duplicate.Locations.FirstOrDefault() ?? Location.None,
                    symbol.Name,
                    "multiple 'Invoke' overloads are not allowed; use a generic 'static Invoke<T>(...)' method to share logic across multiple [FunctionCallback] targets"));
            }

            return false;
        }

        var invoke = candidates[0];
        var invokeLoc = invoke.Locations.FirstOrDefault() ?? Location.None;
        var isValid = true;

        if (!invoke.IsStatic)
        {
            isValid = false;
            reportDiagnostic?.Invoke(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionCallbackInvokeMethodError,
                invokeLoc,
                symbol.Name,
                "'Invoke' must be declared 'static' because unmanaged callbacks carry no instance state"));
        }

        if (invoke.IsPartialDefinition && invoke.PartialImplementationPart is null)
        {
            isValid = false;
            reportDiagnostic?.Invoke(Diagnostic.Create(
                DiagnosticDescriptors.InvalidFunctionCallbackInvokeMethodError,
                invokeLoc,
                symbol.Name,
                "'Invoke' must provide a method body"));
        }

        if (!isValid)
        {
            return false;
        }

        validInvoke = invoke;
        return true;
    }

    private static bool TryResolveSpecializations(
        INamedTypeSymbol symbol,
        IMethodSymbol? callbackInvoke,
        Compilation compilation,
        bool isPreGenerationPass,
        Action<Diagnostic>? reportDiagnostic,
        CancellationToken cancellationToken,
        out EquatableArray<FunctionCallbackSpecialization> specializations)
    {
        var callbackAttrs = GetCallbackAttributes(symbol);
        var specsBuilder = ImmutableArray.CreateBuilder<FunctionCallbackSpecialization>(callbackAttrs.Count);
        var seenTargets = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        var allValid = callbackInvoke is not null;

        foreach (var callbackAttr in callbackAttrs)
        {
            var attrLoc = reportDiagnostic is not null ? callbackAttr.GetTypeArgumentLocation(0, symbol, cancellationToken) : Location.None;

            if (callbackAttr.AttributeClass?.TypeArguments[0] is not INamedTypeSymbol targetFnType ||
                targetFnType.TypeKind == TypeKind.Error)
            {
                allValid = false;
                continue;
            }

            if (!seenTargets.Add(targetFnType))
            {
                allValid = false;
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackTargetError,
                    attrLoc,
                    symbol.Name,
                    targetFnType.GetShortName(),
                    "duplicate [FunctionCallback] specialization on the same callback struct"));
                continue;
            }

            if (!FunctionPointerSpec.IsTypeAtLeastAsAccessibleAs(targetFnType, symbol, compilation))
            {
                allValid = false;
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackTargetError,
                    attrLoc,
                    symbol.Name,
                    targetFnType.GetShortName(),
                    $"target type '{targetFnType.GetShortName()}' is less accessible than callback '{symbol.Name}'"));
                continue;
            }

            if (!TryExtractFunctionPointerContract(targetFnType, out var convention, out var suppressGcTransition, out var isSourceGeneratedTarget, out var targetInvoke) ||
                targetInvoke is null)
            {
                allValid = false;
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackTargetError,
                    attrLoc,
                    symbol.Name,
                    targetFnType.GetShortName(),
                    "target type must be a valid struct decorated with [FunctionPointer]"));
                continue;
            }

            if (suppressGcTransition)
            {
                allValid = false;
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackTargetError,
                    attrLoc,
                    symbol.Name,
                    targetFnType.GetShortName(),
                    "callbacks cannot target a [FunctionPointer] with SuppressGCTransition = true"));
                continue;
            }

            if (!FunctionPointerSpec.AreSignatureTypesAccessibleWithin(targetInvoke, symbol, compilation))
            {
                allValid = false;
                reportDiagnostic?.Invoke(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidFunctionCallbackTargetError,
                    attrLoc,
                    symbol.Name,
                    targetFnType.GetShortName(),
                    $"target signature types of '{targetFnType.GetShortName()}.Invoke' are inaccessible from callback '{symbol.Name}'"));
                continue;
            }

            var ownerLabel = $"{symbol.Name} -> {targetFnType.GetShortName()}";
            if (!InteropMarshallerResolver.TryBuildReverseMethodPlan(
                targetInvoke,
                ownerLabel,
                reportDiagnostic is not null ? attrLoc : null,
                reportDiagnostic,
                cancellationToken,
                out var reversePlan))
            {
                allValid = false;
                continue;
            }

            if (callbackInvoke is not null)
            {
                if (!TryMatchCallbackInvoke(callbackInvoke, targetInvoke, targetFnType, compilation, isPreGenerationPass, out var managedTarget, out var mismatchReason))
                {
                    allValid = false;
                    reportDiagnostic?.Invoke(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidFunctionCallbackInvokeMethodError,
                        attrLoc,
                        symbol.Name,
                        mismatchReason));
                    continue;
                }

                var useTypedCtor = CanUseTypedPointerConstructor(targetFnType, targetInvoke, isSourceGeneratedTarget, symbol, compilation);
                specsBuilder.Add(new FunctionCallbackSpecialization(
                    TargetFunctionPointerFullName: targetFnType.GetFullyQualifiedName(),
                    TargetFunctionPointerShortName: targetFnType.GetShortName(),
                    CallingConvention: convention,
                    UseTypedPointerConstructor: useTypedCtor,
                    ManagedInvokeTarget: managedTarget,
                    ReversePlan: reversePlan));
            }
        }

        if (!allValid || specsBuilder.Count == 0)
        {
            specializations = default;
            return false;
        }

        specializations = new EquatableArray<FunctionCallbackSpecialization>(specsBuilder.ToImmutable());
        return true;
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
                DiagnosticDescriptors.FunctionCallbackMemberNotAllowedError,
                location,
                symbol.Name,
                "[StructLayout]"));
        }

        foreach (var member in symbol.EnumerateUserInstanceStateMembers())
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.FunctionCallbackMemberNotAllowedError,
                member.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                member.Name));
        }

        var invokeCandidates = symbol.FindOrdinaryMethods(FunctionPointerSpec.InvokeMethodName);
        _ = ValidateCallbackInvokeShape(symbol, invokeCandidates, context.ReportDiagnostic, out var callbackInvoke);

        _ = TryResolveSpecializations(
            symbol,
            callbackInvoke,
            context.Compilation,
            isPreGenerationPass: false,
            context.ReportDiagnostic,
            cancellationToken,
            out _);
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in FunctionCallbackContext context, CancellationToken token)
    {
        if (context.Specializations.IsEmpty)
        {
            return false;
        }

        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        return !symbol.HasStructLayoutAttribute() && !symbol.HasUserInstanceStateMembers();
    }

    public override FunctionCallbackContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target, CancellationToken token)
    {
        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var compilation = generatorContext.SemanticModel.Compilation;

        var invokeCandidates = symbol.FindOrdinaryMethods(FunctionPointerSpec.InvokeMethodName);
        if (!ValidateCallbackInvokeShape(symbol, invokeCandidates, reportDiagnostic: null, out var callbackInvoke))
        {
            return new FunctionCallbackContext(target, default);
        }

        var resolved = TryResolveSpecializations(
            symbol,
            callbackInvoke,
            compilation,
            isPreGenerationPass: true,
            reportDiagnostic: null,
            token,
            out var specializations);
        return resolved ? new FunctionCallbackContext(target, specializations) : new FunctionCallbackContext(target, default);
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class FunctionCallbackGenerator() : TypeGenerator<FunctionCallbackContext>(FunctionCallbackSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.Diagnostics;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        """;

    private static string FormatTrampolinesSection(string structDeclarationName, EquatableArray<FunctionCallbackSpecialization> specializations)
    {
        var blocks = new string[specializations.Length];
        for (var i = 0; i < specializations.Length; i++)
        {
            var spec = specializations[i];
            var ucoAttr = InteropCallStubEmitter.FormatUnmanagedCallersOnlyAttribute(spec.CallingConvention);
            var unmanagedParams = InteropCallStubEmitter.FormatReverseUnmanagedParameterList(spec.ReversePlan);
            var body = SymbolExtensions.IndentBlock(
                InteropCallStubEmitter.EmitReverseCallbackBody(spec.ReversePlan, $"{structDeclarationName}.{spec.ManagedInvokeTarget}"));

            blocks[i] = $$"""
                {{ucoAttr}}
                private static {{spec.ReversePlan.ReturnTypeFullName}} __Callback_{{i}}({{unmanagedParams}})
                {
                {{body}}
                }
                """;
        }

        return string.Join("\n\n", blocks);
    }

    private static string FormatInstanceMethodsSection(string name, string displayName) =>
        $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public override bool Equals(object? obj) => obj is {name};

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public override int GetHashCode() => 0;

            public override string ToString() => "{displayName}";

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public bool Equals({name} other) => true;
            """;

    private static string FormatOperatorsSection(string name, EquatableArray<FunctionCallbackSpecialization> specializations)
    {
        var blocks = new string[specializations.Length + 2];
        blocks[0] = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==({name} left, {name} right) => true;
            """;
        blocks[1] = $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=({name} left, {name} right) => false;
            """;

        for (var i = 0; i < specializations.Length; i++)
        {
            var spec = specializations[i];
            var ctorCall = spec.UseTypedPointerConstructor switch
            {
                true => $"new(&__Callback_{i})",
                false => $"new(new global::SharpFFI.Primitives.Ptr(({InteropCallStubEmitter.FormatReverseFunctionPointerType(spec.ReversePlan, spec.CallingConvention)})&__Callback_{i}))"
            };

            blocks[i + 2] = $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static implicit operator {spec.TargetFunctionPointerFullName}({name} _) => {ctorCall};
                """;
        }

        return string.Join("\n\n", blocks);
    }

    protected override string GenerateSource(FunctionCallbackContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var displayName = target.DisplayName;
        var targetsSummary = string.Join(", ", context.Specializations.Select(static s => SymbolExtensions.EscapeXml(s.TargetFunctionPointerShortName)));

        var docComment = $"""
            /// <remarks>
            /// <b>Stateless unmanaged callback trampoline (<see cref="LayoutKind.Sequential"/>, <c>sizeof == 1</c>):</b>
            /// zero-allocation implicit conversion to <c>{targetsSummary}</c>. Store the target function pointer type (<c>sizeof(nint)</c>), not this marker struct, in FFI struct fields.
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
                    IEqualityOperators<{name}, {name}, bool>
                """,
            members:
            [
                $"public static {name} Instance => default;",
                FormatTrampolinesSection(name, context.Specializations),
                FormatInstanceMethodsSection(name, displayName),
                FormatOperatorsSection(name, context.Specializations)
            ]);
    }
}
