using SharpFFI.Primitives.Annotations;

namespace SharpFFI.Primitives.Tests;

public sealed class AnnotationsTests
{
    [Fact]
    public void InlineCapacityAndLengthAttributes_CtorArguments_ExposeExpectedProperties()
    {
        // Arrange & Act
        var bufferAttr = new InlineBufferAttribute(16);
        var listAttr = new InlineListAttribute(32);
        var utf8Attr = new InlineUtf8CStringAttribute(64);
        var utf16Attr = new InlineUtf16CStringAttribute(128);

        // Assert
        Assert.Equal(16, bufferAttr.Length);
        Assert.Equal(32, listAttr.Capacity);
        Assert.Equal(64, utf8Attr.Capacity);
        Assert.Equal(128, utf16Attr.Capacity);
    }

    [Fact]
    public void HandleAttributes_DefaultAndConfiguredCtor_ExposeExpectedProperty()
    {
        // Arrange & Act
        var defaultHandle = new HandleAttribute();
        var publicHandle = new HandleAttribute { Ctor = DefaultHandleCtor.Public };
        var typedHandle = new HandleAttribute<uint> { Ctor = DefaultHandleCtor.Internal };

        // Assert
        Assert.Equal(DefaultHandleCtor.None, defaultHandle.Ctor);
        Assert.Equal(DefaultHandleCtor.Public, publicHandle.Ctor);
        Assert.Equal(DefaultHandleCtor.Internal, typedHandle.Ctor);
    }

    [Fact]
    public void BitfieldAndBitsAttributes_DefaultAndConfiguredProperties_ReturnExpectedValues()
    {
        // Arrange & Act
        var bitfieldAttr = new BitfieldAttribute<uint> { AllowOverlapping = true };
        var defaultBits = new BitsAttribute();
        var customBits = new BitsAttribute(5) { Offset = 12 };

        // Assert
        Assert.True(bitfieldAttr.AllowOverlapping);
        Assert.Equal(1, defaultBits.Width);
        Assert.Equal(-1, defaultBits.Offset);
        Assert.Equal(5, customBits.Width);
        Assert.Equal(12, customBits.Offset);
    }

    [Fact]
    public void CUnionAndTaggedCUnionAttributes_DefaultAndConfiguredProperties_ReturnExpectedValues()
    {
        // Arrange & Act
        var cUnion = new CUnionAttribute { Size = 32, Pack = 4 };
        var defaultTagged = new TaggedCUnionAttribute();
        var customTagged = new TaggedCUnionAttribute
        {
            TypeFieldName = "Kind",
            EnumName = "KindId",
            Layout = TaggedCUnionLayout.Overlay,
            HasNone = false,
            Size = 24,
            Pack = 8
        };
        var genericTagged = new TaggedCUnionAttribute<uint>
        {
            TypeFieldName = "Tag",
            EnumName = "TagEnum",
            Layout = TaggedCUnionLayout.Overlay,
            HasNone = false,
            Size = 48,
            Pack = 16
        };
        var defaultVariant = new UnionVariantAttribute();
        var explicitVariant = new UnionVariantAttribute(7);

        // Assert
        Assert.Equal(32, cUnion.Size);
        Assert.Equal(4, cUnion.Pack);
        Assert.Equal("Type", defaultTagged.TypeFieldName);
        Assert.Equal("VariantType", defaultTagged.EnumName);
        Assert.Equal(TaggedCUnionLayout.Adjacent, defaultTagged.Layout);
        Assert.True(defaultTagged.HasNone);
        Assert.Equal("Kind", customTagged.TypeFieldName);
        Assert.Equal("KindId", customTagged.EnumName);
        Assert.Equal(TaggedCUnionLayout.Overlay, customTagged.Layout);
        Assert.False(customTagged.HasNone);
        Assert.Equal(24, customTagged.Size);
        Assert.Equal(8, customTagged.Pack);
        Assert.Equal("Tag", genericTagged.TypeFieldName);
        Assert.Equal("TagEnum", genericTagged.EnumName);
        Assert.Equal(TaggedCUnionLayout.Overlay, genericTagged.Layout);
        Assert.False(genericTagged.HasNone);
        Assert.Equal(48, genericTagged.Size);
        Assert.Equal(16, genericTagged.Pack);
        Assert.Null(defaultVariant.Value);
        Assert.Equal(7, explicitVariant.Value);
    }

    [Fact]
    public void FunctionPointerAndCallbackAttributes_DefaultAndConfiguredProperties_ReturnExpectedValues()
    {
        // Arrange & Act
        var defaultFn = new FunctionPointerAttribute();
        var customFn = new FunctionPointerAttribute
        {
            CallingConvention = UnmanagedCallingConvention.Cdecl,
            SuppressGCTransition = true
        };
        var thiscallFn = new FunctionPointerAttribute { CallingConvention = UnmanagedCallingConvention.Thiscall };
        var fastcallFn = new FunctionPointerAttribute { CallingConvention = UnmanagedCallingConvention.Fastcall };
        var callbackAttr = new FunctionCallbackAttribute<int>();

        // Assert
        Assert.Equal(UnmanagedCallingConvention.PlatformDefault, defaultFn.CallingConvention);
        Assert.False(defaultFn.SuppressGCTransition);
        Assert.Equal(UnmanagedCallingConvention.Cdecl, customFn.CallingConvention);
        Assert.True(customFn.SuppressGCTransition);
        Assert.Equal(UnmanagedCallingConvention.Thiscall, thiscallFn.CallingConvention);
        Assert.Equal(UnmanagedCallingConvention.Fastcall, fastcallFn.CallingConvention);
        Assert.IsAssignableFrom<TypeGeneratorAttribute>(callbackAttr);
    }
}
