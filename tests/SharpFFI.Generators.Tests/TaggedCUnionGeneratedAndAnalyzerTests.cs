using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;
using SharpFFI.Generators.Analyzers;
using SharpFFI.Generators.Generators;
using SharpFFI.Primitives.Annotations;
using static SharpFFI.Generators.Tests.GeneratorTestHelper;

namespace SharpFFI.Generators.Tests;

public enum TestSdlEventType : uint
{
    Quit = 0x100,
    KeyDown = 0x300,
    KeyUp = 0x301,
    MouseMove = 0x400
}

[TaggedCUnion]
public readonly partial struct TestServiceMessage
{
    public readonly partial struct SyncRequest;

    public readonly partial record struct SyncResponse(uint ReceiveTimeMs, uint SendTimeMs);

    public readonly partial struct Connect;

    public readonly partial struct ConnectAck;
}

[TaggedCUnion<uint>(EnumName = "ScalarKind", HasNone = false)]
public readonly partial struct TestExhaustiveScalarUnion
{
    public readonly partial struct IntValue : IEquatable<IntValue>, ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly int Value;

        public IntValue(int value) => Value = value;

        public bool Equals(IntValue other) => Value == other.Value;

        public override bool Equals(object? obj) => obj is IntValue other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();

        public string ToString(string? format, IFormatProvider? formatProvider) => Value.ToString(format, formatProvider);

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(destination, out charsWritten, format, provider);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(utf8Destination, out bytesWritten, format, provider);
    }

    public readonly partial struct FloatValue : IEquatable<FloatValue>, ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly float Value;

        public FloatValue(float value) => Value = value;

        public bool Equals(FloatValue other) => Value.Equals(other.Value);

        public override bool Equals(object? obj) => obj is FloatValue other && Equals(other);

        public override int GetHashCode() => Value.GetHashCode();

        public override string ToString() => Value.ToString();

        public string ToString(string? format, IFormatProvider? formatProvider) => Value.ToString(format, formatProvider);

        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(destination, out charsWritten, format, provider);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) =>
            Value.TryFormat(utf8Destination, out bytesWritten, format, provider);
    }
}

[TaggedCUnion<TestSdlEventType>(Layout = TaggedCUnionLayout.Overlay, Size = 24)]
public readonly partial struct TestOverlaySdlEvent
{
    public readonly partial struct Quit;

    public readonly partial struct KeyDown
    {
        public readonly TestSdlEventType EventType;
        public readonly uint Scancode;

        public KeyDown(uint scancode)
        {
            EventType = TestSdlEventType.KeyDown;
            Scancode = scancode;
        }
    }

    [UnionVariant(TestSdlEventType.KeyUp)]
    public readonly partial struct KeyReleased
    {
        public readonly TestSdlEventType EventType;
        public readonly uint Scancode;

        public KeyReleased(uint scancode)
        {
            EventType = 0; // intentionally left zero to verify Overlay constructor stamps Type
            Scancode = scancode;
        }
    }
}

[TaggedCUnion]
public partial struct TestMutableTaggedCUnion
{
    public readonly partial struct Empty;

    public partial struct Pair
    {
        public int First;
        public int Second;
    }
}

[TaggedCUnion]
public readonly partial struct TestAllEmptyUnion
{
    public readonly partial struct Alpha;

    public readonly partial struct Beta;
}

public class TaggedCUnionGeneratedAndAnalyzerTests
{
    [Fact]
    public void ServiceMessage_LayoutEmptyOptimizationFactoriesAndAccessors_WorkCorrectly()
    {
        // byte Type (1 B) + 3 B pad + SyncResponse (8 B) = 12 B (empty structs occupy no payload fields)
        Assert.Equal(12, Unsafe.SizeOf<TestServiceMessage>());

        var none = TestServiceMessage.None;
        Assert.Equal(TestServiceMessage.VariantType.None, none.Type);
        Assert.True(none.IsNone);
        Assert.False(none.HasValue);
        Assert.Equal("TestServiceMessage.None", none.ToString());

        var connect = TestServiceMessage.FromConnect();
        Assert.Equal(TestServiceMessage.VariantType.Connect, connect.Type);
        Assert.True(connect.HasValue);
        Assert.True(connect.IsConnect);
        Assert.False(connect.IsSyncResponse);
        Assert.True(connect.TryGetValue(out TestServiceMessage.Connect _));
        Assert.False(connect.TryGetValue(out TestServiceMessage.SyncResponse _));
        Assert.Throws<InvalidOperationException>(() => _ = connect.AsSyncResponseRef());
        Assert.Equal("TestServiceMessage.Connect", connect.ToString());

        var sync = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 250));
        Assert.Equal(TestServiceMessage.VariantType.SyncResponse, sync.Type);
        Assert.True(sync.IsSyncResponse);
        Assert.True(sync.TryGetValue(out TestServiceMessage.SyncResponse parsed));
        Assert.Equal(100u, parsed.ReceiveTimeMs);
        Assert.Equal(250u, parsed.SendTimeMs);
        Assert.Equal(100u, sync.AsSyncResponseRef().ReceiveTimeMs);
        Assert.Equal(250u, sync.AsSyncResponseUnchecked().SendTimeMs);

        // Semantic equality & hash code
        var sync2 = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 250));
        var sync3 = new TestServiceMessage(new TestServiceMessage.SyncResponse(100, 999));
        Assert.True(sync == sync2);
        Assert.False(sync != sync2);
        Assert.Equal(sync.GetHashCode(), sync2.GetHashCode());
        Assert.True(sync != sync3);
        Assert.True(sync != connect);

        // ISpanFormattable
        Span<char> chars = stackalloc char[128];
        Assert.True(sync.TryFormat(chars, out var cw));
        Assert.Equal(sync.ToString(), new string(chars[..cw]));
    }

    [Fact]
    public void OverlayExternalEnumUnion_StampsTagAtOffsetZeroAndRespectsSize()
    {
        Assert.Equal(24, Unsafe.SizeOf<TestOverlaySdlEvent>());

        var quit = TestOverlaySdlEvent.FromQuit();
        Assert.Equal(TestSdlEventType.Quit, quit.Type);
        Assert.True(quit.HasValue);
        Assert.True(quit.IsQuit);
        Assert.Equal("TestOverlaySdlEvent.Quit", quit.ToString());

        var keyDown = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyDown(42));
        Assert.Equal(TestSdlEventType.KeyDown, keyDown.Type);
        Assert.True(keyDown.IsKeyDown);
        Assert.Equal(42u, keyDown.AsKeyDownRef().Scancode);
        Assert.Equal(TestSdlEventType.KeyDown, keyDown.AsKeyDownRef().EventType);

        // Even when caller passed EventType == 0, Overlay constructor stamps Type = KeyUp at offset 0
        var keyUp = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(77));
        Assert.Equal(TestSdlEventType.KeyUp, keyUp.Type);
        Assert.True(keyUp.IsKeyReleased);
        Assert.Equal(TestSdlEventType.KeyUp, keyUp.AsKeyReleasedRef().EventType);
        Assert.Equal(77u, keyUp.AsKeyReleasedRef().Scancode);

        // Non-IEquatable struct equality compares active variant bytes cleanly
        var keyUp2 = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(77));
        var keyUpOther = new TestOverlaySdlEvent(new TestOverlaySdlEvent.KeyReleased(88));
        Assert.True(keyUp == keyUp2);
        Assert.Equal(keyUp.GetHashCode(), keyUp2.GetHashCode());
        Assert.True(keyUp != keyUpOther);
    }

    [Fact]
    public void MutableAndAllEmptyUnions_WorkAsExpected()
    {
        // All-empty union has no __Payload field -> sizeof == 1 byte!
        Assert.Equal(1, Unsafe.SizeOf<TestAllEmptyUnion>());
        var alpha = TestAllEmptyUnion.FromAlpha();
        Assert.Equal(TestAllEmptyUnion.VariantType.Alpha, alpha.Type);
        Assert.True(alpha.IsAlpha);

        // All-empty union supports IUtf8SpanFormattable!
        Span<byte> utf8Buf = stackalloc byte[64];
        Assert.True(alpha.TryFormat(utf8Buf, out var bw));
        Assert.Equal("TestAllEmptyUnion.Alpha", Encoding.UTF8.GetString(utf8Buf[..bw]));

        // Mutable tagged union supports Set, Clear, and mutable ref access
        TestMutableTaggedCUnion u = default;
        Assert.True(u.IsNone);

        u.Set(new TestMutableTaggedCUnion.Pair { First = 10, Second = 20 });
        Assert.True(u.IsPair);
        u.AsPairRef().Second = 99;
        Assert.Equal(99, u.AsPairUnchecked().Second);

        u.Set(new TestMutableTaggedCUnion.Empty());
        Assert.True(u.IsEmpty);

        u.Clear();
        Assert.True(u.IsNone);
    }

    [Fact]
    public void ExhaustiveScalarUnion_SupportsUtf8FormattingAndGenericOperators()
    {
        static bool GenericEquals<T>(T left, T right) where T : IEquatable<T>, IEqualityOperators<T, T, bool> =>
            left.Equals(right) && left == right && !(left != right);

        static bool GenericFormatUtf8<T>(T value, Span<byte> dest, out int written) where T : IUtf8SpanFormattable =>
            value.TryFormat(dest, out written, default, null);

        // HasNone = false -> default is IntValue(0)
        TestExhaustiveScalarUnion def = default;
        Assert.Equal(TestExhaustiveScalarUnion.ScalarKind.IntValue, def.Type);
        Assert.True(def.IsIntValue);
        Assert.Equal(0, def.AsIntValueRef().Value);

        var a = new TestExhaustiveScalarUnion(new TestExhaustiveScalarUnion.IntValue(42));
        var b = new TestExhaustiveScalarUnion(new TestExhaustiveScalarUnion.IntValue(42));
        Assert.True(GenericEquals(a, b));

        Span<byte> utf8 = stackalloc byte[64];
        Assert.True(GenericFormatUtf8(a, utf8, out var bw));
        Assert.Equal("TestExhaustiveScalarUnion.IntValue(42)", Encoding.UTF8.GetString(utf8[..bw]));
    }

#if NET11_0_OR_GREATER
    [Fact]
    public void CSharp15NativeUnion_SwitchAndImplicitConversion_HaveZeroGcAllocations()
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        static int ProbeService(TestServiceMessage msg) => msg switch
        {
            TestServiceMessage.SyncRequest => 1,
            TestServiceMessage.SyncResponse r => (int)(r.ReceiveTimeMs + r.SendTimeMs),
            TestServiceMessage.Connect => 2,
            TestServiceMessage.ConnectAck => 3,
            null => -1
        };

        // Exhaustive switch without null arm when HasNone = false!
        [MethodImpl(MethodImplOptions.NoInlining)]
        static int ProbeExhaustive(TestExhaustiveScalarUnion u) => u switch
        {
            TestExhaustiveScalarUnion.IntValue i => i.Value,
            TestExhaustiveScalarUnion.FloatValue f => (int)f.Value
        };

        // Implicit conversions via C# 15 [Union] constructors
        TestServiceMessage m1 = new TestServiceMessage.SyncResponse(10, 20);
        TestServiceMessage m2 = new TestServiceMessage.Connect();
        TestServiceMessage mNone = default;
        TestExhaustiveScalarUnion s1 = new TestExhaustiveScalarUnion.IntValue(77);
        TestExhaustiveScalarUnion s2 = new TestExhaustiveScalarUnion.FloatValue(3.5f);

        // Warmup
        _ = ProbeService(m1);
        _ = ProbeService(m2);
        _ = ProbeService(mNone);
        _ = ProbeExhaustive(s1);
        _ = ProbeExhaustive(s2);

        var before = GC.GetAllocatedBytesForCurrentThread();
        var r1 = ProbeService(m1);
        var r2 = ProbeService(m2);
        var r3 = ProbeService(mNone);
        var r4 = ProbeExhaustive(s1);
        var r5 = ProbeExhaustive(s2);
        var isMatch = m1 is TestServiceMessage.SyncResponse { SendTimeMs: 20 };
        var after = GC.GetAllocatedBytesForCurrentThread();

        Assert.Equal(30, r1);
        Assert.Equal(2, r2);
        Assert.Equal(-1, r3);
        Assert.Equal(77, r4);
        Assert.Equal(3, r5);
        Assert.True(isMatch);
        Assert.Equal(0L, after - before);
    }
#endif

    [Fact]
    public async Task SafeCompilationAndLanguageVersionGating_WorkCleanly()
    {
        const string source = """
            using SharpFFI.Primitives.Annotations;

            namespace SafeTaggedNs;

            [TaggedCUnion]
            public readonly partial struct Packet
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Id, ulong Payload);
            }
            """;

        var ct = TestContext.Current.CancellationToken;

        // 1. Safe compilation (AllowUnsafeBlocks=false) with Preview/C# 15 language version + zero analyzer diagnostics on generated code
        var previewParse = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);
        var safeCompilation = CSharpCompilation.Create(
            assemblyName: "SafePreviewTest",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, previewParse, cancellationToken: ct)],
            references: References,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: false, nullableContextOptions: NullableContextOptions.Enable));
        GeneratorDriver safeDriver = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: previewParse);
        safeDriver = safeDriver.RunGeneratorsAndUpdateCompilation(safeCompilation, out var updatedSafe, out var genDiags, ct);

        Assert.Empty(genDiags);
        Assert.Empty(updatedSafe.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));

        var safeGeneratedText = Assert.Single(safeDriver.GetRunResult().GeneratedTrees).GetText(ct).ToString();
#if NET11_0_OR_GREATER
        Assert.Contains("System.Runtime.CompilerServices.Union", safeGeneratedText);
        Assert.Contains("System.Runtime.CompilerServices.IUnion", safeGeneratedText);
#else
        Assert.DoesNotContain("System.Runtime.CompilerServices.Union", safeGeneratedText);
        Assert.DoesNotContain("System.Runtime.CompilerServices.IUnion", safeGeneratedText);
#endif

        var analyzerDiags = await updatedSafe
            .WithAnalyzers([new TypeAttributeAnalyzer()])
            .GetAnalyzerDiagnosticsAsync(ct);
        Assert.Empty(analyzerDiags);

        // 2. Explicit LangVersion = C# 14 must NOT emit [Union] / IUnion even when targeting net11.0
        var csharp14Parse = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.CSharp14);
        var csharp14Compilation = CSharpCompilation.Create(
            assemblyName: "CSharp14Test",
            syntaxTrees: [CSharpSyntaxTree.ParseText(source, csharp14Parse, cancellationToken: ct)],
            references: References,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, allowUnsafe: false, nullableContextOptions: NullableContextOptions.Enable));

        GeneratorDriver driver14 = CSharpGeneratorDriver.Create([new TaggedCUnionGenerator().AsSourceGenerator()], parseOptions: csharp14Parse);
        driver14 = driver14.RunGeneratorsAndUpdateCompilation(csharp14Compilation, out var updated14, out var genDiags14, ct);

        Assert.Empty(genDiags14);
        Assert.Empty(updated14.GetDiagnostics(ct).Where(static d => d.Severity == DiagnosticSeverity.Error));
        var generated14Text = Assert.Single(driver14.GetRunResult().GeneratedTrees).GetText(ct).ToString();
        Assert.DoesNotContain("System.Runtime.CompilerServices.Union", generated14Text);
        Assert.DoesNotContain("System.Runtime.CompilerServices.IUnion", generated14Text);
    }

    [Fact]
    public async Task Analyzer_ReportsAllInvalidTaggedCUnionDiagnostics_AndGeneratorSkipsSafely()
    {
        const string source = """
            using System.Runtime.InteropServices;
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            public enum ExternalTag : byte
            {
                First = 1,
                Second = 2
            }

            [TaggedCUnion]
            public readonly partial struct EmptyTagged;

            [TaggedCUnion<double>]
            public readonly partial struct InvalidTagTypeUnion
            {
                public readonly partial struct A;
            }

            [TaggedCUnion(Size = -1, Pack = 5)]
            public readonly partial struct BadLayoutTagged
            {
                public readonly partial struct A;
            }

            [TaggedCUnion]
            [StructLayout(LayoutKind.Sequential)]
            public readonly partial struct ManualLayoutTagged
            {
                public readonly partial struct A;
            }

            [TaggedCUnion]
            public partial struct WithFieldTagged
            {
                public int BadField;
                public readonly partial struct A;
            }

            [TaggedCUnion]
            public readonly partial struct BadVariantsTagged
            {
                [UnionVariant]
                public readonly struct MissingPartial;

                public readonly partial struct ManagedVariant
                {
                    public readonly string Text;
                }

                public readonly partial struct GenericVariant<T>;

                public readonly ref partial struct RefVariant;
            }

            [TaggedCUnion<ExternalTag>]
            public readonly partial struct BadExternalTags
            {
                public readonly partial struct UnknownName;

                [UnionVariant(ExternalTag.First)]
                public readonly partial struct One;

                [UnionVariant(ExternalTag.First)]
                public readonly partial struct DuplicateOne;
            }

            [TaggedCUnion<ExternalTag>(Layout = TaggedCUnionLayout.Overlay)]
            public readonly partial struct BadOverlayPrefix
            {
                public readonly partial struct First
                {
                    public readonly int WrongFirstField;
                }
            }
            """;

        var diagnostics = await GetAnalyzerDiagnosticsAsync(source);

        Assert.Contains(diagnostics, static d => d.Id == "FFI0015"); // EmptyTagged
        Assert.Contains(diagnostics, static d => d.Id == "FFI0013"); // double tag
        Assert.Equal(3, diagnostics.Count(static d => d.Id == "FFI0008")); // Size=-1, Pack=5, manual [StructLayout]
        Assert.Contains(diagnostics, static d => d.Id == "FFI0009"); // BadField
        Assert.Contains(diagnostics, static d => d.Id == "FFI0003"); // MissingPartial
        Assert.Contains(diagnostics, static d => d.Id == "FFI0011"); // ManagedVariant
        Assert.Contains(diagnostics, static d => d.Id == "FFI0006"); // GenericVariant<T>
        Assert.Contains(diagnostics, static d => d.Id == "FFI0002"); // RefVariant
        Assert.Equal(2, diagnostics.Count(static d => d.Id == "FFI0014")); // UnknownName + DuplicateOne
        Assert.Contains(diagnostics, static d => d.Id == "FFI0016"); // BadOverlayPrefix

        Assert.Empty(RunGenerators(source, new TaggedCUnionGenerator()).GeneratedTrees);
    }

    [Fact]
    public void IncrementalCaching_UnrelatedSyntaxChange_CachesTaggedCUnionGeneration()
    {
        const string initialSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct Message
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Value);
            }

            public static class Unrelated
            {
                public static int Value => 1;
            }
            """;

        const string updatedSource = """
            using SharpFFI.Primitives.Annotations;

            namespace TestNs;

            [TaggedCUnion]
            public readonly partial struct Message
            {
                public readonly partial struct Ping;
                public readonly partial record struct Data(int Value);
            }

            public static class Unrelated
            {
                public static int Value => 2;
            }
            """;

        AssertIncrementalCaching<TaggedCUnionGenerator>(initialSource, updatedSource);
    }
}
