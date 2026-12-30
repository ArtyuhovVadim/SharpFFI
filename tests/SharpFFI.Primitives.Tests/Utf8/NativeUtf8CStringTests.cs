using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe class NativeUtf8CStringTests
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void AllocateAndAbandonInstance() => _ = NativeUtf8CString.FromString("finalizerTest");

    private static bool AreOrderedViaOperators<T>(T smaller, T larger, T equalToSmaller)
        where T : IComparisonOperators<T, T, bool>
        => smaller < larger
            && smaller <= larger
            && smaller <= equalToSmaller
            && larger > smaller
            && larger >= smaller
            && equalToSmaller >= smaller
            && smaller == equalToSmaller
            && smaller != larger;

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

    private static string FormatWithIFormattable<T>(T value)
        where T : IFormattable => value.ToString("G", CultureInfo.InvariantCulture);

    private static bool TryFormatWithISpanFormattable<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable => value.TryFormat(destination, out charsWritten, "G", CultureInfo.InvariantCulture);

    private static bool TryFormatWithIUtf8SpanFormattable<T>(T value, Span<byte> utf8Destination, out int bytesWritten)
        where T : IUtf8SpanFormattable => value.TryFormat(utf8Destination, out bytesWritten, "G", CultureInfo.InvariantCulture);

    private static T ParseWithIParsable<T>(string text)
        where T : IParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseWithIParsable<T>(string? text, out T? result)
        where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseWithISpanParsable<T>(ReadOnlySpan<char> text)
        where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseWithISpanParsable<T>(ReadOnlySpan<char> text, out T? result)
        where T : ISpanParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text)
        where T : IUtf8SpanParsable<T> => T.Parse(utf8Text, CultureInfo.InvariantCulture);

    private static bool TryParseWithIUtf8SpanParsable<T>(ReadOnlySpan<byte> utf8Text, out T? result)
        where T : IUtf8SpanParsable<T> => T.TryParse(utf8Text, CultureInfo.InvariantCulture, out result);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int TranscodeBrokenSurrogateToNative(string input)
    {
        using var native = NativeUtf8CString.FromString(input);
        return native.Length;
    }

    [Fact]
    public void FromString_Null_AllocatesEmptyNullTerminatedString()
    {
        // Arrange
        string? input = null;

        // Act
        using var native = NativeUtf8CString.FromString(input);

        // Assert
        Assert.Equal(0, native.Length);
        Assert.True(native.IsEmpty);
        Assert.False(native.IsDisposed);
        Assert.Equal(string.Empty, native.ToString());
        Assert.False(native.Pointer.IsNull);
        Assert.Equal((byte)0, native.Pointer[0]);
    }

    [Fact]
    public void FromString_FromUtf16Span_AndFromUtf8Span_EmptyInputs_AllocateSingleNullTerminator()
    {
        // Arrange & Act
        using var fromEmptyString = NativeUtf8CString.FromString(string.Empty);
        using var fromEmptyUtf16 = NativeUtf8CString.FromUtf16Span(ReadOnlySpan<char>.Empty);
        using var fromEmptyUtf8 = NativeUtf8CString.FromUtf8Span(ReadOnlySpan<byte>.Empty);

        // Assert
        Assert.Equal(0, fromEmptyString.Length);
        Assert.True(fromEmptyString.IsEmpty);
        Assert.Equal((byte)0, fromEmptyString.AsCString().Pointer[0]);
        Assert.Equal(0, fromEmptyUtf16.Length);
        Assert.True(fromEmptyUtf16.IsEmpty);
        Assert.Equal((byte)0, fromEmptyUtf16.AsCString().Pointer[0]);
        Assert.Equal(0, fromEmptyUtf8.Length);
        Assert.True(fromEmptyUtf8.IsEmpty);
        Assert.Equal((byte)0, fromEmptyUtf8.AsCString().Pointer[0]);
    }

    [Theory]
    [InlineData("Hello", 5)]
    [InlineData("Привет", 12)]
    [InlineData("你好", 6)]
    [InlineData("🔥🚀", 8)]
    public void CreationFactories_AsciiAndUnicode_EncodeAndNullTerminateCorrectly(string input, int expectedByteLength)
    {
        // Arrange
        var expectedBytes = Encoding.UTF8.GetBytes(input);

        // Act
        using var fromString = NativeUtf8CString.FromString(input);
        using var fromUtf16Span = NativeUtf8CString.FromUtf16Span(input.AsSpan());
        using var fromUtf8Span = NativeUtf8CString.FromUtf8Span(expectedBytes);

        // Assert
        Assert.Equal(expectedByteLength, fromString.Length);
        Assert.Equal(input, fromString.ToString());
        Assert.Equal((byte)0, fromString.Pointer[fromString.Length]);
        Assert.True(fromString.AsReadOnlySpan().SequenceEqual(expectedBytes));
        Assert.Equal(expectedByteLength, fromUtf16Span.Length);
        Assert.Equal(input, fromUtf16Span.ToString());
        Assert.Equal(expectedByteLength, fromUtf8Span.Length);
        Assert.Equal(input, fromUtf8Span.ToString());
    }

    [Theory]
    [InlineData("Hello\0World", "Hello", 5)]
    [InlineData("\0Hello", "", 0)]
    [InlineData("\0\0\0", "", 0)]
    [InlineData("Test\0", "Test", 4)]
    public void FromString_AndFromSpans_EmbeddedNull_TruncatesAtFirstNull(string input, string expectedText, int expectedLength)
    {
        // Arrange
        var utf8WithNull = Encoding.UTF8.GetBytes(input);

        // Act
        using var fromString = NativeUtf8CString.FromString(input);
        using var fromUtf16 = NativeUtf8CString.FromUtf16Span(input.AsSpan());
        using var fromUtf8 = NativeUtf8CString.FromUtf8Span(utf8WithNull);

        // Assert
        Assert.Equal(expectedLength, fromString.Length);
        Assert.Equal(expectedText, fromString.ToString());
        Assert.Equal(expectedLength, fromUtf16.Length);
        Assert.Equal(expectedText, fromUtf16.ToString());
        Assert.Equal(expectedLength, fromUtf8.Length);
        Assert.Equal(expectedText, fromUtf8.ToString());
    }

    [Fact]
    public void FromUtf16Span_LongAsciiAndLongUnicodeExceedingSinglePass_EncodeAccurately()
    {
        // Arrange
        var longAscii = new string('z', 320);
        var longUnicode = new string('Я', 320);
        var expectedUnicodeBytes = Encoding.UTF8.GetBytes(longUnicode);

        // Act
        using var nativeAscii = NativeUtf8CString.FromUtf16Span(longAscii.AsSpan());
        using var nativeUnicode = NativeUtf8CString.FromUtf16Span(longUnicode.AsSpan());

        // Assert
        Assert.Equal(320, nativeAscii.Length);
        Assert.Equal(longAscii, nativeAscii.ToString());
        Assert.Equal((byte)0, nativeAscii.Pointer[320]);
        Assert.Equal(expectedUnicodeBytes.Length, nativeUnicode.Length);
        Assert.True(nativeUnicode.AsReadOnlySpan().SequenceEqual(expectedUnicodeBytes));
        Assert.Equal((byte)0, nativeUnicode.Pointer[nativeUnicode.Length]);
    }

    [Fact]
    public void FromUtf16Span_BrokenSurrogates_ReplacesWithUtf8ReplacementCharWithoutFallbackAllocations()
    {
        // Arrange
        const string slicedSurrogate = "hello_world_123456789012\uD83D\0\uDE80_tail";
        var longBrokenUtf16 = new string('A', 130) + "\uD800" + new string('Я', 80) + "\uDC00" + new string('Z', 150) + "\uD83D";
        var expectedLongBytes = Encoding.UTF8.GetBytes(longBrokenUtf16);
        for (var i = 0; i < 64; i++)
        {
            _ = TranscodeBrokenSurrogateToNative(slicedSurrogate);
        }

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var shortLength = TranscodeBrokenSurrogateToNative(slicedSurrogate);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;
        using var nativeShort = NativeUtf8CString.FromString(slicedSurrogate);
        using var nativeLong = NativeUtf8CString.FromUtf16Span(longBrokenUtf16.AsSpan());

        // Assert
        Assert.Equal(27, shortLength);
        Assert.True(allocatedBytes <= 48L);
        Assert.Equal("hello_world_123456789012\uFFFD", nativeShort.ToString());
        Assert.Equal(expectedLongBytes.Length, nativeLong.Length);
        Assert.True(nativeLong.AsReadOnlySpan().SequenceEqual(expectedLongBytes));
    }

    [Fact]
    public void FromPointerLength_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = NativeUtf8CString.FromPointerLength(nullPointer, -1));
    }

    [Fact]
    public void FromPointerLength_NullPointerWithPositiveLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = NativeUtf8CString.FromPointerLength(nullPointer, 3));
    }

    [Fact]
    public void FromPointerLength_FromPointer_AndFromUtf8CString_CopyNullEmptyAndTerminatedBuffers()
    {
        // Arrange
        var rawBytes = "Native\0Extra"u8.ToArray();

        // Act
        using var fromNullPtrZeroLen = NativeUtf8CString.FromPointerLength(ReadOnlyPtr<byte>.Null, 0);
        using var fromNullPtr = NativeUtf8CString.FromPointer(ReadOnlyPtr<byte>.Null);
        using var fromNullCString = NativeUtf8CString.FromUtf8CString(ReadOnlyUtf8CString.Null);
        NativeUtf8CString fromPtrLen;
        NativeUtf8CString fromValidZeroLen;
        NativeUtf8CString fromPtr;
        NativeUtf8CString fromRoCString;
        fixed (byte* pBytes = rawBytes)
        {
            fromPtrLen = NativeUtf8CString.FromPointerLength(pBytes, rawBytes.Length);
            fromValidZeroLen = NativeUtf8CString.FromPointerLength(pBytes, 0);
            fromPtr = NativeUtf8CString.FromPointer(pBytes);
            fromRoCString = NativeUtf8CString.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(pBytes));
        }

        using var d1 = fromPtrLen;
        using var d2 = fromValidZeroLen;
        using var d3 = fromPtr;
        using var d4 = fromRoCString;

        // Assert
        Assert.True(fromNullPtrZeroLen.IsEmpty);
        Assert.False(fromNullPtrZeroLen.Pointer.IsNull);
        Assert.True(fromNullPtr.IsEmpty);
        Assert.True(fromNullCString.IsEmpty);
        Assert.True(fromValidZeroLen.IsEmpty);
        Assert.False(fromValidZeroLen.Pointer.IsNull);
        Assert.Equal("Native", fromPtrLen.ToString());
        Assert.Equal(6, fromPtrLen.Length);
        Assert.Equal("Native", fromPtr.ToString());
        Assert.Equal("Native", fromRoCString.ToString());
    }

    [Fact]
    public void FromUtf16PointerLength_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = NativeUtf8CString.FromUtf16PointerLength(nullPointer, -1));
    }

    [Fact]
    public void FromUtf16PointerLength_NullPointerWithPositiveLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = NativeUtf8CString.FromUtf16PointerLength(nullPointer, 1));
    }

    [Fact]
    public void FromUtf16PointerLength_FromUtf16Pointer_AndFromUtf16CString_EncodeUtf16Inputs()
    {
        // Arrange
        var rawChars = "Юникод🚀\0Rest".ToCharArray();

        // Act
        using var fromNullZero = NativeUtf8CString.FromUtf16PointerLength(ReadOnlyPtr<char>.Null, 0);
        using var fromNullPtr = NativeUtf8CString.FromUtf16Pointer(ReadOnlyPtr<char>.Null);
        using var fromNullCString = NativeUtf8CString.FromUtf16CString(ReadOnlyUtf16CString.Null);
        NativeUtf8CString from16Len;
        NativeUtf8CString from16Zero;
        NativeUtf8CString from16Ptr;
        NativeUtf8CString from16CString;
        fixed (char* pChars = rawChars)
        {
            from16Len = NativeUtf8CString.FromUtf16PointerLength(pChars, rawChars.Length);
            from16Zero = NativeUtf8CString.FromUtf16PointerLength(pChars, 0);
            from16Ptr = NativeUtf8CString.FromUtf16Pointer(pChars);
            from16CString = NativeUtf8CString.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(pChars));
        }

        using var d1 = from16Len;
        using var d2 = from16Zero;
        using var d3 = from16Ptr;
        using var d4 = from16CString;

        // Assert
        Assert.True(fromNullZero.IsEmpty);
        Assert.True(fromNullPtr.IsEmpty);
        Assert.True(fromNullCString.IsEmpty);
        Assert.True(from16Zero.IsEmpty);
        Assert.Equal("Юникод🚀", from16Len.ToString());
        Assert.Equal("Юникод🚀", from16Ptr.ToString());
        Assert.Equal("Юникод🚀", from16CString.ToString());
    }

    [Fact]
    public void Indexers_AndProjections_ReturnExpectedBytesSpansViewsAndPtrSpan()
    {
        // Arrange
        using var native = NativeUtf8CString.FromString("Alpha");

        // Act
        var first = native[0];
        var last = native[^1];
        var rangeView = native[1..^1];
        var fullSpan = native.AsReadOnlySpan();
        var startSpan = native.AsReadOnlySpan(2);
        var sliceSpan = native.AsReadOnlySpan(1, 3);
        var fullView = native.AsReadOnlyView();
        var startView = native.AsReadOnlyView(2);
        var sliceView = native.AsReadOnlyView(1, 3);
        var ptrSpan = native.AsReadOnlyPtrSpan();
        var managedUtf8 = native.ToUtf8String();

        // Assert
        Assert.Equal((byte)'A', first);
        Assert.Equal((byte)'a', last);
        Assert.Equal("lph", rangeView.ToString());
        Assert.True(fullSpan.SequenceEqual("Alpha"u8));
        Assert.True(startSpan.SequenceEqual("pha"u8));
        Assert.True(sliceSpan.SequenceEqual("lph"u8));
        Assert.Equal("Alpha", fullView.ToString());
        Assert.Equal("pha", startView.ToString());
        Assert.Equal("lph", sliceView.ToString());
        Assert.Equal((nuint)5, ptrSpan.Length);
        Assert.Equal(native.Pointer, ptrSpan.Pointer);
        Assert.Equal("Alpha", managedUtf8.ToString());
    }

    [Fact]
    public void Indexer_NegativeOrEqualLength_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        using var native = NativeUtf8CString.FromString("Alpha");

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = native[-1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = native[native.Length]);
    }

    [Fact]
    public void Dispose_ResetsStateIsIdempotentAndInvalidatesIndexing()
    {
        // Arrange
        var native = NativeUtf8CString.FromString("DisposableUtf8");

        // Act
        native.Dispose();
        native.Dispose();

        // Assert
        Assert.True(native.IsDisposed);
        Assert.Equal(0, native.Length);
        Assert.True(native.IsEmpty);
        Assert.True(native.Pointer.IsNull);
        Assert.Equal(string.Empty, native.ToString());
        Assert.Equal(0, native.GetHashCode());
        Assert.True(native.AsCString().IsNull);
        Assert.True(native.AsReadOnlyView().IsEmpty);
    }

    [Fact]
    public void Indexer_AfterDispose_ThrowsIndexOutOfRangeException()
    {
        // Arrange
        var native = NativeUtf8CString.FromString("DisposableUtf8");
        native.Dispose();

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = native[0]);
    }

    [Fact]
    public void Dispose_ConcurrentCalls_AreThreadSafeAndIdempotent()
    {
        // Arrange
        const int iterationCount = 32;
        var allDisposedCleanly = true;

        // Act
        for (var i = 0; i < iterationCount; i++)
        {
            var instance = NativeUtf8CString.FromString("concurrentDisposeTest");
            Parallel.For(0, 8, _ => instance.Dispose());
            if (!instance.IsDisposed || !instance.AsCString().IsNull)
            {
                allDisposedCleanly = false;
            }
        }

        // Assert
        Assert.True(allDisposedCleanly);
    }

    [Fact]
    public void Finalizer_UnreferencedInstance_ExecutesCleanupWithoutFault()
    {
        // Arrange & Act
        AllocateAndAbandonInstance();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        Assert.True(GC.CollectionCount(0) > 0);
    }

    [Fact]
    public void Enumerators_RunesAndChars_DecodeUnicodeScalarValuesAndSurrogates()
    {
        // Arrange
        using var unicode = NativeUtf8CString.FromString("AЯ🚀");
        Rune[] expectedRunes = [new('A'), new('Я'), new(0x1F680)];

        // Act
        var foreachRunes = new List<Rune>();
        foreach (var rune in unicode)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(unicode.EnumerateRunes());
        var decodedChars = CollectChars(unicode.EnumerateChars());

        // Assert
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", decodedChars);
    }

    [Fact]
    public void Equals_AndGetHashCode_CoverAliveDisposedAndObjectOverloads()
    {
        // Arrange
        using var alpha1 = NativeUtf8CString.FromString("Alpha");
        using var alpha2 = NativeUtf8CString.FromString("Alpha");
        using var beta = NativeUtf8CString.FromString("Beta");
        using var emptyAlive = NativeUtf8CString.FromString(string.Empty);
        var disposed1 = NativeUtf8CString.FromString("temp1");
        var disposed2 = NativeUtf8CString.FromString("temp2");
        disposed1.Dispose();
        disposed2.Dispose();

        // Act
        var eqSelf = alpha1.Equals(alpha1);
        var eqSameContent = alpha1.Equals(alpha2);
        var eqDifferentContent = alpha1.Equals(beta);
        var eqObjSame = alpha1.Equals((object)alpha2);
        var eqObjDiff = alpha1.Equals((object)beta);
        var eqObjWrongType = alpha1.Equals("Alpha");
        var hashAlpha1 = alpha1.GetHashCode();
        var hashAlpha2 = alpha2.GetHashCode();
        var eqBothDisposed = disposed1.Equals(disposed2);
        var eqDisposedVsEmptyAlive = disposed1.Equals(emptyAlive);
        var eqEmptyAliveVsDisposed = emptyAlive.Equals(disposed1);

        // Assert
        Assert.True(eqSelf);
        Assert.True(eqSameContent);
        Assert.False(eqDifferentContent);
        Assert.True(eqObjSame);
        Assert.False(eqObjDiff);
        Assert.False(eqObjWrongType);
        Assert.Equal(hashAlpha1, hashAlpha2);
        Assert.True(eqBothDisposed);
        Assert.False(eqDisposedVsEmptyAlive);
        Assert.False(eqEmptyAliveVsDisposed);
    }

    [Fact]
    public void Equals_NullTypedAndNullObject_ReturnsFalse()
    {
        // Arrange
        using var alphaForTypedNull = NativeUtf8CString.FromString("Alpha");
        using var alphaForObjectNull = NativeUtf8CString.FromString("Alpha");

        // Act
        var eqTypedNull = alphaForTypedNull.Equals((NativeUtf8CString?)null);
        var eqObjectNull = alphaForObjectNull.Equals((object?)null);

        // Assert
        Assert.False(eqTypedNull);
        Assert.False(eqObjectNull);
    }

    [Fact]
    public void EqualityOperators_CoverNullDisposedAliveAndReadOnlySpanOperands()
    {
        // Arrange
        using var alpha1 = NativeUtf8CString.FromString("Alpha");
        using var alpha2 = NativeUtf8CString.FromString("Alpha");
        using var beta = NativeUtf8CString.FromString("Beta");
        var disposed = NativeUtf8CString.FromString("temp");
        disposed.Dispose();
        NativeUtf8CString? nullLeft = null;
        NativeUtf8CString? nullRight = null;

        // Act
        var eqBothNull = nullLeft == nullRight;
        var neqBothNull = nullLeft != nullRight;
        var eqLeftNull = nullLeft == alpha1;
        var eqRightNull = alpha1 == nullRight;
        var neqLeftNull = nullLeft != alpha1;
        var neqRightNull = alpha1 != nullRight;
        var eqSameRef = alpha1 == alpha1;
        var eqSameContent = alpha1 == alpha2;
        var eqDiffContent = alpha1 == beta;
        var neqSameContent = alpha1 != alpha2;
        var neqDiffContent = alpha1 != beta;
        var eqRightSpan = alpha1 == "Alpha"u8;
        var neqRightSpanSame = alpha1 != "Alpha"u8;
        var eqLeftSpan = "Alpha"u8 == alpha1;
        var neqLeftSpanSame = "Alpha"u8 != alpha1;
        var neqRightSpanDiff = alpha1 != "Beta"u8;
        var neqLeftSpanDiff = "Beta"u8 != alpha1;
        var eqNullWithSpan = nullLeft == "Alpha"u8;
        var neqSpanWithNull = "Alpha"u8 != nullLeft;
        var eqDisposedWithEmptySpan = disposed == ReadOnlySpan<byte>.Empty;

        // Assert
        Assert.True(eqBothNull);
        Assert.False(neqBothNull);
        Assert.False(eqLeftNull);
        Assert.False(eqRightNull);
        Assert.True(neqLeftNull);
        Assert.True(neqRightNull);
        Assert.True(eqSameRef);
        Assert.True(eqSameContent);
        Assert.False(eqDiffContent);
        Assert.False(neqSameContent);
        Assert.True(neqDiffContent);
        Assert.True(eqRightSpan);
        Assert.False(neqRightSpanSame);
        Assert.True(eqLeftSpan);
        Assert.False(neqLeftSpanSame);
        Assert.True(neqRightSpanDiff);
        Assert.True(neqLeftSpanDiff);
        Assert.False(eqNullWithSpan);
        Assert.True(neqSpanWithNull);
        Assert.False(eqDisposedWithEmptySpan);
    }

    [Fact]
    public void CompareTo_AndRelationalOperators_OrderNullDisposedEmptyAndAliveInstances()
    {
        // Arrange
        using var alpha1 = NativeUtf8CString.FromString("Alpha");
        using var alpha2 = NativeUtf8CString.FromString("Alpha");
        using var beta = NativeUtf8CString.FromString("Beta");
        using var empty = NativeUtf8CString.FromString(string.Empty);
        var disposedA = NativeUtf8CString.FromString("DisposedA");
        var disposedB = NativeUtf8CString.FromString("DisposedB");
        disposedA.Dispose();
        disposedB.Dispose();
        NativeUtf8CString? nullLeft = null;
        NativeUtf8CString? nullRight = null;

        // Act
        var sameRefCmp = alpha1.CompareTo(alpha1);
        var sameContentCmp = alpha1.CompareTo(alpha2);
        var lessCmp = alpha1.CompareTo(beta);
        var greaterCmp = beta.CompareTo(alpha1);
        var emptyVsAlphaCmp = empty.CompareTo(alpha1);
        var aliveVsNullCmp = alpha1.CompareTo((NativeUtf8CString?)null);
        var bothDisposedCmp = disposedA.CompareTo(disposedB);
        var disposedVsEmptyCmp = disposedA.CompareTo(empty);
        var emptyVsDisposedCmp = empty.CompareTo(disposedA);
        var objNullCmp = alpha1.CompareTo((object?)null);
        var objSameCmp = alpha1.CompareTo((object)alpha2);
        var objLessCmp = alpha1.CompareTo((object)beta);
        var genericOperatorsValid = AreOrderedViaOperators(alpha1, beta, alpha2);

        // Assert
        Assert.Equal(0, sameRefCmp);
        Assert.Equal(0, sameContentCmp);
        Assert.True(lessCmp < 0);
        Assert.True(greaterCmp > 0);
        Assert.True(emptyVsAlphaCmp < 0);
        Assert.Equal(1, aliveVsNullCmp);
        Assert.Equal(0, bothDisposedCmp);
        Assert.True(disposedVsEmptyCmp < 0);
        Assert.True(emptyVsDisposedCmp > 0);
        Assert.Equal(1, objNullCmp);
        Assert.Equal(0, objSameCmp);
        Assert.True(objLessCmp < 0);
        Assert.True(genericOperatorsValid);
        Assert.False(nullLeft < nullRight);
        Assert.True(nullLeft <= nullRight);
        Assert.False(nullLeft > nullRight);
        Assert.True(nullLeft >= nullRight);
        Assert.True(nullLeft < alpha1);
        Assert.True(alpha1 > nullRight);
        Assert.True(disposedA < alpha1);
        Assert.False(disposedA > disposedB);
    }

    [Fact]
    public void CompareTo_InvalidObjectType_ThrowsArgumentException()
    {
        // Arrange
        using var alpha = NativeUtf8CString.FromString("Alpha");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = alpha.CompareTo("NotNativeUtf8"));
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatUtf16AndUtf8()
    {
        // Arrange
        using var sample = NativeUtf8CString.FromString("Привет🚀");
        Span<char> charBuffer = stackalloc char[16];
        Span<byte> utf8Buffer = stackalloc byte[32];

        // Act
        var directCharsOk = sample.TryFormat(charBuffer, out var charsWritten);
        var directCharsFail = sample.TryFormat(charBuffer[..7], out var failedChars);
        var directUtf8Ok = sample.TryFormat(utf8Buffer, out var bytesWritten);
        var directUtf8Fail = sample.TryFormat(utf8Buffer[..10], out var failedBytes);
        var formattableText = FormatWithIFormattable(sample);
        var spanFormattableOk = TryFormatWithISpanFormattable(sample, charBuffer, out var spanCharsWritten);
        var spanFormattableFail = TryFormatWithISpanFormattable(sample, charBuffer[..4], out _);
        var utf8FormattableOk = TryFormatWithIUtf8SpanFormattable(sample, utf8Buffer, out var spanBytesWritten);
        var utf8FormattableFail = TryFormatWithIUtf8SpanFormattable(sample, utf8Buffer[..6], out _);
        var interpolatedUtf16 = $"[{sample}]";
        var interpolatedUtf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"[{sample}]", out var interpolatedBytesWritten);

        // Assert
        Assert.True(directCharsOk);
        Assert.Equal(8, charsWritten);
        Assert.False(directCharsFail);
        Assert.Equal(0, failedChars);
        Assert.True(directUtf8Ok);
        Assert.Equal(16, bytesWritten);
        Assert.False(directUtf8Fail);
        Assert.Equal(0, failedBytes);
        Assert.Equal("Привет🚀", formattableText);
        Assert.True(spanFormattableOk);
        Assert.Equal(8, spanCharsWritten);
        Assert.False(spanFormattableFail);
        Assert.True(utf8FormattableOk);
        Assert.Equal(16, spanBytesWritten);
        Assert.False(utf8FormattableFail);
        Assert.Equal("[Привет🚀]", interpolatedUtf16);
        Assert.True(interpolatedUtf8Ok);
        Assert.True(utf8Buffer[..interpolatedBytesWritten].SequenceEqual("[Привет🚀]"u8));
    }

    [Fact]
    public void ParsableInterfaces_ParseAndTryParse_HandleStringsCharSpansAndUtf8Spans()
    {
        // Arrange
        ReadOnlySpan<byte> rawInvalid = [0x41, 0xFF];

        // Act
        using var parsedFromStr = ParseWithIParsable<NativeUtf8CString>("Parsed\0Tail");
        var nullTryOk = TryParseWithIParsable<NativeUtf8CString>(null, out var nullTryResult);
        var validTryOk = TryParseWithIParsable<NativeUtf8CString>("TryOk", out var validTryResult);
        using var _ = validTryResult;
        using var parsedFromChars = ParseWithISpanParsable<NativeUtf8CString>("FromChars".AsSpan());
        var charsTryOk = TryParseWithISpanParsable<NativeUtf8CString>("TryChars".AsSpan(), out var charsTryResult);
        using var __ = charsTryResult;
        using var parsedFromInvalidUtf8 = ParseWithIUtf8SpanParsable<NativeUtf8CString>(rawInvalid);
        var utf8TryOk = TryParseWithIUtf8SpanParsable<NativeUtf8CString>("Utf8Span\0Ignored"u8, out var utf8TryResult);
        using var ___ = utf8TryResult;

        // Assert
        Assert.Equal("Parsed", parsedFromStr.ToString());
        Assert.False(nullTryOk);
        Assert.Null(nullTryResult);
        Assert.True(validTryOk);
        Assert.NotNull(validTryResult);
        Assert.Equal("TryOk", validTryResult.ToString());
        Assert.Equal("FromChars", parsedFromChars.ToString());
        Assert.True(charsTryOk);
        Assert.NotNull(charsTryResult);
        Assert.Equal("TryChars", charsTryResult.ToString());
        Assert.True(parsedFromInvalidUtf8.AsReadOnlySpan().SequenceEqual(rawInvalid));
        Assert.True(utf8TryOk);
        Assert.NotNull(utf8TryResult);
        Assert.Equal("Utf8Span", utf8TryResult.ToString());
    }

    [Fact]
    public void IParsableParse_NullInput_ThrowsArgumentNullException()
    {
        // Arrange
        string? nullInput = null;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => _ = ParseWithIParsable<NativeUtf8CString>(nullInput!));
    }
}
