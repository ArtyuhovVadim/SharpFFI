using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf8CStringTests
{
    [Fact]
    public void NullState_PropertiesAndConversions()
    {
        // Arrange
        Utf8CString[] nullUtf8S = [
            default,
            Utf8CString.Null,
            Utf8CString.FromPointer((byte*)null),
            Utf8CString.FromPointer(Ptr<byte>.Null)
        ];

        // Act & Assert
        foreach (var cstr in nullUtf8S)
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
        byte zero = 0;

        // Act
        var cstr = Utf8CString.FromPointer(&zero);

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
        byte zero = 0;
        var nullCstr = Utf8CString.Null;
        var emptyCstr = Utf8CString.FromPointer(&zero);

        // Act & Assert
        Assert.NotEqual(emptyCstr, nullCstr);
        Assert.True(nullCstr.AsReadOnlyView().Equals(emptyCstr.AsReadOnlyView()));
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
            var cstrA = Utf8CString.FromPointer(pA);
            var cstrB = Utf8CString.FromPointer(pB);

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
        var buf = "test\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p = buf)
        {
            var cstr = Utf8CString.FromPointer(p);
            cstr[1] = (byte)'o';
            Assert.Equal("tost", cstr.ToString());

            // Write null terminator at index 2
            cstr[2] = 0;
            Assert.Equal(2, cstr.AsView().Length);
            Assert.Equal("to", cstr.ToString());
            Assert.Equal((byte)'t', buf[0]);
            Assert.Equal((byte)'o', buf[1]);
            Assert.Equal((byte)0, buf[2]);
        }
    }

    [Fact]
    public void ImplicitCast_MutableToReadOnly_PreservesPointer()
    {
        // Arrange
        byte zero = 0;
        var mutable = Utf8CString.FromPointer(&zero);

        // Act
        ReadOnlyUtf8CString ro = mutable;

        // Assert
        Assert.Equal((nint)mutable.Pointer, (nint)ro.Pointer);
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
            var cstr1 = Utf8CString.FromPointer(p1);
            var cstr2 = Utf8CString.FromPointer(p2);
            var cstrDiff = Utf8CString.FromPointer(pDiff);
            var cstrNull = Utf8CString.Null;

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
        Assert.Equal(0, Utf8StringView.GetNullTerminatedLength((byte*)null));
        Assert.Equal(0, Utf8StringView.GetNullTerminatedLength(ReadOnlyPtr<byte>.Null));
        Assert.Equal(0, Utf8StringView.GetNullTerminatedHashCode((byte*)null));
        Assert.Equal(0, Utf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr<byte>.Null));

        // Empty span vs empty null-terminated string
        byte zero = 0;
        Assert.Equal(0, Utf8StringView.GetNullTerminatedLength(ReadOnlySpan<byte>.Empty));
        Assert.Equal(Utf8StringView.GetNullTerminatedHashCode(&zero), Utf8StringView.GetHashCode(ReadOnlySpan<byte>.Empty));

        // Terminated string
        var bytes = "Hello, World!\0Extra"u8.ToArray();
        fixed (byte* p = bytes)
        {
            Assert.Equal(13, Utf8StringView.GetNullTerminatedLength(p));
            Assert.Equal(13, Utf8StringView.GetNullTerminatedLength(ReadOnlyPtr.FromPointer((void*)p).Cast<byte>()));
            Assert.Equal(13, Utf8StringView.GetNullTerminatedLength(bytes.AsSpan()));

            var expectedHash = Utf8CString.FromPointer(p).GetHashCode();
            Assert.Equal(expectedHash, Utf8StringView.GetNullTerminatedHashCode(p));
            Assert.Equal(expectedHash, Utf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr.FromPointer((void*)p).Cast<byte>()));
            Assert.Equal(expectedHash, Utf8StringView.GetHashCode(bytes.AsSpan(0, 13)));
        }

        // Unterminated span
        var unterminated = "NoTerminator"u8.ToArray();
        Assert.Equal(unterminated.Length, Utf8StringView.GetNullTerminatedLength(unterminated.AsSpan()));
    }

    [Fact]
    public void LongAlignedStrings_EqualsAndCompareTo_MatchReadOnlySemantics()
    {
        const int length = 1024;
        var pA = (byte*)NativeMemory.AlignedAlloc(length + 1, 64);
        var pB = (byte*)NativeMemory.AlignedAlloc(length + 1, 64);
        try
        {
            for (var i = 0; i < length; i++)
            {
                var b = (byte)('a' + (i % 26));
                pA[i] = b;
                pB[i] = b;
            }
            pA[length] = 0;
            pB[length] = 0;

            var sA = Utf8CString.FromPointer(pA);
            var sB = Utf8CString.FromPointer(pB);

            Assert.True(sA.Equals(sB));
            Assert.Equal(0, sA.CompareTo(sB));

            pB[length - 1] = (byte)'~';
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
