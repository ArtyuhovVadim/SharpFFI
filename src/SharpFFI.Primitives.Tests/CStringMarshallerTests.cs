using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe partial class CStringMarshallerTests
{
    // Compile-time verification that LibraryImportGenerator accepts all MarshalModes
    // (In, Ref, Out, Return, and Collection ElementIn/ElementOut) via [NativeMarshalling]
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf8CString MockUtf8Echo(
        ReadOnlyUtf8CString input,
        Utf8CString mutableInput,
        ref Utf8CString byRef,
        out ReadOnlyUtf8CString output,
        ReadOnlySpan<ReadOnlyUtf8CString> spanElements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf16CString MockUtf16Echo(
        ReadOnlyUtf16CString input,
        Utf16CString mutableInput,
        ref Utf16CString byRef,
        out ReadOnlyUtf16CString output,
        ReadOnlySpan<ReadOnlyUtf16CString> spanElements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockNativeUtf8Elements(
        ReadOnlySpan<NativeUtf8CString> nonNullableSpan,
        ReadOnlySpan<NativeUtf8CString?> nullableSpan,
        NativeUtf8CString?[] arrayElements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockNativeUtf16Elements(
        ReadOnlySpan<NativeUtf16CString> nonNullableSpan,
        ReadOnlySpan<NativeUtf16CString?> nullableSpan,
        NativeUtf16CString?[] arrayElements);

    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial Utf8CString UcrtStrStr(ReadOnlyUtf8CString haystack, ReadOnlyUtf8CString needle);

    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial Utf8CString UcrtStrStrNative(NativeUtf8CString? haystack, NativeUtf8CString? needle);

    [LibraryImport("ucrtbase", EntryPoint = "wcsstr")]
    private static partial Utf16CString UcrtWcsStr(ReadOnlyUtf16CString haystack, ReadOnlyUtf16CString needle);

    [LibraryImport("ucrtbase", EntryPoint = "wcsstr")]
    private static partial Utf16CString UcrtWcsStrNative(NativeUtf16CString? haystack, NativeUtf16CString? needle);

    [Fact]
    public static void Utf8CStringMarshaller_RoundtripPointers_PreservesExactAddress()
    {
        // Null pointers
        ((nint)Utf8CStringMarshaller.ConvertToUnmanaged(Utf8CString.Null)).ShouldBe(0);
        Utf8CStringMarshaller.ConvertToManaged(null).IsNull.ShouldBeTrue();

        ((nint)Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(ReadOnlyUtf8CString.Null)).ShouldBe(0);
        Utf8CStringMarshaller.ReadOnly.ConvertToManaged(null).IsNull.ShouldBeTrue();

        // Non-null pointers
        var buffer = "hello\0"u8.ToArray();
        fixed (byte* ptr = buffer)
        {
            var mutable = Utf8CString.FromPointer(ptr);
            var unmanagedMutable = Utf8CStringMarshaller.ConvertToUnmanaged(mutable);
            ((nint)unmanagedMutable).ShouldBe((nint)ptr);
            ((nint)Utf8CStringMarshaller.ConvertToManaged(unmanagedMutable).Pointer).ShouldBe((nint)ptr);

            var readOnly = ReadOnlyUtf8CString.FromPointer(ptr);
            var unmanagedReadOnly = Utf8CStringMarshaller.ReadOnly.ConvertToUnmanaged(readOnly);
            ((nint)unmanagedReadOnly).ShouldBe((nint)ptr);
            ((nint)Utf8CStringMarshaller.ReadOnly.ConvertToManaged(unmanagedReadOnly).Pointer).ShouldBe((nint)ptr);
        }
    }

    [Fact]
    public static void Utf16CStringMarshaller_RoundtripPointers_PreservesExactAddress()
    {
        // Null pointers
        ((nint)Utf16CStringMarshaller.ConvertToUnmanaged(Utf16CString.Null)).ShouldBe(0);
        Utf16CStringMarshaller.ConvertToManaged(null).IsNull.ShouldBeTrue();

        ((nint)Utf16CStringMarshaller.ReadOnly.ConvertToUnmanaged(ReadOnlyUtf16CString.Null)).ShouldBe(0);
        Utf16CStringMarshaller.ReadOnly.ConvertToManaged(null).IsNull.ShouldBeTrue();

        // Non-null pointers
        char[] buffer = ['h', 'e', 'l', 'l', 'o', '\0'];
        fixed (char* ptr = buffer)
        {
            var mutable = Utf16CString.FromPointer(ptr);
            var unmanagedMutable = Utf16CStringMarshaller.ConvertToUnmanaged(mutable);
            ((nint)unmanagedMutable).ShouldBe((nint)ptr);
            ((nint)Utf16CStringMarshaller.ConvertToManaged(unmanagedMutable).Pointer).ShouldBe((nint)ptr);

            var readOnly = ReadOnlyUtf16CString.FromPointer(ptr);
            var unmanagedReadOnly = Utf16CStringMarshaller.ReadOnly.ConvertToUnmanaged(readOnly);
            ((nint)unmanagedReadOnly).ShouldBe((nint)ptr);
            ((nint)Utf16CStringMarshaller.ReadOnly.ConvertToManaged(unmanagedReadOnly).Pointer).ShouldBe((nint)ptr);
        }
    }

    [Fact]
    public static void LibraryImport_EndToEndExecution_MarshalsUtf8AndUtf16CStrings()
    {
        if (!OperatingSystem.IsWindows())
            return;

        // UTF-8 end-to-end via ucrtbase!strstr
        using var haystack8 = NativeUtf8CString.FromString("SharpFFI native interop");
        using var needle8 = NativeUtf8CString.FromString("native");
        var found8 = UcrtStrStr(haystack8, needle8);
        found8.IsNull.ShouldBeFalse();
        found8.ToString().ShouldBe("native interop");

        // UTF-16 end-to-end via ucrtbase!wcsstr
        using var haystack16 = NativeUtf16CString.FromString("SharpFFI wide interop");
        using var needle16 = NativeUtf16CString.FromString("wide");
        var found16 = UcrtWcsStr(haystack16, needle16);
        found16.IsNull.ShouldBeFalse();
        found16.ToString().ShouldBe("wide interop");

        // Direct Native*CString input marshalling with GC.KeepAlive protection (including null and disposed instances)
        var foundNative8 = UcrtStrStrNative(haystack8, needle8);
        ((nint)foundNative8.Pointer).ShouldBe((nint)(haystack8.Pointer + 9));

        var foundNative16 = UcrtWcsStrNative(haystack16, needle16);
        ((nint)foundNative16.Pointer).ShouldBe((nint)(haystack16.Pointer + 9));

        var marshaller8 = new NativeUtf8CStringMarshaller.ManagedToUnmanagedIn();
        marshaller8.FromManaged(null);
        ((nint)marshaller8.ToUnmanaged()).ShouldBe(0);
        marshaller8.Free();

        var marshaller16 = new NativeUtf16CStringMarshaller.ManagedToUnmanagedIn();
        marshaller16.FromManaged(null);
        ((nint)marshaller16.ToUnmanaged()).ShouldBe(0);
        marshaller16.Free();
    }

    [Fact]
    public static void NativeCStringMarshaller_ElementIn_RoundtripsAndPreservesOwnership()
    {
        ((nint)NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(null)).ShouldBe(0);
        NativeUtf8CStringMarshaller.ElementIn.ConvertToManaged(null).ShouldBeNull();

        using (var active8 = NativeUtf8CString.FromString("alphaПривет"))
        {
            var ptr8 = NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(active8);
            ((nint)ptr8).ShouldBe((nint)active8.Pointer);
            active8.ToString().ShouldBe("alphaПривет");
        }

        var disposed8 = NativeUtf8CString.FromString("disposed");
        disposed8.Dispose();
        ((nint)NativeUtf8CStringMarshaller.ElementIn.ConvertToUnmanaged(disposed8)).ShouldBe(0);

        var rawUtf8 = "betaПривет\0"u8.ToArray();
        fixed (byte* rawPtr8 = rawUtf8)
        {
            using var copied8 = NativeUtf8CStringMarshaller.ElementIn.ConvertToManaged(rawPtr8);
            copied8.ShouldNotBeNull();
            ((nint)copied8.Pointer).ShouldNotBe((nint)rawPtr8);
            copied8.ToString().ShouldBe("betaПривет");
        }

        ((nint)NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(null)).ShouldBe(0);
        NativeUtf16CStringMarshaller.ElementIn.ConvertToManaged(null).ShouldBeNull();

        using (var active16 = NativeUtf16CString.FromString("alphaПривет"))
        {
            var ptr16 = NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(active16);
            ((nint)ptr16).ShouldBe((nint)active16.Pointer);
            active16.ToString().ShouldBe("alphaПривет");
        }

        var disposed16 = NativeUtf16CString.FromString("disposed");
        disposed16.Dispose();
        ((nint)NativeUtf16CStringMarshaller.ElementIn.ConvertToUnmanaged(disposed16)).ShouldBe(0);

        char[] rawUtf16 = ['b', 'e', 't', 'a', 'П', 'р', 'и', '\0'];
        fixed (char* rawPtr16 = rawUtf16)
        {
            using var copied16 = NativeUtf16CStringMarshaller.ElementIn.ConvertToManaged(rawPtr16);
            copied16.ShouldNotBeNull();
            ((nint)copied16.Pointer).ShouldNotBe((nint)rawPtr16);
            copied16.ToString().ShouldBe("betaПри");
        }
    }
}
