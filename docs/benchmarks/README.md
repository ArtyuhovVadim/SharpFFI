# Бенчмарки и аудит производительности SharpFFI.Primitives

В данной директории собраны эталонные замеры производительности (CPU), аллокаций памяти (GC), метрик промежуточного кода (Roslyn IL) и дизассемблированного машинного кода (`RyuJIT x86-64-v4` / `AVX-512`) библиотеки `SharpFFI.Primitives` на рантаймах **.NET 11.0** и **.NET 10.0**.

> [!IMPORTANT]
> Таблицы в [**`RAW_RESULTS.md`**](RAW_RESULTS.md) и файлы в [**`results/`**](results/) фиксируют базовый срез *до* проведения оптимизаций. Все задачи уровней `P0`–`P2` из [**`OPTIMIZATION_AUDIT.md`**](OPTIMIZATION_AUDIT.md) закрыты на ветке `optimization` — сводка выполненных и отменённых пунктов приведена в разделах 5 и 7 отчёта [**`OPTIMIZATION_AUDIT.md`**](OPTIMIZATION_AUDIT.md), а дальнейшие задачи проекта вынесены в [**`docs/TODO.md`**](../TODO.md).

---

## Навигация по отчётам

| Документ | Назначение |
| :--- | :--- |
| [**`RAW_RESULTS.md`**](RAW_RESULTS.md) | **Сырые результаты прогонов**: конфигурация стенда, полные сводные таблицы BenchmarkDotNet по всем 11 сьютам на `.NET 11.0`, полные таблицы сравнения `.NET 10.0` vs `.NET 11.0`, объективные метрики Roslyn IL и реестр всех артефактов (`-asm.md`, `.csv`, `.html`) без интерпретаций. |
| [**`OPTIMIZATION_AUDIT.md`**](OPTIMIZATION_AUDIT.md) | **Инженерный аудит и план оптимизаций**: сквозной разбор по 4 подсистемам (`C# -> Roslyn IL -> RyuJIT x86-64-v4 / AVX-512 ASM`), анализ инлайнинга, bounds checks и аллокаций, сравнение кодогенерации `.NET 10` и `.NET 11`, список оптимальных участков и приоритизированный Roadmap (`P0 / P1 / P2`, Non-Breaking vs Breaking/API). |
| [**`results/`**](results/) | **Первичные артефакты BenchmarkDotNet**: 59 файлов выгрузки (`.md`, `.csv`, `.html`, дизассемблирование `*-asm.md` и сравнительные прогоны `*-net10-vs-net11-*`). |

---

## Стенд и параметры запуска

```text
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.10075)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
HardwareIntrinsics : AVX-512 (F+BW+CD+DQ+VL+VBMI+VBMI2+BITALG+VNNI+VPOPCNTDQ+IFMA), AVX2, BMI1/2
```

Поддерживаемые CLI-флаги раннера `src/SharpFFI.Benchmarks` (свободно комбинируются со стандартными аргументами BenchmarkDotNet, такими как `--filter`):

```powershell
# Основной сбалансированный прогон на .NET 11.0 (Warmup=3, IterationCount=5, IterationTime=200ms)
dotnet run -c Release --framework net11.0 --project src/SharpFFI.Benchmarks -- --balanced --filter *

# Прямое сравнение .NET 10.0 (baseline) против .NET 11.0 с экспортом x86-64-v4 ASM
dotnet run -c Release --framework net11.0 --project src/SharpFFI.Benchmarks -- --compare-net10-net11 --balanced --disasm --filter *InlineCollections*

# Изолированный прогон на .NET 10.0 с выгрузкой дизассемблированного кода (*-asm.md)
dotnet run -c Release --framework net11.0 --project src/SharpFFI.Benchmarks -- --balanced --net10 --disasm --filter *
```

---

## Индекс наборов бенчмарков (11 сьютов)

| № | Сьют бенчмарков | Подсистема и покрытие | .NET 11.0 (MD / HTML / CSV) | RyuJIT ASM (`x86-64-v4`) | Сравнение `.NET 10` vs `.NET 11` |
| :-: | :--- | :--- | :---: | :---: | :---: |
| 1 | **`InlineCollectionsBenchmarks`** | `InlineList<T, TBuf>`, `InlineListView<T>`, `InlineBuffer64/256`: инициализация (`default` vs `new(default)` с `SkipLocalsInit`), `Append`, индексатор vs `foreach`, передача `in`/по значению, `Insert` (overlap/non-overlap), `RemoveAt`/`RemoveSwap`, `Clear` | [MD](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report.csv) |
| 2 | **`BooleanAndFormattingBenchmarks`** | `Bool8`, `Bool32`, маршаллеры, `Equals`/`<`/`CompareTo`, `TryParse` (`"True"u8`, `"  False  \0"u8`), безаллокационное форматирование `IUtf8SpanFormattable` / `ISpanFormattable` | [MD](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-asm.md) | — |
| 3 | **`Utf8StringBenchmarks`** | `Utf8String`: `FromString`, `FromUtf8Span`, `FromPointer`, `Create`, `Concat`, `Span`, `GetPinnableReference` (`fixed`), `Equals`, `GetHashCode` | [MD](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-asm.md) | — |
| 4 | **`StringViewExtensionsBenchmarks`** | `Utf8StringViewExtensions` & `Utf16StringViewExtensions`: `Trim`, `Equals`/`StartsWith`/`CompareTo`/`IndexOf`/`Contains` (`Ordinal` & `OrdinalIgnoreCase`), `Split`/`SplitAny`, `ToLower`/`ToUpper` (`Invariant` & `.NET 11` `Ordinal`), `IndexOfAnyWhiteSpace`, `Min`/`Max`, `Replace` | [MD](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report.csv) |
| 5 | **`LineAndUtf16EnumeratorBenchmarks`** | `Utf8LineEnumerator` (ASCII `\n`/`\r\n`, кириллица, ложноположительные лид-байты `0xC2`/`0xE2`), `Utf16RuneEnumerator`, `Utf16CharEnumerator` | [MD](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-asm.md) | — |
| 6 | **`Utf8CharEnumeratorBenchmarks`** | Безаллокационный обход UTF-8 через `Utf8RuneEnumerator` и `Utf8CharEnumerator` (ASCII, Cyrillic, EmojiHeavy) против `ToString()` и `ArrayPool` | [MD](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report.csv) |
| 7 | **`ScopedCStringBenchmarks`** | `Utf8ScopedCString` & `Utf16ScopedCString` (`stackalloc` fast-path, эвристика `96` символов и fallback на `NativeMemory`) против `Marshal.StringToCoTaskMemUTF8` / `StringToHGlobalUni` | [MD](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report.csv) |
| 8 | **`NativeCStringBenchmarks`** | Жизненный цикл `NativeUtf8CString` & `NativeUtf16CString` (`NativeMemory.Alloc`/`Free`, усечение встроенного `\0`) | [MD](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-asm.md) | — |
| 9 | **`NullTerminatedScanAndDecodeBenchmarks`** | Векторное сканирование `\0` (`AsReadOnlyView`) и декодирование `ToString()` против `Marshal.PtrToStringUTF8` / `PtrToStringUni` | [MD](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-asm.md) | — |
| 10 | **`MarshallersBenchmarks`** | `Utf8StringMarshaller` (pinning fast-path vs `ConvertToUnmanaged`), возврат через `Utf8CStringMarshaller.ReadOnly` + `ToUtf8String()`, `Utf16CStringMarshaller` против BCL `Utf8StringMarshaller.ManagedToUnmanagedIn`, граница `GetHashCode` | [MD](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md) | — |
| 11 | **`HashingAndEqualityBenchmarks`** | Гибридное хеширование (`<= 16 B` switch vs `> 16 B` `HashCode.AddBytes`) и векторное сравнение `StringView` / `CString` на размерах `3, 6, 64, 1024 B` | [MD](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md) · [HTML](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.html) · [CSV](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.csv) | [ASM](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-asm.md) | [MD](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report-github.md) · [HTML](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report.html) · [CSV](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report.csv) |

---

## Ключевые ориентиры по детальным документам

- Все первичные цифры замеров без комментариев и оценок сведены в [**`RAW_RESULTS.md`**](RAW_RESULTS.md).
- Инженерный разбор узких мест, листинги IL/ASM и пошаговый план оптимизаций (`P0 / P1 / P2`) представлены в [**`OPTIMIZATION_AUDIT.md`**](OPTIMIZATION_AUDIT.md).
