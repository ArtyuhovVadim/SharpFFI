using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Marshalling;

public enum UnmanagedCallingConventionKind
{
    PlatformDefault,
    Cdecl,
    Stdcall,
    Thiscall,
    Fastcall
}

public enum MarshalStrategyKind
{
    BlittableDirect,
    BlittableByRefPin,
    FixedPinnable
}

public enum ParameterRefMode
{
    None,
    In,
    Ref,
    Out,
    RefReadOnly
}

public readonly record struct ParameterMarshalPlan(
    string Name,
    string EscapedName,
    string PartialSignatureDeclaration,
    string FullSignatureDeclaration,
    ParameterRefMode RefMode,
    string UnmanagedTypeFullName,
    MarshalStrategyKind Strategy,
    bool RequiresKeepAlive);

public readonly record struct MethodMarshalPlan(
    string MethodName,
    string Accessibility,
    string PartialModifiersPrefix,
    string UncheckedModifiersPrefix,
    string DisplaySignature,
    bool ReturnsVoid,
    string ReturnTypeFullName,
    EquatableArray<ParameterMarshalPlan> Parameters)
{
    public bool IsPureBlittable
    {
        get
        {
            foreach (var parameter in Parameters)
            {
                if (parameter.Strategy != MarshalStrategyKind.BlittableDirect)
                {
                    return false;
                }
            }

            return true;
        }
    }
}

public readonly record struct ReverseParameterMarshalPlan(
    string Name,
    ParameterRefMode RefMode,
    string UnmanagedTypeFullName);

public readonly record struct ReverseMethodMarshalPlan(
    bool ReturnsVoid,
    string ReturnTypeFullName,
    EquatableArray<ReverseParameterMarshalPlan> Parameters);
