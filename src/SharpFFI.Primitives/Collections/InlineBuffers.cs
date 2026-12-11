using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Primitives.Collections;

/// <summary>
/// An inline fixed-capacity buffer of 2 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(2)]
public partial struct InlineBuffer2<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 4 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(4)]
public partial struct InlineBuffer4<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 8 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(8)]
public partial struct InlineBuffer8<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 16 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(16)]
public partial struct InlineBuffer16<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 32 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(32)]
public partial struct InlineBuffer32<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 64 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(64)]
public partial struct InlineBuffer64<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 128 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(128)]
public partial struct InlineBuffer128<TItem>;

/// <summary>
/// An inline fixed-capacity buffer of 256 elements implementing <see cref="IInlineBuffer{TSelf, TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The element type.</typeparam>
[InlineBuffer(256)]
public partial struct InlineBuffer256<TItem>;
