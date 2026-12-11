using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf16StringViewTests
{
    [Fact]
    public void Creation_FromSpanVsFromPointer_NullByteBehavior()
    {
        // Arrange
        char[] arr16 = ['a', '\0', 'b', '\0'];

        // Act & Assert
        fixed (char* p16 = arr16)
        {
            var viewFromSpan16 = Utf16StringView.FromUtf16Span(arr16.AsSpan(0, 3));
            Assert.Equal(3, viewFromSpan16.Length);
            Assert.Equal('\0', viewFromSpan16[1]);

            var viewFromPtrLen16 = Utf16StringView.FromPointerLength(p16, 3);
            Assert.Equal(3, viewFromPtrLen16.Length);
            Assert.Equal('\0', viewFromPtrLen16[1]);

            var viewFromPtr16 = Utf16StringView.FromPointer(p16);
            Assert.Equal(1, viewFromPtr16.Length);
            Assert.Equal('a', viewFromPtr16[0]);

            var viewFromCStr16 = Utf16StringView.FromUtf16CString(Utf16CString.FromPointer(p16));
            Assert.Equal(1, viewFromCStr16.Length);
        }
    }

    [Fact]
    public void FromPointer_NullPointer_ReturnsEmptyView()
    {
        // Arrange & Act
        var viewNull = Utf16StringView.FromPointer((char*)null);
        var viewTypedNull = Utf16StringView.FromPointer(Ptr<char>.Null);
        var viewCStr = Utf16StringView.FromUtf16CString(Utf16CString.Null);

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
        char[] arr = ['a', 'b', 'c', 'd'];
        var view = Utf16StringView.FromUtf16Span(arr);

        // Act & Assert - Ref indexer
        view[0] = 'z';
        Assert.Equal('z', arr[0]);

        // Act & Assert - Fill
        view.Fill('x');
        Assert.All(arr, c => Assert.Equal('x', c));

        // Act & Assert - Clear
        view.Clear();
        Assert.All(arr, c => Assert.Equal('\0', c));
    }

    [Fact]
    public void CopyAndTryCopy_ToDestinationView_RespectsBounds()
    {
        // Arrange
        char[] src = ['a', 'b', 'c'];
        var srcView = Utf16StringView.FromUtf16Span(src);

        // Act & Assert - Larger destination
        var dstLarger = new char[5];
        Assert.True(srcView.TryCopyTo(Utf16StringView.FromUtf16Span(dstLarger)));
        Assert.Equal('a', dstLarger[0]);

        // Act & Assert - Equal destination
        var dstEqual = new char[3];
        srcView.CopyTo(Utf16StringView.FromUtf16Span(dstEqual));
        Assert.Equal(src, dstEqual);

        // Act & Assert - Direct Span, char[], InlineArray, and default destinations
        var dstArr = new char[3];
        srcView.CopyTo(dstArr);
        Assert.Equal(src, dstArr);
        Assert.False(srcView.TryCopyTo(default));

        // Act & Assert - Smaller destination
        var dstSmaller = new char[2];
        Assert.False(srcView.TryCopyTo(Utf16StringView.FromUtf16Span(dstSmaller)));
        Assert.False(srcView.TryCopyTo(dstSmaller));
        Assert.Throws<ArgumentException>(() => Utf16StringView.FromUtf16Span(src).CopyTo(Utf16StringView.FromUtf16Span(dstSmaller)));
        Assert.Throws<ArgumentException>(() => Utf16StringView.FromUtf16Span(src).CopyTo(dstSmaller));
    }

    [Fact]
    public void Slice_ValidAndInvalidRanges_BehavesLikeSpan()
    {
        // Arrange
        char[] arr = ['h', 'e', 'l', 'l', 'o'];
        var view = Utf16StringView.FromUtf16Span(arr);

        // Act & Assert - Valid slices and Index/Range indexers
        Assert.Equal(4, view.Slice(1).Length);
        Assert.Equal("el", view.Slice(1, 2).ToString());
        Assert.Equal("el", view[1..3].ToString());
        Assert.Equal('o', view[^1]);
        view[^1] = '!';
        Assert.Equal("hell!", view.ToString());
        view[^1] = 'o';
        Assert.True(view.Slice(5, 0).IsEmpty);

        // Act & Assert - Invalid slices
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16StringView.FromUtf16Span(arr).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16StringView.FromUtf16Span(arr).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => Utf16StringView.FromUtf16Span(arr).Slice(2, 4));
    }

    [Fact]
    public void ToArray_CreatesIndependentCopy()
    {
        // Arrange
        char[] orig = ['a', 'b', 'c'];
        var view = Utf16StringView.FromUtf16Span(orig);

        // Act
        var copy = view.ToArray();
        copy[0] = 'z';

        // Assert
        Assert.Equal('a', view[0]);
    }

    [Fact]
    public void ImplicitConversions_BetweenViewsAndSpans_WorkSeamlessly()
    {
        // Arrange
        Span<char> span = stackalloc char[4];
        span[0] = 'k';

        // Act
        Utf16StringView view = span;
        Span<char> roundtripSpan = view;
        ReadOnlySpan<char> roSpanFromView = view;
        ReadOnlyUtf16StringView roViewFromView = view;

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal('k', view[0]);
        Assert.Equal(4, roundtripSpan.Length);
        Assert.Equal('k', roundtripSpan[0]);
        Assert.Equal(4, roSpanFromView.Length);
        Assert.Equal(4, roViewFromView.Length);
    }

    [Fact]
    public void EmptyProperty_ReturnsDefaultEmptyView()
    {
        // Arrange & Act
        var empty = Utf16StringView.Empty;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
    }

    [Fact]
    public void FromPointerLength_UntypedPtr_CreatesExpectedView()
    {
        // Arrange
        char[] arr = ['a', 'b', 'c', 'd', 'e', 'f'];

        // Act & Assert
        fixed (char* p = arr)
        {
            var view = Utf16StringView.FromPointerLength(Ptr.FromPointer((void*)p).Cast<char>(), 4);
            Assert.Equal(4, view.Length);
            Assert.Equal("abcd", view.ToString());
        }
    }

    [Fact]
    public void GetEnumerator_IteratesRunes()
    {
        // Arrange
        char[] arr = ['h', 'e', 'l', 'l', 'o'];
        var view = Utf16StringView.FromUtf16Span(arr);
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
        char[] arr1 = ['t', 'e', 's', 't'];
        char[] arr2 = ['t', 'e', 's', 't'];
        char[] arrDiff = ['d', 'i', 'f', 'f'];

        var v1 = Utf16StringView.FromUtf16Span(arr1);
        var v2 = Utf16StringView.FromUtf16Span(arr2);
        var vDiff = Utf16StringView.FromUtf16Span(arrDiff);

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

        var ro16 = ReadOnlyUtf16StringView.FromString("test");
        string? nullStr = null;
        Assert.True(v1 == "test");
        Assert.True("test" == v1);
        Assert.True(v1 != "diff");
        Assert.False(Utf16StringView.Empty == nullStr);
        Assert.False(Utf16StringView.Empty == null);
        Assert.True(Utf16StringView.Empty == string.Empty);
        Assert.True(v1 == ro16);
        Assert.True(ro16 == v1);
        Assert.True(v1 == "test".AsSpan());
        Assert.True(v1 == arr2.AsSpan());
        Assert.True(arr2.AsSpan() == v1);
        Assert.True(v1 == arr2);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var view = Utf16StringView.Empty;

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
    public void IsValidUtf16_DetectsUnpairedSurrogatesAndAcceptsWellFormedSequences()
    {
        Assert.True(ReadOnlyUtf16StringView.Empty.IsValidUtf16);
        Assert.True(Utf16StringView.Empty.IsValidUtf16);

        Assert.True(ReadOnlyUtf16StringView.FromString("Hello, Привет! 🚀🎯").IsValidUtf16);

        char[] loneHigh = ['A', '\uD83D'];
        Assert.False(Utf16StringView.FromUtf16Span(loneHigh).IsValidUtf16);
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(loneHigh).IsValidUtf16);

        char[] loneLow = ['\uDE80', 'B'];
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(loneLow).IsValidUtf16);

        char[] doubleHighThenLow = ['\uD83D', '\uD83D', '\uDE80'];
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(doubleHighThenLow).IsValidUtf16);

        char[] validPairThenLoneLow = ['\uD83D', '\uDE80', '\uDC00'];
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(validPairThenLoneLow).IsValidUtf16);
    }
}
