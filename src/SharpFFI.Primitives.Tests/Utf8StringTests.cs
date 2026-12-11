using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public static unsafe partial class Utf8StringTests
{
    [LibraryImport("ucrtbase", EntryPoint = "strstr")]
    private static partial ReadOnlyUtf8CString UcrtStrStrManaged(Utf8String haystack, Utf8String needle);

    [LibraryImport("SharpFFI_MockNative")]
    private static partial void MockUtf8StringElementsIn(ReadOnlySpan<Utf8String> items, int count);

    [Fact]
    public static void LayoutAndEmptyInvariants_MatchSingleReferenceAndNullTermination()
    {
        Assert.Equal(nint.Size, Unsafe.SizeOf<Utf8String>());

        Utf8String def = default;
        Utf8String empty = Utf8String.Empty;

        Assert.True(def.IsEmpty);
        Assert.True(empty.IsEmpty);
        Assert.Equal(0, def.Length);
        Assert.Equal(0, empty.Length);
        Assert.Equal(def, empty);
        Assert.True(def == empty);
        Assert.Equal(def.GetHashCode(), empty.GetHashCode());
        Assert.Equal(string.Empty, def.ToString());

        fixed (byte* pDef = def)
        fixed (byte* pEmpty = empty)
        {
            Assert.NotNull(pDef);
            Assert.NotNull(pEmpty);
            Assert.Equal((byte)0, *pDef);
            Assert.Equal((byte)0, *pEmpty);
        }
    }

    [Fact]
    public static void CreationIndexersViewsEmbeddedNullTruncationAndCopyTo_WorkCorrectly()
    {
        var s = Utf8String.FromString("  Привет, SharpFFI!  ");
        Assert.False(s.IsEmpty);
        Assert.False(s.IsAscii);
        Assert.True(s.IsValidUtf8);
        Assert.Equal("  Привет, SharpFFI!  ", s.ToString());

        // Index, Range, AsReadOnlySpan, and AsReadOnlyView slicing
        Assert.Equal((byte)' ', s[0]);
        Assert.Equal((byte)' ', s[^1]);
        ReadOnlyUtf8StringView rangeView = s[^11..^3];
        Assert.Equal("SharpFFI", rangeView.ToString());
        Assert.Equal("SharpFFI", s.AsReadOnlyView(s.Length - 11, 8).ToString());
        Assert.Equal("SharpFFI!  ", s.AsReadOnlyView(s.Length - 11).ToString());
        Assert.True(s.AsReadOnlySpan(s.Length - 11, 8).SequenceEqual("SharpFFI"u8));
        Assert.True(s.AsReadOnlySpan(s.Length - 11).SequenceEqual("SharpFFI!  "u8));

        ReadOnlyUtf8StringView trimmed = s.AsReadOnlyView().Trim();
        Assert.Equal("Привет, SharpFFI!", trimmed.ToString());
        Assert.True(trimmed.StartsWith("привет"u8, StringComparison.OrdinalIgnoreCase));

        ReadOnlyUtf8StringView subView = trimmed[^9..^1];
        Assert.Equal("SharpFFI", subView.ToString());
        Assert.True(subView.IsAscii);

        Utf8String materialized = subView.ToUtf8String();
        Assert.Equal("SharpFFI", materialized.ToString());
        Assert.True(materialized.IsAscii);

        // Unambiguous CopyTo / TryCopyTo across byte[], InlineBuffer, Span<byte>, default, and Utf8StringView
        var arrDst = new byte[8];
        materialized.CopyTo(arrDst);
        Assert.Equal("SharpFFI"u8.ToArray(), arrDst);

        InlineBuffer16<byte> inlineDst = default;
        Assert.True(materialized.TryCopyTo(inlineDst));
        Assert.True(inlineDst.AsReadOnlySpan(0, 8).SequenceEqual("SharpFFI"u8));
        Assert.False(materialized.TryCopyTo(default));

        Span<byte> viewStorage = stackalloc byte[8];
        materialized.CopyTo(Utf8StringView.FromUtf8Span(viewStorage));
        Assert.True(viewStorage.SequenceEqual("SharpFFI"u8));

        // Null string becomes Empty (""\0) on FromString, while IParsable.Parse(null) still throws
        var fromNullStr = Utf8String.FromString(null);
        Assert.True(fromNullStr.IsEmpty);
        Assert.Equal(Utf8String.Empty, fromNullStr);
        static T ParseString<T>(string s) where T : IParsable<T> => T.Parse(s, null);
        Assert.Throws<ArgumentNullException>(() => _ = ParseString<Utf8String>(null!));

        // Embedded null truncation across all factories (Length always matches C strlen)
        Assert.Equal("abc", Utf8String.FromString("abc\0ignored").ToString());
        Assert.Equal(3, Utf8String.FromString("abc\0ignored").Length);
        Assert.Equal("xy", Utf8String.FromUtf8Span("xy\0tail"u8).ToString());
        Assert.True(Utf8String.FromString("\0leading").IsEmpty);
        Assert.True(Utf8String.FromUtf8Span("\0leading"u8).IsEmpty);
        Assert.Equal("left_right", Utf8String.Concat("left_\0drop"u8, "right\0drop"u8).ToString());

        var createdTruncated = Utf8String.Create(6, 0, static (span, _) => "hi\0zzz"u8.CopyTo(span));
        Assert.Equal(2, createdTruncated.Length);
        Assert.Equal("hi", createdTruncated.ToString());

        // Create callback (normal path without embedded nulls)
        var created = Utf8String.Create(5, (byte)'A', static (span, start) =>
        {
            for (var i = 0; i < span.Length; i++)
            {
                span[i] = (byte)(start + i);
            }
        });
        Assert.Equal("ABCDE", created.ToString());

        fixed (byte* pCreated = created)
        {
            Assert.Equal((byte)'A', pCreated[0]);
            Assert.Equal((byte)0, pCreated[5]);
        }

        // Concat and +
        var combined = materialized + Utf8String.FromUtf8Span("::"u8) + created;
        Assert.Equal("SharpFFI::ABCDE", combined.ToString());
    }

    [Fact]
    public static void CollectionsFormattingParsingAndConversions_WorkCorrectly()
    {
        var dict = new Dictionary<Utf8String, int>
        {
            [Utf8String.FromUtf8Span("alpha"u8)] = 1,
            [Utf8String.FromString("бета")] = 2
        };

        Assert.Equal(1, dict[Utf8String.FromString("alpha")]);
        Assert.Equal(2, dict[Utf8String.FromUtf8Span("бета"u8)]);

        var s = Utf8String.FromString("Hello\nWorld");
        var lines = new List<string>();
        foreach (var line in s.EnumerateLines())
        {
            lines.Add(line.ToString());
        }
        Assert.Equal(["Hello", "World"], lines);

        // String interpolation (ISpanFormattable & IUtf8SpanFormattable)
        Assert.Equal("[Hello\nWorld]", $"[{s}]");

        Span<byte> utf8Buf = stackalloc byte[32];
        Assert.True(System.Text.Unicode.Utf8.TryWrite(utf8Buf, $"<{s}>", out var written));
        Assert.Equal("<Hello\nWorld>"u8, utf8Buf[..written]);

        // Generic Parsable
        static T ParseUtf8<T>(ReadOnlySpan<byte> utf8) where T : IUtf8SpanParsable<T> => T.Parse(utf8, null);
        var parsed = ParseUtf8<Utf8String>("parsed-value"u8);
        Assert.Equal("parsed-value", parsed.ToString());

        // ToUtf8String on NativeUtf8CString and ReadOnlyUtf8CString
        using var native = NativeUtf8CString.FromString("from-native");
        ReadOnlyUtf8CString roC = native.AsCString();
        Assert.Equal("from-native", native.ToUtf8String().ToString());
        Assert.Equal("from-native", roC.ToUtf8String().ToString());
    }

    [Fact]
    public static void LibraryImportAndElementInMarshaller_PinAndMarshalUtf8StringCorrectly()
    {
        var needle = Utf8String.FromString("managed");

        if (OperatingSystem.IsWindows())
        {
            var haystack = Utf8String.FromString("SharpFFI managed Utf8String interop");
            fixed (byte* pHaystack = haystack)
            {
                var found = UcrtStrStrManaged(haystack, needle);
                Assert.False(found.IsNull);
                Assert.Equal("managed Utf8String interop", found.ToString());
                // Prove zero-copy pinning: strstr returned an interior pointer into haystack's own byte[]!
                Assert.Equal((nint)(pHaystack + 9), (nint)found.Pointer);
            }
        }

        // Direct Utf8StringMarshaller + ElementIn round-trip & null handling
        var nonEmptyPtr = Utf8StringMarshaller.ConvertToUnmanaged(needle);
        try
        {
            Assert.Equal("managed", ReadOnlyUtf8CString.FromPointer(nonEmptyPtr).ToString());
            Assert.Equal((byte)0, nonEmptyPtr[needle.Length]);
        }
        finally
        {
            Utf8StringMarshaller.Free(nonEmptyPtr);
        }

        var emptyPtr = Utf8StringMarshaller.ConvertToUnmanaged(default);
        try
        {
            Assert.Equal((byte)0, *emptyPtr);
        }
        finally
        {
            Utf8StringMarshaller.Free(emptyPtr);
        }

        var elemPtr = Utf8StringMarshaller.ElementIn.ConvertToUnmanaged(needle);
        try
        {
            var backManaged = Utf8StringMarshaller.ElementIn.ConvertToManaged(elemPtr);
            Assert.Equal(needle, backManaged);
        }
        finally
        {
            Utf8StringMarshaller.ElementIn.Free(elemPtr);
        }

        Assert.True(Utf8StringMarshaller.ElementIn.ConvertToManaged(null).IsEmpty);
    }

    [Fact]
    public static void SpanEqualityAndComparison_HandleLiteralsViewsArraysAndDefaultInstances()
    {
        Utf8String def = default;
        Utf8String empty = Utf8String.Empty;
        var a1 = Utf8String.FromString("SharpFFI");
        var a2 = Utf8String.FromUtf8Span("SharpFFI"u8);
        var b = Utf8String.FromString("SharpFFJ");
        var rawBytes = "SharpFFI"u8.ToArray();

        Assert.True(def.Span.IsEmpty);
        Assert.True(empty.Span.IsEmpty);
        Assert.True(def.Equals(def));
        Assert.True(def.Equals(empty));
        Assert.True(empty.Equals(def));
        Assert.True(a1.Equals(a1));
        Assert.True(a1.Equals(a2));
        Assert.False(a1.Equals(b));
        Assert.False(a1.Equals(def));

        // Direct operator == / != with u8 literals, byte[], Span<byte>, ReadOnlyUtf8StringView, and Utf8StringView
        Assert.True(a1 == "SharpFFI"u8);
        Assert.True("SharpFFI"u8 == a1);
        Assert.True(a1 != "SharpFFJ"u8);
        Assert.True("SharpFFJ"u8 != a1);
        Assert.True(def == ""u8);
        Assert.True(a1 == rawBytes);
        Assert.True(a1 == rawBytes.AsSpan());
        Assert.True(a1 == ReadOnlyUtf8StringView.FromUtf8Span(rawBytes));
        Assert.True(a1 == Utf8StringView.FromUtf8Span(rawBytes));

        Assert.Equal(0, def.CompareTo(empty));
        Assert.Equal(0, a1.CompareTo(a1));
        Assert.Equal(0, a1.CompareTo(a2));
        Assert.True(a1.CompareTo(b) < 0);
        Assert.True(b.CompareTo(a1) > 0);
        Assert.Equal(1, a1.CompareTo((object?)null));
        Assert.Equal(0, a1.CompareTo((object)a2));
        Assert.Throws<ArgumentException>(() => _ = a1.CompareTo("not-utf8"));
    }
}
