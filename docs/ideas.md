# План развития SharpFFI

Приоритизированный бэклог поверх готового ядра `SharpFFI.Primitives` и генераторов `SharpFFI.Generators` (от инфраструктурного минимума для релиза к высокоуровневым генераторам вызовов и внешнему CLI-инструментарию).

---

## 1. Релизная упаковка единого NuGet-пакета `SharpFFI` («Single-Package DX»)

Сейчас `SharpFFI.Generators` имеет `IncludeBuildOutput=false` без `IsPackable=false` (вызывая `NU5017` при `dotnet pack` решения), а `SharpFFI.Primitives` пакуется без анализатора внутри.

* Выставить `<IsPackable>false</IsPackable>` в `SharpFFI.Generators.csproj` и `<PackageId>SharpFFI</PackageId>` в `SharpFFI.Primitives.csproj`.
* Настроить явную однократную упаковку `SharpFFI.Generators.dll` (`netstandard2.0`) в каталог `analyzers/dotnet/cs` основного пакета вместе с `lib/net10.0` и `lib/net11.0` (с учётом мультитаргетинга и `ReferenceOutputAssembly="false"`), чтобы одна зависимость `<PackageReference Include="SharpFFI" />` подключала примитивы, атрибуты, все кодогенераторы и анализатор `FFI0001`–`FFI0031`.

---

## 2. Кроссплатформенные скаляры `CLong` / `CULong` в `[Handle<T>]` и углы C ABI

В CoreCLR и NativeAOT под `[DisableRuntimeMarshalling]` типы `CLong`, `CULong` и `NFloat` нативно blittable в `delegate* unmanaged` и `extern DllImport`, и `InteropMarshallerResolver` уже пропускает их по значению и по указателю.

* Расширить `HandleSpec` (`[Handle<T>]`) поддержкой `CLong` и `CULong` (`4 B` на Windows x64 `LLP64` против `8 B` на Linux/macOS x64 `LP64` — стандартный тип дескрипторов `Window` / `Atom` / `Pixmap` в X11 и POSIX API).
* Покрыть тестами передачу `CLong`, `CULong` и `NFloat` в `[FunctionPointer]`, `[FunctionCallback<TFn>]`, `[CUnion]` и `[Handle<T>]`.
* Явно зафиксировать в XML-документации `Utf16*` типов границу применимости (`char16_t*` / Windows `LPCWSTR`, `2 B` — не использовать для Unix `wchar_t*`, который имеет размер `4 B` UTF-32), а в `[Bitfield<T>]` — детерминированную упаковку `LSB → MSB` внутри единого контейнера `T` в отличие от компиляторозависимой упаковки C-битфилдов на стыке слов.

---

## 3. `[NativeImport]` и `IUnmanagedConverter` — Генератор P/Invoke без лишних `EH`-блоков

Для `Ptr`, `[Handle]`, `[Bitfield<T>]`, `Utf8String` и `Span<T>` стандартный `[LibraryImport]` уже генерирует оптимальный код (`0–20 B` IL), но для `NativeBuffer<T>` и `NativeUtf8/16CString` через `CustomMarshaller` (`ManagedToUnmanagedIn`) он принудительно оборачивает вызов в `try / finally` (блокируя инлайнинг стаба в RyuJIT), а для `ScopedBuffer<T>` и `Utf8/16ScopedCString` требует ручных проекций `.Pointer` / `.AsCString()`.

* Построить `[NativeImport]` на общем ядре `InteropMarshallerResolver` + `InteropCallStubEmitter` (валидация сигнатур — через анализатор, эмиссия тела — плоский `static extern` `[DllImport(..., ExactSpelling = true)]` без `EH`-регионов):
  * одноинструкционный `fixed` для пиннинга (`Utf8String`, `Span<T>`, `T[]`, `[InlineUtf8/16CString]`);
  * прямое чтение указателя + `GC.KeepAlive(...)` после вызова для `NativeBuffer<T>` и `Native*CString` без `try / finally`;
  * бесшовная передача `ScopedBuffer<T>` и `Utf8/16ScopedCString` (прямая проекция `.Pointer` в стабе) и кодирование `string` через `stackalloc`-буфер непосредственно в кадре стаба;
  * ручная эмиссия `Marshal.SetLastSystemError(0)` / `Marshal.SetLastPInvokeError(Marshal.GetLastSystemError())` при `SetLastError = true` (так как встроенный `DllImport.SetLastError` отключён под `[DisableRuntimeMarshalling]`).
* **Лёгкая кастомная конвертация 1-к-1 без владения памятью (`IUnmanagedConverter<TManaged, TUnmanaged>` + `[MarshalWith<TConverter>]`):**
  ```csharp
  public interface IUnmanagedConverter<TManaged, TUnmanaged>
      where TUnmanaged : unmanaged
  {
      public static abstract TUnmanaged ToUnmanaged(TManaged value);
      public static abstract TManaged ToManaged(TUnmanaged value);
  }
  ```
  Работает без `Alloc` / `Free` и `try / finally` во всех генераторах вызовов (`[NativeImport]`, `[FunctionPointer]`, `[FunctionCallback<TFn>]`, `[FunctionTable]`, `[CppVTable]`); атрибут `[MarshalWith<TConverter>]` позволяет применять конвертер к внешним типам (`Guid`, `Uri` и др.). *(От обобщённого `IScopedMarshaller` с `CreateScope` отказаться: из-за `CS8352` он не может использовать `stackalloc` вызывающего кадра и возвращает `try / finally` от `using`).*

---

## 4. `[FunctionTable]` — Динамические и структурные таблицы указателей функций

Закрывает два сценария, где статический P/Invoke неприменим: рантайм-загрузка точек входа по имени (`vkGetDeviceProcAddr`, `wglGetProcAddress`, `eglGetProcAddress`, `SDL_GL_GetProcAddress`, плагины) и готовые C-структуры с указателями на функции (`OrtApi` в ONNX Runtime, `sqlite3_api_routines`, `PlaydateAPI`, `GDExtensionInterface`).

* Переиспользует `InteropMarshallerResolver` + `InteropCallStubEmitter` (та же поддержка `Span<T>`, `Utf8String`, `NativeBuffer<T>`, `ScopedBuffer<T>`, `in`/`ref`/`out`, что и в `[FunctionPointer]` и `[NativeImport]`).
* **Режим динамической таблицы (`sealed partial class`):**
  * генерирует приватные поля `delegate* unmanaged[...]`, свойства `Has*` для `[EntryPoint("...", Optional = true)]` и zero-allocation загрузчик `Load(Func<ReadOnlyUtf8CString, Ptr> loader)` поверх UTF-8 литералов `"vkCmdDrawIndexed"u8` (плюс перегрузку `Load(nint libraryHandle)` поверх `NativeLibrary.TryGetExport`).
* **Режим C ABI vtable-структуры (`partial struct`):**
  * укладывает поля `delegate* unmanaged[...]` в `[StructLayout(LayoutKind.Sequential)]` строго в порядке объявления `partial`-методов, позволяя вызывать методы с высокоуровневыми спанами и строками напрямую по указателю `Ptr<MyApiTable>`, полученному из C.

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

## 5. `[CppVTable]` и конвенция `MemberFunction` — Виртуальные таблицы C++ без `ComWrappers`

Большинство C++ SDK для внешнего мира (Direct3D 11/12, DXGI, XAudio2, Steamworks, FMOD, PhysX, ImGui) построены на чистых виртуальных таблицах (`vptr`), где `[GeneratedComInterface]` либо неприменим (нет `IUnknown` и `HRESULT`), либо создаёт обёртки в куче GC. Реализуется в две независимые фазы:

### Фаза 1 — Прямой вызов C# → C++ (`[CppVTable]` / `[CppVTable<TBase>]` и `MemberFunction`)
* Генерирует `readonly partial struct` размером `sizeof(nint)` (`Ptr` на объект, `0 B` GC) с вызовами слотов `vtable` через `delegate* unmanaged[MemberFunction]` и `InteropCallStubEmitter`.
* **Одиночное наследование (`[CppVTable<IUnknown>]` → `[CppVTable<ID3D12Object>]` → `ID3D12Device`) и разреженные слоты (`[VTableSlot(7)]`):** автоматический подсчёт смещения слотов после базы, `implicit` апкаст (`0 B` GC) и возможность описывать только реально используемые методы таблицы.
* **Интеграция с `[Guid("...")]`:** генерация `public static ref readonly Guid Iid` без аллокаций и боксинга (`out ID3D12CommandQueue` напрямую передаётся как `void**`).
* **Кроссплатформенная `AnyCPU`-диспетчеризация `MSVC` vs `Itanium C++ ABI` через JIT-константу `OperatingSystem.IsWindows()`:**
  1. **Возврат структур по значению из методов экземпляра:** на Windows (`MSVC x64`) любой возвращаемый `struct` передаётся через скрытый 2-й аргумент (`RCX = this`, `RDX = retbuf*`, включая 4/8-байтовые `D3D12_CPU_DESCRIPTOR_HANDLE`), тогда как на Linux/macOS (`Itanium ABI`) тривиальные структуры `<= 16 B` возвращаются в регистрах, а крупные (или помеченные `[return: CppReturnByRef]`) — через скрытый 1-й аргумент (`RDI = retbuf*`, `RSI = this`). Ветвление по `OperatingSystem.IsWindows()` в сгенерированном стабе сворачивается RyuJIT / NativeAOT в одну нативную ветку без рантайм-оверхеда, сохраняя кроссплатформенность `AnyCPU`-сборки.
  2. **Виртуальные деструкторы в таблице:** учёт `1` слота в `MSVC` против `2` слотов (`D1` + `D0`) в `Itanium ABI` при опции `HasVirtualDestructor = true`.
* Поддержка `UnmanagedCallingConvention.MemberFunction` в `[FunctionPointer]` и `[FunctionTable]` по тем же правилам `MSVC` / `Itanium`.

```csharp
[CppVTable]
public readonly partial struct ISteamApps
{
    [VTableSlot(0)] public partial Bool8 BIsSubscribed();
    [VTableSlot(7)] public partial ReadOnlyUtf8CString GetCurrentGameLanguage();
}
```

### Фаза 2 — Множественное наследование и обратные C++ коллбеки
* **`[CppBase<TBase>(ByteOffset = N)]`:** безопасное приведение ко второму базовому интерфейсу со сдвигом `+N` байт и обязательным сохранением `null` при `IsNull`.
* **`[CppImplement]`:** реализация легковесных C++ слушателей/коллбек-интерфейсов (`ID3DInclude`, `IXAudio2VoiceCallback`) на стороне C# через статическую таблицу `[UnmanagedCallersOnly]` — как в stateless-режиме, так и со связкой `{ void** vtbl; GCHandle<TManaged> state; }` и `IDisposable` для хранения состояния без `DynamicMethod` и с совместимостью с NativeAOT.

---

## 6. `[StructLayoutAssert]` и `[FieldOffsetAssert]` — Двухконтурная проверка раскладки C-структур

При ручном переносе крупных C-структур легко ошибиться с выравниванием или пропущенным полем, однако чисто статический подсчёт `sizeof` в Roslyn-анализаторе на `AnyCPU` подвержен расхождениям на платформозависимых полях (`nint`, `Ptr<T>`, `CLong`) и тонких углах CLR TypeLoader.

* Поддержать атрибуты `[StructLayoutAssert(Size = 48, Align = 8)]` (опционально `Size64 = ...`, `Size32 = ...`) на структуре и `[FieldOffsetAssert(16)]` на конкретных полях (позволяет мгновенно локализовать сдвиг внутри крупной структуры).
* **Контур 1 (IDE / Roslyn Analyzer):** статический расчёт размера и смещений для платформо-инвариантных полей (и отдельно для профилей `64-bit LLP64`, `64-bit LP64`, `32-bit`) с ошибкой компиляции при расхождении.
* **Контур 2 (реальный CLR TypeLoader):** для `partial`-структур (или в сгенерированном тест-хелпере) — `Debug`-проверки через `Unsafe.SizeOf<T>()` и `Unsafe.ByteOffset(...)`, дающие 100%-ную гарантию совпадения с реальной раскладкой рантайма на целевой ОС и нулевой код в `Release`.

---

## 7. `SharpFFI.Bindgen` — Отдельный CLI-скаффолдер строго C-заголовков (`dotnet tool`)

Реализуется **последним**, после стабилизации `[NativeImport]`, `[FunctionTable]` и `[StructLayoutAssert]`, и поставляется строго как отдельный глобальный/локальный `dotnet tool` (чтобы нативный бинарник `libclang` ~80 МБ никогда не попадал в зависимости основной библиотеки `SharpFFI`).

* **Жёсткая граница скоупа — только чистый C (`C99` / `C11`, `libclang -x c`), никакого парсинга C++ (`.hpp`):**
  * у C++ нет единого бинарного ABI, а включение STL возвращает конфигурационный ад `ClangSharp` / `CppSharp`;
  * виртуальные C++-интерфейсы описываются вручную через разреженные `[CppVTable]`, тяжёлые C++-библиотеки — через плоский `extern "C"` фасад.
* Конвертирует плоский `.h` без внешних конфигурационных файлов в читаемый идиоматичный C#-исходник на примитивах и атрибутах `SharpFFI` (после чего C#-файл остаётся единственным Source of Truth):
  * простые числовые, битовые и строковые `#define` константы → `public const` / UTF-8 литералы `ReadOnlySpan<byte>`;
  * `char name[64]` → `[InlineUtf8CString(64)]`;
  * фиксированные массивы `T arr[N]` → `InlineBufferN<T>` / `[InlineBuffer(N)]`;
  * `union` → `[CUnion]`;
  * C bitfields → `[Bitfield<T>]` с `[Bits]`;
  * непрозрачные указатели `typedef struct foo_s* foo_t` → `[Handle]`;
  * `typedef` указателей на функции → `[FunctionPointer]`;
  * экспортируемые функции / таблицы API → `[NativeImport]` / `[FunctionTable]`;
  * контрольные размеры и смещения полей → `[StructLayoutAssert]` / `[FieldOffsetAssert]`.
