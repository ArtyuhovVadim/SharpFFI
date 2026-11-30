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
| Method                              | Job       | Toolchain | Length | Charset      | Mean       | Error       | StdDev     | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|------------------------------------ |---------- |---------- |------- |------------- |-----------:|------------:|-----------:|------:|--------:|----------:|----------:|------------:|
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **Ascii**        |   **6.192 ns** |   **0.8053 ns** |  **0.2091 ns** |  **1.00** |    **0.04** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   9.463 ns |   1.0684 ns |  0.2775 ns |  1.53 |    0.06 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   4.462 ns |   1.0826 ns |  0.2812 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.731 ns |   0.6530 ns |  0.1696 ns |  0.84 |    0.06 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  22.963 ns |   0.2691 ns |  0.0416 ns |  1.00 |    0.00 |   2,790 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  23.372 ns |   0.2740 ns |  0.0424 ns |  1.02 |    0.00 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   3.794 ns |   0.2742 ns |  0.0712 ns |  1.00 |    0.02 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.694 ns |   0.2630 ns |  0.0407 ns |  0.97 |    0.02 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  24.029 ns |   3.8845 ns |  1.0088 ns |  1.00 |    0.05 |     840 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  27.415 ns |   7.0808 ns |  1.8389 ns |  1.14 |    0.08 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **MixedUnicode** |  **14.231 ns** |   **1.8667 ns** |  **0.2889 ns** |  **1.00** |    **0.03** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  13.292 ns |   1.4234 ns |  0.3697 ns |  0.93 |    0.03 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.289 ns |   0.3783 ns |  0.0585 ns |  1.00 |    0.02 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   7.007 ns |   0.3436 ns |  0.0532 ns |  2.13 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  31.666 ns |   4.8886 ns |  1.2696 ns |  1.00 |    0.05 |   2,796 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  31.416 ns |   4.3004 ns |  0.6655 ns |  0.99 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.851 ns |   0.6627 ns |  0.1721 ns |  1.00 |    0.06 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   3.995 ns |   1.2272 ns |  0.3187 ns |  1.04 |    0.09 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  24.836 ns |   2.6705 ns |  0.6935 ns |  1.00 |    0.04 |     840 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  23.626 ns |   7.2915 ns |  1.8936 ns |  0.95 |    0.07 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **Ascii**        |   **9.854 ns** |   **2.5114 ns** |  **0.3886 ns** |  **1.00** |    **0.05** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   9.109 ns |   0.5229 ns |  0.0809 ns |  0.93 |    0.03 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   3.807 ns |   0.4820 ns |  0.1252 ns |  1.00 |    0.04 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   3.991 ns |   1.3629 ns |  0.2109 ns |  1.05 |    0.06 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  26.545 ns |   3.4558 ns |  0.8975 ns |  1.00 |    0.04 |   2,964 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  28.497 ns |   2.2624 ns |  0.5875 ns |  1.07 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   4.806 ns |   0.1093 ns |  0.0284 ns |  1.00 |    0.01 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   5.846 ns |   0.8872 ns |  0.2304 ns |  1.22 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  26.541 ns |   2.7128 ns |  0.7045 ns |  1.00 |    0.03 |     853 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  26.310 ns |   6.2348 ns |  1.6192 ns |  0.99 |    0.06 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **MixedUnicode** |  **80.942 ns** |   **4.7683 ns** |  **0.7379 ns** |  **1.00** |    **0.01** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  80.619 ns |   8.0851 ns |  2.0997 ns |  1.00 |    0.03 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   4.396 ns |   0.2693 ns |  0.0417 ns |  1.00 |    0.01 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   4.849 ns |   0.3368 ns |  0.0875 ns |  1.10 |    0.02 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  80.432 ns |   0.7580 ns |  0.1173 ns |  1.00 |    0.00 |   2,775 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  81.854 ns |  10.9773 ns |  1.6988 ns |  1.02 |    0.02 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   5.110 ns |   1.9210 ns |  0.2973 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   5.647 ns |   1.3127 ns |  0.3409 ns |  1.11 |    0.09 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  23.939 ns |   2.9124 ns |  0.4507 ns |  1.00 |    0.02 |     853 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  25.469 ns |   1.5143 ns |  0.2343 ns |  1.06 |    0.02 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **Ascii**        |  **61.977 ns** |  **11.0788 ns** |  **2.8771 ns** |  **1.00** |    **0.06** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  61.479 ns |   6.2417 ns |  1.6209 ns |  0.99 |    0.05 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  41.824 ns |  10.4492 ns |  2.7136 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  39.043 ns |  10.1816 ns |  2.6441 ns |  0.94 |    0.08 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  40.305 ns |  11.7532 ns |  3.0523 ns |  1.00 |    0.10 |   2,916 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  33.292 ns |   7.2771 ns |  1.8898 ns |  0.83 |    0.07 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  47.519 ns |  10.6243 ns |  2.7591 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  46.558 ns |   6.0422 ns |  1.5691 ns |  0.98 |    0.06 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  38.026 ns |   6.0692 ns |  1.5762 ns |  1.00 |    0.05 |     842 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  36.587 ns |   3.1419 ns |  0.8159 ns |  0.96 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **MixedUnicode** | **804.818 ns** |  **98.9712 ns** | **25.7025 ns** |  **1.00** |    **0.04** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 807.193 ns | 143.7204 ns | 37.3237 ns |  1.00 |    0.05 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  48.796 ns |   7.2014 ns |  1.8702 ns |  1.00 |    0.05 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  44.190 ns |   4.3098 ns |  0.6670 ns |  0.91 |    0.03 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode | 626.225 ns | 112.9658 ns | 29.3369 ns |  1.00 |    0.06 |   2,745 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 612.654 ns |  33.3528 ns |  5.1614 ns |  0.98 |    0.04 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  44.590 ns |   4.6777 ns |  1.2148 ns |  1.00 |    0.03 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  47.007 ns |   0.2786 ns |  0.0431 ns |  1.05 |    0.03 |        NA |         - |          NA |
|                                     |           |           |        |              |            |             |            |       |         |           |           |             |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  35.913 ns |   6.4499 ns |  1.6750 ns |  1.00 |    0.06 |     842 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  35.635 ns |   3.2504 ns |  0.5030 ns |  0.99 |    0.05 |        NA |         - |          NA |
