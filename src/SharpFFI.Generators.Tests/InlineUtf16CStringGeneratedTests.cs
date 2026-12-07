using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using SharpFFI.Annotations;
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
        Win32FaceName.Capacity.ShouldBe(16);
        Win32FaceName.MaxCharLength.ShouldBe(15);
        Unsafe.SizeOf<Win32FaceName>().ShouldBe(16 * sizeof(char));

        // No public constructors and no unsafe implicit Span/View operators
        typeof(Win32FaceName).GetConstructors(BindingFlags.Public | BindingFlags.Instance).ShouldBeEmpty();
        typeof(Win32FaceName).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Any(static m => m.Name == "op_Implicit").ShouldBeFalse();

        Win32FaceName.Empty.IsEmpty.ShouldBeTrue();
        Win32FaceName.Empty.Length.ShouldBe(0);
        fixed (char* emptyPtr = Win32FaceName.Empty)
        {
            ((nint)emptyPtr).ShouldNotBe(0);
            (*emptyPtr).ShouldBe('\0');
        }

        var font = Win32FaceName.FromString("Consolas");
        font.Length.ShouldBe(8);
        font.IsEmpty.ShouldBeFalse();
        font.IsAscii.ShouldBeTrue();
        font.IsValidUtf16.ShouldBeTrue();
        font[0].ShouldBe('C');
        font.ToString().ShouldBe("Consolas");
        font.ToUtf8String().ToString().ShouldBe("Consolas");
        font.AsReadOnlySpan().Length.ShouldBe(8);
        font.AsReadOnlyView().Length.ShouldBe(8);
        font[3..8].ToString().ShouldBe("solas");
        font.ToArray().ShouldBe("Consolas".ToCharArray());

        fixed (char* ptr = font)
        {
            ptr[0].ShouldBe('C');
            ptr[7].ShouldBe('s');
            ptr[8].ShouldBe('\0');
        }

        // CopyTo / TryCopyTo(Utf16StringView)
        Span<char> viewBuf = stackalloc char[8];
        var dstView = Utf16StringView.FromUtf16Span(viewBuf);
        font.TryCopyTo(dstView.Slice(0, 3)).ShouldBeFalse();
        font.CopyTo(dstView);
        dstView.ToString().ShouldBe("Consolas");

        // FromUtf8Span & embedded null handling + StringComparison overloads
        var sameFromUtf8 = Win32FaceName.FromUtf8Span("Consolas\0ignored"u8);
        sameFromUtf8.Length.ShouldBe(8);
        (font == sameFromUtf8).ShouldBeTrue();
        font.Equals(sameFromUtf8.AsReadOnlyView()).ShouldBeTrue();
        font.Equals("CONSOLAS", StringComparison.OrdinalIgnoreCase).ShouldBeTrue();
        font.CompareTo(sameFromUtf8.AsReadOnlyView()).ShouldBe(0);
        font.CompareTo("CONSOLAS", StringComparison.OrdinalIgnoreCase).ShouldBe(0);
        font.GetHashCode().ShouldBe(sameFromUtf8.GetHashCode());

        var cyrillic = Win32FaceName.FromString("Привет");
        cyrillic.Length.ShouldBe(6);
        cyrillic.IsAscii.ShouldBeFalse();
        cyrillic.IsValidUtf16.ShouldBeTrue();

        var alpha = Win32FaceName.FromString("Arial");
        var beta = Win32FaceName.FromString("Segoe UI");
        (alpha < font).ShouldBeTrue();
        (beta > font).ShouldBeTrue();

        var sorted = new[] { beta, font, Win32FaceName.Empty, alpha };
        Array.Sort(sorted);
        sorted.Select(static x => x.ToString()).ShouldBe(["", "Arial", "Consolas", "Segoe UI"]);

        // Pointer & cross-encoding CString factories
        using var nativeUtf16 = NativeUtf16CString.FromString("Tahoma");
        Win32FaceName.FromPointer(nativeUtf16.Pointer).ToString().ShouldBe("Tahoma");
        Win32FaceName.FromPointerLength((nint)nativeUtf16.Pointer, 4).ToString().ShouldBe("Taho");
        Win32FaceName.FromUtf16CString(nativeUtf16).ToString().ShouldBe("Tahoma");

        using var nativeUtf8 = NativeUtf8CString.FromString("Verdana");
        Win32FaceName.FromUtf8CString(nativeUtf8).ToString().ShouldBe("Verdana");

        // ISpanParsable & IUtf8SpanParsable
        ParseGeneric<Win32FaceName>("Calibri").ToString().ShouldBe("Calibri");
        TryParseUtf8Generic<Win32FaceName>("Courier"u8, out var parsedUtf8).ShouldBeTrue();
        parsedUtf8.ToString().ShouldBe("Courier");
        TryParseUtf8Generic<TinyUtf16Tag>("TooLongFont"u8, out _).ShouldBeFalse();

        // ISpanFormattable (UTF-16) and IUtf8SpanFormattable (UTF-8)
        var nested = NativeUtf16CStringInterop.LogFont.FaceName32.FromString("Cascadia");
        Span<char> charOut = stackalloc char[64];
        MemoryExtensions.TryWrite(charOut, CultureInfo.InvariantCulture, $"{nested}:{font}", out var charsWritten).ShouldBeTrue();
        charOut[..charsWritten].ToString().ShouldBe("Cascadia:Consolas");

        Span<byte> utf8Out = stackalloc byte[64];
        Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{nested}:{cyrillic}", out var bytesWritten).ShouldBeTrue();
        Encoding.UTF8.GetString(utf8Out[..bytesWritten]).ShouldBe("Cascadia:Привет");
    }

    [Fact]
    public unsafe void OverflowTryFromAndSurrogateTruncation_BehaveConsistentlyWithPrimitives()
    {
        // TinyUtf16Tag has Capacity = 5 -> MaxCharLength = 4
        Should.Throw<ArgumentNullException>(() => _ = TinyUtf16Tag.FromString(null!));
        Should.Throw<ArgumentException>(() => _ = TinyUtf16Tag.FromString("12345")); // 5 chars > MaxCharLength (4)
        Should.Throw<ArgumentException>(() => _ = TinyUtf16Tag.FromUtf8Span("12345"u8));

        TinyUtf16Tag.TryFromString(null, out var nullRes).ShouldBeFalse();
        nullRes.IsEmpty.ShouldBeTrue();
        TinyUtf16Tag.TryFromUtf8Span("12345"u8, out _).ShouldBeFalse();
        TinyUtf16Tag.TryFromUtf8Span("1234"u8, out var okUtf8).ShouldBeTrue();
        okUtf8.ToString().ShouldBe("1234");

        // Invalid UTF-8 bytes are replaced with U+FFFD, matching NativeUtf16CString.FromUtf8Span
        var replaced = TinyUtf16Tag.FromUtf8Span([0x41, 0xFF]);
        replaced.IsValidUtf16.ShouldBeTrue();
        replaced.ToString().ShouldBe("A\uFFFD");

        // Surrogate-pair truncation: "A" (1 char) + "🚀" (2 chars) + "🎯" (2 chars) = 5 chars into MaxCharLength = 4 -> keeps "A🚀" (3 chars)
        var truncFromString = TinyUtf16Tag.FromStringTruncated("A🚀🎯");
        truncFromString.Length.ShouldBe(3);
        truncFromString.IsValidUtf16.ShouldBeTrue();
        truncFromString.ToString().ShouldBe("A🚀");

        var truncFromChars = TinyUtf16Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        truncFromChars.Length.ShouldBe(3);
        truncFromChars.IsValidUtf16.ShouldBeTrue();
        truncFromChars.ToString().ShouldBe("A🚀");

        var truncFromUtf8 = TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        truncFromUtf8.Length.ShouldBe(3);
        truncFromUtf8.IsValidUtf16.ShouldBeTrue();
        truncFromUtf8.ToString().ShouldBe("A🚀");

        using var nativeLongUtf8 = NativeUtf8CString.FromString("A🚀🎯");
        TinyUtf16Tag.FromUtf8CStringTruncated(nativeLongUtf8).ToString().ShouldBe("A🚀");

        var runes = new List<Rune>();
        foreach (var r in truncFromUtf8.EnumerateRunes())
            runes.Add(r);
        runes.Count.ShouldBe(2);

        // Unpaired surrogate passed via raw char span is preserved as raw code units and flagged by IsValidUtf16 = false
        var rawBroken = TinyUtf16Tag.FromUtf16Span(['A', '\uD83D']);
        rawBroken.Length.ShouldBe(2);
        rawBroken.IsValidUtf16.ShouldBeFalse();
    }

    [Fact]
    public void MutableInlineUtf16CString_SupportsMutatingIndexerSetTrySetAndInterpolatedTryWrite()
    {
        var label = MutableWideLabel.FromString("FirstLine\r\nSecondLine");
        label.Length.ShouldBe(21);

        // Mutable indexer
        label[0] = 'f';
        label.ToString().ShouldStartWith("firstLine");

        var lineCount = 0;
        foreach (var _ in label.EnumerateLines())
            lineCount++;
        lineCount.ShouldBe(2);

        var charCount = 0;
        foreach (var _ in label.EnumerateChars())
            charCount++;
        charCount.ShouldBe(21);

        // In-place edit through Utf16StringView
        Utf16StringView view = label.AsView();
        "Title".AsSpan().CopyTo(view.Span);
        label.ToString().ShouldStartWith("TitleLine");

        Span<char> copyDst = stackalloc char[32];
        label.TryCopyTo(copyDst[..4]).ShouldBeFalse();
        label.CopyTo(copyDst);
        copyDst[..9].ToString().ShouldBe("TitleLine");

        // Strong guarantee on Set* / TrySet*
        label.SetString("Header");
        label.TrySetString(new string('X', 40)).ShouldBeFalse();
        label.ToString().ShouldBe("Header");
        Should.Throw<ArgumentException>(() => label.SetUtf16Span(new string('Y', 40)));
        label.ToString().ShouldBe("Header");

        label.SetStringTruncated(new string('W', 40));
        label.Length.ShouldBe(MutableWideLabel.MaxCharLength);

        // Interpolated TryWrite directly into inline UTF-16 buffer
        label.SetString("A");
        label.TryWrite(CultureInfo.InvariantCulture, $"Slot_{7}_{"Wide"}", out var written).ShouldBeTrue();
        written.ShouldBe(11);
        label.Length.ShouldBe(11);
        label.ToString().ShouldBe("Slot_7_Wide");

        label.TryWrite($"{new string('Z', 50)}", out var failedWritten).ShouldBeFalse();
        failedWritten.ShouldBe(0);
        label.IsEmpty.ShouldBeTrue();

        // Direct AsUtf16View() on concrete [InlineList<char>(32)] as well as primitive InlineList
        var charList = InlineList<char, InlineBuffer32<char>>.FromSpan("SharpFFI");
        charList.AsReadOnlyUtf16View().ToString().ShouldBe("SharpFFI");
        charList.AsUtf16View().Span[0] = 's';
        charList.AsReadOnlyUtf16View().ToString().ShouldBe("sharpFFI");

        var genBuilder = InlineBuilder32<char>.FromSpan("WideView");
        genBuilder.AsUtf16View()[0] = 'w';
        genBuilder.AsReadOnlyUtf16View().ToString().ShouldBe("wideView");

        // Mutable equality & hashing ignore stale trailing chars past '\0' and underlying storage is blittable ushort
        var mutA = MutableWideLabel.FromString("LongerInitialWideLabel");
        mutA.SetString("Hero");
        var mutB = MutableWideLabel.FromString("Hero");
        (mutA == mutB).ShouldBeTrue();
        mutA.Equals(in mutB).ShouldBeTrue();
        mutA.GetHashCode().ShouldBe(mutB.GetHashCode());
        var mutC = MutableWideLabel.FromString("Zero");
        (mutA < mutC).ShouldBeTrue();

        var bufferField = typeof(Win32FaceName).GetNestedType("__InlineBuffer", BindingFlags.NonPublic)!
            .GetField("_item0", BindingFlags.Public | BindingFlags.Instance)!;
        bufferField.FieldType.ShouldBe(typeof(ushort));
    }

    private static T ParseGeneric<T>(ReadOnlySpan<char> text) where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseUtf8Generic<T>(ReadOnlySpan<byte> utf8, out T? result) where T : IUtf8SpanParsable<T> =>
        T.TryParse(utf8, CultureInfo.InvariantCulture, out result);
}
