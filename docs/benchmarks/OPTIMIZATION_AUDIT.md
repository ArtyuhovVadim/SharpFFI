# Инженерный аудит производительности, аллокаций, Roslyn IL и кодогенерации RyuJIT (`x86-64-v4` / `AVX-512`) библиотеки `SharpFFI.Primitives`

> [!NOTE]
> Полные первичные таблицы BenchmarkDotNet по всем 11 сьютам на `.NET 11.0`, сравнительные таблицы `.NET 10.0` vs `.NET 11.0`, сырые метрики IL и реестр всех 59 файлов выгрузки *до* внесения правок приведены в отдельном документе [**`RAW_RESULTS.md`**](RAW_RESULTS.md). Краткий навигационный индекс находится в [**`README.md`**](README.md). **Актуальный статус реализации всех задач аудита (`P0`–`P2`) на ветке `optimization` сводится в разделах [5](#5-приоритизированный-план-оптимизаций-roadmap-p0--p1--p2) и [7](#7-итоги-выполнения-плана-оптимизаций).**

---

## 1. Резюме и методология аудита

### 1.1. Цели и глубина исследования

Цель аудита — провести сквозную верификацию всех **43 типов** и **1 400 методов** библиотеки `SharpFFI.Primitives` на четырёх уровнях абстракции без внесения изменений в исходный код библиотеки:

1. **Уровень алгоритмов и контрактов C# 15**: проверка асимптотики проходов по памяти, работы со стеком (`stackalloc`, `Unsafe.SkipInit`, `ref struct`), безопасности времени жизни нативных ресурсов и корректности граничных случаев (перекрывающиеся срезы, суррогатные пары, не-ASCII ведущие байты UTF-8).
2. **Уровень промежуточного кода Roslyn IL (`net10.0` и `net11.0` Release)**: побайтовая инспекция `SharpFFI.Primitives.dll` через `System.Reflection.Metadata` (`PEReader`) — точные размеры тел методов в байтах, атрибуты `AggressiveInlining` / `NoInlining` / `Default`, глубина стека `MaxStack`, сигнатуры локальных переменных, флаги `localsinit`, инструкции `localloc` / `initobj` / `ldobj` / `stobj` / `constrained.` и регионы обработки исключений (`EH`).
3. **Уровень реального машинного кода RyuJIT (`X64 RyuJIT x86-64-v4` / `AVX-512`)**: анализ дизассемблированных Tier-1 / Dynamic PGO листингов (`results/*-asm.md`), включая прологи/эпилоги функций, канарейки стека (`GS cookie`), распределение регистров, устранение проверок границ (BCE), девиртуализацию и использование инструкций `AVX-512BW/VL/VBMI` (`zmm`, масочные регистры `k1`, `vptestnmb`, `vpcmpnequb`, `vpblendmb`).
4. **Уровень аппаратных замеров CPU и GC**: строго последовательные изолированные прогоны **11 сьютов** `BenchmarkDotNet v0.15.8` с `MemoryDiagnoser` на рантаймах **`.NET 11.0.0`** и **`.NET 10.0.15`**.

### 1.2. Аппаратно-программный стенд

| Компонент | Конфигурация |
| :--- | :--- |
| **Процессор** | **AMD Ryzen 7 9700X** (`Zen 5`, 3.80 GHz base, 8 физических / 16 логических ядер, нативные 512-битные тракты `AVX-512`) |
| **Набор инструкций JIT** | `X64 RyuJIT x86-64-v4` (`AVX512 F+BW+CD+DQ+VL+VBMI+VBMI2+BITALG+VNNI+VPOPCNTDQ+IFMA`, `AVX2`, `BMI1/2`, `LZCNT`, `POPCNT`) |
| **ОС и схема питания** | Windows 11 (`10.0.26300.10075`), профиль *«Высокая производительность»* |
| **SDK и рантаймы** | `.NET SDK 11.0.100`; `.NET 11.0.0` (`11.0.26.53018`) и `.NET 10.0.15` (`10.0.1526.53008`), `Concurrent Workstation GC` |
| **Методика замеров** | Строго по одному процессу BenchmarkDotNet в единицу времени (`0` фоновой конкуренции за L3-кеш и тепловой пакет), профиль `--balanced` (`WarmupCount=3`, `IterationCount=5`, `IterationTime=200ms`), `208 / 208` unit-тестов (`net11.0`) и `206 / 206` (`net10.0`) зелёные |

### 1.3. Главные выводы (Executive Summary)

- **Фундаментальная архитектура примитивов выбрана верно**: zero-copy пиннинг `Utf8StringMarshaller.GetPinnableReference` занимает **`0.90–0.94 ns`** (`0 B` GC, `O(1)` на любой длине строки — в **5.9×–40.4× быстрее** стекового BCL `Utf8StringMarshaller.ManagedToUnmanagedIn`), прозрачные маршаллеры `Utf8CStringMarshaller` / `Utf16CStringMarshaller` стираются компилятором до `0.0000 ns` (`5–8 B` кода: `mov rax, [rcx+offset]; ret`), векторное сканирование `\0` (`AsReadOnlyView`) достигает **`248 ГБ/с`** на `AVX-512BW` (`8.26 ns` на 2 КБ), статические виртуальные вызовы `IInlineArray<TSelf, TItem>` и передача `in InlineList` (`0.178 ns`, `0` защитных копий) девиртуализируются в эталонный машинный код, а форматирование через `Utf8.TryWrite` (`5.19 ns`, `0 B`) работает в **5.80× быстрее** интерполяции с `.ToString()` (`30.11 ns`, `128 B`).
- **Переход с `.NET 10.0` на `.NET 11.0` без изменений исходного кода** (при **100% побайтово идентичном IL** всех `1 354` общих методов) дал кратный прирост на операциях обрезки и разбиения UTF-8 за счёт устранения стекового спилла `Vector256` в `LastIndexOfAnyExcept`: **`Utf8_Trim_AsciiWhitespace` ускорился в 4.25×** (`14.04 ns → 3.31 ns`, став вдвое быстрее `ReadOnlySpan<char>.Trim`), **`Utf8_SplitRanges_TrimAndRemoveEmpty` — в 3.43×** (`155.81 ns → 45.41 ns`), а векторный `StringView.Equals` на `64–1024 B` — ещё на **17%** (`Ratio = 0.83`).
- **Одновременно аудит вскрыл 7 критических точек роста уровня `P0`** (включая 2 скрытых бага корректности/безопасности FFI и 5 алгоритмических/JIT-узких мест с потенциалом ускорения от **2.4× до 83×**):
  1. **`AsciiWhiteSpaceOrNonAscii` в `Utf8StringViewExtensions`**: включение всех 128 байт `0x80..0xFF` в `SearchValues<byte>` вызывает **82.87× деградацию** на кириллице (`6.47 ns → 536.21 ns`), хотя все 19 не-ASCII пробелов Unicode в UTF-8 начинаются ровно с **4 байт** (`0xC2, 0xE1, 0xE2, 0xE3`).
  2. **Провал NRVO в `InlineListBuilder.Create` (`list = []`)**: вопреки XML-документации (`Prefer [] ... O(1)`), инициализация `InlineList<int, InlineBuffer256<int>> list = []` работает **в 2.78×–3.27× медленнее** `.Empty` (`14.90–17.57 ns` против `5.36 ns`) и удваивает фрейм стека до **`2 096 B` (`sub rsp, 830h`)** с принудительным вызовом `ClearWithoutReferences(1028)` + `Memmove(1028)`.
  3. **Баг самоперекрытия хвоста в `InlineList.Insert`**: проверка `items.Overlaps(AsReadOnlySpan())` контролирует только `[0.._count)` и пропускает перекрытие со свободным хвостом `[_count.._count + items.Length)`, способное затереть вставляемые данные при сдвиге (в отличие от `InlineListView.Insert`).
  4. **Семейство `*Core(..., StringComparison)` и `ChangeCaseCore` в `Utf8StringViewExtensions`**: невынесенные `2× stackalloc char[256]` + `try/finally` (`EH=1`) блокируют инлайнинг и зануляют `1 024 B` стека (`16× vmovdqu32 zmm0`); `StartsWithCore` проверяет и транскодирует **весь буфер `O(N)`** вместо префикса `O(M)` (`57.55 ns` на кириллице); `ToUpperInvariant` на кириллице (`1 182.78 ns`) уступает пакетному `.NET 11` `ToUpperOrdinal` (`142.04 ns`) в **8.33×**.
  5. **Энумераторы `Utf8LineEnumerator`, `Utf8CharEnumerator` и `Utf16RuneEnumerator`**: ложные остановки `Utf8LineEnumerator` (`438 B` IL, `0` инлайнинга) на кавычках/тире `0xC2`/`0xE2` замедляют обход в **8.6×–10.8×** (`1 147.78–1 433.39 ns` против `133.27 ns`); локал `Span<char> utf16 = ['\0', '\0']` в `Utf8CharEnumerator.MoveNext` (`195 B` IL) пишет в стек на каждом ASCII-байте (`+77%` регрессия в `.NET 11`: `94.24 ns` против `41.93 ns` у `Utf8RuneEnumerator`); передача `out _current` (`ldflda`) в `Utf16RuneEnumerator` мешает регистровому размещению структуры на ASCII (`195.58 ns` против `81.42 ns` на Emoji!).
  6. **`Bool8.TryParse(ReadOnlySpan<byte>)` / `Bool32.TryParse`**: безусловный инлайн `TrimWhiteSpaceAndNull` (`119 B` IL с двумя декодированиями `Rune`) раздувает парсер до `975 B` кода (`2.64–3.05 ns` против **`0.2035 ns`** и `77 B` у `Utf8Parser.TryParse` — **в 13×–15× медленнее**).
  7. **Трёхпроходный клифф `Utf8ScopedCString` (`86..255` символов) и риск GC Use-After-Free в `NativeUtf8CString`**: эвристика `3L * Length < buffer.Length` переводит строки из 96 символов в 3 прохода (`11.76 ns` против `7.84 ns` у BCL), а отсутствие `[NativeMarshalling]` со stateful `GC.KeepAlive` у `NativeUtf8CString`/`NativeUtf16CString` оставляет открытым окно сборки финализируемого объекта во время P/Invoke.

---

## 2. Сводная матрица всех примитивов `SharpFFI.Primitives`

| Подсистема / Примитив | Ключевые метрики `.NET 11.0` | GC Alloc | Векторизация / Инлайнинг | Статус оптимальности |
| :--- | :--- | :---: | :--- | :--- |
| **`InlineBuffer2<T>`..`InlineBuffer256<T>` + `IInlineArray`** | `0 ns` оверхеда диспетчеризации | `0 B` | 100% девиртуализация `constrained. TBuffer` + `AggressiveInlining` | **Эталонно** (не трогать) |
| **`InlineList<T, TBuffer>`** | `in`: `0.178 ns`; `foreach` 64: `9.37 ns`; `RemoveSwap`: `0.82 ns`; `[]` Cap256: `14.90 ns` | `0 B` | `SkipInit` работает в `.ctor`, но ломается в `InlineListBuilder.Create` (`[]`) | **Высокая**, но нужны P0-фиксы `Insert` (tail-overlap) и документации/фабрики для `[]` |
| **`InlineListView<T>`** | `foreach` 64: `9.96 ns`; `for[i]`: `11.07 ns`; `InsertOverlap`: `13.91 ns` | `0 B` | Валидация `GetValidatedCount()` (`27 B` IL) + `EH=1` пролог в `InsertOverlapping` | **Хорошая**, ускоряется в 1.7× на overlap выносом `ArrayPool`-ветки |
| **`Bool8` / `Bool32` + `Bool*Marshaller`** | `==`/`<`: `0.0002 ns`; Roundtrip: `0.0058–0.0143 ns`; `TryParse`: `2.64–5.66 ns` | `0 B` | Branchless `cmp` + `setne`/`sete`; но `TryParse` раздут до `975 B` ASM из-за `Rune` | **ALU/Marshaller — эталонно**; **`TryParse` — P0** (`13×–15×` резерв) |
| **`Utf8String`** | `Pin`: `0.48 ns`; `Equals` 256B: `2.34 ns`; `Concat` 256B: `8.98 ns` (`1.6×` быстрее `string`) | `Length+1` (`48/288 B`) | `AVX-512BW` `vpcmpnequb` и `IndexOfNullByte`; двойной бранч в `Span`/`Length`, `newarr` в `Create` | **Отличная**, есть P1 микро-резерв в `Span`/`Length` и `Create` (`>= 2 КБ`) |
| **`Utf8StringView` / `ReadOnlyUtf8StringView`** | `SequenceEqual`: `0.75 ns`; `IndexOf` Ord: `3.00 ns`; `Replace(byte)`: `1.09 ns` | `0 B` | 100% растворение `ref struct` обёрток, `AVX-512BW` `vpblendmb` / `vpcmpnequb` | **Эталонно** на `Ordinal` и прямых `Span`-операциях |
| **`Utf8StringViewExtensions` (Unicode / IgnoreCase)** | `Trim` ASCII: `3.01 ns`; `IndexOfAnyWS` Cyr: **`536.21 ns`**; `ToUpperInv` Cyr: **`1182.78 ns`** | `0 B` | `AsciiWhiteSpaceOrNonAscii` (134 B) бьёт SIMD на кириллице; `*Core` имеют `EH=1` + `2× localloc 512` | **Требует P0-рефакторинга** (`8×–83×` потенциал ускорения) |
| **`Utf16StringView` + `Utf16StringViewExtensions`** | `Trim` Unicode: `7.82 ns`; `Equals` Cyr IgnoreCase: `86.99 ns`; `Split`: `43.16 ns` | `0 B` | Тонкие `12–18 B` IL форвардеры напрямую в векторизованный `System.MemoryExtensions` | **Эталонно** (кроме порога `<= 8` символов в `GetHashCode`) |
| **`Utf8LineEnumerator`** | ASCII/Cyr `\n`: `133.27–134.07 ns`; `0xC2`/`0xE2`: **`1433.39 / 1147.78 ns`** | `0 B` | `438 B` IL (не инлайнится, стек-спилл `80 B`), ложные остановки на `0xC2`/`0xE2` с шагом `+1` | **Требует P0-оптимизации** (вынос slow-path + шаг `+2/+3`) |
| **`Utf8RuneEnumerator` / `Utf8CharEnumerator`** | `Rune` 128 ASCII: `41.93 ns`; `Char` 128 ASCII: **`94.24 ns`**; `Rune` 2KB Emoji: `1579.55 ns` | `0 B` | `RuneEnumerator` в регистрах (`320 B` ASM); `CharEnumerator` (`195 B` IL) спиллит `['\0','\0']` | **`RuneEnumerator` — отлично**; **`CharEnumerator` — P0** (`2.4×` резерв) |
| **`Utf16RuneEnumerator` / `Utf16CharEnumerator`** | `Char`: `56.36 ns`; `Rune` Emoji: `81.42 ns` (`2.8×` быстрее BCL); `Rune` ASCII: `195.58 ns` | `0 B` | `Char` — 5-инстр. цикл; `Rune` быстр, но `out _current` (`ldflda`) спиллит структуру на ASCII | **`Char` — эталонно**; **`Rune` — P0** (`3.8×` резерв на ASCII) |
| **`Utf8CString` / `Utf16CString` (+ `ReadOnly*`)** | `AsReadOnlyView` 16B..2KB: `1.28..8.26 ns`; `Equals` mismatch[0] 256B: `5.11 ns` | `0 B` (`ToString`: `56..4120 B`) | `AVX-512BW` `vptestnmb`/`vptestnmw` (`248 ГБ/с`); в `Equals` — двойной `strlen` до проверки `[0]` | **Сканирование — эталонно**; **`Equals` — P1** fast-reject по `[0]` |
| **`Utf8ScopedCString` / `Utf16ScopedCString`** | 16 ASCII: `3.12–5.77 ns`; 96 ASCII: `9.39–11.76 ns`; 1024 ASCII: `61.00 ns` | `0 B` | Не инлайнится (`111–209 B` IL, возврат `16 B` через стек), 3 прохода на `86..255` симв. | **Отлично на `<= 85` симв.**; **P0** переход на `TryGetBytes` + инлайнинг |
| **`NativeUtf8CString` / `NativeUtf16CString`** | `FromString+Dispose` 16..2048: `40.25..97.85 ns`; `ToString` 2KB: `82.09 ns` | `32 B` (`sealed class`) | Известная `Length` ускоряет `ToString` на `15.8%`; нет `[NativeMarshalling]` с `GC.KeepAlive` | **P0 по безопасности FFI** (добавить stateful `ManagedToUnmanagedIn`) |
| **`Utf8StringMarshaller` / `Utf*CStringMarshaller`** | Pin: `0.90 ns` (`0 B`); `CString` Roundtrip: `0.0000 ns`; `ToManaged` 256B: `9.91 ns` | `0 B` (`ToManaged`: `48/288 B`) | Полное стирание обёрток `CStringMarshaller` (`5–8 B` ASM), `O(1)` `fixed` пиннинг `Utf8String` | **Эталонно** (микро-резерв P2 в `ConvertToUnmanaged`) |
| **Гибридный `GetHashCode` + Форматирование** | Hash `3..6B`: `1.39–1.51 ns`; `16B`: `3.41 ns`; `17B`: `5.42 ns`; `Utf8.TryWrite`: `5.19 ns` | `0 B` | В `9..16 B` `4× uint` спиллит 5-й аргумент; `HashCode.AddBytes` скалярен; `TryWrite` — `0 B` | **Хеш `0..8 B` и `TryWrite` — отлично**; **`9..16 B` — P1** (`2× ulong`) |

---

## 3. Детальный поуровневый разбор по 4 подсистемам

### 3.1. Подсистема 1: Inline-коллекции (`InlineList`, `InlineListView`, `InlineBuffer*`, `InlineListBuilder`)

Первичные отчёты: [`InlineCollectionsBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-report-github.md) · [`-net10-vs-net11-report-github.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-net10-vs-net11-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-asm.md).

#### Ключевые замеры (`.NET 11.0` и `.NET 10.0 vs .NET 11.0`)

| Сценарий | Метод | `.NET 11.0` Mean | `.NET 10 -> 11` Ratio | Allocated | Вывод |
| :--- | :--- | ---: | :---: | :---: | :--- |
| Инициализация `Cap=64` (`260 B`) | `Init_EmptyDefault_Cap64` vs `Init_CollectionExpr_Cap64` (`[]`) | `4.7956 ns` vs `5.1955 ns` | `1.05x` / `0.90x` | `0 B` | В compare-прогоне `1.16 ns` vs `4.91 ns` (`[]` в **4.2× медленнее**) |
| Инициализация `Cap=256` (`1028 B`) | `Init_EmptyDefault_Cap256` vs `Init_CollectionExpr_Cap256` (`[]`) | `5.3649 ns` vs **`14.8969 ns`** | `0.91x` / `0.95x` | `0 B` | **`[]` в 2.78× медленнее `.Empty`** (`17.57 ns` с `[SkipLocalsInit]`) |
| Добавление 64×`int` | `RawSpan` / `InlineListView` / `InlineList` / `List<int>` (alloc) | `18.47` / `24.91` / `25.22` / `57.89 ns` | `0.97x–1.07x` | `0 B` (`List`: `648 B`) | Паритет с pre-sized `List<int>` (`24.80 ns`), `0 B` аллокаций |
| Итерация 64×`int` | `Foreach_InlineList` / `Foreach_View` / `ForIndexer_View` / `ForIndexer_List` | `9.37` / `9.96` / `11.07` / `12.03 ns` | `1.05x–1.15x` | `0 B` | `foreach` по `Span` быстрее индексатора на `18–28%` |
| Передача параметра (`260 B`) | `Pass_ByIn_Cap64` vs `Pass_ByView_Cap64` vs `Pass_ByValue_Cap64` | **`0.1780 ns`** vs `1.1120 ns` vs `2.4265 ns` | `1.13x` / `1.08x` / **`2.16x`** | `0 B` | `in` в **13.6×–21.7× быстрее** передачи по значению (`0` защитных копий) |
| Вставка в `0` (+8×`int`) | `NoOverlap_List` / `Overlap_List` / `Overlap_View` / `OverlapTail_Pool` | `6.72` / `9.07` / `13.91` / `16.76 ns` | `1.06x` / **`1.38x`** / `0.98x` / `1.10x` | `0 B` | В `InlineList` стек-копия `260 B`; в `View` — пролог `EH=1` |
| Удаление из `0` | `RemoveSwap0_InlineList` vs `RemoveAt0_InlineList` | **`0.8234 ns`** vs `5.1275 ns` | `1.08x` / `1.06x` | `0 B` | `RemoveSwap` в **6.23× быстрее** сдвигового `RemoveAt` |

#### Разбор C# → IL → ASM

1. **[P0] Провал NRVO в `[]` (`InlineListBuilder.Create`) и удвоение стекового кадра до `2 096 B`**:
   - В `InlineList.cs:34` документация рекомендует `Prefer [] when TItem has no GC references to skip zeroing unused slots (O(1))`. В реальности C# транслирует `list = []` в `InlineListBuilder.Create<int, InlineBuffer256<int>>(default)` (`7 B` IL: `ldarg.0; newobj InlineList::.ctor(ReadOnlySpan<T>); ret`), который **возвращает структуру `1 028 B` (`0x404`) по значению**.
   - Несмотря на `Unsafe.SkipInit(out _buffer)` внутри `InlineList..ctor` (`102 B` IL), при инлайнинге возвращающего по значению `Create` RyuJIT **не выполняет NRVO (copy elision)**: он выделяет два слота по `1 028 B` (`sub rsp, 830h`), принудительно зануляет временный буфер возврата через `ClearWithoutReferences` и копирует его целиком через `Memmove` даже при `[SkipLocalsInit]` на вызывающем методе (`InlineCollectionsBenchmarks-asm.md`):
     ```assembly
     ; Init_CollectionExpr_Cap256() / Init_CollectionExpr_SkipLocalsInit_Cap256() — 14.90..17.57 ns
            push      rbx
            sub       rsp,830                  ; 2096 B стека (ДВА буфера по 1028 B!)
            mov       rbx,rcx
            lea       rcx,[rsp+20]
            mov       edx,404                  ; 0x404 = 1028 B
            call      qword ptr [...]; System.SpanHelpers.ClearWithoutReferences(Byte ByRef, UIntPtr)
            lea       rcx,[rsp+428]
            lea       rdx,[rsp+20]
            mov       r8d,404                  ; полное копирование 1028 B в целевую переменную!
            call      System.SpanHelpers.Memmove(Byte ByRef, Byte ByRef, UIntPtr)
     ```
     Для сравнения: прямой вызов `new InlineList<long, InlineBuffer32<long>>(_long16)` под `[SkipLocalsInit]` (`PopulateAndClear16_BlittableInt64`, `2.95 ns`) конструирует структуру строго **in-place** без зануления и без `Memmove`.

2. **[P0] Баг неполной проверки перекрытия в `InlineList.Insert` + зануление буфера в `InsertOverlapping` + `EH=1` пролог в `InlineListView.InsertOverlapping`**:
   - В `InlineList.Insert(int, scoped ReadOnlySpan<TItem>)` (`62 B` IL) условие `items.Overlaps(AsReadOnlySpan())` проверяет только `[0.._count)`. Если переданный срез `items` лежит в неактивном хвосте того же буфера `[_count.._count + items.Length)` (например, после `Pop`), `InsertNoOverlap` перезапишет `items` при сдвиге вправо до копирования! В `InlineListView.Insert` (`94 B` IL) эта ошибка уже исправлена проверкой диапазона `count + items.Length`.
   - При попадании в `InlineList.InsertOverlapping` (`23 B` IL, `NoInlining`, `localsinit=True`) локальная копия `V_0: InlineList<TItem, TBuffer>` заставляет пролог занулять все `260 B` (`4× vmovdqu32 zmm4`) или `1 028 B` стека перед тремя вызовами `Memmove`.
   - В `InlineListView.InsertOverlapping` (`325 B` IL, `NoInlining`, `8` locals, `EH=1`) используется отличный безбуферный in-place алгоритм разбиения, но из-за нахождения холодной ветки `ArrayPool<TItem>.Shared.Rent` с `try/finally` в том же методе пролог на каждом вызове сохраняет **8 регистров** (`push rbp..rbx`) и зануляет `80 B` EH-фрейма (`13.91 ns`). Вынос `ArrayPool`-ветки в отдельный `[NoInlining]` хелпер ускорит оба типа и исправит баг в `InlineList.Insert`.

3. **[P1] Двойное зануление для ссылочных типов и косвенность `InlineListView`**:
   - В `PopulateAndClear16_RefTypeString` (`5.09 ns`, `300 B` ASM) стек `256 B` зануляется **дважды** (`4× vmovdqu32 zmm4` от обязательной GC-инициализации ссылочных слотов CLR + `4× vmovdqu32 zmm0` от `_buffer = default` в `.ctor`). Достаточно очищать только хвост `[items.Length..Capacity)` после `items.CopyTo`.
   - В `InlineListView<T>` (`24 B`: `Span<T>` + `ref int _count`) каждый вызов `this[int]` (`32 B` IL) исполняет `GetValidatedCount()` (`27 B` IL: `ldind.i4` + проверка `(uint)count <= (uint)_items.Length`) помимо проверки `(uint)index < (uint)count`, а из-за возможного алиасинга `ref int _count` цикл `for` перечитывает `[rax]` из памяти на каждой итерации. Обход через `foreach` / `AsReadOnlySpan()` выполняет `GetValidatedCount()` ровно один раз перед циклом (`9.96 ns`).

---

### 3.2. Подсистема 2: `Utf8String`, View-расширения (`Utf8` / `Utf16`) и потоковые перечислители

Первичные отчёты: [`Utf8StringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-report-github.md) ([`-asm.md`](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-asm.md)), [`StringViewExtensionsBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-report-github.md) ([`-net10-vs-net11`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-net10-vs-net11-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-asm.md)), [`LineAndUtf16EnumeratorBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-report-github.md) ([`-asm.md`](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-asm.md)), [`Utf8CharEnumeratorBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-report-github.md) ([`-net10-vs-net11`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-net10-vs-net11-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.Utf8CharEnumeratorBenchmarks-asm.md)).

#### Ключевые замеры (`.NET 11.0`)

| Группа | Сравнение бенчмарков | Замеры `.NET 11.0` | Вывод / Аномалия |
| :--- | :--- | :--- | :--- |
| **`Utf8String` (256 B)** | `Concat_Utf8String` vs `Baseline_StringConcat` | **`8.9756 ns` (`288 B`)** vs `14.3262 ns` (`536 B`) | **В 1.60× быстрее** и **в 1.86× экономнее** по куче GC |
| **`IndexOfAnyWhiteSpace`** | `Ascii` vs **`Cyrillic`** (`96` рун = `192 B`) | **`6.4707 ns`** vs **`536.2093 ns`** (`0 B`) | **Деградация в 82.87×** из-за `0x80..0xFF` в `SearchValues` |
| **Сравнение `StringComparison`** | `Equals_Ordinal` / `Equals_IgnoreCase_Ascii` / `CompareTo_IgnoreCase_Ascii` | `0.7471 ns` / `6.0051 ns` / **`48.2721 ns`** | В `CompareToCore` скалярный цикл в **8.04× медленнее** `Equals` |
| **`StartsWith` IgnoreCase** | `Ascii` vs **`Cyrillic`** (короткий префикс) | `8.7787 ns` vs **`57.5515 ns`** (`0 B`) | Транскодирование **всего `span`** `O(N)` вместо префикса `O(M)` |
| **Смена регистра (Cyrillic)** | `Utf8_ToUpperInvariant_Cyrillic` vs `.NET 11` `Utf8_ToUpperOrdinal_Cyrillic` | **`1,182.7754 ns`** vs **`142.0407 ns`** (`0 B`) | Посимвольный `Rune`-цикл в **8.33× медленнее** пакетного SIMD |
| **`Utf8LineEnumerator`** | `Ascii_LF` / `Cyrillic_LF` vs **`0xE2` Typography** / **`0xC2` Latin1** | `133.27` / `134.07 ns` vs **`1,147.78` / `1,433.39 ns`** | **Провал в 8.61×–10.76×** на кавычках/тире (`58.80 ns` у `Span.Split('\n')`) |
| **`Utf16RuneEnumerator`** | `Emoji` vs **`Ascii`** vs BCL `Span.EnumerateRunes` (`Ascii` / `Emoji`) | **`81.42 ns`** vs **`195.58 ns`** vs `330.42 / 228.12 ns` | Быстрее BCL в `1.69×–2.80×`, но ASCII в **2.40× медленнее** Emoji из-за `ldflda`! |
| **UTF-8 перечислители** | `Utf8RuneEnumerator` vs `Utf8CharEnumerator` (`128 Ascii` / `2048 Emoji`) | **`41.93 ns`** vs **`94.24 ns`** / `1,579.55` vs `2,172.74 ns` | `CharEnumerator` в **2.25× медленнее** на ASCII из-за `['\0','\0']` |

#### Разбор C# → IL → ASM

1. **[P0] Патология `AsciiWhiteSpaceOrNonAscii` (`82.87×` замедление на не-ASCII текстах)**:
   - Метод `CreateAsciiWhiteSpaceOrNonAscii()` (`86 B` IL, `1× localloc`) включает в `SearchValues<byte>` 6 пробелов ASCII и **все 128 байт `0x80..0xFF`**. На любой строке с кириллицей (`0xD0`/`0xD1`), эмодзи (`0xF0`), арабским или CJK `IndexOfAny` останавливается на нулевом байте каждой итерации и проваливается в скалярный `Rune.DecodeFromUtf8` + `Rune.IsWhiteSpace` (`536.21 ns`).
   - Между тем все 19 не-ASCII символов со свойством Unicode `White_Space` (`U+0085`, `U+00A0`, `U+1680`, `U+2000..U+200A`, `U+2028`, `U+2029`, `U+202F`, `U+205F`, `U+3000`) в кодировке UTF-8 начинаются **исключительно с 4 ведущих байт**: **`0xC2, 0xE1, 0xE2, 0xE3`**. Сужение таблицы со `134` до `10` байт сохраняет 100% соответствие стандарту Unicode и возвращает кириллице и эмодзи полную скорость `AVX-512` (`~6.5 ns`, **~80× быстрее**).

2. **[P0] Тяжёлые фреймы `*Core(..., StringComparison)` (`334–463 B` IL, `EH=1`, `2× localloc 512`) и ошибка `O(N)` в `StartsWithCore` / `EndsWithCore`**:
   - При константе `StringComparison.Ordinal` ранний инлайнер RyuJIT отсекает ветки и генерирует чистый `AVX-512` (`vmovups zmm0, [rax]; vpcmpnequb k1, zmm0, [r10]; kortestq k1, k1`, `0.7471 ns`).
   - При `OrdinalIgnoreCase` методы `EqualsCore` (`334 B` IL), `StartsWithCore` (`366 B` IL), `EndsWithCore` (`373 B` IL), `IndexOfCore` (`352 B` IL) и `CompareToCore` (`463 B` IL) не инлайнятся, сохраняют в прологе все 8 регистров (`push rbp..rbx`), устанавливают и проверяют **GS stack cookie** (`mov rax, 0CAB97318A529h; ...; cmp [rbp+8], r8; jne CORINFO_HELP_FAIL_FAST`), а при уходе в Unicode-ветку из-за `localsinit = True` принудительно зануляют **`1 024 B` стека шестнадцатью векторными записями `vmovdqu32 [rcx+...], zmm0`** (`StringViewExtensionsBenchmarks-asm.md`).
   - В `StartsWithCore` проверка `Ascii.IsValid(span) && Ascii.IsValid(value)` вызывается на **всём буфере `span`** до проверки `value.Length <= span.Length`. Если в конце 10 КБ буфера встретился один кириллический символ, `StartsWith("HTTP/"u8, OrdinalIgnoreCase)` арендует массив в `ArrayPool<char>` и перекодирует все 10 КБ в UTF-16 ради 5-байтового ASCII-префикса! Достаточно проверить `value.Length <= span.Length` и при `Ascii.IsValid(value)` сравнить только срез `span[..value.Length]` (`O(value.Length)`), так как ни один многобайтовый символ UTF-8 не эквивалентен ASCII по `OrdinalIgnoreCase`.

3. **[P0] Смена регистра `ChangeCaseCore` (`576 B` IL) против пакетного `ChangeCaseOrdinalCore` (`488 B` IL)**:
   - В `ToUpperInvariant` / `ToLowerInvariant` не-ASCII ветка декодирует текст по одной руне (`Rune.DecodeFromUtf8` → `Rune.ToUpperInvariant` → `Rune.TryEncodeToUtf8` = `1 182.78 ns`), тогда как `.NET 11` `ChangeCaseOrdinalCore` прогоняет весь блок через векторные `Utf8Utility.TranscodeToUtf16` → `MemoryExtensions.ToUpperOrdinal` → `Utf8Utility.TranscodeToUtf8` за **`142.04 ns` (в 8.33× быстрее)**. Перевод `ChangeCaseCore` на аналогичный конвейер с `MemoryExtensions.ToUpperInvariant` ускорит оба рантайма в ~8 раз.

4. **[P0] Тройка энумераторов (`Utf8LineEnumerator`, `Utf16RuneEnumerator`, `Utf8CharEnumerator`)**:
   - **`Utf8LineEnumerator.MoveNext()` (`438 B` IL, `Default` inlining)**: не инлайнится, удерживая `ref struct` энумератора на стеке вызывающего метода (`[rsp+48h..68h]`). На текстах с «ёлочками»/`\u00A0` (`0xC2`) и тире/кавычками/троеточием (`0xE2 0x80 xx`) 5-байтовый поиск `[0x0A, 0x0C, 0x0D, 0xC2, 0xE2]` выходит из SIMD на каждом знаке препинания и сдвигает позицию лишь на `idx + 1` вместо `idx + 2` (`0xC2`) / `idx + 3` (`0xE2`), обваливая скорость в **8.6×–10.8×**.
   - **`Utf16RuneEnumerator.MoveNext()` (`67 B` IL, `AggressiveInlining`)**: передача поля структуры по ссылке `Rune.DecodeFromUtf16(_remaining, out _current, ...)` (`IL_0022: ldflda _current`) создаёт парадокс PGO в `LineAndUtf16EnumeratorBenchmarks-asm.md`! На `Emoji` суррогатная ветка горячая, `Rune.TryCreate` инлайнится, и вся структура живёт в регистрах (`rdx`, `r8d`, `r10d` → **`81.42 ns`**). На `Ascii` суррогатная ветка холодная, внутри неё остаётся `lea r8, [rsp+38h]; call Rune.TryCreate`, что помечает `_current` как address-taken и прибивает весь энумератор к стеку `[rsp+28h..38h]` с 6 обращениями к памяти на каждый ASCII-символ (**`195.58 ns`**)! Замена `out _current` на локальный `out var rune; _current = rune;` + `!char.IsSurrogate(c)` даёт ~3.8× ускорения на ASCII.
   - **`Utf8CharEnumerator.MoveNext()` (`195 B` IL, `AggressiveInlining`)**: холодная ветка эмодзи использует `Span<char> utf16 = ['\0', '\0']` (`V_2: InlineArray2<char>`). При инлайне в `foreach` под `localsinit = True` RyuJIT выносит зануление этого слота в **начало каждой ASCII-итерации** (`Utf8CharEnumeratorBenchmarks-asm.md`):
     ```assembly
     M00_L01:                        ; главный цикл foreach по каждому байту!
            xor       edx,edx
            mov       [rsp+40h],edx  ; паразитная запись в стек на КАЖДОМ ASCII-символе из-за ['\0','\0']!
            test      r14d,r14d
            jne       short M00_L07
     ```
     Прямая суррогатная арифметика `0xD800u + (u >> 10)` / `0xDC00u + (u & 0x3FFu)` и проверка `b < 0x80` полностью убирают стековый слот и `call Rune.EncodeToUtf16`.

5. **[P1] Детали `Utf8String` (`Span`, `Length`, `Create`)**:
   - В `FromUtf8Span` (`57 B` IL) дизассемблирование показало внутренний порог `GC.AllocateUninitializedArray<byte>`: `cmp ecx, 800h` (`2 048 B`) — массивы `< 2 КБ` выделяются из уже обнулённого TLAB через `CORINFO_HELP_NEWARR_1_VC`, а буферы `>= 2 КБ` пропускают обнуление (тогда как `newarr` в `Utf8String.Create` (`62 B` IL) принудительно зануляет и крупные массивы).
   - Свойства `Utf8String.Span` (`43 B` IL) и `Length` (`24 B` IL) проверяют `_bytes is { Length: > 1 }` (`test rax, rax; je` + `cmp edx, 1; jle`), хотя любой ненулевой `_bytes` в `Utf8String` строго имеет `Length >= 1` (`EmptyBytes = [0]`). Свёртка в `var b = _bytes ?? EmptyBytes;` оставляет ровно 1 проверку вместо 2.

---

### 3.3. Подсистема 3: C-строки, `Scoped` / `Native` интероп, Маршаллеры `[LibraryImport]` и Хеширование

Первичные отчёты: [`MarshallersBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-report-github.md) ([`-asm.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md)), [`ScopedCStringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-report-github.md) ([`-net10-vs-net11`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-net10-vs-net11-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.ScopedCStringBenchmarks-asm.md)), [`NativeCStringBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-report-github.md) ([`-asm.md`](results/SharpFFI.Benchmarks.NativeCStringBenchmarks-asm.md)), [`NullTerminatedScanAndDecodeBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-report-github.md) ([`-asm.md`](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-asm.md)), [`HashingAndEqualityBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-report-github.md) ([`-net10-vs-net11`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-net10-vs-net11-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.HashingAndEqualityBenchmarks-asm.md)).

#### Ключевые замеры (`.NET 11.0`)

| Операция | `SharpFFI.Primitives` | Аналог BCL (`Marshal` / `Marshalling`) | Выигрыш / Наблюдение |
| :--- | :--- | :--- | :--- |
| Входной P/Invoke (`16 B` / `256 B`) | `Utf8StringMarshaller` Pin: **`0.9016 / 0.9382 ns`** (`0 B`) | BCL `ManagedToUnmanagedIn`: `5.3162 / 37.9102 ns` | **`5.90×` и `40.4×` быстрее**, строго `O(1)`, `0` stack cookie |
| Scoped `stackalloc` (`16` ASCII) | `Utf8Scoped`: `5.768 ns`; `Utf16Scoped`: `3.599 ns` (`0 B`) | `StringToCoTaskMemUTF8` / `Uni`: `23.714 / 21.759 ns` | **`4.11×` и `6.05×` быстрее** аллокации в COM/OS-куче |
| Scoped эвристика (`96` ASCII в `256 B`) | `Utf8ScopedCString_In_96`: **`11.7596 ns`** (`0 B`) | BCL `ManagedToUnmanagedIn`: **`7.8424 ns`** (`0 B`) | **На 50% медленнее BCL** (3 прохода vs 2 прохода) |
| Scoped heap fallback (`1024` ASCII) | `Utf8Scoped_FromString`: **`60.995 ns`** (`0 B`) | `Marshal.StringToCoTaskMemUTF8`: **`34.486 ns`** | **На 77% медленнее** (3 прохода vs 1 проход с запасом `3×N`) |
| Возврат из C (`ConvertToManaged` 256 B) | `SharpUtf8String`: **`9.9091 ns` (`288 B`)** | BCL `Utf8StringMarshaller`: `17.7887 ns` (`536 B`) | **`1.80×` быстрее**, **на 46.3% меньше памяти GC** |
| Pass-through `CStringMarshaller` | `Utf8` / `ReadOnly` / `Utf16`: **`0.0000 ns`** (`0 B`) | — | Полное стирание обёртки (`mov rax, [rcx+offset]; ret`) |
| Хеширование `6 B` / `64 B` / `1024 B` | `NativeUtf8`: **`1.51 / 9.45 / 95.55 ns`** | `string.GetHashCode`: `2.83 / 27.48 / 478.68 ns` | **`1.87×`, `2.91×` и `5.01×` быстрее** `System.String` |
| Ступенька хеша `16 B` vs `17 B` | `16 B`: `3.4088 ns` → `17 B`: **`5.4183 ns`** | — | Скачок **`+59%`** + спилл 5-го аргумента в `9..16 B` |
| `ReadOnlyUtf8CString.Equals` (256 B) | Несовпадение в байте `[0]`: **`5.1065 ns`** | Проверка `*p1 != *p2`: `~0.40 ns` | Сканирует `IndexOfNullByte` по обеим строкам до сравнения `[0]` |

#### Разбор C# → IL → ASM

1. **Эталонный `O(1)` пиннинг `Utf8StringMarshaller.GetPinnableReference` (`8 B` + `21 B` IL = `79 B` ASM)**:
   - В `MarshallersBenchmarks-asm.md` пиннинг `Utf8String` компилируется в плоский пролог `sub rsp, 28h`, чтение указателя массива со сдвигом заголовка `add rax, 10h` и регистрацию interior-указателя в `[rsp+20h]` — без сохраняемых регистров и без GS cookie (`0.90 ns`), тогда как BCL `Utf8StringMarshaller.ManagedToUnmanagedIn` на `string` генерирует `518 B` кода с сохранением 7 регистров, проверкой канарейки `0E16B66BA79F2h`, занулением 256 байт через `4× vmovdqu32 zmm0` и транскодированием UTF-16 → UTF-8 (`5.32 ns`).

2. **[P0] Трёхпроходный клифф в `Utf8ScopedCString` (`199 B` IL) / `Utf16ScopedCString` (`209 B` IL) и стек-возврат 16 B структуры**:
   - Эвристика `3L * value.Length < pinnedBuffer.Length` отбраковывает все строки длиной `86..255` символов при буфере `256 B`, отправляя их по маршруту `IndexOf('\0')` → `GetByteCount` → `GetBytes` (3 полных чтения строки!), хотя 96 ASCII-символов легко помещаются в `256 B`. Прямой вызов `Encoding.UTF8.TryGetBytes(value, pinnedBuffer[..^1], out int written)` решает задачу за **один** проход для любых строк, физически влезающих в `pinnedBuffer`.
   - Кроме того, структура `Utf8ScopedCString` весит `16 B` (`byte*` + `int` + `bool` + padding), что в Windows x64 ABI передаётся через скрытый указатель на стековый буфер возврата, когда `FromUtf16Span` (`199 B` IL, `Default` inlining) не инлайнится. Вынос холодного `NativeMemory.Alloc` в `[NoInlining]` позволяет заинлайнить `stackalloc`-путь целиком в регистры.

3. **[P0 — Безопасность FFI] Риск Use-After-Free в `NativeUtf8CString` и `NativeUtf16CString`**:
   - Оба типа являются `sealed class` с финализаторами (`~NativeUtf8CString()`, `16 B` IL), но не имеют атрибута `[NativeMarshalling]`. Передача в P/Invoke через `implicit operator ReadOnlyUtf8CString` (`21 B` IL) извлекает сырой `byte* _pointer` **до** входа в нативный вызов. Если вызывающий код не удерживает ссылку в `using` после вызова, конкурентный GC может финализировать объект и вызвать `NativeMemory.Free(_pointer)` прямо во время исполнения C-функции! Необходим stateful `CustomMarshaller` для `MarshalMode.ManagedToUnmanagedIn` с `GC.KeepAlive`.

4. **[P1] `GetHashCode` (`181 B` IL) на `9..16 B`, скалярность `HashCode.AddBytes` и `CString.Equals`**:
   - В `Utf8StringView.GetHashCode` ветка `9..16 B` читает `4× uint` и вызывает 5-аргументный `HashCode.Combine`, выгружая 5-й аргумент (`length`) в стек `mov [rsp+20h], ebx` (`3.41 ns`, `157 B` ASM). Два 64-битных чтения `ulong` укладываются в 3 регистровых аргумента (`RCX, RDX, R8`) с хвостовым `jmp` (`~1.7 ns`).
   - В `GetHashCodeLong` (`24 B` IL, `NoInlining`) дизассемблирование `System.HashCode.AddBytes` показало скалярный 32-битный цикл xxHash32 по 16 байт за итерацию с хранением состояния `v1..v4` на стеке `[rsp+20h..3Ch]` (`imul edx, [rsi], 85EBCA77h; add edx, [rsp+20h]`).
   - В `ReadOnlyUtf8CString.Equals` (`60 B` IL) дважды вызывается `SpanHelpers.IndexOfNullByte` (`vmovups zmm0, [rcx+rbx]; vptestnmb k1, zmm0, zmm0; tzcnt rcx, rdx`) по обоим буферам до проверки первого байта `*Pointer != *other.Pointer`.

---

### 3.4. Подсистема 4: `Bool8` / `Bool32`, парсинг UTF-8 и Zero-Allocation форматирование

Первичные отчёты: [`BooleanAndFormattingBenchmarks-report-github.md`](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-report-github.md) · [`-asm.md`](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-asm.md).

1. **Эталонная безветвевая кодогенерация `Bool8`, `Bool32` и маршаллеров**:
   - Полный цикл `Bool32Marshaller.ConvertToManaged` + `ConvertToUnmanaged` (`0.0058 ns`) схлопывается RyuJIT в **4 инструкции (`11 B` ASM)** без ветвлений:
     ```assembly
     cmp       dword ptr [rcx+48h],0
     setne     al
     movzx     eax,al
     ret
     ```
2. **[P0] 13×–15× просадка `Bool8.TryParse(ReadOnlySpan<byte>)` (`2.64–3.05 ns` vs `0.2035 ns` `Utf8Parser.TryParse`)**:
   - `TrimWhiteSpaceAndNull` (`119 B` IL, `6` locals, `AggressiveInlining`) встраивается внутрь `Bool8.TryParse` (`83 B` IL), выделяя `sub rsp, 70h` с занулением 80 байт стека (`vmovdqu32 [rsp+20h], zmm4`) и выполняя `Rune.DecodeFromUtf8` + обратный поиск `Rune.DecodeLastFromUtf8` + два вызова 1080-байтовой `Ascii.EqualsIgnoreCase` даже на чистых 4–5 байтах `"True"u8` / `"False"u8` (`975 B` ASM против `77 B` ASM у `Utf8Parser.TryParse`: `mov edx, [rcx]; and edx, 0DFDFDFDFh; cmp edx, 45555254h`).
3. **Zero-Allocation форматирование (`IUtf8SpanFormattable` / `ISpanFormattable`)**:
   - `Utf8.TryWrite(_utf8Dest, $"[{_utf8Str}:{_b8True}]", out written)` (`5.1925 ns`, `0 B`) обходит `$"[{_utf8Str.ToString()}:{_b8True.ToString()}]"` (`30.1124 ns`, `128 B`) в **5.80×** по времени и исключает UTF-16 перекодировку.
   - Микро-резерв `P2`: в `Bool8.TryFormat(Span<char>)` делегирование в `bool.TryFormat` пишет `"True"` одной 64-битной константой `mov r8, 65007500720054h; mov [rax], r8`, тогда как `"True"u8.TryCopyTo` в `Bool8.TryFormat(Span<byte>)` (`59 B` IL) вызывает `call SpanHelpers.Memmove` ради 4 байт (легко заменяется на `BinaryPrimitives.WriteUInt32LittleEndian`).

---

## 4. Сравнение кодогенерации `.NET 10.0` vs `.NET 11.0` и глобальный аудит IL

### 4.1. Идентичность Roslyn IL и новые API `.NET 11.0`

- Все **`1 354` общих метода** рантайма в `release_net10.0` (`31 937 B` IL) и `release_net11.0` (`33 203 B` IL) имеют **100% побайтовое совпадение IL**, локальных переменных и флагов инлайнинга.
- В `net11.0` под `#if NET11_0_OR_GREATER` добавлено ровно **46 методов** (`+1 266 B` IL): 24 метода в `Utf8StringViewExtensions` (`IndexOfAnyWhiteSpace`, `LastIndexOfAnyWhiteSpace`, `ContainsAnyWhiteSpace`, `Min`/`Max`, `ToLowerOrdinal`/`ToUpperOrdinal` + `LastIndexOfAnyWhiteSpaceCore` `104 B` + `ChangeCaseOrdinalCore` `488 B`) и 22 тонких `12–18 B` IL форвардера в `Utf16StringViewExtensions`.
- Новый синтаксис C# 15 `extension(ReadOnlyUtf8StringView view)` добавляет в PE-файл 10 служебных скелетных типов `<G>$`/`<M>$` (`3 504 B` метаданных/заглушек), которые **не вызываются в рантайме** и имеют нулевую стоимость для RyuJIT.
- **Глобальная находка IL**: в `100%` методов с локальными переменными установлен флаг **`localsinit = True`** (`[module: SkipLocalsInit]` отсутствует в проекте), что вызывает принудительное `AVX-512` зануление стековых буферов (`260–1 028 B` в `InlineList` и `1 024 B` при `localloc` в `Utf8StringViewExtensions`).

### 4.2. Сводка ключевых изменений производительности `.NET 10.0` → `.NET 11.0`

| Бенчмарк | `.NET 10.0` | `.NET 11.0` | Ratio | Техническая причина в RyuJIT 11 / CoreLib 11 |
| :--- | ---: | ---: | :---: | :--- |
| **`Utf8_Trim_AsciiWhitespace`** | `14.0444 ns` | **`3.3067 ns`** | **`0.24` (4.25× быстрее)** | Устранён стековый спилл двух `Vector256<byte>` в `LastIndexOfAnyExcept(SearchValues<byte>)` |
| **`Utf8_SplitRanges_TrimAndRemoveEmpty`** | `155.8101 ns` | **`45.4139 ns`** | **`0.29` (3.43× быстрее)** | Кумулятивный эффект `4.25×` ускорения `TrimCore` на 11 токенах строки |
| `Baseline_SpanChar_Trim_UnicodeWhitespace` | `10.2063 ns` | `7.8373 ns` | **`0.77` (+30%)** | Ускорение таблично-векторного `Trim` для UTF-16 в CoreLib 11 |
| `Utf16_Equals_OrdinalIgnoreCase_Cyrillic` | `106.5433 ns` | `86.9628 ns` | **`0.82` (+22%)** | Оптимизация `Ordinal.EqualsIgnoreCase` для не-ASCII UTF-16 |
| `StringView_Equals` (`64 B` и `1024 B`) | `0.5327 / 7.9193 ns` | `0.4394 / 6.5771 ns` | **`0.83` (+20%)** | Более плотный пролог `SpanHelpers.SequenceEqual` на `AVX-512BW` |
| `Foreach_Utf8StringView_RuneEnumerator` (`128 Ascii`) | `47.77 ns` | `41.08 ns` | **`0.86` (+16%)** | Улучшение планирования регистрового цикла `Rune.DecodeFromUtf8` |
| `NativeUtf8_GetHashCode` (`6 B`) | `1.7596 ns` | `1.5258 ns` | **`0.87` (+15%)** | Уплотнение переходов в `switch (span.Length)` + `HashCode.Combine` |
| `NativeUtf8_GetHashCode` (`1024 B`) | `80.7646 ns` | `93.9311 ns` | **`1.16` (-14%)** | Планирование скалярного цикла `HashCode.AddBytes` со стековыми аккумуляторами |
| `InsertAt0_Overlap_InlineList` (`260 B`) | `9.2929 ns` | `12.8207 ns` | **`1.38` (-28%)** | Накладные расходы копирования/зануления временного `260 B` буфера (убирается P0-фиксом) |
| `Foreach_Utf8StringView_CharEnumerator` (`128 Ascii`) | `51.97 ns` | `92.08 ns` | **`1.77` (-44%)** | Чувствительность аллокатора регистров к записи `mov [rsp+40h], edx` от `['\0','\0']` (убирается P0-фиксом) |
| `Pass_ByValue_Cap64` (`260 B` struct) | `2.3906 ns` | `5.1610 ns` | **`2.16` (-54%)** | Повышенная цена `Memmove` при передаче `260 B` структуры по значению (решается передачей `in`: `0.238 ns`) |

---

## 5. Приоритизированный план оптимизаций (Roadmap `P0 / P1 / P2`)

> [!IMPORTANT]
> План строго разделён на **Часть A (Non-Breaking)** — внутренние улучшения реализации с 100% сохранением публичных сигнатур, семантики и бинарного лейаута структур, и **Часть B (Breaking / API / Layout / Marshaller)** — архитектурные расширения контрактов и изменения лейаута.

### Часть A: Non-Breaking оптимизации (внутренняя реализация, `0` ломающих изменений)

| Приоритет | Статус | Компонент и локация | Точное инженерное изменение | Ожидаемый выигрыш |
| :---: | :---: | :--- | :--- | :--- |
| **P0-1** | ✅ Выполнено (`886dd26`, `4723f1d`) | `Helpers/Utf8WhiteSpaceHelper` | Сужен `SearchValues<byte>` со `134` байт до `10` реальных ведущих байт Unicode `White_Space` (`0x20, 0x09, 0x0A, 0x0D, 0x0C, 0x0B, 0xC2, 0xE1, 0xE2, 0xE3`), обновлён `LastIndexOfAnyWhiteSpace` и убрано двойное декодирование `Rune` в `Utf8SplitHelper`. | **75×–83× ускорение** на кириллице, эмодзи, арабском и CJK (`536.21 ns → ~6.5 ns`). |
| **P0-2** | ✅ Выполнено (`190d7ad`) | `InlineList<T, TBuf>.Insert`, `InlineListView<T>.Insert` и `Helpers/InlineInsertHelper` | Исправлен баг tail-overlap в `InlineList.Insert`, удалён `InlineListBuilder` (`[CollectionBuilder]`), а стековые копии и `ArrayPool` заменены на безаллокационный in-place разворот блоков (`Span.Reverse`) в `InlineInsertHelper.InsertOverlapping`. | Исправление бага порчи данных при tail-overlap, `0 B` аллокаций и экономия до `2 096 B` стека. |
| **P0-3** | ✅ Выполнено (`7b68a7c`) | `Bool8.TryParse(ReadOnlySpan<byte>)`, `Bool32.TryParse` и `Helpers/BoolParseHelper` | Разделено на `[AggressiveInlining]` 32-битный битовый fast-path для `"true"`/`"false"` и `[NoInlining] TryParseUtf8Slow` с быстрым байтовым тримом ASCII/нулей до обращения к `Rune`. | **12×–15× ускорение** на чистых строках (`2.64–3.05 ns → ~0.20 ns`), **3×–4×** на строках с пробелами/`\0`. |
| **P0-4** | ✅ Выполнено (`17c571b`, `4723f1d`) | `Helpers/Utf8ComparisonHelper` и `Utf8StringViewExtensions` | Поднят `Ordinal` в инлайнируемые обёртки, вынесены `stackalloc char[256]` + `ArrayPool` в `[NoInlining]` UTF-16 фоллбэки, добавлены `O(value.Length)` ASCII fast-path для `StartsWith`/`EndsWith`/`IndexOf` за счёт самосинхронизации UTF-8 и пропуск `CommonPrefixLength` с откатом к началу руны. | `CompareTo` ASCII: **6×–8× быстрее**; `StartsWith` на смешанных буферах: **`O(N) → O(M)`**; `Equals` IgnoreCase ASCII: **~2× быстрее**. |
| **P0-5** | ✅ Выполнено (`b307e91`) | `Helpers/Utf8CaseHelper` | Объединены `Invariant`, `Culture` и `.NET 11` `Ordinal`, убран лишний пред-проход `Ascii.IsValid` на неперекрывающихся спанах, посимвольный цикл `Rune` заменён на пакетный конвейер `GetChars` → `ToUpper*`/`ToLower*` → `TryGetBytes`. | **~8× ускорение** на кириллице и Unicode (`1 182.78 ns → ~145 ns`) на `.NET 10` и `.NET 11`; **+25%** на ASCII. |
| **P0-6** | ✅ Выполнено (`a6b433b`) | `Utf8CharEnumerator`, `Utf16RuneEnumerator`, `Utf8LineEnumerator` и `Helpers/Utf8LineHelper` | Убран стековый локал `['\0', '\0']` в пользу прямой суррогатной арифметики в `Utf8CharEnumerator`, добавлен BMP fast-path без `out _current` в `Utf16RuneEnumerator` и реализован векторный сканер `Vector256`/`Vector128` в `Utf8LineHelper` без выхода из цикла на типографике `0xC2`/`0xE2`. | `Utf16RuneEnumerator` ASCII: **~3.8× быстрее**; `Utf8CharEnumerator` ASCII: **~2.4× быстрее**; `Utf8LineEnumerator` на типографике: **6×–9× быстрее**. |
| **P0-7** | ✅ Выполнено (`035c2ea`) | `Utf8ScopedCString` и `Utf16ScopedCString` | Заменена эвристика `3L * value.Length < pinnedBuffer.Length` + двойной проход `GetByteCount` + `GetBytes` на однопроходный `TryGetBytes` / `TryGetChars`, аллокация в куче вынесена в `[NoInlining]`, добавлен `[AggressiveInlining]` на фабрики. | **1.4×–1.8× ускорение** на длинах `86..255` символов и устранение возврата `16 B` структуры через стек. |
| **P1-1** | ✅ Выполнено (`22e2b1e`) | `ModuleAttributes.cs` (`[module: SkipLocalsInit]`) | Включён `[module: SkipLocalsInit]` на уровне всей сборки `SharpFFI.Primitives`. | Устранение холостого зануления `1 024 B` стековых буферов в прологах методов. |
| **P1-2** | ✅ Выполнено (`df2ce5b`) | `ReadOnlyUtf8CString`, `Utf8CString`, `ReadOnlyUtf16CString`, `Utf16CString` | Добавлена проверка первого байта/символа до сканирования нуль-терминатора в `Equals` и `CompareTo`; мутабельные `*CString` делегируют вызовы в `ReadOnly*CString`. | **10×–40× ускорение** при несовпадении первых символов (`5.11 ns → ~0.4 ns` на `256 B`). |
| **P1-3** | ✅ Выполнено (`dbbafbd`) | `Helpers/SpanHashHelper`, `Utf8StringView.GetHashCode`, `Utf16StringView.GetHashCode` | В диапазоне `9..16 B` переход на `2× ulong` + 3-аргументный `HashCode.Combine` без спилла в стек; регистровый fast-path расширен до `17..32 B` (`4× ulong`), покрывая также UTF-16 строки до `16` символов. | **~2× ускорение** хеширования ключей `9..32 B` и UTF-16 строк `9..16` символов. |
| **P1-4** | ✅ Выполнено (`4710a64`) | `Utf8String`, `Helpers/Utf8WhiteSpaceHelper`, `InlineList` | `Utf8String.Span` и `Length` сведены к 1 ветвлению (с учётом инварианта `Length >= 1`), в `Trim*`/`TrimRange` добавлена быстрая отсечка по печатному ASCII `'!'..'~'`, в конструкторе `InlineList` для ссылочных типов очищается только хвост `[count..Capacity)`. | Меньше ветвлений во всех методах `Utf8String`, мгновенный выход `Trim` на чистых токенах (`~0.5 ns`). |
| **P2-1** | ✅ Выполнено (`222ebd2`, `4723f1d`, `e9b3111`) | `Helpers/BoolFormatHelper`, `Bool8`, `Bool32`, `Utf8StringMarshaller`, `InlineList`, `InlineListView` | Вынесен `BoolFormatHelper` на `BinaryPrimitives.WriteUInt32LittleEndian` без `Memmove`, безветвевой `CompareTo` в `Bool8`/`Bool32`, одиночное копирование `NullTerminatedSpan` в `Utf8StringMarshaller.ConvertToUnmanaged`, снятие `[AggressiveInlining]` со сдвиговых `Insert`/`RemoveAt`/`RemoveRange`. | Устранение вызовов `Memmove` при форматировании булевых типов и снижение давления на L1i-кеш инструкций. |

---

### Часть B: Архитектурные, поведенческие, API, Layout и Marshaller предложения

| Приоритет | Статус | Предложение и затрагиваемый контракт | Анализ компромиссов и принятое решение |
| :---: | :---: | :--- | :--- |
| **P0** | ✅ Выполнено (`035c2ea`) | **Stateful маршаллеры `NativeUtf8CStringMarshaller` и `NativeUtf16CStringMarshaller` (`[NativeMarshalling]`, `MarshalMode.ManagedToUnmanagedIn`)** | Добавлены входные stateful-маршаллеры с `GC.KeepAlive` в `Free()`. Полностью закрыт риск преждевременной финализации нативного буфера во время вызова неуправляемой функции при `0 B` аллокаций. |
| **P0 (доп.)** | ✅ Выполнено (`222ebd2`) | **Ограничение `Utf8StringMarshaller` входными режимами (`ManagedToUnmanagedIn` и `ElementIn`)** | Убран `MarshalMode.Default` (`Out`/`Return`/`Ref`), чтобы генератор `[LibraryImport]` не вызывал `NativeMemory.Free` на возвращённых из C невладеющих указателях (`const char*`). Для возврата из C используются `ReadOnlyUtf8CString` / `Utf8CString` с явным `.ToUtf8String()` при необходимости. |
| **P1** | 🚫 Отменено | **Фабрика `InlineList<TItem, TBuffer>.InitEmpty(out InlineList<TItem, TBuffer> list)`** | Отменено за ненадобностью после удаления `InlineListBuilder` (`[CollectionBuilder]`, `190d7ad`) и включения `[module: SkipLocalsInit]` (`22e2b1e`): конструктор `new InlineList<T, TBuffer>(default)` уже инициализирует список по ссылке `this` без возврата структуры по значению и без зануления буфера. |
| **P1** | ✅ Выполнено (`4710a64`) | **Перевод `Utf8String.Create<TState>` на `GC.AllocateUninitializedArray<byte>(length + 1)`** | Выровнен со всеми остальными фабриками `Utf8String` с явной записью `bytes[length] = 0` и предупреждением в `<remarks>`, что колбэк `SpanAction` обязан перезаписать все `length` байт. |
| **P1** | 🚫 Отменено | **Быстрые перегрузки без пред-скана `IndexOf('\0')` (`truncateAtEmbeddedNull` / `*Unsafe`) в `ScopedCString` и `NativeCString`** | Отменено ради сохранения базового инварианта типов: в отличие от голого `byte*`, `Native*CString` и `*ScopedCString` хранят `_length` и отдают `.Span`; пропуск поиска внутреннего `\0` привёл бы к расхождению между C-строкой и `.Span` в C# при минимальном выигрыше поверх одного векторного прохода и раздувании 12 публичных сигнатур. |
| **P1** | 🚫 Отменено | **Отдельный метод `EnumerateAsciiLines()` / `EnumerateLfLines()` (только `\n` и `\r\n`)** | Отменено ради сохранения строгого паритета API 1:1 с `System.MemoryExtensions` между UTF-8 и UTF-16: основной `EnumerateLines()` уже ускорен в 6×–9× через векторный `Utf8LineHelper`, а для сырого разбиения по `'\n'` уже доступен стандартный `Split((byte)'\n')`. |
| **P2** | ✅ Выполнено (`b0b5b6e`) | **Перестановка полей `InlineList<TItem, TBuffer>`: `int _count` по смещению `+0` перед `TBuffer _buffer`** | Счётчик `_count` перенесён на смещение `+0` (в одну кеш-линию L1d с первыми элементами буфера, без смещения в x86-инструкциях и без увеличения `sizeof`), что также унифицировало бинарный лейаут `InlineList` со сгенерированным `[FixedList]` и C-структурой `struct { int count; T items[N]; }`. |
| **P2** | ✅ Выполнено частично (`8da7780`) / 🚫 `TryReplace` отменён | **Ускоренный 64-битный алгоритм в `GetHashCodeLong` (`> 32 B`) и идея API `TryReplace` для подстрок** | В `SpanHashHelper.GetHashCodeLong` скалярный 32-битный `HashCode.AddBytes` заменён на 64-битный 4-полосный цикл (`32 B` за шаг) с перекрывающимся чтением хвоста и пер-процессным зерном `ProcessSeed` (`0` внешних зависимостей). Добавление кастомного `TryReplace` для подстрок отменено ради сохранения 1:1 совместимости расширений с `System.MemoryExtensions`. |
| **Арх. (доп.)** | ✅ Выполнено (`4723f1d`, `dcd865a`, `17b76d7`) | **Консолидация всех внутренних хелперов в `src/SharpFFI.Primitives/Helpers` и вынесение `SpanBufferHelper`** | Все 10 внутренних хелперов вынесены в единое пространство имён `SharpFFI.Primitives.Helpers` (по одному типу на файл, без магических чисел), а адресная арифметика `IInlineArray` и `InlineListView` объединена через `SpanBufferHelper`. |

---

## 6. Где оптимизировать НЕ нужно (доказанная оптимальность в ASM)

Ниже перечислены подсистемы, где дизассемблирование `x86-64-v4` / `AVX-512` подтвердило генерацию эталонного машинного кода на уровне физического предела микроархитектуры Zen 5 — любые попытки «ручного тюнинга» (`unsafe`-арифметика, ручные векторы) лишь ухудшат читаемость или помешают оптимизатору RyuJIT:

1. **Прозрачные маршаллеры `Utf8CStringMarshaller`, `Utf8CStringMarshaller.ReadOnly`, `Utf16CStringMarshaller` и `Utf16CStringMarshaller.ReadOnly`** ([`MarshallersBenchmarks-asm.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md)):
   - Полный round-trip `ConvertToUnmanaged` + `ConvertToManaged` компилируется в **`5–8 байт`** (`mov rax, [rcx+70h]; ret`), замер — **`0.0000 ns`**, **`0 B`**.
2. **Пиннингующий путь `Utf8StringMarshaller.GetPinnableReference` и `fixed (byte* p = utf8Str)`** ([`MarshallersBenchmarks-asm.md`](results/SharpFFI.Benchmarks.MarshallersBenchmarks-asm.md), [`Utf8StringBenchmarks-asm.md`](results/SharpFFI.Benchmarks.Utf8StringBenchmarks-asm.md)):
   - Прямая адресная арифметика `add rax, 10h` над внутренним `byte[]` без копирования памяти и без канарейки стека: **`0.48–0.94 ns`** независимо от размера строки (`O(1)`).
3. **Векторное сканирование нуль-терминатора `Utf8CString.AsReadOnlyView()` и `Utf16CString.AsReadOnlyView()`** ([`NullTerminatedScanAndDecodeBenchmarks-asm.md`](results/SharpFFI.Benchmarks.NullTerminatedScanAndDecodeBenchmarks-asm.md)):
   - Прямое раскрытие в 64-байтовый цикл `AVX-512BW` `vmovups zmm0, [rcx+rbx]; vptestnmb k1, zmm0, zmm0; kmovq rdx, k1; tzcnt rcx, rdx` (`1.28 ns` на 16 B, `8.26 ns` на 2 КБ = **`248 ГБ/с`** из L1d-кеша).
4. **Побайтовое сравнение `ReadOnlyUtf8StringView.Equals` / `SequenceEqual` и одиночная замена `Replace(byte, byte)`** ([`StringViewExtensionsBenchmarks-asm.md`](results/SharpFFI.Benchmarks.StringViewExtensionsBenchmarks-asm.md)):
   - Генерируют чистые 64-байтовые `AVX-512BW` циклы `vpcmpnequb k1, zmm0, [r10+rcx]; kortestq k1, k1` (`0.40 ns` на 64 B, `6.49 ns` на 1 КБ) и безветвевое слияние по маске `vpblendmb zmm2{k1}, zmm2, zmm1` (`1.09 ns` на 128 B).
5. **Статическая диспетчеризация `IInlineArray<TSelf, TItem>`, передача `in InlineList`, `RemoveSwap` и `Clear()` для blittable-типов** ([`InlineCollectionsBenchmarks-asm.md`](results/SharpFFI.Benchmarks.InlineCollectionsBenchmarks-asm.md)):
   - `100%` вызовов `constrained. TBuffer` девиртуализируются в константы и прямую адресацию `[rdx + rax*4]`; `in InlineList` благодаря корректной разметке `readonly` членов передаётся за **`0.1780 ns`** (`12 B` ASM, хвостовой `jmp`, `0` защитных копий); `Clear()` на blittable-структуре сводится к одной записи `mov [rsp+offset], 0`.
6. **Базовые операторы `Bool8` / `Bool32` (`==`, `!=`, `<`, `>`, `!`, `true`/`false`), `Bool32Marshaller` и `Utf16CharEnumerator`** ([`BooleanAndFormattingBenchmarks-asm.md`](results/SharpFFI.Benchmarks.BooleanAndFormattingBenchmarks-asm.md), [`LineAndUtf16EnumeratorBenchmarks-asm.md`](results/SharpFFI.Benchmarks.LineAndUtf16EnumeratorBenchmarks-asm.md)):
   - Генерируют минимальные безветвевые последовательности `cmp` + `setne`/`sete` + `movzx` (`0.0002–0.0058 ns`) и 5-инструкционный регистровый цикл обхода символов (`56.36 ns` на 256 символов — 100% паритет с сырым `ReadOnlySpan<char>`).

---

## 7. Итоги выполнения плана оптимизаций

Все задачи аудита по библиотеке `SharpFFI.Primitives` проработаны и закрыты на ветке `optimization`.

### 7.1. Что сделано (выполненные пункты)

1. **Закрыты все 7 критических задач `P0` (`P0-1`..`P0-7`) и исправлены риски безопасности FFI**:
   - Сужен набор `SearchValues<byte>` для поиска пробелов Unicode в `Utf8WhiteSpaceHelper` со `134` до `10` реальных ведущих байт (`886dd26`), добавлена быстрая отсечка по печатному ASCII `'!'..'~'` в `Trim*` (`4710a64`).
   - Исправлен баг tail-overlap в `InlineList.Insert`, удалён `InlineListBuilder` (`[CollectionBuilder]`), а `ArrayPool` и стековые копии заменены на безаллокационный in-place разворот блоков в `InlineInsertHelper` (`190d7ad`).
   - Вынесены быстрые безветвевые/битовые пути парсинга и форматирования булевых типов в `BoolParseHelper` (`7b68a7c`) и `BoolFormatHelper` (`e9b3111`).
   - Оптимизированы `Utf8ComparisonHelper` (`17c571b`) и `Utf8CaseHelper` (`b307e91`): вынесены `stackalloc`/`ArrayPool` из горячих путей в `[NoInlining]` фоллбэки, добавлены `O(value.Length)` ASCII fast-path для `StartsWith`/`EndsWith`/`IndexOf`, пропуск `CommonPrefixLength` и пакетная векторная смена регистра.
   - Ускорены все перечислители (`Utf8CharEnumerator`, `Utf16RuneEnumerator`, `Utf8LineEnumerator` + векторный `Utf8LineHelper` на `Vector256`/`Vector128`, `a6b433b`).
   - Фабрики `Utf8ScopedCString` и `Utf16ScopedCString` переведены на однопроходные `TryGetBytes`/`TryGetChars`; для `NativeUtf8CString` и `NativeUtf16CString` добавлены входные stateful-маршаллеры с `GC.KeepAlive` (`035c2ea`), а `Utf8StringMarshaller` ограничен входными режимами `ManagedToUnmanagedIn` и `ElementIn` во избежание освобождения невладеющих C-указателей (`222ebd2`).
2. **Закрыты все задачи уровней `P1` и `P2`**:
   - Включён `[module: SkipLocalsInit]` для всей сборки `SharpFFI.Primitives` (`22e2b1e`).
   - Добавлена мгновенная отсечка по первому символу до сканирования нуль-терминатора в `Equals` и `CompareTo` у всех четырёх `*CString` (`df2ce5b`).
   - Хеширование вынесено в `SpanHashHelper`: регистровый fast-path расширен до `32 B` (`2× ulong` для `9..16 B`, `4× ulong` для `17..32 B`, `dbbafbd`), а `GetHashCodeLong` (`> 32 B`) переведён на 64-битный 4-полосный цикл с перекрывающимся чтением хвоста и пер-процессным зерном `ProcessSeed` (`8da7780`).
   - Свойства `Utf8String.Span` и `Length` сведены к одному ветвлению, `Utf8String.Create` переведён на `GC.AllocateUninitializedArray`, в конструкторе `InlineList` для ссылочных типов очищается только неиспользуемый хвост (`4710a64`), снят лишний `[AggressiveInlining]` со сдвиговых методов `InlineList` / `InlineListView` (`e9b3111`), а поле `_count` в `InlineList` переставлено перед `_buffer` (`b0b5b6e`).
   - Все 10 внутренних хелперов консолидированы в `src/SharpFFI.Primitives/Helpers` (`4723f1d`, `dcd865a`), включая общую адресную прослойку `SpanBufferHelper` для `IInlineArray` и `InlineListView` (`17b76d7`).

### 7.2. Что отменено и по какой причине

1. **`InlineList.InitEmpty(out ...)`**: необходимость в отдельном методе отпала после удаления `InlineListBuilder` (`[CollectionBuilder]`) и включения `[module: SkipLocalsInit]` — вызов конструктора `new InlineList<T, TBuffer>(default)` уже принимает `this` по ссылке без возврата структуры по значению и без холостого обнуления буфера.
2. **Отдельный перечислитель строк только по `\n` (`EnumerateAsciiLines` / `EnumerateLfLines`)**: отменён ради сохранения строгого паритета API 1:1 с `System.MemoryExtensions` между UTF-8 и UTF-16. Основной `EnumerateLines()` уже векторизован в `Utf8LineHelper` без просадки на типографике `0xC2`/`0xE2`, а для простого разбиения по байту `'\n'` штатно работает `Split((byte)'\n')`.
3. **Пропуск пред-скана `IndexOf('\0')` (`truncateAtEmbeddedNull` / `*Unsafe` перегрузки) в `NativeCString` и `ScopedCString`**: отменён, чтобы не ломать ключевой инвариант типов. В отличие от сырого `byte*`, `Native*CString` и `*ScopedCString` хранят точную длину `_length` и предоставляют `.Span`; отказ от поиска внутреннего `\0` привёл бы к расхождению между строкой со стороны C и `.Span` в C# при минимальном выигрыше относительно одного SIMD-прохода `IndexOf('\0')` и раздувании 12 сигнатур фабрик.
4. **Кастомный метод `TryReplace` для UTF-8 подстрок**: отменён для сохранения консистентности расширений `StringView` со стандартным `System.MemoryExtensions`, в котором присутствуют только поэлементные перегрузки `Replace` и `ReplaceAny*`.

### 7.3. Что ещё осталось сделать

По самой рантайм-библиотеке `SharpFFI.Primitives` незакрытых задач из аудита не осталось. Дальнейшие шаги на уровне репозитория:

1. **Повторный контрольный замер бенчмарков (`SharpFFI.Benchmarks`)**: при необходимости перезапустить сьюты на `.NET 10.0` и `.NET 11.0` и обновить первичные выгрузки в [`RAW_RESULTS.md`](RAW_RESULTS.md) и папке [`results/`](results/), которые сейчас отражают исходный baseline до оптимизаций.
2. **Доработка кодогенераторов и анализаторов `SharpFFI.Generators` (см. [`docs/TODO.md`](../TODO.md))**:
   - перевод `FixedArrayGenerator` и `FixedListGenerator` со сгенерированных полей `Item0..ItemN` на `[InlineArray]`, реализация `IInlineArray<TSelf, T>` на `[FixedArray]` и проекции `.AsView()` (`InlineListView<T>`) + безопасного `Insert` (self-aliasing / overlap) на `[FixedList]`;
   - перевод `FixedStringGenerator` на `[InlineArray]` и генерация `ISpanFormattable` / `IUtf8SpanFormattable`;
   - поддержка вложенных типов (`Nested Structs`), настраиваемого базового типа в `[Handle]`, настраиваемого типа счётчика в `[FixedList]`, а также диагностик `FFI0005`–`FFI0006` и анализатора контроля `Dispose`/`using` для `ScopedCString`.
