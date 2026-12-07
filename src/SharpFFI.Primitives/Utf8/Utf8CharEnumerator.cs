using System.Runtime.CompilerServices;
using System.Text;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// An enumerator that traverses a UTF-8 byte span, decoding code points into UTF-16 characters (<see cref="char"/>).
/// Handles multi-byte sequences and expands supplementary code points into surrogate pairs.
/// </summary>
/// <param name="buffer">The UTF-8 byte span to enumerate.</param>
public ref struct Utf8CharEnumerator(ReadOnlySpan<byte> buffer)
{
    private const byte AsciiUpperBound = 0x80;
    private const uint SupplementaryPlaneOffset = 0x10000u;
    private const int SurrogateShift = 10;
    private const uint LowSurrogateMask = 0x3FFu;
    private const uint HighSurrogateStart = 0xD800u;
    private const uint LowSurrogateStart = 0xDC00u;

    private ReadOnlySpan<byte> _remaining = buffer;
    private char _current = '\0';
    private char _pendingLowSurrogate = '\0';
    private bool _hasPending = false;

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
    /// <returns>A copy of the current <see cref="Utf8CharEnumerator"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8CharEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next <see cref="char"/> in the sequence.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the sequence has been reached.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (_hasPending)
        {
            _current = _pendingLowSurrogate;
            _hasPending = false;
            return true;
        }

        var remaining = _remaining;
        if (remaining.IsEmpty)
        {
            _current = '\0';
            return false;
        }

        var first = remaining[0];
        if (first < AsciiUpperBound)
        {
            _current = (char)first;
            _remaining = remaining[1..];
            return true;
        }

        return MoveNextMultiByte();
    }

    private bool MoveNextMultiByte()
    {
        var remaining = _remaining;
        Rune.DecodeFromUtf8(remaining, out var rune, out var bytesConsumed);
        _remaining = remaining[bytesConsumed..];

        if (rune.IsBmp)
        {
            _current = (char)rune.Value;
        }
        else
        {
            var offset = (uint)rune.Value - SupplementaryPlaneOffset;
            _current = (char)(HighSurrogateStart + (offset >> SurrogateShift));
            _pendingLowSurrogate = (char)(LowSurrogateStart + (offset & LowSurrogateMask));
            _hasPending = true;
        }

        return true;
    }
}
