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
| Method                              | Length | Charset      | Mean       | Error      | StdDev    | Allocated |
|------------------------------------ |------- |------------- |-----------:|-----------:|----------:|----------:|
| **Utf8Scoped_FromString_StackBuffer**   | **16**     | **Ascii**        |   **5.768 ns** |  **0.0490 ns** | **0.0076 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 16     | Ascii        |   3.118 ns |  0.0297 ns | 0.0077 ns |         - |
| Baseline_Marshal_Utf8               | 16     | Ascii        |  23.714 ns |  0.8940 ns | 0.2322 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 16     | Ascii        |   3.599 ns |  0.2089 ns | 0.0542 ns |         - |
| Baseline_Marshal_Utf16              | 16     | Ascii        |  21.759 ns |  0.3254 ns | 0.0504 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **16**     | **MixedUnicode** |  **13.238 ns** |  **0.1694 ns** | **0.0262 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 16     | MixedUnicode |   3.204 ns |  0.0092 ns | 0.0014 ns |         - |
| Baseline_Marshal_Utf8               | 16     | MixedUnicode |  32.723 ns |  4.1935 ns | 1.0890 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 16     | MixedUnicode |   3.506 ns |  0.3369 ns | 0.0521 ns |         - |
| Baseline_Marshal_Utf16              | 16     | MixedUnicode |  23.154 ns |  2.6380 ns | 0.6851 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **96**     | **Ascii**        |   **9.394 ns** |  **0.7916 ns** | **0.1225 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 96     | Ascii        |   3.629 ns |  0.1962 ns | 0.0509 ns |         - |
| Baseline_Marshal_Utf8               | 96     | Ascii        |  27.527 ns |  0.7172 ns | 0.1110 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 96     | Ascii        |   4.470 ns |  0.0296 ns | 0.0046 ns |         - |
| Baseline_Marshal_Utf16              | 96     | Ascii        |  23.832 ns |  3.5785 ns | 0.9293 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **96**     | **MixedUnicode** |  **75.903 ns** |  **0.2521 ns** | **0.0655 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 96     | MixedUnicode |   4.057 ns |  0.0281 ns | 0.0044 ns |         - |
| Baseline_Marshal_Utf8               | 96     | MixedUnicode |  76.101 ns |  0.5092 ns | 0.0788 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 96     | MixedUnicode |   4.536 ns |  0.0365 ns | 0.0056 ns |         - |
| Baseline_Marshal_Utf16              | 96     | MixedUnicode |  22.979 ns |  0.1288 ns | 0.0334 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **1024**   | **Ascii**        |  **60.995 ns** |  **2.1218 ns** | **0.5510 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 1024   | Ascii        |  36.624 ns |  2.5727 ns | 0.6681 ns |         - |
| Baseline_Marshal_Utf8               | 1024   | Ascii        |  34.486 ns |  0.5873 ns | 0.0909 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 1024   | Ascii        |  44.646 ns |  0.3252 ns | 0.0844 ns |         - |
| Baseline_Marshal_Utf16              | 1024   | Ascii        |  36.999 ns |  1.7540 ns | 0.4555 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **1024**   | **MixedUnicode** | **800.547 ns** | **29.1523 ns** | **7.5707 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 1024   | MixedUnicode |  44.340 ns |  0.1810 ns | 0.0470 ns |         - |
| Baseline_Marshal_Utf8               | 1024   | MixedUnicode | 606.369 ns |  8.5818 ns | 1.3280 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 1024   | MixedUnicode |  46.877 ns |  0.3206 ns | 0.0496 ns |         - |
| Baseline_Marshal_Utf16              | 1024   | MixedUnicode |  36.574 ns |  2.0602 ns | 0.5350 ns |         - |
