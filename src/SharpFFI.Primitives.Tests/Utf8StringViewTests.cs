using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf8StringViewTests
{
    [Fact]
    public void Creation_FromSpanVsFromPointer_NullByteBehavior()
    {
        // Arrange
        var arr8 = "a\0b\0"u8.ToArray();

        // Act & Assert
        fixed (byte* p8 = arr8)
        {
            var viewFromSpan = Utf8StringView.FromUtf8Span(arr8.AsSpan(0, 3));
            Assert.Equal(3, viewFromSpan.Length);
            Assert.Equal((byte)0, viewFromSpan[1]);

            var viewFromPtrLen = Utf8StringView.FromPointerLength(p8, 3);
            Assert.Equal(3, viewFromPtrLen.Length);
            Assert.Equal((byte)0, viewFromPtrLen[1]);

            var viewFromPtr = Utf8StringView.FromPointer(p8);
            Assert.Equal(1, viewFromPtr.Length);
            Assert.Equal((byte)'a', viewFromPtr[0]);

            var viewFromCStr = Utf8StringView.FromUtf8CString(Utf8CString.FromPointer(p8));
            Assert.Equal(1, viewFromCStr.Length);
        }
    }

    [Fact]
    public void FromPointer_NullPointer_ReturnsEmptyView()
    {
        // Arrange & Act
        var viewNull = Utf8StringView.FromPointer((byte*)null);
        var viewTypedNull = Utf8StringView.FromPointer(Ptr<byte>.Null);
        var viewCStr = Utf8StringView.FromUtf8CString(Utf8CString.Null);

        // Assert
        Assert.True(viewNull.IsEmpty);
        Assert.Equal(0, viewNull.Length);

        Assert.True(viewTypedNull.IsEmpty);
        Assert.Equal(0, viewTypedNull.Length);

        Assert.True(viewCStr.IsEmpty);
        Assert.Equal(0, viewCStr.Length);
    }

    [Fact]
    public void MutatingOperations_FillClearAndRefIndexer_ModifySpan()
    {
        // Arrange
        byte[] arr = [1, 2, 3, 4];
        var view = Utf8StringView.FromUtf8Span(arr);

        // Act & Assert - Ref indexer
        view[0] = 42;
        Assert.Equal((byte)42, arr[0]);

        // Act & Assert - Fill
        view.Fill(99);
        Assert.All(arr, b => Assert.Equal(99, b));

        // Act & Assert - Clear
        view.Clear();
        Assert.All(arr, b => Assert.Equal(0, b));
    }

    [Fact]
    public void CopyAndTryCopy_ToDestinationView_RespectsBounds()
    {
        // Arrange
        byte[] src = [1, 2, 3];
        var srcView = Utf8StringView.FromUtf8Span(src);

        // Act & Assert - Larger destination
        var dstLarger = new byte[5];
        Assert.True(srcView.TryCopyTo(Utf8StringView.FromUtf8Span(dstLarger)));
        Assert.Equal((byte)1, dstLarger[0]);
        Assert.Equal((byte)2, dstLarger[1]);
        Assert.Equal((byte)3, dstLarger[2]);

        // Act & Assert - Equal destination
        var dstEqual = new byte[3];
        srcView.CopyTo(Utf8StringView.FromUtf8Span(dstEqual));
        Assert.Equal(src, dstEqual);

        // Act & Assert - Direct Span, byte[], InlineArray, default, and Utf8StringView destinations
        var dstSpan = new byte[3];
        srcView.CopyTo(dstSpan.AsSpan());
        Assert.Equal(src, dstSpan);
        dstSpan.AsSpan().Clear();
        srcView.CopyTo(dstSpan);
        Assert.Equal(src, dstSpan);

        SharpFFI.Primitives.Collections.InlineBuffer16<byte> inlineDst = default;
        Assert.True(srcView.TryCopyTo(inlineDst));
        Assert.Equal(src, inlineDst.AsReadOnlySpan(0, 3).ToArray());
        Assert.False(srcView.TryCopyTo(default));

        // Act & Assert - Smaller destination
        var dstSmaller = new byte[2];
        Assert.False(srcView.TryCopyTo(Utf8StringView.FromUtf8Span(dstSmaller)));
        Assert.False(srcView.TryCopyTo(dstSmaller));
        Assert.Throws<ArgumentException>(() => Utf8StringView.FromUtf8Span(src).CopyTo(Utf8StringView.FromUtf8Span(dstSmaller)));
        Assert.Throws<ArgumentException>(() => Utf8StringView.FromUtf8Span(src).CopyTo(dstSmaller));
    }

    [Fact]
    public void Slice_ValidAndInvalidRanges_BehavesLikeSpan()
    {
        // Arrange
        var arr = "hello"u8.ToArray();
        var view = Utf8StringView.FromUtf8Span(arr);

        // Act & Assert - Valid slices and Index/Range indexers
        Assert.Equal(4, view.Slice(1).Length);
        Assert.Equal("el", view.Slice(1, 2).ToString());
        Assert.Equal("el", view[1..3].ToString());
        Assert.Equal("ell", view[1..^1].ToString());
        Assert.Equal((byte)'o', view[^1]);
        view[^1] = (byte)'!';
        Assert.Equal("hell!", view.ToString());
        view[^1] = (byte)'o';
        Assert.True(view.Slice(5, 0).IsEmpty);

        // Act & Assert - Invalid slices
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8StringView.FromUtf8Span(arr).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8StringView.FromUtf8Span(arr).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf8StringView.FromUtf8Span(arr).Slice(2, 4));
    }

    [Fact]
    public void ToArray_CreatesIndependentCopy()
    {
        // Arrange
        byte[] orig = [1, 2, 3];
        var view = Utf8StringView.FromUtf8Span(orig);

        // Act
        var copy = view.ToArray();
        copy[0] = 99;

        // Assert
        Assert.Equal((byte)1, view[0]);
    }

    [Fact]
    public void ImplicitConversions_BetweenViewsAndSpans_WorkSeamlessly()
    {
        // Arrange
        Span<byte> span = stackalloc byte[4];
        span[0] = 42;

        // Act
        Utf8StringView view = span;
        Span<byte> roundtripSpan = view;
        ReadOnlySpan<byte> roSpanFromView = view;
        ReadOnlyUtf8StringView roViewFromView = view;

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal((byte)42, view[0]);
        Assert.Equal(4, roundtripSpan.Length);
        Assert.Equal((byte)42, roundtripSpan[0]);
        Assert.Equal(4, roSpanFromView.Length);
        Assert.Equal(4, roViewFromView.Length);
    }

    [Fact]
    public void EmptyProperty_ReturnsDefaultEmptyView()
    {
        // Arrange & Act
        var empty = Utf8StringView.Empty;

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
            var view = Utf8StringView.FromPointerLength(Ptr.FromPointer((void*)p).Cast<byte>(), 4);
            Assert.Equal(4, view.Length);
            Assert.Equal("abcd", view.ToString());
        }
    }

    [Fact]
    public void GetEnumerator_IteratesRunes()
    {
        // Arrange
        var arr = "hello"u8.ToArray();
        var view = Utf8StringView.FromUtf8Span(arr);
        var runes = new List<System.Text.Rune>();

        // Act
        foreach (var r in view)
        {
            runes.Add(r);
        }

        // Assert
        Assert.Equal("hello".EnumerateRunes().ToArray(), runes);
    }

    [Fact]
    public void Equals_AndOperators_CompareContent()
    {
        // Arrange
        var arr1 = "test"u8.ToArray();
        var arr2 = "test"u8.ToArray();
        var arrDiff = "diff"u8.ToArray();

        var v1 = Utf8StringView.FromUtf8Span(arr1);
        var v2 = Utf8StringView.FromUtf8Span(arr2);
        var vDiff = Utf8StringView.FromUtf8Span(arrDiff);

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

        // Cross-type == / != with u8 literals, ReadOnlyUtf8StringView, Span<byte>, byte[], and Utf8String
        var ro = ReadOnlyUtf8StringView.FromUtf8Span("test"u8);
        var u8Str = Utf8String.FromString("test");
        Assert.True(v1 == "test"u8);
        Assert.True("test"u8 == v1);
        Assert.True(v1 != "diff"u8);
        Assert.True(v1 == ro);
        Assert.True(ro == v1);
        Assert.True(v1 == u8Str);
        Assert.True(u8Str == v1);
        Assert.True(v1 == arr2.AsSpan());
        Assert.True(v1 == arr2);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var view = Utf8StringView.Empty;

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
}
