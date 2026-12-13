using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Generators.Tests;

[InlineUtf16CString(16)]
public readonly partial struct Win32FaceName;

[InlineUtf16CString(5)]
public readonly partial struct TinyUtf16Tag;

[InlineUtf16CString(32)]
public partial struct MutableWideLabel;

[InlineUtf16CString(1)]
public partial struct SingleCharUtf16Tag;

[InlineUtf16CString(300)]
public partial struct LargeUtf16Path;

internal static partial class NativeUtf16CStringInterop
{
    internal partial struct LogFont
    {
        [InlineUtf16CString(32)]
        public readonly partial struct FaceName32;
    }

    // Compile-time verification that [InlineUtf16CString] structs are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial Win32FaceName MockGetFontName(MutableWideLabel label, LogFont.FaceName32 face);
}

public class InlineUtf16CStringGeneratedTests
{
    [Fact]
    public unsafe void ReadOnlyInlineUtf16CString_SupportsFactoriesSlicesComparisonAndParsing()
    {
        Assert.Equal(16, Win32FaceName.Capacity);
        Assert.Equal(15, Win32FaceName.MaxCharLength);
        Assert.Equal(16 * sizeof(char), Unsafe.SizeOf<Win32FaceName>());

        // No public constructors and no unsafe implicit Span/View operators
        Assert.Empty(typeof(Win32FaceName).GetConstructors(BindingFlags.Public | BindingFlags.Instance));
        Assert.DoesNotContain(
            typeof(Win32FaceName).GetMethods(BindingFlags.Public | BindingFlags.Static),
            static m => m.Name == "op_Implicit");

        Assert.True(Win32FaceName.Empty.IsEmpty);
        Assert.Equal(0, Win32FaceName.Empty.Length);
        fixed (char* emptyPtr = Win32FaceName.Empty)
        {
            Assert.NotEqual(0, (nint)emptyPtr);
            Assert.Equal('\0', *emptyPtr);
        }

        var font = Win32FaceName.FromString("Consolas");
        Assert.Equal(8, font.Length);
        Assert.False(font.IsEmpty);
        Assert.True(font.IsAscii);
        Assert.True(font.IsValidUtf16);
        Assert.Equal('C', font[0]);
        Assert.Equal("Consolas", font.ToString());
        Assert.Equal("Consolas", font.ToUtf8String().ToString());
        Assert.Equal(8, font.AsReadOnlySpan().Length);
        Assert.Equal(5, font.AsReadOnlySpan(3, 5).Length);
        Assert.Equal(8, font.AsReadOnlyView().Length);
        Assert.Equal("solas", font.AsReadOnlyView(3, 5).ToString());
        Assert.Equal("las", font.AsReadOnlyView(5).ToString());
        Assert.Equal("Consolas".ToCharArray(), font.ToArray());

        var charArrayCopy = new char[8];
        font.CopyTo(charArrayCopy);
        Assert.Equal("Consolas".ToCharArray(), charArrayCopy);
        Assert.True(font.TryCopyTo(charArrayCopy));

        fixed (char* ptr = font)
        {
            Assert.Equal('C', ptr[0]);
            Assert.Equal('s', ptr[7]);
            Assert.Equal('\0', ptr[8]);
        }

        // CopyTo / TryCopyTo(Utf16StringView)
        Span<char> viewBuf = stackalloc char[8];
        var dstView = Utf16StringView.FromUtf16Span(viewBuf);
        Assert.False(font.TryCopyTo(dstView.Slice(0, 3)));
        font.CopyTo(dstView);
        Assert.Equal("Consolas", dstView.ToString());

        // FromUtf8Span & embedded null handling + StringComparison overloads
        var sameFromUtf8 = Win32FaceName.FromUtf8Span("Consolas\0ignored"u8);
        Assert.Equal(8, sameFromUtf8.Length);
        Assert.True(font == sameFromUtf8);
        Assert.True(font == "Consolas");
        Assert.True("Consolas" == font);
        Assert.True(font != (string?)null);
        Assert.True(font == "Consolas".AsSpan());
        Assert.True("Consolas".AsSpan() == font);
        Assert.True(font != "Other".AsSpan());
        Assert.True(font.Equals(sameFromUtf8.AsReadOnlyView()));
        Assert.True(font.Equals("CONSOLAS", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, font.CompareTo(sameFromUtf8.AsReadOnlyView()));
        Assert.Equal(0, font.CompareTo("CONSOLAS", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(sameFromUtf8.GetHashCode(), font.GetHashCode());

        var cyrillic = Win32FaceName.FromString("Привет");
        Assert.Equal(6, cyrillic.Length);
        Assert.False(cyrillic.IsAscii);
        Assert.True(cyrillic.IsValidUtf16);

        var alpha = Win32FaceName.FromString("Arial");
        var beta = Win32FaceName.FromString("Segoe UI");
        Assert.True(alpha < font);
        Assert.True(beta > font);

        var sorted = new[] { beta, font, Win32FaceName.Empty, alpha };
        Array.Sort(sorted);
        Assert.Equal(["", "Arial", "Consolas", "Segoe UI"], sorted.Select(static x => x.ToString()));

        // Value & cross-encoding CString factories
        using var nativeUtf16 = NativeUtf16CString.FromString("Tahoma");
        Assert.Equal("Tahoma", Win32FaceName.FromPointer(nativeUtf16.Pointer).ToString());
        Assert.Equal("Taho", Win32FaceName.FromPointerLength(nativeUtf16.Pointer, 4).ToString());
        Assert.Equal("Tahoma", Win32FaceName.FromUtf16CString(nativeUtf16.AsCString()).ToString());

        using var nativeUtf8 = NativeUtf8CString.FromString("Verdana");
        Assert.Equal("Verdana", Win32FaceName.FromUtf8CString(nativeUtf8.AsCString()).ToString());

        // ISpanParsable & IUtf8SpanParsable
        Assert.Equal("Calibri", ParseGeneric<Win32FaceName>("Calibri").ToString());
        Assert.True(TryParseUtf8Generic<Win32FaceName>("Courier"u8, out var parsedUtf8));
        Assert.Equal("Courier", parsedUtf8.ToString());
        Assert.False(TryParseUtf8Generic<TinyUtf16Tag>("TooLongFont"u8, out _));

        // ISpanFormattable (UTF-16) and IUtf8SpanFormattable (UTF-8)
        var nested = NativeUtf16CStringInterop.LogFont.FaceName32.FromString("Cascadia");
        Span<char> charOut = stackalloc char[64];
        Assert.True(MemoryExtensions.TryWrite(charOut, CultureInfo.InvariantCulture, $"{nested}:{font}", out var charsWritten));
        Assert.Equal("Cascadia:Consolas", charOut[..charsWritten].ToString());

        Span<byte> utf8Out = stackalloc byte[64];
        Assert.True(Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{nested}:{cyrillic}", out var bytesWritten));
        Assert.Equal("Cascadia:Привет", Encoding.UTF8.GetString(utf8Out[..bytesWritten]));
    }

    [Fact]
    public unsafe void OverflowTryFromAndSurrogateTruncation_BehaveConsistentlyWithPrimitives()
    {
        // TinyUtf16Tag has Capacity = 5 -> MaxCharLength = 4
        Assert.True(TinyUtf16Tag.FromString(null).IsEmpty);
        Assert.True(TinyUtf16Tag.FromStringTruncated(null).IsEmpty);
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringGeneric<TinyUtf16Tag>(null!));
        Assert.False(TryParseStringGeneric<TinyUtf16Tag>(null, out _));
        Assert.Throws<ArgumentException>(() => _ = TinyUtf16Tag.FromString("12345")); // 5 chars > MaxCharLength (4)
        Assert.Throws<ArgumentException>(() => _ = TinyUtf16Tag.FromUtf8Span("12345"u8));

        Assert.True(TinyUtf16Tag.TryFromString(null, out var nullRes));
        Assert.True(nullRes.IsEmpty);
        Assert.False(TinyUtf16Tag.TryFromUtf8Span("12345"u8, out _));
        Assert.True(TinyUtf16Tag.TryFromUtf8Span("1234"u8, out var okUtf8));
        Assert.Equal("1234", okUtf8.ToString());

        // Invalid UTF-8 bytes are replaced with U+FFFD, matching NativeUtf16CString.FromUtf8Span
        var replaced = TinyUtf16Tag.FromUtf8Span([0x41, 0xFF]);
        Assert.True(replaced.IsValidUtf16);
        Assert.Equal("A\uFFFD", replaced.ToString());

        // Surrogate-pair truncation: "A" (1 char) + "🚀" (2 chars) + "🎯" (2 chars) = 5 chars into MaxCharLength = 4 -> keeps "A🚀" (3 chars)
        var truncFromString = TinyUtf16Tag.FromStringTruncated("A🚀🎯");
        Assert.Equal(3, truncFromString.Length);
        Assert.True(truncFromString.IsValidUtf16);
        Assert.Equal("A🚀", truncFromString.ToString());

        var truncFromChars = TinyUtf16Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        Assert.Equal(3, truncFromChars.Length);
        Assert.True(truncFromChars.IsValidUtf16);
        Assert.Equal("A🚀", truncFromChars.ToString());

        var truncFromUtf8 = TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        Assert.Equal(3, truncFromUtf8.Length);
        Assert.True(truncFromUtf8.IsValidUtf16);
        Assert.Equal("A🚀", truncFromUtf8.ToString());

        using var nativeLongUtf8 = NativeUtf8CString.FromString("A🚀🎯");
        Assert.Equal("A🚀", TinyUtf16Tag.FromUtf8CStringTruncated(nativeLongUtf8.AsCString()).ToString());

        var runes = new List<Rune>();
        foreach (var r in truncFromUtf8.EnumerateRunes())
            runes.Add(r);
        Assert.Equal(2, runes.Count);

        // Unpaired surrogate passed via raw char span is preserved as raw code units and flagged by IsValidUtf16 = false
        var rawBroken = TinyUtf16Tag.FromUtf16Span(['A', '\uD83D']);
        Assert.Equal(2, rawBroken.Length);
        Assert.False(rawBroken.IsValidUtf16);
    }

    [Fact]
    public void MutableInlineUtf16CString_SupportsMutatingIndexerSetTrySetAndInterpolatedTryWrite()
    {
        var label = MutableWideLabel.FromString("FirstLine\r\nSecondLine");
        Assert.Equal(21, label.Length);

        // O(1) buffer-backed indexer over [0..MaxCharLength) allows direct write into empty string while protecting final '\0'
        var direct = MutableWideLabel.Empty;
        direct[0] = 'O';
        direct[1] = 'K';
        Assert.Equal("OK", direct.ToString());
        Assert.Equal('\0', direct[MutableWideLabel.MaxCharLength - 1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = direct[MutableWideLabel.MaxCharLength]);

        var single = SingleCharUtf16Tag.FromString(null);
        Assert.Equal(0, SingleCharUtf16Tag.MaxCharLength);
        Assert.True(single.IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => _ = single[0]);

        var largeText = new string('W', 280);
        var large = LargeUtf16Path.FromString(largeText);
        Assert.Equal(280, large.Length);
        Assert.Equal(largeText, large.ToString());

        direct.SetString(null);
        Assert.True(direct.IsEmpty);
        direct.SetString("SliceWide");
        Assert.Equal("ice", direct.AsView(2, 3).ToString());
        Assert.Equal("Wide", direct.AsSpan(5).ToString());
        Assert.True(direct.TrySetString(null));
        Assert.True(direct.IsEmpty);
        direct.SetString("BeforeTruncNull");
        direct.SetStringTruncated(null);
        Assert.True(direct.IsEmpty);

        // Mutable indexer
        label[0] = 'f';
        Assert.StartsWith("firstLine", label.ToString());

        var lineCount = 0;
        foreach (var _ in label.EnumerateLines())
            lineCount++;
        Assert.Equal(2, lineCount);

        var charCount = 0;
        foreach (var _ in label.EnumerateChars())
            charCount++;
        Assert.Equal(21, charCount);

        // In-place edit through Utf16StringView
        Utf16StringView view = label.AsView();
        "Title".AsSpan().CopyTo(view.Span);
        Assert.StartsWith("TitleLine", label.ToString());

        Span<char> copyDst = stackalloc char[32];
        Assert.False(label.TryCopyTo(copyDst[..4]));
        label.CopyTo(copyDst);
        Assert.Equal("TitleLine", copyDst[..9].ToString());

        // Strong guarantee on Set* / TrySet*
        label.SetString("Header");
        Assert.False(label.TrySetString(new string('X', 40)));
        Assert.Equal("Header", label.ToString());
        Assert.Throws<ArgumentException>(() => label.SetUtf16Span(new string('Y', 40)));
        Assert.Equal("Header", label.ToString());

        label.SetStringTruncated(new string('W', 40));
        Assert.Equal(MutableWideLabel.MaxCharLength, label.Length);

        // Interpolated TryWrite directly into inline UTF-16 buffer
        label.SetString("A");
        Assert.True(label.TryWrite(CultureInfo.InvariantCulture, $"Slot_{7}_{"Wide"}", out var written));
        Assert.Equal(11, written);
        Assert.Equal(11, label.Length);
        Assert.Equal("Slot_7_Wide", label.ToString());

        Assert.False(label.TryWrite($"{new string('Z', 50)}", out var failedWritten));
        Assert.Equal(0, failedWritten);
        Assert.True(label.IsEmpty);

        // Direct AsUtf16View() on concrete [InlineList<char>(32)] as well as primitive InlineList
        var charList = InlineList<char, InlineBuffer32<char>>.FromSpan("SharpFFI");
        Assert.Equal("SharpFFI", charList.AsReadOnlyUtf16View().ToString());
        charList.AsUtf16View().Span[0] = 's';
        Assert.Equal("sharpFFI", charList.AsReadOnlyUtf16View().ToString());

        var genBuilder = InlineBuilder32<char>.FromSpan("WideView");
        genBuilder.AsUtf16View()[0] = 'w';
        Assert.Equal("wideView", genBuilder.AsReadOnlyUtf16View().ToString());

        // Mutable equality & hashing ignore stale trailing chars past '\0' and underlying storage is blittable ushort
        var mutA = MutableWideLabel.FromString("LongerInitialWideLabel");
        mutA.SetString("Hero");
        var mutB = MutableWideLabel.FromString("Hero");
        Assert.True(mutA == mutB);
        Assert.True(mutA.Equals(in mutB));
        Assert.Equal(mutB.GetHashCode(), mutA.GetHashCode());
        var mutC = MutableWideLabel.FromString("Zero");
        Assert.True(mutA < mutC);

        var bufferField = typeof(Win32FaceName).GetNestedType("__InlineBuffer", BindingFlags.NonPublic)!
            .GetField("_item0", BindingFlags.Public | BindingFlags.Instance)!;
        Assert.Equal(typeof(ushort), bufferField.FieldType);

        // Mutable SetUtf8Span / TrySetUtf8Span across scratch branch (utf8.Length > MaxCharLength) preserves existing content on overflow
        label.SetString("Preserved");
        var utf8Fits40Bytes20Chars = Encoding.UTF8.GetBytes(new string('Я', 20)); // 40 B > 31, 20 chars <= 31
        var utf8Overflows64Bytes32Chars = Encoding.UTF8.GetBytes(new string('Я', 32)); // 64 B <= 93, 32 chars > 31
        Assert.False(label.TrySetUtf8Span(utf8Overflows64Bytes32Chars));
        Assert.Equal("Preserved", label.ToString());
        Assert.Throws<ArgumentException>(() => label.SetUtf8Span(utf8Overflows64Bytes32Chars));
        Assert.Equal("Preserved", label.ToString());

        Assert.True(label.TrySetUtf8Span(utf8Fits40Bytes20Chars));
        Assert.Equal(20, label.Length);
    }

    [Fact]
    public unsafe void InPlaceOutFactories_AndBoundedNullWindow_ZeroDirtyTailAndThrowOnOverflow()
    {
        Span<byte> dirty = stackalloc byte[Unsafe.SizeOf<LargeUtf16Path>()];
        dirty.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, LargeUtf16Path>(ref MemoryMarshal.GetReference(dirty));

        LargeUtf16Path.FromString("Consolas\0ignored", out inPlace);
        Assert.Equal(8, inPlace.Length);
        Assert.Equal("Consolas", inPlace.ToString());
        Assert.All(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in inPlace, 1))[16..].ToArray(), static b => Assert.Equal((byte)0, b));

        LargeUtf16Path.FromString(null, out inPlace);
        Assert.True(inPlace.IsEmpty);

        Win32FaceName.FromUtf16Span("Arial\0tail".AsSpan(), out var roFace);
        Assert.Equal("Arial", roFace.ToString());

        Win32FaceName.FromUtf8Span("Tahoma\0tail"u8, out roFace);
        Assert.Equal("Tahoma", roFace.ToString());

        using var nativeUtf16 = NativeUtf16CString.FromString("SegoeUI");
        Win32FaceName.FromPointer(nativeUtf16.Pointer, out roFace);
        Assert.Equal("SegoeUI", roFace.ToString());
        Win32FaceName.FromPointerLength(nativeUtf16.Pointer, 5, out roFace);
        Assert.Equal("Segoe", roFace.ToString());
        Win32FaceName.FromUtf16CString(nativeUtf16.AsCString(), out roFace);
        Assert.Equal("SegoeUI", roFace.ToString());

        using var nativeUtf8 = NativeUtf8CString.FromString("VerdanaFont");
        Win32FaceName.FromUtf8CString(nativeUtf8.AsCString(), out roFace);
        Assert.Equal("VerdanaFont", roFace.ToString());

        TinyUtf16Tag.FromStringTruncated("A🚀🎯", out var truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf16Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan(), out truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8, out truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf16Tag.FromUtf16CStringTruncated(nativeUtf16.AsCString(), out truncTag);
        Assert.Equal("Sego", truncTag.ToString());
        TinyUtf16Tag.FromUtf8CStringTruncated(nativeUtf8.AsCString(), out truncTag);
        Assert.Equal("Verd", truncTag.ToString());
        TinyUtf16Tag.FromPointerLengthTruncated(nativeUtf16.Pointer, 7, out truncTag);
        Assert.Equal("Sego", truncTag.ToString());

        // Bounded O(Capacity) embedded-null scan on 3-byte UTF-8 CJK characters (MaxCharLength = 4 -> 12 UTF-8 bytes)
        var longCjkUtf8 = Encoding.UTF8.GetBytes(new string('\u4E00', 1024));
        Assert.False(TinyUtf16Tag.TryFromUtf8Span(longCjkUtf8, out _));
        Assert.Throws<ArgumentException>(() => TinyUtf16Tag.FromUtf8Span(longCjkUtf8, out _));

        longCjkUtf8[12] = 0; // Exactly 4 CJK chars (12 UTF-8 bytes) before '\0' -> fits MaxCharLength (4)!
        Assert.True(TinyUtf16Tag.TryFromUtf8Span(longCjkUtf8, out var cjkFit));
        Assert.Equal(4, cjkFit.Length);
        TinyUtf16Tag.FromUtf8Span(longCjkUtf8, out var cjkOut);
        Assert.Equal(cjkFit, cjkOut);

        var longChars = new char[4096];
        Array.Fill(longChars, 'W');
        Assert.False(TinyUtf16Tag.TryFromUtf16Span(longChars, out _));
        Assert.Throws<ArgumentException>(() => TinyUtf16Tag.FromUtf16Span(longChars, out _));

        longChars[TinyUtf16Tag.MaxCharLength] = '\0';
        Assert.True(TinyUtf16Tag.TryFromUtf16Span(longChars, out var charFit));
        Assert.Equal(TinyUtf16Tag.MaxCharLength, charFit.Length);
    }

    private static T ParseStringGeneric<T>(string text) where T : IParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseStringGeneric<T>(string? text, out T? result) where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static T ParseGeneric<T>(ReadOnlySpan<char> text) where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseUtf8Generic<T>(ReadOnlySpan<byte> utf8, out T? result) where T : IUtf8SpanParsable<T> =>
        T.TryParse(utf8, CultureInfo.InvariantCulture, out result);

    [Fact]
    public void GeneratedCode_CompilesCleanlyWithAllowUnsafeFalse()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;
            using SharpFFI.Primitives;
            using SharpFFI.Primitives.Utf16;
            using SharpFFI.Primitives.Utf8;

            namespace SafeConsumer;

            [InlineUtf16CString(16)]
            public readonly partial struct SafeReadOnlyWideTag;

            [InlineUtf16CString(24)]
            public partial struct SafeMutableWideTag;

            public static class Usage
            {
                public static string Exercise()
                {
                    var ro = SafeReadOnlyWideTag.FromString("WideSafe");
                    SafeReadOnlyWideTag.FromString("WideOut", out var roOut);
                    _ = roOut;
                    _ = SafeReadOnlyWideTag.FromPointer(ReadOnlyPtr<char>.Null);
                    _ = SafeReadOnlyWideTag.FromUtf16CString(ReadOnlyUtf16CString.Null);
                    _ = SafeReadOnlyWideTag.FromUtf8CString(ReadOnlyUtf8CString.Null);
                    var slice = ro.AsReadOnlyView(1, 4);

                    var mut = SafeMutableWideTag.FromString("Init");
                    mut.SetString("Updated");
                    _ = mut.TryWrite($"Val:{slice}", out _);
                    return mut.ToString();
                }
            }
            """;

        var compilation = GeneratorTestHelper.CreateCompilation(source, allowUnsafe: false);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InlineUtf16CStringGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var generatorDiagnostics, TestContext.Current.CancellationToken);

        Assert.Empty(generatorDiagnostics);
        Assert.Empty(updatedCompilation.GetDiagnostics(TestContext.Current.CancellationToken));
    }
}
