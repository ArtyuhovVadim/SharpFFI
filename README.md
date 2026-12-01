# SharpFFI

[![.NET](https://img.shields.io/badge/.NET-net10.0%20%7C%20net11.0-blue.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**SharpFFI** — это высокопроизводительная модульная экосистема для бесшовного, типобезопасного и безаллокационного (Zero-Allocation) взаимодействия между **C#** и нативным кодом (**C / C++**).

В отличие от традиционных подходов, требующих сложных конфигурационных файлов или анализа нестабильных C/C++ заголовков, SharpFFI использует **C# как Source of Truth (источник истины)**: вы размечаете структуры лаконичными C#-атрибутами, а инкрементальные Roslyn-генераторы создают весь необходимый бойлерплейт для маппинга памяти 1:1.

---

## Ключевые возможности

* 🚀 **Zero-Allocation маршалинг и форматирование**: Прямая работа с нативными буферами через `Span<T>` и `ReadOnlySpan<T>`, реализация `ISpanFormattable` и `IUtf8SpanFormattable` (включая `ref struct` через `allows ref struct`) и безаллокационная строковая интерполяция (`$"..."` и `Utf8.TryWrite`).
* 🔌 **Интеграция с `[LibraryImport]`**: Встроенные маршаллеры (`Utf8StringMarshaller` с zero-copy пиннингом для входных параметров и маршалингом элементов, `NativeUtf8CStringMarshaller` / `NativeUtf16CStringMarshaller` с защитой от преждевременной финализации и zero-copy маршалингом входных спанов/массивов, а также non-owning `Utf8CStringMarshaller`, `Utf16CStringMarshaller` и `Bool8Marshaller`, `Bool32Marshaller` с поддержкой режимов `In`, `Ref`, `Out`, `Return` и элементов коллекций/спанов).
* 🛡️ **Безопасное внутреннее представление и NativeAOT**: Защита от dangling pointer (висячих указателей), полная совместимость с Trimming и NativeAOT (`IsAotCompatible`, `IsTrimmable`).
* ⚡ **Инкрементальные генераторы Roslyn (`IIncrementalGenerator`)**: Мгновенная кодогенерация с поддержкой кэширования и минимальным потреблением памяти в IDE.
* 🔍 **Встроенные Roslyn-анализаторы и CodeFixes**: Проверка правил модификаторов типов и корректности объявления структур на этапе компиляции с автоматическими исправлениями.
* 📦 **Полная экосистема примитивов (UTF-8 / UTF-16, инлайн-коллекции, булевы типы)**: Управляемая компактная строка `Utf8String`, представления `StringView` с полным набором методов расширения стандартной библиотеки (`MemoryExtensions`), строковые примитивы (`CString`, `NativeCString`, `ScopedCString`), инлайн-списки без аллокаций (`InlineList<T, TBuffer>`, универсальная вьюшка `InlineListView<T>`, `InlineBuffer2..256<T>`), перечислители (`RuneEnumerator`, `CharEnumerator`, `Utf8LineEnumerator`) и булевы примитивы (`Bool8`, `Bool32`).
* 🎯 **Современный стек .NET и C#**: Таргетинг рантайм-библиотек на `net10.0` и `net11.0` (C# 15, блоки `extension`) с использованием аппаратной векторизации BCL (`MemoryMarshal`, `SearchValues`, `Ascii`, `Utf8`, `Rune`, `HashCode`).

---

## Архитектура решения

Решение разбито на независимые проекты со строгим разделением ответственности:

```text
SharpFFI/
├── src/
│   ├── SharpFFI.Annotations/          # Легковесные атрибуты ([FixedString], [FixedArray], [FixedList], [Handle])
│   ├── SharpFFI.Primitives/           # Примитивы, инлайн-коллекции и маршаллеры (UTF-8/UTF-16, InlineList, Bool8/Bool32)
│   ├── SharpFFI.Generators.Core/      # Модели генераторов, анализаторы FFI0001–FFI0004, инфраструктура
│   ├── SharpFFI.Generators.CodeFixes/ # Автоматические CodeFix-провайдеры для Visual Studio и Rider
│   ├── SharpFFI.Generators.C/         # C# генераторы: FixedString, FixedArray, FixedList, Handle
│   ├── SharpFFI.Generators.Cpp/       # Расширение генераторов под C++
│   ├── SharpFFI.Demo/                 # Демонстрационное консольное приложение
│   ├── SharpFFI.Benchmarks/           # Эталонные замеры производительности BenchmarkDotNet
│   └── SharpFFI.Primitives.Tests/     # Комплект Unit-тестов
└── docs/                              # Документация, архитектурные отчеты и планы
```

---

## Примеры использования

### 1. Фиксированные строки (`[FixedString]`)

Генерирует нуль-терминированную UTF-8 строку фиксированного размера с безопасным внутренним буфером, свойствами `Capacity`, `Length`, методами `AsSpan()`, `AsView()` и операторами сравнения:

```csharp
using SharpFFI.Annotations;

// Имя должно соответствовать паттерну: Utf8FixedCString<Размер> или ReadOnlyUtf8FixedCString<Размер>
[FixedString]
public partial struct Utf8FixedCString32 { }

// Использование:
var str = new Utf8FixedCString32("Hello, Native!");
Console.WriteLine($"Capacity: {Utf8FixedCString32.Capacity}"); // 32 байта
Console.WriteLine($"Length: {str.Length}");                     // 14 байт
Console.WriteLine(str.ToString());                             // "Hello, Native!"

// Безаллокационный доступ через спаны и вьюшки:
ReadOnlySpan<byte> span = str.AsReadOnlySpan();
Utf8StringView view = str.AsView();
```

### 2. Фиксированные массивы (`[FixedArray]`)

Генерирует generic-массив фиксированного размера с бинарным маппингом 1:1:

```csharp
using SharpFFI.Annotations;

[FixedArray(16)]
public partial struct MatrixRow16<T> where T : unmanaged { }

// Использование:
var row = new MatrixRow16<float>();
row[0] = 1.0f;
Span<float> span = row.AsSpan();
```

### 3. Списки фиксированной емкости (`[FixedList]`)

Генерирует zero-allocation список с фиксированной емкостью, отслеживанием текущей длины `Count`, методами `Append`, `Pop`, `RemoveAt`, `RemoveSwap`, `Clear` и безаллокационным обходом `foreach`:

```csharp
using SharpFFI.Annotations;

[FixedList(32)]
public partial struct ArrayVec<T> { }

// Использование:
var list = new ArrayVec<int>();
list.Append(42);
list.Append(100);

Console.WriteLine($"Count: {list.Count}, Capacity: {ArrayVec<int>.Capacity}");
foreach (var item in list)
{
    Console.WriteLine(item);
}
```

### 4. Типобезопасные дескрипторы (`[Handle]`)

Генерирует Opaque Handle со свойством `Null` и операторами сравнения и приведения:

```csharp
using SharpFFI.Annotations;

[Handle]
public readonly partial struct GlTextureHandle { }

// Использование:
GlTextureHandle handle = GlTextureHandle.Null;
if (handle == GlTextureHandle.Null)
{
    // Обработка неинициализированного дескриптора
}
```

### 5. Примитивы и `[LibraryImport]` в `SharpFFI.Primitives`

* **`Utf8String`**: неизменяемая нуль-терминированная UTF-8 строка в управляемой куче размером в одну ссылку (`byte[Length + 1]`). Экономит память в обычном C#-коде (поля классов, `List<T>`, ключи `Dictionary<Utf8String, T>`), мгновенно конвертируется в `ReadOnlyUtf8StringView` и передается во входные параметры синхронных `[LibraryImport]` вызовов через zero-copy пиннинг без копирования и без `Dispose()` (а для возвращаемых из C указателей используются невладеющие `ReadOnlyUtf8CString` / `Utf8CString` с явным `.ToUtf8String()` при необходимости).
* **`Utf8StringView` / `Utf16StringView` (+ `ReadOnly*`)**: безаллокационные `ref struct` представления с поддержкой `fixed` (`GetPinnableReference`), валидацией (`IsAscii`, `IsValidUtf8`), `ISpanFormattable` / `IUtf8SpanFormattable` и полным паритетом методов расширения стандартной библиотеки (`IndexOf*`, `Contains*`, `StartsWith` / `EndsWith`, `Trim*`, `Split*`, `EnumerateLines`, `ToUpper*` / `ToLower*`, `Replace*`, `TryWrite`, `SearchValues`, `StringComparison`).
* **`Utf8CString` / `ReadOnlyUtf8CString` и `Utf16CString` / `ReadOnlyUtf16CString`**: non-owning обертки над `char*` / `wchar_t*` с атрибутом `[NativeMarshalling]` для прямой передачи и возврата в `[LibraryImport]`.
* **`NativeUtf8CString` / `NativeUtf16CString`**: нуль-терминированные строки со стабильным адресом в нативной куче (`NativeMemory`) для долгоживущих C-структур и асинхронного нативного кода (`IDisposable`, `ISpanParsable<T>`, `IUtf8SpanParsable<T>`), оснащенные входными маршаллерами `NativeUtf8CStringMarshaller` / `NativeUtf16CStringMarshaller` (`ManagedToUnmanagedIn` с `GC.KeepAlive` и zero-copy `ElementIn` для спанов и массивов).
* **`Utf8ScopedCString` / `Utf16ScopedCString`**: одноразовый маршалинг UTF-16 `string` или `Span` в стековый буфер `stackalloc` с автоматическим fallback на нативную кучу при переполнении.
* **`InlineList<T, TBuffer>` и `InlineListView<T>` (`SharpFFI.Primitives.Collections`)**: безаллокационный список переменной длины с инлайн-буфером (`IInlineArray<TSelf, T>`, готовые `InlineBuffer2<T>`–`InlineBuffer256<T>`), поддержкой `fixed` и универсальной `ref struct` вьюшкой `InlineListView<T>`, работающей поверх `InlineList`, `stackalloc`, массивов и C/C++ структур (`Span<T>` + `ref int` / `ref uint`):

```csharp
using System.Runtime.InteropServices;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Collections;
using SharpFFI.Primitives.Utf8;

internal static partial class NativeApi
{
    [LibraryImport("native_lib")]
    internal static partial Bool8 OpenResource(Utf8String path);

    [LibraryImport("native_lib")]
    internal static partial Bool8 ProcessText(ReadOnlyUtf8CString text);
}

// 1. Хранение в управляемой памяти в формате UTF-8 + работа со вьюшками + zero-copy вызов C API:
Utf8String fullPath = Utf8String.FromString("  /assets/textures/hero.ktx2  ").AsReadOnlyView().Trim().ToUtf8String();
NativeApi.OpenResource(fullPath);

// 2. Одноразовый стековый маршалинг из обычного UTF-16 string без лишних аллокаций:
Span<byte> stackBuffer = stackalloc byte[128];
using var scoped = Utf8ScopedCString.FromString("Текст для нативного API", stackBuffer);
if (NativeApi.ProcessText(scoped))
{
    Console.WriteLine($"Отправлено без лишних аллокаций: {scoped}");
}

// 3. Инлайн-список без аллокаций и стирание типа буфера через InlineListView:
InlineList<int, InlineBuffer16<int>> ids = new([10, 20, 30]);
InlineListView<int> view = ids.AsView();
view.Append(40);
Console.WriteLine($"Last ID: {ids.Peek()}, Count: {ids.Count}");
```

---

## Диагностики Roslyn (FFI0001–FFI0004)

Все ошибки кодогенерации валидируются встроенными анализаторами на уровне компиляции:

| ID | Название | Тип | Описание |
| :--- | :--- | :---: | :--- |
| **`FFI0001`** | `InvalidNameError` | **Error** | Имя структуры с `[FixedString]` должно соответствовать `Utf8FixedCString<N>` или `ReadOnlyUtf8FixedCString<N>`. |
| **`FFI0002`** | `ForbiddenModifierError` | **Error** | Запрещенный модификатор для аннотированного типа (например, `ref` для `[FixedString]`). |
| **`FFI0003`** | `RequiredModifierMissingError` | **Error** | Отсутствует обязательный модификатор (например, `partial`). Поддерживается автоисправление CodeFix. |
| **`FFI0004`** | `EnclosingTypeMustBePartialError` | **Error** | Внешний охватывающий тип для вложенной структуры должен быть объявлен со словом `partial`. |

---

## Производительность и бенчмарки

Библиотека `SharpFFI.Primitives` спроектирована и верифицирована набором эталонных тестов производительности (`BenchmarkDotNet`, `.NET 10.0` и `.NET 11.0`):

* **0 байт скрытых аллокаций в управляемой куче (`0 B` GC)** на всех неаллоцирующих путях: стековый маршалинг `ScopedCString` (включая fallback на `NativeMemory` при переполнении), форматирование `TryFormat` (`Utf8FormatHelper`), сканирование нуль-терминатора, трёхступенчатое SIMD-разбиение строк (`Vector512` / `Vector256` / `Vector128`), перечислители `Rune`/`char` и 64-битное хеширование (`SpanHashHelper`).
* **Zero-copy интероп в `[LibraryImport]`**: входной пиннинг `Utf8StringMarshaller` выполняется за `O(1)` (`~0.9 ns`, в **6×–43× быстрее** копирующего `System.Runtime.InteropServices.Marshalling.Utf8StringMarshaller`), а `NativeUtf8CStringMarshaller` / `NativeUtf16CStringMarshaller` защищают нативный буфер от преждевременной финализации за `~1.0 ns`.
* Сборка примитивов размечена `[module: SkipLocalsInit]` без холостого зануления стековых буферов, а перекрывающиеся вставки в `InlineList` / `InlineListView` работают in-place на блочном развороте (`RotateLeft`) без `ArrayPool`.
* Сводная таблица замеров и инструкции по запуску бенчмарков приведены в [`docs/performance.md`](docs/performance.md).

---

## Дополнительная документация

* 📋 [Список задач и статус реализации (TODO)](docs/TODO.md)
* 📐 [Подробный анализ архитектуры проекта](docs/project_info.md)
* 📊 [Сводка производительности и бенчмарки](docs/performance.md)

---

## Лицензия

Проект распространяется под лицензией MIT.
