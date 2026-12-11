# SharpFFI

[![.NET](https://img.shields.io/badge/.NET-net10.0%20%7C%20net11.0-blue.svg)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**SharpFFI** — модульная экосистема для типобезопасного и безаллокационного (Zero-Allocation) взаимодействия между **C#** и нативным кодом (**C / C++**).

Вместо внешних конфигурационных файлов и хрупкого парсинга C/C++ заголовков SharpFFI использует **C# как Source of Truth**: структуры размечаются лаконичными атрибутами, а инкрементальные Roslyn-генераторы создают ABI-совместимый код с полным паритетом API с примитивами библиотеки.

---

## Ключевые возможности

* 🚀 **Zero-Allocation работа с памятью и форматирование**: прямая проекция буферов в `Span<T>` / `StringView` / `InlineListView<T>`, реализация `ISpanFormattable` и `IUtf8SpanFormattable` (включая `ref struct`) и безаллокационная интерполяция `TryWrite($"...")`.
* 🔌 **Нативная интеграция с `[LibraryImport]`**: кастомные маршаллеры для управляемой `Utf8String` (zero-copy `fixed` пиннинг за `O(1)`), `NativeUtf8CString` / `NativeUtf16CString` и `NativeBuffer<T>` (защита `GC.KeepAlive` + zero-copy `ElementIn`), а также прямая передача blittable-структур (`Ptr`, `ReadOnlyPtr`, `Ptr<T>`, `ReadOnlyPtr<T>`, `PtrSpan<T>`, `ReadOnlyPtrSpan<T>`, `Utf8CString`, `Utf16CString`, `Bool8`, `Bool32`, `[Handle]`, `[InlineBuffer]`, `[InlineList]`, `[InlineUtf8CString]`, `[InlineUtf16CString]`, `[CUnion]`, `[TaggedCUnion]`, `[Bitfield<T>]`, `[FunctionPointer]`) без прослоек маршалинга и с zero-copy пиннингом `Span<T>` (при `[assembly: DisableRuntimeMarshalling]`).
* 🛡️ **Безопасность времени жизни и NativeAOT**: защита от висячих ссылок на стек (`CS8352`), строгие правила аллокаций при конвертации типов и полная совместимость с Trimming / NativeAOT (`IsAotCompatible`, `IsTrimmable`).
* ⚡ **Инкрементальные генераторы и анализатор Roslyn**: мгновенная кодогенерация с `O(1)` кэшированием в IDE и проверки `FFI0001`–`FFI0031` на этапе компиляции.
* 📦 **Единая система примитивов и инлайн-типов**: строки UTF-8 и UTF-16 со сквозным транскодированием без промежуточного `string`, инлайн-буферы и инлайн-списки без аллокаций, типизированные дескрипторы и ABI-совместимые булевы типы.
* 🎯 **Современный стек .NET**: таргетинг на `net10.0` и `net11.0` (C# 14/15, блоки `extension`) с аппаратной векторизацией (`Vector512` / `Vector256` / `Vector128`, `SearchValues`, `Ascii`, `Utf8`).

---

## Архитектура решения

```text
SharpFFI/
├── src/
│   ├── SharpFFI.Primitives/           # Примитивы, инлайн-коллекции, хелперы, маршаллеры [LibraryImport] и атрибуты (SharpFFI.Primitives.Annotations)
│   └── SharpFFI.Generators/           # Инкрементальные Roslyn-генераторы, подсистема Marshalling и анализатор FFI0001–FFI0031
├── tests/
│   ├── SharpFFI.Primitives.Tests/     # Тесты примитивов и маршаллеров (xunit.v3 + MTP v2)
│   ├── SharpFFI.Generators.Tests/     # Тесты генераторов и анализатора
│   └── SharpFFI.Benchmarks/           # 13 сьютов BenchmarkDotNet
└── docs/                              # Архитектура проекта и идеи развития
```

### Требования к проекту потребителя

* **`[assembly: DisableRuntimeMarshalling]`** (`using System.Runtime.CompilerServices;`) — необходим для прямой передачи blittable-структур `SharpFFI` в `[LibraryImport]` без рантайм-заглушек маршалинга и обязателен при использовании `[FunctionPointer]` и `[FunctionCallback<TFn>]` (`FFI0024`).
* **`<AllowUnsafeBlocks>true</AllowUnsafeBlocks>`** — требуется только для генераторов `[FunctionPointer]` и `[FunctionCallback<TFn>]` (`FFI0023`) и при работе с сырыми указателями C# (`void*` / `T*`). Все остальные генераторы (`[Handle]`, `[InlineBuffer]`, `[InlineList]`, `[InlineUtf8CString]`, `[InlineUtf16CString]`, `[Bitfield<T>]`, `[CUnion]`, `[TaggedCUnion]`) полностью работают при `<AllowUnsafeBlocks>false</AllowUnsafeBlocks>`.

---

## Примеры использования

### 1. Инлайн C-строки фиксированной ёмкости (`[InlineUtf8CString]` и `[InlineUtf16CString]`)

Генерируют нуль-терминированные UTF-8 (`char[N]`) и UTF-16 (`wchar_t[N]` / `char16_t[N]`) строки на базе `[InlineArray]` со строгими, `Try*` и усекающими по границе руны/суррогата фабриками (`From*`, `TryFrom*`, `From*Truncated`, где `null` трактуется как `""`, включая `ReadOnlyPtr<byte>` / `ReadOnlyPtr<char>` без требования `<AllowUnsafeBlocks>` в проекте потребителя), `O(1)` индексатором буфера `this[int]` (`0..Max*Length - 1`), проекциями `AsReadOnlySpan` / `AsReadOnlyView`, операторами сравнения (`==`, `!=`, `<`, `>`, `<=`, `>=`), хешированием, парсингом и форматированием. Мутабельные структуры дополнительно поддерживают перезапись `Set*` / `TrySet*` с очисткой хвоста и безаллокационный `TryWrite`:

```csharp
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Utf8;
using SharpFFI.Primitives.Utf16;

[InlineUtf8CString(32)]
public readonly partial struct DeviceName;

[InlineUtf8CString(32)]
public partial struct PlayerTag;

[InlineUtf16CString(32)]
public readonly partial struct Win32FaceName;

var name = DeviceName.FromString("Vulkan_1.4");
ReadOnlyUtf8StringView prefix = name.AsReadOnlyView(0, 6); // "Vulkan" (0 B в куче)

var font = Win32FaceName.FromString("Consolas");
ReadOnlyUtf16StringView fontView = font.AsReadOnlyView();

PlayerTag tag = default;
tag.TryWrite($"Player_{42}", out var written); // пишет сразу в инлайн-буфер с '\0'
```

### 2. Инлайн-буферы фиксированного размера (`[InlineBuffer]`)

Генерирует обобщённый фиксированный буфер на базе `[InlineArray(length)]` и интерфейса `IInlineBuffer<TSelf, T>` (закрытые специализации blittable в `[LibraryImport]`, конструктор и `FromSpan` гарантированно зануляют незаполненный хвост, а для `<byte>` и `<char>` доступны `AsUtf8View` / `AsReadOnlyUtf8View` / `AsNullTerminatedUtf8View` и `AsUtf16View` / `AsReadOnlyUtf16View` / `AsNullTerminatedUtf16View`):

```csharp
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

[InlineBuffer(12)]
public partial struct CustomBuffer12<T>;

CustomBuffer12<byte> pad = new("HDR"u8);
var headerView = pad.AsNullTerminatedUtf8View(); // "HDR"

CustomBuffer12<int> buf = default;
buf.Fill(42);
InlineList<int, CustomBuffer12<int>> list = new([1, 2, 3]);
```

### 3. Инлайн-списки фиксированной ёмкости (`[InlineList]`)

Генерирует компактный тонкий фасад над `InlineList<T, TBuffer>` с однопараметрической записью `ArrayVec<T>`, интерфейсом `IInlineList<TSelf, T>` и проекцией в универсальный `InlineListView<T>`:

```csharp
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

[InlineList(32)]
public partial struct ArrayVec<T>;

ArrayVec<int> list = new([42, 100]);
InlineListView<int> view = list.AsView();
view.Append(200);

foreach (ref readonly var item in list)
{
    Console.WriteLine(item);
}
```

### 4. Типобезопасные дескрипторы (`[Handle]` и `[Handle<T>]`)

Генерируют Opaque Handle (`nint` по умолчанию или любой целочисленный примитив через `[Handle<T>]`, включая поддержку `ref struct`) с полем `Value`, свойствами `Null` / `IsNull`, явным приведением `(T)handle`, операторами сравнения (`==`, `!=`, `<`, `>`, `<=`, `>=`), проверкой `if (handle)` / `if (!handle)` и безаллокационным форматированием:

```csharp
using SharpFFI.Primitives.Annotations;

[Handle] // nint по умолчанию
public readonly partial struct WindowHandle;

[Handle<uint>(Ctor = DefaultHandleCtor.Public)]
public readonly partial struct GlTexture;

var tex = new GlTexture(42);
if (tex)
{
    uint raw = (uint)tex;   // или tex.Value
    Console.WriteLine(tex); // "GlTexture(42)" (для nint/nuint — "WindowHandle(0x...)")
}
```

### 5. Нетегированные C-объединения (`[CUnion]`)

Генерирует blittable `unmanaged`-объединение (`[StructLayout(LayoutKind.Explicit)]` с опциональными `Size` и `Pack`) по объявленным `partial`-свойствам (включая `ref` / `ref readonly` без копирования и работу без `unsafe` для обычных структур): с фабриками `From*` (с автоматическим занулением хвоста для меньших полей), `Zero`, `IsZero`, `Clear`, `FromBytes` / `TryFromBytes`, `AsBytes` / `AsReadOnlyBytes`, `CopyTo` / `TryCopyTo`, байтовым `Equals` / `GetHashCode` (`SpanHashHelper`), `==` / `!=` и `TryFormat` / `ToString`:

```csharp
using SharpFFI.Primitives.Annotations;
using SharpFFI.Primitives.Collections;

[CUnion]
public partial struct IpAddress
{
    public partial uint V4 { readonly get; set; }
    public partial InlineBuffer16<byte> V6 { get; set; }
    public partial ref ulong Low64 { get; }
}

var addr = IpAddress.FromV4(0x7F000001u);
addr.AsV6Ref()[15] = 0xFE;
Console.WriteLine(addr); // "IpAddress(V4: 2130706433, V6: InlineBuffer16<Byte>[16], Low64: 2130706433)"
```

### 6. Тегированные C-объединения (`[TaggedCUnion]` / `[TaggedCUnion<TTag>]` + C# 15 `[Union]`)

Генерирует blittable `unmanaged`-объединение с `public readonly` полем дискриминанта `Type` (автогенерируемый `enum VariantType` или внешний C-`enum`, поддержка `HasNone` для обоих режимов, раскладки `Adjacent` и `Overlay` — включая `Overlay` с автогенерируемым `VariantType`) по вложенным `partial`-структурам вариантов (с опциональным `[UnionVariant]` и автооптимизацией пустых 0-байтных маркер-структур) и `implicit operator` из каждого варианта на всех таргетах (`net10.0` и `net11.0`). При компиляции под рантаймом с `UnionAttribute`/`IUnion` (`net11.0`) автоматически генерирует non-boxing поддержку нативного C# 15 union (`0 B` GC в `switch` / `is`):

```csharp
using SharpFFI.Primitives.Annotations;

[TaggedCUnion]
public readonly partial struct ServiceMessage
{
    public readonly partial struct SyncRequest;
    public readonly partial record struct SyncResponse(uint ReceiveTimeMs, uint SendTimeMs);
    public readonly partial struct Connect;
}

ServiceMessage msg = new ServiceMessage.SyncResponse(10, 20); // implicit operator на всех таргетах
// Нативный switch по вариантам C# 15 [Union] доступен на net11.0:
var info = msg switch
{
    ServiceMessage.SyncResponse r => $"sync {r.ReceiveTimeMs}..{r.SendTimeMs}",
    ServiceMessage.Connect => "connect",
    ServiceMessage.SyncRequest => "sync",
    null => "none"
};
```

### 7. Битовые поля (`[Bitfield<T>]` и `[Bits]`)

Генерирует blittable-структуру размером `sizeof(T)` (`byte`, `ushort`, `uint`, `ulong`, упаковка LSB → MSB) поверх `partial`-свойств (`bool`, знаковые со сдвигом знака и беззнаковые целые, `enum`, явный или автоматический `Offset`, `AllowOverlapping`), с полем `RawValue`, `Zero`, `IsZero`, `FromRaw`, явными приведениями `(T)` / `(TBitfield)`, побитовыми операторами (`IBitwiseOperators`), `Equals`/`GetHashCode`, `ISpanFormattable` и `IUtf8SpanFormattable`:

```csharp
using SharpFFI.Primitives.Annotations;

[Bitfield<uint>]
public partial struct SamplerFlags
{
    [Bits]                 public partial bool IsAnisotropic { get; set; } // [0..1)
    [Bits(4)]              public partial byte FilterMode { get; set; }    // [1..5)
    [Bits(11)]             public partial int MipLodBias { get; set; }     // [5..16), знаковое [-1024..1023]
    [Bits(8, Offset = 24)] public partial byte MaxAnisotropy { get; set; } // [24..32)
}

var flags = new SamplerFlags { IsAnisotropic = true, MipLodBias = -4, MaxAnisotropy = 16 };
```

### 8. Указатели на функции и нативные коллбеки (`[FunctionPointer]` и `[FunctionCallback<TFn>]`)

Два генератора чётко разделяют **тип-контракт указателя** и **конкретную реализацию C#-коллбека** без двойного маршалинга и с `0 B` аллокаций GC:

* **`[FunctionPointer]` (контракт ABI / вызов C# → Си, аналог `typedef` в Си или `delegate` в C#):**
  blittable-структура размером `sizeof(nint)` поверх `delegate* unmanaged[...]` по одному `partial`-методу `Invoke`. Описывается в биндинге один раз: передаётся и возвращается напрямую в `[LibraryImport]` (`byValue`, `ref`, `out`, `Span<MyFn>`), хранится в полях структур и `InlineBuffer<T>`, поддерживает `SuppressGCTransition`, generic-параметры `where T : unmanaged`, дефолтные значения параметров (включая `nint` / `nuint`), zero-copy `fixed`-пиннинг на входе (`Span<T>` / `ReadOnlySpan<T>`, `Utf8String`, `NativeBuffer<T>`, `T[]`, `string` и любые типы с `GetPinnableReference()`) и вызов указателей, полученных из Си (`fn.Invoke(...)` с проверкой на `null` и безветвевой `fn.InvokeUnchecked(...)`), без `unsafe` и без скрытых аллокаций/`Free()`.
* **`[FunctionCallback<TFn>]` (реализация коллбека Си → C# с compile-time мономорфизацией дженериков):**
  структура без состояния со статическим методом `Invoke` (обычным или generic `Invoke<T>`). Генератор считывает конвенцию вызова и `unmanaged`-контракт прямо из `TFn`, создаёт скрытые точки входа `[UnmanagedCallersOnly]` (нативный код прыгает напрямую в трамплин без вызова `TFn.Invoke`), свойство `Instance` и `implicit operator TFn` — без `unsafe`, дублирования `CallConv*` и ручного взятия адресов `&` в клиентском коде:

```csharp
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using SharpFFI.Primitives;
using SharpFFI.Primitives.Annotations;

// 1. Контракт указателя функции (пишется один раз в обёртке над C API):
[FunctionPointer(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public readonly partial struct QSortCompareFn<T> where T : unmanaged
{
    public partial int Invoke(in T left, in T right);
}

internal static partial class CStdLib
{
    [LibraryImport("ucrtbase", EntryPoint = "qsort")]
    private static partial void NativeQSort(Span<byte> basePtr, nuint count, nuint size, Ptr compare);

    public static void QSort<T>(Span<T> items, QSortCompareFn<T> compare) where T : unmanaged
    {
        if (!compare)
        {
            throw new ArgumentNullException(nameof(compare));
        }

        if (items.Length > 1)
        {
            NativeQSort(MemoryMarshal.AsBytes(items), (nuint)items.Length, (nuint)Unsafe.SizeOf<T>(), compare.Address);
        }
    }
}

// 2. Реализация коллбека на стороне пользователя (один generic Invoke мономорфизируется под int и float):
[FunctionCallback<QSortCompareFn<int>>]
[FunctionCallback<QSortCompareFn<float>>]
public readonly partial struct AscendingComparer
{
    public static int Invoke<T>(in T left, in T right) where T : IComparable<T> => left.CompareTo(right);
}

// Вызов без unsafe, без [UnmanagedCallersOnly] и с 0 B аллокаций:
Span<int> ints = [42, -7, 19, 0, 100, 3];
CStdLib.QSort(ints, AscendingComparer.Instance);

Span<float> floats = [3.5f, -1.25f, 0.0f, 9.75f, 2.0f];
CStdLib.QSort(floats, AscendingComparer.Instance);
```

* **Где объявляются generic-параметры и констрейнты:**
  * В **`[FunctionPointer]`** параметр `<T>` объявляется **на самой структуре** (`QSortCompareFn<T> where T : unmanaged`, допускаются любые дополнительные интерфейсные ограничения вроде `IBinaryInteger<T>` или `IInlineBuffer<T, byte>`), а не на методе `Invoke`: один 8-байтный указатель в памяти указывает на функцию под конкретный тип `T`, поэтому `T` обязан быть частью типа самой переменной (иначе тип стирался бы до аналога `void*`).
  * В **`[FunctionCallback<TFn>]`** сама структура остаётся **не-generic** (так как CLR запрещает `[UnmanagedCallersOnly]` внутри generic-типов, `CS8895`), а параметр `<T>` объявляется **на методе `static Invoke<T>(...)`**: генератор проверяет констрейнты `where` и создаёт отдельную машинную точку входа `[UnmanagedCallersOnly]` и отдельный `implicit operator` под каждый перечисленный атрибут `[FunctionCallback<TFn>]`.
* **Поддерживаемые типы параметров и возврата:**
  * В **`[FunctionPointer]`** и **`[FunctionCallback<TFn>]`**: любые `unmanaged`-типы C ABI (по значению и `in` / `ref` / `out` / `ref readonly`, включая все примитивы и структуры `SharpFFI`, `Int128` / `UInt128`, а также `GCHandle` и обобщённые `GCHandle<T>` / `PinnedGCHandle<T>` / `WeakGCHandle<T>` из `.NET 10+` для строго типизированного `void* user_data`).
  * Дополнительно на вход **`[FunctionPointer]`** (`RefKind.None`): безаллокационный `fixed`-пиннинг любых 1D-массивов `T[]` (`T : unmanaged`) и типов с `ref [readonly] T GetPinnableReference()` (`Span<T>`, `ReadOnlySpan<T>`, `Utf8String`, `*StringView`, `ScopedBuffer<T>`, `NativeBuffer<T>` с автоматическим `GC.KeepAlive`, `string` и пользовательские буферы).

### 9. Примитивы и `[LibraryImport]` в `SharpFFI.Primitives`

* **`Ptr` / `ReadOnlyPtr` (`void*` / `const void*`) и `Ptr<T>` / `ReadOnlyPtr<T>` (`T*` / `const T*`, `where T : unmanaged`)**: единый стандарт blittable-указателей с полем `.Value` во всём публичном API `SharpFFI` для generic-контейнеров, `Span<Ptr<T>>` и safe-кода (`FromPointer(void* / nint / nuint)`, явные касты с `nint` / `nuint`, `Cast<T>()`, `DangerousAsMutable()`, `AsRef()` / `AsRef<T>()`, мосты `FromGCHandle` / `ToGCHandle<T>` / `GetGCHandleTarget<T>` / `FromPinnedArray` / `FromPinnedObjectData` / `FromPinnedString` для типизированных `GCHandle<T>` / `WeakGCHandle<T>` / `PinnedGCHandle<T>`, индексаторы, адресная арифметика, кросс-типовое сравнение `Ptr <-> ReadOnlyPtr` и с сырыми `void*` / `T*`, неявное расширение `Ptr<T> -> Ptr -> ReadOnlyPtr`, `AsSpan`, `AsNullTerminatedSpan` для `argv`/таблиц и композиция `Ptr<WindowHandle>` / `Ptr<Ptr<T>>` для `HWND*` и `T**`).
* **`Bool8` и `Bool32`**: blittable булевы типы (`1 B` и `4 B`) со свойством `bool Value`, диагностическим `RawValue` (`byte` / `uint`), `FromRaw`, явными приведениями с целыми числами, кросс-типовым сравнением `Bool8 ↔ Bool32 ↔ bool`, парсингом и форматированием.
* **`Utf8String`**: неизменяемая нуль-терминированная UTF-8 строка в куче GC размером в одну ссылку (`byte[Length + 1]`, фабрики усекают вход по первому `\0`, так что `Length` всегда совпадает с `strlen`). Передаётся во входные параметры `[LibraryImport]` через zero-copy пиннинг без копирования и без `Dispose()`, поддерживает индексацию `Index` / `Range`, `AsReadOnlySpan` / `AsReadOnlyView` и `.ToUtf8String()` со всех UTF-8 и UTF-16 примитивов.
* **`Utf8StringView` / `Utf16StringView` (+ `ReadOnly*`)**: `ref struct` представления с полным набором методов `MemoryExtensions` (`IndexOf*`, `LastIndexOf*`, `Contains*`, `StartsWith` / `EndsWith`, `Trim*`, `Split*`, `EnumerateLines`, `ToUpper*` / `ToLower*`, `Replace*`, `TryWrite`).
* **`Utf8CString` / `ReadOnlyUtf8CString` и `Utf16CString` / `ReadOnlyUtf16CString`**: blittable невладеющие обёртки над `Ptr<byte>` / `ReadOnlyPtr<byte>` и `Ptr<char>` / `ReadOnlyPtr<char>` (`char*` / `wchar_t*`) для прямой передачи, возврата и in-place пиннинга `Span<T>` в `[LibraryImport]`.
* **`NativeUtf8CString` / `NativeUtf16CString`**: строки со стабильным адресом в `NativeMemory` (потокобезопасный `IDisposable`, кастомные входные маршаллеры `Native*CStringMarshaller` с `GC.KeepAlive`) для долгоживущих структур и асинхронного FFI, умеющие создаваться из спанов, типизированных указателей и C-строк обеих кодировок (`null → Empty` в `FromString`), со срезами `s[a..b]` и явной проекцией `.AsCString()`.
* **`Utf8ScopedCString` / `Utf16ScopedCString`**: одноразовый маршалинг без `unsafe` (из строк, спанов, `ReadOnlyPtr<byte>` / `ReadOnlyPtr<char>` и C-строк обеих кодировок с перекрёстным транскодированием `char*` ↔ `wchar_t*`) в буфер `stackalloc` с автоматическим fallback в `NativeMemory` при переполнении и явной проекцией `.AsCString()`.
* **`PtrSpan<T>` и `ReadOnlyPtrSpan<T>` (`where T : unmanaged`)**: не-`ref` blittable-спаны `{ Ptr<T> Pointer; nuint Length; }` для полей FFI-структур (`iovec`, `WGPUStringView`, C++20 `std::span<T>`) с индексаторами `Index` / `Range` (`span[a..b]`), `Slice`, `Deconstruct`, `CopyTo` / `TryCopyTo` и проекциями в `Span<T>` и `Utf8StringView` / `Utf16StringView`.
* **`ScopedBuffer<T>` и `NativeBuffer<T>` (`where T : unmanaged`)**: динамические буферы со стабильным `Ptr<T>`, поддержкой срезов `buf[a..b]`, `AsSpan` / `AsPtrSpan`, `CopyTo` / `TryCopyTo` / `ToArray` и строковых проекций `AsUtf8View` / `AsUtf16View` / `AsNullTerminatedUtf8View` / `AsNullTerminatedUtf16View` — короткоживущий `ref struct` (`stackalloc` + fallback в `NativeMemory` с `0 B` GC для двухшаговых C API) и долгоживущий владелец `NativeMemory` с SIMD-выравниванием `AlignedAlloc` (`16–256 B`), `Resize` и входным маршаллером `NativeBufferMarshaller<T>`.
* **`ScopedArena`**: страничный bump-pointer аллокатор (`ref struct` поверх `stackalloc` с неперемещаемыми страницами `NativeMemory.AlignedAlloc` и `Reset()`) для сборки сложных графов FFI-структур (`pNext`), сырых выровненных блоков `AllocBytes`, размещения и копирования структур/спанов (`Alloc<T>` / `Copy<T>`, `AllocSpan<T>` / `CopySpan<T>`) и таблиц C-строк `const char* const*` (`AllocUtf8` / `AllocUtf16`, `AllocUtf8Strings` / `AllocUtf16Strings`) с `0 B` GC.
* **`InlineList<T, TBuffer>` и `InlineListView<T>`**: безаллокационный список с раскладкой `{ int _count; TBuffer _buffer; }` и универсальная `ref struct` вьюшка поверх `InlineList`, `NativeBuffer`, `stackalloc`, массивов и C/C++ структур (`Span<T>` + `ref int` / `ref uint`):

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

// 1. Управляемая UTF-8 строка + вьюшки + zero-copy вызов C API:
Utf8String fullPath = Utf8String.FromString("  /assets/textures/hero.ktx2  ").AsReadOnlyView().Trim().ToUtf8String();
NativeApi.OpenResource(fullPath);

// 2. Одноразовый стековый маршалинг на stackalloc без аллокаций GC:
Span<byte> stackBuffer = stackalloc byte[128];
using var scoped = Utf8ScopedCString.FromString("Текст для нативного API", stackBuffer);
if (NativeApi.ProcessText(scoped.AsCString()))
{
    Console.WriteLine($"Отправлено: {scoped}");
}

// 3. Инлайн-список и стирание типа буфера через InlineListView:
InlineList<int, InlineBuffer16<int>> ids = new([10, 20, 30]);
InlineListView<int> view = ids.AsView();
view.Append(40);
```

---

## Диагностики Roslyn (FFI0001–FFI0031)

| ID | Название | Тип | Описание |
| :--- | :--- | :---: | :--- |
| **`FFI0001`** | `InvalidInlineSizeError` | **Error** | Длина или ёмкость в `[InlineBuffer]`, `[InlineList]`, `[InlineUtf8CString]` и `[InlineUtf16CString]` должна быть больше нуля. |
| **`FFI0002`** | `ForbiddenModifierError` | **Error** | Запрещённый модификатор (`file` для всех типов, `record` для инлайн-типов, `[Handle]`, `[CUnion]`, `[TaggedCUnion]`, `[Bitfield<T>]`, `[FunctionPointer]` и `[FunctionCallback<TFn>]`, `ref` для всех генераторов кроме `[Handle]`, `readonly` для `[InlineBuffer]`/`[InlineList]`). |
| **`FFI0003`** | `RequiredModifierMissingError` | **Error** | Отсутствует обязательный модификатор (`partial` для всех типов и вариантов `[UnionVariant]`, `readonly` для `[Handle]`, `[FunctionPointer]` и `[FunctionCallback<TFn>]`). |
| **`FFI0004`** | `EnclosingTypeMustBePartialError` | **Error** | Внешний охватывающий тип для вложенной структуры должен быть `partial`. |
| **`FFI0005`** | `InvalidHandleTypeError` | **Error** | Неподдерживаемый базовый тип в `[Handle<T>]` (разрешены `nint`, `nuint`, `byte`, `sbyte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`). |
| **`FFI0006`** | `InvalidTypeArityError` | **Error** | Неверное число generic-параметров типа (`[InlineBuffer(N)]` и `[InlineList(N)]` требуют 1, `[FunctionPointer]` — произвольное, остальные — 0; для юнионов и `[FunctionCallback<TFn>]` запрещены generic-параметры и на охватывающих типах). |
| **`FFI0007`** | `ConflictingAttributesError` | **Error** | Нельзя применять разные генераторные атрибуты `SharpFFI` к одному типу. |
| **`FFI0008`** | `InvalidUnionLayoutError` | **Error** | Некорректные `Size` / `Pack` в `[CUnion]` / `[TaggedCUnion]` или ручной атрибут `[StructLayout]` на структуре юниона. |
| **`FFI0009`** | `UnionFieldNotAllowedError` | **Error** | В `[CUnion]` / `[TaggedCUnion]` запрещены обычные инстансные поля и не-`partial` автосвойства. |
| **`FFI0010`** | `EmptyUnionError` | **Error** | В `[CUnion]` должно быть объявлено хотя бы одно инстансное `partial`-свойство. |
| **`FFI0011`** | `NonUnmanagedUnionMemberError` | **Error** | Тип каждого члена `[CUnion]` и каждого варианта `[TaggedCUnion]` обязан быть `unmanaged` (без `LayoutKind.Auto` и generic-охватывающих типов). |
| **`FFI0012`** | `UnionMemberMissingGetterError` | **Error** | Свойство (член) `[CUnion]` обязано объявлять геттер (`get`). |
| **`FFI0013`** | `InvalidUnionTagTypeError` | **Error** | Неподдерживаемый тип дискриминанта в `[TaggedCUnion<TTag>]` (разрешены `enum` и целые примитивы `byte`–`ulong`). |
| **`FFI0014`** | `InvalidUnionVariantTagError` | **Error** | Некорректное, отсутствующее или дублирующееся значение дискриминанта варианта `[TaggedCUnion]`. |
| **`FFI0015`** | `EmptyTaggedCUnionError` | **Error** | В `[TaggedCUnion]` должна быть объявлена хотя бы одна вложенная `partial`-структура варианта. |
| **`FFI0016`** | `InvalidOverlayVariantPrefixError` | **Error** | В `TaggedCUnionLayout.Overlay` каждый непустой вариант обязан начинаться с поля типа дискриминанта на смещении `0`. |
| **`FFI0017`** | `InvalidBitfieldStorageTypeError` | **Error** | Неподдерживаемый тип хранилища в `[Bitfield<T>]` (разрешены `byte`, `ushort`, `uint`, `ulong`). |
| **`FFI0018`** | `BitfieldFieldNotAllowedError` | **Error** | В `[Bitfield<T>]` запрещены ручные инстансные поля, не-`partial` автосвойства и `[StructLayout]`. |
| **`FFI0019`** | `EmptyBitfieldError` | **Error** | В `[Bitfield<T>]` должно быть объявлено хотя бы одно `partial`-свойство с `[Bits]`. |
| **`FFI0020`** | `InvalidBitfieldMemberError` | **Error** | Некорректное объявление свойства `[Bits]` (неподдерживаемый тип, `ref`, отсутствие `get`, конфликт с `RawValue`, отсутствие `partial`). |
| **`FFI0021`** | `InvalidBitfieldRangeError` | **Error** | Некорректные `Width` или `Offset` в `[Bits]` (выход за пределы хранилища `T` или разрядности типа свойства). |
| **`FFI0022`** | `OverlappingBitfieldRangeError` | **Error** | Пересечение битовых диапазонов свойств в `[Bitfield<T>]` при `AllowOverlapping = false`. |
| **`FFI0023`** | `UnsafeBlocksRequiredError` | **Error** | Для генератора (`[FunctionPointer]`, `[FunctionCallback<TFn>]`) требуется `<AllowUnsafeBlocks>true</AllowUnsafeBlocks>` в проекте. |
| **`FFI0024`** | `DisableRuntimeMarshallingRequiredError` | **Error** | Для генератора вызовов требуется `[assembly: DisableRuntimeMarshalling]` на целевой сборке. |
| **`FFI0025`** | `UnsupportedInteropTypeError` | **Error** | Тип параметра или возвращаемого значения не поддерживается в `unmanaged` C ABI (или не поддерживает `fixed`-пиннинг на входе `[FunctionPointer]`). |
| **`FFI0026`** | `FunctionPointerMemberNotAllowedError` | **Error** | В `[FunctionPointer]` запрещены ручные инстансные поля, автосвойства и `[StructLayout]`. |
| **`FFI0027`** | `InvalidFunctionPointerInvokeMethodError` | **Error** | В `[FunctionPointer]` должен быть объявлен ровно один нестатический не-generic `partial`-метод `Invoke`. |
| **`FFI0028`** | `FunctionCallbackMemberNotAllowedError` | **Error** | В `[FunctionCallback<TFn>]` запрещены ручные инстансные поля, автосвойства и `[StructLayout]`. |
| **`FFI0029`** | `InvalidFunctionCallbackTargetError` | **Error** | Целевой тип `TFn` в `[FunctionCallback<TFn>]` не является `[FunctionPointer]`, использует `SuppressGCTransition = true`, недоступен или дублируется на структуре. |
| **`FFI0030`** | `InvalidFunctionCallbackInvokeMethodError` | **Error** | Отсутствует или некорректен `static`-метод `Invoke` в `[FunctionCallback<TFn>]` (несовпадение сигнатуры или generic-констрейнтов с `TFn.Invoke`). |
| **`FFI0031`** | `RefLikeElementTypeNotAllowedError` | **Error** | Параметр типа в `[InlineBuffer]` или `[InlineList]` не может объявлять `allows ref struct`, так как `[InlineArray]` не поддерживает `ref struct` элементы. |

---

## Производительность и бенчмарки

* **0 байт скрытых аллокаций (`0 B` GC)** на всех неаллоцирующих путях: `ScopedCString`, `ScopedBuffer<T>` и `ScopedArena` (включая fallback в `NativeMemory`), `Ptr<T>.AsNullTerminatedSpan()`, инлайн-строки и коллекции, `TryFormat`, `TryWrite`, SIMD-разбиение строк (`Vector512` / `Vector256` / `Vector128`), перечислители `Rune`/`char` и 64-битное хеширование (`SpanHashHelper`).
* **Zero-copy интероп в `[LibraryImport]`**: входной пиннинг `Utf8StringMarshaller` выполняется за `O(1)` (`~0.9 ns`, в **6×–43× быстрее** копирующего `System.Runtime.InteropServices.Marshalling.Utf8StringMarshaller`), а `NativeUtf8CStringMarshaller` / `NativeUtf16CStringMarshaller` и `NativeBufferMarshaller<T>` передают указатель с защитой от финализации за `~1.0 ns`.
* Все 13 сьютов `BenchmarkDotNet` находятся в проекте `tests/SharpFFI.Benchmarks` (`dotnet run --project tests/SharpFFI.Benchmarks -c Release -f net11.0 -- --list flat`).

---

## Дополнительная документация

* 📐 [Архитектура проекта](docs/project_info.md)
* 💡 [Идеи развития](docs/ideas.md)

---

## Лицензия

Проект распространяется под лицензией MIT.
