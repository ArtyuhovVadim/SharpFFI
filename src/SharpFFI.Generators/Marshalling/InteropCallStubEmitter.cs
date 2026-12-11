using System.Text;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Marshalling;

internal static class InteropCallStubEmitter
{
    public static string FormatFunctionPointerType(
        in MethodMarshalPlan plan,
        UnmanagedCallingConventionKind callingConvention,
        bool suppressGcTransition)
    {
        var conventionClause = FormatCallingConventionClause(callingConvention, suppressGcTransition);
        var typeArgs = new string[plan.Parameters.Length + 1];
        for (var i = 0; i < plan.Parameters.Length; i++)
        {
            typeArgs[i] = plan.Parameters[i].UnmanagedTypeFullName;
        }

        typeArgs[plan.Parameters.Length] = plan.ReturnTypeFullName;
        return $"delegate* unmanaged{conventionClause}<{string.Join(", ", typeArgs)}>";
    }

    public static string FormatReverseFunctionPointerType(
        in ReverseMethodMarshalPlan plan,
        UnmanagedCallingConventionKind callingConvention)
    {
        var conventionClause = FormatCallingConventionClause(callingConvention, suppressGcTransition: false);
        var typeArgs = new string[plan.Parameters.Length + 1];
        for (var i = 0; i < plan.Parameters.Length; i++)
        {
            typeArgs[i] = plan.Parameters[i].UnmanagedTypeFullName;
        }

        typeArgs[plan.Parameters.Length] = plan.ReturnTypeFullName;
        return $"delegate* unmanaged{conventionClause}<{string.Join(", ", typeArgs)}>";
    }

    public static string FormatPartialParameterList(in MethodMarshalPlan plan) =>
        string.Join(", ", plan.Parameters.Select(static p => p.PartialSignatureDeclaration));

    public static string FormatFullParameterList(in MethodMarshalPlan plan) =>
        string.Join(", ", plan.Parameters.Select(static p => p.FullSignatureDeclaration));

    public static string EmitCallBody(
        in MethodMarshalPlan plan,
        string targetPointerExpression,
        string? nullCheckThrowExpression = null)
    {
        var sb = new StringBuilder(256);

        if (!string.IsNullOrEmpty(nullCheckThrowExpression))
        {
            sb.Append("if (").Append(targetPointerExpression).AppendLine(" == null)");
            sb.AppendLine("{");
            sb.Append("    ").Append(nullCheckThrowExpression).AppendLine(";");
            sb.AppendLine("}");
            sb.AppendLine();
        }

        if (plan.IsPureBlittable)
        {
            var directArgs = string.Join(", ", plan.Parameters.Select(static p => p.EscapedName));
            if (plan.ReturnsVoid)
            {
                sb.Append(targetPointerExpression).Append('(').Append(directArgs).AppendLine(");");
            }
            else
            {
                sb.Append("return ").Append(targetPointerExpression).Append('(').Append(directArgs).AppendLine(");");
            }

            return sb.ToString().TrimEnd();
        }

        var pfx = ChooseSafePrefix(plan.Parameters, static p => p.Name);

        foreach (var parameter in plan.Parameters)
        {
            if (parameter.RefMode == ParameterRefMode.Out)
            {
                sb.Append("global::System.Runtime.CompilerServices.Unsafe.SkipInit(out ").Append(parameter.EscapedName).AppendLine(");");
            }
        }

        var callArgs = new string[plan.Parameters.Length];
        var anyKeepAlive = false;

        for (var i = 0; i < plan.Parameters.Length; i++)
        {
            var parameter = plan.Parameters[i];
            anyKeepAlive |= parameter.RequiresKeepAlive;

            switch (parameter.Strategy)
            {
                case MarshalStrategyKind.BlittableDirect:
                    callArgs[i] = parameter.EscapedName;
                    break;

                case MarshalStrategyKind.BlittableByRefPin:
                    var byRefVar = $"{pfx}p{i}";
                    sb.Append("fixed (").Append(parameter.UnmanagedTypeFullName).Append(' ').Append(byRefVar).Append(" = &").Append(parameter.EscapedName).AppendLine(")");
                    callArgs[i] = byRefVar;
                    break;

                case MarshalStrategyKind.FixedPinnable:
                    var pinVar = $"{pfx}p{i}";
                    sb.Append("fixed (").Append(parameter.UnmanagedTypeFullName).Append(' ').Append(pinVar).Append(" = ").Append(parameter.EscapedName).AppendLine(")");
                    callArgs[i] = pinVar;
                    break;
            }
        }

        sb.AppendLine("{");
        var callExpr = $"{targetPointerExpression}({string.Join(", ", callArgs)})";

        if (!anyKeepAlive)
        {
            if (plan.ReturnsVoid)
            {
                sb.Append("    ").Append(callExpr).AppendLine(";");
            }
            else
            {
                sb.Append("    return ").Append(callExpr).AppendLine(";");
            }
        }
        else if (plan.ReturnsVoid)
        {
            sb.Append("    ").Append(callExpr).AppendLine(";");
            AppendKeepAliveCalls(sb, plan.Parameters);
        }
        else
        {
            var retVar = $"{pfx}retVal";
            sb.Append("    var ").Append(retVar).Append(" = ").Append(callExpr).AppendLine(";");
            AppendKeepAliveCalls(sb, plan.Parameters);
            sb.Append("    return ").Append(retVar).AppendLine(";");
        }

        sb.AppendLine("}");
        return sb.ToString().TrimEnd();
    }

    public static string FormatUnmanagedCallersOnlyAttribute(UnmanagedCallingConventionKind callingConvention) =>
        callingConvention switch
        {
            UnmanagedCallingConventionKind.Cdecl => "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvCdecl)])]",
            UnmanagedCallingConventionKind.Stdcall => "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvStdcall)])]",
            UnmanagedCallingConventionKind.Thiscall => "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvThiscall)])]",
            UnmanagedCallingConventionKind.Fastcall => "[global::System.Runtime.InteropServices.UnmanagedCallersOnly(CallConvs = [typeof(global::System.Runtime.CompilerServices.CallConvFastcall)])]",
            _ => "[global::System.Runtime.InteropServices.UnmanagedCallersOnly]"
        };

    public static string FormatReverseUnmanagedParameterList(in ReverseMethodMarshalPlan plan)
    {
        var pfx = ChooseSafePrefix(plan.Parameters, static p => p.Name);
        var parts = new string[plan.Parameters.Length];
        for (var i = 0; i < plan.Parameters.Length; i++)
        {
            parts[i] = $"{plan.Parameters[i].UnmanagedTypeFullName} {pfx}p{i}";
        }

        return string.Join(", ", parts);
    }

    public static string EmitReverseCallbackBody(in ReverseMethodMarshalPlan plan, string managedInvokeTarget)
    {
        var pfx = ChooseSafePrefix(plan.Parameters, static p => p.Name);
        var args = new string[plan.Parameters.Length];
        for (var i = 0; i < plan.Parameters.Length; i++)
        {
            var pName = $"{pfx}p{i}";
            args[i] = plan.Parameters[i].RefMode switch
            {
                ParameterRefMode.In or ParameterRefMode.RefReadOnly => $"in *{pName}",
                ParameterRefMode.Ref => $"ref *{pName}",
                ParameterRefMode.Out => $"out *{pName}",
                _ => pName
            };
        }

        var call = $"{managedInvokeTarget}({string.Join(", ", args)})";
        return plan.ReturnsVoid ? $"{call};" : $"return {call};";
    }

    private static string FormatCallingConventionClause(UnmanagedCallingConventionKind callingConvention, bool suppressGcTransition) => (callingConvention, suppressGcTransition) switch
    {
        (UnmanagedCallingConventionKind.PlatformDefault, false) => string.Empty,
        (UnmanagedCallingConventionKind.PlatformDefault, true) => "[SuppressGCTransition]",
        (var conv, false) => $"[{conv}]",
        (var conv, true) => $"[{conv}, SuppressGCTransition]"
    };

    private static void AppendKeepAliveCalls(StringBuilder sb, EquatableArray<ParameterMarshalPlan> parameters)
    {
        foreach (var parameter in parameters)
        {
            if (parameter.RequiresKeepAlive)
            {
                sb.Append("    global::System.GC.KeepAlive(").Append(parameter.EscapedName).AppendLine(");");
            }
        }
    }

    private static string ChooseSafePrefix<TParam>(EquatableArray<TParam> parameters, Func<TParam, string> getName)
        where TParam : IEquatable<TParam>
    {
        var prefix = "__";
        while (HasPrefixCollision(parameters, getName, prefix))
        {
            prefix += "_";
        }

        return prefix;
    }

    private static bool HasPrefixCollision<TParam>(EquatableArray<TParam> parameters, Func<TParam, string> getName, string prefix)
        where TParam : IEquatable<TParam>
    {
        foreach (var parameter in parameters)
        {
            if (getName(parameter).StartsWith(prefix, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
