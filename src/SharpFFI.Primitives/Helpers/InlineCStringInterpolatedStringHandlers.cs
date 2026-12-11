using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

#pragma warning disable CS1591

namespace SharpFFI.Primitives.Helpers;

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IInlineUtf8Buffer
{
    [UnscopedRef]
    Span<byte> AsBufferSpan();
}

[EditorBrowsable(EditorBrowsableState.Never)]
public interface IInlineUtf16Buffer
{
    [UnscopedRef]
    Span<char> AsBufferSpan();
}

[EditorBrowsable(EditorBrowsableState.Never)]
[InterpolatedStringHandler]
public ref struct InlineUtf8InterpolatedStringHandler<TBuffer> where TBuffer : struct, IInlineUtf8Buffer
{
    private const byte SpaceByte = (byte)' ';
    private const int ScratchCharBufferLength = 256;

    private readonly Span<byte> _buffer;
    private readonly Span<byte> _destination;
    private readonly IFormatProvider? _provider;
    private readonly bool _hasCustomFormatter;
    private int _pos;
    private bool _failed;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, out bool shouldAppend)
    {
        _ = formattedCount;
        _buffer = destination.AsBufferSpan();
        _destination = _buffer[..^1];
        _provider = null;
        _pos = 0;
        _hasCustomFormatter = false;
        shouldAppend = _destination.Length >= literalLength;
        _failed = !shouldAppend;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, IFormatProvider? provider, out bool shouldAppend)
    {
        _ = formattedCount;
        _buffer = destination.AsBufferSpan();
        _destination = _buffer[..^1];
        _provider = provider;
        _pos = 0;
        _hasCustomFormatter = provider is not null && provider.GetFormat(typeof(ICustomFormatter)) is not null;
        shouldAppend = _destination.Length >= literalLength;
        _failed = !shouldAppend;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendLiteral(string value) => AppendUtf16(value.AsSpan());

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value)
    {
        if (_failed)
            return false;

        if (_hasCustomFormatter)
            return AppendCustomFormatter(value, format: null);

        if (value is IUtf8SpanFormattable)
        {
            if (((IUtf8SpanFormattable)value).TryFormat(_destination[_pos..], out var written, default, _provider))
            {
                _pos += written;
                return true;
            }

            return Fail();
        }

        return AppendFallback(value, format: null);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, string? format)
    {
        if (_failed)
            return false;

        if (_hasCustomFormatter)
            return AppendCustomFormatter(value, format);

        if (value is IUtf8SpanFormattable)
        {
            if (((IUtf8SpanFormattable)value).TryFormat(_destination[_pos..], out var written, format, _provider))
            {
                _pos += written;
                return true;
            }

            return Fail();
        }

        return AppendFallback(value, format);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment) => AppendFormatted(value, alignment, format: null);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment, string? format)
    {
        var startPos = _pos;
        if (!AppendFormatted(value, format))
            return false;

        return alignment == 0 || TryApplyAlignment(startPos, alignment);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value) => AppendUtf16(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value, int alignment, string? format = null)
    {
        var startPos = _pos;
        var ok = _hasCustomFormatter
            ? AppendCustomFormatter(value.ToString(), format)
            : AppendUtf16(value);

        return ok && (alignment == 0 || TryApplyAlignment(startPos, alignment));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<byte> utf8Value)
    {
        if (_failed)
            return false;

        if (!utf8Value.TryCopyTo(_destination[_pos..]))
            return Fail();

        _pos += utf8Value.Length;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<byte> utf8Value, int alignment, string? format = null)
    {
        _ = format;
        var startPos = _pos;
        if (!AppendFormatted(utf8Value))
            return false;

        return alignment == 0 || TryApplyAlignment(startPos, alignment);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value)
    {
        if (_failed)
            return false;

        if (_hasCustomFormatter)
            return AppendCustomFormatter(value, format: null);

        return value is null || AppendUtf16(value.AsSpan());
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value, int alignment, string? format = null)
    {
        if (_failed)
            return false;

        var startPos = _pos;
        var ok = _hasCustomFormatter
            ? AppendCustomFormatter(value, format)
            : value is null || AppendUtf16(value.AsSpan());

        return ok && (alignment == 0 || TryApplyAlignment(startPos, alignment));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(object? value, int alignment = 0, string? format = null) =>
        AppendFormatted<object?>(value, alignment, format);

    public bool Complete(out int bytesWritten)
    {
        if (_failed)
        {
            _buffer.Clear();
            bytesWritten = 0;
            return false;
        }

        var actualLength = Utf8StringView.GetNullTerminatedLength(_buffer[.._pos]);
        bytesWritten = actualLength;
        _buffer[actualLength..].Clear();
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool AppendUtf16(scoped ReadOnlySpan<char> value)
    {
        if (_failed)
            return false;

        if (value.IsEmpty)
            return true;

        if (System.Text.Unicode.Utf8.FromUtf16(value, _destination[_pos..], out _, out var written, replaceInvalidSequences: true) == OperationStatus.Done)
        {
            _pos += written;
            return true;
        }

        return Fail();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool AppendFallback<T>(T value, string? format)
    {
        if (value is ISpanFormattable)
        {
            Span<char> charScratch = stackalloc char[ScratchCharBufferLength];
            if (((ISpanFormattable)value).TryFormat(charScratch, out var charsWritten, format, _provider))
                return AppendUtf16(charScratch[..charsWritten]);
        }

        var str = value switch
        {
            IFormattable formattable => formattable.ToString(format, _provider),
            not null => value.ToString(),
            _ => null
        };

        return str is null || AppendUtf16(str.AsSpan());
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool AppendCustomFormatter<T>(T value, string? format)
    {
        if (_failed)
            return false;

        if (_provider?.GetFormat(typeof(ICustomFormatter)) is ICustomFormatter formatter)
        {
            var formatted = formatter.Format(format, value, _provider);
            return formatted is null || AppendUtf16(formatted.AsSpan());
        }

        return true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private bool TryApplyAlignment(int startPos, int alignment)
    {
        var written = _pos - startPos;
        var width = alignment >= 0 ? alignment : -alignment;
        var pad = width - written;
        if (pad <= 0)
            return true;

        if (_destination.Length - _pos < pad)
            return Fail();

        if (alignment > 0)
        {
            _destination.Slice(startPos, written).CopyTo(_destination.Slice(startPos + pad, written));
            _destination.Slice(startPos, pad).Fill(SpaceByte);
        }
        else
        {
            _destination.Slice(_pos, pad).Fill(SpaceByte);
        }

        _pos += pad;
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool Fail()
    {
        _failed = true;
        return false;
    }
}

[EditorBrowsable(EditorBrowsableState.Never)]
[InterpolatedStringHandler]
public ref struct InlineUtf16InterpolatedStringHandler<TBuffer> where TBuffer : struct, IInlineUtf16Buffer
{
    private readonly Span<char> _buffer;
    private MemoryExtensions.TryWriteInterpolatedStringHandler _inner;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf16InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        _inner = new MemoryExtensions.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], out shouldAppend);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf16InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, IFormatProvider? provider, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        _inner = new MemoryExtensions.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], provider, out shouldAppend);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendLiteral(string value) => _inner.AppendLiteral(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, string? format) => _inner.AppendFormatted(value, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment) => _inner.AppendFormatted(value, alignment);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment, string? format) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value, int alignment, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value, int alignment, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(object? value, int alignment = 0, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    public bool Complete(out int charsWritten)
    {
        if (!_buffer[..^1].TryWrite(ref _inner, out charsWritten))
        {
            _buffer.Clear();
            charsWritten = 0;
            return false;
        }

        var actualLength = Utf16StringView.GetNullTerminatedLength(_buffer[..charsWritten]);
        charsWritten = actualLength;
        _buffer[actualLength..].Clear();
        return true;
    }
}
