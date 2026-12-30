using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe class Utf8ScopedCStringTests
{
    private static List<Rune> CollectRunes(Utf8RuneEnumerator enumerator)
    {
        var runes = new List<Rune>();
        foreach (var rune in enumerator)
        {
            runes.Add(rune);
        }

        return runes;
    }

    private static string CollectChars(Utf8CharEnumerator enumerator)
    {
        var builder = new StringBuilder();
        foreach (var ch in enumerator)
        {
            builder.Append(ch);
        }

        return builder.ToString();
    }

    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, allows ref struct => left.Equals(right);

    private static int GenericCompare<T>(T left, T right)
        where T : IComparable<T>, allows ref struct => left.CompareTo(right);

    private static string FormatWithIFormattable<T>(T value)
        where T : IFormattable, allows ref struct => value.ToString("G", CultureInfo.InvariantCulture);

    private static bool TryFormatWithISpanFormattable<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, "G", CultureInfo.InvariantCulture);

    private static bool TryFormatWithIUtf8SpanFormattable<T>(T value, Span<byte> utf8Destination, out int bytesWritten)
        where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(utf8Destination, out bytesWritten, "G", CultureInfo.InvariantCulture);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int Length256, int Length1024, int LengthCyrillic, int LengthBrokenStack, int LengthBrokenHeap, int LengthLargeBroken) MeasureZeroGcOverflowTranscodes(
        string ascii256,
        string ascii1024,
        string cyrillic160,
        string slicedSurrogate,
        string largeBrokenUtf16)
    {
        Span<byte> buffer256 = stackalloc byte[256];
        Span<byte> buffer16 = stackalloc byte[16];

        using var s256 = Utf8ScopedCString.FromString(ascii256, buffer256);
        using var s1024 = Utf8ScopedCString.FromString(ascii1024, buffer256);
        using var sCyrillic = Utf8ScopedCString.FromString(cyrillic160, buffer256);
        using var sBrokenStack = Utf8ScopedCString.FromString(slicedSurrogate, buffer16);
        using var sBrokenHeap = Utf8ScopedCString.FromString(slicedSurrogate);
        using var sLargeBroken = Utf8ScopedCString.FromString(largeBrokenUtf16);

        return (s256.Length, s1024.Length, sCyrillic.Length, sBrokenStack.Length, sBrokenHeap.Length, sLargeBroken.Length);
    }

    [Fact]
    public void Null_AndDefault_ReportNullAndEmptyStateAndDisposeSafely()
    {
        // Arrange & Act
        Utf8ScopedCString defaultValue = default;
        var nullValue = Utf8ScopedCString.Null;
        var isNull = defaultValue.IsNull;
        var isEmpty = defaultValue.IsEmpty;
        var length = defaultValue.Length;
        var text = defaultValue.ToString();
        var asCStringIsNull = defaultValue.AsCString().IsNull;
        var equalsNull = defaultValue == nullValue;
        defaultValue.Dispose();

        // Assert
        Assert.True(isNull);
        Assert.True(isEmpty);
        Assert.Equal(0, length);
        Assert.Equal(string.Empty, text);
        Assert.True(asCStringIsNull);
        Assert.True(equalsNull);
    }

    [Fact]
    public void FromString_FittingInPinnedBuffer_UsesCallerBufferWithoutHeapFallback()
    {
        // Arrange
        Span<byte> buffer = stackalloc byte[6];

        // Act
        nint expectedPointer;
        nint actualPointer;
        byte terminator;
        int length;
        string decoded;
        fixed (byte* pBuffer = buffer)
        {
            expectedPointer = (nint)pBuffer;
            using var scoped = Utf8ScopedCString.FromString("hello", buffer);
            actualPointer = (nint)scoped.Pointer;
            terminator = pBuffer[5];
            length = scoped.Length;
            decoded = scoped.ToString();
        }

        // Assert
        Assert.Equal(expectedPointer, actualPointer);
        Assert.Equal((byte)0, terminator);
        Assert.Equal(5, length);
        Assert.Equal("hello", decoded);
    }

    [Fact]
    public void FromString_BufferTooSmallByOneByte_FallsBackToNativeHeap()
    {
        // Arrange
        Span<byte> buffer = stackalloc byte[5];

        // Act
        nint stackPointer;
        nint actualPointer;
        int length;
        string decoded;
        fixed (byte* pBuffer = buffer)
        {
            stackPointer = (nint)pBuffer;
            using var scoped = Utf8ScopedCString.FromString("hello", buffer);
            actualPointer = (nint)scoped.Pointer;
            length = scoped.Length;
            decoded = scoped.ToString();
        }

        // Assert
        Assert.NotEqual(stackPointer, actualPointer);
        Assert.NotEqual(0, actualPointer);
        Assert.Equal(5, length);
        Assert.Equal("hello", decoded);
    }

    [Fact]
    public void FromString_EmbeddedNullBeforeLongTail_TruncatesFirstAndFitsInSmallStackBuffer()
    {
        // Arrange
        var longStringWithEmbeddedNull = "ab\0" + new string('x', 1000);
        Span<byte> buffer = stackalloc byte[8];

        // Act
        nint stackPointer;
        nint actualPointer;
        int length;
        string decoded;
        fixed (byte* pBuffer = buffer)
        {
            stackPointer = (nint)pBuffer;
            using var scoped = Utf8ScopedCString.FromString(longStringWithEmbeddedNull, buffer);
            actualPointer = (nint)scoped.Pointer;
            length = scoped.Length;
            decoded = scoped.ToString();
        }

        // Assert
        Assert.Equal(stackPointer, actualPointer);
        Assert.Equal(2, length);
        Assert.Equal("ab", decoded);
    }

    [Fact]
    public void FromUtf16Span_EmptyIntoSingleByteStackBufferAndDefaultBuffer_ProducesEmptyNullTerminatedStrings()
    {
        // Arrange
        Span<byte> singleByteBuffer = stackalloc byte[1];
        singleByteBuffer[0] = 0xFF;

        // Act
        nint stackAddress;
        nint stackScopedAddress;
        byte stackTerminator;
        fixed (byte* pSingle = singleByteBuffer)
        {
            stackAddress = (nint)pSingle;
            using var stackEmpty = Utf8ScopedCString.FromUtf16Span(ReadOnlySpan<char>.Empty, singleByteBuffer);
            stackScopedAddress = (nint)stackEmpty.Pointer;
            stackTerminator = pSingle[0];
        }

        using var nativeEmpty = Utf8ScopedCString.FromUtf16Span(ReadOnlySpan<char>.Empty);
        var nativeIsNull = nativeEmpty.IsNull;
        var nativeIsEmpty = nativeEmpty.IsEmpty;
        var nativeTerminator = nativeEmpty.Pointer[0];

        // Assert
        Assert.Equal(stackAddress, stackScopedAddress);
        Assert.Equal((byte)0, stackTerminator);
        Assert.False(nativeIsNull);
        Assert.True(nativeIsEmpty);
        Assert.Equal((byte)0, nativeTerminator);
    }

    [Fact]
    public void FromString_SurrogatePairsAndLoneSurrogates_FitOnStackOrFallbackViaRemainderPath()
    {
        // Arrange
        const string emojis = "\U0001F680\U0001F525";
        const string loneSurrogates = "a\uD800b\uDC00c";
        var expectedLoneBytes = Encoding.UTF8.GetBytes(loneSurrogates);
        Span<byte> emojiFitBuffer = stackalloc byte[9];
        Span<byte> emojiRemainderBuffer = stackalloc byte[8];
        Span<byte> loneFitBuffer = stackalloc byte[10];
        Span<byte> loneRemainderBuffer = stackalloc byte[7];

        // Act
        bool emojiFitUsedStack;
        bool emojiOverflowUsedHeap;
        bool loneFitUsedStack;
        bool loneOverflowUsedHeap;
        bool loneBytesMatch;
        fixed (byte* pEmojiFit = emojiFitBuffer, pEmojiRem = emojiRemainderBuffer, pLoneFit = loneFitBuffer, pLoneRem = loneRemainderBuffer)
        {
            using var emojiFit = Utf8ScopedCString.FromString(emojis, emojiFitBuffer);
            using var emojiOverflow = Utf8ScopedCString.FromString(emojis, emojiRemainderBuffer);
            using var loneFit = Utf8ScopedCString.FromString(loneSurrogates, loneFitBuffer);
            using var loneOverflow = Utf8ScopedCString.FromString(loneSurrogates, loneRemainderBuffer);

            emojiFitUsedStack = (nint)emojiFit.Pointer == (nint)pEmojiFit && emojiFit.ToString() == emojis;
            emojiOverflowUsedHeap = (nint)emojiOverflow.Pointer != (nint)pEmojiRem && emojiOverflow.ToString() == emojis;
            loneFitUsedStack = (nint)loneFit.Pointer == (nint)pLoneFit && loneFit.AsReadOnlySpan().SequenceEqual(expectedLoneBytes);
            loneOverflowUsedHeap = (nint)loneOverflow.Pointer != (nint)pLoneRem;
            loneBytesMatch = loneOverflow.AsReadOnlySpan().SequenceEqual(expectedLoneBytes);
        }

        // Assert
        Assert.True(emojiFitUsedStack);
        Assert.True(emojiOverflowUsedHeap);
        Assert.True(loneFitUsedStack);
        Assert.True(loneOverflowUsedHeap);
        Assert.True(loneBytesMatch);
    }

    [Fact]
    public void FromString_ModerateAndLargeUnicodeInputs_CoverSinglePassAndTwoPassDirectAndRemainderAllocations()
    {
        // Arrange
        var moderateMixed = string.Concat(Enumerable.Repeat("Привет🚀Test_", 40));
        var expectedModerateUtf8 = Encoding.UTF8.GetBytes(moderateMixed);
        var largeMixed = new string('Я', 4200) + "\uD800" + new string('z', 900);
        var expectedLargeUtf8 = Encoding.UTF8.GetBytes(largeMixed);
        var largeThreeByteExpansion = new string('€', 8500);
        var expectedThreeByteUtf8 = Encoding.UTF8.GetBytes(largeThreeByteExpansion);
        var partialPinnedBufferForLargeRemainder = new byte[9000];

        // Act
        using var moderateDirect = Utf8ScopedCString.FromString(moderateMixed);
        using var moderateRemainder = Utf8ScopedCString.FromString(moderateMixed, stackalloc byte[600]);
        using var largeDirect = Utf8ScopedCString.FromString(largeMixed);
        using var largeRemainder = Utf8ScopedCString.FromString(largeThreeByteExpansion, partialPinnedBufferForLargeRemainder);

        // Assert
        Assert.True(moderateDirect.AsReadOnlySpan().SequenceEqual(expectedModerateUtf8));
        Assert.Equal((byte)0, moderateDirect.Pointer[moderateDirect.Length]);
        Assert.True(moderateRemainder.AsReadOnlySpan().SequenceEqual(expectedModerateUtf8));
        Assert.Equal((byte)0, moderateRemainder.Pointer[moderateRemainder.Length]);
        Assert.True(largeDirect.AsReadOnlySpan().SequenceEqual(expectedLargeUtf8));
        Assert.Equal((byte)0, largeDirect.Pointer[largeDirect.Length]);
        Assert.True(largeRemainder.AsReadOnlySpan().SequenceEqual(expectedThreeByteUtf8));
        Assert.Equal((byte)0, largeRemainder.Pointer[largeRemainder.Length]);
    }

    [Fact]
    public void FromString_OverflowAndBrokenSurrogatePaths_PerformZeroManagedHeapAllocations()
    {
        // Arrange
        var ascii256 = new string('a', 256);
        var ascii1024 = new string('b', 1024);
        var cyrillic160 = new string('ж', 160);
        const string slicedSurrogate = "hello_world_123456789012\uD83D\0\uDE80_tail";
        var largeBrokenUtf16 = new string('Я', 4200) + "\uD83D" + new string('z', 200);
        for (var i = 0; i < 16; i++)
        {
            _ = MeasureZeroGcOverflowTranscodes(ascii256, ascii1024, cyrillic160, slicedSurrogate, largeBrokenUtf16);
        }

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var lengths = MeasureZeroGcOverflowTranscodes(ascii256, ascii1024, cyrillic160, slicedSurrogate, largeBrokenUtf16);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Assert
        Assert.Equal(256, lengths.Length256);
        Assert.Equal(1024, lengths.Length1024);
        Assert.Equal(320, lengths.LengthCyrillic);
        Assert.Equal(27, lengths.LengthBrokenStack);
        Assert.Equal(27, lengths.LengthBrokenHeap);
        Assert.Equal(4200 * 2 + 3 + 200, lengths.LengthLargeBroken);
        Assert.Equal(0L, allocatedBytes);
    }

    [Fact]
    public void FromUtf8Span_StackFitHeapFallbackAndEmbeddedNull_CopyAndTerminateCorrectly()
    {
        // Arrange
        var inputWithNull = "hello\0world"u8;
        Span<byte> fitBuffer = stackalloc byte[10];
        Span<byte> smallBuffer = stackalloc byte[4];

        // Act
        bool fitUsedStack;
        bool smallUsedHeap;
        string fitText;
        string heapText;
        fixed (byte* pFit = fitBuffer, pSmall = smallBuffer)
        {
            using var scopedFit = Utf8ScopedCString.FromUtf8Span(inputWithNull, fitBuffer);
            using var scopedHeap = Utf8ScopedCString.FromUtf8Span(inputWithNull, smallBuffer);
            fitUsedStack = (nint)scopedFit.Pointer == (nint)pFit && pFit[5] == 0;
            smallUsedHeap = (nint)scopedHeap.Pointer != (nint)pSmall && !scopedHeap.IsNull;
            fitText = scopedFit.ToString();
            heapText = scopedHeap.ToString();
        }

        using var scopedDefaultBuf = Utf8ScopedCString.FromUtf8Span("abc"u8);
        var defaultBufText = scopedDefaultBuf.ToString();

        // Assert
        Assert.True(fitUsedStack);
        Assert.True(smallUsedHeap);
        Assert.Equal("hello", fitText);
        Assert.Equal("hello", heapText);
        Assert.Equal("abc", defaultBufText);
    }

    [Fact]
    public void PointerAndCStringFactories_NullAndZeroLengthInputs_ProduceNonNullEmptyTerminatedStrings()
    {
        // Arrange
        Span<byte> buf1 = stackalloc byte[4];
        Span<byte> buf2 = stackalloc byte[4];
        Span<byte> buf3 = stackalloc byte[4];
        Span<byte> buf4 = stackalloc byte[4];
        Span<byte> buf5 = stackalloc byte[4];
        Span<byte> buf6 = stackalloc byte[4];
        Span<byte> buf7 = stackalloc byte[4];
        Span<byte> buf8 = stackalloc byte[4];
        Span<byte> buf9 = stackalloc byte[4];

        // Act
        using var fromNullStr = Utf8ScopedCString.FromString(null, buf1);
        using var fromNullPtr = Utf8ScopedCString.FromPointer(ReadOnlyPtr<byte>.Null, buf2);
        using var fromNullMutC = Utf8ScopedCString.FromUtf8CString(Utf8CString.Null, buf3);
        using var fromNullRoC = Utf8ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, buf4);
        using var fromNullWPtr = Utf8ScopedCString.FromUtf16Pointer(ReadOnlyPtr<char>.Null, buf5);
        using var fromNullWMutC = Utf8ScopedCString.FromUtf16CString(Utf16CString.Null, buf6);
        using var fromNullWRoC = Utf8ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, buf7);
        using var fromZeroPtr8 = Utf8ScopedCString.FromPointerLength(ReadOnlyPtr<byte>.Null, 0, buf8);
        using var fromZeroPtr16 = Utf8ScopedCString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0, buf9);

        // Assert
        Assert.True(!fromNullStr.IsNull && fromNullStr.IsEmpty);
        Assert.True(!fromNullPtr.IsNull && fromNullPtr.IsEmpty);
        Assert.True(!fromNullMutC.IsNull && fromNullMutC.IsEmpty);
        Assert.True(!fromNullRoC.IsNull && fromNullRoC.IsEmpty);
        Assert.True(!fromNullWPtr.IsNull && fromNullWPtr.IsEmpty);
        Assert.True(!fromNullWMutC.IsNull && fromNullWMutC.IsEmpty);
        Assert.True(!fromNullWRoC.IsNull && fromNullWRoC.IsEmpty);
        Assert.True(!fromZeroPtr8.IsNull && fromZeroPtr8.IsEmpty);
        Assert.True(!fromZeroPtr16.IsNull && fromZeroPtr16.IsEmpty);
    }

    [Fact]
    public void FromPointerLength_InvalidArguments_ThrowExpectedExceptions()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8ScopedCString.FromPointerLength(nullPointer, -1));
        Assert.Throws<ArgumentNullException>(() => Utf8ScopedCString.FromPointerLength(nullPointer, 1));
    }

    [Fact]
    public void FromUtf16PointerLength_InvalidArguments_ThrowExpectedExceptions()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8ScopedCString.FromUtf16PointerLength(nullPointer, -1));
        Assert.Throws<ArgumentNullException>(() => Utf8ScopedCString.FromUtf16PointerLength(nullPointer, 1));
    }

    [Fact]
    public void PointerAndCStringFactories_ValidUtf8AndUtf16Sources_CopyAndTranscodeCorrectly()
    {
        // Arrange
        using var utf8Source = ScopedBuffer.FromSpan("alpha\0tail\0"u8, stackalloc byte[16]);
        var mut8 = Utf8CString.FromPointer(utf8Source.Pointer);
        ReadOnlyUtf8CString ro8 = mut8;
        using var utf16Source = ScopedBuffer.FromSpan("Мир!\0extra\0", stackalloc char[16]);
        var mut16 = Utf16CString.FromPointer(utf16Source.Pointer);
        ReadOnlyUtf16CString ro16 = mut16;

        // Act
        using var fromPtr8 = Utf8ScopedCString.FromPointer(ro8.Pointer, stackalloc byte[16]);
        using var fromHeap8 = Utf8ScopedCString.FromPointer(((ReadOnlyPtr)ro8.Pointer).Cast<byte>(), stackalloc byte[3]);
        using var fromMutC8 = Utf8ScopedCString.FromUtf8CString(mut8, stackalloc byte[16]);
        using var fromRoC8 = Utf8ScopedCString.FromUtf8CString(ro8, stackalloc byte[16]);
        using var fromLen8 = Utf8ScopedCString.FromPointerLength(ro8.Pointer, 10, stackalloc byte[16]);
        using var fromZeroValid8 = Utf8ScopedCString.FromPointerLength(ro8.Pointer, 0, stackalloc byte[4]);
        using var fromPtr16 = Utf8ScopedCString.FromUtf16Pointer(ro16.Pointer, stackalloc byte[16]);
        using var fromHeap16 = Utf8ScopedCString.FromUtf16Pointer(((ReadOnlyPtr)ro16.Pointer).Cast<char>(), stackalloc byte[4]);
        using var fromMutC16 = Utf8ScopedCString.FromUtf16CString(mut16, stackalloc byte[16]);
        using var fromRoC16 = Utf8ScopedCString.FromUtf16CString(ro16, stackalloc byte[16]);
        using var fromLen16 = Utf8ScopedCString.FromUtf16PointerLength(ro16.Pointer, 10, stackalloc byte[16]);
        using var fromZeroValid16 = Utf8ScopedCString.FromUtf16PointerLength(ro16.Pointer, 0, stackalloc byte[4]);

        // Assert
        Assert.Equal("alpha", fromPtr8.ToString());
        Assert.Equal("alpha", fromHeap8.ToString());
        Assert.Equal("alpha", fromMutC8.ToString());
        Assert.Equal("alpha", fromRoC8.ToString());
        Assert.Equal("alpha", fromLen8.ToString());
        Assert.True(fromZeroValid8.IsEmpty);
        Assert.Equal("Мир!", fromPtr16.ToString());
        Assert.Equal("Мир!", fromHeap16.ToString());
        Assert.Equal("Мир!", fromMutC16.ToString());
        Assert.Equal("Мир!", fromRoC16.ToString());
        Assert.Equal("Мир!", fromLen16.ToString());
        Assert.True(fromZeroValid16.IsEmpty);
    }

    [Fact]
    public void Dispose_HeapAllocatedInstance_ClearsStateAndPreventsDoubleFree()
    {
        // Arrange
        var scoped = Utf8ScopedCString.FromString("heapAllocatedString");

        // Act
        scoped.Dispose();
        var lengthAfterFirstDispose = scoped.Length;
        var isNullAfterFirstDispose = scoped.IsNull;
        var isEmptyAfterFirstDispose = scoped.IsEmpty;
        scoped.Dispose();

        // Assert
        Assert.Equal(0, lengthAfterFirstDispose);
        Assert.True(isNullAfterFirstDispose);
        Assert.True(isEmptyAfterFirstDispose);
        Assert.True(scoped.AsCString().IsNull);
    }

    [Fact]
    public void EqualsObject_AndGetHashCode_ThrowNotSupportedException()
    {
        // Arrange
        byte[] source = [(byte)'t', (byte)'e', (byte)'s', (byte)'t'];

        // Act & Assert
        Assert.Throws<NotSupportedException>(() =>
        {
            using var scoped = Utf8ScopedCString.FromUtf8Span(source);
            _ = scoped.Equals((object?)null);
        });
        Assert.Throws<NotSupportedException>(() =>
        {
            using var scoped = Utf8ScopedCString.FromUtf8Span(source);
            _ = scoped.GetHashCode();
        });
    }

    [Fact]
    public void Indexers_Projections_AndEnumerators_ExposePayloadCorrectly()
    {
        // Arrange
        using var scoped = Utf8ScopedCString.FromString("AЯ🚀", stackalloc byte[16]);
        Rune[] expectedRunes = [new('A'), new('Я'), new(0x1F680)];

        // Act
        var first = scoped[0];
        var last = scoped[^1];
        var slicedRange = scoped[1..3];
        var fullSpan = scoped.AsReadOnlySpan();
        var startSpan = scoped.AsReadOnlySpan(1);
        var subSpan = scoped.AsReadOnlySpan(1, 2);
        var fullView = scoped.AsReadOnlyView();
        var startView = scoped.AsReadOnlyView(1);
        var subView = scoped.AsReadOnlyView(1, 2);
        var ptrSpan = scoped.AsReadOnlyPtrSpan();
        var managedCopy = scoped.ToUtf8String();
        var foreachRunes = new List<Rune>();
        foreach (var rune in scoped)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(scoped.EnumerateRunes());
        var decodedChars = CollectChars(scoped.EnumerateChars());

        // Assert
        Assert.Equal((byte)'A', first);
        Assert.Equal(0x80, last);
        Assert.Equal("Я", slicedRange.ToString());
        Assert.Equal(7, fullSpan.Length);
        Assert.Equal(6, startSpan.Length);
        Assert.Equal("Я", Encoding.UTF8.GetString(subSpan));
        Assert.Equal("AЯ🚀", fullView.ToString());
        Assert.Equal("Я🚀", startView.ToString());
        Assert.Equal("Я", subView.ToString());
        Assert.Equal((nuint)7, ptrSpan.Length);
        Assert.Equal("AЯ🚀", managedCopy.ToString());
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", decodedChars);
    }

    [Fact]
    public void Equals_AndEqualityOperators_CompareScopedStringsAndReadOnlySpans()
    {
        // Arrange
        using var alpha1 = Utf8ScopedCString.FromString("Alpha", stackalloc byte[16]);
        using var alpha2 = Utf8ScopedCString.FromString("Alpha", stackalloc byte[16]);
        using var beta = Utf8ScopedCString.FromString("Beta", stackalloc byte[16]);
        using var empty = Utf8ScopedCString.FromString(string.Empty, stackalloc byte[4]);
        var null1 = Utf8ScopedCString.Null;
        var null2 = Utf8ScopedCString.Null;

        // Act
        var eqSelf = GenericEquals(alpha1, alpha1);
        var eqCopy = GenericEquals(alpha1, alpha2);
        var eqDiff = GenericEquals(alpha1, beta);
        var eqBothNull = GenericEquals(null1, null2);
        var eqNullVsEmpty = GenericEquals(null1, empty);
        var eqEmptyVsNull = GenericEquals(empty, null1);
        var opEqNulls = null1 == null2;
        var opNeqNulls = null1 != null2;
        var opEqNullEmpty = null1 == empty;
        var opEqSame = alpha1 == alpha2;
        var opNeqSame = alpha1 != alpha2;
        var opNeqDiff = alpha1 != beta;
        var opEqRightSpan = alpha1 == "Alpha"u8;
        var opNeqRightSpan = alpha1 != "Alpha"u8;
        var opEqLeftSpan = "Alpha"u8 == alpha1;
        var opNeqLeftSpan = "Alpha"u8 != alpha1;
        var opNullEqEmptySpan = null1 == ReadOnlySpan<byte>.Empty;
        var opEmptySpanNeqNull = ReadOnlySpan<byte>.Empty != null1;

        // Assert
        Assert.True(eqSelf);
        Assert.True(eqCopy);
        Assert.False(eqDiff);
        Assert.True(eqBothNull);
        Assert.False(eqNullVsEmpty);
        Assert.False(eqEmptyVsNull);
        Assert.True(opEqNulls);
        Assert.False(opNeqNulls);
        Assert.False(opEqNullEmpty);
        Assert.True(opEqSame);
        Assert.False(opNeqSame);
        Assert.True(opNeqDiff);
        Assert.True(opEqRightSpan);
        Assert.False(opNeqRightSpan);
        Assert.True(opEqLeftSpan);
        Assert.False(opNeqLeftSpan);
        Assert.False(opNullEqEmptySpan);
        Assert.True(opEmptySpanNeqNull);
    }

    [Fact]
    public void CompareTo_AndRelationalOperators_OrderNullEmptyAndNonEmptyInstances()
    {
        // Arrange
        using var alpha1 = Utf8ScopedCString.FromString("Alpha", stackalloc byte[16]);
        using var alpha2 = Utf8ScopedCString.FromString("Alpha", stackalloc byte[16]);
        using var beta = Utf8ScopedCString.FromString("Beta", stackalloc byte[16]);
        using var empty = Utf8ScopedCString.FromString(string.Empty, stackalloc byte[4]);
        var null1 = Utf8ScopedCString.Null;
        var null2 = Utf8ScopedCString.Null;

        // Act
        var cmpBothNull = GenericCompare(null1, null2);
        var cmpSame = GenericCompare(alpha1, alpha1);
        var cmpNullVsEmpty = GenericCompare(null1, empty);
        var cmpEmptyVsNull = GenericCompare(empty, null1);
        var cmpAlphaVsBeta = GenericCompare(alpha1, beta);
        var cmpBetaVsAlpha = GenericCompare(beta, alpha1);
        var ltNullEmpty = null1 < empty;
        var ltAlphaBeta = alpha1 < beta;
        var lteAlphaBeta = alpha1 <= beta;
        var lteAlphaSame = alpha1 <= alpha2;
        var gtBetaAlpha = beta > alpha1;
        var gteBetaAlpha = beta >= alpha1;
        var gteAlphaSame = alpha1 >= alpha2;

        // Assert
        Assert.Equal(0, cmpBothNull);
        Assert.Equal(0, cmpSame);
        Assert.True(cmpNullVsEmpty < 0);
        Assert.True(cmpEmptyVsNull > 0);
        Assert.True(cmpAlphaVsBeta < 0);
        Assert.True(cmpBetaVsAlpha > 0);
        Assert.True(ltNullEmpty);
        Assert.True(ltAlphaBeta);
        Assert.True(lteAlphaBeta);
        Assert.True(lteAlphaSame);
        Assert.True(gtBetaAlpha);
        Assert.True(gteBetaAlpha);
        Assert.True(gteAlphaSame);
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatUtf16AndUtf8()
    {
        // Arrange
        using var sample = Utf8ScopedCString.FromString("AЯ🚀", stackalloc byte[16]);
        Span<char> charBuffer = stackalloc char[8];
        Span<byte> utf8Buffer = stackalloc byte[32];

        // Act
        var directCharsOk = sample.TryFormat(charBuffer, out var charsWritten);
        var directCharsFail = sample.TryFormat(charBuffer[..2], out _);
        var directUtf8Ok = sample.TryFormat(utf8Buffer, out var bytesWritten);
        var directUtf8Fail = sample.TryFormat(utf8Buffer[..5], out _);
        var formattableText = FormatWithIFormattable(sample);
        var spanFormattableOk = TryFormatWithISpanFormattable(sample, charBuffer, out var spanCharsWritten);
        var utf8FormattableOk = TryFormatWithIUtf8SpanFormattable(sample, utf8Buffer, out var spanBytesWritten);
        var interpolatedUtf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"[{sample.AsReadOnlyView()}]", out var interpolatedWritten);

        // Assert
        Assert.True(directCharsOk);
        Assert.Equal(4, charsWritten);
        Assert.False(directCharsFail);
        Assert.True(directUtf8Ok);
        Assert.Equal(7, bytesWritten);
        Assert.False(directUtf8Fail);
        Assert.Equal("AЯ🚀", formattableText);
        Assert.True(spanFormattableOk);
        Assert.Equal(4, spanCharsWritten);
        Assert.True(utf8FormattableOk);
        Assert.Equal(7, spanBytesWritten);
        Assert.True(interpolatedUtf8Ok);
        Assert.True(utf8Buffer[..interpolatedWritten].SequenceEqual("[AЯ🚀]"u8));
    }
}
