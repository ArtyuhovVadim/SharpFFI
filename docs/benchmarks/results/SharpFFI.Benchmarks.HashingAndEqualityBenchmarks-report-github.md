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
| Method                                         | ByteLength | Mean        | Error      | StdDev    | Allocated |
|----------------------------------------------- |----------- |------------:|-----------:|----------:|----------:|
| **NativeUtf8_GetHashCode**                         | **3**          |   **1.3894 ns** |  **0.0722 ns** | **0.0112 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 3          |   3.2463 ns |  0.0581 ns | 0.0090 ns |         - |
| Baseline_ManagedString_GetHashCode             | 3          |   1.6594 ns |  0.0931 ns | 0.0242 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 3          |   0.4593 ns |  0.0197 ns | 0.0030 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 3          |   3.1669 ns |  0.2785 ns | 0.0723 ns |         - |
| **NativeUtf8_GetHashCode**                         | **6**          |   **1.5101 ns** |  **0.2052 ns** | **0.0317 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 6          |   3.7163 ns |  0.1741 ns | 0.0452 ns |         - |
| Baseline_ManagedString_GetHashCode             | 6          |   2.8264 ns |  0.4929 ns | 0.1280 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 6          |   0.4023 ns |  0.0136 ns | 0.0035 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 6          |   2.9730 ns |  0.1307 ns | 0.0202 ns |         - |
| **NativeUtf8_GetHashCode**                         | **64**         |   **9.4531 ns** |  **0.1142 ns** | **0.0177 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 64         |  10.0372 ns |  0.0612 ns | 0.0159 ns |         - |
| Baseline_ManagedString_GetHashCode             | 64         |  27.4756 ns |  1.1008 ns | 0.2859 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 64         |   0.3961 ns |  0.0231 ns | 0.0036 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 64         |   4.1788 ns |  0.0411 ns | 0.0064 ns |         - |
| **NativeUtf8_GetHashCode**                         | **1024**       |  **95.5510 ns** | **13.5270 ns** | **3.5129 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 1024       |  98.8185 ns |  4.9535 ns | 1.2864 ns |         - |
| Baseline_ManagedString_GetHashCode             | 1024       | 478.6820 ns | 19.7600 ns | 5.1316 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 1024       |   6.4925 ns |  1.6519 ns | 0.4290 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 1024       |  12.5554 ns |  0.3542 ns | 0.0548 ns |         - |
