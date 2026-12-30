using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Utf8;

public sealed unsafe partial class Utf8StringMarshallerTests
{
    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockUtf8StringElementsIn(ReadOnlySpan<Utf8String> items, int count);

    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial ReadOnlyUtf8CString UcrtStrStrManaged(Utf8String haystack, Utf8String needle);

    [Fact]
    public void GetPinnableReference_NonEmptyString_PointsToFirstByteAndNullTerminator()
    {
        // Arrange
        var managed = Utf8String.FromString("managed");

        // Act
        byte firstByte;
        byte terminator;
        fixed (byte* pointer = &Utf8StringMarshaller.GetPinnableReference(managed))
        {
            firstByte = pointer[0];
            terminator = pointer[managed.Length];
        }

        // Assert
        Assert.Equal((byte)'m', firstByte);
        Assert.Equal((byte)0, terminator);
    }

    [Fact]
    public void GetPinnableReference_DefaultString_PointsToZeroTerminator()
    {
        // Arrange
        Utf8String defaultString = default;

        // Act
        byte terminator;
        bool isNonNull;
        fixed (byte* pointer = &Utf8StringMarshaller.GetPinnableReference(defaultString))
        {
            isNonNull = pointer != null;
            terminator = *pointer;
        }

        // Assert
        Assert.True(isNonNull);
        Assert.Equal((byte)0, terminator);
    }

    [Fact]
    public void LibraryImport_DirectInputPinning_PassesZeroCopyInteriorPointerToStrStr()
    {
        // Arrange
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Requires Windows ucrtbase.dll.");
        var haystack = Utf8String.FromString("SharpFFI managed Utf8String interop");
        var needle = Utf8String.FromString("managed");

        // Act
        ReadOnlyUtf8CString found;
        nint expectedInteriorAddress;
        fixed (byte* pHaystack = haystack)
        {
            found = UcrtStrStrManaged(haystack, needle);
            expectedInteriorAddress = (nint)(pHaystack + 9);
        }

        // Assert
        Assert.False(found.IsNull);
        Assert.Equal("managed Utf8String interop", found.ToString());
        Assert.Equal(expectedInteriorAddress, (nint)found.Pointer);
    }

    [Fact]
    public void ConvertToUnmanaged_AndFree_NonEmptyString_AllocatesNullTerminatedUnmanagedCopy()
    {
        // Arrange
        var managed = Utf8String.FromString("managed");

        // Act
        var unmanaged = Utf8StringMarshaller.ConvertToUnmanaged(managed);
        string decoded;
        byte terminator;
        try
        {
            decoded = ReadOnlyUtf8CString.FromPointer(unmanaged).ToString();
            terminator = unmanaged[managed.Length];
        }
        finally
        {
            Utf8StringMarshaller.Free(unmanaged);
        }

        // Assert
        Assert.Equal("managed", decoded);
        Assert.Equal((byte)0, terminator);
    }

    [Fact]
    public void ConvertToUnmanaged_AndFree_DefaultString_AllocatesSingleZeroTerminator()
    {
        // Arrange
        Utf8String defaultString = default;

        // Act
        var unmanaged = Utf8StringMarshaller.ConvertToUnmanaged(defaultString);
        byte terminator;
        try
        {
            terminator = *unmanaged;
        }
        finally
        {
            Utf8StringMarshaller.Free(unmanaged);
        }

        // Assert
        Assert.Equal((byte)0, terminator);
    }

    [Fact]
    public void ElementIn_ConvertToUnmanagedConvertToManagedAndFree_RoundTripsUtf8String()
    {
        // Arrange
        var original = Utf8String.FromString("element-Привет");

        // Act
        var unmanaged = Utf8StringMarshaller.ElementIn.ConvertToUnmanaged(original);
        Utf8String roundTripped;
        try
        {
            roundTripped = Utf8StringMarshaller.ElementIn.ConvertToManaged(unmanaged);
        }
        finally
        {
            Utf8StringMarshaller.ElementIn.Free(unmanaged);
        }

        // Assert
        Assert.Equal(original, roundTripped);
    }

    [Fact]
    public void ElementIn_ConvertToManaged_NullPointer_ReturnsEmptyUtf8String()
    {
        // Arrange
        byte* nullPointer = null;

        // Act
        var result = Utf8StringMarshaller.ElementIn.ConvertToManaged(nullPointer);

        // Assert
        Assert.True(result.IsEmpty);
        Assert.Equal(Utf8String.Empty, result);
    }
}
