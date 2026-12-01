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

            ((nint)ro1.Pointer).ShouldBe((nint)pBuf5);
            pBuf5[4].ShouldBe('\0');
            scoped1.Length.ShouldBe(4);
            scoped1.ToString().ShouldBe("abcd");
            scoped1.Dispose();
        }

        // Act & Assert 2: Buffer of 4 chars does not fit null terminator -> heap fallback
        Span<char> buf4 = stackalloc char[4];
        fixed (char* pBuf4 = buf4)
        {
            var scoped2 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), buf4);
            ReadOnlyUtf16CString ro2 = scoped2;

            ((nint)ro2.Pointer).ShouldNotBe((nint)pBuf4);
            ((nint)ro2.Pointer).ShouldNotBe(0);
            scoped2.Length.ShouldBe(4);
            scoped2.ToString().ShouldBe("abcd");
            scoped2.Dispose();
        }

        // Act & Assert 3: Default buffer -> heap fallback
        var scoped3 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), default);
        ReadOnlyUtf16CString ro3 = scoped3;

        ((nint)ro3.Pointer).ShouldNotBe(0);
        scoped3.Length.ShouldBe(4);
        scoped3.ToString().ShouldBe("abcd");
        scoped3.Dispose();

        // Act & Assert 4: Multi-byte UTF-8 whose UTF-8 byte length (8 B) exceeds char buffer length (5 chars), yet decoded UTF-16 (4 chars + '\0') fits on stack!
        Span<char> cyrBuf = stackalloc char[5];
        fixed (char* pCyr = cyrBuf)
        {
            var scopedCyr = Utf16ScopedCString.FromUtf8Span("Мир!"u8, cyrBuf); // "Мир!" = 7 UTF-8 bytes, 4 UTF-16 chars
            ((nint)scopedCyr.Pointer).ShouldBe((nint)pCyr);
            scopedCyr.Length.ShouldBe(4);
            scopedCyr.ToString().ShouldBe("Мир!");
            cyrBuf[4].ShouldBe('\0');
            scopedCyr.Dispose();
        }
    }

    [Fact]
    public void DefaultInstance_IsSafeAndEmpty()
    {
        // Arrange & Act
        var defaultUtf16 = default(Utf16ScopedCString);

        // Assert
        defaultUtf16.Length.ShouldBe(0);
        defaultUtf16.IsEmpty.ShouldBeTrue();
        defaultUtf16.ToString().ShouldBeEmpty();

        ReadOnlyUtf16CString ro16 = defaultUtf16;
        ro16.IsNull.ShouldBeTrue();
        ((nint)ro16.Pointer).ShouldBe(0);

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
        scoped16.Length.ShouldBe(0);
        scoped16.IsEmpty.ShouldBeTrue();
        ReadOnlyUtf16CString ro16 = scoped16;
        ((nint)ro16.Pointer).ShouldBe(0);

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
        equalsThrew.ShouldBeTrue();

        var hashThrew = false;
        try
        {
            scoped16.GetHashCode();
        }
        catch (NotSupportedException)
        {
            hashThrew = true;
        }
        hashThrew.ShouldBeTrue();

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
        scoped.Length.ShouldBe(5);
        scoped.ToString().ShouldBe("hello");

        scoped.Dispose();
    }

    [Fact]
    public void Indexer_ReturnsCharAtOffset()
    {
        // Arrange
        var scoped = Utf16ScopedCString.FromString("abc", stackalloc char[8]);

        // Act & Assert
        scoped[0].ShouldBe('a');
        scoped[1].ShouldBe('b');
        scoped[2].ShouldBe('c');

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
        eqMethod.ShouldBeTrue();
        eqDiffMethod.ShouldBeFalse();
        eqOp.ShouldBeTrue();
        eqOpDiff.ShouldBeFalse();
        neqOp.ShouldBeTrue();
        neqOpSame.ShouldBeFalse();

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
            ((nint)scopedEmpty.Pointer).ShouldBe((nint)pBuf1);
            scopedEmpty.Length.ShouldBe(0);
            pBuf1[0].ShouldBe('\0');
            scopedEmpty.Dispose();
        }

        // 2. Exact 3 * (bufferLength - 1) UTF-8 byte bound: 3 CJK chars = 9 UTF-8 bytes -> 3 UTF-16 chars
        var cjkBytes = "\u4E00\u4E01\u4E02"u8;
        cjkBytes.Length.ShouldBe(9);

        Span<char> buf4 = stackalloc char[4];
        fixed (char* pBuf4 = buf4)
        {
            var scopedCjkFit = Utf16ScopedCString.FromUtf8Span(cjkBytes, buf4);
            ((nint)scopedCjkFit.Pointer).ShouldBe((nint)pBuf4);
            scopedCjkFit.Length.ShouldBe(3);
            scopedCjkFit.ToString().ShouldBe("\u4E00\u4E01\u4E02");
            pBuf4[3].ShouldBe('\0');
            scopedCjkFit.Dispose();
        }

        Span<char> buf3 = stackalloc char[3];
        fixed (char* pBuf3 = buf3)
        {
            var scopedCjkHeap = Utf16ScopedCString.FromUtf8Span(cjkBytes, buf3);
            ((nint)scopedCjkHeap.Pointer).ShouldNotBe((nint)pBuf3);
            scopedCjkHeap.Length.ShouldBe(3);
            scopedCjkHeap.ToString().ShouldBe("\u4E00\u4E01\u4E02");
            scopedCjkHeap.Dispose();
        }

        // 3. Astral Emoji surrogate pairs ("🚀🔥"u8 = 8 UTF-8 bytes -> 4 UTF-16 chars) & invalid UTF-8 maximal subpart
        var emojiBytes = "\U0001F680\U0001F525"u8;
        Span<char> buf5 = stackalloc char[5];
        fixed (char* pBuf5 = buf5)
        {
            var scopedEmojiFit = Utf16ScopedCString.FromUtf8Span(emojiBytes, buf5);
            ((nint)scopedEmojiFit.Pointer).ShouldBe((nint)pBuf5);
            scopedEmojiFit.Length.ShouldBe(4);
            scopedEmojiFit.ToString().ShouldBe("\U0001F680\U0001F525");
            scopedEmojiFit.Dispose();
        }

        byte[] invalidUtf8 = [0x61, 0xFF, 0xF0, 0x90, 0x80, 0x62];
        var expectedDecoded = Encoding.UTF8.GetString(invalidUtf8);
        expectedDecoded.Length.ShouldBe(4);

        fixed (char* pBuf5 = buf5)
        {
            var scopedInvalidFit = Utf16ScopedCString.FromUtf8Span(invalidUtf8, buf5);
            ((nint)scopedInvalidFit.Pointer).ShouldBe((nint)pBuf5);
            scopedInvalidFit.ToString().ShouldBe(expectedDecoded);
            scopedInvalidFit.Dispose();
        }

        fixed (char* pBuf4 = buf4)
        {
            var scopedInvalidHeap = Utf16ScopedCString.FromUtf8Span(invalidUtf8, buf4);
            ((nint)scopedInvalidHeap.Pointer).ShouldNotBe((nint)pBuf4);
            scopedInvalidHeap.ToString().ShouldBe(expectedDecoded);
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
            ((nint)scopedTrunc.Pointer).ShouldNotBe((nint)pBuf256);
            scopedTrunc.Length.ShouldBe(300);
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

        len300.ShouldBe(300);
        len1024.ShouldBe(1024);
        (allocAfter - allocBefore).ShouldBe(0);
    }
}
