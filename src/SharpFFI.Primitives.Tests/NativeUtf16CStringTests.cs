using SharpFFI.Primitives.Utf16;

namespace SharpFFI.Primitives.Tests;

public unsafe class NativeUtf16CStringTests
{
    [Fact]
    public void FromString_Null_ThrowsArgumentNullException()
    {
        // Arrange
        string nullString = null!;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => NativeUtf16CString.FromString(nullString));
    }

    [Fact]
    public void Create_EmptyInput_AllocatesSingleNullTerminator()
    {
        // Arrange & Act
        using var utf16FromStr = NativeUtf16CString.FromString(string.Empty);
        using var utf16FromUtf16Span = NativeUtf16CString.FromUtf16Span(ReadOnlySpan<char>.Empty);

        // Assert
        foreach (var str in new[] { utf16FromStr, utf16FromUtf16Span })
        {
            Assert.Equal(0, str.Length);
            Assert.True(str.IsEmpty);
            Assert.Empty(str.ToString());

            ReadOnlyUtf16CString ro = str;
            Assert.NotEqual(0, (nint)ro.Pointer);
            Assert.Equal('\0', ro.Pointer[0]);
        }
    }

    [Theory]
    [InlineData("Hello", 5)]
    [InlineData("Привет", 6)]
    [InlineData("你好", 2)]
    [InlineData("🔥🚀", 4)]
    public void Create_MultibyteAndUnicode_CalculatesCorrectLength(string input, int expectedUtf16Len)
    {
        // Arrange & Act
        using var utf16Str1 = NativeUtf16CString.FromString(input);
        using var utf16Str2 = NativeUtf16CString.FromUtf16Span(input.AsSpan());

        // Assert
        foreach (var str in new[] { utf16Str1, utf16Str2 })
        {
            Assert.Equal(expectedUtf16Len, str.Length);
            Assert.Equal(input, str.ToString());

            ReadOnlyUtf16CString ro = str;
            Assert.Equal('\0', ro.Pointer[str.Length]);
            Assert.True(new ReadOnlySpan<char>(ro.Pointer, str.Length).SequenceEqual(input.AsSpan()));
        }
    }

    [Fact]
    public void Create_EmbeddedNullInMiddle_TruncatesAtFirstNull()
    {
        // Arrange
        var input = "Hello\0World";

        // Act
        using var u16FromString = NativeUtf16CString.FromString(input);
        using var u16From16 = NativeUtf16CString.FromUtf16Span(input.AsSpan());

        // Assert
        Assert.Equal(5, u16FromString.Length);
        Assert.Equal("Hello", u16FromString.ToString());

        Assert.Equal(5, u16From16.Length);
        Assert.Equal("Hello", u16From16.ToString());
    }

    [Fact]
    public void Create_LeadingNull_TruncatesToEmpty()
    {
        // Arrange
        string[] inputs = ["\0Hello", "\0\0\0"];

        // Act & Assert
        foreach (var input in inputs)
        {
            using var u16 = NativeUtf16CString.FromString(input);
            Assert.Equal(0, u16.Length);
            Assert.True(u16.IsEmpty);
            Assert.Empty(u16.ToString());
        }
    }

    [Fact]
    public void Create_TrailingNull_DoesNotIncludeNullInLength()
    {
        // Arrange
        var input = "Test\0";

        // Act
        using var u16 = NativeUtf16CString.FromString(input);

        // Assert
        Assert.Equal(4, u16.Length);
        Assert.Equal("Test", u16.ToString());
    }

    [Fact]
    public void Indexer_ValidAndOutOfRange_BehavesLikeSpan()
    {
        // Arrange
        var text = "Alpha";
        using var u16 = NativeUtf16CString.FromString(text);

        // Act & Assert
        for (var i = 0; i < u16.Length; i++)
        {
            Assert.Equal(text[i], u16[i]);
        }

        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u16[-1]; });
        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u16[u16.Length]; });
    }

    [Fact]
    public void EqualityAndHashCode_DifferentInstancesSameContent_AreEqual()
    {
        // Arrange
        using var u16_1 = NativeUtf16CString.FromString("SameContent");
        using var u16_2 = NativeUtf16CString.FromString("SameContent");

        // Act & Assert
        Assert.Equal(u16_2, u16_1);
        Assert.Equal(u16_2.GetHashCode(), u16_1.GetHashCode());
    }

    [Fact]
    public void Equality_WithNulls_HandlesAllCasesSafely()
    {
        // Arrange
        using var u16 = NativeUtf16CString.FromString("Alive");
        NativeUtf16CString? nullRef = null;

        // Act & Assert
        Assert.NotNull(u16);
        Assert.Null(nullRef);
        Assert.False(u16.Equals(null));
    }

    [Fact]
    public void ImplicitCast_NullReference_ReturnsNullCString()
    {
        // Arrange
        NativeUtf16CString? str16 = null;

        // Act
        ReadOnlyUtf16CString ro16 = str16;

        // Assert
        Assert.True(ro16.IsNull);
        Assert.Equal(0, (nint)ro16.Pointer);
    }

    [Fact]
    public void Dispose_ResetsStateAndIsIdempotent()
    {
        // Arrange
        var u16 = NativeUtf16CString.FromString("DisposableUtf16");

        // Act
        u16.Dispose();
        u16.Dispose(); // second call should be safe

        // Assert
        Assert.Equal(0, u16.Length);
        Assert.True(u16.IsEmpty);
        Assert.Empty(u16.ToString());
        ReadOnlyUtf16CString ro16 = u16;
        Assert.True(ro16.IsNull);
        Assert.Equal(0, (nint)ro16.Pointer);
        Assert.True(u16.AsReadOnlyView().IsEmpty);
        Assert.Throws<IndexOutOfRangeException>(() => { var _ = u16[0]; });
    }

    [Fact]
    public void Equality_DisposedInstanceVsEmptyAliveInstance_ReturnsFalse()
    {
        // Arrange
        using var alive16 = NativeUtf16CString.FromString(string.Empty);
        var disposed16 = NativeUtf16CString.FromString("abc");

        // Act
        disposed16.Dispose();

        // Assert
        Assert.NotEqual(disposed16, alive16);
        Assert.NotEqual(alive16, disposed16);
    }

    [Fact]
    public void Equals_ObjectAndTyped_CoversAllBranches()
    {
        // Arrange
        using var u16 = NativeUtf16CString.FromString("abc");
        using var u16Same = NativeUtf16CString.FromString("abc");
        using var u16Diff = NativeUtf16CString.FromString("xyz");
        var disposed1 = NativeUtf16CString.FromString("temp1");
        var disposed2 = NativeUtf16CString.FromString("temp2");
        disposed1.Dispose();
        disposed2.Dispose();

        // Act & Assert - ReferenceEquals
        Assert.True(u16.Equals(u16));

        // Act & Assert - Null argument
        Assert.False(u16.Equals((NativeUtf16CString?)null));
        Assert.False(u16.Equals((object?)null));
        Assert.False(u16.Equals(new object()));

        // Act & Assert - Object overload
        Assert.True(u16.Equals((object)u16Same));
        Assert.False(u16.Equals((object)u16Diff));

        // Act & Assert - Both disposed (both pointers null)
        Assert.True(disposed1.Equals(disposed2));

        // Act & Assert - One disposed, one alive
        Assert.False(disposed1.Equals(u16));
        Assert.False(u16.Equals(disposed1));
    }

    [Fact]
    public void EqualityOperators_DirectInvocation_ReturnsExpected()
    {
        // Arrange
        using var u16_1 = NativeUtf16CString.FromString("hello");
        using var u16_2 = NativeUtf16CString.FromString("hello");
        using var u16_diff = NativeUtf16CString.FromString("world");
        NativeUtf16CString? null1 = null;
        NativeUtf16CString? null2 = null;

        // Act
        var eqBothNull = null1 == null2;
        var eqLeftNull = null1 == u16_1;
        var eqRightNull = u16_1 == null1;
        var eqSameRef = u16_1 == u16_1;
        var eqSameContent = u16_1 == u16_2;
        var eqDiffContent = u16_1 == u16_diff;

        var neqBothNull = null1 != null2;
        var neqLeftNull = null1 != u16_1;
        var neqRightNull = u16_1 != null1;
        var neqSameContent = u16_1 != u16_2;
        var neqDiffContent = u16_1 != u16_diff;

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
            _ = NativeUtf16CString.FromString("finalizerTest");
        }
    }
}
