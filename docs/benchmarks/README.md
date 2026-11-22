# Эталонные замеры производительности SharpFFI.Primitives (BenchmarkDotNet)

В данной директории сохранены результаты эталонного прогона бенчмарков производительности (CPU) и потребления памяти (GC) библиотеки `SharpFFI.Primitives` на современных рантаймах **.NET 10.0** и **.NET 11.0**.

---

## 1. Метаданные тестового прогона

| Параметр | Значение |
| :--- | :--- |
| **Дата и время тестирования** | 21 ноября 2026 г., 22:36 — 22:56 (MSK / UTC+3) |
| **Длительность прогона** | ~20 минут (214 бенчмарков в изолированных процессах `.NET 10.0` и `.NET 11.0`) |
| **Базовый коммит ветки** | `1e8df23` (`dev`, модернизированная версия `SharpFFI.Primitives` под C# 15 / .NET 10–11) |
| **Состояние репозитория** | Полный набор UTF-8 / UTF-16 примитивов, маршаллеров и перечислителей (`182 / 182` unit-тестов) |

---

## 2. Аппаратное и программное окружение

```text
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26300.9974)
AMD Ryzen 7 9700X 3.80GHz, 1 CPU, 16 logical and 8 physical cores
.NET SDK 11.0.100
  [Host]    : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
  .NET 10.0 : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v4
  .NET 11.0 : .NET 11.0.0 (11.0.0, 11.0.26.53018), X64 RyuJIT x86-64-v4
```

Запуск двух рантаймов одновременно:

```powershell
dotnet run -c Release --framework net11.0 --project src/SharpFFI.Benchmarks -- --compare-net10-net11 --filter *
```

---

## 3. Наборы бенчмарков и ссылки на отчеты

Все детальные отчеты лежат в подпапке [`results/`](results/):

| Сьют бенчмарков | Что тестирует | Отчет GitHub (.md) | Интерактивный (.html) | Сырые данные (.csv) |
| :--- | :--- | :---: | :---: | :---: |
| **`ScopedCStringBenchmarks`** | Маршалинг входных строк через `stackalloc` буфер, однопроходную эвристику vs fallback на `NativeMemory` vs `Marshal.StringToCoTaskMemUTF8` / `StringToHGlobalUni` | [MD](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md) | [HTML](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.html) | [CSV](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report.csv) |
| **`NativeCStringBenchmarks`** | Жизненный цикл строк в нативной куче (`NativeMemory.Alloc`/`Free`), замер аллокаций и усечение хвоста при наличии `\0` | [MD](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md) | [HTML](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.html) | [CSV](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report.csv) |
| **`NullTerminatedScanAndDecodeBenchmarks`** | Сканирование нуль-терминатора (`MemoryMarshal.CreateReadOnlySpanFromNullTerminated`), декодирование строк с неизвестной vs известной длиной против `Marshal.PtrToStringUTF8` / `PtrToStringUni` | [MD](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md) | [HTML](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.html) | [CSV](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report.csv) |
| **`Utf8CharEnumeratorBenchmarks`** | Безаллокационный обход UTF-8 через `EnumerateRunes()` (`Utf8RuneEnumerator`) и `EnumerateChars()` (`Utf8CharEnumerator`) на ASCII, Cyrillic и Emoji против `ToString()` и `ArrayPool` | [MD](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md) | [HTML](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.html) | [CSV](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report.csv) |
| **`HashingAndEqualityBenchmarks`** | Гибридное хеширование (`HashCode.Combine` fast-path для `<= 16 B` + SIMD `HashCode.AddBytes` для `> 16 B`) на границах `3, 6, 64, 1024 B` и векторное сравнение `StringView` / `CString` | [MD](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md) | [HTML](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.html) | [CSV](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report.csv) |

---

## 4. Главные выводы по результатам

1. **Zero-Allocation при маршалинге строк (`Utf8ScopedCString` / `Utf16ScopedCString`)**:
   - При использовании стекового буфера (`stackalloc`) передача коротких и средних строк занимает **`3.1–6.0 нс`** при **`0 B` аллокаций в куче GC**.
   - Стандартные `Marshal.StringToCoTaskMemUTF8` и `Marshal.StringToHGlobalUni` работают в **4–14 раз медленнее** (`22–81 нс`).
2. **Гибридное хеширование без компромиссов (`GetHashCode`)**:
   - Регистровый fast-path (`<= 16 B`) считает хеш коротких ключей за **`2.15–2.30 нс`** (`NativeUtf8CString`) и **`3.28–3.63 нс`** (`ReadOnlyUtf8CString` вместе со сканированием `\0`), обходя `string.GetHashCode()` уже с 6 байт.
   - На строках `64–1024 B` векторизованный `HashCode.AddBytes` работает за **`9.45 нс`** и **`80.8 нс`** — в **2.8×–5.8× быстрее** `string.GetHashCode()`.
3. **Итерация `EnumerateRunes()` и `EnumerateChars()` на `.NET 11.0`**:
   - Полностью исключает аллокации (`0 B` против `280–4120 B` у `ToString()`).
   - На `.NET 11.0` за счет улучшений RyuJIT `EnumerateRunes()` ускоряется еще на **11–20%** относительно `.NET 10.0` на ASCII (`598 нс` на 2 КБ), а на строках с эмодзи/суррогатами (`94.8 нс` / `1514 нс`) обгоняет даже пакетную декодировку через `ArrayPool + Encoding.UTF8.GetChars` (`114–122 нс` / `1715 нс`).
4. **Векторное сканирование `\0` и сравнение (`AVX-512`)**:
   - Сравнение `ReadOnlyUtf8StringView.Equals` выполняется за **`0.35–0.46 нс`** на коротких строках и за **`6.30 нс`** на `1024 B` в `.NET 11.0` (на 20% быстрее `.NET 10.0`).
   - Сканирование 2 КБ C-строки (`AsReadOnlyView`) занимает **`7.0–8.1 нс`** (`UTF-8`) и **`16.8 нс`** (`UTF-16`) без аллокаций.
