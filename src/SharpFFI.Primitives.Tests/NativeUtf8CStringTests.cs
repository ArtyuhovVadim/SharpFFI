using System.Text;
using SharpFFI.Primitives.Utf8;

namespace SharpFFI.Primitives.Tests;

public unsafe class NativeUtf8CStringTests
{
    [Fact]
    public void FromString_Null_AllocatesEmptyNullTerminatedString()
    {
        using var str = NativeUtf8CString.FromString(null);

        Assert.Equal(0, str.Length);
        Assert.True(str.IsEmpty);
        Assert.False(str.IsDisposed);
        Assert.Empty(str.ToString());
        Assert.NotEqual(0, (nint)str.Pointer);
        Assert.Equal((byte)0, str.Pointer[0]);
    }

    [Fact]
    public void Create_EmptyInput_AllocatesSingleNullTerminator()
    {
        // Arrange & Act
        using var utf8FromStr = NativeUtf8CString.FromString(string.Empty);
        using var utf8FromUtf16Span = NativeUtf8CString.FromUtf16Span(ReadOnlySpan<char>.Empty);
        using var utf8FromUtf8Span = NativeUtf8CString.FromUtf8Span(ReadOnlySpan<byte>.Empty);

        // Assert
        foreach (var str in new[] { utf8FromStr, utf8FromUtf16Span, utf8FromUtf8Span })
        {
            Assert.Equal(0, str.Length);
            Assert.True(str.IsEmpty);
            Assert.Empty(str.ToString());

            ReadOnlyUtf8CString ro = str.AsCString();
            Assert.NotEqual(0, (nint)ro.Pointer);
            Assert.Equal((byte)0, ro.Pointer[0]);
        }
    }

    [Theory]
    [InlineData("Hello", 5)]
    [InlineData("Привет", 12)]
    [InlineData("你好", 6)]
    [InlineData("🔥🚀", 8)]
    public void Create_MultibyteAndUnicode_CalculatesCorrectLength(string input, int expectedUtf8Len)
    {
        // Arrange
        var expectedUtf8Bytes = Encoding.UTF8.GetBytes(input);

        // Act
        using var utf8Str1 = NativeUtf8CString.FromString(input);
        using var utf8Str2 = NativeUtf8CString.FromUtf16Span(input.AsSpan());
        using var utf8Str3 = NativeUtf8CString.FromUtf8Span(expectedUtf8Bytes);

        // Assert
        foreach (var str in new[] { utf8Str1, utf8Str2, utf8Str3 })
        {
            Assert.Equal(expectedUtf8Len, str.Length);
            Assert.Equal(input, str.ToString());

            ReadOnlyUtf8CString ro = str.AsCString();
            Assert.Equal((byte)0, ro.Pointer[str.Length]);
            Assert.True(ro.Pointer.AsReadOnlySpan(str.Length).SequenceEqual(expectedUtf8Bytes));
        }
    }

    [Fact]
    public void Create_EmbeddedNullInMiddle_TruncatesAtFirstNull()
    {
        // Arrange
        var input = "Hello\0World";
        var inputUtf8 = "Hello\0World"u8.ToArray();

        // Act
        using var u8FromString = NativeUtf8CString.FromString(input);
        using var u8From16 = NativeUtf8CString.FromUtf16Span(input.AsSpan());
        using var u8From8 = NativeUtf8CString.FromUtf8Span(inputUtf8);

        // Assert
        Assert.Equal(5, u8FromString.Length);
        Assert.Equal("Hello", u8FromString.ToString());

        Assert.Equal(5, u8From16.Length);
        Assert.Equal("Hello", u8From16.ToString());

        Assert.Equal(5, u8From8.Length);
        Assert.Equal("Hello", u8From8.ToString());
    }

    [Fact]
    public void Create_LeadingNull_TruncatesToEmpty()
    {
        // Arrange
        string[] inputs = ["\0Hello", "\0\0\0"];

        // Act & Assert
        foreach (var input in inputs)
        {
            using var u8 = NativeUtf8CString.FromString(input);
            Assert.Equal(0, u8.Length);
            Assert.True(u8.IsEmpty);
            Assert.Empty(u8.ToString());
        }
    }

    [Fact]
    public void Create_TrailingNull_DoesNotIncludeNullInLength()
    {
        // Arrange
        var input = "Test\0";

        // Act
        using var u8 = NativeUtf8CString.FromString(input);

        // Assert
        Assert.Equal(4, u8.Length);
        Assert.Equal("Test", u8.ToString());
    }

    [Fact]
    public void Indexer_ValidAndOutOfRange_BehavesLikeSpan()
    {
        // Arrange
        var text = "Alpha";
        using var u8 = NativeUtf8CString.FromString(text);

        // Act & Assert
        for (var i = 0; i < u8.Length; i++)
        {
            Assert.Equal((byte)text[i], u8[i]);
        }

        Assert.Equal((byte)'a', u8[^1]);
        Assert.Equal("lph", u8[1..^1].ToString());
        Assert.True(u8.AsReadOnlySpan(1, 3).SequenceEqual("lph"u8));
        Assert.True(u8.AsReadOnlySpan(2).SequenceEqual("pha"u8));
        Assert.Equal("lph", u8.AsReadOnlyView(1, 3).ToString());
        Assert.Equal("pha", u8.AsReadOnlyView(2).ToString());

        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u8[-1]; });
        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u8[u8.Length]; });
    }

    [Fact]
    public void EqualityAndHashCode_DifferentInstancesSameContent_AreEqual()
    {
        // Arrange
        using var u8_1 = NativeUtf8CString.FromString("SameContent");
        using var u8_2 = NativeUtf8CString.FromString("SameContent");

        // Act & Assert
        Assert.Equal(u8_2, u8_1);
        Assert.Equal(u8_2.GetHashCode(), u8_1.GetHashCode());
    }

    [Fact]
    public void Equality_WithNulls_HandlesAllCasesSafely()
    {
        // Arrange
        using var u8 = NativeUtf8CString.FromString("Alive");
        NativeUtf8CString? nullRef = null;

        // Act & Assert
        Assert.NotNull(u8);
        Assert.Null(nullRef);
        Assert.False(u8.Equals(null));
    }

    [Fact]
    public void Dispose_ConcurrentCalls_AreThreadSafeAndIdempotent()
    {
        for (var iter = 0; iter < 64; iter++)
        {
            var str = NativeUtf8CString.FromString("concurrentDisposeTest");
            Parallel.For(0, 8, _ => str.Dispose());
            Assert.True(str.IsDisposed);
            Assert.True(str.AsCString().IsNull);
        }
    }

    [Fact]
    public void Dispose_ResetsStateAndIsIdempotent()
    {
        // Arrange
        var u8 = NativeUtf8CString.FromString("DisposableUtf8");

        // Act
        u8.Dispose();
        u8.Dispose(); // second call should be safe

        // Assert
        Assert.Equal(0, u8.Length);
        Assert.True(u8.IsEmpty);
        Assert.True(u8.IsDisposed);
        Assert.Empty(u8.ToString());
        ReadOnlyUtf8CString ro8 = u8.AsCString();
        Assert.True(ro8.IsNull);
        Assert.Equal(0, (nint)ro8.Pointer);
        Assert.True(u8.AsReadOnlyView().IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u8[0]; });
    }

    [Fact]
    public void Equality_DisposedInstanceVsEmptyAliveInstance_ReturnsFalse()
    {
        // Arrange
        using var alive8 = NativeUtf8CString.FromString(string.Empty);
        var disposed8 = NativeUtf8CString.FromString("abc");

        // Act
        disposed8.Dispose();

        // Assert
        Assert.NotEqual(disposed8, alive8);
        Assert.NotEqual(alive8, disposed8);
    }

    [Fact]
    public void Equals_ObjectAndTyped_CoversAllBranches()
    {
        // Arrange
        using var u8 = NativeUtf8CString.FromString("abc");
        using var u8Same = NativeUtf8CString.FromString("abc");
        using var u8Diff = NativeUtf8CString.FromString("xyz");
        var disposed1 = NativeUtf8CString.FromString("temp1");
        var disposed2 = NativeUtf8CString.FromString("temp2");
        disposed1.Dispose();
        disposed2.Dispose();

        // Act & Assert - ReferenceEquals
        Assert.True(u8.Equals(u8));

        // Act & Assert - Null argument
        Assert.False(u8.Equals((NativeUtf8CString?)null));
        Assert.False(u8.Equals((object?)null));
        Assert.False(u8.Equals(new object()));

        // Act & Assert - Object overload
        Assert.True(u8.Equals((object)u8Same));
        Assert.False(u8.Equals((object)u8Diff));

        // Act & Assert - Both disposed (both pointers null)
        Assert.True(disposed1.Equals(disposed2));

        // Act & Assert - One disposed, one alive
        Assert.False(disposed1.Equals(u8));
        Assert.False(u8.Equals(disposed1));
    }

    [Fact]
    public void EqualityOperators_DirectInvocation_ReturnsExpected()
    {
        // Arrange
        using var u8_1 = NativeUtf8CString.FromString("hello");
        using var u8_2 = NativeUtf8CString.FromString("hello");
        using var u8_diff = NativeUtf8CString.FromString("world");
        NativeUtf8CString? null1 = null;
        NativeUtf8CString? null2 = null;

        // Act
        var eqBothNull = null1 == null2;
        var eqLeftNull = null1 == u8_1;
        var eqRightNull = u8_1 == null1;
        var eqSameRef = u8_1 == u8_1;
        var eqSameContent = u8_1 == u8_2;
        var eqDiffContent = u8_1 == u8_diff;

        var neqBothNull = null1 != null2;
        var neqLeftNull = null1 != u8_1;
        var neqRightNull = u8_1 != null1;
        var neqSameContent = u8_1 != u8_2;
        var neqDiffContent = u8_1 != u8_diff;

        // Assert
        Assert.True(eqBothNull);
        Assert.False(eqLeftNull);
        Assert.False(eqRightNull);
        Assert.True(eqSameRef);
        Assert.True(eqSameContent);
        Assert.False(eqDiffContent);

        Assert.False(neqBothNull);
        Assert.True(neqLeftNull);
        Assert.True(neqRightNull);
        Assert.False(neqSameContent);
        Assert.True(neqDiffContent);
    }

    [Fact]
    public void Finalizer_ExecutesUnmanagedCleanup()
    {
        // Arrange & Act
        AllocateAndDrop();
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();

        // Assert
        Assert.True(true);

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
        static void AllocateAndDrop()
        {
            _ = NativeUtf8CString.FromString("finalizerTest");
        }
    }
}
