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
            ReadOnlyUtf8CString.FromPointer((nint)0)
        ];

        // Act & Assert
        foreach (var cstr in nullRoUtf8S)
        {
            cstr.IsNull.ShouldBeTrue();
            cstr.IsEmpty.ShouldBeTrue();
            ((nint)cstr.Pointer).ShouldBe(0);
            cstr.ToString().ShouldBeEmpty();
            cstr.GetHashCode().ShouldBe(0);
            cstr.AsReadOnlyView().IsEmpty.ShouldBeTrue();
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
        roCstr.IsNull.ShouldBeFalse();
        roCstr.IsEmpty.ShouldBeTrue();
        roCstr.AsReadOnlyView().Length.ShouldBe(0);
        roCstr.ToString().ShouldBeEmpty();
    }

    [Fact]
    public void Equality_NullVsEmptyNonNull_ReturnsFalse()
    {
        // Arrange
        byte zero = 0;
        var nullRo = ReadOnlyUtf8CString.Null;
        var emptyRo = ReadOnlyUtf8CString.FromPointer(&zero);

        // Act & Assert
        nullRo.ShouldNotBe(emptyRo);
        nullRo.AsReadOnlyView().Equals(emptyRo.AsReadOnlyView()).ShouldBeTrue();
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

            roA.ShouldBe(roB);
            roA.GetHashCode().ShouldBe(roB.GetHashCode());
            roA.ToString().ShouldBe("ab");
            roB.ToString().ShouldBe("ab");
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
            ro[0].ShouldBe((byte)'a');
            ro[1].ShouldBe((byte)'b');
            ro[2].ShouldBe((byte)'c');
            ro[3].ShouldBe((byte)0);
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
            ro1.Equals(ro1).ShouldBeTrue();
            (ro1 == ro1).ShouldBeTrue();
            (ro1 != ro1).ShouldBeFalse();

            // Act & Assert - Both null
            roNull.Equals(roNull).ShouldBeTrue();
            (roNull == roNull).ShouldBeTrue();
            (roNull != roNull).ShouldBeFalse();

            // Act & Assert - One null, one non-null
            roNull.Equals(ro1).ShouldBeFalse();
            ro1.Equals(roNull).ShouldBeFalse();
            (roNull == ro1).ShouldBeFalse();
            (ro1 == roNull).ShouldBeFalse();
            (roNull != ro1).ShouldBeTrue();
            (ro1 != roNull).ShouldBeTrue();

            // Act & Assert - Different pointers same content
            ro1.Equals(ro2).ShouldBeTrue();
            (ro1 == ro2).ShouldBeTrue();
            (ro1 != ro2).ShouldBeFalse();

            // Act & Assert - Different content
            ro1.Equals(roDiff).ShouldBeFalse();
            (ro1 == roDiff).ShouldBeFalse();
            (ro1 != roDiff).ShouldBeTrue();

            // Act & Assert - Object overload
            ro1.Equals((object)ro2).ShouldBeTrue();
            ro1.Equals((object)roDiff).ShouldBeFalse();
            ro1.Equals((object?)null).ShouldBeFalse();
            ro1.Equals(new object()).ShouldBeFalse();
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

            e1.Equals(e2).ShouldBeTrue();
            e1.CompareTo(e2).ShouldBe(0);

            e1.Equals(a1).ShouldBeFalse();
            e1.CompareTo(a1).ShouldBeLessThan(0);
            a1.CompareTo(e1).ShouldBeGreaterThan(0);

            a1.Equals(a2).ShouldBeTrue();
            a1.CompareTo(a2).ShouldBe(0);

            a1.Equals(ab).ShouldBeFalse();
            a1.CompareTo(ab).ShouldBeLessThan(0);
            ab.CompareTo(ac).ShouldBeLessThan(0);

            hi.Equals(a1).ShouldBeFalse();
            hi.CompareTo(a1).ShouldBeGreaterThan(0);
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
            sA.Equals(sB).ShouldBeTrue();
            sA.CompareTo(sB).ShouldBe(0);

            // 2. Last-byte mismatch
            var savedLast = pB[length - 1];
            pB[length - 1] = (byte)'~';
            sA.Equals(sB).ShouldBeFalse();
            sA.CompareTo(sB).ShouldBeLessThan(0);
            sB.CompareTo(sA).ShouldBeGreaterThan(0);
            pB[length - 1] = savedLast;

            // 3. Prefix length mismatch (length - 1 vs length)
            pA[length - 1] = 0;
            sA.Equals(sB).ShouldBeFalse();
            sA.CompareTo(sB).ShouldBeLessThan(0);
            sB.CompareTo(sA).ShouldBeGreaterThan(0);
            pA[length - 1] = savedLast;

            // 4. First-byte mismatch
            pB[0] = (byte)'~';
            sA.Equals(sB).ShouldBeFalse();
            sA.CompareTo(sB).ShouldBeLessThan(0);
            sB.CompareTo(sA).ShouldBeGreaterThan(0);
        }
        finally
        {
            NativeMemory.AlignedFree(rawA);
            NativeMemory.AlignedFree(rawB);
        }
    }
}
