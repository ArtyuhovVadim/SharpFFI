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
| Method                              | Job       | Toolchain | Length | Mean     | Error    | StdDev   | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------------ |---------- |---------- |------- |---------:|---------:|---------:|------:|--------:|-------:|----------:|------------:|
| **NativeUtf8_FromString_AndDispose**    | **.NET 10.0** | **.NET 10.0** | **16**     | **46.34 ns** | **0.795 ns** | **0.207 ns** |  **1.00** |    **0.01** | **0.0019** |      **32 B** |        **1.00** |
| NativeUtf8_FromString_AndDispose    | .NET 11.0 | .NET 11.0 | 16     | 44.35 ns | 0.210 ns | 0.075 ns |  0.96 |    0.00 | 0.0019 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 10.0 | .NET 10.0 | 16     | 41.00 ns | 0.833 ns | 0.297 ns |  1.00 |    0.01 | 0.0019 |      32 B |        1.00 |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 11.0 | .NET 11.0 | 16     | 37.75 ns | 0.427 ns | 0.111 ns |  0.92 |    0.01 | 0.0019 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf16_FromString_AndDispose   | .NET 10.0 | .NET 10.0 | 16     | 40.64 ns | 1.610 ns | 0.574 ns |  1.00 |    0.02 | 0.0018 |      32 B |        1.00 |
| NativeUtf16_FromString_AndDispose   | .NET 11.0 | .NET 11.0 | 16     | 40.93 ns | 0.774 ns | 0.276 ns |  1.01 |    0.01 | 0.0018 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| TruncationOverhead_WithEmbeddedNull | .NET 10.0 | .NET 10.0 | 16     | 45.63 ns | 0.919 ns | 0.239 ns |  1.00 |    0.01 | 0.0019 |      32 B |        1.00 |
| TruncationOverhead_WithEmbeddedNull | .NET 11.0 | .NET 11.0 | 16     | 44.02 ns | 1.756 ns | 0.626 ns |  0.96 |    0.01 | 0.0018 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| **NativeUtf8_FromString_AndDispose**    | **.NET 10.0** | **.NET 10.0** | **128**    | **52.43 ns** | **1.975 ns** | **0.704 ns** |  **1.00** |    **0.02** | **0.0017** |      **32 B** |        **1.00** |
| NativeUtf8_FromString_AndDispose    | .NET 11.0 | .NET 11.0 | 128    | 51.74 ns | 0.587 ns | 0.152 ns |  0.99 |    0.01 | 0.0019 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 10.0 | .NET 10.0 | 128    | 40.80 ns | 0.631 ns | 0.225 ns |  1.00 |    0.01 | 0.0018 |      32 B |        1.00 |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 11.0 | .NET 11.0 | 128    | 41.59 ns | 0.938 ns | 0.334 ns |  1.02 |    0.01 | 0.0019 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf16_FromString_AndDispose   | .NET 10.0 | .NET 10.0 | 128    | 45.74 ns | 0.221 ns | 0.057 ns |  1.00 |    0.00 | 0.0019 |      32 B |        1.00 |
| NativeUtf16_FromString_AndDispose   | .NET 11.0 | .NET 11.0 | 128    | 44.32 ns | 0.911 ns | 0.325 ns |  0.97 |    0.01 | 0.0019 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| TruncationOverhead_WithEmbeddedNull | .NET 10.0 | .NET 10.0 | 128    | 44.94 ns | 0.406 ns | 0.106 ns |  1.00 |    0.00 | 0.0018 |      32 B |        1.00 |
| TruncationOverhead_WithEmbeddedNull | .NET 11.0 | .NET 11.0 | 128    | 43.53 ns | 1.833 ns | 0.654 ns |  0.97 |    0.01 | 0.0018 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| **NativeUtf8_FromString_AndDispose**    | **.NET 10.0** | **.NET 10.0** | **2048**   | **97.79 ns** | **0.979 ns** | **0.349 ns** |  **1.00** |    **0.00** | **0.0016** |      **32 B** |        **1.00** |
| NativeUtf8_FromString_AndDispose    | .NET 11.0 | .NET 11.0 | 2048   | 99.53 ns | 2.100 ns | 0.545 ns |  1.02 |    0.01 | 0.0016 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 10.0 | .NET 10.0 | 2048   | 59.44 ns | 2.065 ns | 0.736 ns |  1.00 |    0.02 | 0.0019 |      32 B |        1.00 |
| NativeUtf8_FromUtf8Span_AndDispose  | .NET 11.0 | .NET 11.0 | 2048   | 60.79 ns | 0.379 ns | 0.098 ns |  1.02 |    0.01 | 0.0017 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| NativeUtf16_FromString_AndDispose   | .NET 10.0 | .NET 10.0 | 2048   | 82.37 ns | 0.819 ns | 0.213 ns |  1.00 |    0.00 | 0.0017 |      32 B |        1.00 |
| NativeUtf16_FromString_AndDispose   | .NET 11.0 | .NET 11.0 | 2048   | 79.69 ns | 2.054 ns | 0.732 ns |  0.97 |    0.01 | 0.0016 |      32 B |        1.00 |
|                                     |           |           |        |          |          |          |       |         |        |           |             |
| TruncationOverhead_WithEmbeddedNull | .NET 10.0 | .NET 10.0 | 2048   | 45.83 ns | 1.037 ns | 0.269 ns |  1.00 |    0.01 | 0.0019 |      32 B |        1.00 |
| TruncationOverhead_WithEmbeddedNull | .NET 11.0 | .NET 11.0 | 2048   | 43.69 ns | 0.704 ns | 0.183 ns |  0.95 |    0.01 | 0.0018 |      32 B |        1.00 |
