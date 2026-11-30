```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Job=.NET 11.0  Runtime=.NET 10.0  Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages  
Toolchain=.NET 11.0  IterationCount=5  IterationTime=200ms  
WarmupCount=3  

```
| Method                                    | Mean       | Error     | StdDev    | Gen0   | Allocated |
|------------------------------------------ |-----------:|----------:|----------:|-------:|----------:|
| Init_EmptyDefault_Cap64                   |  4.7956 ns | 0.0162 ns | 0.0025 ns |      - |         - |
| Init_CollectionExpr_Cap64                 |  5.1955 ns | 0.0323 ns | 0.0084 ns |      - |         - |
| Init_CollectionExpr_SkipLocalsInit_Cap64  |  5.1097 ns | 0.0616 ns | 0.0095 ns |      - |         - |
| Init_EmptyDefault_Cap256                  |  5.3649 ns | 0.0152 ns | 0.0023 ns |      - |         - |
| Init_CollectionExpr_Cap256                | 14.8969 ns | 2.1341 ns | 0.5542 ns |      - |         - |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | 17.5672 ns | 1.4822 ns | 0.2294 ns |      - |         - |
| Append64_InlineList                       | 25.2193 ns | 1.0979 ns | 0.2851 ns |      - |         - |
| Append64_InlineListView                   | 24.9110 ns | 0.2561 ns | 0.0665 ns |      - |         - |
| Append64_Baseline_RawSpan                 | 18.4747 ns | 0.6526 ns | 0.1695 ns |      - |         - |
| Append64_Baseline_ListPreSized            | 24.7967 ns | 0.1132 ns | 0.0294 ns |      - |         - |
| Append64_Baseline_ListAllocating          | 57.8921 ns | 2.6381 ns | 0.6851 ns | 0.0385 |     648 B |
| Sum64_ForIndexer_InlineList               | 12.0280 ns | 0.1348 ns | 0.0209 ns |      - |         - |
| Sum64_Foreach_InlineList                  |  9.3703 ns | 0.3167 ns | 0.0823 ns |      - |         - |
| Sum64_ForIndexer_InlineListView           | 11.0688 ns | 0.3133 ns | 0.0485 ns |      - |         - |
| Sum64_Foreach_InlineListView              |  9.9622 ns | 0.5143 ns | 0.0796 ns |      - |         - |
| Pass_ByValue_Cap64                        |  2.4265 ns | 0.4769 ns | 0.1238 ns |      - |         - |
| Pass_ByIn_Cap64                           |  0.1780 ns | 0.0115 ns | 0.0018 ns |      - |         - |
| Pass_ByView_Cap64                         |  1.1120 ns | 0.0228 ns | 0.0035 ns |      - |         - |
| InsertAt0_NoOverlap_InlineList            |  6.7211 ns | 0.3290 ns | 0.0854 ns |      - |         - |
| InsertAt0_Overlap_InlineList              |  9.0672 ns | 0.0985 ns | 0.0152 ns |      - |         - |
| InsertAt0_Overlap_InlineListView          | 13.9138 ns | 2.0690 ns | 0.5373 ns |      - |         - |
| InsertAt0_OverlapTail_InlineListView_Pool | 16.7619 ns | 0.2910 ns | 0.0450 ns |      - |         - |
| RemoveAt0_InlineList                      |  5.1275 ns | 0.8894 ns | 0.2310 ns |      - |         - |
| RemoveSwap0_InlineList                    |  0.8234 ns | 0.0267 ns | 0.0069 ns |      - |         - |
| PopulateAndClear16_BlittableInt64         |  2.9525 ns | 0.0183 ns | 0.0048 ns |      - |         - |
| PopulateAndClear16_RefTypeString          |  5.0888 ns | 0.8961 ns | 0.2327 ns |      - |         - |
