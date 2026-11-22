using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Utf16;

/// <summary>
/// An enumerator that iterates over the UTF-16 code units (<see cref="char"/>) in a character span.
/// </summary>
/// <param name="buffer">The UTF-16 character span to enumerate.</param>
public ref struct Utf16CharEnumerator(ReadOnlySpan<char> buffer)
{
    private ReadOnlySpan<char> _remaining = buffer;
    private char _current = '\0';

    /// <summary>
    /// Gets the <see cref="char"/> at the current position of the enumerator.
    /// </summary>
    public readonly char Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    /// <summary>
    /// Returns this enumerator instance so it can be used directly in a <see langword="foreach"/> statement.
    /// </summary>
    /// <returns>A copy of the current <see cref="Utf16CharEnumerator"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf16CharEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next <see cref="char"/> in the UTF-16 character span.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the span has been reached.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_remaining.IsEmpty)
        {
            _current = '\0';
            return false;
        }

        _current = _remaining[0];
        _remaining = _remaining[1..];
        return true;
    }
}
