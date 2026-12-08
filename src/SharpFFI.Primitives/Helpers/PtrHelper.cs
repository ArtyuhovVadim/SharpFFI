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
                count++;
        }
        else if (sizeof(T) == sizeof(ulong))
        {
            var p = (ulong*)pointer;
            while (p[count] != 0)
                count++;
        }
        else
        {
            while (!IsZero(pointer + count))
                count++;
        }

        return checked((int)count);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsZero<T>(T* element) where T : unmanaged
    {
        if (sizeof(T) == 16)
            return *(UInt128*)element == default;

        return !new ReadOnlySpan<byte>(element, sizeof(T)).ContainsAnyExcept((byte)0);
    }
}
