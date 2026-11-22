using System.Buffers;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;
using Xunit;

namespace SharpFFI.Primitives.Tests;

public unsafe class Utf16StringViewExtensionsTests
{
    [Fact]
    public void GetPinnableReference_FixedStatement_WorksForAllViews()
    {
        Span<char> utf16Buffer = ['H', 'i'];
        var utf16 = Utf16StringView.FromUtf16Span(utf16Buffer);
        ReadOnlyUtf16StringView roUtf16 = utf16;

        fixed (char* pMut = utf16)
        fixed (char* pRo = roUtf16)
        {
            Assert.NotNull(pMut);
            Assert.Equal((nint)pMut, (nint)pRo);
            Assert.Equal('H', pMut[0]);
            pMut[1] = 'o';
            Assert.Equal('o', pRo[1]);
        }

        fixed (char* pEmpty1 = Utf16StringView.Empty)
        fixed (char* pEmpty2 = ReadOnlyUtf16StringView.Empty)
        {
            Assert.True(pEmpty1 is null);
            Assert.True(pEmpty2 is null);
        }

        Span<byte> utf8Buffer = [(byte)'A', (byte)'B'];
        var utf8 = Utf8StringView.FromUtf8Span(utf8Buffer);
        ReadOnlyUtf8StringView roUtf8 = utf8;

        fixed (byte* pMut8 = utf8)
        fixed (byte* pRo8 = roUtf8)
        {
            Assert.NotNull(pMut8);
            Assert.Equal((nint)pMut8, (nint)pRo8);
            Assert.Equal((byte)'A', pMut8[0]);
            pMut8[1] = (byte)'C';
            Assert.Equal((byte)'C', pRo8[1]);
        }

        fixed (byte* pEmpty3 = Utf8StringView.Empty)
        fixed (byte* pEmpty4 = ReadOnlyUtf8StringView.Empty)
        {
            Assert.True(pEmpty3 is null);
            Assert.True(pEmpty4 is null);
        }
    }

    [Fact]
    public void SearchAndContains_WorksOnReadOnlyAndMutableViews()
    {
        Span<char> buf = "  Hello, World! Hello!  ".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buf);
        ReadOnlyUtf16StringView ro = mut;

        Assert.Equal(2, ro.IndexOf('H'));
        Assert.Equal(2, mut.IndexOf('H'));
        Assert.Equal(16, ro.LastIndexOf('H'));
        Assert.Equal(16, mut.LastIndexOf('H'));

        Assert.Equal(2, ro.IndexOf("hello", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(16, mut.LastIndexOf("HELLO", StringComparison.OrdinalIgnoreCase));

        var svChars = SearchValues.Create(",!");
        Assert.Equal(7, ro.IndexOfAny(svChars));
        Assert.Equal(21, mut.LastIndexOfAny(svChars));

        var svStrings = SearchValues.Create(["World", "Mars"], StringComparison.OrdinalIgnoreCase);
        Assert.Equal(9, ro.IndexOfAny(svStrings));
        Assert.True(mut.ContainsAny(svStrings));

        Assert.Equal(2, ro.IndexOfAnyExcept(' '));
        Assert.Equal(21, mut.LastIndexOfAnyExcept(' '));

        Assert.Equal(2, ro.IndexOfAnyInRange('A', 'Z'));
        Assert.Equal(16, mut.LastIndexOfAnyInRange('A', 'Z'));
        Assert.Equal(0, ro.IndexOfAnyExceptInRange('A', 'z'));
        Assert.Equal(23, mut.LastIndexOfAnyExceptInRange('A', 'z'));

        Assert.True(ro.Contains('W'));
        Assert.True(mut.Contains("world", StringComparison.OrdinalIgnoreCase));
        Assert.True(ro.ContainsAny('W', 'Z'));
        Assert.True(mut.ContainsAny('X', 'Y', '!'));
        Assert.True(ro.ContainsAnyExcept(' '));
        Assert.True(mut.ContainsAnyInRange('0', 'z'));
        Assert.True(ro.ContainsAnyExceptInRange('a', 'z'));
        Assert.False(ro.IsWhiteSpace());
        Assert.True(ReadOnlyUtf16StringView.FromString(" \t\r\n ").IsWhiteSpace());
    }

    [Fact]
    public void TrimStartsWithEndsWithAndComparison_PreserveMutability()
    {
        Span<char> buf = "  /path/to/file.txt/  ".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buf);
        ReadOnlyUtf16StringView ro = mut;

        ReadOnlyUtf16StringView roTrimmed = ro.Trim().Trim('/');
        Utf16StringView mutTrimmed = mut.Trim().TrimStart('/').TrimEnd('/');

        Assert.Equal("path/to/file.txt", roTrimmed.ToString());
        Assert.Equal("path/to/file.txt", mutTrimmed.ToString());

        Assert.True(roTrimmed.StartsWith('p'));
        Assert.True(mutTrimmed.StartsWith("PATH", StringComparison.OrdinalIgnoreCase));
        Assert.True(roTrimmed.EndsWith('t'));
        Assert.True(mutTrimmed.EndsWith(".TXT", StringComparison.OrdinalIgnoreCase));

        Assert.True(roTrimmed.Equals("PATH/TO/FILE.TXT", StringComparison.OrdinalIgnoreCase));
        Assert.True(mutTrimmed.SequenceEqual("path/to/file.txt"));
        Assert.Equal(0, mutTrimmed.CompareTo("PATH/TO/FILE.TXT", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(8, roTrimmed.CommonPrefixLength("path/to/other"));
        Assert.Equal(2, roTrimmed.Count('/'));
        Assert.Equal(3, mutTrimmed.CountAny('/', '.'));
        Assert.True(mut.Overlaps(mutTrimmed, out var offset));
        Assert.Equal(3, offset);
    }

    [Fact]
    public void SplitLinesCasingNormalizationAndCollections_WorkCorrectly()
    {
        var ro = ReadOnlyUtf16StringView.FromString("alpha,beta,gamma");
        var parts = new List<string>();
        foreach (var range in ro.Split(','))
        {
            parts.Add(ro[range].ToString());
        }
        Assert.Equal(["alpha", "beta", "gamma"], parts);

        Span<Range> ranges = stackalloc Range[4];
        int splitCount = ro.SplitAny(ranges, ",;", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(3, splitCount);

        var linesView = ReadOnlyUtf16StringView.FromString("line1\r\nline2\nline3");
        int lineCount = 0;
        foreach (var _ in linesView.EnumerateLines())
        {
            lineCount++;
        }
        Assert.Equal(3, lineCount);

        Span<char> upperBuf = stackalloc char[ro.Length];
        int written = ro.ToUpperInvariant(upperBuf);
        Assert.Equal(ro.Length, written);
        Assert.Equal("ALPHA,BETA,GAMMA", upperBuf.ToString());

        Span<char> lowerBuf = stackalloc char[ro.Length];
        Assert.Equal(ro.Length, Utf16StringView.FromUtf16Span(upperBuf).ToLower(lowerBuf, CultureInfo.InvariantCulture));
        Assert.Equal("alpha,beta,gamma", lowerBuf.ToString());

        Assert.True(ro.IsNormalized());
        Span<char> normBuf = stackalloc char[ro.GetNormalizedLength()];
        Assert.True(ro.TryNormalize(normBuf, out var normWritten));
        Assert.Equal(ro.Length, normWritten);

        ImmutableArray<char> imm = ro.Slice(0, 5).ToImmutableArray();
        Assert.Equal("alpha", new string(imm.AsSpan()));
    }

    [Fact]
    public void MutableOperations_ReplaceReverseSortBinarySearchTryWrite_WorkCorrectly()
    {
        Span<char> buf = "dcba".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buf);

        mut.Reverse();
        Assert.Equal("abcd", mut.ToString());
        Assert.Equal(2, mut.BinarySearch('c'));

        mut.Replace('b', 'z');
        Assert.Equal("azcd", mut.ToString());

        mut.Sort();
        Assert.Equal("acdz", mut.ToString());

        var sv = SearchValues.Create("az");
        mut.ReplaceAny(sv, '_');
        Assert.Equal("_cd_", mut.ToString());

        Span<char> copyDest = stackalloc char[4];
        ((ReadOnlyUtf16StringView)mut).ReplaceAnyExcept(copyDest, SearchValues.Create("_"), '*');
        Assert.Equal("_**_", copyDest.ToString());

        Span<char> writeBuf = stackalloc char[32];
        var dest = Utf16StringView.FromUtf16Span(writeBuf);
        Assert.True(dest.TryWrite($"Val={42}", out var charsWritten));
        Assert.Equal("Val=42", dest.Slice(0, charsWritten).ToString());

        var composite = CompositeFormat.Parse("X={0},Y={1}");
        Assert.True(dest.TryWrite(CultureInfo.InvariantCulture, composite, out charsWritten, 10, 20));
        Assert.Equal("X=10,Y=20", dest.Slice(0, charsWritten).ToString());
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void Net11SpecificExtensions_WorkCorrectly()
    {
        Span<char> buf = "  AbC  ".ToCharArray();
        var mut = Utf16StringView.FromUtf16Span(buf);
        ReadOnlyUtf16StringView ro = mut;

        Assert.True(ro.ContainsAnyWhiteSpace());
        Assert.True(mut.ContainsAnyWhiteSpace());
        Assert.Equal(0, ro.IndexOfAnyWhiteSpace());
        Assert.Equal(2, mut.IndexOfAnyExceptWhiteSpace());
        Assert.Equal(6, ro.LastIndexOfAnyWhiteSpace());
        Assert.Equal(4, mut.LastIndexOfAnyExceptWhiteSpace());

        var trimmed = mut.Trim();
        Assert.Equal('A', trimmed.Min());
        Assert.Equal('b', trimmed.Max());
        Assert.Equal('A', ((ReadOnlyUtf16StringView)trimmed).Min());
        Assert.Equal('b', ((ReadOnlyUtf16StringView)trimmed).Max());

        Span<char> dest = stackalloc char[trimmed.Length];
        Assert.Equal(3, trimmed.ToLowerOrdinal(dest));
        Assert.Equal("abc", dest.ToString());
        Assert.Equal(3, ((ReadOnlyUtf16StringView)trimmed).ToUpperOrdinal(dest));
        Assert.Equal("ABC", dest.ToString());
    }
#endif
}
