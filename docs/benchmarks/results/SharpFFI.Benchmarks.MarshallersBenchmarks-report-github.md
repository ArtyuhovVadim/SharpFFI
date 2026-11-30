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
| Method                                           | Mean       | Error     | StdDev    | Gen0   | Allocated |
|------------------------------------------------- |-----------:|----------:|----------:|-------:|----------:|
| SharpUtf8String_PinFastPath_16                   |  0.9016 ns | 0.0112 ns | 0.0017 ns |      - |         - |
| SharpUtf8String_PinFastPath_256                  |  0.9382 ns | 0.2458 ns | 0.0638 ns |      - |         - |
| BclUtf8StringMarshaller_In_16                    |  5.3162 ns | 0.0782 ns | 0.0121 ns |      - |         - |
| Utf8ScopedCString_In_16                          |  6.1841 ns | 0.1615 ns | 0.0250 ns |      - |         - |
| BclUtf8StringMarshaller_In_96                    |  7.8424 ns | 0.1146 ns | 0.0177 ns |      - |         - |
| Utf8ScopedCString_In_96_HeuristicFallback        | 11.7596 ns | 0.1307 ns | 0.0202 ns |      - |         - |
| BclUtf8StringMarshaller_In_256_HeapFallback      | 37.9102 ns | 0.4578 ns | 0.0708 ns |      - |         - |
| Utf8ScopedCString_In_256_HeapFallback            | 40.9829 ns | 0.1834 ns | 0.0284 ns |      - |         - |
| SharpUtf8String_NonPinnable_AllocFree_16         | 23.4056 ns | 2.1138 ns | 0.5489 ns |      - |         - |
| SharpUtf8String_NonPinnable_AllocFree_256        | 27.5914 ns | 0.1761 ns | 0.0273 ns |      - |         - |
| SharpUtf8String_ConvertToManaged_16              |  4.1513 ns | 0.0773 ns | 0.0120 ns | 0.0029 |      48 B |
| BclUtf8StringMarshaller_ConvertToManaged_16      |  8.8026 ns | 0.4554 ns | 0.0705 ns | 0.0033 |      56 B |
| SharpUtf8String_ConvertToManaged_256             |  9.9091 ns | 2.2634 ns | 0.5878 ns | 0.0172 |     288 B |
| BclUtf8StringMarshaller_ConvertToManaged_256     | 17.7887 ns | 3.0575 ns | 0.4732 ns | 0.0320 |     536 B |
| Utf8CStringMarshaller_RoundTrip                  |  0.0000 ns | 0.0000 ns | 0.0000 ns |      - |         - |
| Utf8CStringMarshaller_ReadOnly_RoundTrip         |  0.0000 ns | 0.0000 ns | 0.0000 ns |      - |         - |
| Utf16CStringMarshaller_RoundTrip                 |  0.0000 ns | 0.0000 ns | 0.0000 ns |      - |         - |
| NativeUtf8_GetHashCode_16B_FastPath              |  3.4088 ns | 0.0307 ns | 0.0047 ns |      - |         - |
| NativeUtf8_GetHashCode_17B_LongPathCliff         |  5.4183 ns | 0.1362 ns | 0.0211 ns |      - |         - |
| Utf16ScopedCString_FromUtf8Span_96               |  8.8304 ns | 0.1127 ns | 0.0174 ns |      - |         - |
| NativeUtf16_FromUtf8Span_256                     | 54.3440 ns | 4.0335 ns | 1.0475 ns | 0.0019 |      32 B |
| ReadOnlyUtf8CString_Equals_FirstByteMismatch_256 |  5.1065 ns | 0.2975 ns | 0.0773 ns |      - |         - |
