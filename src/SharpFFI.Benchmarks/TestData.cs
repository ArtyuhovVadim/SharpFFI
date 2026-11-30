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
}
