using System.Buffers;
using System.Runtime.CompilerServices;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// An enumerator that iterates over lines in a UTF-8 byte span, recognizing standard Unicode line breaks
/// (<c>\r\n</c>, <c>\r</c>, <c>\n</c>, <c>\f</c>, <c>U+0085</c>, <c>U+2028</c>, and <c>U+2029</c>).
/// </summary>
public ref struct Utf8LineEnumerator
{
    private static readonly SearchValues<byte> NewLineLeadBytes = SearchValues.Create([0x0A, 0x0C, 0x0D, 0xC2, 0xE2]);

    private ReadOnlySpan<byte> _remaining;
    private ReadOnlyUtf8StringView _current;
    private bool _isEnumeratorActive;

    /// <summary>
    /// Initializes a new instance of the <see cref="Utf8LineEnumerator"/> struct over the specified UTF-8 byte span.
    /// </summary>
    /// <param name="buffer">The UTF-8 byte span to enumerate.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Utf8LineEnumerator(ReadOnlySpan<byte> buffer)
    {
        _remaining = buffer;
        _current = default;
        _isEnumeratorActive = true;
    }

    /// <summary>
    /// Gets the line at the current position of the enumerator.
    /// </summary>
    public readonly ReadOnlyUtf8StringView Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _current;
    }

    /// <summary>
    /// Returns this enumerator instance so it can be used directly in a <see langword="foreach"/> statement.
    /// </summary>
    /// <returns>A copy of the current <see cref="Utf8LineEnumerator"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public readonly Utf8LineEnumerator GetEnumerator() => this;

    /// <summary>
    /// Advances the enumerator to the next line in the UTF-8 byte span.
    /// </summary>
    /// <returns><see langword="true"/> if the enumerator successfully advanced; <see langword="false"/> if the end of the span has been reached.</returns>
    public bool MoveNext()
    {
        if (!_isEnumeratorActive)
            return false;

        var remaining = _remaining;
        var searchPos = 0;

        while (searchPos < remaining.Length)
        {
            var relativeIdx = remaining[searchPos..].IndexOfAny(NewLineLeadBytes);
            if (relativeIdx < 0)
                break;

            var idx = searchPos + relativeIdx;
            var b = remaining[idx];

            switch (b)
            {
                case (byte)'\r':
                {
                    var stride = (uint)(idx + 1) < (uint)remaining.Length && remaining[idx + 1] == (byte)'\n' ? 2 : 1;
                    _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining[..idx]);
                    _remaining = remaining[(idx + stride)..];
                    return true;
                }

                case (byte)'\n' or (byte)'\f':
                    _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining[..idx]);
                    _remaining = remaining[(idx + 1)..];
                    return true;

                case 0xC2 when (uint)(idx + 1) < (uint)remaining.Length && remaining[idx + 1] == 0x85:
                    _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining[..idx]);
                    _remaining = remaining[(idx + 2)..];
                    return true;

                case 0xC2:
                    searchPos = idx + 1;
                    continue;
            }

            // 0xE2: check U+2028 (E2 80 A8) or U+2029 (E2 80 A9)
            if ((uint)(idx + 2) < (uint)remaining.Length &&
                remaining[idx + 1] == 0x80 &&
                remaining[idx + 2] is 0xA8 or 0xA9)
            {
                _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining[..idx]);
                _remaining = remaining[(idx + 3)..];
                return true;
            }

            searchPos = idx + 1;
        }

        _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining);
        _remaining = default;
        _isEnumeratorActive = false;
        return true;
    }
}
