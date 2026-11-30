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
| Method                                 | Length | Mean      | Error      | StdDev    | Gen0   | Allocated |
|--------------------------------------- |------- |----------:|-----------:|----------:|-------:|----------:|
| **Utf8CString_AsReadOnlyView**             | **16**     |  **1.281 ns** |  **0.0121 ns** | **0.0031 ns** |      **-** |         **-** |
| Utf16CString_AsReadOnlyView            | 16     |  1.410 ns |  0.3242 ns | 0.0842 ns |      - |         - |
| Utf8CString_ToString_UnknownLength     | 16     |  8.335 ns |  0.0299 ns | 0.0046 ns | 0.0033 |      56 B |
| NativeUtf8CString_ToString_KnownLength | 16     |  8.534 ns |  1.4003 ns | 0.3637 ns | 0.0033 |      56 B |
| Baseline_Marshal_PtrToStringUTF8       | 16     |  8.240 ns |  0.1286 ns | 0.0199 ns | 0.0033 |      56 B |
| Utf16CString_ToString                  | 16     |  4.877 ns |  0.0773 ns | 0.0201 ns | 0.0033 |      56 B |
| Baseline_Marshal_PtrToStringUni        | 16     |  5.011 ns |  0.2154 ns | 0.0333 ns | 0.0033 |      56 B |
| **Utf8CString_AsReadOnlyView**             | **128**    |  **1.563 ns** |  **0.0081 ns** | **0.0013 ns** |      **-** |         **-** |
| Utf16CString_AsReadOnlyView            | 128    |  2.280 ns |  0.1113 ns | 0.0172 ns |      - |         - |
| Utf8CString_ToString_UnknownLength     | 128    | 13.781 ns |  0.7122 ns | 0.1850 ns | 0.0167 |     280 B |
| NativeUtf8CString_ToString_KnownLength | 128    | 12.837 ns |  0.6008 ns | 0.0930 ns | 0.0167 |     280 B |
| Baseline_Marshal_PtrToStringUTF8       | 128    | 13.818 ns |  0.7222 ns | 0.1118 ns | 0.0167 |     280 B |
| Utf16CString_ToString                  | 128    | 10.513 ns |  0.7235 ns | 0.1879 ns | 0.0167 |     280 B |
| Baseline_Marshal_PtrToStringUni        | 128    | 10.875 ns |  1.7897 ns | 0.4648 ns | 0.0167 |     280 B |
| **Utf8CString_AsReadOnlyView**             | **2048**   |  **8.264 ns** |  **1.4805 ns** | **0.3845 ns** |      **-** |         **-** |
| Utf16CString_AsReadOnlyView            | 2048   | 17.358 ns |  1.2585 ns | 0.3268 ns |      - |         - |
| Utf8CString_ToString_UnknownLength     | 2048   | 97.445 ns | 16.5277 ns | 4.2922 ns | 0.2462 |    4120 B |
| NativeUtf8CString_ToString_KnownLength | 2048   | 82.087 ns | 20.7465 ns | 3.2105 ns | 0.2461 |    4120 B |
| Baseline_Marshal_PtrToStringUTF8       | 2048   | 93.314 ns | 20.8210 ns | 3.2221 ns | 0.2461 |    4120 B |
| Utf16CString_ToString                  | 2048   | 95.843 ns | 27.0351 ns | 4.1837 ns | 0.2458 |    4120 B |
| Baseline_Marshal_PtrToStringUni        | 2048   | 98.639 ns | 25.2647 ns | 6.5612 ns | 0.2462 |    4120 B |
