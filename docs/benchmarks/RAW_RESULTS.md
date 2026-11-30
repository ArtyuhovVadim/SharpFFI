# Сырые результаты замеров и IL-метрик SharpFFI.Primitives

Данный документ содержит исключительно первичные (сырые) данные эталонных прогонов `BenchmarkDotNet` и статической инспекции метаданных `System.Reflection.Metadata` без аналитических интерпретаций и рекомендаций. Разбор результатов, дизассемблированного кода и план оптимизаций вынесены в [`OPTIMIZATION_AUDIT.md`](OPTIMIZATION_AUDIT.md).

---

## 1. Конфигурация стенда и параметры прогона

```text
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
GC          : Concurrent Workstation
Intrinsics  : AVX512 BITALG+VBMI2+VNNI+VPOPCNTDQ, AVX512 IFMA+VBMI, AVX512 F+BW+CD+DQ+VL,
              AVX2+BMI1+BMI2+F16C+FMA+LZCNT+MOVBE, AVX, SSE3+SSSE3+SSE4.1+SSE4.2+POPCNT,
              X86Base+SSE+SSE2, AES+PCLMUL, AvxVnni (VectorSize=256)
Power Plan  : Высокая производительность (8c5e7fda-e8bf-4a96-9a85-a6e23a8c635c)
```

| Параметр | Значение |
| :--- | :--- |
| **Дата выполнения** | 24 ноября 2026 г. (08:36 — 09:32 MSK / UTC+3) |
| **Режим исполнения** | Строго последовательный (по одному процессу `BenchmarkDotNet` без параллельной нагрузки) |
| **Параметры Job (`--balanced`)** | `WarmupCount=3`, `IterationCount=5`, `IterationTime=200ms`, `Optimize=true` |
| **Диагнозеры** | `MemoryDiagnoser.Default`, `DisassemblyDiagnoser(maxDepth: 3, printSource: true)` |
| **Статус unit-тестов (`Release`)** | `net11.0`: `208 / 208` пройдено; `net10.0`: `206 / 206` пройдено |
| **Количество артефактов в `results/`** | `59` файлов (`33` отчёта `.NET 11.0`, `15` отчётов `.NET 10 vs .NET 11`, `11` листингов `*-asm.md`) |

---

## 2. Реестр первичных артефактов в `results/`

| Сьют | Отчёты `.NET 11.0` | Листинг `x86-64-v4` ASM | Отчёты `.NET 10.0` vs `.NET 11.0` |
| :--- | :---: | :---: | :---: |
| `InlineCollectionsBenchmarks` | [MD](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report.csv) | [ASM (200 КБ)](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report.csv) |
| `BooleanAndFormattingBenchmarks` | [MD](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report.csv) | [ASM (316 КБ)](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-asm.md) | — |
| `Utf8StringBenchmarks` | [MD](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report.csv) | [ASM (226 КБ)](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-asm.md) | — |
| `StringViewExtensionsBenchmarks` | [MD](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report.csv) | [ASM (696 КБ)](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report.csv) |
| `LineAndUtf16EnumeratorBenchmarks` | [MD](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report.csv) | [ASM (28 КБ)](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-asm.md) | — |
| `Utf8CharEnumeratorBenchmarks` | [MD](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.csv) | [ASM (342 КБ)](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report.csv) |
| `ScopedCStringBenchmarks` | [MD](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.csv) | [ASM (185 КБ)](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report.csv) |
| `NativeCStringBenchmarks` | [MD](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.csv) | [ASM (19 КБ)](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-asm.md) | — |
| `NullTerminatedScanAndDecodeBenchmarks` | [MD](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.csv) | [ASM (452 КБ)](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-asm.md) | — |
| `MarshallersBenchmarks` | [MD](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report.csv) | [ASM (248 КБ)](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md) | — |
| `HashingAndEqualityBenchmarks` | [MD](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.csv) | [ASM (141 КБ)](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report.csv) |

---

## 3. Сырые таблицы BenchmarkDotNet — `.NET 11.0` (11 сьютов)

### 3.1 `InlineCollectionsBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-asm.md)

| Method                                    | Mean       | Error     | StdDev    | Gen0   | Allocated |
|------------------------------------------ |-----------:|----------:|----------:|-------:|----------:|
| Init_EmptyDefault_Cap64                   |  4.7956 ns | 0.0162 ns | 0.0025 ns |      - |         - |
| Init_CollectionExpr_Cap64                 |  5.1955 ns | 0.0323 ns | 0.0084 ns |      - |         - |
| Init_CollectionExpr_SkipLocalsInit_Cap64  |  5.1097 ns | 0.0616 ns | 0.0095 ns |      - |         - |
| Init_EmptyDefault_Cap256                  |  5.3649 ns | 0.0152 ns | 0.0023 ns |      - |         - |
| Init_CollectionExpr_Cap256                | 14.8969 ns | 2.1341 ns | 0.5542 ns |      - |         - |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | 17.5672 ns | 1.4822 ns | 0.2294 ns |      - |         - |
| Append64_InlineList                       | 25.2193 ns | 1.0979 ns | 0.2851 ns |      - |         - |
| Append64_InlineListView                   | 24.9110 ns | 0.2561 ns | 0.0665 ns |      - |         - |
| Append64_Baseline_RawSpan                 | 18.4747 ns | 0.6526 ns | 0.1695 ns |      - |         - |
| Append64_Baseline_ListPreSized            | 24.7967 ns | 0.1132 ns | 0.0294 ns |      - |         - |
| Append64_Baseline_ListAllocating          | 57.8921 ns | 2.6381 ns | 0.6851 ns | 0.0385 |     648 B |
| Sum64_ForIndexer_InlineList               | 12.0280 ns | 0.1348 ns | 0.0209 ns |      - |         - |
| Sum64_Foreach_InlineList                  |  9.3703 ns | 0.3167 ns | 0.0823 ns |      - |         - |
| Sum64_ForIndexer_InlineListView           | 11.0688 ns | 0.3133 ns | 0.0485 ns |      - |         - |
| Sum64_Foreach_InlineListView              |  9.9622 ns | 0.5143 ns | 0.0796 ns |      - |         - |
| Pass_ByValue_Cap64                        |  2.4265 ns | 0.4769 ns | 0.1238 ns |      - |         - |
| Pass_ByIn_Cap64                           |  0.1780 ns | 0.0115 ns | 0.0018 ns |      - |         - |
| Pass_ByView_Cap64                         |  1.1120 ns | 0.0228 ns | 0.0035 ns |      - |         - |
| InsertAt0_NoOverlap_InlineList            |  6.7211 ns | 0.3290 ns | 0.0854 ns |      - |         - |
| InsertAt0_Overlap_InlineList              |  9.0672 ns | 0.0985 ns | 0.0152 ns |      - |         - |
| InsertAt0_Overlap_InlineListView          | 13.9138 ns | 2.0690 ns | 0.5373 ns |      - |         - |
| InsertAt0_OverlapTail_InlineListView_Pool | 16.7619 ns | 0.2910 ns | 0.0450 ns |      - |         - |
| RemoveAt0_InlineList                      |  5.1275 ns | 0.8894 ns | 0.2310 ns |      - |         - |
| RemoveSwap0_InlineList                    |  0.8234 ns | 0.0267 ns | 0.0069 ns |      - |         - |
| PopulateAndClear16_BlittableInt64         |  2.9525 ns | 0.0183 ns | 0.0048 ns |      - |         - |
| PopulateAndClear16_RefTypeString          |  5.0888 ns | 0.8961 ns | 0.2327 ns |      - |         - |

### 3.2 `BooleanAndFormattingBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-asm.md)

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

### 3.3 `Utf8StringBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-asm.md)

| Method                         | Length | Mean       | Error     | StdDev    | Median     | Gen0   | Allocated |
|------------------------------- |------- |-----------:|----------:|----------:|-----------:|-------:|----------:|
| **FromString**                     | **16**     |  **7.6825 ns** | **0.0878 ns** | **0.0228 ns** |  **7.6839 ns** | **0.0029** |      **48 B** |
| Baseline_EncodingUtf8_GetBytes | 16     |  6.4679 ns | 0.2733 ns | 0.0423 ns |  6.4648 ns | 0.0024 |      40 B |
| FromUtf8Span                   | 16     |  2.9291 ns | 0.0512 ns | 0.0079 ns |  2.9288 ns | 0.0029 |      48 B |
| FromPointer                    | 16     |  4.0176 ns | 0.0333 ns | 0.0086 ns |  4.0193 ns | 0.0028 |      48 B |
| Create_SpanAction              | 16     |  3.3494 ns | 0.2584 ns | 0.0671 ns |  3.3507 ns | 0.0029 |      48 B |
| Concat_Utf8String              | 16     |  4.5031 ns | 0.0964 ns | 0.0250 ns |  4.5056 ns | 0.0028 |      48 B |
| Baseline_StringConcat          | 16     |  4.1018 ns | 0.1066 ns | 0.0277 ns |  4.1023 ns | 0.0033 |      56 B |
| Span_PropertyAccess            | 16     |  0.0424 ns | 0.0929 ns | 0.0241 ns |  0.0266 ns |      - |         - |
| Pin_Fixed_GetPinnableReference | 16     |  0.5181 ns | 0.0970 ns | 0.0252 ns |  0.5344 ns |      - |         - |
| Equals_SameReference           | 16     |  0.0167 ns | 0.0132 ns | 0.0034 ns |  0.0151 ns |      - |         - |
| Equals_DifferentReference      | 16     |  0.5539 ns | 0.0089 ns | 0.0014 ns |  0.5541 ns |      - |         - |
| GetHashCode_Utf8String         | 16     |  2.3395 ns | 0.3702 ns | 0.0961 ns |  2.3185 ns |      - |         - |
| **FromString**                     | **256**    | **15.8553 ns** | **0.5580 ns** | **0.0864 ns** | **15.8687 ns** | **0.0172** |     **288 B** |
| Baseline_EncodingUtf8_GetBytes | 256    | 18.1455 ns | 3.4503 ns | 0.8960 ns | 17.6199 ns | 0.0167 |     280 B |
| FromUtf8Span                   | 256    |  7.4509 ns | 0.6408 ns | 0.0992 ns |  7.4620 ns | 0.0172 |     288 B |
| FromPointer                    | 256    | 10.5959 ns | 0.3248 ns | 0.0843 ns | 10.5568 ns | 0.0172 |     288 B |
| Create_SpanAction              | 256    |  7.7914 ns | 2.0006 ns | 0.5195 ns |  7.6605 ns | 0.0172 |     288 B |
| Concat_Utf8String              | 256    |  8.9756 ns | 0.2201 ns | 0.0341 ns |  8.9684 ns | 0.0172 |     288 B |
| Baseline_StringConcat          | 256    | 14.3262 ns | 2.8245 ns | 0.4371 ns | 14.5319 ns | 0.0320 |     536 B |
| Span_PropertyAccess            | 256    |  0.0045 ns | 0.0157 ns | 0.0024 ns |  0.0042 ns |      - |         - |
| Pin_Fixed_GetPinnableReference | 256    |  0.4801 ns | 0.1004 ns | 0.0261 ns |  0.4641 ns |      - |         - |
| Equals_SameReference           | 256    |  0.0206 ns | 0.0038 ns | 0.0010 ns |  0.0207 ns |      - |         - |
| Equals_DifferentReference      | 256    |  2.3370 ns | 0.0581 ns | 0.0090 ns |  2.3394 ns |      - |         - |
| GetHashCode_Utf8String         | 256    | 25.5697 ns | 0.7273 ns | 0.1125 ns | 25.6017 ns |      - |         - |

### 3.4 `StringViewExtensionsBenchmarks` (`.NET 11.0`, включая методы `#if NET11_0_OR_GREATER`)

Источник: [`results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-asm.md)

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

### 3.5 `LineAndUtf16EnumeratorBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-asm.md)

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

### 3.6 `Utf8CharEnumeratorBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-asm.md)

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

### 3.7 `ScopedCStringBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-asm.md)

| Method                              | Length | Charset      | Mean       | Error      | StdDev    | Allocated |
|------------------------------------ |------- |------------- |-----------:|-----------:|----------:|----------:|
| **Utf8Scoped_FromString_StackBuffer**   | **16**     | **Ascii**        |   **5.768 ns** |  **0.0490 ns** | **0.0076 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 16     | Ascii        |   3.118 ns |  0.0297 ns | 0.0077 ns |         - |
| Baseline_Marshal_Utf8               | 16     | Ascii        |  23.714 ns |  0.8940 ns | 0.2322 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 16     | Ascii        |   3.599 ns |  0.2089 ns | 0.0542 ns |         - |
| Baseline_Marshal_Utf16              | 16     | Ascii        |  21.759 ns |  0.3254 ns | 0.0504 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **16**     | **MixedUnicode** |  **13.238 ns** |  **0.1694 ns** | **0.0262 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 16     | MixedUnicode |   3.204 ns |  0.0092 ns | 0.0014 ns |         - |
| Baseline_Marshal_Utf8               | 16     | MixedUnicode |  32.723 ns |  4.1935 ns | 1.0890 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 16     | MixedUnicode |   3.506 ns |  0.3369 ns | 0.0521 ns |         - |
| Baseline_Marshal_Utf16              | 16     | MixedUnicode |  23.154 ns |  2.6380 ns | 0.6851 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **96**     | **Ascii**        |   **9.394 ns** |  **0.7916 ns** | **0.1225 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 96     | Ascii        |   3.629 ns |  0.1962 ns | 0.0509 ns |         - |
| Baseline_Marshal_Utf8               | 96     | Ascii        |  27.527 ns |  0.7172 ns | 0.1110 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 96     | Ascii        |   4.470 ns |  0.0296 ns | 0.0046 ns |         - |
| Baseline_Marshal_Utf16              | 96     | Ascii        |  23.832 ns |  3.5785 ns | 0.9293 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **96**     | **MixedUnicode** |  **75.903 ns** |  **0.2521 ns** | **0.0655 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 96     | MixedUnicode |   4.057 ns |  0.0281 ns | 0.0044 ns |         - |
| Baseline_Marshal_Utf8               | 96     | MixedUnicode |  76.101 ns |  0.5092 ns | 0.0788 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 96     | MixedUnicode |   4.536 ns |  0.0365 ns | 0.0056 ns |         - |
| Baseline_Marshal_Utf16              | 96     | MixedUnicode |  22.979 ns |  0.1288 ns | 0.0334 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **1024**   | **Ascii**        |  **60.995 ns** |  **2.1218 ns** | **0.5510 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 1024   | Ascii        |  36.624 ns |  2.5727 ns | 0.6681 ns |         - |
| Baseline_Marshal_Utf8               | 1024   | Ascii        |  34.486 ns |  0.5873 ns | 0.0909 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 1024   | Ascii        |  44.646 ns |  0.3252 ns | 0.0844 ns |         - |
| Baseline_Marshal_Utf16              | 1024   | Ascii        |  36.999 ns |  1.7540 ns | 0.4555 ns |         - |
| **Utf8Scoped_FromString_StackBuffer**   | **1024**   | **MixedUnicode** | **800.547 ns** | **29.1523 ns** | **7.5707 ns** |         **-** |
| Utf8Scoped_FromUtf8Span_StackBuffer | 1024   | MixedUnicode |  44.340 ns |  0.1810 ns | 0.0470 ns |         - |
| Baseline_Marshal_Utf8               | 1024   | MixedUnicode | 606.369 ns |  8.5818 ns | 1.3280 ns |         - |
| Utf16Scoped_FromString_StackBuffer  | 1024   | MixedUnicode |  46.877 ns |  0.3206 ns | 0.0496 ns |         - |
| Baseline_Marshal_Utf16              | 1024   | MixedUnicode |  36.574 ns |  2.0602 ns | 0.5350 ns |         - |

### 3.8 `NativeCStringBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-asm.md)

| Method                              | Length | Mean     | Error     | StdDev   | Gen0   | Allocated |
|------------------------------------ |------- |---------:|----------:|---------:|-------:|----------:|
| **NativeUtf8_FromString_AndDispose**    | **16**     | **46.31 ns** |  **4.143 ns** | **1.076 ns** | **0.0019** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 16     | 41.47 ns |  1.299 ns | 0.201 ns | 0.0017 |      32 B |
| NativeUtf16_FromString_AndDispose   | 16     | 40.25 ns |  0.534 ns | 0.139 ns | 0.0019 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 16     | 43.32 ns |  3.401 ns | 0.526 ns | 0.0018 |      32 B |
| **NativeUtf8_FromString_AndDispose**    | **128**    | **53.96 ns** |  **1.487 ns** | **0.386 ns** | **0.0019** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 128    | 40.19 ns |  0.532 ns | 0.082 ns | 0.0019 |      32 B |
| NativeUtf16_FromString_AndDispose   | 128    | 45.27 ns |  1.270 ns | 0.196 ns | 0.0019 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 128    | 45.47 ns |  2.402 ns | 0.624 ns | 0.0019 |      32 B |
| **NativeUtf8_FromString_AndDispose**    | **2048**   | **97.85 ns** | **14.113 ns** | **3.665 ns** | **0.0015** |      **32 B** |
| NativeUtf8_FromUtf8Span_AndDispose  | 2048   | 60.15 ns |  7.782 ns | 2.021 ns | 0.0018 |      32 B |
| NativeUtf16_FromString_AndDispose   | 2048   | 80.66 ns |  2.195 ns | 0.340 ns | 0.0018 |      32 B |
| TruncationOverhead_WithEmbeddedNull | 2048   | 43.83 ns |  0.367 ns | 0.057 ns | 0.0018 |      32 B |

### 3.9 `NullTerminatedScanAndDecodeBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-asm.md)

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

### 3.10 `MarshallersBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.MarshallersBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md)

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

### 3.11 `HashingAndEqualityBenchmarks` (`.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-asm.md)

| Method                                         | ByteLength | Mean        | Error      | StdDev    | Allocated |
|----------------------------------------------- |----------- |------------:|-----------:|----------:|----------:|
| **NativeUtf8_GetHashCode**                         | **3**          |   **1.3894 ns** |  **0.0722 ns** | **0.0112 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 3          |   3.2463 ns |  0.0581 ns | 0.0090 ns |         - |
| Baseline_ManagedString_GetHashCode             | 3          |   1.6594 ns |  0.0931 ns | 0.0242 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 3          |   0.4593 ns |  0.0197 ns | 0.0030 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 3          |   3.1669 ns |  0.2785 ns | 0.0723 ns |         - |
| **NativeUtf8_GetHashCode**                         | **6**          |   **1.5101 ns** |  **0.2052 ns** | **0.0317 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 6          |   3.7163 ns |  0.1741 ns | 0.0452 ns |         - |
| Baseline_ManagedString_GetHashCode             | 6          |   2.8264 ns |  0.4929 ns | 0.1280 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 6          |   0.4023 ns |  0.0136 ns | 0.0035 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 6          |   2.9730 ns |  0.1307 ns | 0.0202 ns |         - |
| **NativeUtf8_GetHashCode**                         | **64**         |   **9.4531 ns** |  **0.1142 ns** | **0.0177 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 64         |  10.0372 ns |  0.0612 ns | 0.0159 ns |         - |
| Baseline_ManagedString_GetHashCode             | 64         |  27.4756 ns |  1.1008 ns | 0.2859 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 64         |   0.3961 ns |  0.0231 ns | 0.0036 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 64         |   4.1788 ns |  0.0411 ns | 0.0064 ns |         - |
| **NativeUtf8_GetHashCode**                         | **1024**       |  **95.5510 ns** | **13.5270 ns** | **3.5129 ns** |         **-** |
| ReadOnlyUtf8CString_GetHashCode                | 1024       |  98.8185 ns |  4.9535 ns | 1.2864 ns |         - |
| Baseline_ManagedString_GetHashCode             | 1024       | 478.6820 ns | 19.7600 ns | 5.1316 ns |         - |
| StringView_Equals_SameContentDifferentPointers | 1024       |   6.4925 ns |  1.6519 ns | 0.4290 ns |         - |
| CString_Equals_SameContentDifferentPointers    | 1024       |  12.5554 ns |  0.3542 ns | 0.0548 ns |         - |

---

## 4. Сырые таблицы сравнения `.NET 10.0` (Baseline) vs `.NET 11.0`

### 4.1 `StringViewExtensionsBenchmarks` (`.NET 10.0` vs `.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report-github.md)

| Method                                     | Job       | Toolchain | Mean          | Error      | StdDev    | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|------------------------------------------- |---------- |---------- |--------------:|-----------:|----------:|------:|--------:|----------:|----------:|------------:|
| Utf8_Trim_AsciiWhitespace                  | .NET 10.0 | .NET 10.0 |    14.0444 ns |  0.1082 ns | 0.0168 ns |  1.00 |    0.00 |   1,591 B |         - |          NA |
| Utf8_Trim_AsciiWhitespace                  | .NET 11.0 | .NET 11.0 |     3.3067 ns |  0.0456 ns | 0.0118 ns |  0.24 |    0.00 |        NA |         - |          NA |
| Utf8_Trim_UnicodeWhitespace                | .NET 10.0 | .NET 10.0 |    28.2120 ns |  0.1814 ns | 0.0471 ns |  1.00 |    0.00 |   2,817 B |         - |          NA |
| Utf8_Trim_UnicodeWhitespace                | .NET 11.0 | .NET 11.0 |    25.2126 ns |  3.1757 ns | 0.8247 ns |  0.89 |    0.03 |        NA |         - |          NA |
| Utf16_Trim_UnicodeWhitespace               | .NET 10.0 | .NET 10.0 |    10.1656 ns |  0.0670 ns | 0.0104 ns |  1.00 |    0.00 |     539 B |         - |          NA |
| Utf16_Trim_UnicodeWhitespace               | .NET 11.0 | .NET 11.0 |     7.9651 ns |  1.0265 ns | 0.2666 ns |  0.78 |    0.02 |        NA |         - |          NA |
| Baseline_SpanChar_Trim_AsciiWhitespace     | .NET 10.0 | .NET 10.0 |     6.6924 ns |  0.0622 ns | 0.0161 ns |  1.00 |    0.00 |     447 B |         - |          NA |
| Baseline_SpanChar_Trim_AsciiWhitespace     | .NET 11.0 | .NET 11.0 |     6.4698 ns |  0.0767 ns | 0.0199 ns |  0.97 |    0.00 |        NA |         - |          NA |
| Baseline_SpanChar_Trim_UnicodeWhitespace   | .NET 10.0 | .NET 10.0 |    10.2063 ns |  0.6338 ns | 0.0981 ns |  1.00 |    0.01 |     539 B |         - |          NA |
| Baseline_SpanChar_Trim_UnicodeWhitespace   | .NET 11.0 | .NET 11.0 |     7.8373 ns |  1.0885 ns | 0.2827 ns |  0.77 |    0.03 |        NA |         - |          NA |
| Utf8_SequenceEqual_Ascii                   | .NET 10.0 | .NET 10.0 |     1.0252 ns |  0.0260 ns | 0.0040 ns |  1.00 |    0.00 |     470 B |         - |          NA |
| Utf8_SequenceEqual_Ascii                   | .NET 11.0 | .NET 11.0 |     0.8835 ns |  0.0103 ns | 0.0027 ns |  0.86 |    0.00 |        NA |         - |          NA |
| Utf8_Equals_Ordinal_Ascii                  | .NET 10.0 | .NET 10.0 |     1.0395 ns |  0.0998 ns | 0.0259 ns |  1.00 |    0.03 |     470 B |         - |          NA |
| Utf8_Equals_Ordinal_Ascii                  | .NET 11.0 | .NET 11.0 |     0.8000 ns |  0.2028 ns | 0.0527 ns |  0.77 |    0.05 |        NA |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Ascii        | .NET 10.0 | .NET 10.0 |     6.5876 ns |  0.0502 ns | 0.0078 ns |  1.00 |    0.00 |   3,342 B |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Ascii        | .NET 11.0 | .NET 11.0 |     5.9809 ns |  0.0524 ns | 0.0136 ns |  0.91 |    0.00 |        NA |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Cyrillic     | .NET 10.0 | .NET 10.0 |   185.6459 ns |  1.8306 ns | 0.4754 ns |  1.00 |    0.00 |   9,549 B |         - |          NA |
| Utf8_Equals_OrdinalIgnoreCase_Cyrillic     | .NET 11.0 | .NET 11.0 |   171.9704 ns | 18.2343 ns | 4.7354 ns |  0.93 |    0.02 |        NA |         - |          NA |
| Utf16_Equals_OrdinalIgnoreCase_Cyrillic    | .NET 10.0 | .NET 10.0 |   106.5433 ns |  5.3210 ns | 1.3818 ns |  1.00 |    0.02 |   5,641 B |         - |          NA |
| Utf16_Equals_OrdinalIgnoreCase_Cyrillic    | .NET 11.0 | .NET 11.0 |    86.9628 ns |  0.5689 ns | 0.0880 ns |  0.82 |    0.01 |        NA |         - |          NA |
| Utf8_CompareTo_OrdinalIgnoreCase_Ascii     | .NET 10.0 | .NET 10.0 |    42.4541 ns |  2.3102 ns | 0.3575 ns |  1.00 |    0.01 |   3,939 B |         - |          NA |
| Utf8_CompareTo_OrdinalIgnoreCase_Ascii     | .NET 11.0 | .NET 11.0 |    48.0274 ns |  6.8305 ns | 1.7739 ns |  1.13 |    0.04 |        NA |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Ascii    | .NET 10.0 | .NET 10.0 |     9.2950 ns |  1.5985 ns | 0.4151 ns |  1.00 |    0.06 |   2,885 B |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Ascii    | .NET 11.0 | .NET 11.0 |     9.2422 ns |  0.1778 ns | 0.0275 ns |  1.00 |    0.04 |        NA |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic | .NET 10.0 | .NET 10.0 |    64.6658 ns |  0.4414 ns | 0.0683 ns |  1.00 |    0.00 |   7,041 B |         - |          NA |
| Utf8_StartsWith_OrdinalIgnoreCase_Cyrillic | .NET 11.0 | .NET 11.0 |    56.4380 ns |  0.3772 ns | 0.0584 ns |  0.87 |    0.00 |        NA |         - |          NA |
| Utf8_IndexOf_Ordinal_Ascii                 | .NET 10.0 | .NET 10.0 |     3.0405 ns |  0.6260 ns | 0.1626 ns |  1.00 |    0.07 |   1,754 B |         - |          NA |
| Utf8_IndexOf_Ordinal_Ascii                 | .NET 11.0 | .NET 11.0 |     3.0205 ns |  0.0619 ns | 0.0096 ns |  1.00 |    0.05 |        NA |         - |          NA |
| Utf8_IndexOf_OrdinalIgnoreCase_Ascii       | .NET 10.0 | .NET 10.0 |    14.2583 ns |  2.0813 ns | 0.5405 ns |  1.00 |    0.05 |   4,029 B |         - |          NA |
| Utf8_IndexOf_OrdinalIgnoreCase_Ascii       | .NET 11.0 | .NET 11.0 |    14.4007 ns |  0.0998 ns | 0.0259 ns |  1.01 |    0.03 |        NA |         - |          NA |
| Utf8_Contains_OrdinalIgnoreCase_Cyrillic   | .NET 10.0 | .NET 10.0 |   121.6300 ns |  3.6489 ns | 0.9476 ns |  1.00 |    0.01 |  10,126 B |         - |          NA |
| Utf8_Contains_OrdinalIgnoreCase_Cyrillic   | .NET 11.0 | .NET 11.0 |   118.9423 ns |  2.3960 ns | 0.3708 ns |  0.98 |    0.01 |        NA |         - |          NA |
| Utf8_SplitEnumerator_Byte                  | .NET 10.0 | .NET 10.0 |    29.9557 ns |  0.2914 ns | 0.0451 ns |  1.00 |    0.00 |        NA |         - |          NA |
| Utf8_SplitEnumerator_Byte                  | .NET 11.0 | .NET 11.0 |    29.8541 ns |  0.1650 ns | 0.0429 ns |  1.00 |    0.00 |        NA |         - |          NA |
| Utf8_SplitRanges_TrimAndRemoveEmpty        | .NET 10.0 | .NET 10.0 |   155.8101 ns |  1.0994 ns | 0.2855 ns |  1.00 |    0.00 |   5,186 B |         - |          NA |
| Utf8_SplitRanges_TrimAndRemoveEmpty        | .NET 11.0 | .NET 11.0 |    45.4139 ns |  0.0600 ns | 0.0093 ns |  0.29 |    0.00 |        NA |         - |          NA |
| Utf8_SplitAnyRanges_Separators             | .NET 10.0 | .NET 10.0 |    46.8910 ns |  1.6591 ns | 0.4309 ns |  1.00 |    0.01 |   1,612 B |         - |          NA |
| Utf8_SplitAnyRanges_Separators             | .NET 11.0 | .NET 11.0 |    46.9263 ns |  1.4222 ns | 0.3693 ns |  1.00 |    0.01 |        NA |         - |          NA |
| Utf16_SplitRanges_TrimAndRemoveEmpty       | .NET 10.0 | .NET 10.0 |    47.5359 ns |  6.6635 ns | 1.7305 ns |  1.00 |    0.05 |   7,734 B |         - |          NA |
| Utf16_SplitRanges_TrimAndRemoveEmpty       | .NET 11.0 | .NET 11.0 |    44.0036 ns |  0.5367 ns | 0.0830 ns |  0.93 |    0.03 |        NA |         - |          NA |
| Utf8_ToLowerInvariant_Ascii                | .NET 10.0 | .NET 10.0 |    10.0141 ns |  1.5413 ns | 0.4003 ns |  1.00 |    0.05 |   3,126 B |         - |          NA |
| Utf8_ToLowerInvariant_Ascii                | .NET 11.0 | .NET 11.0 |     9.8667 ns |  1.6580 ns | 0.4306 ns |  0.99 |    0.05 |        NA |         - |          NA |
| Utf8_ToUpperInvariant_Cyrillic             | .NET 10.0 | .NET 10.0 | 1,318.3552 ns | 19.0770 ns | 2.9522 ns |  1.00 |    0.00 |   5,208 B |         - |          NA |
| Utf8_ToUpperInvariant_Cyrillic             | .NET 11.0 | .NET 11.0 | 1,192.0231 ns | 34.6907 ns | 9.0091 ns |  0.90 |    0.01 |        NA |         - |          NA |
| Utf8_Replace_CopyByte                      | .NET 10.0 | .NET 10.0 |     1.3017 ns |  0.1378 ns | 0.0358 ns |  1.00 |    0.04 |     519 B |         - |          NA |
| Utf8_Replace_CopyByte                      | .NET 11.0 | .NET 11.0 |     1.0498 ns |  0.0700 ns | 0.0108 ns |  0.81 |    0.02 |        NA |         - |          NA |
| Utf8_ReplaceAny_SearchValues               | .NET 10.0 | .NET 10.0 |    42.5726 ns |  0.3640 ns | 0.0563 ns |  1.00 |    0.00 |   2,031 B |         - |          NA |
| Utf8_ReplaceAny_SearchValues               | .NET 11.0 | .NET 11.0 |    42.4323 ns |  0.2751 ns | 0.0426 ns |  1.00 |    0.00 |        NA |         - |          NA |

### 4.2 `InlineCollectionsBenchmarks` (`.NET 10.0` vs `.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report-github.md)

| Method                                    | Job       | Toolchain | Mean       | Error      | StdDev    | Ratio | RatioSD | Code Size | Gen0   | Allocated | Alloc Ratio |
|------------------------------------------ |---------- |---------- |-----------:|-----------:|----------:|------:|--------:|----------:|-------:|----------:|------------:|
| Init_EmptyDefault_Cap64                   | .NET 10.0 | .NET 10.0 |  1.1034 ns |  0.0698 ns | 0.0181 ns |  1.00 |    0.02 |     162 B |      - |         - |          NA |
| Init_EmptyDefault_Cap64                   | .NET 11.0 | .NET 11.0 |  1.1596 ns |  0.0469 ns | 0.0073 ns |  1.05 |    0.02 |        NA |      - |         - |          NA |
| Init_CollectionExpr_Cap64                 | .NET 10.0 | .NET 10.0 |  5.4704 ns |  0.6118 ns | 0.1589 ns |  1.00 |    0.04 |     756 B |      - |         - |          NA |
| Init_CollectionExpr_Cap64                 | .NET 11.0 | .NET 11.0 |  4.9147 ns |  0.4064 ns | 0.0629 ns |  0.90 |    0.03 |        NA |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap64  | .NET 10.0 | .NET 10.0 |  5.2242 ns |  0.1803 ns | 0.0468 ns |  1.00 |    0.01 |     729 B |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap64  | .NET 11.0 | .NET 11.0 |  5.1836 ns |  0.0310 ns | 0.0048 ns |  0.99 |    0.01 |        NA |      - |         - |          NA |
| Init_EmptyDefault_Cap256                  | .NET 10.0 | .NET 10.0 |  6.1951 ns |  1.7628 ns | 0.2728 ns |  1.00 |    0.06 |     164 B |      - |         - |          NA |
| Init_EmptyDefault_Cap256                  | .NET 11.0 | .NET 11.0 |  5.6197 ns |  0.9672 ns | 0.2512 ns |  0.91 |    0.05 |        NA |      - |         - |          NA |
| Init_CollectionExpr_Cap256                | .NET 10.0 | .NET 10.0 | 15.5952 ns |  0.5092 ns | 0.0788 ns |  1.00 |    0.01 |   1,099 B |      - |         - |          NA |
| Init_CollectionExpr_Cap256                | .NET 11.0 | .NET 11.0 | 14.7449 ns |  0.1438 ns | 0.0223 ns |  0.95 |    0.00 |        NA |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | .NET 10.0 | .NET 10.0 | 15.3442 ns |  0.6040 ns | 0.1569 ns |  1.00 |    0.01 |   1,099 B |      - |         - |          NA |
| Init_CollectionExpr_SkipLocalsInit_Cap256 | .NET 11.0 | .NET 11.0 | 16.5074 ns |  0.3902 ns | 0.0604 ns |  1.08 |    0.01 |        NA |      - |         - |          NA |
| Append64_InlineList                       | .NET 10.0 | .NET 10.0 | 25.1555 ns |  1.1995 ns | 0.3115 ns |  1.00 |    0.02 |     789 B |      - |         - |          NA |
| Append64_InlineList                       | .NET 11.0 | .NET 11.0 | 24.5746 ns |  2.8505 ns | 0.7403 ns |  0.98 |    0.03 |        NA |      - |         - |          NA |
| Append64_InlineListView                   | .NET 10.0 | .NET 10.0 | 26.3496 ns |  1.1020 ns | 0.2862 ns |  1.00 |    0.01 |     801 B |      - |         - |          NA |
| Append64_InlineListView                   | .NET 11.0 | .NET 11.0 | 25.4421 ns |  3.8633 ns | 1.0033 ns |  0.97 |    0.04 |        NA |      - |         - |          NA |
| Append64_Baseline_RawSpan                 | .NET 10.0 | .NET 10.0 | 18.9070 ns |  2.9456 ns | 0.7650 ns |  1.00 |    0.05 |     187 B |      - |         - |          NA |
| Append64_Baseline_RawSpan                 | .NET 11.0 | .NET 11.0 | 18.6002 ns |  3.0861 ns | 0.8014 ns |  0.99 |    0.05 |        NA |      - |         - |          NA |
| Append64_Baseline_ListPreSized            | .NET 10.0 | .NET 10.0 | 25.0821 ns |  0.4588 ns | 0.1192 ns |  1.00 |    0.01 |     230 B |      - |         - |          NA |
| Append64_Baseline_ListPreSized            | .NET 11.0 | .NET 11.0 | 26.5967 ns |  7.7901 ns | 1.2055 ns |  1.06 |    0.04 |        NA |      - |         - |          NA |
| Append64_Baseline_ListAllocating          | .NET 10.0 | .NET 10.0 | 59.6492 ns |  2.1290 ns | 0.5529 ns |  1.00 |    0.01 |   1,933 B | 0.0387 |     648 B |        1.00 |
| Append64_Baseline_ListAllocating          | .NET 11.0 | .NET 11.0 | 63.6834 ns | 17.9956 ns | 4.6734 ns |  1.07 |    0.07 |        NA | 0.0387 |     648 B |        1.00 |
| Sum64_ForIndexer_InlineList               | .NET 10.0 | .NET 10.0 | 11.0353 ns |  1.9581 ns | 0.5085 ns |  1.00 |    0.06 |      63 B |      - |         - |          NA |
| Sum64_ForIndexer_InlineList               | .NET 11.0 | .NET 11.0 | 12.6160 ns |  2.5739 ns | 0.3983 ns |  1.15 |    0.06 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineList                  | .NET 10.0 | .NET 10.0 |  9.5806 ns |  0.7970 ns | 0.1233 ns |  1.00 |    0.02 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineList                  | .NET 11.0 | .NET 11.0 | 10.4284 ns |  2.6486 ns | 0.6878 ns |  1.09 |    0.07 |        NA |      - |         - |          NA |
| Sum64_ForIndexer_InlineListView           | .NET 10.0 | .NET 10.0 | 11.4164 ns |  0.4193 ns | 0.1089 ns |  1.00 |    0.01 |      92 B |      - |         - |          NA |
| Sum64_ForIndexer_InlineListView           | .NET 11.0 | .NET 11.0 | 12.1300 ns |  0.5827 ns | 0.0902 ns |  1.06 |    0.01 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineListView              | .NET 10.0 | .NET 10.0 | 10.4325 ns |  0.6647 ns | 0.1029 ns |  1.00 |    0.01 |        NA |      - |         - |          NA |
| Sum64_Foreach_InlineListView              | .NET 11.0 | .NET 11.0 | 10.9635 ns |  2.6358 ns | 0.6845 ns |  1.05 |    0.06 |        NA |      - |         - |          NA |
| Pass_ByValue_Cap64                        | .NET 10.0 | .NET 10.0 |  2.3906 ns |  0.0471 ns | 0.0122 ns |  1.00 |    0.01 |     633 B |      - |         - |          NA |
| Pass_ByValue_Cap64                        | .NET 11.0 | .NET 11.0 |  5.1610 ns |  0.5704 ns | 0.1481 ns |  2.16 |    0.06 |        NA |      - |         - |          NA |
| Pass_ByIn_Cap64                           | .NET 10.0 | .NET 10.0 |  0.2111 ns |  0.0364 ns | 0.0056 ns |  1.00 |    0.03 |      57 B |      - |         - |          NA |
| Pass_ByIn_Cap64                           | .NET 11.0 | .NET 11.0 |  0.2378 ns |  0.0616 ns | 0.0095 ns |  1.13 |    0.05 |        NA |      - |         - |          NA |
| Pass_ByView_Cap64                         | .NET 10.0 | .NET 10.0 |  1.1528 ns |  0.0682 ns | 0.0105 ns |  1.00 |    0.01 |     159 B |      - |         - |          NA |
| Pass_ByView_Cap64                         | .NET 11.0 | .NET 11.0 |  1.2499 ns |  0.1241 ns | 0.0322 ns |  1.08 |    0.03 |        NA |      - |         - |          NA |
| InsertAt0_NoOverlap_InlineList            | .NET 10.0 | .NET 10.0 |  6.8169 ns |  0.0295 ns | 0.0077 ns |  1.00 |    0.00 |     775 B |      - |         - |          NA |
| InsertAt0_NoOverlap_InlineList            | .NET 11.0 | .NET 11.0 |  7.2182 ns |  1.2562 ns | 0.3262 ns |  1.06 |    0.04 |        NA |      - |         - |          NA |
| InsertAt0_Overlap_InlineList              | .NET 10.0 | .NET 10.0 |  9.2929 ns |  0.0624 ns | 0.0162 ns |  1.00 |    0.00 |     927 B |      - |         - |          NA |
| InsertAt0_Overlap_InlineList              | .NET 11.0 | .NET 11.0 | 12.8207 ns |  0.4949 ns | 0.0766 ns |  1.38 |    0.01 |        NA |      - |         - |          NA |
| InsertAt0_Overlap_InlineListView          | .NET 10.0 | .NET 10.0 | 10.4323 ns |  2.0276 ns | 0.5266 ns |  1.00 |    0.06 |   1,766 B |      - |         - |          NA |
| InsertAt0_Overlap_InlineListView          | .NET 11.0 | .NET 11.0 | 10.1642 ns |  1.3438 ns | 0.2080 ns |  0.98 |    0.05 |        NA |      - |         - |          NA |
| InsertAt0_OverlapTail_InlineListView_Pool | .NET 10.0 | .NET 10.0 | 13.3850 ns |  0.4662 ns | 0.0721 ns |  1.00 |    0.01 |   4,311 B |      - |         - |          NA |
| InsertAt0_OverlapTail_InlineListView_Pool | .NET 11.0 | .NET 11.0 | 14.6655 ns |  0.0880 ns | 0.0136 ns |  1.10 |    0.01 |        NA |      - |         - |          NA |
| RemoveAt0_InlineList                      | .NET 10.0 | .NET 10.0 |  4.9978 ns |  0.0305 ns | 0.0047 ns |  1.00 |    0.00 |     643 B |      - |         - |          NA |
| RemoveAt0_InlineList                      | .NET 11.0 | .NET 11.0 |  5.3131 ns |  0.2107 ns | 0.0547 ns |  1.06 |    0.01 |        NA |      - |         - |          NA |
| RemoveSwap0_InlineList                    | .NET 10.0 | .NET 10.0 |  0.8242 ns |  0.0050 ns | 0.0008 ns |  1.00 |    0.00 |     105 B |      - |         - |          NA |
| RemoveSwap0_InlineList                    | .NET 11.0 | .NET 11.0 |  0.8942 ns |  0.0976 ns | 0.0254 ns |  1.08 |    0.03 |        NA |      - |         - |          NA |
| PopulateAndClear16_BlittableInt64         | .NET 10.0 | .NET 10.0 |  2.6186 ns |  0.0298 ns | 0.0046 ns |  1.00 |    0.00 |     671 B |      - |         - |          NA |
| PopulateAndClear16_BlittableInt64         | .NET 11.0 | .NET 11.0 |  2.8035 ns |  0.3098 ns | 0.0479 ns |  1.07 |    0.02 |        NA |      - |         - |          NA |
| PopulateAndClear16_RefTypeString          | .NET 10.0 | .NET 10.0 |  4.9510 ns |  0.0558 ns | 0.0086 ns |  1.00 |    0.00 |     417 B |      - |         - |          NA |
| PopulateAndClear16_RefTypeString          | .NET 11.0 | .NET 11.0 |  5.4797 ns |  0.6624 ns | 0.1720 ns |  1.11 |    0.03 |        NA |      - |         - |          NA |

### 4.3 `HashingAndEqualityBenchmarks` (`.NET 10.0` vs `.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report-github.md)

| Method                                         | Job       | Toolchain | ByteLength | Mean        | Error      | StdDev    | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|----------------------------------------------- |---------- |---------- |----------- |------------:|-----------:|----------:|------:|--------:|----------:|----------:|------------:|
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **3**          |   **1.6414 ns** |  **0.1626 ns** | **0.0422 ns** |  **1.00** |    **0.03** |     **276 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 3          |   1.5589 ns |  0.1446 ns | 0.0224 ns |  0.95 |    0.03 |        NA |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 3          |   4.0466 ns |  0.3094 ns | 0.0479 ns |  1.00 |    0.01 |     972 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 3          |   3.4890 ns |  0.2896 ns | 0.0448 ns |  0.86 |    0.01 |        NA |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 3          |   1.9042 ns |  0.1483 ns | 0.0230 ns |  1.00 |    0.02 |     304 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 3          |   1.8248 ns |  0.3901 ns | 0.1013 ns |  0.96 |    0.05 |        NA |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 3          |   0.5394 ns |  0.0192 ns | 0.0030 ns |  1.00 |    0.01 |     435 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 3          |   0.5553 ns |  0.1562 ns | 0.0406 ns |  1.03 |    0.07 |        NA |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 3          |   4.2864 ns |  0.2246 ns | 0.0583 ns |  1.00 |    0.02 |   1,139 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 3          |   3.9709 ns |  0.4929 ns | 0.1280 ns |  0.93 |    0.03 |        NA |         - |          NA |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **6**          |   **1.7596 ns** |  **0.2023 ns** | **0.0525 ns** |  **1.00** |    **0.04** |     **311 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 6          |   1.5258 ns |  0.1410 ns | 0.0218 ns |  0.87 |    0.03 |        NA |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 6          |   3.5482 ns |  0.1635 ns | 0.0425 ns |  1.00 |    0.02 |     955 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 6          |   3.5486 ns |  0.8574 ns | 0.2227 ns |  1.00 |    0.06 |        NA |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 6          |   2.8838 ns |  0.4179 ns | 0.0647 ns |  1.00 |    0.03 |     287 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 6          |   2.8096 ns |  0.2682 ns | 0.0415 ns |  0.97 |    0.02 |        NA |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 6          |   0.4145 ns |  0.0532 ns | 0.0082 ns |  1.00 |    0.03 |     435 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 6          |   0.4223 ns |  0.0881 ns | 0.0229 ns |  1.02 |    0.05 |        NA |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 6          |   3.6823 ns |  0.4064 ns | 0.1055 ns |  1.00 |    0.04 |   1,117 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 6          |   3.1368 ns |  0.1136 ns | 0.0176 ns |  0.85 |    0.02 |        NA |         - |          NA |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **64**         |  **10.0546 ns** |  **0.6342 ns** | **0.0981 ns** |  **1.00** |    **0.01** |     **871 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 64         |  10.1836 ns |  1.6063 ns | 0.4172 ns |  1.01 |    0.04 |        NA |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 64         |  11.1838 ns |  1.5970 ns | 0.4147 ns |  1.00 |    0.05 |   1,537 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 64         |  10.4477 ns |  1.0162 ns | 0.2639 ns |  0.94 |    0.04 |        NA |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 64         |  27.2725 ns |  1.2933 ns | 0.2001 ns |  1.00 |    0.01 |     296 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 64         |  27.9852 ns |  2.8004 ns | 0.4334 ns |  1.03 |    0.02 |        NA |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 64         |   0.5327 ns |  0.1371 ns | 0.0356 ns |  1.00 |    0.08 |     444 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 64         |   0.4394 ns |  0.0940 ns | 0.0244 ns |  0.83 |    0.06 |        NA |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 64         |   5.0360 ns |  1.2450 ns | 0.1927 ns |  1.00 |    0.05 |   1,148 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 64         |   4.4459 ns |  0.7427 ns | 0.1929 ns |  0.88 |    0.05 |        NA |         - |          NA |
| **NativeUtf8_GetHashCode**                         | **.NET 10.0** | **.NET 10.0** | **1024**       |  **80.7646 ns** |  **0.4162 ns** | **0.0644 ns** |  **1.00** |    **0.00** |     **871 B** |         **-** |          **NA** |
| NativeUtf8_GetHashCode                         | .NET 11.0 | .NET 11.0 | 1024       |  93.9311 ns |  9.3161 ns | 1.4417 ns |  1.16 |    0.02 |        NA |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 10.0 | .NET 10.0 | 1024       |  87.1406 ns |  5.6680 ns | 1.4720 ns |  1.00 |    0.02 |   1,530 B |         - |          NA |
| ReadOnlyUtf8CString_GetHashCode                | .NET 11.0 | .NET 11.0 | 1024       | 100.6908 ns | 16.5118 ns | 4.2881 ns |  1.16 |    0.05 |        NA |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 10.0 | .NET 10.0 | 1024       | 475.7528 ns |  9.4608 ns | 1.4641 ns |  1.00 |    0.00 |     296 B |         - |          NA |
| Baseline_ManagedString_GetHashCode             | .NET 11.0 | .NET 11.0 | 1024       | 467.0355 ns | 19.7838 ns | 3.0616 ns |  0.98 |    0.01 |        NA |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 10.0 | .NET 10.0 | 1024       |   7.9193 ns |  1.2025 ns | 0.1861 ns |  1.00 |    0.03 |     483 B |         - |          NA |
| StringView_Equals_SameContentDifferentPointers | .NET 11.0 | .NET 11.0 | 1024       |   6.5771 ns |  0.3575 ns | 0.0928 ns |  0.83 |    0.02 |        NA |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 10.0 | .NET 10.0 | 1024       |  14.2236 ns |  3.5586 ns | 0.9241 ns |  1.00 |    0.08 |   1,181 B |         - |          NA |
| CString_Equals_SameContentDifferentPointers    | .NET 11.0 | .NET 11.0 | 1024       |  12.7267 ns |  2.5223 ns | 0.3903 ns |  0.90 |    0.06 |        NA |         - |          NA |

### 4.4 `Utf8CharEnumeratorBenchmarks` (`.NET 10.0` vs `.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report-github.md)

| Method                                | Job       | Toolchain | Length | Charset    | Mean        | Error      | StdDev    | Ratio | RatioSD | Code Size | Gen0   | Allocated | Alloc Ratio |
|-------------------------------------- |---------- |---------- |------- |----------- |------------:|-----------:|----------:|------:|--------:|----------:|-------:|----------:|------------:|
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Ascii**      |    **47.77 ns** |   **1.831 ns** |  **0.283 ns** |  **1.00** |    **0.01** |     **320 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    41.08 ns |   2.123 ns |  0.551 ns |  0.86 |    0.01 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    51.97 ns |   4.963 ns |  1.289 ns |  1.00 |    0.03 |     453 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    92.08 ns |   2.358 ns |  0.612 ns |  1.77 |    0.04 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    40.58 ns |   4.617 ns |  1.199 ns |  1.00 |    0.04 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    40.74 ns |   2.563 ns |  0.666 ns |  1.00 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Ascii      |    35.54 ns |   8.788 ns |  2.282 ns |  1.00 |    0.08 |   5,423 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Ascii      |    36.66 ns |   3.773 ns |  0.980 ns |  1.04 |    0.07 |        NA |      - |         - |          NA |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **Cyrillic**   |    **91.77 ns** |  **18.035 ns** |  **4.684 ns** |  **1.00** |    **0.07** |     **325 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    91.94 ns |   5.104 ns |  1.325 ns |  1.00 |    0.05 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   109.02 ns |   9.374 ns |  1.451 ns |  1.00 |    0.02 |     475 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    97.91 ns |   1.527 ns |  0.236 ns |  0.90 |    0.01 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |   107.63 ns |   9.454 ns |  2.455 ns |  1.00 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |   108.28 ns |   9.413 ns |  2.444 ns |  1.01 |    0.03 |        NA | 0.0165 |     280 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | Cyrillic   |    79.40 ns |   8.430 ns |  2.189 ns |  1.00 |    0.04 |   5,553 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | Cyrillic   |    78.18 ns |   8.847 ns |  2.298 ns |  0.99 |    0.04 |        NA |      - |         - |          NA |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **128**    | **EmojiHeavy** |    **99.59 ns** |   **6.666 ns** |  **1.731 ns** |  **1.00** |    **0.02** |     **336 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   102.28 ns |   9.179 ns |  2.384 ns |  1.03 |    0.03 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   142.29 ns |   8.779 ns |  2.280 ns |  1.00 |    0.02 |     510 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   140.17 ns |  23.122 ns |  3.578 ns |  0.99 |    0.03 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   238.58 ns |  29.014 ns |  7.535 ns |  1.00 |    0.04 |        NA | 0.0162 |     280 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   240.41 ns |  19.775 ns |  3.060 ns |  1.01 |    0.03 |        NA | 0.0166 |     280 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 128    | EmojiHeavy |   128.85 ns |  11.973 ns |  3.109 ns |  1.00 |    0.03 |   5,594 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 128    | EmojiHeavy |   117.93 ns |  28.614 ns |  7.431 ns |  0.92 |    0.06 |        NA |      - |         - |          NA |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Ascii**      |   **535.42 ns** |  **35.814 ns** |  **9.301 ns** |  **1.00** |    **0.02** |     **320 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   583.30 ns |  28.872 ns |  4.468 ns |  1.09 |    0.02 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   798.83 ns |  80.614 ns | 20.935 ns |  1.00 |    0.03 |     453 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   800.70 ns | 140.415 ns | 36.465 ns |  1.00 |    0.05 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   525.37 ns |  98.447 ns | 25.566 ns |  1.00 |    0.06 |        NA | 0.2449 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   532.78 ns | 138.504 ns | 21.434 ns |  1.02 |    0.06 |        NA | 0.2437 |    4120 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Ascii      |   417.12 ns |  34.806 ns |  9.039 ns |  1.00 |    0.03 |   5,776 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Ascii      |   422.33 ns |  34.822 ns |  9.043 ns |  1.01 |    0.03 |        NA |      - |         - |          NA |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **Cyrillic**   | **1,458.40 ns** | **160.519 ns** | **41.686 ns** |  **1.00** |    **0.04** |     **325 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,463.06 ns | 194.187 ns | 50.430 ns |  1.00 |    0.04 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,797.18 ns | 113.826 ns | 17.615 ns |  1.00 |    0.01 |     475 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,582.20 ns | 187.711 ns | 48.748 ns |  0.88 |    0.03 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,670.33 ns | 273.299 ns | 70.975 ns |  1.00 |    0.05 |        NA | 0.2432 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,685.95 ns | 223.444 ns | 58.028 ns |  1.01 |    0.05 |        NA | 0.2392 |    4120 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | Cyrillic   | 1,128.50 ns |  55.714 ns | 14.469 ns |  1.00 |    0.02 |   5,833 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | Cyrillic   | 1,127.76 ns | 192.355 ns | 49.954 ns |  1.00 |    0.04 |        NA |      - |         - |          NA |
| **Foreach_Utf8StringView_RuneEnumerator** | **.NET 10.0** | **.NET 10.0** | **2048**   | **EmojiHeavy** | **1,601.64 ns** | **257.670 ns** | **66.916 ns** |  **1.00** |    **0.05** |     **336 B** |      **-** |         **-** |          **NA** |
| Foreach_Utf8StringView_RuneEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,633.01 ns | 183.611 ns | 47.683 ns |  1.02 |    0.05 |        NA |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 2,189.03 ns | 249.957 ns | 64.913 ns |  1.00 |    0.04 |     479 B |      - |         - |          NA |
| Foreach_Utf8StringView_CharEnumerator | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 2,148.12 ns |  69.124 ns | 10.697 ns |  0.98 |    0.03 |        NA |      - |         - |          NA |
| Baseline_ToString_ThenForeachChar     | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 3,568.09 ns | 149.148 ns | 38.733 ns |  1.00 |    0.01 |        NA | 0.2304 |    4120 B |        1.00 |
| Baseline_ToString_ThenForeachChar     | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 3,515.05 ns |  68.531 ns | 17.797 ns |  0.99 |    0.01 |        NA | 0.2448 |    4120 B |        1.00 |
| Baseline_ArrayPool_EncodingGetChars   | .NET 10.0 | .NET 10.0 | 2048   | EmojiHeavy | 1,745.80 ns | 108.073 ns | 16.724 ns |  1.00 |    0.01 |   5,956 B |      - |         - |          NA |
| Baseline_ArrayPool_EncodingGetChars   | .NET 11.0 | .NET 11.0 | 2048   | EmojiHeavy | 1,718.36 ns |  97.229 ns | 15.046 ns |  0.98 |    0.01 |        NA |      - |         - |          NA |

### 4.5 `ScopedCStringBenchmarks` (`.NET 10.0` vs `.NET 11.0`)

Источник: [`results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report-github.md)

| Method                              | Job       | Toolchain | Length | Charset      | Mean       | Error       | StdDev     | Ratio | RatioSD | Code Size | Allocated | Alloc Ratio |
|------------------------------------ |---------- |---------- |------- |------------- |-----------:|------------:|-----------:|------:|--------:|----------:|----------:|------------:|
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **Ascii**        |   **6.192 ns** |   **0.8053 ns** |  **0.2091 ns** |  **1.00** |    **0.04** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   9.463 ns |   1.0684 ns |  0.2775 ns |  1.53 |    0.06 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   4.462 ns |   1.0826 ns |  0.2812 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.731 ns |   0.6530 ns |  0.1696 ns |  0.84 |    0.06 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  22.963 ns |   0.2691 ns |  0.0416 ns |  1.00 |    0.00 |   2,790 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  23.372 ns |   0.2740 ns |  0.0424 ns |  1.02 |    0.00 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | Ascii        |   3.794 ns |   0.2742 ns |  0.0712 ns |  1.00 |    0.02 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | Ascii        |   3.694 ns |   0.2630 ns |  0.0407 ns |  0.97 |    0.02 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | Ascii        |  24.029 ns |   3.8845 ns |  1.0088 ns |  1.00 |    0.05 |     840 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | Ascii        |  27.415 ns |   7.0808 ns |  1.8389 ns |  1.14 |    0.08 |        NA |         - |          NA |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **16**     | **MixedUnicode** |  **14.231 ns** |   **1.8667 ns** |  **0.2889 ns** |  **1.00** |    **0.03** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  13.292 ns |   1.4234 ns |  0.3697 ns |  0.93 |    0.03 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.289 ns |   0.3783 ns |  0.0585 ns |  1.00 |    0.02 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   7.007 ns |   0.3436 ns |  0.0532 ns |  2.13 |    0.04 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  31.666 ns |   4.8886 ns |  1.2696 ns |  1.00 |    0.05 |   2,796 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  31.416 ns |   4.3004 ns |  0.6655 ns |  0.99 |    0.04 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |   3.851 ns |   0.6627 ns |  0.1721 ns |  1.00 |    0.06 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |   3.995 ns |   1.2272 ns |  0.3187 ns |  1.04 |    0.09 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 16     | MixedUnicode |  24.836 ns |   2.6705 ns |  0.6935 ns |  1.00 |    0.04 |     840 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 16     | MixedUnicode |  23.626 ns |   7.2915 ns |  1.8936 ns |  0.95 |    0.07 |        NA |         - |          NA |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **Ascii**        |   **9.854 ns** |   **2.5114 ns** |  **0.3886 ns** |  **1.00** |    **0.05** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   9.109 ns |   0.5229 ns |  0.0809 ns |  0.93 |    0.03 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   3.807 ns |   0.4820 ns |  0.1252 ns |  1.00 |    0.04 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   3.991 ns |   1.3629 ns |  0.2109 ns |  1.05 |    0.06 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  26.545 ns |   3.4558 ns |  0.8975 ns |  1.00 |    0.04 |   2,964 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  28.497 ns |   2.2624 ns |  0.5875 ns |  1.07 |    0.04 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | Ascii        |   4.806 ns |   0.1093 ns |  0.0284 ns |  1.00 |    0.01 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | Ascii        |   5.846 ns |   0.8872 ns |  0.2304 ns |  1.22 |    0.04 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | Ascii        |  26.541 ns |   2.7128 ns |  0.7045 ns |  1.00 |    0.03 |     853 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | Ascii        |  26.310 ns |   6.2348 ns |  1.6192 ns |  0.99 |    0.06 |        NA |         - |          NA |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **96**     | **MixedUnicode** |  **80.942 ns** |   **4.7683 ns** |  **0.7379 ns** |  **1.00** |    **0.01** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  80.619 ns |   8.0851 ns |  2.0997 ns |  1.00 |    0.03 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   4.396 ns |   0.2693 ns |  0.0417 ns |  1.00 |    0.01 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   4.849 ns |   0.3368 ns |  0.0875 ns |  1.10 |    0.02 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  80.432 ns |   0.7580 ns |  0.1173 ns |  1.00 |    0.00 |   2,775 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  81.854 ns |  10.9773 ns |  1.6988 ns |  1.02 |    0.02 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |   5.110 ns |   1.9210 ns |  0.2973 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |   5.647 ns |   1.3127 ns |  0.3409 ns |  1.11 |    0.09 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 96     | MixedUnicode |  23.939 ns |   2.9124 ns |  0.4507 ns |  1.00 |    0.02 |     853 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 96     | MixedUnicode |  25.469 ns |   1.5143 ns |  0.2343 ns |  1.06 |    0.02 |        NA |         - |          NA |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **Ascii**        |  **61.977 ns** |  **11.0788 ns** |  **2.8771 ns** |  **1.00** |    **0.06** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  61.479 ns |   6.2417 ns |  1.6209 ns |  0.99 |    0.05 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  41.824 ns |  10.4492 ns |  2.7136 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  39.043 ns |  10.1816 ns |  2.6441 ns |  0.94 |    0.08 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  40.305 ns |  11.7532 ns |  3.0523 ns |  1.00 |    0.10 |   2,916 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  33.292 ns |   7.2771 ns |  1.8898 ns |  0.83 |    0.07 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  47.519 ns |  10.6243 ns |  2.7591 ns |  1.00 |    0.08 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  46.558 ns |   6.0422 ns |  1.5691 ns |  0.98 |    0.06 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | Ascii        |  38.026 ns |   6.0692 ns |  1.5762 ns |  1.00 |    0.05 |     842 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | Ascii        |  36.587 ns |   3.1419 ns |  0.8159 ns |  0.96 |    0.04 |        NA |         - |          NA |
| **Utf8Scoped_FromString_StackBuffer**   | **.NET 10.0** | **.NET 10.0** | **1024**   | **MixedUnicode** | **804.818 ns** |  **98.9712 ns** | **25.7025 ns** |  **1.00** |    **0.04** |        **NA** |         **-** |          **NA** |
| Utf8Scoped_FromString_StackBuffer   | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 807.193 ns | 143.7204 ns | 37.3237 ns |  1.00 |    0.05 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  48.796 ns |   7.2014 ns |  1.8702 ns |  1.00 |    0.05 |        NA |         - |          NA |
| Utf8Scoped_FromUtf8Span_StackBuffer | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  44.190 ns |   4.3098 ns |  0.6670 ns |  0.91 |    0.03 |        NA |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode | 626.225 ns | 112.9658 ns | 29.3369 ns |  1.00 |    0.06 |   2,745 B |         - |          NA |
| Baseline_Marshal_Utf8               | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode | 612.654 ns |  33.3528 ns |  5.1614 ns |  0.98 |    0.04 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  44.590 ns |   4.6777 ns |  1.2148 ns |  1.00 |    0.03 |        NA |         - |          NA |
| Utf16Scoped_FromString_StackBuffer  | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  47.007 ns |   0.2786 ns |  0.0431 ns |  1.05 |    0.03 |        NA |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 10.0 | .NET 10.0 | 1024   | MixedUnicode |  35.913 ns |   6.4499 ns |  1.6750 ns |  1.00 |    0.06 |     842 B |         - |          NA |
| Baseline_Marshal_Utf16              | .NET 11.0 | .NET 11.0 | 1024   | MixedUnicode |  35.635 ns |   3.2504 ns |  0.5030 ns |  0.99 |    0.05 |        NA |         - |          NA |

---

## 5. Сырые метрики Roslyn IL (`SharpFFI.Primitives.dll` Release)

### 5.1 Сводные показатели сборок `net10.0` и `net11.0`

| Метрика | `release_net10.0` | `release_net11.0` | Дельта (`net11 - net10`) |
| :--- | ---: | ---: | ---: |
| Пользовательские типы рантайма (без `<Module>`, `<PrivateImplementationDetails>`, C# 15 `<G>$`/`<M>$`) | 43 | 43 | 0 |
| Методы рантайма | 1,354 | 1,400 | +46 |
| Суммарный объём IL-кода методов рантайма | 31,937 B | 33,203 B | +1,266 B |
| Методы с идентичным побайтовым и токен-нормализованным IL между `net10.0` и `net11.0` | 1,354 / 1,354 | 1,354 / 1,354 | 0 расхождений |
| Методы с `MethodImplOptions.AggressiveInlining` (`net11.0`) | — | 1,310 | — |
| Методы с `MethodImplOptions.NoInlining` (`net11.0`) | — | 3 | — |
| Методы с `Default` инлайнингом (`net11.0`) | — | 86 | — |
| Доля методов с `Locals >= 1`, имеющих `localsinit = True` | 100% | 100% | 0% |
| Общее число метаданных типов (включая C# 15 `<G>$`/`<M>$` extension skeletons) | 53 | 53 | 0 |
| Общее число метаданных методов (включая C# 15 `<G>$`/`<M>$` extension skeletons) | 1,899 | 1,989 | +90 |
| Полный размер всех IL-тел в PE-образе | 35,177 B | 36,707 B | +1,530 B |

### 5.2 Методы с `[AggressiveInlining]` размером `> 64 B` IL (`release_net11.0`)

| Тип | Сигнатура метода | Размер IL (B) | `MaxStack` | Локальные переменные (`localsinit`) |
| :--- | :--- | ---: | ---: | :--- |
| `Utf8CharEnumerator` | `bool MoveNext()` | 195 | 3 | `4 (init)` |
| `Utf8StringView` | `static int GetHashCode(ReadOnlySpan<byte> span)` | 181 | 5 | `6 (init)` |
| `InlineList<TItem, TBuffer>` | `void Insert(int index, ref TItem item)` | 147 | 4 | `4 (init)` |
| `InlineList<TItem, TBuffer>` | `void RemoveRange(int index, int count)` | 127 | 4 | `3 (init)` |
| `InlineListView<TItem>` | `void Insert(int index, ref TItem item)` | 125 | 4 | `4 (init)` |
| `InlineList<TItem, TBuffer>` | `void InsertNoOverlap(int index, ReadOnlySpan<TItem> items)` | 120 | 4 | `2 (init)` |
| `Bool8` | `static ReadOnlySpan<byte> TrimWhiteSpaceAndNull(ReadOnlySpan<byte> utf8Text)` | 119 | 4 | `6 (init)` |
| `InlineList<TItem, TBuffer>` | `void RemoveAt(int index)` | 119 | 4 | `3 (init)` |
| `Utf8StringViewExtensions` | `static int Split(Utf8StringView view, Span<Range> destination, ReadOnlySpan<byte> separator, StringSplitOptions options)` | 113 | 6 | `3 (init)` |
| `Utf8StringViewExtensions` | `static int SplitAny(Utf8StringView view, Span<Range> destination, ReadOnlySpan<byte> separators, StringSplitOptions options)` | 113 | 6 | `3 (init)` |
| `InlineList<TItem, TBuffer>` | `TItem RemoveSwap(int index)` | 113 | 3 | `3 (init)` |
| `InlineListView<TItem>` | `void RemoveRange(int index, int count)` | 107 | 4 | `4 (init)` |
| `InlineListView<TItem>` | `TItem RemoveSwap(int index)` | 104 | 3 | `4 (init)` |
| `InlineList<TItem, TBuffer>` | `void .ctor(ReadOnlySpan<TItem> items)` | 102 | 3 | `0` |
| `InlineListView<TItem>` | `void RemoveAt(int index)` | 99 | 4 | `4 (init)` |
| `Utf8StringViewExtensions` | `static int Split(ReadOnlyUtf8StringView view, Span<Range> destination, ReadOnlySpan<byte> separator, StringSplitOptions options)` | 98 | 6 | `3 (init)` |
| `Utf8StringViewExtensions` | `static int SplitAny(ReadOnlyUtf8StringView view, Span<Range> destination, ReadOnlySpan<byte> separators, StringSplitOptions options)` | 98 | 6 | `3 (init)` |
| `InlineListView<TItem>` | `void Insert(int index, ReadOnlySpan<TItem> items)` | 94 | 5 | `2 (init)` |
| `InlineListView<TItem>` | `void InsertNoOverlap(int count, int index, ReadOnlySpan<TItem> items)` | 93 | 4 | `2 (init)` |
| `InlineList<TItem, TBuffer>` | `bool TryAppend(ReadOnlySpan<TItem> items)` | 91 | 4 | `0` |
| `InlineList<TItem, TBuffer>` | `bool TryPop(ref TItem item)` | 80 | 4 | `2 (init)` |
| `InlineListView<TItem>` | `bool TryAppend(ReadOnlySpan<TItem> items)` | 78 | 4 | `1 (init)` |
| `NativeUtf8CString` | `static int Compare(NativeUtf8CString left, NativeUtf8CString right)` | 77 | 2 | `1 (init)` |
| `NativeUtf16CString` | `static int Compare(NativeUtf16CString left, NativeUtf16CString right)` | 77 | 2 | `1 (init)` |
| `Utf8ScopedCString` | `int CompareTo(Utf8ScopedCString other)` | 76 | 2 | `1 (init)` |
| `Utf16ScopedCString` | `int CompareTo(Utf16ScopedCString other)` | 76 | 2 | `1 (init)` |
| `Utf8ScopedCString` | `bool Equals(Utf8ScopedCString other)` | 73 | 2 | `1 (init)` |
| `Utf16ScopedCString` | `bool Equals(Utf16ScopedCString other)` | 73 | 2 | `1 (init)` |
| `InlineListView<TItem>` | `bool TryPop(ref TItem item)` | 72 | 2 | `3 (init)` |
| `InlineList<TItem, TBuffer>` | `void Append(ReadOnlySpan<TItem> items)` | 71 | 4 | `0` |
| `InlineList<TItem, TBuffer>` | `TItem Pop()` | 71 | 4 | `3 (init)` |
| `NativeUtf8CString` | `bool Equals(NativeUtf8CString other)` | 70 | 2 | `1 (init)` |
| `NativeUtf16CString` | `bool Equals(NativeUtf16CString other)` | 70 | 2 | `1 (init)` |
| `Utf8RuneEnumerator` | `bool MoveNext()` | 67 | 3 | `1 (init)` |
| `Utf16RuneEnumerator` | `bool MoveNext()` | 67 | 3 | `1 (init)` |
| `InlineListView<TItem>` | `TItem Pop()` | 66 | 2 | `3 (init)` |

### 5.3 Методы с `Default` / `[NoInlining]` размером `>= 15 B` IL (`release_net11.0`)

| Тип | Сигнатура метода | Размер IL (B) | Флаг | `MaxStack` | Локальные переменные (`localsinit`) | EH |
| :--- | :--- | ---: | :--- | ---: | :--- | ---: |
| `Utf8StringViewExtensions` | `static int ChangeCaseCore(ReadOnlySpan<byte>, Span<byte>, CultureInfo, bool, bool)` | 576 | `Default` | 3 | `15 (init)` | 1 |
| `Utf8StringViewExtensions` | `static int ChangeCaseOrdinalCore(ReadOnlySpan<byte>, Span<byte>, bool)` | 488 | `Default` | 4 | `15 (init)` | 1 |
| `Utf8StringViewExtensions` | `static int CompareToCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 463 | `Default` | 6 | `13 (init)` | 1 |
| `Utf8StringViewExtensions` | `static int SplitCore(ReadOnlySpan<byte>, Span<Range>, SplitMode, byte, ReadOnlySpan<byte>, StringSplitOptions)` | 446 | `Default` | 6 | `10 (init)` | 0 |
| `Utf8LineEnumerator` | `bool MoveNext()` | 438 | `Default` | 4 | `6 (init)` | 0 |
| `Utf8StringViewExtensions` | `static bool EndsWithCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 373 | `Default` | 6 | `9 (init)` | 1 |
| `Utf8StringViewExtensions` | `static bool StartsWithCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 366 | `Default` | 6 | `9 (init)` | 1 |
| `Utf8StringViewExtensions` | `static int IndexOfCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 352 | `Default` | 6 | `10 (init)` | 1 |
| `Utf8StringViewExtensions` | `static int LastIndexOfCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 352 | `Default` | 6 | `10 (init)` | 1 |
| `Utf8StringViewExtensions` | `static bool EqualsCore(ReadOnlySpan<byte>, ReadOnlySpan<byte>, StringComparison)` | 334 | `Default` | 6 | `9 (init)` | 1 |
| `InlineListView<TItem>` | `void InsertOverlapping(int, int, ReadOnlySpan<TItem>, int)` | 325 | `NoInlining` | 6 | `8 (init)` | 1 |
| `Utf16ScopedCString` | `static Utf16ScopedCString FromUtf8Span(ReadOnlySpan<byte>, Span<char>)` | 209 | `Default` | 4 | `7 (init)` | 0 |
| `Utf8ScopedCString` | `static Utf8ScopedCString FromUtf16Span(ReadOnlySpan<char>, Span<byte>)` | 199 | `Default` | 4 | `7 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAsciiIgnoreCase(ReadOnlySpan<byte>, ReadOnlySpan<byte>)` | 194 | `Default` | 4 | `10 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAsciiIgnoreCase(ReadOnlySpan<byte>, ReadOnlySpan<byte>)` | 188 | `Default` | 3 | `9 (init)` | 0 |
| `Utf8StringViewExtensions` | `static bool TryFindNextSeparator(ReadOnlySpan<byte>, SplitMode, byte, ReadOnlySpan<byte>, ref int, ref int)` | 184 | `Default` | 3 | `1 (init)` | 0 |
| `InlineListView<TItem>` | `string ToString()` | 159 | `Default` | 3 | `3 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int FindLastNonWhiteSpace(ReadOnlySpan<byte>, ref int)` | 145 | `Default` | 3 | `5 (init)` | 0 |
| `Utf8String` | `static Utf8String Concat(Utf8String, Utf8String)` | 123 | `Default` | 3 | `4 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAnyExceptWhiteSpaceCore(ReadOnlySpan<byte>)` | 119 | `Default` | 3 | `4 (init)` | 0 |
| `Utf16ScopedCString` | `static Utf16ScopedCString FromUtf16Span(ReadOnlySpan<char>, Span<char>)` | 117 | `Default` | 4 | `6 (init)` | 0 |
| `InlineList<TItem, TBuffer>` | `string ToString()` | 113 | `Default` | 3 | `2 (init)` | 0 |
| `Utf8ScopedCString` | `static Utf8ScopedCString FromUtf8Span(ReadOnlySpan<byte>, Span<byte>)` | 111 | `Default` | 4 | `6 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyWhiteSpaceCore(ReadOnlySpan<byte>)` | 104 | `Default` | 3 | `6 (init)` | 0 |
| `Utf8String` | `static Utf8String Concat(ReadOnlySpan<byte>, ReadOnlySpan<byte>)` | 102 | `Default` | 3 | `2 (init)` | 0 |
| `NativeUtf16CString` | `static NativeUtf16CString FromUtf8Span(ReadOnlySpan<byte>)` | 99 | `Default` | 3 | `4 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAnyWhiteSpaceCore(ReadOnlySpan<byte>)` | 97 | `Default` | 3 | `5 (init)` | 0 |
| `NativeUtf8CString` | `static NativeUtf8CString FromUtf16Span(ReadOnlySpan<char>)` | 96 | `Default` | 3 | `4 (init)` | 0 |
| `Utf8StringViewExtensions` | `static SearchValues<byte> CreateAsciiWhiteSpaceOrNonAscii()` | 86 | `Default` | 3 | `3 (init)` | 0 |
| `Utf8StringViewExtensions` | `static Range TrimRange(ReadOnlySpan<byte>, int, int)` | 86 | `Default` | 4 | `5 (init)` | 0 |
| `Bool8` | `static bool TryParse(ReadOnlySpan<byte>, ref Bool8)` | 83 | `Default` | 3 | `0` | 0 |
| `NativeUtf16CString` | `static NativeUtf16CString FromUtf16Span(ReadOnlySpan<char>)` | 80 | `Default` | 3 | `4 (init)` | 0 |
| `NativeUtf8CString` | `static NativeUtf8CString FromUtf8Span(ReadOnlySpan<byte>)` | 75 | `Default` | 3 | `4 (init)` | 0 |
| `Utf8String` | `static Utf8String FromUtf16Span(ReadOnlySpan<char>)` | 68 | `Default` | 5 | `2 (init)` | 0 |
| `Utf8String` | `static Utf8String Create<TState>(int, TState, SpanAction<byte, TState>)` | 62 | `Default` | 4 | `1 (init)` | 0 |
| `Utf8String` | `static Utf8String FromUtf8Span(ReadOnlySpan<byte>)` | 57 | `Default` | 3 | `2 (init)` | 0 |
| `Utf8StringMarshaller` | `static byte* ConvertToUnmanaged(Utf8String)` | 57 | `Default` | 3 | `2 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int CharIndexToUtf8ByteIndex(ReadOnlySpan<byte>, int)` | 54 | `Default` | 3 | `4 (init)` | 0 |
| `Utf8String` | `static Utf8String FromPointerLength(byte*, int)` | 49 | `Default` | 8 | `0` | 0 |
| `Utf8StringView` | `static int GetHashCodeLong(ReadOnlySpan<byte>)` | 24 | `NoInlining` | 2 | `1 (init)` | 0 |
| `Utf8CharEnumerator` | `void .ctor(ReadOnlySpan<byte>)` | 29 | `Default` | 8 | `0` | 0 |
| `Utf8ScopedCString` | `static Utf8ScopedCString FromString(string, Span<byte>)` | 24 | `Default` | 8 | `0` | 0 |
| `Utf16ScopedCString` | `static Utf16ScopedCString FromString(string, Span<char>)` | 24 | `Default` | 8 | `0` | 0 |
| `InlineList<TItem, TBuffer>` | `void InsertOverlapping(int, ReadOnlySpan<TItem>)` | 23 | `NoInlining` | 3 | `1 (init)` | 0 |
| `NativeUtf8CString` | `static NativeUtf8CString FromString(string)` | 23 | `Default` | 8 | `0` | 0 |
| `NativeUtf16CString` | `static NativeUtf16CString FromString(string)` | 23 | `Default` | 8 | `0` | 0 |
| `Utf8RuneEnumerator` | `void .ctor(ReadOnlySpan<byte>)` | 20 | `Default` | 8 | `0` | 0 |
| `Utf16RuneEnumerator` | `void .ctor(ReadOnlySpan<char>)` | 20 | `Default` | 8 | `0` | 0 |
| `Utf16CharEnumerator` | `void .ctor(ReadOnlySpan<char>)` | 15 | `Default` | 8 | `0` | 0 |

### 5.4 Методы, эксклюзивные для `.NET 11.0` (`#if NET11_0_OR_GREATER`, 46 методов)

| Тип | Сигнатура метода | Размер IL (B) | Флаг | `MaxStack` | Локальные переменные (`localsinit`) | EH |
| :--- | :--- | ---: | :--- | ---: | :--- | ---: |
| `Utf8StringViewExtensions` | `static int IndexOfAnyWhiteSpace(ReadOnlyUtf8StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAnyExceptWhiteSpace(ReadOnlyUtf8StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyWhiteSpace(ReadOnlyUtf8StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyExceptWhiteSpace(ReadOnlyUtf8StringView)` | 14 | `AggressiveInlining` | 2 | `1 (init)` | 0 |
| `Utf8StringViewExtensions` | `static bool ContainsAnyWhiteSpace(ReadOnlyUtf8StringView)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Min(ReadOnlyUtf8StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Min(ReadOnlyUtf8StringView, IComparer<byte>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Max(ReadOnlyUtf8StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Max(ReadOnlyUtf8StringView, IComparer<byte>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int ToLowerOrdinal(ReadOnlyUtf8StringView, Span<byte>)` | 14 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int ToUpperOrdinal(ReadOnlyUtf8StringView, Span<byte>)` | 14 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAnyWhiteSpace(Utf8StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int IndexOfAnyExceptWhiteSpace(Utf8StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyWhiteSpace(Utf8StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyExceptWhiteSpace(Utf8StringView)` | 19 | `AggressiveInlining` | 2 | `1 (init)` | 0 |
| `Utf8StringViewExtensions` | `static bool ContainsAnyWhiteSpace(Utf8StringView)` | 23 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Min(Utf8StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Min(Utf8StringView, IComparer<byte>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Max(Utf8StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static byte Max(Utf8StringView, IComparer<byte>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int ToLowerOrdinal(Utf8StringView, Span<byte>)` | 19 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int ToUpperOrdinal(Utf8StringView, Span<byte>)` | 19 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf8StringViewExtensions` | `static int LastIndexOfAnyWhiteSpaceCore(ReadOnlySpan<byte>)` | 104 | `Default` | 3 | `6 (init)` | 0 |
| `Utf8StringViewExtensions` | `static int ChangeCaseOrdinalCore(ReadOnlySpan<byte>, Span<byte>, bool)` | 488 | `Default` | 4 | `15 (init)` | 1 |
| `Utf16StringViewExtensions` | `static int IndexOfAnyWhiteSpace(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int IndexOfAnyExceptWhiteSpace(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int LastIndexOfAnyWhiteSpace(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int LastIndexOfAnyExceptWhiteSpace(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static bool ContainsAnyWhiteSpace(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Min(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Min(ReadOnlyUtf16StringView, IComparer<char>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Max(ReadOnlyUtf16StringView)` | 12 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Max(ReadOnlyUtf16StringView, IComparer<char>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int ToLowerOrdinal(ReadOnlyUtf16StringView, Span<char>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int ToUpperOrdinal(ReadOnlyUtf16StringView, Span<char>)` | 13 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int IndexOfAnyWhiteSpace(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int IndexOfAnyExceptWhiteSpace(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int LastIndexOfAnyWhiteSpace(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int LastIndexOfAnyExceptWhiteSpace(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static bool ContainsAnyWhiteSpace(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Min(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Min(Utf16StringView, IComparer<char>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Max(Utf16StringView)` | 17 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static char Max(Utf16StringView, IComparer<char>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int ToLowerOrdinal(Utf16StringView, Span<char>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
| `Utf16StringViewExtensions` | `static int ToUpperOrdinal(Utf16StringView, Span<char>)` | 18 | `AggressiveInlining` | 8 | `0` | 0 |
