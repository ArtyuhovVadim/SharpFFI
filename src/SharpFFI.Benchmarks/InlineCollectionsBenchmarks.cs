using System.Runtime.CompilerServices;
using BenchmarkDotNet.Attributes;
using SharpFFI.Primitives.Collections;

namespace SharpFFI.Benchmarks;

[MemoryDiagnoser]
public class InlineCollectionsBenchmarks
{
    private int _seed;
    private int[] _externalSlice8 = null!;
    private int[] _backingWithTailOverlap = null!;
    private int _tailCount;
    private long[] _long16 = null!;
    private string[] _string16 = null!;
    private List<int> _reusableList64 = null!;
    private InlineList<int, InlineBuffer64<int>> _filledList64;
    private InlineList<int, InlineBuffer64<int>> _workList64;

    [GlobalSetup]
    public void Setup()
    {
        _seed = 42;
        _externalSlice8 = [101, 102, 103, 104, 105, 106, 107, 108];

        _backingWithTailOverlap = new int[64];
        for (int i = 0; i < _backingWithTailOverlap.Length; i++)
        {
            _backingWithTailOverlap[i] = i + 1;
        }

        _long16 = new long[16];
        _string16 = new string[16];
        for (int i = 0; i < 16; i++)
        {
            _long16[i] = i + 100L;
            _string16[i] = $"item_{i}";
        }

        _reusableList64 = new List<int>(64);

        _filledList64 = default;
        for (int i = 0; i < 64; i++)
        {
            _filledList64.Append(i + 1);
        }

        _workList64 = default;
        for (int i = 0; i < 32; i++)
        {
            _workList64.Append(i + 1);
        }
    }

    // =========================================================================
    // 1. Initialization: .Empty (default zero-init) vs new(default) (SkipInit) vs [SkipLocalsInit]
    // =========================================================================

    [Benchmark]
    public int Init_EmptyDefault_Cap64()
    {
        var list = InlineList<int, InlineBuffer64<int>>.Empty;
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    public int Init_CollectionExpr_Cap64()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Init_CollectionExpr_SkipLocalsInit_Cap64()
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
    public int Init_CollectionExpr_Cap256()
    {
        InlineList<int, InlineBuffer256<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Init_CollectionExpr_SkipLocalsInit_Cap256()
    {
        InlineList<int, InlineBuffer256<int>> list = new(default);
        list.Append(_seed);
        return Touch(ref list);
    }

    // =========================================================================
    // 2. Append, Indexed Access & Iteration: InlineList vs InlineListView vs Span vs List<T>
    // =========================================================================

    [Benchmark]
    [SkipLocalsInit]
    public int Append64_InlineList()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        int seed = _seed;
        for (int i = 0; i < 64; i++)
        {
            list.Append(i + seed);
        }

        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Append64_InlineListView()
    {
        InlineList<int, InlineBuffer64<int>> list = new(default);
        var view = list.AsView();
        int seed = _seed;
        for (int i = 0; i < 64; i++)
        {
            view.Append(i + seed);
        }

        return Touch(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int Append64_Baseline_RawSpan()
    {
        Span<int> span = stackalloc int[64];
        int count = 0;
        int seed = _seed;
        for (int i = 0; i < 64; i++)
        {
            span[count++] = i + seed;
        }

        return ConsumeSpan(span[..count]);
    }

    [Benchmark]
    public int Append64_Baseline_ListPreSized()
    {
        var list = _reusableList64;
        list.Clear();
        int seed = _seed;
        for (int i = 0; i < 64; i++)
        {
            list.Add(i + seed);
        }

        return list.Count + list[0];
    }

    [Benchmark]
    public int Append64_Baseline_ListAllocating()
    {
        var list = new List<int>();
        int seed = _seed;
        for (int i = 0; i < 64; i++)
        {
            list.Add(i + seed);
        }

        return list.Count + list[0];
    }

    [Benchmark]
    public int Sum64_ForIndexer_InlineList()
    {
        ref readonly var list = ref _filledList64;
        int sum = 0;
        for (int i = 0; i < list.Count; i++)
        {
            sum += list[i];
        }

        return sum;
    }

    [Benchmark]
    public int Sum64_Foreach_InlineList()
    {
        int sum = 0;
        foreach (var item in _filledList64)
        {
            sum += item;
        }

        return sum;
    }

    [Benchmark]
    public int Sum64_ForIndexer_InlineListView()
    {
        var view = _filledList64.AsView();
        int sum = 0;
        for (int i = 0; i < view.Count; i++)
        {
            sum += view[i];
        }

        return sum;
    }

    [Benchmark]
    public int Sum64_Foreach_InlineListView()
    {
        var view = _filledList64.AsView();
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
    public int Pass_ByValue_Cap64() => ReadEdgesByValue(_filledList64);

    [Benchmark]
    public int Pass_ByIn_Cap64() => ReadEdgesByIn(in _filledList64);

    [Benchmark]
    public int Pass_ByView_Cap64() => ReadEdgesByView(_filledList64.AsView());

    // =========================================================================
    // 4. Mutations: Insert (NoOverlap vs Overlap), RemoveAt vs RemoveSwap, Clear (Blittable vs Ref)
    // =========================================================================

    [Benchmark]
    public int InsertAt0_NoOverlap_InlineList()
    {
        _workList64.Insert(0, _externalSlice8);
        int result = _workList64[0] + _workList64.Count;
        _workList64.Pop(8);
        return result;
    }

    [Benchmark]
    public int InsertAt0_Overlap_InlineList()
    {
        _workList64.Insert(0, _workList64.Slice(16, 8));
        int result = _workList64[0] + _workList64.Count;
        _workList64.Pop(8);
        return result;
    }

    [Benchmark]
    public int InsertAt0_Overlap_InlineListView()
    {
        var view = _workList64.AsView();
        view.Insert(0, view.Slice(16, 8));
        int result = view[0] + view.Count;
        view.Pop(8);
        return result;
    }

    [Benchmark]
    public int InsertAt0_OverlapTail_InlineListView_Pool()
    {
        _tailCount = 32;
        var view = InlineListView.Create(_backingWithTailOverlap, ref _tailCount);
        view.Insert(0, _backingWithTailOverlap.AsSpan(32, 8));
        return view[0] + _tailCount;
    }

    [Benchmark]
    public int RemoveAt0_InlineList()
    {
        _workList64.RemoveAt(0);
        _workList64.Append(_seed);
        return _workList64[0] + _workList64.Count;
    }

    [Benchmark]
    public int RemoveSwap0_InlineList()
    {
        int removed = _workList64.RemoveSwap(0);
        _workList64.Append(removed);
        return removed + _workList64.Count;
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PopulateAndClear16_BlittableInt64()
    {
        var list = new InlineList<long, InlineBuffer32<long>>(_long16);
        long first = list[0];
        list.Clear();
        return (int)first + ConsumeEmpty(ref list);
    }

    [Benchmark]
    [SkipLocalsInit]
    public int PopulateAndClear16_RefTypeString()
    {
        var list = new InlineList<string, InlineBuffer32<string>>(_string16);
        int firstLen = list[0].Length;
        list.Clear();
        return firstLen + ConsumeEmpty(ref list);
    }

    // =========================================================================
    // 5. Stack/End Inspection: Peek, TryPeek & PeekMut (InlineList & InlineListView)
    // =========================================================================

    [Benchmark]
    public int Peek_InlineList()
        => _filledList64.Peek() + _filledList64.Peek(1);

    [Benchmark]
    public int TryPeek_InlineList()
        => _filledList64.TryPeek(out int last) ? last : -1;

    [Benchmark]
    public int PeekMut_InlineListView()
    {
        var view = _workList64.AsView();
        ref int top = ref view.PeekMut();
        int original = top;
        top = original + 1;
        int peeked = view.Peek();
        top = original;
        return peeked;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Touch<TBuffer>(ref InlineList<int, TBuffer> list)
        where TBuffer : struct, IInlineBuffer<TBuffer, int>
        => list.Count + list[0];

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
