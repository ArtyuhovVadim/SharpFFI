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
| Method                                         | Job       | Toolchain | ByteLength | Mean        | Error      | StdDev    | Ratio | RatioSD | Allocated | Alloc Ratio |
|----------------------------------------------- |---------- |---------- |----------- |------------:|-----------:|----------:|------:|--------:|----------:|------------:|
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **3**          |   **2.2291 ns** |  **0.0114 ns** | **0.0030 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 3          |   2.1546 ns |  0.0497 ns | 0.0177 ns |  0.97 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 3          |   3.5134 ns |  0.0560 ns | 0.0200 ns |  1.00 |    0.01 |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 3          |   3.6328 ns |  0.0137 ns | 0.0049 ns |  1.03 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 3          |   1.7992 ns |  0.0312 ns | 0.0111 ns |  1.00 |    0.01 |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 3          |   1.6210 ns |  0.0354 ns | 0.0126 ns |  0.90 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 3          |   0.4671 ns |  0.0235 ns | 0.0084 ns |  1.00 |    0.02 |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 3          |   0.4555 ns |  0.0316 ns | 0.0113 ns |  0.98 |    0.03 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 3          |   3.4498 ns |  0.0250 ns | 0.0065 ns |  1.00 |    0.00 |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 3          |   3.2936 ns |  0.0579 ns | 0.0150 ns |  0.95 |    0.00 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **6**          |   **2.3028 ns** |  **0.0499 ns** | **0.0130 ns** |  **1.00** |    **0.01** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 6          |   2.2447 ns |  0.0527 ns | 0.0188 ns |  0.97 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 6          |   3.2972 ns |  0.0221 ns | 0.0057 ns |  1.00 |    0.00 |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 6          |   3.2789 ns |  0.1331 ns | 0.0475 ns |  0.99 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 6          |   2.7147 ns |  0.1120 ns | 0.0399 ns |  1.00 |    0.02 |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 6          |   2.7083 ns |  0.0920 ns | 0.0328 ns |  1.00 |    0.02 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 6          |   0.3734 ns |  0.0485 ns | 0.0173 ns |  1.00 |    0.06 |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 6          |   0.3534 ns |  0.0193 ns | 0.0050 ns |  0.95 |    0.04 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 6          |   3.3626 ns |  0.0070 ns | 0.0018 ns |  1.00 |    0.00 |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 6          |   3.0893 ns |  0.1101 ns | 0.0393 ns |  0.92 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **64**         |   **9.4518 ns** |  **0.0290 ns** | **0.0075 ns** |  **1.00** |    **0.00** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 64         |   9.7479 ns |  0.0693 ns | 0.0247 ns |  1.03 |    0.00 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 64         |   9.9615 ns |  0.1047 ns | 0.0272 ns |  1.00 |    0.00 |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 64         |  10.0409 ns |  0.1542 ns | 0.0550 ns |  1.01 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 64         |  26.6497 ns |  0.0841 ns | 0.0300 ns |  1.00 |    0.00 |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 64         |  27.0049 ns |  0.7740 ns | 0.2760 ns |  1.01 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 64         |   0.4714 ns |  0.0199 ns | 0.0071 ns |  1.00 |    0.02 |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 64         |   0.3942 ns |  0.0038 ns | 0.0010 ns |  0.84 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 64         |   4.3986 ns |  0.3331 ns | 0.1188 ns |  1.00 |    0.04 |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 64         |   3.9627 ns |  0.1715 ns | 0.0611 ns |  0.90 |    0.03 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **1024**       |  **80.8133 ns** |  **2.8986 ns** | **1.0337 ns** |  **1.00** |    **0.02** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 1024       |  92.1495 ns |  2.8132 ns | 1.0032 ns |  1.14 |    0.02 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 1024       |  83.8674 ns |  2.0303 ns | 0.7240 ns |  1.00 |    0.01 |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 1024       |  95.3437 ns |  1.1796 ns | 0.4207 ns |  1.14 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 1024       | 469.6449 ns | 12.6544 ns | 4.5127 ns |  1.00 |    0.01 |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 1024       | 465.5801 ns |  2.3141 ns | 0.8252 ns |  0.99 |    0.01 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 1024       |   7.8731 ns |  0.0097 ns | 0.0025 ns |  1.00 |    0.00 |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 1024       |   6.2991 ns |  0.0147 ns | 0.0053 ns |  0.80 |    0.00 |         - |          NA |
|                                                |           |           |            |             |            |           |       |         |           |             |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 1024       |  13.0490 ns |  0.1984 ns | 0.0515 ns |  1.00 |    0.01 |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 1024       |  13.2161 ns |  0.1032 ns | 0.0268 ns |  1.01 |    0.00 |         - |          NA |
