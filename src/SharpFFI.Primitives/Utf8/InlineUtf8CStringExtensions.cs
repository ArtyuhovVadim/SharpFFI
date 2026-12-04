using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// Provides zero-allocation interpolated formatting extensions for mutable inline UTF-8 C-strings.
/// </summary>
public static class InlineUtf8CStringExtensions
{
    /// <summary>
    /// Writes the specified interpolated string as null-terminated UTF-8 into <paramref name="destination"/>.
    /// </summary>
    /// <typeparam name="TBuffer">The mutable inline UTF-8 C-string type.</typeparam>
    /// <param name="destination">The target mutable inline UTF-8 C-string.</param>
    /// <param name="handler">The interpolated string handler.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of UTF-8 bytes written (excluding the null terminator).</param>
    /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWrite<TBuffer>([UnscopedRef] this ref TBuffer destination, [InterpolatedStringHandlerArgument(nameof(destination))] ref InlineUtf8InterpolatedStringHandler<TBuffer> handler, out int bytesWritten)
        where TBuffer : struct, IInlineUtf8Buffer =>
        handler.Complete(out bytesWritten);

    /// <summary>
    /// Writes the specified interpolated string as null-terminated UTF-8 into <paramref name="destination"/> using the specified format provider.
    /// </summary>
    /// <typeparam name="TBuffer">The mutable inline UTF-8 C-string type.</typeparam>
    /// <param name="destination">The target mutable inline UTF-8 C-string.</param>
    /// <param name="provider">An object that supplies culture-specific formatting information.</param>
    /// <param name="handler">The interpolated string handler.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of UTF-8 bytes written (excluding the null terminator).</param>
    /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryWrite<TBuffer>([UnscopedRef] this ref TBuffer destination, IFormatProvider? provider, [InterpolatedStringHandlerArgument(nameof(destination), nameof(provider))] ref InlineUtf8InterpolatedStringHandler<TBuffer> handler, out int bytesWritten)
        where TBuffer : struct, IInlineUtf8Buffer =>
        handler.Complete(out bytesWritten);
}
