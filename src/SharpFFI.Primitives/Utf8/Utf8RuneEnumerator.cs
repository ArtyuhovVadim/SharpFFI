using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// An enumerator that decodes and iterates over Unicode scalar values (<see cref="Rune"/>) in a UTF-8 byte span.
/// Ill-formed UTF-8 sequences are replaced with <see cref="Rune.ReplacementChar"/> (<c>U+FFFD</c>).
/// </summary>
/// <param name="buffer">The UTF-8 byte span to enumerate.</param>
public ref struct Utf8RuneEnumerator(ReadOnlySpan<byte> buffer)
{
    private ReadOnlySpan<byte> _remaining = buffer;
    private Rune _current = default;

    /// <summary>
    /// Gets the <see cref="Rune"/> at the current position of the enumerator.
    /// </summary>
    public readonly Rune Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    /// <summary>
    /// Returns this enumerator instance so it can be used directly in a <see langword="foreach"/> statement.
    /// </summary>
    /// <returns>A copy of the current <see cref="Utf8RuneEnumerator"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8RuneEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next <see cref="Rune"/> in the UTF-8 byte span.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the span has been reached.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_remaining.IsEmpty)
        {
            _current = default;
            return false;
        }

        Rune.DecodeFromUtf8(_remaining, out _current, out var bytesConsumed);

        _remaining = _remaining[bytesConsumed..];
        return true;
    }
}
