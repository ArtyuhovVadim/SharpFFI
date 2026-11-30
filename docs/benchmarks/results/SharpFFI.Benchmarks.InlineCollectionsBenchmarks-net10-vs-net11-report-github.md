```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Runtime=.NET 10.0  Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages  IterationCount=5  
IterationTime=200ms  WarmupCount=3  

```
| Method                                    | Job       | Toolchain | Mean       | Error      | StdDev    | Ratio | RatioSD | Code Size | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------ |---------- |---------- |-----------:|-----------:|----------:|------:|--------:|----------:|-------:|----------:|------------:|
| Init_EmptyDefault_Cap64                   | .NET 10.0 | .NET 10.0 |  1.1034 ns |  0.0698 ns | 0.0181 ns |  1.00 |    0.02 |     162 B |      - |         - |          NA |
| Init_EmptyDefault_Cap64                   | .NET 11.0 | .NET 11.0 |  1.1596 ns |  0.0469 ns | 0.0073 ns |  1.05 |    0.02 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Init_CollectionExpr_Cap64                 | .NET 10.0 | .NET 10.0 |  5.4704 ns |  0.6118 ns | 0.1589 ns |  1.00 |    0.04 |     756 B |      - |         - |          NA |
| Init_CollectionExpr_Cap64                 | .NET 11.0 | .NET 11.0 |  4.9147 ns |  0.4064 ns | 0.0629 ns |  0.90 |    0.03 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Init_CollectionExpr_SkipLocalsInit_Cap64  | .NET 10.0 | .NET 10.0 |  5.2242 ns |  0.1803 ns | 0.0468 ns |  1.00 |    0.01 |     729 B |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap64  | .NET 11.0 | .NET 11.0 |  5.1836 ns |  0.0310 ns | 0.0048 ns |  0.99 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Init_EmptyDefault_Cap256                  | .NET 10.0 | .NET 10.0 |  6.1951 ns |  1.7628 ns | 0.2728 ns |  1.00 |    0.06 |     164 B |      - |         - |          NA |
| Init_EmptyDefault_Cap256                  | .NET 11.0 | .NET 11.0 |  5.6197 ns |  0.9672 ns | 0.2512 ns |  0.91 |    0.05 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Init_CollectionExpr_Cap256                | .NET 10.0 | .NET 10.0 | 15.5952 ns |  0.5092 ns | 0.0788 ns |  1.00 |    0.01 |   1,099 B |      - |         - |          NA |
| Init_CollectionExpr_Cap256                | .NET 11.0 | .NET 11.0 | 14.7449 ns |  0.1438 ns | 0.0223 ns |  0.95 |    0.00 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | .NET 10.0 | .NET 10.0 | 15.3442 ns |  0.6040 ns | 0.1569 ns |  1.00 |    0.01 |   1,099 B |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | .NET 11.0 | .NET 11.0 | 16.5074 ns |  0.3902 ns | 0.0604 ns |  1.08 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Append64_InlineList                       | .NET 10.0 | .NET 10.0 | 25.1555 ns |  1.1995 ns | 0.3115 ns |  1.00 |    0.02 |     789 B |      - |         - |          NA |
| Append64_InlineList                       | .NET 11.0 | .NET 11.0 | 24.5746 ns |  2.8505 ns | 0.7403 ns |  0.98 |    0.03 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Append64_InlineListView                   | .NET 10.0 | .NET 10.0 | 26.3496 ns |  1.1020 ns | 0.2862 ns |  1.00 |    0.01 |     801 B |      - |         - |          NA |
| Append64_InlineListView                   | .NET 11.0 | .NET 11.0 | 25.4421 ns |  3.8633 ns | 1.0033 ns |  0.97 |    0.04 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Append64_Baseline_RawSpan                 | .NET 10.0 | .NET 10.0 | 18.9070 ns |  2.9456 ns | 0.7650 ns |  1.00 |    0.05 |     187 B |      - |         - |          NA |
| Append64_Baseline_RawSpan                 | .NET 11.0 | .NET 11.0 | 18.6002 ns |  3.0861 ns | 0.8014 ns |  0.99 |    0.05 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Append64_Baseline_ListPreSized            | .NET 10.0 | .NET 10.0 | 25.0821 ns |  0.4588 ns | 0.1192 ns |  1.00 |    0.01 |     230 B |      - |         - |          NA |
| Append64_Baseline_ListPreSized            | .NET 11.0 | .NET 11.0 | 26.5967 ns |  7.7901 ns | 1.2055 ns |  1.06 |    0.04 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Append64_Baseline_ListAllocating          | .NET 10.0 | .NET 10.0 | 59.6492 ns |  2.1290 ns | 0.5529 ns |  1.00 |    0.01 |   1,933 B | 0.0387 |     648 B |        1.00 |
| Append64_Baseline_ListAllocating          | .NET 11.0 | .NET 11.0 | 63.6834 ns | 17.9956 ns | 4.6734 ns |  1.07 |    0.07 |        NA | 0.0387 |     648 B |        1.00 |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Sum64_ForIndexer_InlineList               | .NET 10.0 | .NET 10.0 | 11.0353 ns |  1.9581 ns | 0.5085 ns |  1.00 |    0.06 |      63 B |      - |         - |          NA |
| Sum64_ForIndexer_InlineList               | .NET 11.0 | .NET 11.0 | 12.6160 ns |  2.5739 ns | 0.3983 ns |  1.15 |    0.06 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Sum64_Foreach_InlineList                  | .NET 10.0 | .NET 10.0 |  9.5806 ns |  0.7970 ns | 0.1233 ns |  1.00 |    0.02 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineList                  | .NET 11.0 | .NET 11.0 | 10.4284 ns |  2.6486 ns | 0.6878 ns |  1.09 |    0.07 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Sum64_ForIndexer_InlineListView           | .NET 10.0 | .NET 10.0 | 11.4164 ns |  0.4193 ns | 0.1089 ns |  1.00 |    0.01 |      92 B |      - |         - |          NA |
| Sum64_ForIndexer_InlineListView           | .NET 11.0 | .NET 11.0 | 12.1300 ns |  0.5827 ns | 0.0902 ns |  1.06 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Sum64_Foreach_InlineListView              | .NET 10.0 | .NET 10.0 | 10.4325 ns |  0.6647 ns | 0.1029 ns |  1.00 |    0.01 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineListView              | .NET 11.0 | .NET 11.0 | 10.9635 ns |  2.6358 ns | 0.6845 ns |  1.05 |    0.06 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Pass_ByValue_Cap64                        | .NET 10.0 | .NET 10.0 |  2.3906 ns |  0.0471 ns | 0.0122 ns |  1.00 |    0.01 |     633 B |      - |         - |          NA |
| Pass_ByValue_Cap64                        | .NET 11.0 | .NET 11.0 |  5.1610 ns |  0.5704 ns | 0.1481 ns |  2.16 |    0.06 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Pass_ByIn_Cap64                           | .NET 10.0 | .NET 10.0 |  0.2111 ns |  0.0364 ns | 0.0056 ns |  1.00 |    0.03 |      57 B |      - |         - |          NA |
| Pass_ByIn_Cap64                           | .NET 11.0 | .NET 11.0 |  0.2378 ns |  0.0616 ns | 0.0095 ns |  1.13 |    0.05 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| Pass_ByView_Cap64                         | .NET 10.0 | .NET 10.0 |  1.1528 ns |  0.0682 ns | 0.0105 ns |  1.00 |    0.01 |     159 B |      - |         - |          NA |
| Pass_ByView_Cap64                         | .NET 11.0 | .NET 11.0 |  1.2499 ns |  0.1241 ns | 0.0322 ns |  1.08 |    0.03 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| InsertAt0_NoOverlap_InlineList            | .NET 10.0 | .NET 10.0 |  6.8169 ns |  0.0295 ns | 0.0077 ns |  1.00 |    0.00 |     775 B |      - |         - |          NA |
| InsertAt0_NoOverlap_InlineList            | .NET 11.0 | .NET 11.0 |  7.2182 ns |  1.2562 ns | 0.3262 ns |  1.06 |    0.04 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| InsertAt0_Overlap_InlineList              | .NET 10.0 | .NET 10.0 |  9.2929 ns |  0.0624 ns | 0.0162 ns |  1.00 |    0.00 |     927 B |      - |         - |          NA |
| InsertAt0_Overlap_InlineList              | .NET 11.0 | .NET 11.0 | 12.8207 ns |  0.4949 ns | 0.0766 ns |  1.38 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| InsertAt0_Overlap_InlineListView          | .NET 10.0 | .NET 10.0 | 10.4323 ns |  2.0276 ns | 0.5266 ns |  1.00 |    0.06 |   1,766 B |      - |         - |          NA |
| InsertAt0_Overlap_InlineListView          | .NET 11.0 | .NET 11.0 | 10.1642 ns |  1.3438 ns | 0.2080 ns |  0.98 |    0.05 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| InsertAt0_OverlapTail_InlineListView_Pool | .NET 10.0 | .NET 10.0 | 13.3850 ns |  0.4662 ns | 0.0721 ns |  1.00 |    0.01 |   4,311 B |      - |         - |          NA |
| InsertAt0_OverlapTail_InlineListView_Pool | .NET 11.0 | .NET 11.0 | 14.6655 ns |  0.0880 ns | 0.0136 ns |  1.10 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| RemoveAt0_InlineList                      | .NET 10.0 | .NET 10.0 |  4.9978 ns |  0.0305 ns | 0.0047 ns |  1.00 |    0.00 |     643 B |      - |         - |          NA |
| RemoveAt0_InlineList                      | .NET 11.0 | .NET 11.0 |  5.3131 ns |  0.2107 ns | 0.0547 ns |  1.06 |    0.01 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| RemoveSwap0_InlineList                    | .NET 10.0 | .NET 10.0 |  0.8242 ns |  0.0050 ns | 0.0008 ns |  1.00 |    0.00 |     105 B |      - |         - |          NA |
| RemoveSwap0_InlineList                    | .NET 11.0 | .NET 11.0 |  0.8942 ns |  0.0976 ns | 0.0254 ns |  1.08 |    0.03 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| PopulateAndClear16_BlittableInt64         | .NET 10.0 | .NET 10.0 |  2.6186 ns |  0.0298 ns | 0.0046 ns |  1.00 |    0.00 |     671 B |      - |         - |          NA |
| PopulateAndClear16_BlittableInt64         | .NET 11.0 | .NET 11.0 |  2.8035 ns |  0.3098 ns | 0.0479 ns |  1.07 |    0.02 |        NA |      - |         - |          NA |
|                                           |           |           |            |            |           |       |         |           |        |           |             |
| PopulateAndClear16_RefTypeString          | .NET 10.0 | .NET 10.0 |  4.9510 ns |  0.0558 ns | 0.0086 ns |  1.00 |    0.00 |     417 B |      - |         - |          NA |
| PopulateAndClear16_RefTypeString          | .NET 11.0 | .NET 11.0 |  5.4797 ns |  0.6624 ns | 0.1720 ns |  1.11 |    0.03 |        NA |      - |         - |          NA |
