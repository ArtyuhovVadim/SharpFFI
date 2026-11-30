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
| Method                                     | Mean          | Error      | StdDev     | Allocated |
|------------------------------------------- |--------------:|-----------:|-----------:|----------:|
| Utf8_Trim_AsciiWhitespace                  |     3.0136 ns |  0.5273 ns |  0.1369 ns |         - |
| Utf8_Trim_UnicodeWhitespace                |    24.3774 ns |  2.9036 ns |  0.7540 ns |         - |
| Utf16_Trim_UnicodeWhitespace               |     7.8162 ns |  1.3085 ns |  0.3398 ns |         - |
| Baseline_SpanChar_Trim_AsciiWhitespace     |     6.1620 ns |  0.1603 ns |  0.0248 ns |         - |
| Baseline_SpanChar_Trim_UnicodeWhitespace   |     8.0772 ns |  1.0984 ns |  0.2853 ns |         - |
| Utf8_SequenceEqual_Ascii                   |     0.7473 ns |  0.0081 ns |  0.0021 ns |         - |
| Utf8_Equals_Ordinal_Ascii                  |     0.7471 ns |  0.0366 ns |  0.0057 ns |         - |
| Utf8_Equals_OrdinalIgnoreCase_Ascii        |     6.0051 ns |  0.1673 ns |  0.0259 ns |         - |
| Utf8_Equals_OrdinalIgnoreCase_Cyrillic     |   170.2438 ns | 25.4267 ns |  6.6032 ns |         - |
| Utf16_Equals_OrdinalIgnoreCase_Cyrillic    |    86.9881 ns |  0.2632 ns |  0.0683 ns |         - |
| Utf8_CompareTo_OrdinalIgnoreCase_Ascii     |    48.2721 ns |  2.3185 ns |  0.3588 ns |         - |
| Utf8_StartsWith_OrdinalIgnoreCase_Ascii    |     8.7787 ns |  0.2522 ns |  0.0390 ns |         - |
| Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic |    57.5515 ns |  8.1446 ns |  2.1151 ns |         - |
| Utf8_IndexOf_Ordinal_Ascii                 |     3.0003 ns |  0.0190 ns |  0.0029 ns |         - |
| Utf8_IndexOf_OrdinalIgnoreCase_Ascii       |    14.8276 ns |  0.1516 ns |  0.0235 ns |         - |
| Utf8_Contains_OrdinalIgnoreCase_Cyrillic   |   118.5613 ns |  4.5840 ns |  1.1905 ns |         - |
| Utf8_SplitEnumerator_Byte                  |    29.8291 ns |  0.1993 ns |  0.0518 ns |         - |
| Utf8_SplitRanges_TrimAndRemoveEmpty        |    47.5537 ns |  4.0550 ns |  0.6275 ns |         - |
| Utf8_SplitAnyRanges_Separators             |    45.3124 ns |  0.3889 ns |  0.1010 ns |         - |
| Utf16_SplitRanges_TrimAndRemoveEmpty       |    43.1596 ns |  0.5848 ns |  0.0905 ns |         - |
| Utf8_ToLowerInvariant_Ascii                |     9.7666 ns |  0.2290 ns |  0.0354 ns |         - |
| Utf8_ToUpperInvariant_Cyrillic             | 1,182.7754 ns |  6.8919 ns |  1.0665 ns |         - |
| Utf8_ToLowerOrdinal_Ascii                  |     7.2691 ns |  1.1739 ns |  0.3049 ns |         - |
| Utf8_ToUpperOrdinal_Cyrillic               |   142.0407 ns | 19.3299 ns |  5.0199 ns |         - |
| Utf8_IndexOfAnyWhiteSpace_Ascii            |     6.4707 ns |  0.1380 ns |  0.0214 ns |         - |
| Utf8_IndexOfAnyWhiteSpace_Cyrillic         |   536.2093 ns | 70.5823 ns | 18.3300 ns |         - |
| Utf8_MinMax_Ascii                          |     1.7666 ns |  0.3961 ns |  0.1029 ns |         - |
| Utf8_Replace_CopyByte                      |     1.0877 ns |  0.2730 ns |  0.0709 ns |         - |
| Utf8_ReplaceAny_SearchValues               |    43.7589 ns |  5.8570 ns |  1.5210 ns |         - |
