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
        Unsafe.SizeOf<Bool8>().ShouldBe(1);
        Unsafe.SizeOf<Bool32>().ShouldBe(4);

        Bool8.False.Value.ShouldBe((byte)0);
        Bool8.False.RawValue.ShouldBe((byte)0);
        Bool8.True.Value.ShouldBe((byte)1);
        Bool8.True.RawValue.ShouldBe((byte)1);

        byte dirty8 = 42;
        var rawBool8 = Unsafe.As<byte, Bool8>(ref dirty8);
        rawBool8.RawValue.ShouldBe((byte)42);
        rawBool8.Value.ShouldBe((byte)1);
        ((bool)rawBool8).ShouldBeTrue();
        (rawBool8 == Bool8.True).ShouldBeTrue();
        rawBool8.GetHashCode().ShouldBe(1);
        new Bool32(rawBool8).RawValue.ShouldBe(1u);

        Bool32.False.Value.ShouldBe(0u);
        Bool32.False.RawValue.ShouldBe(0u);
        Bool32.True.Value.ShouldBe(1u);
        Bool32.True.RawValue.ShouldBe(1u);

        uint dirty32 = 0xDEADBEEFu;
        var rawBool32 = Unsafe.As<uint, Bool32>(ref dirty32);
        rawBool32.RawValue.ShouldBe(0xDEADBEEFu);
        rawBool32.Value.ShouldBe(1u);
        ((bool)rawBool32).ShouldBeTrue();
        (rawBool32 == Bool32.True).ShouldBeTrue();
        rawBool32.GetHashCode().ShouldBe(1);
        new Bool8(rawBool32).RawValue.ShouldBe((byte)1);

        new Bool8((sbyte)-5).ShouldBe(Bool8.True);
        new Bool8((sbyte)0).ShouldBe(Bool8.False);
        new Bool32(-1).ShouldBe(Bool32.True);
        new Bool32(0).ShouldBe(Bool32.False);

        if (OperatingSystem.IsWindows())
        {
            Span<Bool8> span8 = stackalloc Bool8[4];
            UcrtMemSetBool8(span8, 1, 4);
            span8[0].ShouldBe(Bool8.True);
            span8[3].RawValue.ShouldBe((byte)1);

            Span<Bool32> span32 = stackalloc Bool32[2];
            UcrtMemSetBool32(span32, 0x2A, 2 * sizeof(uint));
            span32[0].Value.ShouldBe(1u);
            span32[0].RawValue.ShouldBe(0x2A2A2A2Au);
            span32[1].ShouldBe(Bool32.True);
        }
    }

    [Fact]
    public static void Bool8AndBool32_ParseAndTryParse_CharAndUtf8_WorkCorrectly()
    {
        // String & ReadOnlySpan<char>
        Bool8.Parse("True").ShouldBe(new Bool8(true));
        Bool8.Parse("  false  ".AsSpan()).ShouldBe(new Bool8(false));
        Bool32.Parse("TRUE").ShouldBe(new Bool32(true));
        Bool32.Parse("\tFalse\r\n".AsSpan()).ShouldBe(new Bool32(false));

        GenericParseString<Bool8>("true").ShouldBe(new Bool8(true));
        GenericParseChars<Bool32>("false").ShouldBe(new Bool32(false));

        // UTF-8 spans including whitespace, Unicode whitespace, and embedded/trailing null padding
        Bool8.Parse("true"u8).ShouldBe(new Bool8(true));
        Bool8.Parse("FALSE"u8).ShouldBe(new Bool8(false));
        Bool8.Parse("True\0"u8).ShouldBe(new Bool8(true));
        Bool8.Parse(" True"u8).ShouldBe(new Bool8(true));
        Bool8.Parse("\0  TrUe \t\n\0"u8).ShouldBe(new Bool8(true));
        Bool8.Parse("\u00A0\u2003tRuE\u3000\0"u8).ShouldBe(new Bool8(true));
        Bool32.Parse("\0\0fAlSe\0"u8).ShouldBe(new Bool32(false));
        Bool32.Parse("\u00A0FaLsE\u2003"u8).ShouldBe(new Bool32(false));
        GenericParseUtf8<Bool8>("True"u8).ShouldBe(new Bool8(true));
        GenericParseUtf8<Bool32>("False"u8).ShouldBe(new Bool32(false));

        // Invalid inputs (including 4-byte and 5-byte near-misses and untyped null via OverloadResolutionPriority)
        Bool8.TryParse(null, out _).ShouldBeFalse();
        Bool32.TryParse(null, out _).ShouldBeFalse();
        GenericTryParseString<Bool8>(null, out _).ShouldBeFalse();
        Bool8.TryParse("1", out _).ShouldBeFalse();
        Bool8.TryParse("yes".AsSpan(), out _).ShouldBeFalse();
        Bool8.TryParse(""u8, out _).ShouldBeFalse();
        Bool8.TryParse("1"u8, out _).ShouldBeFalse();
        Bool8.TryParse("tru"u8, out _).ShouldBeFalse();
        Bool8.TryParse("truX"u8, out _).ShouldBeFalse();
        Bool8.TryParse("falsX"u8, out _).ShouldBeFalse();
        Bool8.TryParse("   \0\u00A0 "u8, out _).ShouldBeFalse();
        Bool8.TryParse([0xFF, (byte)'T', (byte)'r', (byte)'u', (byte)'e'], out _).ShouldBeFalse();
        Bool32.TryParse("invalid"u8, out _).ShouldBeFalse();

        Should.Throw<ArgumentNullException>(() => Bool8.Parse(null!));
        Should.Throw<ArgumentNullException>(() => Bool32.Parse(null!));
        Should.Throw<FormatException>(() => Bool8.Parse("not_a_bool"));
        Should.Throw<FormatException>(() => Bool8.Parse("0"u8));
        Should.Throw<FormatException>(() => Bool32.Parse("1"u8));
    }

    [Fact]
    public static void Bool8AndBool32_FormattingAndGenericOperators_WorkCorrectly()
    {
        var b8True = new Bool8(true);
        var b8False = new Bool8(false);
        var b32True = new Bool32(true);
        var b32False = new Bool32(false);

        GenericOperatorEquals(b8True, new Bool8(42)).ShouldBeTrue();
        GenericOperatorLessThan(b8False, b8True).ShouldBeTrue();
        GenericOperatorEquals(b32True, new Bool32(99u)).ShouldBeTrue();
        GenericOperatorLessThan(b32False, b32True).ShouldBeTrue();

        // Span<char> TryFormat
        Span<char> charBuf = stackalloc char[8];
        b8True.TryFormat(charBuf, out var cw).ShouldBeTrue();
        charBuf[..cw].SequenceEqual("True").ShouldBeTrue();
        b8False.TryFormat(charBuf[..4], out cw).ShouldBeFalse();
        cw.ShouldBe(0);

        b32False.TryFormat(charBuf, out cw).ShouldBeTrue();
        charBuf[..cw].SequenceEqual("False").ShouldBeTrue();
        b32True.TryFormat(charBuf[..3], out cw).ShouldBeFalse();
        cw.ShouldBe(0);

        // Span<byte> TryFormat
        Span<byte> utf8Buf = stackalloc byte[8];
        b8False.TryFormat(utf8Buf, out var bw).ShouldBeTrue();
        utf8Buf[..bw].SequenceEqual("False"u8).ShouldBeTrue();
        b8True.TryFormat(utf8Buf[..3], out bw).ShouldBeFalse();
        bw.ShouldBe(0);

        b32True.TryFormat(utf8Buf, out bw).ShouldBeTrue();
        utf8Buf[..bw].SequenceEqual("True"u8).ShouldBeTrue();
        b32False.TryFormat(utf8Buf[..4], out bw).ShouldBeFalse();
        bw.ShouldBe(0);

        // Interpolation (UTF-16 and UTF-8)
        $"{b8True}-{b8False}-{b32True}-{b32False}".ShouldBe("True-False-True-False");

        Span<byte> interpUtf8 = stackalloc byte[32];
        System.Text.Unicode.Utf8.TryWrite(interpUtf8, $"{b8True}/{b32False}", out var written).ShouldBeTrue();
        interpUtf8[..written].SequenceEqual("True/False"u8).ShouldBeTrue();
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

        GenericEquals(view8A, Utf8StringView.FromUtf8Span("AB"u8.ToArray())).ShouldBeTrue();
        GenericEquals(roView8A, ReadOnlyUtf8StringView.FromUtf8Span("AB"u8)).ShouldBeTrue();
        GenericEquals(scoped8A, Utf8ScopedCString.FromString("AB", stackalloc byte[16])).ShouldBeTrue();

        GenericCompare(view8A, view8B).ShouldBeNegative();
        GenericCompare(roView8B, roView8A).ShouldBePositive();
        GenericCompare(scoped8A, scoped8B).ShouldBeNegative();

        Span<char> utf16A = stackalloc char[] { 'A', 'B' };
        Span<char> utf16B = stackalloc char[] { 'A', 'C' };
        var view16A = Utf16StringView.FromUtf16Span(utf16A);
        var view16B = Utf16StringView.FromUtf16Span(utf16B);
        ReadOnlyUtf16StringView roView16A = view16A;
        ReadOnlyUtf16StringView roView16B = view16B;

        using var scoped16A = Utf16ScopedCString.FromString("AB", stackalloc char[16]);
        using var scoped16B = Utf16ScopedCString.FromString("AC", stackalloc char[16]);

        GenericEquals(view16A, Utf16StringView.FromUtf16Span(['A', 'B'])).ShouldBeTrue();
        GenericEquals(roView16A, ReadOnlyUtf16StringView.FromUtf16Span("AB")).ShouldBeTrue();
        GenericEquals(scoped16A, Utf16ScopedCString.FromString("AB", stackalloc char[16])).ShouldBeTrue();

        GenericCompare(view16A, view16B).ShouldBeNegative();
        GenericCompare(roView16B, roView16A).ShouldBePositive();
        GenericCompare(scoped16A, scoped16B).ShouldBeNegative();

        Span<char> charOut = stackalloc char[16];
        Span<byte> byteOut = stackalloc byte[16];

        GenericTryFormatChars(view8A, charOut, out var cw).ShouldBeTrue();
        charOut[..cw].SequenceEqual("AB").ShouldBeTrue();
        GenericTryFormatUtf8(view16A, byteOut, out var bw).ShouldBeTrue();
        byteOut[..bw].SequenceEqual("AB"u8).ShouldBeTrue();

        GenericTryFormatChars(scoped8A, charOut, out cw).ShouldBeTrue();
        charOut[..cw].SequenceEqual("AB").ShouldBeTrue();
        GenericTryFormatUtf8(scoped16A, byteOut, out bw).ShouldBeTrue();
        byteOut[..bw].SequenceEqual("AB"u8).ShouldBeTrue();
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
            $"[{cstr8}]".ShouldBe($"[{sample}]");
            $"[{roCstr8}]".ShouldBe($"[{sample}]");
            $"[{native8}]".ShouldBe($"[{sample}]");
            $"[{scoped8}]".ShouldBe($"[{sample}]");
            $"[{Utf8CString.Null}][{ReadOnlyUtf8CString.Null}]".ShouldBe("[][]");

            $"[{view16}]".ShouldBe($"[{sample}]");
            $"[{roView16}]".ShouldBe($"[{sample}]");
            $"[{cstr16}]".ShouldBe($"[{sample}]");
            $"[{roCstr16}]".ShouldBe($"[{sample}]");
            $"[{native16}]".ShouldBe($"[{sample}]");
            $"[{scoped16.AsReadOnlyView()}]".ShouldBe($"[{sample}]");
            $"[{Utf16CString.Null}][{ReadOnlyUtf16CString.Null}][{ReadOnlyUtf16StringView.Empty}]".ShouldBe("[][][]");

            // UTF-8 Utf8.TryWriteInterpolatedStringHandler
            var expectedUtf8 = Encoding.UTF8.GetBytes($"[{sample}]");
            Span<byte> dest = stackalloc byte[128];

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{view8}]", out var w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{roView8}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{cstr8}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{roCstr8}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{native8}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{scoped8.AsReadOnlyView()}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{view16}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{roView16}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{cstr16}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{roCstr16}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{native16}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();

            System.Text.Unicode.Utf8.TryWrite(dest, $"[{scoped16.AsReadOnlyView()}]", out w).ShouldBeTrue();
            dest[..w].SequenceEqual(expectedUtf8).ShouldBeTrue();
        }
    }

    [Fact]
    public static void Utf8StringView_TryFormatLargeBuffer_DecodesIntoCharsAndBytesCleanly()
    {
        var largeString = new string('Я', 400); // 800 UTF-8 bytes
        var utf8Bytes = Encoding.UTF8.GetBytes(largeString);
        var view = Utf8StringView.FromUtf8Span(utf8Bytes);

        Span<char> charDest = new char[400];
        view.TryFormat(charDest, out var charsWritten).ShouldBeTrue();
        charsWritten.ShouldBe(400);
        charDest.SequenceEqual(largeString).ShouldBeTrue();

        var utf8Dest = new byte[820];
        System.Text.Unicode.Utf8.TryWrite(utf8Dest, $"Header:{view}:Footer", out var bytesWritten).ShouldBeTrue();
        Encoding.UTF8.GetString(utf8Dest.AsSpan(0, bytesWritten)).ShouldBe($"Header:{largeString}:Footer");
    }

    [Fact]
    public static void TryFormat_InsufficientBuffer_ReturnsFalseAndZeroWritten()
    {
        var view8 = ReadOnlyUtf8StringView.FromUtf8Span("Hello"u8);
        var view16 = ReadOnlyUtf16StringView.FromUtf16Span("Привет"); // 6 chars, 12 UTF-8 bytes

        Span<char> tinyChars = stackalloc char[2];
        Span<byte> tinyBytes = stackalloc byte[3];

        view8.TryFormat(tinyChars, out var cw).ShouldBeFalse();
        cw.ShouldBe(0);
        view8.TryFormat(tinyBytes, out var bw).ShouldBeFalse();
        bw.ShouldBe(0);

        view16.TryFormat(tinyChars, out cw).ShouldBeFalse();
        cw.ShouldBe(0);
        view16.TryFormat(tinyBytes, out bw).ShouldBeFalse();
        bw.ShouldBe(0);
    }

    [Fact]
    public static void ValidationProperties_IsAsciiAndIsValidUtf8_ReturnExpected()
    {
        ReadOnlyUtf8StringView.Empty.IsAscii.ShouldBeTrue();
        ReadOnlyUtf8StringView.Empty.IsValidUtf8.ShouldBeTrue();
        ReadOnlyUtf8StringView.FromUtf8Span("Hello_123!"u8).IsAscii.ShouldBeTrue();
        ReadOnlyUtf8StringView.FromUtf8Span("Hello_123!"u8).IsValidUtf8.ShouldBeTrue();
        ReadOnlyUtf8StringView.FromUtf8Span("Привет 🚀"u8).IsAscii.ShouldBeFalse();
        ReadOnlyUtf8StringView.FromUtf8Span("Привет 🚀"u8).IsValidUtf8.ShouldBeTrue();

        byte[] invalidUtf8 = [0xFF, 0x80];
        var mutableInvalid8 = Utf8StringView.FromUtf8Span(invalidUtf8);
        mutableInvalid8.IsAscii.ShouldBeFalse();
        mutableInvalid8.IsValidUtf8.ShouldBeFalse();

        ReadOnlyUtf16StringView.Empty.IsAscii.ShouldBeTrue();
        ReadOnlyUtf16StringView.FromUtf16Span("Hello_123!").IsAscii.ShouldBeTrue();
        ReadOnlyUtf16StringView.FromUtf16Span("Привет").IsAscii.ShouldBeFalse();
        Utf16StringView.FromUtf16Span("🚀".ToCharArray()).IsAscii.ShouldBeFalse();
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

            GenericOperatorLessThan(cNull, cEmpty).ShouldBeTrue();
            GenericOperatorLessThan(cEmpty, cAlpha).ShouldBeTrue();
            GenericOperatorLessThan(cAlpha, cBeta).ShouldBeTrue();
            GenericOperatorEquals(cAlpha, Utf8CString.FromPointer(pAlpha)).ShouldBeTrue();
            cAlpha.CompareTo((object?)null).ShouldBe(1);
            Should.Throw<ArgumentException>(() => cAlpha.CompareTo("invalid"));

            ReadOnlyUtf8CString roNull = cNull;
            ReadOnlyUtf8CString roAlpha = cAlpha;
            GenericOperatorLessThan(roNull, roAlpha).ShouldBeTrue();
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

            GenericOperatorLessThan(cNull, cEmpty).ShouldBeTrue();
            GenericOperatorLessThan(cEmpty, cAlpha).ShouldBeTrue();
            GenericOperatorLessThan(cAlpha, cBeta).ShouldBeTrue();
            cAlpha.CompareTo((object?)null).ShouldBe(1);
            Should.Throw<ArgumentException>(() => cAlpha.CompareTo("invalid"));

            ReadOnlyUtf16CString roNull = cNull;
            ReadOnlyUtf16CString roAlpha = cAlpha;
            GenericOperatorLessThan(roNull, roAlpha).ShouldBeTrue();
        }

        using var n8A = NativeUtf8CString.FromString("alpha");
        using var n8B = NativeUtf8CString.FromString("beta");
        NativeUtf8CString? n8Null = null;
        (n8Null < n8A).ShouldBeTrue();
        (n8A > n8Null).ShouldBeTrue();
        GenericOperatorLessThan(n8A, n8B).ShouldBeTrue();
        GenericOperatorEquals(n8A, NativeUtf8CString.FromString("alpha")).ShouldBeTrue();

        using var n16A = NativeUtf16CString.FromString("alpha");
        using var n16B = NativeUtf16CString.FromString("beta");
        NativeUtf16CString? n16Null = null;
        (n16Null < n16A).ShouldBeTrue();
        (n16A > n16Null).ShouldBeTrue();
        GenericOperatorLessThan(n16A, n16B).ShouldBeTrue();
    }

    [Fact]
    public static void Enumerators_RunesAndChars_WorkAcrossAllStringPrimitives()
    {
        const string sample = "AЯ€🚀𝄞Z";
        var expectedRunes = sample.EnumerateRunes().ToArray();
        var expectedChars = sample.ToCharArray();

        using var native8 = NativeUtf8CString.FromString(sample);
        using var scoped8 = Utf8ScopedCString.FromString(sample, stackalloc byte[64]);
        ReadOnlyUtf8CString roCstr8 = native8;

        var runesFromNative8 = new List<Rune>();
        foreach (var r in native8.EnumerateRunes()) runesFromNative8.Add(r);
        runesFromNative8.ShouldBe(expectedRunes);

        var charsFromScoped8 = new List<char>();
        foreach (var c in scoped8.EnumerateChars()) charsFromScoped8.Add(c);
        charsFromScoped8.ShouldBe(expectedChars);

        var charsFromCstr8 = new List<char>();
        foreach (var c in roCstr8.EnumerateChars()) charsFromCstr8.Add(c);
        charsFromCstr8.ShouldBe(expectedChars);

        // Null CString yields 0 items
        Utf8CString.Null.GetEnumerator().MoveNext().ShouldBeFalse();
        Utf8CString.Null.EnumerateChars().MoveNext().ShouldBeFalse();

        // Malformed UTF-8 in Utf8CharEnumerator yields U+FFFD
        var malformedCharEnum = ReadOnlyUtf8StringView.FromUtf8Span([0xFF, (byte)'X']).EnumerateChars();
        malformedCharEnum.MoveNext().ShouldBeTrue();
        malformedCharEnum.Current.ShouldBe('\uFFFD');
        malformedCharEnum.MoveNext().ShouldBeTrue();
        malformedCharEnum.Current.ShouldBe('X');
        malformedCharEnum.MoveNext().ShouldBeFalse();

        using var native16 = NativeUtf16CString.FromString(sample);
        using var scoped16 = Utf16ScopedCString.FromString(sample, stackalloc char[64]);
        ReadOnlyUtf16CString roCstr16 = native16;

        var runesFromNative16 = new List<Rune>();
        foreach (var r in native16.EnumerateRunes()) runesFromNative16.Add(r);
        runesFromNative16.ShouldBe(expectedRunes);

        var charsFromScoped16 = new List<char>();
        foreach (var c in scoped16.EnumerateChars()) charsFromScoped16.Add(c);
        charsFromScoped16.ShouldBe(expectedChars);

        var charsFromView16 = new List<char>();
        var mutableView16 = Utf16StringView.FromUtf16Span(sample.ToCharArray());
        foreach (var c in mutableView16.EnumerateChars()) charsFromView16.Add(c);
        charsFromView16.ShouldBe(expectedChars);

        var runesFromCstr16 = new List<Rune>();
        foreach (var r in roCstr16) runesFromCstr16.Add(r);
        runesFromCstr16.ShouldBe(expectedRunes);

        Utf16CString.Null.GetEnumerator().MoveNext().ShouldBeFalse();
        Utf16CString.Null.EnumerateChars().MoveNext().ShouldBeFalse();
    }

    [Fact]
    public static void TwinConsistency_CrossMutabilityPointerDisposedAndNullSemantics_WorkSymmetrically()
    {
        // 1. ScopedCString.Null vs empty FromString("") matches ReadOnly*CString semantics
        var scopedNull8 = Utf8ScopedCString.Null;
        scopedNull8.IsNull.ShouldBeTrue();
        ((nint)scopedNull8.Pointer).ShouldBe(0);
        using var scopedEmpty8 = Utf8ScopedCString.FromString("", stackalloc byte[4]);
        scopedEmpty8.IsNull.ShouldBeFalse();
        ((nint)scopedEmpty8.Pointer).ShouldNotBe(0);
        (scopedNull8 == scopedEmpty8).ShouldBeFalse();
        (scopedNull8 < scopedEmpty8).ShouldBeTrue();
        ((ReadOnlyUtf8CString)scopedNull8 == (ReadOnlyUtf8CString)scopedEmpty8).ShouldBeFalse();

        var scopedNull16 = Utf16ScopedCString.Null;
        scopedNull16.IsNull.ShouldBeTrue();
        ((nint)scopedNull16.Pointer).ShouldBe(0);
        using var scopedEmpty16 = Utf16ScopedCString.FromString("", stackalloc char[4]);
        scopedEmpty16.IsNull.ShouldBeFalse();
        (scopedNull16 == scopedEmpty16).ShouldBeFalse();
        (scopedNull16 < scopedEmpty16).ShouldBeTrue();

        // 2. Native*CString.Pointer and IsDisposed
        var native8 = NativeUtf8CString.FromString("test");
        native8.IsDisposed.ShouldBeFalse();
        ((nint)native8.Pointer).ShouldNotBe(0);
        native8.Dispose();
        native8.IsDisposed.ShouldBeTrue();
        ((nint)native8.Pointer).ShouldBe(0);

        var native16 = NativeUtf16CString.FromString("test");
        native16.IsDisposed.ShouldBeFalse();
        ((nint)native16.Pointer).ShouldNotBe(0);
        native16.Dispose();
        native16.IsDisposed.ShouldBeTrue();
        ((nint)native16.Pointer).ShouldBe(0);

        // 3. Two-way Equals & CompareTo between Mutable and ReadOnly views/CStrings + conversions & static helpers
        Span<byte> mutableBytes = stackalloc byte[] { (byte)'a', (byte)'b' };
        var mutView8 = Utf8StringView.FromUtf8Span(mutableBytes);
        ReadOnlyUtf8StringView roView8FromSpan = mutableBytes;
        mutView8.Equals(roView8FromSpan).ShouldBeTrue();
        roView8FromSpan.Equals(mutView8).ShouldBeTrue();
        mutView8.CompareTo(roView8FromSpan).ShouldBe(0);
        ReadOnlyUtf8StringView.GetLength("abc\0def"u8).ShouldBe(3);
        ReadOnlyUtf8StringView.GetHashCode("abc"u8).ShouldBe(Utf8StringView.GetHashCode("abc"u8));

        Span<char> mutableChars = stackalloc char[] { 'a', 'b' };
        var mutView16 = Utf16StringView.FromUtf16Span(mutableChars);
        ReadOnlyUtf16StringView roView16FromSpan = mutableChars;
        ReadOnlyUtf16StringView roView16FromString = "ab";
        mutView16.Equals(roView16FromSpan).ShouldBeTrue();
        mutView16.Equals(roView16FromString).ShouldBeTrue();
        mutView16.CompareTo(ReadOnlyUtf16StringView.FromString("ac")).ShouldBeNegative();
        ReadOnlyUtf16StringView.GetLength("abc\0def").ShouldBe(3);
        ReadOnlyUtf16StringView.GetHashCode("abc").ShouldBe(Utf16StringView.GetHashCode("abc"));

        var raw8 = "hello\0"u8.ToArray();
        var raw16 = "hello\0".ToCharArray();
        fixed (byte* p8 = raw8)
        fixed (char* p16 = raw16)
        {
            var mutCstr8 = Utf8CString.FromPointer(p8);
            var roCstr8 = ReadOnlyUtf8CString.FromPointer(p8);
            mutCstr8.Equals(roCstr8).ShouldBeTrue();
            mutCstr8.CompareTo(roCstr8).ShouldBe(0);

            var mutCstr16 = Utf16CString.FromPointer(p16);
            var roCstr16 = ReadOnlyUtf16CString.FromPointer(p16);
            mutCstr16.Equals(roCstr16).ShouldBeTrue();
            mutCstr16.CompareTo(roCstr16).ShouldBe(0);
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
            baseHash.ShouldBe(Utf8StringView.GetHashCode(bufB));

            for (var pos = 0; pos < len; pos++)
            {
                bufB[pos] ^= 0x01;
                Utf8StringView.GetHashCode(bufB).ShouldNotBe(baseHash);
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
        zeroHashes.Count.ShouldBe(19);
    }

    [Fact]
    public static void NativeAndScopedUtf16_FromUtf8SpanAndParsable_WorkCorrectly()
    {
        // Parsable interfaces on NativeUtf8CString & NativeUtf16CString
        using var parsed8FromStr = GenericParseString<NativeUtf8CString>("Hello 🚀");
        using var parsed8FromChars = GenericParseChars<NativeUtf8CString>("Hello 🚀");
        using var parsed8FromUtf8 = GenericParseUtf8<NativeUtf8CString>("Hello 🚀\0ignored"u8);
        parsed8FromStr.ToString().ShouldBe("Hello 🚀");
        parsed8FromChars.ToString().ShouldBe("Hello 🚀");
        parsed8FromUtf8.ToString().ShouldBe("Hello 🚀");
        GenericTryParseString<NativeUtf8CString>(null, out _).ShouldBeFalse();

        using var parsed16FromStr = GenericParseString<NativeUtf16CString>("Привет 🚀");
        using var parsed16FromChars = GenericParseChars<NativeUtf16CString>("Привет 🚀");
        using var parsed16FromUtf8 = GenericParseUtf8<NativeUtf16CString>("Привет 🚀\0ignored"u8);
        parsed16FromStr.ToString().ShouldBe("Привет 🚀");
        parsed16FromChars.ToString().ShouldBe("Привет 🚀");
        parsed16FromUtf8.ToString().ShouldBe("Привет 🚀");
        GenericTryParseString<NativeUtf16CString>(null, out _).ShouldBeFalse();

        using var empty16 = NativeUtf16CString.FromUtf8Span([] );
        empty16.IsEmpty.ShouldBeTrue();

        // Utf16ScopedCString.FromUtf8Span:
        // 1) Fast stackalloc path (utf8Bytes.Length < pinnedBuffer.Length)
        Span<char> largeStack = stackalloc char[32];
        using var scopedFast = Utf16ScopedCString.FromUtf8Span("Привет\0tail"u8, largeStack);
        scopedFast.ToString().ShouldBe("Привет");
        scopedFast.Length.ShouldBe(6);

        // 2) Exact-count stackalloc path (12 UTF-8 bytes >= 8 chars buffer, but 6 UTF-16 chars + 1 <= 8!)
        Span<char> tightStack = stackalloc char[8];
        using var scopedTight = Utf16ScopedCString.FromUtf8Span("Привет"u8, tightStack);
        scopedTight.ToString().ShouldBe("Привет");
        ReadOnlyUtf16CString tightPtr = scopedTight;
        fixed (char* pTight = tightStack)
        {
            ((nint)tightPtr.Pointer).ShouldBe((nint)pTight);
        }

        // 3) Heap fallback path (buffer too small)
        Span<char> tinyStack = stackalloc char[2];
        using var scopedHeap = Utf16ScopedCString.FromUtf8Span("Привет 🚀"u8, tinyStack);
        scopedHeap.ToString().ShouldBe("Привет 🚀");
    }
}
