using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class CrossTypeCStringTests
{
    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("Hello, Мир! 🚀")]
    public void CrossType_Utf8_EqualityAndHashCode_AreConsistentAcrossRepresentations(string text)
    {
        // Arrange
        using var native8 = NativeUtf8CString.FromString(text);

        Span<byte> stackBuf8 = stackalloc byte[256];
        var scoped8 = Utf8ScopedCString.FromString(text, stackBuf8);

        var rawUtf8 = Encoding.UTF8.GetBytes(text);
        var nullTermUtf8 = new byte[rawUtf8.Length + 1];
        rawUtf8.CopyTo(nullTermUtf8, 0);
        nullTermUtf8[rawUtf8.Length] = 0;

        // Act & Assert
        fixed (byte* p8 = nullTermUtf8)
        {
            var cstr8 = Utf8CString.FromPointer(p8);
            var roCstr8 = ReadOnlyUtf8CString.FromPointer(p8);

            // Hash code consistency across types
            var expectedHash8 = native8.GetHashCode();
            Assert.Equal(expectedHash8, cstr8.GetHashCode());
            Assert.Equal(expectedHash8, roCstr8.GetHashCode());

            // View equality across all 4 types
            var nativeView8 = native8.AsReadOnlyView();
            var scopedView8 = scoped8.AsReadOnlyView();
            var cstrView8 = cstr8.AsReadOnlyView();
            var roCstrView8 = roCstr8.AsReadOnlyView();

            Assert.True(nativeView8.Equals(scopedView8));
            Assert.True(nativeView8.Equals(cstrView8));
            Assert.True(nativeView8.Equals(roCstrView8));
            Assert.True(scopedView8.Equals(cstrView8));
            Assert.True(scopedView8.Equals(roCstrView8));
            Assert.True(cstrView8.Equals(roCstrView8));
        }

        scoped8.Dispose();
    }

    [Theory]
    [InlineData("")]
    [InlineData("a")]
    [InlineData("Hello, Мир! 🚀")]
    public void CrossType_Utf16_EqualityAndHashCode_AreConsistentAcrossRepresentations(string text)
    {
        // Arrange
        using var native16 = NativeUtf16CString.FromString(text);

        Span<char> stackBuf16 = stackalloc char[256];
        var scoped16 = Utf16ScopedCString.FromString(text, stackBuf16);

        var nullTermUtf16 = new char[text.Length + 1];
        text.CopyTo(0, nullTermUtf16, 0, text.Length);
        nullTermUtf16[text.Length] = '\0';

        // Act & Assert
        fixed (char* p16 = nullTermUtf16)
        {
            var cstr16 = Utf16CString.FromPointer(p16);
            var roCstr16 = ReadOnlyUtf16CString.FromPointer(p16);

            // Hash code consistency across types
            var expectedHash16 = native16.GetHashCode();
            Assert.Equal(expectedHash16, cstr16.GetHashCode());
            Assert.Equal(expectedHash16, roCstr16.GetHashCode());

            // View equality across all 4 types
            var nativeView16 = native16.AsReadOnlyView();
            var scopedView16 = scoped16.AsReadOnlyView();
            var cstrView16 = cstr16.AsReadOnlyView();
            var roCstrView16 = roCstr16.AsReadOnlyView();

            Assert.True(nativeView16.Equals(scopedView16));
            Assert.True(nativeView16.Equals(cstrView16));
            Assert.True(nativeView16.Equals(roCstrView16));
            Assert.True(scopedView16.Equals(cstrView16));
            Assert.True(scopedView16.Equals(roCstrView16));
            Assert.True(cstrView16.Equals(roCstrView16));
        }

        scoped16.Dispose();
    }

    [Fact]
    public void CrossEncoding_ToUtf8String_AsSpan_AndCStringFactories_WorkAcrossAllPrimitives()
    {
        const string sample = "SharpFFI 🚀 Мир";
        using var native8 = NativeUtf8CString.FromString(sample);
        using var native16 = NativeUtf16CString.FromString(sample);

        Span<byte> stack8 = stackalloc byte[128];
        Span<char> stack16 = stackalloc char[128];
        using var scoped8 = Utf8ScopedCString.FromUtf16CString(native16, stack8);
        using var scoped16 = Utf16ScopedCString.FromUtf8CString(native8, stack16);

        Assert.Equal(sample, scoped8.ToString());
        Assert.Equal(sample, scoped16.ToString());

        // Null CString round-trip preserves Null in ScopedCString
        using var nullScoped8 = Utf8ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, stack8);
        using var nullScoped16 = Utf16ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, stack16);
        Assert.True(nullScoped8.IsNull);
        Assert.True(nullScoped16.IsNull);

        // ToUtf8String() across Utf8ScopedCString and all UTF-16 primitives
        var expectedUtf8 = Utf8String.FromString(sample);
        Assert.Equal(expectedUtf8, scoped8.ToUtf8String());
        Assert.Equal(expectedUtf8, native16.ToUtf8String());
        Assert.Equal(expectedUtf8, scoped16.ToUtf8String());
        Assert.Equal(expectedUtf8, native16.AsReadOnlyView().ToUtf8String());
        Assert.Equal(expectedUtf8, ((ReadOnlyUtf16CString)native16).ToUtf8String());
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16Pointer(native16.Pointer));
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16PointerLength((ReadOnlyPtr)native16.Pointer, native16.Length));
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16CString(native16));

        // Native*CString FromPointer* and cross-encoding From*CString
        using var native8FromPtr = NativeUtf8CString.FromPointer(native8.Pointer);
        using var native8FromUtf16 = NativeUtf8CString.FromUtf16CString(native16);
        using var native16FromPtr = NativeUtf16CString.FromPointer(native16.Pointer);
        using var native16FromUtf8 = NativeUtf16CString.FromUtf8CString(native8);
        Assert.Equal(sample, native8FromPtr.ToString());
        Assert.Equal(sample, native8FromUtf16.ToString());
        Assert.Equal(sample, native16FromPtr.ToString());
        Assert.Equal(sample, native16FromUtf8.ToString());

        // AsReadOnlySpan() / AsSpan() parity
        Assert.True(expectedUtf8.AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));
        Assert.True(scoped8.AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));
        Assert.True(((ReadOnlyUtf8CString)native8).AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));

        Assert.True(native16.AsReadOnlySpan().SequenceEqual(sample.AsSpan()));
        Assert.True(scoped16.AsReadOnlySpan().SequenceEqual(sample.AsSpan()));
        Assert.True(((ReadOnlyUtf16CString)native16).AsReadOnlySpan().SequenceEqual(sample.AsSpan()));

        Span<byte> mutBuf8 = stackalloc byte[] { (byte)'a', (byte)'b', 0 };
        fixed (byte* pMut8 = mutBuf8)
        {
            var mutC8 = Utf8CString.FromPointer(pMut8);
            mutC8.AsSpan()[0] = (byte)'A';
            Assert.True(mutC8.AsReadOnlySpan().SequenceEqual("Ab"u8));
            Assert.Equal("Ab", mutC8.ToUtf8String().ToString());
        }

        Span<char> mutBuf16 = stackalloc char[] { 'x', 'y', '\0' };
        fixed (char* pMut16 = mutBuf16)
        {
            var mutC16 = Utf16CString.FromPointer(pMut16);
            mutC16.AsSpan()[0] = 'X';
            Assert.True(mutC16.AsReadOnlySpan().SequenceEqual("Xy"));
            Assert.Equal("Xy", mutC16.ToUtf16ViewAndUtf8Check());
        }
    }
}

file static class TestUtf16CStringExt
{
    public static string ToUtf16ViewAndUtf8Check(this Utf16CString value)
    {
        var view = value.AsView();
        Assert.Equal(value.ToUtf8String().ToString(), view.ToUtf8String().ToString());
        return view.ToString();
    }
}
