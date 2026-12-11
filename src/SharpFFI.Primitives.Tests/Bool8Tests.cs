using System.Numerics;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Tests;

public class Bool8Tests
{
    [Fact]
    public void Ctor_FromBool_SetsZeroOrOne()
    {
        // Arrange
        var falseInput = false;
        var trueInput = true;

        // Act
        var b8False = new Bool8(falseInput);
        var b8True = new Bool8(trueInput);

        // Assert
        Assert.False(b8False.Value);
        Assert.Equal((byte)0, (byte)b8False);
        Assert.True(b8True.Value);
        Assert.Equal((byte)1, (byte)b8True);
    }

    [Fact]
    public void Ctor_FromInteger_NormalizesNonZeroToOne()
    {
        // Arrange
        byte[] testBytes = [0, 1, 2, 127, 255];

        // Act & Assert
        foreach (var b in testBytes)
        {
            var bool8 = new Bool8(b);
            var expected = b != 0;
            Assert.Equal(expected, bool8.Value);
            Assert.Equal(expected ? (byte)1 : (byte)0, bool8.RawValue);
        }
    }

    [Fact]
    public void Ctor_CrossConversion_PreservesTruthiness()
    {
        // Arrange
        var b32False = new Bool32(false);
        var b32True = new Bool32(true);

        // Act
        var b8False = new Bool8(b32False);
        var b8True = new Bool8(b32True);

        // Assert
        Assert.False(b8False.Value);
        Assert.True(b8True.Value);
    }

    [Fact]
    public void UnnormalizedMemory_BehavesAsCanonicalTrue()
    {
        // Arrange
        var b8Unnormalized = Bool8.FromRaw((byte)100);
        var b8Canonical = new Bool8(true);
        var b8Unnormalized2 = Bool8.FromRaw((sbyte)-2);

        // Act & Assert
        Assert.Equal((byte)100, b8Unnormalized.RawValue);
        Assert.Equal((byte)254, b8Unnormalized2.RawValue);
        Assert.True(b8Unnormalized.Value);
        Assert.Equal((byte)1, (byte)b8Unnormalized);
        Assert.Equal(b8Canonical, b8Unnormalized);
        Assert.Equal(b8Canonical, b8Unnormalized2);
        Assert.Equal(1, b8Unnormalized.GetHashCode());
        Assert.Equal(0, b8Unnormalized.CompareTo(b8Canonical));
        Assert.Equal("True", b8Unnormalized.ToString());
    }

    [Fact]
    public unsafe void MemoryLayout_SizeOf_MatchesAbi()
    {
        // Arrange & Act
        var size = sizeof(Bool8);

        // Assert
        Assert.Equal(1, size);
    }

    [Fact]
    public void Equality_AllCombinations_ReturnsExpected()
    {
        // Arrange
        var b8F1 = new Bool8(false);
        var b8F2 = new Bool8(false);
        var b8T1 = new Bool8(true);
        var b8T2 = new Bool8(true);

        // Act & Assert
        Assert.Equal(b8F2, b8F1);
        Assert.True(b8F1.Equals((object)b8F2));

        Assert.NotEqual(b8T1, b8F1);
        Assert.False(b8F1.Equals((object)b8T1));

        Assert.NotEqual(b8F1, b8T1);
        Assert.False(b8T1.Equals((object)b8F1));

        Assert.Equal(b8T2, b8T1);
        Assert.True(b8T1.Equals((object)b8T2));

        Assert.False(b8T1.Equals(null));
        Assert.False(b8T1.Equals("wrong_type"));
    }

    [Fact]
    public void GetHashCode_ReturnsZeroOrOne()
    {
        // Arrange
        var b8False = new Bool8(false);
        var b8True = new Bool8(true);

        // Act
        var hashFalse = b8False.GetHashCode();
        var hashTrue = b8True.GetHashCode();

        // Assert
        Assert.Equal(0, hashFalse);
        Assert.Equal(1, hashTrue);
    }

    [Fact]
    public void Comparison_OperatorsAndCompareTo_FollowBooleanOrder()
    {
        // Arrange
        var b8F1 = new Bool8(false);
        var b8F2 = new Bool8(false);
        var b8T1 = new Bool8(true);
        var b8T2 = new Bool8(true);

        // Act & Assert
        Assert.True(b8F1 < b8T1);
        Assert.True(b8F1 <= b8T1);
        Assert.True(b8T1 > b8F1);
        Assert.True(b8T1 >= b8F1);

        Assert.True(b8F1 <= b8F2);
        Assert.True(b8F1 >= b8F2);
        Assert.Equal(0, b8F1.CompareTo(b8F2));

        Assert.True(b8T1 <= b8T2);
        Assert.True(b8T1 >= b8T2);
        Assert.Equal(0, b8T1.CompareTo(b8T2));

        Assert.True(b8F1.CompareTo(b8T1) < 0);
        Assert.True(b8T1.CompareTo(b8F1) > 0);
    }

    [Fact]
    public void CompareTo_Object_HandlesNullAndInvalidType()
    {
        // Arrange
        var b8 = new Bool8(true);

        // Act
        var nullCompare = b8.CompareTo((object?)null);

        // Assert
        Assert.Equal(1, nullCompare);
        Assert.Throws<ArgumentException>(() => b8.CompareTo("wrong_type"));
    }

    [Fact]
    public void ImplicitConversions_BoolAndCrossType_Roundtrip()
    {
        // Arrange
        var managedTrue = true;
        var managedFalse = false;

        // Act
        Bool8 b8FromTrue = managedTrue;
        bool boolFromB8True = b8FromTrue;

        Bool8 b8FromFalse = managedFalse;
        bool boolFromB8False = b8FromFalse;

        Bool32 b32FromB8 = b8FromTrue;
        Bool8 b8FromB32 = b32FromB8;

        // Assert
        Assert.True(b8FromTrue.Value);
        Assert.True(boolFromB8True);

        Assert.False(b8FromFalse.Value);
        Assert.False(boolFromB8False);

        Assert.True(b32FromB8.Value);
        Assert.True(b8FromB32.Value);
    }

    [Fact]
    public void LogicalOperators_NotTrueFalse_WorkInShortCircuit()
    {
        // Arrange
        var b8True = new Bool8(true);
        var b8False = new Bool8(false);

        // Act & Assert - Unary !
        Assert.False(!b8True);
        Assert.True(!b8False);

        // Act & Assert - If branches
        var ifTrueExecuted = false;
        if (b8True)
            ifTrueExecuted = true;
        Assert.True(ifTrueExecuted);

        var ifFalseExecuted = false;
        if (b8False)
            ifFalseExecuted = true;
        Assert.False(ifFalseExecuted);

        // Act & Assert - Short-circuiting
        var sideEffectCalled = false;
        bool SideEffect()
        {
            sideEffectCalled = true;
            return true;
        }

        if (b8False && SideEffect())
        {
        }
        Assert.False(sideEffectCalled);

        if (b8True || SideEffect())
        {
        }
        Assert.False(sideEffectCalled);
    }

    [Fact]
    public void EqualityOperators_DirectInvocation_ReturnsExpected()
    {
        // Arrange
        var b8False1 = new Bool8(false);
        var b8False2 = new Bool8(false);
        var b8True1 = new Bool8(true);
        var b8True2 = new Bool8(true);

        // Act
        var eqSameFalse = b8False1 == b8False2;
        var eqSameTrue = b8True1 == b8True2;
        var eqDiff = b8False1 == b8True1;
        var neqDiff = b8False1 != b8True1;
        var neqSame = b8False1 != b8False2;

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
        var b8False = new Bool8(false);
        var b8True = new Bool8(true);

        // Act
        var lt = b8False < b8True;
        var lteSame = b8False <= b8False;
        var lteDiff = b8False <= b8True;
        var gt = b8True > b8False;
        var gteSame = b8True >= b8True;
        var gteDiff = b8True >= b8False;

        var notLt = b8True < b8False;
        var notGt = b8False > b8True;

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
        var b8False = new Bool8(false);
        var b8True = new Bool8(true);
        var opTrue = typeof(Bool8).GetMethod("op_True", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)!;
        var opFalse = typeof(Bool8).GetMethod("op_False", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)!;

        // Act
        var trueOnTrue = (bool)opTrue.Invoke(null, [b8True])!;
        var trueOnFalse = (bool)opTrue.Invoke(null, [b8False])!;
        var falseOnFalse = (bool)opFalse.Invoke(null, [b8False])!;
        var falseOnTrue = (bool)opFalse.Invoke(null, [b8True])!;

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
        Assert.True(Bool8.TryParse("True"u8, out var r));
        Assert.True(r.Value);
        Assert.True(Bool8.TryParse("true"u8, out r));
        Assert.True(r.Value);
        Assert.True(Bool8.TryParse("tRuE"u8, out r));
        Assert.True(r.Value);

        r = Bool8.True;
        Assert.True(Bool8.TryParse("False"u8, out r));
        Assert.False(r.Value);
        Assert.True(Bool8.TryParse("FALSE"u8, out r));
        Assert.False(r.Value);
        Assert.True(Bool8.TryParse("fAlSe"u8, out r));
        Assert.False(r.Value);

        // 5-byte padded "True" (length == 5 && !IsFalseExact -> falls through to TryParseUtf8Slow)
        Assert.True(Bool8.TryParse(" True"u8, out r));
        Assert.True(r.Value);
        Assert.True(Bool8.TryParse("True\0"u8, out r));
        Assert.True(r.Value);
        Assert.True(Bool8.TryParse("\tTrue"u8, out r));
        Assert.True(r.Value);

        // Slow-path ASCII + Unicode whitespace + NUL trimming
        Assert.True(Bool8.TryParse(" \t\r\n\0 tRuE \0\r\n "u8, out r));
        Assert.True(r.Value);
        Assert.True(Bool8.TryParse("\u00A0\u2003fAlSe\u3000\0"u8, out r));
        Assert.False(r.Value);
        Assert.True(ParseViaGeneric<Bool8>("  True\0"u8, out r));
        Assert.True(r.Value);

        // Invalid inputs must return false AND reset `out result` to default (false)
        AssertInvalid(default);
        AssertInvalid("T"u8);
        AssertInvalid("Tru"u8);
        AssertInvalid("    "u8);
        AssertInvalid("\0\0\0\0"u8);
        AssertInvalid("Tr\0e"u8);
        AssertInvalid("Falsx"u8);
        AssertInvalid("Truex"u8);
        AssertInvalid("True\0False"u8);
        AssertInvalid("\u200BTrue"u8);
        AssertInvalid([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e']);

        Assert.False(Bool8.Parse("  false\0"u8).Value);
        Assert.Throws<FormatException>(() => _ = Bool8.Parse("Trux"u8));
        Assert.Throws<FormatException>(() => _ = Bool8.Parse([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e']));

        static void AssertInvalid(ReadOnlySpan<byte> utf8)
        {
            var result = Bool8.True;
            Assert.False(Bool8.TryParse(utf8, out result));
            Assert.False(result.Value);
        }

        static bool ParseViaGeneric<T>(ReadOnlySpan<byte> utf8, out T value) where T : struct, IUtf8SpanParsable<T>
            => T.TryParse(utf8, null, out value);
    }

    [Fact]
    public void CrossTypeEqualityAndExplicitIntegerCasts_ResolveWithoutAmbiguity()
    {
        checked
        {
            var dirtyTrue8 = Bool8.FromRaw((sbyte)-42);
            var false8 = Bool8.FromRaw((byte)0);
            var dirtyTrue32 = Bool32.FromRaw(-1);
            var false32 = Bool32.False;

            Assert.True(dirtyTrue8 == true);
            Assert.True(true == dirtyTrue8);
            Assert.False(dirtyTrue8 != true);
            Assert.False(true != dirtyTrue8);
            Assert.True(false8 == false);
            Assert.True(false == false8);
            Assert.True(dirtyTrue8 != false);
            Assert.True(false != dirtyTrue8);

            Assert.True(dirtyTrue8 == dirtyTrue32);
            Assert.True(dirtyTrue32 == dirtyTrue8);
            Assert.False(dirtyTrue8 != dirtyTrue32);
            Assert.True(dirtyTrue8 != false32);
            Assert.True(false32 != dirtyTrue8);
            Assert.True(dirtyTrue8.Equals(true));
            Assert.True(dirtyTrue8.Equals(dirtyTrue32));
            Assert.True(AreEqualGeneric(dirtyTrue8, true));
            Assert.True(AreEqualGeneric(dirtyTrue8, dirtyTrue32));

            byte rawByte = 200;
            sbyte rawSByte = -5;
            var castFromByte = (Bool8)rawByte;
            var castFromSByte = (Bool8)rawSByte;
            var castZero = (Bool8)(byte)0;
            Assert.Equal((byte)1, castFromByte.RawValue);
            Assert.Equal((byte)1, castFromSByte.RawValue);
            Assert.Equal((byte)1, (byte)dirtyTrue8);
            Assert.Equal((sbyte)1, (sbyte)dirtyTrue8);
            Assert.True(castFromSByte.Value);
            Assert.False(castZero.Value);
            Assert.Equal((byte)0, (byte)castZero);
            Assert.Equal((sbyte)0, (sbyte)castZero);
        }

        static bool AreEqualGeneric<TLeft, TRight>(TLeft left, TRight right)
            where TLeft : IEqualityOperators<TLeft, TRight, bool> => left == right && !(left != right);
    }
}
