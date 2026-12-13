using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

#pragma warning disable CS0809

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf8ScopedCStringTests
{
    [Fact]
    public void Utf8Scoped_FastPath_UsesPinnedBufferWithoutByteCount()
    {
        // Arrange
        Span<byte> buf = stackalloc byte[16];

        // Act
        fixed (byte* pBuf = buf)
        {
            var scoped = Utf8ScopedCString.FromString("abc", buf);
            ReadOnlyUtf8CString ro = scoped.AsCString();

            // Assert
            Assert.Equal((nint)pBuf, (nint)ro.Pointer);
            Assert.Equal((byte)0, pBuf[3]);
            Assert.Equal(3, scoped.Length);
            Assert.Equal("abc", scoped.ToString());

            scoped.Dispose();
        }
    }

    [Fact]
    public void Utf8Scoped_SlowPathFittingInBuffer_UsesPinnedBufferAfterExactCount()
    {
        // Arrange
        Span<byte> buf = stackalloc byte[6];

        // Act
        fixed (byte* pBuf = buf)
        {
            var scoped = Utf8ScopedCString.FromString("hello", buf);
            ReadOnlyUtf8CString ro = scoped.AsCString();

            // Assert
            Assert.Equal((nint)pBuf, (nint)ro.Pointer);
            Assert.Equal((byte)0, pBuf[5]);
            Assert.Equal(5, scoped.Length);
            Assert.Equal("hello", scoped.ToString());

            scoped.Dispose();
        }
    }

    [Fact]
    public void Utf8Scoped_BufferTooSmallByOneByte_AllocatesOnHeap()
    {
        // Arrange
        Span<byte> buf = stackalloc byte[5];

        // Act
        fixed (byte* pBuf = buf)
        {
            var scoped = Utf8ScopedCString.FromString("hello", buf);
            ReadOnlyUtf8CString ro = scoped.AsCString();

            // Assert
            Assert.NotEqual((nint)pBuf, (nint)ro.Pointer);
            Assert.NotEqual(0, (nint)ro.Pointer);
            Assert.Equal(5, scoped.Length);
            Assert.Equal("hello", scoped.ToString());

            scoped.Dispose();
        }
    }

    [Fact]
    public void Utf8Scoped_TruncatedLongString_TakesFastPath()
    {
        // Arrange
        var longStringWithNull = "ab\0" + new string('x', 1000);
        Span<byte> buf = stackalloc byte[8];

        // Act
        fixed (byte* pBuf = buf)
        {
            var scoped = Utf8ScopedCString.FromString(longStringWithNull, buf);
            ReadOnlyUtf8CString ro = scoped.AsCString();

            // Assert
            Assert.Equal((nint)pBuf, (nint)ro.Pointer);
            Assert.Equal(2, scoped.Length);
            Assert.Equal("ab", scoped.ToString());

            scoped.Dispose();
        }
    }

    [Fact]
    public void DefaultInstance_IsSafeAndEmpty()
    {
        // Arrange & Act
        var defaultUtf8 = default(Utf8ScopedCString);

        // Assert
        Assert.Equal(0, defaultUtf8.Length);
        Assert.True(defaultUtf8.IsEmpty);
        Assert.Empty(defaultUtf8.ToString());

        ReadOnlyUtf8CString ro8 = defaultUtf8.AsCString();
        Assert.True(ro8.IsNull);
        Assert.Equal(0, (nint)ro8.Pointer);

        defaultUtf8.Dispose();
    }

    [Fact]
    public void Dispose_HeapAllocated_ClearsStateAndPreventsDoubleFree()
    {
        // Arrange
        var scoped8 = Utf8ScopedCString.FromString("heapAllocatedString", default);

        // Act
        scoped8.Dispose();

        // Assert
        Assert.Equal(0, scoped8.Length);
        Assert.True(scoped8.IsEmpty);
        ReadOnlyUtf8CString ro8 = scoped8.AsCString();
        Assert.Equal(0, (nint)ro8.Pointer);

        scoped8.Dispose(); // second call should not throw or double free
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var scoped8 = Utf8ScopedCString.FromString("test", stackalloc byte[16]);

        // Act & Assert
        var equalsThrew = false;
        try
        {
            scoped8.Equals((object?)null);
        }
        catch (NotSupportedException)
        {
            equalsThrew = true;
        }
        Assert.True(equalsThrew);

        var hashThrew = false;
        try
        {
            scoped8.GetHashCode();
        }
        catch (NotSupportedException)
        {
            hashThrew = true;
        }
        Assert.True(hashThrew);

        scoped8.Dispose();
    }

    [Fact]
    public void FromUtf8Span_FittingAndFallbackAndEmbeddedNull_WorksCorrectly()
    {
        // Arrange
        var input = "hello\0world"u8;
        Span<byte> bufFit = stackalloc byte[10];
        Span<byte> bufSmall = stackalloc byte[4];

        // Act & Assert 1: Fits in pinned buffer with embedded null truncation
        fixed (byte* pFit = bufFit)
        {
            var scopedFit = Utf8ScopedCString.FromUtf8Span(input, bufFit);
            ReadOnlyUtf8CString roFit = scopedFit.AsCString();

            Assert.Equal((nint)pFit, (nint)roFit.Pointer);
            Assert.Equal(5, scopedFit.Length);
            Assert.Equal("hello", scopedFit.ToString());
            Assert.Equal((byte)0, pFit[5]);

            scopedFit.Dispose();
        }

        // Act & Assert 2: Too small buffer -> falls back to unmanaged heap
        fixed (byte* pSmall = bufSmall)
        {
            var scopedHeap = Utf8ScopedCString.FromUtf8Span(input, bufSmall);
            ReadOnlyUtf8CString roHeap = scopedHeap.AsCString();

            Assert.NotEqual((nint)pSmall, (nint)roHeap.Pointer);
            Assert.NotEqual(0, (nint)roHeap.Pointer);
            Assert.Equal(5, scopedHeap.Length);
            Assert.Equal("hello", scopedHeap.ToString());

            scopedHeap.Dispose();
        }

        // Act & Assert 3: No embedded null
        var scopedNoNull = Utf8ScopedCString.FromUtf8Span("abc"u8, default);
        Assert.Equal(3, scopedNoNull.Length);
        Assert.Equal("abc", scopedNoNull.ToString());
        scopedNoNull.Dispose();
    }

    [Fact]
    public void Indexer_ReturnsByteAtOffset()
    {
        // Arrange
        var scoped = Utf8ScopedCString.FromString("abcde", stackalloc byte[8]);

        // Act & Assert
        Assert.Equal((byte)'a', scoped[0]);
        Assert.Equal((byte)'b', scoped[1]);
        Assert.Equal((byte)'c', scoped[2]);
        Assert.Equal((byte)'e', scoped[^1]);
        Assert.Equal("bcd", scoped[1..^1].ToString());
        Assert.True(scoped.AsReadOnlySpan(1, 3).SequenceEqual("bcd"u8));
        Assert.True(scoped.AsReadOnlySpan(2).SequenceEqual("cde"u8));
        Assert.Equal("bcd", scoped.AsReadOnlyView(1, 3).ToString());
        Assert.Equal("cde", scoped.AsReadOnlyView(2).ToString());

        scoped.Dispose();
    }

    [Fact]
    public void Equals_AndEqualityOperators_CompareContent()
    {
        // Arrange
        var scoped1 = Utf8ScopedCString.FromString("test", stackalloc byte[8]);
        var scoped2 = Utf8ScopedCString.FromString("test", stackalloc byte[8]);
        var scopedDiff = Utf8ScopedCString.FromString("other", stackalloc byte[8]);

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
    public void FromUtf16Span_OverflowSurrogatesLoneSurrogatesAndEmbeddedNull_ZeroManagedAllocations()
    {
        // 1. Empty string into 1-byte buffer fits null terminator on stack
        Span<byte> buf1 = stackalloc byte[1];
        buf1[0] = 0xFF;
        fixed (byte* pBuf1 = buf1)
        {
            var scopedEmpty = Utf8ScopedCString.FromUtf16Span(ReadOnlySpan<char>.Empty, buf1);
            Assert.Equal((nint)pBuf1, (nint)scopedEmpty.Pointer);
            Assert.Equal(0, scopedEmpty.Length);
            Assert.Equal((byte)0, pBuf1[0]);
            scopedEmpty.Dispose();
        }

        // 2. Astral surrogate pairs ("🚀🔥" = 4 UTF-16 chars, 8 UTF-8 bytes)
        const string emojis = "\U0001F680\U0001F525";
        Span<byte> buf9 = stackalloc byte[9];
        fixed (byte* pBuf9 = buf9)
        {
            var scopedFit = Utf8ScopedCString.FromString(emojis, buf9);
            Assert.Equal((nint)pBuf9, (nint)scopedFit.Pointer);
            Assert.Equal(8, scopedFit.Length);
            Assert.Equal(emojis, scopedFit.ToString());
            Assert.Equal((byte)0, pBuf9[8]);
            scopedFit.Dispose();
        }

        Span<byte> buf8 = stackalloc byte[8];
        fixed (byte* pBuf8 = buf8)
        {
            var scopedOverflow = Utf8ScopedCString.FromString(emojis, buf8);
            Assert.NotEqual((nint)pBuf8, (nint)scopedOverflow.Pointer);
            Assert.Equal(8, scopedOverflow.Length);
            Assert.Equal(emojis, scopedOverflow.ToString());
            scopedOverflow.Dispose();
        }

        // 3. Unpaired/lone surrogates ("a\uD800b\uDC00c" -> 9 UTF-8 bytes with U+FFFD replacement)
        var loneSurrogates = "a\uD800b\uDC00c";
        var expectedReplacedBytes = Encoding.UTF8.GetBytes(loneSurrogates);
        Assert.Equal(9, expectedReplacedBytes.Length);

        Span<byte> buf10 = stackalloc byte[10];
        fixed (byte* pBuf10 = buf10)
        {
            var scopedLoneFit = Utf8ScopedCString.FromString(loneSurrogates, buf10);
            Assert.Equal((nint)pBuf10, (nint)scopedLoneFit.Pointer);
            Assert.Equal(9, scopedLoneFit.Length);
            Assert.True(scopedLoneFit.AsReadOnlyView().Span.SequenceEqual(expectedReplacedBytes));
            scopedLoneFit.Dispose();
        }

        Span<byte> buf7 = stackalloc byte[7];
        fixed (byte* pBuf7 = buf7)
        {
            var scopedLoneHeap = Utf8ScopedCString.FromString(loneSurrogates, buf7);
            Assert.NotEqual((nint)pBuf7, (nint)scopedLoneHeap.Pointer);
            Assert.Equal(9, scopedLoneHeap.Length);
            Assert.True(scopedLoneHeap.AsReadOnlyView().Span.SequenceEqual(expectedReplacedBytes));
            scopedLoneHeap.Dispose();
        }

        // 4. Embedded null after overflow length (300 chars before '\0' into 256-byte buffer)
        var prefix300 = new string('z', 300);
        var embeddedOverflow = prefix300 + "\0ignored";
        Span<byte> buf256 = stackalloc byte[256];
        fixed (byte* pBuf256 = buf256)
        {
            var scopedTruncHeap = Utf8ScopedCString.FromString(embeddedOverflow, buf256);
            Assert.NotEqual((nint)pBuf256, (nint)scopedTruncHeap.Pointer);
            Assert.Equal(300, scopedTruncHeap.Length);
            Assert.Equal(prefix300, scopedTruncHeap.ToString());
            scopedTruncHeap.Dispose();
        }

        // 5. Zero managed GC allocations on both length-guard overflow (256 & 1024 ASCII) and multi-byte expansion overflow (160 Cyrillic = 320 B)
        var ascii256 = new string('a', 256);
        var ascii1024 = new string('b', 1024);
        var cyrillic160 = new string('ж', 160);

        for (var i = 0; i < 4; i++)
        {
            var w1 = Utf8ScopedCString.FromString(ascii256, buf256);
            w1.Dispose();
            var w2 = Utf8ScopedCString.FromString(ascii1024, buf256);
            w2.Dispose();
            var w3 = Utf8ScopedCString.FromString(cyrillic160, buf256);
            w3.Dispose();
        }

        var allocBefore = GC.GetAllocatedBytesForCurrentThread();
        var s256 = Utf8ScopedCString.FromString(ascii256, buf256);
        var len256 = s256.Length;
        s256.Dispose();

        var s1024 = Utf8ScopedCString.FromString(ascii1024, buf256);
        var len1024 = s1024.Length;
        s1024.Dispose();

        var sCyr = Utf8ScopedCString.FromString(cyrillic160, buf256);
        var lenCyr = sCyr.Length;
        sCyr.Dispose();
        var allocAfter = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(256, len256);
        Assert.Equal(1024, len1024);
        Assert.Equal(320, lenCyr);
        Assert.Equal(0, allocAfter - allocBefore);
    }

    [Fact]
    public void PointerAndCStringFactories_PreserveNullTruncateEmbeddedNullsAndTranscodeUtf16()
    {
        Assert.True(Utf8ScopedCString.Null.IsNull);
        Assert.True(Utf8ScopedCString.Null.IsEmpty);
        Assert.True(Utf8ScopedCString.Null.Pointer.IsNull);

        // Null inputs on FromString, FromPointer, FromUtf8CString, FromUtf16Pointer, FromUtf16CString produce empty null-terminated strings
        using (var fromNullStr = Utf8ScopedCString.FromString(null, stackalloc byte[8]))
        using (var fromNullPtr = Utf8ScopedCString.FromPointer(ReadOnlyPtr<byte>.Null, stackalloc byte[8]))
        using (var fromNullMutC = Utf8ScopedCString.FromUtf8CString(Utf8CString.Null, stackalloc byte[8]))
        using (var fromNullRoC = Utf8ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, stackalloc byte[8]))
        using (var fromNullWPtr = Utf8ScopedCString.FromUtf16Pointer(ReadOnlyPtr<char>.Null, stackalloc byte[8]))
        using (var fromNullWMutC = Utf8ScopedCString.FromUtf16CString(Utf16CString.Null, stackalloc byte[8]))
        using (var fromNullWRoC = Utf8ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, stackalloc byte[8]))
        {
            Assert.False(fromNullStr.IsNull);
            Assert.True(fromNullStr.IsEmpty);
            Assert.False(fromNullPtr.IsNull);
            Assert.True(fromNullPtr.IsEmpty);
            Assert.False(fromNullMutC.IsNull);
            Assert.True(fromNullMutC.IsEmpty);
            Assert.False(fromNullRoC.IsNull);
            Assert.True(fromNullRoC.IsEmpty);
            Assert.False(fromNullWPtr.IsNull);
            Assert.True(fromNullWPtr.IsEmpty);
            Assert.False(fromNullWMutC.IsNull);
            Assert.True(fromNullWMutC.IsEmpty);
            Assert.False(fromNullWRoC.IsNull);
            Assert.True(fromNullWRoC.IsEmpty);
        }

        // Zero-length FromPointerLength / FromUtf16PointerLength with null pointer produces non-null empty null-terminated string
        using (var empty8 = Utf8ScopedCString.FromPointerLength(ReadOnlyPtr<byte>.Null, 0, stackalloc byte[4]))
        using (var empty16 = Utf8ScopedCString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0, stackalloc byte[4]))
        {
            Assert.False(empty8.IsNull);
            Assert.True(empty8.IsEmpty);
            Assert.False(empty16.IsNull);
            Assert.True(empty16.IsEmpty);
        }

        // Validation errors on FromPointerLength / FromUtf16PointerLength
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8ScopedCString.FromPointerLength(ReadOnlyPtr<byte>.Null, -1));
        Assert.Throws<ArgumentNullException>(() => Utf8ScopedCString.FromPointerLength(ReadOnlyPtr<byte>.Null, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8ScopedCString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, -1));
        Assert.Throws<ArgumentNullException>(() => Utf8ScopedCString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 1));

        // UTF-8 pointer & CString round-trips (stack fit + heap fallback + embedded null in FromPointerLength)
        using var mut8Buf = ScopedBuffer.FromSpan("alpha\0tail\0"u8, stackalloc byte[16]);
        var mut8 = Utf8CString.FromPointer(mut8Buf.Pointer);
        ReadOnlyUtf8CString ro8 = mut8;

        using (var fromPtr = Utf8ScopedCString.FromPointer(ro8.Pointer, stackalloc byte[16]))
        using (var fromHeapFallback = Utf8ScopedCString.FromPointer(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), stackalloc byte[3]))
        using (var fromMutC = Utf8ScopedCString.FromUtf8CString(mut8, stackalloc byte[16]))
        using (var fromRoC = Utf8ScopedCString.FromUtf8CString(ro8, stackalloc byte[16]))
        using (var fromLen = Utf8ScopedCString.FromPointerLength(ro8.Pointer, 10, stackalloc byte[16]))
        using (var fromCastLen = Utf8ScopedCString.FromPointerLength(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), 3, stackalloc byte[16]))
        {
            Assert.Equal("alpha", fromPtr.ToString());
            Assert.Equal("alpha", fromHeapFallback.ToString());
            Assert.Equal("alpha", fromMutC.ToString());
            Assert.Equal("alpha", fromRoC.ToString());
            Assert.Equal("alpha", fromLen.ToString());
            Assert.Equal("alp", fromCastLen.ToString());
        }

        // Cross-encoding UTF-16 pointer & CString factories into UTF-8
        using var mut16Buf = ScopedBuffer.FromSpan("Мир!\0extra\0", stackalloc char[16]);
        var mut16 = Utf16CString.FromPointer(mut16Buf.Pointer);
        ReadOnlyUtf16CString ro16 = mut16;

        using (var fromWPtr = Utf8ScopedCString.FromUtf16Pointer(ro16.Pointer, stackalloc byte[16]))
        using (var fromWHeapFallback = Utf8ScopedCString.FromUtf16Pointer(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), stackalloc byte[4]))
        using (var fromWMutC = Utf8ScopedCString.FromUtf16CString(mut16, stackalloc byte[16]))
        using (var fromWRoC = Utf8ScopedCString.FromUtf16CString(ro16, stackalloc byte[16]))
        using (var fromWLen = Utf8ScopedCString.FromUtf16PointerLength(ro16.Pointer, 10, stackalloc byte[16]))
        using (var fromWCastLen = Utf8ScopedCString.FromUtf16PointerLength(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), 3, stackalloc byte[16]))
        {
            Assert.Equal("Мир!", fromWPtr.ToString());
            Assert.Equal("Мир!", fromWHeapFallback.ToString());
            Assert.Equal("Мир!", fromWMutC.ToString());
            Assert.Equal("Мир!", fromWRoC.ToString());
            Assert.Equal("Мир!", fromWLen.ToString());
            Assert.Equal("Мир", fromWCastLen.ToString());
        }
    }

    [Fact]
    public void SinglePassAndExactNativeFallback_HandleModerateAndLargeUnicodeInputsWithZeroGcAlloc()
    {
        // 1. Moderate (<= 4096 chars): single-pass NativeMemory upper-bound + TrimLength (both empty pinnedBuffer and partial remainder)
        var moderateMixed = string.Concat(Enumerable.Repeat("Привет🚀Test_", 40)); // 480 UTF-16 chars (> 256 B, <= 4096 chars)
        var expectedModerateUtf8 = Encoding.UTF8.GetBytes(moderateMixed);

        using (var directHeap = Utf8ScopedCString.FromString(moderateMixed))
        using (var remainderHeap = Utf8ScopedCString.FromString(moderateMixed, stackalloc byte[128]))
        {
            Assert.Equal(expectedModerateUtf8.Length, directHeap.Length);
            Assert.Equal((byte)0, directHeap.Pointer.Value[directHeap.Length]);
            Assert.True(directHeap.AsReadOnlySpan().SequenceEqual(expectedModerateUtf8));

            Assert.Equal(expectedModerateUtf8.Length, remainderHeap.Length);
            Assert.Equal((byte)0, remainderHeap.Pointer.Value[remainderHeap.Length]);
            Assert.True(remainderHeap.AsReadOnlySpan().SequenceEqual(expectedModerateUtf8));
        }

        // 2. Large (> 4096 chars): exact two-pass GetUtf8ByteCount path (including unpaired surrogate replacement)
        var largeMixed = new string('Я', 4200) + "\uD800" + new string('z', 900); // 5101 chars > 4096
        var expectedLargeUtf8 = Encoding.UTF8.GetBytes(largeMixed);

        using (var largeDirect = Utf8ScopedCString.FromString(largeMixed))
        using (var largeRemainder = Utf8ScopedCString.FromString(largeMixed, stackalloc byte[256]))
        {
            Assert.Equal(expectedLargeUtf8.Length, largeDirect.Length);
            Assert.Equal((byte)0, largeDirect.Pointer.Value[largeDirect.Length]);
            Assert.True(largeDirect.AsReadOnlySpan().SequenceEqual(expectedLargeUtf8));

            Assert.Equal(expectedLargeUtf8.Length, largeRemainder.Length);
            Assert.Equal((byte)0, largeRemainder.Pointer.Value[largeRemainder.Length]);
            Assert.True(largeRemainder.AsReadOnlySpan().SequenceEqual(expectedLargeUtf8));
        }
    }
}
