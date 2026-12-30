using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class Utf16ScopedCStringTests
{
    private static readonly Rune[] ExpectedUnicodeRunes = [new('A'), new('Я'), new(0x1F680)];

    private static string CollectChars(Utf16CharEnumerator enumerator)
    {
        var builder = new StringBuilder();
        foreach (var ch in enumerator)
        {
            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static List<Rune> CollectRunes(Utf16RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list;
    }

    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, allows ref struct => left.Equals(right);

    private static int GenericCompare<T>(T left, T right)
        where T : IComparable<T>, allows ref struct => left.CompareTo(right);

    private static string FormatViaFormattable<T>(T value, string? format = null, IFormatProvider? provider = null)
        where T : IFormattable, allows ref struct => value.ToString(format, provider);

    private static bool TryFormatViaSpanFormattable<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, default, CultureInfo.InvariantCulture);

    private static bool TryFormatViaUtf8SpanFormattable<T>(T value, Span<byte> destination, out int bytesWritten)
        where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(destination, out bytesWritten, default, CultureInfo.InvariantCulture);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunMalformedHeapTranscode(ReadOnlySpan<byte> malformedUtf8)
    {
        using var scoped = Utf16ScopedCString.FromUtf8Span(malformedUtf8);
        return scoped.Length;
    }

    [Fact]
    public void DefaultAndNull_HaveNullAndEmptyStateAndDisposeSafely()
    {
        // Arrange & Act
        Utf16ScopedCString defaultInstance = default;
        var nullInstance = Utf16ScopedCString.Null;
        defaultInstance.Dispose();
        nullInstance.Dispose();

        // Assert
        Assert.Equal(0, defaultInstance.Length);
        Assert.True(defaultInstance.IsNull);
        Assert.True(defaultInstance.IsEmpty);
        Assert.Empty(defaultInstance.ToString());
        Assert.True(defaultInstance.AsCString().IsNull);
        Assert.True(nullInstance.IsNull);
        Assert.True(nullInstance.IsEmpty);
        Assert.True(nullInstance.Pointer.IsNull);
    }

    [Fact]
    public void FromUtf16Span_ExactFitStackBuffer_WrapsProvidedBufferWithoutHeapFallback()
    {
        // Arrange
        Span<char> stackBuffer = stackalloc char[5];
        nint expectedPtr;
        nint actualPtr;
        char terminator;
        int length;
        string text;

        // Act
        fixed (char* pBuf = stackBuffer)
        {
            expectedPtr = (nint)pBuf;
            using var scoped = Utf16ScopedCString.FromUtf16Span("abcd".AsSpan(), stackBuffer);
            actualPtr = (nint)scoped.AsCString().Pointer;
            terminator = pBuf[4];
            length = scoped.Length;
            text = scoped.ToString();
        }

        // Assert
        Assert.Equal(expectedPtr, actualPtr);
        Assert.Equal('\0', terminator);
        Assert.Equal(4, length);
        Assert.Equal("abcd", text);
    }

    [Fact]
    public void FromUtf16Span_InsufficientOrDefaultBuffer_FallsBackToNativeHeap()
    {
        // Arrange
        Span<char> shortBuffer = stackalloc char[4];
        nint stackPtr;
        nint shortActualPtr;
        int shortLen;
        string shortText;
        nint defaultActualPtr;
        int defaultLen;
        string defaultText;

        // Act
        fixed (char* pShort = shortBuffer)
        {
            stackPtr = (nint)pShort;
            using var fromShort = Utf16ScopedCString.FromUtf16Span("abcd".AsSpan(), shortBuffer);
            using var fromDefault = Utf16ScopedCString.FromUtf16Span("abcd".AsSpan());
            shortActualPtr = (nint)fromShort.Pointer;
            shortLen = fromShort.Length;
            shortText = fromShort.ToString();
            defaultActualPtr = (nint)fromDefault.Pointer;
            defaultLen = fromDefault.Length;
            defaultText = fromDefault.ToString();
        }

        // Assert
        Assert.NotEqual(stackPtr, shortActualPtr);
        Assert.NotEqual(0, shortActualPtr);
        Assert.Equal(4, shortLen);
        Assert.Equal("abcd", shortText);
        Assert.NotEqual(0, defaultActualPtr);
        Assert.Equal(4, defaultLen);
        Assert.Equal("abcd", defaultText);
    }

    [Fact]
    public void FromUtf16Span_EmbeddedNull_TruncatesAtFirstNullChar()
    {
        // Arrange
        Span<char> buffer = stackalloc char[8];

        // Act
        using var scoped = Utf16ScopedCString.FromUtf16Span("hello\0world".AsSpan(), buffer);

        // Assert
        Assert.Equal(5, scoped.Length);
        Assert.Equal("hello", scoped.ToString());
    }

    [Fact]
    public void FromString_NullAndEmpty_ProducesNonNullEmptyInstanceDistinctFromNull()
    {
        // Arrange
        var scopedNull = Utf16ScopedCString.Null;

        // Act
        using var fromNullString = Utf16ScopedCString.FromString(null, stackalloc char[4]);
        using var fromEmptyString = Utf16ScopedCString.FromString(string.Empty, stackalloc char[4]);

        // Assert
        Assert.False(fromNullString.IsNull);
        Assert.True(fromNullString.IsEmpty);
        Assert.False(fromEmptyString.IsNull);
        Assert.True(fromEmptyString.IsEmpty);
        Assert.False(scopedNull == fromEmptyString);
        Assert.True(scopedNull < fromEmptyString);
    }

    [Fact]
    public void FromUtf8Span_EmptyCyrillicCjkAndEmojiWithinThreeByteBound_DecodeDirectlyIntoPinnedBuffer()
    {
        // Arrange
        Span<char> buf1 = stackalloc char[1];
        buf1[0] = 'X';
        Span<char> cyrBuf = stackalloc char[5];
        Span<char> tightCyrBuf = stackalloc char[8];
        Span<char> cjkBuf = stackalloc char[4];
        Span<char> emojiBuf = stackalloc char[5];

        bool allUsedPinnedPointers;
        char emptyTerm;
        char cyrTerm;
        string cyrText;
        string tightText;
        string cjkText;
        string emojiText;

        // Act
        fixed (char* pBuf1 = buf1, pCyr = cyrBuf, pTight = tightCyrBuf, pCjk = cjkBuf, pEmoji = emojiBuf)
        {
            using var scopedEmpty = Utf16ScopedCString.FromUtf8Span(ReadOnlySpan<byte>.Empty, buf1);
            using var scopedCyr = Utf16ScopedCString.FromUtf8Span("Мир!"u8, cyrBuf);
            using var scopedTight = Utf16ScopedCString.FromUtf8Span("Привет"u8, tightCyrBuf);
            using var scopedCjk = Utf16ScopedCString.FromUtf8Span("\u4E00\u4E01\u4E02"u8, cjkBuf);
            using var scopedEmoji = Utf16ScopedCString.FromUtf8Span("\U0001F680\U0001F525"u8, emojiBuf);

            allUsedPinnedPointers =
                (nint)pBuf1 == (nint)scopedEmpty.Pointer &&
                scopedEmpty.Length == 0 &&
                (nint)pCyr == (nint)scopedCyr.Pointer &&
                (nint)pTight == (nint)scopedTight.Pointer &&
                (nint)pCjk == (nint)scopedCjk.Pointer &&
                (nint)pEmoji == (nint)scopedEmoji.Pointer;

            emptyTerm = pBuf1[0];
            cyrTerm = pCyr[4];
            cyrText = scopedCyr.ToString();
            tightText = scopedTight.ToString();
            cjkText = scopedCjk.ToString();
            emojiText = scopedEmoji.ToString();
        }

        // Assert
        Assert.True(allUsedPinnedPointers);
        Assert.Equal('\0', emptyTerm);
        Assert.Equal('\0', cyrTerm);
        Assert.Equal("Мир!", cyrText);
        Assert.Equal("Привет", tightText);
        Assert.Equal("\u4E00\u4E01\u4E02", cjkText);
        Assert.Equal("\U0001F680\U0001F525", emojiText);
    }

    [Fact]
    public void FromUtf8Span_EmptyDefaultBufferAndCjkExceedingThreeByteBound_AllocatesOnNativeHeap()
    {
        // Arrange
        Span<char> buf3 = stackalloc char[3];
        bool emptyValid;
        bool cjkUsedNativeHeap;
        string cjkText;

        // Act
        fixed (char* pBuf3 = buf3)
        {
            using var emptyNative = Utf16ScopedCString.FromUtf8Span(ReadOnlySpan<byte>.Empty);
            using var cjkNative = Utf16ScopedCString.FromUtf8Span("\u4E00\u4E01\u4E02"u8, buf3);

            emptyValid = !emptyNative.IsNull && emptyNative.IsEmpty && emptyNative.Pointer[0] == '\0';
            cjkUsedNativeHeap = (nint)pBuf3 != (nint)cjkNative.Pointer && cjkNative.Length == 3;
            cjkText = cjkNative.ToString();
        }

        // Assert
        Assert.True(emptyValid);
        Assert.True(cjkUsedNativeHeap);
        Assert.Equal("\u4E00\u4E01\u4E02", cjkText);
    }

    [Fact]
    public void FromUtf8Span_InvalidUtf8AndEmbeddedZeroByte_ReplacesInvalidSubpartsAndTruncatesAtNull()
    {
        // Arrange
        byte[] invalidUtf8 = [0x61, 0xFF, 0xF0, 0x90, 0x80, 0x62];
        var expectedDecoded = Encoding.UTF8.GetString(invalidUtf8);
        Span<char> fitBuf = stackalloc char[5];
        Span<char> remainderBuf = stackalloc char[4];
        Span<char> tinyAsciiBuf = stackalloc char[3];

        bool fitUsedStack;
        bool remainderUsedHeap;
        string fitText;
        string remainderText;
        string asciiRemainderText;
        string embeddedNullText;

        // Act
        fixed (char* pFit = fitBuf, pRem = remainderBuf)
        {
            using var scopedFit = Utf16ScopedCString.FromUtf8Span(invalidUtf8, fitBuf);
            using var scopedRemainder = Utf16ScopedCString.FromUtf8Span(invalidUtf8, remainderBuf);
            using var scopedAsciiRemainder = Utf16ScopedCString.FromUtf8Span("abcdef"u8, tinyAsciiBuf);
            using var scopedEmbeddedNull = Utf16ScopedCString.FromUtf8Span("Привет\0tail"u8, stackalloc char[16]);

            fitUsedStack = (nint)pFit == (nint)scopedFit.Pointer;
            remainderUsedHeap = (nint)pRem != (nint)scopedRemainder.Pointer;
            fitText = scopedFit.ToString();
            remainderText = scopedRemainder.ToString();
            asciiRemainderText = scopedAsciiRemainder.ToString();
            embeddedNullText = scopedEmbeddedNull.ToString();
        }

        // Assert
        Assert.True(fitUsedStack);
        Assert.True(remainderUsedHeap);
        Assert.Equal(expectedDecoded, fitText);
        Assert.Equal(expectedDecoded, remainderText);
        Assert.Equal("abcdef", asciiRemainderText);
        Assert.Equal("Привет", embeddedNullText);
    }

    [Fact]
    public void FromUtf8Span_ModerateOverflowAndMalformedInput_AllocatesZeroManagedHeapBytes()
    {
        // Arrange
        var ascii300WithNull = Encoding.UTF8.GetBytes(new string('m', 300) + "\0extra");
        var ascii300 = Encoding.UTF8.GetBytes(new string('x', 300));
        var ascii1024 = Encoding.UTF8.GetBytes(new string('y', 1024));
        byte[] malformedUtf8 = [(byte)'o', (byte)'k', 0xFF, 0xE2, 0x80, (byte)'!'];
        Span<char> buf256 = stackalloc char[256];

        var largeMalformedUtf8 = new byte[4500];
        Array.Fill(largeMalformedUtf8, (byte)'a');
        largeMalformedUtf8[10] = 0xD0;
        largeMalformedUtf8[11] = 0x9F;
        largeMalformedUtf8[^2] = 0xE2;
        largeMalformedUtf8[^1] = 0x80;

        for (var i = 0; i < 16; i++)
        {
            using var w1 = Utf16ScopedCString.FromUtf8Span(ascii300, buf256);
            using var w2 = Utf16ScopedCString.FromUtf8Span(ascii1024, buf256);
            _ = RunMalformedHeapTranscode(malformedUtf8);
            _ = RunMalformedHeapTranscode(largeMalformedUtf8);
        }

        // Act
        using var truncated = Utf16ScopedCString.FromUtf8Span(ascii300WithNull, buf256);
        var truncatedLen = truncated.Length;

        var allocBefore = GC.GetAllocatedBytesForCurrentThread();
        int len300;
        int len1024;
        using (var s300 = Utf16ScopedCString.FromUtf8Span(ascii300, buf256))
        {
            len300 = s300.Length;
        }

        using (var s1024 = Utf16ScopedCString.FromUtf8Span(ascii1024, buf256))
        {
            len1024 = s1024.Length;
        }

        var lenMalformed = RunMalformedHeapTranscode(malformedUtf8);
        var lenLargeMalformed = RunMalformedHeapTranscode(largeMalformedUtf8);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - allocBefore;

        // Assert
        Assert.Equal(300, truncatedLen);
        Assert.Equal(300, len300);
        Assert.Equal(1024, len1024);
        Assert.Equal(5, lenMalformed);
        Assert.Equal(4498, lenLargeMalformed);
        Assert.Equal(0L, allocated);
    }

    [Fact]
    public void FromUtf8Span_ModerateAndLargeDirectAndRemainderOver4096Bytes_DecodeExactNullTerminatedStrings()
    {
        // Arrange
        var moderateText = string.Concat(Enumerable.Repeat("Привет🚀Test_", 30));
        var moderateUtf8 = Encoding.UTF8.GetBytes(moderateText);

        var largeValid = Encoding.UTF8.GetBytes(new string('Я', 2500) + new string('a', 500));
        var largeInvalid = new byte[largeValid.Length + 1];
        largeValid.CopyTo(largeInvalid, 0);
        largeInvalid[^1] = 0xFF;
        var expectedLargeInvalid = Encoding.UTF8.GetString(largeInvalid);

        var largeRemainderAscii = new string('k', 6500);
        var largeRemainderUtf8 = Encoding.UTF8.GetBytes(largeRemainderAscii);
        var pinned2200 = new char[2200];

        // Act
        using var moderateDirect = Utf16ScopedCString.FromUtf8Span(moderateUtf8);
        using var moderateRemainder = Utf16ScopedCString.FromUtf8Span(moderateUtf8, stackalloc char[256]);
        using var largeDirect = Utf16ScopedCString.FromUtf8Span(largeInvalid);
        using var largeRemainder = Utf16ScopedCString.FromUtf8Span(largeRemainderUtf8, pinned2200);

        // Assert
        Assert.Equal(moderateText, moderateDirect.ToString());
        Assert.Equal('\0', moderateDirect.Pointer[moderateDirect.Length]);
        Assert.Equal(moderateText, moderateRemainder.ToString());
        Assert.Equal('\0', moderateRemainder.Pointer[moderateRemainder.Length]);

        Assert.Equal(expectedLargeInvalid, largeDirect.ToString());
        Assert.Equal('\0', largeDirect.Pointer[largeDirect.Length]);

        Assert.Equal(6500, largeRemainder.Length);
        Assert.Equal(largeRemainderAscii, largeRemainder.ToString());
        Assert.Equal('\0', largeRemainder.Pointer[largeRemainder.Length]);
    }

    [Fact]
    public void FromPointer_FromPointerLength_AndFromUtf16CString_CopyNullEmptyAndTerminatedContent()
    {
        // Arrange
        using var sourceBuf = ScopedBuffer.FromSpan("omega\0tail\0", stackalloc char[16]);
        var mut16 = Utf16CString.FromPointer(sourceBuf.Pointer);
        ReadOnlyUtf16CString ro16 = mut16;

        // Act
        using var fromNullPtr = Utf16ScopedCString.FromPointer(ReadOnlyPtr<char>.Null, stackalloc char[4]);
        using var fromNullMutC = Utf16ScopedCString.FromUtf16CString(Utf16CString.Null, stackalloc char[4]);
        using var fromNullRoC = Utf16ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, stackalloc char[4]);
        using var fromZeroNull = Utf16ScopedCString.FromPointerLength(ReadOnlyPtr<char>.Null, 0, stackalloc char[4]);
        using var fromPtrStack = Utf16ScopedCString.FromPointer(ro16.Pointer, stackalloc char[16]);
        using var fromPtrHeap = Utf16ScopedCString.FromPointer(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), stackalloc char[3]);
        using var fromMutC = Utf16ScopedCString.FromUtf16CString(mut16, stackalloc char[16]);
        using var fromRoC = Utf16ScopedCString.FromUtf16CString(ro16, stackalloc char[16]);
        using var fromLenEmbeddedNull = Utf16ScopedCString.FromPointerLength(ro16.Pointer, 10, stackalloc char[16]);
        using var fromLenSlice = Utf16ScopedCString.FromPointerLength(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), 3, stackalloc char[16]);

        // Assert
        Assert.False(fromNullPtr.IsNull);
        Assert.True(fromNullPtr.IsEmpty);
        Assert.False(fromNullMutC.IsNull);
        Assert.True(fromNullMutC.IsEmpty);
        Assert.False(fromNullRoC.IsNull);
        Assert.True(fromNullRoC.IsEmpty);
        Assert.False(fromZeroNull.IsNull);
        Assert.True(fromZeroNull.IsEmpty);
        Assert.Equal("omega", fromPtrStack.ToString());
        Assert.Equal("omega", fromPtrHeap.ToString());
        Assert.Equal("omega", fromMutC.ToString());
        Assert.Equal("omega", fromRoC.ToString());
        Assert.Equal("omega", fromLenEmbeddedNull.ToString());
        Assert.Equal("ome", fromLenSlice.ToString());
    }

    [Fact]
    public void FromPointerLength_NegativeLengthOrNullPointerWithPositiveLength_ThrowsExpectedException()
    {
        // Arrange
        var nullPtr = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16ScopedCString.FromPointerLength(nullPtr, -1));
        Assert.Throws<ArgumentNullException>(() => Utf16ScopedCString.FromPointerLength(nullPtr, 1));
    }

    [Fact]
    public void FromUtf8Pointer_FromUtf8PointerLength_AndFromUtf8CString_DecodeNullEmptyAndTerminatedUtf8()
    {
        // Arrange
        using var sourceBuf = ScopedBuffer.FromSpan("Мир!\0extra\0"u8, stackalloc byte[24]);
        var mut8 = Utf8CString.FromPointer(sourceBuf.Pointer);
        ReadOnlyUtf8CString ro8 = mut8;

        // Act
        using var fromNullPtr = Utf16ScopedCString.FromUtf8Pointer(ReadOnlyPtr<byte>.Null, stackalloc char[4]);
        using var fromNullMutC = Utf16ScopedCString.FromUtf8CString(Utf8CString.Null, stackalloc char[4]);
        using var fromNullRoC = Utf16ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, stackalloc char[4]);
        using var fromZeroNull = Utf16ScopedCString.FromUtf8PointerLength(ReadOnlyPtr<byte>.Null, 0, stackalloc char[4]);
        using var fromPtrStack = Utf16ScopedCString.FromUtf8Pointer(ro8.Pointer, stackalloc char[16]);
        using var fromPtrHeap = Utf16ScopedCString.FromUtf8Pointer(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), stackalloc char[3]);
        using var fromMutC = Utf16ScopedCString.FromUtf8CString(mut8, stackalloc char[16]);
        using var fromRoC = Utf16ScopedCString.FromUtf8CString(ro8, stackalloc char[16]);
        using var fromLenEmbeddedNull = Utf16ScopedCString.FromUtf8PointerLength(ro8.Pointer, 12, stackalloc char[16]);
        using var fromLenSlice = Utf16ScopedCString.FromUtf8PointerLength(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), 6, stackalloc char[16]);

        // Assert
        Assert.False(fromNullPtr.IsNull);
        Assert.True(fromNullPtr.IsEmpty);
        Assert.False(fromNullMutC.IsNull);
        Assert.True(fromNullMutC.IsEmpty);
        Assert.False(fromNullRoC.IsNull);
        Assert.True(fromNullRoC.IsEmpty);
        Assert.False(fromZeroNull.IsNull);
        Assert.True(fromZeroNull.IsEmpty);
        Assert.Equal("Мир!", fromPtrStack.ToString());
        Assert.Equal("Мир!", fromPtrHeap.ToString());
        Assert.Equal("Мир!", fromMutC.ToString());
        Assert.Equal("Мир!", fromRoC.ToString());
        Assert.Equal("Мир!", fromLenEmbeddedNull.ToString());
        Assert.Equal("Мир", fromLenSlice.ToString());
    }

    [Fact]
    public void FromUtf8PointerLength_NegativeLengthOrNullPointerWithPositiveLength_ThrowsExpectedException()
    {
        // Arrange
        var nullPtr = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16ScopedCString.FromUtf8PointerLength(nullPtr, -1));
        Assert.Throws<ArgumentNullException>(() => Utf16ScopedCString.FromUtf8PointerLength(nullPtr, 1));
    }

    [Fact]
    public void IndexersAndProjections_SpanViewPtrSpanAndToUtf8String_ReturnExpectedPayload()
    {
        // Arrange
        using var scoped = Utf16ScopedCString.FromString("abcde", stackalloc char[8]);

        // Act
        var first = scoped[0];
        var last = scoped[^1];
        var rangeView = scoped[1..^1];
        var fullSpan = scoped.AsReadOnlySpan();
        var tailSpan = scoped.AsReadOnlySpan(2);
        var sliceSpan = scoped.AsReadOnlySpan(1, 3);
        var fullView = scoped.AsReadOnlyView();
        var tailView = scoped.AsReadOnlyView(2);
        var sliceView = scoped.AsReadOnlyView(1, 3);
        var ptrSpan = scoped.AsReadOnlyPtrSpan();
        var utf8 = scoped.ToUtf8String();

        // Assert
        Assert.Equal('a', first);
        Assert.Equal('e', last);
        Assert.Equal("bcd", rangeView.ToString());
        Assert.True(fullSpan.SequenceEqual("abcde"));
        Assert.True(tailSpan.SequenceEqual("cde"));
        Assert.True(sliceSpan.SequenceEqual("bcd"));
        Assert.Equal("abcde", fullView.ToString());
        Assert.Equal("cde", tailView.ToString());
        Assert.Equal("bcd", sliceView.ToString());
        Assert.Equal((nuint)5, ptrSpan.Length);
        Assert.Equal((nint)scoped.Pointer, (nint)ptrSpan.Pointer);
        Assert.Equal(Utf8String.FromString("abcde"), utf8);
    }

    [Fact]
    public void Enumerators_DirectForeachEnumerateRunesAndEnumerateChars_IterateExpectedElements()
    {
        // Arrange
        using var scoped = Utf16ScopedCString.FromString("AЯ🚀", stackalloc char[16]);
        var directRunes = new List<Rune>();

        // Act
        foreach (var rune in scoped)
        {
            directRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(scoped.EnumerateRunes());
        var chars = CollectChars(scoped.EnumerateChars());

        // Assert
        Assert.Equal(ExpectedUnicodeRunes, directRunes);
        Assert.Equal(ExpectedUnicodeRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", chars);
    }

    [Fact]
    public void Equals_AndCompareTo_NullSameBufferAndDistinctBuffers_CoverAllBranches()
    {
        // Arrange
        Span<char> sharedBuf = stackalloc char[8];
        using var scopedAlpha1 = Utf16ScopedCString.FromString("Alpha", stackalloc char[8]);
        using var scopedAlpha2 = Utf16ScopedCString.FromString("Alpha", stackalloc char[8]);
        using var scopedBeta = Utf16ScopedCString.FromString("Beta", stackalloc char[8]);
        using var sharedShort = Utf16ScopedCString.FromString("ab", sharedBuf);
        using var sharedLong = Utf16ScopedCString.FromString("abcd", sharedBuf);
        var scopedNull = Utf16ScopedCString.Null;

        // Act
        var nullEqNull = scopedNull.Equals(scopedNull) && scopedNull.CompareTo(scopedNull) == 0;
        var nullVsAlpha = !scopedNull.Equals(scopedAlpha1) && !scopedAlpha1.Equals(scopedNull);
        var nullOrder = scopedNull.CompareTo(scopedAlpha1) < 0 && scopedAlpha1.CompareTo(scopedNull) > 0;
        var sameContent = GenericEquals(scopedAlpha1, scopedAlpha2) && GenericCompare(scopedAlpha1, scopedAlpha2) == 0;
        var diffContent = !GenericEquals(scopedAlpha1, scopedBeta) && GenericCompare(scopedAlpha1, scopedBeta) < 0;
        var samePtrDiffLenEq = sharedShort.Equals(sharedLong);
        var samePtrDiffLenCmp = sharedShort.CompareTo(sharedLong);

        // Assert
        Assert.True(nullEqNull);
        Assert.True(nullVsAlpha);
        Assert.True(nullOrder);
        Assert.True(sameContent);
        Assert.True(diffContent);
        Assert.False(samePtrDiffLenEq);
        Assert.True(samePtrDiffLenCmp < 0);
    }

    [Fact]
    public void Operators_ScopedSpanAndManagedString_CoverAllEqualityAndRelationalBranches()
    {
        // Arrange
        using var alpha1 = Utf16ScopedCString.FromString("Alpha", stackalloc char[8]);
        using var alpha2 = Utf16ScopedCString.FromString("Alpha", stackalloc char[8]);
        using var beta = Utf16ScopedCString.FromString("Beta", stackalloc char[8]);
        var scopedNull = Utf16ScopedCString.Null;
        var spanAlpha = "Alpha".AsSpan();
        string? nullStr = null;

        // Act
        var scopedOps =
            (scopedNull == Utf16ScopedCString.Null) &&
            !(scopedNull != Utf16ScopedCString.Null) &&
            (alpha1 == alpha2) &&
            !(alpha1 != alpha2) &&
            (alpha1 != beta) &&
            !(alpha1 == beta) &&
            (alpha1 < beta) &&
            (alpha1 <= beta) &&
            (alpha1 <= alpha2) &&
            (beta > alpha1) &&
            (beta >= alpha1) &&
            (alpha1 >= alpha2);

        var spanOps =
            (alpha1 == spanAlpha) &&
            !(alpha1 != spanAlpha) &&
            (spanAlpha == alpha1) &&
            !(spanAlpha != alpha1) &&
            (alpha1 != "Beta".AsSpan()) &&
            ("Beta".AsSpan() != alpha1) &&
            !(scopedNull == ReadOnlySpan<char>.Empty);

        var stringOps =
            (alpha1 == "Alpha") &&
            !(alpha1 != "Alpha") &&
            ("Alpha" == alpha1) &&
            !("Alpha" != alpha1) &&
            (alpha1 != "Beta") &&
            ("Beta" != alpha1) &&
            (scopedNull == nullStr) &&
            (nullStr == scopedNull) &&
            !(scopedNull != nullStr) &&
            !(alpha1 == nullStr) &&
            !(scopedNull == string.Empty);

        // Assert
        Assert.True(scopedOps);
        Assert.True(spanOps);
        Assert.True(stringOps);
    }

    [Fact]
    public void Formatting_TryFormatFormattableInterfacesAndAllowsRefStructDispatch_FormatUnicode()
    {
        // Arrange
        using var scoped = Utf16ScopedCString.FromString("AЯ🚀", stackalloc char[16]);
        Span<char> charBuf = stackalloc char[8];
        Span<byte> byteBuf = stackalloc byte[16];

        // Act
        var charOk = scoped.TryFormat(charBuf, out var cw);
        var charFail = scoped.TryFormat(charBuf[..2], out var cwFail);
        var utf8Ok = scoped.TryFormat(byteBuf, out var bw);
        var utf8Fail = scoped.TryFormat(byteBuf[..5], out var bwFail);
        var formattableStr = FormatViaFormattable(scoped);
        var spanFormattableOk = TryFormatViaSpanFormattable(scoped, charBuf, out var scw);
        var utf8FormattableOk = TryFormatViaUtf8SpanFormattable(scoped, byteBuf, out var sbw);

        // Assert
        Assert.True(charOk);
        Assert.Equal(4, cw);
        Assert.True(charBuf[..cw].SequenceEqual("AЯ🚀"));
        Assert.False(charFail);
        Assert.Equal(0, cwFail);
        Assert.True(utf8Ok);
        Assert.Equal(7, bw);
        Assert.True(byteBuf[..bw].SequenceEqual("AЯ🚀"u8));
        Assert.False(utf8Fail);
        Assert.Equal(0, bwFail);
        Assert.Equal("AЯ🚀", formattableStr);
        Assert.True(spanFormattableOk);
        Assert.Equal(4, scw);
        Assert.True(utf8FormattableOk);
        Assert.Equal(7, sbw);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupportedException()
    {
        // Arrange
        const string input = "test";

        // Act & Assert
        Assert.Throws<NotSupportedException>(static () =>
        {
            using var scoped = Utf16ScopedCString.FromString(input, stackalloc char[8]);
            _ = scoped.Equals(null);
        });
        Assert.Throws<NotSupportedException>(static () =>
        {
            using var scoped = Utf16ScopedCString.FromString(input, stackalloc char[8]);
            _ = scoped.GetHashCode();
        });
    }

    [Fact]
    public void Dispose_HeapAllocated_ClearsStateAndPreventsDoubleFree()
    {
        // Arrange
        var scoped = Utf16ScopedCString.FromString("heapAllocatedString");

        // Act
        scoped.Dispose();
        var lengthAfterFirst = scoped.Length;
        var isEmptyAfterFirst = scoped.IsEmpty;
        var isNullAfterFirst = scoped.IsNull;
        var cstrAfterFirst = scoped.AsCString();
        scoped.Dispose();

        // Assert
        Assert.Equal(0, lengthAfterFirst);
        Assert.True(isEmptyAfterFirst);
        Assert.True(isNullAfterFirst);
        Assert.True(cstrAfterFirst.IsNull);
        Assert.Equal(0, (nint)scoped.Pointer);
    }
}
