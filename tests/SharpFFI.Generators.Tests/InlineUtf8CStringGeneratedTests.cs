using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Generators.Tests;

[InlineUtf8CString(16)]
public readonly partial struct DeviceTag;

[InlineUtf8CString(8)]
public readonly partial struct TinyUtf8Tag;

[InlineUtf8CString(32)]
public partial struct MutablePlayerName;

[InlineUtf8CString(1)]
public partial struct SingleByteUtf8Tag;

[InlineUtf8CString(300)]
public partial struct LargeUtf8Path;

public sealed class InlineUtf8CStringGeneratedTests
{
    private static T ParseGeneric<T>(ReadOnlySpan<char> text) where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static T ParseStringGeneric<T>(string text) where T : IParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunLargeSpanOnlyClassInterpolation(ref LargeInlineUtf8Buffer512 target, LargeSpanOnlyClassFormattable value) => target.TryWrite($"p:{value}", out var written) && written == 322;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunLargeSpanOnlyInterpolation(ref LargeInlineUtf8Buffer512 target, LargeSpanOnlyFormattable value) => target.TryWrite($"p:{value}", out var written) && written == 322;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool RunOverflowInterpolation(ref MutablePlayerName target, string payload) => target.TryWrite($"hdr:{payload}", out _);

    private static bool TryParseStringGeneric<T>(string? text, out T? result) where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static bool TryParseUtf8Generic<T>(ReadOnlySpan<byte> utf8, out T? result) where T : IUtf8SpanParsable<T> => T.TryParse(utf8, CultureInfo.InvariantCulture, out result);

    [Fact]
    public void LayoutAndSurface_GeneratedUtf8Structs_ExposeExpectedCapacitiesAndNoPublicCtorsOrImplicitOperators()
    {
        // Arrange & Act
        var capacity = DeviceTag.Capacity;
        var maxByteLength = DeviceTag.MaxByteLength;
        var size = Unsafe.SizeOf<DeviceTag>();
        var singleMaxByteLength = SingleByteUtf8Tag.MaxByteLength;
        var publicCtors = typeof(DeviceTag).GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        var publicStaticMethods = typeof(DeviceTag).GetMethods(BindingFlags.Public | BindingFlags.Static);

        // Assert
        Assert.Equal(16, capacity);
        Assert.Equal(15, maxByteLength);
        Assert.Equal(16, size);
        Assert.Equal(0, singleMaxByteLength);
        Assert.Empty(publicCtors);
        Assert.DoesNotContain(publicStaticMethods, static m => m.Name == "op_Implicit");
    }

    [Fact]
    public unsafe void Empty_PinnedStorage_HasZeroLengthAndNullTerminatorAtAddress()
    {
        // Arrange & Act
        var empty = DeviceTag.Empty;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
        fixed (byte* emptyPtr = empty)
        {
            Assert.NotEqual(0, (nint)emptyPtr);
            Assert.Equal((byte)0, *emptyPtr);
        }
    }

    [Fact]
    public void FromStringAndProjections_AsciiAndLargeStrings_PopulatePropertiesSlicesAndArrays()
    {
        // Arrange
        var largeText = new string('L', 280);

        // Act
        var tag = DeviceTag.FromString("Vulkan_1.4");
        var large = LargeUtf8Path.FromString(largeText);

        // Assert
        Assert.Equal(10, tag.Length);
        Assert.False(tag.IsEmpty);
        Assert.True(tag.IsAscii);
        Assert.True(tag.IsValidUtf8);
        Assert.Equal((byte)'V', tag[0]);
        Assert.Equal("Vulkan_1.4", tag.ToString());
        Assert.Equal("Vulkan_1.4", tag.ToUtf8String().ToString());
        Assert.Equal(10, tag.AsReadOnlySpan().Length);
        Assert.Equal(3, tag.AsReadOnlySpan(7).Length);
        Assert.Equal(5, tag.AsReadOnlySpan(1, 5).Length);
        Assert.Equal(10, tag.AsReadOnlyView().Length);
        Assert.Equal("ulkan", tag.AsReadOnlyView(1, 5).ToString());
        Assert.Equal("1.4", tag.AsReadOnlyView(7).ToString());
        Assert.Equal("Vulkan_1.4"u8.ToArray(), tag.ToArray());
        Assert.Equal(280, large.Length);
        Assert.Equal(largeText, large.ToString());
    }

    [Fact]
    public void CopyToAndTryCopyTo_ByteSpanAndUtf8StringView_CopyBytesAndRejectShortDestination()
    {
        // Arrange
        var tag = DeviceTag.FromString("Vulkan_1.4");
        var arrayCopy = new byte[10];
        Span<byte> viewBuf = stackalloc byte[10];
        var dstView = Utf8StringView.FromUtf8Span(viewBuf);

        // Act
        tag.CopyTo(arrayCopy);
        var arrayTryOk = tag.TryCopyTo(arrayCopy);
        var shortViewOk = tag.TryCopyTo(dstView.Slice(0, 4));
        tag.CopyTo(dstView);

        // Assert
        Assert.Equal("Vulkan_1.4"u8.ToArray(), arrayCopy);
        Assert.True(arrayTryOk);
        Assert.False(shortViewOk);
        Assert.Equal("Vulkan_1.4", dstView.ToString());
    }

    [Fact]
    public void EqualityComparisonAndSorting_ReadOnlyAndMutableStrings_IgnoreTrailingBytesPastNull()
    {
        // Arrange
        var tag = DeviceTag.FromString("Vulkan_1.4");
        var same = DeviceTag.FromUtf8Span("Vulkan_1.4\0ignored"u8);
        var alpha = DeviceTag.FromString("Alpha");
        var beta = DeviceTag.FromString("Beta");
        DeviceTag[] sorted = [tag, alpha, DeviceTag.Empty, beta];
        var mutA = MutablePlayerName.FromString("LongerInitialValue");
        mutA.SetString("Hero");
        var mutB = MutablePlayerName.FromString("Hero");
        var mutC = MutablePlayerName.FromString("Zero");

        // Act
        Array.Sort(sorted);

        // Assert
        Assert.Equal(10, same.Length);
        Assert.True(tag == same);
        Assert.False(tag != same);
        Assert.True(tag.Equals((object)same));
        Assert.False(tag.Equals((object)"not a tag"));
        Assert.True(tag == "Vulkan_1.4"u8);
        Assert.True("Vulkan_1.4"u8 == tag);
        Assert.True(tag != "Other"u8);
        Assert.True("Other"u8 != tag);
        Assert.True(tag == same.AsReadOnlyView());
        Assert.True(tag.Equals(same.AsReadOnlyView()));
        Assert.True(tag.Equals("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, tag.CompareTo(same.AsReadOnlyView()));
        Assert.Equal(0, tag.CompareTo("VULKAN_1.4"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(tag.CompareTo((object?)null) > 0);
        Assert.Equal(0, tag.CompareTo((object)same));
        Assert.Equal(same.GetHashCode(), tag.GetHashCode());
        Assert.True(alpha < beta);
        Assert.True(beta > alpha);
        Assert.True(alpha <= beta);
        Assert.True(beta >= alpha);
        Assert.Equal(["", "Alpha", "Beta", "Vulkan_1.4"], sorted.Select(static x => x.ToString()));
        Assert.True(mutA == mutB);
        Assert.True(mutA.Equals(in mutB));
        Assert.Equal(mutB.GetHashCode(), mutA.GetHashCode());
        Assert.True(mutA < mutC);
    }

    [Fact]
    public void CompareTo_IncompatibleBoxedObject_ThrowsArgumentException()
    {
        // Arrange
        var tag = DeviceTag.FromString("Vulkan");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => tag.CompareTo("incompatible"));
    }

    [Fact]
    public void PointerAndCStringFactories_Utf8AndUtf16Sources_CreateExpectedStrings()
    {
        // Arrange
        using var nativeUtf8 = NativeUtf8CString.FromString("PtrTagLonger");
        using var nativeUtf16 = NativeUtf16CString.FromString("WideTag");

        // Act
        var fromPtr = DeviceTag.FromPointer(nativeUtf8.Pointer);
        var fromPtrLen = DeviceTag.FromPointerLength(nativeUtf8.Pointer, 3);
        var fromUtf8CStr = DeviceTag.FromUtf8CString(nativeUtf8.AsCString());
        var fromUtf16CStr = DeviceTag.FromUtf16CString(nativeUtf16.AsCString());
        var fromPtrTrunc = TinyUtf8Tag.FromPointerTruncated(nativeUtf8.Pointer);
        var fromPtrLenTrunc = TinyUtf8Tag.FromPointerLengthTruncated(nativeUtf8.Pointer, 12);
        var fromUtf8CStrTrunc = TinyUtf8Tag.FromUtf8CStringTruncated(nativeUtf8.AsCString());

        // Assert
        Assert.Equal("PtrTagLonger", fromPtr.ToString());
        Assert.Equal("Ptr", fromPtrLen.ToString());
        Assert.Equal("PtrTagLonger", fromUtf8CStr.ToString());
        Assert.Equal("WideTag", fromUtf16CStr.ToString());
        Assert.Equal("PtrTagL", fromPtrTrunc.ToString());
        Assert.Equal("PtrTagL", fromPtrLenTrunc.ToString());
        Assert.Equal("PtrTagL", fromUtf8CStrTrunc.ToString());
    }

    [Fact]
    public unsafe void InPlaceOutFactories_OverDirtyMemoryAndAllInputKinds_ZeroTrailingTailAndCopyText()
    {
        // Arrange
        Span<byte> dirty = stackalloc byte[Unsafe.SizeOf<LargeUtf8Path>()];
        dirty.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, LargeUtf8Path>(ref MemoryMarshal.GetReference(dirty));
        using var nativeUtf8 = NativeUtf8CString.FromString("NativePtrTag");
        using var nativeUtf16 = NativeUtf16CString.FromString("WidePtrTag");

        // Act
        LargeUtf8Path.FromString("Vulkan_1.4\0ignored", out inPlace);
        var zeroedTail = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in inPlace, 1))[10..].ToArray();
        LargeUtf8Path.FromString(null, out var nullInPlace);
        DeviceTag.FromUtf16Span("Shader\0tail".AsSpan(), out var fromUtf16);
        DeviceTag.FromUtf8Span("Pipeline\0tail"u8, out var fromUtf8);
        DeviceTag.FromPointer(nativeUtf8.Pointer, out var fromPtr);
        DeviceTag.FromPointerLength(nativeUtf8.Pointer, 6, out var fromPtrLen);
        DeviceTag.FromUtf8CString(nativeUtf8.AsCString(), out var fromUtf8CStr);
        DeviceTag.FromUtf16CString(nativeUtf16.AsCString(), out var fromUtf16CStr);
        TinyUtf8Tag.FromStringTruncated("A🚀🎯", out var truncStr);
        TinyUtf8Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan(), out var truncUtf16);
        TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8, out var truncUtf8);
        TinyUtf8Tag.FromPointerTruncated(nativeUtf8.Pointer, out var truncPtr);
        TinyUtf8Tag.FromPointerLengthTruncated(nativeUtf8.Pointer, 12, out var truncPtrLen);
        TinyUtf8Tag.FromUtf8CStringTruncated(nativeUtf8.AsCString(), out var truncUtf8CStr);
        TinyUtf8Tag.FromUtf16CStringTruncated(nativeUtf16.AsCString(), out var truncUtf16CStr);

        // Assert
        Assert.Equal(10, inPlace.Length);
        Assert.Equal("Vulkan_1.4", inPlace.ToString());
        Assert.All(zeroedTail, static b => Assert.Equal((byte)0, b));
        Assert.True(nullInPlace.IsEmpty);
        Assert.Equal("Shader", fromUtf16.ToString());
        Assert.Equal("Pipeline", fromUtf8.ToString());
        Assert.Equal("NativePtrTag", fromPtr.ToString());
        Assert.Equal("Native", fromPtrLen.ToString());
        Assert.Equal("NativePtrTag", fromUtf8CStr.ToString());
        Assert.Equal("WidePtrTag", fromUtf16CStr.ToString());
        Assert.Equal("A🚀", truncStr.ToString());
        Assert.Equal("A🚀", truncUtf16.ToString());
        Assert.Equal("A🚀", truncUtf8.ToString());
        Assert.Equal("NativeP", truncPtr.ToString());
        Assert.Equal("NativeP", truncPtrLen.ToString());
        Assert.Equal("NativeP", truncUtf8CStr.ToString());
        Assert.Equal("WidePtr", truncUtf16CStr.ToString());
    }

    [Fact]
    public void NullSurrogateAndSinglePassBoundaries_FactoriesAndTryFrom_HandleEdgeCasesConsistently()
    {
        // Arrange
        var ascii24 = new string('A', 24);
        const string cyr11 = "ПриветМирЯ!";
        var cyr16 = new string('Я', 16);

        // Act
        var nullFromStr = TinyUtf8Tag.FromString(null);
        var nullFromTrunc = TinyUtf8Tag.FromStringTruncated(null);
        var tryNullOk = TinyUtf8Tag.TryFromString(null, out var tryNullRes);
        var tryOverflowOk = TinyUtf8Tag.TryFromString("12345678", out _);
        var tryUtf16FitOk = TinyUtf8Tag.TryFromUtf16Span("1234567", out var okUtf16);
        var loneSurrogateReplaced = TinyUtf8Tag.FromUtf16Span(['A', '\uD800']);
        var from24 = MutablePlayerName.FromString(ascii24);
        var fromCyr11 = MutablePlayerName.FromString(cyr11);
        var tryCyr16Ok = MutablePlayerName.TryFromString(cyr16, out _);

        // Assert
        Assert.True(nullFromStr.IsEmpty);
        Assert.True(nullFromTrunc.IsEmpty);
        Assert.True(tryNullOk);
        Assert.True(tryNullRes.IsEmpty);
        Assert.False(tryOverflowOk);
        Assert.True(tryUtf16FitOk);
        Assert.Equal("1234567", okUtf16.ToString());
        Assert.True(loneSurrogateReplaced.IsValidUtf8);
        Assert.Equal(4, loneSurrogateReplaced.Length);
        Assert.Equal(24, from24.Length);
        Assert.Equal(ascii24, from24.ToString());
        Assert.Equal(cyr11, fromCyr11.ToString());
        Assert.False(tryCyr16Ok);
        Assert.Throws<ArgumentException>(() => _ = TinyUtf8Tag.FromString("12345678"));
        Assert.Throws<ArgumentException>(() => _ = TinyUtf8Tag.FromUtf8Span("12345678"u8));
        Assert.Throws<ArgumentException>(() => _ = MutablePlayerName.FromString(cyr16));
    }

    [Fact]
    public void BoundedNullWindow_OversizedUtf8AndUtf16Spans_AcceptNullAtMaxByteLengthAndRejectBeyond()
    {
        // Arrange
        var longBytes = new byte[4096];
        Array.Fill(longBytes, (byte)'x');
        var longChars = new char[4096];
        Array.Fill(longChars, 'y');

        // Act & Assert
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

        Assert.False(DeviceTag.TryFromUtf16Span(longChars, out _));
        Assert.Throws<ArgumentException>(() => DeviceTag.FromUtf16Span(longChars, out _));

        longChars[DeviceTag.MaxByteLength] = '\0';
        Assert.True(DeviceTag.TryFromUtf16Span(longChars, out var exactCharFit));
        Assert.Equal(DeviceTag.MaxByteLength, exactCharFit.Length);
    }

    [Fact]
    public void TruncatedFactories_MultiByteEmojiAndLargeBuffers_TruncateAtRuneAndNullBoundaries()
    {
        // Arrange
        using var nativeLongUtf16 = NativeUtf16CString.FromString("A🚀🎯");
        var largeBytes = new byte[4096];
        Array.Fill(largeBytes, (byte)'x');

        // Act
        var truncFromString = TinyUtf8Tag.FromStringTruncated("A🚀🎯");
        var truncFromChars = TinyUtf8Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        var truncFromUtf8 = TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        var truncFromNativeUtf16 = TinyUtf8Tag.FromUtf16CStringTruncated(nativeLongUtf16.AsCString());
        var largeFullTrunc = MutablePlayerName.FromUtf8SpanTruncated(largeBytes);
        largeBytes[5] = 0;
        var largeEarlyNullTrunc = MutablePlayerName.FromUtf8SpanTruncated(largeBytes);

        // Assert
        Assert.Equal(5, truncFromString.Length);
        Assert.True(truncFromString.IsValidUtf8);
        Assert.Equal("A🚀", truncFromString.ToString());
        Assert.Equal("A🚀", truncFromChars.ToString());
        Assert.Equal(5, truncFromUtf8.Length);
        Assert.True(truncFromUtf8.IsValidUtf8);
        Assert.Equal("A🚀", truncFromUtf8.ToString());
        Assert.Equal("A🚀", truncFromNativeUtf16.ToString());
        Assert.Equal(MutablePlayerName.MaxByteLength, largeFullTrunc.Length);
        Assert.Equal(5, largeEarlyNullTrunc.Length);
    }

    [Fact]
    public void Enumerators_RunesCharsAndLines_IterateDecodedText()
    {
        // Arrange
        var emojiTag = TinyUtf8Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        var multiline = MutablePlayerName.FromString("PlayerOne\nLineTwo");
        var foreachRunes = new List<Rune>();
        var explicitRunes = new List<Rune>();
        var chars = new List<char>();
        var lineCount = 0;

        // Act
        foreach (var rune in emojiTag)
        {
            foreachRunes.Add(rune);
        }

        foreach (var rune in emojiTag.EnumerateRunes())
        {
            explicitRunes.Add(rune);
        }

        foreach (var ch in emojiTag.EnumerateChars())
        {
            chars.Add(ch);
        }

        foreach (var _ in multiline.EnumerateLines())
        {
            lineCount++;
        }

        // Assert
        Assert.Equal(2, foreachRunes.Count);
        Assert.Equal(foreachRunes, explicitRunes);
        Assert.Equal(['A', .. "🚀"], chars);
        Assert.Equal(2, lineCount);
    }

    [Fact]
    public void ParsingAndFormatting_ParsableAndFormattableInterfaces_RoundTripAndRejectNullOrOverflow()
    {
        // Arrange
        var tag = DeviceTag.FromString("Vulkan_1.4");
        var magic = NativeUtf8CStringInterop.Header.MagicCode.FromString("KTX2");
        Span<char> charOut = stackalloc char[32];
        Span<byte> utf8Out = stackalloc byte[32];

        // Act
        var parsedSpan = ParseGeneric<DeviceTag>("Parsed");
        var parsedString = ParseStringGeneric<DeviceTag>("FromStr");
        var tryNullString = TryParseStringGeneric<TinyUtf8Tag>(null, out _);
        var tryFitString = TryParseStringGeneric<TinyUtf8Tag>("Fit", out var fitStr);
        var tryUtf8Ok = TryParseUtf8Generic<DeviceTag>("Utf8Ok"u8, out var parsedUtf8);
        var tryUtf8TooLong = TryParseUtf8Generic<TinyUtf8Tag>("TooLongForTinyTag"u8, out _);
        var charFormatOk = tag.TryFormat(charOut, out var charsWritten);
        var utf8WriteOk = Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{magic}:{tag}", out var bytesWritten);

        // Assert
        Assert.Equal("Parsed", parsedSpan.ToString());
        Assert.Equal("FromStr", parsedString.ToString());
        Assert.False(tryNullString);
        Assert.True(tryFitString);
        Assert.Equal("Fit", fitStr.ToString());
        Assert.True(tryUtf8Ok);
        Assert.Equal("Utf8Ok", parsedUtf8.ToString());
        Assert.False(tryUtf8TooLong);
        Assert.True(charFormatOk);
        Assert.Equal("Vulkan_1.4", charOut[..charsWritten].ToString());
        Assert.True(utf8WriteOk);
        Assert.Equal("KTX2:Vulkan_1.4", Encoding.UTF8.GetString(utf8Out[..bytesWritten]));
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringGeneric<TinyUtf8Tag>(null!));
    }

    [Fact]
    public void MutableIndexer_DirectWriteAndBounds_AllowsBufferAccessAndProtectsFinalNullSlot()
    {
        // Arrange
        var direct = MutablePlayerName.Empty;
        var single = SingleByteUtf8Tag.FromString(null);

        // Act
        direct[0] = (byte)'O';
        direct[1] = (byte)'K';

        // Assert
        Assert.Equal("OK", direct.ToString());
        Assert.Equal((byte)0, direct[MutablePlayerName.MaxByteLength - 1]);
        Assert.True(single.IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => _ = direct[MutablePlayerName.MaxByteLength]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = single[0]);
    }

    [Fact]
    public void MutableSetTrySetAndViews_SlicesNullAndOverflow_PreserveExistingValueOnFailure()
    {
        // Arrange
        var name = MutablePlayerName.FromString("PlayerOne\nLineTwo");
        var direct = MutablePlayerName.FromString("Initial");
        var byteList = InlineList<byte, InlineBuffer32<byte>>.FromSpan("SharpFFI"u8);
        var genBuilder = InlineBuilder32<byte>.FromSpan("ViewTest"u8);
        const string cyr11 = "ПриветМирЯ!";
        var cyr16 = new string('Я', 16);
        Span<byte> fortyBytes = stackalloc byte[40];
        fortyBytes.Fill((byte)'A');

        // Act & Assert
        direct.SetString(null);
        Assert.True(direct.IsEmpty);

        direct.SetString("SliceMe");
        Assert.Equal("ice", direct.AsView(2, 3).ToString());
        Assert.Equal("ceMe", direct.AsView(3).ToString());
        Assert.Equal("ceMe", Encoding.UTF8.GetString(direct.AsSpan(3)));
        Assert.Equal("li", Encoding.UTF8.GetString(direct.AsSpan(1, 2)));
        Assert.True(direct.TrySetString(null));
        Assert.True(direct.IsEmpty);

        direct.SetString("BeforeTruncNull");
        direct.SetStringTruncated(null);
        Assert.True(direct.IsEmpty);

        name[0] = (byte)'p';
        Assert.StartsWith("playerOne", name.ToString(), StringComparison.Ordinal);

        var view = name.AsView();
        "Hero  "u8.CopyTo(view.Span);
        Assert.StartsWith("Hero  One", name.ToString(), StringComparison.Ordinal);

        name.SetString("Alice");
        Assert.False(name.TrySetString(new string('x', 40)));
        Assert.Equal("Alice", name.ToString());
        var oversizedBytes = fortyBytes.ToArray();
        Assert.Throws<ArgumentException>(() => name.SetUtf8Span(oversizedBytes));
        Assert.Equal("Alice", name.ToString());

        name.SetString("InitialGuard");
        Assert.False(name.TrySetString(cyr16));
        Assert.Equal("InitialGuard", name.ToString());
        Assert.Throws<ArgumentException>(() => name.SetString(cyr16));
        Assert.Equal("InitialGuard", name.ToString());
        Assert.True(name.TrySetString(cyr11));
        Assert.Equal(cyr11, name.ToString());

        name.SetStringTruncated(new string('Z', 40));
        Assert.Equal(MutablePlayerName.MaxByteLength, name.Length);
        name.Clear();
        Assert.True(name.IsEmpty);

        byteList.AsUtf8View().Span[0] = (byte)'s';
        genBuilder.AsUtf8View()[0] = (byte)'v';
        Assert.Equal("sharpFFI", byteList.AsReadOnlyUtf8View().ToString());
        Assert.Equal("viewTest", genBuilder.AsReadOnlyUtf8View().ToString());
    }

    [Fact]
    public void InterpolatedTryWrite_FormattingAlignmentCustomFormatterAndOverflow_WritesOrZeroesCleanly()
    {
        // Arrange
        var name = MutablePlayerName.FromString("Hi");
        const string alignedStr = "hi";
        string? nullStr = null;
        EmptyInlineBuffer emptyInline = default;

        // Act & Assert
        Assert.True(name.TryWrite(CultureInfo.InvariantCulture, $"Player_{42}_{"OK"u8}", out var written));
        Assert.Equal(12, written);
        Assert.Equal(12, name.Length);
        Assert.Equal("Player_42_OK", name.ToString());

        Assert.False(name.TryWrite($"{new string('Q', 50)}", out var failedWritten));
        Assert.Equal(0, failedWritten);
        Assert.True(name.IsEmpty);

        Assert.True(name.TryWrite(CultureInfo.InvariantCulture, $"{0x2A:X4}|{alignedStr,4}|{"lo"u8,-4}|{nullStr,2}|{new SpanOnlyFormattable(7)}", out var alignedWritten));
        Assert.Equal(22, alignedWritten);
        Assert.Equal("002A|  hi|lo  |  |S:07", name.ToString());

        var manualHandler = new InlineUtf8InterpolatedStringHandler<MutablePlayerName>(0, 2, ref name, out var shouldAppend);
        Assert.True(shouldAppend);
        Assert.False(manualHandler.AppendFormatted(new string('Q', 40)));
        Assert.False(manualHandler.AppendLiteral("tail"));
        Assert.False(manualHandler.Complete(out var manualWritten));
        Assert.Equal(0, manualWritten);
        Assert.True(name.IsEmpty);

        Assert.True(name.TryWrite(new UpperCustomFormatProvider(), $"v={"abc"}", out var customWritten));
        Assert.Equal(5, customWritten);
        Assert.Equal("v=ABC", name.ToString());

        Assert.False(name.TryWrite($"{"ok",40}", out var alignFailWritten));
        Assert.Equal(0, alignFailWritten);
        Assert.True(name.IsEmpty);

        var minAlignHandler = new InlineUtf8InterpolatedStringHandler<MutablePlayerName>(0, 1, ref name, out var minShouldAppend);
        Assert.True(minShouldAppend);
        Assert.False(minAlignHandler.AppendFormatted("ok", int.MinValue));
        Assert.False(minAlignHandler.Complete(out var minAlignWritten));
        Assert.Equal(0, minAlignWritten);
        Assert.True(name.IsEmpty);

        Assert.False(InlineUtf8CStringExtensions.TryWrite(ref emptyInline, $"{"test"}", out var emptyUtf8Written));
        Assert.Equal(0, emptyUtf8Written);
        Assert.False(InlineUtf16CStringExtensions.TryWrite(ref emptyInline, $"{"test"}", out var emptyUtf16Written));
        Assert.Equal(0, emptyUtf16Written);
    }

    [Fact]
    public void InterpolatedTryWrite_LargeSpanFormattableAndRuntimeOverflow_AllocatesZeroManagedBytes()
    {
        // Arrange
        LargeInlineUtf8Buffer512 largeInline = default;
        var largeSpanOnlyClass = new LargeSpanOnlyClassFormattable(320);
        var largeSpanOnlyStruct = new LargeSpanOnlyFormattable(320);
        var name = MutablePlayerName.Empty;
        var longDynamic = new string('Я', 25);
        for (var i = 0; i < 64; i++)
        {
            _ = RunLargeSpanOnlyClassInterpolation(ref largeInline, largeSpanOnlyClass);
            _ = RunLargeSpanOnlyInterpolation(ref largeInline, largeSpanOnlyStruct);
        }

        _ = RunOverflowInterpolation(ref name, longDynamic);

        // Act
        var beforeLargeClass = GC.GetAllocatedBytesForCurrentThread();
        var largeClassOk = RunLargeSpanOnlyClassInterpolation(ref largeInline, largeSpanOnlyClass);
        var largeClassAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLargeClass;

        var beforeLargeStruct = GC.GetAllocatedBytesForCurrentThread();
        var largeStructOk = RunLargeSpanOnlyInterpolation(ref largeInline, largeSpanOnlyStruct);
        var largeStructAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLargeStruct;

        var beforeOverflow = GC.GetAllocatedBytesForCurrentThread();
        var overflowOk = RunOverflowInterpolation(ref name, longDynamic);
        var overflowAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeOverflow;

        // Assert
        Assert.True(largeClassOk);
        Assert.Equal(0L, largeClassAllocated);
        Assert.True(largeStructOk);
#if DEBUG
        Assert.True(largeStructAllocated <= 48L);
#else
        Assert.Equal(0L, largeStructAllocated);
#endif
        Assert.False(overflowOk);
        Assert.True(name.IsEmpty);
        Assert.Equal(0L, overflowAllocated);
    }

    private struct EmptyInlineBuffer : IInlineUtf8Buffer, IInlineUtf16Buffer
    {
        Span<byte> IInlineUtf8Buffer.AsBufferSpan() => default;

        Span<char> IInlineUtf16Buffer.AsBufferSpan() => default;
    }

    [InlineArray(512)]
    private struct RawBytes512
    {
        private byte _e0;
    }

    private struct LargeInlineUtf8Buffer512 : IInlineUtf8Buffer
    {
        private RawBytes512 _bytes;

        [UnscopedRef]
        public Span<byte> AsBufferSpan() => _bytes;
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

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => destination.TryWrite(CultureInfo.InvariantCulture, $"S:{value:00}", out charsWritten);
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

    private sealed class UpperCustomFormatProvider : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string? format, object? arg, IFormatProvider? formatProvider) => arg?.ToString()?.ToUpperInvariant() ?? string.Empty;
    }
}

internal static partial class NativeUtf8CStringInterop
{
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial DeviceTag MockGetDeviceTag(MutablePlayerName player, Header.MagicCode magic);

    internal partial struct Header
    {
        [InlineUtf8CString(8)]
        public readonly partial struct MagicCode;
    }
}
