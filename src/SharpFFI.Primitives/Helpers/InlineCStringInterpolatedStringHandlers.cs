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
    private readonly Span<byte> _buffer;
    private System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler _inner;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        _inner = new System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], out shouldAppend);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, IFormatProvider? provider, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        _inner = new System.Text.Unicode.Utf8.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], provider, out shouldAppend);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendLiteral(string value) => _inner.AppendLiteral(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment) => _inner.AppendFormatted(value, alignment);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, string? format) => _inner.AppendFormatted(value, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment, string? format) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value, int alignment, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<byte> utf8Value) => _inner.AppendFormatted(utf8Value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<byte> utf8Value, int alignment, string? format = null) => _inner.AppendFormatted(utf8Value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value) => _inner.AppendFormatted(value);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value, int alignment, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(object? value, int alignment = 0, string? format = null) => _inner.AppendFormatted(value, alignment, format);

    public bool Complete(out int bytesWritten)
    {
        if (!System.Text.Unicode.Utf8.TryWrite(_buffer[..^1], ref _inner, out bytesWritten))
        {
            _buffer.Clear();
            bytesWritten = 0;
            return false;
        }

        var actualLength = Utf8StringView.GetLength(_buffer[..bytesWritten]);
        bytesWritten = actualLength;
        _buffer[actualLength..].Clear();
        return true;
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

        var actualLength = Utf16StringView.GetLength(_buffer[..charsWritten]);
        charsWritten = actualLength;
        _buffer[actualLength..].Clear();
        return true;
    }
}
