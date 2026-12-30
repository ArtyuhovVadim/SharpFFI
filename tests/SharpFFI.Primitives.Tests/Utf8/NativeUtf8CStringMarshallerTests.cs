using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe partial class NativeUtf8CStringMarshallerTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockNativeUtf8Elements(
        ReadOnlySpan<NativeUtf8CString> nonNullableSpan,
        ReadOnlySpan<NativeUtf8CString?> nullableSpan,
        NativeUtf8CString?[] arrayElements);

    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial Utf8CString UcrtStrStrNative(NativeUtf8CString? haystack, NativeUtf8CString? needle);

    [Fact]
    public void ManagedToUnmanagedIn_ActiveInstance_ForwardsUnderlyingPointerWithoutCopying()
    {
        // Arrange
        using var active = NativeUtf8CString.FromString("alphaПривет");
        var marshaller = new NativeUtf8CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(active);
        var unmanagedPointer = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal((nint)active.Pointer, (nint)unmanagedPointer);
        Assert.False(active.IsDisposed);
        Assert.Equal("alphaПривет", active.ToString());
    }

    [Fact]
    public void ManagedToUnmanagedIn_NullInstance_ReturnsNullPointer()
    {
        // Arrange
        var marshaller = new NativeUtf8CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(null);
        var unmanagedPointer = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPointer);
    }

    [Fact]
    public void ManagedToUnmanagedIn_DisposedInstance_ReturnsNullPointer()
    {
        // Arrange
        var disposed = NativeUtf8CString.FromString("disposed");
        disposed.Dispose();
        var marshaller = new NativeUtf8CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(disposed);
        var unmanagedPointer = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPointer);
    }

    [Fact]
    public void LibraryImport_DirectNativeUtf8CStringInput_PassesZeroCopyPointerToStrStr()
    {
        // Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows ucrtbase.dll.");
        using var haystack = NativeUtf8CString.FromString("SharpFFI native interop");
        using var needle = NativeUtf8CString.FromString("native");

        // Act
        var found = UcrtStrStrNative(haystack, needle);

        // Assert
        Assert.False(found.IsNull);
        Assert.Equal((nint)(haystack.Pointer + 9), (nint)found.Pointer);
        Assert.Equal("native interop", found.ToString());
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_ActiveInstance_ReturnsUnderlyingPointerAndPreservesOwnership()
    {
        // Arrange
        using var active = NativeUtf8CString.FromString("alphaПривет");

        // Act
        var unmanagedPointer = NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(active);

        // Assert
        Assert.Equal((nint)active.Pointer, (nint)unmanagedPointer);
        Assert.False(active.IsDisposed);
        Assert.Equal("alphaПривет", active.ToString());
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_NullInstance_ReturnsNullPointer()
    {
        // Arrange
        NativeUtf8CString? nullInstance = null;

        // Act
        var unmanagedPointer = NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(nullInstance);

        // Assert
        Assert.Equal(0, (nint)unmanagedPointer);
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_DisposedInstance_ReturnsNullPointer()
    {
        // Arrange
        var disposed = NativeUtf8CString.FromString("disposed");
        disposed.Dispose();

        // Act
        var unmanagedPointer = NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(disposed);

        // Assert
        Assert.Equal(0, (nint)unmanagedPointer);
    }

    [Fact]
    public void ElementIn_ConvertToManaged_ValidPointer_AllocatesIndependentNativeUtf8CStringCopy()
    {
        // Arrange
        var rawUtf8 = "betaПривет\0"u8.ToArray();

        // Act
        NativeUtf8CString? copied;
        nint sourceAddress;
        fixed (byte* rawPointer = rawUtf8)
        {
            sourceAddress = (nint)rawPointer;
            copied = NativeUtf8CStringMarshaller.ElementIn.ConvertToManaged(rawPointer);
        }

        using var disposeCopied = copied;

        // Assert
        Assert.NotNull(copied);
        Assert.NotEqual(sourceAddress, (nint)copied.Pointer);
        Assert.Equal("betaПривет", copied.ToString());
    }

    [Fact]
    public void ElementIn_ConvertToManaged_NullPointer_ReturnsNull()
    {
        // Arrange
        byte* nullPointer = null;

        // Act
        var result = NativeUtf8CStringMarshaller.ElementIn.ConvertToManaged(nullPointer);

        // Assert
        Assert.Null(result);
    }
}
