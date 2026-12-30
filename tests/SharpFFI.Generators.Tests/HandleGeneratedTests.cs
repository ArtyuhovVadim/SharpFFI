using System.Globalization;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Generators.Tests;

[Handle]
public readonly partial struct DefaultOpaqueHandle;

[Handle(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct WindowHandle;

[Handle<nuint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct UnsignedPtrHandle;

[Handle<uint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct GlTexture;

[Handle<int>(Ctor = DefaultHandleCtor.Internal)]
public readonly partial struct FileDescriptor;

[Handle<ulong>(Ctor = DefaultHandleCtor.Private)]
public readonly partial struct PrivateVkImage
{
    public static PrivateVkImage CreateForTest(ulong raw) => new(raw);
}

[Handle(Ctor = DefaultHandleCtor.Public)]
public readonly ref partial struct ScopedRefHandle;

public readonly struct ShaderTag;

[Handle<uint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct TaggedResource<TTag>;

[Handle(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct Handle;

public sealed class HandleGeneratedTests
{
    [Fact]
    public void SizeOf_AllGeneratedHandleVariants_MatchesUnderlyingPrimitiveSize()
    {
        // Arrange & Act
        var opaqueSize = Unsafe.SizeOf<DefaultOpaqueHandle>();
        var windowSize = Unsafe.SizeOf<WindowHandle>();
        var uptrSize = Unsafe.SizeOf<UnsignedPtrHandle>();
        var glTextureSize = Unsafe.SizeOf<GlTexture>();
        var fdSize = Unsafe.SizeOf<FileDescriptor>();
        var vkImageSize = Unsafe.SizeOf<PrivateVkImage>();
        var nestedPipelineSize = Unsafe.SizeOf<NativeGraphicsApi.Pipelines.ComputePipeline>();

        // Assert
        Assert.Equal(Unsafe.SizeOf<nint>(), opaqueSize);
        Assert.Equal(Unsafe.SizeOf<nint>(), windowSize);
        Assert.Equal(Unsafe.SizeOf<nuint>(), uptrSize);
        Assert.Equal(sizeof(uint), glTextureSize);
        Assert.Equal(sizeof(int), fdSize);
        Assert.Equal(sizeof(ulong), vkImageSize);
        Assert.Equal(sizeof(ulong), nestedPipelineSize);
    }

    [Fact]
    public void Null_StaticProperty_HasZeroUnderlyingValueAndIsNullTrue()
    {
        // Arrange & Act
        var opaqueNull = DefaultOpaqueHandle.Null;
        var windowNull = WindowHandle.Null;

        // Assert
        Assert.True(opaqueNull.IsNull);
        Assert.Equal((nint)0, (nint)opaqueNull);
        Assert.True(windowNull.IsNull);
        Assert.Equal((nint)0, windowNull.Value);
    }

    [Fact]
    public void Ctor_PublicHandleWithNonZeroValue_PopulatesValueAndExplicitCast()
    {
        // Arrange
        const nint raw = 0x123ABC;

        // Act
        var hwnd = new WindowHandle(raw);
        var castValue = (nint)hwnd;

        // Assert
        Assert.False(hwnd.IsNull);
        Assert.Equal(raw, hwnd.Value);
        Assert.Equal(raw, castValue);
    }

    [Fact]
    public void Ctor_StructLiterallyNamedHandle_RoundTripsWithoutMemberNameCollision()
    {
        // Arrange
        const nint raw = 0x777;

        // Act
        var namedHandle = new Handle(raw);

        // Assert
        Assert.Equal(raw, namedHandle.Value);
        Assert.Equal(raw, (nint)namedHandle);
    }

    [Fact]
    public void Ctor_DefaultHandleCtorNone_EmitsNoInstanceConstructors()
    {
        // Arrange
        const BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        // Act
        var ctors = typeof(DefaultOpaqueHandle).GetConstructors(flags);

        // Assert
        Assert.Empty(ctors);
    }

    [Fact]
    public void ConversionOperators_GeneratedHandle_EmitsOnlyExplicitToUnderlyingAndNoImplicit()
    {
        // Arrange
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static;

        // Act
        var publicStaticMethods = typeof(GlTexture).GetMethods(flags);

        // Assert
        Assert.DoesNotContain(publicStaticMethods, static m => m.Name == "op_Implicit");
        var explicitOp = Assert.Single(publicStaticMethods, static m => m.Name == "op_Explicit");
        Assert.Equal(typeof(uint), explicitOp.ReturnType);
        Assert.Equal(typeof(GlTexture), Assert.Single(explicitOp.GetParameters()).ParameterType);
    }

    [Fact]
    public void BooleanOperators_NullAndNonNullHandles_EvaluateTruthinessAndNegation()
    {
        // Arrange
        var nonNull = new GlTexture(10);
        var nullHandle = GlTexture.Null;

        // Act
        var negatedNull = !nullHandle;
        var negatedNonNull = !nonNull;
        var nonNullBranch = nonNull ? 1 : 0;
        var nullBranch = nullHandle ? 1 : 0;

        // Assert
        Assert.True(negatedNull);
        Assert.False(negatedNonNull);
        Assert.Equal(1, nonNullBranch);
        Assert.Equal(0, nullBranch);
    }

    [Fact]
    public void EqualityAndHashCode_TypedBoxedAndIncompatibleObjects_ReturnExpectedResults()
    {
        // Arrange
        var t1 = new GlTexture(10);
        var t2 = new GlTexture(10);
        var t3 = new GlTexture(25);

        // Act
        var opEqual = t1 == t2;
        var opNotEqual = t1 != t3;
        var typedEquals = t1.Equals(t2);
        var boxedEquals = t1.Equals((object)t2);
        var wrongTypeEquals = t1.Equals((object)"not a handle");
        var hash = t1.GetHashCode();

        // Assert
        Assert.True(opEqual);
        Assert.True(opNotEqual);
        Assert.True(typedEquals);
        Assert.True(boxedEquals);
        Assert.False(wrongTypeEquals);
        Assert.Equal(10u.GetHashCode(), hash);
    }

    [Fact]
    public void ComparisonOperators_EqualAndOrderedHandles_FollowUnderlyingOrder()
    {
        // Arrange
        var t1 = new GlTexture(10);
        var t2 = new GlTexture(10);
        var t3 = new GlTexture(25);

        // Act & Assert
        Assert.True(t1 < t3);
        Assert.True(t3 > t1);
        Assert.True(t1 <= t2);
        Assert.True(t1 >= t2);
        Assert.True(t1 <= t3);
        Assert.True(t3 >= t1);
    }

    [Fact]
    public void CompareTo_TypedBoxedAndArraySort_OrdersHandlesWithNullFirst()
    {
        // Arrange
        var t1 = new GlTexture(10);
        var t2 = new GlTexture(10);
        var t3 = new GlTexture(25);
        GlTexture[] array = [t3, GlTexture.Null, t1];

        // Act
        Array.Sort(array);

        // Assert
        Assert.Equal(0, t1.CompareTo(t2));
        Assert.True(t1.CompareTo(t3) < 0);
        Assert.True(t3.CompareTo(t1) > 0);
        Assert.True(t1.CompareTo((object?)null) > 0);
        Assert.True(t1.CompareTo((object)t3) < 0);
        Assert.Equal([GlTexture.Null, t1, t3], array);
    }

    [Fact]
    public void CompareTo_ObjectOfIncompatibleType_ThrowsArgumentException()
    {
        // Arrange
        var texture = new GlTexture(10);

        // Act & Assert
        Assert.Throws<ArgumentException>(() => texture.CompareTo("invalid"));
    }

    [Fact]
    public void ToString_PointerLikeHandles_FormatsUpperHexWithPrefixAndSupportsCustomFormat()
    {
        // Arrange
        var hwnd = new WindowHandle(0x123123);
        var uptr = new UnsignedPtrHandle(0xCAFE);

        // Act
        var hwndText = hwnd.ToString();
        var nullText = WindowHandle.Null.ToString();
        var uptrText = uptr.ToString();
        var unformattedFallback = hwnd.ToString(null, CultureInfo.InvariantCulture);
        var customHex = hwnd.ToString("X8", CultureInfo.InvariantCulture);

        // Assert
        Assert.Equal("WindowHandle(0x123123)", hwndText);
        Assert.Equal("WindowHandle(0x0)", nullText);
        Assert.Equal("UnsignedPtrHandle(0xCAFE)", uptrText);
        Assert.Equal("WindowHandle(0x123123)", unformattedFallback);
        Assert.Equal("00123123", customHex);
    }

    [Fact]
    public void ToString_IntegerNestedAndGenericHandles_FormatsDecimalTypeWrapperAndCustomFormat()
    {
        // Arrange
        var tex = new GlTexture(42);
        var fd = new FileDescriptor(-1);
        var img = PrivateVkImage.CreateForTest(9001);
        var nested = new NativeGraphicsApi.Pipelines.ComputePipeline(77);
        var tagged = new TaggedResource<ShaderTag>(55);

        // Act
        var texDefault = tex.ToString();
        var texHex = tex.ToString("X4", CultureInfo.InvariantCulture);
        var fdText = fd.ToString(null, CultureInfo.InvariantCulture);
        var imgText = img.ToString();
        var nestedText = nested.ToString();
        var taggedText = tagged.ToString();

        // Assert
        Assert.Equal("GlTexture(42)", texDefault);
        Assert.Equal("002A", texHex);
        Assert.Equal("FileDescriptor(-1)", fdText);
        Assert.Equal("PrivateVkImage(9001)", imgText);
        Assert.Equal("ComputePipeline(77)", nestedText);
        Assert.Equal("TaggedResource<ShaderTag>(55)", taggedText);
    }

    [Fact]
    public void TryFormat_Utf16Destination_WritesDefaultAndCustomFormatsAndRejectsTooSmallSpan()
    {
        // Arrange
        var hwnd = new WindowHandle(0x123123);
        var tex = new GlTexture(42);
        Span<char> charBuf = stackalloc char[64];

        // Act
        var defaultOk = hwnd.TryFormat(charBuf, out var defaultWritten);
        var defaultText = charBuf[..defaultWritten].ToString();
        var tooSmallOk = hwnd.TryFormat(charBuf[..5], out var failedChars);
        var customOk = tex.TryFormat(charBuf, out var customWritten, "X", CultureInfo.InvariantCulture);
        var customText = charBuf[..customWritten].ToString();

        // Assert
        Assert.True(defaultOk);
        Assert.Equal("WindowHandle(0x123123)", defaultText);
        Assert.False(tooSmallOk);
        Assert.Equal(0, failedChars);
        Assert.True(customOk);
        Assert.Equal("2A", customText);
    }

    [Fact]
    public void TryFormat_Utf8Destination_WritesInterpolatedAndCustomFormatsAndRejectsTooSmallSpan()
    {
        // Arrange
        var hwnd = new WindowHandle(0x123123);
        var tex = new GlTexture(42);
        Span<byte> utf8Buf = stackalloc byte[64];
        Span<byte> hexBuf = stackalloc byte[16];

        // Act
        var interpolatedOk = Utf8.TryWrite(utf8Buf, CultureInfo.InvariantCulture, $"{hwnd}:{tex}", out var bytesWritten);
        var hexOk = tex.TryFormat(hexBuf, out var hexWritten, "X4", CultureInfo.InvariantCulture);
        var tooSmallOk = tex.TryFormat(utf8Buf[..3], out var failedBytes);

        // Assert
        Assert.True(interpolatedOk);
        Assert.Equal("WindowHandle(0x123123):GlTexture(42)", Encoding.UTF8.GetString(utf8Buf[..bytesWritten]));
        Assert.True(hexOk);
        Assert.Equal("002A", Encoding.UTF8.GetString(hexBuf[..hexWritten]));
        Assert.False(tooSmallOk);
        Assert.Equal(0, failedBytes);
    }

    [Fact]
    public void RefStructHandle_TruthinessComparisonCastsAndZeroAllocFormatting_WorkAsExpected()
    {
        // Arrange
        var s1 = new ScopedRefHandle(0xBEEF);
        var s2 = new ScopedRefHandle(0xBEEF);
        var empty = ScopedRefHandle.Null;
        Span<char> utf16 = stackalloc char[32];
        Span<byte> utf8 = stackalloc byte[32];

        // Act
        var utf16Ok = s1.TryFormat(utf16, out var charsWritten);
        var utf8Ok = s1.TryFormat(utf8, out var bytesWritten);

        // Assert
        Assert.True(empty.IsNull);
        Assert.False(s1.IsNull);
        Assert.True(!empty);
        Assert.False(!s1);
        Assert.Equal(1, s1 ? 1 : 0);
        Assert.Equal(0, empty ? 1 : 0);
        Assert.True(s1.Equals(s2));
        Assert.True(s1 == s2);
        Assert.True(s1 != empty);
        Assert.True(empty < s1);
        Assert.True(s1 > empty);
        Assert.True(s1 <= s2);
        Assert.True(s1 >= s2);
        Assert.True(s1.CompareTo(empty) > 0);
        Assert.Equal((nint)0xBEEF, (nint)s1);
        Assert.Equal("ScopedRefHandle(0xBEEF)", s1.ToString());
        Assert.Equal("BEEF", s1.ToString("X", CultureInfo.InvariantCulture));
        Assert.True(utf16Ok);
        Assert.Equal("ScopedRefHandle(0xBEEF)", utf16[..charsWritten].ToString());
        Assert.True(utf8Ok);
        Assert.Equal("ScopedRefHandle(0xBEEF)", Encoding.UTF8.GetString(utf8[..bytesWritten]));
    }

    [Fact]
    public unsafe void PtrComposition_PointerToHandleTableInInlineList_IndexesAndDereferencesHandles()
    {
        // Arrange
        Span<WindowHandle> nativeWindows = [new WindowHandle(0x100), new WindowHandle(0x200), WindowHandle.Null];

        // Act & Assert
        fixed (WindowHandle* rawWindows = nativeWindows)
        {
            Ptr<WindowHandle> windowsOut = rawWindows;
            InlineList<Ptr<WindowHandle>, InlineBuffer4<Ptr<WindowHandle>>> table = new([windowsOut, windowsOut + 1]);

            Assert.Equal(1, windowsOut ? 1 : 0);
            Assert.Equal(new WindowHandle(0x100), windowsOut[0]);
            Assert.Equal(new WindowHandle(0x200), (windowsOut + 1).AsRef());
            Assert.True(windowsOut[2].IsNull);
            Assert.Equal(2, table.Count);
            Assert.Equal((nint)0x200, table[1].AsRef().Value);
        }
    }
}

internal static partial class NativeGraphicsApi
{
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial WindowHandle MockCreateWindow(
        GlTexture texture,
        Pipelines.ComputePipeline pipeline,
        Ptr<WindowHandle> outWindows,
        ReadOnlyPtr<GlTexture> inputTextures,
        Span<Ptr<WindowHandle>> windowPtrTable);

    internal partial struct Pipelines
    {
        [Handle<ulong>(Ctor = DefaultHandleCtor.Public)]
        public readonly partial struct ComputePipeline;
    }
}
