using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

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
}
