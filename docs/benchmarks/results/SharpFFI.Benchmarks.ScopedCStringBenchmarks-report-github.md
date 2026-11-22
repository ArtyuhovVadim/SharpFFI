```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Runtime=.NET 10.0  IterationCount=6  IterationTime=250ms  
WarmupCount=4  

```
| Method                              | Job       | Toolchain | Length | Charset      | Mean       | Error      | StdDev     | Ratio | RatioSD | Allocated | Alloc Ratio |
|------------------------------------ |---------- |---------- |------- |------------- |-----------:|-----------:|-----------:|------:|--------:|----------:|------------:|
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **Ascii**        |   **5.788 ns** |  **0.2929 ns** |  **0.0761 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   6.053 ns |  0.1814 ns |  0.0647 ns |  1.05 |    0.02 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   3.105 ns |  0.0218 ns |  0.0078 ns |  1.00 |    0.00 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.134 ns |  0.1112 ns |  0.0396 ns |  1.01 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  22.919 ns |  0.3278 ns |  0.0851 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  23.365 ns |  0.0730 ns |  0.0189 ns |  1.02 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   3.478 ns |  0.0531 ns |  0.0138 ns |  1.00 |    0.01 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.467 ns |  0.0712 ns |  0.0185 ns |  1.00 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  21.800 ns |  0.7726 ns |  0.2755 ns |  1.00 |    0.02 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  22.791 ns |  0.3002 ns |  0.0780 ns |  1.05 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **MixedUnicode** |  **12.850 ns** |  **0.3990 ns** |  **0.1423 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  12.740 ns |  0.4850 ns |  0.1729 ns |  0.99 |    0.02 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.122 ns |  0.0422 ns |  0.0110 ns |  1.00 |    0.00 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   3.164 ns |  0.0515 ns |  0.0184 ns |  1.01 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  30.735 ns |  0.3486 ns |  0.0905 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  30.947 ns |  0.9896 ns |  0.3529 ns |  1.01 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.522 ns |  0.0952 ns |  0.0340 ns |  1.00 |    0.01 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   3.503 ns |  0.0545 ns |  0.0142 ns |  0.99 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  22.005 ns |  0.1610 ns |  0.0418 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  25.808 ns |  0.9009 ns |  0.3213 ns |  1.17 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **Ascii**        |   **9.140 ns** |  **0.1260 ns** |  **0.0327 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  12.282 ns |  0.1405 ns |  0.0501 ns |  1.34 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   6.717 ns |  0.0194 ns |  0.0069 ns |  1.00 |    0.00 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   3.548 ns |  0.0535 ns |  0.0191 ns |  0.53 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  26.738 ns |  0.0846 ns |  0.0220 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  27.452 ns |  0.1407 ns |  0.0365 ns |  1.03 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   4.495 ns |  0.1072 ns |  0.0278 ns |  1.00 |    0.01 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   4.536 ns |  0.1633 ns |  0.0582 ns |  1.01 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  24.175 ns |  0.2169 ns |  0.0774 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  24.617 ns |  0.3211 ns |  0.0834 ns |  1.02 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **MixedUnicode** |  **79.976 ns** |  **1.9040 ns** |  **0.6790 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  77.565 ns |  0.7652 ns |  0.2729 ns |  0.97 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   4.104 ns |  0.0562 ns |  0.0200 ns |  1.00 |    0.01 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   5.762 ns |  0.0249 ns |  0.0089 ns |  1.40 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  80.992 ns |  0.8176 ns |  0.2916 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  76.172 ns |  0.2921 ns |  0.0758 ns |  0.94 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   4.479 ns |  0.0720 ns |  0.0187 ns |  1.00 |    0.01 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   5.065 ns |  0.1668 ns |  0.0595 ns |  1.13 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  23.806 ns |  0.8373 ns |  0.2986 ns |  1.00 |    0.02 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  23.668 ns |  0.3535 ns |  0.0918 ns |  0.99 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **Ascii**        |  **55.942 ns** |  **0.2417 ns** |  **0.0628 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  59.373 ns |  0.6212 ns |  0.2215 ns |  1.06 |    0.00 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  35.120 ns |  1.3235 ns |  0.4720 ns |  1.00 |    0.02 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  36.583 ns |  0.6671 ns |  0.2379 ns |  1.04 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  33.484 ns |  1.1885 ns |  0.4238 ns |  1.00 |    0.02 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  33.845 ns |  0.4595 ns |  0.1193 ns |  1.01 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  43.852 ns |  2.1695 ns |  0.7737 ns |  1.00 |    0.02 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  43.141 ns |  1.1371 ns |  0.4055 ns |  0.98 |    0.02 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  34.595 ns |  1.3894 ns |  0.4955 ns |  1.00 |    0.02 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  36.581 ns |  0.3643 ns |  0.1299 ns |  1.06 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **MixedUnicode** | **761.377 ns** |  **5.0206 ns** |  **1.7904 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 778.247 ns | 35.1021 ns | 12.5178 ns |  1.02 |    0.02 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  43.716 ns |  0.3987 ns |  0.1035 ns |  1.00 |    0.00 |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  43.357 ns |  1.9315 ns |  0.6888 ns |  0.99 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode | 593.629 ns | 14.6439 ns |  3.8030 ns |  1.00 |    0.01 |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 601.617 ns | 26.4026 ns |  9.4154 ns |  1.01 |    0.02 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  42.632 ns |  1.5359 ns |  0.5477 ns |  1.00 |    0.02 |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  46.076 ns |  0.9609 ns |  0.3427 ns |  1.08 |    0.01 |         - |          NA |
|                                     |           |           |        |              |            |            |            |       |         |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  34.426 ns |  0.7544 ns |  0.2690 ns |  1.00 |    0.01 |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  36.026 ns |  0.1127 ns |  0.0293 ns |  1.05 |    0.01 |         - |          NA |
