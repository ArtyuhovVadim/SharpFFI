# Список задач и улучшений (TODO)

Актуальный план работ по развитию кодогенераторов (`SharpFFI.Annotations`, `SharpFFI.Generators.*`), анализаторов и сопутствующих компонентов. Все ранее запланированные задачи по базовым типам, коллекциям, маршаллерам и оптимизации `SharpFFI.Primitives` закрыты.

---

## 1. Унификация именования атрибутов в семейство `Inline*`

* **Задача**: Привести старую тройку атрибутов `[FixedArray]`, `[FixedList]`, `[FixedString]` к единой терминологии с `SharpFFI.Primitives.Collections` (`InlineBuffer2..256<T>`, `InlineList<T, TBuffer>`, `InlineListView<T>`), где префикс `Inline` означает хранение данных непосредственно по значению внутри структуры:
  * `[FixedArray(N)]` → **`[InlineBuffer(N)]`** (без конфликта имён `CS0104` с системным `System.Runtime.CompilerServices.InlineArrayAttribute`).
  * `[FixedList(N)]` → **`[InlineList(N)]`**.
  * `[FixedString]` → **`[InlineCString(N)]`** (уход от жёсткого кодирования размера в имени типа `Utf8FixedCString<N>` в пользу параметра атрибута с поддержкой произвольных имён структур; обновление или замена диагностики `FFI0001`).
* Удалить устаревший генератор полей `SourceCodeBuilder.AppendFixedBuffer` (`struct Buffer { Item0..ItemN }`) после перевода всех генераторов на системный `[InlineArray]`.

---

## 2. Переработка `[InlineBuffer(N)]` (бывший `FixedArrayGenerator`)

* Генерировать лёгкую надстройку непосредственно с атрибутом `[System.Runtime.CompilerServices.InlineArray(Length)]` и приватным полем `private T _item0;` (не дублируя встроенную поддержку компилятора C# для индексации, срезов `a..b`, `foreach` и приведения к `Span<T>` / `ReadOnlySpan<T>`).
* Реализовать интерфейс `IInlineArray<TSelf, T>`, чтобы кастомный буфер любого нестандартного размера (`[InlineBuffer(12)] public partial struct Buffer12<T>;`) напрямую подходил в `InlineList<T, Buffer12<T>>`.
* Добавить `Length`, конструктор из `ReadOnlySpan<T>`, `Clear()`, `Fill()`, `GetPinnableReference()` (`fixed`), `ToString()` и `[DebuggerDisplay]`.
* Опционально поддержать не-дженерик буферы с фиксированным типом элемента (например, `[InlineBuffer(12, typeof(byte))]` для полей выравнивания и C-массивов конкретных типов).

---

## 3. Синхронизация `[InlineList(N)]` (бывший `FixedListGenerator`) с `InlineList<T, TBuffer>`

* **Исправление багов текущего генератора**:
  1. **Self-aliasing в `Insert(int, scoped in T item)`**: сохранять `var itemCopy = item;` до сдвига элементов вправо, чтобы `list.Insert(0, in list[2])` не затирал вставляемое значение.
  2. **Перекрывающиеся срезы в `Insert(int, scoped ReadOnlySpan<T> items)`**: добавить проверку `Overlaps` и безаллокационный in-place разворот блоков (аналогично `InlineInsertHelper`).
  3. **Переполнение `int` при проверке ёмкости**: заменить `(uint)(_count + items.Length) > (uint)Capacity` на безопасную проверку `(long)(uint)items.Length + (uint)_count > Capacity`.
  4. **Инициализация и `RemoveSwap`**: убрать полное обнуление `: this()` в конструкторе из `ReadOnlySpan<T>` (`Unsafe.SkipInit` + очистка только хвоста `[count..Capacity)` для GC-ссылок) и пропуск лишнего самокопирования при `index == lastIndex` в `RemoveSwap`.
* **Обновление внутреннего буфера и паритет API с `InlineList` / `InlineListView`**:
  * Перевести внутренний `Buffer` на `[InlineArray(Capacity)]` с реализацией `IInlineArray<Buffer, T>` (при стандартном `int _count` возможно прямое переиспользование логики `InlineList<T, Buffer>`).
  * Добавить недостающие члены: `RemainingCapacity`, `readonly ref readonly this[int]` + `GetMutRef(int)` (исключение защитных копий при чтении через `in`), `TryAppend`, `Peek`, `PeekMut`, `TryPeek`, `TryPop`, `RemoveRange`, `readonly Slice`, `GetPinnableReference()` (`fixed`) и проекцию `.AsView()` (`InlineListView<T>`).
  * Снять `[AggressiveInlining]` со сдвиговых методов `Insert`, `RemoveAt` и `RemoveRange`.
* **Настраиваемый тип счётчика длины (`_count`)**:
  * Добавить параметр типа счётчика (`byte`, `ushort`, `int`, `uint`) для бинарного совпадения с компактными C-структурами, валидируя `Capacity` на этапе анализатора и сохраняя `public readonly int Count => _count;`.

---

## 4. Переработка `[InlineCString(N)]` (бывший `FixedStringGenerator`)

* **Исправление багов текущего генератора**:
  1. **Несогласованная обработка переполнения и UTF-8**: сейчас конструктор из `string` бросает `ArgumentException` внутри `Encoding.UTF8.GetBytes` при нехватке места, а конструктор из `ReadOnlySpan<byte>` молча обрезает по `Capacity - 1` (рискуя разрезать многобайтовую руну пополам) и не обрезает по первому `\0`. Ввести единый предсказуемый контракт (исключение при превышении `Capacity - 1` + явные усекающие фабрики по границе валидной руны при необходимости) и убрать предварительное зануление всего буфера `: this()`.
  2. **Ошибка в `implicit operator ReadOnlySpan<byte>`**: сейчас возвращается `AsReadOnlySpan()` на всю ёмкость `Capacity` вместе с нулевым хвостом вместо активного среза `AsReadOnlyView().Span` длины `Length`.
* **Переход на `[InlineArray(Capacity)]` и паритет с строковыми примитивами**:
  * Реализовать `ISpanFormattable` и `IUtf8SpanFormattable` (безаллокационная интерполяция `$"{str}"` и `Utf8.TryWrite`), а также `IComparable<TSelf>`, `IComparable` и `IComparisonOperators<TSelf, TSelf, bool>`.
  * Добавить конструктор из `ReadOnlySpan<char>`, `.ToUtf8String()`, `GetPinnableReference()` (пиннинг `fixed` к нуль-терминированному буферу), `IsAscii`, `IsValidUtf8`, `EnumerateRunes()`, `EnumerateChars()`, `EnumerateLines()`, а также быструю проверку первого байта до сканирования длины в `Equals` и `CompareTo` (опционально — поддержку UTF-16 `wchar_t` варианта).

---

## 5. Доработка `[Handle]` (`HandleGenerator`)

* Сгенерировать отсутствующее свойство `public readonly bool IsNull => Handle == default;` (уже используется в примерах `README.md`).
* Добавить поддержку настраиваемого базового типа дескриптора (`nint` по умолчанию, `nuint`, `int`, `uint`, `long`, `ulong`) с соответствующими конструкторами и операторами приведения.
* Добавить `[DebuggerDisplay]`, `ToString()`, `IEqualityOperators<TSelf, TSelf, bool>` (для не-`ref struct`), `IComparable<TSelf>`, `ISpanFormattable` и `IUtf8SpanFormattable`.

---

## 6. Инфраструктура генераторов, Roslyn-анализаторы и тесты

* **Поддержка вложенных структур (`Nested Types`)**: рекурсивно оборачивать генерируемый тип во все внешние `partial struct/class` через `GetContainingTypes()`.
* **Новые диагностики и CodeFixes**:
  * `FFI0005`: проверка дженерик-арности для дженерик-вариантов `[InlineBuffer]` и `[InlineList]`.
  * `FFI0006`: запрет модификатора `readonly` на изменяемой структуре `[InlineList]` с автоматическим CodeFix.
  * Анализатор контроля времени жизни (`using` / явный `Dispose`) для `Utf8ScopedCString` и `Utf16ScopedCString`.
* **Тестовый проект `SharpFFI.Generators.Tests`**: модульные тесты всех генераторов, граничных случаев сгенерированных структур, анализаторов `FFI0001`–`FFI0006` и CodeFix-провайдеров.

---

## 7. Бенчмарки (`SharpFFI.Benchmarks`)

* Перезапустить сьюты на `.NET 10.0` и `.NET 11.0` после всех оптимизаций `SharpFFI.Primitives` (`P0`–`P2`) и обновить первичные таблицы в [`benchmarks/RAW_RESULTS.md`](benchmarks/RAW_RESULTS.md) и артефакты в [`benchmarks/results/`](benchmarks/results/).
