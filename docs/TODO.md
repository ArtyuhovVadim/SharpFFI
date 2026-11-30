# Список задач и улучшений (TODO)

## Генераторы кода (`SharpFFI.Generators`)

Задачи по развитию и доработке Source Generators и анализаторов (базовые типы и маршаллеры в `SharpFFI.Primitives` уже обновлены под .NET 10 / .NET 11 и C# 15).

---

### 1. Поддержка вложенных типов (Nested Structs)
* **Проблема**: Если тип с атрибутом `[FixedString]`, `[FixedArray]`, `[FixedList]` или `[Handle]` объявлен внутри другого типа (`public struct Outer { public partial struct Inner; }`), генератор генерирует `Inner` на уровне пространства имён, что нарушает иерархию `partial` и приводит к ошибке компиляции.
* **Решение**: Рекурсивно собирать родительские `TypeDeclarationSyntax` с помощью метода расширения `GetContainingTypes()` из `NamedTypeSymbolExtensions.cs` и заворачивать сгенерированное объявление во внешние `partial struct/class Outer`.

---

### 2. `HandleGenerator`: возможность указывать базовый тип хендла и тип по умолчанию
* **Проблема**: В текущей реализации тип поля `Handle` захардкожен (сейчас `IntPtr`). В реальных interop-сценариях часто требуются 32-битные дескрипторы (`uint`, `int`), 64-битные (`ulong`), нативные указатели (`nint`, `nuint`), либо специализированные типы.
* **Решение**: 
  1. Добавить возможность явно задавать тип хэндла через атрибут (например, `[Handle(Type = typeof(uint))]` или `[Handle(typeof(nuint))]`).
  2. Определить дефолтный тип по умолчанию (например, `nint` / `IntPtr`, если тип не указан явно).
  3. Генерировать соответствующий тип поля, конструкторы, операторы приведения (`explicit`/`implicit`) и компараторы для выбранного базового типа.

---

### 3. Валидация дженерик-арности для `[FixedList]` и `[FixedArray]`
* **Проблема**: Генераторы `FixedListGenerator` и `FixedArrayGenerator` генерируют код структуры, рассчитанный строго на один параметр типа элементов (`T`). Если разработчик помечает атрибутом не-дженерик структуру (`public partial struct MyList;`) или структуру с несколькими типами (`<TKey, TValue>`), компилятор C# выдает ошибку несовпадения арности partial-деклараций.
* **Решение**: Добавить Roslyn-анализатор (диагностику `FFI0005`), проверяющий, что структура с `[FixedList]` или `[FixedArray]` является дженериком строго с одним параметром типа (`symbol.TypeParameters.Length == 1`).

---

### 4. Запрет модификатора `readonly` для изменяемых структур (`[FixedList]`)
* **Проблема**: Структуры с атрибутом `[FixedList]` обладают изменяемым внутренним состоянием (`_count`, методы `Add`, `Remove`, `Clear`, ref-возврат элементов). Объявление структуры как `readonly partial struct` бессмысленно, нарушает семантику типа и приводит либо к ошибкам компиляции мутирующих методов, либо к скрытому созданию защитных копий (defensive copies) со сбросом изменений при передаче по `in` / `readonly ref`.
* **Решение**: Добавить Roslyn-анализатор (диагностику `FFI0006`, аналогично существующей `FFI0002` для `ref struct`), запрещающий модификатор `readonly` на структурах с атрибутом `[FixedList]`. Реализовать соответствующий CodeFix для удаления `readonly`.

---

### 5. `FixedListGenerator`: возможность указывать тип счетчика длины (`_count`)
* **Проблема**: В текущей реализации поле `_count` всегда имеет тип `int` (4 байта). Для компактных структур с фиксированной емкостью (например, 8, 16 или 32 элемента) 4-байтовый счетчик создает избыточный оверхед по памяти и нарушает бинарный лейаут C-структур (где длина часто объявляется как `uint8_t` или `uint16_t`).
* **Решение**: 
  1. Добавить возможность указывать тип счетчика через параметр атрибута (например, `[FixedList(8, CountType = typeof(byte))]` или через специальный enum `FixedListCountType.Byte`).
  2. Валидировать, чтобы `Capacity` помещался в максимальное значение выбранного типа длины (например, для `byte` `Capacity <= 255`).
  3. Генерировать приватное поле соответствующего размера (`private byte _count;` или `private ushort _count;`), сохраняя при этом удобное свойство `public readonly int Count => _count;` для привычного использования в C#.

---

### 6. Поддержка современного форматирования в `FixedStringGenerator` (`ISpanFormattable`, `IUtf8SpanFormattable`)
* **Статус**: В `SharpFFI.Primitives` (`Utf8String`, `Utf8StringView`, `Utf16StringView`, `*CString`, `Native*CString`, `*ScopedCString`, `Bool8`, `Bool32`) уже полностью реализованы `ISpanFormattable`, `IUtf8SpanFormattable` и безаллокационные обработчики интерполяции. Осталось внедрить генерацию этих интерфейсов в `FixedStringGenerator`.
* **Проблема**: Генерируемые структуры `[FixedString]` пока поддерживают только стандартный `ToString()`, что приводит к аллокации `System.String` при интерполяции (`$"{fixedStr}"`), `string.Create` и `Utf8.TryWrite`.
* **Решение**:
  1. Генерировать реализацию `ISpanFormattable` и `IUtf8SpanFormattable` в `FixedStringGenerator` с делегированием в `AsReadOnlyView().TryFormat(...)`.
  2. Перевести внутренний буфер `FixedString` на `[InlineArray]`.

---

### 7. Интеграция `FixedArrayGenerator` и `FixedListGenerator` с `[InlineArray]`, `IInlineArray` и `InlineListView`
* **Статус**: В `SharpFFI.Primitives.Collections` уже реализованы `IInlineArray<TSelf, TItem>`, готовые буферы `InlineBuffer2<T>`–`InlineBuffer256<T>`, `InlineList<TItem, TBuffer>` (унифицированный по раскладке `{ _count, _buffer }` с `FixedListGenerator`) и универсальная вьюшка `InlineListView<TItem>`, а в `SharpFFI.Primitives.Helpers` — адресная прослойка `SpanBufferHelper` и безбуферный `InlineInsertHelper`.
* **Проблема**:
  1. `FixedArrayGenerator` и `FixedListGenerator` всё ещё генерируют вложенную структуру `Buffer` с полями `Item0..ItemN` вместо `[InlineArray(N)]`.
  2. Структуры с `[FixedArray(N)]` не реализуют `IInlineArray<TSelf, T>`, поэтому их нельзя использовать как буфер `TBuffer` в `InlineList<T, TBuffer>`.
  3. Структуры с `[FixedList(N)]` не предоставляют метод `AsView()` для проекции в универсальную `InlineListView<T>`, а в `Insert(int index, in T item)` в генераторе отсутствует защита от self-aliasing (`var itemCopy = item;` перед сдвигом элементов).
* **Решение**:
  1. Перевести `FixedArrayGenerator` на `[InlineArray(Length)]` и генерировать реализацию `IInlineArray<TSelf, T>`, чтобы кастомный буфер любого размера объявлялся в одну строку (`[FixedArray(12)] public partial struct Buffer12<T>;`).
  2. Перевести внутренний буфер `FixedListGenerator` на `[InlineArray(Capacity)]`, добавить `[UnscopedRef] public InlineListView<T> AsView()` (при 32-битном счётчике `_count`) и синхронизировать безопасность методов (`Insert` с self-aliasing / overlap, `GetPinnableReference`) с `InlineList`.

---
