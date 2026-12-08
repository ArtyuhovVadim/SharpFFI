# Производительность и бенчмарки SharpFFI

Библиотека `SharpFFI.Primitives` и кодогенераторы `SharpFFI.Generators.C` спроектированы для высоконагруженного FFI и системного кода без скрытых аллокаций управляемой кучи (`GC`) и лишних копирований памяти.

## Архитектурные принципы производительности

* **`[SkipLocalsInit]` в примитивах и генерируемых типах**: сборка `SharpFFI.Primitives` скомпилирована с `[module: SkipLocalsInit]`, а все генераторы `SharpFFI.Generators.C` эмитируют `[SkipLocalsInit]` непосредственно на генерируемые структуры (при включённом `AllowUnsafeBlocks`), исключая повторное зануление стековых буферов в проектах потребителей. Горячие пути оформлены компактными `[AggressiveInlining]` методами, а холодные ветки с `stackalloc` / `ArrayPool` вынесены в `[NoInlining]` хелперы (`SharpFFI.Primitives.Helpers`).
* **Типизированные указатели и спаны без рантайм-оверхеда (`Ptr<T>`, `ReadOnlyPtr<T>`, `PtrSpan<T>`, `ReadOnlyPtrSpan<T>`)**: структуры имеют бинарный лейаут нативного указателя (`sizeof(nint)`) и двухсловного среза (`{ Pointer, nuint Length }`) и намеренно не используют `[NativeMarshalling]`, благодаря чему `Span<Ptr<T>>` и `ReadOnlySpan<ReadOnlyPtr<T>>` закрепляются в `[LibraryImport]` одноинструкционным zero-copy `fixed`-пиннингом без копирующих циклов. Проекция `AsNullTerminatedSpan()` (`PtrHelper`) использует векторизованный поиск `IndexOf((byte)0)` / `IndexOf('\0')` для `1`- и `2`-байтовых элементов и специализированные регистровые циклы для `4`, `8`, `16` байт и произвольных C-структур-сентинелов.
* **Гибридные стековые буферы и линейная арена с `0 B` GC (`ScopedBuffer<T>`, `NativeBuffer<T>`, `ScopedArena`)**: двухшаговые вызовы C API (`count -> data`), графы связанных структур (`pNext`) и таблицы C-строк (`const char* const*`) размещаются на `stackalloc` с бесшовным переходом в неуправляемую память `NativeMemory` (`AlignedAlloc` для аппаратного SIMD-выравнивания `16–256 B` и неперемещаемых overflow-страниц арены) без единой аллокации управляемой кучи.
* **Однопроходное безвиртуальное транскодирование UTF-8 ↔ UTF-16 (`0 B` GC)**: все пути кодирования, декодирования, подсчёта длин и интерполяции (`ScopedCString`, `Native*CString`, `Utf8String`, `InlineCStringHelper`, `Utf8TranscodeHelper`, `InlineUtf8InterpolatedStringHandler`, `Utf8FormatHelper`, `Utf8CaseHelper`, `Utf8ComparisonHelper`) используют безсостоянийные `System.Text.Unicode.Utf8.FromUtf16` / `Utf8.ToUtf16` без `callvirt` и без скрытых аллокаций `EncoderNLS` / `EncoderReplacementFallbackBuffer` при переполнении буфера или непарных суррогатах.
* **Каскадная SIMD-векторизация**:
  * `Utf8LineHelper` (`EnumerateLines`): трёхступенчатый поиск переводов строк (`\r\n`, `\r`, `\n`, `\f`, `U+0085`, `U+2028`, `U+2029`) на `Vector512<byte>` (`>= 66 B`) → `Vector256<byte>` (`>= 34 B`) → `Vector128<byte>` (`>= 18 B`) с регистровыми битовыми масками, скалярным быстрым путём для коротких строк `< 18 B` и отсечкой упреждающих загрузок, когда `\n` расположен левее `0xC2` / `0xE2`.
  * `Utf8WhiteSpaceHelper`: суженный `SearchValues<byte>` по 10 ведущим байтам пробелов Unicode с регистровым снятием одиночного ASCII-пробела `' '` и `O(1)` проверкой печатных ASCII-краёв в `Trim*` / `TrimRange`.
  * `Utf16ValidationHelper` (`net10.0`): прямой SIMD-скан суррогатов `(u & 0xF800) == 0xD800` (`Vector512` / `Vector256` / `Vector128`) со скалярным дренажем серий соседних суррогатных пар (`0 B` GC; на `net11.0+` используется системный `Utf16.IsValid`).
  * `SpanHashHelper`: безстековый SWAR до `32 B` и 4-полосный 64-битный цикл `GetHashCodeLong` свыше `32 B` (`~22.7 ГБ/с`).
  * `InlineList<T, TBuffer>` и `InlineListView<T>`: раскладка `{ int _count; TBuffer _buffer; }`, zero-copy обобщённая диспетчеризация через `static abstract` (`in` / `ref` в `IInlineBuffer<TSelf, T>` и `IInlineList<TSelf, T>`), очистка только незанятого ссылочного хвоста и in-place вставка перекрывающихся срезов (`RotateLeft`) без `ArrayPool`.

---

## Ключевые результаты замеров (`.NET 11.0` / `.NET 10.0`)

Стенд: **AMD Ryzen 7 9700X (`Zen 5`, `x86-64-v4` / `AVX-512`)**, Windows 11, `BenchmarkDotNet v0.15.8`.

| Сценарий / Операция | `SharpFFI` | Ориентир BCL / Копирующий аналог | Аллокации GC | Примечание |
| :--- | ---: | ---: | :---: | :--- |
| **`Utf8String` `[LibraryImport]` input (`16–256 B`)** | **`0.92–0.96 ns`** | `5.8–41.3 ns` (`BCL Utf8StringMarshaller`) | **`0 B`** | Zero-copy `fixed` пиннинг `O(1)` (**в 6.3×–43× быстрее**) |
| **`NativeUtf8 / Utf16CStringMarshaller` (`In`)** | **`1.01 ns`** | — | **`0 B`** | Прямая передача указателя + защита `GC.KeepAlive` |
| **`ReadOnlyUtf8CString` → `.ToUtf8String()` (`16–256 B`)** | **`9.5–19.6 ns`** | `15.1–40.6 ns` (`Marshal.PtrToStringUTF8`) | **`-46%` кучи** | Однопроходное копирование `byte[Length + 1]` без транскодирования |
| **`Utf8ScopedCString.FromString` (`96` симв., стек)** | **`7.48 ns`** | `8.04 ns` (`BCL Utf8StringMarshaller`) | **`0 B`** | Однопроходный `Utf8.FromUtf16` на `stackalloc` (`0 B` GC и при fallback в кучу) |
| **`ReadOnlyUtf8CString.Equals` (разный 1-й байт / равные `64 B`)** | **`0.24 ns` / `4.46–5.62 ns`** | — | **`0 B`** | Ранний отказ `*p0 != *p1` + выровненный `AVX-512BW` |
| **`Utf8StringView.Trim` (чистый ASCII)** | **`0.59–0.66 ns`** | `7.28 ns` (`ReadOnlySpan<char>.Trim` с пробелами) | **`0 B`** | Двухтактовая проверка печатных ASCII-границ |
| **`Utf8StringView.Split` (`TrimEntries \| RemoveEmpty`)** | **`38.95–39.19 ns`** | `47.89 ns` (`ReadOnlySpan<char>.Split`) | **`0 B`** | Двухступенчатый `TrimRange` (**в 1.22× быстрее** UTF-16) |
| **`Utf8LineEnumerator` (ASCII LF / типографика `0xE2`)** | **`97.1 ns` / `153.4 ns`** | `102.7 ns` / `206.0 ns` (`SpanLineEnumerator`) | **`0 B`** | **В 1.06×–1.34× быстрее** стандартного UTF-16 `EnumerateLines()` |
| **`Utf16RuneEnumerator` (`128` симв. ASCII)** | **`104.2 ns`** | `342.6 ns` (`MemoryExtensions.EnumerateRunes`) | **`0 B`** | Полная регистровая скаляризация (**в 3.29× быстрее** BCL) |
| **`SpanHashHelper.GetHashCode` (`16 B` / `1 024 B`)** | **`1.98 ns` / `45.1 ns`** | `473 ns` (`string.GetHashCode` на `1 КБ`) | **`0 B`** | 64-битный 4-полосный цикл с лавинным перемешиванием |
| **`InlineList<int, InlineBuffer256<int>>` (`[]` init)** | **`1.27 ns`** | `67.8 ns` (`List<int>` с аллокацией `648 B`) | **`0 B`** | In-place инициализация `1 КБ` структуры без зануления буфера |
| **`Bool8.TryParse("True"u8)` / `"False"u8`** | **`0.20 ns` / `0.42 ns`** | `0.23 ns` (`Utf8Parser.TryParse`) | **`0 B`** | Регистровый 32-битный SWAR + поддержка пробелов Unicode и `\0` |

---

## Запуск бенчмарков

Все 13 сьютов находятся в проекте `src/SharpFFI.Benchmarks` и поддерживают фильтрацию `BenchmarkDotNet`:

```powershell
# Список всех доступных бенчмарков
dotnet run --project src/SharpFFI.Benchmarks -c Release -f net11.0 -- --list flat

# Быстрый прогон выбранного сьюта (например, маршаллеров или коллекций)
dotnet run --project src/SharpFFI.Benchmarks -c Release -f net11.0 -- --filter "*MarshallersBenchmarks*" --job short
```
