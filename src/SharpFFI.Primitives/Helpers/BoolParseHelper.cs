using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Helpers;

internal static class BoolParseHelper
{
    private const int TrueLength = 4;
    private const int FalseLength = 5;
    private const int FalseLastByteIndex = FalseLength - 1;
    private const byte AsciiCaseBit = 'a' - 'A';
    private const uint AsciiCaseMask32 = AsciiCaseBit * 0x01010101u;
    private const uint TrueLowerLittleEndian = 't' | ((uint)'r' << 8) | ((uint)'u' << 16) | ((uint)'e' << 24);
    private const uint FalsLowerLittleEndian = 'f' | ((uint)'a' << 8) | ((uint)'l' << 16) | ((uint)'s' << 24);
    private const byte LowerELetter = (byte)'e';
    private const byte NullByte = (byte)'\0';
    private const byte SpaceByte = (byte)' ';
    private const byte HorizontalTabByte = (byte)'\t';
    private const byte CarriageReturnByte = (byte)'\r';
    private const byte AsciiUpperBound = 0x80;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TryParseUtf8(ReadOnlySpan<byte> utf8Text)
    {
        var length = utf8Text.Length;
        if (length == TrueLength)
            return IsTrueExact(utf8Text) ? 1 : -1;

        if (length == FalseLength)
        {
            if (IsFalseExact(utf8Text))
            {
                return 0;
            }

            if ((IsTrueExact(utf8Text) && IsAsciiWhiteSpaceOrNull(utf8Text[FalseLastByteIndex])) ||
                (IsAsciiWhiteSpaceOrNull(utf8Text[0]) && IsTrueExact(utf8Text[1..])))
            {
                return 1;
            }

            return -1;
        }

        return length > FalseLength ? TryParseUtf8Slow(utf8Text) : -1;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int TryParseUtf8Slow(ReadOnlySpan<byte> utf8Text)
    {
        var trimmed = TrimWhiteSpaceAndNull(utf8Text);
        if (trimmed.Length == TrueLength && IsTrueExact(trimmed))
            return 1;

        if (trimmed.Length == FalseLength && IsFalseExact(trimmed))
            return 0;

        return -1;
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
            {
                break;
            }

            if (Rune.DecodeFromUtf8(utf8Text[start..end], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
            {
                break;
            }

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
            {
                break;
            }

            if (Rune.DecodeLastFromUtf8(utf8Text[start..end], out var rune, out var consumed) != OperationStatus.Done || !Rune.IsWhiteSpace(rune))
            {
                break;
            }

            end -= consumed;
        }

        return utf8Text[start..end];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsAsciiWhiteSpaceOrNull(byte value) => value == SpaceByte || value == NullByte || (uint)(value - HorizontalTabByte) <= CarriageReturnByte - HorizontalTabByte;
}
