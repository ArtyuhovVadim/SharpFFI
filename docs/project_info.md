# Архитектура и описание проекта SharpFFI

## Главная идея и философия
**SharpFFI** решает проблему сложного interop-взаимодействия между C/C++ и C#. Существующие генераторы часто требуют сложных и нестандартных конфигурационных файлов, а анализ C/C++ кода — это нестабильный и тяжелый процесс.

SharpFFI «переворачивает» этот подход:
* **C# как Source of Truth (источник истины)**: Анализируется не C/C++ код, а сам C# код. Вся конфигурация задается через C#-атрибуты (`[FixedString]`, `[FixedArray]`, `[FixedList]`, `[Handle]`), что избавляет от боли внешних конфигурационных файлов.
* **Максимальная производительность и Zero-Allocation**: Упор на ручной контроль, маппинг памяти 1 к 1 и отсутствие скрытых аллокаций мусора (GC).
* **Безопасность и предсказуемость**: Использование safe buffer шаблонов вместо небезопасных fixed-буферов с висячими указателями, полная совместимость с NativeAOT/Trimming и валидация сигнатур на уровне компилятора через собственные Roslyn-анализаторы.
* **Лучше написать чуть больше кода в C#, но получить 100% контроль** и прозрачный API, чем бороться с черным ящиком чужого генератора.

---

## Структура решения
Проект разбит на модули со строгим разделением ответственности (рантайм-проекты таргетятся на `net10.0` и `net11.0`, анализаторы и генераторы Roslyn — на `netstandard2.0`):

1. **`SharpFFI.Annotations`**
   * Содержит легковесные декларативные атрибуты для разметки структур: `[FixedString]`, `[FixedArray]`, `[FixedList]`, `[Handle]`.
   * Не содержит логики рантайма, подключается без лишних зависимостей.

2. **`SharpFFI.Primitives`**
   * Высокопроизводительные примитивы и кастомные маршаллеры для маппинга нативных данных в C# (сборка помечена `[module: SkipLocalsInit]`, все внутренние алгоритмические ядра вынесены в изолированный модуль `SharpFFI.Primitives.Helpers`).
   * **Строки**: Полная система строковых примитивов для прикладного C#-кода и FFI, разделенная по кодировкам (`Utf8` и `Utf16`):
     - `Utf8String`: неизменяемая управляемая нуль-терминированная UTF-8 строка размером в одну ссылку (`byte[Length + 1]`), поддерживающая `Utf8String.Create`, конкатенацию (`+`), срезы `ReadOnlyUtf8StringView`, `fixed`, zero-copy входной пиннинг в `[LibraryImport]` через `Utf8StringMarshaller` (`ManagedToUnmanagedIn`, `ElementIn`) и конвертацию `.ToUtf8String()` со всех UTF-8 типов.
     - `Utf8CString` / `ReadOnlyUtf8CString`, `Utf16CString` / `ReadOnlyUtf16CString`: тонкие non-owning указатели на нуль-терминированные строки с `[NativeMarshalling]` (`Utf8CStringMarshaller`, `Utf16CStringMarshaller`), операторами сравнения и форматированием (`ISpanFormattable`, `IUtf8SpanFormattable`).
     - `Utf8StringView` / `ReadOnlyUtf8StringView`, `Utf16StringView` / `ReadOnlyUtf16StringView`: `ref struct` представления со спанами, поддержкой `fixed` (`GetPinnableReference`), проверками (`IsAscii`, `IsValidUtf8`), методами `GetLength`, `GetHashCode`, реализацией интерфейсов (`IEquatable<T>`, `IComparable<T>`, `ISpanFormattable`, `IUtf8SpanFormattable` с `allows ref struct`) и полным набором методов расширения стандартной библиотеки (`Utf8StringViewExtensions`, `Utf16StringViewExtensions` на базе блоков `extension` C# 15, включая SIMD ASCII fast-paths и `.NET 11` API).
     - `NativeUtf8CString` / `NativeUtf16CString`: строки со стабильным адресом в нативной куче (`NativeMemory`), реализующие `IDisposable`, `ISpanFormattable`, `IUtf8SpanFormattable`, `ISpanParsable<T>` и `IUtf8SpanParsable<T>`, со встроенными входными маршаллерами `NativeUtf8CStringMarshaller` и `NativeUtf16CStringMarshaller` (`ManagedToUnmanagedIn`, `ElementIn`).
     - `Utf8ScopedCString` / `Utf16ScopedCString`: стековый маршалинг входных строк через `stackalloc` с автоматическим fallback на `NativeMemory`, реализацией `IDisposable`, `IEquatable<T>`, `IComparable<T>`, `ISpanFormattable` и `IUtf8SpanFormattable`.
     - `Utf8RuneEnumerator` / `Utf16RuneEnumerator`, `Utf8CharEnumerator` / `Utf16CharEnumerator` и `Utf8LineEnumerator`: безаллокационные перечислители Unicode-скаляров (`Rune`), UTF-16 кодовых единиц (`char`) и строк текста (`EnumerateLines()`), поддерживающие `foreach` напрямую.
   * **Булевы типы**: ABI-совместимые примитивы с фиксированным бинарным размером (`Bool8`, `Bool32`), stateless-маршаллерами (`Bool8Marshaller`, `Bool32Marshaller`) и полным набором современных интерфейсов BCL (`IEqualityOperators`, `IComparisonOperators`, `ISpanFormattable`, `IUtf8SpanFormattable`, `ISpanParsable`, `IUtf8SpanParsable`).
   * **Инлайн-коллекции (`SharpFFI.Primitives.Collections`)**: Безаллокационные коллекции фиксированной ёмкости для прикладных структур данных и FFI:
     - `IInlineArray<TSelf, TItem>` и набор готовых буферов `InlineBuffer2<T>`–`InlineBuffer256<T>` на базе `[InlineArray]`.
     - `InlineList<TItem, TBuffer>`: список переменной длины с последовательной раскладкой `{ int _count; TBuffer _buffer; }` (совместимой с `[FixedList]` и C-структурами `struct { int count; T items[N]; }`), подходящий как для `unmanaged`, так и для ссылочных GC-типов с автоматической очисткой удалённых слотов, стековыми операциями `Peek` / `PeekMut` / `TryPeek`, in-place обработкой перекрывающихся вставок (`InlineInsertHelper`), поддержкой `fixed` (`GetPinnableReference`) и проекции `.AsView()`.
     - `InlineListView<TItem>` (+ фабрика `InlineListView`): универсальная `readonly ref struct` проекция поверх произвольного `Span<TItem>` и внешнего счётчика (`ref int` / `ref uint` или сырых указателей `TItem*` + `int*` / `uint*`), стирающая тип `TBuffer` и позволяющая работать напрямую поверх `InlineList`, `stackalloc`, массивов и нативных C/C++ структур.
   * **Внутренние хелперы (`SharpFFI.Primitives.Helpers`)**: Изолированный нижний слой без внешних зависимостей (`SpanHashHelper`, `SpanBufferHelper`, `InlineInsertHelper`, `BoolParseHelper`, `BoolFormatHelper`, `Utf8FormatHelper`, `Utf8WhiteSpaceHelper`, `Utf8ComparisonHelper`, `Utf8CaseHelper`, `Utf8SplitHelper`, `Utf8LineHelper`).

3. **`SharpFFI.Generators.Core`**
   * Фундамент для инкрементальных генераторов и анализаторов:
     - Описания диагностик `DiagnosticDescriptors` (`FFI0001`–`FFI0004` со статусом `Error`).
     - Анализаторы модификаторов типов `TypeModifierAnalyzer` (правила `Required`, `Forbidden`, `Allowed`).
     - Анализатор имен структур `FixedStringNameAnalyzer`.
     - Утилиты построения кода `SourceCodeBuilder` и расширения символов `NamedTypeSymbolExtensions`.

4. **`SharpFFI.Generators.CodeFixes`**
   * Roslyn CodeFix-провайдеры (например, `TypeModifierCodeFixProvider` для автоматического добавления `partial` или удаления запрещенных модификаторов).

5. **`SharpFFI.Generators.C`**
   * Инкрементальные генераторы исходного кода C#:
     - `FixedStringGenerator`: генерация нуль-терминированных UTF-8 строк фиксированного размера с безопасным внутренним представлением буфера (`Buffer`), свойствами `Capacity`, `Length`, методами `AsSpan()`, `AsView()`, конструкторами и операторами сравнения.
     - `FixedArrayGenerator`: генерация фиксированных generic-массивов (`[FixedArray(size)]`).
     - `FixedListGenerator`: генерация generic-списков фиксированной емкости (`[FixedList(capacity)]`) со счетчиком `_count`, методами `Append`, `Pop`, `RemoveAt`, `RemoveSwap`, `Clear`, индексатором и безаллокационным `GetEnumerator()`.
     - `HandleGenerator`: генерация типобезопасных дескрипторов (Opaque Handles) со свойством `Null`, конструкторами и операторами сравнения.

6. **`SharpFFI.Generators.Cpp`**
   * Расширение генерации для сценариев C++.

7. **`SharpFFI.Demo`**
   * Консольное приложение, демонстрирующее сценарии использования всех примитивов и сгенерированных типов на рантаймах `net10.0` и `net11.0`.

8. **`SharpFFI.Benchmarks`**
   * Комплексный набор бенчмарков (BenchmarkDotNet) для замера скорости (CPU) и распределения памяти (GC) примитивов на `net10.0` и `net11.0`.

9. **`SharpFFI.Primitives.Tests`**
   * Набор модульных тестов с полным покрытием функциональности примитивов, операторов, форматирования, парсинга и маршаллеров.

---

## Roadmap и статус задач

### Базовые типы (Primitives & Runtime)
* [x] Поддержка UTF-8 и UTF-16 примитивов (`StringView`, `CString`, `NativeCString`, `ScopedCString`, `RuneEnumerator`, `CharEnumerator`, `Utf8LineEnumerator`).
* [x] Публичные статические методы `GetLength` и `GetHashCode` в `Utf8StringView` и `Utf16StringView` на базе современных SIMD-примитивов BCL.
* [x] Поддержка современного форматирования и парсинга в `SharpFFI.Primitives` (`ISpanFormattable`, `IUtf8SpanFormattable`, `ISpanParsable`, `IUtf8SpanParsable`, `allows ref struct`, безаллокационная интерполяция `$"..."` и `Utf8.TryWrite`).
* [x] Поддержка NativeAOT и Trimming (`IsAotCompatible`, `IsTrimmable`).
* [x] Интеграция со стандартным генератором marshaller'ов (`[LibraryImport]` / `[NativeMarshalling]`): входные `Utf8StringMarshaller`, `NativeUtf8CStringMarshaller` и `NativeUtf16CStringMarshaller` (`ManagedToUnmanagedIn`, `ElementIn`), а также двунаправленные `Utf8CStringMarshaller`, `Utf16CStringMarshaller`, `Bool8Marshaller`, `Bool32Marshaller` (включая маршалинг элементов массивов и `Span<T>`).
* [x] Управляемая неизменяемая нуль-терминированная строка `Utf8String` с zero-copy пиннингом и конвертацией `.ToUtf8String()`.
* [x] Полная поддержка методов расширения стандартной библиотеки (`Utf8StringViewExtensions`, `Utf16StringViewExtensions`), `Utf8LineEnumerator` и `GetPinnableReference()` для всех `StringView`.
* [x] Безаллокационные инлайн-коллекции в `SharpFFI.Primitives.Collections`: `IInlineArray<TSelf, TItem>`, `InlineBuffer2<T>`–`InlineBuffer256<T>`, `InlineList<TItem, TBuffer>` и универсальная вьюшка `InlineListView<TItem>`.
* [x] Комплексная оптимизация производительности `SharpFFI.Primitives` (`[module: SkipLocalsInit]`, безвиртуальное транскодирование `System.Text.Unicode.Utf8`, векторные хелперы `SharpFFI.Primitives.Helpers` — см. [performance.md](performance.md)).

### Кодогенерация (Source Generators)
* [x] Генерация фиксированных строк (`[FixedString]`) с безопасным внутренним представлением без dangling pointer.
* [x] Генерация фиксированных массивов (`[FixedArray]`).
* [x] Генерация фиксированных списков (`[FixedList]`).
* [x] Генерация Opaque Handles (`[Handle]`) со свойством `Null`.
* [x] Вынос моделей генерации в чистые DTO без удержания `Location` / `SyntaxTree`.
* [ ] Редизайн генераторов в семейство `[InlineBuffer]` / `[InlineList]` / `[InlineCString]` на базе `[InlineArray]`, синхронизация с `SharpFFI.Primitives` (`IInlineArray`, `InlineListView`, `ISpanFormattable` / `IUtf8SpanFormattable`), доработка `[Handle]` (`IsNull`, базовый тип) и покрытие тестами `SharpFFI.Generators.Tests` (см. [TODO.md](TODO.md)).
* [ ] Поддержка вложенных структур (Nested Types) через `GetContainingTypes()`.
* [ ] Валидация дженерик-арности для `[InlineList]` и `[InlineBuffer]` (`FFI0005`).
* [ ] Запрет модификатора `readonly` для `[InlineList]` (`FFI0006`).
* [ ] Настраиваемый тип дескриптора в `[Handle]` (базовый `nint`, `uint`, `ulong`).
* [ ] Настраиваемый тип счетчика длины (`byte`, `ushort`, `uint`) для `[InlineList]`.

### Анализаторы (Roslyn Analyzers)
* [x] Диагностика имени фиксированной строки `FFI0001` (`Error`).
* [x] Диагностика запрещенных модификаторов `FFI0002` (`Error`).
* [x] Диагностика обязательных модификаторов `FFI0003` (`Error`).
* [x] Диагностика partial для внешних типов `FFI0004` (`Error`).
* [x] CodeFixProvider для автоматического исправления модификаторов.
* [ ] Анализатор контроля времени жизни и утечек памяти для `Utf8ScopedCString` / `Utf16ScopedCString` (требование `using` или явного `Dispose`).
