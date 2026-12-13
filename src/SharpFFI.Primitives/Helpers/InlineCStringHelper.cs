using System.Buffers;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using SharpFFI.Primitives.Utf16;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Helpers;

/// <summary>
/// Provides low-level infrastructure helpers used by source-generated inline UTF-8 and UTF-16 C-string structs.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static unsafe class InlineCStringHelper
{
    private const int ScratchByteBufferLength = 256;
    private const int ScratchCharBufferLength = 128;

    /// <summary>Encodes <paramref name="value"/> as null-terminated UTF-8 into <paramref name="buffer"/>, clearing trailing bytes (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromString(string? value, Span<byte> buffer) => WriteUtf8FromUtf16(value, buffer);

    /// <summary>Encodes <paramref name="value"/> (up to the first embedded null) as null-terminated UTF-8 into <paramref name="buffer"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            ThrowUtf8CapacityExceeded(0);

        if (value.Length > maxByteLength)
        {
            var nullIndex = value[..buffer.Length].IndexOf('\0');
            if (nullIndex < 0)
            {
                ThrowUtf8CapacityExceeded(maxByteLength);
            }

            value = value[..nullIndex];
        }
        else
        {
            value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        }

        WriteUtf8FromUtf16NoEmbeddedNull(value, buffer);
    }

    /// <summary>Atomically overwrites <paramref name="buffer"/> with <paramref name="value"/> encoded as null-terminated UTF-8, preserving prior content on failure (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void OverwriteUtf8FromString(string? value, Span<byte> buffer) => OverwriteUtf8FromUtf16(value, buffer);

    /// <summary>Atomically overwrites <paramref name="buffer"/> with <paramref name="value"/> encoded as null-terminated UTF-8, preserving prior content on failure.</summary>
    public static void OverwriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        if (!TryOverwriteUtf8FromUtf16(value, buffer))
            ThrowUtf8CapacityExceeded(Math.Max(0, buffer.Length - 1));
    }

    /// <summary>Copies <paramref name="utf8Value"/> (up to the first embedded null) into <paramref name="buffer"/> as null-terminated UTF-8.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            ThrowUtf8CapacityExceeded(0);

        if (utf8Value.Length > maxByteLength)
        {
            var nullIndex = utf8Value[..buffer.Length].IndexOf((byte)0);
            if (nullIndex < 0)
            {
                ThrowUtf8CapacityExceeded(maxByteLength);
            }

            utf8Value = utf8Value[..nullIndex];
        }
        else
        {
            utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        }

        WriteUtf8NoEmbeddedNull(utf8Value, buffer);
    }

    /// <summary>Copies a null-terminated UTF-8 pointer into <paramref name="buffer"/>, treating null as empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointer(ReadOnlyPtr<byte> pointer, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Copies up to <paramref name="length"/> UTF-8 bytes from <paramref name="pointer"/> into <paramref name="buffer"/>.</summary>
    public static void WriteUtf8FromPointerLength(ReadOnlyPtr<byte> pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8(pointer.AsReadOnlySpan(length), buffer);
    }

    /// <summary>Encodes a null-terminated UTF-16 pointer into <paramref name="buffer"/> as UTF-8, treating null as empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16Pointer(ReadOnlyPtr<char> pointer, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8FromUtf16NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Attempts to encode <paramref name="value"/> as null-terminated UTF-8 into <paramref name="buffer"/> (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf8FromString(string? value, Span<byte> buffer) => TryWriteUtf8FromUtf16(value, buffer);

    /// <summary>Attempts to encode <paramref name="value"/> as null-terminated UTF-8 into <paramref name="buffer"/>.</summary>
    public static bool TryWriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            return false;

        if (value.Length > maxByteLength)
        {
            var nullIndex = value[..buffer.Length].IndexOf('\0');
            if (nullIndex < 0)
            {
                return false;
            }

            value = value[..nullIndex];
        }
        else
        {
            value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        }

        if (value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out var bytesWritten, replaceInvalidSequences: true) != OperationStatus.Done)
            return false;

        buffer[bytesWritten..].Clear();
        return true;
    }

    /// <summary>Attempts to atomically overwrite <paramref name="buffer"/> with <paramref name="value"/> encoded as null-terminated UTF-8 (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryOverwriteUtf8FromString(string? value, Span<byte> buffer) => TryOverwriteUtf8FromUtf16(value, buffer);

    /// <summary>Attempts to atomically overwrite <paramref name="buffer"/> with <paramref name="value"/> encoded as null-terminated UTF-8, preserving prior content on failure.</summary>
    public static bool TryOverwriteUtf8FromUtf16(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            return false;

        if (value.Length > maxByteLength)
        {
            var nullIndex = value[..buffer.Length].IndexOf('\0');
            if (nullIndex < 0)
            {
                return false;
            }

            value = value[..nullIndex];
        }
        else
        {
            value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        }

        if (value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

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
            {
                return false;
            }

            scratch[..bytesWritten].CopyTo(buffer);
            buffer[bytesWritten..].Clear();
            return true;
        }

        if (value.Length <= Utf8TranscodeHelper.MaxSinglePassChars)
        {
            Span<byte> wideScratch = stackalloc byte[Utf8TranscodeHelper.MaxSinglePassUtf8ScratchBytes];
            bytesWritten = Utf8TranscodeHelper.TranscodeUtf16ToUtf8Scratch(value, wideScratch);
            if (bytesWritten > maxByteLength)
            {
                return false;
            }

            wideScratch[..bytesWritten].CopyTo(buffer);
            buffer[bytesWritten..].Clear();
            return true;
        }

        if (Utf8TranscodeHelper.GetUtf8ByteCount(value) > maxByteLength)
            return false;

        _ = System.Text.Unicode.Utf8.FromUtf16(value, buffer[..maxByteLength], out _, out bytesWritten, replaceInvalidSequences: true);
        buffer[bytesWritten..].Clear();
        return true;
    }

    /// <summary>Attempts to copy <paramref name="utf8Value"/> (up to the first embedded null) as null-terminated UTF-8 into <paramref name="buffer"/>.</summary>
    public static bool TryWriteUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            return false;

        if (utf8Value.Length > maxByteLength)
        {
            var nullIndex = utf8Value[..buffer.Length].IndexOf((byte)0);
            if (nullIndex < 0)
            {
                return false;
            }

            utf8Value = utf8Value[..nullIndex];
        }
        else
        {
            utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        }

        utf8Value.CopyTo(buffer);
        buffer[utf8Value.Length..].Clear();
        return true;
    }

    /// <summary>Encodes <paramref name="value"/> into <paramref name="buffer"/> as null-terminated UTF-8, truncating cleanly on rune boundaries (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromStringTruncated(string? value, Span<byte> buffer) => WriteUtf8FromUtf16Truncated(value, buffer);

    /// <summary>Encodes <paramref name="value"/> into <paramref name="buffer"/> as null-terminated UTF-8, truncating cleanly on rune boundaries.</summary>
    public static void WriteUtf8FromUtf16Truncated(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        var maxChars = buffer.Length;
        var window = value.Length > maxChars ? value[..maxChars] : value;
        WriteUtf8FromUtf16TruncatedNoEmbeddedNull(window[..Utf16StringView.GetNullTerminatedLength(window)], buffer);
    }

    /// <summary>Copies <paramref name="utf8Value"/> into <paramref name="buffer"/> as null-terminated UTF-8, truncating cleanly on rune boundaries.</summary>
    public static void WriteUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        var maxWindow = buffer.Length;
        var window = utf8Value.Length > maxWindow ? utf8Value[..maxWindow] : utf8Value;
        WriteUtf8TruncatedNoEmbeddedNull(window[..Utf8StringView.GetNullTerminatedLength(window)], buffer);
    }

    /// <summary>Copies a null-terminated UTF-8 pointer into <paramref name="buffer"/>, truncating cleanly on rune boundaries.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromPointerTruncated(ReadOnlyPtr<byte> pointer, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf8TruncatedNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Copies up to <paramref name="length"/> UTF-8 bytes from <paramref name="pointer"/> into <paramref name="buffer"/>, truncating cleanly on rune boundaries.</summary>
    public static void WriteUtf8FromPointerLengthTruncated(ReadOnlyPtr<byte> pointer, int length, Span<byte> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf8Truncated(pointer.AsReadOnlySpan(length), buffer);
    }

    /// <summary>Encodes a null-terminated UTF-16 pointer into <paramref name="buffer"/> as UTF-8, truncating cleanly on rune boundaries.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf8FromUtf16PointerTruncated(ReadOnlyPtr<char> pointer, Span<byte> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf8CapacityExceeded(0);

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

    /// <summary>Copies <paramref name="value"/> as null-terminated UTF-16 into <paramref name="buffer"/>, clearing trailing elements (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromString(string? value, Span<char> buffer) => WriteUtf16(value, buffer);

    /// <summary>Copies <paramref name="value"/> (up to the first embedded null) as null-terminated UTF-16 into <paramref name="buffer"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            ThrowUtf16CapacityExceeded(0);

        if (value.Length > maxCharLength)
        {
            var nullIndex = value[..buffer.Length].IndexOf('\0');
            if (nullIndex < 0)
            {
                ThrowUtf16CapacityExceeded(maxCharLength);
            }

            value = value[..nullIndex];
        }
        else
        {
            value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        }

        WriteUtf16NoEmbeddedNull(value, buffer);
    }

    /// <summary>Decodes <paramref name="utf8Value"/> (up to the first embedded null) into <paramref name="buffer"/> as null-terminated UTF-16.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            ThrowUtf16CapacityExceeded(0);

        var maxUtf8Length = (long)maxCharLength * 3;
        if (utf8Value.Length > maxUtf8Length)
        {
            var nullIndex = utf8Value[..(int)(maxUtf8Length + 1)].IndexOf((byte)0);
            if (nullIndex < 0)
            {
                ThrowUtf16CapacityExceeded(maxCharLength);
            }

            utf8Value = utf8Value[..nullIndex];
        }
        else
        {
            utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        }

        WriteUtf16FromUtf8NoEmbeddedNull(utf8Value, buffer);
    }

    /// <summary>Atomically overwrites <paramref name="buffer"/> with <paramref name="utf8Value"/> decoded as null-terminated UTF-16, preserving prior content on failure.</summary>
    public static void OverwriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        if (!TryOverwriteUtf16FromUtf8(utf8Value, buffer))
            ThrowUtf16CapacityExceeded(Math.Max(0, buffer.Length - 1));
    }

    /// <summary>Copies a null-terminated UTF-16 pointer into <paramref name="buffer"/>, treating null as empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointer(ReadOnlyPtr<char> pointer, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Copies up to <paramref name="length"/> UTF-16 characters from <paramref name="pointer"/> into <paramref name="buffer"/>.</summary>
    public static void WriteUtf16FromPointerLength(ReadOnlyPtr<char> pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16(pointer.AsReadOnlySpan(length), buffer);
    }

    /// <summary>Decodes a null-terminated UTF-8 pointer into <paramref name="buffer"/> as UTF-16, treating null as empty.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8Pointer(ReadOnlyPtr<byte> pointer, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16FromUtf8NoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Attempts to copy <paramref name="value"/> as null-terminated UTF-16 into <paramref name="buffer"/> (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWriteUtf16FromString(string? value, Span<char> buffer) => TryWriteUtf16(value, buffer);

    /// <summary>Attempts to copy <paramref name="value"/> (up to the first embedded null) as null-terminated UTF-16 into <paramref name="buffer"/>.</summary>
    public static bool TryWriteUtf16(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            return false;

        if (value.Length > maxCharLength)
        {
            var nullIndex = value[..buffer.Length].IndexOf('\0');
            if (nullIndex < 0)
            {
                return false;
            }

            value = value[..nullIndex];
        }
        else
        {
            value = value[..Utf16StringView.GetNullTerminatedLength(value)];
        }

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
        return true;
    }

    /// <summary>Attempts to decode <paramref name="utf8Value"/> as null-terminated UTF-16 into <paramref name="buffer"/>.</summary>
    public static bool TryWriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            return false;

        var maxUtf8Length = (long)maxCharLength * 3;
        if (utf8Value.Length > maxUtf8Length)
        {
            var nullIndex = utf8Value[..(int)(maxUtf8Length + 1)].IndexOf((byte)0);
            if (nullIndex < 0)
            {
                return false;
            }

            utf8Value = utf8Value[..nullIndex];
        }
        else
        {
            utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        }

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

        if (System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out var charsWritten, replaceInvalidSequences: true) != OperationStatus.Done)
            return false;

        buffer[charsWritten..].Clear();
        return true;
    }

    /// <summary>Attempts to atomically overwrite <paramref name="buffer"/> with <paramref name="utf8Value"/> decoded as null-terminated UTF-16, preserving prior content on failure.</summary>
    public static bool TryOverwriteUtf16FromUtf8(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            return false;

        var maxUtf8Length = (long)maxCharLength * 3;
        if (utf8Value.Length > maxUtf8Length)
        {
            var nullIndex = utf8Value[..(int)(maxUtf8Length + 1)].IndexOf((byte)0);
            if (nullIndex < 0)
            {
                return false;
            }

            utf8Value = utf8Value[..nullIndex];
        }
        else
        {
            utf8Value = utf8Value[..Utf8StringView.GetNullTerminatedLength(utf8Value)];
        }

        if (utf8Value.IsEmpty)
        {
            buffer.Clear();
            return true;
        }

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
            {
                return false;
            }

            scratch[..charsWritten].CopyTo(buffer);
            buffer[charsWritten..].Clear();
            return true;
        }

        if (utf8Value.Length <= Utf8TranscodeHelper.MaxSinglePassUtf8Bytes)
        {
            Span<char> wideScratch = stackalloc char[Utf8TranscodeHelper.MaxSinglePassUtf8Bytes];
            charsWritten = Utf8TranscodeHelper.TranscodeUtf8ToUtf16Scratch(utf8Value, wideScratch);
            if (charsWritten > maxCharLength)
            {
                return false;
            }

            wideScratch[..charsWritten].CopyTo(buffer);
            buffer[charsWritten..].Clear();
            return true;
        }

        if (Utf8TranscodeHelper.GetUtf16CharCount(utf8Value) > maxCharLength)
            return false;

        _ = System.Text.Unicode.Utf8.ToUtf16(utf8Value, buffer[..maxCharLength], out _, out charsWritten, replaceInvalidSequences: true);
        buffer[charsWritten..].Clear();
        return true;
    }

    /// <summary>Copies <paramref name="value"/> into <paramref name="buffer"/> as null-terminated UTF-16, truncating cleanly on surrogate boundaries (treating <see langword="null"/> as empty).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromStringTruncated(string? value, Span<char> buffer) => WriteUtf16Truncated(value, buffer);

    /// <summary>Copies <paramref name="value"/> into <paramref name="buffer"/> as null-terminated UTF-16, truncating cleanly on surrogate boundaries.</summary>
    public static void WriteUtf16Truncated(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        var maxWindow = buffer.Length;
        var window = value.Length > maxWindow ? value[..maxWindow] : value;
        WriteUtf16TruncatedNoEmbeddedNull(window[..Utf16StringView.GetNullTerminatedLength(window)], buffer);
    }

    /// <summary>Decodes <paramref name="utf8Value"/> into <paramref name="buffer"/> as null-terminated UTF-16, truncating cleanly on surrogate boundaries.</summary>
    public static void WriteUtf16FromUtf8Truncated(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        var maxBytes = (long)(buffer.Length - 1) * 3 + 1;
        var window = utf8Value.Length > maxBytes ? utf8Value[..(int)maxBytes] : utf8Value;
        WriteUtf16FromUtf8TruncatedNoEmbeddedNull(window[..Utf8StringView.GetNullTerminatedLength(window)], buffer);
    }

    /// <summary>Copies a null-terminated UTF-16 pointer into <paramref name="buffer"/>, truncating cleanly on surrogate boundaries.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromPointerTruncated(ReadOnlyPtr<char> pointer, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        if (pointer.IsNull)
        {
            buffer.Clear();
            return;
        }

        WriteUtf16TruncatedNoEmbeddedNull(MemoryMarshal.CreateReadOnlySpanFromNullTerminated(pointer.Value), buffer);
    }

    /// <summary>Copies up to <paramref name="length"/> UTF-16 characters from <paramref name="pointer"/> into <paramref name="buffer"/>, truncating cleanly on surrogate boundaries.</summary>
    public static void WriteUtf16FromPointerLengthTruncated(ReadOnlyPtr<char> pointer, int length, Span<char> buffer)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

        if (length == 0)
        {
            buffer.Clear();
            return;
        }

        if (pointer.IsNull)
            throw new ArgumentNullException(nameof(pointer));

        WriteUtf16Truncated(pointer.AsReadOnlySpan(length), buffer);
    }

    /// <summary>Decodes a null-terminated UTF-8 pointer into <paramref name="buffer"/> as UTF-16, truncating cleanly on surrogate boundaries.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void WriteUtf16FromUtf8PointerTruncated(ReadOnlyPtr<byte> pointer, Span<char> buffer)
    {
        if (buffer.IsEmpty)
            ThrowUtf16CapacityExceeded(0);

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteUtf8FromUtf16NoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0)
            ThrowUtf8CapacityExceeded(0);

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteUtf8NoEmbeddedNull(scoped ReadOnlySpan<byte> utf8Value, Span<byte> buffer)
    {
        var maxByteLength = buffer.Length - 1;
        if (maxByteLength < 0 || utf8Value.Length > maxByteLength)
            ThrowUtf8CapacityExceeded(Math.Max(0, maxByteLength));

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

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteUtf16NoEmbeddedNull(scoped ReadOnlySpan<char> value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0 || value.Length > maxCharLength)
            ThrowUtf16CapacityExceeded(Math.Max(0, maxCharLength));

        value.CopyTo(buffer);
        buffer[value.Length..].Clear();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteUtf16FromUtf8NoEmbeddedNull(scoped ReadOnlySpan<byte> utf8Value, Span<char> buffer)
    {
        var maxCharLength = buffer.Length - 1;
        if (maxCharLength < 0)
            ThrowUtf16CapacityExceeded(0);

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
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowUtf8CapacityExceeded(int maxByteLength) => throw new ArgumentException($"UTF-8 byte sequence exceeds the maximum inline C-string byte length ({maxByteLength}).");

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowUtf16CapacityExceeded(int maxCharLength) => throw new ArgumentException($"UTF-16 character sequence exceeds the maximum inline C-string character length ({maxCharLength}).");
}
