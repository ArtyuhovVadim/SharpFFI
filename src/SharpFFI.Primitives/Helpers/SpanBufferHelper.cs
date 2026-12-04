using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#pragma warning disable CS1591

namespace SharpFFI.Primitives.Helpers;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SpanBufferHelper
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref TItem GetItemRef<TItem>(ref TItem first, int index) => ref Unsafe.Add(ref first, (nint)(uint)index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(ref TItem first, int start, int length) => MemoryMarshal.CreateSpan(ref GetItemRef(ref first, start), length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(ref TItem first, int length) => MemoryMarshal.CreateSpan(ref first, length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly TItem GetReadOnlyItemRef<TItem>(ref readonly TItem first, int index) => ref Unsafe.Add(ref Unsafe.AsRef(in first), (nint)(uint)index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ref readonly TItem first, int start, int length) => MemoryMarshal.CreateReadOnlySpan(in GetReadOnlyItemRef(in first, start), length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ref readonly TItem first, int length) => MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in first), length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref TItem GetItemRef<TItem>(Span<TItem> items, int index) => ref GetItemRef(ref MemoryMarshal.GetReference(items), index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(Span<TItem> items, int start, int length) => AsSpan(ref MemoryMarshal.GetReference(items), start, length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Span<TItem> AsSpan<TItem>(Span<TItem> items, int length) => AsSpan(ref MemoryMarshal.GetReference(items), length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ref readonly TItem GetReadOnlyItemRef<TItem>(ReadOnlySpan<TItem> items, int index) => ref GetReadOnlyItemRef(in MemoryMarshal.GetReference(items), index);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ReadOnlySpan<TItem> items, int start, int length) => AsReadOnlySpan(in MemoryMarshal.GetReference(items), start, length);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ReadOnlySpan<TItem> AsReadOnlySpan<TItem>(ReadOnlySpan<TItem> items, int length) => AsReadOnlySpan(in MemoryMarshal.GetReference(items), length);
}
