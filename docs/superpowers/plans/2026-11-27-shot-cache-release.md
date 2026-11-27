# Общий кэш кадров и освобождение при уходе с вкладки — план реализации

> **Для агента:** ОБЯЗАТЕЛЬНЫЙ SUB-SKILL: `superpowers:executing-plans` (режим inline). Шаги отмечены `- [ ]`.

**Goal:** удерживать не более 1–2 декодированных кадров одновременно и освобождать кадр при уходе с вкладки, без изменения внешнего вида.

**Architecture:** добавить один статический `ShotCache` (LRU, ёмкость 2, ключ — полный путь к PNG). `PreviewHelper` и `ShotViewer` берут `BitmapImage` оттуда вместо локальных кэшей. При смене вкладки и закрытии `ShotViewer` вызывается `ShotCache.Release`, перед удалением кадра у `ImageBrush` обнуляется `ImageSource`.

**Tech Stack:** WPF, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-27-shot-cache-release-design.md`

## Global Constraints

- Ответы пользователю — только на русском.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` (кроме чтения).
- Не нажимать «Применить»/«Сохранить» во время проверок; диалоги закрывать только «Отмена».
- GUI-проверка — только с отдельного разрешения пользователя.
- C# 5, без синтаксиса C# 6+; AnyCPU, `Prefer32Bit=false`; классический `.csproj`.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`; удаление через `[System.IO.File]::Delete`.
- Системный `python` битый → `uv run python`; Граф — только uv-tool python.
- Харнесы: `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`.
- Версию, установщик, Граф и коммит менять только после полной проверки и отдельного одобрения.

## Review Focus

1. Повторное открытие того же PNG после освобождения — должен подгрузиться с диска и выглядеть идентично; тест `verify_shot_cache.ps1` проверяет, что `ShotCache.Get` остаётся единственным путём загрузки.
2. Закрытие `ShotViewer` во время открытой вкладки — кадр должен освобождаться без обнуления чужих превью; тест проверяет `PreviewHelper.OpenShot` → `Closed` → `ShotCache.Release(path)`.
3. Перезапись снимка в «Значках» — старый декодированный кадр должен освобождаться, а не просто теряться указатель; тест проверяет замену `currentShotImage = null` на `PreviewHelper.ReleaseShot(ref currentShotImage)`.
4. Ошибка загрузки/отсутствующий файл — `Get` должен вернуть `null` и записать в лог, не бросив исключение; тест проверяет сохранение `File.Exists` и `Log.Write` в новом коде.
5. Сборка — новый файл должен компилироваться; тест проверяет `<Compile Include="ShotCache.cs" />` в `MonitorPresets.csproj`.

---

### Task 1: `ShotCache` и харнес

**Files:**
- Create: `Desktop Schematics\ShotCache.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj` (добавить `<Compile Include="ShotCache.cs" />` рядом с `PreviewHelper.cs`, строка ~128)
- Test: `tests\verify_shot_cache.ps1`

**Interfaces:**
- Consumes: `Log.Write(string)`, `BitmapImage` (WPF).
- Produces: `public static class ShotCache` с `public static BitmapImage Get(string path)`, `public static void Release(string path)`, `public static string PathOf(BitmapImage image)`, `public static int Count { get; }`; ёмкость 2, LRU, `Freeze()` при загрузке.

- [ ] **Step 1: RED-тест.** Создать `tests\verify_shot_cache.ps1` по шаблону `tests\verify_calendar_item_theme.ps1` (ASCII, `Check`, `Finalize`). Проверки: файл `ShotCache.cs` существует; `csproj` содержит `<Compile Include="ShotCache.cs" />`; есть `static BitmapImage Get(string path)`, `static void Release(string path)`, `static string PathOf(BitmapImage image)`, `static int Count`; есть `CacheOption.OnLoad`, `Freeze()`, `File.Exists`, `Log.Write`; нет `DecodePixelWidth`/`DecodePixelHeight`.
- [ ] **Step 2: RED.** Запустить `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_shot_cache.ps1'`; ожидать FAIL.
- [ ] **Step 3: Реализация.** Создать `ShotCache.cs`: `LinkedList<string>` + `Dictionary<string, BitmapImage>` + `ConditionalWeakTable<BitmapImage,string>` + `object` для `lock`. `Get`: при попадании переместить ключ в начало списка и вернуть кадр; при промахе — проверить `File.Exists`, загрузить `new BitmapImage()` с `CacheOption.OnLoad`/`StreamSource`/`EndInit()`/`Freeze()`, добавить, вытеснить хвост если `Count > 2`, записать в `ConditionalWeakTable`, `Log.Write` с путём и счётчиком. `Release`: удалить из словаря/списка по пути. `PathOf`: вернуть путь из `ConditionalWeakTable` или `null`. `Count`: число кадров.
- [ ] **Step 4: GREEN.** Повторить харнес; ожидать все PASS.
- [ ] **Step 5: Коммит не делать** до конца всей работы (единый коммит после проверки).

### Task 2: Перевод `PreviewHelper` и `ShotViewer` на общий кэш

**Files:**
- Modify: `Desktop Schematics\PreviewHelper.cs:21-60,87-204`
- Modify: `Desktop Schematics\ShotViewer.cs:53,124-145`
- Modify: `Desktop Schematics\PreviewHelper.cs:206-229` (`OpenShot`)
- Test: `tests\verify_shot_cache.ps1`

**Interfaces:**
- Consumes: `ShotCache.Get/Release/PathOf` из Task 1.
- Produces: `public static void PreviewHelper.ReleaseShot(ref BitmapImage cache)`; сигнатура `LoadShot(string path, ref BitmapImage cache)` сохраняется.

- [ ] **Step 1: RED-тест.** Добавить в харнес проверки: `PreviewHelper.cs` содержит `ShotCache.Get(path)` и `ReleaseShot(ref BitmapImage cache)`; не содержит `new BitmapImage` в `LoadShot` и не содержит `ConditionalWeakTable`; `ShotViewer.cs` содержит `ShotCache.Get(path)` и не содержит `new BitmapImage` в `LoadBitmap`; `OpenShot` содержит `ShotCache.Release(path)` в обработчике `Closed`.
- [ ] **Step 2: RED.** Запустить харнес; ожидать FAIL.
- [ ] **Step 3: Реализация.** В `LoadShot` заменить создание `BitmapImage` на `cache = ShotCache.Get(path); return cache;`; удалить `ShotPaths`. Добавить `ReleaseShot(ref BitmapImage cache)`: получить путь через `ShotCache.PathOf(cache)`, обнулить `cache`, вызвать `ShotCache.Release(path)`. В `OpenShot` добавить `ShotCache.Release(path)` в `v.Closed`. В `ShotViewer` `LoadBitmap` → `ShotCache.Get(path)`.
- [ ] **Step 4: GREEN.** Повторить харнес; ожидать все PASS.
- [ ] **Step 5: Сборка.** `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`; ожидать `MSBUILD_EXIT=0`.

### Task 3: Освобождение при смене вкладки и перезаписи снимка

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml.cs` (поле `_lastMainTabIndex`, вызовы в `MainTabs_SelectionChanged`)
- Modify: `Desktop Schematics\MainWindow.Scheme.cs:177-209`
- Modify: `Desktop Schematics\MainWindow.Icons.cs:71-72,200-201`
- Test: `tests\verify_shot_cache.ps1`

**Interfaces:**
- Consumes: `PreviewHelper.ReleaseShot(ref BitmapImage cache)`; поля `currentShotImage`, `currentWindowShotImage`, `profileShotImage`.
- Produces: `int _lastMainTabIndex` в `MainWindow`.

- [ ] **Step 1: RED-тест.** Добавить проверки: `MainTabs_SelectionChanged` содержит `_lastMainTabIndex`; в обработчике есть вызовы `ReleaseShot` для трёх полей; оба `currentShotImage = null` в `MainWindow.Icons.cs` заменены на `ReleaseShot(ref currentShotImage)`.
- [ ] **Step 2: RED.** Запустить харнес; ожидать FAIL.
- [ ] **Step 3: Реализация.** Добавить поле `_lastMainTabIndex`. В начале `MainTabs_SelectionChanged` (после проверки `e.OriginalSource != MainTabs`) при `_lastMainTabIndex != MainTabs.SelectedIndex` освободить кэши, принадлежащие предыдущей вкладке: индекс 0 → `profileShotImage`, 1 и 2 → `currentShotImage`, 3 → `currentWindowShotImage`; затем `_lastMainTabIndex = MainTabs.SelectedIndex`. Existing-логику обработчика не менять. В `MainWindow.Icons.cs` заменить два `currentShotImage = null` на `PreviewHelper.ReleaseShot(ref currentShotImage)` (оставив `currentShotPath = null`).
- [ ] **Step 4: GREEN.** Повторить харнес; ожидать все PASS.
- [ ] **Step 5: Сборка.** `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

### Task 4: Проверка и релиз (только после одобрения)

- [ ] **Step 1:** `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'` — ожидать только предсуществующие FAIL по `userdata\icons_data`.
- [ ] **Step 2:** по отдельному разрешению — GUI-проверка: переключение вкладок, открытие/закрытие `ShotViewer`, замер `Private` до/после; без разрешения не проводить и не заявлять как пройденную.
- [ ] **Step 3:** поднять версию (мелкая правка → четвёртый компонент, но AssemblyVersion максимум 4 числа), собрать exe и установщик, задеплоить, пересобрать Граф, закоммитить без `userdata\`, `app.*.json`, events/hotkeys.

## Self-review

- Spec coverage: goals (≤1–2 кадра, освобождение при уходе, без визуальных изменений, все вкладки + ShotViewer) покрыты Task 1–3; мониторинг размера кэша — `Log.Write` + `Count` в Task 1.
- Типы и имена согласованы: `ShotCache.Get/Release/PathOf/Count`, `PreviewHelper.ReleaseShot`, поля `currentShotImage`/`currentWindowShotImage`/`profileShotImage`.
- Каждый RED/GREEN-шаг проверяется одним харнесом; сборка — отдельным шагом.
- Версия/коммит вынесены в Task 4 и заблокированы одобрением.
