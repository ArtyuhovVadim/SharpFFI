using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

#pragma warning disable CS1591

namespace SharpFFI.Primitives.Helpers;

[EditorBrowsable(EditorBrowsableState.Never)]
public static unsafe class InlineCStringHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromString(string value, Span<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf8FromUtf16(value, buffer);
    }

    public static void WriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        value = value[..Utf16StringView.GetLength(value)];
        var maxByteLength = buffer.Length - 1;

        if (value.IsEmpty)
        {
            buffer.Clear();
            return;
        }

        if (value.Length > maxByteLength || ((long)value.Length * 3 > maxByteLength && Encoding.UTF8.GetByteCount(value) > maxByteLength))
            ThrowUtf8CapacityExceeded(maxByteLength);

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
    }

    public static void WriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxByteLength = buffer.Length - 1;

        if ((uint)utf8Value.Length > (uint)maxByteLength)
            ThrowUtf8CapacityExceeded(maxByteLength);

        utf8Value.CopyTo(buffer);
        buffer[utf8Value.Length..].Clear();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointer(byte* pointer, Span<byte> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    public static void WriteUtf8FromPointerLength(byte* pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer is null)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8(new ReadOnlySpan<byte>(pointer, length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16Pointer(char* pointer, Span<byte> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8FromUtf16(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf8FromString([NotNullWhen(true)] string? value, Span<byte> buffer) =>
        value is not null && TryWriteUtf8FromUtf16(value, buffer);

    public static bool TryWriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        value = value[..Utf16StringView.GetLength(value)];
        var maxByteLength = buffer.Length - 1;

        if (value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (value.Length > maxByteLength || ((long)value.Length * 3 > maxByteLength && Encoding.UTF8.GetByteCount(value) > maxByteLength))
            return false;

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
        return true;
    }

    public static bool TryWriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxByteLength = buffer.Length - 1;

        if ((uint)utf8Value.Length > (uint)maxByteLength)
            return false;

        utf8Value.CopyTo(buffer);
        buffer[utf8Value.Length..].Clear();
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromStringTruncated(string value, Span<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf8FromUtf16Truncated(value, buffer);
    }

    public static void WriteUtf8FromUtf16Truncated(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        value = value[..Utf16StringView.GetLength(value)];
        var maxByteLength = buffer.Length - 1;

        if (value.IsEmpty || maxByteLength <= 0)
        {
            buffer.Clear();
            return;
        }

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
    }

    public static void WriteUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var slice = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxByteLength = buffer.Length - 1;

        if (slice.Length > maxByteLength)
        {
            slice = slice[..maxByteLength];
            if (Rune.DecodeLastFromUtf8(slice, out _, out var incompleteBytes) == OperationStatus.NeedMoreData)
                slice = slice[..^incompleteBytes];
        }

        slice.CopyTo(buffer);
        buffer[slice.Length..].Clear();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointerTruncated(byte* pointer, Span<byte> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8Truncated(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    public static void WriteUtf8FromPointerLengthTruncated(byte* pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer is null)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8Truncated(new ReadOnlySpan<byte>(pointer, length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16PointerTruncated(char* pointer, Span<byte> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8FromUtf16Truncated(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromString(string value, Span<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf16(value, buffer);
    }

    public static void WriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        value = value[..Utf16StringView.GetLength(value)];
        var maxCharLength = buffer.Length - 1;

        if ((uint)value.Length > (uint)maxCharLength)
            ThrowUtf16CapacityExceeded(maxCharLength);

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
    }

    public static void WriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxCharLength = buffer.Length - 1;

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return;
        }

        if (utf8Value.Length > (long)maxCharLength * 3 || (utf8Value.Length > maxCharLength && Encoding.UTF8.GetCharCount(utf8Value) > maxCharLength))
            ThrowUtf16CapacityExceeded(maxCharLength);

        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true);
        buffer[charsWritten..].Clear();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointer(char* pointer, Span<char> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    public static void WriteUtf16FromPointerLength(char* pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer is null)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16(new ReadOnlySpan<char>(pointer, length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8Pointer(byte* pointer, Span<char> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16FromUtf8(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf16FromString([NotNullWhen(true)] string? value, Span<char> buffer) =>
        value is not null && TryWriteUtf16(value, buffer);

    public static bool TryWriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        value = value[..Utf16StringView.GetLength(value)];
        var maxCharLength = buffer.Length - 1;

        if ((uint)value.Length > (uint)maxCharLength)
            return false;

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
        return true;
    }

    public static bool TryWriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxCharLength = buffer.Length - 1;

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (utf8Value.Length > (long)maxCharLength * 3 || (utf8Value.Length > maxCharLength && Encoding.UTF8.GetCharCount(utf8Value) > maxCharLength))
            return false;

        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true);
        buffer[charsWritten..].Clear();
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromStringTruncated(string value, Span<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf16Truncated(value, buffer);
    }

    public static void WriteUtf16Truncated(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        var slice = value[..Utf16StringView.GetLength(value)];
        var maxCharLength = buffer.Length - 1;

        if (slice.Length > maxCharLength)
        {
            slice = slice[..maxCharLength];
            if (slice.Length > 0 && char.IsHighSurrogate(slice[^1]))
                slice = slice[..^1];
        }

        slice.CopyTo(buffer);
        buffer[slice.Length..].Clear();
    }

    public static void WriteUtf16FromUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var slice = utf8Value[..Utf8StringView.GetLength(utf8Value)];
        var maxCharLength = buffer.Length - 1;

        if (slice.IsEmpty || maxCharLength <= 0)
        {
            buffer.Clear();
            return;
        }

        _ = System.Text.Unicode.Utf8.ToUtf16(slice, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true);
        buffer[charsWritten..].Clear();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointerTruncated(char* pointer, Span<char> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16Truncated(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    public static void WriteUtf16FromPointerLengthTruncated(char* pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer is null)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16Truncated(new ReadOnlySpan<char>(pointer, length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8PointerTruncated(byte* pointer, Span<char> buffer)
    {
        if (pointer is null)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16FromUtf8Truncated(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer), buffer);
    }

    [DoesNotReturn]
    private static void ThrowUtf8CapacityExceeded(int maxByteLength) =>
        throw new ArgumentException($"UTF-8 byte sequence exceeds the maximum inline C-string byte length ({maxByteLength}).");

    [DoesNotReturn]
    private static void ThrowUtf16CapacityExceeded(int maxCharLength) =>
        throw new ArgumentException($"UTF-16 character sequence exceeds the maximum inline C-string character length ({maxCharLength}).");
}
