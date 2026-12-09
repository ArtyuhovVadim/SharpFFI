using System.Globalization;
using Microsoft.CodeAnalysis;

namespace SharpFFI.Generators.Core;

public readonly record struct IntegerTypeInfo(
    SpecialType SpecialType,
    string Keyword,
    bool IsSigned,
    long MinValue,
    ulong MaxValue)
{
    public static readonly IntegerTypeInfo Byte = new(SpecialType.System_Byte, "byte", false, byte.MinValue, byte.MaxValue);

    public static bool TryCreate(ITypeSymbol type, out IntegerTypeInfo info)
    {
        info = type.SpecialType switch
        {
            SpecialType.System_Byte => Byte,
            SpecialType.System_SByte => new(SpecialType.System_SByte, "sbyte", true, sbyte.MinValue, (ulong)sbyte.MaxValue),
            SpecialType.System_Int16 => new(SpecialType.System_Int16, "short", true, short.MinValue, (ulong)short.MaxValue),
            SpecialType.System_UInt16 => new(SpecialType.System_UInt16, "ushort", false, ushort.MinValue, ushort.MaxValue),
            SpecialType.System_Int32 => new(SpecialType.System_Int32, "int", true, int.MinValue, (ulong)int.MaxValue),
            SpecialType.System_UInt32 => new(SpecialType.System_UInt32, "uint", false, uint.MinValue, uint.MaxValue),
            SpecialType.System_Int64 => new(SpecialType.System_Int64, "long", true, long.MinValue, (ulong)long.MaxValue),
            SpecialType.System_UInt64 => new(SpecialType.System_UInt64, "ulong", false, (long)ulong.MinValue, ulong.MaxValue),
            _ => default
        };

        return info.Keyword is not null;
    }

    public bool TryParse(object? rawValue, out ulong bits)
    {
        if (rawValue is ulong u)
        {
            bits = u;
            return u <= MaxValue;
        }

        long? signed = rawValue switch
        {
            byte v => v,
            sbyte v => v,
            short v => v,
            ushort v => v,
            int v => v,
            uint v => v,
            long v => v,
            _ => null
        };

        if (signed is { } s && s >= MinValue && (s < 0 || (ulong)s <= MaxValue))
        {
            bits = unchecked((ulong)s);
            return true;
        }

        bits = 0;
        return false;
    }

    public bool TryIncrement(ulong currentBits, out ulong nextBits)
    {
        if (currentBits == MaxValue)
        {
            nextBits = 0;
            return false;
        }

        nextBits = unchecked(currentBits + 1UL);
        return true;
    }

    public bool IsNegative(ulong bits) => IsSigned && unchecked((long)bits) < 0;

    public string Format(ulong bits) => IsSigned
        ? unchecked((long)bits).ToString(CultureInfo.InvariantCulture)
        : bits.ToString(CultureInfo.InvariantCulture);
}
