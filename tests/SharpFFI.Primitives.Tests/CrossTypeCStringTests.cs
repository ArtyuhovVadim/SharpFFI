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
        using var scoped8 = Utf8ScopedCString.FromUtf16CString(native16.AsCString(), stack8);
        using var scoped16 = Utf16ScopedCString.FromUtf8CString(native8.AsCString(), stack16);

        Assert.Equal(sample, scoped8.ToString());
        Assert.Equal(sample, scoped16.ToString());

        // Null CString input uniformly produces an empty null-terminated string across all owning string factories
        using var nullScoped8 = Utf8ScopedCString.FromUtf16CString(ReadOnlyUtf16CString.Null, stackalloc byte[4]);
        using var nullScoped16 = Utf16ScopedCString.FromUtf8CString(ReadOnlyUtf8CString.Null, stackalloc char[4]);
        Assert.False(nullScoped8.IsNull);
        Assert.True(nullScoped8.IsEmpty);
        Assert.False(nullScoped16.IsNull);
        Assert.True(nullScoped16.IsEmpty);

        // ToUtf8String() across Utf8ScopedCString and all UTF-16 primitives
        var expectedUtf8 = Utf8String.FromString(sample);
        Assert.Equal(expectedUtf8, scoped8.ToUtf8String());
        Assert.Equal(expectedUtf8, native16.ToUtf8String());
        Assert.Equal(expectedUtf8, scoped16.ToUtf8String());
        Assert.Equal(expectedUtf8, native16.AsReadOnlyView().ToUtf8String());
        Assert.Equal(expectedUtf8, native16.AsCString().ToUtf8String());
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16Pointer(native16.Pointer));
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16PointerLength(native16.Pointer, native16.Length));
        Assert.Equal(expectedUtf8, Utf8String.FromUtf16CString(native16.AsCString()));

        // Native*CString FromPointer* and cross-encoding From*CString
        using var native8FromPtr = NativeUtf8CString.FromPointer(native8.Pointer);
        using var native8FromUtf16 = NativeUtf8CString.FromUtf16CString(native16.AsCString());
        using var native16FromPtr = NativeUtf16CString.FromPointer(native16.Pointer);
        using var native16FromUtf8 = NativeUtf16CString.FromUtf8CString(native8.AsCString());
        Assert.Equal(sample, native8FromPtr.ToString());
        Assert.Equal(sample, native8FromUtf16.ToString());
        Assert.Equal(sample, native16FromPtr.ToString());
        Assert.Equal(sample, native16FromUtf8.ToString());

        // AsReadOnlySpan() / AsSpan() parity
        Assert.True(expectedUtf8.AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));
        Assert.True(scoped8.AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));
        Assert.True(native8.AsCString().AsReadOnlySpan().SequenceEqual(native8.AsReadOnlySpan()));

        Assert.True(native16.AsReadOnlySpan().SequenceEqual(sample.AsSpan()));
        Assert.True(scoped16.AsReadOnlySpan().SequenceEqual(sample.AsSpan()));
        Assert.True(native16.AsCString().AsReadOnlySpan().SequenceEqual(sample.AsSpan()));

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

    [Fact]
    public void MixedMutabilityAndSpanStringEqualityOperators_ResolveUnambiguouslyAcrossAllCStringTypes()
    {
        Span<byte> buf8 = stackalloc byte[] { (byte)'h', (byte)'e', (byte)'l', (byte)'l', (byte)'o', 0 };
        Span<char> buf16 = stackalloc char[] { 'h', 'e', 'l', 'l', 'o', '\0' };

        using var native8 = NativeUtf8CString.FromString("hello");
        using var native16 = NativeUtf16CString.FromString("hello");
        using var scoped8 = Utf8ScopedCString.FromString("hello", stackalloc byte[16]);
        using var scoped16 = Utf16ScopedCString.FromString("hello", stackalloc char[16]);

        fixed (byte* p8 = buf8)
        fixed (char* p16 = buf16)
        {
            var mut8 = Utf8CString.FromPointer(p8);
            var ro8 = native8.AsCString();
            Assert.True(mut8 == ro8);
            Assert.True(ro8 == mut8);
            Assert.False(mut8 != ro8);
            Assert.True(mut8 == "hello"u8);
            Assert.True("hello"u8 == mut8);
            Assert.True(ro8 == "hello"u8);
            Assert.True("hello"u8 == ro8);
            Assert.True(native8 == "hello"u8);
            Assert.True("hello"u8 == native8);
            Assert.True(scoped8 == "hello"u8);
            Assert.True("hello"u8 == scoped8);
            Assert.False(Utf8CString.Null == ""u8);
            Assert.False(ReadOnlyUtf8CString.Null == ""u8);
            Assert.False(Utf8ScopedCString.Null == ""u8);
            Assert.True(Utf8CString.Null == default);
            Assert.True(ReadOnlyUtf8CString.Null == default);
            Assert.True(Utf8ScopedCString.Null == default);
            Assert.False(native8 == default);
            Assert.False(native8 == null);

            var mut16 = Utf16CString.FromPointer(p16);
            var ro16 = native16.AsCString();
            Assert.True(mut16 == ro16);
            Assert.True(ro16 == mut16);
            Assert.False(mut16 != ro16);
            Assert.True(mut16 == "hello");
            Assert.True("hello" == mut16);
            Assert.True(mut16 == "hello".AsSpan());
            Assert.True(ro16 == "hello");
            Assert.True("hello" == ro16);
            Assert.True(ro16 == "hello".AsSpan());
            Assert.True(native16 == "hello");
            Assert.True("hello" == native16);
            Assert.True(native16 == "hello".AsSpan());
            Assert.True(scoped16 == "hello");
            Assert.True("hello" == scoped16);
            Assert.True(scoped16 == "hello".AsSpan());

            string? nullStr = null;
            Assert.True(Utf16CString.Null == nullStr);
            Assert.True(ReadOnlyUtf16CString.Null == nullStr);
            Assert.True(Utf16ScopedCString.Null == nullStr);
            Assert.False(native16 == nullStr);
            Assert.True(((NativeUtf16CString?)null) == nullStr);
            Assert.True(Utf16CString.Null == default);
            Assert.True(ReadOnlyUtf16CString.Null == default);
            Assert.True(Utf16ScopedCString.Null == default);
            Assert.False(native16 == default);
            Assert.False(native16 == null);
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
