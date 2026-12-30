using System.Text;
using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests.Utf16;

public sealed unsafe class Utf16EnumeratorsTests
{
    private static readonly Rune[] MalformedMixedExpectedRunes =
    [
        Rune.ReplacementChar,
        new('A'),
        Rune.ReplacementChar,
        new('B')
    ];

    private static readonly Rune[] DoubleHighThenLowExpectedRunes =
    [
        Rune.ReplacementChar,
        new(0x1F680)
    ];

    private static readonly Rune[] ReversedSurrogatesExpectedRunes =
    [
        Rune.ReplacementChar,
        Rune.ReplacementChar
    ];

    private static readonly Rune[] RemainingExpectedRunes = [new(0x1F680), new('B')];
    private static readonly char[] RemainingExpectedChars = ['y', 'z'];

    private static List<Rune> CollectRunes(Utf16RuneEnumerator enumerator)
    {
        var list = new List<Rune>();
        foreach (var rune in enumerator)
        {
            list.Add(rune);
        }

        return list;
    }

    private static List<char> CollectChars(Utf16CharEnumerator enumerator)
    {
        var list = new List<char>();
        foreach (var ch in enumerator)
        {
            list.Add(ch);
        }

        return list;
    }

    [Fact]
    public void Utf16RuneEnumerator_DefaultAndEmptySpan_DoesNotIterateAndKeepsDefaultCurrent()
    {
        // Arrange
        Utf16RuneEnumerator defaultEnumerator = default;
        var emptyEnumerator = new Utf16RuneEnumerator(ReadOnlySpan<char>.Empty);

        // Act
        var initialCurrent = emptyEnumerator.Current;
        var defaultAdvanced = defaultEnumerator.MoveNext();
        var emptyAdvanced = emptyEnumerator.MoveNext();

        // Assert
        Assert.Equal(default, initialCurrent);
        Assert.False(defaultAdvanced);
        Assert.Equal(default, defaultEnumerator.Current);
        Assert.False(emptyAdvanced);
        Assert.Equal(default, emptyEnumerator.Current);
    }

    [Fact]
    public void Utf16RuneEnumerator_BmpAndSupplementaryCharacters_DecodesRunesAndResetsCurrentAtEnd()
    {
        // Arrange
        const string text = "AЯé中€🔥🎉\U0001D11E🚀Z";
        var enumerator = new Utf16RuneEnumerator(text.AsSpan());
        var collected = new List<Rune>();

        // Act
        while (enumerator.MoveNext())
        {
            collected.Add(enumerator.Current);
        }

        var currentAfterCompletion = enumerator.Current;

        // Assert
        Assert.Equal(text.EnumerateRunes().ToArray(), collected);
        Assert.Equal(default, currentAfterCompletion);
    }

    [Fact]
    public void Utf16RuneEnumerator_UnpairedHighAndLowSurrogates_ReplacesWithReplacementCharWithoutSwallowingNeighbors()
    {
        // Arrange
        ReadOnlySpan<char> loneHigh = ['\uD83D'];
        ReadOnlySpan<char> loneLow = ['\uDE80'];
        ReadOnlySpan<char> mixed = ['\uD83D', 'A', '\uDE80', 'B'];

        // Act
        var highRunes = CollectRunes(new Utf16RuneEnumerator(loneHigh));
        var lowRunes = CollectRunes(new Utf16RuneEnumerator(loneLow));
        var mixedRunes = CollectRunes(new Utf16RuneEnumerator(mixed));

        // Assert
        Assert.Single(highRunes, Rune.ReplacementChar);
        Assert.Single(lowRunes, Rune.ReplacementChar);
        Assert.Equal(MalformedMixedExpectedRunes, mixedRunes);
    }

    [Fact]
    public void Utf16RuneEnumerator_DoubleHighAndReversedSurrogates_DecodesValidPairAfterReplacement()
    {
        // Arrange
        ReadOnlySpan<char> doubleHighThenLow = ['\uD83D', '\uD83D', '\uDE80'];
        ReadOnlySpan<char> reversed = ['\uDE80', '\uD83D'];

        // Act
        var doubleHighRunes = CollectRunes(new Utf16RuneEnumerator(doubleHighThenLow));
        var reversedRunes = CollectRunes(new Utf16RuneEnumerator(reversed));

        // Assert
        Assert.Equal(DoubleHighThenLowExpectedRunes, doubleHighRunes);
        Assert.Equal(ReversedSurrogatesExpectedRunes, reversedRunes);
    }

    [Fact]
    public void Utf16RuneEnumerator_GetEnumeratorMidIteration_IteratesRemainingSliceIndependently()
    {
        // Arrange
        var enumerator = new Utf16RuneEnumerator("A🚀B".AsSpan());
        _ = enumerator.MoveNext();

        // Act
        var first = enumerator.Current;
        var remaining = CollectRunes(enumerator);

        // Assert
        Assert.Equal(new Rune('A'), first);
        Assert.Equal(RemainingExpectedRunes, remaining);
    }

    [Fact]
    public void Utf16CharEnumerator_DefaultAndEmptySpan_DoesNotIterateAndKeepsNullCharCurrent()
    {
        // Arrange
        Utf16CharEnumerator defaultEnumerator = default;
        var emptyEnumerator = new Utf16CharEnumerator(ReadOnlySpan<char>.Empty);

        // Act
        var initialCurrent = emptyEnumerator.Current;
        var defaultAdvanced = defaultEnumerator.MoveNext();
        var emptyAdvanced = emptyEnumerator.MoveNext();

        // Assert
        Assert.Equal('\0', initialCurrent);
        Assert.False(defaultAdvanced);
        Assert.Equal('\0', defaultEnumerator.Current);
        Assert.False(emptyAdvanced);
        Assert.Equal('\0', emptyEnumerator.Current);
    }

    [Fact]
    public void Utf16CharEnumerator_BmpAndSurrogatePairs_YieldsEveryCodeUnitAndResetsCurrentAtEnd()
    {
        // Arrange
        const string sample = "AЯ€🚀𝄞Z";
        var enumerator = new Utf16CharEnumerator(sample.AsSpan());
        var collected = new List<char>();

        // Act
        while (enumerator.MoveNext())
        {
            collected.Add(enumerator.Current);
        }

        var currentAfterCompletion = enumerator.Current;

        // Assert
        Assert.Equal(sample.ToCharArray(), collected);
        Assert.Equal('\0', currentAfterCompletion);
    }

    [Fact]
    public void Utf16CharEnumerator_EmbeddedNullAndUnpairedSurrogate_PreservesRawCodeUnits()
    {
        // Arrange
        ReadOnlySpan<char> rawUnits = ['a', '\0', '\uD83D', 'b'];

        // Act
        var collected = CollectChars(new Utf16CharEnumerator(rawUnits));

        // Assert
        Assert.True(rawUnits.SequenceEqual(collected.ToArray()));
    }

    [Fact]
    public void Utf16CharEnumerator_GetEnumeratorMidIteration_IteratesRemainingCharsIndependently()
    {
        // Arrange
        var enumerator = new Utf16CharEnumerator("xyz".AsSpan());
        _ = enumerator.MoveNext();

        // Act
        var first = enumerator.Current;
        var remaining = CollectChars(enumerator);

        // Assert
        Assert.Equal('x', first);
        Assert.Equal(RemainingExpectedChars, remaining);
    }

    [Fact]
    public void AllUtf16Primitives_NullAndEmpty_YieldNoRunesOrChars()
    {
        // Arrange
        var nullMut = Utf16CString.Null;
        var nullRo = ReadOnlyUtf16CString.Null;
        var nullScoped = Utf16ScopedCString.Null;
        var emptyMutView = Utf16StringView.Empty;
        var emptyRoView = ReadOnlyUtf16StringView.Empty;

        // Act
        var anyAdvanced =
            nullMut.GetEnumerator().MoveNext() ||
            nullMut.EnumerateChars().MoveNext() ||
            nullRo.GetEnumerator().MoveNext() ||
            nullRo.EnumerateChars().MoveNext() ||
            nullScoped.GetEnumerator().MoveNext() ||
            nullScoped.EnumerateChars().MoveNext() ||
            emptyMutView.GetEnumerator().MoveNext() ||
            emptyMutView.EnumerateChars().MoveNext() ||
            emptyRoView.GetEnumerator().MoveNext() ||
            emptyRoView.EnumerateChars().MoveNext();

        // Assert
        Assert.False(anyAdvanced);
    }

    [Fact]
    public void AllUtf16Primitives_EnumerateRunesAndChars_ProduceIdenticalSequences()
    {
        // Arrange
        const string sample = "AЯ€🚀𝄞Z";
        var expectedRunes = sample.EnumerateRunes().ToArray();
        var expectedChars = sample.ToCharArray();

        char* mutablePtr = stackalloc char[sample.Length + 1];
        sample.AsSpan().CopyTo(new Span<char>(mutablePtr, sample.Length));
        mutablePtr[sample.Length] = '\0';

        var mutCstr = Utf16CString.FromPointer(mutablePtr);
        using var native = NativeUtf16CString.FromString(sample);
        var roCstr = native.AsCString();
        using var scoped = Utf16ScopedCString.FromString(sample, stackalloc char[32]);
        var roView = ReadOnlyUtf16StringView.FromString(sample);
        var mutView = Utf16StringView.FromPointerLength(mutablePtr, sample.Length);

        // Act
        var mutCstrRunes = CollectRunes(mutCstr.EnumerateRunes());
        var roCstrRunes = CollectRunes(roCstr.EnumerateRunes());
        var nativeRunes = CollectRunes(native.EnumerateRunes());
        var scopedRunes = CollectRunes(scoped.EnumerateRunes());
        var mutViewRunes = CollectRunes(mutView.EnumerateRunes());
        var roViewRunes = CollectRunes(roView.EnumerateRunes());

        var mutCstrChars = CollectChars(mutCstr.EnumerateChars());
        var roCstrChars = CollectChars(roCstr.EnumerateChars());
        var nativeChars = CollectChars(native.EnumerateChars());
        var scopedChars = CollectChars(scoped.EnumerateChars());
        var mutViewChars = CollectChars(mutView.EnumerateChars());
        var roViewChars = CollectChars(roView.EnumerateChars());

        // Assert
        Assert.Equal(expectedRunes, mutCstrRunes);
        Assert.Equal(expectedRunes, roCstrRunes);
        Assert.Equal(expectedRunes, nativeRunes);
        Assert.Equal(expectedRunes, scopedRunes);
        Assert.Equal(expectedRunes, mutViewRunes);
        Assert.Equal(expectedRunes, roViewRunes);

        Assert.Equal(expectedChars, mutCstrChars);
        Assert.Equal(expectedChars, roCstrChars);
        Assert.Equal(expectedChars, nativeChars);
        Assert.Equal(expectedChars, scopedChars);
        Assert.Equal(expectedChars, mutViewChars);
        Assert.Equal(expectedChars, roViewChars);
    }
}
