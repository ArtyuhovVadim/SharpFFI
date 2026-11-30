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
| Method                                | Length | Charset    | Mean        | Error      | StdDev    | Gen0   | Allocated |
|-------------------------------------- |------- |----------- |------------:|-----------:|----------:|-------:|----------:|
| **Foreach_Utf8StringView_RuneEnumerator** | **128**    | **Ascii**      |    **41.93 ns** |   **4.402 ns** |  **1.143 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 128    | Ascii      |    94.24 ns |  12.833 ns |  3.333 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 128    | Ascii      |    42.03 ns |   8.744 ns |  2.271 ns | 0.0166 |     280 B |
| Baseline_ArrayPool_EncodingGetChars   | 128    | Ascii      |    33.66 ns |   0.960 ns |  0.149 ns |      - |         - |
| **Foreach_Utf8StringView_RuneEnumerator** | **128**    | **Cyrillic**   |    **89.83 ns** |   **1.694 ns** |  **0.262 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 128    | Cyrillic   |    96.18 ns |   1.702 ns |  0.442 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 128    | Cyrillic   |   106.14 ns |   4.762 ns |  1.237 ns | 0.0167 |     280 B |
| Baseline_ArrayPool_EncodingGetChars   | 128    | Cyrillic   |    74.52 ns |   0.214 ns |  0.056 ns |      - |         - |
| **Foreach_Utf8StringView_RuneEnumerator** | **128**    | **EmojiHeavy** |    **98.33 ns** |   **0.952 ns** |  **0.247 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 128    | EmojiHeavy |   132.27 ns |  12.851 ns |  1.989 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 128    | EmojiHeavy |   236.36 ns |  32.951 ns |  8.557 ns | 0.0162 |     280 B |
| Baseline_ArrayPool_EncodingGetChars   | 128    | EmojiHeavy |   118.76 ns |  21.859 ns |  5.677 ns |      - |         - |
| **Foreach_Utf8StringView_RuneEnumerator** | **2048**   | **Ascii**      |   **609.82 ns** |  **69.383 ns** | **18.019 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 2048   | Ascii      |   753.54 ns |  19.352 ns |  2.995 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 2048   | Ascii      |   488.12 ns |  27.409 ns |  4.242 ns | 0.2461 |    4120 B |
| Baseline_ArrayPool_EncodingGetChars   | 2048   | Ascii      |   415.49 ns |  12.858 ns |  3.339 ns |      - |         - |
| **Foreach_Utf8StringView_RuneEnumerator** | **2048**   | **Cyrillic**   | **1,449.03 ns** |  **46.348 ns** | **12.036 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 2048   | Cyrillic   | 1,545.87 ns |  17.035 ns |  4.424 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 2048   | Cyrillic   | 1,580.00 ns |  41.904 ns | 10.882 ns | 0.2444 |    4120 B |
| Baseline_ArrayPool_EncodingGetChars   | 2048   | Cyrillic   | 1,095.74 ns |  72.834 ns | 11.271 ns |      - |         - |
| **Foreach_Utf8StringView_RuneEnumerator** | **2048**   | **EmojiHeavy** | **1,579.55 ns** |  **25.668 ns** |  **3.972 ns** |      **-** |         **-** |
| Foreach_Utf8StringView_CharEnumerator | 2048   | EmojiHeavy | 2,172.74 ns |  71.971 ns | 18.691 ns |      - |         - |
| Baseline_ToString_ThenForeachChar     | 2048   | EmojiHeavy | 3,607.27 ns | 112.353 ns | 29.178 ns | 0.2324 |    4120 B |
| Baseline_ArrayPool_EncodingGetChars   | 2048   | EmojiHeavy | 1,749.05 ns |  18.297 ns |  2.832 ns |      - |         - |
