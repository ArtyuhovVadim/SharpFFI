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
| Method                                | Job       | Toolchain | Length | Charset    | Mean        | Error      | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|-------------------------------------- |---------- |---------- |------- |----------- |------------:|-----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Ascii**      |    **46.59 ns** |   **1.017 ns** |  **0.363 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    41.43 ns |   1.579 ns |  0.563 ns |  0.89 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    46.35 ns |   0.711 ns |  0.185 ns |  1.00 |    0.01 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    42.42 ns |   1.025 ns |  0.365 ns |  0.92 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    37.27 ns |   0.631 ns |  0.225 ns |  1.00 |    0.01 | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    39.18 ns |   1.850 ns |  0.480 ns |  1.05 |    0.01 | 0.0166 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    32.99 ns |   0.286 ns |  0.074 ns |  1.00 |    0.00 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    33.51 ns |   0.172 ns |  0.045 ns |  1.02 |    0.00 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Cyrillic**   |    **87.74 ns** |   **1.951 ns** |  **0.696 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    89.66 ns |   1.947 ns |  0.506 ns |  1.02 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   100.43 ns |   3.884 ns |  1.385 ns |  1.00 |    0.02 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    88.80 ns |   0.495 ns |  0.129 ns |  0.88 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   100.40 ns |   1.783 ns |  0.636 ns |  1.00 |    0.01 | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |   103.49 ns |   4.334 ns |  1.546 ns |  1.03 |    0.02 | 0.0165 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |    73.15 ns |   0.711 ns |  0.185 ns |  1.00 |    0.00 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    73.88 ns |   0.283 ns |  0.073 ns |  1.01 |    0.00 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **EmojiHeavy** |    **94.76 ns** |   **0.792 ns** |  **0.282 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |    99.01 ns |   1.322 ns |  0.471 ns |  1.04 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   127.35 ns |   0.781 ns |  0.203 ns |  1.00 |    0.00 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   129.97 ns |   1.256 ns |  0.448 ns |  1.02 |    0.00 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   223.34 ns |   1.971 ns |  0.703 ns |  1.00 |    0.00 | 0.0161 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   227.67 ns |   3.862 ns |  1.003 ns |  1.02 |    0.01 | 0.0165 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   122.28 ns |   2.313 ns |  0.825 ns |  1.00 |    0.01 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   114.08 ns |   0.876 ns |  0.227 ns |  0.93 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Ascii**      |   **750.07 ns** |   **5.781 ns** |  **1.501 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   598.11 ns |  23.606 ns |  8.418 ns |  0.80 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   732.07 ns |   3.659 ns |  0.950 ns |  1.00 |    0.00 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   656.28 ns |  22.495 ns |  5.842 ns |  0.90 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   463.19 ns |   8.343 ns |  2.975 ns |  1.00 |    0.01 | 0.2460 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   465.03 ns |  15.881 ns |  5.663 ns |  1.00 |    0.01 | 0.2458 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   408.00 ns |  12.919 ns |  4.607 ns |  1.00 |    0.01 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   404.10 ns |   9.886 ns |  3.525 ns |  0.99 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Cyrillic**   | **1,423.10 ns** |  **53.350 ns** | **19.025 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,402.04 ns |  17.575 ns |  4.564 ns |  0.99 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,546.28 ns |  13.114 ns |  4.676 ns |  1.00 |    0.00 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,428.44 ns |  10.896 ns |  3.886 ns |  0.92 |    0.00 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,534.85 ns |  29.752 ns | 10.610 ns |  1.00 |    0.01 | 0.2432 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,535.05 ns |  13.778 ns |  4.913 ns |  1.00 |    0.01 | 0.2448 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,088.15 ns |   1.407 ns |  0.502 ns |  1.00 |    0.00 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,089.54 ns |  15.702 ns |  4.078 ns |  1.00 |    0.00 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **EmojiHeavy** | **1,513.62 ns** |  **40.548 ns** | **14.460 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,577.72 ns |  23.621 ns |  6.134 ns |  1.04 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 2,055.77 ns |  61.886 ns | 22.069 ns |  1.00 |    0.01 |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 2,008.12 ns |  24.804 ns |  6.441 ns |  0.98 |    0.01 |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 3,675.15 ns | 110.984 ns | 39.578 ns |  1.00 |    0.01 | 0.2454 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 3,488.45 ns | 145.871 ns | 52.019 ns |  0.95 |    0.02 | 0.2333 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 1,714.81 ns |  57.382 ns | 14.902 ns |  1.00 |    0.01 |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,714.52 ns |  78.489 ns | 27.990 ns |  1.00 |    0.02 |      - |         - |          NA |
