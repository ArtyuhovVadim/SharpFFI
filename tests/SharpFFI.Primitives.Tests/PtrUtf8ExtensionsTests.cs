using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public sealed class PtrUtf8ExtensionsTests
{
    [Fact]
    public void AsUtf8CString_NonNullBytePointer_WrapsSameAddressAndMutatesInPlace()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("vulkan_api\0"u8, stackalloc byte[16]);
        var pointer = buffer.Pointer;

        // Act
        var cString = pointer.AsUtf8CString();
        cString.AsSpan()[0] = (byte)'V';

        // Assert
        Assert.Equal(pointer, cString.Pointer);
        Assert.Equal("Vulkan_api", cString.ToString());
    }

    [Fact]
    public void AsUtf8CString_NullBytePointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = Ptr<byte>.Null;

        // Act
        var cString = nullPointer.AsUtf8CString();

        // Assert
        Assert.True(cString.IsNull);
    }

    [Fact]
    public void AsReadOnlyUtf8CString_FromMutableBytePointer_ProjectsNullTerminatedText()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("4567_tail\0"u8, stackalloc byte[16]);
        var pointer = buffer.Pointer;

        // Act
        var readOnlyCString = pointer.AsReadOnlyUtf8CString();

        // Assert
        Assert.Equal(pointer.AsReadOnly(), readOnlyCString.Pointer);
        Assert.Equal("4567_tail", readOnlyCString.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8CString_FromNullMutableBytePointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = Ptr<byte>.Null;

        // Act
        var readOnlyCString = nullPointer.AsReadOnlyUtf8CString();

        // Assert
        Assert.True(readOnlyCString.IsNull);
    }

    [Fact]
    public void AsUtf8View_FromMutableBytePointerAndLength_ProjectsSliceAndMutatesInPlace()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("hello_world"u8, stackalloc byte[16]);
        var pointer = buffer.Pointer;

        // Act
        var view = pointer.AsUtf8View(5);
        view[0] = (byte)'H';

        // Assert
        Assert.Equal(5, view.Length);
        Assert.Equal("Hello", view.ToString());
        Assert.Equal("Hello_world", buffer.AsReadOnlyUtf8View().ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8View_FromMutableBytePointerAndLength_ProjectsPrefixSlice()
    {
        // Arrange
        using var buffer = ScopedBuffer.FromSpan("4567_tail\0"u8, stackalloc byte[16]);
        var pointer = buffer.Pointer;

        // Act
        var view = pointer.AsReadOnlyUtf8View(4);

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal("4567", view.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8CString_FromReadOnlyBytePointer_ProjectsNullTerminatedText()
    {
        // Arrange
        using var nativeString = NativeUtf8CString.FromString("4567_tail");
        var readOnlyPointer = nativeString.Pointer;

        // Act
        var readOnlyCString = readOnlyPointer.AsReadOnlyUtf8CString();

        // Assert
        Assert.Equal(readOnlyPointer, readOnlyCString.Pointer);
        Assert.Equal("4567_tail", readOnlyCString.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8CString_FromNullReadOnlyBytePointer_ReturnsNullCString()
    {
        // Arrange
        var nullPointer = ReadOnlyPtr<byte>.Null;

        // Act
        var readOnlyCString = nullPointer.AsReadOnlyUtf8CString();

        // Assert
        Assert.True(readOnlyCString.IsNull);
    }

    [Fact]
    public void AsReadOnlyUtf8View_FromReadOnlyBytePointerAndLength_ProjectsPrefixSlice()
    {
        // Arrange
        using var nativeString = NativeUtf8CString.FromString("4567_tail");
        var readOnlyPointer = nativeString.Pointer;

        // Act
        var view = readOnlyPointer.AsReadOnlyUtf8View(4);

        // Assert
        Assert.Equal(4, view.Length);
        Assert.Equal("4567", view.ToString());
    }

    [Fact]
    public void AsUtf8View_FromMutablePtrSpan_ProjectsSpanAndMutatesInPlace()
    {
        // Arrange
        using var scopedBytes = ScopedBuffer.FromSpan("hello_world"u8, stackalloc byte[16]);
        var tailPtrSpan = scopedBytes.AsPtrSpan(6, 5);

        // Act
        var mutableView = tailPtrSpan.AsUtf8View();
        mutableView[0] = (byte)'W';

        // Assert
        Assert.Equal("World", mutableView.ToString());
        Assert.Equal("hello_World", scopedBytes.AsReadOnlyUtf8View().ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8View_FromMutablePtrSpan_ProjectsSpanText()
    {
        // Arrange
        using var scopedBytes = ScopedBuffer.FromSpan("PtrSpanUtf8"u8, stackalloc byte[16]);
        var mutablePtrSpan = scopedBytes.AsPtrSpan();

        // Act
        var readOnlyView = mutablePtrSpan.AsReadOnlyUtf8View();

        // Assert
        Assert.Equal("PtrSpanUtf8", readOnlyView.ToString());
    }

    [Fact]
    public void AsReadOnlyUtf8View_FromReadOnlyPtrSpan_ProjectsNativeAndScopedStrings()
    {
        // Arrange
        using var nativeString = NativeUtf8CString.FromString("WGPU_Shader");
        using var scopedString = Utf8ScopedCString.FromString("RocksDB_Key", stackalloc byte[16]);
        var nativePtrSpan = nativeString.AsReadOnlyPtrSpan();
        var scopedPtrSpan = scopedString.AsReadOnlyPtrSpan();

        // Act
        var nativeView = nativePtrSpan.AsReadOnlyUtf8View();
        var scopedView = scopedPtrSpan.AsReadOnlyUtf8View();

        // Assert
        Assert.Equal("WGPU_Shader", nativeView.ToString());
        Assert.Equal("RocksDB_Key", scopedView.ToString());
    }

    [Fact]
    public void Utf8ViewProjections_OnEmptyPtrSpans_ReturnEmptyViews()
    {
        // Arrange
        var emptyMutable = PtrSpan<byte>.Empty;
        var emptyReadOnly = ReadOnlyPtrSpan<byte>.Empty;

        // Act
        var mutableView = emptyMutable.AsUtf8View();
        var readOnlyFromMutable = emptyMutable.AsReadOnlyUtf8View();
        var readOnlyView = emptyReadOnly.AsReadOnlyUtf8View();

        // Assert
        Assert.True(mutableView.IsEmpty);
        Assert.True(readOnlyFromMutable.IsEmpty);
        Assert.True(readOnlyView.IsEmpty);
    }
}
