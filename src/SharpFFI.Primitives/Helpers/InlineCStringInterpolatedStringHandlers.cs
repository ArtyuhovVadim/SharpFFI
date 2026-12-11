using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Helpers;

/// <summary>
/// Exposes the raw underlying byte storage of a mutable inline UTF-8 C-string for interpolated formatting.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IInlineUtf8Buffer
{
    /// <summary>Returns the full fixed-capacity byte buffer (including the trailing null-terminator slot).</summary>
    [UnscopedRef]
    public Span<byte> AsBufferSpan();
}

/// <summary>
/// Exposes the raw underlying character storage of a mutable inline UTF-16 C-string for interpolated formatting.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IInlineUtf16Buffer
{
    /// <summary>Returns the full fixed-capacity character buffer (including the trailing null-terminator slot).</summary>
    [UnscopedRef]
    public Span<char> AsBufferSpan();
}

/// <summary>
/// Provides zero-allocation UTF-8 interpolated string formatting directly into a mutable <typeparamref name="TBuffer"/> inline C-string.
/// </summary>
/// <typeparam name="TBuffer">The mutable inline UTF-8 C-string struct type.</typeparam>
[EditorBrowsable(EditorBrowsableState.Never)]
[InterpolatedStringHandler]
public ref struct InlineUtf8InterpolatedStringHandler<TBuffer> where TBuffer : struct, IInlineUtf8Buffer
{
    private const byte SpaceByte = (byte)' ';
    private const int ScratchCharBufferLength = 256;
    private const int MinPooledCharBufferLength = 512;
    private const int MaxConservativeCharGuard = 4096;

    private readonly Span<byte> _buffer;
    private readonly Span<byte> _destination;
    private readonly IFormatProvider? _provider;
    private readonly bool _hasCustomFormatter;
    private int _pos;
    private bool _failed;

    /// <summary>Initializes a new <see cref="InlineUtf8InterpolatedStringHandler{TBuffer}"/> over <paramref name="destination"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, out bool shouldAppend)
    {
        _ = formattedCount;
        _buffer = destination.AsBufferSpan();
        _provider = null;
        _pos = 0;
        _hasCustomFormatter = false;
        if (_buffer.IsEmpty)
        {
            _destination = default;
            shouldAppend = false;
            _failed = true;
            return;
        }

        _destination = _buffer[..^1];
        shouldAppend = _destination.Length >= literalLength;
        _failed = !shouldAppend;
    }

    /// <summary>Initializes a new <see cref="InlineUtf8InterpolatedStringHandler{TBuffer}"/> over <paramref name="destination"/> with a format provider.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf8InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, IFormatProvider? provider, out bool shouldAppend)
    {
        _ = formattedCount;
        _buffer = destination.AsBufferSpan();
        _provider = provider;
        _pos = 0;
        _hasCustomFormatter = provider is not null && provider.GetFormat(typeof(ICustomFormatter)) is not null;
        if (_buffer.IsEmpty)
        {
            _destination = default;
            shouldAppend = false;
            _failed = true;
            return;
        }

        _destination = _buffer[..^1];
        shouldAppend = _destination.Length >= literalLength;
        _failed = !shouldAppend;
    }

    /// <summary>Writes the specified literal string as UTF-8.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendLiteral(string value) => AppendUtf16(value.AsSpan());

    /// <summary>Writes the specified value as UTF-8.</summary>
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

    /// <summary>Writes the specified value as UTF-8 using <paramref name="format"/>.</summary>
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

    /// <summary>Writes the specified value as UTF-8 with <paramref name="alignment"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment) => AppendFormatted(value, alignment, format: null);

    /// <summary>Writes the specified value as UTF-8 with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment, string? format)
    {
        var startPos = _pos;
        if (!AppendFormatted(value, format))
            return false;

        return alignment == 0 || TryApplyAlignment(startPos, alignment);
    }

    /// <summary>Writes the specified UTF-16 character span as UTF-8.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value) => AppendUtf16(value);

    /// <summary>Writes the specified UTF-16 character span as UTF-8 with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value, int alignment, string? format = null)
    {
        var startPos = _pos;
        var ok = _hasCustomFormatter ? AppendCustomFormatter(value.ToString(), format) : AppendUtf16(value);
        return ok && (alignment == 0 || TryApplyAlignment(startPos, alignment));
    }

    /// <summary>Writes the specified raw UTF-8 byte span.</summary>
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

    /// <summary>Writes the specified raw UTF-8 byte span with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<byte> utf8Value, int alignment, string? format = null)
    {
        _ = format;
        var startPos = _pos;
        if (!AppendFormatted(utf8Value))
            return false;

        return alignment == 0 || TryApplyAlignment(startPos, alignment);
    }

    /// <summary>Writes the specified managed string as UTF-8.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value)
    {
        if (_failed)
            return false;

        if (_hasCustomFormatter)
            return AppendCustomFormatter(value, format: null);

        return value is null || AppendUtf16(value.AsSpan());
    }

    /// <summary>Writes the specified managed string as UTF-8 with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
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

    /// <summary>Writes the specified boxed object as UTF-8 with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(object? value, int alignment = 0, string? format = null) => AppendFormatted<object?>(value, alignment, format);

    /// <summary>Finalizes the null-terminated inline UTF-8 buffer, clearing trailing bytes (or clearing the entire buffer if formatting overflowed).</summary>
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

            var remainingBytes = _destination.Length - _pos;
            var maxRentLength = Math.Max(MaxConservativeCharGuard, remainingBytes);
            var rentLength = Math.Max(MinPooledCharBufferLength, remainingBytes);
            while (rentLength <= maxRentLength)
            {
                var rented = ArrayPool<char>.Shared.Rent(rentLength);
                try
                {
                    if (((ISpanFormattable)value).TryFormat(rented, out charsWritten, format, _provider))
                        return charsWritten <= remainingBytes ? AppendUtf16(rented.AsSpan(0, charsWritten)) : Fail();

                    rentLength = rented.Length < maxRentLength ? checked(rented.Length * 2) : maxRentLength + 1;
                }
                finally
                {
                    ArrayPool<char>.Shared.Return(rented);
                }
            }

            return Fail();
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
        var width = Math.Abs((long)alignment);
        var padLong = width - written;
        if (padLong <= 0)
            return true;

        if (_destination.Length - _pos < padLong)
            return Fail();

        var pad = (int)padLong;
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

/// <summary>
/// Provides zero-allocation UTF-16 interpolated string formatting directly into a mutable <typeparamref name="TBuffer"/> inline C-string.
/// </summary>
/// <typeparam name="TBuffer">The mutable inline UTF-16 C-string struct type.</typeparam>
[EditorBrowsable(EditorBrowsableState.Never)]
[InterpolatedStringHandler]
public ref struct InlineUtf16InterpolatedStringHandler<TBuffer> where TBuffer : struct, IInlineUtf16Buffer
{
    private readonly Span<char> _buffer;
    private MemoryExtensions.TryWriteInterpolatedStringHandler _inner;
    private bool _failed;

    /// <summary>Initializes a new <see cref="InlineUtf16InterpolatedStringHandler{TBuffer}"/> over <paramref name="destination"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf16InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        if (_buffer.IsEmpty)
        {
            _inner = default;
            shouldAppend = false;
            _failed = true;
            return;
        }

        _inner = new MemoryExtensions.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], out shouldAppend);
        _failed = !shouldAppend;
    }

    /// <summary>Initializes a new <see cref="InlineUtf16InterpolatedStringHandler{TBuffer}"/> over <paramref name="destination"/> with a format provider.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public InlineUtf16InterpolatedStringHandler(int literalLength, int formattedCount, ref TBuffer destination, IFormatProvider? provider, out bool shouldAppend)
    {
        _buffer = destination.AsBufferSpan();
        if (_buffer.IsEmpty)
        {
            _inner = default;
            shouldAppend = false;
            _failed = true;
            return;
        }

        _inner = new MemoryExtensions.TryWriteInterpolatedStringHandler(literalLength, formattedCount, _buffer[..^1], provider, out shouldAppend);
        _failed = !shouldAppend;
    }

    /// <summary>Writes the specified literal string.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendLiteral(string value) => !_failed && (_inner.AppendLiteral(value) || Fail());

    /// <summary>Writes the specified value.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value) => !_failed && (_inner.AppendFormatted(value) || Fail());

    /// <summary>Writes the specified value using <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, string? format) => !_failed && (_inner.AppendFormatted(value, format) || Fail());

    /// <summary>Writes the specified value with <paramref name="alignment"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment) => !_failed && (_inner.AppendFormatted(value, alignment) || Fail());

    /// <summary>Writes the specified value with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted<T>(T value, int alignment, string? format) => !_failed && (_inner.AppendFormatted(value, alignment, format) || Fail());

    /// <summary>Writes the specified UTF-16 character span.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value) => !_failed && (_inner.AppendFormatted(value) || Fail());

    /// <summary>Writes the specified UTF-16 character span with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(scoped ReadOnlySpan<char> value, int alignment, string? format = null) => !_failed && (_inner.AppendFormatted(value, alignment, format) || Fail());

    /// <summary>Writes the specified managed string.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value) => !_failed && (_inner.AppendFormatted(value) || Fail());

    /// <summary>Writes the specified managed string with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(string? value, int alignment, string? format = null) => !_failed && (_inner.AppendFormatted(value, alignment, format) || Fail());

    /// <summary>Writes the specified boxed object with <paramref name="alignment"/> and <paramref name="format"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool AppendFormatted(object? value, int alignment = 0, string? format = null) => !_failed && (_inner.AppendFormatted(value, alignment, format) || Fail());

    /// <summary>Finalizes the null-terminated inline UTF-16 buffer, clearing trailing characters (or clearing the entire buffer if formatting overflowed).</summary>
    public bool Complete(out int charsWritten)
    {
        if (_failed || !_buffer[..^1].TryWrite(ref _inner, out charsWritten))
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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private bool Fail()
    {
        _failed = true;
        return false;
    }
}
