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
| Method                                       | Mean       | Error     | StdDev    | Median     | Gen0   | Allocated |
|--------------------------------------------- |-----------:|----------:|----------:|-----------:|-------:|----------:|
| Bool8_MarshalRoundtrip                       |  0.0143 ns | 0.0110 ns | 0.0017 ns |  0.0142 ns |      - |         - |
| Bool32_MarshalRoundtrip                      |  0.0058 ns | 0.0310 ns | 0.0081 ns |  0.0000 ns |      - |         - |
| Bool8_Equals                                 |  0.0002 ns | 0.0013 ns | 0.0003 ns |  0.0000 ns |      - |         - |
| Bool8_LessThan                               |  0.0002 ns | 0.0026 ns | 0.0004 ns |  0.0000 ns |      - |         - |
| Bool8_CompareTo                              |  0.0301 ns | 0.0151 ns | 0.0023 ns |  0.0301 ns |      - |         - |
| Bool32_CompareTo                             |  0.0319 ns | 0.0068 ns | 0.0018 ns |  0.0318 ns |      - |         - |
| Baseline_ManagedBool_CompareTo               |  0.0000 ns | 0.0001 ns | 0.0000 ns |  0.0000 ns |      - |         - |
| Bool8_TryParse_Utf8_TrueClean                |  2.6365 ns | 0.0365 ns | 0.0095 ns |  2.6344 ns |      - |         - |
| Bool8_TryParse_Utf8_FalseClean               |  3.0455 ns | 0.5028 ns | 0.1306 ns |  3.1075 ns |      - |         - |
| Bool8_TryParse_Utf8_PaddedAndNull            |  5.6553 ns | 0.6646 ns | 0.1726 ns |  5.5931 ns |      - |         - |
| Bool32_TryParse_Utf8_PaddedAndNull           |  5.9130 ns | 0.0373 ns | 0.0097 ns |  5.9121 ns |      - |         - |
| Baseline_Utf8Parser_TryParse_FalseClean      |  0.2035 ns | 0.1029 ns | 0.0267 ns |  0.1980 ns |      - |         - |
| Baseline_Bool_TryParse_Chars_Padded          |  3.8126 ns | 0.0482 ns | 0.0125 ns |  3.8091 ns |      - |         - |
| Format_Utf8TryWrite_Utf8String_And_Bool8     |  5.1925 ns | 0.3575 ns | 0.0928 ns |  5.2436 ns |      - |         - |
| Format_Utf8TryWrite_StringView_And_CString   |  6.1394 ns | 0.2938 ns | 0.0455 ns |  6.1362 ns |      - |         - |
| Format_CharSpanTryWrite_Utf8String_And_Bool8 |  9.3916 ns | 0.7773 ns | 0.1203 ns |  9.3382 ns |      - |         - |
| Format_CharSpanTryWrite_CString_And_Bool8    | 10.3755 ns | 0.0707 ns | 0.0184 ns | 10.3761 ns |      - |         - |
| Format_ReadOnlyUtf8StringView_TryFormatChars |  7.3817 ns | 0.0410 ns | 0.0107 ns |  7.3877 ns |      - |         - |
| Format_StringInterp_ISpanFormattable         | 18.5394 ns | 1.4410 ns | 0.2230 ns | 18.4495 ns | 0.0043 |      72 B |
| Baseline_StringInterp_WithToString           | 30.1124 ns | 0.8161 ns | 0.2119 ns | 30.0905 ns | 0.0076 |     128 B |
