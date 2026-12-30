using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe partial class NativeUtf16CStringMarshallerTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf16CString MockUtf16Echo(
        ReadOnlyUtf16CString input,
        Utf16CString mutableInput,
        ref Utf16CString byRef,
        out ReadOnlyUtf16CString output,
        Span<Utf16CString> mutableSpanElements,
        ReadOnlySpan<ReadOnlyUtf16CString> spanElements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockNativeUtf16Elements(
        ReadOnlySpan<NativeUtf16CString> nonNullableSpan,
        ReadOnlySpan<NativeUtf16CString?> nullableSpan,
        NativeUtf16CString?[] arrayElements);

    [LibraryImport("ucrtbase", EntryPoint = "wcsstr")]
    private static partial Utf16CString UcrtWcsStr(ReadOnlyUtf16CString haystack, ReadOnlyUtf16CString needle);

    [LibraryImport("ucrtbase", EntryPoint = "wcsstr")]
    private static partial Utf16CString UcrtWcsStrNative(NativeUtf16CString? haystack, NativeUtf16CString? needle);

    [LibraryImport("ucrtbase", EntryPoint = "wcstol")]
    private static partial int UcrtWcsTol(ReadOnlyUtf16CString str, Span<Utf16CString> endPtrSpan, int radix);

    [Fact]
    public void ManagedToUnmanagedIn_ActiveInstance_ForwardsExactPointerAndPreservesLifetime()
    {
        // Arrange
        using var managed = NativeUtf16CString.FromString("SharpFFI");
        var marshaller = new NativeUtf16CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(managed);
        var unmanagedPtr = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal((nint)managed.Pointer, (nint)unmanagedPtr);
        Assert.False(managed.IsDisposed);
        Assert.Equal("SharpFFI", managed.ToString());
    }

    [Fact]
    public void ManagedToUnmanagedIn_NullInstance_ReturnsNullPointerAndFreesSafely()
    {
        // Arrange
        var marshaller = new NativeUtf16CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(null);
        var unmanagedPtr = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ManagedToUnmanagedIn_DisposedInstance_ReturnsNullPointer()
    {
        // Arrange
        var disposed = NativeUtf16CString.FromString("temp");
        disposed.Dispose();
        var marshaller = new NativeUtf16CStringMarshaller.ManagedToUnmanagedIn();

        // Act
        marshaller.FromManaged(disposed);
        var unmanagedPtr = marshaller.ToUnmanaged();
        marshaller.Free();

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_ActiveInstance_ForwardsPointerWithoutTransferringOwnership()
    {
        // Arrange
        using var active = NativeUtf16CString.FromString("alphaПривет");

        // Act
        var unmanagedPtr = NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(active);

        // Assert
        Assert.Equal((nint)active.Pointer, (nint)unmanagedPtr);
        Assert.False(active.IsDisposed);
        Assert.Equal("alphaПривет", active.ToString());
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_NullInstance_ReturnsNullPointer()
    {
        // Arrange
        NativeUtf16CString? managed = null;

        // Act
        var unmanagedPtr = NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(managed);

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ElementIn_ConvertToUnmanaged_DisposedInstance_ReturnsNullPointer()
    {
        // Arrange
        var disposed = NativeUtf16CString.FromString("disposed");
        disposed.Dispose();

        // Act
        var unmanagedPtr = NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(disposed);

        // Assert
        Assert.Equal(0, (nint)unmanagedPtr);
    }

    [Fact]
    public void ElementIn_ConvertToManaged_NullPointer_ReturnsNull()
    {
        // Arrange
        char* unmanagedPtr = null;

        // Act
        var managed = NativeUtf16CStringMarshaller.ElementIn.ConvertToManaged(unmanagedPtr);

        // Assert
        Assert.Null(managed);
    }

    [Fact]
    public void ElementIn_ConvertToManaged_ValidUnmanagedPointer_AllocatesIndependentCopy()
    {
        // Arrange
        char* rawUtf16 = stackalloc char[] { 'b', 'e', 't', 'a', 'П', 'р', 'и', '\0' };

        // Act
        using var copied = NativeUtf16CStringMarshaller.ElementIn.ConvertToManaged(rawUtf16);

        // Assert
        Assert.NotNull(copied);
        Assert.NotEqual((nint)rawUtf16, (nint)copied.Pointer);
        Assert.Equal("betaПри", copied.ToString());
    }

    [Fact]
    public void LibraryImport_WcsStrWithReadOnlyUtf16CString_FindsSubstringInNativeCall()
    {
        if (!OperatingSystem.IsWindows())
            return;

        // Arrange
        using var haystack = NativeUtf16CString.FromString("SharpFFI wide interop");
        using var needle = NativeUtf16CString.FromString("wide");

        // Act
        var found = UcrtWcsStr(haystack.AsCString(), needle.AsCString());

        // Assert
        Assert.False(found.IsNull);
        Assert.Equal("wide interop", found.ToString());
    }

    [Fact]
    public void LibraryImport_WcsStrWithNativeUtf16CString_MarshalsZeroCopyPointerWithKeepAlive()
    {
        if (!OperatingSystem.IsWindows())
            return;

        // Arrange
        using var haystack = NativeUtf16CString.FromString("SharpFFI wide interop");
        using var needle = NativeUtf16CString.FromString("wide");

        // Act
        var found = UcrtWcsStrNative(haystack, needle);

        // Assert
        Assert.Equal((nint)(haystack.Pointer + 9), (nint)found.Pointer);
        Assert.Equal("wide interop", found.ToString());
    }

    [Fact]
    public void LibraryImport_WcsTolWithMutableUtf16CStringSpan_MutatesEndPointerInPlaceZeroCopy()
    {
        if (!OperatingSystem.IsWindows())
            return;

        // Arrange
        using var numWithTail = NativeUtf16CString.FromString("67890_utf16_tail");
        Span<Utf16CString> endSpan = stackalloc Utf16CString[1];

        // Act
        var parsedNumber = UcrtWcsTol(numWithTail.AsCString(), endSpan, 10);

        // Assert
        Assert.Equal(67890, parsedNumber);
        Assert.False(endSpan[0].IsNull);
        Assert.Equal("_utf16_tail", endSpan[0].ToString());
    }
}
