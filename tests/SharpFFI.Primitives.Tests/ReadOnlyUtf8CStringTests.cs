using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class ReadOnlyUtf8CStringTests
{
    [Fact]
    public void NullState_PropertiesAndConversions()
    {
        // Arrange
        ReadOnlyUtf8CString[] nullRoUtf8S = [
            default,
            ReadOnlyUtf8CString.Null,
            ReadOnlyUtf8CString.FromPointer((byte*)null),
            ReadOnlyUtf8CString.FromPointer(ReadOnlyPtr<byte>.Null)
        ];

        // Act & Assert
        foreach (var cstr in nullRoUtf8S)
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
        byte zero = 0;

        // Act
        var roCstr = ReadOnlyUtf8CString.FromPointer(&zero);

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
        byte zero = 0;
        var nullRo = ReadOnlyUtf8CString.Null;
        var emptyRo = ReadOnlyUtf8CString.FromPointer(&zero);

        // Act & Assert
        Assert.NotEqual(emptyRo, nullRo);
        Assert.True(nullRo.AsReadOnlyView().Equals(emptyRo.AsReadOnlyView()));
    }

    [Fact]
    public void Equality_DifferentBuffersSameNullTerminatedPrefix_ReturnsTrue()
    {
        // Arrange
        var bufA = "ab\0X"u8.ToArray();
        var bufB = "ab\0Y"u8.ToArray();

        // Act & Assert
        fixed (byte* pA = bufA, pB = bufB)
        {
            var roA = ReadOnlyUtf8CString.FromPointer(pA);
            var roB = ReadOnlyUtf8CString.FromPointer(pB);

            Assert.Equal(roB, roA);
            Assert.Equal(roB.GetHashCode(), roA.GetHashCode());
            Assert.Equal("ab", roA.ToString());
            Assert.Equal("ab", roB.ToString());
        }
    }

    [Fact]
    public void Indexer_ReturnsByteAtOffset()
    {
        // Arrange
        var buf = "abc\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p = buf)
        {
            var ro = ReadOnlyUtf8CString.FromPointer(p);
            Assert.Equal((byte)'a', ro[0]);
            Assert.Equal((byte)'b', ro[1]);
            Assert.Equal((byte)'c', ro[2]);
            Assert.Equal((byte)0, ro[3]);
        }
    }

    [Fact]
    public void Equals_AndOperators_CoverAllBranches()
    {
        // Arrange
        var buf1 = "hello\0"u8.ToArray();
        var buf2 = "hello\0"u8.ToArray();
        var bufDiff = "world\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p1 = buf1, p2 = buf2, pDiff = bufDiff)
        {
            var ro1 = ReadOnlyUtf8CString.FromPointer(p1);
            var ro2 = ReadOnlyUtf8CString.FromPointer(p2);
            var roDiff = ReadOnlyUtf8CString.FromPointer(pDiff);
            var roNull = ReadOnlyUtf8CString.Null;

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
    public void FirstByteFastPath_EmptySingleByteHighByteAndTailOrdering_WorkCorrectly()
    {
        byte[] empty1 = [0];
        byte[] empty2 = [0];
        byte[] singleA1 = [(byte)'a', 0];
        byte[] singleA2 = [(byte)'a', 0];
        byte[] prefixAb = [(byte)'a', (byte)'b', 0];
        byte[] prefixAc = [(byte)'a', (byte)'c', 0];
        byte[] highByte = [0xFF, 0];

        fixed (byte* pEmpty1 = empty1, pEmpty2 = empty2, pA1 = singleA1, pA2 = singleA2, pAb = prefixAb, pAc = prefixAc, pHigh = highByte)
        {
            var e1 = ReadOnlyUtf8CString.FromPointer(pEmpty1);
            var e2 = ReadOnlyUtf8CString.FromPointer(pEmpty2);
            var a1 = ReadOnlyUtf8CString.FromPointer(pA1);
            var a2 = ReadOnlyUtf8CString.FromPointer(pA2);
            var ab = ReadOnlyUtf8CString.FromPointer(pAb);
            var ac = ReadOnlyUtf8CString.FromPointer(pAc);
            var hi = ReadOnlyUtf8CString.FromPointer(pHigh);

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
    public void LongAlignedAndUnalignedStrings_EqualsAndCompareTo_PreserveExactSemantics(int length, int offset)
    {
        var rawA = (byte*)NativeMemory.AlignedAlloc((nuint)(length + offset + 8), 64);
        var rawB = (byte*)NativeMemory.AlignedAlloc((nuint)(length + offset + 8), 64);
        try
        {
            var pA = rawA + offset;
            var pB = rawB + offset;

            for (var i = 0; i < length; i++)
            {
                var b = (byte)('a' + (i % 26));
                pA[i] = b;
                pB[i] = b;
            }
            pA[length] = 0;
            pB[length] = 0;

            var sA = ReadOnlyUtf8CString.FromPointer(pA);
            var sB = ReadOnlyUtf8CString.FromPointer(pB);

            // 1. Equal long buffers at distinct pointers
            Assert.True(sA.Equals(sB));
            Assert.Equal(0, sA.CompareTo(sB));

            // 2. Last-byte mismatch
            var savedLast = pB[length - 1];
            pB[length - 1] = (byte)'~';
            Assert.False(sA.Equals(sB));
            Assert.True(sA.CompareTo(sB) < 0);
            Assert.True(sB.CompareTo(sA) > 0);
            pB[length - 1] = savedLast;

            // 3. Prefix length mismatch (length - 1 vs length)
            pA[length - 1] = 0;
            Assert.False(sA.Equals(sB));
            Assert.True(sA.CompareTo(sB) < 0);
            Assert.True(sB.CompareTo(sA) > 0);
            pA[length - 1] = savedLast;

            // 4. First-byte mismatch
            pB[0] = (byte)'~';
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
