```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4

Runtime=.NET 10.0  Arguments=/p:RestoreSources=C:\Users\Vadim\.nuget\packages  IterationCount=5  
IterationTime=200ms  WarmupCount=3  

```
| Method                                     | Job       | Toolchain | Mean          | Error      | StdDev    | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|------------------------------------------- |---------- |---------- |--------------:|-----------:|----------:|------:|--------:|----------:|----------:|------------:|
| Utf8_Trim_AsciiWhitespace                  | .NET 10.0 | .NET 10.0 |    14.0444 ns |  0.1082 ns | 0.0168 ns |  1.00 |    0.00 |   1,591 B |         - |          NA |
| Utf8_Trim_AsciiWhitespace                  | .NET 11.0 | .NET 11.0 |     3.3067 ns |  0.0456 ns | 0.0118 ns |  0.24 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Trim_UnicodeWhitespace                | .NET 10.0 | .NET 10.0 |    28.2120 ns |  0.1814 ns | 0.0471 ns |  1.00 |    0.00 |   2,817 B |         - |          NA |
| Utf8_Trim_UnicodeWhitespace                | .NET 11.0 | .NET 11.0 |    25.2126 ns |  3.1757 ns | 0.8247 ns |  0.89 |    0.03 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf16_Trim_UnicodeWhitespace               | .NET 10.0 | .NET 10.0 |    10.1656 ns |  0.0670 ns | 0.0104 ns |  1.00 |    0.00 |     539 B |         - |          NA |
| Utf16_Trim_UnicodeWhitespace               | .NET 11.0 | .NET 11.0 |     7.9651 ns |  1.0265 ns | 0.2666 ns |  0.78 |    0.02 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Baseline_SpanChar_Trim_AsciiWhitespace     | .NET 10.0 | .NET 10.0 |     6.6924 ns |  0.0622 ns | 0.0161 ns |  1.00 |    0.00 |     447 B |         - |          NA |
| Baseline_SpanChar_Trim_AsciiWhitespace     | .NET 11.0 | .NET 11.0 |     6.4698 ns |  0.0767 ns | 0.0199 ns |  0.97 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Baseline_SpanChar_Trim_UnicodeWhitespace   | .NET 10.0 | .NET 10.0 |    10.2063 ns |  0.6338 ns | 0.0981 ns |  1.00 |    0.01 |     539 B |         - |          NA |
| Baseline_SpanChar_Trim_UnicodeWhitespace   | .NET 11.0 | .NET 11.0 |     7.8373 ns |  1.0885 ns | 0.2827 ns |  0.77 |    0.03 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_SequenceEqual_Ascii                   | .NET 10.0 | .NET 10.0 |     1.0252 ns |  0.0260 ns | 0.0040 ns |  1.00 |    0.00 |     470 B |         - |          NA |
| Utf8_SequenceEqual_Ascii                   | .NET 11.0 | .NET 11.0 |     0.8835 ns |  0.0103 ns | 0.0027 ns |  0.86 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Equals_Ordinal_Ascii                  | .NET 10.0 | .NET 10.0 |     1.0395 ns |  0.0998 ns | 0.0259 ns |  1.00 |    0.03 |     470 B |         - |          NA |
| Utf8_Equals_Ordinal_Ascii                  | .NET 11.0 | .NET 11.0 |     0.8000 ns |  0.2028 ns | 0.0527 ns |  0.77 |    0.05 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Equals_OrdinalIgnoreCase_Ascii        | .NET 10.0 | .NET 10.0 |     6.5876 ns |  0.0502 ns | 0.0078 ns |  1.00 |    0.00 |   3,342 B |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Ascii        | .NET 11.0 | .NET 11.0 |     5.9809 ns |  0.0524 ns | 0.0136 ns |  0.91 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Equals_OrdinalIgnoreCase_Cyrillic     | .NET 10.0 | .NET 10.0 |   185.6459 ns |  1.8306 ns | 0.4754 ns |  1.00 |    0.00 |   9,549 B |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Cyrillic     | .NET 11.0 | .NET 11.0 |   171.9704 ns | 18.2343 ns | 4.7354 ns |  0.93 |    0.02 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf16_Equals_OrdinalIgnoreCase_Cyrillic    | .NET 10.0 | .NET 10.0 |   106.5433 ns |  5.3210 ns | 1.3818 ns |  1.00 |    0.02 |   5,641 B |         - |          NA |
| Utf16_Equals_OrdinalIgnoreCase_Cyrillic    | .NET 11.0 | .NET 11.0 |    86.9628 ns |  0.5689 ns | 0.0880 ns |  0.82 |    0.01 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_CompareTo_OrdinalIgnoreCase_Ascii     | .NET 10.0 | .NET 10.0 |    42.4541 ns |  2.3102 ns | 0.3575 ns |  1.00 |    0.01 |   3,939 B |         - |          NA |
| Utf8_CompareTo_OrdinalIgnoreCase_Ascii     | .NET 11.0 | .NET 11.0 |    48.0274 ns |  6.8305 ns | 1.7739 ns |  1.13 |    0.04 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_StartsWith_OrdinalIgnoreCase_Ascii    | .NET 10.0 | .NET 10.0 |     9.2950 ns |  1.5985 ns | 0.4151 ns |  1.00 |    0.06 |   2,885 B |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Ascii    | .NET 11.0 | .NET 11.0 |     9.2422 ns |  0.1778 ns | 0.0275 ns |  1.00 |    0.04 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic | .NET 10.0 | .NET 10.0 |    64.6658 ns |  0.4414 ns | 0.0683 ns |  1.00 |    0.00 |   7,041 B |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic | .NET 11.0 | .NET 11.0 |    56.4380 ns |  0.3772 ns | 0.0584 ns |  0.87 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_IndexOf_Ordinal_Ascii                 | .NET 10.0 | .NET 10.0 |     3.0405 ns |  0.6260 ns | 0.1626 ns |  1.00 |    0.07 |   1,754 B |         - |          NA |
| Utf8_IndexOf_Ordinal_Ascii                 | .NET 11.0 | .NET 11.0 |     3.0205 ns |  0.0619 ns | 0.0096 ns |  1.00 |    0.05 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_IndexOf_OrdinalIgnoreCase_Ascii       | .NET 10.0 | .NET 10.0 |    14.2583 ns |  2.0813 ns | 0.5405 ns |  1.00 |    0.05 |   4,029 B |         - |          NA |
| Utf8_IndexOf_OrdinalIgnoreCase_Ascii       | .NET 11.0 | .NET 11.0 |    14.4007 ns |  0.0998 ns | 0.0259 ns |  1.01 |    0.03 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Contains_OrdinalIgnoreCase_Cyrillic   | .NET 10.0 | .NET 10.0 |   121.6300 ns |  3.6489 ns | 0.9476 ns |  1.00 |    0.01 |  10,126 B |         - |          NA |
| Utf8_Contains_OrdinalIgnoreCase_Cyrillic   | .NET 11.0 | .NET 11.0 |   118.9423 ns |  2.3960 ns | 0.3708 ns |  0.98 |    0.01 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_SplitEnumerator_Byte                  | .NET 10.0 | .NET 10.0 |    29.9557 ns |  0.2914 ns | 0.0451 ns |  1.00 |    0.00 |        NA |         - |          NA |
| Utf8_SplitEnumerator_Byte                  | .NET 11.0 | .NET 11.0 |    29.8541 ns |  0.1650 ns | 0.0429 ns |  1.00 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_SplitRanges_TrimAndRemoveEmpty        | .NET 10.0 | .NET 10.0 |   155.8101 ns |  1.0994 ns | 0.2855 ns |  1.00 |    0.00 |   5,186 B |         - |          NA |
| Utf8_SplitRanges_TrimAndRemoveEmpty        | .NET 11.0 | .NET 11.0 |    45.4139 ns |  0.0600 ns | 0.0093 ns |  0.29 |    0.00 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_SplitAnyRanges_Separators             | .NET 10.0 | .NET 10.0 |    46.8910 ns |  1.6591 ns | 0.4309 ns |  1.00 |    0.01 |   1,612 B |         - |          NA |
| Utf8_SplitAnyRanges_Separators             | .NET 11.0 | .NET 11.0 |    46.9263 ns |  1.4222 ns | 0.3693 ns |  1.00 |    0.01 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf16_SplitRanges_TrimAndRemoveEmpty       | .NET 10.0 | .NET 10.0 |    47.5359 ns |  6.6635 ns | 1.7305 ns |  1.00 |    0.05 |   7,734 B |         - |          NA |
| Utf16_SplitRanges_TrimAndRemoveEmpty       | .NET 11.0 | .NET 11.0 |    44.0036 ns |  0.5367 ns | 0.0830 ns |  0.93 |    0.03 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_ToLowerInvariant_Ascii                | .NET 10.0 | .NET 10.0 |    10.0141 ns |  1.5413 ns | 0.4003 ns |  1.00 |    0.05 |   3,126 B |         - |          NA |
| Utf8_ToLowerInvariant_Ascii                | .NET 11.0 | .NET 11.0 |     9.8667 ns |  1.6580 ns | 0.4306 ns |  0.99 |    0.05 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_ToUpperInvariant_Cyrillic             | .NET 10.0 | .NET 10.0 | 1,318.3552 ns | 19.0770 ns | 2.9522 ns |  1.00 |    0.00 |   5,208 B |         - |          NA |
| Utf8_ToUpperInvariant_Cyrillic             | .NET 11.0 | .NET 11.0 | 1,192.0231 ns | 34.6907 ns | 9.0091 ns |  0.90 |    0.01 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_Replace_CopyByte                      | .NET 10.0 | .NET 10.0 |     1.3017 ns |  0.1378 ns | 0.0358 ns |  1.00 |    0.04 |     519 B |         - |          NA |
| Utf8_Replace_CopyByte                      | .NET 11.0 | .NET 11.0 |     1.0498 ns |  0.0700 ns | 0.0108 ns |  0.81 |    0.02 |        NA |         - |          NA |
|                                            |           |           |               |            |           |       |         |           |           |             |
| Utf8_ReplaceAny_SearchValues               | .NET 10.0 | .NET 10.0 |    42.5726 ns |  0.3640 ns | 0.0563 ns |  1.00 |    0.00 |   2,031 B |         - |          NA |
| Utf8_ReplaceAny_SearchValues               | .NET 11.0 | .NET 11.0 |    42.4323 ns |  0.2751 ns | 0.0426 ns |  1.00 |    0.00 |        NA |         - |          NA |
