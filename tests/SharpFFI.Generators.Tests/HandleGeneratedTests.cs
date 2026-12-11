using System.Globalization;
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

internal static partial class NativeGraphicsApi
{
    internal partial struct Pipelines
    {
        [Handle<ulong>(Ctor = DefaultHandleCtor.Public)]
        public readonly partial struct ComputePipeline;
    }

    // Compile-time verification that generated handles and Ptr<THandle> are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial WindowHandle MockCreateWindow(
        GlTexture texture,
        Pipelines.ComputePipeline pipeline,
        Ptr<WindowHandle> outWindows,
        ReadOnlyPtr<GlTexture> inputTextures,
        Span<Ptr<WindowHandle>> windowPtrTable);
}

public class HandleGeneratedTests
{
    [Fact]
    public void UnderlyingSizesAndNullSemantics_MatchExpectedAbi()
    {
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<DefaultOpaqueHandle>());
        Assert.Equal(Unsafe.SizeOf<nint>(), Unsafe.SizeOf<WindowHandle>());
        Assert.Equal(Unsafe.SizeOf<nuint>(), Unsafe.SizeOf<UnsignedPtrHandle>());
        Assert.Equal(sizeof(uint), Unsafe.SizeOf<GlTexture>());
        Assert.Equal(sizeof(int), Unsafe.SizeOf<FileDescriptor>());
        Assert.Equal(sizeof(ulong), Unsafe.SizeOf<PrivateVkImage>());
        Assert.Equal(sizeof(ulong), Unsafe.SizeOf<NativeGraphicsApi.Pipelines.ComputePipeline>());

        Assert.True(DefaultOpaqueHandle.Null.IsNull);
        Assert.Equal(0, (nint)DefaultOpaqueHandle.Null);

        Assert.True(WindowHandle.Null.IsNull);
        var hwnd = new WindowHandle(0x123ABC);
        Assert.False(hwnd.IsNull);
        Assert.Equal((nint)0x123ABC, hwnd.Value);
        var rawHwnd = (nint)hwnd;
        Assert.Equal((nint)0x123ABC, rawHwnd);

        // Struct literally named "Handle" compiles cleanly without CS0542 member name collision
        var namedHandle = new Handle(0x777);
        Assert.Equal((nint)0x777, namedHandle.Value);
        Assert.Equal((nint)0x777, (nint)namedHandle);

        // DefaultHandleCtor.None generates no public/instance single-arg constructor
        Assert.Empty(typeof(DefaultOpaqueHandle).GetConstructors(
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance));

        // No implicit operator is generated; only explicit GlTexture -> uint is generated
        var publicStaticMethods = typeof(GlTexture).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        Assert.DoesNotContain(publicStaticMethods, static m => m.Name == "op_Implicit");
        var explicitOp = Assert.Single(publicStaticMethods, static m => m.Name == "op_Explicit");
        Assert.Equal(typeof(uint), explicitOp.ReturnType);
        Assert.Equal(typeof(GlTexture), Assert.Single(explicitOp.GetParameters()).ParameterType);
    }

    [Fact]
    public void EqualityComparisonAndSorting_WorkAcrossHandleVariants()
    {
        var t1 = new GlTexture(10);
        var t2 = new GlTexture(10);
        var t3 = new GlTexture(25);

        Assert.True(t1 == t2);
        Assert.True(t1 != t3);
        Assert.True(t1 < t3);
        Assert.True(t3 > t1);
        Assert.True(t1 <= t2);
        Assert.True(t1 >= t2);
        Assert.True(t1 <= t3);
        Assert.True(t3 >= t1);

        Assert.True(!GlTexture.Null);
        Assert.False(!t1);
        Assert.Equal(1, t1 ? 1 : 0);
        Assert.Equal(0, GlTexture.Null ? 1 : 0);

        Assert.True(t1.Equals(t2));
        Assert.True(t1.Equals((object)t2));
        Assert.False(t1.Equals((object)"not a handle"));
        Assert.Equal(10u.GetHashCode(), t1.GetHashCode());

        Assert.Equal(0, t1.CompareTo(t2));
        Assert.True(t1.CompareTo(t3) < 0);
        Assert.True(t3.CompareTo(t1) > 0);
        Assert.True(t1.CompareTo((object?)null) > 0);
        Assert.True(t1.CompareTo((object)t3) < 0);
        Assert.Throws<ArgumentException>(() => t1.CompareTo("invalid"));

        var array = new[] { t3, GlTexture.Null, t1 };
        Array.Sort(array);
        Assert.Equal([GlTexture.Null, t1, t3], array);
    }

    [Fact]
    public void Formatting_PointerUsesHexAndIntegerUsesDecimalWithTypeNameWrapper()
    {
        var hwnd = new WindowHandle(0x123123);
        Assert.Equal("WindowHandle(0x123123)", hwnd.ToString());
        Assert.Equal("WindowHandle(0x0)", WindowHandle.Null.ToString());

        var uptr = new UnsignedPtrHandle(0xCAFE);
        Assert.Equal("UnsignedPtrHandle(0xCAFE)", uptr.ToString());

        var tex = new GlTexture(42);
        Assert.Equal("GlTexture(42)", tex.ToString());
        Assert.Equal("002A", tex.ToString("X4", CultureInfo.InvariantCulture));

        var fd = new FileDescriptor(-1);
        Assert.Equal("FileDescriptor(-1)", fd.ToString(null, CultureInfo.InvariantCulture));

        var img = PrivateVkImage.CreateForTest(9001);
        Assert.Equal("PrivateVkImage(9001)", img.ToString());

        var nested = new NativeGraphicsApi.Pipelines.ComputePipeline(77);
        Assert.Equal("ComputePipeline(77)", nested.ToString());

        var tagged = new TaggedResource<ShaderTag>(55);
        Assert.Equal("TaggedResource<ShaderTag>(55)", tagged.ToString());

        // ISpanFormattable (UTF-16) and IUtf8SpanFormattable (UTF-8)
        Span<char> charBuf = stackalloc char[64];
        Assert.True(hwnd.TryFormat(charBuf, out var charsWritten));
        Assert.Equal("WindowHandle(0x123123)", charBuf[..charsWritten].ToString());

        Assert.False(hwnd.TryFormat(charBuf[..5], out var failedChars));
        Assert.Equal(0, failedChars);

        Assert.True(tex.TryFormat(charBuf, out charsWritten, "X", CultureInfo.InvariantCulture));
        Assert.Equal("2A", charBuf[..charsWritten].ToString());

        Span<byte> utf8Buf = stackalloc byte[64];
        Assert.True(Utf8.TryWrite(utf8Buf, CultureInfo.InvariantCulture, $"{hwnd}:{tex}", out var bytesWritten));
        Assert.Equal("WindowHandle(0x123123):GlTexture(42)", Encoding.UTF8.GetString(utf8Buf[..bytesWritten]));

        Assert.False(tex.TryFormat(utf8Buf[..3], out var failedBytes));
        Assert.Equal(0, failedBytes);
    }

    [Fact]
    public void RefStructHandle_SupportsZeroAllocFormattingAndComparison()
    {
        var s1 = new ScopedRefHandle(0xBEEF);
        var s2 = new ScopedRefHandle(0xBEEF);
        var empty = ScopedRefHandle.Null;

        Assert.True(empty.IsNull);
        Assert.False(s1.IsNull);
        Assert.True(!empty);
        Assert.False(!s1);
        Assert.Equal(1, s1 ? 1 : 0);
        Assert.Equal(0, empty ? 1 : 0);
        Assert.True(s1 == s2);
        Assert.True(s1 != empty);
        Assert.True(empty < s1);
        Assert.True(s1 > empty);
        Assert.True(s1 <= s2);
        Assert.True(s1 >= s2);
        Assert.True(s1.CompareTo(empty) > 0);
        Assert.Equal("ScopedRefHandle(0xBEEF)", s1.ToString());

        Span<byte> utf8 = stackalloc byte[32];
        Assert.True(s1.TryFormat(utf8, out var written));
        Assert.Equal("ScopedRefHandle(0xBEEF)", Encoding.UTF8.GetString(utf8[..written]));
    }

    [Fact]
    public unsafe void PtrComposition_SupportsDoublePointerHandleTablesInSafeContainers()
    {
        // Ptr<WindowHandle> (GLFWwindow**) inside generic InlineList without unsafe in consumer logic
        Span<WindowHandle> nativeWindows = [new WindowHandle(0x100), new WindowHandle(0x200), WindowHandle.Null];
        fixed (WindowHandle* rawWindows = nativeWindows)
        {
            Ptr<WindowHandle> windowsOut = rawWindows;
            Assert.True(windowsOut ? true : false);
            Assert.Equal(new WindowHandle(0x100), windowsOut[0]);
            Assert.Equal(new WindowHandle(0x200), (windowsOut + 1).AsRef());
            Assert.True(windowsOut[2].IsNull);

            InlineList<Ptr<WindowHandle>, InlineBuffer4<Ptr<WindowHandle>>> table = new([windowsOut, windowsOut + 1]);
            Assert.Equal(2, table.Count);
            Assert.Equal((nint)0x200, table[1].AsRef().Value);
        }
    }
}
