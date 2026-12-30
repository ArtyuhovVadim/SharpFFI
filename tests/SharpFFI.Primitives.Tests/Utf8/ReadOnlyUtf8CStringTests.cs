using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe partial class ReadOnlyUtf8CStringTests
{
    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial Utf8CString UcrtStrStr(ReadOnlyUtf8CString haystack, ReadOnlyUtf8CString needle);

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

    [Fact]
    public void SizeOf_ReadOnlyUtf8CString_MatchesPointerSize()
    {
        // Arrange & Act
        var size = Unsafe.SizeOf<ReadOnlyUtf8CString>();

        // Assert
        Assert.Equal(nint.Size, size);
    }

    [Fact]
    public void Null_AndDefaultAndFromNullPointer_ReportNullAndEmptyState()
    {
        // Arrange & Act
        ReadOnlyUtf8CString defaultInstance = default;
        var nullProperty = ReadOnlyUtf8CString.Null;
        var fromRawNull = ReadOnlyUtf8CString.FromPointer((byte*)null);
        var fromTypedNull = ReadOnlyUtf8CString.FromPointer(ReadOnlyPtr<byte>.Null);

        // Assert
        Assert.True(defaultInstance.IsNull);
        Assert.True(defaultInstance.IsEmpty);
        Assert.Equal(0, (nint)defaultInstance.Pointer);
        Assert.Equal(string.Empty, defaultInstance.ToString());
        Assert.Equal(0, defaultInstance.GetHashCode());
        Assert.True(defaultInstance.AsReadOnlySpan().IsEmpty);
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
        var emptyCString = ReadOnlyUtf8CString.FromPointer(&zeroTerminator);

        // Assert
        Assert.False(emptyCString.IsNull);
        Assert.True(emptyCString.IsEmpty);
        Assert.Equal(0, emptyCString.AsReadOnlyView().Length);
        Assert.Equal(string.Empty, emptyCString.ToString());
        Assert.NotEqual(ReadOnlyUtf8CString.Null, emptyCString);
    }

    [Fact]
    public void Indexer_AsReadOnlySpan_AndToUtf8String_ExposeNullTerminatedPayload()
    {
        // Arrange
        var buffer = "abc\0tail"u8.ToArray();

        // Act
        byte b0;
        byte b1;
        byte b2;
        byte b3;
        bool spanMatches;
        Utf8String copied;
        var nullCopied = ReadOnlyUtf8CString.Null.ToUtf8String();
        fixed (byte* pBuffer = buffer)
        {
            var cstr = ReadOnlyUtf8CString.FromPointer(pBuffer);
            b0 = cstr[0];
            b1 = cstr[1];
            b2 = cstr[2];
            b3 = cstr[3];
            spanMatches = cstr.AsReadOnlySpan().SequenceEqual("abc"u8);
            copied = cstr.ToUtf8String();
        }

        // Assert
        Assert.Equal((byte)'a', b0);
        Assert.Equal((byte)'b', b1);
        Assert.Equal((byte)'c', b2);
        Assert.Equal((byte)0, b3);
        Assert.True(spanMatches);
        Assert.Equal("abc", copied.ToString());
        Assert.Equal(Utf8String.Empty, nullCopied);
    }

    [Fact]
    public void Enumerators_NullAndUnicode_IterateRunesAndChars()
    {
        // Arrange
        var unicodeBuffer = "AЯ🚀\0"u8.ToArray();
        Rune[] expectedRunes = [new('A'), new('Я'), new(0x1F680)];

        // Act
        var nullRunes = CollectRunes(ReadOnlyUtf8CString.Null.EnumerateRunes());
        var foreachRunes = new List<Rune>();
        List<Rune> enumeratedRunes;
        string decodedChars;
        fixed (byte* pUnicode = unicodeBuffer)
        {
            var cstr = ReadOnlyUtf8CString.FromPointer(pUnicode);
            foreach (var rune in cstr)
            {
                foreachRunes.Add(rune);
            }

            enumeratedRunes = CollectRunes(cstr.EnumerateRunes());
            decodedChars = CollectChars(cstr.EnumerateChars());
        }

        // Assert
        Assert.Empty(nullRunes);
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal("AЯ🚀", decodedChars);
    }

    [Fact]
    public void Equals_AndCompareTo_FirstByteFastPathsAndNullOrdering_CoverAllBranches()
    {
        // Arrange
        byte[] empty1 = [0];
        byte[] empty2 = [0];
        byte[] singleA1 = [(byte)'a', 0];
        byte[] singleA2 = [(byte)'a', 0];
        byte[] prefixAb = [(byte)'a', (byte)'b', 0];
        byte[] prefixAc = [(byte)'a', (byte)'c', 0];
        byte[] highByte = [0xFF, 0];

        // Act
        bool eqNullSelf;
        bool eqNullLeft;
        bool eqNullRight;
        int cmpNullSelf;
        int cmpNullEmpty;
        int cmpEmptyNull;
        bool eqEmptyDistinct;
        int cmpEmptyDistinct;
        bool eqEmptyVsA;
        int cmpEmptyVsA;
        int cmpAVsEmpty;
        bool eqSingleADistinct;
        int cmpSingleADistinct;
        bool eqAVsAb;
        int cmpAVsAb;
        int cmpAbVsAc;
        bool eqHighVsA;
        int cmpHighVsA;
        fixed (byte* pEmpty1 = empty1, pEmpty2 = empty2, pA1 = singleA1, pA2 = singleA2, pAb = prefixAb, pAc = prefixAc, pHigh = highByte)
        {
            var e1 = ReadOnlyUtf8CString.FromPointer(pEmpty1);
            var e2 = ReadOnlyUtf8CString.FromPointer(pEmpty2);
            var a1 = ReadOnlyUtf8CString.FromPointer(pA1);
            var a2 = ReadOnlyUtf8CString.FromPointer(pA2);
            var ab = ReadOnlyUtf8CString.FromPointer(pAb);
            var ac = ReadOnlyUtf8CString.FromPointer(pAc);
            var hi = ReadOnlyUtf8CString.FromPointer(pHigh);
            var nullStr = ReadOnlyUtf8CString.Null;

            eqNullSelf = nullStr.Equals(nullStr);
            eqNullLeft = nullStr.Equals(a1);
            eqNullRight = a1.Equals(nullStr);
            cmpNullSelf = nullStr.CompareTo(nullStr);
            cmpNullEmpty = nullStr.CompareTo(e1);
            cmpEmptyNull = e1.CompareTo(nullStr);
            eqEmptyDistinct = e1.Equals(e2);
            cmpEmptyDistinct = e1.CompareTo(e2);
            eqEmptyVsA = e1.Equals(a1);
            cmpEmptyVsA = e1.CompareTo(a1);
            cmpAVsEmpty = a1.CompareTo(e1);
            eqSingleADistinct = a1.Equals(a2);
            cmpSingleADistinct = a1.CompareTo(a2);
            eqAVsAb = a1.Equals(ab);
            cmpAVsAb = a1.CompareTo(ab);
            cmpAbVsAc = ab.CompareTo(ac);
            eqHighVsA = hi.Equals(a1);
            cmpHighVsA = hi.CompareTo(a1);
        }

        // Assert
        Assert.True(eqNullSelf);
        Assert.False(eqNullLeft);
        Assert.False(eqNullRight);
        Assert.Equal(0, cmpNullSelf);
        Assert.True(cmpNullEmpty < 0);
        Assert.True(cmpEmptyNull > 0);
        Assert.True(eqEmptyDistinct);
        Assert.Equal(0, cmpEmptyDistinct);
        Assert.False(eqEmptyVsA);
        Assert.True(cmpEmptyVsA < 0);
        Assert.True(cmpAVsEmpty > 0);
        Assert.True(eqSingleADistinct);
        Assert.Equal(0, cmpSingleADistinct);
        Assert.False(eqAVsAb);
        Assert.True(cmpAVsAb < 0);
        Assert.True(cmpAbVsAc < 0);
        Assert.False(eqHighVsA);
        Assert.True(cmpHighVsA > 0);
    }

    [Theory]
    [InlineData(64, 0)]
    [InlineData(256, 0)]
    [InlineData(1024, 0)]
    [InlineData(1024, 1)]
    public void Equals_AndCompareTo_LongAlignedAndUnalignedBuffers_PreserveExactSemantics(int length, int offset)
    {
        // Arrange
        var rawA = (byte*)NativeMemory.AlignedAlloc((nuint)(length + offset + 8), 64);
        var rawB = (byte*)NativeMemory.AlignedAlloc((nuint)(length + offset + 8), 64);

        try
        {
            var pA = rawA + offset;
            var pB = rawB + offset;
            for (var i = 0; i < length; i++)
            {
                var value = (byte)('a' + (i % 26));
                pA[i] = value;
                pB[i] = value;
            }

            pA[length] = 0;
            pB[length] = 0;

            var sA = ReadOnlyUtf8CString.FromPointer(pA);
            var sB = ReadOnlyUtf8CString.FromPointer(pB);

            // Act
            var equalBuffers = sA.Equals(sB);
            var equalCompare = sA.CompareTo(sB);
            var equalHashes = sA.GetHashCode() == sB.GetHashCode();

            var savedLast = pB[length - 1];
            pB[length - 1] = (byte)'~';
            var lastMismatchEq = sA.Equals(sB);
            var lastMismatchCmpAB = sA.CompareTo(sB);
            var lastMismatchCmpBA = sB.CompareTo(sA);
            pB[length - 1] = savedLast;

            pA[length - 1] = 0;
            var prefixMismatchEq = sA.Equals(sB);
            var prefixMismatchCmpAB = sA.CompareTo(sB);
            var prefixMismatchCmpBA = sB.CompareTo(sA);

            // Assert
            Assert.True(equalBuffers);
            Assert.Equal(0, equalCompare);
            Assert.True(equalHashes);
            Assert.False(lastMismatchEq);
            Assert.True(lastMismatchCmpAB < 0);
            Assert.True(lastMismatchCmpBA > 0);
            Assert.False(prefixMismatchEq);
            Assert.True(prefixMismatchCmpAB < 0);
            Assert.True(prefixMismatchCmpBA > 0);
        }
        finally
        {
            NativeMemory.AlignedFree(rawA);
            NativeMemory.AlignedFree(rawB);
        }
    }

    [Fact]
    public void Equals_CompareTo_AndOperators_CoverObjectMutableAndSpanOverloads()
    {
        // Arrange
        var bufAlpha1 = "Alpha\0X"u8.ToArray();
        var bufAlpha2 = "Alpha\0Y"u8.ToArray();
        var bufBeta = "Beta\0"u8.ToArray();

        // Act
        bool eqObjRo;
        bool eqObjMut;
        bool eqObjMutDiff;
        bool eqObjNull;
        bool eqObjStr;
        int cmpObjNull;
        int cmpObjSame;
        int cmpObjLess;
        int cmpObjGreater;
        int cmpNullObj;
        bool orderedOperators;
        bool spanRightEq;
        bool spanRightNeq;
        bool spanLeftEq;
        bool spanLeftNeq;
        bool nullEqEmptySpan;
        bool emptySpanNeqNull;
        fixed (byte* pAlpha1 = bufAlpha1, pAlpha2 = bufAlpha2, pBeta = bufBeta)
        {
            var roAlpha1 = ReadOnlyUtf8CString.FromPointer(pAlpha1);
            var roAlpha2 = ReadOnlyUtf8CString.FromPointer(pAlpha2);
            var roBeta = ReadOnlyUtf8CString.FromPointer(pBeta);
            var mutAlpha2 = Utf8CString.FromPointer(pAlpha2);
            var mutBeta = Utf8CString.FromPointer(pBeta);
            var roNull = ReadOnlyUtf8CString.Null;

            eqObjRo = roAlpha1.Equals((object)roAlpha2);
            eqObjMut = roAlpha1.Equals((object)mutAlpha2);
            eqObjMutDiff = roAlpha1.Equals((object)mutBeta);
            eqObjNull = roAlpha1.Equals((object?)null);
            eqObjStr = roAlpha1.Equals("Alpha");
            cmpObjNull = roAlpha1.CompareTo((object?)null);
            cmpObjSame = roAlpha1.CompareTo((object)roAlpha2);
            cmpObjLess = roAlpha1.CompareTo((object)roBeta);
            cmpObjGreater = roBeta.CompareTo((object)roAlpha1);
            cmpNullObj = roNull.CompareTo((object)roAlpha1);
            orderedOperators = AreOrderedViaOperators(roAlpha1, roBeta, roAlpha2);
            spanRightEq = roAlpha1 == "Alpha"u8;
            spanRightNeq = roAlpha1 != "Alpha"u8;
            spanLeftEq = "Alpha"u8 == roAlpha1;
            spanLeftNeq = "Alpha"u8 != roAlpha1;
            nullEqEmptySpan = roNull == ReadOnlySpan<byte>.Empty;
            emptySpanNeqNull = ReadOnlySpan<byte>.Empty != roNull;
        }

        // Assert
        Assert.True(eqObjRo);
        Assert.True(eqObjMut);
        Assert.False(eqObjMutDiff);
        Assert.False(eqObjNull);
        Assert.False(eqObjStr);
        Assert.Equal(1, cmpObjNull);
        Assert.Equal(0, cmpObjSame);
        Assert.True(cmpObjLess < 0);
        Assert.True(cmpObjGreater > 0);
        Assert.True(cmpNullObj < 0);
        Assert.True(orderedOperators);
        Assert.True(spanRightEq);
        Assert.False(spanRightNeq);
        Assert.True(spanLeftEq);
        Assert.False(spanLeftNeq);
        Assert.False(nullEqEmptySpan);
        Assert.True(emptySpanNeqNull);
    }

    [Fact]
    public void CompareTo_InvalidObjectTypes_ThrowsArgumentException()
    {
        // Arrange
        byte emptyTerminator = 0;
        var readOnly = ReadOnlyUtf8CString.FromPointer(&emptyTerminator);
        var mutable = Utf8CString.FromPointer(&emptyTerminator);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = readOnly.CompareTo((object)mutable));
        Assert.Throws<ArgumentException>(() => _ = readOnly.CompareTo("Alpha"));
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
            var roUnicode = ReadOnlyUtf8CString.FromPointer(pUnicode);
            directCharsOk = roUnicode.TryFormat(charBuffer, out charsWritten);
            directCharsFail = roUnicode.TryFormat(charBuffer[..3], out _);
            directUtf8Ok = roUnicode.TryFormat(utf8Buffer, out bytesWritten);
            directUtf8Fail = roUnicode.TryFormat(utf8Buffer[..6], out _);
            formattableText = FormatWithIFormattable(roUnicode);
            spanFormattableOk = TryFormatWithISpanFormattable(roUnicode, charBuffer, out spanCharsWritten);
            utf8FormattableOk = TryFormatWithIUtf8SpanFormattable(roUnicode, utf8Buffer, out spanBytesWritten);
            interpolatedUtf16 = $"[{roUnicode}][{ReadOnlyUtf8CString.Null}]";
            interpolatedUtf8Ok = System.Text.Unicode.Utf8.TryWrite(utf8Buffer, $"[{roUnicode}]", out interpolatedBytesWritten);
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
    public void LibraryImport_StrStrWithReadOnlyUtf8CString_ReturnsExpectedSubstringPointer()
    {
        // Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows ucrtbase.dll.");
        using var haystack = NativeUtf8CString.FromString("SharpFFI native interop");
        using var needle = NativeUtf8CString.FromString("native");

        // Act
        var found = UcrtStrStr(haystack.AsCString(), needle.AsCString());

        // Assert
        Assert.False(found.IsNull);
        Assert.Equal("native interop", found.ToString());
    }
}
