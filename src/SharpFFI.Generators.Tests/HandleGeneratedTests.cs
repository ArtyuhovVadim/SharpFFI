using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Unicode;
using SharpFFI.Annotations;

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

internal static partial class NativeGraphicsApi
{
    internal partial struct Pipelines
    {
        [Handle<ulong>(Ctor = DefaultHandleCtor.Public)]
        public readonly partial struct ComputePipeline;
    }

    // Compile-time verification that generated handles are blittable in [LibraryImport]
    [LibraryImport("SharpFFI_MockNative")]
    internal static partial WindowHandle MockCreateWindow(GlTexture texture, Pipelines.ComputePipeline pipeline);
}

public class HandleGeneratedTests
{
    [Fact]
    public void UnderlyingSizesAndNullSemantics_MatchExpectedAbi()
    {
        Unsafe.SizeOf<DefaultOpaqueHandle>().ShouldBe(Unsafe.SizeOf<nint>());
        Unsafe.SizeOf<WindowHandle>().ShouldBe(Unsafe.SizeOf<nint>());
        Unsafe.SizeOf<UnsignedPtrHandle>().ShouldBe(Unsafe.SizeOf<nuint>());
        Unsafe.SizeOf<GlTexture>().ShouldBe(sizeof(uint));
        Unsafe.SizeOf<FileDescriptor>().ShouldBe(sizeof(int));
        Unsafe.SizeOf<PrivateVkImage>().ShouldBe(sizeof(ulong));
        Unsafe.SizeOf<NativeGraphicsApi.Pipelines.ComputePipeline>().ShouldBe(sizeof(ulong));

        DefaultOpaqueHandle.Null.IsNull.ShouldBeTrue();
        ((nint)DefaultOpaqueHandle.Null).ShouldBe(0);

        WindowHandle.Null.IsNull.ShouldBeTrue();
        var hwnd = new WindowHandle(0x123ABC);
        hwnd.IsNull.ShouldBeFalse();
        hwnd.Handle.ShouldBe((nint)0x123ABC);
        nint rawHwnd = hwnd;
        rawHwnd.ShouldBe((nint)0x123ABC);

        // DefaultHandleCtor.None generates no public/instance single-arg constructor
        typeof(DefaultOpaqueHandle).GetConstructors(
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Instance).Length.ShouldBe(0);

        // No explicit operator is generated
        typeof(GlTexture).GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Any(static m => m.Name == "op_Explicit").ShouldBeFalse();
    }

    [Fact]
    public void EqualityComparisonAndSorting_WorkAcrossHandleVariants()
    {
        var t1 = new GlTexture(10);
        var t2 = new GlTexture(10);
        var t3 = new GlTexture(25);

        (t1 == t2).ShouldBeTrue();
        (t1 != t3).ShouldBeTrue();
        (t1 < t3).ShouldBeTrue();
        (t3 > t1).ShouldBeTrue();
        (t1 <= t2).ShouldBeTrue();
        (t1 >= t2).ShouldBeTrue();
        (t1 <= t3).ShouldBeTrue();
        (t3 >= t1).ShouldBeTrue();

        (!GlTexture.Null).ShouldBeTrue();
        (!t1).ShouldBeFalse();
        (t1 ? 1 : 0).ShouldBe(1);
        (GlTexture.Null ? 1 : 0).ShouldBe(0);

        t1.Equals(t2).ShouldBeTrue();
        t1.Equals((object)t2).ShouldBeTrue();
        t1.Equals((object)"not a handle").ShouldBeFalse();
        t1.GetHashCode().ShouldBe(10u.GetHashCode());

        t1.CompareTo(t2).ShouldBe(0);
        t1.CompareTo(t3).ShouldBeLessThan(0);
        t3.CompareTo(t1).ShouldBeGreaterThan(0);
        t1.CompareTo((object?)null).ShouldBeGreaterThan(0);
        t1.CompareTo((object)t3).ShouldBeLessThan(0);
        Should.Throw<ArgumentException>(() => t1.CompareTo("invalid"));

        var array = new[] { t3, GlTexture.Null, t1 };
        Array.Sort(array);
        array.ShouldBe([GlTexture.Null, t1, t3]);
    }

    [Fact]
    public void Formatting_PointerUsesHexAndIntegerUsesDecimalWithTypeNameWrapper()
    {
        var hwnd = new WindowHandle(0x123123);
        hwnd.ToString().ShouldBe("WindowHandle(0x123123)");
        WindowHandle.Null.ToString().ShouldBe("WindowHandle(0x0)");

        var uptr = new UnsignedPtrHandle(0xCAFE);
        uptr.ToString().ShouldBe("UnsignedPtrHandle(0xCAFE)");

        var tex = new GlTexture(42);
        tex.ToString().ShouldBe("GlTexture(42)");
        tex.ToString("X4", CultureInfo.InvariantCulture).ShouldBe("002A");

        var fd = new FileDescriptor(-1);
        fd.ToString(null, CultureInfo.InvariantCulture).ShouldBe("FileDescriptor(-1)");

        var img = PrivateVkImage.CreateForTest(9001);
        img.ToString().ShouldBe("PrivateVkImage(9001)");

        var nested = new NativeGraphicsApi.Pipelines.ComputePipeline(77);
        nested.ToString().ShouldBe("ComputePipeline(77)");

        var tagged = new TaggedResource<ShaderTag>(55);
        tagged.ToString().ShouldBe("TaggedResource<ShaderTag>(55)");

        // ISpanFormattable (UTF-16) and IUtf8SpanFormattable (UTF-8)
        Span<char> charBuf = stackalloc char[64];
        hwnd.TryFormat(charBuf, out var charsWritten).ShouldBeTrue();
        charBuf[..charsWritten].ToString().ShouldBe("WindowHandle(0x123123)");

        hwnd.TryFormat(charBuf[..5], out var failedChars).ShouldBeFalse();
        failedChars.ShouldBe(0);

        tex.TryFormat(charBuf, out charsWritten, "X", CultureInfo.InvariantCulture).ShouldBeTrue();
        charBuf[..charsWritten].ToString().ShouldBe("2A");

        Span<byte> utf8Buf = stackalloc byte[64];
        Utf8.TryWrite(utf8Buf, CultureInfo.InvariantCulture, $"{hwnd}:{tex}", out var bytesWritten).ShouldBeTrue();
        Encoding.UTF8.GetString(utf8Buf[..bytesWritten]).ShouldBe("WindowHandle(0x123123):GlTexture(42)");

        tex.TryFormat(utf8Buf[..3], out var failedBytes).ShouldBeFalse();
        failedBytes.ShouldBe(0);
    }

    [Fact]
    public void RefStructHandle_SupportsZeroAllocFormattingAndComparison()
    {
        var s1 = new ScopedRefHandle(0xBEEF);
        var s2 = new ScopedRefHandle(0xBEEF);
        var empty = ScopedRefHandle.Null;

        empty.IsNull.ShouldBeTrue();
        s1.IsNull.ShouldBeFalse();
        (!empty).ShouldBeTrue();
        (!s1).ShouldBeFalse();
        (s1 ? 1 : 0).ShouldBe(1);
        (empty ? 1 : 0).ShouldBe(0);
        (s1 == s2).ShouldBeTrue();
        (s1 != empty).ShouldBeTrue();
        (empty < s1).ShouldBeTrue();
        (s1 > empty).ShouldBeTrue();
        (s1 <= s2).ShouldBeTrue();
        (s1 >= s2).ShouldBeTrue();
        s1.CompareTo(empty).ShouldBeGreaterThan(0);
        s1.ToString().ShouldBe("ScopedRefHandle(0xBEEF)");

        Span<byte> utf8 = stackalloc byte[32];
        s1.TryFormat(utf8, out var written).ShouldBeTrue();
        Encoding.UTF8.GetString(utf8[..written]).ShouldBe("ScopedRefHandle(0xBEEF)");
    }
}
