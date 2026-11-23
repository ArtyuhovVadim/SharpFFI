using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// An inline fixed-capacity buffer of 2 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(2)]
public struct InlineBuffer2<TItem> : IInlineArray<InlineBuffer2<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 2;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 4 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(4)]
public struct InlineBuffer4<TItem> : IInlineArray<InlineBuffer4<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 4;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 8 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(8)]
public struct InlineBuffer8<TItem> : IInlineArray<InlineBuffer8<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 8;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 16 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(16)]
public struct InlineBuffer16<TItem> : IInlineArray<InlineBuffer16<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 16;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 32 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(32)]
public struct InlineBuffer32<TItem> : IInlineArray<InlineBuffer32<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 32;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 64 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(64)]
public struct InlineBuffer64<TItem> : IInlineArray<InlineBuffer64<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 64;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 128 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(128)]
public struct InlineBuffer128<TItem> : IInlineArray<InlineBuffer128<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 128;
    }
}

/// <summary>
/// An inline fixed-capacity buffer of 256 elements implementing <see cref="IInlineArray{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineArray(256)]
public struct InlineBuffer256<TItem> : IInlineArray<InlineBuffer256<TItem>, TItem>
{
    private TItem _item0;

    /// <inheritdoc/>
    public static int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => 256;
    }
}
