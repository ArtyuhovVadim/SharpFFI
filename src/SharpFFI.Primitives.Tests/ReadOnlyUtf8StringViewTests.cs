using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class ReadOnlyUtf8StringViewTests
{
    [Fact]
    public void Creation_FromSpanVsFromPointer_NullByteBehavior()
    {
        // Arrange
        var arr8 = "a\0b\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p8 = arr8)
        {
            var roFromSpan = ReadOnlyUtf8StringView.FromUtf8Span(arr8.AsSpan(0, 3));
            Assert.Equal(3, roFromSpan.Length);
            Assert.Equal((byte)0, roFromSpan[1]);

            var roFromPtrLen = ReadOnlyUtf8StringView.FromPointerLength(p8, 3);
            Assert.Equal(3, roFromPtrLen.Length);
            Assert.Equal((byte)0, roFromPtrLen[1]);

            var roFromPtr = ReadOnlyUtf8StringView.FromPointer(p8);
            Assert.Equal(1, roFromPtr.Length);
            Assert.Equal((byte)'a', roFromPtr[0]);

            var roFromCStr = ReadOnlyUtf8StringView.FromUtf8CString(ReadOnlyUtf8CString.FromPointer(p8));
            Assert.Equal(1, roFromCStr.Length);
        }
    }

    [Fact]
    public void FromPointer_NullPointer_ReturnsEmptyView()
    {
        // Arrange & Act
        var roViewNull = ReadOnlyUtf8StringView.FromPointer((byte*)null);
        var roViewTypedNull = ReadOnlyUtf8StringView.FromPointer(ReadOnlyPtr<byte>.Null);
        var roViewCStr = ReadOnlyUtf8StringView.FromUtf8CString(ReadOnlyUtf8CString.Null);

        // Assert
        Assert.True(roViewNull.IsEmpty);
        Assert.Equal(0, roViewNull.Length);

        Assert.True(roViewTypedNull.IsEmpty);
        Assert.Equal(0, roViewTypedNull.Length);

        Assert.True(roViewCStr.IsEmpty);
        Assert.Equal(0, roViewCStr.Length);
    }

    [Fact]
    public void CopyAndTryCopy_ToDestinationView_RespectsBounds()
    {
        // Arrange
        byte[] src = [1, 2, 3];
        var roSrc = ReadOnlyUtf8StringView.FromUtf8Span(src);

        // Act & Assert - Destination of equal size
        var dstEqual = new byte[3];
        Assert.True(roSrc.TryCopyTo(Utf8StringView.FromUtf8Span(dstEqual)));
        Assert.Equal(src, dstEqual);

        // Act & Assert - Direct Span, byte[], InlineArray, and default destinations
        var dstArr = new byte[3];
        roSrc.CopyTo(dstArr);
        Assert.Equal(src, dstArr);
        Assert.False(roSrc.TryCopyTo(default));

        // Act & Assert - Smaller destination
        var dstSmaller = new byte[2];
        Assert.False(roSrc.TryCopyTo(Utf8StringView.FromUtf8Span(dstSmaller)));
        Assert.False(roSrc.TryCopyTo(dstSmaller));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span(src).CopyTo(Utf8StringView.FromUtf8Span(dstSmaller)));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf8StringView.FromUtf8Span(src).CopyTo(dstSmaller));
    }

    [Fact]
    public void Slice_ValidAndInvalidRanges_BehavesLikeSpan()
    {
        // Arrange
        var arr = "hello"u8.ToArray();
        var roView = ReadOnlyUtf8StringView.FromUtf8Span(arr);

        // Act & Assert - Valid slices and Index/Range indexers
        Assert.Equal(4, roView.Slice(1).Length);
        Assert.Equal("el", roView.Slice(1, 2).ToString());
        Assert.Equal("el", roView[1..3].ToString());
        Assert.Equal((byte)'o', roView[^1]);
        Assert.True(roView.Slice(5, 0).IsEmpty);

        // Act & Assert - Invalid slices
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf8StringView.FromUtf8Span(arr).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf8StringView.FromUtf8Span(arr).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf8StringView.FromUtf8Span(arr).Slice(2, 4));
    }

    [Fact]
    public void ToArray_CreatesIndependentCopy()
    {
        // Arrange
        byte[] orig = [1, 2, 3];
        var roView = ReadOnlyUtf8StringView.FromUtf8Span(orig);

        // Act
        var copy = roView.ToArray();
        copy[0] = 99;

        // Assert
        Assert.Equal((byte)1, roView[0]);
    }

    [Fact]
    public void ImplicitConversions_BetweenViewsAndSpans_WorkSeamlessly()
    {
        // Arrange
        ReadOnlySpan<byte> roSpan = [1, 2, 3, 4];

        // Act
        ReadOnlyUtf8StringView roView = roSpan;
        ReadOnlySpan<byte> roundtripRoSpan = roView;

        // Assert
        Assert.Equal(4, roView.Length);
        Assert.Equal((byte)1, roView[0]);
        Assert.Equal(4, roundtripRoSpan.Length);
    }

    [Fact]
    public void EmptyProperty_ReturnsDefaultEmptyView()
    {
        // Arrange & Act
        var empty = ReadOnlyUtf8StringView.Empty;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
    }

    [Fact]
    public void FromPointerLength_UntypedPtr_CreatesExpectedView()
    {
        // Arrange
        var arr = "abcdef"u8.ToArray();

        // Act & Assert
        fixed (byte* p = arr)
        {
            var view = ReadOnlyUtf8StringView.FromPointerLength(ReadOnlyPtr.FromPointer((void*)p).Cast<byte>(), 4);
            Assert.Equal(4, view.Length);
            Assert.Equal("abcd", view.ToString());
        }
    }

    [Fact]
    public void FromUtf8CString_MutableCString_CreatesExpectedView()
    {
        // Arrange
        var arr = "hello\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p = arr)
        {
            var mutableCStr = Utf8CString.FromPointer(p);
            var view = ReadOnlyUtf8StringView.FromUtf8CString(mutableCStr);

            Assert.Equal(5, view.Length);
            Assert.Equal("hello", view.ToString());
        }
    }

    [Fact]
    public void Equals_AndOperators_CompareContent()
    {
        // Arrange
        var arr1 = "test"u8.ToArray();
        var arr2 = "test"u8.ToArray();
        var arrDiff = "diff"u8.ToArray();

        var v1 = ReadOnlyUtf8StringView.FromUtf8Span(arr1);
        var v2 = ReadOnlyUtf8StringView.FromUtf8Span(arr2);
        var vDiff = ReadOnlyUtf8StringView.FromUtf8Span(arrDiff);

        // Act
        var eqSameSpan = v1.Equals(v1);
        var eqDiffSpan = v1.Equals(v2);
        var eqDiffContent = v1.Equals(vDiff);

        var opEqSame = v1 == v2;
        var opEqDiff = v1 == vDiff;
        var opNeqSame = v1 != v2;
        var opNeqDiff = v1 != vDiff;

        // Assert
        Assert.True(eqSameSpan);
        Assert.True(eqDiffSpan);
        Assert.False(eqDiffContent);

        Assert.True(opEqSame);
        Assert.False(opEqDiff);
        Assert.False(opNeqSame);
        Assert.True(opNeqDiff);

        var u8Str = Utf8String.FromString("test");
        Assert.True(v1 == "test"u8);
        Assert.True("test"u8 == v1);
        Assert.True(v1 != "diff"u8);
        Assert.True(v1 == u8Str);
        Assert.True(u8Str == v1);
        Assert.True(v1 == arr2.AsSpan());
        Assert.True(v1 == arr2);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var view = ReadOnlyUtf8StringView.Empty;

        // Act & Assert
        var eqThrew = false;
        try
        {
            view.Equals((object?)null);
        }
        catch (NotSupportedException)
        {
            eqThrew = true;
        }
        Assert.True(eqThrew);

        var hashThrew = false;
        try
        {
            view.GetHashCode();
        }
        catch (NotSupportedException)
        {
            hashThrew = true;
        }
        Assert.True(hashThrew);
    }

    [Fact]
    public void TryFormat_DestinationTooSmallOrExact_MaintainsZeroWrittenOnFailureContract()
    {
        Assert.True(ReadOnlyUtf8StringView.Empty.TryFormat(Span<char>.Empty, out var emptyWritten));
        Assert.Equal(0, emptyWritten);
        Assert.True(Utf8String.Empty.TryFormat(Span<char>.Empty, out emptyWritten));
        Assert.Equal(0, emptyWritten);

        // "Привет🚀" -> 16 UTF-8 bytes, 8 UTF-16 chars (6 BMP + surrogate pair)
        var utf8Bytes = "Привет🚀"u8.ToArray();
        var roView = ReadOnlyUtf8StringView.FromUtf8Span(utf8Bytes);
        var mutView = Utf8StringView.FromUtf8Span(utf8Bytes);
        var u8Str = Utf8String.FromUtf8Span(utf8Bytes);
        using var nativeStr = NativeUtf8CString.FromUtf8Span(utf8Bytes);

        Span<char> dst = stackalloc char[16];
        foreach (var tooSmallLen in new[] { 0, 1, 4, 6, 7 })
        {
            var slice = dst[..tooSmallLen];

            Assert.False(roView.TryFormat(slice, out var w1));
            Assert.Equal(0, w1);

            Assert.False(mutView.TryFormat(slice, out var w2));
            Assert.Equal(0, w2);

            Assert.False(u8Str.TryFormat(slice, out var w3));
            Assert.Equal(0, w3);

            Assert.False(nativeStr.TryFormat(slice, out var w4));
            Assert.Equal(0, w4);
        }

        Assert.True(roView.TryFormat(dst[..8], out var exact1));
        Assert.Equal(8, exact1);
        Assert.Equal("Привет🚀", dst[..8].ToString());

        Assert.True(u8Str.TryFormat(dst[..8], out var exact2));
        Assert.Equal(8, exact2);
        Assert.Equal("Привет🚀", dst[..8].ToString());
    }
}
