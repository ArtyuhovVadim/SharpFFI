using System.Buffers;
using System.Text;
using System.Text.Unicode;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class Utf8CharEnumeratorBenchmarks
{
    [Params(95, 1031)]
    public int Length;

    [Params(Charset.Ascii, Charset.Cyrillic, Charset.MixedUnicode, Charset.EmojiHeavy)]
    public Charset Charset;

    private const int StackCharChunkSize = 128;

    private byte[] _utf8Bytes = null!;
    private byte[] _malformedUtf8Bytes = null!;

    private static byte[] BuildMalformedMixedUtf8(int length, Charset charset)
    {
        string charsetText = TestData.GetString(length, charset);
        var buffer = new List<byte>(length * 3);
        Span<byte> runeScratch = stackalloc byte[4];
        uint rng = 0xD1B54A35u ^ (uint)length ^ ((uint)charset << 16);
        int charPos = 0;

        for (int i = 0; i < length; i++)
        {
            rng ^= rng << 13;
            rng ^= rng >> 17;
            rng ^= rng << 5;

            switch (rng % 9)
            {
                case 0:
                    if (charPos < charsetText.Length &&
                        Rune.DecodeFromUtf16(charsetText.AsSpan(charPos), out Rune charsetRune, out int charsConsumed) == OperationStatus.Done)
                    {
                        charPos += charsConsumed;
                        int encodedLen = charsetRune.EncodeToUtf8(runeScratch);
                        for (int b = 0; b < encodedLen; b++)
                        {
                            buffer.Add(runeScratch[b]);
                        }
                    }
                    else
                    {
                        buffer.Add((byte)('a' + (i % 26)));
                    }
                    break;

                case 1:
                    buffer.Add((byte)('A' + (i % 26)));
                    break;

                case 2:
                    buffer.Add(0xD0);
                    buffer.Add((byte)(0x90 + (i % 32)));
                    break;

                case 3:
                    buffer.Add(0xE4);
                    buffer.Add(0xB8);
                    buffer.Add((byte)(0x80 + (i % 64)));
                    break;

                case 4:
                    buffer.Add(0xF0);
                    buffer.Add(0x9F);
                    buffer.Add(0x9A);
                    buffer.Add((byte)(0x80 + (i % 32)));
                    break;

                case 5:
                    buffer.Add(0x80);
                    break;

                case 6:
                    buffer.Add(0xE2);
                    buffer.Add(0x80);
                    buffer.Add((byte)('a' + (i % 26)));
                    break;

                case 7:
                    buffer.Add(0xC0);
                    buffer.Add(0xAF);
                    break;

                default:
                    buffer.Add(0xFF);
                    break;
            }
        }

        return [.. buffer];
    }

    [GlobalSetup]
    public void Setup()
    {
        _utf8Bytes = TestData.GetUtf8Bytes(Length, Charset);
        _malformedUtf8Bytes = BuildMalformedMixedUtf8(Length, Charset);
    }

    [Benchmark]
    public int Foreach_Utf8StringView_RuneEnumerator()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
        int sum = 0;
        foreach (Rune r in view.EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_RuneDecodeFromUtf8_Loop()
    {
        ReadOnlySpan<byte> remaining = _utf8Bytes;
        int sum = 0;
        while (!remaining.IsEmpty)
        {
            _ = Rune.DecodeFromUtf8(remaining, out Rune rune, out int bytesConsumed);
            sum += rune.Value;
            remaining = remaining[bytesConsumed..];
        }

        return sum;
    }

    [Benchmark]
    public int Foreach_Utf8StringView_CharEnumerator()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
        int sum = 0;
        foreach (char c in view.EnumerateChars())
        {
            sum += c;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_StackChunked_Utf8ToUtf16_Loop()
    {
        ReadOnlySpan<byte> remaining = _utf8Bytes;
        Span<char> scratch = stackalloc char[StackCharChunkSize];
        int sum = 0;
        while (!remaining.IsEmpty)
        {
            OperationStatus status = Utf8.ToUtf16(remaining, scratch, out int bytesRead, out int charsWritten, replaceInvalidSequences: true);
            for (int i = 0; i < charsWritten; i++)
            {
                sum += scratch[i];
            }

            remaining = remaining[bytesRead..];
            if (status == OperationStatus.NeedMoreData)
            {
                sum += '\uFFFD';
                break;
            }
        }

        return sum;
    }

    [Benchmark]
    public int Foreach_MalformedMixed_RuneEnumerator()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_malformedUtf8Bytes);
        int sum = 0;
        foreach (Rune r in view.EnumerateRunes())
        {
            sum += r.Value;
        }

        return sum;
    }

    [Benchmark]
    public int Foreach_MalformedMixed_CharEnumerator()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_malformedUtf8Bytes);
        int sum = 0;
        foreach (char c in view.EnumerateChars())
        {
            sum += c;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_ToString_ThenForeachChar()
    {
        var view = ReadOnlyUtf8StringView.FromUtf8Span(_utf8Bytes);
        int sum = 0;
        foreach (char c in view.ToString())
        {
            sum += c;
        }

        return sum;
    }

    [Benchmark]
    public int Baseline_ArrayPool_EncodingGetChars()
    {
        int maxChars = Encoding.UTF8.GetMaxCharCount(_utf8Bytes.Length);
        char[] rented = ArrayPool<char>.Shared.Rent(maxChars);
        try
        {
            int charCount = Encoding.UTF8.GetChars(_utf8Bytes, 0, _utf8Bytes.Length, rented, 0);
            int sum = 0;
            for (int i = 0; i < charCount; i++)
            {
                sum += rented[i];
            }

            return sum;
        }
        finally
        {
            ArrayPool<char>.Shared.Return(rented);
        }
    }
}
