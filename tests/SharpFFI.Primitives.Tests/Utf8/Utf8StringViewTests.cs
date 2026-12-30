using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe class Utf8StringViewTests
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

    private static string FormatViaFormattable<T>(T value, string? format, IFormatProvider? provider)
        where T : IFormattable, allows ref struct => value.ToString(format, provider);

    private static bool TryFormatViaSpanFormattable<T>(
        T value,
        Span<char> destination,
        out int charsWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, format, provider);

    private static bool TryFormatViaUtf8SpanFormattable<T>(
        T value,
        Span<byte> utf8Destination,
        out int bytesWritten,
        ReadOnlySpan<char> format,
        IFormatProvider? provider)
        where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(utf8Destination, out bytesWritten, format, provider);

    [Fact]
    public void Empty_AndDefault_ReturnZeroLengthValidView()
    {
        // Arrange & Act
        var empty = Utf8StringView.Empty;
        Utf8StringView defaultView = default;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
        Assert.True(empty.IsAscii);
        Assert.True(empty.IsValidUtf8);
        Assert.Equal(string.Empty, empty.ToString());
        Assert.True(empty == defaultView);
    }

    [Fact]
    public void CreationFactories_SpanAndPointerLengthPreserveNullsWhilePointerAndCStringScanTerminator()
    {
        // Arrange
        var raw = "a\0b\0"u8.ToArray();

        // Act
        int spanLength;
        byte spanEmbeddedByte;
        int ptrLenLength;
        byte ptrLenEmbeddedByte;
        int castedPtrLenLength;
        int ptrLength;
        byte ptrFirstByte;
        int cstrLength;
        fixed (byte* pRaw = raw)
        {
            var fromSpan = Utf8StringView.FromUtf8Span(raw.AsSpan(0, 3));
            spanLength = fromSpan.Length;
            spanEmbeddedByte = fromSpan[1];

            var fromPtrLen = Utf8StringView.FromPointerLength(pRaw, 3);
            ptrLenLength = fromPtrLen.Length;
            ptrLenEmbeddedByte = fromPtrLen[1];

            var fromCastedPtrLen = Utf8StringView.FromPointerLength(Ptr.FromPointer(pRaw).Cast<byte>(), 3);
            castedPtrLenLength = fromCastedPtrLen.Length;

            var fromPtr = Utf8StringView.FromPointer(pRaw);
            ptrLength = fromPtr.Length;
            ptrFirstByte = fromPtr[0];

            var fromCString = Utf8StringView.FromUtf8CString(Utf8CString.FromPointer(pRaw));
            cstrLength = fromCString.Length;
        }

        // Assert
        Assert.Equal(3, spanLength);
        Assert.Equal((byte)0, spanEmbeddedByte);
        Assert.Equal(3, ptrLenLength);
        Assert.Equal((byte)0, ptrLenEmbeddedByte);
        Assert.Equal(3, castedPtrLenLength);
        Assert.Equal(1, ptrLength);
        Assert.Equal((byte)'a', ptrFirstByte);
        Assert.Equal(1, cstrLength);
    }

    [Fact]
    public void FromPointer_AndFromUtf8CString_NullInputs_ReturnEmptyView()
    {
        // Arrange & Act
        var fromRawNull = Utf8StringView.FromPointer((byte*)null);
        var fromTypedNull = Utf8StringView.FromPointer(Ptr<byte>.Null);
        var fromNullCString = Utf8StringView.FromUtf8CString(Utf8CString.Null);

        // Assert
        Assert.True(fromRawNull.IsEmpty);
        Assert.Equal(0, fromRawNull.Length);
        Assert.True(fromTypedNull.IsEmpty);
        Assert.Equal(0, fromTypedNull.Length);
        Assert.True(fromNullCString.IsEmpty);
        Assert.Equal(0, fromNullCString.Length);
    }

    [Fact]
    public void IsAscii_AndIsValidUtf8_ClassifyAsciiUnicodeAndMalformedBytes()
    {
        // Arrange
        Span<byte> ascii = "Hello_123!"u8.ToArray();
        Span<byte> unicode = "Привет 🚀"u8.ToArray();
        byte[] invalid = [0xFF, 0x80];

        // Act
        var asciiView = Utf8StringView.FromUtf8Span(ascii);
        var unicodeView = Utf8StringView.FromUtf8Span(unicode);
        var invalidView = Utf8StringView.FromUtf8Span(invalid);

        // Assert
        Assert.True(asciiView.IsAscii);
        Assert.True(asciiView.IsValidUtf8);
        Assert.False(unicodeView.IsAscii);
        Assert.True(unicodeView.IsValidUtf8);
        Assert.False(invalidView.IsAscii);
        Assert.False(invalidView.IsValidUtf8);
    }

    [Fact]
    public void MutatingOperations_IndexersFillClearAndPinnableReference_ModifyUnderlyingBuffer()
    {
        // Arrange
        byte[] buffer = [1, 2, 3, 4];
        var view = Utf8StringView.FromUtf8Span(buffer);

        // Act
        view[0] = 42;
        view[^1] = 84;
        var firstAfterIndexers = buffer[0];
        var lastAfterIndexers = buffer[3];

        view.Fill(99);
        var filledSnapshot = buffer.ToArray();

        fixed (byte* pView = view)
        {
            pView[1] = 77;
        }

        var byteAfterPinWrite = buffer[1];
        view.Clear();
        bool emptyPinsToNull;
        fixed (byte* pEmpty = Utf8StringView.Empty)
        {
            emptyPinsToNull = pEmpty == null;
        }

        // Assert
        Assert.Equal((byte)42, firstAfterIndexers);
        Assert.Equal((byte)84, lastAfterIndexers);
        Assert.All(filledSnapshot, static b => Assert.Equal((byte)99, b));
        Assert.Equal((byte)77, byteAfterPinWrite);
        Assert.All(buffer, static b => Assert.Equal((byte)0, b));
        Assert.True(emptyPinsToNull);
    }

    [Fact]
    public void Slice_AndRangeIndexer_ReturnExpectedSubViews()
    {
        // Arrange
        var array = "hello"u8.ToArray();
        var view = Utf8StringView.FromUtf8Span(array);

        // Act
        var fromStart = view.Slice(1);
        var startAndLength = view.Slice(1, 2);
        var endEmpty = view.Slice(5, 0);
        var rangeSlice = view[1..^1];

        // Assert
        Assert.Equal("ello", fromStart.ToString());
        Assert.Equal("el", startAndLength.ToString());
        Assert.True(endEmpty.IsEmpty);
        Assert.Equal("ell", rangeSlice.ToString());
    }

    [Fact]
    public void Slice_OutOfBounds_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var array = "hello"u8.ToArray();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf8StringView.FromUtf8Span(array).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf8StringView.FromUtf8Span(array).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = Utf8StringView.FromUtf8Span(array).Slice(2, 4));
    }

    [Fact]
    public void CopyTo_TryCopyTo_ToArray_AndToUtf8String_CopyExpectedBytes()
    {
        // Arrange
        var source = "abc\0tail"u8.ToArray();
        var view = Utf8StringView.FromUtf8Span(source);
        var exactDestination = new byte[8];
        var largerDestination = new byte[10];
        var smallDestination = new byte[3];
        InlineBuffer16<byte> inlineDestination = default;

        // Act
        view.CopyTo(exactDestination);
        var copiedLarger = view.TryCopyTo(Utf8StringView.FromUtf8Span(largerDestination));
        var copiedInline = view.TryCopyTo(inlineDestination);
        var copiedSmall = view.TryCopyTo(smallDestination);
        var copiedEmpty = view.TryCopyTo(default);
        var arrayCopy = view.ToArray();
        arrayCopy[0] = (byte)'Z';
        var managedString = view.ToUtf8String();

        // Assert
        Assert.Equal(source, exactDestination);
        Assert.True(copiedLarger);
        Assert.Equal(source, largerDestination[..8]);
        Assert.True(copiedInline);
        Assert.Equal(source, inlineDestination.AsReadOnlySpan(0, 8).ToArray());
        Assert.False(copiedSmall);
        Assert.False(copiedEmpty);
        Assert.Equal((byte)'a', view[0]);
        Assert.Equal("abc", managedString.ToString());
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        byte[] source = [1, 2, 3];
        var shortDestination = new byte[2];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => Utf8StringView.FromUtf8Span(source).CopyTo(shortDestination));
    }

    [Fact]
    public void StaticNullTerminatedLengthAndHashCode_HandleNullEmptyTerminatedAndUnterminatedInputs()
    {
        // Arrange
        byte zero = 0;
        var terminated = "Hello, World!\0Extra"u8.ToArray();
        var unterminated = "NoTerminator"u8.ToArray();

        // Act
        var nullPtrLen = Utf8StringView.GetNullTerminatedLength(ReadOnlyPtr<byte>.Null);
        var nullPtrHash = Utf8StringView.GetNullTerminatedHashCode(ReadOnlyPtr<byte>.Null);
        var emptySpanLen = Utf8StringView.GetNullTerminatedLength(ReadOnlySpan<byte>.Empty);
        var emptyPtrHash = Utf8StringView.GetNullTerminatedHashCode(&zero);
        var emptySpanHash = Utf8StringView.GetHashCode(ReadOnlySpan<byte>.Empty);
        var unterminatedLen = Utf8StringView.GetNullTerminatedLength(unterminated);
        int terminatedPtrLen;
        int terminatedSpanLen;
        int terminatedPtrHash;
        int prefixSpanHash;
        fixed (byte* pTerminated = terminated)
        {
            terminatedPtrLen = Utf8StringView.GetNullTerminatedLength(pTerminated);
            terminatedSpanLen = Utf8StringView.GetNullTerminatedLength(terminated);
            terminatedPtrHash = Utf8StringView.GetNullTerminatedHashCode(pTerminated);
            prefixSpanHash = Utf8StringView.GetHashCode(terminated.AsSpan(0, 13));
        }

        // Assert
        Assert.Equal(0, nullPtrLen);
        Assert.Equal(0, nullPtrHash);
        Assert.Equal(0, emptySpanLen);
        Assert.Equal(emptySpanHash, emptyPtrHash);
        Assert.Equal(12, unterminatedLen);
        Assert.Equal(13, terminatedPtrLen);
        Assert.Equal(13, terminatedSpanLen);
        Assert.Equal(prefixSpanHash, terminatedPtrHash);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(15)]
    [InlineData(16)]
    [InlineData(17)]
    [InlineData(24)]
    [InlineData(32)]
    [InlineData(33)]
    [InlineData(48)]
    [InlineData(64)]
    [InlineData(65)]
    [InlineData(128)]
    public void GetHashCode_AllLengthBuckets_IsDeterministicAndSensitiveToEveryByte(int length)
    {
        // Arrange
        var bufferA = new byte[length];
        var bufferB = new byte[length];
        for (var i = 0; i < length; i++)
        {
            bufferA[i] = (byte)((i * 31 + 7) & 0x7F);
            bufferB[i] = bufferA[i];
        }

        // Act
        var baseHash = Utf8StringView.GetHashCode(bufferA);
        var copyHash = Utf8StringView.GetHashCode(bufferB);
        var allBitFlipsChangedHash = true;
        for (var position = 0; position < length; position++)
        {
            bufferB[position] ^= 0x01;
            if (Utf8StringView.GetHashCode(bufferB) == baseHash)
            {
                allBitFlipsChangedHash = false;
            }

            bufferB[position] ^= 0x01;
        }

        // Assert
        Assert.Equal(baseHash, copyHash);
        Assert.True(allBitFlipsChangedHash);
    }

    [Fact]
    public void GetHashCode_DistinctZeroFilledLengths_DoNotCollide()
    {
        // Arrange
        int[] bucketLengths = [0, 1, 2, 3, 4, 5, 8, 9, 16, 17, 24, 32, 33, 40, 48, 63, 64, 65, 128];
        var uniqueHashes = new HashSet<int>();

        // Act
        foreach (var length in bucketLengths)
        {
            uniqueHashes.Add(Utf8StringView.GetHashCode(new byte[length]));
        }

        // Assert
        Assert.Equal(bucketLengths.Length, uniqueHashes.Count);
    }

    [Fact]
    public void EqualsObject_AndGetHashCode_ThrowNotSupportedException()
    {
        // Arrange
        Action callEquals = static () => _ = Utf8StringView.Empty.Equals((object?)null);
        Action callGetHashCode = static () => _ = Utf8StringView.Empty.GetHashCode();

        // Act & Assert
        Assert.Throws<NotSupportedException>(callEquals);
        Assert.Throws<NotSupportedException>(callGetHashCode);
    }

    [Fact]
    public void Enumerators_RunesAndChars_DecodeUnicodeAndEmptyViews()
    {
        // Arrange
        const string sample = "AПривет€😀🚀";
        var expectedRunes = sample.EnumerateRunes().ToArray();
        Span<byte> utf8Bytes = Encoding.UTF8.GetBytes(sample);
        var view = Utf8StringView.FromUtf8Span(utf8Bytes);

        // Act
        var foreachRunes = new List<Rune>();
        foreach (var rune in view)
        {
            foreachRunes.Add(rune);
        }

        var enumeratedRunes = CollectRunes(view.EnumerateRunes());
        var enumeratedChars = CollectChars(view.EnumerateChars());
        var emptyHasChars = Utf8StringView.Empty.EnumerateChars().MoveNext();

        // Assert
        Assert.Equal(expectedRunes, foreachRunes);
        Assert.Equal(expectedRunes, enumeratedRunes);
        Assert.Equal(sample, enumeratedChars);
        Assert.False(emptyHasChars);
    }

    [Fact]
    public void ImplicitConversions_BetweenUtf8StringViewSpansAndReadOnlyView_PreserveContent()
    {
        // Arrange
        Span<byte> span = stackalloc byte[4];
        span[0] = 42;

        // Act
        Utf8StringView view = span;
        Span<byte> mutableSpan = view;
        ReadOnlySpan<byte> readOnlySpan = view;
        ReadOnlyUtf8StringView readOnlyView = view;

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal((byte)42, view[0]);
        Assert.Equal((byte)42, mutableSpan[0]);
        Assert.Equal((byte)42, readOnlySpan[0]);
        Assert.Equal((byte)42, readOnlyView[0]);
    }

    [Fact]
    public void Equals_CompareTo_Operators_AndAllowsRefStructGenerics_WorkAcrossViewsSpansAndUtf8Strings()
    {
        // Arrange
        Span<byte> alphaBufA = "alpha"u8.ToArray();
        Span<byte> alphaBufB = "alpha"u8.ToArray();
        Span<byte> betaBuf = "beta"u8.ToArray();
        var mutAlphaA = Utf8StringView.FromUtf8Span(alphaBufA);
        var mutAlphaB = Utf8StringView.FromUtf8Span(alphaBufB);
        var mutBeta = Utf8StringView.FromUtf8Span(betaBuf);
        ReadOnlyUtf8StringView roAlphaA = mutAlphaA;
        ReadOnlyUtf8StringView roAlphaB = alphaBufB;
        ReadOnlyUtf8StringView roBeta = "beta"u8;
        var u8Alpha = Utf8String.FromString("alpha");
        var u8Beta = Utf8String.FromString("beta");

        // Act
        var eqSelf = GenericEquals(mutAlphaA, mutAlphaA);
        var eqDistinctSpan = GenericEquals(mutAlphaA, mutAlphaB);
        var eqDifferent = GenericEquals(mutAlphaA, mutBeta);
        var eqRoSameSpan = mutAlphaA.Equals(roAlphaA);
        var eqRoDistinctSpan = mutAlphaA.Equals(roAlphaB);
        var eqRoDifferent = mutAlphaA.Equals(roBeta);
        var cmpMutLess = GenericCompare(mutAlphaA, mutBeta);
        var cmpRoEqual = mutAlphaA.CompareTo(roAlphaB);
        var cmpRoLess = mutAlphaA.CompareTo(roBeta);
        var viewOperatorsOk = mutAlphaA == mutAlphaB && !(mutAlphaA != mutAlphaB) && mutAlphaA != mutBeta && !(mutAlphaA == mutBeta);
        var roOperatorsOk = mutAlphaA == roAlphaB && roAlphaB == mutAlphaA && !(mutAlphaA != roAlphaB) && !(roAlphaB != mutAlphaA) && mutAlphaA != roBeta && roBeta != mutAlphaA;
        var spanOperatorsOk = mutAlphaA == alphaBufA && mutAlphaA == alphaBufB && alphaBufB == mutAlphaA && !(mutAlphaA != alphaBufB) && !(alphaBufB != mutAlphaA) && mutAlphaA != betaBuf && betaBuf != mutAlphaA;
        var roSpanOperatorsOk = mutAlphaA == (ReadOnlySpan<byte>)alphaBufA && mutAlphaA == "alpha"u8 && "alpha"u8 == mutAlphaA && !(mutAlphaA != "alpha"u8) && !("alpha"u8 != mutAlphaA) && mutAlphaA != "beta"u8 && "beta"u8 != mutAlphaA;
        var utf8StringOperatorsOk = mutAlphaA == u8Alpha && u8Alpha == mutAlphaA && !(mutAlphaA != u8Alpha) && !(u8Alpha != mutAlphaA) && mutAlphaA != u8Beta && u8Beta != mutAlphaA;
        var relationalOk = mutAlphaA < mutBeta && !(mutBeta < mutAlphaA) && mutAlphaA <= mutBeta && mutAlphaA <= mutAlphaB && !(mutBeta <= mutAlphaA) && mutBeta > mutAlphaA && !(mutAlphaA > mutBeta) && mutBeta >= mutAlphaA && mutAlphaA >= mutAlphaB && !(mutAlphaA >= mutBeta);

        // Assert
        Assert.True(eqSelf);
        Assert.True(eqDistinctSpan);
        Assert.False(eqDifferent);
        Assert.True(eqRoSameSpan);
        Assert.True(eqRoDistinctSpan);
        Assert.False(eqRoDifferent);
        Assert.True(cmpMutLess < 0);
        Assert.Equal(0, cmpRoEqual);
        Assert.True(cmpRoLess < 0);
        Assert.True(viewOperatorsOk);
        Assert.True(roOperatorsOk);
        Assert.True(spanOperatorsOk);
        Assert.True(roSpanOperatorsOk);
        Assert.True(utf8StringOperatorsOk);
        Assert.True(relationalOk);
    }

    [Fact]
    public void TryFormat_FormattableInterfaces_AndInterpolation_FormatSmallAndLargeBuffers()
    {
        // Arrange
        var largeCyrillic = new string('Я', 400);
        var largeBytes = Encoding.UTF8.GetBytes(largeCyrillic);
        var largeView = Utf8StringView.FromUtf8Span(largeBytes);
        Span<byte> sampleBytes = "Привет🚀"u8.ToArray();
        var sampleView = Utf8StringView.FromUtf8Span(sampleBytes);
        Span<char> charDst = stackalloc char[32];
        Span<byte> byteDst = stackalloc byte[32];
        var largeCharDst = new char[400];
        var largeUtf8Dst = new byte[820];

        // Act
        var largeCharOk = largeView.TryFormat(largeCharDst, out var largeCharsWritten);
        var largeInterpOk = System.Text.Unicode.Utf8.TryWrite(largeUtf8Dst, $"Header:{largeView}:Footer", out var largeBytesWritten);
        var directCharOk = sampleView.TryFormat(charDst, out var cw);
        var directCharFail = sampleView.TryFormat(charDst[..4], out var failedCw);
        var directByteOk = sampleView.TryFormat(byteDst, out var bw);
        var directByteFail = sampleView.TryFormat(byteDst[..6], out var failedBw);
        var formattableStr = FormatViaFormattable(sampleView, "G", CultureInfo.InvariantCulture);
        var spanFormattableOk = TryFormatViaSpanFormattable(sampleView, charDst, out var spanCw, "G", CultureInfo.InvariantCulture);
        var spanFormattableFail = TryFormatViaSpanFormattable(sampleView, charDst[..4], out _, default, null);
        var utf8FormattableOk = TryFormatViaUtf8SpanFormattable(sampleView, byteDst, out var spanBw, "G", CultureInfo.InvariantCulture);
        var utf8FormattableFail = TryFormatViaUtf8SpanFormattable(sampleView, byteDst[..6], out _, default, null);

        // Assert
        Assert.True(largeCharOk);
        Assert.Equal(400, largeCharsWritten);
        Assert.True(largeCharDst.AsSpan().SequenceEqual(largeCyrillic));
        Assert.True(largeInterpOk);
        Assert.Equal($"Header:{largeCyrillic}:Footer", Encoding.UTF8.GetString(largeUtf8Dst.AsSpan(0, largeBytesWritten)));
        Assert.True(directCharOk);
        Assert.Equal(8, cw);
        Assert.False(directCharFail);
        Assert.Equal(0, failedCw);
        Assert.True(directByteOk);
        Assert.Equal(16, bw);
        Assert.False(directByteFail);
        Assert.Equal(0, failedBw);
        Assert.Equal("Привет🚀", formattableStr);
        Assert.True(spanFormattableOk);
        Assert.Equal(8, spanCw);
        Assert.False(spanFormattableFail);
        Assert.True(utf8FormattableOk);
        Assert.Equal(16, spanBw);
        Assert.False(utf8FormattableFail);
    }
}
