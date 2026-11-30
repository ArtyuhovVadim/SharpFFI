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
| Method                         | Length | Mean       | Error     | StdDev    | Median     | Gen0   | Allocated |
|------------------------------- |------- |-----------:|----------:|----------:|-----------:|-------:|----------:|
| **FromString**                     | **16**     |  **7.6825 ns** | **0.0878 ns** | **0.0228 ns** |  **7.6839 ns** | **0.0029** |      **48 B** |
| Baseline_EncodingUtf8_GetBytes | 16     |  6.4679 ns | 0.2733 ns | 0.0423 ns |  6.4648 ns | 0.0024 |      40 B |
| FromUtf8Span                   | 16     |  2.9291 ns | 0.0512 ns | 0.0079 ns |  2.9288 ns | 0.0029 |      48 B |
| FromPointer                    | 16     |  4.0176 ns | 0.0333 ns | 0.0086 ns |  4.0193 ns | 0.0028 |      48 B |
| Create_SpanAction              | 16     |  3.3494 ns | 0.2584 ns | 0.0671 ns |  3.3507 ns | 0.0029 |      48 B |
| Concat_Utf8String              | 16     |  4.5031 ns | 0.0964 ns | 0.0250 ns |  4.5056 ns | 0.0028 |      48 B |
| Baseline_StringConcat          | 16     |  4.1018 ns | 0.1066 ns | 0.0277 ns |  4.1023 ns | 0.0033 |      56 B |
| Span_PropertyAccess            | 16     |  0.0424 ns | 0.0929 ns | 0.0241 ns |  0.0266 ns |      - |         - |
| Pin_Fixed_GetPinnableReference | 16     |  0.5181 ns | 0.0970 ns | 0.0252 ns |  0.5344 ns |      - |         - |
| Equals_SameReference           | 16     |  0.0167 ns | 0.0132 ns | 0.0034 ns |  0.0151 ns |      - |         - |
| Equals_DifferentReference      | 16     |  0.5539 ns | 0.0089 ns | 0.0014 ns |  0.5541 ns |      - |         - |
| GetHashCode_Utf8String         | 16     |  2.3395 ns | 0.3702 ns | 0.0961 ns |  2.3185 ns |      - |         - |
| **FromString**                     | **256**    | **15.8553 ns** | **0.5580 ns** | **0.0864 ns** | **15.8687 ns** | **0.0172** |     **288 B** |
| Baseline_EncodingUtf8_GetBytes | 256    | 18.1455 ns | 3.4503 ns | 0.8960 ns | 17.6199 ns | 0.0167 |     280 B |
| FromUtf8Span                   | 256    |  7.4509 ns | 0.6408 ns | 0.0992 ns |  7.4620 ns | 0.0172 |     288 B |
| FromPointer                    | 256    | 10.5959 ns | 0.3248 ns | 0.0843 ns | 10.5568 ns | 0.0172 |     288 B |
| Create_SpanAction              | 256    |  7.7914 ns | 2.0006 ns | 0.5195 ns |  7.6605 ns | 0.0172 |     288 B |
| Concat_Utf8String              | 256    |  8.9756 ns | 0.2201 ns | 0.0341 ns |  8.9684 ns | 0.0172 |     288 B |
| Baseline_StringConcat          | 256    | 14.3262 ns | 2.8245 ns | 0.4371 ns | 14.5319 ns | 0.0320 |     536 B |
| Span_PropertyAccess            | 256    |  0.0045 ns | 0.0157 ns | 0.0024 ns |  0.0042 ns |      - |         - |
| Pin_Fixed_GetPinnableReference | 256    |  0.4801 ns | 0.1004 ns | 0.0261 ns |  0.4641 ns |      - |         - |
| Equals_SameReference           | 256    |  0.0206 ns | 0.0038 ns | 0.0010 ns |  0.0207 ns |      - |         - |
| Equals_DifferentReference      | 256    |  2.3370 ns | 0.0581 ns | 0.0090 ns |  2.3394 ns |      - |         - |
| GetHashCode_Utf8String         | 256    | 25.5697 ns | 0.7273 ns | 0.1125 ns | 25.6017 ns |      - |         - |
