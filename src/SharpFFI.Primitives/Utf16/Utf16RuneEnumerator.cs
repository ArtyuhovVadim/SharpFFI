using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// An enumerator that decodes and iterates over Unicode scalar values (<see cref="Rune"/>) in a UTF-16 character span.
/// Unpaired UTF-16 surrogate code units are replaced with <see cref="Rune.ReplacementChar"/> (<c>U+FFFD</c>).
/// </summary>
/// <param name="buffer">The UTF-16 character span to enumerate.</param>
public ref struct Utf16RuneEnumerator(ReadOnlySpan<char> buffer)
{
    private ReadOnlySpan<char> _remaining = buffer;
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
    /// <returns>A copy of the current <see cref="Utf16RuneEnumerator"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf16RuneEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next <see cref="Rune"/> in the UTF-16 character span.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the span has been reached.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        var remaining = _remaining;
        if (remaining.IsEmpty)
        {
            _current = default;
            return false;
        }

        var first = remaining[0];
        if (!char.IsSurrogate(first))
        {
            _current = new Rune(first);
            _remaining = remaining[1..];
            return true;
        }

        Rune.DecodeFromUtf16(remaining, out var rune, out var charsConsumed);
        _current = rune;
        _remaining = remaining[charsConsumed..];
        return true;
    }
}
