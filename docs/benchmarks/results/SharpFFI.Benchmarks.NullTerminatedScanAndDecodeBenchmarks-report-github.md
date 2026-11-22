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
| Method                                 | Job       | Toolchain | Length | Mean      | Error     | StdDev    | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------------------------- |---------- |---------- |------- |----------:|----------:|----------:|------:|--------:|-------:|----------:|------------:|
| **Utf8CString_AsReadOnlyView**             | **.NET 10.0** | **.NET 10.0** | **16**     |  **1.287 ns** | **0.0079 ns** | **0.0021 ns** |  **1.00** |    **0.00** |      **-** |         **-** |          **NA** |
| Utf8CString_AsReadOnlyView             | .NET 11.0 | .NET 11.0 | 16     |  1.498 ns | 0.0405 ns | 0.0144 ns |  1.16 |    0.01 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_AsReadOnlyView            | .NET 10.0 | .NET 10.0 | 16     |  1.388 ns | 0.0537 ns | 0.0192 ns |  1.00 |    0.02 |      - |         - |          NA |
| Utf16CString_AsReadOnlyView            | .NET 11.0 | .NET 11.0 | 16     |  1.384 ns | 0.0329 ns | 0.0086 ns |  1.00 |    0.01 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf8CString_ToString_UnknownLength     | .NET 10.0 | .NET 10.0 | 16     |  8.602 ns | 0.2695 ns | 0.0961 ns |  1.00 |    0.01 | 0.0033 |      56 B |        1.00 |
| Utf8CString_ToString_UnknownLength     | .NET 11.0 | .NET 11.0 | 16     |  8.074 ns | 0.2143 ns | 0.0764 ns |  0.94 |    0.01 | 0.0033 |      56 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| NativeUtf8CString_ToString_KnownLength | .NET 10.0 | .NET 10.0 | 16     |  8.606 ns | 0.1263 ns | 0.0450 ns |  1.00 |    0.01 | 0.0033 |      56 B |        1.00 |
| NativeUtf8CString_ToString_KnownLength | .NET 11.0 | .NET 11.0 | 16     |  8.221 ns | 0.3703 ns | 0.1320 ns |  0.96 |    0.01 | 0.0033 |      56 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUTF8       | .NET 10.0 | .NET 10.0 | 16     |  8.063 ns | 0.2459 ns | 0.0877 ns |  1.00 |    0.01 | 0.0033 |      56 B |        1.00 |
| Baseline_Marshal_PtrToStringUTF8       | .NET 11.0 | .NET 11.0 | 16     |  8.264 ns | 0.0845 ns | 0.0301 ns |  1.02 |    0.01 | 0.0033 |      56 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_ToString                  | .NET 10.0 | .NET 10.0 | 16     |  5.254 ns | 0.5770 ns | 0.2058 ns |  1.00 |    0.05 | 0.0033 |      56 B |        1.00 |
| Utf16CString_ToString                  | .NET 11.0 | .NET 11.0 | 16     |  5.194 ns | 0.1867 ns | 0.0485 ns |  0.99 |    0.04 | 0.0033 |      56 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUni        | .NET 10.0 | .NET 10.0 | 16     |  5.064 ns | 0.1893 ns | 0.0492 ns |  1.00 |    0.01 | 0.0033 |      56 B |        1.00 |
| Baseline_Marshal_PtrToStringUni        | .NET 11.0 | .NET 11.0 | 16     |  5.280 ns | 0.4262 ns | 0.1107 ns |  1.04 |    0.02 | 0.0033 |      56 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| **Utf8CString_AsReadOnlyView**             | **.NET 10.0** | **.NET 10.0** | **128**    |  **1.691 ns** | **0.0614 ns** | **0.0219 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Utf8CString_AsReadOnlyView             | .NET 11.0 | .NET 11.0 | 128    |  1.709 ns | 0.0568 ns | 0.0202 ns |  1.01 |    0.02 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_AsReadOnlyView            | .NET 10.0 | .NET 10.0 | 128    |  2.224 ns | 0.0285 ns | 0.0074 ns |  1.00 |    0.00 |      - |         - |          NA |
| Utf16CString_AsReadOnlyView            | .NET 11.0 | .NET 11.0 | 128    |  2.380 ns | 0.0985 ns | 0.0351 ns |  1.07 |    0.02 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf8CString_ToString_UnknownLength     | .NET 10.0 | .NET 10.0 | 128    | 12.889 ns | 0.5100 ns | 0.1819 ns |  1.00 |    0.02 | 0.0167 |     280 B |        1.00 |
| Utf8CString_ToString_UnknownLength     | .NET 11.0 | .NET 11.0 | 128    | 12.178 ns | 0.1774 ns | 0.0633 ns |  0.94 |    0.01 | 0.0167 |     280 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| NativeUtf8CString_ToString_KnownLength | .NET 10.0 | .NET 10.0 | 128    | 12.560 ns | 0.5107 ns | 0.1821 ns |  1.00 |    0.02 | 0.0167 |     280 B |        1.00 |
| NativeUtf8CString_ToString_KnownLength | .NET 11.0 | .NET 11.0 | 128    | 11.507 ns | 0.1322 ns | 0.0471 ns |  0.92 |    0.01 | 0.0167 |     280 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUTF8       | .NET 10.0 | .NET 10.0 | 128    | 13.923 ns | 0.4756 ns | 0.1696 ns |  1.00 |    0.02 | 0.0167 |     280 B |        1.00 |
| Baseline_Marshal_PtrToStringUTF8       | .NET 11.0 | .NET 11.0 | 128    | 13.206 ns | 0.3812 ns | 0.0990 ns |  0.95 |    0.01 | 0.0167 |     280 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_ToString                  | .NET 10.0 | .NET 10.0 | 128    | 10.758 ns | 0.3814 ns | 0.1360 ns |  1.00 |    0.02 | 0.0167 |     280 B |        1.00 |
| Utf16CString_ToString                  | .NET 11.0 | .NET 11.0 | 128    | 10.066 ns | 0.2496 ns | 0.0648 ns |  0.94 |    0.01 | 0.0167 |     280 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUni        | .NET 10.0 | .NET 10.0 | 128    |  9.433 ns | 0.1886 ns | 0.0490 ns |  1.00 |    0.01 | 0.0167 |     280 B |        1.00 |
| Baseline_Marshal_PtrToStringUni        | .NET 11.0 | .NET 11.0 | 128    |  9.526 ns | 0.4726 ns | 0.1685 ns |  1.01 |    0.02 | 0.0167 |     280 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| **Utf8CString_AsReadOnlyView**             | **.NET 10.0** | **.NET 10.0** | **2048**   |  **7.041 ns** | **0.3255 ns** | **0.1161 ns** |  **1.00** |    **0.02** |      **-** |         **-** |          **NA** |
| Utf8CString_AsReadOnlyView             | .NET 11.0 | .NET 11.0 | 2048   |  8.142 ns | 0.2002 ns | 0.0714 ns |  1.16 |    0.02 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_AsReadOnlyView            | .NET 10.0 | .NET 10.0 | 2048   | 16.817 ns | 0.5859 ns | 0.2090 ns |  1.00 |    0.02 |      - |         - |          NA |
| Utf16CString_AsReadOnlyView            | .NET 11.0 | .NET 11.0 | 2048   | 16.816 ns | 0.7450 ns | 0.2657 ns |  1.00 |    0.02 |      - |         - |          NA |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf8CString_ToString_UnknownLength     | .NET 10.0 | .NET 10.0 | 2048   | 84.442 ns | 5.3171 ns | 1.8961 ns |  1.00 |    0.03 | 0.2460 |    4120 B |        1.00 |
| Utf8CString_ToString_UnknownLength     | .NET 11.0 | .NET 11.0 | 2048   | 83.317 ns | 4.5087 ns | 1.1709 ns |  0.99 |    0.02 | 0.2461 |    4120 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| NativeUtf8CString_ToString_KnownLength | .NET 10.0 | .NET 10.0 | 2048   | 78.527 ns | 1.0857 ns | 0.2819 ns |  1.00 |    0.00 | 0.2460 |    4120 B |        1.00 |
| NativeUtf8CString_ToString_KnownLength | .NET 11.0 | .NET 11.0 | 2048   | 76.345 ns | 2.3123 ns | 0.8246 ns |  0.97 |    0.01 | 0.2462 |    4120 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUTF8       | .NET 10.0 | .NET 10.0 | 2048   | 88.489 ns | 8.4203 ns | 3.0028 ns |  1.00 |    0.04 | 0.2459 |    4120 B |        1.00 |
| Baseline_Marshal_PtrToStringUTF8       | .NET 11.0 | .NET 11.0 | 2048   | 82.952 ns | 4.4286 ns | 1.5793 ns |  0.94 |    0.03 | 0.2461 |    4120 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Utf16CString_ToString                  | .NET 10.0 | .NET 10.0 | 2048   | 88.976 ns | 3.8079 ns | 1.3579 ns |  1.00 |    0.02 | 0.2459 |    4120 B |        1.00 |
| Utf16CString_ToString                  | .NET 11.0 | .NET 11.0 | 2048   | 88.858 ns | 1.9077 ns | 0.4954 ns |  1.00 |    0.02 | 0.2461 |    4120 B |        1.00 |
|                                        |           |           |        |           |           |           |       |         |        |           |             |
| Baseline_Marshal_PtrToStringUni        | .NET 10.0 | .NET 10.0 | 2048   | 97.971 ns | 6.1948 ns | 2.2091 ns |  1.00 |    0.03 | 0.2461 |    4120 B |        1.00 |
| Baseline_Marshal_PtrToStringUni        | .NET 11.0 | .NET 11.0 | 2048   | 87.299 ns | 2.5216 ns | 0.8992 ns |  0.89 |    0.02 | 0.2459 |    4120 B |        1.00 |
