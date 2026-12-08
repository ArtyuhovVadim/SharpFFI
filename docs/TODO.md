# Список задач и улучшений (TODO)

## 1. Верификация производительности и расширение бенчмарков

- [ ] Провести контрольный прогон существующих 13 сьютов `SharpFFI.Benchmarks` (`.NET 10.0` и `.NET 11.0`), добавить замеры новых примитивов памяти (`Ptr<T>` / `ReadOnlyPtr<T>`, `PtrSpan<T>` / `ReadOnlyPtrSpan<T>`, `ScopedBuffer<T>`, `NativeBuffer<T>`, `ScopedArena`, `AsNullTerminatedSpan`) и обновить итоговые таблицы в `docs/performance.md` и `docs/benchmarks/`.

## 2. Дальнейшее развитие генераторов

- [ ] Реализация следующих генераторов `SharpFFI.Generators.C` (`[Union]`, `[Bitfield<T>]`, `[FunctionPointer]`, `[FunctionTable]`, `[CLibrary]` / `[CImport]`, `[CEnum]`, `[CStruct]`, `[TaggedUnion]`, `[CExport]`) и `SharpFFI.Generators.Cpp` (`[CppVTable]`, `[CppImplement]`, `[CppBridge]`) согласно дорожной карте в [`docs/ideas.md`](ideas.md).
