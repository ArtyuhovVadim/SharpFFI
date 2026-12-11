# Идеи развития SharpFFI

Оставшиеся направления развития поверх готового ядра `SharpFFI.Primitives` и генераторов `SharpFFI`.

---

## 1. Консолидация проектов генераторов в единый `SharpFFI.Generators`

Разделение на три сборки `SharpFFI.Generators.Core`, `SharpFFI.Generators.C` и пустую `SharpFFI.Generators.Cpp` избыточно — под C++ остаётся один генератор `[CppVTable]`, работающий на том же базовом пайплайне и стаб-эмиттере.

* Объединить `Generators.Core` + `Generators.C` + `Generators.Cpp` в одну сборку **`SharpFFI.Generators`** (`netstandard2.0`), сделав все внутренние модели и хелперы `internal`.
* Оставить **`SharpFFI.Generators.CodeFixes`** отдельной сборкой (требование Roslyn `RS1038`: сборки с `IIncrementalGenerator` / `DiagnosticAnalyzer` не должны ссылаться на `Microsoft.CodeAnalysis.CSharp.Workspaces`).

---

## 2. `[FunctionTable]` — Динамические таблицы указателей функций

Для API, где точки входа загружаются в рантайме по имени (`vkGetDeviceProcAddr`, `wglGetProcAddress`, `SDL_GL_GetProcAddress`, плагинные SDK), стандартный `[LibraryImport]` неприменим.

* Пользователь объявляет `partial class` или `partial struct` с `partial`-методами и опциональным `[EntryPoint("...", Optional = false)]` (по умолчанию имя берётся из имени метода).
* Генератор создаёт приватные поля `delegate* unmanaged[...]` и метод загрузки `Load`, закрепляющий UTF-8 литералы `"vkCmdDrawIndexed"u8` (`ReadOnlyUtf8CString` → `Ptr`) без аллокаций `string`.
* Для методов с `Optional = true` генерируются свойства проверки доступности (`Has*`), а тела вызовов строятся через общее ядро `InteropCallStubEmitter` (та же поддержка `unmanaged`, `in`/`ref`/`out` и zero-copy `fixed`-пиннинга `GetPinnableReference()`, что и в `[FunctionPointer]`).

```csharp
[FunctionTable(CallingConvention = UnmanagedCallingConvention.Cdecl)]
public sealed partial class GlFunctions
{
    [EntryPoint("glGenTextures")]
    public partial void GenTextures(int count, Span<uint> textures);

    [EntryPoint("glLabelObjectEXT", Optional = true)]
    public partial void LabelObject(uint type, uint obj, int length, Utf8String label);
}
```

---

## 3. `[StructSize]` — Проверка размера и раскладки C-структур анализатором

При ручном переносе крупных C-структур в C# легко ошибиться с выравниванием или забытым паддингом между полями.

* Декларативный атрибут `[StructSize(64)]` (опционально `Size32 = ...`, `Align = ...`) на обычной `struct` (без требования `partial`).
* Roslyn-анализатор вычисляет размер и выравнивание полей по правилам `Sequential` / `Explicit` / `[InlineArray]` прямо в IDE и выдаёт ошибку компиляции при расхождении с ожидаемым размером C-заголовка, без какого-либо рантайм-кода.

```csharp
[StructSize(48)]
[StructLayout(LayoutKind.Sequential)]
public struct PacketHeader
{
    public uint Magic;
    public ulong Timestamp;
    public InlineBuffer32<byte> PayloadHash;
}
```

---

## 4. `IUnmanagedConverter` и `IScopedMarshaller` — Кастомная конвертация типов

Замена утиной типизации `[CustomMarshaller]` из BCL на строго типизированные `static abstract` интерфейсы C# 13+ (`allows ref struct`) для `[FunctionPointer]`, `[FunctionCallback<TFn>]`, `[FunctionTable]` и `[CppVTable]`:

1. **Конвертация значений 1-к-1 без владения ресурсом (`IUnmanagedConverter<TManaged, TUnmanaged>`):**
   ```csharp
   public interface IUnmanagedConverter<TManaged, TUnmanaged>
       where TUnmanaged : unmanaged
   {
       public static abstract TUnmanaged ToUnmanaged(TManaged value);
       public static abstract TManaged ToManaged(TUnmanaged value);
   }
   ```
   Не требует `Alloc` / `Free`; в стабе эмитится прямой инлайновый вызов `TConverter.ToUnmanaged(arg)` / `TConverter.ToManaged(ret)`.

2. **RAII-маршалинг с временным буфером (`IScopedMarshaller<TManaged, TUnmanaged, TScope>`):**
   ```csharp
   public interface IScopedMarshaller<TManaged, TUnmanaged, TScope>
       where TUnmanaged : unmanaged
       where TScope : IDisposable, allows ref struct
   {
       public static abstract TScope CreateScope(TManaged value);
       public static abstract TUnmanaged GetUnmanaged(scoped ref TScope scope);
   }
   ```
   Вместо кодогенерации ручных `try / finally` стейт-машин генератор эмитит обычный `using var __s0 = TMarshaller.CreateScope(arg);`, перекладывая очистку при исключениях на компилятор C#.

---

## 5. `[CppVTable]` и конвенция `MemberFunction` — Виртуальные таблицы и методы C++ без `ComWrappers`

Большинство C++ SDK для внешнего мира (Direct3D 11/12, DXGI, XAudio2, Steamworks, FMOD, PhysX, ImGui) построены на чистых виртуальных таблицах (`vptr`), где `[GeneratedComInterface]` либо не работает (нет `IUnknown` и `HRESULT`), либо создаёт лишние обёртки в куче GC.

* **Прямой вызов C# → C++ (`[CppVTable]` / `[CppVTable<TBase>]`):**
  * Генерирует `readonly partial struct` размером `sizeof(nint)` (`Ptr` на объект, `0 B` GC) с типизированными вызовами слотов `vtable` через `delegate* unmanaged[MemberFunction]` (и переиспользованием `InteropCallStubEmitter`).
  * **Одиночное наследование таблиц (`[CppVTable<IUnknown>]` → `[CppVTable<ID3D12Object>]` → `ID3D12Device`):** автоматический подсчёт смещения слотов после базы и бесплатный `implicit` апкаст к базовому интерфейсу (`0 B` GC).
  * **Разреженные слоты (`[VTableSlot(9)]`):** возможность объявлять только реально используемые методы интерфейса по их индексу, не перечисляя десятки остальных методов таблицы.
  * **Интеграция с `[Guid("...")]`:** автоматическая генерация `public static ref readonly Guid Iid` (и опционального `QueryInterface<T>(out T)`) без аллокаций и боксинга; за счёт `unmanaged`-раскладки в один указатель `out ID3D12CommandQueue` напрямую передаётся как `void**`.
  * **Автоматический учёт платформенных различий C++ ABI:**
    1. **Возврат структур по значению из методов экземпляра:** в **MSVC x64** любой пользовательский `struct` из метода класса возвращается через скрытый указатель во 2-м аргументе (`RCX = this`, `RDX = retbuf*`), даже при размере `4` или `8` байт (`D3D12_CPU_DESCRIPTOR_HANDLE`), тогда как в **Itanium C++ ABI** (Linux/macOS) малые тривиальные структуры до `16 B` возвращаются в регистрах, а крупные — через скрытый указатель в 1-м аргументе (`RDI = retbuf*`, `RSI = this`). Генератор эмитит корректную сигнатуру под целевую платформу автоматически.
    2. **Слоты виртуальных деструкторов:** `1` слот в MSVC против `2` слотов (`D1` complete + `D0` deleting) в Itanium ABI.
* **Конвенция `UnmanagedCallingConvention.MemberFunction` в `[FunctionPointer]` и `[FunctionTable]`:**
  * Переиспользует то же правило `CallConvMemberFunction` + скрытого `retbuf*` (`MSVC` vs `Itanium`) для типизированного вызова отдельных указателей на методы экземпляра C++ (`this` первым параметром).
* **Смещение базы при множественном наследовании (`[CppBase<TBase>(ByteOffset = N)]`):**
  * Генерирует безопасное приведение к второму базовому интерфейсу со сдвигом указателя `+N` байт и обязательным сохранением `null` при `IsNull`.
* **Обратная реализация C++ коллбек-интерфейсов в C# (`[CppImplement]`):**
  * Статическая неизменяемая таблица указателей `[UnmanagedCallersOnly]` для реализации легковесных C++ слушателей/интерфейсов (`ID3DInclude` и аналогов) без `DynamicMethod` и с полной совместимостью с NativeAOT.
* **Документирование совместимости с C++17/20 `std::span<T>` и `std::string_view`:**
  * Раскладка `{ T* data; size_t size; }` во всех основных STL (`MSVC`, `libstdc++`, `libc++`) совпадает 1-в-1 с существующими `PtrSpan<T>` и `ReadOnlyPtrSpan<byte>` / `ReadOnlyPtrSpan<char>`.

```csharp
[CppVTable]
public readonly partial struct ISteamApps
{
    [VTableSlot(0)] public partial Bool8 BIsSubscribed();
    [VTableSlot(7)] public partial ReadOnlyUtf8CString GetCurrentGameLanguage();
}
```
