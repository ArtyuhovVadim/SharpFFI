using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests;

public unsafe sealed partial class ReadOnlyPtrSpanTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial ReadOnlyPtrSpan<byte> MockReadOnlyScatterGather(
        ReadOnlyPtrSpan<char> wideName,
        ref ReadOnlyPtrSpan<int> window,
        out ReadOnlyPtrSpan<byte> tail,
        ReadOnlySpan<ReadOnlyPtrSpan<byte>> writeVectors);

    private static bool AreEqualViaOperators<TLeft, TRight>(TLeft left, TRight right)
        where TLeft : IEqualityOperators<TLeft, TRight, bool> => left == right && !(left != right);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocationFormatting(ReadOnlyPtrSpan<int> sample)
    {
        Span<char> charBuffer = stackalloc char[32];
        Span<byte> utf8Buffer = stackalloc byte[32];

        if (!sample.TryFormat(charBuffer, out var charsWritten) || !charBuffer[..charsWritten].SequenceEqual("0x1A2B[42]"))
            return false;

        if (!sample.TryFormat(utf8Buffer, out var bytesWritten) || !utf8Buffer[..bytesWritten].SequenceEqual("0x1A2B[42]"u8))
            return false;

        if (!ReadOnlyPtrSpan<int>.Empty.TryFormat(charBuffer[..6], out var emptyChars) || emptyChars != 6)
            return false;

        return !ReadOnlyPtrSpan<int>.Empty.TryFormat(charBuffer[..5], out _) &&
               !ReadOnlyPtr<int>.FromPointer(1).AsReadOnlyPtrSpan(10).TryFormat(utf8Buffer[..6], out _);
    }

    [Fact]
    public void SizeOf_ReadOnlyPtrSpan_MatchesTwoNativeWordsAndSequentialAbiLayout()
    {
        // Arrange
        var rawAddress = (nint)0x1234_5678;
        var pointer = ReadOnlyPtr<double>.FromPointer(rawAddress);
        var span = pointer.AsReadOnlyPtrSpan((nuint)42);

        // Act
        var structSize = sizeof(ReadOnlyPtrSpan<double>);
        var words = new ReadOnlySpan<nint>(&span, 2);

        // Assert
        Assert.Equal(2 * sizeof(nint), structSize);
        Assert.Equal(rawAddress, words[0]);
        Assert.Equal((nint)42, words[1]);
    }

    [Fact]
    public void Empty_AndDefault_HaveNullPointerZeroLengthsAndEmptyFormatting()
    {
        // Arrange & Act
        var empty = ReadOnlyPtrSpan<int>.Empty;
        ReadOnlyPtrSpan<int> defaultSpan = default;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.True(empty.Pointer.IsNull);
        Assert.Equal((nuint)0, empty.Length);
        Assert.Equal((nuint)0, empty.ByteLength);
        Assert.Equal("0x0[0]", empty.ToString());
        Assert.Equal(defaultSpan, empty);
    }

    [Fact]
    public void CtorAndCreate_ReadOnlyAndMutablePointers_InitializePointerAndByteLength()
    {
        // Arrange
        var mutablePointer = Ptr<int>.FromPointer(0x1000);
        var readOnlyPointer = mutablePointer.AsReadOnly();

        // Act
        var fromIntCtor = new ReadOnlyPtrSpan<int>(readOnlyPointer, 5);
        var fromNuintCtor = new ReadOnlyPtrSpan<int>(readOnlyPointer, (nuint)5);
        var fromRoIntCreate = ReadOnlyPtrSpan.Create(readOnlyPointer, 5);
        var fromRoNuintCreate = ReadOnlyPtrSpan.Create(readOnlyPointer, (nuint)5);
        var fromMutIntCreate = ReadOnlyPtrSpan.Create(mutablePointer, 5);
        var fromMutNuintCreate = ReadOnlyPtrSpan.Create(mutablePointer, (nuint)5);
        var nullZeroInt = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.Null, 0);
        var nullZeroNuint = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.Null, (nuint)0);

        // Assert
        Assert.False(fromIntCtor.IsEmpty);
        Assert.Equal(readOnlyPointer, fromIntCtor.Pointer);
        Assert.Equal((nuint)5, fromIntCtor.Length);
        Assert.Equal((nuint)(5 * sizeof(int)), fromIntCtor.ByteLength);
        Assert.Equal(fromIntCtor, fromNuintCtor);
        Assert.Equal(fromIntCtor, fromRoIntCreate);
        Assert.Equal(fromIntCtor, fromRoNuintCreate);
        Assert.Equal(fromIntCtor, fromMutIntCreate);
        Assert.Equal(fromIntCtor, fromMutNuintCreate);
        Assert.True(nullZeroInt.IsEmpty);
        Assert.True(nullZeroNuint.IsEmpty);
    }

    [Fact]
    public void CtorAndCreate_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var mutablePointer = Ptr<int>.FromPointer(0x1000);
        var readOnlyPointer = mutablePointer.AsReadOnly();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = new ReadOnlyPtrSpan<int>(readOnlyPointer, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyPtrSpan.Create(readOnlyPointer, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadOnlyPtrSpan.Create(mutablePointer, -1));
    }

    [Fact]
    public void CtorAndCreate_NullPointerWithNonZeroLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullReadOnly = ReadOnlyPtr<int>.Null;
        var nullMutable = Ptr<int>.Null;

        // Act & Assert
        Assert.Equal("pointer", Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyPtrSpan.Create(nullReadOnly, 1)).ParamName);
        Assert.Equal("pointer", Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyPtrSpan.Create(nullReadOnly, (nuint)1)).ParamName);
        Assert.Equal("pointer", Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyPtrSpan.Create(nullMutable, 1)).ParamName);
        Assert.Equal("pointer", Assert.Throws<ArgumentNullException>(() => _ = ReadOnlyPtrSpan.Create(nullMutable, (nuint)1)).ParamName);
    }

    [Fact]
    public void ByteLength_WhenProductOverflowsNuint_ThrowsOverflowException()
    {
        // Arrange
        var hugeSpan = new ReadOnlyPtrSpan<int>(ReadOnlyPtr<int>.FromPointer(0x1000), nuint.MaxValue);

        // Act & Assert
        Assert.Throws<OverflowException>(() => _ = hugeSpan.ByteLength);
    }

    [Fact]
    public void Deconstruct_ExtractsReadOnlyPointerAndLength()
    {
        // Arrange
        var pointer = ReadOnlyPtr<int>.FromPointer(0x1234);
        var span = ReadOnlyPtrSpan.Create(pointer, (nuint)42);

        // Act
        var (deconstructedPointer, deconstructedLength) = span;

        // Assert
        Assert.Equal(pointer, deconstructedPointer);
        Assert.Equal((nuint)42, deconstructedLength);
    }

    [Fact]
    public void Indexers_IntNintNuintAndSystemIndex_ReturnReadOnlyReferences()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 200, 300, 40, 999]);
        var span = buffer.AsReadOnlyPtrSpan();

        // Act
        ref readonly var first = ref span[0];
        ref readonly var second = ref span[(nint)1];
        ref readonly var third = ref span[(nuint)2];
        ref readonly var fourth = ref span[new Index(3)];
        ref readonly var last = ref span[^1];

        // Assert
        Assert.Equal(10, first);
        Assert.Equal(200, second);
        Assert.Equal(300, third);
        Assert.Equal(40, fourth);
        Assert.Equal(999, last);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Indexers_OutOfRangeIntAndNint_ThrowIndexOutOfRangeException(int invalidIndex)
    {
        // Arrange
        var span = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), 5);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[invalidIndex]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[(nint)invalidIndex]);
    }

    [Fact]
    public void Indexers_OutOfRangeNuintAndSystemIndex_ThrowIndexOutOfRangeException()
    {
        // Arrange
        var span = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[(nuint)42]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[new Index(42)]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[^0]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[^43]);
    }

    [Fact]
    public void RangeIndexer_ValidRanges_ReturnsExpectedSubSpansAndInlineListChunks()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50, 60]);
        var span = buffer.AsReadOnlyPtrSpan();

        // Act
        var middleSlice = span[1..^3];
        var emptyTail = span[^0..^0];
        InlineList<ReadOnlyPtrSpan<int>, InlineBuffer4<ReadOnlyPtrSpan<int>>> chunks = new([span[..2], span[2..]]);

        // Assert
        Assert.Equal([20, 30], middleSlice.ToArray());
        Assert.True(emptyTail.IsEmpty);
        Assert.Equal(2, chunks.Count);
        Assert.Equal((nuint)4, chunks[1].Length);
    }

    [Fact]
    public void RangeIndexer_64BitSpanExceedingInt32MaxValue_SlicesFromEndWithoutOverflow()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeLength = (nuint)int.MaxValue + 100u;
        var hugeSpan = ReadOnlyPtrSpan.Create(Ptr<byte>.FromPointer(0x1000_0000), hugeLength);

        // Act
        var hugeTail = hugeSpan[^10..];
        var hugeMiddle = hugeSpan[50..^50];

        // Assert
        Assert.Equal((nuint)10, hugeTail.Length);
        Assert.Equal((nuint)int.MaxValue, hugeMiddle.Length);
    }

    [Fact]
    public void RangeIndexer_64BitInvertedFromEndRange_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeSpan = ReadOnlyPtrSpan.Create(Ptr<byte>.FromPointer(0x1000_0000), (nuint)int.MaxValue + 100u);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = hugeSpan[^10..^20]);
    }

    [Fact]
    public void RangeIndexer_InvalidRanges_ThrowArgumentOutOfRangeExceptionWithRangeParamName()
    {
        // Arrange
        var span = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Equal("range", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span[5..3]).ParamName);
        Assert.Equal("range", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span[0..43]).ParamName);
        Assert.Equal("range", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span[^43..]).ParamName);
        Assert.Equal("range", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span[..^43]).ParamName);
    }

    [Fact]
    public void Slice_IntAndNuintOverloads_ReturnExpectedSubSpansAndEmptyTails()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var span = buffer.AsReadOnlyPtrSpan();

        // Act
        var fromIntStart = span.Slice(2);
        var fromIntStartLength = span.Slice(1, 2);
        var fromNuintStart = span.Slice((nuint)2);
        var fromNuintStartLength = span.Slice((nuint)1, (nuint)2);
        var emptyAtEndInt = span.Slice(5);
        var emptyAtEndNuint = span.Slice((nuint)5, (nuint)0);

        // Assert
        Assert.Equal([30, 40, 50], fromIntStart.ToArray());
        Assert.Equal([20, 30], fromIntStartLength.ToArray());
        Assert.Equal([30, 40, 50], fromNuintStart.ToArray());
        Assert.Equal([20, 30], fromNuintStartLength.ToArray());
        Assert.True(emptyAtEndInt.IsEmpty);
        Assert.True(emptyAtEndNuint.IsEmpty);
    }

    [Fact]
    public void Slice_OutOfRangeStart_ThrowsArgumentOutOfRangeExceptionWithStartParamName()
    {
        // Arrange
        var span = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(-1)).ParamName);
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(43)).ParamName);
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)43)).ParamName);
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(-1, 2)).ParamName);
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(43, 0)).ParamName);
        Assert.Equal("start", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)43, (nuint)0)).ParamName);
    }

    [Fact]
    public void Slice_OutOfRangeLengthOrOverflow_ThrowsArgumentOutOfRangeExceptionWithLengthParamName()
    {
        // Arrange
        var span = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(10, -1)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(10, 33)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)10, (nuint)33)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)10, nuint.MaxValue)).ParamName);
    }

    [Fact]
    public void Projections_AsReadOnlySpanAsReadOnlyBytesAndToArray_PreserveElements()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([200, 300, 40]);
        var readOnlySpan = buffer.AsReadOnlyPtrSpan();

        // Act
        var stackSpan = readOnlySpan.AsReadOnlySpan();
        var byteSpan = readOnlySpan.AsReadOnlyBytes();
        var copiedArray = readOnlySpan.ToArray();

        // Assert
        Assert.True(stackSpan.SequenceEqual([200, 300, 40]));
        Assert.Equal((nuint)(3 * sizeof(int)), byteSpan.Length);
        Assert.Equal(buffer.AsPtrSpan().AsReadOnlyBytes(), byteSpan);
        Assert.Equal([200, 300, 40], copiedArray);
    }

    [Fact]
    public void AsReadOnlySpan_WhenLengthExceedsInt32MaxValue_ThrowsOverflowException()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeSpan = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer(0x1000), (nuint)int.MaxValue + 1u);

        // Act & Assert
        Assert.Throws<OverflowException>(() => _ = hugeSpan.AsReadOnlySpan());
    }

    [Fact]
    public void CopyToAndTryCopyTo_ManagedSpan_CopyElementsAndHandleEmptyAndShortTryCopy()
    {
        // Arrange
        using var sourceBuffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40]);
        var sourceSpan = sourceBuffer.AsReadOnlyPtrSpan();
        Span<int> exactDestination = stackalloc int[4];
        Span<int> tryDestination = stackalloc int[4];
        Span<int> shortDestination = stackalloc int[2];

        // Act
        ReadOnlyPtrSpan<int>.Empty.CopyTo(Span<int>.Empty);
        var emptyTryOk = ReadOnlyPtrSpan<int>.Empty.TryCopyTo(Span<int>.Empty);
        sourceSpan.CopyTo(exactDestination);
        var tryExactOk = sourceSpan.TryCopyTo(tryDestination);
        var tryShortOk = sourceSpan.TryCopyTo(shortDestination);

        // Assert
        Assert.True(emptyTryOk);
        Assert.Equal([10, 20, 30, 40], exactDestination.ToArray());
        Assert.True(tryExactOk);
        Assert.Equal([10, 20, 30, 40], tryDestination.ToArray());
        Assert.False(tryShortOk);
    }

    [Fact]
    public void CopyTo_ShorterManagedSpanOrPtrSpan_ThrowsArgumentExceptionWithDestinationParamName()
    {
        // Arrange
        using var sourceBuffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40]);
        var sourceSpan = sourceBuffer.AsReadOnlyPtrSpan();
        var shortPtrDestination = sourceBuffer.AsPtrSpan(0, 2);
        int[] shortManaged = [0, 0];

        // Act & Assert
        Assert.Equal("destination", Assert.Throws<ArgumentException>(() => sourceSpan.CopyTo(shortManaged.AsSpan())).ParamName);
        Assert.Equal("destination", Assert.Throws<ArgumentException>(() => sourceSpan.CopyTo(shortPtrDestination)).ParamName);
    }

    [Fact]
    public void CopyToAndTryCopyTo_PtrSpan_HandleDisjointOverlappingEmptyAndShortTryCopy()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([1, 1, 2, 3, 4, 6]);
        var fullMutable = buffer.AsPtrSpan();
        var fullReadOnly = fullMutable.AsReadOnly();
        using var separateBuffer = NativeBuffer<int>.Allocate(6, clear: true);
        var separateDestination = separateBuffer.AsPtrSpan();

        // Act
        ReadOnlyPtrSpan<int>.Empty.CopyTo(PtrSpan<int>.Empty);
        var emptyTryOk = ReadOnlyPtrSpan<int>.Empty.TryCopyTo(PtrSpan<int>.Empty);
        fullReadOnly.CopyTo(separateDestination);
        var overlapTryOk = fullReadOnly[1..5].TryCopyTo(fullMutable[..4]);
        var tryShortOk = fullReadOnly.TryCopyTo(fullMutable[..3]);

        // Assert
        Assert.True(emptyTryOk);
        Assert.Equal([1, 1, 2, 3, 4, 6], separateDestination.ToArray());
        Assert.True(overlapTryOk);
        Assert.Equal([1, 2, 3, 4, 4, 6], fullMutable.ToArray());
        Assert.False(tryShortOk);
    }

    [Fact]
    public void GetPinnableReference_EmptyAndNonEmptyReadOnlyPtrSpan_SupportsFixedStatement()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var nonEmptySpan = buffer.AsReadOnlyPtrSpan();
        var emptySpan = ReadOnlyPtrSpan<int>.Empty;
        int* emptyAddress;
        int* nonEmptyAddress;
        int lastValue;

        // Act
        fixed (int* pinnedEmpty = emptySpan)
        fixed (int* pinnedNonEmpty = nonEmptySpan)
        {
            emptyAddress = pinnedEmpty;
            nonEmptyAddress = pinnedNonEmpty;
            lastValue = pinnedNonEmpty[4];
        }

        // Assert
        Assert.True(emptyAddress is null);
        Assert.True(nonEmptyAddress == buffer.Pointer);
        Assert.Equal(50, lastValue);
    }

    [Fact]
    public void GetEnumerator_ForeachByRefReadOnly_SumsAllElements()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var readOnlySpan = buffer.AsReadOnlyPtrSpan();
        var sum = 0;

        // Act
        foreach (ref readonly var item in readOnlySpan)
        {
            sum += item;
        }

        // Assert
        Assert.Equal(150, sum);
    }

    [Fact]
    public void EqualsGetHashCodeAndEqualityOperators_CompareAddressAndLengthAcrossReadOnlyAndMutable()
    {
        // Arrange
        var ptrA = ReadOnlyPtr<int>.FromPointer(0x1000);
        var ptrB = ReadOnlyPtr<int>.FromPointer(0x2000);
        var span = ReadOnlyPtrSpan.Create(ptrA, 4);
        var sameSpan = ReadOnlyPtrSpan.Create(ptrA, 4);
        var differentLength = ReadOnlyPtrSpan.Create(ptrA, 2);
        var differentAddress = ReadOnlyPtrSpan.Create(ptrB, 4);
        var matchingMutable = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 4);
        var shorterMutable = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 2);

        // Act
        var eqSame = span.Equals(sameSpan);
        var eqDiffLength = span.Equals(differentLength);
        var eqDiffAddress = span.Equals(differentAddress);
        var eqMutable = span.Equals(matchingMutable);
        var eqShorterMutable = span.Equals(shorterMutable);
        var eqBoxedSame = span.Equals((object)sameSpan);
        var eqBoxedMutable = span.Equals((object)matchingMutable);
        var eqNull = span.Equals((object?)null);
        var eqWrongType = span.Equals((object)"invalid");
        var opEqual = span == sameSpan;
        var opNotEqual = span != differentLength;
        var opEqualMut = span == matchingMutable;
        var opNotEqualMut = span != shorterMutable;
        var genericRo = AreEqualViaOperators(span, sameSpan);
        var genericMut = AreEqualViaOperators(span, matchingMutable);
        var genericNotEqual = AreEqualViaOperators(span, shorterMutable);

        // Assert
        Assert.True(eqSame);
        Assert.False(eqDiffLength);
        Assert.False(eqDiffAddress);
        Assert.True(eqMutable);
        Assert.False(eqShorterMutable);
        Assert.True(eqBoxedSame);
        Assert.True(eqBoxedMutable);
        Assert.False(eqNull);
        Assert.False(eqWrongType);
        Assert.Equal(matchingMutable.GetHashCode(), span.GetHashCode());
        Assert.True(opEqual);
        Assert.True(opNotEqual);
        Assert.True(opEqualMut);
        Assert.True(opNotEqualMut);
        Assert.True(genericRo);
        Assert.True(genericMut);
        Assert.False(genericNotEqual);
    }

    [Fact]
    public void ToStringAndTryFormat_CharAndUtf8Spans_FormatDefaultCustomAndRejectShortBuffers()
    {
        // Arrange
        var sample = ReadOnlyPtrSpan.Create(ReadOnlyPtr<int>.FromPointer((nuint)0x2A), 123);
        Span<char> charBuffer = stackalloc char[32];
        Span<byte> utf8Buffer = stackalloc byte[32];

        // Act
        var defaultString = sample.ToString();
        var customString = sample.ToString("x4", CultureInfo.InvariantCulture);

        var charDefaultOk = sample.TryFormat(charBuffer, out var charDefaultLen);
        var charDefaultText = new string(charBuffer[..charDefaultLen]);
        var charCustomOk = sample.TryFormat(charBuffer, out var charCustomLen, "X4", CultureInfo.InvariantCulture);
        var charCustomText = new string(charBuffer[..charCustomLen]);
        var charTinyOk = sample.TryFormat(charBuffer[..2], out var charTinyLen);
        var charNoBracketSpaceOk = sample.TryFormat(charBuffer[..6], out var charNoBracketLen);
        var charShortLengthDigitsOk = sample.TryFormat(charBuffer[..7], out var charShortDigitsLen);

        var utf8DefaultOk = sample.TryFormat(utf8Buffer, out var utf8DefaultLen);
        var utf8DefaultText = Encoding.UTF8.GetString(utf8Buffer[..utf8DefaultLen]);
        var utf8CustomOk = sample.TryFormat(utf8Buffer, out var utf8CustomLen, "X4", CultureInfo.InvariantCulture);
        var utf8CustomText = Encoding.UTF8.GetString(utf8Buffer[..utf8CustomLen]);
        var utf8TinyOk = sample.TryFormat(utf8Buffer[..2], out var utf8TinyLen);
        var utf8NoBracketSpaceOk = sample.TryFormat(utf8Buffer[..6], out var utf8NoBracketLen);
        var utf8ShortLengthDigitsOk = sample.TryFormat(utf8Buffer[..7], out var utf8ShortDigitsLen);

        // Assert
        Assert.Equal("0x2A[123]", defaultString);
        Assert.Equal("002a[123]", customString);
        Assert.True(charDefaultOk);
        Assert.Equal("0x2A[123]", charDefaultText);
        Assert.True(charCustomOk);
        Assert.Equal("002A[123]", charCustomText);
        Assert.False(charTinyOk);
        Assert.Equal(0, charTinyLen);
        Assert.False(charNoBracketSpaceOk);
        Assert.Equal(0, charNoBracketLen);
        Assert.False(charShortLengthDigitsOk);
        Assert.Equal(0, charShortDigitsLen);

        Assert.True(utf8DefaultOk);
        Assert.Equal("0x2A[123]", utf8DefaultText);
        Assert.True(utf8CustomOk);
        Assert.Equal("002A[123]", utf8CustomText);
        Assert.False(utf8TinyOk);
        Assert.Equal(0, utf8TinyLen);
        Assert.False(utf8NoBracketSpaceOk);
        Assert.Equal(0, utf8NoBracketLen);
        Assert.False(utf8ShortLengthDigitsOk);
        Assert.Equal(0, utf8ShortDigitsLen);
    }

    [Fact]
    public void TryFormat_CharAndUtf8Spans_AllocatesZeroManagedBytes()
    {
        // Arrange
        var formatSample = ReadOnlyPtr<int>.FromPointer(0x1A2B).AsReadOnlyPtrSpan(42);
        _ = RunZeroAllocationFormatting(formatSample);

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var succeeded = RunZeroAllocationFormatting(formatSample);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Assert
        Assert.True(succeeded);
        Assert.Equal(0L, allocatedBytes);
    }
}
