# Архитектура проекта SharpFFI

## Главная идея
**SharpFFI** решает задачу высокопроизводительного FFI между C# и C/C++ без внешних конфигурационных файлов и парсинга C/C++ заголовков:

* **C# как Source of Truth**: конфигурация задаётся атрибутами прямо на C#-структурах (`[InlineUtf8CString]`, `[InlineUtf16CString]`, `[InlineBuffer]`, `[InlineList]`, `[Handle]`), а `SharpFFI.Primitives` служит эталоном API и форматирования для кодогенераторов.
* **Zero-Allocation и прозрачная модель памяти**: операторы приведения никогда не аллоцируют кучу и не создают висячих ссылок на стек; проекции оформлены через `As*()`, а копирование и транскодирование — через явные `From*()` / `TryFrom*()` / `To*()`.
* **Совместимость с NativeAOT и проверка на этапе компиляции**: все рантайм-сборки совместимы с `IsAotCompatible` / `IsTrimmable`, а ошибки объявления структур отлавливаются анализаторами `FFI0001`–`FFI0007`.

---

## Структура решения
Рантайм-проекты таргетятся на `net10.0` и `net11.0`, генераторы и анализаторы Roslyn — на `netstandard2.0` (`Microsoft.CodeAnalysis` `5.0.0`):

1. **`SharpFFI.Annotations`**
   * Декларативные атрибуты `[InlineUtf8CString]`, `[InlineUtf16CString]`, `[InlineBuffer]`, `[InlineList]`, `[Handle]`, `[Handle<T>]`, базовый `TypeGeneratorAttribute` и `DefaultHandleCtor` (`[Conditional("SHARPFFI_COMPILE_TIME")]`, без рантайм-нагрузки).

2. **`SharpFFI.Primitives`**
   * Примитивы, инлайн-коллекции и кастомные маршаллеры (`[module: SkipLocalsInit]`):
   * **Строки (`Utf8` и `Utf16`)**:
     - `Utf8String`: неизменяемая управляемая нуль-терминированная UTF-8 строка размером в одну ссылку (`byte[Length + 1]`) с `Create`, конкатенацией `+`, zero-copy входным пиннингом (`Utf8StringMarshaller`) и конвертацией `.ToUtf8String()` со всех UTF-8 и UTF-16 типов.
     - `Utf8CString` / `ReadOnlyUtf8CString`, `Utf16CString` / `ReadOnlyUtf16CString`: blittable невладеющие указатели на нуль-терминированные строки (прямой `extern` и zero-copy `fixed` на `Span<T>` в `[LibraryImport]`).
     - `Utf8StringView` / `ReadOnlyUtf8StringView`, `Utf16StringView` / `ReadOnlyUtf16StringView`: `ref struct` представления с методами `GetLength`, `GetHashCode`, `ISpanFormattable` / `IUtf8SpanFormattable` и полным набором расширений `MemoryExtensions` (`Utf8StringViewExtensions`, `Utf16StringViewExtensions`).
     - `NativeUtf8CString` / `NativeUtf16CString`: строки в `NativeMemory` (`IDisposable`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>`) с фабриками из спанов, указателей и C-строк обеих кодировок и входными маршаллерами `Native*CStringMarshaller`.
     - `Utf8ScopedCString` / `Utf16ScopedCString`: стековый маршалинг на базе `ScopedBuffer<T>` (включая перекрёстное транскодирование `FromUtf16CString` / `FromUtf8CString`) через `stackalloc` с fallback на `NativeMemory`.
     - `Utf8RuneEnumerator` / `Utf16RuneEnumerator`, `Utf8CharEnumerator` / `Utf16CharEnumerator`, `Utf8LineEnumerator`: безаллокационные перечислители для `foreach`.
   * **Указатели и спаны указателей**: blittable-указатели `Ptr<T>` (`T*`) и `ReadOnlyPtr<T>` (`const T*`) и не-`ref` спаны `PtrSpan<T>` / `ReadOnlyPtrSpan<T>` (`{ Pointer, size_t Length }` для полей FFI-структур и `iovec`) с работой в generic-контейнерах и safe-коде, адресной арифметикой, `AsNullTerminatedSpan()` и строковыми проекциями `PtrUtf8Extensions` / `PtrUtf16Extensions`.
   * **Булевы типы**: blittable-структуры `Bool8` (`1 B`) и `Bool32` (`4 B`) с нормализованным свойством `Value` (`0`/`1`), диагностическим `RawValue`, форматированием и парсингом.
   * **Инлайн-коллекции (`SharpFFI.Primitives.Collections`)**:
     - `IInlineBuffer<TSelf, TItem>` и `IInlineList<TSelf, TItem>` (`static abstract` контракты с передачей `in` / `ref` без копирования инлайн-буферов по значению) и буферы `InlineBuffer2<T>`–`InlineBuffer256<T>` с расширениями `AsUtf8View` / `AsUtf16View` для `byte` и `char`.
     - `InlineList<TItem, TBuffer>`: список фиксированной ёмкости с раскладкой `{ int _count; TBuffer _buffer; }`, безопасной очисткой GC-ссылок и in-place вставкой перекрывающихся срезов.
     - `InlineListView<TItem>`: универсальная `ref struct` проекция поверх `Span<TItem>` и внешнего счётчика (`ref int` / `ref uint` / указатели), неявно приводимая к `Span<TItem>` и `ReadOnlySpan<TItem>`.
     - `ScopedBuffer<T>` и `NativeBuffer<T>` (+ статические фабрики `ScopedBuffer` / `NativeBuffer` и строковые проекции `BufferUtf8Extensions` / `BufferUtf16Extensions`): короткоживущий `ref struct` буфер (`stackalloc` + fallback в `NativeMemory`, `0 B` GC) и долгоживущий RAII-владелец неуправляемой памяти с поддержкой `AlignedAlloc` / `AlignedRealloc` / `AlignedFree` и `Resize`.
     - `ScopedArena`: страничный `ref struct` bump-pointer аллокатор (`stackalloc` + неперемещаемые overflow-страницы `NativeMemory.AlignedAlloc`, точный `alignof(T)`, `Reset()`, `0 B` GC) для линейной упаковки графов структур, срезов и массивов C-строк (`AllocUtf8` / `AllocUtf16`, `AllocUtf8Strings` / `AllocUtf16Strings`).
   * **Хелперы (`SharpFFI.Primitives.Helpers`)**: алгоритмическое ядро примитивов и публичные `[EditorBrowsable(Never)]` хелперы для сгенерированного кода (`SpanBufferHelper`, `InlineInsertHelper`, `InlineCStringHelper`, `Utf8TranscodeHelper`, `InlineUtf8InterpolatedStringHandler`, `InlineUtf16InterpolatedStringHandler`).

3. **`SharpFFI.Generators.Core`**
   * Базовая инфраструктура генераторов и анализаторов: `DiagnosticDescriptors` (`FFI0001`–`FFI0007`), правила `AttributeRule`, спецификации `TypeGenerationSpec` / `TypeGenerationSpec<TContext>`, базовый генератор `TypeGenerator<TContext>`, анализатор `TypeAttributeAnalyzerBase`, структурно-сравнимая модель `TargetStructInfo` (включая условную эмиссию `[SkipLocalsInit]` и XML `<remarks>` с бинарным лейаутом) и `SymbolExtensions`.

4. **`SharpFFI.Generators.CodeFixes`**
   * `TypeModifierCodeFixProvider` для автоматического добавления обязательных (`partial`, `readonly`) и удаления запрещённых модификаторов.

5. **`SharpFFI.Generators.C`**
   * Инкрементальные генераторы C-типов и анализатор `CTypeAttributeAnalyzer` с 1-в-1 соответствием API и форматирования `SharpFFI.Primitives` (эмитируют `[SkipLocalsInit]` при `AllowUnsafe` и автоматическую XML-спецификацию бинарного лейаута памяти `<remarks>`):
     - `InlineUtf8CStringGenerator` и `InlineUtf16CStringGenerator`: инлайн C-строки на базе `[InlineArray]` (`byte` для UTF-8 и blittable `ushort` для UTF-16) с однопроходными фабриками `From*` / `TryFrom*` / `From*Truncated`, `ISpanParsable` / `IUtf8SpanParsable`, `Slice`, равенством/сравнением на обоих вариантах мутабельности, перезаписью `Set*` / `TrySet*` и безаллокационной интерполяцией `TryWrite`.
     - `InlineBufferGenerator`: обобщённые фиксированные буферы `[InlineBuffer(N)]` (`IInlineBuffer<TSelf, T>`) без повторного зануления в конструкторе/`FromSpan`, с `readonly GetEnumerator()` и генерируемыми `ref readonly` расширениями `AsReadOnlyUtf8View` / `AsReadOnlyUtf16View` для `<byte>` и `<char>`.
     - `InlineListGenerator`: обобщённые инлайн-списки `[InlineList(N)]` (`IInlineList<TSelf, T>`), генерируемые как тонкий `[AggressiveInlining]` фасад поверх `InlineList<T, __InlineBuffer>` (включая `ref readonly` расширения `AsReadOnlyUtf8View` / `AsReadOnlyUtf16View` для `<byte>` и `<char>`).
     - `HandleGenerator`: дескрипторы `[Handle]` / `[Handle<T>]` (включая `ref struct`), поддерживающие безветвевой `CompareTo`, `<`, `>`, `<=`, `>=`, `!`, `operator true` / `false` и безаллокационное форматирование.

6. **`SharpFFI.Generators.Cpp`** — проект-заглушка под будущую кодогенерацию для C++.
7. **`SharpFFI.Demo`** — демонстрационное приложение (`net10.0` / `net11.0`).
8. **`SharpFFI.Benchmarks`** — 13 сьютов BenchmarkDotNet (`net10.0` / `net11.0`).
9. **`SharpFFI.Primitives.Tests`** и **`SharpFFI.Generators.Tests`** — self-hosted модульные тесты на базе `xunit.v3` и **Microsoft.Testing.Platform (MTP v2)** без внешних assertion-библиотек и VSTest-адаптеров.

---

## Принципы проектирования генераторов Roslyn

* **`RegisterSourceOutput` vs `RegisterImplementationSourceOutput`**:
  * `RegisterSourceOutput` применяется там, где генератор добавляет новые публичные члены, операторы или интерфейсы (`[Handle]`, `[InlineBuffer]`, `[InlineList]`, `[Inline*CString]`).
  * `RegisterImplementationSourceOutput` зарезервирован для будущих генераторов, где пользователь сам объявляет сигнатуры `partial`-методов (например, тел P/Invoke-обёрток и C++ трамплинов), чтобы IDE не перегенерировала тела при каждом нажатии клавиши.
* **Переиспользование `SharpFFI.Primitives.Helpers` вместо дублирования кода**: сложная логика (работа со спанами буферов, перекрывающиеся вставки, транскодирование и интерполяция) вынесена в `[EditorBrowsable(Never)]` хелперы `SharpFFI.Primitives.Helpers`, поэтому `.g.cs` файлы остаются тонкими и идентичными коду примитивов.
* **Чистые value-equatable модели пайплайна**: в `TargetStructInfo` и `*Context` никогда не хранятся `ISymbol`, `SyntaxNode`, `Compilation` или `Location`, что гарантирует `O(1)` инкрементальное кэширование.
