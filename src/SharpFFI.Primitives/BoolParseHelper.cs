using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives;

internal static class BoolParseHelper
{
    private const int TrueLength = 4;
    private const int FalseLength = 5;
    private const int FalseLastByteIndex = FalseLength - 1;
    private const byte AsciiCaseBit = 'a' - 'A';
    private const uint AsciiCaseMask32 = AsciiCaseBit * 0x01010101u;
    private const uint TrueLowerLittleEndian = (uint)'t' | ((uint)'r' << 8) | ((uint)'u' << 16) | ((uint)'e' << 24);
    private const uint FalsLowerLittleEndian = (uint)'f' | ((uint)'a' << 8) | ((uint)'l' << 16) | ((uint)'s' << 24);
    private const byte LowerELetter = (byte)'e';
    private const byte NullByte = (byte)'\0';
    private const byte SpaceByte = (byte)' ';
    private const byte HorizontalTabByte = (byte)'\t';
    private const byte CarriageReturnByte = (byte)'\r';
    private const byte AsciiUpperBound = 0x80;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryParseUtf8(ReadOnlySpan<byte> utf8Text, out bool value)
    {
        var length = utf8Text.Length;
        if (length == TrueLength)
        {
            var isTrue = IsTrueExact(utf8Text);
            value = isTrue;
            return isTrue;
        }

        if (length == FalseLength && IsFalseExact(utf8Text))
        {
            value = false;
            return true;
        }

        if (length < FalseLength)
        {
            value = false;
            return false;
        }

        return TryParseUtf8Slow(utf8Text, out value);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool TryParseUtf8Slow(ReadOnlySpan<byte> utf8Text, out bool value)
    {
        var trimmed = TrimWhiteSpaceAndNull(utf8Text);
        if (trimmed.Length == TrueLength && IsTrueExact(trimmed))
        {
            value = true;
            return true;
        }

        if (trimmed.Length == FalseLength && IsFalseExact(trimmed))
        {
            value = false;
            return true;
        }

        value = false;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsTrueExact(ReadOnlySpan<byte> span) => (BinaryPrimitives.ReadUInt32LittleEndian(span) | AsciiCaseMask32) == TrueLowerLittleEndian;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsFalseExact(ReadOnlySpan<byte> span) => (BinaryPrimitives.ReadUInt32LittleEndian(span) | AsciiCaseMask32) == FalsLowerLittleEndian && (span[FalseLastByteIndex] | AsciiCaseBit) == LowerELetter;

    private static ReadOnlySpan<byte> TrimWhiteSpaceAndNull(ReadOnlySpan<byte> utf8Text)
    {
        var start = 0;
        var end = utf8Text.Length;

        while (start < end)
        {
            var b = utf8Text[start];
            if (IsAsciiWhiteSpaceOrNull(b))
            {
                start++;
                continue;
            }

            if (b < AsciiUpperBound)
                break;

            if (Rune.DecodeFromUtf8(utf8Text[start..end], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
                break;

            start += consumed;
        }

        while (end > start)
        {
            var b = utf8Text[end - 1];
            if (IsAsciiWhiteSpaceOrNull(b))
            {
                end--;
                continue;
            }

            if (b < AsciiUpperBound)
                break;

            if (Rune.DecodeLastFromUtf8(utf8Text[start..end], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
                break;

            end -= consumed;
        }

        return utf8Text[start..end];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsAsciiWhiteSpaceOrNull(byte value) => value == SpaceByte || value == NullByte || (uint)(value - HorizontalTabByte) <= CarriageReturnByte - HorizontalTabByte;
}
