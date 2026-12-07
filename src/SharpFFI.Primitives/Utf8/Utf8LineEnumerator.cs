using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Helpers;

namespace SharpFFI.Primitives.Utf8;

/// <summary>
/// An enumerator that iterates over lines in a UTF-8 byte span, recognizing standard Unicode line breaks
/// (<c>\r\n</c>, <c>\r</c>, <c>\n</c>, <c>\f</c>, <c>U+0085</c>, <c>U+2028</c>, and <c>U+2029</c>).
/// </summary>
public ref struct Utf8LineEnumerator
{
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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        if (!_isEnumeratorActive)
            return false;

        var remaining = _remaining;
        var idx = Utf8LineHelper.FindNextLineBreak(ref MemoryMarshal.GetReference(remaining), remaining.Length, out var stride);
        if (idx >= 0)
        {
            _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining[..idx]);
            _remaining = remaining[(idx + stride)..];
            return true;
        }

        _current = ReadOnlyUtf8StringView.FromUtf8Span(remaining);
        _remaining = default;
        _isEnumeratorActive = false;
        return true;
    }
}
