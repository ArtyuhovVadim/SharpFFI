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

[InlineUtf8CString(16)]
public readonly partial struct DeviceTag;

[InlineUtf8CString(8)]
public readonly partial struct TinyUtf8Tag;

[InlineUtf8CString(32)]
public partial struct MutablePlayerName;

[InlineList(32)]
public partial struct InlineBuilder32<T>;

[InlineUtf8CString(1)]
public partial struct SingleByteUtf8Tag;

[InlineUtf8CString(300)]
public partial struct LargeUtf8Path;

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
        Assert.Equal(16, DeviceTag.Capacity);
        Assert.Equal(15, DeviceTag.MaxByteLength);
        Assert.Equal(16, Unsafe.SizeOf<DeviceTag>());

        // No public constructors and no unsafe implicit Span/View operators
        Assert.Empty(typeof(DeviceTag).GetConstructors(BindingFlags.Public | BindingFlags.Instance));
        Assert.DoesNotContain(
            typeof(DeviceTag).GetMethods(BindingFlags.Public | BindingFlags.Static),
            static m => m.Name == "op_Implicit");

        Assert.True(DeviceTag.Empty.IsEmpty);
        Assert.Equal(0, DeviceTag.Empty.Length);
        fixed (byte* emptyPtr = DeviceTag.Empty)
        {
            Assert.NotEqual(0, (nint)emptyPtr);
            Assert.Equal((byte)0, *emptyPtr);
        }

        var tag = DeviceTag.FromString("Vulkan_1.4");
        Assert.Equal(10, tag.Length);
        Assert.False(tag.IsEmpty);
        Assert.True(tag.IsAscii);
        Assert.True(tag.IsValidUtf8);
        Assert.Equal("Vulkan_1.4", tag.ToString());
        Assert.Equal("Vulkan_1.4", tag.ToUtf8String().ToString());
        Assert.Equal(10, tag.AsReadOnlySpan().Length);
        Assert.Equal(5, tag.AsReadOnlySpan(1, 5).Length);
        Assert.Equal(10, tag.AsReadOnlyView().Length);
        Assert.Equal("ulkan", tag.AsReadOnlyView(1, 5).ToString());
        Assert.Equal("1.4", tag.AsReadOnlyView(7).ToString());
        Assert.Equal("Vulkan_1.4"u8.ToArray(), tag.ToArray());

        // CopyTo / TryCopyTo(Span<byte> and Utf8StringView) including byte[] array without ambiguity
        var arrayCopy = new byte[10];
        tag.CopyTo(arrayCopy);
        Assert.Equal("Vulkan_1.4"u8.ToArray(), arrayCopy);
        Assert.True(tag.TryCopyTo(arrayCopy));

        Span<byte> viewBuf = stackalloc byte[10];
        var dstView = Utf8StringView.FromUtf8Span(viewBuf);
        Assert.False(tag.TryCopyTo(dstView.Slice(0, 4)));
        tag.CopyTo(dstView);
        Assert.Equal("Vulkan_1.4", dstView.ToString());

        // Equality, span operators, view/span StringComparison, sorting, and hashing
        var same = DeviceTag.FromUtf8Span("Vulkan_1.4\0ignored"u8);
        Assert.Equal(10, same.Length);
        Assert.True(tag == same);
        Assert.True(tag == "Vulkan_1.4"u8);
        Assert.True("Vulkan_1.4"u8 == tag);
        Assert.True(tag != "Other"u8);
        Assert.True(tag == same.AsReadOnlyView());
        Assert.True(tag.Equals(same.AsReadOnlyView()));
        Assert.True(tag.Equals("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, tag.CompareTo(same.AsReadOnlyView()));
        Assert.Equal(0, tag.CompareTo("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(same.GetHashCode(), tag.GetHashCode());

        var alpha = DeviceTag.FromString("Alpha");
        var beta = DeviceTag.FromString("Beta");
        Assert.True(alpha < beta);
        Assert.True(beta > alpha);

        var sorted = new[] { tag, alpha, DeviceTag.Empty, beta };
        Array.Sort(sorted);
        Assert.Equal(["", "Alpha", "Beta", "Vulkan_1.4"], sorted.Select(static x => x.ToString()));

        // Value & cross-encoding CString factories
        using var nativeUtf8 = NativeUtf8CString.FromString("PtrTag");
        Assert.Equal("PtrTag", DeviceTag.FromPointer(nativeUtf8.Pointer).ToString());
        Assert.Equal("Ptr", DeviceTag.FromPointerLength(nativeUtf8.Pointer, 3).ToString());
        Assert.Equal("PtrTag", DeviceTag.FromUtf8CString(nativeUtf8.AsCString()).ToString());

        using var nativeUtf16 = NativeUtf16CString.FromString("WideTag");
        Assert.Equal("WideTag", DeviceTag.FromUtf16CString(nativeUtf16.AsCString()).ToString());

        // ISpanParsable & IUtf8SpanParsable
        Assert.Equal("Parsed", ParseGeneric<DeviceTag>("Parsed").ToString());
        Assert.True(TryParseUtf8Generic<DeviceTag>("Utf8Ok"u8, out var parsedUtf8));
        Assert.Equal("Utf8Ok", parsedUtf8.ToString());
        Assert.False(TryParseUtf8Generic<TinyUtf8Tag>("TooLongForTinyTag"u8, out _));

        // ISpanFormattable and IUtf8SpanFormattable
        Span<byte> utf8Out = stackalloc byte[32];
        var magic = NativeUtf8CStringInterop.Header.MagicCode.FromString("KTX2");
        Assert.True(Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{magic}:{tag}", out var written));
        Assert.Equal("KTX2:Vulkan_1.4", Encoding.UTF8.GetString(utf8Out[..written]));
    }

    [Fact]
    public unsafe void OverflowTryFromAndRuneTruncation_BehaveConsistentlyWithPrimitives()
    {
        // Uniform null -> empty null-terminated string across factories (while IParsable.Parse throws on null)
        Assert.True(TinyUtf8Tag.FromString(null).IsEmpty);
        Assert.True(TinyUtf8Tag.FromStringTruncated(null).IsEmpty);
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringGeneric<TinyUtf8Tag>(null!));
        Assert.False(TryParseStringGeneric<TinyUtf8Tag>(null, out _));
        Assert.Throws<ArgumentException>(() => _ = TinyUtf8Tag.FromString("12345678")); // 8 bytes > MaxByteLength (7)
        Assert.Throws<ArgumentException>(() => _ = TinyUtf8Tag.FromUtf8Span("12345678"u8));

        Assert.True(TinyUtf8Tag.TryFromString(null, out var nullRes));
        Assert.True(nullRes.IsEmpty);
        Assert.False(TinyUtf8Tag.TryFromString("12345678", out _));
        Assert.True(TinyUtf8Tag.TryFromUtf16Span("1234567", out var okUtf16));
        Assert.Equal("1234567", okUtf16.ToString());

        // Lone surrogate replaced with U+FFFD (3 UTF-8 bytes), matching Utf8String.FromUtf16Span
        var replaced = TinyUtf8Tag.FromUtf16Span(['A', '\uD800']);
        Assert.True(replaced.IsValidUtf8);
        Assert.Equal(4, replaced.Length);

        // Rune-boundary truncation: "A" (1B) + "🚀" (4B) + "🎯" (4B) = 9B into MaxByteLength = 7 -> keeps "A🚀" (5B)
        var truncFromString = TinyUtf8Tag.FromStringTruncated("A🚀🎯");
        Assert.Equal(5, truncFromString.Length);
        Assert.True(truncFromString.IsValidUtf8);
        Assert.Equal("A🚀", truncFromString.ToString());

        var truncFromChars = TinyUtf8Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        Assert.Equal("A🚀", truncFromChars.ToString());

        var truncFromUtf8 = TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        Assert.Equal(5, truncFromUtf8.Length);
        Assert.True(truncFromUtf8.IsValidUtf8);
        Assert.Equal("A🚀", truncFromUtf8.ToString());

        using var nativeLongUtf16 = NativeUtf16CString.FromString("A🚀🎯");
        Assert.Equal("A🚀", TinyUtf8Tag.FromUtf16CStringTruncated(nativeLongUtf16.AsCString()).ToString());

        var runes = new List<Rune>();
        foreach (var r in truncFromUtf8.EnumerateRunes())
            runes.Add(r);
        Assert.Equal(2, runes.Count);
    }

    [Fact]
    public void MutableInlineUtf8CString_SupportsMutatingIndexerSetTrySetAndInterpolatedTryWrite()
    {
        var name = MutablePlayerName.FromString("PlayerOne\nLineTwo");
        Assert.Equal(17, name.Length);

        // O(1) buffer-backed indexer over [0..MaxByteLength) allows direct write into empty string while protecting final '\0'
        var direct = MutablePlayerName.Empty;
        direct[0] = (byte)'O';
        direct[1] = (byte)'K';
        Assert.Equal("OK", direct.ToString());
        Assert.Equal((byte)0, direct[MutablePlayerName.MaxByteLength - 1]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = direct[MutablePlayerName.MaxByteLength]);

        var single = SingleByteUtf8Tag.FromString(null);
        Assert.Equal(0, SingleByteUtf8Tag.MaxByteLength);
        Assert.True(single.IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => _ = single[0]);

        var largeText = new string('L', 280);
        var large = LargeUtf8Path.FromString(largeText);
        Assert.Equal(280, large.Length);
        Assert.Equal(largeText, large.ToString());

        // Mutable null semantics & view/span slice overloads
        direct.SetString(null);
        Assert.True(direct.IsEmpty);
        direct.SetString("SliceMe");
        Assert.Equal("ice", direct.AsView(2, 3).ToString());
        Assert.Equal("ceMe", direct.AsSpan(3).Length == 4 ? Encoding.UTF8.GetString(direct.AsSpan(3)) : string.Empty);
        Assert.True(direct.TrySetString(null));
        Assert.True(direct.IsEmpty);
        direct.SetString("BeforeTruncNull");
        direct.SetStringTruncated(null);
        Assert.True(direct.IsEmpty);

        // Mutable indexer
        name[0] = (byte)'p';
        Assert.StartsWith("playerOne", name.ToString());

        var lineCount = 0;
        foreach (var _ in name.EnumerateLines())
            lineCount++;
        Assert.Equal(2, lineCount);

        // In-place edit through Utf8StringView
        Utf8StringView view = name.AsView();
        "Hero  "u8.CopyTo(view.Span);
        Assert.StartsWith("Hero  One", name.ToString());

        // Strong guarantee on Set* / TrySet*: failed overwrite preserves existing content
        name.SetString("Alice");
        Assert.False(name.TrySetString(new string('x', 40)));
        Assert.Equal("Alice", name.ToString());
        Assert.Throws<ArgumentException>(() => name.SetUtf8Span(new byte[40] { 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65, 65 }));
        Assert.Equal("Alice", name.ToString());

        name.SetStringTruncated(new string('Z', 40));
        Assert.Equal(MutablePlayerName.MaxByteLength, name.Length);

        // Interpolated TryWrite directly into inline buffer (can grow past shorter previous Length!)
        name.SetString("Hi");
        Assert.True(name.TryWrite(CultureInfo.InvariantCulture, $"Player_{42}_{"OK"u8}", out var written));
        Assert.Equal(12, written);
        Assert.Equal(12, name.Length);
        Assert.Equal("Player_42_OK", name.ToString());

        Assert.False(name.TryWrite($"{new string('Q', 50)}", out var failedWritten));
        Assert.Equal(0, failedWritten);
        Assert.True(name.IsEmpty);

        // Direct AsUtf8View() on concrete [InlineList<byte>(32)] as well as primitive InlineList
        var byteList = InlineList<byte, InlineBuffer32<byte>>.FromSpan("SharpFFI"u8);
        Assert.Equal("SharpFFI", byteList.AsReadOnlyUtf8View().ToString());
        byteList.AsUtf8View().Span[0] = (byte)'s';
        Assert.Equal("sharpFFI", byteList.AsReadOnlyUtf8View().ToString());

        var genBuilder = InlineBuilder32<byte>.FromSpan("ViewTest"u8);
        genBuilder.AsUtf8View()[0] = (byte)'v';
        Assert.Equal("viewTest", genBuilder.AsReadOnlyUtf8View().ToString());

        // Mutable equality & hashing ignore stale trailing bytes past '\0' and avoid ValueType boxing
        var mutA = MutablePlayerName.FromString("LongerInitialValue");
        mutA.SetString("Hero");
        var mutB = MutablePlayerName.FromString("Hero");
        Assert.True(mutA == mutB);
        Assert.True(mutA.Equals(in mutB));
        Assert.Equal(mutB.GetHashCode(), mutA.GetHashCode());
        var mutC = MutablePlayerName.FromString("Zero");
        Assert.True(mutA < mutC);
    }

    [Fact]
    public void InterpolatedHandlerAndSinglePassFactories_ZeroAllocOnOverflowAndPreserveStrongGuarantee()
    {
        // Single-pass boundary cases where Length <= MaxByteLength (31) and Length * 3 > MaxByteLength
        var ascii24 = new string('A', 24);
        var from24 = MutablePlayerName.FromString(ascii24);
        Assert.Equal(24, from24.Length);
        Assert.Equal(ascii24, from24.ToString());

        var cyr11 = "ПриветМирЯ!"; // 11 chars = 21 UTF-8 bytes <= 31 (while 11 * 3 = 33 > 31)
        var fromCyr11 = MutablePlayerName.FromString(cyr11);
        Assert.Equal(cyr11, fromCyr11.ToString());

        var cyr16 = new string('Я', 16); // 16 chars <= 31, but 32 UTF-8 bytes > 31
        Assert.False(MutablePlayerName.TryFromString(cyr16, out _));
        Assert.Throws<ArgumentException>(() => _ = MutablePlayerName.FromString(cyr16));

        // Mutable SetString / TrySetString across scratch path (Length * 3 > MaxByteLength) preserves prior value on overflow
        var name = MutablePlayerName.FromString("InitialGuard");
        Assert.False(name.TrySetString(cyr16));
        Assert.Equal("InitialGuard", name.ToString());
        Assert.Throws<ArgumentException>(() => name.SetString(cyr16));
        Assert.Equal("InitialGuard", name.ToString());

        Assert.True(name.TrySetString(cyr11));
        Assert.Equal(cyr11, name.ToString());

        // O(Capacity) truncation on large input with and without early embedded null
        var largeBytes = new byte[4096];
        Array.Fill(largeBytes, (byte)'x');
        Assert.Equal(MutablePlayerName.MaxByteLength, MutablePlayerName.FromUtf8SpanTruncated(largeBytes).Length);
        largeBytes[5] = 0;
        Assert.Equal(5, MutablePlayerName.FromUtf8SpanTruncated(largeBytes).Length);

        // InlineUtf8InterpolatedStringHandler: format specifiers, +/- alignment on string/Span<char>/Span<byte>, ISpanFormattable fallback, ICustomFormatter
        string? alignedStr = "hi";
        string? nullStr = null;
        Assert.True(name.TryWrite(CultureInfo.InvariantCulture, $"{0x2A:X4}|{alignedStr,4}|{"lo"u8,-4}|{nullStr,2}|{new SpanOnlyFormattable(7)}", out var w));
        Assert.Equal(22, w);
        Assert.Equal("002A|  hi|lo  |  |S:07", name.ToString());

        // Manual handler calls after overflow remain failed and do not append trailing fragments
        var manualHandler = new SharpFFI.Primitives.Helpers.InlineUtf8InterpolatedStringHandler<MutablePlayerName>(0, 2, ref name, out var shouldAppend);
        Assert.True(shouldAppend);
        Assert.False(manualHandler.AppendFormatted(new string('Q', 40)));
        Assert.False(manualHandler.AppendLiteral("tail"));
        Assert.False(manualHandler.Complete(out var manualWritten));
        Assert.Equal(0, manualWritten);
        Assert.True(name.IsEmpty);

        Assert.True(name.TryWrite(new UpperCustomFormatProvider(), $"v={"abc"}", out var cw));
        Assert.Equal(5, cw);
        Assert.Equal("v=ABC", name.ToString());

        // Alignment padding overflow (including int.MinValue) fails cleanly and zeroes buffer
        Assert.False(name.TryWrite($"{"ok",40}", out var alignFailWritten));
        Assert.Equal(0, alignFailWritten);
        Assert.True(name.IsEmpty);

        var minAlignHandler = new SharpFFI.Primitives.Helpers.InlineUtf8InterpolatedStringHandler<MutablePlayerName>(0, 1, ref name, out var minShouldAppend);
        Assert.True(minShouldAppend);
        Assert.False(minAlignHandler.AppendFormatted("ok", int.MinValue));
        Assert.False(minAlignHandler.Complete(out var minAlignWritten));
        Assert.Equal(0, minAlignWritten);
        Assert.True(name.IsEmpty);

        // Empty IInlineUtf8Buffer / IInlineUtf16Buffer fails cleanly without ArgumentOutOfRangeException
        EmptyInlineBuffer emptyInline = default;
        Assert.False(InlineUtf8CStringExtensions.TryWrite(ref emptyInline, $"{"test"}", out var emptyUtf8Written));
        Assert.Equal(0, emptyUtf8Written);
        Assert.False(SharpFFI.Primitives.Utf16.InlineUtf16CStringExtensions.TryWrite(ref emptyInline, $"{"test"}", out var emptyUtf16Written));
        Assert.Equal(0, emptyUtf16Written);

        // > 256-char ISpanFormattable formats via BCL ArrayPool without calling ToString() or allocating a string/char[]
        LargeInlineUtf8Buffer512 largeInline = default;
        var largeSpanOnlyClass = new LargeSpanOnlyClassFormattable(320);
        var largeSpanOnlyStruct = new LargeSpanOnlyFormattable(320);
        for (var i = 0; i < 64; i++)
        {
            _ = RunLargeSpanOnlyClassInterpolation(ref largeInline, largeSpanOnlyClass);
            _ = RunLargeSpanOnlyInterpolation(ref largeInline, largeSpanOnlyStruct);
        }

        var beforeLargeClass = GC.GetAllocatedBytesForCurrentThread();
        var largeClassOk = RunLargeSpanOnlyClassInterpolation(ref largeInline, largeSpanOnlyClass);
        var largeClassAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLargeClass;
        Assert.True(largeClassOk);
        Assert.Equal(0L, largeClassAllocated);

        var beforeLargeStruct = GC.GetAllocatedBytesForCurrentThread();
        var largeStructOk = RunLargeSpanOnlyInterpolation(ref largeInline, largeSpanOnlyStruct);
        var largeStructAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLargeStruct;
        Assert.True(largeStructOk);
#if DEBUG
        Assert.True(largeStructAllocated <= 48L);
#else
        Assert.Equal(0L, largeStructAllocated);
#endif

        // Zero GC allocation on runtime UTF-16 transcoding overflow inside InlineUtf8InterpolatedStringHandler
        var longDynamic = new string('Я', 25); // 50 UTF-8 bytes > 31, literalLength = 4 <= 31 so AppendFormatted overflows at runtime
        _ = RunOverflowInterpolation(ref name, longDynamic); // JIT warmup

        var before = GC.GetAllocatedBytesForCurrentThread();
        var ok = RunOverflowInterpolation(ref name, longDynamic);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        Assert.False(ok);
        Assert.True(name.IsEmpty);
        Assert.Equal(0L, allocated);
    }

    [Fact]
    public unsafe void InPlaceOutFactories_AndBoundedNullWindow_ZeroDirtyTailAndThrowOnOverflow()
    {
        Span<byte> dirty = stackalloc byte[Unsafe.SizeOf<LargeUtf8Path>()];
        dirty.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, LargeUtf8Path>(ref MemoryMarshal.GetReference(dirty));

        LargeUtf8Path.FromString("Vulkan_1.4\0ignored", out inPlace);
        Assert.Equal(10, inPlace.Length);
        Assert.Equal("Vulkan_1.4", inPlace.ToString());
        Assert.All(MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in inPlace, 1))[10..].ToArray(), static b => Assert.Equal((byte)0, b));

        LargeUtf8Path.FromString(null, out inPlace);
        Assert.True(inPlace.IsEmpty);

        DeviceTag.FromUtf16Span("Shader\0tail".AsSpan(), out var roTag);
        Assert.Equal("Shader", roTag.ToString());

        DeviceTag.FromUtf8Span("Pipeline\0tail"u8, out roTag);
        Assert.Equal("Pipeline", roTag.ToString());

        using var nativeUtf8 = NativeUtf8CString.FromString("NativePtrTag");
        DeviceTag.FromPointer(nativeUtf8.Pointer, out roTag);
        Assert.Equal("NativePtrTag", roTag.ToString());
        DeviceTag.FromPointerLength(nativeUtf8.Pointer, 6, out roTag);
        Assert.Equal("Native", roTag.ToString());
        DeviceTag.FromUtf8CString(nativeUtf8.AsCString(), out roTag);
        Assert.Equal("NativePtrTag", roTag.ToString());

        using var nativeUtf16 = NativeUtf16CString.FromString("WidePtrTag");
        DeviceTag.FromUtf16CString(nativeUtf16.AsCString(), out roTag);
        Assert.Equal("WidePtrTag", roTag.ToString());

        TinyUtf8Tag.FromStringTruncated("A🚀🎯", out var truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf8Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan(), out truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8, out truncTag);
        Assert.Equal("A🚀", truncTag.ToString());
        TinyUtf8Tag.FromUtf16CStringTruncated(nativeUtf16.AsCString(), out truncTag);
        Assert.Equal("WidePtr", truncTag.ToString());
        TinyUtf8Tag.FromUtf8CStringTruncated(nativeUtf8.AsCString(), out truncTag);
        Assert.Equal("NativeP", truncTag.ToString());
        TinyUtf8Tag.FromPointerLengthTruncated(nativeUtf8.Pointer, 12, out truncTag);
        Assert.Equal("NativeP", truncTag.ToString());

        // Bounded O(Capacity) embedded-null scan on oversized inputs: null at MaxByteLength (15) fits, at Capacity (16) overflows
        var longBytes = new byte[4096];
        Array.Fill(longBytes, (byte)'x');
        Assert.False(DeviceTag.TryFromUtf8Span(longBytes, out _));
        Assert.Throws<ArgumentException>(() => DeviceTag.FromUtf8Span(longBytes, out _));

        longBytes[DeviceTag.MaxByteLength + 1] = 0;
        Assert.False(DeviceTag.TryFromUtf8Span(longBytes, out _));
        Assert.Throws<ArgumentException>(() => DeviceTag.FromUtf8Span(longBytes, out _));

        longBytes[DeviceTag.MaxByteLength] = 0;
        Assert.True(DeviceTag.TryFromUtf8Span(longBytes, out var exactFit));
        Assert.Equal(DeviceTag.MaxByteLength, exactFit.Length);
        DeviceTag.FromUtf8Span(longBytes, out var exactOut);
        Assert.Equal(exactFit, exactOut);

        var longChars = new char[4096];
        Array.Fill(longChars, 'y');
        Assert.False(DeviceTag.TryFromUtf16Span(longChars, out _));
        Assert.Throws<ArgumentException>(() => DeviceTag.FromUtf16Span(longChars, out _));

        longChars[DeviceTag.MaxByteLength] = '\0';
        Assert.True(DeviceTag.TryFromUtf16Span(longChars, out var exactCharFit));
        Assert.Equal(DeviceTag.MaxByteLength, exactCharFit.Length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunOverflowInterpolation(ref MutablePlayerName target, string payload) =>
        target.TryWrite($"hdr:{payload}", out _);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunLargeSpanOnlyInterpolation(ref LargeInlineUtf8Buffer512 target, LargeSpanOnlyFormattable value) =>
        target.TryWrite($"p:{value}", out var written) && written == 322;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunLargeSpanOnlyClassInterpolation(ref LargeInlineUtf8Buffer512 target, LargeSpanOnlyClassFormattable value) =>
        target.TryWrite($"p:{value}", out var written) && written == 322;

    private struct EmptyInlineBuffer : SharpFFI.Primitives.Helpers.IInlineUtf8Buffer, SharpFFI.Primitives.Helpers.IInlineUtf16Buffer
    {
        Span<byte> SharpFFI.Primitives.Helpers.IInlineUtf8Buffer.AsBufferSpan() => default;

        Span<char> SharpFFI.Primitives.Helpers.IInlineUtf16Buffer.AsBufferSpan() => default;
    }

    [InlineArray(512)]
    private struct RawBytes512
    {
        private byte _e0;
    }

    private struct LargeInlineUtf8Buffer512 : SharpFFI.Primitives.Helpers.IInlineUtf8Buffer
    {
        private RawBytes512 _bytes;

        [System.Diagnostics.CodeAnalysis.UnscopedRef]
        public Span<byte> AsBufferSpan() => _bytes;
    }

    private sealed class LargeSpanOnlyClassFormattable(int count) : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException("ToString() fallback must not be called.");

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (destination.Length < count)
            {
                charsWritten = 0;
                return false;
            }

            destination[..count].Fill('W');
            charsWritten = count;
            return true;
        }
    }

    private readonly struct LargeSpanOnlyFormattable(int count) : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => throw new InvalidOperationException("ToString() fallback must not be called.");

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            if (destination.Length < count)
            {
                charsWritten = 0;
                return false;
            }

            destination[..count].Fill('W');
            charsWritten = count;
            return true;
        }
    }

    private readonly struct SpanOnlyFormattable(int value) : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => $"S:{value:00}";

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            destination.TryWrite(CultureInfo.InvariantCulture, $"S:{value:00}", out charsWritten);
    }

    private sealed class UpperCustomFormatProvider : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string? format, object? arg, IFormatProvider? formatProvider) =>
            arg?.ToString()?.ToUpperInvariant() ?? string.Empty;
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

            [InlineUtf8CString(16)]
            public readonly partial struct SafeReadOnlyTag;

            [InlineUtf8CString(24)]
            public partial struct SafeMutableTag;

            public static class Usage
            {
                public static string Exercise()
                {
                    var ro = SafeReadOnlyTag.FromString("SafeTag");
                    SafeReadOnlyTag.FromString("SafeOut", out var roOut);
                    _ = roOut;
                    _ = SafeReadOnlyTag.FromPointer(ReadOnlyPtr<byte>.Null);
                    _ = SafeReadOnlyTag.FromUtf8CString(ReadOnlyUtf8CString.Null);
                    _ = SafeReadOnlyTag.FromUtf16CString(ReadOnlyUtf16CString.Null);
                    var slice = ro.AsReadOnlyView(1, 4);

                    var mut = SafeMutableTag.FromString("Init");
                    mut.SetString("Updated");
                    _ = mut.TryWrite($"Val:{slice}", out _);
                    return mut.ToString();
                }
            }
            """;

        var compilation = GeneratorTestHelper.CreateCompilation(source, allowUnsafe: false);
        GeneratorDriver driver = CSharpGeneratorDriver.Create(new InlineUtf8CStringGenerator());
        driver.RunGeneratorsAndUpdateCompilation(compilation, out var updatedCompilation, out var generatorDiagnostics, TestContext.Current.CancellationToken);

        Assert.Empty(generatorDiagnostics);
        Assert.Empty(updatedCompilation.GetDiagnostics(TestContext.Current.CancellationToken));
    }
}
