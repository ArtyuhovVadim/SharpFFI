using System.Collections.Immutable;
using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Core;

namespace SharpFFI.Generators.Generators;

public enum BitfieldMemberKind
{
    Boolean,
    UnsignedInteger,
    SignedInteger,
    Enum
}

public readonly record struct BitfieldMemberInfo(
    string Name,
    string RawName,
    string TypeFullName,
    string TypeShortName,
    string Accessibility,
    string? GetterAccessibility,
    string? SetterAccessibility,
    BitfieldMemberKind Kind,
    string UnderlyingKeyword,
    bool SignExtend,
    int Offset,
    int Width,
    bool HasSetter,
    bool IsInitOnly,
    bool IsReadOnly,
    bool IsGetterReadOnly);

public readonly record struct BitfieldContext(
    TargetStructInfo Target,
    IntegerTypeInfo Storage,
    bool EmitIsZero,
    EquatableArray<BitfieldMemberInfo> Members);

public sealed class BitfieldSpec : TypeGenerationSpec<BitfieldContext>
{
    public static readonly BitfieldSpec Instance = new();

    private const string BitsAttributeFullName = "SharpFFI.Primitives.Annotations.BitsAttribute";

    public override IReadOnlyList<AttributeRule> Rules { get; } =
    [
        new AttributeRule("SharpFFI.Primitives.Annotations.BitfieldAttribute`1")
            .Require(SyntaxKind.PartialKeyword)
            .Forbid(SyntaxKind.RefKeyword)
            .RequireArity(0)
    ];

    private static bool ReadAllowOverlapping(AttributeData attribute)
    {
        foreach (var pair in attribute.NamedArguments)
        {
            if (pair is { Key: "AllowOverlapping", Value.Value: bool b })
            {
                return b;
            }
        }

        return false;
    }

    private static bool TryResolveStorageType(AttributeData attribute, out IntegerTypeInfo storage, out ITypeSymbol? invalidType)
    {
        invalidType = null;

        if (attribute.AttributeClass is { IsGenericType: true, TypeArguments.Length: 1 } genericClass)
        {
            var arg = genericClass.TypeArguments[0];
            if (arg.TypeKind == TypeKind.Error)
            {
                storage = default;
                return false;
            }

            if (IntegerTypeInfo.TryCreate(arg, out var info) && !info.IsSigned)
            {
                storage = info;
                return true;
            }

            invalidType = arg;
        }

        storage = default;
        return false;
    }

    private static AttributeData? FindBitsAttribute(IPropertySymbol property)
    {
        foreach (var attr in property.GetAttributes())
        {
            if (attr.AttributeClass?.ToDisplayString() == BitsAttributeFullName)
            {
                return attr;
            }
        }

        return null;
    }

    private static (int Width, int ExplicitOffset) ReadBitsArguments(AttributeData bitsAttr)
    {
        var width = 1;
        if (bitsAttr.ConstructorArguments is { Length: 1 } args && args[0].Value is int w)
            width = w;

        var offset = -1;
        foreach (var pair in bitsAttr.NamedArguments)
        {
            if (pair is { Key: "Offset", Value.Value: int o })
            {
                offset = o;
            }
        }

        return (width, offset);
    }

    private static bool HasNegativeEnumMember(INamedTypeSymbol enumSymbol, IntegerTypeInfo underlying)
    {
        if (!underlying.IsSigned)
            return false;

        foreach (var member in enumSymbol.GetMembers())
        {
            if (member is IFieldSymbol { HasConstantValue: true } field &&
                underlying.TryParse(field.ConstantValue, out var bits) &&
                underlying.IsNegative(bits))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryClassifyMemberType(
        ITypeSymbol type,
        out BitfieldMemberKind kind,
        out int maxBitWidth,
        out string underlyingKeyword,
        out bool signExtend)
    {
        if (type.SpecialType == SpecialType.System_Boolean)
        {
            kind = BitfieldMemberKind.Boolean;
            maxBitWidth = 1;
            underlyingKeyword = "bool";
            signExtend = false;
            return true;
        }

        if (IntegerTypeInfo.TryCreate(type, out var intInfo))
        {
            kind = intInfo.IsSigned ? BitfieldMemberKind.SignedInteger : BitfieldMemberKind.UnsignedInteger;
            maxBitWidth = intInfo.BitWidth;
            underlyingKeyword = intInfo.Keyword;
            signExtend = intInfo.IsSigned;
            return true;
        }

        if (type is INamedTypeSymbol { TypeKind: TypeKind.Enum, EnumUnderlyingType: { } enumUnderlying } enumSymbol &&
            IntegerTypeInfo.TryCreate(enumUnderlying, out var enumInt))
        {
            kind = BitfieldMemberKind.Enum;
            maxBitWidth = enumInt.BitWidth;
            underlyingKeyword = enumInt.Keyword;
            signExtend = HasNegativeEnumMember(enumSymbol, enumInt);
            return true;
        }

        kind = default;
        maxBitWidth = 0;
        underlyingKeyword = string.Empty;
        signExtend = false;
        return false;
    }

    private static Location GetPropertyTypeLocation(IPropertySymbol property, CancellationToken cancellationToken) => property.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax(cancellationToken) switch
    {
        PropertyDeclarationSyntax propSyntax => propSyntax.Type.GetLocation(),
        _ => property.Locations.FirstOrDefault() ?? Location.None
    };

    private static string? FormatAccessorAccessibility(Accessibility propertyAccessibility, IMethodSymbol? accessor) => accessor is not null && accessor.DeclaredAccessibility != propertyAccessibility ? accessor.DeclaredAccessibility.FormatAccessibility() : null;

    private static bool HasDisallowedUserStateMembers(INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.EnumerateUserInstanceStateMembers())
        {
            if (member is IPropertySymbol prop && FindBitsAttribute(prop) is not null)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private static bool HasUserIsZeroMember(INamedTypeSymbol symbol)
    {
        foreach (var member in symbol.GetMembers("IsZero"))
        {
            if (!member.IsImplicitlyDeclared &&
                member.DeclaringSyntaxReferences.Any(static r => !r.SyntaxTree.FilePath.EndsWith(".g.cs", StringComparison.OrdinalIgnoreCase)))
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
        var allowOverlapping = ReadAllowOverlapping(attribute);

        var storageValid = TryResolveStorageType(attribute, out var storage, out var invalidStorageType);
        if (!storageValid && invalidStorageType is not null)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.InvalidBitfieldStorageTypeError,
                attribute.GetTypeArgumentLocation(0, symbol, cancellationToken),
                symbol.Name,
                invalidStorageType.GetShortName()));
        }

        foreach (var attr in symbol.EnumerateStructLayoutAttributes())
        {
            var location = attr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation()
                ?? symbol.Locations.FirstOrDefault()
                ?? Location.None;

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.BitfieldFieldNotAllowedError,
                location,
                symbol.Name,
                "[StructLayout]"));
        }

        foreach (var stateMember in symbol.EnumerateUserInstanceStateMembers())
        {
            if (stateMember is IPropertySymbol bitProp && FindBitsAttribute(bitProp) is not null)
            {
                continue;
            }

            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.BitfieldFieldNotAllowedError,
                stateMember.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name,
                stateMember.Name));
        }

        var nextOffset = 0L;
        var memberCount = 0;
        var placedRanges = new List<(string Name, int Start, int End)>();

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol prop)
            {
                continue;
            }

            var bitsAttr = FindBitsAttribute(prop);
            if (bitsAttr is null)
            {
                continue;
            }

            memberCount++;
            var propLoc = prop.Locations.FirstOrDefault() ?? Location.None;
            var attrLoc = bitsAttr.ApplicationSyntaxReference?.GetSyntax(cancellationToken).GetLocation() ?? propLoc;

            if (prop.IsStatic || prop.IsIndexer || !prop.IsPartialDefinition)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldMemberError,
                    propLoc,
                    symbol.Name,
                    prop.Name,
                    "must be a non-static, non-indexer 'partial' property"));
                continue;
            }

            if (prop.RefKind != RefKind.None)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldMemberError,
                    propLoc,
                    symbol.Name,
                    prop.Name,
                    "cannot return by 'ref'"));
            }

            if (prop.GetMethod is null)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldMemberError,
                    propLoc,
                    symbol.Name,
                    prop.Name,
                    "must declare a 'get' accessor"));
            }

            if (symbol.IsReadOnly && prop.SetMethod is { IsInitOnly: false })
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldMemberError,
                    prop.SetMethod.Locations.FirstOrDefault() ?? propLoc,
                    symbol.Name,
                    prop.Name,
                    "cannot declare a mutable 'set' accessor inside a 'readonly' bitfield struct; use 'init' instead"));
            }

            if (prop.Name == "RawValue")
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldMemberError,
                    propLoc,
                    symbol.Name,
                    prop.Name,
                    "property name 'RawValue' conflicts with the generated storage field"));
            }

            var typeValid = false;
            var memberKind = default(BitfieldMemberKind);
            var maxTypeBits = 0;

            if (prop.Type.TypeKind != TypeKind.Error)
            {
                typeValid = TryClassifyMemberType(prop.Type, out memberKind, out maxTypeBits, out _, out _);
                if (!typeValid)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        DiagnosticDescriptors.InvalidBitfieldMemberError,
                        GetPropertyTypeLocation(prop, cancellationToken),
                        symbol.Name,
                        prop.Name,
                        $"type '{prop.Type.GetShortName()}' is not supported; use bool, an integer primitive (byte–ulong), or an enum"));
                }
            }

            var (width, explicitOffset) = ReadBitsArguments(bitsAttr);
            var hasExplicitOffset = bitsAttr.NamedArguments.Any(static p => p.Key == "Offset");

            var rangeValid = true;
            if (width <= 0)
            {
                rangeValid = false;
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldRangeError,
                    attrLoc,
                    symbol.Name,
                    prop.Name,
                    $"Width '{width}' must be greater than zero"));
            }
            else if (typeValid && memberKind == BitfieldMemberKind.Boolean && width != 1)
            {
                rangeValid = false;
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldRangeError,
                    attrLoc,
                    symbol.Name,
                    prop.Name,
                    $"bool property must have Width = 1, but got {width}"));
            }
            else if (typeValid && width > maxTypeBits)
            {
                rangeValid = false;
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldRangeError,
                    attrLoc,
                    symbol.Name,
                    prop.Name,
                    $"Width '{width}' exceeds the {maxTypeBits}-bit width of '{prop.Type.GetShortName()}'"));
            }

            if (hasExplicitOffset && explicitOffset < 0)
            {
                rangeValid = false;
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldRangeError,
                    bitsAttr.GetNamedArgumentLocation("Offset", symbol, cancellationToken),
                    symbol.Name,
                    prop.Name,
                    $"Offset '{explicitOffset}' must be non-negative"));
            }

            if (!rangeValid || !storageValid)
            {
                continue;
            }

            var offsetLong = hasExplicitOffset ? explicitOffset : nextOffset;
            var endLong = offsetLong + width;
            nextOffset = endLong;

            if (endLong > storage.BitWidth)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    DiagnosticDescriptors.InvalidBitfieldRangeError,
                    attrLoc,
                    symbol.Name,
                    prop.Name,
                    $"bits [{offsetLong}..{endLong}) exceed the {storage.BitWidth}-bit capacity of '{storage.Keyword}'"));
                continue;
            }

            var offset = (int)offsetLong;
            var end = (int)endLong;

            if (!allowOverlapping)
            {
                foreach (var placed in placedRanges)
                {
                    if (offset < placed.End && placed.Start < end)
                    {
                        context.ReportDiagnostic(Diagnostic.Create(
                            DiagnosticDescriptors.OverlappingBitfieldRangeError,
                            attrLoc,
                            symbol.Name,
                            prop.Name,
                            offset,
                            end,
                            placed.Name,
                            placed.Start,
                            placed.End));
                        break;
                    }
                }
            }

            placedRanges.Add((prop.Name, offset, end));
        }

        if (memberCount == 0)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                DiagnosticDescriptors.EmptyBitfieldError,
                symbol.Locations.FirstOrDefault() ?? Location.None,
                symbol.Name));
        }
    }

    public override bool IsSemanticValid(GeneratorAttributeSyntaxContext generatorContext, in BitfieldContext context, CancellationToken token)
    {
        if (context.Storage.Keyword is null || context.Members.IsEmpty)
            return false;

        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];
        var allowOverlapping = ReadAllowOverlapping(attribute);

        if (symbol.HasStructLayoutAttribute() || HasDisallowedUserStateMembers(symbol))
            return false;

        if (!TryResolveStorageType(attribute, out var storage, out _))
            return false;

        var nextOffset = 0L;
        var placedRanges = new List<(int Start, int End)>();

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol prop)
            {
                continue;
            }

            var bitsAttr = FindBitsAttribute(prop);
            if (bitsAttr is null)
            {
                continue;
            }

            if (prop.IsStatic || prop.IsIndexer || !prop.IsPartialDefinition ||
                prop.RefKind != RefKind.None || prop.GetMethod is null || prop.Name == "RawValue" ||
                (symbol.IsReadOnly && prop.SetMethod is { IsInitOnly: false }) ||
                prop.Type.TypeKind == TypeKind.Error)
            {
                return false;
            }

            if (!TryClassifyMemberType(prop.Type, out var memberKind, out var maxTypeBits, out _, out _))
            {
                return false;
            }

            var (width, explicitOffset) = ReadBitsArguments(bitsAttr);
            var hasExplicitOffset = bitsAttr.NamedArguments.Any(static p => p.Key == "Offset");

            if (width <= 0 ||
                (memberKind == BitfieldMemberKind.Boolean && width != 1) ||
                width > maxTypeBits ||
                (hasExplicitOffset && explicitOffset < 0))
            {
                return false;
            }

            var offsetLong = hasExplicitOffset ? explicitOffset : nextOffset;
            var endLong = offsetLong + width;
            nextOffset = endLong;

            if (endLong > storage.BitWidth)
            {
                return false;
            }

            var offset = (int)offsetLong;
            var end = (int)endLong;

            if (!allowOverlapping)
            {
                foreach (var (placedStart, placedEnd) in placedRanges)
                {
                    if (offset < placedEnd && placedStart < end)
                    {
                        return false;
                    }
                }
            }

            placedRanges.Add((offset, end));
        }

        return placedRanges.Count > 0;
    }

    public override BitfieldContext CreateContext(GeneratorAttributeSyntaxContext generatorContext, TargetStructInfo target)
    {
        var symbol = (INamedTypeSymbol)generatorContext.TargetSymbol;
        var attribute = generatorContext.Attributes[0];

        if (!TryResolveStorageType(attribute, out var storage, out _))
            return new BitfieldContext(target, default, EmitIsZero: false, EquatableArray<BitfieldMemberInfo>.Empty);

        var builder = ImmutableArray.CreateBuilder<BitfieldMemberInfo>();
        var nextOffset = 0L;

        foreach (var member in symbol.GetMembers())
        {
            if (member is not IPropertySymbol { IsPartialDefinition: true, IsStatic: false, IsIndexer: false } prop)
            {
                continue;
            }

            var bitsAttr = FindBitsAttribute(prop);
            if (bitsAttr is null)
            {
                continue;
            }

            if (prop.Type.TypeKind == TypeKind.Error ||
                !TryClassifyMemberType(prop.Type, out var kind, out _, out var underlyingKeyword, out var signExtend))
            {
                continue;
            }

            var (width, explicitOffset) = ReadBitsArguments(bitsAttr);
            var hasExplicitOffset = bitsAttr.NamedArguments.Any(static p => p.Key == "Offset");
            var offsetLong = hasExplicitOffset ? explicitOffset : nextOffset;
            nextOffset = offsetLong + width;

            if (offsetLong is < 0 or > 64)
            {
                continue;
            }

            var propSyntax = prop.DeclaringSyntaxReferences.FirstOrDefault()?.GetSyntax() as PropertyDeclarationSyntax;
            var isPropertyReadOnly = propSyntax?.Modifiers.Any(SyntaxKind.ReadOnlyKeyword) == true;
            var isGetterReadOnly = !target.IsReadOnly && !isPropertyReadOnly && prop.GetMethod?.IsReadOnly == true;

            builder.Add(new BitfieldMemberInfo(
                Name: SymbolExtensions.EscapeIdentifier(prop.Name),
                RawName: prop.Name,
                TypeFullName: prop.Type.GetFullyQualifiedName(),
                TypeShortName: prop.Type.GetShortName(),
                Accessibility: prop.DeclaredAccessibility.FormatAccessibility(),
                GetterAccessibility: FormatAccessorAccessibility(prop.DeclaredAccessibility, prop.GetMethod),
                SetterAccessibility: FormatAccessorAccessibility(prop.DeclaredAccessibility, prop.SetMethod),
                Kind: kind,
                UnderlyingKeyword: underlyingKeyword,
                SignExtend: signExtend,
                Offset: (int)offsetLong,
                Width: width,
                HasSetter: prop.SetMethod is not null,
                IsInitOnly: prop.SetMethod?.IsInitOnly == true,
                IsReadOnly: isPropertyReadOnly,
                IsGetterReadOnly: isGetterReadOnly));
        }

        var emitIsZero = !HasUserIsZeroMember(symbol);
        return new BitfieldContext(target, storage, emitIsZero, new EquatableArray<BitfieldMemberInfo>(builder.ToImmutable()));
    }
}

[Generator(LanguageNames.CSharp)]
public sealed class BitfieldGenerator() : TypeGenerator<BitfieldContext>(BitfieldSpec.Instance)
{
    private const string CommonUsings = """
        using System;
        using System.Diagnostics;
        using System.Numerics;
        using System.Runtime.CompilerServices;
        using System.Runtime.InteropServices;
        using System.Text.Unicode;
        """;

    private static string FormatHex(ulong value, bool is64) => is64 ? $"0x{value.ToString("X", CultureInfo.InvariantCulture)}UL" : $"0x{value.ToString("X", CultureInfo.InvariantCulture)}u";

    private static string FormatLayoutDocComment(BitfieldContext context)
    {
        var storage = context.Storage;
        var byteSize = storage.BitWidth / 8;
        var fields = string.Join(", ", context.Members.Select(static m => $"[{m.Offset}..{m.Offset + m.Width}): <c>{SymbolExtensions.EscapeXml(m.TypeShortName)} {m.RawName}</c>"));
        return $"""
            /// <remarks>
            /// <b>Memory layout (<see cref="LayoutKind.Sequential"/>, {byteSize} B, blittable, LSB-first):</b>
            /// backed by <c>{storage.Keyword} RawValue</c>; bits: {fields}.
            /// </remarks>
            """;
    }

    private static string FormatTypeHeader(BitfieldContext context)
    {
        var target = context.Target;
        var ro = target.IsReadOnly ? "readonly " : string.Empty;
        var name = target.DeclarationName;

        return $"""
            {target.Accessibility} {ro}partial struct {name} :
                IEquatable<{name}>,
                IEqualityOperators<{name}, {name}, bool>,
                IBitwiseOperators<{name}, {name}, {name}>,
                ISpanFormattable,
                IUtf8SpanFormattable
            """;
    }

    private static string FormatGetExpression(IntegerTypeInfo storage, BitfieldMemberInfo member)
    {
        var is64 = storage.BitWidth == 64;
        var calcBits = is64 ? 64 : 32;
        var signedCalc = is64 ? "long" : "int";
        var mask = member.Width == 64 ? ulong.MaxValue : (1UL << member.Width) - 1UL;

        if (member.Kind == BitfieldMemberKind.Boolean)
            return $"(RawValue & {FormatHex(1UL << member.Offset, is64)}) != 0";

        if (member.SignExtend)
        {
            var leftShift = calcBits - member.Offset - member.Width;
            var rightShift = calcBits - member.Width;
            var rawAsCalc = storage.BitWidth < 32 ? "(uint)RawValue" : "RawValue";

            string signedExpr;
            if (leftShift == 0 && rightShift == 0)
            {
                signedExpr = $"unchecked(({signedCalc}){rawAsCalc})";
            }
            else if (leftShift == 0)
            {
                signedExpr = $"unchecked(({signedCalc}){rawAsCalc}) >> {rightShift}";
            }
            else
            {
                signedExpr = $"unchecked(({signedCalc})({rawAsCalc} << {leftShift})) >> {rightShift}";
            }

            if (member.Kind == BitfieldMemberKind.Enum)
            {
                return $"unchecked(({member.TypeFullName})({signedExpr}))";
            }

            return member.UnderlyingKeyword == signedCalc ? signedExpr : $"unchecked(({member.TypeFullName})({signedExpr}))";
        }

        string unsignedExpr;
        if (member.Offset == 0 && member.Width == storage.BitWidth)
        {
            unsignedExpr = "RawValue";
        }
        else if (member.Offset == 0)
        {
            unsignedExpr = $"RawValue & {FormatHex(mask, is64)}";
        }
        else if (member.Offset + member.Width == storage.BitWidth)
        {
            unsignedExpr = $"RawValue >> {member.Offset}";
        }
        else
        {
            unsignedExpr = $"(RawValue >> {member.Offset}) & {FormatHex(mask, is64)}";
        }

        if (member.Kind == BitfieldMemberKind.Enum)
            return $"unchecked(({member.TypeFullName})({unsignedExpr}))";

        if (unsignedExpr == "RawValue")
            return member.UnderlyingKeyword == storage.Keyword ? "RawValue" : $"unchecked(({member.TypeFullName})RawValue)";

        return storage.BitWidth >= 32 && member.UnderlyingKeyword == storage.Keyword ? unsignedExpr : $"unchecked(({member.TypeFullName})({unsignedExpr}))";
    }

    private static string FormatSetStatement(IntegerTypeInfo storage, BitfieldMemberInfo member)
    {
        var is64 = storage.BitWidth == 64;
        var calc = is64 ? "ulong" : "uint";
        var calcBits = is64 ? 64 : 32;
        var storageMask = storage.BitWidth == 64 ? ulong.MaxValue : (1UL << storage.BitWidth) - 1UL;
        var mask = member.Width == 64 ? ulong.MaxValue : (1UL << member.Width) - 1UL;
        var shiftedMask = mask << member.Offset;
        var clearMask = storageMask & ~shiftedMask;
        var needsStorageCast = storage.BitWidth < 32;

        if (member.Kind == BitfieldMemberKind.Boolean)
        {
            var bitHex = FormatHex(1UL << member.Offset, is64);
            var zeroLit = is64 ? "0UL" : "0u";
            var expr = $"(RawValue & {FormatHex(clearMask, is64)}) | (value ? {bitHex} : {zeroLit})";
            return needsStorageCast ? $"RawValue = ({storage.Keyword})({expr});" : $"RawValue = {expr};";
        }

        if (member.Offset == 0 && member.Width == storage.BitWidth)
            return member.Kind == BitfieldMemberKind.UnsignedInteger && member.UnderlyingKeyword == storage.Keyword ? "RawValue = value;" : $"RawValue = unchecked(({storage.Keyword})value);";

        var valueAsCalc = member.Kind == BitfieldMemberKind.UnsignedInteger && member.UnderlyingKeyword == calc ? "value" : $"unchecked(({calc})value)";
        var masked = member.Width == calcBits ? valueAsCalc : $"({valueAsCalc} & {FormatHex(mask, is64)})";
        var inserted = member.Offset == 0 ? masked : $"({masked} << {member.Offset})";
        var combined = $"(RawValue & {FormatHex(clearMask, is64)}) | {inserted}";
        return needsStorageCast ? $"RawValue = ({storage.Keyword})({combined});" : $"RawValue = {combined};";
    }

    private static string GetPropertiesSection(BitfieldContext context)
    {
        var ro = context.Target.IsReadOnly ? string.Empty : "readonly ";
        var blocks = new List<string>(context.Members.Length + 1);

        if (context.EmitIsZero)
        {
            blocks.Add($$"""
                public {{ro}}bool IsZero
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    get => RawValue == 0;
                }
                """);
        }

        foreach (var m in context.Members.OrderBy(static m => SymbolExtensions.GetVisibilitySortOrder(m.Accessibility)))
        {
            var propRo = !context.Target.IsReadOnly && m.IsReadOnly ? "readonly " : string.Empty;
            var getAcc = m.GetterAccessibility is not null ? $"{m.GetterAccessibility} " : string.Empty;
            var getRo = m.IsGetterReadOnly ? "readonly " : string.Empty;
            var getExpr = FormatGetExpression(context.Storage, m);

            if (!m.HasSetter)
            {
                blocks.Add($$"""
                    {{m.Accessibility}} {{propRo}}partial {{m.TypeFullName}} {{m.Name}}
                    {
                        [MethodImpl(MethodImplOptions.AggressiveInlining)]
                        {{getAcc}}{{getRo}}get => {{getExpr}};
                    }
                    """);
                continue;
            }

            var setAcc = m.SetterAccessibility is not null ? $"{m.SetterAccessibility} " : string.Empty;
            var setKeyword = m.IsInitOnly ? "init" : "set";
            var setStmt = FormatSetStatement(context.Storage, m);

            blocks.Add($$"""
                {{m.Accessibility}} {{propRo}}partial {{m.TypeFullName}} {{m.Name}}
                {
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{getAcc}}{{getRo}}get => {{getExpr}};
                    [MethodImpl(MethodImplOptions.AggressiveInlining)]
                    {{setAcc}}{{setKeyword}} => {{setStmt}}
                }
                """);
        }

        return string.Join("\n\n", blocks);
    }

    private static string GetEqualityAndFormattingSection(BitfieldContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var displayName = target.DisplayName;
        var ro = target.IsReadOnly ? string.Empty : "readonly ";
        var formattedFields = string.Join(
            ", ",
            context.Members.Select(m =>
            {
                var valueExpr = target.IsReadOnly || m.IsReadOnly || m.IsGetterReadOnly ? m.Name : $"({FormatGetExpression(context.Storage, m)})";
                return $"{m.RawName}: {{{valueExpr}}}";
            }));

        return $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}override bool Equals(object? obj) => obj is {name} other && Equals(other);

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}override int GetHashCode() => RawValue.GetHashCode();

            public {ro}override string ToString() => $"{displayName}({formattedFields})";

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public {ro}bool Equals({name} other) => RawValue == other.RawValue;

            public {ro}bool TryFormat(Span<char> destination, out int charsWritten, IFormatProvider? provider = null) => MemoryExtensions.TryWrite(destination, provider, $"{displayName}({formattedFields})", out charsWritten);

            public {ro}bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, IFormatProvider? provider = null) => Utf8.TryWrite(utf8Destination, provider, $"{displayName}({formattedFields})", out bytesWritten);

            {ro}string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

            {ro}bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(destination, out charsWritten, provider);

            {ro}bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(utf8Destination, out bytesWritten, provider);
            """;
    }

    private static string GetOperatorsSection(string name, IntegerTypeInfo storage)
    {
        var cast = storage.BitWidth < 32 ? $"({storage.Keyword})" : string.Empty;
        var notExpr = storage.BitWidth < 32 ? $"unchecked(({storage.Keyword})~value.RawValue)" : "~value.RawValue";
        return $"""
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} operator ~({name} value) => new({notExpr});

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} operator &({name} left, {name} right) => new({cast}(left.RawValue & right.RawValue));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} operator |({name} left, {name} right) => new({cast}(left.RawValue | right.RawValue));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static {name} operator ^({name} left, {name} right) => new({cast}(left.RawValue ^ right.RawValue));

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator ==({name} left, {name} right) => left.RawValue == right.RawValue;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static bool operator !=({name} left, {name} right) => left.RawValue != right.RawValue;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static explicit operator {storage.Keyword}({name} value) => value.RawValue;

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static explicit operator {name}({storage.Keyword} rawValue) => new(rawValue);
            """;
    }

    protected override string GenerateSource(BitfieldContext context)
    {
        var target = context.Target;
        var name = target.DeclarationName;
        var rawName = target.RawName;
        var storage = context.Storage;
        var fieldRo = target.IsReadOnly ? "readonly " : string.Empty;

        return target.FormatSourceFile(
            usings: CommonUsings,
            docComment: FormatLayoutDocComment(context),
            attributes:
            [
                """[DebuggerDisplay("{ToString(),raw}")]""",
                "[StructLayout(LayoutKind.Sequential)]",
                target.SkipLocalsInitAttribute
            ],
            typeHeader: FormatTypeHeader(context),
            members:
            [
                $"public {fieldRo}{storage.Keyword} RawValue;",
                $"public static {name} Zero => default;",
                $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static {name} FromRaw({storage.Keyword} rawValue) => new(rawValue);
                """,
                $"""
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public {rawName}({storage.Keyword} rawValue) => RawValue = rawValue;
                """,
                GetPropertiesSection(context),
                GetEqualityAndFormattingSection(context),
                GetOperatorsSection(name, storage)
            ]);
    }
}
