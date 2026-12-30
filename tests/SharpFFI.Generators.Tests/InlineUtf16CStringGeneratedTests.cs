using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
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

public sealed class InlineUtf16CStringGeneratedTests
{
    private static T ParseGeneric<T>(ReadOnlySpan<char> text) where T : ISpanParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static T ParseStringGeneric<T>(string text) where T : IParsable<T> => T.Parse(text, CultureInfo.InvariantCulture);

    private static bool TryParseStringGeneric<T>(string? text, out T? result) where T : IParsable<T> => T.TryParse(text, CultureInfo.InvariantCulture, out result);

    private static bool TryParseUtf8Generic<T>(ReadOnlySpan<byte> utf8, out T? result) where T : IUtf8SpanParsable<T> => T.TryParse(utf8, CultureInfo.InvariantCulture, out result);

    [Fact]
    public void LayoutAndSurface_GeneratedUtf16Structs_UseBlittableUShortStorageWithNoPublicCtorsOrImplicitOps()
    {
        // Arrange & Act
        var capacity = Win32FaceName.Capacity;
        var maxCharLength = Win32FaceName.MaxCharLength;
        var size = Unsafe.SizeOf<Win32FaceName>();
        var singleMaxCharLength = SingleCharUtf16Tag.MaxCharLength;
        var publicCtors = typeof(Win32FaceName).GetConstructors(BindingFlags.Public | BindingFlags.Instance);
        var publicStaticMethods = typeof(Win32FaceName).GetMethods(BindingFlags.Public | BindingFlags.Static);
        var bufferField = typeof(Win32FaceName)
            .GetNestedType("__InlineBuffer", BindingFlags.NonPublic)!
            .GetField("_item0", BindingFlags.Public | BindingFlags.Instance)!;

        // Assert
        Assert.Equal(16, capacity);
        Assert.Equal(15, maxCharLength);
        Assert.Equal(16 * sizeof(char), size);
        Assert.Equal(0, singleMaxCharLength);
        Assert.Empty(publicCtors);
        Assert.DoesNotContain(publicStaticMethods, static m => m.Name == "op_Implicit");
        Assert.Equal(typeof(ushort), bufferField.FieldType);
    }

    [Fact]
    public unsafe void Empty_PinnedStorage_HasZeroLengthAndNullTerminatorAtAddress()
    {
        // Arrange & Act
        var empty = Win32FaceName.Empty;

        // Assert
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.Length);
        fixed (char* emptyPtr = empty)
        {
            Assert.NotEqual(0, (nint)emptyPtr);
            Assert.Equal('\0', *emptyPtr);
        }
    }

    [Fact]
    public unsafe void FromStringAndProjections_AsciiCyrillicAndLargeStrings_PopulatePropertiesSlicesPinningAndArrays()
    {
        // Arrange
        var largeText = new string('W', 280);

        // Act
        var font = Win32FaceName.FromString("Consolas");
        var cyrillic = Win32FaceName.FromString("Привет");
        var large = LargeUtf16Path.FromString(largeText);

        // Assert
        Assert.Equal(8, font.Length);
        Assert.False(font.IsEmpty);
        Assert.True(font.IsAscii);
        Assert.True(font.IsValidUtf16);
        Assert.Equal('C', font[0]);
        Assert.Equal("Consolas", font.ToString());
        Assert.Equal("Consolas", font.ToUtf8String().ToString());
        Assert.Equal(8, font.AsReadOnlySpan().Length);
        Assert.Equal(3, font.AsReadOnlySpan(5).Length);
        Assert.Equal(5, font.AsReadOnlySpan(3, 5).Length);
        Assert.Equal(8, font.AsReadOnlyView().Length);
        Assert.Equal("solas", font.AsReadOnlyView(3, 5).ToString());
        Assert.Equal("las", font.AsReadOnlyView(5).ToString());
        Assert.Equal("Consolas".ToCharArray(), font.ToArray());
        fixed (char* ptr = font)
        {
            Assert.Equal('C', ptr[0]);
            Assert.Equal('s', ptr[7]);
            Assert.Equal('\0', ptr[8]);
        }

        Assert.Equal(6, cyrillic.Length);
        Assert.False(cyrillic.IsAscii);
        Assert.True(cyrillic.IsValidUtf16);
        Assert.Equal(280, large.Length);
        Assert.Equal(largeText, large.ToString());
    }

    [Fact]
    public void CopyToAndTryCopyTo_CharSpanAndUtf16StringView_CopyCharsAndRejectShortDestination()
    {
        // Arrange
        var font = Win32FaceName.FromString("Consolas");
        var charArrayCopy = new char[8];
        Span<char> viewBuf = stackalloc char[8];
        var dstView = Utf16StringView.FromUtf16Span(viewBuf);

        // Act
        font.CopyTo(charArrayCopy);
        var arrayTryOk = font.TryCopyTo(charArrayCopy);
        var shortSpanTryOk = font.TryCopyTo(viewBuf[..3]);
        var shortViewTryOk = font.TryCopyTo(dstView.Slice(0, 3));
        font.CopyTo(dstView);

        // Assert
        Assert.Equal("Consolas".ToCharArray(), charArrayCopy);
        Assert.True(arrayTryOk);
        Assert.False(shortSpanTryOk);
        Assert.False(shortViewTryOk);
        Assert.Equal("Consolas", dstView.ToString());
    }

    [Fact]
    public void EqualityComparisonAndSorting_ReadOnlyAndMutableStrings_IgnoreTrailingCharsPastNull()
    {
        // Arrange
        var font = Win32FaceName.FromString("Consolas");
        var sameFromUtf8 = Win32FaceName.FromUtf8Span("Consolas\0ignored"u8);
        var alpha = Win32FaceName.FromString("Arial");
        var beta = Win32FaceName.FromString("Segoe UI");
        Win32FaceName[] sorted = [beta, font, Win32FaceName.Empty, alpha];
        var mutA = MutableWideLabel.FromString("LongerInitialWideLabel");
        mutA.SetString("Hero");
        var mutB = MutableWideLabel.FromString("Hero");
        var mutC = MutableWideLabel.FromString("Zero");

        // Act
        Array.Sort(sorted);

        // Assert
        Assert.Equal(8, sameFromUtf8.Length);
        Assert.True(font == sameFromUtf8);
        Assert.False(font != sameFromUtf8);
        Assert.True(font.Equals((object)sameFromUtf8));
        Assert.False(font.Equals((object)"not a struct"));
        Assert.True(font == "Consolas");
        Assert.True("Consolas" == font);
        Assert.True(font != (string?)null);
        Assert.True((string?)null != font);
        Assert.True(font == "Consolas".AsSpan());
        Assert.True("Consolas".AsSpan() == font);
        Assert.True(font != "Other".AsSpan());
        Assert.True("Other".AsSpan() != font);
        Assert.True(font.Equals(sameFromUtf8.AsReadOnlyView()));
        Assert.True(font.Equals("CONSOLAS", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, font.CompareTo(sameFromUtf8.AsReadOnlyView()));
        Assert.Equal(0, font.CompareTo("CONSOLAS", StringComparison.OrdinalIgnoreCase));
        Assert.True(font.CompareTo((object?)null) > 0);
        Assert.Equal(0, font.CompareTo((object)sameFromUtf8));
        Assert.Equal(sameFromUtf8.GetHashCode(), font.GetHashCode());
        Assert.True(alpha < font);
        Assert.True(beta > font);
        Assert.True(alpha <= font);
        Assert.True(beta >= font);
        Assert.Equal(["", "Arial", "Consolas", "Segoe UI"], sorted.Select(static x => x.ToString()));
        Assert.True(mutA == mutB);
        Assert.True(mutA.Equals(in mutB));
        Assert.Equal(mutB.GetHashCode(), mutA.GetHashCode());
        Assert.True(mutA < mutC);
    }

    [Fact]
    public void CompareTo_IncompatibleBoxedObject_ThrowsArgumentException()
    {
        // Arrange
        var font = Win32FaceName.FromString("Consolas");

        // Act & Assert
        Assert.Throws<ArgumentException>(() => font.CompareTo((object)42));
    }

    [Fact]
    public void PointerAndCStringFactories_Utf16AndCrossEncodingUtf8Sources_CreateExpectedStrings()
    {
        // Arrange
        using var nativeUtf16 = NativeUtf16CString.FromString("Tahoma");
        using var nativeUtf8 = NativeUtf8CString.FromString("Verdana");

        // Act
        var fromPtr = Win32FaceName.FromPointer(nativeUtf16.Pointer);
        var fromPtrLen = Win32FaceName.FromPointerLength(nativeUtf16.Pointer, 4);
        var fromUtf16CStr = Win32FaceName.FromUtf16CString(nativeUtf16.AsCString());
        var fromUtf8CStr = Win32FaceName.FromUtf8CString(nativeUtf8.AsCString());
        var fromPtrTrunc = TinyUtf16Tag.FromPointerTruncated(nativeUtf16.Pointer);
        var fromPtrLenTrunc = TinyUtf16Tag.FromPointerLengthTruncated(nativeUtf16.Pointer, 6);
        var fromUtf16CStrTrunc = TinyUtf16Tag.FromUtf16CStringTruncated(nativeUtf16.AsCString());

        // Assert
        Assert.Equal("Tahoma", fromPtr.ToString());
        Assert.Equal("Taho", fromPtrLen.ToString());
        Assert.Equal("Tahoma", fromUtf16CStr.ToString());
        Assert.Equal("Verdana", fromUtf8CStr.ToString());
        Assert.Equal("Taho", fromPtrTrunc.ToString());
        Assert.Equal("Taho", fromPtrLenTrunc.ToString());
        Assert.Equal("Taho", fromUtf16CStrTrunc.ToString());
    }

    [Fact]
    public unsafe void InPlaceOutFactories_OverDirtyMemoryAndAllInputKinds_ZeroTrailingBytesAndCopyText()
    {
        // Arrange
        Span<byte> dirty = stackalloc byte[Unsafe.SizeOf<LargeUtf16Path>()];
        dirty.Fill(0xCC);
        ref var inPlace = ref Unsafe.As<byte, LargeUtf16Path>(ref MemoryMarshal.GetReference(dirty));
        using var nativeUtf16 = NativeUtf16CString.FromString("SegoeUI");
        using var nativeUtf8 = NativeUtf8CString.FromString("VerdanaFont");

        // Act
        LargeUtf16Path.FromString("Consolas\0ignored", out inPlace);
        var zeroedTail = MemoryMarshal.AsBytes(MemoryMarshal.CreateReadOnlySpan(in inPlace, 1))[16..].ToArray();
        LargeUtf16Path.FromString(null, out var nullInPlace);
        Win32FaceName.FromUtf16Span("Arial\0tail".AsSpan(), out var fromUtf16);
        Win32FaceName.FromUtf8Span("Tahoma\0tail"u8, out var fromUtf8);
        Win32FaceName.FromPointer(nativeUtf16.Pointer, out var fromPtr);
        Win32FaceName.FromPointerLength(nativeUtf16.Pointer, 5, out var fromPtrLen);
        Win32FaceName.FromUtf16CString(nativeUtf16.AsCString(), out var fromUtf16CStr);
        Win32FaceName.FromUtf8CString(nativeUtf8.AsCString(), out var fromUtf8CStr);
        TinyUtf16Tag.FromStringTruncated("A🚀🎯", out var truncStr);
        TinyUtf16Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan(), out var truncUtf16);
        TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8, out var truncUtf8);
        TinyUtf16Tag.FromPointerTruncated(nativeUtf16.Pointer, out var truncPtr);
        TinyUtf16Tag.FromPointerLengthTruncated(nativeUtf16.Pointer, 7, out var truncPtrLen);
        TinyUtf16Tag.FromUtf16CStringTruncated(nativeUtf16.AsCString(), out var truncUtf16CStr);
        TinyUtf16Tag.FromUtf8CStringTruncated(nativeUtf8.AsCString(), out var truncUtf8CStr);

        // Assert
        Assert.Equal(8, inPlace.Length);
        Assert.Equal("Consolas", inPlace.ToString());
        Assert.All(zeroedTail, static b => Assert.Equal((byte)0, b));
        Assert.True(nullInPlace.IsEmpty);
        Assert.Equal("Arial", fromUtf16.ToString());
        Assert.Equal("Tahoma", fromUtf8.ToString());
        Assert.Equal("SegoeUI", fromPtr.ToString());
        Assert.Equal("Segoe", fromPtrLen.ToString());
        Assert.Equal("SegoeUI", fromUtf16CStr.ToString());
        Assert.Equal("VerdanaFont", fromUtf8CStr.ToString());
        Assert.Equal("A🚀", truncStr.ToString());
        Assert.Equal("A🚀", truncUtf16.ToString());
        Assert.Equal("A🚀", truncUtf8.ToString());
        Assert.Equal("Sego", truncPtr.ToString());
        Assert.Equal("Sego", truncPtrLen.ToString());
        Assert.Equal("Sego", truncUtf16CStr.ToString());
        Assert.Equal("Verd", truncUtf8CStr.ToString());
    }

    [Fact]
    public void NullOverflowInvalidUtf8AndUnpairedSurrogates_FactoriesAndTryFrom_BehaveConsistently()
    {
        // Arrange & Act
        var nullFromStr = TinyUtf16Tag.FromString(null);
        var nullFromTrunc = TinyUtf16Tag.FromStringTruncated(null);
        var tryNullOk = TinyUtf16Tag.TryFromString(null, out var nullRes);
        var tryUtf16FitOk = TinyUtf16Tag.TryFromUtf16Span("1234", out var okUtf16);
        var tryUtf8Overflow = TinyUtf16Tag.TryFromUtf8Span("12345"u8, out _);
        var tryUtf8FitOk = TinyUtf16Tag.TryFromUtf8Span("1234"u8, out var okUtf8);
        var replaced = TinyUtf16Tag.FromUtf8Span([0x41, 0xFF]);
        var rawBroken = TinyUtf16Tag.FromUtf16Span(['A', '\uD83D']);

        // Assert
        Assert.True(nullFromStr.IsEmpty);
        Assert.True(nullFromTrunc.IsEmpty);
        Assert.True(tryNullOk);
        Assert.True(nullRes.IsEmpty);
        Assert.True(tryUtf16FitOk);
        Assert.Equal("1234", okUtf16.ToString());
        Assert.False(tryUtf8Overflow);
        Assert.True(tryUtf8FitOk);
        Assert.Equal("1234", okUtf8.ToString());
        Assert.True(replaced.IsValidUtf16);
        Assert.Equal("A\uFFFD", replaced.ToString());
        Assert.Equal(2, rawBroken.Length);
        Assert.False(rawBroken.IsValidUtf16);
        Assert.Throws<ArgumentException>(() => _ = TinyUtf16Tag.FromString("12345"));
        Assert.Throws<ArgumentException>(() => _ = TinyUtf16Tag.FromUtf8Span("12345"u8));
    }

    [Fact]
    public void BoundedNullWindow_OversizedCjkUtf8AndUtf16Spans_AcceptNullWithinMaxCharLengthAndRejectBeyond()
    {
        // Arrange
        var longCjkUtf8 = Encoding.UTF8.GetBytes(new string('\u4E00', 1024));
        var longChars = new char[4096];
        Array.Fill(longChars, 'W');

        // Act & Assert
        Assert.False(TinyUtf16Tag.TryFromUtf8Span(longCjkUtf8, out _));
        Assert.Throws<ArgumentException>(() => TinyUtf16Tag.FromUtf8Span(longCjkUtf8, out _));

        longCjkUtf8[12] = 0;
        Assert.True(TinyUtf16Tag.TryFromUtf8Span(longCjkUtf8, out var cjkFit));
        Assert.Equal(4, cjkFit.Length);
        TinyUtf16Tag.FromUtf8Span(longCjkUtf8, out var cjkOut);
        Assert.Equal(cjkFit, cjkOut);

        Assert.False(TinyUtf16Tag.TryFromUtf16Span(longChars, out _));
        Assert.Throws<ArgumentException>(() => TinyUtf16Tag.FromUtf16Span(longChars, out _));

        longChars[TinyUtf16Tag.MaxCharLength] = '\0';
        Assert.True(TinyUtf16Tag.TryFromUtf16Span(longChars, out var charFit));
        Assert.Equal(TinyUtf16Tag.MaxCharLength, charFit.Length);
    }

    [Fact]
    public void TruncatedFactories_SurrogatePairEmoji_TruncateWithoutSplittingSurrogatePair()
    {
        // Arrange
        using var nativeLongUtf8 = NativeUtf8CString.FromString("A🚀🎯");

        // Act
        var truncFromString = TinyUtf16Tag.FromStringTruncated("A🚀🎯");
        var truncFromChars = TinyUtf16Tag.FromUtf16SpanTruncated("A🚀🎯".AsSpan());
        var truncFromUtf8 = TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        var truncFromNativeUtf8 = TinyUtf16Tag.FromUtf8CStringTruncated(nativeLongUtf8.AsCString());

        // Assert
        Assert.Equal(3, truncFromString.Length);
        Assert.True(truncFromString.IsValidUtf16);
        Assert.Equal("A🚀", truncFromString.ToString());
        Assert.Equal(3, truncFromChars.Length);
        Assert.True(truncFromChars.IsValidUtf16);
        Assert.Equal("A🚀", truncFromChars.ToString());
        Assert.Equal(3, truncFromUtf8.Length);
        Assert.True(truncFromUtf8.IsValidUtf16);
        Assert.Equal("A🚀", truncFromUtf8.ToString());
        Assert.Equal("A🚀", truncFromNativeUtf8.ToString());
    }

    [Fact]
    public void Enumerators_RunesCharsAndLines_IterateWideContent()
    {
        // Arrange
        var emojiTag = TinyUtf16Tag.FromUtf8SpanTruncated("A🚀🎯"u8);
        var label = MutableWideLabel.FromString("FirstLine\r\nSecondLine");
        var foreachRunes = new List<Rune>();
        var explicitRunes = new List<Rune>();
        var charCount = 0;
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

        foreach (var _ in label.EnumerateChars())
        {
            charCount++;
        }

        foreach (var _ in label.EnumerateLines())
        {
            lineCount++;
        }

        // Assert
        Assert.Equal(2, foreachRunes.Count);
        Assert.Equal(foreachRunes, explicitRunes);
        Assert.Equal(21, charCount);
        Assert.Equal(2, lineCount);
    }

    [Fact]
    public void ParsingAndFormatting_ParsableAndFormattableInterfaces_RoundTripInUtf16AndUtf8()
    {
        // Arrange
        var font = Win32FaceName.FromString("Consolas");
        var cyrillic = Win32FaceName.FromString("Привет");
        var nested = NativeUtf16CStringInterop.LogFont.FaceName32.FromString("Cascadia");
        Span<char> charOut = stackalloc char[64];
        Span<byte> utf8Out = stackalloc byte[64];

        // Act
        var parsedSpan = ParseGeneric<Win32FaceName>("Calibri");
        var parsedStr = ParseStringGeneric<Win32FaceName>("Tahoma");
        var tryNullStr = TryParseStringGeneric<TinyUtf16Tag>(null, out _);
        var tryUtf8Ok = TryParseUtf8Generic<Win32FaceName>("Courier"u8, out var parsedUtf8);
        var tryUtf8TooLong = TryParseUtf8Generic<TinyUtf16Tag>("TooLongFont"u8, out _);
        var charWriteOk = MemoryExtensions.TryWrite(charOut, CultureInfo.InvariantCulture, $"{nested}:{font}", out var charsWritten);
        var utf8WriteOk = Utf8.TryWrite(utf8Out, CultureInfo.InvariantCulture, $"{nested}:{cyrillic}", out var bytesWritten);

        // Assert
        Assert.Equal("Calibri", parsedSpan.ToString());
        Assert.Equal("Tahoma", parsedStr.ToString());
        Assert.False(tryNullStr);
        Assert.True(tryUtf8Ok);
        Assert.Equal("Courier", parsedUtf8.ToString());
        Assert.False(tryUtf8TooLong);
        Assert.True(charWriteOk);
        Assert.Equal("Cascadia:Consolas", charOut[..charsWritten].ToString());
        Assert.True(utf8WriteOk);
        Assert.Equal("Cascadia:Привет", Encoding.UTF8.GetString(utf8Out[..bytesWritten]));
        Assert.Throws<ArgumentNullException>(() => _ = ParseStringGeneric<TinyUtf16Tag>(null!));
    }

    [Fact]
    public void MutableIndexer_DirectWriteAndBounds_AllowsBufferAccessAndProtectsFinalNullSlot()
    {
        // Arrange
        var direct = MutableWideLabel.Empty;
        var single = SingleCharUtf16Tag.FromString(null);

        // Act
        direct[0] = 'O';
        direct[1] = 'K';

        // Assert
        Assert.Equal("OK", direct.ToString());
        Assert.Equal('\0', direct[MutableWideLabel.MaxCharLength - 1]);
        Assert.True(single.IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => _ = direct[MutableWideLabel.MaxCharLength]);
        Assert.Throws<IndexOutOfRangeException>(() => _ = single[0]);
    }

    [Fact]
    public void MutableSetTrySetAndViews_NullSlicesAndScratchUtf8Overflow_PreservePriorContentOnFailure()
    {
        // Arrange
        var label = MutableWideLabel.FromString("FirstLine\r\nSecondLine");
        var direct = MutableWideLabel.FromString("Initial");
        var charList = InlineList<char, InlineBuffer32<char>>.FromSpan("SharpFFI");
        var genBuilder = InlineBuilder32<char>.FromSpan("WideView");
        var utf8Fits40Bytes20Chars = Encoding.UTF8.GetBytes(new string('Я', 20));
        var utf8Overflows64Bytes32Chars = Encoding.UTF8.GetBytes(new string('Я', 32));

        // Act & Assert
        direct.SetString(null);
        Assert.True(direct.IsEmpty);

        direct.SetString("SliceWide");
        Assert.Equal("ice", direct.AsView(2, 3).ToString());
        Assert.Equal("Wide", direct.AsView(5).ToString());
        Assert.Equal("Wide", direct.AsSpan(5).ToString());
        Assert.Equal("li", direct.AsSpan(1, 2).ToString());
        Assert.True(direct.TrySetString(null));
        Assert.True(direct.IsEmpty);

        direct.SetString("BeforeTruncNull");
        direct.SetStringTruncated(null);
        Assert.True(direct.IsEmpty);

        label[0] = 'f';
        Assert.StartsWith("firstLine", label.ToString(), StringComparison.Ordinal);

        var view = label.AsView();
        "Title".AsSpan().CopyTo(view.Span);
        Assert.StartsWith("TitleLine", label.ToString(), StringComparison.Ordinal);

        label.SetString("Header");
        Assert.False(label.TrySetString(new string('X', 40)));
        Assert.Equal("Header", label.ToString());
        Assert.Throws<ArgumentException>(() => label.SetUtf16Span(new string('Y', 40)));
        Assert.Equal("Header", label.ToString());

        label.SetStringTruncated(new string('W', 40));
        Assert.Equal(MutableWideLabel.MaxCharLength, label.Length);

        label.SetString("Preserved");
        Assert.False(label.TrySetUtf8Span(utf8Overflows64Bytes32Chars));
        Assert.Equal("Preserved", label.ToString());
        Assert.Throws<ArgumentException>(() => label.SetUtf8Span(utf8Overflows64Bytes32Chars));
        Assert.Equal("Preserved", label.ToString());
        Assert.True(label.TrySetUtf8Span(utf8Fits40Bytes20Chars));
        Assert.Equal(20, label.Length);
        label.Clear();
        Assert.True(label.IsEmpty);

        charList.AsUtf16View().Span[0] = 's';
        genBuilder.AsUtf16View()[0] = 'w';
        Assert.Equal("sharpFFI", charList.AsReadOnlyUtf16View().ToString());
        Assert.Equal("wideView", genBuilder.AsReadOnlyUtf16View().ToString());
    }

    [Fact]
    public void InterpolatedTryWrite_WithinCapacityAndOnOverflow_FormatsOrClearsBuffer()
    {
        // Arrange
        var label = MutableWideLabel.FromString("A");

        // Act
        var writeOk = label.TryWrite(CultureInfo.InvariantCulture, $"Slot_{7}_{"Wide"}", out var written);
        var writtenText = label.ToString();
        var writtenLength = label.Length;
        var overflowOk = label.TryWrite($"{new string('Z', 50)}", out var failedWritten);

        // Assert
        Assert.True(writeOk);
        Assert.Equal(11, written);
        Assert.Equal(11, writtenLength);
        Assert.Equal("Slot_7_Wide", writtenText);
        Assert.False(overflowOk);
        Assert.Equal(0, failedWritten);
        Assert.True(label.IsEmpty);
    }
}

internal static partial class NativeUtf16CStringInterop
{
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial Win32FaceName MockGetFontName(MutableWideLabel label, LogFont.FaceName32 face);

    internal partial struct LogFont
    {
        [InlineUtf16CString(32)]
        public readonly partial struct FaceName32;
    }
}
