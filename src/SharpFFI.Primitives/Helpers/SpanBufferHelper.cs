using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics;

namespace SharpFFI.Primitives.Helpers;

/// <summary>
/// Provides unchecked contiguous span and element-reference helpers for source-generated inline buffers.
/// </summary>
[EditorBrowsable(EditorBrowsableState.Never)]
public static class SpanBufferHelper
{
    /// <summary>
    /// Returns an unchecked mutable reference to the element at <paramref name="index"/> relative to <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref TItem GetItemRef<TItem>(ref TItem first, int index) => ref Unsafe.Add(ref first, (nint)(uint)index);

    /// <summary>
    /// Creates an unchecked mutable span of <paramref name="length"/> elements starting at <paramref name="start"/> relative to <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(ref TItem first, int start, int length) => MemoryMarshal.CreateSpan(ref GetItemRef(ref first, start), length);

    /// <summary>
    /// Creates an unchecked mutable span of <paramref name="length"/> elements starting at <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(ref TItem first, int length) => MemoryMarshal.CreateSpan(ref first, length);

    /// <summary>
    /// Returns an unchecked read-only reference to the element at <paramref name="index"/> relative to <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly TItem GetReadOnlyItemRef<TItem>(ref readonly TItem first, int index) => ref Unsafe.Add(ref Unsafe.AsRef(in first), (nint)(uint)index);

    /// <summary>
    /// Creates an unchecked read-only span of <paramref name="length"/> elements starting at <paramref name="start"/> relative to <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ref readonly TItem first, int start, int length) => MemoryMarshal.CreateReadOnlySpan(in GetReadOnlyItemRef(in first, start), length);

    /// <summary>
    /// Creates an unchecked read-only span of <paramref name="length"/> elements starting at <paramref name="first"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ref readonly TItem first, int length) => MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in first), length);

    /// <summary>
    /// Returns an unchecked mutable reference to the element at <paramref name="index"/> within <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref TItem GetItemRef<TItem>(Span<TItem> items, int index) => ref GetItemRef(ref MemoryMarshal.GetReference(items), index);

    /// <summary>
    /// Creates an unchecked mutable sub-span of <paramref name="length"/> elements starting at <paramref name="start"/> within <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(Span<TItem> items, int start, int length) => AsSpan(ref MemoryMarshal.GetReference(items), start, length);

    /// <summary>
    /// Creates an unchecked mutable sub-span over the first <paramref name="length"/> elements of <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(Span<TItem> items, int length) => AsSpan(ref MemoryMarshal.GetReference(items), length);

    /// <summary>
    /// Returns an unchecked read-only reference to the element at <paramref name="index"/> within <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly TItem GetReadOnlyItemRef<TItem>(ReadOnlySpan<TItem> items, int index) => ref GetReadOnlyItemRef(in MemoryMarshal.GetReference(items), index);

    /// <summary>
    /// Creates an unchecked read-only sub-span of <paramref name="length"/> elements starting at <paramref name="start"/> within <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ReadOnlySpan<TItem> items, int start, int length) => AsReadOnlySpan(in MemoryMarshal.GetReference(items), start, length);

    /// <summary>
    /// Creates an unchecked read-only sub-span over the first <paramref name="length"/> elements of <paramref name="items"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ReadOnlySpan<TItem> items, int length) => AsReadOnlySpan(in MemoryMarshal.GetReference(items), length);

    /// <summary>
    /// Initializes a <typeparamref name="TUnion"/> instance with <paramref name="value"/> at byte offset <c>0</c> and zeroed trailing bytes,
    /// avoiding partial store-to-load forwarding stalls on wide unions.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TUnion CreateUnionFromMember<TUnion, TMember>(scoped in TMember value)
        where TUnion : unmanaged
        where TMember : unmanaged
    {
        if (Unsafe.SizeOf<TMember>() > Unsafe.SizeOf<TUnion>())
            ThrowUnionMemberTooLarge();

        if (Unsafe.SizeOf<TMember>() == Unsafe.SizeOf<TUnion>())
            return Unsafe.BitCast<TMember, TUnion>(value);

        if (BitConverter.IsLittleEndian)
        {
            if (Unsafe.SizeOf<TUnion>() == 16)
            {
                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    return Unsafe.BitCast<Vector128<byte>, TUnion>(low128);
                }
            }
            else if (Unsafe.SizeOf<TUnion>() == 32)
            {
                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    return Unsafe.BitCast<Vector256<byte>, TUnion>(low128.ToVector256());
                }
            }
            else if (Unsafe.SizeOf<TUnion>() == 64)
            {
                if (Unsafe.SizeOf<TMember>() == 32)
                {
                    var low256 = Unsafe.BitCast<TMember, Vector256<byte>>(value);
                    return Unsafe.BitCast<Vector512<byte>, TUnion>(low256.ToVector512());
                }

                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    return Unsafe.BitCast<Vector512<byte>, TUnion>(low128.ToVector256().ToVector512());
                }
            }
        }

        TUnion result = default;
        Unsafe.As<TUnion, TMember>(ref result) = value;
        return result;
    }

    /// <summary>
    /// Initializes <paramref name="destination"/> in place with <paramref name="value"/> at byte offset <c>0</c> and zeroed trailing bytes,
    /// avoiding temporary stack buffers and partial store-to-load forwarding stalls.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void InitUnionFromMember<TUnion, TMember>(scoped in TMember value, out TUnion destination)
        where TUnion : unmanaged
        where TMember : unmanaged
    {
        if (Unsafe.SizeOf<TMember>() > Unsafe.SizeOf<TUnion>())
            ThrowUnionMemberTooLarge();

        if (Unsafe.SizeOf<TMember>() == Unsafe.SizeOf<TUnion>())
        {
            Unsafe.SkipInit(out destination);
            Unsafe.As<TUnion, TMember>(ref destination) = value;
            return;
        }

        if (BitConverter.IsLittleEndian)
        {
            if (Unsafe.SizeOf<TUnion>() == 16)
            {
                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    Unsafe.SkipInit(out destination);
                    Unsafe.As<TUnion, Vector128<byte>>(ref destination) = low128;
                    return;
                }
            }
            else if (Unsafe.SizeOf<TUnion>() == 32)
            {
                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    Unsafe.SkipInit(out destination);
                    Unsafe.As<TUnion, Vector256<byte>>(ref destination) = low128.ToVector256();
                    return;
                }
            }
            else if (Unsafe.SizeOf<TUnion>() == 64)
            {
                if (Unsafe.SizeOf<TMember>() == 32)
                {
                    Unsafe.SkipInit(out destination);
                    var low256 = Unsafe.BitCast<TMember, Vector256<byte>>(value);
                    Unsafe.As<TUnion, Vector512<byte>>(ref destination) = low256.ToVector512();
                    return;
                }

                if (TryCreateZeroExtendedVector128(in value, out var low128))
                {
                    Unsafe.SkipInit(out destination);
                    Unsafe.As<TUnion, Vector512<byte>>(ref destination) = low128.ToVector256().ToVector512();
                    return;
                }
            }
        }

        destination = default;
        Unsafe.As<TUnion, TMember>(ref destination) = value;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool TryCreateZeroExtendedVector128<TMember>(scoped in TMember value, out Vector128<byte> vector)
        where TMember : unmanaged
    {
        if (Unsafe.SizeOf<TMember>() == 16)
        {
            vector = Unsafe.BitCast<TMember, Vector128<byte>>(value);
            return true;
        }

        if (Unsafe.SizeOf<TMember>() == 8)
        {
            vector = Vector128.CreateScalar(Unsafe.ReadUnaligned<ulong>(in Unsafe.As<TMember, byte>(ref Unsafe.AsRef(in value)))).AsByte();
            return true;
        }

        if (Unsafe.SizeOf<TMember>() == 4)
        {
            vector = Vector128.CreateScalar(Unsafe.ReadUnaligned<uint>(in Unsafe.As<TMember, byte>(ref Unsafe.AsRef(in value)))).AsByte();
            return true;
        }

        if (Unsafe.SizeOf<TMember>() == 2)
        {
            vector = Vector128.CreateScalar((uint)Unsafe.ReadUnaligned<ushort>(in Unsafe.As<TMember, byte>(ref Unsafe.AsRef(in value)))).AsByte();
            return true;
        }

        if (Unsafe.SizeOf<TMember>() == 1)
        {
            vector = Vector128.CreateScalar((uint)Unsafe.As<TMember, byte>(ref Unsafe.AsRef(in value))).AsByte();
            return true;
        }

        vector = default;
        return false;
    }

    [DoesNotReturn]
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ThrowUnionMemberTooLarge() => throw new ArgumentException("Source member size exceeds destination union size.");
}
