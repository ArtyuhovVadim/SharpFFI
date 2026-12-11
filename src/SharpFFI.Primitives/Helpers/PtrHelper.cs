using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SharpFFI.Primitives.Helpers;

internal static unsafe class PtrHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int GetNullTerminatedLength<T>(T* pointer) where T : unmanaged
    {
        if (pointer is null)
            return 0;

        if (sizeof(T) == sizeof(byte))
            return MemoryMarshal.CreateReadOnlySpanFromNullTerminated((byte*)pointer).Length;

        if (sizeof(T) == sizeof(char))
            return MemoryMarshal.CreateReadOnlySpanFromNullTerminated((char*)pointer).Length;

        nuint count = 0;
        if (sizeof(T) == sizeof(uint))
        {
            var p = (uint*)pointer;
            while (p[count] != 0)
            {
                count++;
            }
        }
        else if (sizeof(T) == sizeof(ulong))
        {
            var p = (ulong*)pointer;
            while (p[count] != 0)
            {
                count++;
            }
        }
        else
        {
            while (!IsZero(pointer + count))
            {
                count++;
            }
        }

        if (count > int.MaxValue)
            ThrowNullTerminatedSpanTooLong();

        return (int)count;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string Format(nuint address, string? format, IFormatProvider? formatProvider) => string.IsNullOrEmpty(format) ? $"0x{address:X}" : address.ToString(format, formatProvider);

    public static bool TryFormat(nuint address, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (!format.IsEmpty)
            return address.TryFormat(destination, out charsWritten, format, provider);

        if (destination.Length >= 3 && address.TryFormat(destination[2..], out var hexChars, "X", provider))
        {
            destination[0] = '0';
            destination[1] = 'x';
            charsWritten = hexChars + 2;
            return true;
        }

        charsWritten = 0;
        return false;
    }

    public static bool TryFormat(nuint address, Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (!format.IsEmpty)
            return address.TryFormat(utf8Destination, out bytesWritten, format, provider);

        if (utf8Destination.Length >= 3 && address.TryFormat(utf8Destination[2..], out var hexBytes, "X", provider))
        {
            utf8Destination[0] = (byte)'0';
            utf8Destination[1] = (byte)'x';
            bytesWritten = hexBytes + 2;
            return true;
        }

        bytesWritten = 0;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static string FormatSpan(nuint address, nuint length, string? format, IFormatProvider? formatProvider) => $"{Format(address, format, formatProvider)}[{length.ToString(formatProvider)}]";

    public static bool TryFormatSpan(nuint address, nuint length, Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (TryFormat(address, destination, out var addrChars, format, provider) &&
            destination.Length - addrChars >= 3)
        {
            destination[addrChars] = '[';
            if (length.TryFormat(destination[(addrChars + 1)..^1], out var lenChars, default, provider))
            {
                var closeIndex = addrChars + 1 + lenChars;
                destination[closeIndex] = ']';
                charsWritten = closeIndex + 1;
                return true;
            }
        }

        charsWritten = 0;
        return false;
    }

    public static bool TryFormatSpan(nuint address, nuint length, Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
    {
        if (TryFormat(address, utf8Destination, out var addrBytes, format, provider) &&
            utf8Destination.Length - addrBytes >= 3)
        {
            utf8Destination[addrBytes] = (byte)'[';
            if (length.TryFormat(utf8Destination[(addrBytes + 1)..^1], out var lenBytes, default, provider))
            {
                var closeIndex = addrBytes + 1 + lenBytes;
                utf8Destination[closeIndex] = (byte)']';
                bytesWritten = closeIndex + 1;
                return true;
            }
        }

        bytesWritten = 0;
        return false;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsZero<T>(T* element) where T : unmanaged
    {
        if (sizeof(T) == 16)
            return *(UInt128*)element == default;

        return !new ReadOnlySpan<byte>(element, sizeof(T)).ContainsAnyExcept((byte)0);
    }

    [DoesNotReturn]
    private static void ThrowNullTerminatedSpanTooLong() => throw new ArgumentException("The null-terminated sequence exceeds Int32.MaxValue elements.");
}
