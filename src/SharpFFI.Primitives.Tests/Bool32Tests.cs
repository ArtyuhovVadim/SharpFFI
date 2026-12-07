using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Tests;

public class Bool32Tests
{
    [Fact]
    public void Ctor_FromBool_SetsZeroOrOne()
    {
        // Arrange
        const bool falseInput = false;
        const bool trueInput = true;

        // Act
        var b32False = new Bool32(falseInput);
        var b32True = new Bool32(trueInput);

        // Assert
        Assert.Equal(0u, b32False.Value);
        Assert.Equal(1u, b32True.Value);
    }

    [Fact]
    public void Ctor_FromInteger_NormalizesNonZeroToOne()
    {
        // Arrange
        uint[] testUints = [0u, 1u, 42u, (uint)int.MaxValue, uint.MaxValue];

        // Act & Assert
        foreach (var u in testUints)
        {
            var bool32 = new Bool32(u);
            var expected = u == 0u ? 0u : 1u;
            Assert.Equal(expected, bool32.Value);
        }
    }

    [Fact]
    public void Ctor_CrossConversion_PreservesTruthiness()
    {
        // Arrange
        var b8False = new Bool8(false);
        var b8True = new Bool8(true);

        // Act
        var b32From8False = new Bool32(b8False);
        var b32From8True = new Bool32(b8True);

        // Assert
        Assert.Equal(0u, b32From8False.Value);
        Assert.Equal(1u, b32From8True.Value);
    }

    [Fact]
    public void UnnormalizedMemory_BehavesAsCanonicalTrue()
    {
        // Arrange
        var raw32 = 100u;
        ref var b32Unnormalized = ref Unsafe.As<uint, Bool32>(ref raw32);
        var b32Canonical = new Bool32(true);

        var raw32_2 = 2u;
        ref var b32Unnormalized2 = ref Unsafe.As<uint, Bool32>(ref raw32_2);

        // Act & Assert
        Assert.Equal(100u, b32Unnormalized.RawValue);
        Assert.Equal(1u, b32Unnormalized.Value);
        Assert.Equal(b32Canonical, b32Unnormalized);
        Assert.Equal(b32Canonical, b32Unnormalized2);
        Assert.Equal(1, b32Unnormalized.GetHashCode());
        Assert.Equal(0, b32Unnormalized.CompareTo(b32Canonical));
        Assert.Equal("True", b32Unnormalized.ToString());
    }

    [Fact]
    public unsafe void MemoryLayout_SizeOf_MatchesAbi()
    {
        // Arrange & Act
        var size = sizeof(Bool32);

        // Assert
        Assert.Equal(4, size);
    }

    [Fact]
    public void Equality_AllCombinations_ReturnsExpected()
    {
        // Arrange
        var b32F1 = new Bool32(false);
        var b32F2 = new Bool32(false);
        var b32T1 = new Bool32(true);
        var b32T2 = new Bool32(true);

        // Act & Assert
        Assert.Equal(b32F2, b32F1);
        Assert.True(b32F1.Equals((object)b32F2));

        Assert.NotEqual(b32T1, b32F1);
        Assert.False(b32F1.Equals((object)b32T1));

        Assert.NotEqual(b32F1, b32T1);
        Assert.False(b32T1.Equals((object)b32F1));

        Assert.Equal(b32T2, b32T1);
        Assert.True(b32T1.Equals((object)b32T2));

        Assert.False(b32T1.Equals(null));
        Assert.False(b32T1.Equals("wrong_type"));
    }

    [Fact]
    public void GetHashCode_ReturnsZeroOrOne()
    {
        // Arrange
        var b32False = new Bool32(false);
        var b32True = new Bool32(true);

        // Act
        var hashFalse = b32False.GetHashCode();
        var hashTrue = b32True.GetHashCode();

        // Assert
        Assert.Equal(0, hashFalse);
        Assert.Equal(1, hashTrue);
    }

    [Fact]
    public void Comparison_OperatorsAndCompareTo_FollowBooleanOrder()
    {
        // Arrange
        var b32F1 = new Bool32(false);
        var b32F2 = new Bool32(false);
        var b32T1 = new Bool32(true);
        var b32T2 = new Bool32(true);

        // Act & Assert
        Assert.True(b32F1 < b32T1);
        Assert.True(b32F1 <= b32T1);
        Assert.True(b32T1 > b32F1);
        Assert.True(b32T1 >= b32F1);

        Assert.True(b32F1 <= b32F2);
        Assert.True(b32F1 >= b32F2);
        Assert.Equal(0, b32F1.CompareTo(b32F2));

        Assert.True(b32T1 <= b32T2);
        Assert.True(b32T1 >= b32T2);
        Assert.Equal(0, b32T1.CompareTo(b32T2));

        Assert.True(b32F1.CompareTo(b32T1) < 0);
        Assert.True(b32T1.CompareTo(b32F1) > 0);
    }

    [Fact]
    public void CompareTo_Object_HandlesNullAndInvalidType()
    {
        // Arrange
        var b32 = new Bool32(true);

        // Act
        var nullCompare = b32.CompareTo((object?)null);

        // Assert
        Assert.Equal(1, nullCompare);
        Assert.Throws<ArgumentException>(() => b32.CompareTo(12345));
    }

    [Fact]
    public void ImplicitConversions_BoolAndCrossType_Roundtrip()
    {
        // Arrange
        var managedTrue = true;
        var managedFalse = false;

        // Act
        Bool32 b32FromTrue = managedTrue;
        bool boolFromB32True = b32FromTrue;

        Bool32 b32FromFalse = managedFalse;
        bool boolFromB32False = b32FromFalse;

        Bool8 b8 = b32FromTrue;
        Bool32 b32FromB8 = b8;

        // Assert
        Assert.Equal(1u, b32FromTrue.Value);
        Assert.True(boolFromB32True);

        Assert.Equal(0u, b32FromFalse.Value);
        Assert.False(boolFromB32False);

        Assert.Equal((byte)1, b8.Value);
        Assert.Equal(1u, b32FromB8.Value);
    }

    [Fact]
    public void LogicalOperators_NotTrueFalse_WorkInShortCircuit()
    {
        // Arrange
        var b32True = new Bool32(true);
        var b32False = new Bool32(false);

        // Act & Assert - Unary !
        Assert.False(!b32True);
        Assert.True(!b32False);

        // Act & Assert - If branches
        var ifTrueExecuted = false;
        if (b32True)
            ifTrueExecuted = true;
        Assert.True(ifTrueExecuted);

        var ifFalseExecuted = false;
        if (b32False)
            ifFalseExecuted = true;
        Assert.False(ifFalseExecuted);

        // Act & Assert - Short-circuiting
        var sideEffectCalled = false;

        if (b32False && SideEffect())
        {
        }
        Assert.False(sideEffectCalled);

        if (b32True || SideEffect())
        {
        }
        Assert.False(sideEffectCalled);

        return;

        bool SideEffect()
        {
            sideEffectCalled = true;
            return true;
        }
    }

    [Fact]
    public void EqualityOperators_DirectInvocation_ReturnsExpected()
    {
        // Arrange
        var b32False1 = new Bool32(false);
        var b32False2 = new Bool32(false);
        var b32True1 = new Bool32(true);
        var b32True2 = new Bool32(true);

        // Act
        var eqSameFalse = b32False1 == b32False2;
        var eqSameTrue = b32True1 == b32True2;
        var eqDiff = b32False1 == b32True1;
        var neqDiff = b32False1 != b32True1;
        var neqSame = b32False1 != b32False2;

        // Assert
        Assert.True(eqSameFalse);
        Assert.True(eqSameTrue);
        Assert.False(eqDiff);
        Assert.True(neqDiff);
        Assert.False(neqSame);
    }

    [Fact]
    public void RelationalOperators_DirectInvocation_ReturnsExpected()
    {
        // Arrange
        var b32False = new Bool32(false);
        var b32True = new Bool32(true);

        // Act
        var lt = b32False < b32True;
        var lteSame = b32False <= b32False;
        var lteDiff = b32False <= b32True;
        var gt = b32True > b32False;
        var gteSame = b32True >= b32True;
        var gteDiff = b32True >= b32False;

        var notLt = b32True < b32False;
        var notGt = b32False > b32True;

        // Assert
        Assert.True(lt);
        Assert.True(lteSame);
        Assert.True(lteDiff);
        Assert.True(gt);
        Assert.True(gteSame);
        Assert.True(gteDiff);
        Assert.False(notLt);
        Assert.False(notGt);
    }

    [Fact]
    public void UserDefinedTrueFalseOperators_ViaReflection_ReturnExpected()
    {
        // Arrange
        var b32False = new Bool32(false);
        var b32True = new Bool32(true);
        var opTrue = typeof(Bool32).GetMethod("op_True", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)!;
        var opFalse = typeof(Bool32).GetMethod("op_False", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)!;

        // Act
        var trueOnTrue = (bool)opTrue.Invoke(null, [b32True])!;
        var trueOnFalse = (bool)opTrue.Invoke(null, [b32False])!;
        var falseOnFalse = (bool)opFalse.Invoke(null, [b32False])!;
        var falseOnTrue = (bool)opFalse.Invoke(null, [b32True])!;

        // Assert
        Assert.True(trueOnTrue);
        Assert.False(trueOnFalse);
        Assert.True(falseOnFalse);
        Assert.False(falseOnTrue);
    }

    [Fact]
    public void Utf8Parse_And_TryParse_HandleFastAndSlowPaths_AndResetOutOnFailure()
    {
        // Fast-path exact 4-byte True and 5-byte False (mixed casing)
        Assert.True(Bool32.TryParse("True"u8, out var r));
        Assert.Equal(1u, r.Value);
        Assert.True(Bool32.TryParse("TRUE"u8, out r));
        Assert.Equal(1u, r.Value);
        Assert.True(Bool32.TryParse("tRuE"u8, out r));
        Assert.Equal(1u, r.Value);

        r = Bool32.True;
        Assert.True(Bool32.TryParse("False"u8, out r));
        Assert.Equal(0u, r.Value);
        Assert.True(Bool32.TryParse("false"u8, out r));
        Assert.Equal(0u, r.Value);
        Assert.True(Bool32.TryParse("fAlSe"u8, out r));
        Assert.Equal(0u, r.Value);

        // 5-byte padded "True" (length == 5 && !IsFalseExact -> falls through to TryParseUtf8Slow)
        Assert.True(Bool32.TryParse(" True"u8, out r));
        Assert.Equal(1u, r.Value);
        Assert.True(Bool32.TryParse("True\0"u8, out r));
        Assert.Equal(1u, r.Value);
        Assert.True(Bool32.TryParse("\nTrue"u8, out r));
        Assert.Equal(1u, r.Value);

        // Slow-path ASCII + Unicode whitespace + NUL trimming
        Assert.True(Bool32.TryParse(" \t\r\n\0 tRuE \0\r\n "u8, out r));
        Assert.Equal(1u, r.Value);
        Assert.True(Bool32.TryParse("\u00A0\u2003fAlSe\u3000\0"u8, out r));
        Assert.Equal(0u, r.Value);
        Assert.True(ParseViaGeneric<Bool32>("  False\0"u8, out r));
        Assert.Equal(0u, r.Value);

        // Invalid inputs must return false AND reset `out result` to default (0u)
        AssertInvalid(default);
        AssertInvalid("F"u8);
        AssertInvalid("Tru"u8);
        AssertInvalid("    "u8);
        AssertInvalid("\0\0\0\0"u8);
        AssertInvalid("Tr\0e"u8);
        AssertInvalid("Falsx"u8);
        AssertInvalid("Truex"u8);
        AssertInvalid("True\0False"u8);
        AssertInvalid("\u200BTrue"u8);
        AssertInvalid([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e']);

        Assert.Equal(1u, Bool32.Parse("  true\0"u8).Value);
        Assert.Throws<FormatException>(() => _ = Bool32.Parse("Fals"u8));
        Assert.Throws<FormatException>(() => _ = Bool32.Parse([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e']));

        static void AssertInvalid(ReadOnlySpan<byte> utf8)
        {
            var result = Bool32.True;
            Assert.False(Bool32.TryParse(utf8, out result));
            Assert.Equal(0u, result.Value);
        }

        static bool ParseViaGeneric<T>(ReadOnlySpan<byte> utf8, out T value) where T : struct, IUtf8SpanParsable<T>
            => T.TryParse(utf8, null, out value);
    }
}
