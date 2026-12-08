using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Provides zero-allocation interpolated formatting extensions for mutable inline UTF-16 C-strings.
/// </summary>
public static class InlineUtf16CStringExtensions
{
    /// <summary>
    /// Writes the specified interpolated string as null-terminated UTF-16 into <paramref name="destination"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The mutable inline UTF-16 C-string type.</typeparam>
    /// <param name="destination">The target mutable inline UTF-16 C-string.</param>
    /// <param name="handler">The interpolated string handler.</param>
    /// <param name="charsWritten">When this method returns, contains the number of UTF-16 characters written (excluding the null terminator).</param>
    /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWrite<TBuffer>([UnscopedRef] this ref TBuffer destination, [InterpolatedStringHandlerArgument(nameof(destination))] ref InlineUtf16InterpolatedStringHandler<TBuffer> handler, out int charsWritten)
        where TBuffer : struct, IInlineUtf16Buffer =>
        handler.Complete(out charsWritten);

    /// <summary>
    /// Writes the specified interpolated string as null-terminated UTF-16 into <paramref name="destination"/> using the specified format provider.
    /// </summary>
    /// <typeparam name="TBuffer">The mutable inline UTF-16 C-string type.</typeparam>
    /// <param name="destination">The target mutable inline UTF-16 C-string.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <param name="handler">The interpolated string handler.</param>
    /// <param name="charsWritten">When this method returns, contains the number of UTF-16 characters written (excluding the null terminator).</param>
    /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWrite<TBuffer>([UnscopedRef] this ref TBuffer destination, IFormatProvider? provider, [InterpolatedStringHandlerArgument(nameof(destination), nameof(provider))] ref InlineUtf16InterpolatedStringHandler<TBuffer> handler, out int charsWritten)
        where TBuffer : struct, IInlineUtf16Buffer =>
        handler.Complete(out charsWritten);
}
