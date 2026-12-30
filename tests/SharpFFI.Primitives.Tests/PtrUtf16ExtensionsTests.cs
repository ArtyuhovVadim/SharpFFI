using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public sealed class PtrUtf16ExtensionsTests
{
    [Fact]
    public void AsUtf16CString_NonNullCharPointer_WrapsSameAddressAndMutatesInPlace()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("direct3d\0", stackalloc char[16]);
        var pointer = buffer.Pointer;

        // Act
        var cString = pointer.AsUtf16CString();
        cString.AsSpan()[0] = 'D';

        // Assert
        Assert.Equal(pointer, cString.Pointer);
        Assert.Equal("Direct3d", cString.ToString());
    }

    [Fact]
    public void AsUtf16CString_NullCharPointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = Ptr<char>.Null;

        // Act
        var cString = nullPointer.AsUtf16CString();

        // Assert
        Assert.True(cString.IsNull);
    }

    [Fact]
    public void AsReadOnlyUtf16CString_FromMutableCharPointer_ProjectsNullTerminatedText()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("8910_wide\0", stackalloc char[16]);
        var pointer = buffer.Pointer;

        // Act
        var readOnlyCString = pointer.AsReadOnlyUtf16CString();

        // Assert
        Assert.Equal(pointer.AsReadOnly(), readOnlyCString.Pointer);
        Assert.Equal("8910_wide", readOnlyCString.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16CString_FromNullMutableCharPointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = Ptr<char>.Null;

        // Act
        var readOnlyCString = nullPointer.AsReadOnlyUtf16CString();

        // Assert
        Assert.True(readOnlyCString.IsNull);
    }

    [Fact]
    public void AsUtf16View_FromMutableCharPointerAndLength_ProjectsSliceAndMutatesInPlace()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("sharp_ffi", stackalloc char[16]);
        var pointer = buffer.Pointer;

        // Act
        var view = pointer.AsUtf16View(5);
        view[0] = 'S';

        // Assert
        Assert.Equal(5, view.Length);
        Assert.Equal("Sharp", view.ToString());
        Assert.Equal("Sharp_ffi", buffer.AsReadOnlyUtf16View().ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16View_FromMutableCharPointerAndLength_ProjectsPrefixSlice()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("8910_wide\0", stackalloc char[16]);
        var pointer = buffer.Pointer;

        // Act
        var view = pointer.AsReadOnlyUtf16View(4);

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal("8910", view.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16CString_FromReadOnlyCharPointer_ProjectsNullTerminatedText()
    {
        // Arrange
        using var nativeString = NativeUtf16CString.FromString("8910_wide");
        var readOnlyPointer = nativeString.Pointer;

        // Act
        var readOnlyCString = readOnlyPointer.AsReadOnlyUtf16CString();

        // Assert
        Assert.Equal(readOnlyPointer, readOnlyCString.Pointer);
        Assert.Equal("8910_wide", readOnlyCString.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16CString_FromNullReadOnlyCharPointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<char>.Null;

        // Act
        var readOnlyCString = nullPointer.AsReadOnlyUtf16CString();

        // Assert
        Assert.True(readOnlyCString.IsNull);
    }

    [Fact]
    public void AsReadOnlyUtf16View_FromReadOnlyCharPointerAndLength_ProjectsPrefixSlice()
    {
        // Arrange
        using var nativeString = NativeUtf16CString.FromString("8910_wide");
        var readOnlyPointer = nativeString.Pointer;

        // Act
        var view = readOnlyPointer.AsReadOnlyUtf16View(4);

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal("8910", view.ToString());
    }

    [Fact]
    public void AsUtf16View_FromMutablePtrSpan_ProjectsSpanAndMutatesInPlace()
    {
        // Arrange
        using var scopedChars = ScopedBuffer.FromSpan("sharp_ffi", stackalloc char[16]);
        var tailPtrSpan = scopedChars.AsPtrSpan(6, 3);

        // Act
        var mutableView = tailPtrSpan.AsUtf16View();
        mutableView[0] = 'F';

        // Assert
        Assert.Equal("Ffi", mutableView.ToString());
        Assert.Equal("sharp_Ffi", scopedChars.AsReadOnlyUtf16View().ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16View_FromMutablePtrSpan_ProjectsSpanText()
    {
        // Arrange
        using var scopedChars = ScopedBuffer.FromSpan("PtrSpanUtf16", stackalloc char[16]);
        var mutablePtrSpan = scopedChars.AsPtrSpan();

        // Act
        var readOnlyView = mutablePtrSpan.AsReadOnlyUtf16View();

        // Assert
        Assert.Equal("PtrSpanUtf16", readOnlyView.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf16View_FromReadOnlyPtrSpan_ProjectsNativeAndScopedStrings()
    {
        // Arrange
        using var nativeString = NativeUtf16CString.FromString("D3D12_Root");
        using var scopedString = Utf16ScopedCString.FromString("Win32_Slice", stackalloc char[16]);
        var nativePtrSpan = nativeString.AsReadOnlyPtrSpan();
        var scopedPtrSpan = scopedString.AsReadOnlyPtrSpan();

        // Act
        var nativeView = nativePtrSpan.AsReadOnlyUtf16View();
        var scopedView = scopedPtrSpan.AsReadOnlyUtf16View();

        // Assert
        Assert.Equal("D3D12_Root", nativeView.ToString());
        Assert.Equal("Win32_Slice", scopedView.ToString());
    }

    [Fact]
    public void Utf16ViewProjections_OnEmptyPtrSpans_ReturnEmptyViews()
    {
        // Arrange
        var emptyMutable = PtrSpan<char>.Empty;
        var emptyReadOnly = ReadOnlyPtrSpan<char>.Empty;

        // Act
        var mutableView = emptyMutable.AsUtf16View();
        var readOnlyFromMutable = emptyMutable.AsReadOnlyUtf16View();
        var readOnlyView = emptyReadOnly.AsReadOnlyUtf16View();

        // Assert
        Assert.True(mutableView.IsEmpty);
        Assert.True(readOnlyFromMutable.IsEmpty);
        Assert.True(readOnlyView.IsEmpty);
    }
}
