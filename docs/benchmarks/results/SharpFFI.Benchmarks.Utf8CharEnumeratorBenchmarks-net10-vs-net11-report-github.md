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
| Method                                | Job       | Toolchain | Length | Charset    | Mean        | Error      | StdDev    | Ratio | RatioSD | Code Size | Gen0   | Allocated | Alloc Ratio |
|-------------------------------------- |---------- |---------- |------- |----------- |------------:|-----------:|----------:|------:|--------:|----------:|-------:|----------:|------------:|
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Ascii**      |    **47.77 ns** |   **1.831 ns** |  **0.283 ns** |  **1.00** |    **0.01** |     **320 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    41.08 ns |   2.123 ns |  0.551 ns |  0.86 |    0.01 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    51.97 ns |   4.963 ns |  1.289 ns |  1.00 |    0.03 |     453 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    92.08 ns |   2.358 ns |  0.612 ns |  1.77 |    0.04 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    40.58 ns |   4.617 ns |  1.199 ns |  1.00 |    0.04 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    40.74 ns |   2.563 ns |  0.666 ns |  1.00 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    35.54 ns |   8.788 ns |  2.282 ns |  1.00 |    0.08 |   5,423 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    36.66 ns |   3.773 ns |  0.980 ns |  1.04 |    0.07 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Cyrillic**   |    **91.77 ns** |  **18.035 ns** |  **4.684 ns** |  **1.00** |    **0.07** |     **325 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    91.94 ns |   5.104 ns |  1.325 ns |  1.00 |    0.05 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   109.02 ns |   9.374 ns |  1.451 ns |  1.00 |    0.02 |     475 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    97.91 ns |   1.527 ns |  0.236 ns |  0.90 |    0.01 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   107.63 ns |   9.454 ns |  2.455 ns |  1.00 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |   108.28 ns |   9.413 ns |  2.444 ns |  1.01 |    0.03 |        NA | 0.0165 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |    79.40 ns |   8.430 ns |  2.189 ns |  1.00 |    0.04 |   5,553 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    78.18 ns |   8.847 ns |  2.298 ns |  0.99 |    0.04 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **EmojiHeavy** |    **99.59 ns** |   **6.666 ns** |  **1.731 ns** |  **1.00** |    **0.02** |     **336 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   102.28 ns |   9.179 ns |  2.384 ns |  1.03 |    0.03 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   142.29 ns |   8.779 ns |  2.280 ns |  1.00 |    0.02 |     510 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   140.17 ns |  23.122 ns |  3.578 ns |  0.99 |    0.03 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   238.58 ns |  29.014 ns |  7.535 ns |  1.00 |    0.04 |        NA | 0.0162 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   240.41 ns |  19.775 ns |  3.060 ns |  1.01 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   128.85 ns |  11.973 ns |  3.109 ns |  1.00 |    0.03 |   5,594 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   117.93 ns |  28.614 ns |  7.431 ns |  0.92 |    0.06 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Ascii**      |   **535.42 ns** |  **35.814 ns** |  **9.301 ns** |  **1.00** |    **0.02** |     **320 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   583.30 ns |  28.872 ns |  4.468 ns |  1.09 |    0.02 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   798.83 ns |  80.614 ns | 20.935 ns |  1.00 |    0.03 |     453 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   800.70 ns | 140.415 ns | 36.465 ns |  1.00 |    0.05 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   525.37 ns |  98.447 ns | 25.566 ns |  1.00 |    0.06 |        NA | 0.2449 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   532.78 ns | 138.504 ns | 21.434 ns |  1.02 |    0.06 |        NA | 0.2437 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   417.12 ns |  34.806 ns |  9.039 ns |  1.00 |    0.03 |   5,776 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   422.33 ns |  34.822 ns |  9.043 ns |  1.01 |    0.03 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Cyrillic**   | **1,458.40 ns** | **160.519 ns** | **41.686 ns** |  **1.00** |    **0.04** |     **325 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,463.06 ns | 194.187 ns | 50.430 ns |  1.00 |    0.04 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,797.18 ns | 113.826 ns | 17.615 ns |  1.00 |    0.01 |     475 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,582.20 ns | 187.711 ns | 48.748 ns |  0.88 |    0.03 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,670.33 ns | 273.299 ns | 70.975 ns |  1.00 |    0.05 |        NA | 0.2432 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,685.95 ns | 223.444 ns | 58.028 ns |  1.01 |    0.05 |        NA | 0.2392 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,128.50 ns |  55.714 ns | 14.469 ns |  1.00 |    0.02 |   5,833 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,127.76 ns | 192.355 ns | 49.954 ns |  1.00 |    0.04 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **EmojiHeavy** | **1,601.64 ns** | **257.670 ns** | **66.916 ns** |  **1.00** |    **0.05** |     **336 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,633.01 ns | 183.611 ns | 47.683 ns |  1.02 |    0.05 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 2,189.03 ns | 249.957 ns | 64.913 ns |  1.00 |    0.04 |     479 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 2,148.12 ns |  69.124 ns | 10.697 ns |  0.98 |    0.03 |        NA |      - |         - |          NA |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 3,568.09 ns | 149.148 ns | 38.733 ns |  1.00 |    0.01 |        NA | 0.2304 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 3,515.05 ns |  68.531 ns | 17.797 ns |  0.99 |    0.01 |        NA | 0.2448 |    4120 B |        1.00 |
|                                       |           |           |        |            |             |            |           |       |         |           |        |           |             |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 1,745.80 ns | 108.073 ns | 16.724 ns |  1.00 |    0.01 |   5,956 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,718.36 ns |  97.229 ns | 15.046 ns |  0.98 |    0.01 |        NA |      - |         - |          NA |
