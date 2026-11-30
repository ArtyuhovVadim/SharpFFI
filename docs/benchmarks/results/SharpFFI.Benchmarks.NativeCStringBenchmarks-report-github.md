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
| Method                              | Length | Mean     | Error     | StdDev   | Gen0   | Allocated |
|------------------------------------ |------- |---------:|----------:|---------:|-------:|----------:|
| **NativeUtf8_FromString_AndDispose**    | **16**     | **46.31 ns** |  **4.143 ns** | **1.076 ns** | **0.0019** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 16     | 41.47 ns |  1.299 ns | 0.201 ns | 0.0017 |      32 B |
| NativeUtf16_FromString_AndDispose   | 16     | 40.25 ns |  0.534 ns | 0.139 ns | 0.0019 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 16     | 43.32 ns |  3.401 ns | 0.526 ns | 0.0018 |      32 B |
| **NativeUtf8_FromString_AndDispose**    | **128**    | **53.96 ns** |  **1.487 ns** | **0.386 ns** | **0.0019** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 128    | 40.19 ns |  0.532 ns | 0.082 ns | 0.0019 |      32 B |
| NativeUtf16_FromString_AndDispose   | 128    | 45.27 ns |  1.270 ns | 0.196 ns | 0.0019 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 128    | 45.47 ns |  2.402 ns | 0.624 ns | 0.0019 |      32 B |
| **NativeUtf8_FromString_AndDispose**    | **2048**   | **97.85 ns** | **14.113 ns** | **3.665 ns** | **0.0015** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 2048   | 60.15 ns |  7.782 ns | 2.021 ns | 0.0018 |      32 B |
| NativeUtf16_FromString_AndDispose   | 2048   | 80.66 ns |  2.195 ns | 0.340 ns | 0.0018 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 2048   | 43.83 ns |  0.367 ns | 0.057 ns | 0.0018 |      32 B |
