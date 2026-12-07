using System.Text;
using SharpFFI.Primitives.Utf16;

#pragma warning disable CS0809

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf16ScopedCStringTests
{
    [Fact]
    public void Utf16Scoped_ExactFitAndHeapFallback_SelectsCorrectMemory()
    {
        // Arrange
        var input = "abcd"; // 4 chars

        // Act & Assert 1: Buffer of 5 chars fits with null terminator
        Span<char> buf5 = stackalloc char[5];
        fixed (char* pBuf5 = buf5)
        {
            var scoped1 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), buf5);
            ReadOnlyUtf16CString ro1 = scoped1;

            Assert.Equal((nint)pBuf5, (nint)ro1.Pointer);
            Assert.Equal('\0', pBuf5[4]);
            Assert.Equal(4, scoped1.Length);
            Assert.Equal("abcd", scoped1.ToString());
            scoped1.Dispose();
        }

        // Act & Assert 2: Buffer of 4 chars does not fit null terminator -> heap fallback
        Span<char> buf4 = stackalloc char[4];
        fixed (char* pBuf4 = buf4)
        {
            var scoped2 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), buf4);
            ReadOnlyUtf16CString ro2 = scoped2;

            Assert.NotEqual((nint)pBuf4, (nint)ro2.Pointer);
            Assert.NotEqual(0, (nint)ro2.Pointer);
            Assert.Equal(4, scoped2.Length);
            Assert.Equal("abcd", scoped2.ToString());
            scoped2.Dispose();
        }

        // Act & Assert 3: Default buffer -> heap fallback
        var scoped3 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), default);
        ReadOnlyUtf16CString ro3 = scoped3;

        Assert.NotEqual(0, (nint)ro3.Pointer);
        Assert.Equal(4, scoped3.Length);
        Assert.Equal("abcd", scoped3.ToString());
        scoped3.Dispose();

        // Act & Assert 4: Multi-byte UTF-8 whose UTF-8 byte length (8 B) exceeds char buffer length (5 chars), yet decoded UTF-16 (4 chars + '\0') fits on stack!
        Span<char> cyrBuf = stackalloc char[5];
        fixed (char* pCyr = cyrBuf)
        {
            var scopedCyr = Utf16ScopedCString.FromUtf8Span("Мир!"u8, cyrBuf); // "Мир!" = 7 UTF-8 bytes, 4 UTF-16 chars
            Assert.Equal((nint)pCyr, (nint)scopedCyr.Pointer);
            Assert.Equal(4, scopedCyr.Length);
            Assert.Equal("Мир!", scopedCyr.ToString());
            Assert.Equal('\0', cyrBuf[4]);
            scopedCyr.Dispose();
        }
    }

    [Fact]
    public void DefaultInstance_IsSafeAndEmpty()
    {
        // Arrange & Act
        var defaultUtf16 = default(Utf16ScopedCString);

        // Assert
        Assert.Equal(0, defaultUtf16.Length);
        Assert.True(defaultUtf16.IsEmpty);
        Assert.Empty(defaultUtf16.ToString());

        ReadOnlyUtf16CString ro16 = defaultUtf16;
        Assert.True(ro16.IsNull);
        Assert.Equal(0, (nint)ro16.Pointer);

        defaultUtf16.Dispose();
    }

    [Fact]
    public void Dispose_HeapAllocated_ClearsStateAndPreventsDoubleFree()
    {
        // Arrange
        var scoped16 = Utf16ScopedCString.FromString("heapAllocatedString", default);

        // Act
        scoped16.Dispose();

        // Assert
        Assert.Equal(0, scoped16.Length);
        Assert.True(scoped16.IsEmpty);
        ReadOnlyUtf16CString ro16 = scoped16;
        Assert.Equal(0, (nint)ro16.Pointer);

        scoped16.Dispose(); // second call should not throw or double free
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var scoped16 = Utf16ScopedCString.FromString("test", stackalloc char[16]);

        // Act & Assert
        var equalsThrew = false;
        try
        {
            scoped16.Equals((object?)null);
        }
        catch (NotSupportedException)
        {
            equalsThrew = true;
        }
        Assert.True(equalsThrew);

        var hashThrew = false;
        try
        {
            scoped16.GetHashCode();
        }
        catch (NotSupportedException)
        {
            hashThrew = true;
        }
        Assert.True(hashThrew);

        scoped16.Dispose();
    }

    [Fact]
    public void FromUtf16Span_WithEmbeddedNull_TruncatesAtFirstNull()
    {
        // Arrange
        var input = "hello\0world";
        Span<char> buf = stackalloc char[10];

        // Act
        var scoped = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), buf);

        // Assert
        Assert.Equal(5, scoped.Length);
        Assert.Equal("hello", scoped.ToString());

        scoped.Dispose();
    }

    [Fact]
    public void Indexer_ReturnsCharAtOffset()
    {
        // Arrange
        var scoped = Utf16ScopedCString.FromString("abc", stackalloc char[8]);

        // Act & Assert
        Assert.Equal('a', scoped[0]);
        Assert.Equal('b', scoped[1]);
        Assert.Equal('c', scoped[2]);

        scoped.Dispose();
    }

    [Fact]
    public void Equals_AndEqualityOperators_CompareContent()
    {
        // Arrange
        var scoped1 = Utf16ScopedCString.FromString("test", stackalloc char[8]);
        var scoped2 = Utf16ScopedCString.FromString("test", stackalloc char[8]);
        var scopedDiff = Utf16ScopedCString.FromString("other", stackalloc char[8]);

        // Act
        var eqMethod = scoped1.Equals(scoped2);
        var eqDiffMethod = scoped1.Equals(scopedDiff);
        var eqOp = scoped1 == scoped2;
        var eqOpDiff = scoped1 == scopedDiff;
        var neqOp = scoped1 != scopedDiff;
        var neqOpSame = scoped1 != scoped2;

        // Assert
        Assert.True(eqMethod);
        Assert.False(eqDiffMethod);
        Assert.True(eqOp);
        Assert.False(eqOpDiff);
        Assert.True(neqOp);
        Assert.False(neqOpSame);

        scoped1.Dispose();
        scoped2.Dispose();
        scopedDiff.Dispose();
    }

    [Fact]
    public void FromUtf8Span_OverflowThreeByteBoundSurrogatesInvalidUtf8AndEmbeddedNull_ZeroManagedAllocations()
    {
        // 1. Empty UTF-8 span into 1-char buffer fits null terminator on stack
        Span<char> buf1 = stackalloc char[1];
        buf1[0] = 'X';
        fixed (char* pBuf1 = buf1)
        {
            var scopedEmpty = Utf16ScopedCString.FromUtf8Span(ReadOnlySpan<byte>.Empty, buf1);
            Assert.Equal((nint)pBuf1, (nint)scopedEmpty.Pointer);
            Assert.Equal(0, scopedEmpty.Length);
            Assert.Equal('\0', pBuf1[0]);
            scopedEmpty.Dispose();
        }

        // 2. Exact 3 * (bufferLength - 1) UTF-8 byte bound: 3 CJK chars = 9 UTF-8 bytes -> 3 UTF-16 chars
        var cjkBytes = "\u4E00\u4E01\u4E02"u8;
        Assert.Equal(9, cjkBytes.Length);

        Span<char> buf4 = stackalloc char[4];
        fixed (char* pBuf4 = buf4)
        {
            var scopedCjkFit = Utf16ScopedCString.FromUtf8Span(cjkBytes, buf4);
            Assert.Equal((nint)pBuf4, (nint)scopedCjkFit.Pointer);
            Assert.Equal(3, scopedCjkFit.Length);
            Assert.Equal("\u4E00\u4E01\u4E02", scopedCjkFit.ToString());
            Assert.Equal('\0', pBuf4[3]);
            scopedCjkFit.Dispose();
        }

        Span<char> buf3 = stackalloc char[3];
        fixed (char* pBuf3 = buf3)
        {
            var scopedCjkHeap = Utf16ScopedCString.FromUtf8Span(cjkBytes, buf3);
            Assert.NotEqual((nint)pBuf3, (nint)scopedCjkHeap.Pointer);
            Assert.Equal(3, scopedCjkHeap.Length);
            Assert.Equal("\u4E00\u4E01\u4E02", scopedCjkHeap.ToString());
            scopedCjkHeap.Dispose();
        }

        // 3. Astral Emoji surrogate pairs ("🚀🔥"u8 = 8 UTF-8 bytes -> 4 UTF-16 chars) & invalid UTF-8 maximal subpart
        var emojiBytes = "\U0001F680\U0001F525"u8;
        Span<char> buf5 = stackalloc char[5];
        fixed (char* pBuf5 = buf5)
        {
            var scopedEmojiFit = Utf16ScopedCString.FromUtf8Span(emojiBytes, buf5);
            Assert.Equal((nint)pBuf5, (nint)scopedEmojiFit.Pointer);
            Assert.Equal(4, scopedEmojiFit.Length);
            Assert.Equal("\U0001F680\U0001F525", scopedEmojiFit.ToString());
            scopedEmojiFit.Dispose();
        }

        byte[] invalidUtf8 = [0x61, 0xFF, 0xF0, 0x90, 0x80, 0x62];
        var expectedDecoded = Encoding.UTF8.GetString(invalidUtf8);
        Assert.Equal(4, expectedDecoded.Length);

        fixed (char* pBuf5 = buf5)
        {
            var scopedInvalidFit = Utf16ScopedCString.FromUtf8Span(invalidUtf8, buf5);
            Assert.Equal((nint)pBuf5, (nint)scopedInvalidFit.Pointer);
            Assert.Equal(expectedDecoded, scopedInvalidFit.ToString());
            scopedInvalidFit.Dispose();
        }

        fixed (char* pBuf4 = buf4)
        {
            var scopedInvalidHeap = Utf16ScopedCString.FromUtf8Span(invalidUtf8, buf4);
            Assert.NotEqual((nint)pBuf4, (nint)scopedInvalidHeap.Pointer);
            Assert.Equal(expectedDecoded, scopedInvalidHeap.ToString());
            scopedInvalidHeap.Dispose();
        }

        // 4. Embedded null byte after 300 bytes + zero managed GC allocations on overflow (300 B & 1024 B into char[256])
        var ascii300WithNull = Encoding.UTF8.GetBytes(new string('m', 300) + "\0extra");
        var ascii300 = Encoding.UTF8.GetBytes(new string('x', 300));
        var ascii1024 = Encoding.UTF8.GetBytes(new string('y', 1024));
        Span<char> buf256 = stackalloc char[256];

        fixed (char* pBuf256 = buf256)
        {
            var scopedTrunc = Utf16ScopedCString.FromUtf8Span(ascii300WithNull, buf256);
            Assert.NotEqual((nint)pBuf256, (nint)scopedTrunc.Pointer);
            Assert.Equal(300, scopedTrunc.Length);
            scopedTrunc.Dispose();
        }

        for (var i = 0; i < 4; i++)
        {
            var w1 = Utf16ScopedCString.FromUtf8Span(ascii300, buf256);
            w1.Dispose();
            var w2 = Utf16ScopedCString.FromUtf8Span(ascii1024, buf256);
            w2.Dispose();
        }

        var allocBefore = GC.GetAllocatedBytesForCurrentThread();
        var s300 = Utf16ScopedCString.FromUtf8Span(ascii300, buf256);
        var len300 = s300.Length;
        s300.Dispose();

        var s1024 = Utf16ScopedCString.FromUtf8Span(ascii1024, buf256);
        var len1024 = s1024.Length;
        s1024.Dispose();
        var allocAfter = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(300, len300);
        Assert.Equal(1024, len1024);
        Assert.Equal(0, allocAfter - allocBefore);
    }
}
