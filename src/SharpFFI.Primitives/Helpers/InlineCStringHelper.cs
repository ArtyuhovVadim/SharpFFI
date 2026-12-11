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
    private const int ScratchByteBufferLength = 256;
    private const int ScratchCharBufferLength = 128;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromString(string value, Span<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf8FromUtf16(value, buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer) =>
        WriteUtf8FromUtf16NoEmbeddedNull(value[..Utf16StringView.GetNullTerminatedLength(value)], buffer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OverwriteUtf8FromString(string value, Span<byte> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        OverwriteUtf8FromUtf16(value, buffer);
    }

    public static void OverwriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        if (!TryOverwriteUtf8FromUtf16(value, buffer))
            ThrowUtf8CapacityExceeded(buffer.Length - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer) =>
        WriteUtf8NoEmbeddedNull(utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)], buffer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointer(ReadOnlyPtr<byte> pointer, Span<byte> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    public static void WriteUtf8FromPointerLength(ReadOnlyPtr<byte> pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8(pointer.AsReadOnlySpan(length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char> pointer, Span<byte> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8FromUtf16NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf8FromString([NotNullWhen(true)] string? value, Span<byte> buffer) =>
        value is not null && TryWriteUtf8FromUtf16(value, buffer);

    public static bool TryWriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        var maxByteLength = buffer.Length - 1;

        if (value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (value.Length > maxByteLength ||
            System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true) != OperationStatus.Done)
        {
            return false;
        }

        buffer[bytesWritten..].Clear();
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryOverwriteUtf8FromString([NotNullWhen(true)] string? value, Span<byte> buffer) =>
        value is not null && TryOverwriteUtf8FromUtf16(value, buffer);

    public static bool TryOverwriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        var maxByteLength = buffer.Length - 1;

        if (value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (value.Length > maxByteLength)
            return false;

        int bytesWritten;
        if ((long)value.Length * 3 <= maxByteLength)
        {
            _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out bytesWritten, replaceInvalidSequences: true);
            buffer[bytesWritten..].Clear();
            return true;
        }

        if (maxByteLength <= ScratchByteBufferLength)
        {
            Span<byte> scratch = stackalloc byte[ScratchByteBufferLength];
            if (System.Text.Unicode.Utf8.FromUtf16(value, scratch[..maxByteLength], out _, out bytesWritten, replaceInvalidSequences: true) != OperationStatus.Done)
                return false;

            scratch[..bytesWritten].CopyTo(buffer);
            buffer[bytesWritten..].Clear();
            return true;
        }

        if (Utf8TranscodeHelper.GetUtf8ByteCount(value) > maxByteLength)
            return false;

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
        return true;
    }

    public static bool TryWriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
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
        var maxByteLength = buffer.Length - 1;
        var maxChars = maxByteLength + 1;
        var window = value.Length > maxChars ? value[..maxChars] : value;
        WriteUtf8FromUtf16TruncatedNoEmbeddedNull(window[..Utf16StringView.GetNullTerminatedLength(window)], buffer);
    }

    public static void WriteUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        var maxWindow = maxByteLength + 1;
        var window = utf8Value.Length > maxWindow ? utf8Value[..maxWindow] : utf8Value;
        WriteUtf8TruncatedNoEmbeddedNull(window[..Utf8StringView.GetNullTerminatedLength(window)], buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte> pointer, Span<byte> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8TruncatedNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    public static void WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte> pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8Truncated(pointer.AsReadOnlySpan(length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char> pointer, Span<byte> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        var maxChars = buffer.Length;
        var span = MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value);
        if (span.Length > maxChars)
            span = span[..maxChars];

        WriteUtf8FromUtf16TruncatedNoEmbeddedNull(span, buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromString(string value, Span<char> buffer)
    {
        ArgumentNullException.ThrowIfNull(value);
        WriteUtf16(value, buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer) =>
        WriteUtf16NoEmbeddedNull(value[..Utf16StringView.GetNullTerminatedLength(value)], buffer);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer) =>
        WriteUtf16FromUtf8NoEmbeddedNull(utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)], buffer);

    public static void OverwriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        if (!TryOverwriteUtf16FromUtf8(utf8Value, buffer))
            ThrowUtf16CapacityExceeded(buffer.Length - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointer(ReadOnlyPtr<char> pointer, Span<char> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    public static void WriteUtf16FromPointerLength(ReadOnlyPtr<char> pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16(pointer.AsReadOnlySpan(length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte> pointer, Span<char> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16FromUtf8NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf16FromString([NotNullWhen(true)] string? value, Span<char> buffer) =>
        value is not null && TryWriteUtf16(value, buffer);

    public static bool TryWriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        var maxCharLength = buffer.Length - 1;

        if ((uint)value.Length > (uint)maxCharLength)
            return false;

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
        return true;
    }

    public static bool TryWriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        var maxCharLength = buffer.Length - 1;

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (utf8Value.Length > (long)maxCharLength * 3 ||
            System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true) != OperationStatus.Done)
        {
            return false;
        }

        buffer[charsWritten..].Clear();
        return true;
    }

    public static bool TryOverwriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        var maxCharLength = buffer.Length - 1;

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (utf8Value.Length > (long)maxCharLength * 3)
            return false;

        int charsWritten;
        if (utf8Value.Length <= maxCharLength)
        {
            _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out charsWritten, replaceInvalidSequences: true);
            buffer[charsWritten..].Clear();
            return true;
        }

        if (maxCharLength <= ScratchCharBufferLength)
        {
            Span<char> scratch = stackalloc char[ScratchCharBufferLength];
            if (System.Text.Unicode.Utf8.ToUtf16(utf8Value, scratch[..maxCharLength], out _, out charsWritten, replaceInvalidSequences: true) != OperationStatus.Done)
                return false;

            scratch[..charsWritten].CopyTo(buffer);
            buffer[charsWritten..].Clear();
            return true;
        }

        if (Utf8TranscodeHelper.GetUtf16CharCount(utf8Value) > maxCharLength)
            return false;

        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out charsWritten, replaceInvalidSequences: true);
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
        var maxCharLength = buffer.Length - 1;
        var maxWindow = maxCharLength + 1;
        var window = value.Length > maxWindow ? value[..maxWindow] : value;
        WriteUtf16TruncatedNoEmbeddedNull(window[..Utf16StringView.GetNullTerminatedLength(window)], buffer);
    }

    public static void WriteUtf16FromUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        var maxBytes = (long)maxCharLength * 3 + 1;
        var window = utf8Value.Length > maxBytes ? utf8Value[..(int)maxBytes] : utf8Value;
        WriteUtf16FromUtf8TruncatedNoEmbeddedNull(window[..Utf8StringView.GetNullTerminatedLength(window)], buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointerTruncated(ReadOnlyPtr<char> pointer, Span<char> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16TruncatedNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    public static void WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char> pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16Truncated(pointer.AsReadOnlySpan(length), buffer);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte> pointer, Span<char> buffer)
    {
        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        var maxBytes = (long)(buffer.Length - 1) * 3 + 1;
        var span = MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value);
        if (span.Length > maxBytes)
            span = span[..(int)maxBytes];

        WriteUtf16FromUtf8TruncatedNoEmbeddedNull(span, buffer);
    }

    private static void WriteUtf8FromUtf16NoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (value.IsEmpty)
        {
            buffer.Clear();
            return;
        }

        if (value.Length <= maxByteLength &&
            System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true) == OperationStatus.Done)
        {
            buffer[bytesWritten..].Clear();
            return;
        }

        ThrowUtf8CapacityExceeded(maxByteLength);
    }

    private static void WriteUtf8NoEmbeddedNull(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if ((uint)utf8Value.Length > (uint)maxByteLength)
            ThrowUtf8CapacityExceeded(maxByteLength);

        utf8Value.CopyTo(buffer);
        buffer[utf8Value.Length..].Clear();
    }

    private static void WriteUtf8FromUtf16TruncatedNoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (value.IsEmpty || maxByteLength <= 0)
        {
            buffer.Clear();
            return;
        }

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
    }

    private static void WriteUtf8TruncatedNoEmbeddedNull(scoped ReadOnlySpan<byte> slice, Span<byte> buffer)
    {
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

    private static void WriteUtf16NoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if ((uint)value.Length > (uint)maxCharLength)
            ThrowUtf16CapacityExceeded(maxCharLength);

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
    }

    private static void WriteUtf16FromUtf8NoEmbeddedNull(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return;
        }

        if (utf8Value.Length <= (long)maxCharLength * 3 &&
            System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true) == OperationStatus.Done)
        {
            buffer[charsWritten..].Clear();
            return;
        }

        ThrowUtf16CapacityExceeded(maxCharLength);
    }

    private static void WriteUtf16TruncatedNoEmbeddedNull(scoped ReadOnlySpan<char> slice, Span<char> buffer)
    {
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

    private static void WriteUtf16FromUtf8TruncatedNoEmbeddedNull(scoped ReadOnlySpan<byte> slice, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (slice.IsEmpty || maxCharLength <= 0)
        {
            buffer.Clear();
            return;
        }

        _ = System.Text.Unicode.Utf8.ToUtf16(slice, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true);
        buffer[charsWritten..].Clear();
    }

    [DoesNotReturn]
    private static void ThrowUtf8CapacityExceeded(int maxByteLength) =>
        throw new ArgumentException($"UTF-8 byte sequence exceeds the maximum inline C-string byte length ({maxByteLength}).");

    [DoesNotReturn]
    private static void ThrowUtf16CapacityExceeded(int maxCharLength) =>
        throw new ArgumentException($"UTF-16 character sequence exceeds the maximum inline C-string character length ({maxCharLength}).");
}
