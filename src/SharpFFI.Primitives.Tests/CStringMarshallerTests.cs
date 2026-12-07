using System.Runtime.InteropServices;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe partial class CStringMarshallerTests
{
    // Compile-time verification that LibraryImportGenerator accepts blittable Utf8CString / Utf16CString
    // directly across value, ref, out, return, and zero-copy Span<T> / ReadOnlySpan<T> signatures.
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf8CString MockUtf8Echo(
        ReadOnlyUtf8CString input,
        Utf8CString mutableInput,
        ref Utf8CString byRef,
        out ReadOnlyUtf8CString output,
        Span<Utf8CString> mutableSpanElements,
        ReadOnlySpan<ReadOnlyUtf8CString> spanElements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial Utf16CString MockUtf16Echo(
        ReadOnlyUtf16CString input,
        Utf16CString mutableInput,
        ref Utf16CString byRef,
        out ReadOnlyUtf16CString output,
        Span<Utf16CString> mutableSpanElements,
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

    [LibraryImport("ucrtbase", EntryPoint = "strtol")]
    private static partial int UcrtStrTol(ReadOnlyUtf8CString str, Span<Utf8CString> endPtrSpan, int radix);

    [LibraryImport("ucrtbase", EntryPoint = "wcstol")]
    private static partial int UcrtWcsTol(ReadOnlyUtf16CString str, Span<Utf16CString> endPtrSpan, int radix);

    [Fact]
    public static void LibraryImport_EndToEndExecution_PassesBlittableCStringsAndMutatesSpansInPlace()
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

        // Zero-copy in-place Span<Utf8CString> / Span<Utf16CString> write without [Out] attribute
        using var numWithTail8 = NativeUtf8CString.FromString("12345_utf8_tail");
        Span<Utf8CString> endSpan8 = stackalloc Utf8CString[1];
        UcrtStrTol(numWithTail8, endSpan8, 10).ShouldBe(12345);
        endSpan8[0].IsNull.ShouldBeFalse();
        endSpan8[0].ToString().ShouldBe("_utf8_tail");

        using var numWithTail16 = NativeUtf16CString.FromString("67890_utf16_tail");
        Span<Utf16CString> endSpan16 = stackalloc Utf16CString[1];
        UcrtWcsTol(numWithTail16, endSpan16, 10).ShouldBe(67890);
        endSpan16[0].IsNull.ShouldBeFalse();
        endSpan16[0].ToString().ShouldBe("_utf16_tail");

        // Direct Native*CString input marshalling with GC.KeepAlive protection (including null instances)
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
