# Архитектура проекта SharpFFI

## Главная идея
**SharpFFI** решает задачу высокопроизводительного FFI между C# и C/C++ без внешних конфигурационных файлов и парсинга C/C++ заголовков:

* **C# как Source of Truth**: конфигурация задаётся атрибутами прямо на C#-структурах (`[InlineUtf8CString]`, `[InlineUtf16CString]`, `[InlineBuffer]`, `[InlineList]`, `[Handle]`, `[CUnion]`, `[TaggedCUnion]`, `[Bitfield<T>]`, `[FunctionPointer]`, `[FunctionCallback<TFn>]`), а `SharpFFI.Primitives` служит эталоном API и форматирования для кодогенераторов.
* **Zero-Allocation и прозрачная модель памяти**: операторы приведения никогда не аллоцируют кучу и не создают висячих ссылок на стек; проекции оформлены через `As*()`, а копирование и транскодирование — через явные `From*()` / `TryFrom*()` / `To*()`.
* **Совместимость с NativeAOT и проверка на этапе компиляции**: все рантайм-сборки совместимы с `IsAotCompatible` / `IsTrimmable`, а ошибки объявления структур отлавливаются анализаторами `FFI0001`–`FFI0031`.

---

## Структура решения
Рантайм-проекты таргетятся на `net10.0` и `net11.0`, генераторы и анализаторы Roslyn — на `netstandard2.0` (`Microsoft.CodeAnalysis` `5.0.0`):

1. **`SharpFFI.Annotations`**
   * Декларативные атрибуты `[InlineUtf8CString]`, `[InlineUtf16CString]`, `[InlineBuffer]`, `[InlineList]`, `[Handle]`, `[Handle<T>]`, `[CUnion]`, `[TaggedCUnion]` / `[TaggedCUnion<TTag>]`, `[UnionVariant]`, `[Bitfield<T>]`, `[Bits]`, `[FunctionPointer]`, `[FunctionCallback<TFn>]`, перечисления `DefaultHandleCtor`, `TaggedCUnionLayout` и `UnmanagedCallingConvention`, базовый `TypeGeneratorAttribute` (`[Conditional("SHARPFFI_COMPILE_TIME")]`, без рантайм-нагрузки).

2. **`SharpFFI.Primitives`**
   * Примитивы, инлайн-коллекции и кастомные маршаллеры (`[module: SkipLocalsInit]`):
   * **Строки (`Utf8` и `Utf16`)**:
     - `Utf8String`: неизменяемая управляемая нуль-терминированная UTF-8 строка размером в одну ссылку (`byte[Length + 1]`) с `Create`, конкатенацией `+`, zero-copy входным пиннингом (`Utf8StringMarshaller`) и конвертацией `.ToUtf8String()` со всех UTF-8 и UTF-16 типов.
     - `Utf8CString` / `ReadOnlyUtf8CString`, `Utf16CString` / `ReadOnlyUtf16CString`: blittable невладеющие обёртки над `Ptr<byte>` / `ReadOnlyPtr<byte>` и `Ptr<char>` / `ReadOnlyPtr<char>` (прямой `extern` и zero-copy `fixed` на `Span<T>` в `[LibraryImport]`).
     - `Utf8StringView` / `ReadOnlyUtf8StringView`, `Utf16StringView` / `ReadOnlyUtf16StringView`: `ref struct` представления с методами `GetLength`, `GetHashCode` (на базе `ReadOnlyPtr` / `ReadOnlyPtr<T>`), `ISpanFormattable` / `IUtf8SpanFormattable` и полным набором расширений `MemoryExtensions` (`Utf8StringViewExtensions`, `Utf16StringViewExtensions`).
     - `NativeUtf8CString` / `NativeUtf16CString`: строки в `NativeMemory` (`IDisposable`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>`) с фабриками из спанов, `ReadOnlyPtr<T>` / `ReadOnlyPtr` указателей и C-строк обеих кодировок и входными маршаллерами `Native*CStringMarshaller`.
     - `Utf8ScopedCString` / `Utf16ScopedCString`: стековый маршалинг без `unsafe` на базе `ScopedBuffer<T>` с симметричной матрицей фабрик (строки, спаны, `ReadOnlyPtr<T>` / `ReadOnlyPtr` и C-строки обеих кодировок) через `stackalloc` с fallback на `NativeMemory`.
     - `Utf8RuneEnumerator` / `Utf16RuneEnumerator`, `Utf8CharEnumerator` / `Utf16CharEnumerator`, `Utf8LineEnumerator`: безаллокационные перечислители для `foreach`.
   * **Указатели и спаны указателей**: blittable-указатели `Ptr` (`void*`), `ReadOnlyPtr` (`const void*`), `Ptr<T>` (`T*`) и `ReadOnlyPtr<T>` (`const T*`) — единый стандарт представления указателей во всём публичном API библиотеки и генераторов — и не-`ref` спаны `PtrSpan<T>` / `ReadOnlyPtrSpan<T>` (`{ Pointer, size_t Length }` для полей FFI-структур и `iovec`) с работой в generic-контейнерах и safe-коде, `FromPointer(void* / nint / nuint)`, кросс-типовым сравнением, адресной арифметикой, `AsNullTerminatedSpan()` и строковыми проекциями `PtrUtf8Extensions` / `PtrUtf16Extensions`.
   * **Булевы типы**: blittable-структуры `Bool8` (`1 B`) и `Bool32` (`4 B`) с нормализованным свойством `Value` (`0`/`1`), диагностическим `RawValue`, форматированием и парсингом.
   * **Инлайн-коллекции (`SharpFFI.Primitives.Collections`)**:
     - `IInlineBuffer<TSelf, TItem>` и `IInlineList<TSelf, TItem>` (`static abstract` контракты с передачей `in` / `ref` без копирования инлайн-буферов по значению) и буферы `InlineBuffer2<T>`–`InlineBuffer256<T>` с расширениями `AsUtf8View` / `AsUtf16View` для `byte` и `char`.
     - `InlineList<TItem, TBuffer>`: список фиксированной ёмкости с раскладкой `{ int _count; TBuffer _buffer; }`, безопасной очисткой GC-ссылок и in-place вставкой перекрывающихся срезов.
     - `InlineListView<TItem>`: универсальная `ref struct` проекция без `unsafe` поверх `Span<TItem>` и внешнего счётчика (`ref int` / `ref uint` / `Ptr<int>` / `Ptr<uint>`), неявно приводимая к `Span<TItem>` и `ReadOnlySpan<TItem>`.
     - `ScopedBuffer<T>` и `NativeBuffer<T>` (+ статические фабрики `ScopedBuffer` / `NativeBuffer`, входной маршаллер `NativeBufferMarshaller<T>` и строковые проекции `BufferUtf8Extensions` / `BufferUtf16Extensions`): короткоживущий `ref struct` буфер (`stackalloc` + fallback в `NativeMemory`, `0 B` GC) и долгоживущий RAII-владелец неуправляемой памяти с поддержкой `AlignedAlloc` / `AlignedRealloc` / `AlignedFree`, `Resize`, срезов `Slice` (`buf[a..b]`) и `CopyTo` / `TryCopyTo` / `ToArray`.
     - `ScopedArena`: страничный `ref struct` bump-pointer аллокатор (`stackalloc` + неперемещаемые overflow-страницы `NativeMemory.AlignedAlloc`, точный `alignof(T)` и `AllocBytes`, `Reset()`, `0 B` GC) для линейной упаковки графов структур, сырых блоков `Ptr`, срезов и массивов C-строк (`AllocUtf8` / `AllocUtf16`, `AllocUtf8Strings` / `AllocUtf16Strings`).
   * **Хелперы (`SharpFFI.Primitives.Helpers`)**: внутреннее алгоритмическое ядро примитивов (`PtrHelper`, `Utf8LineHelper`, `Utf8WhiteSpaceHelper`, `Utf8FormatHelper`, `Utf8CaseHelper`, `Utf8ComparisonHelper`, `Utf16ValidationHelper`) и публичные `[EditorBrowsable(Never)]` хелперы для сгенерированного кода (`SpanHashHelper`, `SpanBufferHelper`, `InlineInsertHelper`, `InlineCStringHelper`, `Utf8TranscodeHelper`, `InlineUtf8InterpolatedStringHandler`, `InlineUtf16InterpolatedStringHandler`).

3. **`SharpFFI.Generators.Core`**
   * Базовая инфраструктура генераторов и анализаторов: `DiagnosticDescriptors` (`FFI0001`–`FFI0030`), value-equatable обёртка `EquatableArray<T>`, целочисленный хелпер `IntegerTypeInfo`, компактная безаллокационная подсистема генерации неуправляемых вызовов `SharpFFI.Generators.Core.Marshalling` (`InteropMarshalPlan`, `InteropMarshallerResolver`, `InteropCallStubEmitter` для `unmanaged` C ABI по значению / по ссылке и zero-copy `fixed`-пиннинга `GetPinnableReference()` / 1D-массивов без скрытых `Alloc` / `Free`), правила `AttributeRule` (включая `RequireAllowUnsafe`, `RequireDisableRuntimeMarshalling`, `ForbidEnclosingTypeParameters` и `AllowMultiple`), спецификации `TypeGenerationSpec` / `TypeGenerationSpec<TContext>`, базовый генератор `TypeGenerator<TContext>`, анализатор `TypeAttributeAnalyzerBase`, структурно-сравнимая модель `TargetStructInfo` и `SymbolExtensions`.

4. **`SharpFFI.Generators.CodeFixes`**
   * `TypeModifierCodeFixProvider` для автоматического добавления обязательных (`partial`, `readonly`) и удаления запрещённых модификаторов.

5. **`SharpFFI.Generators.C`**
   * Инкрементальные генераторы C-типов и анализатор `CTypeAttributeAnalyzer` с 1-в-1 соответствием API и форматирования `SharpFFI.Primitives` (эмитируют `[SkipLocalsInit]` при `AllowUnsafe` и автоматическую XML-спецификацию бинарного лейаута памяти `<remarks>`):
     - `InlineUtf8CStringGenerator` и `InlineUtf16CStringGenerator`: инлайн C-строки на базе `[InlineArray]` (`byte` для UTF-8 и blittable `ushort` для UTF-16) без эмиссии `unsafe` (совместимы с `<AllowUnsafeBlocks>false</AllowUnsafeBlocks>`), с однопроходными фабриками `From*` / `TryFrom*` / `From*Truncated` (включая `ReadOnlyPtr` / `ReadOnlyPtr<byte>` / `ReadOnlyPtr<char>`), `ISpanParsable` / `IUtf8SpanParsable`, `Slice`, равенством/сравнением на обоих вариантах мутабельности, перезаписью `Set*` / `TrySet*` и безаллокационной интерполяцией `TryWrite`.
     - `InlineBufferGenerator`: обобщённые фиксированные буферы `[InlineBuffer(N)]` (`IInlineBuffer<TSelf, T>`) без повторного зануления в конструкторе/`FromSpan`, с `readonly GetEnumerator()` и генерируемыми `ref readonly` расширениями `AsReadOnlyUtf8View` / `AsReadOnlyUtf16View` для `<byte>` и `<char>`.
     - `InlineListGenerator`: обобщённые инлайн-списки `[InlineList(N)]` (`IInlineList<TSelf, T>`), генерируемые как тонкий `[AggressiveInlining]` фасад поверх `InlineList<T, __InlineBuffer>` (включая `ref readonly` расширения `AsReadOnlyUtf8View` / `AsReadOnlyUtf16View` для `<byte>` и `<char>`).
     - `HandleGenerator`: дескрипторы `[Handle]` / `[Handle<T>]` (включая `ref struct`), поддерживающие безветвевой `CompareTo`, `<`, `>`, `<=`, `>=`, `!`, `operator true` / `false` и безаллокационное форматирование.
     - `CUnionGenerator`: нетегированные `unmanaged` C-объединения `[CUnion]` (`LayoutKind.Explicit` + `[FieldOffset(0)]`, опциональные `Size` и `Pack`, совместимость с `<AllowUnsafeBlocks>false</AllowUnsafeBlocks>` и поддержка сырых указателей) на базе `partial`-свойств (включая `ref` / `ref readonly`), с фабриками `From*` / `FromBytes` / `TryFromBytes`, `As*Ref()`, `AsBytes` / `AsReadOnlyBytes`, `CopyTo` / `TryCopyTo`, байтовым `Equals` / `GetHashCode` (`SpanHashHelper`), `ISpanFormattable` и условным `IUtf8SpanFormattable`.
     - `TaggedCUnionGenerator`: тегированные `unmanaged` C-объединения `[TaggedCUnion]` / `[TaggedCUnion<TTag>]` по вложенным `partial`-структурам вариантов (с `[UnionVariant]`, `public readonly` дискриминантом `Type`, автогенерируемым `VariantType` или внешним `enum`, `HasNone = true`, раскладками `Adjacent` и `Overlay`, оптимизацией 0-байтных маркер-вариантов, конструкторами, `From{Empty}()`, `TryGetValue`, `As*Ref` / `As*Unchecked`, семантическими `Equals`/`GetHashCode`/`ToString`/`TryFormat`) и автоматической non-boxing поддержкой C# 15 `[Union]` / `IUnion` (`0 B` GC) при компиляции под C# 15+ с доступными `UnionAttribute`/`IUnion`.
     - `BitfieldGenerator`: blittable битовые поля `[Bitfield<T>]` (`byte`, `ushort`, `uint`, `ulong`, LSB → MSB) на базе `partial`-свойств `[Bits]` (`bool`, знаковые с арифметическим сдвигом знака и беззнаковые целые, `enum` с автоопределением знаковости, явный/авто `Offset`, `AllowOverlapping`), совместимые с `checked`-контекстом и `<AllowUnsafeBlocks>false</AllowUnsafeBlocks>`, с `IBitwiseOperators`, `IEquatable`/`IEqualityOperators`, `ISpanFormattable` и условным `IUtf8SpanFormattable`.
     - `FunctionPointerGenerator`: blittable указатели на неуправляемые функции `[FunctionPointer]` (`sizeof(nint)`, тип-контракт ABI и вызов C# → Си, конвенции `PlatformDefault`/`Cdecl`/`Stdcall`/`Thiscall`/`Fastcall` + `SuppressGCTransition`, поддержка generic-обёрток `where T : unmanaged` с произвольными интерфейсными констрейнтами на уровне структуры, но без стирающих тип метод-уровневых `<T>` на `Invoke`), генерирующие по `partial`-методу `Invoke` безопасный вызов `Invoke` (с проверкой на `null`) и безветвевой `InvokeUnchecked`, фабрики `FromPointer`, операторы сравнения/истинности/приведения, форматирование полной сигнатуры `ISpanFormattable`/`IUtf8SpanFormattable`, прямую передачу `unmanaged`-типов (включая `GCHandle<T>` и `in`/`ref`/`out`) и zero-copy `fixed`-пиннинг типов с `GetPinnableReference()` / `T[]` (`0 B` GC, без скрытых `Alloc`/`Free`).
     - `FunctionCallbackGenerator`: нативные коллбеки без состояния `[FunctionCallback<TFn>]` (обратный вызов Си → C#, не-generic структура из-за ограничения CLR `CS8895` на `[UnmanagedCallersOnly]`, `AllowMultiple = true` с compile-time мономорфизацией и проверкой `where`-констрейнтов generic-метода `static Invoke<T>(...)` под каждую специализацию `TFn`), автоматически считывающие конвенцию вызова и строго `unmanaged`-контракт (`byValue` и `in`/`ref`/`out`/`ref readonly`, включая `GCHandle<T>` и `TFn` из внешних скомпилированных сборок) и генерирующие однострочные `[UnmanagedCallersOnly]` трамплины, `Instance` и `implicit operator TFn` без двойного маршалинга и без `unsafe` в клиентском коде.

6. **`SharpFFI.Generators.Cpp`** — проект-заглушка под будущую кодогенерацию для C++.
7. **`SharpFFI.Demo`** — демонстрационное приложение (`net10.0` / `net11.0`).
8. **`SharpFFI.Benchmarks`** — 13 сьютов BenchmarkDotNet (`net10.0` / `net11.0`).
9. **`SharpFFI.Primitives.Tests`** и **`SharpFFI.Generators.Tests`** — self-hosted модульные тесты на базе `xunit.v3` и **Microsoft.Testing.Platform (MTP v2)** без внешних assertion-библиотек и VSTest-адаптеров.

---

## Принципы проектирования генераторов Roslyn

* **`RegisterSourceOutput` vs `RegisterImplementationSourceOutput`**:
  * `RegisterSourceOutput` применяется там, где генератор добавляет новые публичные члены, операторы или интерфейсы (`[Handle]`, `[InlineBuffer]`, `[InlineList]`, `[Inline*CString]`, `[CUnion]`, `[TaggedCUnion]`, `[Bitfield<T>]`, `[FunctionPointer]`, `[FunctionCallback<TFn>]`).
  * `RegisterImplementationSourceOutput` зарезервирован для будущих генераторов, где пользователь сам объявляет сигнатуры `partial`-методов (например, тел P/Invoke-обёрток и C++ трамплинов), чтобы IDE не перегенерировала тела при каждом нажатии клавиши.
* **Переиспользование `SharpFFI.Primitives.Helpers` вместо дублирования кода**: сложная логика (работа со спанами буферов, перекрывающиеся вставки, транскодирование и интерполяция) вынесена в `[EditorBrowsable(Never)]` хелперы `SharpFFI.Primitives.Helpers`, поэтому `.g.cs` файлы остаются тонкими и идентичными коду примитивов.
* **Чистые value-equatable модели пайплайна**: в `TargetStructInfo` и `*Context` никогда не хранятся `ISymbol`, `SyntaxNode`, `Compilation` или `Location`, что гарантирует `O(1)` инкрементальное кэширование.

---

## Конвенции публичного API и структуры кода

* **Стандартизация на `Ptr` / `ReadOnlyPtr` и `Ptr<T>` / `ReadOnlyPtr<T>`**: все публичные свойства, поля-указатели и фабрики примитивов и генерируемых типов используют `Ptr` (`void*`), `ReadOnlyPtr` (`const void*`), `Ptr<T>` (`T*`) и `ReadOnlyPtr<T>` (`const T*`) вместо сырых указателей C#, сохраняя нулевой рантайм-оверхед и позволяя работать с API без контекста `unsafe`. Сырые `void*` / `T*` / `nint` / `nuint` остаются на входной границе обёрток (`Ptr` / `ReadOnlyPtr` / `Ptr<T>` / `ReadOnlyPtr<T>` и `PtrSpan.Create` / `ReadOnlyPtrSpan.Create`).
* **Один тип на файл (без частичного разбиения по кодировкам)**: каждый примитив располагается в едином файле без дробления на `*.Utf8.cs` / `*.Utf16.cs`; методы-расширения разделяются по статическим классам (`PtrUtf8Extensions` / `PtrUtf16Extensions`, `BufferUtf8Extensions` / `BufferUtf16Extensions`, `InlineBufferUtf8Extensions` / `InlineBufferUtf16Extensions`).
* **Единый порядок членов типов (13 блоков)**: во всех не-тестовых проектах и сгенерированном коде соблюдается строгая последовательность блоков (внутри каждого блока — сортировка по уровню доступа от широкого к узкому: `public` → `internal` → `protected internal` → `protected` → `private protected` → `explicit interface` → `private`; для типов верхнего уровня в файле: `public` → `internal` → `file`, внутри видимости: `delegate` → `enum` → `interface` → `struct` / `record struct` → `class` / `record`):
  1. `Constants & Fields` (по видимости; внутри видимости: `const` → `static readonly` → `static` → `readonly` → mutable);
  2. `Predefined Instance Properties` (`static MyType`: предустановленные экземпляры самого типа — `Empty`, `Null`, `Zero`, `Default`, `False`, `True`, `Instance` и т.п.);
  3. `Static Factories` (неприватные статические фабрики создания `MyType`: `Create*`, `Allocate*`, `From*`, `TryFrom*`, `Wrap*`; без `Parse` / `TryParse`, `explicit interface` и `private static` хелперов);
  4. `Constructors & Finalizer` (`static MyType()` → инстансные конструкторы по видимости → `~MyType()`);
  5. `Static Events` (по видимости);
  6. `Instance Events` (по видимости: `abstract` → `virtual` → `override` → обычные);
  7. `Static Properties` (остальные статические свойства: метаданные, лимиты `Capacity` / `Length` / `Max*Length`, настройки — по видимости);
  8. `Instance Properties` (по видимости: `abstract` → `virtual` → `override` → обычные; сначала данные и размеры, затем `Is*` флаги);
  9. `Indexers` (по видимости: `int` → `nint` → `nuint`);
  10. `Static Methods` (`Parse` / `TryParse`, утилиты `Concat` / `GetLength` / `GetHashCode`, `explicit interface` статические методы и все `private static` хелперы и `Throw*` — по видимости);
  11. `Instance Methods` (по видимости, включая `explicit interface` инстансные методы перед `private`);
  12. `Operators` (`public static` [унарные → бинарные арифметические/побитовые → сравнения `==, !=, <, >, <=, >=` → приведения `implicit` → `explicit`] → `explicit interface`);
  13. `Nested Types` (по видимости: `delegate` → `enum` → `interface` → `struct` / `record struct` → `class` / `record`, рекурсивно по правилам 1–13).
