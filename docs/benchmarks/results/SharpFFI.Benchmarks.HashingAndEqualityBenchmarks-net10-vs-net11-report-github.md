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
| Method                                         | Job       | Toolchain | ByteLength | Mean        | Error      | StdDev    | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|----------------------------------------------- |---------- |---------- |----------- |------------:|-----------:|----------:|------:|--------:|----------:|----------:|------------:|
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **3**          |   **1.6414 ns** |  **0.1626 ns** | **0.0422 ns** |  **1.00** |    **0.03** |     **276 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 3          |   1.5589 ns |  0.1446 ns | 0.0224 ns |  0.95 |    0.03 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 3          |   4.0466 ns |  0.3094 ns | 0.0479 ns |  1.00 |    0.01 |     972 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 3          |   3.4890 ns |  0.2896 ns | 0.0448 ns |  0.86 |    0.01 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 3          |   1.9042 ns |  0.1483 ns | 0.0230 ns |  1.00 |    0.02 |     304 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 3          |   1.8248 ns |  0.3901 ns | 0.1013 ns |  0.96 |    0.05 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 3          |   0.5394 ns |  0.0192 ns | 0.0030 ns |  1.00 |    0.01 |     435 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 3          |   0.5553 ns |  0.1562 ns | 0.0406 ns |  1.03 |    0.07 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 3          |   4.2864 ns |  0.2246 ns | 0.0583 ns |  1.00 |    0.02 |   1,139 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 3          |   3.9709 ns |  0.4929 ns | 0.1280 ns |  0.93 |    0.03 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **6**          |   **1.7596 ns** |  **0.2023 ns** | **0.0525 ns** |  **1.00** |    **0.04** |     **311 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 6          |   1.5258 ns |  0.1410 ns | 0.0218 ns |  0.87 |    0.03 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 6          |   3.5482 ns |  0.1635 ns | 0.0425 ns |  1.00 |    0.02 |     955 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 6          |   3.5486 ns |  0.8574 ns | 0.2227 ns |  1.00 |    0.06 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 6          |   2.8838 ns |  0.4179 ns | 0.0647 ns |  1.00 |    0.03 |     287 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 6          |   2.8096 ns |  0.2682 ns | 0.0415 ns |  0.97 |    0.02 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 6          |   0.4145 ns |  0.0532 ns | 0.0082 ns |  1.00 |    0.03 |     435 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 6          |   0.4223 ns |  0.0881 ns | 0.0229 ns |  1.02 |    0.05 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 6          |   3.6823 ns |  0.4064 ns | 0.1055 ns |  1.00 |    0.04 |   1,117 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 6          |   3.1368 ns |  0.1136 ns | 0.0176 ns |  0.85 |    0.02 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **64**         |  **10.0546 ns** |  **0.6342 ns** | **0.0981 ns** |  **1.00** |    **0.01** |     **871 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 64         |  10.1836 ns |  1.6063 ns | 0.4172 ns |  1.01 |    0.04 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 64         |  11.1838 ns |  1.5970 ns | 0.4147 ns |  1.00 |    0.05 |   1,537 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 64         |  10.4477 ns |  1.0162 ns | 0.2639 ns |  0.94 |    0.04 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 64         |  27.2725 ns |  1.2933 ns | 0.2001 ns |  1.00 |    0.01 |     296 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 64         |  27.9852 ns |  2.8004 ns | 0.4334 ns |  1.03 |    0.02 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 64         |   0.5327 ns |  0.1371 ns | 0.0356 ns |  1.00 |    0.08 |     444 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 64         |   0.4394 ns |  0.0940 ns | 0.0244 ns |  0.83 |    0.06 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 64         |   5.0360 ns |  1.2450 ns | 0.1927 ns |  1.00 |    0.05 |   1,148 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 64         |   4.4459 ns |  0.7427 ns | 0.1929 ns |  0.88 |    0.05 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **1024**       |  **80.7646 ns** |  **0.4162 ns** | **0.0644 ns** |  **1.00** |    **0.00** |     **871 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 1024       |  93.9311 ns |  9.3161 ns | 1.4417 ns |  1.16 |    0.02 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 1024       |  87.1406 ns |  5.6680 ns | 1.4720 ns |  1.00 |    0.02 |   1,530 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 1024       | 100.6908 ns | 16.5118 ns | 4.2881 ns |  1.16 |    0.05 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 1024       | 475.7528 ns |  9.4608 ns | 1.4641 ns |  1.00 |    0.00 |     296 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 1024       | 467.0355 ns | 19.7838 ns | 3.0616 ns |  0.98 |    0.01 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 1024       |   7.9193 ns |  1.2025 ns | 0.1861 ns |  1.00 |    0.03 |     483 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 1024       |   6.5771 ns |  0.3575 ns | 0.0928 ns |  0.83 |    0.02 |        NA |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 1024       |  14.2236 ns |  3.5586 ns | 0.9241 ns |  1.00 |    0.08 |   1,181 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 1024       |  12.7267 ns |  2.5223 ns | 0.3903 ns |  0.90 |    0.06 |        NA |         - |          NA |
