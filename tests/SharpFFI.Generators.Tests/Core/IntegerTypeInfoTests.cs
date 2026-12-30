using Microsoft.CodeAnalysis;
using SharpFFI.Generators.Core;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests.Core;

public sealed class IntegerTypeInfoTests
{
    private static IntegerTypeInfo GetInfo(SpecialType specialType)
    {
        var compilation = CreateCompilation(string.Empty);
        Assert.True(IntegerTypeInfo.TryCreate(compilation.GetSpecialType(specialType), out var info));
        return info;
    }

    [Theory]
    [InlineData(SpecialType.System_IntPtr)]
    [InlineData(SpecialType.System_UIntPtr)]
    [InlineData(SpecialType.System_Double)]
    [InlineData(SpecialType.System_String)]
    [InlineData(SpecialType.System_Boolean)]
    public void TryCreate_UnsupportedSpecialType_ReturnsFalse(SpecialType specialType)
    {
        // Arrange
        var compilation = CreateCompilation(string.Empty);
        var symbol = compilation.GetSpecialType(specialType);

        // Act
        var created = IntegerTypeInfo.TryCreate(symbol, out var info);

        // Assert
        Assert.False(created);
        Assert.Null(info.Keyword);
    }

    [Theory]
    [InlineData(SpecialType.System_Byte, "byte", 8, false, 0L, byte.MaxValue)]
    [InlineData(SpecialType.System_SByte, "sbyte", 8, true, sbyte.MinValue, (ulong)sbyte.MaxValue)]
    [InlineData(SpecialType.System_Int16, "short", 16, true, short.MinValue, (ulong)short.MaxValue)]
    [InlineData(SpecialType.System_UInt16, "ushort", 16, false, 0L, ushort.MaxValue)]
    [InlineData(SpecialType.System_Int32, "int", 32, true, int.MinValue, (ulong)int.MaxValue)]
    [InlineData(SpecialType.System_UInt32, "uint", 32, false, 0L, uint.MaxValue)]
    [InlineData(SpecialType.System_Int64, "long", 64, true, long.MinValue, (ulong)long.MaxValue)]
    [InlineData(SpecialType.System_UInt64, "ulong", 64, false, 0L, ulong.MaxValue)]
    public void TryCreate_SupportedIntegerSpecialType_PopulatesExpectedMetadata(
        SpecialType specialType,
        string expectedKeyword,
        int expectedBitWidth,
        bool expectedSigned,
        long expectedMin,
        ulong expectedMax)
    {
        // Arrange
        var compilation = CreateCompilation(string.Empty);
        var symbol = compilation.GetSpecialType(specialType);

        // Act
        var created = IntegerTypeInfo.TryCreate(symbol, out var info);

        // Assert
        Assert.True(created);
        Assert.Equal(specialType, info.SpecialType);
        Assert.Equal(expectedKeyword, info.Keyword);
        Assert.Equal(expectedBitWidth, info.BitWidth);
        Assert.Equal(expectedSigned, info.IsSigned);
        Assert.Equal(expectedMin, info.MinValue);
        Assert.Equal(expectedMax, info.MaxValue);
    }

    [Fact]
    public void TryParse_UnsignedTypesAtMinAndMaxBoundaries_ReturnsTrueAndExactBits()
    {
        // Arrange
        var byteInfo = GetInfo(SpecialType.System_Byte);
        var ushortInfo = GetInfo(SpecialType.System_UInt16);
        var uintInfo = GetInfo(SpecialType.System_UInt32);
        var ulongInfo = GetInfo(SpecialType.System_UInt64);

        // Act
        var byteMinOk = byteInfo.TryParse((byte)0, out var byteMin);
        var byteMaxOk = byteInfo.TryParse(byte.MaxValue, out var byteMax);
        var byteFromUlongOk = byteInfo.TryParse(255UL, out var byteFromUlong);
        var ushortMaxOk = ushortInfo.TryParse(ushort.MaxValue, out var ushortMax);
        var uintMaxOk = uintInfo.TryParse(uint.MaxValue, out var uintMax);
        var ulongZeroOk = ulongInfo.TryParse(0UL, out var ulongZero);
        var ulongMaxOk = ulongInfo.TryParse(ulong.MaxValue, out var ulongMax);

        // Assert
        Assert.True(byteMinOk);
        Assert.Equal(0UL, byteMin);
        Assert.True(byteMaxOk);
        Assert.Equal(255UL, byteMax);
        Assert.True(byteFromUlongOk);
        Assert.Equal(255UL, byteFromUlong);
        Assert.True(ushortMaxOk);
        Assert.Equal(ushort.MaxValue, ushortMax);
        Assert.True(uintMaxOk);
        Assert.Equal(uint.MaxValue, uintMax);
        Assert.True(ulongZeroOk);
        Assert.Equal(0UL, ulongZero);
        Assert.True(ulongMaxOk);
        Assert.Equal(ulong.MaxValue, ulongMax);
    }

    [Fact]
    public void TryParse_UnsignedTypesOutsideBounds_ReturnsFalse()
    {
        // Arrange
        var byteInfo = GetInfo(SpecialType.System_Byte);
        var ushortInfo = GetInfo(SpecialType.System_UInt16);
        var uintInfo = GetInfo(SpecialType.System_UInt32);
        var ulongInfo = GetInfo(SpecialType.System_UInt64);

        // Act
        var byteNeg = byteInfo.TryParse(-1, out _);
        var byteOverInt = byteInfo.TryParse(256, out _);
        var byteOverUlong = byteInfo.TryParse(256UL, out _);
        var ushortNeg = ushortInfo.TryParse(-1, out _);
        var ushortOver = ushortInfo.TryParse(ushort.MaxValue + 1, out _);
        var uintNeg = uintInfo.TryParse(-1L, out _);
        var uintOver = uintInfo.TryParse((ulong)uint.MaxValue + 1UL, out _);
        var ulongNeg = ulongInfo.TryParse(-1, out _);

        // Assert
        Assert.False(byteNeg);
        Assert.False(byteOverInt);
        Assert.False(byteOverUlong);
        Assert.False(ushortNeg);
        Assert.False(ushortOver);
        Assert.False(uintNeg);
        Assert.False(uintOver);
        Assert.False(ulongNeg);
    }

    [Fact]
    public void TryParse_SignedTypesAtMinAndMaxBoundaries_ReturnsTrueAndTwosComplementBits()
    {
        // Arrange
        var sbyteInfo = GetInfo(SpecialType.System_SByte);
        var shortInfo = GetInfo(SpecialType.System_Int16);
        var intInfo = GetInfo(SpecialType.System_Int32);
        var longInfo = GetInfo(SpecialType.System_Int64);

        // Act
        var sbMinOk = sbyteInfo.TryParse(sbyte.MinValue, out var sbMin);
        var sbMaxOk = sbyteInfo.TryParse(sbyte.MaxValue, out var sbMax);
        var shMinOk = shortInfo.TryParse(short.MinValue, out var shMin);
        var shMaxOk = shortInfo.TryParse(short.MaxValue, out var shMax);
        var iMinOk = intInfo.TryParse(int.MinValue, out var iMin);
        var iMaxOk = intInfo.TryParse(int.MaxValue, out var iMax);
        var lMinOk = longInfo.TryParse(long.MinValue, out var lMin);
        var lMaxOk = longInfo.TryParse(long.MaxValue, out var lMax);

        // Assert
        Assert.True(sbMinOk);
        Assert.Equal(unchecked((ulong)sbyte.MinValue), sbMin);
        Assert.True(sbMaxOk);
        Assert.Equal((ulong)sbyte.MaxValue, sbMax);
        Assert.True(shMinOk);
        Assert.Equal(unchecked((ulong)short.MinValue), shMin);
        Assert.True(shMaxOk);
        Assert.Equal((ulong)short.MaxValue, shMax);
        Assert.True(iMinOk);
        Assert.Equal(unchecked((ulong)int.MinValue), iMin);
        Assert.True(iMaxOk);
        Assert.Equal((ulong)int.MaxValue, iMax);
        Assert.True(lMinOk);
        Assert.Equal(unchecked((ulong)long.MinValue), lMin);
        Assert.True(lMaxOk);
        Assert.Equal((ulong)long.MaxValue, lMax);
    }

    [Fact]
    public void TryParse_SignedTypesOutsideBounds_ReturnsFalse()
    {
        // Arrange
        var sbyteInfo = GetInfo(SpecialType.System_SByte);
        var shortInfo = GetInfo(SpecialType.System_Int16);
        var intInfo = GetInfo(SpecialType.System_Int32);
        var longInfo = GetInfo(SpecialType.System_Int64);

        // Act
        var sbUnder = sbyteInfo.TryParse(-129, out _);
        var sbOverInt = sbyteInfo.TryParse(128, out _);
        var sbOverUlong = sbyteInfo.TryParse(200UL, out _);
        var shUnder = shortInfo.TryParse(short.MinValue - 1, out _);
        var shOver = shortInfo.TryParse(short.MaxValue + 1, out _);
        var iUnder = intInfo.TryParse((long)int.MinValue - 1L, out _);
        var iOver = intInfo.TryParse((long)int.MaxValue + 1L, out _);
        var lOver = longInfo.TryParse((ulong)long.MaxValue + 1UL, out _);

        // Assert
        Assert.False(sbUnder);
        Assert.False(sbOverInt);
        Assert.False(sbOverUlong);
        Assert.False(shUnder);
        Assert.False(shOver);
        Assert.False(iUnder);
        Assert.False(iOver);
        Assert.False(lOver);
    }

    [Fact]
    public void TryParse_NonIntegerOrNullValues_ReturnsFalseAndZeroBits()
    {
        // Arrange
        var intInfo = GetInfo(SpecialType.System_Int32);

        // Act
        var stringParsed = intInfo.TryParse("bad", out var stringBits);
        var nullParsed = intInfo.TryParse(null, out var nullBits);
        var doubleParsed = intInfo.TryParse(3.14, out var doubleBits);

        // Assert
        Assert.False(stringParsed);
        Assert.Equal(0UL, stringBits);
        Assert.False(nullParsed);
        Assert.Equal(0UL, nullBits);
        Assert.False(doubleParsed);
        Assert.Equal(0UL, doubleBits);
    }

    [Fact]
    public void IsNegative_SignedAndUnsignedExtremes_DetectsOnlySignedNegativeValues()
    {
        // Arrange
        var byteInfo = GetInfo(SpecialType.System_Byte);
        var ushortInfo = GetInfo(SpecialType.System_UInt16);
        var uintInfo = GetInfo(SpecialType.System_UInt32);
        var ulongInfo = GetInfo(SpecialType.System_UInt64);
        var sbyteInfo = GetInfo(SpecialType.System_SByte);
        var shortInfo = GetInfo(SpecialType.System_Int16);
        var intInfo = GetInfo(SpecialType.System_Int32);
        var longInfo = GetInfo(SpecialType.System_Int64);

        // Act & Assert
        Assert.False(byteInfo.IsNegative(byte.MaxValue));
        Assert.False(ushortInfo.IsNegative(ushort.MaxValue));
        Assert.False(uintInfo.IsNegative(uint.MaxValue));
        Assert.False(ulongInfo.IsNegative(ulong.MaxValue));
        Assert.True(sbyteInfo.IsNegative(unchecked((ulong)sbyte.MinValue)));
        Assert.False(sbyteInfo.IsNegative((ulong)sbyte.MaxValue));
        Assert.True(shortInfo.IsNegative(unchecked((ulong)short.MinValue)));
        Assert.True(intInfo.IsNegative(unchecked((ulong)int.MinValue)));
        Assert.True(longInfo.IsNegative(unchecked((ulong)long.MinValue)));
        Assert.False(longInfo.IsNegative((ulong)long.MaxValue));
    }

    [Fact]
    public void Format_SignedAndUnsignedExtremes_FormatsInvariantDecimalStrings()
    {
        // Arrange
        var byteInfo = GetInfo(SpecialType.System_Byte);
        var sbyteInfo = GetInfo(SpecialType.System_SByte);
        var shortInfo = GetInfo(SpecialType.System_Int16);
        var ushortInfo = GetInfo(SpecialType.System_UInt16);
        var intInfo = GetInfo(SpecialType.System_Int32);
        var uintInfo = GetInfo(SpecialType.System_UInt32);
        var longInfo = GetInfo(SpecialType.System_Int64);
        var ulongInfo = GetInfo(SpecialType.System_UInt64);

        // Act & Assert
        Assert.Equal("255", byteInfo.Format(byte.MaxValue));
        Assert.Equal("-128", sbyteInfo.Format(unchecked((ulong)sbyte.MinValue)));
        Assert.Equal("127", sbyteInfo.Format((ulong)sbyte.MaxValue));
        Assert.Equal("-32768", shortInfo.Format(unchecked((ulong)short.MinValue)));
        Assert.Equal("65535", ushortInfo.Format(ushort.MaxValue));
        Assert.Equal("-2147483648", intInfo.Format(unchecked((ulong)int.MinValue)));
        Assert.Equal("4294967295", uintInfo.Format(uint.MaxValue));
        Assert.Equal("-9223372036854775808", longInfo.Format(unchecked((ulong)long.MinValue)));
        Assert.Equal("9223372036854775807", longInfo.Format((ulong)long.MaxValue));
        Assert.Equal("18446744073709551615", ulongInfo.Format(ulong.MaxValue));
    }

    [Fact]
    public void TryIncrement_BelowMaxValue_AdvancesBitsAndWrapsNegativeMinusOneToZero()
    {
        // Arrange
        var byteInfo = GetInfo(SpecialType.System_Byte);
        var sbyteInfo = GetInfo(SpecialType.System_SByte);
        var ulongInfo = GetInfo(SpecialType.System_UInt64);

        // Act
        var byteOk = byteInfo.TryIncrement(254UL, out var byteNext);
        var sbyteOk = sbyteInfo.TryIncrement(unchecked((ulong)-1L), out var sbyteNext);
        var ulongOk = ulongInfo.TryIncrement(ulong.MaxValue - 1UL, out var ulongNext);

        // Assert
        Assert.True(byteOk);
        Assert.Equal(255UL, byteNext);
        Assert.True(sbyteOk);
        Assert.Equal(0UL, sbyteNext);
        Assert.True(ulongOk);
        Assert.Equal(ulong.MaxValue, ulongNext);
    }

    [Theory]
    [InlineData(SpecialType.System_Byte, byte.MaxValue)]
    [InlineData(SpecialType.System_SByte, (ulong)sbyte.MaxValue)]
    [InlineData(SpecialType.System_Int16, (ulong)short.MaxValue)]
    [InlineData(SpecialType.System_UInt16, ushort.MaxValue)]
    [InlineData(SpecialType.System_Int32, (ulong)int.MaxValue)]
    [InlineData(SpecialType.System_UInt32, uint.MaxValue)]
    [InlineData(SpecialType.System_Int64, (ulong)long.MaxValue)]
    [InlineData(SpecialType.System_UInt64, ulong.MaxValue)]
    public void TryIncrement_AtMaxValue_ReturnsFalseAndZeroesNextBits(SpecialType specialType, ulong maxBits)
    {
        // Arrange
        var info = GetInfo(specialType);

        // Act
        var incremented = info.TryIncrement(maxBits, out var nextBits);

        // Assert
        Assert.False(incremented);
        Assert.Equal(0UL, nextBits);
    }
}
