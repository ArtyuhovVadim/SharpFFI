using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// Provides zero-allocation interpolated formatting extensions for mutable inline UTF-16 C-strings.
/// </summary>
public static class InlineUtf16CStringExtensions
{
    /// <param name="destination">The target mutable inline UTF-16 C-string.</param>
    /// <typeparam name="TBuffer">The mutable inline UTF-16 C-string type.</typeparam>
    extension<TBuffer>([UnscopedRef] ref TBuffer destination) where TBuffer : struct, IInlineUtf16Buffer
    {
        /// <summary>
        /// Writes the specified interpolated string as null-terminated UTF-16 into <paramref name="destination"/>.
        /// </summary>
        /// <param name="handler">The interpolated string handler.</param>
        /// <param name="charsWritten">When this method returns, contains the number of UTF-16 characters written (excluding the null terminator).</param>
        /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite([InterpolatedStringHandlerArgument(nameof(destination))] ref InlineUtf16InterpolatedStringHandler<TBuffer> handler, out int charsWritten) => handler.Complete(out charsWritten);

        /// <summary>
        /// Writes the specified interpolated string as null-terminated UTF-16 into <paramref name="destination"/> using the specified format provider.
        /// </summary>
        /// <param name="provider">An object that supplies culture-specific formatting information.</param>
        /// <param name="handler">The interpolated string handler.</param>
        /// <param name="charsWritten">When this method returns, contains the number of UTF-16 characters written (excluding the null terminator).</param>
        /// <returns><see langword="true"/> if the formatted string fit within the inline capacity; otherwise, <see langword="false"/>.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite(IFormatProvider? provider, [InterpolatedStringHandlerArgument(nameof(destination), nameof(provider))] ref InlineUtf16InterpolatedStringHandler<TBuffer> handler, out int charsWritten) => handler.Complete(out charsWritten);
    }
}
