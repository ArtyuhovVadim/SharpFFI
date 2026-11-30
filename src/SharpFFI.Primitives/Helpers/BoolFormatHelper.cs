using System.Buffers.Binary;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Helpers;

internal static class BoolFormatHelper
{
    private const int TrueLength = 4;
    private const int FalseLength = 5;
    private const int FalseLastByteIndex = FalseLength - 1;

    private const uint TruePascalLittleEndian = 'T' | ((uint)'r' << 8) | ((uint)'u' << 16) | ((uint)'e' << 24);
    private const uint FalsPascalLittleEndian = 'F' | ((uint)'a' << 8) | ((uint)'l' << 16) | ((uint)'s' << 24);
    private const byte LowerELetter = (byte)'e';

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryFormatUtf8(bool value, Span<byte> utf8Destination, out int bytesWritten)
    {
        if (value)
        {
            if (utf8Destination.Length < TrueLength)
            {
                bytesWritten = 0;
                return false;
            }

            BinaryPrimitives.WriteUInt32LittleEndian(utf8Destination, TruePascalLittleEndian);
            bytesWritten = TrueLength;
            return true;
        }

        if (utf8Destination.Length < FalseLength)
        {
            bytesWritten = 0;
            return false;
        }

        BinaryPrimitives.WriteUInt32LittleEndian(utf8Destination, FalsPascalLittleEndian);
        utf8Destination[FalseLastByteIndex] = LowerELetter;
        bytesWritten = FalseLength;
        return true;
    }
}
