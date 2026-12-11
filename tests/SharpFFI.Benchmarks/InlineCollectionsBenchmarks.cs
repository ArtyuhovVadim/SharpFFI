using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class InlineCollectionsBenchmarks
{
    private readonly record struct MixedOp(byte Kind, byte ArgA, byte ArgB, int Value);

    private int _seed;
    private int[] _externalSlice13 = null!;
    private int[] _backingWithTailOverlap = null!;
    private int _tailCount;
    private long[] _long29 = null!;
    private string[] _string29 = null!;
    private List<int> _reusableList64 = null!;
    private InlineList<int, InlineBuffer64<int>> _filledList53;
    private InlineList<int, InlineBuffer64<int>> _workList29;
    private MixedOp[] _opsScript64 = null!;

    [GlobalSetup]
    public void Setup()
    {
        _seed = 42;
        _externalSlice13 = [101, 102, 103, 104, 105, 106, 107, 108, 109, 110, 111, 112, 113];

        _backingWithTailOverlap = new int[64];
        for (int i = 0; i < _backingWithTailOverlap.Length; i++)
        {
            _backingWithTailOverlap[i] = i + 1;
        }

        _long29 = new long[29];
        _string29 = new string[29];
        for (int i = 0; i < 29; i++)
        {
            _long29[i] = i + 100L;
            _string29[i] = $"item_{i}";
        }

        _reusableList64 = new List<int>(64);

        // Non-power-of-two active count (53 = 3*16 + 5) to exercise both SIMD bodies and scalar remainders
        _filledList53 = default;
        for (int i = 0; i < 53; i++)
        {
            _filledList53.Append(i + 1);
        }

        // Odd active count (29) leaving 35 free slots so odd-length (13) insertions fit without reallocation
        _workList29 = default;
        for (int i = 0; i < 29; i++)
        {
            _workList29.Append(i + 1);
        }

        // Deterministic 64-step heterogeneous command stream defeating static branch prediction
        var rng = new Random(0x5A17_C0DE);
        _opsScript64 = new MixedOp[64];
        for (int i = 0; i < _opsScript64.Length; i++)
        {
            byte kind = (byte)rng.Next(6);
            byte argA = kind == 1 ? (byte)rng.Next(0, 6) : (byte)rng.Next(0, 48);
            byte argB = (byte)rng.Next(3, 8); // 3..7 elements (argA + argB <= 12 < _externalSlice13.Length)
            int value = rng.Next(1, 10_000);
            _opsScript64[i] = new MixedOp(kind, argA, argB, value);
        }
    }

    // =========================================================================
    // 1. Initialization: .Empty (default zero-init) vs new(default) vs [SkipLocalsInit]
    // =========================================================================

    [Benchmark]
    public int Init_EmptyDefault_Cap64()
    {
        var list = InlineList<int, InlineBuffer64<int>>.Empty;
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    public int Init_NewDefault_NoSkipLocals_Cap64()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Init_NewDefault_SkipLocalsInit_Cap64()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    public int Init_EmptyDefault_Cap256()
    {
        var list = InlineList<int, InlineBuffer256<int>>.Empty;
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Init_NewDefault_SkipLocalsInit_Cap256()
    {
        InlineList<int, InlineBuffer256<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    // =========================================================================
    // 2. Append, Indexed Access & Iteration (Odd Count 53: SIMD + Scalar Tail)
    // =========================================================================

    [Benchmark]
    [SkipLocalsInit]
    public int Append53_InlineList()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            list.Append(i + seed);
        }

        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Append53_InlineListView()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        var view = list.AsView();
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            view.Append(i + seed);
        }

        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Append53_Baseline_RawSpan()
    {
        Span<int> span = stackalloc int[64];
        int count = 0;
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            span[count++] = i + seed;
        }

        return ConsumeSpan(span[..count]);
    }

    [Benchmark]
    public int Append53_Baseline_ListPreSized()
    {
        var list = _reusableList64;
        list.Clear();
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            list.Add(i + seed);
        }

        return list.Count + list[0];
    }

    [Benchmark]
    public int Append53_Baseline_ListAllocating()
    {
        var list = new List<int>();
        int seed = _seed;
        for (int i = 0; i < 53; i++)
        {
            list.Add(i + seed);
        }

        return list.Count + list[0];
    }

    [Benchmark]
    public int Sum53_ForIndexer_InlineList()
    {
        ref readonly var list = ref _filledList53;
        int sum = 0;
        for (int i = 0; i < list.Count; i++)
        {
            sum += list[i];
        }

        return sum;
    }

    [Benchmark]
    public int Sum53_Foreach_InlineList()
    {
        int sum = 0;
        foreach (var item in _filledList53)
        {
            sum += item;
        }

        return sum;
    }

    [Benchmark]
    public int Sum53_ForIndexer_InlineListView()
    {
        var view = _filledList53.AsView();
        int sum = 0;
        for (int i = 0; i < view.Count; i++)
        {
            sum += view[i];
        }

        return sum;
    }

    [Benchmark]
    public int Sum53_Foreach_InlineListView()
    {
        var view = _filledList53.AsView();
        int sum = 0;
        foreach (var item in view)
        {
            sum += item;
        }

        return sum;
    }

    // =========================================================================
    // 3. Parameter Passing: By-Value (260B copy) vs By-In (readonly zero-copy) vs View
    // =========================================================================

    [Benchmark]
    public int Pass_ByValue_Cap64() => ReadEdgesByValue(_filledList53);

    [Benchmark]
    public int Pass_ByIn_Cap64() => ReadEdgesByIn(in _filledList53);

    [Benchmark]
    public int Pass_ByView_Cap64() => ReadEdgesByView(_filledList53.AsView());

    // =========================================================================
    // 4. Non-Power-of-Two Mutations: Insert Overlap Regimes, Remove, Clear & Mixed Batch
    // =========================================================================

    [Benchmark]
    public int InsertMid_NoOverlap_Odd13_InlineList()
    {
        _workList29.Insert(7, _externalSlice13);
        int result = _workList29[7] + _workList29.Count;
        _workList29.Pop(13);
        return result;
    }

    [Benchmark]
    public int InsertMid_OverlapInsideTail_Odd13_InlineList()
    {
        // Case 1: items [12..25) lies inside shifted active tail [7..29) (offset = 5 >= 0, 5+13 <= 22)
        _workList29.Insert(7, _workList29.AsReadOnlySpan(12, 13));
        int result = _workList29[7] + _workList29.Count;
        _workList29.Pop(13);
        return result;
    }

    [Benchmark]
    public int InsertMid_OverlapStraddleIndex_Odd13_InlineList()
    {
        // Case 2: items [5..18) starts before index 11 and straddles into shifted tail (offset = -6 < 0)
        _workList29.Insert(11, _workList29.AsReadOnlySpan(5, 13));
        int result = _workList29[11] + _workList29.Count;
        _workList29.Pop(13);
        return result;
    }

    [Benchmark]
    public int InsertAt0_OverlapBeyondCount_InlineListView()
    {
        // Case 4: items [33..46) starts beyond active count (29) inside shared 64-element backing buffer (RotateLeft in-place)
        _tailCount = 29;
        var view = InlineListView.Create(_backingWithTailOverlap, ref _tailCount);
        view.Insert(0, _backingWithTailOverlap.AsSpan(33, 13));
        return view[0] + _tailCount;
    }

    [Benchmark]
    public int RemoveAt_Mid7_Odd29_InlineList()
    {
        _workList29.RemoveAt(7);
        _workList29.Append(_seed);
        return _workList29[7] + _workList29.Count;
    }

    [Benchmark]
    public int RemoveSwap_Mid7_Odd29_InlineList()
    {
        int removed = _workList29.RemoveSwap(7);
        _workList29.Append(removed);
        return removed + _workList29.Count;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PopulateAndClear29_BlittableInt64()
    {
        var list = new InlineList<long, InlineBuffer64<long>>(_long29);
        long edge = list[0] + list[28];
        list.Clear();
        return (int)edge + ConsumeEmpty(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PopulateAndClear29_RefTypeString()
    {
        var list = new InlineList<string, InlineBuffer64<string>>(_string29);
        int len = list[0].Length + list[28].Length;
        list.Clear();
        return len + ConsumeEmpty(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Batch64_HeterogeneousOps_InlineList()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        ReadOnlySpan<MixedOp> ops = _opsScript64;
        ReadOnlySpan<int> ext = _externalSlice13;
        int acc = 0;

        for (int i = 0; i < ops.Length; i++)
        {
            ref readonly var op = ref ops[i];
            switch (op.Kind)
            {
                case 0:
                    if (list.TryAppend(op.Value))
                        acc += list.Count;
                    break;
                case 1:
                    if (list.TryAppend(ext.Slice(op.ArgA, op.ArgB)))
                        acc += list.Count;
                    break;
                case 2:
                    if (list.TryPeek(op.ArgA, out int peeked))
                        acc += peeked;
                    break;
                case 3:
                    if (!list.IsFull)
                    {
                        int idx = op.ArgA % (list.Count + 1);
                        list.Insert(idx, op.Value);
                        acc += list[idx];
                    }
                    break;
                case 4:
                    if (!list.IsEmpty)
                    {
                        int idx = op.ArgA % list.Count;
                        acc += list.RemoveSwap(idx);
                    }
                    break;
                default:
                    if (list.TryPop(out int popped))
                        acc += popped;
                    break;
            }
        }

        return acc + Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Batch64_HeterogeneousOps_InlineListView()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        var view = list.AsView();
        ReadOnlySpan<MixedOp> ops = _opsScript64;
        ReadOnlySpan<int> ext = _externalSlice13;
        int acc = 0;

        for (int i = 0; i < ops.Length; i++)
        {
            ref readonly var op = ref ops[i];
            switch (op.Kind)
            {
                case 0:
                    if (view.TryAppend(op.Value))
                        acc += view.Count;
                    break;
                case 1:
                    if (view.TryAppend(ext.Slice(op.ArgA, op.ArgB)))
                        acc += view.Count;
                    break;
                case 2:
                    if (view.TryPeek(op.ArgA, out int peeked))
                        acc += peeked;
                    break;
                case 3:
                    if (!view.IsFull)
                    {
                        int idx = op.ArgA % (view.Count + 1);
                        view.Insert(idx, op.Value);
                        acc += view[idx];
                    }
                    break;
                case 4:
                    if (!view.IsEmpty)
                    {
                        int idx = op.ArgA % view.Count;
                        acc += view.RemoveSwap(idx);
                    }
                    break;
                default:
                    if (view.TryPop(out int popped))
                        acc += popped;
                    break;
            }
        }

        return acc + view.Count;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Touch<TBuffer>(ref InlineList<int, TBuffer> list)
        where TBuffer : struct, IInlineBuffer<TBuffer, int>
        => list.IsEmpty ? 0 : list.Count + list[0];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeSpan(ReadOnlySpan<int> span)
        => span.Length + span[0];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ConsumeEmpty<TItem, TBuffer>(ref InlineList<TItem, TBuffer> list)
        where TBuffer : struct, IInlineBuffer<TBuffer, TItem>
        => list.Count;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadEdgesByValue(InlineList<int, InlineBuffer64<int>> list)
        => list[0] + list[list.Count - 1];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadEdgesByIn(in InlineList<int, InlineBuffer64<int>> list)
        => list[0] + list[list.Count - 1];

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int ReadEdgesByView(InlineListView<int> view)
        => view[0] + view[view.Count - 1];
}
