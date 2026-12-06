using System.Text;

namespace SharpFFI.Benchmarks;

public enum Charset
{
    Ascii,
    Cyrillic,
    MixedUnicode,
    EmojiHeavy
}

public static class TestData
{
    private const string AsciiAlphabet = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const string CyrillicAlphabet = "абвгдеёжзийклмнопрстуфхцчшщъыьэюяАБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";

    private static readonly string[] Emojis =
    [
        "\uD83D\uDE80", // 🚀
        "\uD83D\uDD25", // 🔥
        "\uD83C\uDF89", // 🎉
        "\uD83D\uDE00", // 😀
        "\uD83D\uDCBB", // 💻
        "\uD83D\uDCA5"  // 💥
    ];

    public static string GetString(int length, Charset charset)
    {
        if (length <= 0) return string.Empty;

        var sb = new StringBuilder(length);

        switch (charset)
        {
            case Charset.Ascii:
                for (int i = 0; i < length; i++)
                {
                    sb.Append(AsciiAlphabet[i % AsciiAlphabet.Length]);
                }
                break;

            case Charset.Cyrillic:
                for (int i = 0; i < length; i++)
                {
                    sb.Append(CyrillicAlphabet[i % CyrillicAlphabet.Length]);
                }
                break;

            case Charset.MixedUnicode:
                int index = 0;
                while (sb.Length < length)
                {
                    int remaining = length - sb.Length;
                    int pattern = index % 4;

                    if (pattern == 0)
                    {
                        sb.Append(AsciiAlphabet[index % AsciiAlphabet.Length]);
                    }
                    else if (pattern == 1)
                    {
                        sb.Append(CyrillicAlphabet[index % CyrillicAlphabet.Length]);
                    }
                    else if (pattern == 2)
                    {
                        sb.Append((char)(0x4E00 + (index % 100))); // CJK ideograph (3 UTF-8 bytes)
                    }
                    else
                    {
                        if (remaining >= 2)
                        {
                            sb.Append(Emojis[index % Emojis.Length]); // Emoji (2 UTF-16 chars, 4 UTF-8 bytes)
                        }
                        else
                        {
                            sb.Append('A');
                        }
                    }

                    index++;
                }
                break;

            case Charset.EmojiHeavy:
                int emojiIdx = 0;
                while (sb.Length < length)
                {
                    int remaining = length - sb.Length;
                    if (remaining >= 2)
                    {
                        sb.Append(Emojis[emojiIdx % Emojis.Length]);
                        emojiIdx++;
                    }
                    else
                    {
                        sb.Append('!');
                    }
                }
                break;
        }

        return sb.ToString();
    }

    public static byte[] GetUtf8Bytes(int length, Charset charset)
    {
        var str = GetString(length, charset);
        return Encoding.UTF8.GetBytes(str);
    }

    public static string GetMultiLineString(int lineCount, int lineLength, string newLine = "\n", Charset charset = Charset.Ascii)
    {
        if (lineCount <= 0) return string.Empty;

        var line = GetString(lineLength, charset);
        var sb = new StringBuilder(lineCount * (line.Length + newLine.Length));
        for (int i = 0; i < lineCount; i++)
        {
            if (i > 0)
                sb.Append(newLine);
            sb.Append(line);
        }

        return sb.ToString();
    }

    public static byte[] GetMultiLineUtf8Bytes(int lineCount, int lineLength, string newLine = "\n", Charset charset = Charset.Ascii)
        => Encoding.UTF8.GetBytes(GetMultiLineString(lineCount, lineLength, newLine, charset));

    /// <summary>
    /// Generates deterministic UTF-8 text rich in non-newline 0xC2 (e.g. '«', '»', '©', NBSP) and 0xE2 (e.g. '—', '“', '”', '€')
    /// lead bytes interspersed with '\n', exercising Utf8LineEnumerator's NewLineLeadBytes false-positive path.
    /// </summary>
    public static byte[] GetFalsePositiveLeadByteUtf8Bytes(int approximateByteLength)
    {
        if (approximateByteLength <= 0) return [];

        const string chunk = "«Тест» — “Smart” €100 ©2026\u00A0OK\n";
        var chunkBytes = Encoding.UTF8.GetBytes(chunk);
        var result = new byte[approximateByteLength];
        int written = 0;
        while (written < approximateByteLength)
        {
            int toCopy = Math.Min(chunkBytes.Length, approximateByteLength - written);
            Buffer.BlockCopy(chunkBytes, 0, result, written, toCopy);
            written += toCopy;
        }

        return result;
    }

    public static string GetWhitespacePaddedString(int innerLength, int padCount = 4, bool unicodeWhitespace = false, Charset charset = Charset.Ascii)
    {
        var padChar = unicodeWhitespace ? '\u2003' : ' '; // U+2003 EM SPACE (E2 80 83) vs ASCII space (0x20)
        var core = GetString(innerLength, charset);
        var sb = new StringBuilder(core.Length + padCount * 2);
        sb.Append(padChar, padCount);
        sb.Append(core);
        sb.Append(padChar, padCount);
        return sb.ToString();
    }

    public static byte[] GetWhitespacePaddedUtf8Bytes(int innerLength, int padCount = 4, bool unicodeWhitespace = false, Charset charset = Charset.Ascii)
        => Encoding.UTF8.GetBytes(GetWhitespacePaddedString(innerLength, padCount, unicodeWhitespace, charset));

    private static readonly int[] AwkwardLengths = [0, 1, 3, 7, 13, 24, 29, 31, 33, 47, 63, 65, 95, 129, 257];

    private static readonly string[] BoolBatchTemplates =
    [
        "True", "False", "true", "false",
        "TRUE", "FALSE", "tRuE", "fAlSe",
        "  True  ", "\tfalse\r\n", "True\0", "  FALSE\0\0",
        "\u2003True\u00A0", "", "1", "nope"
    ];

    /// <summary>
    /// Generates a deterministic, shuffled heterogeneous batch of strings with non-power-of-two lengths,
    /// mixed charsets, and varied ASCII/Unicode whitespace padding to defeat branch-predictor training.
    /// </summary>
    public static string[] GetHeterogeneousStrings(int count = 64)
    {
        if (count <= 0) return [];

        var result = new string[count];
        uint state = 0x9E3779B9u;
        for (int i = 0; i < count; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;

            int len = AwkwardLengths[state % (uint)AwkwardLengths.Length];
            var charset = (Charset)((state >> 4) & 3u);
            uint padMode = (state >> 8) & 3u;

            result[i] = padMode switch
            {
                0 => GetString(len, charset),
                1 => GetWhitespacePaddedString(len, padCount: (int)((state >> 12) % 5u) + 1, unicodeWhitespace: false, charset),
                2 => GetWhitespacePaddedString(len, padCount: 2, unicodeWhitespace: true, charset),
                _ => " " + GetString(len, charset)
            };
        }

        return result;
    }

    public static byte[][] GetHeterogeneousUtf8Inputs(int count = 64)
    {
        var strings = GetHeterogeneousStrings(count);
        var utf8 = new byte[strings.Length][];
        for (int i = 0; i < strings.Length; i++)
            utf8[i] = Encoding.UTF8.GetBytes(strings[i]);
        return utf8;
    }

    /// <summary>
    /// Generates a deterministic shuffled batch of clean, whitespace/null-padded, mixed-case, and invalid UTF-8 boolean inputs.
    /// </summary>
    public static byte[][] GetHeterogeneousBoolUtf8Inputs(int count = 64)
    {
        if (count <= 0) return [];

        var result = new byte[count][];
        uint state = 0x85EBCA6Bu;
        for (int i = 0; i < count; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            result[i] = Encoding.UTF8.GetBytes(BoolBatchTemplates[state % (uint)BoolBatchTemplates.Length]);
        }

        return result;
    }

    /// <summary>
    /// Generates multi-line UTF-8 bytes mixing short (&lt;18B), medium (~40B), and long (~160B) lines
    /// and placing multi-byte line breaks (\r\n, NEL C2 85, LS E2 80 A8, PS E2 80 A9) across 16/32/64-byte SIMD vector boundaries.
    /// </summary>
    public static byte[] GetBoundaryStraddlingLinesUtf8Bytes(int repeatBlocks = 8)
    {
        if (repeatBlocks <= 0) return [];

        var sb = new StringBuilder(repeatBlocks * 512);
        for (int i = 0; i < repeatBlocks; i++)
        {
            // 15 ASCII bytes + \r\n (straddles offset 15..16 Vector128 boundary)
            sb.Append(GetString(15, Charset.Ascii)).Append("\r\n");
            // 14 ASCII bytes -> cumulative 31 + C2 85 NEL (straddles offset 31..32 Vector256 boundary)
            sb.Append(GetString(14, Charset.Ascii)).Append('\u0085');
            // 30 ASCII bytes -> cumulative 63 + E2 80 A8 LS (straddles offset 63..65 Vector512 boundary!)
            sb.Append(GetString(30, Charset.Ascii)).Append('\u2028');
            // Short (<18B), medium (41B), and long (163B) lines with E2 80 A9 PS and \n
            sb.Append(GetString(9, Charset.Ascii)).Append('\n');
            sb.Append(GetString(41, Charset.MixedUnicode)).Append('\u2029');
            sb.Append(GetString(163, Charset.Ascii)).Append("\r\n");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
