using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public unsafe class ReadOnlyUtf16CStringTests
{
    [Fact]
    public void NullState_PropertiesAndConversions()
    {
        // Arrange
        ReadOnlyUtf16CString[] nullRoUtf16s = [
            default,
            ReadOnlyUtf16CString.Null,
            ReadOnlyUtf16CString.FromPointer((char*)null),
            ReadOnlyUtf16CString.FromPointer(ReadOnlyPtr<char>.Null)
        ];

        // Act & Assert
        foreach (var cstr in nullRoUtf16s)
        {
            Assert.True(cstr.IsNull);
            Assert.True(cstr.IsEmpty);
            Assert.Equal(0, (nint)cstr.Pointer);
            Assert.Empty(cstr.ToString());
            Assert.Equal(0, cstr.GetHashCode());
            Assert.True(cstr.AsReadOnlyView().IsEmpty);
        }
    }

    [Fact]
    public void EmptyNonNullState_DistinguishesIsNullAndIsEmpty()
    {
        // Arrange
        var zero = '\0';

        // Act
        var roCstr = ReadOnlyUtf16CString.FromPointer(&zero);

        // Assert
        Assert.False(roCstr.IsNull);
        Assert.True(roCstr.IsEmpty);
        Assert.Equal(0, roCstr.AsReadOnlyView().Length);
        Assert.Empty(roCstr.ToString());
    }

    [Fact]
    public void Equality_NullVsEmptyNonNull_ReturnsFalse()
    {
        // Arrange
        var zero = '\0';
        var nullRo = ReadOnlyUtf16CString.Null;
        var emptyRo = ReadOnlyUtf16CString.FromPointer(&zero);

        // Act & Assert
        Assert.NotEqual(emptyRo, nullRo);
        Assert.True(nullRo.AsReadOnlyView().Equals(emptyRo.AsReadOnlyView()));
    }

    [Fact]
    public void Equality_DifferentBuffersSameNullTerminatedPrefix_ReturnsTrue()
    {
        // Arrange
        char[] bufA = ['a', 'b', '\0', 'X'];
        char[] bufB = ['a', 'b', '\0', 'Y'];

        // Act & Assert
        fixed (char* pA = bufA, pB = bufB)
        {
            var roA = ReadOnlyUtf16CString.FromPointer(pA);
            var roB = ReadOnlyUtf16CString.FromPointer(pB);

            Assert.Equal(roB, roA);
            Assert.Equal(roB.GetHashCode(), roA.GetHashCode());
            Assert.Equal("ab", roA.ToString());
            Assert.Equal("ab", roB.ToString());
        }
    }

    [Fact]
    public void Indexer_ReturnsCharAtOffset()
    {
        // Arrange
        char[] buf = ['a', 'b', 'c', '\0'];

        // Act & Assert
        fixed (char* p = buf)
        {
            var ro = ReadOnlyUtf16CString.FromPointer(p);
            Assert.Equal('a', ro[0]);
            Assert.Equal('b', ro[1]);
            Assert.Equal('c', ro[2]);
            Assert.Equal('\0', ro[3]);
        }
    }

    [Fact]
    public void Equals_AndOperators_CoverAllBranches()
    {
        // Arrange
        char[] buf1 = ['h', 'e', 'l', 'l', 'o', '\0'];
        char[] buf2 = ['h', 'e', 'l', 'l', 'o', '\0'];
        char[] bufDiff = ['w', 'o', 'r', 'l', 'd', '\0'];

        // Act & Assert
        fixed (char* p1 = buf1, p2 = buf2, pDiff = bufDiff)
        {
            var ro1 = ReadOnlyUtf16CString.FromPointer(p1);
            var ro2 = ReadOnlyUtf16CString.FromPointer(p2);
            var roDiff = ReadOnlyUtf16CString.FromPointer(pDiff);
            var roNull = ReadOnlyUtf16CString.Null;

            // Act & Assert - Same pointer
            Assert.True(ro1.Equals(ro1));
            Assert.True(ro1 == ro1);
            Assert.False(ro1 != ro1);

            // Act & Assert - Both null
            Assert.True(roNull.Equals(roNull));
            Assert.True(roNull == roNull);
            Assert.False(roNull != roNull);

            // Act & Assert - One null, one non-null
            Assert.False(roNull.Equals(ro1));
            Assert.False(ro1.Equals(roNull));
            Assert.False(roNull == ro1);
            Assert.False(ro1 == roNull);
            Assert.True(roNull != ro1);
            Assert.True(ro1 != roNull);

            // Act & Assert - Different pointers same content
            Assert.True(ro1.Equals(ro2));
            Assert.True(ro1 == ro2);
            Assert.False(ro1 != ro2);

            // Act & Assert - Different content
            Assert.False(ro1.Equals(roDiff));
            Assert.False(ro1 == roDiff);
            Assert.True(ro1 != roDiff);

            // Act & Assert - Object overload
            Assert.True(ro1.Equals((object)ro2));
            Assert.False(ro1.Equals((object)roDiff));
            Assert.False(ro1.Equals((object?)null));
            Assert.False(ro1.Equals(new object()));
        }
    }

    [Fact]
    public void FirstCharFastPath_EmptySingleCharHighCharAndTailOrdering_WorkCorrectly()
    {
        char[] empty1 = ['\0'];
        char[] empty2 = ['\0'];
        char[] singleA1 = ['a', '\0'];
        char[] singleA2 = ['a', '\0'];
        char[] prefixAb = ['a', 'b', '\0'];
        char[] prefixAc = ['a', 'c', '\0'];
        char[] highChar = ['\uFFFF', '\0'];

        fixed (char* pEmpty1 = empty1, pEmpty2 = empty2, pA1 = singleA1, pA2 = singleA2, pAb = prefixAb, pAc = prefixAc, pHigh = highChar)
        {
            var e1 = ReadOnlyUtf16CString.FromPointer(pEmpty1);
            var e2 = ReadOnlyUtf16CString.FromPointer(pEmpty2);
            var a1 = ReadOnlyUtf16CString.FromPointer(pA1);
            var a2 = ReadOnlyUtf16CString.FromPointer(pA2);
            var ab = ReadOnlyUtf16CString.FromPointer(pAb);
            var ac = ReadOnlyUtf16CString.FromPointer(pAc);
            var hi = ReadOnlyUtf16CString.FromPointer(pHigh);

            Assert.True(e1.Equals(e2));
            Assert.Equal(0, e1.CompareTo(e2));

            Assert.False(e1.Equals(a1));
            Assert.True(e1.CompareTo(a1) < 0);
            Assert.True(a1.CompareTo(e1) > 0);

            Assert.True(a1.Equals(a2));
            Assert.Equal(0, a1.CompareTo(a2));

            Assert.False(a1.Equals(ab));
            Assert.True(a1.CompareTo(ab) < 0);
            Assert.True(ab.CompareTo(ac) < 0);

            Assert.False(hi.Equals(a1));
            Assert.True(hi.CompareTo(a1) > 0);
        }
    }

    [Theory]
    [InlineData(64, 0)]
    [InlineData(256, 0)]
    [InlineData(1024, 0)]
    [InlineData(1024, 1)]
    public void LongAlignedAndUnalignedStrings_EqualsAndCompareTo_PreserveExactSemantics(int length, int charOffset)
    {
        var rawA = (char*)NativeMemory.AlignedAlloc((nuint)((length + charOffset + 4) * sizeof(char)), 64);
        var rawB = (char*)NativeMemory.AlignedAlloc((nuint)((length + charOffset + 4) * sizeof(char)), 64);
        try
        {
            var pA = rawA + charOffset;
            var pB = rawB + charOffset;

            for (var i = 0; i < length; i++)
            {
                var c = (char)('a' + (i % 26));
                pA[i] = c;
                pB[i] = c;
            }
            pA[length] = '\0';
            pB[length] = '\0';

            var sA = ReadOnlyUtf16CString.FromPointer(pA);
            var sB = ReadOnlyUtf16CString.FromPointer(pB);

            // 1. Equal long buffers at distinct pointers
            Assert.True(sA.Equals(sB));
            Assert.Equal(0, sA.CompareTo(sB));

            // 2. Last-char mismatch
            var savedLast = pB[length - 1];
            pB[length - 1] = '~';
            Assert.False(sA.Equals(sB));
            Assert.True(sA.CompareTo(sB) < 0);
            Assert.True(sB.CompareTo(sA) > 0);
            pB[length - 1] = savedLast;

            // 3. Prefix length mismatch
            pA[length - 1] = '\0';
            Assert.False(sA.Equals(sB));
            Assert.True(sA.CompareTo(sB) < 0);
            Assert.True(sB.CompareTo(sA) > 0);
            pA[length - 1] = savedLast;

            // 4. First-char mismatch
            pB[0] = '~';
            Assert.False(sA.Equals(sB));
            Assert.True(sA.CompareTo(sB) < 0);
            Assert.True(sB.CompareTo(sA) > 0);
        }
        finally
        {
            NativeMemory.AlignedFree(rawA);
            NativeMemory.AlignedFree(rawB);
        }
    }
}
