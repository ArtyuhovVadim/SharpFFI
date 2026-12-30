using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Helpers;

public sealed class Utf8AndUtf16HelpersTests
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int StackLen, int HeapLen, int Utf16Len) RunScopedBrokenTranscode(string slicedSurrogate, ReadOnlySpan<byte> malformedUtf8)
    {
        using var scopedStack = Utf8ScopedCString.FromString(slicedSurrogate, stackalloc byte[16]);
        using var scopedHeap = Utf8ScopedCString.FromString(slicedSurrogate);
        using var scopedUtf16Heap = Utf16ScopedCString.FromUtf8Span(malformedUtf8);
        return (scopedStack.Length, scopedHeap.Length, scopedUtf16Heap.Length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int RunNativeBrokenTranscode(string slicedSurrogate)
    {
        using var native = NativeUtf8CString.FromString(slicedSurrogate);
        return native.Length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int Utf8Len, int Utf16Len) RunLargeScopedBrokenTranscode(string largeBrokenUtf16, ReadOnlySpan<byte> largeMalformedUtf8)
    {
        using var scopedUtf8 = Utf8ScopedCString.FromString(largeBrokenUtf16);
        using var scopedUtf16 = Utf16ScopedCString.FromUtf8Span(largeMalformedUtf8);
        return (scopedUtf8.Length, scopedUtf16.Length);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (int BytesCount, int CharsCount) CountBrokenLengthsDirect(ReadOnlySpan<char> brokenChars, ReadOnlySpan<byte> brokenBytes) => (
        Utf8TranscodeHelper.GetUtf8ByteCount(brokenChars),
        Utf8TranscodeHelper.GetUtf16CharCount(brokenBytes));

    private static string[] CollectBclLines(string text)
    {
        var list = new List<string>();
        foreach (var line in text.AsSpan().EnumerateLines())
        {
            list.Add(line.ToString());
        }

        return list.ToArray();
    }

    private static string[] CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView view)
    {
        var list = new List<string>();
        foreach (var line in view.EnumerateLines())
        {
            list.Add(line.ToString());
        }

        return list.ToArray();
    }

    private static string[] CollectMutableUtf8Lines(Utf8StringView view)
    {
        var list = new List<string>();
        foreach (var line in view.EnumerateLines())
        {
            list.Add(line.ToString());
        }

        return list.ToArray();
    }

    private static string[] CollectHelperSplitLines(ReadOnlySpan<byte> utf8)
    {
        var lines = new List<string>();
        var pos = 0;
        while (true)
        {
            var remaining = utf8[pos..];
            var rel = Utf8LineHelper.FindNextLineBreak(ref MemoryMarshal.GetReference(remaining), remaining.Length, out var stride);
            if (rel < 0)
            {
                lines.Add(Encoding.UTF8.GetString(remaining));
                return lines.ToArray();
            }

            lines.Add(Encoding.UTF8.GetString(remaining[..rel]));
            pos += rel + stride;
        }
    }

    [Fact]
    public void Utf8TranscodeHelper_TranscodeScratchBothDirections_HandlesShortLongMixedAsciiUnicodeAndInvalidSequences()
    {
        // Arrange
        Span<byte> utf8Scratch = stackalloc byte[128];
        Span<char> utf16Scratch = stackalloc char[128];
        ReadOnlySpan<byte> malformedUtf8 = [(byte)'a', (byte)'b', (byte)'c', (byte)'d', 0xFF, (byte)'!'];

        // Act
        var wShortAscii8 = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch("ab", utf8Scratch);
        var sShortAscii8 = Encoding.UTF8.GetString(utf8Scratch[..wShortAscii8]);
        var wLongAscii8 = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch("hello_world", utf8Scratch);
        var sLongAscii8 = Encoding.UTF8.GetString(utf8Scratch[..wLongAscii8]);
        var wMixed8 = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch("abcdПривет🚀\uD83D", utf8Scratch);
        var sMixed8 = Encoding.UTF8.GetString(utf8Scratch[..wMixed8]);
        var wShortUni8 = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch("aЯ", utf8Scratch);
        var sShortUni8 = Encoding.UTF8.GetString(utf8Scratch[..wShortUni8]);
        var wLeadUni8 = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch("Привет", utf8Scratch);
        var sLeadUni8 = Encoding.UTF8.GetString(utf8Scratch[..wLeadUni8]);

        var wShortAscii16 = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch("xy"u8, utf16Scratch);
        var sShortAscii16 = utf16Scratch[..wShortAscii16].ToString();
        var wLongAscii16 = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch("fast_ascii"u8, utf16Scratch);
        var sLongAscii16 = utf16Scratch[..wLongAscii16].ToString();
        var wMixed16 = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch(malformedUtf8, utf16Scratch);
        var sMixed16 = utf16Scratch[..wMixed16].ToString();
        var wShortUni16 = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch("Я"u8, utf16Scratch);
        var sShortUni16 = utf16Scratch[..wShortUni16].ToString();
        var wLeadUni16 = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch("Привет"u8, utf16Scratch);
        var sLeadUni16 = utf16Scratch[..wLeadUni16].ToString();

        // Assert
        Assert.Equal("ab", sShortAscii8);
        Assert.Equal("hello_world", sLongAscii8);
        Assert.Equal("abcdПривет🚀\uFFFD", sMixed8);
        Assert.Equal("aЯ", sShortUni8);
        Assert.Equal("Привет", sLeadUni8);

        Assert.Equal("xy", sShortAscii16);
        Assert.Equal("fast_ascii", sLongAscii16);
        Assert.Equal("abcd\uFFFD!", sMixed16);
        Assert.Equal("Я", sShortUni16);
        Assert.Equal("Привет", sLeadUni16);
    }

    [Fact]
    public void Utf8TranscodeHelper_GetByteAndCharCounts_MatchUtf8ReplacementCountsWithZeroGcAllocations()
    {
        // Arrange
        var validLongUtf16 = new string('Я', 300) + "🚀";
        var validLongUtf8 = Encoding.UTF8.GetBytes(validLongUtf16);
        var brokenLeadUtf16 = "\uD800" + new string('A', 300);
        var brokenMidUtf16 = new string('A', 130) + "\uD800" + new string('Я', 80) + "\uDC00" + new string('Z', 150) + "\uD83D";

        var brokenLeadUtf8 = new byte[300];
        Array.Fill(brokenLeadUtf8, (byte)'a');
        brokenLeadUtf8[0] = 0xFF;
        brokenLeadUtf8[150] = 0xFE;
        brokenLeadUtf8[299] = 0xC2;

        var brokenMidUtf8 = new byte[600];
        Array.Fill(brokenMidUtf8, (byte)'x');
        brokenMidUtf8[10] = 0xD0;
        brokenMidUtf8[11] = 0x9F;
        brokenMidUtf8[255] = 0xE2;
        brokenMidUtf8[256] = 0x80;
        brokenMidUtf8[599] = 0xC2;

        for (var i = 0; i < 16; i++)
        {
            _ = CountBrokenLengthsDirect(brokenMidUtf16, brokenMidUtf8);
        }

        // Act
        var empty8 = Utf8TranscodeHelper.GetUtf8ByteCount(ReadOnlySpan<char>.Empty);
        var ascii8 = Utf8TranscodeHelper.GetUtf8ByteCount("ascii_only");
        var shortUni8 = Utf8TranscodeHelper.GetUtf8ByteCount("Привет");
        var longUni8 = Utf8TranscodeHelper.GetUtf8ByteCount(validLongUtf16);
        var brokenLead8 = Utf8TranscodeHelper.GetUtf8ByteCount(brokenLeadUtf16);

        var empty16 = Utf8TranscodeHelper.GetUtf16CharCount(ReadOnlySpan<byte>.Empty);
        var ascii16 = Utf8TranscodeHelper.GetUtf16CharCount("ascii_only"u8);
        var longUni16 = Utf8TranscodeHelper.GetUtf16CharCount(validLongUtf8);
        var brokenLead16 = Utf8TranscodeHelper.GetUtf16CharCount(brokenLeadUtf8);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var (brokenMid8Count, brokenMid16Count) = CountBrokenLengthsDirect(brokenMidUtf16, brokenMidUtf8);
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        // Assert
        Assert.Equal(0, empty8);
        Assert.Equal(10, ascii8);
        Assert.Equal(12, shortUni8);
        Assert.Equal(validLongUtf8.Length, longUni8);
        Assert.Equal(Encoding.UTF8.GetByteCount(brokenLeadUtf16), brokenLead8);
        Assert.Equal(Encoding.UTF8.GetByteCount(brokenMidUtf16), brokenMid8Count);

        Assert.Equal(0, empty16);
        Assert.Equal(10, ascii16);
        Assert.Equal(validLongUtf16.Length, longUni16);
        Assert.Equal(Encoding.UTF8.GetCharCount(brokenLeadUtf8), brokenLead16);
        Assert.Equal(Encoding.UTF8.GetCharCount(brokenMidUtf8), brokenMid16Count);
        Assert.Equal(0L, allocated);
    }

    [Fact]
    public void BrokenSurrogateAndMalformedUtf8_ThroughCStringsAndUtf8String_AllocateZeroFallbackBuffers()
    {
        // Arrange
        const string SlicedSurrogate = "hello_world_123456789012\uD83D\0\uDE80_tail";
        const string ExpectedReplaced = "hello_world_123456789012\uFFFD";
        byte[] malformedUtf8 = [(byte)'o', (byte)'k', 0xFF, 0xE2, 0x80, (byte)'!'];

        var largeBrokenUtf16 = new string('Я', 4200) + "\uD83D" + new string('z', 200);
        var largeMalformedUtf8 = new byte[4500];
        Array.Fill(largeMalformedUtf8, (byte)'a');
        largeMalformedUtf8[10] = 0xD0;
        largeMalformedUtf8[11] = 0x9F;
        largeMalformedUtf8[^2] = 0xE2;
        largeMalformedUtf8[^1] = 0x80;

        var equalCountMalformedUtf8 = new byte[300];
        Array.Fill(equalCountMalformedUtf8, (byte)'a');
        equalCountMalformedUtf8[0] = 0xFF;
        equalCountMalformedUtf8[150] = 0xFE;
        equalCountMalformedUtf8[299] = 0xC2;

        for (var i = 0; i < 32; i++)
        {
            _ = RunScopedBrokenTranscode(SlicedSurrogate, malformedUtf8);
            _ = RunNativeBrokenTranscode(SlicedSurrogate);
            _ = RunLargeScopedBrokenTranscode(largeBrokenUtf16, largeMalformedUtf8);
        }

        // Act
        var utf8Str = Utf8String.FromUtf16Span(SlicedSurrogate.AsSpan(0, 25));
        using var native16EqualCount = NativeUtf16CString.FromUtf8Span(equalCountMalformedUtf8);

        var beforeScoped = GC.GetAllocatedBytesForCurrentThread();
        var scopedLengths = RunScopedBrokenTranscode(SlicedSurrogate, malformedUtf8);
        var scopedAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeScoped;

        var beforeNative = GC.GetAllocatedBytesForCurrentThread();
        var nativeLen = RunNativeBrokenTranscode(SlicedSurrogate);
        var nativeAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeNative;

        var beforeLarge = GC.GetAllocatedBytesForCurrentThread();
        var largeLengths = RunLargeScopedBrokenTranscode(largeBrokenUtf16, largeMalformedUtf8);
        var largeAllocated = GC.GetAllocatedBytesForCurrentThread() - beforeLarge;

        // Assert
        Assert.True(utf8Str.IsValidUtf8);
        Assert.Equal(ExpectedReplaced, utf8Str.ToString());
        Assert.Equal(Encoding.UTF8.GetString(equalCountMalformedUtf8), native16EqualCount.ToString());
        Assert.Equal((27, 27, 5), scopedLengths);
        Assert.Equal(0L, scopedAllocated);
        Assert.Equal(27, nativeLen);
        Assert.True(nativeAllocated <= 48L);
        Assert.Equal((4200 * 2 + 3 + 200, 4500 - 2), largeLengths);
        Assert.Equal(0L, largeAllocated);
    }

#if !NET11_0_OR_GREATER
    [Theory]
    [InlineData(0, "", 0)]
    [InlineData(0, "abc", 0)]
    [InlineData(0, "😀🚀🔥", 0)]
    [InlineData(10, "😀🚀", 0)]
    [InlineData(5, "😀🚀", 11)]
    [InlineData(20, "😀🚀🔥xy", 0)]
    [InlineData(75, "😀🚀🔥short_gap😀🚀", 75)]
    [InlineData(80, "😀🚀🔥", 80)]
    public void Utf16ValidationHelper_IsValid_ValidInputsAcrossSimdAndScalarWindows_ReturnTrue(int prefixCount, string middle, int suffixCount)
    {
        // Arrange
        var text = string.Concat(new string('a', prefixCount), middle, new string('b', suffixCount));

        // Act
        var isValid = Utf16ValidationHelper.IsValid(text);

        // Assert
        Assert.True(isValid);
    }

    [Theory]
    [InlineData(0, new ushort[] { 0xD83D }, 0)]
    [InlineData(0, new ushort[] { 0xDE00 }, 0)]
    [InlineData(0, new ushort[] { 0xD83D, 'A' }, 0)]
    [InlineData(0, new ushort[] { 0xDE00, 0xD83D }, 0)]
    [InlineData(0, new ushort[] { 0xD83D, 0xD83D, 0xDE00 }, 0)]
    [InlineData(10, new ushort[] { 0xD83D }, 0)]
    [InlineData(5, new ushort[] { 0xD83D }, 14)]
    [InlineData(22, new ushort[] { 0xDE80, 't', 'a', 'i', 'l' }, 0)]
    [InlineData(76, new ushort[] { 0xD83D }, 0)]
    [InlineData(76, new ushort[] { 0xD83D }, 40)]
    [InlineData(76, new ushort[] { 0xDE80 }, 40)]
    [InlineData(76, new ushort[] { 0xD83D, 0xDE00, 0xD83D, 0xDE80, 0xD83D }, 40)]
    [InlineData(76, new ushort[] { 0xD83D, 0xDE00, 0xD83D, 0xDE80, 0xDE80 }, 40)]
    [InlineData(152, new ushort[] { 0xD83D, 0xDE00, 0xD83D }, 0)]
    [InlineData(152, new ushort[] { 0xD83D, 0xDE00, 0xDE80, 'e', 'n', 'd' }, 0)]
    public void Utf16ValidationHelper_IsValid_BrokenSurrogatesAcrossSimdAndScalarWindows_ReturnFalse(int prefixCount, ushort[] brokenMiddleUnits, int suffixCount)
    {
        // Arrange
        var chars = new char[prefixCount + brokenMiddleUnits.Length + suffixCount];
        chars.AsSpan(0, prefixCount).Fill('x');
        for (var i = 0; i < brokenMiddleUnits.Length; i++)
        {
            chars[prefixCount + i] = (char)brokenMiddleUnits[i];
        }

        chars.AsSpan(prefixCount + brokenMiddleUnits.Length, suffixCount).Fill('y');

        // Act
        var isValid = Utf16ValidationHelper.IsValid(chars);

        // Assert
        Assert.False(isValid);
    }
#endif

    [Fact]
    public void ReadOnlyUtf16StringView_IsValidUtf16_EmojiBurstsAndLoneSurrogates_ReturnsExpectedBoolean()
    {
        // Arrange
        var validBurst = new string('a', 40) + "🚀🚀🚀🚀🚀x🚀yz🎯!" + new string('b', 40) + "🎉";

        // Act
        var validOk = ReadOnlyUtf16StringView.FromString(validBurst).IsValidUtf16;
        var invalidTailHigh = ReadOnlyUtf16StringView.FromUtf16Span((validBurst + "\uD83D").AsSpan()).IsValidUtf16;
        var invalidLoneLow = ReadOnlyUtf16StringView.FromUtf16Span("🚀🚀\uDE80abc".AsSpan()).IsValidUtf16;
        var invalidLoneHigh = ReadOnlyUtf16StringView.FromUtf16Span("🚀🚀\uD83Dabc".AsSpan()).IsValidUtf16;

        // Assert
        Assert.True(validOk);
        Assert.False(invalidTailHigh);
        Assert.False(invalidLoneLow);
        Assert.False(invalidLoneHigh);
    }

    [Fact]
    public void Utf8ComparisonHelper_InvalidStringComparison_ThrowsArgumentException()
    {
        // Arrange
        const StringComparison InvalidComparison = (StringComparison)99;

        // Act & Assert
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.Equals("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.CompareTo("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.StartsWith("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.EndsWith("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.Contains("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.IndexOf("a"u8, "a"u8, InvalidComparison));
        Assert.Throws<ArgumentException>(static () => _ = Utf8ComparisonHelper.LastIndexOf("a"u8, "a"u8, InvalidComparison));
    }

    [Fact]
    public void Utf8ComparisonHelper_OrdinalAndCultureComparisons_MatchExpectedResults()
    {
        // Arrange
        var sample = "alpha_beta_alpha"u8;

        // Act & Assert
        Assert.True(Utf8ComparisonHelper.Equals("abc"u8, "abc"u8, StringComparison.Ordinal));
        Assert.False(Utf8ComparisonHelper.Equals("abc"u8, "ABC"u8, StringComparison.Ordinal));
        Assert.True(Utf8ComparisonHelper.CompareTo("abc"u8, "abd"u8, StringComparison.Ordinal) < 0);
        Assert.True(Utf8ComparisonHelper.StartsWith(sample, "alpha"u8, StringComparison.Ordinal));
        Assert.True(Utf8ComparisonHelper.EndsWith(sample, "alpha"u8, StringComparison.Ordinal));
        Assert.True(Utf8ComparisonHelper.Contains(sample, "beta"u8, StringComparison.Ordinal));
        Assert.Equal(0, Utf8ComparisonHelper.IndexOf(sample, "alpha"u8, StringComparison.Ordinal));
        Assert.Equal(11, Utf8ComparisonHelper.LastIndexOf(sample, "alpha"u8, StringComparison.Ordinal));

        Assert.True(Utf8ComparisonHelper.Equals("Привет"u8, "привет"u8, StringComparison.InvariantCultureIgnoreCase));
        Assert.Equal(0, Utf8ComparisonHelper.CompareTo("Привет"u8, "привет"u8, StringComparison.InvariantCultureIgnoreCase));
        Assert.True(Utf8ComparisonHelper.StartsWith("ПриветМир"u8, "привет"u8, StringComparison.InvariantCultureIgnoreCase));
        Assert.True(Utf8ComparisonHelper.EndsWith("ПриветМир"u8, "мир"u8, StringComparison.InvariantCultureIgnoreCase));
        Assert.Equal(12, Utf8ComparisonHelper.IndexOf("ПриветМир"u8, "мир"u8, StringComparison.InvariantCultureIgnoreCase));
        Assert.Equal(12, Utf8ComparisonHelper.LastIndexOf("ПриветМир"u8, "мир"u8, StringComparison.InvariantCultureIgnoreCase));
    }

    [Fact]
    public void Utf8ComparisonHelper_EqualsAndCompareToOrdinalIgnoreCase_HandleKebabHeadersUnicodeBacktrackingAndPooledLengths()
    {
        // Arrange
        var hdrLower = "x-amz-server-side-encryption-customer-algorithm"u8;
        var hdrMixed = "X-Amz-Server-Side-Encryption-Customer-Algorithm"u8;
        var hdrOther = "X-Amz-Server-Side-Encryption-Customer-Key"u8;
        var longLower = Encoding.UTF8.GetBytes(new string('a', 270) + "-привет");
        var longUpper = Encoding.UTF8.GetBytes(new string('A', 270) + "-ПРИВЕТ");

        // Act & Assert
        Assert.True(Utf8ComparisonHelper.Equals(hdrLower, hdrMixed, StringComparison.OrdinalIgnoreCase));
        Assert.True(Utf8ComparisonHelper.Equals("aB__tail"u8, "Ab__TAIL"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(Utf8ComparisonHelper.Equals(hdrLower, hdrOther, StringComparison.OrdinalIgnoreCase));
        Assert.False(Utf8ComparisonHelper.Equals("abc"u8, "abЯ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(Utf8ComparisonHelper.Equals("abc"u8, "abcd"u8, StringComparison.OrdinalIgnoreCase));
        Assert.False(Utf8ComparisonHelper.Equals("привет"u8, "привет!"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(Utf8ComparisonHelper.Equals("x-header-привет"u8, "X-HEADER-ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.True(Utf8ComparisonHelper.Equals(longLower, longUpper, StringComparison.OrdinalIgnoreCase));

        Assert.Equal(0, Utf8ComparisonHelper.CompareTo(hdrLower, hdrMixed, StringComparison.OrdinalIgnoreCase));
        Assert.True(Utf8ComparisonHelper.CompareTo(hdrLower, hdrOther, StringComparison.OrdinalIgnoreCase) < 0);
        Assert.True(Utf8ComparisonHelper.CompareTo("aB_z"u8, "Ab_A"u8, StringComparison.OrdinalIgnoreCase) > 0);
        Assert.True(Utf8ComparisonHelper.CompareTo("abc"u8, "abcd"u8, StringComparison.OrdinalIgnoreCase) < 0);
        Assert.True(Utf8ComparisonHelper.CompareTo("привет"u8, "привет!"u8, StringComparison.OrdinalIgnoreCase) < 0);
        Assert.Equal(0, Utf8ComparisonHelper.CompareTo("x-header-привет"u8, "X-HEADER-ПРИВЕТ"u8, StringComparison.OrdinalIgnoreCase));
        Assert.Equal(0, Utf8ComparisonHelper.CompareTo(longLower, longUpper, StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Utf8ComparisonHelper_AffixesAndSearchOrdinalIgnoreCase_HandleAsciiUnicodeEmojiAndLongPooledBuffers()
    {
        // Arrange
        var longPrefixAndUnicodeTail = Encoding.UTF8.GetBytes(new string('Я', 320) + "🚀Финал");
        var unicodeSuffix = "финал"u8;
        var unicodePrefix = Encoding.UTF8.GetBytes(new string('я', 270));
        var emojiSearchDoc = "ab_abx_🚀_Привет_abz_ПРИВЕТ_end"u8;

        // Act
        var startsEmpty = Utf8ComparisonHelper.StartsWith("abc"u8, ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase);
        var endsEmpty = Utf8ComparisonHelper.EndsWith("abc"u8, ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase);
        var startsOnEmpty = Utf8ComparisonHelper.StartsWith(ReadOnlySpan<byte>.Empty, "Я"u8, StringComparison.OrdinalIgnoreCase);
        var endsOnEmpty = Utf8ComparisonHelper.EndsWith(ReadOnlySpan<byte>.Empty, "Я"u8, StringComparison.OrdinalIgnoreCase);
        var startsAscii = Utf8ComparisonHelper.StartsWith("HelloWorld"u8, "hello"u8, StringComparison.OrdinalIgnoreCase);
        var endsAscii = Utf8ComparisonHelper.EndsWith("HelloWorld"u8, "WORLD"u8, StringComparison.OrdinalIgnoreCase);
        var startsLongUni = Utf8ComparisonHelper.StartsWith(longPrefixAndUnicodeTail, unicodePrefix, StringComparison.OrdinalIgnoreCase);
        var endsLongUni = Utf8ComparisonHelper.EndsWith(longPrefixAndUnicodeTail, unicodeSuffix, StringComparison.OrdinalIgnoreCase);

        var idxEmpty = Utf8ComparisonHelper.IndexOf(emojiSearchDoc, ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase);
        var lastIdxEmpty = Utf8ComparisonHelper.LastIndexOf(emojiSearchDoc, ReadOnlySpan<byte>.Empty, StringComparison.OrdinalIgnoreCase);
        var idxTooLong = Utf8ComparisonHelper.IndexOf("ab"u8, "abcd"u8, StringComparison.OrdinalIgnoreCase);
        var lastIdxTooLong = Utf8ComparisonHelper.LastIndexOf("ab"u8, "abcd"u8, StringComparison.OrdinalIgnoreCase);
        var idxAsciiBacktrack = Utf8ComparisonHelper.IndexOf(emojiSearchDoc, "ABZ"u8, StringComparison.OrdinalIgnoreCase);
        var idxNonLetterLead = Utf8ComparisonHelper.IndexOf("a-x_a-KEY"u8, "-key"u8, StringComparison.OrdinalIgnoreCase);
        var lastIdxNonLetterLead = Utf8ComparisonHelper.LastIndexOf("a-KEY_a-x"u8, "-key"u8, StringComparison.OrdinalIgnoreCase);
        var idxAsciiMissing = Utf8ComparisonHelper.IndexOf("ab_ac"u8, "ad"u8, StringComparison.OrdinalIgnoreCase);
        var lastIdxAsciiMissing = Utf8ComparisonHelper.LastIndexOf("ab_ac"u8, "ad"u8, StringComparison.OrdinalIgnoreCase);
        var idxUnicodeAfterEmoji = Utf8ComparisonHelper.IndexOf(emojiSearchDoc, "привет"u8, StringComparison.OrdinalIgnoreCase);
        var lastIdxUnicodeAfterEmoji = Utf8ComparisonHelper.LastIndexOf(emojiSearchDoc, "привет"u8, StringComparison.OrdinalIgnoreCase);
        var idxLongPooled = Utf8ComparisonHelper.IndexOf(longPrefixAndUnicodeTail, unicodeSuffix, StringComparison.OrdinalIgnoreCase);

        // Assert
        Assert.True(startsEmpty && endsEmpty);
        Assert.False(startsOnEmpty || endsOnEmpty);
        Assert.True(startsAscii && endsAscii);
        Assert.True(startsLongUni && endsLongUni);

        Assert.Equal(0, idxEmpty);
        Assert.Equal(emojiSearchDoc.Length, lastIdxEmpty);
        Assert.Equal(-1, idxTooLong);
        Assert.Equal(-1, lastIdxTooLong);
        Assert.Equal(25, idxAsciiBacktrack);
        Assert.Equal(5, idxNonLetterLead);
        Assert.Equal(1, lastIdxNonLetterLead);
        Assert.Equal(-1, idxAsciiMissing);
        Assert.Equal(-1, lastIdxAsciiMissing);
        Assert.Equal(12, idxUnicodeAfterEmoji);
        Assert.Equal(29, lastIdxUnicodeAfterEmoji);
        Assert.Equal(320 * 2 + 4, idxLongPooled);
    }

    [Fact]
    public void Utf8WhiteSpaceHelper_SearchAndClassification_HandleAsciiUnicodeFalsePositivesAndMalformedBytes()
    {
        // Arrange
        ReadOnlySpan<byte> malformedTail = [(byte)' ', 0xC2];
        ReadOnlySpan<byte> malformedAfterSpace = [(byte)' ', 0xFF];

        // Act & Assert
        Assert.Equal(-1, Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace("©€_clean_token"u8));
        Assert.Equal(5, Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace("©€\t_after_fp"u8));
        Assert.Equal(3, Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace("abc\u2003def"u8));
        Assert.Equal(-1, Utf8WhiteSpaceHelper.IndexOfAnyWhiteSpace(malformedTail[1..]));

        Assert.True(Utf8WhiteSpaceHelper.IsWhiteSpace(ReadOnlySpan<byte>.Empty));
        Assert.True(Utf8WhiteSpaceHelper.IsWhiteSpace(" \t\r\n\u00A0\u1680\u2003\u3000"u8));
        Assert.False(Utf8WhiteSpaceHelper.IsWhiteSpace(" \u00A0x"u8));
        Assert.Equal(4, Utf8WhiteSpaceHelper.IndexOfAnyExceptWhiteSpace(" \u00A0\tZ"u8));
        Assert.Equal(3, Utf8WhiteSpaceHelper.IndexOfAnyExceptWhiteSpace(" \u00A0Я"u8));
        Assert.Equal(1, Utf8WhiteSpaceHelper.IndexOfAnyExceptWhiteSpace(malformedAfterSpace));

#if NET11_0_OR_GREATER
        Assert.Equal(-1, Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace("©€_clean"u8));
        Assert.Equal(-1, Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace("abc_clean"u8));
        Assert.Equal(3, Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace("abc ©€"u8));
        Assert.Equal(3, Utf8WhiteSpaceHelper.LastIndexOfAnyWhiteSpace("abc\u2003©€"u8));
        Assert.Equal(4, Utf8WhiteSpaceHelper.LastIndexOfAnyExceptWhiteSpace(" \u00A0ab \u2003"u8));
        Assert.True(Utf8WhiteSpaceHelper.ContainsAnyWhiteSpace("a\u00A0b"u8));
        Assert.False(Utf8WhiteSpaceHelper.ContainsAnyWhiteSpace("©€"u8));
#endif
    }

    [Theory]
    [InlineData("")]
    [InlineData("clean")]
    [InlineData(" ")]
    [InlineData("  ")]
    [InlineData(" token")]
    [InlineData("token ")]
    [InlineData(" token ")]
    [InlineData("\t\u00A0token")]
    [InlineData("token\u2003\n")]
    [InlineData(" \t\u00A0token\u2003 ")]
    [InlineData(" \t\u00A0\u2003 ")]
    public void Utf8WhiteSpaceHelper_TrimReadOnlyMutableAndTrimRange_MatchBclStringTrimming(string sample)
    {
        // Arrange
        var roBytes = Encoding.UTF8.GetBytes(sample);
        var mutStart = (byte[])roBytes.Clone();
        var mutEnd = (byte[])roBytes.Clone();
        var mutBoth = (byte[])roBytes.Clone();

        // Act
        var roStartText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.TrimStart((ReadOnlySpan<byte>)roBytes));
        var roEndText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.TrimEnd((ReadOnlySpan<byte>)roBytes));
        var roBothText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.Trim((ReadOnlySpan<byte>)roBytes));
        var mutStartText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.TrimStart(mutStart.AsSpan()));
        var mutEndText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.TrimEnd(mutEnd.AsSpan()));
        var mutBothText = Encoding.UTF8.GetString(Utf8WhiteSpaceHelper.Trim(mutBoth.AsSpan()));
        var range = Utf8WhiteSpaceHelper.TrimRange(roBytes, 0, roBytes.Length);
        var rangeText = Encoding.UTF8.GetString(roBytes.AsSpan()[range]);

        // Assert
        Assert.Equal(sample.TrimStart(), roStartText);
        Assert.Equal(sample.TrimEnd(), roEndText);
        Assert.Equal(sample.Trim(), roBothText);
        Assert.Equal(sample.TrimStart(), mutStartText);
        Assert.Equal(sample.TrimEnd(), mutEndText);
        Assert.Equal(sample.Trim(), mutBothText);
        Assert.Equal(sample.Trim(), rangeText);
    }

    [Fact]
    public void Utf8WhiteSpaceHelper_TrimRangeEmptyAndOutOfBounds_ReturnsEmptyRangeOrThrows()
    {
        // Arrange & Act
        var emptyRange = Utf8WhiteSpaceHelper.TrimRange("abcd"u8, 2, 2);

        // Assert
        Assert.Equal(2..2, emptyRange);
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8WhiteSpaceHelper.TrimRange("abc"u8, -1, 2));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8WhiteSpaceHelper.TrimRange("abc"u8, 2, 1));
        Assert.Throws<ArgumentOutOfRangeException>(static () => _ = Utf8WhiteSpaceHelper.TrimRange("abc"u8, 0, 4));
    }

    [Fact]
    public void Utf8CaseHelper_AsciiOverlappingUnicodeTurkishAndPooled_ConvertCaseAndValidateBuffers()
    {
        // Arrange
        var turkish = CultureInfo.GetCultureInfo("tr-TR");
        var german = CultureInfo.GetCultureInfo("de-DE");
        var english = CultureInfo.GetCultureInfo("en-US");
        Span<byte> dest = stackalloc byte[64];
        var longUnicodeUpper = Encoding.UTF8.GetBytes(new string('Я', 280));
        var longDest = new byte[longUnicodeUpper.Length];
        var germanExpandingUtf8 = Encoding.UTF8.GetBytes(new string('\u00DF', 100) + new string('я', 30));
        var germanDest = new byte[270];

        // Act & Assert
        Assert.Throws<ArgumentNullException>(static () => _ = Utf8CaseHelper.ToLower("a"u8, Span<byte>.Empty, null));
        Assert.Throws<ArgumentNullException>(static () => _ = Utf8CaseHelper.ToUpper("a"u8, Span<byte>.Empty, null));

        Assert.Equal(0, Utf8CaseHelper.ToLowerInvariant(ReadOnlySpan<byte>.Empty, dest));
        Assert.Equal(5, Utf8CaseHelper.ToLowerInvariant("HeLLo"u8, dest));
        Assert.Equal("hello", Encoding.UTF8.GetString(dest[..5]));
        Assert.Equal(5, Utf8CaseHelper.ToUpperInvariant("HeLLo"u8, dest));
        Assert.Equal("HELLO", Encoding.UTF8.GetString(dest[..5]));
        Assert.Equal(-1, Utf8CaseHelper.ToUpperInvariant("HeLLo"u8, dest[..4]));

        "AbCdEf"u8.CopyTo(dest);
        Assert.Equal(6, Utf8CaseHelper.ToUpper(dest[..6], dest[..6], english));
        Assert.Equal("ABCDEF", Encoding.UTF8.GetString(dest[..6]));
        Assert.Equal(4, Utf8CaseHelper.ToLower(dest.Slice(1, 4), dest[..5], english));
        Assert.Equal("bcde", Encoding.UTF8.GetString(dest[..4]));
        Assert.Equal(-1, Utf8CaseHelper.ToLower(dest[..5], dest[..3], english));

        var trUpperWritten = Utf8CaseHelper.ToUpper("i"u8, dest, turkish);
        Assert.Equal("İ", Encoding.UTF8.GetString(dest[..trUpperWritten]));
        var trLowerWritten = Utf8CaseHelper.ToLower("I"u8, dest, turkish);
        Assert.Equal("ı", Encoding.UTF8.GetString(dest[..trLowerWritten]));

        Assert.Equal(-1, Utf8CaseHelper.ToLowerInvariant("ПРИВЕТ"u8, Span<byte>.Empty));
        Assert.Equal(-1, Utf8CaseHelper.ToLowerInvariant("ПРИВЕТ"u8, dest[..5]));
        Assert.Equal(-1, Utf8CaseHelper.ToLowerInvariant("ПРИВЕТ"u8, dest[..10]));
        Assert.Equal(12, Utf8CaseHelper.ToLowerInvariant("ПРИВЕТ"u8, dest[..12]));
        Assert.Equal("привет", Encoding.UTF8.GetString(dest[..12]));

        Assert.Equal(-1, Utf8CaseHelper.ToLowerInvariant(longUnicodeUpper, longDest.AsSpan(0, 300)));
        Assert.Equal(-1, Utf8CaseHelper.ToUpper("iiii"u8, dest[..4], turkish));
        Assert.Equal(260, Utf8CaseHelper.ToUpper(germanExpandingUtf8, germanDest, german));
        Assert.Equal(-1, Utf8CaseHelper.ToUpper(germanExpandingUtf8, germanDest.AsSpan(0, 245), german));
        Assert.Equal(longUnicodeUpper.Length, Utf8CaseHelper.ToLowerInvariant(longUnicodeUpper, new byte[longUnicodeUpper.Length + 40]));
        Assert.Equal(longUnicodeUpper.Length, Utf8CaseHelper.ToLowerInvariant(longUnicodeUpper, longDest));
        Assert.Equal(new string('я', 280), Encoding.UTF8.GetString(longDest));

#if NET11_0_OR_GREATER
        Assert.Equal(12, Utf8CaseHelper.ToUpperOrdinal("привет"u8, dest));
        Assert.Equal("ПРИВЕТ", Encoding.UTF8.GetString(dest[..12]));
        Assert.Equal(12, Utf8CaseHelper.ToLowerOrdinal("ПРИВЕТ"u8, dest));
        Assert.Equal("привет", Encoding.UTF8.GetString(dest[..12]));
#endif
    }

    [Fact]
    public void Utf8FormatHelper_TryFormatToUtf16AndUtf8_FormatOrRejectInsufficientDestinations()
    {
        // Arrange
        Span<char> okChars = stackalloc char[8];
        Span<char> failChars = stackalloc char[2];
        Span<byte> okBytes = stackalloc byte[8];
        Span<byte> failBytes = stackalloc byte[3];

        // Act
        var ok16 = Utf8FormatHelper.TryFormatToUtf16("Я!"u8, okChars, out var cw);
        var fastFail16 = Utf8FormatHelper.TryFormatToUtf16("0123456789"u8, failChars, out var cwFastFail);
        var slowFail16 = Utf8FormatHelper.TryFormatToUtf16("abcd"u8, failChars, out var cwSlowFail);

        var ok8 = Utf8FormatHelper.TryFormatToUtf8("Я!", okBytes, out var bw);
        var fastFail8 = Utf8FormatHelper.TryFormatToUtf8("abcd", failBytes[..2], out var bwFastFail);
        var slowFail8 = Utf8FormatHelper.TryFormatToUtf8("ЯЯ", failBytes, out var bwSlowFail);

        // Assert
        Assert.True(ok16);
        Assert.Equal("Я!", okChars[..cw].ToString());
        Assert.False(fastFail16 || slowFail16);
        Assert.Equal(0, cwFastFail + cwSlowFail);

        Assert.True(ok8);
        Assert.Equal("Я!", Encoding.UTF8.GetString(okBytes[..bw]));
        Assert.False(fastFail8 || slowFail8);
        Assert.Equal(0, bwFastFail + bwSlowFail);
    }

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [InlineData("\r")]
    [InlineData("\f")]
    [InlineData("\u0085")]
    [InlineData("\u2028")]
    [InlineData("\u2029")]
    public void Utf8LineHelper_ScalarMediumAndLongSimdWindows_MatchBclEnumerateLinesForEveryUnicodeLineBreak(string lineBreak)
    {
        // Arrange
        var shortText = $"ab{lineBreak}cd{lineBreak}";
        var shortBytes = Encoding.UTF8.GetBytes(shortText);

        var vec128FpText = "©\u00A0\u2000€_" + new string('k', 8) + lineBreak + "end";
        var vec128FpBytes = Encoding.UTF8.GetBytes(vec128FpText);

        var vec256FpText = "©\u00A0\u2000€_" + new string('k', 24) + lineBreak + "end";
        var vec256FpBytes = Encoding.UTF8.GetBytes(vec256FpText);

        var vec512Doc = string.Concat(
            new string('x', 85),
            lineBreak,
            "©\u2000€_false_positives_",
            new string('y', 75),
            lineBreak,
            new string('z', 24),
            lineBreak,
            "final");
        var vec512Bytes = Encoding.UTF8.GetBytes(vec512Doc);

        // Act
        var actualShort = CollectHelperSplitLines(shortBytes);
        var actualRoShort = CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(shortBytes));
        var actualMutShort = CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(shortBytes));
        var actualVec128 = CollectHelperSplitLines(vec128FpBytes);
        var actualVec256 = CollectHelperSplitLines(vec256FpBytes);
        var actualVec512 = CollectHelperSplitLines(vec512Bytes);
        var actualMutVec512 = CollectMutableUtf8Lines(Utf8StringView.FromUtf8Span(vec512Bytes));

        // Assert
        var expectedShort = CollectBclLines(shortText);
        Assert.Equal(expectedShort, actualShort);
        Assert.Equal(expectedShort, actualRoShort);
        Assert.Equal(expectedShort, actualMutShort);
        Assert.Equal(CollectBclLines(vec128FpText), actualVec128);
        Assert.Equal(CollectBclLines(vec256FpText), actualVec256);
        var expectedVec512 = CollectBclLines(vec512Doc);
        Assert.Equal(expectedVec512, actualVec512);
        Assert.Equal(expectedVec512, actualMutVec512);
    }

    [Fact]
    public void Utf8LineHelper_Vector512BoundaryStraddleAndScalarFalsePositives_MatchBclEnumerateLines()
    {
        // Arrange
        const string ScalarFp = "a\t©\u2000€\ra\fb";
        var scalarFpBytes = Encoding.UTF8.GetBytes(ScalarFp);
        const string Vec128MatchDoc = "short1\n01234567890123456789";
        var vec128MatchBytes = Encoding.UTF8.GetBytes(Vec128MatchDoc);
        const string Vec256SkipAndMatchDoc = "012345678901234567890123456789012345\ntail\n0123456789\n012345678901234567890123456789012345";
        var vec256SkipAndMatchBytes = Encoding.UTF8.GetBytes(Vec256SkipAndMatchDoc);
        var boundary63Doc =
            "lead\nquote_”_copy_©_padding_0123456789_0123456789_0123456789_0123456789\n" +
            "©_and_”_before_lf_0123456789_0123456789\n" +
            "nel_split\u0085ls_split\u2028ps_split\u2029" +
            new string('x', 63) + "\u2028tail_end";
        var boundary63Bytes = Encoding.UTF8.GetBytes(boundary63Doc);

        // Act
        var actualShortAscii = CollectHelperSplitLines("a\nb\r\nc\rd\fe"u8);
        var actualScalarFp = CollectHelperSplitLines(scalarFpBytes);
        var actualVec128Match = CollectHelperSplitLines(vec128MatchBytes);
        var actualVec256SkipAndMatch = CollectHelperSplitLines(vec256SkipAndMatchBytes);
        var actualBoundary63 = CollectHelperSplitLines(boundary63Bytes);
        var actualViewBoundary63 = CollectReadOnlyUtf8Lines(ReadOnlyUtf8StringView.FromUtf8Span(boundary63Bytes));

        // Assert
        Assert.Equal((ReadOnlySpan<string>)["a", "b", "c", "d", "e"], actualShortAscii);
        Assert.Equal(CollectBclLines(ScalarFp), actualScalarFp);
        Assert.Equal(CollectBclLines(Vec128MatchDoc), actualVec128Match);
        Assert.Equal(CollectBclLines(Vec256SkipAndMatchDoc), actualVec256SkipAndMatch);
        Assert.Equal(CollectBclLines(boundary63Doc), actualBoundary63);
        Assert.Equal(CollectBclLines(boundary63Doc), actualViewBoundary63);
    }

    [Fact]
    public void Utf8SplitHelper_SingleSequenceAnyAndWhiteSpaceModes_RespectOptionsAndDestinationLimit()
    {
        // Arrange
        var csv = "alpha, beta, ,  , gamma , \t delta \n"u8;
        Span<Range> csvRanges = stackalloc Range[8];
        Span<Range> cappedNoRemoveRanges = stackalloc Range[2];
        Span<Range> cappedRemoveRanges = stackalloc Range[2];
        Span<Range> scratchRanges = stackalloc Range[4];
        Span<Range> wsRanges = stackalloc Range[8];
        var wsSource = "w1 w2\u00A0w3\u2003w4\u3000"u8;

        // Act
        var emptyDestCount = Utf8SplitHelper.Split(csv, Span<Range>.Empty, (byte)',', StringSplitOptions.None);
        var csvCount = Utf8SplitHelper.Split(csv, csvRanges, (byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var cappedNoRemoveCount = Utf8SplitHelper.Split("a, b, c"u8, cappedNoRemoveRanges, (byte)',', StringSplitOptions.TrimEntries);
        var cappedRemoveCount = Utf8SplitHelper.Split(", , a, b, c"u8, cappedRemoveRanges, (byte)',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        var noneModeCount = Utf8SplitHelper.Split(" whole "u8, scratchRanges, ReadOnlySpan<byte>.Empty, StringSplitOptions.TrimEntries);
        var singleSpanSepCount = Utf8SplitHelper.Split("x:y"u8, scratchRanges, ":"u8, StringSplitOptions.None);
        var seqSepCount = Utf8SplitHelper.Split("one--two--three"u8, scratchRanges, "--"u8, StringSplitOptions.None);
        var anySingleCount = Utf8SplitHelper.SplitAny("p;q"u8, scratchRanges, ";"u8, StringSplitOptions.None);
        var anyMultiCount = Utf8SplitHelper.SplitAny("p;q|r,"u8, scratchRanges, ";|,"u8, StringSplitOptions.RemoveEmptyEntries);
        var wsCount = Utf8SplitHelper.SplitAny(wsSource, wsRanges, ReadOnlySpan<byte>.Empty, StringSplitOptions.RemoveEmptyEntries);

        // Assert
        Assert.Equal(0, emptyDestCount);
        Assert.Equal(4, csvCount);
        Assert.Equal("alpha", Encoding.UTF8.GetString(csv[csvRanges[0]]));
        Assert.Equal("delta", Encoding.UTF8.GetString(csv[csvRanges[3]]));

        Assert.Equal(2, cappedNoRemoveCount);
        Assert.Equal("b, c", Encoding.UTF8.GetString("a, b, c"u8[cappedNoRemoveRanges[1]]));
        Assert.Equal(2, cappedRemoveCount);
        Assert.Equal("b, c", Encoding.UTF8.GetString(", , a, b, c"u8[cappedRemoveRanges[1]]));

        Assert.Equal(1, noneModeCount);
        Assert.Equal(2, singleSpanSepCount);
        Assert.Equal(3, seqSepCount);
        Assert.Equal(2, anySingleCount);
        Assert.Equal(3, anyMultiCount);

        Assert.Equal(4, wsCount);
        Assert.Equal("w1", Encoding.UTF8.GetString(wsSource[wsRanges[0]]));
        Assert.Equal("w2", Encoding.UTF8.GetString(wsSource[wsRanges[1]]));
        Assert.Equal("w3", Encoding.UTF8.GetString(wsSource[wsRanges[2]]));
        Assert.Equal("w4", Encoding.UTF8.GetString(wsSource[wsRanges[3]]));

        Assert.Throws<ArgumentException>(static () =>
        {
            Span<Range> dst = stackalloc Range[2];
            _ = Utf8SplitHelper.Split("a,b"u8, dst, (byte)',', (StringSplitOptions)99);
        });
    }
}
