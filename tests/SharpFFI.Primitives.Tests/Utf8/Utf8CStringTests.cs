using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe partial class Utf8CStringTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf8CString MockUtf8Echo(
        ReadOnlyUtf8CString input,
        Utf8CString mutableInput,
        ref Utf8CString byRef,
        out ReadOnlyUtf8CString output,
        Span<Utf8CString> mutableSpanElements,
        ReadOnlySpan<ReadOnlyUtf8CString> spanElements);

    [LibraryImport("ucrtbase", EntryPoint = "strtol")]
    private static partial int UcrtStrTol(ReadOnlyUtf8CString str, Span<Utf8CString> endPtrSpan, int radix);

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

    private static bool AreCrossEqualViaOperators<TLeft, TRight>(TLeft left, TRight equalRight, TRight differentRight)
        where TLeft : IEqualityOperators<TLeft, TRight, bool>
        => left == equalRight && !(left != equalRight) && left != differentRight && !(left == differentRight);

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

    [Fact]
    public void SizeOf_Utf8CString_MatchesPointerSize()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<Utf8CString>();

        // Assert
        Assert.Equal(nint.Size, size);
    }

    [Fact]
    public void Null_AndDefaultAndFromNullPointer_ReportNullAndEmptyState()
    {
        // Arrange & Act
        Utf8CString defaultInstance = default;
        var nullProperty = Utf8CString.Null;
        var fromRawNull = Utf8CString.FromPointer((byte*)null);
        var fromTypedNull = Utf8CString.FromPointer(Ptr<byte>.Null);

        // Assert
        Assert.True(defaultInstance.IsNull);
        Assert.True(defaultInstance.IsEmpty);
        Assert.Equal(0, (nint)defaultInstance.Pointer);
        Assert.Equal(string.Empty, defaultInstance.ToString());
        Assert.Equal(0, defaultInstance.GetHashCode());
        Assert.True(defaultInstance.AsSpan().IsEmpty);
        Assert.True(defaultInstance.AsReadOnlySpan().IsEmpty);
        Assert.True(defaultInstance.AsView().IsEmpty);
        Assert.True(defaultInstance.AsReadOnlyView().IsEmpty);
        Assert.Equal(defaultInstance, nullProperty);
        Assert.Equal(defaultInstance, fromRawNull);
        Assert.Equal(defaultInstance, fromTypedNull);
    }

    [Fact]
    public void FromPointer_EmptyNullTerminatedBuffer_DistinguishesIsNullAndIsEmpty()
    {
        // Arrange
        byte zeroTerminator = 0;

        // Act
        var emptyCString = Utf8CString.FromPointer(&zeroTerminator);

        // Assert
        Assert.False(emptyCString.IsNull);
        Assert.True(emptyCString.IsEmpty);
        Assert.Equal(0, emptyCString.AsView().Length);
        Assert.Equal(string.Empty, emptyCString.ToString());
        Assert.NotEqual(Utf8CString.Null, emptyCString);
    }

    [Fact]
    public void Indexer_AndAsSpan_MutateUnderlyingNullTerminatedBuffer()
    {
        // Arrange
        var buffer = "test\0"u8.ToArray();

        // Act
        string beforeTruncation;
        string afterTruncation;
        int lengthAfterTruncation;
        bool spanMatches;
        fixed (byte* pBuffer = buffer)
        {
            var cstr = Utf8CString.FromPointer(pBuffer);
            cstr[1] = (byte)'o';
            cstr.AsSpan()[0] = (byte)'T';
            beforeTruncation = cstr.ToString();

            cstr[2] = 0;
            afterTruncation = cstr.ToString();
            lengthAfterTruncation = cstr.AsView().Length;
            spanMatches = cstr.AsReadOnlySpan().SequenceEqual("To"u8);
        }

        // Assert
        Assert.Equal("Tost", beforeTruncation);
        Assert.Equal("To", afterTruncation);
        Assert.Equal(2, lengthAfterTruncation);
        Assert.True(spanMatches);
    }

    [Fact]
    public void ToUtf8String_NullAndNonEmpty_ReturnsExpectedManagedCopy()
    {
        // Arrange
        var buffer = "Ab\0tail"u8.ToArray();

        // Act
        var fromNull = Utf8CString.Null.ToUtf8String();
        Utf8String fromNonEmpty;
        fixed (byte* pBuffer = buffer)
        {
            fromNonEmpty = Utf8CString.FromPointer(pBuffer).ToUtf8String();
        }

        // Assert
        Assert.Equal(Utf8String.Empty, fromNull);
        Assert.Equal("Ab", fromNonEmpty.ToString());
    }

    [Fact]
    public void ImplicitConversion_ToReadOnlyUtf8CString_PreservesPointer()
    {
        // Arrange
        byte zeroTerminator = 0;
        var mutable = Utf8CString.FromPointer(&zeroTerminator);

        // Act
        ReadOnlyUtf8CString readOnly = mutable;

        // Assert
        Assert.Equal((nint)mutable.Pointer, (nint)readOnly.Pointer);
    }

    [Fact]
    public void Enumerators_NullAndUnicode_IterateRunesAndChars()
    {
        // Arrange
        var unicodeBuffer = "AЯ🚀\0"u8.ToArray();
        Rune[] expectedRunes = [new('A'), new('Я'), new(0x1F680)];

        // Act
        var nullRuneMoved = Utf8CString.Null.GetEnumerator().MoveNext();
        var nullCharMoved = Utf8CString.Null.EnumerateChars().MoveNext();
        var foreachRunes = new List<Rune>();
        List<Rune> enumeratedRunes;
        string decodedChars;
        fixed (byte* pUnicode = unicodeBuffer)
        {
            var cstr = Utf8CString.FromPointer(pUnicode);
            foreach (var rune in cstr)
            {
                foreachRunes.Add(rune);
            }

            enumeratedRunes = CollectRunes(cstr.EnumerateRunes());
            decodedChars = CollectChars(cstr.EnumerateChars());
        }

        // Assert
        Assert.False(nullRuneMoved);
        Assert.False(nullCharMoved);
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", decodedChars);
    }

    [Fact]
    public void Equals_AndGetHashCode_SamePointerEqualPrefixDifferentContentAndObject_ReturnExpectedResults()
    {
        // Arrange
        var bufferA = "ab\0X"u8.ToArray();
        var bufferB = "ab\0Y"u8.ToArray();
        var bufferDiff = "cd\0"u8.ToArray();

        // Act
        bool eqSelf;
        bool eqSamePrefix;
        bool eqDifferent;
        bool eqNullRight;
        bool eqNullLeft;
        bool eqBothNull;
        bool hashMatches;
        bool eqReadOnlyMatch;
        bool eqReadOnlyMismatch;
        bool eqObjectMutable;
        bool eqObjectReadOnly;
        bool eqObjectMismatch;
        bool eqObjectNull;
        bool eqObjectWrongType;
        fixed (byte* pA = bufferA, pB = bufferB, pDiff = bufferDiff)
        {
            var cstrA = Utf8CString.FromPointer(pA);
            var cstrB = Utf8CString.FromPointer(pB);
            var cstrDiff = Utf8CString.FromPointer(pDiff);
            var roB = ReadOnlyUtf8CString.FromPointer(pB);
            var roDiff = ReadOnlyUtf8CString.FromPointer(pDiff);
            var nullCstr = Utf8CString.Null;

            eqSelf = cstrA.Equals(cstrA);
            eqSamePrefix = cstrA.Equals(cstrB);
            eqDifferent = cstrA.Equals(cstrDiff);
            eqNullRight = cstrA.Equals(nullCstr);
            eqNullLeft = nullCstr.Equals(cstrA);
            eqBothNull = nullCstr.Equals(nullCstr);
            hashMatches = cstrA.GetHashCode() == cstrB.GetHashCode();
            eqReadOnlyMatch = cstrA.Equals(roB);
            eqReadOnlyMismatch = cstrA.Equals(roDiff);
            eqObjectMutable = cstrA.Equals((object)cstrB);
            eqObjectReadOnly = cstrA.Equals((object)roB);
            eqObjectMismatch = cstrA.Equals((object)roDiff);
            eqObjectNull = cstrA.Equals((object?)null);
            eqObjectWrongType = cstrA.Equals("ab");
        }

        // Assert
        Assert.True(eqSelf);
        Assert.True(eqSamePrefix);
        Assert.False(eqDifferent);
        Assert.False(eqNullRight);
        Assert.False(eqNullLeft);
        Assert.True(eqBothNull);
        Assert.True(hashMatches);
        Assert.True(eqReadOnlyMatch);
        Assert.False(eqReadOnlyMismatch);
        Assert.True(eqObjectMutable);
        Assert.True(eqObjectReadOnly);
        Assert.False(eqObjectMismatch);
        Assert.False(eqObjectNull);
        Assert.False(eqObjectWrongType);
    }

    [Fact]
    public void EqualityOperators_WithMutableReadOnlyAndSpanOperands_ReturnExpectedResults()
    {
        // Arrange
        var bufferA = "ab\0X"u8.ToArray();
        var bufferB = "ab\0Y"u8.ToArray();
        var bufferDiff = "cd\0"u8.ToArray();

        // Act
        bool crossGenericOk;
        bool roLeftEq;
        bool roLeftNeqSame;
        bool roLeftNeqDiff;
        bool roLeftEqDiff;
        bool spanRightEq;
        bool spanRightNeq;
        bool spanLeftEq;
        bool spanLeftNeq;
        bool nullEqEmptySpan;
        bool emptySpanNeqNull;
        fixed (byte* pA = bufferA, pB = bufferB, pDiff = bufferDiff)
        {
            var cstrA = Utf8CString.FromPointer(pA);
            var roB = ReadOnlyUtf8CString.FromPointer(pB);
            var roDiff = ReadOnlyUtf8CString.FromPointer(pDiff);
            var nullCstr = Utf8CString.Null;

            crossGenericOk = AreCrossEqualViaOperators(cstrA, roB, roDiff);
            roLeftEq = roB == cstrA;
            roLeftNeqSame = roB != cstrA;
            roLeftNeqDiff = roDiff != cstrA;
            roLeftEqDiff = roDiff == cstrA;
            spanRightEq = cstrA == "ab"u8;
            spanRightNeq = cstrA != "ab"u8;
            spanLeftEq = "ab"u8 == cstrA;
            spanLeftNeq = "ab"u8 != cstrA;
            nullEqEmptySpan = nullCstr == ReadOnlySpan<byte>.Empty;
            emptySpanNeqNull = ReadOnlySpan<byte>.Empty != nullCstr;
        }

        // Assert
        Assert.True(crossGenericOk);
        Assert.True(roLeftEq);
        Assert.False(roLeftNeqSame);
        Assert.True(roLeftNeqDiff);
        Assert.False(roLeftEqDiff);
        Assert.True(spanRightEq);
        Assert.False(spanRightNeq);
        Assert.True(spanLeftEq);
        Assert.False(spanLeftNeq);
        Assert.False(nullEqEmptySpan);
        Assert.True(emptySpanNeqNull);
    }

    [Fact]
    public void CompareTo_AndRelationalOperators_OrderNullEmptyShortAndLongBuffers()
    {
        // Arrange
        const int longLength = 1024;
        var pLongA = (byte*)NativeMemory.AlignedAlloc(longLength + 1, 64);
        var pLongB = (byte*)NativeMemory.AlignedAlloc(longLength + 1, 64);
        byte emptyTerminator = 0;

        try
        {
            for (var i = 0; i < longLength; i++)
            {
                var value = (byte)('a' + (i % 26));
                pLongA[i] = value;
                pLongB[i] = value;
            }

            pLongA[longLength] = 0;
            pLongB[longLength] = 0;

            var longA = Utf8CString.FromPointer(pLongA);
            var longBCopy = Utf8CString.FromPointer(pLongB);
            var empty = Utf8CString.FromPointer(&emptyTerminator);
            var nullCstr = Utf8CString.Null;

            // Act
            var equalLongComparison = longA.CompareTo(longBCopy);
            var equalReadOnlyComparison = longA.CompareTo((ReadOnlyUtf8CString)longBCopy);
            pLongB[longLength - 1] = (byte)'~';
            var longGreater = Utf8CString.FromPointer(pLongB);
            var orderedOperators = AreOrderedViaOperators(longA, longGreater, Utf8CString.FromPointer(pLongA));
            var nullBeforeEmpty = nullCstr < empty;
            var emptyBeforeNonEmpty = empty < longA;
            var objectNullComparison = longA.CompareTo((object?)null);
            var objectSameComparison = longA.CompareTo((object)Utf8CString.FromPointer(pLongA));
            var objectLessComparison = longA.CompareTo((object)longGreater);

            // Assert
            Assert.Equal(0, equalLongComparison);
            Assert.Equal(0, equalReadOnlyComparison);
            Assert.True(orderedOperators);
            Assert.True(nullBeforeEmpty);
            Assert.True(emptyBeforeNonEmpty);
            Assert.Equal(1, objectNullComparison);
            Assert.Equal(0, objectSameComparison);
            Assert.True(objectLessComparison < 0);
        }
        finally
        {
            NativeMemory.AlignedFree(pLongA);
            NativeMemory.AlignedFree(pLongB);
        }
    }

    [Fact]
    public void CompareTo_InvalidObjectTypes_ThrowsArgumentException()
    {
        // Arrange
        byte emptyTerminator = 0;
        var mutable = Utf8CString.FromPointer(&emptyTerminator);
        ReadOnlyUtf8CString readOnly = mutable;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = mutable.CompareTo((object)readOnly));
        Assert.Throws<ArgumentException>(() => _ = mutable.CompareTo(42));
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatUtf16AndUtf8()
    {
        // Arrange
        var unicodeBuffer = "AЯ🚀\0"u8.ToArray();
        Span<char> charBuffer = stackalloc char[8];
        Span<byte> utf8Buffer = stackalloc byte[32];

        // Act
        bool directCharsOk;
        int charsWritten;
        bool directCharsFail;
        bool directUtf8Ok;
        int bytesWritten;
        bool directUtf8Fail;
        string formattableText;
        bool spanFormattableOk;
        int spanCharsWritten;
        bool utf8FormattableOk;
        int spanBytesWritten;
        string interpolatedUtf16;
        bool interpolatedUtf8Ok;
        int interpolatedBytesWritten;
        fixed (byte* pUnicode = unicodeBuffer)
        {
            var cstr = Utf8CString.FromPointer(pUnicode);
            directCharsOk = cstr.TryFormat(charBuffer, out charsWritten);
            directCharsFail = cstr.TryFormat(charBuffer[..3], out _);
            directUtf8Ok = cstr.TryFormat(utf8Buffer, out bytesWritten);
            directUtf8Fail = cstr.TryFormat(utf8Buffer[..6], out _);
            formattableText = FormatWithIFormattable(cstr);
            spanFormattableOk = TryFormatWithISpanFormattable(cstr, charBuffer, out spanCharsWritten);
            utf8FormattableOk = TryFormatWithIUtf8SpanFormattable(cstr, utf8Buffer, out spanBytesWritten);
            interpolatedUtf16 = $"[{cstr}][{Utf8CString.Null}]";
            interpolatedUtf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"[{cstr}]", out interpolatedBytesWritten);
        }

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
        Assert.Equal("[AЯ🚀][]", interpolatedUtf16);
        Assert.True(interpolatedUtf8Ok);
        Assert.True(utf8Buffer[..interpolatedBytesWritten].SequenceEqual("[AЯ🚀]"u8));
    }

    [Fact]
    public void LibraryImport_StrTolWithMutableSpan_WritesEndPointerInPlace()
    {
        // Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows ucrtbase.dll.");
        using var numberWithTail = NativeUtf8CString.FromString("12345_utf8_tail");
        Span<Utf8CString> endPointerSpan = stackalloc Utf8CString[1];

        // Act
        var parsedNumber = UcrtStrTol(numberWithTail.AsCString(), endPointerSpan, 10);

        // Assert
        Assert.Equal(12345, parsedNumber);
        Assert.False(endPointerSpan[0].IsNull);
        Assert.Equal("_utf8_tail", endPointerSpan[0].ToString());
    }
}
