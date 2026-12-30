using System.Runtime.CompilerServices;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Primitives.Tests.Collections;

public sealed unsafe class InlineBufferTests
{
    private static byte[] CreatePatternBytes(int length)
    {
        var result = new byte[length];
        for (var i = 0; i < length; i++)
        {
            result[i] = (byte)((i % 200) + 1);
        }

        return result;
    }

    private static string ReadNullTerminatedConcreteUtf8(in InlineBuffer16<byte> buffer) => buffer.AsNullTerminatedUtf8View().ToString();

    private static string ReadNullTerminatedGenericUtf8<TBuffer>(ref TBuffer buffer)
        where TBuffer : struct, IInlineBuffer<TBuffer, byte> => buffer.AsNullTerminatedUtf8View().ToString();

    private static int ReadFullConcreteUtf8Length(in InlineBuffer16<byte> buffer) => buffer.AsReadOnlyUtf8View().Length;

    private static int ReadFullGenericUtf8Length<TBuffer>(ref TBuffer buffer)
        where TBuffer : struct, IInlineBuffer<TBuffer, byte> => buffer.AsReadOnlyUtf8View().Length;

    private static string ReadSlicedConcreteUtf8(in InlineBuffer16<byte> buffer, int length) => buffer.AsReadOnlyUtf8View(length).ToString();

    private static string ReadSlicedGenericUtf8<TBuffer>(ref TBuffer buffer, int length)
        where TBuffer : struct, IInlineBuffer<TBuffer, byte> => buffer.AsReadOnlyUtf8View(length).ToString();

    private static string ReadNullTerminatedConcreteUtf16(in InlineBuffer16<char> buffer) => buffer.AsNullTerminatedUtf16View().ToString();

    private static string ReadNullTerminatedGenericUtf16<TBuffer>(ref TBuffer buffer)
        where TBuffer : struct, IInlineBuffer<TBuffer, char> => buffer.AsNullTerminatedUtf16View().ToString();

    private static int ReadFullConcreteUtf16Length(in InlineBuffer16<char> buffer) => buffer.AsReadOnlyUtf16View().Length;

    private static int ReadFullGenericUtf16Length<TBuffer>(ref TBuffer buffer)
        where TBuffer : struct, IInlineBuffer<TBuffer, char> => buffer.AsReadOnlyUtf16View().Length;

    private static string ReadSlicedConcreteUtf16(in InlineBuffer16<char> buffer, int length) => buffer.AsReadOnlyUtf16View(length).ToString();

    private static string ReadSlicedGenericUtf16<TBuffer>(ref TBuffer buffer, int length)
        where TBuffer : struct, IInlineBuffer<TBuffer, char> => buffer.AsReadOnlyUtf16View(length).ToString();

    private static bool ExerciseIInlineBufferInterface<TBuffer>(int expectedLength)
        where TBuffer : unmanaged, IInlineBuffer<TBuffer, byte>
    {
        if (TBuffer.Length != expectedLength || Unsafe.SizeOf<TBuffer>() != expectedLength)
            return false;

        TBuffer buffer = default;
        for (var i = 0; i < expectedLength; i++)
        {
            TBuffer.GetItemRef(ref buffer, i) = (byte)('A' + (i % 26));
        }

        var tailMut = TBuffer.AsSpan(ref buffer, 1, expectedLength - 1);
        tailMut[0] = (byte)'Z';

        var mutUtf8 = buffer.AsUtf8View();
        mutUtf8[0] = (byte)'X';
        var twoCharSlice = buffer.AsUtf8View(2).ToString();
        var roTwoCharSlice = buffer.AsReadOnlyUtf8View(2).ToString();
        var fullUnterminatedLen = buffer.AsNullTerminatedUtf8View().Length;

        TBuffer.GetItemRef(ref buffer, 1) = 0;
        var terminatedStr = buffer.AsNullTerminatedUtf8View().ToString();

        return TBuffer.AsSpan(ref buffer, expectedLength).Length == expectedLength &&
            TBuffer.AsReadOnlySpan(in buffer, expectedLength).Length == expectedLength &&
            TBuffer.AsReadOnlySpan(in buffer, 1, expectedLength - 1)[0] == 0 &&
            TBuffer.GetReadOnlyItemRef(in buffer, 0) == (byte)'X' &&
            buffer.AsReadOnlyUtf8View().Length == expectedLength &&
            twoCharSlice == "XZ" &&
            roTwoCharSlice == "XZ" &&
            fullUnterminatedLen == expectedLength &&
            terminatedStr == "X";
    }

    private static bool VerifyPredefinedCreation(int capacity, byte[] full, byte[] over) => capacity switch
    {
        2 => VerifyBuffer2Creation(full, over),
        4 => VerifyBuffer4Creation(full, over),
        8 => VerifyBuffer8Creation(full, over),
        16 => VerifyBuffer16Creation(full, over),
        32 => VerifyBuffer32Creation(full, over),
        64 => VerifyBuffer64Creation(full, over),
        128 => VerifyBuffer128Creation(full, over),
        256 => VerifyBuffer256Creation(full, over),
        _ => throw new ArgumentOutOfRangeException(nameof(capacity))
    };

    private static bool VerifyBuffer2Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer2<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer2<byte>.FromSpan([7]);
        InlineBuffer2<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer2<byte>([]);
        var partialCtor = new InlineBuffer2<byte>([7]);
        var fullCtor = new InlineBuffer2<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer2<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer2<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[1] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[1] == 0 &&
            partialCtor[0] == 7 && partialCtor[1] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer4Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer4<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer4<byte>.FromSpan([7]);
        InlineBuffer4<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer4<byte>([]);
        var partialCtor = new InlineBuffer4<byte>([7]);
        var fullCtor = new InlineBuffer4<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer4<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer4<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[3] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[3] == 0 &&
            partialCtor[0] == 7 && partialCtor[3] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer8Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer8<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer8<byte>.FromSpan([7]);
        InlineBuffer8<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer8<byte>([]);
        var partialCtor = new InlineBuffer8<byte>([7]);
        var fullCtor = new InlineBuffer8<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer8<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer8<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[7] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[7] == 0 &&
            partialCtor[0] == 7 && partialCtor[7] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer16Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer16<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer16<byte>.FromSpan([7]);
        InlineBuffer16<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer16<byte>([]);
        var partialCtor = new InlineBuffer16<byte>([7]);
        var fullCtor = new InlineBuffer16<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer16<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer16<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[15] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[15] == 0 &&
            partialCtor[0] == 7 && partialCtor[15] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer32Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer32<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer32<byte>.FromSpan([7]);
        InlineBuffer32<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer32<byte>([]);
        var partialCtor = new InlineBuffer32<byte>([7]);
        var fullCtor = new InlineBuffer32<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer32<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer32<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[31] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[31] == 0 &&
            partialCtor[0] == 7 && partialCtor[31] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer64Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer64<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer64<byte>.FromSpan([7]);
        InlineBuffer64<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer64<byte>([]);
        var partialCtor = new InlineBuffer64<byte>([7]);
        var fullCtor = new InlineBuffer64<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer64<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer64<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[63] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[63] == 0 &&
            partialCtor[0] == 7 && partialCtor[63] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer128Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer128<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer128<byte>.FromSpan([7]);
        InlineBuffer128<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer128<byte>([]);
        var partialCtor = new InlineBuffer128<byte>([7]);
        var fullCtor = new InlineBuffer128<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer128<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer128<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[127] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[127] == 0 &&
            partialCtor[0] == 7 && partialCtor[127] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static bool VerifyBuffer256Creation(byte[] full, byte[] over)
    {
        var emptyFromSpan = InlineBuffer256<byte>.FromSpan([]);
        var partialFromSpan = InlineBuffer256<byte>.FromSpan([7]);
        InlineBuffer256<byte>.FromSpan(full, out var outFull);
        var emptyCtor = new InlineBuffer256<byte>([]);
        var partialCtor = new InlineBuffer256<byte>([7]);
        var fullCtor = new InlineBuffer256<byte>(full);
        Assert.Throws<ArgumentException>(() => _ = InlineBuffer256<byte>.FromSpan(over));
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer256<byte>(over));

        return emptyFromSpan[0] == 0 && emptyCtor[255] == 0 &&
            partialFromSpan[0] == 7 && partialFromSpan[255] == 0 &&
            partialCtor[0] == 7 && partialCtor[255] == 0 &&
            outFull.ToArray().AsSpan().SequenceEqual(full) &&
            outFull.AsReadOnlySpan().SequenceEqual(fullCtor.AsReadOnlySpan());
    }

    private static int ExercisePredefinedOperations(int capacity) => capacity switch
    {
        2 => ExerciseIInlineBufferInterface<InlineBuffer2<byte>>(2) ? RunBuffer2Operations() : -1,
        4 => ExerciseIInlineBufferInterface<InlineBuffer4<byte>>(4) ? RunBuffer4Operations() : -1,
        8 => ExerciseIInlineBufferInterface<InlineBuffer8<byte>>(8) ? RunBuffer8Operations() : -1,
        16 => ExerciseIInlineBufferInterface<InlineBuffer16<byte>>(16) ? RunBuffer16Operations() : -1,
        32 => ExerciseIInlineBufferInterface<InlineBuffer32<byte>>(32) ? RunBuffer32Operations() : -1,
        64 => ExerciseIInlineBufferInterface<InlineBuffer64<byte>>(64) ? RunBuffer64Operations() : -1,
        128 => ExerciseIInlineBufferInterface<InlineBuffer128<byte>>(128) ? RunBuffer128Operations() : -1,
        256 => ExerciseIInlineBufferInterface<InlineBuffer256<byte>>(256) ? RunBuffer256Operations() : -1,
        _ => throw new ArgumentOutOfRangeException(nameof(capacity))
    };

    private static int RunBuffer2Operations()
    {
        InlineBuffer2<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer2<Byte>[2]", buf.ToString());
        Assert.Equal(2, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[2];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..1]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer4Operations()
    {
        InlineBuffer4<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer4<Byte>[4]", buf.ToString());
        Assert.Equal(4, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[4];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..3]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer8Operations()
    {
        InlineBuffer8<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer8<Byte>[8]", buf.ToString());
        Assert.Equal(8, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[8];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..7]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer16Operations()
    {
        InlineBuffer16<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer16<Byte>[16]", buf.ToString());
        Assert.Equal(16, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[16];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..15]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer32Operations()
    {
        InlineBuffer32<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer32<Byte>[32]", buf.ToString());
        Assert.Equal(32, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[32];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..31]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer64Operations()
    {
        InlineBuffer64<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer64<Byte>[64]", buf.ToString());
        Assert.Equal(64, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[64];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..63]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer128Operations()
    {
        InlineBuffer128<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer128<Byte>[128]", buf.ToString());
        Assert.Equal(128, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[128];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..127]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static int RunBuffer256Operations()
    {
        InlineBuffer256<byte> buf = default;
        buf.Fill(5);
        buf.AsSpan()[0] = 11;
        buf.AsSpan(1)[0] = 22;
        buf.AsSpan(0, 1)[0] = 33;
        Assert.Equal("InlineBuffer256<Byte>[256]", buf.ToString());
        Assert.Equal(256, buf.AsReadOnlySpan().Length);
        Assert.Equal((byte)22, buf.AsReadOnlySpan(1)[0]);
        Assert.Equal((byte)33, buf.AsReadOnlySpan(0, 1)[0]);
        Span<byte> dst = stackalloc byte[256];
        buf.CopyTo(dst);
        Assert.True(buf.TryCopyTo(dst));
        Assert.False(buf.TryCopyTo(dst[..255]));
        fixed (byte* pinned = buf)
        {
            Assert.Equal((byte)33, pinned[0]);
        }

        var sum = 0;
        foreach (ref readonly var item in buf)
        {
            sum += item;
        }

        buf.Clear();
        return buf[0] == 0 ? sum : -1;
    }

    private static bool ExercisePredefinedReadOnlyInViews(int capacity)
    {
        switch (capacity)
        {
            case 2:
            {
                var u8 = InlineBuffer2<byte>.FromSpan("A\0"u8);
                var u16 = InlineBuffer2<char>.FromSpan("W\0");
                return VerifyInViews2(in u8, in u16);
            }
            case 4:
            {
                var u8 = InlineBuffer4<byte>.FromSpan("AB\0"u8);
                var u16 = InlineBuffer4<char>.FromSpan("WX\0");
                return VerifyInViews4(in u8, in u16);
            }
            case 8:
            {
                var u8 = InlineBuffer8<byte>.FromSpan("ABC\0"u8);
                var u16 = InlineBuffer8<char>.FromSpan("WXY\0");
                return VerifyInViews8(in u8, in u16);
            }
            case 16:
            {
                var u8 = InlineBuffer16<byte>.FromSpan("ABCD\0"u8);
                var u16 = InlineBuffer16<char>.FromSpan("WXYZ\0");
                return VerifyInViews16(in u8, in u16);
            }
            case 32:
            {
                var u8 = InlineBuffer32<byte>.FromSpan("Buf32\0"u8);
                var u16 = InlineBuffer32<char>.FromSpan("Wide32\0");
                return VerifyInViews32(in u8, in u16);
            }
            case 64:
            {
                var u8 = InlineBuffer64<byte>.FromSpan("Buf64\0"u8);
                var u16 = InlineBuffer64<char>.FromSpan("Wide64\0");
                return VerifyInViews64(in u8, in u16);
            }
            case 128:
            {
                var u8 = InlineBuffer128<byte>.FromSpan("Buf128\0"u8);
                var u16 = InlineBuffer128<char>.FromSpan("Wide128\0");
                return VerifyInViews128(in u8, in u16);
            }
            case 256:
            {
                var u8 = InlineBuffer256<byte>.FromSpan("Buf256\0"u8);
                var u16 = InlineBuffer256<char>.FromSpan("Wide256\0");
                return VerifyInViews256(in u8, in u16);
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(capacity));
        }
    }

    private static bool VerifyInViews2(in InlineBuffer2<byte> utf8, in InlineBuffer2<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 2 &&
        utf8.AsReadOnlyUtf8View(1).ToString() == "A" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "A" &&
        utf16.AsReadOnlyUtf16View().Length == 2 &&
        utf16.AsReadOnlyUtf16View(1).ToString() == "W" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "W";

    private static bool VerifyInViews4(in InlineBuffer4<byte> utf8, in InlineBuffer4<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 4 &&
        utf8.AsReadOnlyUtf8View(2).ToString() == "AB" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "AB" &&
        utf16.AsReadOnlyUtf16View().Length == 4 &&
        utf16.AsReadOnlyUtf16View(2).ToString() == "WX" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "WX";

    private static bool VerifyInViews8(in InlineBuffer8<byte> utf8, in InlineBuffer8<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 8 &&
        utf8.AsReadOnlyUtf8View(3).ToString() == "ABC" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "ABC" &&
        utf16.AsReadOnlyUtf16View().Length == 8 &&
        utf16.AsReadOnlyUtf16View(3).ToString() == "WXY" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "WXY";

    private static bool VerifyInViews16(in InlineBuffer16<byte> utf8, in InlineBuffer16<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 16 &&
        utf8.AsReadOnlyUtf8View(4).ToString() == "ABCD" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "ABCD" &&
        utf16.AsReadOnlyUtf16View().Length == 16 &&
        utf16.AsReadOnlyUtf16View(4).ToString() == "WXYZ" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "WXYZ";

    private static bool VerifyInViews32(in InlineBuffer32<byte> utf8, in InlineBuffer32<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 32 &&
        utf8.AsReadOnlyUtf8View(5).ToString() == "Buf32" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "Buf32" &&
        utf16.AsReadOnlyUtf16View().Length == 32 &&
        utf16.AsReadOnlyUtf16View(6).ToString() == "Wide32" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "Wide32";

    private static bool VerifyInViews64(in InlineBuffer64<byte> utf8, in InlineBuffer64<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 64 &&
        utf8.AsReadOnlyUtf8View(5).ToString() == "Buf64" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "Buf64" &&
        utf16.AsReadOnlyUtf16View().Length == 64 &&
        utf16.AsReadOnlyUtf16View(6).ToString() == "Wide64" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "Wide64";

    private static bool VerifyInViews128(in InlineBuffer128<byte> utf8, in InlineBuffer128<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 128 &&
        utf8.AsReadOnlyUtf8View(6).ToString() == "Buf128" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "Buf128" &&
        utf16.AsReadOnlyUtf16View().Length == 128 &&
        utf16.AsReadOnlyUtf16View(7).ToString() == "Wide128" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "Wide128";

    private static bool VerifyInViews256(in InlineBuffer256<byte> utf8, in InlineBuffer256<char> utf16) => utf8.AsReadOnlyUtf8View().Length == 256 &&
        utf8.AsReadOnlyUtf8View(6).ToString() == "Buf256" &&
        utf8.AsNullTerminatedUtf8View().ToString() == "Buf256" &&
        utf16.AsReadOnlyUtf16View().Length == 256 &&
        utf16.AsReadOnlyUtf16View(7).ToString() == "Wide256" &&
        utf16.AsNullTerminatedUtf16View().ToString() == "Wide256";

    private static int SumViaExplicitEnumerator(int capacity)
    {
        switch (capacity)
        {
            case 2:
            {
                var buf = InlineBuffer2<byte>.FromSpan(CreatePatternBytes(2));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 4:
            {
                var buf = InlineBuffer4<byte>.FromSpan(CreatePatternBytes(4));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 8:
            {
                var buf = InlineBuffer8<byte>.FromSpan(CreatePatternBytes(8));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 16:
            {
                var buf = InlineBuffer16<byte>.FromSpan(CreatePatternBytes(16));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 32:
            {
                var buf = InlineBuffer32<byte>.FromSpan(CreatePatternBytes(32));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 64:
            {
                var buf = InlineBuffer64<byte>.FromSpan(CreatePatternBytes(64));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 128:
            {
                var buf = InlineBuffer128<byte>.FromSpan(CreatePatternBytes(128));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            case 256:
            {
                var buf = InlineBuffer256<byte>.FromSpan(CreatePatternBytes(256));
                var enumerator = buf.GetEnumerator();
                var sum = 0;
                while (enumerator.MoveNext())
                {
                    sum += enumerator.Current;
                }

                return sum;
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(capacity));
        }
    }

    [Fact]
    public void LengthAndSizeOf_AllPredefinedCapacities_MatchContiguousLayout()
    {
        // Arrange & Act
        var size16 = Unsafe.SizeOf<InlineBuffer16<int>>();

        // Assert
        Assert.Equal(2, InlineBuffer2<int>.Length);
        Assert.Equal(4, InlineBuffer4<int>.Length);
        Assert.Equal(8, InlineBuffer8<int>.Length);
        Assert.Equal(16, InlineBuffer16<int>.Length);
        Assert.Equal(32, InlineBuffer32<int>.Length);
        Assert.Equal(64, InlineBuffer64<int>.Length);
        Assert.Equal(128, InlineBuffer128<int>.Length);
        Assert.Equal(256, InlineBuffer256<int>.Length);
        Assert.Equal(16 * sizeof(int), size16);
    }

    [Fact]
    public void Constructor_PartialSpan_CopiesItemsAndZeroesTrailingSlots()
    {
        // Arrange
        ReadOnlySpan<int> source = [10, 20, 30];

        // Act
        var buffer = new InlineBuffer8<int>(source);

        // Assert
        Assert.Equal([10, 20, 30, 0, 0, 0, 0, 0], buffer.AsReadOnlySpan());
    }

    [Fact]
    public void Constructor_SpanExceedingCapacity_ThrowsArgumentException()
    {
        // Arrange
        var oversized = new int[9];

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _ = new InlineBuffer8<int>(oversized));
    }

    [Fact]
    public void FromSpan_ReturnAndOutOverloads_CopyItemsAndZeroTrailingSlots()
    {
        // Arrange
        ReadOnlySpan<int> source = [42, 99];

        // Act
        var returned = InlineBuffer4<int>.FromSpan(source);
        InlineBuffer4<int>.FromSpan(source, out var viaOut);

        // Assert
        Assert.Equal([42, 99, 0, 0], returned.AsReadOnlySpan());
        Assert.Equal([42, 99, 0, 0], viaOut.AsReadOnlySpan());
    }

    [Fact]
    public void FillAndClear_OnInlineBuffer_MutateAndResetAllSlots()
    {
        // Arrange
        InlineBuffer4<int> buffer = default;

        // Act
        buffer.Fill(77);
        var filledCopy = buffer.ToArray();
        buffer.Clear();

        // Assert
        Assert.Equal((ReadOnlySpan<int>)[77, 77, 77, 77], filledCopy);
        Assert.Equal([0, 0, 0, 0], buffer.AsReadOnlySpan());
    }

    [Fact]
    public void AsSpanAndAsReadOnlySpan_FullAndSliced_ProjectRequestedElements()
    {
        // Arrange
        var buffer = InlineBuffer8<int>.FromSpan([1, 2, 3, 4, 5, 6, 7, 8]);

        // Act
        buffer.AsSpan(2)[0] = 30;
        buffer.AsSpan(4, 2).Fill(50);

        // Assert
        Assert.Equal([30, 4, 50, 50, 7, 8], buffer.AsReadOnlySpan(2));
        Assert.Equal([4, 50, 50], buffer.AsReadOnlySpan(3, 3));
    }

    [Fact]
    public void CopyToAndTryCopyTo_SufficientAndShortDestinations_CopyOrReturnFalse()
    {
        // Arrange
        var buffer = InlineBuffer4<int>.FromSpan([11, 22, 33, 44]);
        Span<int> destination = stackalloc int[4];

        // Act
        var shortCopied = buffer.TryCopyTo(destination[..2]);
        var fullCopied = buffer.TryCopyTo(destination);
        Span<int> copyDest = stackalloc int[4];
        buffer.CopyTo(copyDest);

        // Assert
        Assert.False(shortCopied);
        Assert.True(fullCopied);
        Assert.Equal([11, 22, 33, 44], destination);
        Assert.Equal([11, 22, 33, 44], copyDest);
    }

    [Fact]
    public void CopyTo_DestinationTooShort_ThrowsArgumentException()
    {
        // Arrange
        var buffer = InlineBuffer4<int>.FromSpan([1, 2, 3, 4]);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => buffer.CopyTo(stackalloc int[2]));
    }

    [Fact]
    public void GetPinnableReference_ViaFixedStatement_PinsFirstElementInPlace()
    {
        // Arrange
        var buffer = InlineBuffer4<int>.FromSpan([100, 200, 300, 400]);

        // Act
        int firstPinned;
        int thirdPinned;
        fixed (int* ptr = buffer)
        {
            firstPinned = ptr[0];
            thirdPinned = ptr[2];
        }

        // Assert
        Assert.Equal(100, firstPinned);
        Assert.Equal(300, thirdPinned);
    }

    [Fact]
    public void GetEnumerator_ForeachRefReadOnly_IteratesAllElements()
    {
        // Arrange
        var buffer = InlineBuffer4<int>.FromSpan([3, 5, 7, 11]);
        var sum = 0;

        // Act
        foreach (ref readonly var item in buffer)
        {
            sum += item;
        }

        // Assert
        Assert.Equal(26, sum);
    }

    [Fact]
    public void Equals_OnBoxedInlineArrayStruct_ThrowsNotSupportedException()
    {
        // Arrange
        InlineBuffer4<byte> buffer = default;
        object boxed = buffer;

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => _ = buffer.Equals(boxed));
    }

    [Fact]
    public void GetHashCode_OnInlineArrayStruct_ThrowsNotSupportedException()
    {
        // Arrange
        InlineBuffer4<byte> buffer = default;

        // Act & Assert
        Assert.Throws<NotSupportedException>(() => _ = buffer.GetHashCode());
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    public void PredefinedBuffer_CreationOverloads_CoverEmptyPartialFullAndOverflow(int capacity)
    {
        // Arrange
        var full = CreatePatternBytes(capacity);
        var over = new byte[capacity + 1];

        // Act
        var verified = VerifyPredefinedCreation(capacity, full, over);

        // Assert
        Assert.True(verified);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    public void PredefinedBuffer_OperationsAndStaticInterfaceMembers_ReturnExpectedSum(int capacity)
    {
        // Arrange
        var expectedSum = 33 + 22 + ((capacity - 2) * 5);

        // Act
        var actualSum = ExercisePredefinedOperations(capacity);

        // Assert
        Assert.Equal(expectedSum, actualSum);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    public void PredefinedBuffer_GetEnumerator_EnumeratesAllElementsByRefReadOnly(int capacity)
    {
        // Arrange
        var expected = 0;
        foreach (var b in CreatePatternBytes(capacity))
        {
            expected += b;
        }

        // Act
        var actual = SumViaExplicitEnumerator(capacity);

        // Assert
        Assert.Equal(expected, actual);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(8)]
    [InlineData(16)]
    [InlineData(32)]
    [InlineData(64)]
    [InlineData(128)]
    [InlineData(256)]
    public void PredefinedBuffer_ReadOnlyInStringViewExtensions_ProjectUtf8AndUtf16Views(int capacity)
    {
        // Arrange & Act
        var projected = ExercisePredefinedReadOnlyInViews(capacity);

        // Assert
        Assert.True(projected);
    }

    [Fact]
    public void Utf8ViewExtensions_ConcreteAndGenericReceivers_ProjectMutableSlicedAndNullTerminatedViews()
    {
        // Arrange
        InlineBuffer16<byte> buffer = default;
        "hello\0GARBAGE!!!"u8.CopyTo(buffer.AsSpan());
        var unterminated = InlineBuffer8<byte>.FromSpan("01234567"u8);

        // Act
        buffer.AsUtf8View(5)[0] = (byte)'H';

        // Assert
        Assert.Equal("Hello", ReadNullTerminatedConcreteUtf8(in buffer));
        Assert.Equal("Hello", ReadNullTerminatedGenericUtf8(ref buffer));
        Assert.Equal(16, ReadFullConcreteUtf8Length(in buffer));
        Assert.Equal(16, ReadFullGenericUtf8Length(ref buffer));
        Assert.Equal("Hell", ReadSlicedConcreteUtf8(in buffer, 4));
        Assert.Equal("Hell", ReadSlicedGenericUtf8(ref buffer, 4));
        Assert.Equal("01234567", ReadNullTerminatedGenericUtf8(ref unterminated));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(17)]
    public void Utf8ViewExtensions_OutOfRangeLength_ThrowsArgumentOutOfRangeException(int invalidLength)
    {
        // Arrange
        InlineBuffer16<byte> buffer = default;

        // Act & Assert
        Assert.Equal(
            "length",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var copy = buffer;
                _ = copy.AsUtf8View(invalidLength);
            }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadSlicedConcreteUtf8(in buffer, invalidLength)).ParamName);
        Assert.Equal(
            "length",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var copy = buffer;
                _ = ReadSlicedGenericUtf8(ref copy, invalidLength);
            }).ParamName);
    }

    [Fact]
    public void Utf16ViewExtensions_ConcreteAndGenericReceivers_ProjectMutableSlicedAndNullTerminatedViews()
    {
        // Arrange
        InlineBuffer16<char> buffer = default;
        "world\0NOISE_DATA".AsSpan().CopyTo(buffer.AsSpan());
        var unterminated = InlineBuffer8<char>.FromSpan("ABCDEFGH");

        // Act
        buffer.AsUtf16View(5)[0] = 'W';

        // Assert
        Assert.Equal("World", ReadNullTerminatedConcreteUtf16(in buffer));
        Assert.Equal("World", ReadNullTerminatedGenericUtf16(ref buffer));
        Assert.Equal(16, ReadFullConcreteUtf16Length(in buffer));
        Assert.Equal(16, ReadFullGenericUtf16Length(ref buffer));
        Assert.Equal("Worl", ReadSlicedConcreteUtf16(in buffer, 4));
        Assert.Equal("Worl", ReadSlicedGenericUtf16(ref buffer, 4));
        Assert.Equal("ABCDEFGH", ReadNullTerminatedGenericUtf16(ref unterminated));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(17)]
    public void Utf16ViewExtensions_OutOfRangeLength_ThrowsArgumentOutOfRangeException(int invalidLength)
    {
        // Arrange
        InlineBuffer16<char> buffer = default;

        // Act & Assert
        Assert.Equal(
            "length",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var copy = buffer;
                _ = copy.AsUtf16View(invalidLength);
            }).ParamName);
        Assert.Equal("length", Assert.Throws<ArgumentOutOfRangeException>(() => _ = ReadSlicedConcreteUtf16(in buffer, invalidLength)).ParamName);
        Assert.Equal(
            "length",
            Assert.Throws<ArgumentOutOfRangeException>(() =>
            {
                var copy = buffer;
                _ = ReadSlicedGenericUtf16(ref copy, invalidLength);
            }).ParamName);
    }
}
