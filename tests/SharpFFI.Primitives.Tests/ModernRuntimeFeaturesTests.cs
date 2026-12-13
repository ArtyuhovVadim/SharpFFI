using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe partial class ModernRuntimeFeaturesTests
{
    // Compile-time verification that LibraryImportGenerator accepts blittable Bool8 and Bool32
    // across In, Ref, Out, Return, and zero-copy Span<T> / ReadOnlySpan<T> signatures.
    [LibraryImport("SharpFFI_MockNative")]
    private static partial Bool8 MockBool8Interop(
        Bool8 input,
        ref Bool8 byRef,
        out Bool8 output,
        Span<Bool8> mutableElements,
        ReadOnlySpan<Bool8> elements);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial Bool32 MockBool32Interop(
        Bool32 input,
        ref Bool32 byRef,
        out Bool32 output,
        Span<Bool32> mutableElements,
        ReadOnlySpan<Bool32> elements);

    [LibraryImport("ucrtbase", EntryPoint = "memset")]
    private static partial void* UcrtMemSetBool8(Span<Bool8> dest, int c, nuint count);

    [LibraryImport("ucrtbase", EntryPoint = "memset")]
    private static partial void* UcrtMemSetBool32(Span<Bool32> dest, int c, nuint count);

    private static bool GenericEquals<T>(T left, T right)
        where T : IEquatable<T>, allows ref struct => left.Equals(right);

    private static int GenericCompare<T>(T left, T right)
        where T : IComparable<T>, allows ref struct => left.CompareTo(right);

    private static bool GenericTryFormatChars<T>(T value, Span<char> destination, out int charsWritten)
        where T : ISpanFormattable, allows ref struct => value.TryFormat(destination, out charsWritten, default, null);

    private static bool GenericTryFormatUtf8<T>(T value, Span<byte> utf8Destination, out int bytesWritten)
        where T : IUtf8SpanFormattable, allows ref struct => value.TryFormat(utf8Destination, out bytesWritten, default, null);

    private static bool GenericOperatorEquals<T>(T left, T right)
        where T : IEqualityOperators<T, T, bool> => left == right && !(left != right);

    private static bool GenericOperatorLessThan<T>(T left, T right)
        where T : IComparisonOperators<T, T, bool> => left < right && left <= right && right > left && right >= left;

    private static T GenericParseString<T>(string s)
        where T : IParsable<T> => T.Parse(s, null);

    private static bool GenericTryParseString<T>(string? s, out T? result)
        where T : IParsable<T> => T.TryParse(s, null, out result);

    private static T GenericParseChars<T>(ReadOnlySpan<char> s)
        where T : ISpanParsable<T> => T.Parse(s, null);

    private static T GenericParseUtf8<T>(ReadOnlySpan<byte> utf8)
        where T : IUtf8SpanParsable<T> => T.Parse(utf8, null);

    [Fact]
    public static void Bool8AndBool32_NormalizedValueRawValueAndInPlaceSpanPinning_WorkCorrectly()
    {
        Assert.Equal(1, Unsafe.SizeOf<Bool8>());
        Assert.Equal(4, Unsafe.SizeOf<Bool32>());

        Assert.False(Bool8.False.Value);
        Assert.Equal((byte)0, (byte)Bool8.False);
        Assert.Equal((byte)0, Bool8.False.RawValue);
        Assert.True(Bool8.True.Value);
        Assert.Equal((byte)1, (byte)Bool8.True);
        Assert.Equal((byte)1, Bool8.True.RawValue);

        var rawBool8 = Bool8.FromRaw((byte)42);
        Assert.Equal((byte)42, rawBool8.RawValue);
        Assert.True(rawBool8.Value);
        Assert.Equal((byte)1, (byte)rawBool8);
        Assert.True((bool)rawBool8);
        Assert.True(rawBool8 == Bool8.True);
        Assert.True(rawBool8 == true);
        Assert.Equal(1, rawBool8.GetHashCode());
        Assert.Equal(1u, new Bool32(rawBool8).RawValue);

        Assert.False(Bool32.False.Value);
        Assert.Equal(0u, (uint)Bool32.False);
        Assert.Equal(0u, Bool32.False.RawValue);
        Assert.True(Bool32.True.Value);
        Assert.Equal(1u, (uint)Bool32.True);
        Assert.Equal(1u, Bool32.True.RawValue);

        var rawBool32 = Bool32.FromRaw(0xDEADBEEFu);
        Assert.Equal(0xDEADBEEFu, rawBool32.RawValue);
        Assert.True(rawBool32.Value);
        Assert.Equal(1u, (uint)rawBool32);
        Assert.True((bool)rawBool32);
        Assert.True(rawBool32 == Bool32.True);
        Assert.True(rawBool32 == true);
        Assert.True(rawBool8 == rawBool32);
        Assert.Equal(1, rawBool32.GetHashCode());
        Assert.Equal((byte)1, new Bool8(rawBool32).RawValue);

        Assert.Equal(Bool8.True, new Bool8((sbyte)-5));
        Assert.Equal(Bool8.False, new Bool8((sbyte)0));
        Assert.Equal(Bool32.True, new Bool32(-1));
        Assert.Equal(Bool32.False, new Bool32(0));

        if (OperatingSystem.IsWindows())
        {
            Span<Bool8> span8 = stackalloc Bool8[4];
            UcrtMemSetBool8(span8, 1, 4);
            Assert.Equal(Bool8.True, span8[0]);
            Assert.Equal((byte)1, span8[3].RawValue);

            Span<Bool32> span32 = stackalloc Bool32[2];
            UcrtMemSetBool32(span32, 0x2A, 2 * sizeof(uint));
            Assert.True(span32[0].Value);
            Assert.Equal(1u, (uint)span32[0]);
            Assert.Equal(0x2A2A2A2Au, span32[0].RawValue);
            Assert.Equal(Bool32.True, span32[1]);
        }
    }

    [Fact]
    public static void Bool8AndBool32_ParseAndTryParse_CharAndUtf8_WorkCorrectly()
    {
        // String & ReadOnlySpan<char>
        Assert.Equal(new Bool8(true), Bool8.Parse("True"));
        Assert.Equal(new Bool8(false), Bool8.Parse("  false  ".AsSpan()));
        Assert.Equal(new Bool32(true), Bool32.Parse("TRUE"));
        Assert.Equal(new Bool32(false), Bool32.Parse("\tFalse\r\n".AsSpan()));

        Assert.Equal(new Bool8(true), GenericParseString<Bool8>("true"));
        Assert.Equal(new Bool32(false), GenericParseChars<Bool32>("false"));

        // UTF-8 spans including whitespace, Unicode whitespace, and embedded/trailing null padding
        Assert.Equal(new Bool8(true), Bool8.Parse("true"u8));
        Assert.Equal(new Bool8(false), Bool8.Parse("FALSE"u8));
        Assert.Equal(new Bool8(true), Bool8.Parse("True\0"u8));
        Assert.Equal(new Bool8(true), Bool8.Parse(" True"u8));
        Assert.Equal(new Bool8(true), Bool8.Parse("\0  TrUe \t\n\0"u8));
        Assert.Equal(new Bool8(true), Bool8.Parse("\u00A0\u2003tRuE\u3000\0"u8));
        Assert.Equal(new Bool32(false), Bool32.Parse("\0\0fAlSe\0"u8));
        Assert.Equal(new Bool32(false), Bool32.Parse("\u00A0FaLsE\u2003"u8));
        Assert.Equal(new Bool8(true), GenericParseUtf8<Bool8>("True"u8));
        Assert.Equal(new Bool32(false), GenericParseUtf8<Bool32>("False"u8));

        // Invalid inputs (including 4-byte and 5-byte near-misses and untyped null via OverloadResolutionPriority)
        Assert.False(Bool8.TryParse(null, out _));
        Assert.False(Bool32.TryParse(null, out _));
        Assert.False(GenericTryParseString<Bool8>(null, out _));
        Assert.False(Bool8.TryParse("1", out _));
        Assert.False(Bool8.TryParse("yes".AsSpan(), out _));
        Assert.False(Bool8.TryParse(""u8, out _));
        Assert.False(Bool8.TryParse("1"u8, out _));
        Assert.False(Bool8.TryParse("tru"u8, out _));
        Assert.False(Bool8.TryParse("truX"u8, out _));
        Assert.False(Bool8.TryParse("falsX"u8, out _));
        Assert.False(Bool8.TryParse("   \0\u00A0 "u8, out _));
        Assert.False(Bool8.TryParse([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e'], out _));
        Assert.False(Bool32.TryParse("invalid"u8, out _));

        Assert.Throws<ArgumentNullException>(() => Bool8.Parse(null!));
        Assert.Throws<ArgumentNullException>(() => Bool32.Parse(null!));
        Assert.Throws<FormatException>(() => Bool8.Parse("not_a_bool"));
        Assert.Throws<FormatException>(() => Bool8.Parse("0"u8));
        Assert.Throws<FormatException>(() => Bool32.Parse("1"u8));
    }

    [Fact]
    public static void Bool8AndBool32_FormattingAndGenericOperators_WorkCorrectly()
    {
        var b8True = new Bool8(true);
        var b8False = new Bool8(false);
        var b32True = new Bool32(true);
        var b32False = new Bool32(false);

        Assert.True(GenericOperatorEquals(b8True, new Bool8(42)));
        Assert.True(GenericOperatorLessThan(b8False, b8True));
        Assert.True(GenericOperatorEquals(b32True, new Bool32(99u)));
        Assert.True(GenericOperatorLessThan(b32False, b32True));

        // Span<char> TryFormat
        Span<char> charBuf = stackalloc char[8];
        Assert.True(b8True.TryFormat(charBuf, out var cw));
        Assert.True(charBuf[..cw].SequenceEqual("True"));
        Assert.False(b8False.TryFormat(charBuf[..4], out cw));
        Assert.Equal(0, cw);

        Assert.True(b32False.TryFormat(charBuf, out cw));
        Assert.True(charBuf[..cw].SequenceEqual("False"));
        Assert.False(b32True.TryFormat(charBuf[..3], out cw));
        Assert.Equal(0, cw);

        // Span<byte> TryFormat
        Span<byte> utf8Buf = stackalloc byte[8];
        Assert.True(b8False.TryFormat(utf8Buf, out var bw));
        Assert.True(utf8Buf[..bw].SequenceEqual("False"u8));
        Assert.False(b8True.TryFormat(utf8Buf[..3], out bw));
        Assert.Equal(0, bw);

        Assert.True(b32True.TryFormat(utf8Buf, out bw));
        Assert.True(utf8Buf[..bw].SequenceEqual("True"u8));
        Assert.False(b32False.TryFormat(utf8Buf[..4], out bw));
        Assert.Equal(0, bw);

        // Interpolation (UTF-16 and UTF-8)
        Assert.Equal("True-False-True-False", $"{b8True}-{b8False}-{b32True}-{b32False}");

        Span<byte> interpUtf8 = stackalloc byte[32];
        Assert.True(System.Text.Unicode.Utf8.TryWrite(interpUtf8, $"{b8True}/{b32False}", out var written));
        Assert.True(interpUtf8[..written].SequenceEqual("True/False"u8));
    }

    [Fact]
    public static void AllowsRefStruct_GenericDispatch_WorksForViewsAndScopedCStrings()
    {
        Span<byte> utf8A = stackalloc byte[] { (byte)'A', (byte)'B' };
        Span<byte> utf8B = stackalloc byte[] { (byte)'A', (byte)'C' };
        var view8A = Utf8StringView.FromUtf8Span(utf8A);
        var view8B = Utf8StringView.FromUtf8Span(utf8B);
        ReadOnlyUtf8StringView roView8A = view8A;
        ReadOnlyUtf8StringView roView8B = view8B;

        using var scoped8A = Utf8ScopedCString.FromString("AB", stackalloc byte[16]);
        using var scoped8B = Utf8ScopedCString.FromString("AC", stackalloc byte[16]);

        Assert.True(GenericEquals(view8A, Utf8StringView.FromUtf8Span("AB"u8.ToArray())));
        Assert.True(GenericEquals(roView8A, ReadOnlyUtf8StringView.FromUtf8Span("AB"u8)));
        Assert.True(GenericEquals(scoped8A, Utf8ScopedCString.FromString("AB", stackalloc byte[16])));

        Assert.True(GenericCompare(view8A, view8B) < 0);
        Assert.True(GenericCompare(roView8B, roView8A) > 0);
        Assert.True(GenericCompare(scoped8A, scoped8B) < 0);

        Span<char> utf16A = stackalloc char[] { 'A', 'B' };
        Span<char> utf16B = stackalloc char[] { 'A', 'C' };
        var view16A = Utf16StringView.FromUtf16Span(utf16A);
        var view16B = Utf16StringView.FromUtf16Span(utf16B);
        ReadOnlyUtf16StringView roView16A = view16A;
        ReadOnlyUtf16StringView roView16B = view16B;

        using var scoped16A = Utf16ScopedCString.FromString("AB", stackalloc char[16]);
        using var scoped16B = Utf16ScopedCString.FromString("AC", stackalloc char[16]);

        Assert.True(GenericEquals(view16A, Utf16StringView.FromUtf16Span(['A', 'B'])));
        Assert.True(GenericEquals(roView16A, ReadOnlyUtf16StringView.FromUtf16Span("AB")));
        Assert.True(GenericEquals(scoped16A, Utf16ScopedCString.FromString("AB", stackalloc char[16])));

        Assert.True(GenericCompare(view16A, view16B) < 0);
        Assert.True(GenericCompare(roView16B, roView16A) > 0);
        Assert.True(GenericCompare(scoped16A, scoped16B) < 0);

        Span<char> charOut = stackalloc char[16];
        Span<byte> byteOut = stackalloc byte[16];

        Assert.True(GenericTryFormatChars(view8A, charOut, out var cw));
        Assert.True(charOut[..cw].SequenceEqual("AB"));
        Assert.True(GenericTryFormatUtf8(view16A, byteOut, out var bw));
        Assert.True(byteOut[..bw].SequenceEqual("AB"u8));

        Assert.True(GenericTryFormatChars(scoped8A, charOut, out cw));
        Assert.True(charOut[..cw].SequenceEqual("AB"));
        Assert.True(GenericTryFormatUtf8(scoped16A, byteOut, out bw));
        Assert.True(byteOut[..bw].SequenceEqual("AB"u8));
    }

    [Fact]
    public static void Interpolation_Utf16AndUtf8_WorksForAllStringPrimitives()
    {
        const string sample = "Привет 🚀 FFI";
        var utf8NullTerm = Encoding.UTF8.GetBytes(sample + "\0");
        var utf16NullTerm = (sample + "\0").ToCharArray();

        fixed (byte* p8 = utf8NullTerm)
        fixed (char* p16 = utf16NullTerm)
        {
            var view8 = Utf8StringView.FromPointerLength(p8, utf8NullTerm.Length - 1);
            ReadOnlyUtf8StringView roView8 = view8;
            var cstr8 = Utf8CString.FromPointer(p8);
            ReadOnlyUtf8CString roCstr8 = cstr8;
            using var native8 = NativeUtf8CString.FromString(sample);
            using var scoped8 = Utf8ScopedCString.FromString(sample, stackalloc byte[64]);

            var view16 = Utf16StringView.FromPointerLength(p16, utf16NullTerm.Length - 1);
            ReadOnlyUtf16StringView roView16 = view16;
            var cstr16 = Utf16CString.FromPointer(p16);
            ReadOnlyUtf16CString roCstr16 = cstr16;
            using var native16 = NativeUtf16CString.FromString(sample);
            using var scoped16 = Utf16ScopedCString.FromString(sample, stackalloc char[64]);

            // UTF-16 DefaultInterpolatedStringHandler
            Assert.Equal($"[{sample}]", $"[{cstr8}]");
            Assert.Equal($"[{sample}]", $"[{roCstr8}]");
            Assert.Equal($"[{sample}]", $"[{native8}]");
            Assert.Equal($"[{sample}]", $"[{scoped8.AsCString()}]");
            Assert.Equal("[][]", $"[{Utf8CString.Null}][{ReadOnlyUtf8CString.Null}]");

            Assert.Equal($"[{sample}]", $"[{view16}]");
            Assert.Equal($"[{sample}]", $"[{roView16}]");
            Assert.Equal($"[{sample}]", $"[{cstr16}]");
            Assert.Equal($"[{sample}]", $"[{roCstr16}]");
            Assert.Equal($"[{sample}]", $"[{native16}]");
            Assert.Equal($"[{sample}]", $"[{scoped16.AsReadOnlyView()}]");
            Assert.Equal("[][][]", $"[{Utf16CString.Null}][{ReadOnlyUtf16CString.Null}][{ReadOnlyUtf16StringView.Empty}]");

            // UTF-8 Utf8.TryWriteInterpolatedStringHandler
            var expectedUtf8 = Encoding.UTF8.GetBytes($"[{sample}]");
            Span<byte> dest = stackalloc byte[128];

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{view8}]", out var w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{roView8}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{cstr8}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{roCstr8}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{native8}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{scoped8.AsReadOnlyView()}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{view16}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{roView16}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{cstr16}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{roCstr16}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{native16}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));

            Assert.True(System.Text.Unicode.Utf8.TryWrite(dest, $"[{scoped16.AsReadOnlyView()}]", out w));
            Assert.True(dest[..w].SequenceEqual(expectedUtf8));
        }
    }

    [Fact]
    public static void Utf8StringView_TryFormatLargeBuffer_DecodesIntoCharsAndBytesCleanly()
    {
        var largeString = new string('Я', 400); // 800 UTF-8 bytes
        var utf8Bytes = Encoding.UTF8.GetBytes(largeString);
        var view = Utf8StringView.FromUtf8Span(utf8Bytes);

        Span<char> charDest = new char[400];
        Assert.True(view.TryFormat(charDest, out var charsWritten));
        Assert.Equal(400, charsWritten);
        Assert.True(charDest.SequenceEqual(largeString));

        var utf8Dest = new byte[820];
        Assert.True(System.Text.Unicode.Utf8.TryWrite(utf8Dest, $"Header:{view}:Footer", out var bytesWritten));
        Assert.Equal($"Header:{largeString}:Footer", Encoding.UTF8.GetString(utf8Dest.AsSpan(0, bytesWritten)));
    }

    [Fact]
    public static void TryFormat_InsufficientBuffer_ReturnsFalseAndZeroWritten()
    {
        var view8 = ReadOnlyUtf8StringView.FromUtf8Span("Hello"u8);
        var view16 = ReadOnlyUtf16StringView.FromUtf16Span("Привет"); // 6 chars, 12 UTF-8 bytes

        Span<char> tinyChars = stackalloc char[2];
        Span<byte> tinyBytes = stackalloc byte[3];

        Assert.False(view8.TryFormat(tinyChars, out var cw));
        Assert.Equal(0, cw);
        Assert.False(view8.TryFormat(tinyBytes, out var bw));
        Assert.Equal(0, bw);

        Assert.False(view16.TryFormat(tinyChars, out cw));
        Assert.Equal(0, cw);
        Assert.False(view16.TryFormat(tinyBytes, out bw));
        Assert.Equal(0, bw);
    }

    [Fact]
    public static void ValidationProperties_IsAsciiAndIsValidUtf8_ReturnExpected()
    {
        Assert.True(ReadOnlyUtf8StringView.Empty.IsAscii);
        Assert.True(ReadOnlyUtf8StringView.Empty.IsValidUtf8);
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span("Hello_123!"u8).IsAscii);
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span("Hello_123!"u8).IsValidUtf8);
        Assert.False(ReadOnlyUtf8StringView.FromUtf8Span("Привет 🚀"u8).IsAscii);
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span("Привет 🚀"u8).IsValidUtf8);

        byte[] invalidUtf8 = [0xFF, 0x80];
        var mutableInvalid8 = Utf8StringView.FromUtf8Span(invalidUtf8);
        Assert.False(mutableInvalid8.IsAscii);
        Assert.False(mutableInvalid8.IsValidUtf8);

        Assert.True(ReadOnlyUtf16StringView.Empty.IsAscii);
        Assert.True(ReadOnlyUtf16StringView.FromUtf16Span("Hello_123!").IsAscii);
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span("Привет").IsAscii);
        Assert.False(Utf16StringView.FromUtf16Span("🚀".ToCharArray()).IsAscii);
    }

    [Fact]
    public static void ComparisonOperators_CStringsAndNativeCStrings_HandleNullAndOrdering()
    {
        var empty8 = "\0"u8.ToArray();
        var alpha8 = "alpha\0"u8.ToArray();
        var beta8 = "beta\0"u8.ToArray();

        fixed (byte* pEmpty = empty8)
        fixed (byte* pAlpha = alpha8)
        fixed (byte* pBeta = beta8)
        {
            var cNull = Utf8CString.Null;
            var cEmpty = Utf8CString.FromPointer(pEmpty);
            var cAlpha = Utf8CString.FromPointer(pAlpha);
            var cBeta = Utf8CString.FromPointer(pBeta);

            Assert.True(GenericOperatorLessThan(cNull, cEmpty));
            Assert.True(GenericOperatorLessThan(cEmpty, cAlpha));
            Assert.True(GenericOperatorLessThan(cAlpha, cBeta));
            Assert.True(GenericOperatorEquals(cAlpha, Utf8CString.FromPointer(pAlpha)));
            Assert.Equal(1, cAlpha.CompareTo((object?)null));
            Assert.Throws<ArgumentException>(() => cAlpha.CompareTo("invalid"));

            ReadOnlyUtf8CString roNull = cNull;
            ReadOnlyUtf8CString roAlpha = cAlpha;
            Assert.True(GenericOperatorLessThan(roNull, roAlpha));
        }

        char[] empty16 = ['\0'];
        char[] alpha16 = ['a', 'l', 'p', 'h', 'a', '\0'];
        char[] beta16 = ['b', 'e', 't', 'a', '\0'];

        fixed (char* pEmpty16 = empty16)
        fixed (char* pAlpha16 = alpha16)
        fixed (char* pBeta16 = beta16)
        {
            var cNull = Utf16CString.Null;
            var cEmpty = Utf16CString.FromPointer(pEmpty16);
            var cAlpha = Utf16CString.FromPointer(pAlpha16);
            var cBeta = Utf16CString.FromPointer(pBeta16);

            Assert.True(GenericOperatorLessThan(cNull, cEmpty));
            Assert.True(GenericOperatorLessThan(cEmpty, cAlpha));
            Assert.True(GenericOperatorLessThan(cAlpha, cBeta));
            Assert.Equal(1, cAlpha.CompareTo((object?)null));
            Assert.Throws<ArgumentException>(() => cAlpha.CompareTo("invalid"));

            ReadOnlyUtf16CString roNull = cNull;
            ReadOnlyUtf16CString roAlpha = cAlpha;
            Assert.True(GenericOperatorLessThan(roNull, roAlpha));
        }

        using var n8A = NativeUtf8CString.FromString("alpha");
        using var n8B = NativeUtf8CString.FromString("beta");
        NativeUtf8CString? n8Null = null;
        Assert.True(n8Null < n8A);
        Assert.True(n8A > n8Null);
        Assert.True(GenericOperatorLessThan(n8A, n8B));
        Assert.True(GenericOperatorEquals(n8A, NativeUtf8CString.FromString("alpha")));

        using var n16A = NativeUtf16CString.FromString("alpha");
        using var n16B = NativeUtf16CString.FromString("beta");
        NativeUtf16CString? n16Null = null;
        Assert.True(n16Null < n16A);
        Assert.True(n16A > n16Null);
        Assert.True(GenericOperatorLessThan(n16A, n16B));
    }

    [Fact]
    public static void Enumerators_RunesAndChars_WorkAcrossAllStringPrimitives()
    {
        const string sample = "AЯ€🚀𝄞Z";
        var expectedRunes = sample.EnumerateRunes().ToArray();
        var expectedChars = sample.ToCharArray();

        using var native8 = NativeUtf8CString.FromString(sample);
        using var scoped8 = Utf8ScopedCString.FromString(sample, stackalloc byte[64]);
        ReadOnlyUtf8CString roCstr8 = native8.AsCString();

        var runesFromNative8 = new List<Rune>();
        foreach (var r in native8.EnumerateRunes()) runesFromNative8.Add(r);
        Assert.Equal(expectedRunes, runesFromNative8);

        var charsFromScoped8 = new List<char>();
        foreach (var c in scoped8.EnumerateChars()) charsFromScoped8.Add(c);
        Assert.Equal(expectedChars, charsFromScoped8);

        var charsFromCstr8 = new List<char>();
        foreach (var c in roCstr8.EnumerateChars()) charsFromCstr8.Add(c);
        Assert.Equal(expectedChars, charsFromCstr8);

        // Null CString yields 0 items
        Assert.False(Utf8CString.Null.GetEnumerator().MoveNext());
        Assert.False(Utf8CString.Null.EnumerateChars().MoveNext());

        // Malformed UTF-8 in Utf8CharEnumerator yields U+FFFD
        var malformedCharEnum = ReadOnlyUtf8StringView.FromUtf8Span([0xFF, (byte)'X']).EnumerateChars();
        Assert.True(malformedCharEnum.MoveNext());
        Assert.Equal('\uFFFD', malformedCharEnum.Current);
        Assert.True(malformedCharEnum.MoveNext());
        Assert.Equal('X', malformedCharEnum.Current);
        Assert.False(malformedCharEnum.MoveNext());

        using var native16 = NativeUtf16CString.FromString(sample);
        using var scoped16 = Utf16ScopedCString.FromString(sample, stackalloc char[64]);
        ReadOnlyUtf16CString roCstr16 = native16.AsCString();

        var runesFromNative16 = new List<Rune>();
        foreach (var r in native16.EnumerateRunes()) runesFromNative16.Add(r);
        Assert.Equal(expectedRunes, runesFromNative16);

        var charsFromScoped16 = new List<char>();
        foreach (var c in scoped16.EnumerateChars()) charsFromScoped16.Add(c);
        Assert.Equal(expectedChars, charsFromScoped16);

        var charsFromView16 = new List<char>();
        var mutableView16 = Utf16StringView.FromUtf16Span(sample.ToCharArray());
        foreach (var c in mutableView16.EnumerateChars()) charsFromView16.Add(c);
        Assert.Equal(expectedChars, charsFromView16);

        var runesFromCstr16 = new List<Rune>();
        foreach (var r in roCstr16) runesFromCstr16.Add(r);
        Assert.Equal(expectedRunes, runesFromCstr16);

        Assert.False(Utf16CString.Null.GetEnumerator().MoveNext());
        Assert.False(Utf16CString.Null.EnumerateChars().MoveNext());
    }

    [Fact]
    public static void TwinConsistency_CrossMutabilityPointerDisposedAndNullSemantics_WorkSymmetrically()
    {
        // 1. ScopedCString.Null vs empty FromString("") matches ReadOnly*CString semantics
        var scopedNull8 = Utf8ScopedCString.Null;
        Assert.True(scopedNull8.IsNull);
        Assert.Equal(0, (nint)scopedNull8.Pointer);
        using var scopedEmpty8 = Utf8ScopedCString.FromString("", stackalloc byte[4]);
        Assert.False(scopedEmpty8.IsNull);
        Assert.NotEqual(0, (nint)scopedEmpty8.Pointer);
        Assert.False(scopedNull8 == scopedEmpty8);
        Assert.True(scopedNull8 < scopedEmpty8);
        Assert.False(scopedNull8.AsCString() == scopedEmpty8.AsCString());

        var scopedNull16 = Utf16ScopedCString.Null;
        Assert.True(scopedNull16.IsNull);
        Assert.Equal(0, (nint)scopedNull16.Pointer);
        using var scopedEmpty16 = Utf16ScopedCString.FromString("", stackalloc char[4]);
        Assert.False(scopedEmpty16.IsNull);
        Assert.False(scopedNull16 == scopedEmpty16);
        Assert.True(scopedNull16 < scopedEmpty16);

        // 2. Native*CString.Value and IsDisposed
        var native8 = NativeUtf8CString.FromString("test");
        Assert.False(native8.IsDisposed);
        Assert.NotEqual(0, (nint)native8.Pointer);
        native8.Dispose();
        Assert.True(native8.IsDisposed);
        Assert.Equal(0, (nint)native8.Pointer);

        var native16 = NativeUtf16CString.FromString("test");
        Assert.False(native16.IsDisposed);
        Assert.NotEqual(0, (nint)native16.Pointer);
        native16.Dispose();
        Assert.True(native16.IsDisposed);
        Assert.Equal(0, (nint)native16.Pointer);

        // 3. Two-way Equals & CompareTo between Mutable and ReadOnly views/CStrings + conversions & static helpers
        Span<byte> mutableBytes = stackalloc byte[] { (byte)'a', (byte)'b' };
        var mutView8 = Utf8StringView.FromUtf8Span(mutableBytes);
        ReadOnlyUtf8StringView roView8FromSpan = mutableBytes;
        Assert.True(mutView8.Equals(roView8FromSpan));
        Assert.True(roView8FromSpan.Equals(mutView8));
        Assert.Equal(0, mutView8.CompareTo(roView8FromSpan));
        Assert.Equal(3, ReadOnlyUtf8StringView.GetNullTerminatedLength("abc\0def"u8));
        Assert.Equal(Utf8StringView.GetHashCode("abc"u8), ReadOnlyUtf8StringView.GetHashCode("abc"u8));

        Span<char> mutableChars = stackalloc char[] { 'a', 'b' };
        var mutView16 = Utf16StringView.FromUtf16Span(mutableChars);
        ReadOnlyUtf16StringView roView16FromSpan = mutableChars;
        ReadOnlyUtf16StringView roView16FromString = "ab";
        Assert.True(mutView16.Equals(roView16FromSpan));
        Assert.True(mutView16.Equals(roView16FromString));
        Assert.True(mutView16.CompareTo(ReadOnlyUtf16StringView.FromString("ac")) < 0);
        Assert.Equal(3, ReadOnlyUtf16StringView.GetNullTerminatedLength("abc\0def"));
        Assert.Equal(Utf16StringView.GetHashCode("abc"), ReadOnlyUtf16StringView.GetHashCode("abc"));

        var raw8 = "hello\0"u8.ToArray();
        var raw16 = "hello\0".ToCharArray();
        fixed (byte* p8 = raw8)
        fixed (char* p16 = raw16)
        {
            var mutCstr8 = Utf8CString.FromPointer(p8);
            var roCstr8 = ReadOnlyUtf8CString.FromPointer(p8);
            Assert.True(mutCstr8.Equals(roCstr8));
            Assert.Equal(0, mutCstr8.CompareTo(roCstr8));

            var mutCstr16 = Utf16CString.FromPointer(p16);
            var roCstr16 = ReadOnlyUtf16CString.FromPointer(p16);
            Assert.True(mutCstr16.Equals(roCstr16));
            Assert.Equal(0, mutCstr16.CompareTo(roCstr16));
        }

        // 4. Hybrid GetHashCode fast-path & 4-lane 64-bit long path across all length buckets, byte sensitivity, and zero-byte length distinction
        int[] lengths = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 12, 15, 16, 17, 24, 31, 32, 33, 40, 48, 63, 64, 65, 96, 127, 128, 129, 256];
        foreach (var len in lengths)
        {
            var bufA = new byte[len];
            var bufB = new byte[len];
            for (var i = 0; i < len; i++)
            {
                bufA[i] = (byte)((i * 31 + 7) & 0x7F);
                bufB[i] = bufA[i];
            }

            var baseHash = Utf8StringView.GetHashCode(bufA);
            Assert.Equal(Utf8StringView.GetHashCode(bufB), baseHash);

            for (var pos = 0; pos < len; pos++)
            {
                bufB[pos] ^= 0x01;
                Assert.NotEqual(baseHash, Utf8StringView.GetHashCode(bufB));
                bufB[pos] ^= 0x01;
            }
        }

        // Distinct zero-filled lengths must not collide with each other or empty span
        var zeroHashes = new HashSet<int>
        {
            Utf8StringView.GetHashCode([]),
            Utf8StringView.GetHashCode([0]),
            Utf8StringView.GetHashCode([0, 0]),
            Utf8StringView.GetHashCode([0, 0, 0]),
            Utf8StringView.GetHashCode([0, 0, 0, 0]),
            Utf8StringView.GetHashCode([0, 0, 0, 0, 0]),
            Utf8StringView.GetHashCode([0, 0, 0, 0, 0, 0, 0, 0]),
            Utf8StringView.GetHashCode(new byte[9]),
            Utf8StringView.GetHashCode(new byte[16]),
            Utf8StringView.GetHashCode(new byte[17]),
            Utf8StringView.GetHashCode(new byte[24]),
            Utf8StringView.GetHashCode(new byte[32]),
            Utf8StringView.GetHashCode(new byte[33]),
            Utf8StringView.GetHashCode(new byte[40]),
            Utf8StringView.GetHashCode(new byte[48]),
            Utf8StringView.GetHashCode(new byte[63]),
            Utf8StringView.GetHashCode(new byte[64]),
            Utf8StringView.GetHashCode(new byte[65]),
            Utf8StringView.GetHashCode(new byte[128])
        };
        Assert.Equal(19, zeroHashes.Count);
    }

    [Fact]
    public static void NativeAndScopedUtf16_FromUtf8SpanAndParsable_WorkCorrectly()
    {
        // Parsable interfaces on NativeUtf8CString & NativeUtf16CString
        using var parsed8FromStr = GenericParseString<NativeUtf8CString>("Hello 🚀");
        using var parsed8FromChars = GenericParseChars<NativeUtf8CString>("Hello 🚀");
        using var parsed8FromUtf8 = GenericParseUtf8<NativeUtf8CString>("Hello 🚀\0ignored"u8);
        Assert.Equal("Hello 🚀", parsed8FromStr.ToString());
        Assert.Equal("Hello 🚀", parsed8FromChars.ToString());
        Assert.Equal("Hello 🚀", parsed8FromUtf8.ToString());
        Assert.False(GenericTryParseString<NativeUtf8CString>(null, out _));
        Assert.Throws<ArgumentNullException>(() => _ = GenericParseString<NativeUtf8CString>(null!));

        using var parsed16FromStr = GenericParseString<NativeUtf16CString>("Привет 🚀");
        using var parsed16FromChars = GenericParseChars<NativeUtf16CString>("Привет 🚀");
        using var parsed16FromUtf8 = GenericParseUtf8<NativeUtf16CString>("Привет 🚀\0ignored"u8);
        Assert.Equal("Привет 🚀", parsed16FromStr.ToString());
        Assert.Equal("Привет 🚀", parsed16FromChars.ToString());
        Assert.Equal("Привет 🚀", parsed16FromUtf8.ToString());
        Assert.False(GenericTryParseString<NativeUtf16CString>(null, out _));
        Assert.Throws<ArgumentNullException>(() => _ = GenericParseString<NativeUtf16CString>(null!));

        using var empty16 = NativeUtf16CString.FromUtf8Span([] );
        Assert.True(empty16.IsEmpty);

        // Utf16ScopedCString.FromUtf8Span:
        // 1) Fast stackalloc path (utf8Bytes.Length < pinnedBuffer.Length)
        Span<char> largeStack = stackalloc char[32];
        using var scopedFast = Utf16ScopedCString.FromUtf8Span("Привет\0tail"u8, largeStack);
        Assert.Equal("Привет", scopedFast.ToString());
        Assert.Equal(6, scopedFast.Length);

        // 2) Exact-count stackalloc path (12 UTF-8 bytes >= 8 chars buffer, but 6 UTF-16 chars + 1 <= 8!)
        Span<char> tightStack = stackalloc char[8];
        using var scopedTight = Utf16ScopedCString.FromUtf8Span("Привет"u8, tightStack);
        Assert.Equal("Привет", scopedTight.ToString());
        ReadOnlyUtf16CString tightPtr = scopedTight.AsCString();
        fixed (char* pTight = tightStack)
        {
            Assert.Equal((nint)pTight, (nint)tightPtr.Pointer);
        }

        // 3) Heap fallback path (buffer too small)
        Span<char> tinyStack = stackalloc char[2];
        using var scopedHeap = Utf16ScopedCString.FromUtf8Span("Привет 🚀"u8, tinyStack);
        Assert.Equal("Привет 🚀", scopedHeap.ToString());
    }

    [Fact]
    public static void BrokenSurrogateAndMalformedUtf8_TranscodeWithoutFallbackHeapAllocations()
    {
        // Embedded '\0' slicing an emoji surrogate pair (\uD83D\uDE80) leaves an unpaired high surrogate '\uD83D'
        const string slicedSurrogate = "hello_world_123456789012\uD83D\0\uDE80_tail";
        const string expectedReplaced = "hello_world_123456789012\uFFFD";

        var utf8Str = Utf8String.FromUtf16Span(slicedSurrogate.AsSpan(0, 25));
        Assert.True(utf8Str.IsValidUtf8);
        Assert.Equal(expectedReplaced, utf8Str.ToString());

        using (var native8 = NativeUtf8CString.FromString(slicedSurrogate))
        {
            Assert.Equal(expectedReplaced, native8.ToString());
        }

        byte[] malformedUtf8 = [(byte)'o', (byte)'k', 0xFF, 0xE2, 0x80, (byte)'!'];

        // Warmup JIT (including Tier-0 -> Tier-1 Dynamic PGO promotion) before measuring thread allocations
        for (var i = 0; i < 64; i++)
        {
            _ = RunScopedBrokenTranscode(slicedSurrogate, malformedUtf8);
            _ = RunNativeBrokenTranscode(slicedSurrogate);
        }

        var beforeScoped = GC.GetAllocatedBytesForCurrentThread();
        (int lenStack, int lenHeap, int lenUtf16) lengths = default;
        for (var i = 0; i < 32; i++)
            lengths = RunScopedBrokenTranscode(slicedSurrogate, malformedUtf8);
        var scopedAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeScoped;

        Assert.Equal(27, lengths.lenStack);
        Assert.Equal(27, lengths.lenHeap);
        Assert.Equal(5, lengths.lenUtf16);
        Assert.Equal(0L, scopedAllocated);

        // NativeUtf8CString is a class (~32 B on x64); verify no +112 B EncoderReplacementFallbackBuffer is allocated
        var beforeNative = GC.GetAllocatedBytesForCurrentThread();
        var nativeLen = RunNativeBrokenTranscode(slicedSurrogate);
        var nativeAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeNative;

        Assert.Equal(27, nativeLen);
        Assert.True(nativeAllocated <= 48L);

        // Also verify > 4096-element exact counting path allocates 0 B fallback buffers on invalid tails
        var largeBrokenUtf16 = new string('Я', 4200) + "\uD83D" + new string('z', 200);
        var largeMalformedUtf8 = new byte[4500];
        Array.Fill(largeMalformedUtf8, (byte)'a');
        largeMalformedUtf8[10] = 0xD0;
        largeMalformedUtf8[11] = 0x9F; // valid Cyrillic 'П' so Ascii.IsValid is false
        largeMalformedUtf8[^2] = 0xE2;
        largeMalformedUtf8[^1] = 0x80; // truncated 3-byte sequence at tail

        for (var i = 0; i < 16; i++)
        {
            _ = RunLargeScopedBrokenTranscode(largeBrokenUtf16, largeMalformedUtf8);
        }

        var beforeLargeScoped = GC.GetAllocatedBytesForCurrentThread();
        var largeLengths = RunLargeScopedBrokenTranscode(largeBrokenUtf16, largeMalformedUtf8);
        var largeScopedAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLargeScoped;

        Assert.Equal(4200 * 2 + 3 + 200, largeLengths.lenUtf8);
        Assert.Equal(4500 - 2, largeLengths.lenUtf16);
        Assert.Equal(0L, largeScopedAllocated);
    }

    [Fact]
    public static void Utf8LineEnumerator_HandlesShortLinesAndUnicodeLeadsBeforeAndAfterNewLineAcrossVectorWindows()
    {
        // Short lines (< 18 B scalar path)
        var shortLines = new List<string>();
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span("a\nb\r\nc\rd\fe"u8).EnumerateLines())
            shortLines.Add(line.ToString());
        Assert.Equal(["a", "b", "c", "d", "e"], shortLines);

        // >= 66 B Vector512 window:
        // 1) ASCII '\n' BEFORE non-linebreak 0xC2 ('©') and 0xE2 ('”') in the same 64-byte window
        // 2) Non-linebreak 0xC2 ('©') and 0xE2 ('”') BEFORE ASCII '\n' in the same 64-byte window
        // 3) True Unicode line breaks U+0085 (C2 85), U+2028 (E2 80 A8), U+2029 (E2 80 A9) before '\n' and straddling byte 63
        var boundary63Prefix = new string('x', 63);
        var doc = $"lead\nquote_”_copy_©_padding_0123456789_0123456789_0123456789_0123456789\n" +
                  $"©_and_”_before_lf_0123456789_0123456789\n" +
                  $"nel_split\u0085ls_split\u2028ps_split\u2029" +
                  $"{boundary63Prefix}\u2028tail_end";
        var utf8Doc = Encoding.UTF8.GetBytes(doc);

        var actual = new List<string>();
        foreach (var line in ReadOnlyUtf8StringView.FromUtf8Span(utf8Doc).EnumerateLines())
            actual.Add(line.ToString());

        var expected = new List<string>();
        foreach (var line in doc.AsSpan().EnumerateLines())
            expected.Add(line.ToString());

        Assert.Equal(expected, actual);
    }

    [Fact]
    public static void Utf8ComparisonTrimAndUtf16Validation_FastPathsMatchExpectedSemantics()
    {
        // Kebab-case / HTTP headers with single '-' separators + Cyrillic OrdinalIgnoreCase
        var hdrLower = ReadOnlyUtf8StringView.FromUtf8Span("x-amz-server-side-encryption-customer-algorithm"u8);
        var hdrMixed = ReadOnlyUtf8StringView.FromUtf8Span("X-Amz-Server-Side-Encryption-Customer-Algorithm"u8);
        var hdrOther = ReadOnlyUtf8StringView.FromUtf8Span("X-Amz-Server-Side-Encryption-Customer-Key"u8);

        Assert.True(hdrLower.Equals(hdrMixed, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, hdrLower.CompareTo(hdrMixed, StringComparison.OrdinalIgnoreCase));
        Assert.True(hdrLower.CompareTo(hdrOther, StringComparison.OrdinalIgnoreCase) < 0);

        var cyrA = ReadOnlyUtf8StringView.FromUtf8Span("x-header-привет"u8);
        var cyrB = ReadOnlyUtf8StringView.FromUtf8Span("X-HEADER-ПРИВЕТ"u8);
        Assert.True(cyrA.Equals(cyrB, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, cyrA.CompareTo(cyrB, StringComparison.OrdinalIgnoreCase));

        // Single-space and multi-whitespace Trim / TrimStart / TrimEnd + CSV Split with TrimEntries
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span(" "u8).Trim().IsEmpty);
        Assert.True(ReadOnlyUtf8StringView.FromUtf8Span("  "u8).Trim().IsEmpty);
        Assert.Equal("token", ReadOnlyUtf8StringView.FromUtf8Span(" token "u8).Trim().ToString());
        Assert.Equal("token", ReadOnlyUtf8StringView.FromUtf8Span(" token"u8).TrimStart().ToString());
        Assert.Equal("token", ReadOnlyUtf8StringView.FromUtf8Span("token "u8).TrimEnd().ToString());
        Assert.Equal("token", ReadOnlyUtf8StringView.FromUtf8Span(" \t\u00A0token\u2003 "u8).Trim().ToString());

        var csv = ReadOnlyUtf8StringView.FromUtf8Span("alpha, beta, ,  , gamma , \t delta \n"u8);
        Span<Range> ranges = stackalloc Range[8];
        var rangeCount = csv.Split(ranges, (byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var tokens = new List<string>(rangeCount);
        for (var i = 0; i < rangeCount; i++)
            tokens.Add(csv[ranges[i]].ToString());
        Assert.Equal(["alpha", "beta", "gamma", "delta"], tokens);

        // Utf16 IsValidUtf16 with adjacent emoji runs, short BMP gaps, and broken surrogates
        var validEmojiBurst = new string('a', 40) + "🚀🚀🚀🚀🚀" + "x🚀yz🎯!" + new string('b', 40) + "🎉";
        Assert.True(ReadOnlyUtf16StringView.FromString(validEmojiBurst).IsValidUtf16);
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span((validEmojiBurst + "\uD83D").AsSpan()).IsValidUtf16);
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(("🚀🚀\uDE80abc").AsSpan()).IsValidUtf16);
        Assert.False(ReadOnlyUtf16StringView.FromUtf16Span(("🚀🚀\uD83Dabc").AsSpan()).IsValidUtf16);
    }

    [Fact]
    public static void MultiIterationBrokenTranscoding_AndEmptyInlineCStringBuffers_BehaveSafely()
    {
        // 1. Multi-iteration (> 256 B / > 128 chars) transcoding with broken UTF-16 surrogates and invalid UTF-8 sequences across scratch boundaries
        var longBrokenUtf16 = new string('A', 130) + "\uD800" + new string('Я', 80) + "\uDC00" + new string('Z', 150) + "\uD83D";
        var expectedUtf8 = Encoding.UTF8.GetBytes(longBrokenUtf16);

        var utf8Str = Utf8String.FromUtf16Span(longBrokenUtf16);
        Assert.Equal(expectedUtf8.Length, utf8Str.Length);
        Assert.True(utf8Str.Span.SequenceEqual(expectedUtf8));

        using var native8 = NativeUtf8CString.FromUtf16Span(longBrokenUtf16);
        Assert.Equal(expectedUtf8.Length, native8.Length);
        Assert.True(native8.AsReadOnlySpan().SequenceEqual(expectedUtf8));

        var longMalformedUtf8 = new byte[400];
        Array.Fill(longMalformedUtf8, (byte)'x');
        longMalformedUtf8[0] = 0xFF;
        longMalformedUtf8[127] = 0xE2;
        longMalformedUtf8[128] = 0x80;
        longMalformedUtf8[256] = 0xFE;
        longMalformedUtf8[399] = 0xC2;
        var expectedUtf16 = Encoding.UTF8.GetString(longMalformedUtf8);

        using var native16 = NativeUtf16CString.FromUtf8Span(longMalformedUtf8);
        Assert.Equal(expectedUtf16.Length, native16.Length);
        Assert.Equal(expectedUtf16, native16.ToString());

        // Regression test: > 256 B UTF-8 with single-byte invalid sequences where charCount == value.Length (1 byte -> 1 U+FFFD char)
        var equalCountMalformedUtf8 = new byte[300];
        Array.Fill(equalCountMalformedUtf8, (byte)'a');
        equalCountMalformedUtf8[0] = 0xFF;
        equalCountMalformedUtf8[150] = 0xFE;
        equalCountMalformedUtf8[299] = 0xC2;
        var expectedEqualCountUtf16 = Encoding.UTF8.GetString(equalCountMalformedUtf8);
        Assert.Equal(equalCountMalformedUtf8.Length, expectedEqualCountUtf16.Length);

        using var native16EqualCount = NativeUtf16CString.FromUtf8Span(equalCountMalformedUtf8);
        Assert.Equal(expectedEqualCountUtf16.Length, native16EqualCount.Length);
        Assert.Equal(expectedEqualCountUtf16, native16EqualCount.ToString());

        // SpanBufferHelper bounds check when source member is larger than destination union
        Assert.Throws<ArgumentException>(() => _ = SharpFFI.Primitives.Helpers.SpanBufferHelper.CreateUnionFromMember<uint, ulong>(123UL));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.SpanBufferHelper.InitUnionFromMember<uint, ulong>(123UL, out _));

        // 2. Empty buffer (Length == 0) in InlineCStringHelper never underflows (buffer.Length - 1) to uint.MaxValue
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf8(ReadOnlySpan<byte>.Empty, Span<byte>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf8("a"u8, Span<byte>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, Span<byte>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryOverwriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, Span<byte>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf16(ReadOnlySpan<char>.Empty, Span<char>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf16("a", Span<char>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryWriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, Span<char>.Empty));
        Assert.False(SharpFFI.Primitives.Helpers.InlineCStringHelper.TryOverwriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, Span<char>.Empty));

        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf8(ReadOnlySpan<byte>.Empty, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf8FromUtf16(ReadOnlySpan<char>.Empty, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf8Truncated("abc"u8, Span<byte>.Empty));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf16(ReadOnlySpan<char>.Empty, Span<char>.Empty));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf16FromUtf8(ReadOnlySpan<byte>.Empty, Span<char>.Empty));
        Assert.Throws<ArgumentException>(() => SharpFFI.Primitives.Helpers.InlineCStringHelper.WriteUtf16Truncated("abc", Span<char>.Empty));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int lenUtf8, int lenUtf16) RunLargeScopedBrokenTranscode(string largeBrokenUtf16, ReadOnlySpan<byte> largeMalformedUtf8)
    {
        using var scopedUtf8 = Utf8ScopedCString.FromString(largeBrokenUtf16);
        using var scopedUtf16 = Utf16ScopedCString.FromUtf8Span(largeMalformedUtf8);
        return (scopedUtf8.Length, scopedUtf16.Length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int lenStack, int lenHeap, int lenUtf16) RunScopedBrokenTranscode(string slicedSurrogate, ReadOnlySpan<byte> malformedUtf8)
    {
        using var scopedStack = Utf8ScopedCString.FromString(slicedSurrogate, stackalloc byte[16]); // forces AllocateFromUtf16Remainder on broken tail
        using var scopedHeap = Utf8ScopedCString.FromString(slicedSurrogate); // forces AllocateFromUtf16
        using var scopedUtf16Heap = Utf16ScopedCString.FromUtf8Span(malformedUtf8); // forces AllocateFromUtf8 on malformed UTF-8
        return (scopedStack.Length, scopedHeap.Length, scopedUtf16Heap.Length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunNativeBrokenTranscode(string slicedSurrogate)
    {
        using var native = NativeUtf8CString.FromString(slicedSurrogate);
        return native.Length;
    }
}
