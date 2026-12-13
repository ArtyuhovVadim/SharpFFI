using System.Runtime.CompilerServices;
using System.Text.Unicode;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Benchmarks;

public enum BenchTextureFilterMode : byte
{
    Nearest = 0,
    Linear = 1,
    Anisotropic = 2,
    Cubic = 3
}

public enum BenchLodBiasClamp : sbyte
{
    MinusTwo = -2,
    MinusOne = -1,
    Zero = 0,
    PlusOne = 1
}

public enum BenchOverlayEventKind : uint
{
    None = 0,
    Quit = 0x100,
    KeyMotion = 0x200,
    PointerMotion = 0x300
}

[Bitfield<uint>]
public partial struct BenchGpuSamplerDesc32
{
    [Bits(1)]
    public partial bool IsEnabled { get; set; }

    [Bits(1)]
    public partial bool CompareEnable { get; set; }

    [Bits(2)]
    public partial BenchTextureFilterMode Filter { get; set; }

    [Bits(2)]
    public partial BenchLodBiasClamp BiasClamp { get; set; }

    [Bits(13)]
    public partial short MipLodDelta { get; set; }

    [Bits(5)]
    public partial ushort MaxAnisotropy { get; set; }

    [Bits(8, Offset = 24)]
    public partial uint BorderSlot { get; set; }
}

[Bitfield<ulong>]
public partial struct BenchPcieTlpHeader64
{
    [Bits(1)]
    public partial bool DigestPresent { get; set; }

    [Bits(1)]
    public partial bool Poisoned { get; set; }

    [Bits(2)]
    public partial BenchTextureFilterMode TrafficClass { get; set; }

    [Bits(2)]
    public partial BenchLodBiasClamp ClockSkewMode { get; set; }

    [Bits(11)]
    public partial int PayloadLengthDelta { get; set; }

    [Bits(15)]
    public partial ushort RequesterId { get; set; }

    [Bits(20)]
    public partial uint AddressPageOffset { get; set; }

    [Bits(12)]
    public partial short TagDelta { get; set; }
}

[Bitfield<uint>(AllowOverlapping = true)]
public partial struct BenchOverlappingControlReg32
{
    [Bits(32, Offset = 0)]
    public partial uint FullWord { get; set; }

    [Bits(16, Offset = 0)]
    public partial ushort ControlHalf { get; set; }

    [Bits(16, Offset = 16)]
    public partial ushort StatusHalf { get; set; }

    [Bits(1, Offset = 0)]
    public partial bool Ready { get; set; }

    [Bits(1, Offset = 1)]
    public partial bool Fault { get; set; }

    [Bits(11, Offset = 5)]
    public partial int SignedTrimDelta { get; set; }

    [Bits(2, Offset = 16)]
    public partial BenchTextureFilterMode ActiveMode { get; set; }
}

[CUnion]
public partial struct BenchRegisterUnion16
{
    public partial Int128 Wide128 { readonly get; set; }

    public partial double ScalarF64 { readonly get; set; }

    public partial ulong Low64 { readonly get; set; }

    public partial InlineBuffer16<byte> Bytes16 { readonly get; set; }
}

[CUnion]
public partial struct BenchCacheLineUnion64
{
    public partial InlineBuffer64<byte> Bytes64 { readonly get; set; }

    public partial InlineBuffer8<ulong> Lanes64 { readonly get; set; }

    public partial Int128 Header128 { readonly get; set; }

    public partial double TimestampSeconds { readonly get; set; }

    public readonly partial ref readonly InlineBuffer8<ulong> Lanes64ReadOnly { get; }
}

[TaggedCUnion]
public readonly partial struct BenchWireFrameUnion
{
    public readonly partial struct Heartbeat;

    public readonly partial struct MetricSample : IEquatable<MetricSample>, ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly uint MetricId;
        public readonly int Value;

        public MetricSample(uint metricId, int value)
        {
            MetricId = metricId;
            Value = value;
        }

        public override bool Equals(object? obj) => obj is MetricSample other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(MetricId, Value);

        public override string ToString() => $"{MetricId}:{Value}";

        public bool Equals(MetricSample other) => MetricId == other.MetricId && Value == other.Value;

        public bool TryFormat(Span<char> destination, out int charsWritten, IFormatProvider? provider = null) => MemoryExtensions.TryWrite(
            destination,
            provider,
            $"{MetricId}:{Value}",
            out charsWritten);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, IFormatProvider? provider = null) => Utf8.TryWrite(
            utf8Destination,
            provider,
            $"{MetricId}:{Value}",
            out bytesWritten);

        string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

        bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(
            destination,
            out charsWritten,
            provider);

        bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(
            utf8Destination,
            out bytesWritten,
            provider);

        public static bool operator ==(MetricSample left, MetricSample right) => left.Equals(right);

        public static bool operator !=(MetricSample left, MetricSample right) => !left.Equals(right);
    }

    public readonly partial struct TelemetryChunk : ISpanFormattable, IUtf8SpanFormattable
    {
        public readonly ulong SequenceId;
        public readonly ulong SourceNode;
        public readonly ulong MetricBits;
        public readonly uint Checksum;
        public readonly ushort WindowMs;
        public readonly byte Flags;
        public readonly byte TailMarker;

        public TelemetryChunk(ulong sequenceId, ulong sourceNode, ulong metricBits, uint checksum, ushort windowMs, byte flags, byte tailMarker)
        {
            SequenceId = sequenceId;
            SourceNode = sourceNode;
            MetricBits = metricBits;
            Checksum = checksum;
            WindowMs = windowMs;
            Flags = flags;
            TailMarker = tailMarker;
        }

        public override string ToString() => $"Seq={SequenceId},Src={SourceNode},Chk={Checksum},Tail={TailMarker}";

        public bool TryFormat(Span<char> destination, out int charsWritten, IFormatProvider? provider = null) => MemoryExtensions.TryWrite(
            destination,
            provider,
            $"Seq={SequenceId},Src={SourceNode},Chk={Checksum},Tail={TailMarker}",
            out charsWritten);

        public bool TryFormat(Span<byte> utf8Destination, out int bytesWritten, IFormatProvider? provider = null) => Utf8.TryWrite(
            utf8Destination,
            provider,
            $"Seq={SequenceId},Src={SourceNode},Chk={Checksum},Tail={TailMarker}",
            out bytesWritten);

        string IFormattable.ToString(string? format, IFormatProvider? formatProvider) => ToString();

        bool ISpanFormattable.TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(
            destination,
            out charsWritten,
            provider);

        bool IUtf8SpanFormattable.TryFormat(Span<byte> utf8Destination, out int bytesWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => TryFormat(
            utf8Destination,
            out bytesWritten,
            provider);
    }
}

[TaggedCUnion<BenchOverlayEventKind>(Layout = TaggedCUnionLayout.Overlay, Size = 32)]
public partial struct BenchOverlayInputUnion
{
    public readonly partial struct Quit;

    public partial struct KeyMotion
    {
        public BenchOverlayEventKind EventKind;
        public uint WindowId;
        public uint Scancode;
        public int Modifiers;

        public KeyMotion(uint windowId, uint scancode, int modifiers)
        {
            EventKind = BenchOverlayEventKind.KeyMotion;
            WindowId = windowId;
            Scancode = scancode;
            Modifiers = modifiers;
        }
    }

    [UnionVariant(BenchOverlayEventKind.PointerMotion)]
    public partial struct PointerFrame
    {
        public BenchOverlayEventKind EventKind;
        public uint WindowId;
        public ulong TimestampNs;
        public int X;
        public int Y;
        public int DeltaX;
        public int DeltaY;

        public PointerFrame(uint windowId, ulong timestampNs, int x, int y, int deltaX, int deltaY)
        {
            EventKind = BenchOverlayEventKind.PointerMotion;
            WindowId = windowId;
            TimestampNs = timestampNs;
            X = x;
            Y = y;
            DeltaX = deltaX;
            DeltaY = deltaY;
        }
    }
}

[MemoryDiagnoser]
public class BitfieldsAndUnionsBenchmarks
{
    private const int BatchSize = 64;
    private const int OddShortByteCount = 29;

    private uint _seedU32;
    private int _seedI32;
    private ulong _seedU64;
    private Int128 _sampleInt128;

    private BenchGpuSamplerDesc32 _sampleBitfield32;
    private BenchGpuSamplerDesc32[] _bitfields32 = null!;
    private uint[] _bitfields32Raw = null!;
    private BenchPcieTlpHeader64[] _bitfields64 = null!;
    private ulong[] _bitfields64Raw = null!;
    private BenchOverlappingControlReg32[] _overlapRegsA = null!;
    private BenchOverlappingControlReg32[] _overlapRegsB = null!;
    private BenchOverlappingControlReg32[] _overlapRegsC = null!;

    private BenchRegisterUnion16 _union16Expected;
    private BenchCacheLineUnion64 _union64A;
    private BenchCacheLineUnion64 _union64EarlyNonZero;
    private BenchCacheLineUnion64 _union64LateNonZero;
    private BenchCacheLineUnion64 _union64EarlyDiff;
    private BenchCacheLineUnion64 _union64LateDiff;
    private byte[] _rawBytes64 = null!;
    private byte[] _rawBytes64Unaligned = null!;
    private byte[] _rawBytesOdd29 = null!;
    private byte[] _destBytesOdd29 = null!;

    private BenchWireFrameUnion.TelemetryChunk _sampleChunk32;
    private BenchWireFrameUnion _sampleAdjacentTelemetry;
    private BenchWireFrameUnion[] _adjacentBatch64 = null!;
    private BenchOverlayInputUnion[] _overlayBatch64 = null!;
    private BenchWireFrameUnion[] _adjacentEqLeft64 = null!;
    private BenchWireFrameUnion[] _adjacentEqRight64 = null!;
    private byte[] _utf8Dest = null!;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static ulong ConsumeUnion64(in BenchCacheLineUnion64 union) => union.Lanes64ReadOnly[0] ^ union.Lanes64ReadOnly[3] ^ union.Lanes64ReadOnly[7];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long ConsumeAdjacentUnion(in BenchWireFrameUnion union) => union.Type switch
    {
        BenchWireFrameUnion.VariantType.MetricSample => union.AsMetricSampleUnchecked().MetricId + union.AsMetricSampleUnchecked().Value,
        BenchWireFrameUnion.VariantType.TelemetryChunk => (long)union.AsTelemetryChunkUnchecked().SequenceId + union.AsTelemetryChunkUnchecked().TailMarker,
        BenchWireFrameUnion.VariantType.Heartbeat => 1L,
        _ => 0L
    };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static long ReadMetric(in BenchWireFrameUnion.MetricSample sample) => sample.MetricId + sample.Value;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static long ReadTelemetry(in BenchWireFrameUnion.TelemetryChunk chunk) => (long)chunk.SequenceId + chunk.Checksum + chunk.TailMarker;

    [GlobalSetup]
    public void Setup()
    {
        _seedU32 = 0x9E37_79B9u;
        _seedI32 = -1337;
        _seedU64 = 0xD6E8_FEB8_6659_FD93UL;
        _sampleInt128 = new Int128(0x0123_4567_89AB_CDEFUL, 0xFEDC_BA98_7654_3210UL);
        _utf8Dest = new byte[256];

        _sampleBitfield32 = new BenchGpuSamplerDesc32
        {
            IsEnabled = true,
            CompareEnable = false,
            Filter = BenchTextureFilterMode.Anisotropic,
            BiasClamp = BenchLodBiasClamp.MinusTwo,
            MipLodDelta = -1725,
            MaxAnisotropy = 16,
            BorderSlot = 219
        };

        var rng = new Random(0x4246_554E);
        _bitfields32 = new BenchGpuSamplerDesc32[BatchSize];
        _bitfields32Raw = new uint[BatchSize];
        _bitfields64 = new BenchPcieTlpHeader64[BatchSize];
        _bitfields64Raw = new ulong[BatchSize];
        _overlapRegsA = new BenchOverlappingControlReg32[BatchSize];
        _overlapRegsB = new BenchOverlappingControlReg32[BatchSize];
        _overlapRegsC = new BenchOverlappingControlReg32[BatchSize];

        for (int i = 0; i < BatchSize; i++)
        {
            uint raw32 = (uint)rng.NextInt64(0, 0x1_0000_0000L);
            _bitfields32Raw[i] = raw32;
            _bitfields32[i] = BenchGpuSamplerDesc32.FromRaw(raw32);

            ulong raw64 = unchecked(((ulong)(uint)rng.NextInt64(0, 0x1_0000_0000L) << 32) | (uint)rng.NextInt64(0, 0x1_0000_0000L));
            _bitfields64Raw[i] = raw64;
            _bitfields64[i] = BenchPcieTlpHeader64.FromRaw(raw64);

            _overlapRegsA[i] = BenchOverlappingControlReg32.FromRaw((uint)rng.NextInt64(0, 0x1_0000_0000L));
            _overlapRegsB[i] = BenchOverlappingControlReg32.FromRaw((uint)rng.NextInt64(0, 0x1_0000_0000L));
            _overlapRegsC[i] = BenchOverlappingControlReg32.FromRaw((uint)rng.NextInt64(0, 0x1_0000_0000L));
        }

        _union16Expected = BenchRegisterUnion16.FromLow64(_seedU64);
        _union16Expected.AsBytes16Ref()[15] = 0x7F;

        InlineBuffer64<byte> buf64 = default;
        for (int i = 0; i < 64; i++)
        {
            buf64[i] = (byte)((i * 37 + 19) & 0xFF);
        }

        _union64A = BenchCacheLineUnion64.FromBytes64(in buf64);

        _union64EarlyNonZero = BenchCacheLineUnion64.Zero;
        _union64EarlyNonZero.AsBytes64Ref()[0] = 0x01;

        _union64LateNonZero = BenchCacheLineUnion64.Zero;
        _union64LateNonZero.AsBytes64Ref()[63] = 0x80;

        _union64EarlyDiff = _union64A;
        _union64EarlyDiff.AsBytes64Ref()[0] ^= 0xFF;

        _union64LateDiff = _union64A;
        _union64LateDiff.AsBytes64Ref()[63] ^= 0xFF;

        _rawBytes64 = new byte[64];
        _union64A.CopyTo(_rawBytes64);

        _rawBytes64Unaligned = new byte[72];
        _rawBytes64.AsSpan().CopyTo(_rawBytes64Unaligned.AsSpan(3, 64));

        _rawBytesOdd29 = new byte[OddShortByteCount];
        _rawBytes64.AsSpan(0, OddShortByteCount).CopyTo(_rawBytesOdd29);
        _destBytesOdd29 = new byte[OddShortByteCount];

        _sampleChunk32 = new BenchWireFrameUnion.TelemetryChunk(
            sequenceId: 0x1122_3344_5566_7788UL,
            sourceNode: 0x99AA_BBCC_DDEE_FF01UL,
            metricBits: 0x0F1E_2D3C_4B5A_6978UL,
            checksum: 0xCAFE_BABEu,
            windowMs: 250,
            flags: 0x07,
            tailMarker: 0xE5);
        _sampleAdjacentTelemetry = new BenchWireFrameUnion(in _sampleChunk32);

        _adjacentBatch64 = new BenchWireFrameUnion[BatchSize];
        _overlayBatch64 = new BenchOverlayInputUnion[BatchSize];
        _adjacentEqLeft64 = new BenchWireFrameUnion[BatchSize];
        _adjacentEqRight64 = new BenchWireFrameUnion[BatchSize];

        for (int i = 0; i < BatchSize; i++)
        {
            int adjKind = rng.Next(4);
            _adjacentBatch64[i] = adjKind switch
            {
                0 => BenchWireFrameUnion.None,
                1 => BenchWireFrameUnion.FromHeartbeat(),
                2 => new BenchWireFrameUnion(new BenchWireFrameUnion.MetricSample((uint)(i + 100), rng.Next(-50_000, 50_000))),
                _ => new BenchWireFrameUnion(new BenchWireFrameUnion.TelemetryChunk(
                    sequenceId: (ulong)(i + 1) * 0x1000_0003UL,
                    sourceNode: 0xABCD_0000UL + (ulong)i,
                    metricBits: (ulong)rng.NextInt64(),
                    checksum: (uint)rng.Next(),
                    windowMs: (ushort)(50 + i),
                    flags: (byte)(i & 0x0F),
                    tailMarker: (byte)((i * 13 + 7) & 0xFF)))
            };

            int ovKind = rng.Next(4);
            _overlayBatch64[i] = ovKind switch
            {
                0 => BenchOverlayInputUnion.None,
                1 => BenchOverlayInputUnion.FromQuit(),
                2 => new BenchOverlayInputUnion(new BenchOverlayInputUnion.KeyMotion((uint)(i + 1), (uint)rng.Next(4, 120), rng.Next(0, 16))),
                _ => new BenchOverlayInputUnion(new BenchOverlayInputUnion.PointerFrame(
                    windowId: (uint)(i + 1),
                    timestampNs: (ulong)(i + 1) * 16_666_667UL,
                    x: rng.Next(0, 3840),
                    y: rng.Next(0, 2160),
                    deltaX: rng.Next(-32, 33),
                    deltaY: rng.Next(-32, 33)))
            };

            int eqMode = rng.Next(4);
            switch (eqMode)
            {
                case 0:
                {
                    var altSample = new BenchWireFrameUnion.MetricSample((uint)i, i);
                    _adjacentEqLeft64[i] = _sampleAdjacentTelemetry;
                    _adjacentEqRight64[i] = (i & 1) == 0 ? BenchWireFrameUnion.FromHeartbeat() : new BenchWireFrameUnion(in altSample);
                    break;
                }
                case 1:
                {
                    BenchWireFrameUnion marker = (i & 1) == 0 ? BenchWireFrameUnion.FromHeartbeat() : BenchWireFrameUnion.None;
                    _adjacentEqLeft64[i] = marker;
                    _adjacentEqRight64[i] = marker;
                    break;
                }
                case 2:
                {
                    var leftSample = new BenchWireFrameUnion.MetricSample((uint)(i + 10), i * 7 - 99);
                    var rightSample = new BenchWireFrameUnion.MetricSample((uint)(i + 10), (i & 1) == 0 ? i * 7 - 99 : i * 7 + 1);
                    _adjacentEqLeft64[i] = new BenchWireFrameUnion(in leftSample);
                    _adjacentEqRight64[i] = new BenchWireFrameUnion(in rightSample);
                    break;
                }
                default:
                {
                    byte baseTail = (byte)((i * 29 + 3) & 0xFF);
                    byte otherTail = (i & 1) == 0 ? (byte)(baseTail ^ 0x01) : baseTail;
                    var leftChunk = new BenchWireFrameUnion.TelemetryChunk(
                        sequenceId: 0x5500_0000_0000_0000UL + (ulong)i,
                        sourceNode: 0x7788_99AA_BBCC_DDEEUL,
                        metricBits: 0x1357_9BDF_2468_ACE0UL,
                        checksum: 0x1234_5678u + (uint)i,
                        windowMs: 100,
                        flags: 0x03,
                        tailMarker: baseTail);
                    var rightChunk = new BenchWireFrameUnion.TelemetryChunk(
                        sequenceId: 0x5500_0000_0000_0000UL + (ulong)i,
                        sourceNode: 0x7788_99AA_BBCC_DDEEUL,
                        metricBits: 0x1357_9BDF_2468_ACE0UL,
                        checksum: 0x1234_5678u + (uint)i,
                        windowMs: 100,
                        flags: 0x03,
                        tailMarker: otherTail);
                    _adjacentEqLeft64[i] = new BenchWireFrameUnion(in leftChunk);
                    _adjacentEqRight64[i] = new BenchWireFrameUnion(in rightChunk);
                    break;
                }
            }
        }
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public uint Bitfield32_ReadModifyWrite_Batch64()
    {
        ReadOnlySpan<BenchGpuSamplerDesc32> src = _bitfields32;
        uint acc = 0;
        for (int i = 0; i < src.Length; i++)
        {
            BenchGpuSamplerDesc32 item = src[i];
            bool enabled = item.IsEnabled;
            bool compare = item.CompareEnable;
            BenchTextureFilterMode filter = item.Filter;
            BenchLodBiasClamp clamp = item.BiasClamp;
            short lodDelta = item.MipLodDelta;
            ushort aniso = item.MaxAnisotropy;
            uint slot = item.BorderSlot;

            item.IsEnabled = !compare;
            item.Filter = (BenchTextureFilterMode)(((uint)filter + 1u) & 0x3u);
            item.BiasClamp = unchecked((BenchLodBiasClamp)((sbyte)clamp ^ -1));
            item.MipLodDelta = unchecked((short)(lodDelta + (sbyte)clamp * 17));
            item.MaxAnisotropy = (ushort)((aniso + (enabled ? 3u : 1u)) & 0x1Fu);
            item.BorderSlot = (slot + (uint)filter) & 0xFFu;

            acc += item.RawValue ^ unchecked((uint)item.MipLodDelta);
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public uint Bitfield32_ReadModifyWrite_HandwrittenBaseline_Batch64()
    {
        ReadOnlySpan<uint> src = _bitfields32Raw;
        uint acc = 0;
        for (int i = 0; i < src.Length; i++)
        {
            uint raw = src[i];
            bool enabled = (raw & 0x1u) != 0;
            bool compare = (raw & 0x2u) != 0;
            uint filter = (raw >> 2) & 0x3u;
            int clamp = unchecked((int)(raw << 26)) >> 30;
            short lodDelta = unchecked((short)(unchecked((int)(raw << 13)) >> 19));
            ushort aniso = unchecked((ushort)((raw >> 19) & 0x1Fu));
            uint slot = raw >> 24;

            raw = (raw & ~0x1u) | (!compare ? 0x1u : 0u);
            raw = (raw & ~0xCu) | (((filter + 1u) & 0x3u) << 2);
            raw = (raw & ~0x30u) | ((unchecked((uint)(clamp ^ -1)) & 0x3u) << 4);
            short nextDelta = unchecked((short)(lodDelta + clamp * 17));
            raw = (raw & ~0x7FFC0u) | ((unchecked((uint)nextDelta) & 0x1FFFu) << 6);
            ushort nextAniso = (ushort)((aniso + (enabled ? 3u : 1u)) & 0x1Fu);
            raw = (raw & ~0xF80000u) | (((uint)nextAniso & 0x1Fu) << 19);
            raw = (raw & ~0xFF000000u) | (((slot + filter) & 0xFFu) << 24);

            short readBackDelta = unchecked((short)(unchecked((int)(raw << 13)) >> 19));
            acc += raw ^ unchecked((uint)readBackDelta);
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public ulong Bitfield64_ReadModifyWrite_Batch64()
    {
        ReadOnlySpan<BenchPcieTlpHeader64> src = _bitfields64;
        ulong acc = 0;
        for (int i = 0; i < src.Length; i++)
        {
            BenchPcieTlpHeader64 item = src[i];
            bool digest = item.DigestPresent;
            bool poisoned = item.Poisoned;
            BenchTextureFilterMode tc = item.TrafficClass;
            BenchLodBiasClamp skew = item.ClockSkewMode;
            int lenDelta = item.PayloadLengthDelta;
            ushort reqId = item.RequesterId;
            uint pageOffset = item.AddressPageOffset;
            short tagDelta = item.TagDelta;

            item.DigestPresent = !poisoned;
            item.TrafficClass = (BenchTextureFilterMode)(((uint)tc + 1u) & 0x3u);
            item.ClockSkewMode = unchecked((BenchLodBiasClamp)((sbyte)skew ^ -1));
            item.PayloadLengthDelta = lenDelta + (sbyte)skew * 9;
            item.RequesterId = (ushort)((reqId + (digest ? 7u : 3u)) & 0x7FFFu);
            item.AddressPageOffset = (pageOffset + (uint)tc * 64u) & 0xFFFFFu;
            item.TagDelta = unchecked((short)(tagDelta - 5));

            acc += item.RawValue ^ unchecked((ulong)(long)(item.PayloadLengthDelta + item.TagDelta));
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public ulong Bitfield64_ReadModifyWrite_HandwrittenBaseline_Batch64()
    {
        ReadOnlySpan<ulong> src = _bitfields64Raw;
        ulong acc = 0;
        for (int i = 0; i < src.Length; i++)
        {
            ulong raw = src[i];
            bool digest = (raw & 0x1UL) != 0;
            bool poisoned = (raw & 0x2UL) != 0;
            ulong tc = (raw >> 2) & 0x3UL;
            long skew = unchecked((long)(raw << 58)) >> 62;
            int lenDelta = unchecked((int)(unchecked((long)(raw << 47)) >> 53));
            ushort reqId = unchecked((ushort)((raw >> 17) & 0x7FFFUL));
            uint pageOffset = unchecked((uint)((raw >> 32) & 0xFFFFFUL));
            short tagDelta = unchecked((short)(unchecked((long)raw) >> 52));

            raw = (raw & ~0x1UL) | (!poisoned ? 0x1UL : 0UL);
            raw = (raw & ~0xCUL) | (((tc + 1UL) & 0x3UL) << 2);
            raw = (raw & ~0x30UL) | ((unchecked((ulong)(skew ^ -1L)) & 0x3UL) << 4);
            int nextLenDelta = unchecked((int)(lenDelta + skew * 9L));
            raw = (raw & ~0x1FFC0UL) | ((unchecked((ulong)nextLenDelta) & 0x7FFUL) << 6);
            ushort nextReq = (ushort)((reqId + (digest ? 7u : 3u)) & 0x7FFFu);
            raw = (raw & ~0xFFFE0000UL) | (((ulong)nextReq & 0x7FFFUL) << 17);
            uint nextPage = (pageOffset + (uint)tc * 64u) & 0xFFFFFu;
            raw = (raw & ~0xFFFFF00000000UL) | (((ulong)nextPage & 0xFFFFFUL) << 32);
            short nextTag = unchecked((short)(tagDelta - 5));
            raw = (raw & ~0xFFF0000000000000UL) | ((unchecked((ulong)nextTag) & 0xFFFUL) << 52);

            int readLen = unchecked((int)(unchecked((long)(raw << 47)) >> 53));
            short readTag = unchecked((short)(unchecked((long)raw) >> 52));
            acc += raw ^ unchecked((ulong)(long)(readLen + readTag));
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public uint Bitfield32_OverlappingAndBitwiseOps_Batch64()
    {
        ReadOnlySpan<BenchOverlappingControlReg32> regsA = _overlapRegsA;
        ReadOnlySpan<BenchOverlappingControlReg32> regsB = _overlapRegsB;
        ReadOnlySpan<BenchOverlappingControlReg32> regsC = _overlapRegsC;
        uint acc = 0;
        for (int i = 0; i < regsA.Length; i++)
        {
            BenchOverlappingControlReg32 a = regsA[i];
            BenchOverlappingControlReg32 b = regsB[i];
            BenchOverlappingControlReg32 c = regsC[i];

            BenchOverlappingControlReg32 masked = (a & ~b) | c;
            masked.SignedTrimDelta += a.Ready ? 5 : -3;
            BenchOverlappingControlReg32 toggled = masked ^ b;

            acc += (uint)toggled.ControlHalf + toggled.StatusHalf + (uint)toggled.ActiveMode;
        }

        return acc;
    }

    [Benchmark]
    public int Bitfield32_TryFormat_Utf8_Roomy() => _sampleBitfield32.TryFormat(_utf8Dest.AsSpan(), out int written) ? written : -1;

    [Benchmark]
    [SkipLocalsInit]
    public int Bitfield32_TryFormat_Utf8_TooSmall()
    {
        Span<byte> small = stackalloc byte[16];
        bool ok = _sampleBitfield32.TryFormat(small, out int written);
        return ok ? written : written - 1;
    }

    [Benchmark]
    public bool CUnion16_FromLow64_MutateAsRef_AndEquals()
    {
        BenchRegisterUnion16 u = BenchRegisterUnion16.FromLow64(_seedU64);
        u.AsBytes16Ref()[15] = 0x7F;
        return u.Equals(in _union16Expected);
    }

    [Benchmark]
    public ulong CUnion64_FromAndMutateAsRef_NoSkipLocalsInit()
    {
        BenchCacheLineUnion64 u = BenchCacheLineUnion64.FromHeader128(in _sampleInt128);
        u.AsLanes64Ref()[7] ^= _seedU64;
        u.AsBytes64Ref()[63] ^= 0x5A;
        return ConsumeUnion64(in u);
    }

    [Benchmark]
    [SkipLocalsInit]
    public ulong CUnion64_FromAndMutateAsRef_SkipLocalsInit()
    {
        BenchCacheLineUnion64 u = BenchCacheLineUnion64.FromHeader128(in _sampleInt128);
        u.AsLanes64Ref()[7] ^= _seedU64;
        u.AsBytes64Ref()[63] ^= 0x5A;
        return ConsumeUnion64(in u);
    }

    [Benchmark]
    public ulong CUnion64_FromOutAndMutateAsRef_NoSkipLocalsInit()
    {
        BenchCacheLineUnion64.FromHeader128(in _sampleInt128, out var u);
        u.AsLanes64Ref()[7] ^= _seedU64;
        u.AsBytes64Ref()[63] ^= 0x5A;
        return ConsumeUnion64(in u);
    }

    [Benchmark]
    public ulong CUnion64_FromHeader128_AndConsume()
    {
        BenchCacheLineUnion64 u = BenchCacheLineUnion64.FromHeader128(in _sampleInt128);
        return ConsumeUnion64(in u);
    }

    [Benchmark]
    public ulong CUnion64_FromHeader128Out_AndConsume()
    {
        BenchCacheLineUnion64.FromHeader128(in _sampleInt128, out var u);
        return ConsumeUnion64(in u);
    }

    [Benchmark]
    public bool CUnion64_IsZero_EarlyByte0NonZero() => _union64EarlyNonZero.IsZero;

    [Benchmark]
    public bool CUnion64_IsZero_LateByte63NonZero() => _union64LateNonZero.IsZero;

    [Benchmark]
    [SkipLocalsInit]
    public ulong CUnion64_FromBytes64_And_Clear()
    {
        BenchCacheLineUnion64 u = BenchCacheLineUnion64.FromBytes(_rawBytes64Unaligned.AsSpan(3, 64));
        ulong beforeClear = u.Lanes64ReadOnly[0] ^ u.Lanes64ReadOnly[7];
        u.Clear();
        return beforeClear + ConsumeUnion64(in u);
    }

    [Benchmark]
    [SkipLocalsInit]
    public ulong CUnion64_TryFromBytes_64B_Success() => BenchCacheLineUnion64.TryFromBytes(_rawBytes64, out BenchCacheLineUnion64 parsed) ? ConsumeUnion64(in parsed) : 0UL;

    [Benchmark]
    [SkipLocalsInit]
    public ulong CUnion64_TryFromBytes_Odd29B_TooShort() => BenchCacheLineUnion64.TryFromBytes(_rawBytesOdd29, out BenchCacheLineUnion64 parsed) ? 1UL : ConsumeUnion64(in parsed);

    [Benchmark]
    public bool CUnion64_TryCopyTo_Odd29B_TooShort() => _union64A.TryCopyTo(_destBytesOdd29);

    [Benchmark]
    public bool CUnion64_Equals_EarlyByte0Mismatch() => _union64A.Equals(in _union64EarlyDiff);

    [Benchmark]
    public bool CUnion64_Equals_LateByte63Mismatch() => _union64A.Equals(in _union64LateDiff);

    [Benchmark]
    public int CUnion64_GetHashCode() => _union64A.GetHashCode();

    [Benchmark]
    public long TaggedAdjacent_ConstructAndConsume_NoSkipLocalsInit()
    {
        var sampleUnion = new BenchWireFrameUnion(new BenchWireFrameUnion.MetricSample(_seedU32, _seedI32));
        var chunkUnion = new BenchWireFrameUnion(in _sampleChunk32);
        return ConsumeAdjacentUnion(in sampleUnion) + ConsumeAdjacentUnion(in chunkUnion);
    }

    [Benchmark]
    [SkipLocalsInit]
    public long TaggedAdjacent_ConstructAndConsume_SkipLocalsInit()
    {
        var sampleUnion = new BenchWireFrameUnion(new BenchWireFrameUnion.MetricSample(_seedU32, _seedI32));
        var chunkUnion = new BenchWireFrameUnion(in _sampleChunk32);
        return ConsumeAdjacentUnion(in sampleUnion) + ConsumeAdjacentUnion(in chunkUnion);
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public long TaggedAdjacent_TryGetValue_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> batch = _adjacentBatch64;
        long acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            ref readonly BenchWireFrameUnion item = ref batch[i];
            if (item.TryGetValue(out BenchWireFrameUnion.TelemetryChunk chunk))
            {
                acc += (long)chunk.SequenceId + chunk.Checksum + chunk.TailMarker;
            }
            else if (item.TryGetValue(out BenchWireFrameUnion.MetricSample sample))
            {
                acc += sample.MetricId + sample.Value;
            }
            else if (item.TryGetValue(out BenchWireFrameUnion.Heartbeat _))
            {
                acc += 1L;
            }
            else
            {
                acc -= 1L;
            }
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public long TaggedOverlay_TryGetValue_Batch64()
    {
        ReadOnlySpan<BenchOverlayInputUnion> batch = _overlayBatch64;
        long acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            ref readonly BenchOverlayInputUnion item = ref batch[i];
            if (item.TryGetValue(out BenchOverlayInputUnion.PointerFrame pointer))
            {
                acc += (long)pointer.TimestampNs + pointer.X + pointer.DeltaY;
            }
            else if (item.TryGetValue(out BenchOverlayInputUnion.KeyMotion key))
            {
                acc += key.WindowId + key.Scancode + key.Modifiers;
            }
            else if (item.TryGetValue(out BenchOverlayInputUnion.Quit _))
            {
                acc += 1L;
            }
            else
            {
                acc -= 1L;
            }
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public long TaggedAdjacent_AsRefChecked_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> batch = _adjacentBatch64;
        long acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            ref readonly BenchWireFrameUnion item = ref batch[i];
            acc += item.Type switch
            {
                BenchWireFrameUnion.VariantType.TelemetryChunk => ReadTelemetry(in item.AsTelemetryChunkRef()),
                BenchWireFrameUnion.VariantType.MetricSample => ReadMetric(in item.AsMetricSampleRef()),
                BenchWireFrameUnion.VariantType.Heartbeat => 1L,
                _ => -1L
            };
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public long TaggedAdjacent_AsUnchecked_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> batch = _adjacentBatch64;
        long acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            ref readonly BenchWireFrameUnion item = ref batch[i];
            acc += item.Type switch
            {
                BenchWireFrameUnion.VariantType.TelemetryChunk => ReadTelemetry(in item.AsTelemetryChunkUnchecked()),
                BenchWireFrameUnion.VariantType.MetricSample => ReadMetric(in item.AsMetricSampleUnchecked()),
                BenchWireFrameUnion.VariantType.Heartbeat => 1L,
                _ => -1L
            };
        }

        return acc;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int TaggedAdjacent_SemanticEquals_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> left = _adjacentEqLeft64;
        ReadOnlySpan<BenchWireFrameUnion> right = _adjacentEqRight64;
        int matches = 0;
        for (int i = 0; i < left.Length; i++)
        {
            if (left[i].Equals(in right[i]))
            {
                matches++;
            }
        }

        return matches;
    }

    [Benchmark(OperationsPerInvoke = BatchSize)]
    public int TaggedAdjacent_GetHashCode_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> batch = _adjacentBatch64;
        int hashAcc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            hashAcc ^= batch[i].GetHashCode();
        }

        return hashAcc;
    }

    [Benchmark]
    public int TaggedAdjacent_TryFormat_Utf8_Roomy() => _sampleAdjacentTelemetry.TryFormat(_utf8Dest.AsSpan(), out int written) ? written : -1;

    [Benchmark]
    [SkipLocalsInit]
    public int TaggedAdjacent_TryFormat_Utf8_TooSmall()
    {
        Span<byte> small = stackalloc byte[44];
        bool ok = _sampleAdjacentTelemetry.TryFormat(small, out int written);
        return ok ? written : written - 1;
    }

#if NET11_0_OR_GREATER
    [Benchmark(OperationsPerInvoke = BatchSize)]
    public long TaggedAdjacent_CSharp15UnionSwitch_Batch64()
    {
        ReadOnlySpan<BenchWireFrameUnion> batch = _adjacentBatch64;
        long acc = 0;
        for (int i = 0; i < batch.Length; i++)
        {
            acc += batch[i] switch
            {
                BenchWireFrameUnion.TelemetryChunk chunk => (long)chunk.SequenceId + chunk.Checksum + chunk.TailMarker,
                BenchWireFrameUnion.MetricSample sample => sample.MetricId + sample.Value,
                BenchWireFrameUnion.Heartbeat => 1L,
                null => -1L
            };
        }

        return acc;
    }
#endif
}
