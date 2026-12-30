using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe sealed partial class PtrSpanTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial PtrSpan<byte> MockScatterGatherIo(
        FfiPacket packet,
        ReadOnlyPtrSpan<char> wideName,
        ref PtrSpan<int> mutableWindow,
        out ReadOnlyPtrSpan<byte> tail,
        Span<PtrSpan<byte>> readVectors,
        ReadOnlySpan<ReadOnlyPtrSpan<byte>> writeVectors);

    private static bool AreEqualViaOperators<TLeft, TRight>(TLeft left, TRight right)
        where TLeft : IEqualityOperators<TLeft, TRight, bool> => left == right && !(left != right);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocationFormatting(PtrSpan<int> sample)
    {
        Span<char> charBuffer = stackalloc char[32];
        Span<byte> utf8Buffer = stackalloc byte[32];

        if (!sample.TryFormat(charBuffer, out var charsWritten) || !charBuffer[..charsWritten].SequenceEqual("0x1A2B[42]"))
            return false;

        if (!sample.TryFormat(utf8Buffer, out var bytesWritten) || !utf8Buffer[..bytesWritten].SequenceEqual("0x1A2B[42]"u8))
            return false;

        if (!PtrSpan<int>.Empty.TryFormat(charBuffer[..6], out var emptyChars) || emptyChars != 6)
            return false;

        return !PtrSpan<int>.Empty.TryFormat(charBuffer[..5], out _) &&
               !Ptr<int>.FromPointer(1).AsPtrSpan(10).TryFormat(utf8Buffer[..6], out _);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunZeroAllocationPipeline(NativeUtf8CString headerString, PtrSpan<int> values)
    {
        var packet = new FfiPacket
        {
            Id = 7,
            Header = headerString.AsReadOnlyPtrSpan(),
            Values = values.Slice(0, 4)
        };

        return packet.Header.Slice(0, 4).AsReadOnlyUtf8View().Equals("WGPU"u8) && packet.Values[0] == 10;
    }

    [Fact]
    public void SizeOf_PtrSpan_MatchesTwoNativeWordsAndSequentialAbiLayout()
    {
        // Arrange
        var rawAddress = (nint)0x1234_5678;
        var pointer = Ptr<int>.FromPointer(rawAddress);
        var span = pointer.AsPtrSpan((nuint)42);

        // Act
        var byteSpanSize = sizeof(PtrSpan<byte>);
        var charSpanSize = sizeof(PtrSpan<char>);
        var words = new ReadOnlySpan<nint>(&span, 2);

        // Assert
        Assert.Equal(2 * sizeof(nint), byteSpanSize);
        Assert.Equal(2 * sizeof(nint), charSpanSize);
        Assert.Equal(rawAddress, words[0]);
        Assert.Equal((nint)42, words[1]);
    }

    [Fact]
    public void Empty_AndDefault_HaveNullPointerZeroLengthsAndEmptyFormatting()
    {
        // Arrange & Act
        var empty = PtrSpan<int>.Empty;
        PtrSpan<int> defaultSpan = default;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.True(empty.Pointer.IsNull);
        Assert.Equal((nuint)0, empty.Length);
        Assert.Equal((nuint)0, empty.ByteLength);
        Assert.Equal("0x0[0]", empty.ToString());
        Assert.Equal(defaultSpan, empty);
    }

    [Fact]
    public void CtorAndCreate_ValidPointerAndZeroLengthNull_InitializePointerAndByteLength()
    {
        // Arrange
        var pointer = Ptr<int>.FromPointer(0x1000);

        // Act
        var fromIntCtor = new PtrSpan<int>(pointer, 5);
        var fromNuintCtor = new PtrSpan<int>(pointer, (nuint)5);
        var fromIntCreate = PtrSpan.Create(pointer, 5);
        var fromNuintCreate = PtrSpan.Create(pointer, (nuint)5);
        var nullZeroInt = PtrSpan.Create(Ptr<int>.Null, 0);
        var nullZeroNuint = PtrSpan.Create(Ptr<int>.Null, (nuint)0);

        // Assert
        Assert.False(fromIntCtor.IsEmpty);
        Assert.Equal(pointer, fromIntCtor.Pointer);
        Assert.Equal((nuint)5, fromIntCtor.Length);
        Assert.Equal((nuint)(5 * sizeof(int)), fromIntCtor.ByteLength);
        Assert.Equal(fromIntCtor, fromNuintCtor);
        Assert.Equal(fromIntCtor, fromIntCreate);
        Assert.Equal(fromIntCtor, fromNuintCreate);
        Assert.True(nullZeroInt.IsEmpty);
        Assert.True(nullZeroNuint.IsEmpty);
    }

    [Fact]
    public void CtorAndCreate_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var pointer = Ptr<int>.FromPointer(0x1000);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = new PtrSpan<int>(pointer, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = PtrSpan.Create(pointer, -1));
    }

    [Fact]
    public void CtorAndCreate_NullPointerWithNonZeroLength_ThrowsArgumentNullException()
    {
        // Arrange
        var nullPointer = Ptr<int>.Null;

        // Act & Assert
        var intException = Assert.Throws<ArgumentNullException>(() => _ = PtrSpan.Create(nullPointer, 1));
        var nuintException = Assert.Throws<ArgumentNullException>(() => _ = PtrSpan.Create(nullPointer, (nuint)1));
        Assert.Equal("pointer", intException.ParamName);
        Assert.Equal("pointer", nuintException.ParamName);
    }

    [Fact]
    public void ByteLength_WhenProductOverflowsNuint_ThrowsOverflowException()
    {
        // Arrange
        var hugeSpan = new PtrSpan<int>(Ptr<int>.FromPointer(0x1000), nuint.MaxValue);

        // Act & Assert
        Assert.Throws<OverflowException>(() => _ = hugeSpan.ByteLength);
    }

    [Fact]
    public void Deconstruct_ExtractsPointerAndLength()
    {
        // Arrange
        var pointer = Ptr<int>.FromPointer(0x1234);
        var span = PtrSpan.Create(pointer, (nuint)42);

        // Act
        var (deconstructedPointer, deconstructedLength) = span;

        // Assert
        Assert.Equal(pointer, deconstructedPointer);
        Assert.Equal((nuint)42, deconstructedLength);
    }

    [Fact]
    public void Indexers_IntNintNuintAndSystemIndex_ReadAndMutateElementsInPlace()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var span = buffer.AsPtrSpan();

        // Act
        span[0] = 100;
        span[(nint)1] = 200;
        span[(nuint)2] = 300;
        span[new Index(3)] = 400;
        span[^1] = 500;

        // Assert
        Assert.Equal(100, span[0]);
        Assert.Equal(200, span[(nint)1]);
        Assert.Equal(300, span[(nuint)2]);
        Assert.Equal(400, span[new Index(3)]);
        Assert.Equal(500, span[^1]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(5)]
    public void Indexers_OutOfRangeIntAndNint_ThrowIndexOutOfRangeException(int invalidIndex)
    {
        // Arrange
        var span = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 5);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[invalidIndex]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[(nint)invalidIndex]);
    }

    [Fact]
    public void Indexers_OutOfRangeNuintAndSystemIndex_ThrowIndexOutOfRangeException()
    {
        // Arrange
        var span = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[(nuint)42]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[new Index(42)]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[^0]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = span[^43]);
    }

    [Fact]
    public void RangeIndexer_ValidRanges_ReturnsExpectedSubSpans()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50, 60]);
        var span = buffer.AsPtrSpan();

        // Act
        var middleSlice = span[1..^2];
        var emptyTail = span[^0..^0];

        // Assert
        Assert.Equal([20, 30, 40], middleSlice.ToArray());
        Assert.True(emptyTail.IsEmpty);
    }

    [Fact]
    public void RangeIndexer_64BitSpanExceedingInt32MaxValue_SlicesFromEndWithoutOverflow()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeLength = (nuint)int.MaxValue + 100u;
        var hugeSpan = PtrSpan.Create(Ptr<byte>.FromPointer(0x1000_0000), hugeLength);

        // Act
        var hugeTail = hugeSpan[^10..];

        // Assert
        Assert.Equal((nuint)10, hugeTail.Length);
        Assert.Equal(hugeSpan.Pointer + (hugeLength - 10u), hugeTail.Pointer);
    }

    [Fact]
    public void Indexer_64BitSpanExceedingInt32MaxValue_FromEndZeroThrowsIndexOutOfRangeException()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeSpan = PtrSpan.Create(Ptr<byte>.FromPointer(0x1000_0000), (nuint)int.MaxValue + 100u);

        // Act & Assert
        Assert.Throws<IndexOutOfRangeException>(() => _ = hugeSpan[^0]);
    }

    [Fact]
    public void RangeIndexer_InvalidRanges_ThrowArgumentOutOfRangeExceptionWithRangeParamName()
    {
        // Arrange
        var span = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 42);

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
        var span = buffer.AsPtrSpan();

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
        var span = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 42);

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
        var span = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), 42);

        // Act & Assert
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(10, -1)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice(10, 33)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)10, (nuint)33)).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = span.Slice((nuint)10, nuint.MaxValue)).ParamName);
    }

    [Fact]
    public void Clear_EmptyAndNonEmptySpans_ZeroesTargetMemorySafely()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 200, 300, 40, 50, 999]);
        var middleSlice = buffer.AsPtrSpan(1, 3);
        var emptySpan = PtrSpan<int>.Empty;

        // Act
        emptySpan.Clear();
        middleSlice.Clear();

        // Assert
        Assert.Equal([10, 0, 0, 0, 50, 999], buffer.AsReadOnlySpan().ToArray());
    }

    [Fact]
    public void Fill_EmptySingleByteAndMultiByteSpans_PopulatesAllElements()
    {
        // Arrange
        using var intBuffer = NativeBuffer<int>.FromSpan([1, 2, 3, 4]);
        var intSpan = intBuffer.AsPtrSpan();
        var byteTail = intSpan.AsBytes()[^4..];

        // Act
        PtrSpan<byte>.Empty.Fill(0xAB);
        PtrSpan<int>.Empty.Fill(42);
        intSpan[..3].Fill(100);
        byteTail.Fill(0x7F);

        // Assert
        Assert.Equal([100, 100, 100], intSpan[..3].ToArray());
        Assert.Equal([0x7F, 0x7F, 0x7F, 0x7F], byteTail.ToArray());
    }

    [Fact]
    public void Projections_AsReadOnlyAsSpanAsReadOnlySpanAsBytesAndToArray_PreserveElements()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30]);
        var mutableSpan = buffer.AsPtrSpan();

        // Act
        var asSpan = mutableSpan.AsSpan();
        asSpan[1] = 200;
        var asReadOnlySpan = mutableSpan.AsReadOnlySpan();
        var asReadOnlyPtrSpan = mutableSpan.AsReadOnly();
        ReadOnlyPtrSpan<int> implicitReadOnly = mutableSpan;
        var asBytes = mutableSpan.AsBytes();
        var asReadOnlyBytes = mutableSpan.AsReadOnlyBytes();
        var copiedArray = mutableSpan.ToArray();

        // Assert
        Assert.True(asReadOnlySpan.SequenceEqual([10, 200, 30]));
        Assert.Equal(asReadOnlyPtrSpan, implicitReadOnly);
        Assert.Equal((nuint)(3 * sizeof(int)), asBytes.Length);
        Assert.Equal(asBytes.AsReadOnly(), asReadOnlyBytes);
        Assert.Equal([10, 200, 30], copiedArray);
    }

    [Fact]
    public void AsSpanAndAsReadOnlySpan_WhenLengthExceedsInt32MaxValue_ThrowOverflowException()
    {
        // Arrange
        if (sizeof(nuint) != 8)
            return;

        var hugeSpan = PtrSpan.Create(Ptr<int>.FromPointer(0x1000), (nuint)int.MaxValue + 1u);

        // Act & Assert
        Assert.Throws<OverflowException>(() => _ = hugeSpan.AsSpan());
        Assert.Throws<OverflowException>(() => _ = hugeSpan.AsReadOnlySpan());
    }

    [Fact]
    public void CopyToAndTryCopyTo_ManagedSpan_CopyElementsAndHandleEmptyAndShortTryCopy()
    {
        // Arrange
        using var sourceBuffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40]);
        var sourceSpan = sourceBuffer.AsPtrSpan();
        Span<int> exactDestination = stackalloc int[4];
        Span<int> tryDestination = stackalloc int[4];
        Span<int> shortDestination = stackalloc int[2];

        // Act
        PtrSpan<int>.Empty.CopyTo(Span<int>.Empty);
        var emptyTryOk = PtrSpan<int>.Empty.TryCopyTo(Span<int>.Empty);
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
        var sourceSpan = sourceBuffer.AsPtrSpan();
        int[] shortManaged = [0, 0];

        // Act & Assert
        Assert.Equal("destination", Assert.Throws<ArgumentException>(() => sourceSpan.CopyTo(shortManaged.AsSpan())).ParamName);
        Assert.Equal("destination", Assert.Throws<ArgumentException>(() => sourceSpan.CopyTo(sourceSpan[..2])).ParamName);
    }

    [Fact]
    public void CopyToAndTryCopyTo_PtrSpan_HandleDisjointOverlappingEmptyAndShortTryCopy()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([1, 2, 3, 4, 5, 6]);
        var fullSpan = buffer.AsPtrSpan();
        using var separateBuffer = NativeBuffer<int>.Allocate(6, clear: true);
        var separateSpan = separateBuffer.AsPtrSpan();

        // Act
        PtrSpan<int>.Empty.CopyTo(PtrSpan<int>.Empty);
        var emptyTryOk = PtrSpan<int>.Empty.TryCopyTo(PtrSpan<int>.Empty);
        fullSpan[..4].CopyTo(fullSpan[1..5]);
        var afterOverlappingCopyTo = fullSpan.ToArray();
        var tryCopyOk = fullSpan.TryCopyTo(separateSpan);
        var tryShortOk = fullSpan.TryCopyTo(fullSpan[..3]);

        // Assert
        Assert.True(emptyTryOk);
        Assert.Equal([1, 1, 2, 3, 4, 6], afterOverlappingCopyTo);
        Assert.True(tryCopyOk);
        Assert.Equal([1, 1, 2, 3, 4, 6], separateSpan.ToArray());
        Assert.False(tryShortOk);
    }

    [Fact]
    public void GetPinnableReference_EmptyAndNonEmptyPtrSpan_SupportsFixedStatement()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30]);
        var nonEmptySpan = buffer.AsPtrSpan();
        var emptySpan = PtrSpan<int>.Empty;
        int* emptyAddress;
        int* nonEmptyAddress;
        int firstValue;

        // Act
        fixed (int* pinnedEmpty = emptySpan)
        fixed (int* pinnedNonEmpty = nonEmptySpan)
        {
            emptyAddress = pinnedEmpty;
            nonEmptyAddress = pinnedNonEmpty;
            firstValue = pinnedNonEmpty[0];
        }

        // Assert
        Assert.True(emptyAddress is null);
        Assert.True(nonEmptyAddress == buffer.Pointer);
        Assert.Equal(10, firstValue);
    }

    [Fact]
    public void GetEnumerator_ForeachByRef_IteratesAndMutatesElements()
    {
        // Arrange
        using var buffer = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var span = buffer.AsPtrSpan();
        var sumBeforeMutation = 0;

        // Act
        foreach (ref var item in span)
        {
            sumBeforeMutation += item;
            item *= 2;
        }

        // Assert
        Assert.Equal(150, sumBeforeMutation);
        Assert.Equal([20, 40, 60, 80, 100], span.ToArray());
    }

    [Fact]
    public void EqualsGetHashCodeAndEqualityOperators_CompareAddressAndLengthAcrossMutableAndReadOnly()
    {
        // Arrange
        var ptrA = Ptr<int>.FromPointer(0x1000);
        var ptrB = Ptr<int>.FromPointer(0x2000);
        var span = PtrSpan.Create(ptrA, 4);
        var sameSpan = PtrSpan.Create(ptrA, 4);
        var differentLength = PtrSpan.Create(ptrA, 2);
        var differentAddress = PtrSpan.Create(ptrB, 4);
        var matchingReadOnly = span.AsReadOnly();
        var shorterReadOnly = differentLength.AsReadOnly();

        // Act
        var eqSame = span.Equals(sameSpan);
        var eqDiffLength = span.Equals(differentLength);
        var eqDiffAddress = span.Equals(differentAddress);
        var eqReadOnly = span.Equals(matchingReadOnly);
        var eqShorterReadOnly = span.Equals(shorterReadOnly);
        var eqBoxedSame = span.Equals((object)sameSpan);
        var eqBoxedReadOnly = span.Equals((object)matchingReadOnly);
        var eqNull = span.Equals((object?)null);
        var eqWrongType = span.Equals((object)"invalid");
        var opEqual = span == sameSpan;
        var opNotEqual = span != differentLength;
        var opEqualRo = span == matchingReadOnly;
        var opNotEqualRo = span != shorterReadOnly;
        var genericMut = AreEqualViaOperators(span, sameSpan);
        var genericRo = AreEqualViaOperators(span, matchingReadOnly);

        // Assert
        Assert.True(eqSame);
        Assert.False(eqDiffLength);
        Assert.False(eqDiffAddress);
        Assert.True(eqReadOnly);
        Assert.False(eqShorterReadOnly);
        Assert.True(eqBoxedSame);
        Assert.True(eqBoxedReadOnly);
        Assert.False(eqNull);
        Assert.False(eqWrongType);
        Assert.Equal(matchingReadOnly.GetHashCode(), span.GetHashCode());
        Assert.True(opEqual);
        Assert.True(opNotEqual);
        Assert.True(opEqualRo);
        Assert.True(opNotEqualRo);
        Assert.True(genericMut);
        Assert.True(genericRo);
    }

    [Fact]
    public void ToStringAndTryFormat_CharAndUtf8Spans_FormatDefaultCustomAndRejectShortBuffers()
    {
        // Arrange
        var sample = PtrSpan.Create(Ptr<int>.FromPointer((nuint)0x2A), 123);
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
    public void FormattingAndPacketSlicingPipeline_AllocateZeroManagedBytes()
    {
        // Arrange
        using var nativeHeader = NativeUtf8CString.FromString("WGPU_Shader");
        using var nativeValues = NativeBuffer<int>.FromSpan([10, 20, 30, 40, 50]);
        var valuesSpan = nativeValues.AsPtrSpan();
        var formatSample = Ptr<int>.FromPointer(0x1A2B).AsPtrSpan(42);
        _ = RunZeroAllocationFormatting(formatSample);
        _ = RunZeroAllocationPipeline(nativeHeader, valuesSpan);

        // Act
        var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        var formatOk = RunZeroAllocationFormatting(formatSample);
        var pipelineOk = RunZeroAllocationPipeline(nativeHeader, valuesSpan);
        var allocatedBytes = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

        // Assert
        Assert.True(formatOk);
        Assert.True(pipelineOk);
        Assert.Equal(0L, allocatedBytes);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FfiPacket
    {
        public uint Id;
        public ReadOnlyPtrSpan<byte> Header;
        public PtrSpan<int> Values;
    }
}
