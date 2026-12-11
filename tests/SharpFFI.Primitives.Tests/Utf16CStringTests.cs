using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf16CStringTests
{
    [Fact]
    public void NullState_PropertiesAndConversions()
    {
        // Arrange
        Utf16CString[] nullUtf16S = [
            default,
            Utf16CString.Null,
            Utf16CString.FromPointer((char*)null),
            Utf16CString.FromPointer(Ptr<char>.Null)
        ];

        // Act & Assert
        foreach (var cstr in nullUtf16S)
        {
            Assert.True(cstr.IsNull);
            Assert.True(cstr.IsEmpty);
            Assert.Equal(0, (nint)cstr.Pointer);
            Assert.Empty(cstr.ToString());
            Assert.Equal(0, cstr.GetHashCode());
            Assert.True(cstr.AsReadOnlyView().IsEmpty);
            Assert.True(cstr.AsView().IsEmpty);
        }
    }

    [Fact]
    public void EmptyNonNullState_DistinguishesIsNullAndIsEmpty()
    {
        // Arrange
        var zero = '\0';

        // Act
        var cstr = Utf16CString.FromPointer(&zero);

        // Assert
        Assert.False(cstr.IsNull);
        Assert.True(cstr.IsEmpty);
        Assert.Equal(0, cstr.AsReadOnlyView().Length);
        Assert.Empty(cstr.ToString());
    }

    [Fact]
    public void Equality_NullVsEmptyNonNull_ReturnsFalse()
    {
        // Arrange
        var zero = '\0';
        var nullCstr = Utf16CString.Null;
        var emptyCstr = Utf16CString.FromPointer(&zero);

        // Act & Assert
        Assert.NotEqual(emptyCstr, nullCstr);
        Assert.True(nullCstr.AsReadOnlyView().Equals(emptyCstr.AsReadOnlyView()));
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
            var cstrA = Utf16CString.FromPointer(pA);
            var cstrB = Utf16CString.FromPointer(pB);

            Assert.Equal(cstrB, cstrA);
            Assert.Equal(cstrB.GetHashCode(), cstrA.GetHashCode());
            Assert.Equal("ab", cstrA.ToString());
            Assert.Equal("ab", cstrB.ToString());
        }
    }

    [Fact]
    public void MutableCString_RefIndexer_ModifiesUnderlyingMemory()
    {
        // Arrange
        char[] buf = ['t', 'e', 's', 't', '\0'];

        // Act & Assert
        fixed (char* p = buf)
        {
            var cstr = Utf16CString.FromPointer(p);
            cstr[1] = 'o';
            Assert.Equal("tost", cstr.ToString());

            // Write null terminator at index 2
            cstr[2] = '\0';
            Assert.Equal(2, cstr.AsView().Length);
            Assert.Equal("to", cstr.ToString());
            Assert.Equal('t', buf[0]);
            Assert.Equal('o', buf[1]);
            Assert.Equal('\0', buf[2]);
        }
    }

    [Fact]
    public void ImplicitCast_MutableToReadOnly_PreservesPointer()
    {
        // Arrange
        var zero = '\0';
        var mutable = Utf16CString.FromPointer(&zero);

        // Act
        ReadOnlyUtf16CString ro = mutable;

        // Assert
        Assert.Equal((nint)mutable.Pointer, (nint)ro.Pointer);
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
            var cstr1 = Utf16CString.FromPointer(p1);
            var cstr2 = Utf16CString.FromPointer(p2);
            var cstrDiff = Utf16CString.FromPointer(pDiff);
            var cstrNull = Utf16CString.Null;

            // Act & Assert - Same pointer
            Assert.True(cstr1.Equals(cstr1));
            Assert.True(cstr1 == cstr1);
            Assert.False(cstr1 != cstr1);

            // Act & Assert - Both null
            Assert.True(cstrNull.Equals(cstrNull));
            Assert.True(cstrNull == cstrNull);
            Assert.False(cstrNull != cstrNull);

            // Act & Assert - One null, one non-null
            Assert.False(cstrNull.Equals(cstr1));
            Assert.False(cstr1.Equals(cstrNull));
            Assert.False(cstrNull == cstr1);
            Assert.False(cstr1 == cstrNull);
            Assert.True(cstrNull != cstr1);
            Assert.True(cstr1 != cstrNull);

            // Act & Assert - Different pointers same content
            Assert.True(cstr1.Equals(cstr2));
            Assert.True(cstr1 == cstr2);
            Assert.False(cstr1 != cstr2);

            // Act & Assert - Different content
            Assert.False(cstr1.Equals(cstrDiff));
            Assert.False(cstr1 == cstrDiff);
            Assert.True(cstr1 != cstrDiff);

            // Act & Assert - Object overload
            Assert.True(cstr1.Equals((object)cstr2));
            Assert.False(cstr1.Equals((object)cstrDiff));
            Assert.False(cstr1.Equals((object?)null));
            Assert.False(cstr1.Equals(new object()));
        }
    }

    [Fact]
    public void StaticMethods_GetNullTerminatedLengthAndHashCode()
    {
        // Null pointer
        Assert.Equal(0, Utf16StringView.GetNullTerminatedLength((char*)null));
        Assert.Equal(0, Utf16StringView.GetNullTerminatedLength(ReadOnlyPtr<char>.Null));
        Assert.Equal(0, Utf16StringView.GetNullTerminatedHashCode((char*)null));
        Assert.Equal(0, Utf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr<char>.Null));

        // Empty span vs empty null-terminated string
        var zero = '\0';
        Assert.Equal(0, Utf16StringView.GetNullTerminatedLength(ReadOnlySpan<char>.Empty));
        Assert.Equal(Utf16StringView.GetNullTerminatedHashCode(&zero), Utf16StringView.GetHashCode(ReadOnlySpan<char>.Empty));

        // Terminated string
        var chars = "Hello, World!\0Extra".ToCharArray();
        fixed (char* p = chars)
        {
            Assert.Equal(13, Utf16StringView.GetNullTerminatedLength(p));
            Assert.Equal(13, Utf16StringView.GetNullTerminatedLength(ReadOnlyPtr.FromPointer((void*)p).Cast<char>()));
            Assert.Equal(13, Utf16StringView.GetNullTerminatedLength(chars.AsSpan()));

            var expectedHash = Utf16CString.FromPointer(p).GetHashCode();
            Assert.Equal(expectedHash, Utf16StringView.GetNullTerminatedHashCode(p));
            Assert.Equal(expectedHash, Utf16StringView.GetNullTerminatedHashCode(ReadOnlyPtr.FromPointer((void*)p).Cast<char>()));
            Assert.Equal(expectedHash, Utf16StringView.GetHashCode(chars.AsSpan(0, 13)));
        }

        // Unterminated span
        var unterminated = "NoTerminator".ToCharArray();
        Assert.Equal(unterminated.Length, Utf16StringView.GetNullTerminatedLength(unterminated.AsSpan()));
    }

    [Fact]
    public void LongAlignedStrings_EqualsAndCompareTo_MatchReadOnlySemantics()
    {
        const int length = 1024;
        var pA = (char*)NativeMemory.AlignedAlloc((length + 1) * sizeof(char), 64);
        var pB = (char*)NativeMemory.AlignedAlloc((length + 1) * sizeof(char), 64);
        try
        {
            for (var i = 0; i < length; i++)
            {
                var c = (char)('a' + (i % 26));
                pA[i] = c;
                pB[i] = c;
            }
            pA[length] = '\0';
            pB[length] = '\0';

            var sA = Utf16CString.FromPointer(pA);
            var sB = Utf16CString.FromPointer(pB);

            Assert.True(sA.Equals(sB));
            Assert.Equal(0, sA.CompareTo(sB));

            pB[length - 1] = '~';
            Assert.False(sA.Equals(sB));
            Assert.True(sA < sB);
            Assert.True(sB > sA);
        }
        finally
        {
            NativeMemory.AlignedFree(pA);
            NativeMemory.AlignedFree(pB);
        }
    }
}
