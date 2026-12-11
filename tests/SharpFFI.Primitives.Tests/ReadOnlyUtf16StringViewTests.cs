using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public unsafe class ReadOnlyUtf16StringViewTests
{
    [Fact]
    public void Creation_FromSpanVsFromPointer_NullByteBehavior()
    {
        // Arrange
        char[] arr16 = ['a', '\0', 'b', '\0'];

        // Act & Assert
        fixed (char* p16 = arr16)
        {
            var roFromSpan16 = ReadOnlyUtf16StringView.FromUtf16Span(arr16.AsSpan(0, 3));
            Assert.Equal(3, roFromSpan16.Length);
            Assert.Equal('\0', roFromSpan16[1]);

            var viewFromPtrLen16 = ReadOnlyUtf16StringView.FromPointerLength(p16, 3);
            Assert.Equal(3, viewFromPtrLen16.Length);
            Assert.Equal('\0', viewFromPtrLen16[1]);

            var viewFromPtr16 = ReadOnlyUtf16StringView.FromPointer(p16);
            Assert.Equal(1, viewFromPtr16.Length);
            Assert.Equal('a', viewFromPtr16[0]);

            var roFromCStr16 = ReadOnlyUtf16StringView.FromUtf16CString(ReadOnlyUtf16CString.FromPointer(p16));
            Assert.Equal(1, roFromCStr16.Length);
        }
    }

    [Fact]
    public void FromPointer_NullPointer_ReturnsEmptyView()
    {
        // Arrange & Act
        var viewNull = ReadOnlyUtf16StringView.FromPointer((char*)null);
        var viewTypedNull = ReadOnlyUtf16StringView.FromPointer(ReadOnlyPtr<char>.Null);
        var viewCStr = ReadOnlyUtf16StringView.FromUtf16CString(ReadOnlyUtf16CString.Null);

        // Assert
        Assert.True(viewNull.IsEmpty);
        Assert.Equal(0, viewNull.Length);

        Assert.True(viewTypedNull.IsEmpty);
        Assert.Equal(0, viewTypedNull.Length);

        Assert.True(viewCStr.IsEmpty);
        Assert.Equal(0, viewCStr.Length);
    }

    [Fact]
    public void CopyAndTryCopy_ToDestinationView_RespectsBounds()
    {
        // Arrange
        char[] src = ['a', 'b', 'c'];
        var roSrc = ReadOnlyUtf16StringView.FromUtf16Span(src);

        // Act & Assert - Equal destination
        var dstEqual = new char[3];
        Assert.True(roSrc.TryCopyTo(Utf16StringView.FromUtf16Span(dstEqual)));
        Assert.Equal(src, dstEqual);

        // Act & Assert - Direct Span, char[], and default destinations
        var dstArr = new char[3];
        roSrc.CopyTo(dstArr);
        Assert.Equal(src, dstArr);
        Assert.False(roSrc.TryCopyTo(default));

        // Act & Assert - Smaller destination
        var dstSmaller = new char[2];
        Assert.False(roSrc.TryCopyTo(Utf16StringView.FromUtf16Span(dstSmaller)));
        Assert.False(roSrc.TryCopyTo(dstSmaller));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf16StringView.FromUtf16Span(src).CopyTo(Utf16StringView.FromUtf16Span(dstSmaller)));
        Assert.Throws<ArgumentException>(() => ReadOnlyUtf16StringView.FromUtf16Span(src).CopyTo(dstSmaller));
    }

    [Fact]
    public void Slice_ValidAndInvalidRanges_BehavesLikeSpan()
    {
        // Arrange
        char[] arr = ['h', 'e', 'l', 'l', 'o'];
        var roView = ReadOnlyUtf16StringView.FromUtf16Span(arr);

        // Act & Assert - Valid slices and Index/Range indexers
        Assert.Equal(4, roView.Slice(1).Length);
        Assert.Equal("el", roView.Slice(1, 2).ToString());
        Assert.Equal("el", roView[1..3].ToString());
        Assert.Equal('o', roView[^1]);
        Assert.True(roView.Slice(5, 0).IsEmpty);

        // Act & Assert - Invalid slices
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf16StringView.FromUtf16Span(arr).Slice(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf16StringView.FromUtf16Span(arr).Slice(6));
        Assert.Throws<ArgumentOutOfRangeException>(() => ReadOnlyUtf16StringView.FromUtf16Span(arr).Slice(2, 4));
    }

    [Fact]
    public void ToArray_CreatesIndependentCopy()
    {
        // Arrange
        char[] orig = ['a', 'b', 'c'];
        var roView = ReadOnlyUtf16StringView.FromUtf16Span(orig);

        // Act
        var copy = roView.ToArray();
        copy[0] = 'z';

        // Assert
        Assert.Equal('a', roView[0]);
    }

    [Fact]
    public void ImplicitConversions_BetweenViewsAndSpans_WorkSeamlessly()
    {
        // Arrange
        ReadOnlySpan<char> roSpan = ['a', 'b', 'c', 'd'];

        // Act
        ReadOnlyUtf16StringView roView = roSpan;
        ReadOnlySpan<char> roundtripRoSpan = roView;

        // Assert
        Assert.Equal(4, roView.Length);
        Assert.Equal('a', roView[0]);
        Assert.Equal(4, roundtripRoSpan.Length);
    }

    [Fact]
    public void EmptyProperty_ReturnsDefaultEmptyView()
    {
        // Arrange & Act
        var empty = ReadOnlyUtf16StringView.Empty;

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
            var view = ReadOnlyUtf16StringView.FromPointerLength(ReadOnlyPtr.FromPointer((void*)p).Cast<char>(), 4);
            Assert.Equal(4, view.Length);
            Assert.Equal("abcd", view.ToString());
        }
    }

    [Fact]
    public void FromUtf16CString_MutableCString_CreatesExpectedView()
    {
        // Arrange
        char[] arr = ['h', 'e', 'l', 'l', 'o', '\0'];

        // Act & Assert
        fixed (char* p = arr)
        {
            var mutableCStr = Utf16CString.FromPointer(p);
            var view = ReadOnlyUtf16StringView.FromUtf16CString(mutableCStr);

            Assert.Equal(5, view.Length);
            Assert.Equal("hello", view.ToString());
        }
    }

    [Fact]
    public void GetEnumerator_IteratesRunes()
    {
        // Arrange
        char[] arr = ['h', 'e', 'l', 'l', 'o'];
        var view = ReadOnlyUtf16StringView.FromUtf16Span(arr);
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

        var v1 = ReadOnlyUtf16StringView.FromUtf16Span(arr1);
        var v2 = ReadOnlyUtf16StringView.FromUtf16Span(arr2);
        var vDiff = ReadOnlyUtf16StringView.FromUtf16Span(arrDiff);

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

        string? nullStr = null;
        Assert.True(v1 == "test");
        Assert.True("test" == v1);
        Assert.True(v1 != "diff");
        Assert.False(ReadOnlyUtf16StringView.Empty == nullStr);
        Assert.False(ReadOnlyUtf16StringView.Empty == null);
        Assert.True(ReadOnlyUtf16StringView.Empty == string.Empty);
        Assert.True(v1 == "test".AsSpan());
        Assert.True(v1 == arr2.AsSpan());
        Assert.True(v1 == arr2);
    }

    [Fact]
    public void BoxedMethods_EqualsObjectAndGetHashCode_ThrowNotSupported()
    {
        // Arrange
        var view = ReadOnlyUtf16StringView.Empty;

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
    public void TryFormatUtf8_DestinationTooSmallOrExact_MaintainsZeroBytesWrittenOnFailureContract()
    {
        Assert.True(ReadOnlyUtf16StringView.Empty.TryFormat(Span<byte>.Empty, out var emptyWritten));
        Assert.Equal(0, emptyWritten);

        // "Привет🚀" -> 8 UTF-16 chars, 16 UTF-8 bytes
        var chars = "Привет🚀".ToCharArray();
        var roView = ReadOnlyUtf16StringView.FromUtf16Span(chars);
        var mutView = Utf16StringView.FromUtf16Span(chars);
        using var nativeStr = NativeUtf16CString.FromUtf16Span(chars);

        Span<byte> dst = stackalloc byte[24];
        foreach (var tooSmallLen in new[] { 0, 4, 7, 8, 12, 15 })
        {
            var slice = dst[..tooSmallLen];

            Assert.False(roView.TryFormat(slice, out var w1));
            Assert.Equal(0, w1);

            Assert.False(mutView.TryFormat(slice, out var w2));
            Assert.Equal(0, w2);

            Assert.False(nativeStr.TryFormat(slice, out var w3));
            Assert.Equal(0, w3);
        }

        Assert.True(roView.TryFormat(dst[..16], out var exact1));
        Assert.Equal(16, exact1);
        Assert.True(dst[..16].SequenceEqual("Привет🚀"u8));

        Assert.True(mutView.TryFormat(dst[..16], out var exact2));
        Assert.Equal(16, exact2);
    }
}
