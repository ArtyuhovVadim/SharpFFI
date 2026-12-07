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

[InlineUtf8CString(16)]
public readonly partial struct DeviceTag;

[InlineUtf8CString(8)]
public readonly partial struct TinyUtf8Tag;

[InlineUtf8CString(32)]
public partial struct MutablePlayerName;

[InlineList(32)]
public partial struct InlineBuilder32<T>;

internal static partial class NativeUtf8CStringInterop
{
    internal partial struct Header
    {
        [InlineUtf8CString(8)]
        public readonly partial struct MagicCode;
    }

    // Compile-time verification that [InlineUtf8CString] structs are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial DeviceTag MockGetDeviceTag(MutablePlayerName player, Header.MagicCode magic);
}

public class InlineUtf8CStringGeneratedTests
{
    [Fact]
    public unsafe void ReadOnlyInlineUtf8CString_SupportsFactoriesSlicesComparisonsAndParsing()
    {
        DeviceTag.Capacity.ShouldBe(16);
        DeviceTag.MaxByteLength.ShouldBe(15);
        Unsafe.SizeOf<DeviceTag>().ShouldBe(16);

        // No public constructors and no unsafe implicit Span/View operators
        typeof(DeviceTag).GetConstructors(BindingFlags.Public | BindingFlags.Instance).ShouldBeEmpty();
        typeof(DeviceTag).GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Any(static m => m.Name == "op_Implicit").ShouldBeFalse();

        DeviceTag.Empty.IsEmpty.ShouldBeTrue();
        DeviceTag.Empty.Length.ShouldBe(0);
        fixed (byte* emptyPtr = DeviceTag.Empty)
        {
            ((nint)emptyPtr).ShouldNotBe(0);
            (*emptyPtr).ShouldBe((byte)0);
        }

        var tag = DeviceTag.FromString("Vulkan_1.4");
        tag.Length.ShouldBe(10);
        tag.IsEmpty.ShouldBeFalse();
        tag.IsAscii.ShouldBeTrue();
        tag.IsValidUtf8.ShouldBeTrue();
        tag.ToString().ShouldBe("Vulkan_1.4");
        tag.ToUtf8String().ToString().ShouldBe("Vulkan_1.4");
        tag.AsReadOnlySpan().Length.ShouldBe(10);
        tag.AsReadOnlyView().Length.ShouldBe(10);
        tag[1..6].ToString().ShouldBe("ulkan");
        tag.ToArray().ShouldBe("Vulkan_1.4"u8.ToArray());

        // CopyTo / TryCopyTo(Utf8StringView)
        Span<byte> viewBuf = stackalloc byte[10];
        var dstView = Utf8StringView.FromUtf8Span(viewBuf);
        tag.TryCopyTo(dstView.Slice(0, 4)).ShouldBeFalse();
        tag.CopyTo(dstView);
        dstView.ToString().ShouldBe("Vulkan_1.4");

        // Equality, view/span StringComparison, sorting, and hashing
        var same = DeviceTag.FromUtf8Span("Vulkan_1.4\0ignored"u8);
        same.Length.ShouldBe(10);
        (tag == same).ShouldBeTrue();
        tag.Equals(same.AsReadOnlyView()).ShouldBeTrue();
        tag.Equals("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase).ShouldBeTrue();
        tag.CompareTo(same.AsReadOnlyView()).ShouldBe(0);
        tag.CompareTo("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase).ShouldBe(0);
        tag.GetHashCode().ShouldBe(same.GetHashCode());

        var alpha = DeviceTag.FromString("Alpha");
        var beta = DeviceTag.FromString("Beta");
        (alpha < beta).ShouldBeTrue();
        (beta > alpha).ShouldBeTrue();

        var sorted = new[] { tag, alpha, DeviceTag.Empty, beta };
        Array.Sort(sorted);
        sorted.Select(static x => x.ToString()).ShouldBe(["", "Alpha", "Beta", "Vulkan_1.4"]);

        // Pointer & cross-encoding CString factories
        using var nativeUtf8 = NativeUtf8CString.FromString("PtrTag");
        DeviceTag.FromPointer(nativeUtf8.Pointer).ToString().ShouldBe("PtrTag");
        DeviceTag.FromPointerLength((nint)nativeUtf8.Pointer, 3).ToString().ShouldBe("Ptr");
        DeviceTag.FromUtf8CString(nativeUtf8).ToString().ShouldBe("PtrTag");

        using var nativeUtf16 = NativeUtf16CString.FromString("WideTag");
        DeviceTag.FromUtf16CString(nativeUtf16).ToString().ShouldBe("WideTag");

        // ISpanParsable & IUtf8SpanParsable
        ParseGeneric<DeviceTag>("Parsed").ToString().ShouldBe("Parsed");
        TryParseUtf8Generic<DeviceTag>("Utf8Ok"u8, out var parsedUtf8).ShouldBeTrue();
        parsedUtf8.ToString().ShouldBe("Utf8Ok");
        TryParseUtf8Generic<TinyUtf8Tag>("TooLongForTinyTag"u8, out _).ShouldBeFalse();

        // ISpanFormattable and IUtf8SpanFormattable
        Span<byte> utf8Out = stackalloc byte[32];
        var magic = NativeUtf8CStringInterop.Header.MagicCode.FromString("KTX2");
        Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{magic}:{tag}", out var written).ShouldBeTrue();
        Encoding.UTF8.GetString(utf8Out[..written]).ShouldBe("KTX2:Vulkan_1.4");
    }

    [Fact]
    public unsafe void OverflowTryFromAndRuneTruncation_BehaveConsistentlyWithPrimitives()
    {
        Should.Throw<ArgumentNullException>(() => _ = TinyUtf8Tag.FromString(null!));
        Should.Throw<ArgumentException>(() => _ = TinyUtf8Tag.FromString("12345678")); // 8 bytes > MaxByteLength (7)
        Should.Throw<ArgumentException>(() => _ = TinyUtf8Tag.FromUtf8Span("12345678"u8));

        TinyUtf8Tag.TryFromString(null, out var nullRes).ShouldBeFalse();
        nullRes.IsEmpty.ShouldBeTrue();
        TinyUtf8Tag.TryFromString("12345678", out _).ShouldBeFalse();
        TinyUtf8Tag.TryFromUtf16Span("1234567", out var okUtf16).ShouldBeTrue();
        okUtf16.ToString().ShouldBe("1234567");

        // Lone surrogate replaced with U+FFFD (3 UTF-8 bytes), matching Utf8String.FromUtf16Span
        var replaced = TinyUtf8Tag.FromUtf16Span(['A', '\uD800']);
        replaced.IsValidUtf8.ShouldBeTrue();
        replaced.Length.ShouldBe(4);

        // Rune-boundary truncation: "A" (1B) + "🚀" (4B) + "🎯" (4B) = 9B into MaxByteLength = 7 -> keeps "A🚀" (5B)
        var truncFromString = TinyUtf8Tag.FromStringTruncated("A🚀🎯");
        truncFromString.Length.ShouldBe(5);
        truncFromString.IsValidUtf8.ShouldBeTrue();
        truncFromString.ToString().ShouldBe("A🚀");

        var truncFromChars = TinyUtf8Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        truncFromChars.ToString().ShouldBe("A🚀");

        var truncFromUtf8 = TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        truncFromUtf8.Length.ShouldBe(5);
        truncFromUtf8.IsValidUtf8.ShouldBeTrue();
        truncFromUtf8.ToString().ShouldBe("A🚀");

        using var nativeLongUtf16 = NativeUtf16CString.FromString("A🚀🎯");
        TinyUtf8Tag.FromUtf16CStringTruncated(nativeLongUtf16).ToString().ShouldBe("A🚀");

        var runes = new List<Rune>();
        foreach (var r in truncFromUtf8.EnumerateRunes())
            runes.Add(r);
        runes.Count.ShouldBe(2);
    }

    [Fact]
    public void MutableInlineUtf8CString_SupportsMutatingIndexerSetTrySetAndInterpolatedTryWrite()
    {
        var name = MutablePlayerName.FromString("PlayerOne\nLineTwo");
        name.Length.ShouldBe(17);

        // Mutable indexer
        name[0] = (byte)'p';
        name.ToString().ShouldStartWith("playerOne");

        var lineCount = 0;
        foreach (var _ in name.EnumerateLines())
            lineCount++;
        lineCount.ShouldBe(2);

        // In-place edit through Utf8StringView
        Utf8StringView view = name.AsView();
        "Hero  "u8.CopyTo(view.Span);
        name.ToString().ShouldStartWith("Hero  One");

        // Strong guarantee on Set* / TrySet*: failed overwrite preserves existing content
        name.SetString("Alice");
        name.TrySetString(new string('x', 40)).ShouldBeFalse();
        name.ToString().ShouldBe("Alice");
        Should.Throw<ArgumentException>(() => name.SetUtf8Span(new byte[40] { 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65 }));
        name.ToString().ShouldBe("Alice");

        name.SetStringTruncated(new string('Z', 40));
        name.Length.ShouldBe(MutablePlayerName.MaxByteLength);

        // Interpolated TryWrite directly into inline buffer (can grow past shorter previous Length!)
        name.SetString("Hi");
        name.TryWrite(CultureInfo.InvariantCulture, $"Player_{42}_{"OK"u8}", out var written).ShouldBeTrue();
        written.ShouldBe(12);
        name.Length.ShouldBe(12);
        name.ToString().ShouldBe("Player_42_OK");

        name.TryWrite($"{new string('Q', 50)}", out var failedWritten).ShouldBeFalse();
        failedWritten.ShouldBe(0);
        name.IsEmpty.ShouldBeTrue();

        // Direct AsUtf8View() on concrete [InlineList<byte>(32)] as well as primitive InlineList
        var byteList = InlineList<byte, InlineBuffer32<byte>>.FromSpan("SharpFFI"u8);
        byteList.AsReadOnlyUtf8View().ToString().ShouldBe("SharpFFI");
        byteList.AsUtf8View().Span[0] = (byte)'s';
        byteList.AsReadOnlyUtf8View().ToString().ShouldBe("sharpFFI");

        var genBuilder = InlineBuilder32<byte>.FromSpan("ViewTest"u8);
        genBuilder.AsUtf8View()[0] = (byte)'v';
        genBuilder.AsReadOnlyUtf8View().ToString().ShouldBe("viewTest");

        // Mutable equality & hashing ignore stale trailing bytes past '\0' and avoid ValueType boxing
        var mutA = MutablePlayerName.FromString("LongerInitialValue");
        mutA.SetString("Hero");
        var mutB = MutablePlayerName.FromString("Hero");
        (mutA == mutB).ShouldBeTrue();
        mutA.Equals(in mutB).ShouldBeTrue();
        mutA.GetHashCode().ShouldBe(mutB.GetHashCode());
        var mutC = MutablePlayerName.FromString("Zero");
        (mutA < mutC).ShouldBeTrue();
    }

    private static T ParseGeneric<T>(ReadOnlySpan<char> text) where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseUtf8Generic<T>(ReadOnlySpan<byte> utf8, out T? result) where T : IUtf8SpanParsable<T> =>
        T.TryParse(utf8, CultureInfo.InvariantCulture, out result);
}
