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
| Method                                            | Mean        | Error     | StdDev   | Allocated |
|-------------------------------------------------- |------------:|----------:|---------:|----------:|
| Utf8LineEnumerator_Ascii_LF                       |   133.27 ns |  0.323 ns | 0.050 ns |         - |
| Utf8LineEnumerator_Ascii_CRLF                     |   137.82 ns |  0.858 ns | 0.223 ns |         - |
| Utf8LineEnumerator_Cyrillic_LF                    |   134.07 ns |  1.155 ns | 0.179 ns |         - |
| Utf8LineEnumerator_Latin1_0xC2_FalsePositives     | 1,433.39 ns |  7.375 ns | 1.915 ns |         - |
| Utf8LineEnumerator_Typography_0xE2_FalsePositives | 1,147.78 ns |  3.675 ns | 0.569 ns |         - |
| Baseline_Utf8SpanSplit_Typography_LF              |    58.80 ns |  1.805 ns | 0.469 ns |         - |
| Baseline_SpanChar_EnumerateLines_Ascii_LF         |   102.71 ns |  7.869 ns | 1.218 ns |         - |
| Baseline_SpanChar_EnumerateLines_Typography       |   207.62 ns |  9.195 ns | 2.388 ns |         - |
| Utf16RuneEnumerator_Ascii                         |   195.58 ns | 21.328 ns | 3.301 ns |         - |
| Baseline_SpanChar_EnumerateRunes_Ascii            |   330.42 ns |  1.694 ns | 0.262 ns |         - |
| Utf16RuneEnumerator_Emoji                         |    81.42 ns |  3.617 ns | 0.939 ns |         - |
| Baseline_SpanChar_EnumerateRunes_Emoji            |   228.12 ns |  0.155 ns | 0.040 ns |         - |
| Utf16CharEnumerator_Ascii                         |    56.36 ns | 10.320 ns | 2.680 ns |         - |
| Baseline_SpanChar_Foreach_Ascii                   |    55.72 ns |  3.294 ns | 0.510 ns |         - |
