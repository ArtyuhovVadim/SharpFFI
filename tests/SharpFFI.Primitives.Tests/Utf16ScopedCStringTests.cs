using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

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
            ReadOnlyUtf16CString ro1 = scoped1.AsCString();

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
            ReadOnlyUtf16CString ro2 = scoped2.AsCString();

            Assert.NotEqual((nint)pBuf4, (nint)ro2.Pointer);
            Assert.NotEqual(0, (nint)ro2.Pointer);
            Assert.Equal(4, scoped2.Length);
            Assert.Equal("abcd", scoped2.ToString());
            scoped2.Dispose();
        }

        // Act & Assert 3: Default buffer -> heap fallback
        var scoped3 = Utf16ScopedCString.FromUtf16Span(input.AsSpan(), default);
        ReadOnlyUtf16CString ro3 = scoped3.AsCString();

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

        ReadOnlyUtf16CString ro16 = defaultUtf16.AsCString();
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
        ReadOnlyUtf16CString ro16 = scoped16.AsCString();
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
        var scoped = Utf16ScopedCString.FromString("abcde", stackalloc char[8]);

        // Act & Assert
        Assert.Equal('a', scoped[0]);
        Assert.Equal('b', scoped[1]);
        Assert.Equal('c', scoped[2]);
        Assert.Equal('e', scoped[^1]);
        Assert.Equal("bcd", scoped[1..^1].ToString());
        Assert.True(scoped.AsReadOnlySpan(1, 3).SequenceEqual("bcd"));
        Assert.True(scoped.AsReadOnlySpan(2).SequenceEqual("cde"));
        Assert.Equal("bcd", scoped.AsReadOnlyView(1, 3).ToString());
        Assert.Equal("cde", scoped.AsReadOnlyView(2).ToString());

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

    [Fact]
    public void PointerAndCStringFactories_PreserveNullTruncateEmbeddedNullsAndTranscodeUtf8()
    {
        Assert.True(Utf16ScopedCString.Null.IsNull);
        Assert.True(Utf16ScopedCString.Null.IsEmpty);
        Assert.True(Utf16ScopedCString.Null.Pointer.IsNull);

        // Null inputs on FromString, FromPointer, FromUtf16CString, FromUtf8Pointer, FromUtf8CString produce empty null-terminated strings
        using (var fromNullStr = Utf16ScopedCString.FromString(null, stackalloc char[8]))
        using (var fromNullPtr = Utf16ScopedCString.FromPointer(ReadOnlyPtr<char>.Null, stackalloc char[8]))
        using (var fromNullMutC = Utf16ScopedCString.FromUtf16CString(Utf16CString.Null, stackalloc char[8]))
        using (var fromNullRoC = Utf16ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, stackalloc char[8]))
        using (var fromNullU8Ptr = Utf16ScopedCString.FromUtf8Pointer(ReadOnlyPtr<byte>.Null, stackalloc char[8]))
        using (var fromNullU8MutC = Utf16ScopedCString.FromUtf8CString(Utf8CString.Null, stackalloc char[8]))
        using (var fromNullU8RoC = Utf16ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, stackalloc char[8]))
        {
            Assert.False(fromNullStr.IsNull);
            Assert.True(fromNullStr.IsEmpty);
            Assert.False(fromNullPtr.IsNull);
            Assert.True(fromNullPtr.IsEmpty);
            Assert.False(fromNullMutC.IsNull);
            Assert.True(fromNullMutC.IsEmpty);
            Assert.False(fromNullRoC.IsNull);
            Assert.True(fromNullRoC.IsEmpty);
            Assert.False(fromNullU8Ptr.IsNull);
            Assert.True(fromNullU8Ptr.IsEmpty);
            Assert.False(fromNullU8MutC.IsNull);
            Assert.True(fromNullU8MutC.IsEmpty);
            Assert.False(fromNullU8RoC.IsNull);
            Assert.True(fromNullU8RoC.IsEmpty);
        }

        // Zero-length FromPointerLength / FromUtf8PointerLength with null pointer produces non-null empty null-terminated string
        using (var empty16 = Utf16ScopedCString.FromPointerLength(ReadOnlyPtr<char>.Null, 0, stackalloc char[4]))
        using (var empty8 = Utf16ScopedCString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 0, stackalloc char[4]))
        {
            Assert.False(empty16.IsNull);
            Assert.True(empty16.IsEmpty);
            Assert.False(empty8.IsNull);
            Assert.True(empty8.IsEmpty);
        }

        // Validation errors on FromPointerLength / FromUtf8PointerLength
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16ScopedCString.FromPointerLength(ReadOnlyPtr<char>.Null, -1));
        Assert.Throws<ArgumentNullException>(() => Utf16ScopedCString.FromPointerLength(ReadOnlyPtr<char>.Null, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16ScopedCString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, -1));
        Assert.Throws<ArgumentNullException>(() => Utf16ScopedCString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 1));

        // UTF-16 pointer & CString round-trips (stack fit + heap fallback + embedded null in FromPointerLength)
        using var mut16Buf = ScopedBuffer.FromSpan("omega\0tail\0", stackalloc char[16]);
        var mut16 = Utf16CString.FromPointer(mut16Buf.Pointer);
        ReadOnlyUtf16CString ro16 = mut16;

        using (var fromPtr = Utf16ScopedCString.FromPointer(ro16.Pointer, stackalloc char[16]))
        using (var fromHeapFallback = Utf16ScopedCString.FromPointer(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), stackalloc char[3]))
        using (var fromMutC = Utf16ScopedCString.FromUtf16CString(mut16, stackalloc char[16]))
        using (var fromRoC = Utf16ScopedCString.FromUtf16CString(ro16, stackalloc char[16]))
        using (var fromLen = Utf16ScopedCString.FromPointerLength(ro16.Pointer, 10, stackalloc char[16]))
        using (var fromCastLen = Utf16ScopedCString.FromPointerLength(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), 3, stackalloc char[16]))
        {
            Assert.Equal("omega", fromPtr.ToString());
            Assert.Equal("omega", fromHeapFallback.ToString());
            Assert.Equal("omega", fromMutC.ToString());
            Assert.Equal("omega", fromRoC.ToString());
            Assert.Equal("omega", fromLen.ToString());
            Assert.Equal("ome", fromCastLen.ToString());
        }

        // Cross-encoding UTF-8 pointer & CString factories into UTF-16
        using var mut8Buf = ScopedBuffer.FromSpan("Мир!\0extra\0"u8, stackalloc byte[24]);
        var mut8 = Utf8CString.FromPointer(mut8Buf.Pointer);
        ReadOnlyUtf8CString ro8 = mut8;

        using (var fromU8Ptr = Utf16ScopedCString.FromUtf8Pointer(ro8.Pointer, stackalloc char[16]))
        using (var fromU8HeapFallback = Utf16ScopedCString.FromUtf8Pointer(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), stackalloc char[3]))
        using (var fromU8MutC = Utf16ScopedCString.FromUtf8CString(mut8, stackalloc char[16]))
        using (var fromU8RoC = Utf16ScopedCString.FromUtf8CString(ro8, stackalloc char[16]))
        using (var fromU8Len = Utf16ScopedCString.FromUtf8PointerLength(ro8.Pointer, 12, stackalloc char[16]))
        using (var fromU8CastLen = Utf16ScopedCString.FromUtf8PointerLength(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), 6, stackalloc char[16]))
        {
            Assert.Equal("Мир!", fromU8Ptr.ToString());
            Assert.Equal("Мир!", fromU8HeapFallback.ToString());
            Assert.Equal("Мир!", fromU8MutC.ToString());
            Assert.Equal("Мир!", fromU8RoC.ToString());
            Assert.Equal("Мир!", fromU8Len.ToString());
            Assert.Equal("Мир", fromU8CastLen.ToString());
        }
    }

    [Fact]
    public void SinglePassAndExactNativeFallback_HandleModerateAndLargeUtf8Inputs()
    {
        // 1. Moderate (<= 4096 UTF-8 bytes): single-pass NativeMemory upper-bound + TrimLength
        var moderateText = string.Concat(Enumerable.Repeat("Привет🚀Test_", 30));
        var moderateUtf8 = Encoding.UTF8.GetBytes(moderateText);
        Assert.True(moderateUtf8.Length is > 256 and <= 4096);

        using (var directHeap = Utf16ScopedCString.FromUtf8Span(moderateUtf8))
        using (var remainderHeap = Utf16ScopedCString.FromUtf8Span(moderateUtf8, stackalloc char[64]))
        {
            Assert.Equal(moderateText.Length, directHeap.Length);
            Assert.Equal('\0', directHeap.Pointer.Value[directHeap.Length]);
            Assert.Equal(moderateText, directHeap.ToString());

            Assert.Equal(moderateText.Length, remainderHeap.Length);
            Assert.Equal('\0', remainderHeap.Pointer.Value[remainderHeap.Length]);
            Assert.Equal(moderateText, remainderHeap.ToString());
        }

        // 2. Large (> 4096 UTF-8 bytes, including invalid 0xFF byte): exact GetUtf16CharCount path
        var largeValid = Encoding.UTF8.GetBytes(new string('Я', 2500) + new string('a', 500)); // 5500 UTF-8 bytes > 4096
        var largeInvalid = new byte[largeValid.Length + 1];
        largeValid.CopyTo(largeInvalid, 0);
        largeInvalid[^1] = 0xFF;
        var expectedLargeText = Encoding.UTF8.GetString(largeInvalid);

        using (var largeDirect = Utf16ScopedCString.FromUtf8Span(largeInvalid))
        using (var largeRemainder = Utf16ScopedCString.FromUtf8Span(largeInvalid, stackalloc char[128]))
        {
            Assert.Equal(expectedLargeText.Length, largeDirect.Length);
            Assert.Equal('\0', largeDirect.Pointer.Value[largeDirect.Length]);
            Assert.Equal(expectedLargeText, largeDirect.ToString());

            Assert.Equal(expectedLargeText.Length, largeRemainder.Length);
            Assert.Equal('\0', largeRemainder.Pointer.Value[largeRemainder.Length]);
            Assert.Equal(expectedLargeText, largeRemainder.ToString());
        }
    }
}
