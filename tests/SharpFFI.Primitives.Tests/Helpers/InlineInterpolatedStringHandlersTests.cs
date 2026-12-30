using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Helpers;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests.Helpers;

public sealed class InlineInterpolatedStringHandlersTests
{
    [Fact]
    public void Utf8Handler_LiteralsAndGenericFormattablesWithFormatAndAlignment_FormatAndClearTrailingBytes()
    {
        // Arrange
        TestUtf8Buffer32 buffer = default;
        buffer.Storage.Fill(0xFE);

        // Act
        var handler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 4, formattedCount: 4, ref buffer, out var shouldAppend);
        var ok0 = handler.AppendLiteral("v=");
        var ok1 = handler.AppendFormatted<int>(7);
        var ok2 = handler.AppendLiteral("|");
        var ok3 = handler.AppendFormatted<int>(0x2A, "X4");
        var ok4 = handler.AppendLiteral("|");
        var ok5 = handler.AppendFormatted<int>(42, alignment: 6);
        var ok6 = handler.AppendLiteral("|");
        var ok7 = handler.AppendFormatted<int>(0x2A, alignment: -6, "X2");
        var completed = handler.Complete(out var bytesWritten);

        // Assert
        Assert.True(shouldAppend);
        Assert.True(ok0 && ok1 && ok2 && ok3 && ok4 && ok5 && ok6 && ok7);
        Assert.True(completed);
        Assert.Equal("v=7|002A|    42|2A    ", buffer.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(22, bytesWritten);
        Assert.Equal((byte)0, buffer.Storage[bytesWritten]);
        Assert.Equal((byte)0, buffer.Storage[31]);
    }

    [Fact]
    public void Utf8Handler_CharSpanByteSpanStringAndObjectOverloads_FormatWithAlignmentAndNulls()
    {
        // Arrange
        TestUtf8Buffer32 buffer = default;

        // Act
        var handler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 10, ref buffer, CultureInfo.InvariantCulture, out var shouldAppend);
        _ = handler.AppendFormatted("ab".AsSpan());
        _ = handler.AppendFormatted(ReadOnlySpan<char>.Empty);
        _ = handler.AppendFormatted("c".AsSpan(), alignment: 3, format: "G");
        _ = handler.AppendFormatted("wide".AsSpan(), alignment: 2, format: null);
        _ = handler.AppendFormatted("u8"u8);
        _ = handler.AppendFormatted("z"u8, alignment: -3, format: "G");
        _ = handler.AppendFormatted("S");
        _ = handler.AppendFormatted((string?)null);
        _ = handler.AppendFormatted((string?)null, alignment: 1, format: null);
        _ = handler.AppendFormatted("T", alignment: 2, format: null);
        _ = handler.AppendFormatted((object)new PlainLabel("Obj"), alignment: 4, format: "F");
        _ = handler.AppendFormatted((object?)null, alignment: 2, format: null);
        var completed = handler.Complete(out var bytesWritten);

        // Assert
        Assert.True(shouldAppend);
        Assert.True(completed);
        Assert.Equal("ab  cwideu8z  S  T Obj  ", buffer.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(24, bytesWritten);
    }

    [Fact]
    public void Utf8Handler_WithCustomFormatterProvider_FormatsAllOverloadsThroughCustomFormatter()
    {
        // Arrange
        TestUtf8Buffer32 buffer = default;
        var provider = new BracketCustomFormatter();

        // Act
        var handler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 5, ref buffer, provider, out var shouldAppend);
        _ = handler.AppendFormatted<int>(7);
        _ = handler.AppendFormatted<int>(15, "X");
        _ = handler.AppendFormatted("sp".AsSpan(), alignment: 0, format: "C");
        _ = handler.AppendFormatted("st");
        _ = handler.AppendFormatted("st", alignment: 0, format: "S");
        _ = handler.AppendFormatted((object)new PlainLabel("ob"), alignment: 0, format: "O");
        var completed = handler.Complete(out var bytesWritten);

        // Assert
        Assert.True(shouldAppend);
        Assert.True(completed);
        Assert.Equal("[7][X:15][C:sp][st][S:st][O:ob]", buffer.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(31, bytesWritten);
    }

    [Fact]
    public void Utf8Handler_NonUtf8SpanFormattableFallbacks_SupportStackPooledFormattableAndNullToString()
    {
        // Arrange
        TestUtf8Buffer32 smallBuffer = default;
        var largeBuffer = new TestUtf8Buffer600(600);
        var longText300 = new string('Q', 300);
        TestUtf8Buffer16 tooTightForPooled = default;

        // Act
        var smallHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer32>(literalLength: 0, formattedCount: 3, ref smallBuffer, out _);
        _ = smallHandler.AppendFormatted(new SpanOnlyLabel("sp"), "F1");
        _ = smallHandler.AppendLiteral("/");
        _ = smallHandler.AppendFormatted(new FormattableOnlyLabel("fm"), "F2");
        _ = smallHandler.AppendFormatted(new NullToStringLabel());
        var smallCompleted = smallHandler.Complete(out var smallWritten);

        var pooledHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer600>(literalLength: 0, formattedCount: 1, ref largeBuffer, out var shouldAppendPooled);
        var pooledAppended = pooledHandler.AppendFormatted(new SpanOnlyLabel(longText300));
        var pooledCompleted = pooledHandler.Complete(out var pooledWritten);

        var failedPooledHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 1, ref tooTightForPooled, out _);
        var failedPooledAppend = failedPooledHandler.AppendFormatted(new AlwaysFailSpanFormattable());
        var failedPooledComplete = failedPooledHandler.Complete(out _);

        // Assert
        Assert.True(smallCompleted);
        Assert.Equal("sp:F1/fm(F2)", smallBuffer.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal(12, smallWritten);

        Assert.True(shouldAppendPooled);
        Assert.True(pooledAppended);
        Assert.True(pooledCompleted);
        Assert.Equal(300, pooledWritten);
        Assert.Equal((byte)'Q', largeBuffer.AsBufferSpan()[299]);
        Assert.Equal((byte)0, largeBuffer.AsBufferSpan()[300]);

        Assert.False(failedPooledAppend);
        Assert.False(failedPooledComplete);
    }

    [Fact]
    public void Utf8Handler_EmbeddedNullInLiteral_TruncatesLengthAndZeroesTail()
    {
        // Arrange
        TestUtf8Buffer16 buffer = default;
        buffer.Storage.Fill(0xEE);

        // Act
        var handler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 7, formattedCount: 0, ref buffer, out _);
        _ = handler.AppendLiteral("abc\0def");
        var completed = handler.Complete(out var bytesWritten);

        // Assert
        Assert.True(completed);
        Assert.Equal(3, bytesWritten);
        Assert.Equal("abc", buffer.Storage.AsNullTerminatedUtf8View().ToString());
        Assert.Equal((byte)0, buffer.Storage[3]);
        Assert.Equal((byte)0, buffer.Storage[4]);
    }

    [Fact]
    public void Utf8Handler_EmptyAndInitialLiteralOverflow_DisableAppendingAndClearDestination()
    {
        // Arrange
        var provider = new BracketCustomFormatter();
        TestUtf8EmptyBuffer emptyBuf = default;
        TestUtf8EmptyBuffer emptyWithProv = default;
        TestUtf8Buffer16 initOverflowBuf = default;
        initOverflowBuf.Storage.Fill(0xAA);

        // Act
        var emptyHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8EmptyBuffer>(0, 0, ref emptyBuf, out var shouldAppendEmpty);
        var emptyCompleted = emptyHandler.Complete(out var emptyWritten);

        var emptyProvHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8EmptyBuffer>(0, 0, ref emptyWithProv, provider, out var shouldAppendEmptyProv);
        var emptyProvCompleted = emptyProvHandler.Complete(out _);

        var initOverflowHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 16, formattedCount: 0, ref initOverflowBuf, out var shouldAppendInit);
        var initCompleted = initOverflowHandler.Complete(out var initWritten);

        // Assert
        Assert.False(shouldAppendEmpty);
        Assert.False(emptyCompleted);
        Assert.Equal(0, emptyWritten);
        Assert.False(shouldAppendEmptyProv);
        Assert.False(emptyProvCompleted);
        Assert.False(shouldAppendInit);
        Assert.False(initCompleted);
        Assert.Equal(0, initWritten);
        Assert.Equal((byte)0, initOverflowBuf.Storage[0]);
    }

    [Fact]
    public void Utf8Handler_MidInterpolationAndAlignmentOverflow_ShortCircuitAndClearDestination()
    {
        // Arrange
        TestUtf8Buffer16 midOverflowBuf = default;
        midOverflowBuf.Storage.Fill(0xBB);
        TestUtf8Buffer16 alignOverflowBuf = default;

        // Act
        var midHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 10, formattedCount: 2, ref midOverflowBuf, out var shouldAppendMid);
        var firstOk = midHandler.AppendLiteral("0123456789");
        var overflowFail = midHandler.AppendFormatted<int>(123456789);
        var afterFailLit = midHandler.AppendLiteral("ignored");
        var afterFailInt = midHandler.AppendFormatted<int>(1);
        var afterFailIntFmt = midHandler.AppendFormatted<int>(1, "D");
        var afterFailStr = midHandler.AppendFormatted("ignored");
        var afterFailStrAlign = midHandler.AppendFormatted("ignored", alignment: 2);
        var afterFailBytes = midHandler.AppendFormatted("ignored"u8);
        var midCompleted = midHandler.Complete(out var midWritten);

        var alignHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 1, ref alignOverflowBuf, out _);
        var alignFail = alignHandler.AppendFormatted("abc"u8, alignment: 20);
        var alignCompleted = alignHandler.Complete(out var alignWritten);

        TestUtf8Buffer16 fmtOverflowBuf = default;
        var fmtOverflowHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 12, formattedCount: 1, ref fmtOverflowBuf, out _);
        _ = fmtOverflowHandler.AppendLiteral("0123456789AB");
        var fmtOverflowFail = fmtOverflowHandler.AppendFormatted<int>(0x12345678, "X8");

        TestUtf8Buffer16 rawOverflowBuf = default;
        var rawOverflowHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 1, ref rawOverflowBuf, out _);
        var rawOverflowFail = rawOverflowHandler.AppendFormatted("0123456789ABCDEF"u8, alignment: 2);

        TestUtf8Buffer16 strOverflowBuf = default;
        var strOverflowHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 1, ref strOverflowBuf, out _);
        var strOverflowFail = strOverflowHandler.AppendFormatted("0123456789ABCDEF", alignment: 2);
        var afterStrFailSpan = strOverflowHandler.AppendFormatted("x".AsSpan());

        TestUtf8Buffer16 customAfterFailBuf = default;
        var customAfterFailHandler = new InlineUtf8InterpolatedStringHandler<TestUtf8Buffer16>(literalLength: 0, formattedCount: 2, ref customAfterFailBuf, new BracketCustomFormatter(), out _);
        var customFirstFail = customAfterFailHandler.AppendFormatted("0123456789ABCDEF");
        var customSecondShortCircuit = customAfterFailHandler.AppendFormatted<int>(42, "X");

        // Assert
        Assert.True(shouldAppendMid);
        Assert.True(firstOk);
        Assert.False(overflowFail);
        Assert.False(afterFailLit || afterFailInt || afterFailIntFmt || afterFailStr || afterFailStrAlign || afterFailBytes);
        Assert.False(midCompleted);
        Assert.Equal(0, midWritten);
        Assert.Equal((byte)0, midOverflowBuf.Storage[0]);
        Assert.Equal((byte)0, midOverflowBuf.Storage[15]);

        Assert.False(alignFail);
        Assert.False(alignCompleted);
        Assert.Equal(0, alignWritten);
        Assert.False(fmtOverflowFail);
        Assert.False(rawOverflowFail);
        Assert.False(strOverflowFail);
        Assert.False(afterStrFailSpan);
        Assert.False(customFirstFail);
        Assert.False(customSecondShortCircuit);
    }

    [Fact]
    public void Utf8TryWriteExtension_DefaultAndCustomProvider_WritesFormattedCString()
    {
        // Arrange
        TestUtf8Buffer32 buffer = default;
        var provider = new BracketCustomFormatter();

        // Act
        var defaultOk = buffer.TryWrite($"Hex={0x2A:X4}", out var defaultWritten);
        var defaultText = buffer.Storage.AsNullTerminatedUtf8View().ToString();
        var providerOk = buffer.TryWrite(provider, $"P={7:D}", out var providerWritten);
        var providerText = buffer.Storage.AsNullTerminatedUtf8View().ToString();

        // Assert
        Assert.True(defaultOk);
        Assert.Equal(8, defaultWritten);
        Assert.Equal("Hex=002A", defaultText);
        Assert.True(providerOk);
        Assert.Equal(7, providerWritten);
        Assert.Equal("P=[D:7]", providerText);
    }

    [Fact]
    public void Utf16Handler_LiteralsAndGenericFormattablesWithFormatAndAlignment_FormatAndClearTrailingChars()
    {
        // Arrange
        TestUtf16Buffer32 buffer = default;
        buffer.Storage.Fill('~');

        // Act
        var handler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 4, formattedCount: 4, ref buffer, out var shouldAppend);
        var ok0 = handler.AppendLiteral("v=");
        var ok1 = handler.AppendFormatted<int>(7);
        var ok2 = handler.AppendLiteral("|");
        var ok3 = handler.AppendFormatted<int>(0x2A, "X4");
        var ok4 = handler.AppendLiteral("|");
        var ok5 = handler.AppendFormatted<int>(42, alignment: 6);
        var ok6 = handler.AppendLiteral("|");
        var ok7 = handler.AppendFormatted<int>(0x2A, alignment: -6, "X2");
        var completed = handler.Complete(out var charsWritten);

        // Assert
        Assert.True(shouldAppend);
        Assert.True(ok0 && ok1 && ok2 && ok3 && ok4 && ok5 && ok6 && ok7);
        Assert.True(completed);
        Assert.Equal("v=7|002A|    42|2A    ", buffer.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(22, charsWritten);
        Assert.Equal('\0', buffer.Storage[charsWritten]);
        Assert.Equal('\0', buffer.Storage[31]);
    }

    [Fact]
    public void Utf16Handler_CharSpanStringObjectAndCustomFormatter_FormatExpectedOutput()
    {
        // Arrange
        TestUtf16Buffer32 buffer = default;
        TestUtf16Buffer32 customBuffer = default;
        var customProvider = new BracketCustomFormatter();

        // Act
        var handler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 0, formattedCount: 7, ref buffer, CultureInfo.InvariantCulture, out var shouldAppend);
        _ = handler.AppendFormatted("ab".AsSpan());
        _ = handler.AppendFormatted("c".AsSpan(), alignment: 3, format: null);
        _ = handler.AppendFormatted("S");
        _ = handler.AppendFormatted((string?)null);
        _ = handler.AppendFormatted("T", alignment: -3, format: null);
        _ = handler.AppendFormatted((object)new PlainLabel("Obj"), alignment: 4, format: "F");
        _ = handler.AppendFormatted((object)0x2A, alignment: -4, format: "X2");
        var completed = handler.Complete(out var charsWritten);

        var customHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer32>(literalLength: 0, formattedCount: 3, ref customBuffer, customProvider, out var shouldAppendCustom);
        _ = customHandler.AppendFormatted<int>(15, "X");
        _ = customHandler.AppendFormatted("st", alignment: 0, format: "S");
        _ = customHandler.AppendFormatted((object)new PlainLabel("ob"), alignment: 0, format: "O");
        var customCompleted = customHandler.Complete(out var customWritten);

        // Assert
        Assert.True(shouldAppend);
        Assert.True(completed);
        Assert.Equal("ab  cST   Obj2A  ", buffer.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(17, charsWritten);

        Assert.True(shouldAppendCustom);
        Assert.True(customCompleted);
        Assert.Equal("[X:15][S:st][O:ob]", customBuffer.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal(18, customWritten);
    }

    [Fact]
    public void Utf16Handler_EmbeddedNullInLiteral_TruncatesLengthAndZeroesTail()
    {
        // Arrange
        TestUtf16Buffer16 embeddedBuf = default;
        embeddedBuf.Storage.Fill('Q');

        // Act
        var embeddedHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 7, formattedCount: 0, ref embeddedBuf, out _);
        _ = embeddedHandler.AppendLiteral("abc\0def");
        var embeddedOk = embeddedHandler.Complete(out var embeddedWritten);

        // Assert
        Assert.True(embeddedOk);
        Assert.Equal(3, embeddedWritten);
        Assert.Equal("abc", embeddedBuf.Storage.AsNullTerminatedUtf16View().ToString());
        Assert.Equal('\0', embeddedBuf.Storage[3]);
        Assert.Equal('\0', embeddedBuf.Storage[4]);
    }

    [Fact]
    public void Utf16Handler_EmptyInitialAndMidInterpolationOverflow_ShortCircuitAndClearDestination()
    {
        // Arrange
        var provider = new BracketCustomFormatter();
        TestUtf16EmptyBuffer emptyBuf = default;
        TestUtf16EmptyBuffer emptyProvBuf = default;
        TestUtf16Buffer16 initOverflowBuf = default;
        initOverflowBuf.Storage.Fill('Z');
        TestUtf16Buffer16 midOverflowBuf = default;
        midOverflowBuf.Storage.Fill('Y');

        // Act
        var emptyHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16EmptyBuffer>(0, 0, ref emptyBuf, out var shouldAppendEmpty);
        var emptyOk = emptyHandler.Complete(out var emptyWritten);

        var emptyProvHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16EmptyBuffer>(0, 0, ref emptyProvBuf, provider, out var shouldAppendEmptyProv);
        var emptyProvOk = emptyProvHandler.Complete(out _);

        var initHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 16, formattedCount: 0, ref initOverflowBuf, out var shouldAppendInit);
        var initOk = initHandler.Complete(out var initWritten);

        var midHandler = new InlineUtf16InterpolatedStringHandler<TestUtf16Buffer16>(literalLength: 10, formattedCount: 2, ref midOverflowBuf, out var shouldAppendMid);
        var litOk = midHandler.AppendLiteral("0123456789");
        var overflowFail = midHandler.AppendFormatted<int>(123456789);
        var afterLit = midHandler.AppendLiteral("ignored");
        var afterStr = midHandler.AppendFormatted("ignored");
        var afterSpan = midHandler.AppendFormatted("ignored".AsSpan());
        var midOk = midHandler.Complete(out var midWritten);

        // Assert
        Assert.False(shouldAppendEmpty);
        Assert.False(emptyOk);
        Assert.Equal(0, emptyWritten);
        Assert.False(shouldAppendEmptyProv);
        Assert.False(emptyProvOk);

        Assert.False(shouldAppendInit);
        Assert.False(initOk);
        Assert.Equal(0, initWritten);
        Assert.Equal('\0', initOverflowBuf.Storage[0]);

        Assert.True(shouldAppendMid);
        Assert.True(litOk);
        Assert.False(overflowFail);
        Assert.False(afterLit || afterStr || afterSpan);
        Assert.False(midOk);
        Assert.Equal(0, midWritten);
        Assert.Equal('\0', midOverflowBuf.Storage[0]);
        Assert.Equal('\0', midOverflowBuf.Storage[15]);
    }

    [Fact]
    public void Utf16TryWriteExtension_DefaultAndCustomProvider_WritesFormattedWideCString()
    {
        // Arrange
        TestUtf16Buffer32 buffer = default;
        var provider = new BracketCustomFormatter();

        // Act
        var defaultOk = buffer.TryWrite($"Hex={0x2A:X4}", out var defaultWritten);
        var defaultText = buffer.Storage.AsNullTerminatedUtf16View().ToString();
        var providerOk = buffer.TryWrite(provider, $"P={7:D}", out var providerWritten);
        var providerText = buffer.Storage.AsNullTerminatedUtf16View().ToString();

        // Assert
        Assert.True(defaultOk);
        Assert.Equal(8, defaultWritten);
        Assert.Equal("Hex=002A", defaultText);
        Assert.True(providerOk);
        Assert.Equal(7, providerWritten);
        Assert.Equal("P=[D:7]", providerText);
    }

    private struct TestUtf8EmptyBuffer : IInlineUtf8Buffer
    {
        public Span<byte> AsBufferSpan() => default;
    }

    private struct TestUtf8Buffer16 : IInlineUtf8Buffer
    {
        public InlineBuffer16<byte> Storage;

        [UnscopedRef]
        public Span<byte> AsBufferSpan() => Storage.AsSpan();
    }

    private struct TestUtf8Buffer32 : IInlineUtf8Buffer
    {
        public InlineBuffer32<byte> Storage;

        [UnscopedRef]
        public Span<byte> AsBufferSpan() => Storage.AsSpan();
    }

    private readonly struct TestUtf8Buffer600 : IInlineUtf8Buffer
    {
        private readonly byte[] _storage;

        public TestUtf8Buffer600(int capacity) => _storage = new byte[capacity];

        public Span<byte> AsBufferSpan() => _storage;
    }

    private struct TestUtf16EmptyBuffer : IInlineUtf16Buffer
    {
        public Span<char> AsBufferSpan() => default;
    }

    private struct TestUtf16Buffer16 : IInlineUtf16Buffer
    {
        public InlineBuffer16<char> Storage;

        [UnscopedRef]
        public Span<char> AsBufferSpan() => Storage.AsSpan();
    }

    private struct TestUtf16Buffer32 : IInlineUtf16Buffer
    {
        public InlineBuffer32<char> Storage;

        [UnscopedRef]
        public Span<char> AsBufferSpan() => Storage.AsSpan();
    }

    private readonly struct SpanOnlyLabel : ISpanFormattable
    {
        private readonly string _text;

        public SpanOnlyLabel(string text) => _text = text;

        public override string ToString() => _text;

        public string ToString(string? format, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"{_text}:{format}" : _text;

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var formatted = format.IsEmpty ? _text : $"{_text}:{format}";
            if (!formatted.AsSpan().TryCopyTo(destination))
            {
                charsWritten = 0;
                return false;
            }

            charsWritten = formatted.Length;
            return true;
        }
    }

    private readonly struct AlwaysFailSpanFormattable : ISpanFormattable
    {
        public string ToString(string? format, IFormatProvider? formatProvider) => string.Empty;

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            charsWritten = 0;
            return false;
        }
    }

    private readonly struct FormattableOnlyLabel : IFormattable
    {
        private readonly string _text;

        public FormattableOnlyLabel(string text) => _text = text;

        public override string ToString() => _text;

        public string ToString(string? format, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"{_text}({format})" : _text;
    }

    private sealed class PlainLabel
    {
        private readonly string _text;

        public PlainLabel(string text) => _text = text;

        public override string ToString() => _text;
    }

    private sealed class NullToStringLabel
    {
        public override string? ToString() => null;
    }

    private sealed class BracketCustomFormatter : IFormatProvider, ICustomFormatter
    {
        public object? GetFormat(Type? formatType) => formatType == typeof(ICustomFormatter) ? this : null;

        public string Format(string? format, object? arg, IFormatProvider? formatProvider) => format is { Length: > 0 } ? $"[{format}:{arg}]" : $"[{arg}]";
    }
}
