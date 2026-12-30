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
        "\uD83D\uDE80",
        "\uD83D\uDD25",
        "\uD83C\uDF89",
        "\uD83D\uDE00",
        "\uD83D\uDCBB",
        "\uD83D\uDCA5"
    ];

    private static readonly int[] AwkwardLengths = [0, 1, 3, 7, 13, 24, 29, 31, 33, 47, 63, 65, 95, 129, 257];

    private static readonly string[] BoolBatchTemplates =
    [
        "True", "False", "true", "false",
        "TRUE", "FALSE", "tRuE", "fAlSe",
        "  True  ", "\tfalse\r\n", "True\0", "  FALSE\0\0",
        "\u2003True\u00A0", "", "1", "nope"
    ];

    public static string GetString(int length, Charset charset)
    {
        if (length <= 0)
            return string.Empty;

        var sb = new StringBuilder(length);

        switch (charset)
        {
            case Charset.Ascii:
                for (var i = 0; i < length; i++)
                {
                    sb.Append(AsciiAlphabet[i % AsciiAlphabet.Length]);
                }

                break;

            case Charset.Cyrillic:
                for (var i = 0; i < length; i++)
                {
                    sb.Append(CyrillicAlphabet[i % CyrillicAlphabet.Length]);
                }

                break;

            case Charset.MixedUnicode:
                var index = 0;
                while (sb.Length < length)
                {
                    var remaining = length - sb.Length;
                    var pattern = index % 4;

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
                        sb.Append((char)(0x4E00 + (index % 100)));
                    }
                    else if (remaining >= 2)
                    {
                        sb.Append(Emojis[index % Emojis.Length]);
                    }
                    else
                    {
                        sb.Append('A');
                    }

                    index++;
                }

                break;

            case Charset.EmojiHeavy:
                var emojiIdx = 0;
                while (sb.Length < length)
                {
                    var remaining = length - sb.Length;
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

    public static byte[] GetUtf8Bytes(int length, Charset charset) => Encoding.UTF8.GetBytes(GetString(length, charset));

    public static string GetMultiLineString(int lineCount, int lineLength, string newLine = "\n", Charset charset = Charset.Ascii)
    {
        if (lineCount <= 0)
            return string.Empty;

        var line = GetString(lineLength, charset);
        var sb = new StringBuilder(lineCount * (line.Length + newLine.Length));
        for (var i = 0; i < lineCount; i++)
        {
            if (i > 0)
            {
                sb.Append(newLine);
            }

            sb.Append(line);
        }

        return sb.ToString();
    }

    public static byte[] GetMultiLineUtf8Bytes(int lineCount, int lineLength, string newLine = "\n", Charset charset = Charset.Ascii) =>
        Encoding.UTF8.GetBytes(GetMultiLineString(lineCount, lineLength, newLine, charset));

    public static byte[] GetFalsePositiveLeadByteUtf8Bytes(int approximateByteLength)
    {
        if (approximateByteLength <= 0)
            return [];

        const string Chunk = "«Тест» — “Smart” €100 ©2026\u00A0OK\n";
        var chunkBytes = Encoding.UTF8.GetBytes(Chunk);
        var result = new byte[approximateByteLength];
        var written = 0;
        while (written < approximateByteLength)
        {
            var toCopy = Math.Min(chunkBytes.Length, approximateByteLength - written);
            Buffer.BlockCopy(chunkBytes, 0, result, written, toCopy);
            written += toCopy;
        }

        return result;
    }

    public static string GetWhitespacePaddedString(int innerLength, int padCount = 4, bool unicodeWhitespace = false, Charset charset = Charset.Ascii)
    {
        var padChar = unicodeWhitespace ? '\u2003' : ' ';
        var core = GetString(innerLength, charset);
        var sb = new StringBuilder(core.Length + (padCount * 2));
        sb.Append(padChar, padCount);
        sb.Append(core);
        sb.Append(padChar, padCount);
        return sb.ToString();
    }

    public static byte[] GetWhitespacePaddedUtf8Bytes(int innerLength, int padCount = 4, bool unicodeWhitespace = false, Charset charset = Charset.Ascii) =>
        Encoding.UTF8.GetBytes(GetWhitespacePaddedString(innerLength, padCount, unicodeWhitespace, charset));

    public static string[] GetHeterogeneousStrings(int count = 64)
    {
        if (count <= 0)
            return [];

        var result = new string[count];
        var state = 0x9E3779B9u;
        for (var i = 0; i < count; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;

            var len = AwkwardLengths[state % (uint)AwkwardLengths.Length];
            var charset = (Charset)((state >> 4) & 3u);
            var padMode = (state >> 8) & 3u;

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
        for (var i = 0; i < strings.Length; i++)
        {
            utf8[i] = Encoding.UTF8.GetBytes(strings[i]);
        }

        return utf8;
    }

    public static byte[][] GetHeterogeneousBoolUtf8Inputs(int count = 64)
    {
        if (count <= 0)
            return [];

        var result = new byte[count][];
        var state = 0x85EBCA6Bu;
        for (var i = 0; i < count; i++)
        {
            state ^= state << 13;
            state ^= state >> 17;
            state ^= state << 5;
            result[i] = Encoding.UTF8.GetBytes(BoolBatchTemplates[state % (uint)BoolBatchTemplates.Length]);
        }

        return result;
    }

    public static byte[] GetBoundaryStraddlingLinesUtf8Bytes(int repeatBlocks = 8)
    {
        if (repeatBlocks <= 0)
            return [];

        var sb = new StringBuilder(repeatBlocks * 512);
        for (var i = 0; i < repeatBlocks; i++)
        {
            sb.Append(GetString(15, Charset.Ascii)).Append("\r\n");
            sb.Append(GetString(14, Charset.Ascii)).Append('\u0085');
            sb.Append(GetString(30, Charset.Ascii)).Append('\u2028');
            sb.Append(GetString(9, Charset.Ascii)).Append('\n');
            sb.Append(GetString(41, Charset.MixedUnicode)).Append('\u2029');
            sb.Append(GetString(163, Charset.Ascii)).Append("\r\n");
        }

        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
