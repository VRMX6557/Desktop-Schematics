# По-мониторные переключатели яркости и затемнения Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилам проекта) для реализации плана по задачам. Шаги используют чекбоксы `- [ ]`.

**Goal:** Кликабельные подписи у ползунков включают/выключают яркость и затемнение отдельно для каждого монитора; глобальные ☀/☾ остаются разрешением записи.

**Architecture:** Чистая логика разрешения записи выносится в `SchemeDisplayToggles` (без WPF) и покрывается C# smoke-тестами. Состояние локальных переключателей хранится в `EditableMonitor` и переносится снимком; сохранение и применение используют общую логику `И`. Глобальные гейты синхронизируются отдельным хелпером и всегда доступны; `SchemeDataAvailability` остаётся только для профилей.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild; PowerShell-харнесы; C# smoke-тесты без внешнего фреймворка.

**Spec:** `docs/superpowers/specs/2026-11-29-per-monitor-display-toggles.md`

## Global Constraints

- Ответы и интерфейс — только на русском; логи/имена файлов — на русском.
- C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`, классический `.csproj`.
- Формат `*.scheme.json` не меняется: `brightness`/`dimming` — `int?`, `null` = выключено; старые схемы совместимы.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`; не нажимать «Применить» при проверках.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- tools-gate: удаление — через `[System.IO.File]::Delete` / `[System.IO.Directory]::Delete`; `python` — только `uv run python`.
- GUI-проверка — только по явной команде `GUI` / `GUI N` (в этой задаче не requested).
- Версия минимум из трёх чисел; новая функция → третий компонент: `0.0.17.28b` → `0.0.18b`, `ASSEMBLY=0.0.18`, `DATE=29.11.2026`.
- Установщик `DS_0.0.18b_setup.exe`; деплой только после зелёных харнесов и сборки.

## Review Focus

- Глобальный выключен при включённых локальных → `null` для всех значений, применение подавляется.
- Глобальный включён, локальный выключен у одного монитора → `null` только у него.
- Старый/`ref == null` → локальные флаги `true`, совместимость сохранена.
- Аппаратно неподдерживаемая яркость → локальный переключатель недоступен, значение не пишется.
- Синхронизация global gate при открытии схемы → внутренние поля и `IsChecked` совпадают.

---

### Task 1: Чистая логика разрешения записи

**Files:**
- Create: `Desktop Schematics/SchemeDisplayToggles.cs`
- Modify: `Desktop Schematics/MonitorPresets.csproj`
- Modify: `tests/UnitTests/Program.cs`

**Interfaces:**
- Consumes: nothing.
- Produces: `public static class SchemeDisplayToggles` с `CanWrite(bool globalGate, bool localToggle)`, `WriteValue(bool globalGate, bool localToggle, int clampedValue)`, `LocalFromSaved(int? savedValue)`.

- [ ] **Step 1: Добавить RED-тесты в `tests/UnitTests/Program.cs`**

Добавить Check для всех четырёх комбинаций `CanWrite(true/false, true/false)`, для `WriteValue(...)` (число либо `null`) и `LocalFromSaved(25) == true`, `LocalFromSaved(null) == false`. Тесты должны ссылаться на `SchemeDisplayToggles` — до реализации файла не существует.

- [ ] **Step 2: Убедиться, что тесты падают**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1'`
Expected: FAIL — компилятор сообщает, что тип `SchemeDisplayToggles` не найден (или отсутствует файл).

- [ ] **Step 3: Реализовать `SchemeDisplayToggles`**

`public static class` в namespace `MonitorPresets`, без WPF-зависимостей. `CanWrite` = `globalGate && localToggle`. `WriteValue` возвращает `clampedValue` как `int?` только при `CanWrite`, иначе `null`. `LocalFromSaved` возвращает `savedValue.HasValue`. Добавить `<Compile Include="SchemeDisplayToggles.cs" />` в `.csproj`.

- [ ] **Step 4: Пересобрать приложение и прогнать тесты**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`, затем `verify_csharp_unit.ps1`.
Expected: `MSBUILD_EXIT=0`, `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: Коммит**

`git add` только свои файлы; commit `feat: per-monitor display write gate logic`.

### Task 2: Состояние мониторов, сохранение и применение

**Files:**
- Modify: `Desktop Schematics/Services.cs:336-348`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:419-424`, `1586-1595`, `1617-1618`, `1743-1762`, `1775-1782`
- Create: `tests/verify_scheme_per_monitor_toggles.ps1`
- Modify: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: `SchemeDisplayToggles.CanWrite/WriteValue/LocalFromSaved` из Task 1.
- Produces: `EditableMonitor.BrightnessOn/DimmingOn`; `SchemeSnapshot()` переносит флаги.

- [ ] **Step 1: Написать RED-харнес `tests/verify_scheme_per_monitor_toggles.ps1`**

Проверки (ASCII, русские строки через `U()`): поля `BrightnessOn`/`DimmingOn` в `EditableMonitor`; `SchemeSnapshot()` содержит оба флага; в `OpenSchemeInEditor` `em.BrightnessOn = SchemeDisplayToggles.LocalFromSaved(schemeRef == null ? null : schemeRef.brightness)` и аналогично для `DimmingOn`; в `BtnRefreshScheme_Click` флаги `= true`; в `SaveScheme` `mr.brightness`/`mr.dimming` используют `SchemeDisplayToggles.WriteValue(...)`; в `BtnApplyScheme_Click` оба цикла начинаются с `SchemeDisplayToggles.CanWrite(...)`. Добавить харнес в `tests\run_verify_all.ps1`.

- [ ] **Step 2: Прогнать харнес и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_per_monitor_toggles.ps1'`
Expected: `HARNESS_FAIL>0`, FAIL по отсутствующим флагам.

- [ ] **Step 3: Добавить флаги в `EditableMonitor` и снимок**

`public bool BrightnessOn = true; public bool DimmingOn = true;`. В `SchemeSnapshot()` скопировать `BrightnessOn = m.BrightnessOn, DimmingOn = m.DimmingOn`.

- [ ] **Step 4: Загружать локальные флаги из схемы и сбрасывать при обновлении**

В `OpenSchemeInEditor` для каждого монитора выставить локальные флаги через `SchemeDisplayToggles.LocalFromSaved(...)`; в `BtnRefreshScheme_Click` — `true`.

- [ ] **Step 5: Использовать общую логику в сохранении и применении**

В `SaveScheme`: `mr.brightness = SchemeDisplayToggles.WriteValue(schemeApplyBrightness, em.BrightnessOn, ClampDisplayValue(em.Brightness));` и то же для `dimming`. В `BtnApplyScheme_Click`: перед отправкой значения пропустить мониторы, для которых `CanWrite(...)` false.

- [ ] **Step 6: Прогнать харнес и aggregation**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_per_monitor_toggles.ps1'`, затем `tests\run_verify_all.ps1`.
Expected: `HARNESS_FAIL=0` у нового харнеса; остальные харнесы без новых FAIL.

- [ ] **Step 7: Коммит**

commit `feat: per-monitor display values in scheme save and apply`.

### Task 3: Глобальный gate и кликабельные подписи

**Files:**
- Create: `Desktop Schematics/SchemeGateSync.cs`
- Modify: `Desktop Schematics/MonitorPresets.csproj`, `MainWindow.xaml.cs`, `MainWindow.xaml`, `MainWindow.Scheme.cs`, `tests/verify_scheme_data_toggles.ps1`, `tests/verify_scheme_per_monitor_toggles.ps1`

**Interfaces:**
- Consumes: `EditableMonitor.BrightnessOn/DimmingOn`, `SchemeDisplayToggles`.
- Produces: `SchemeGateSync.Apply(Scheme s, ToggleButton brightness, ToggleButton dimming)`; стиль `SchemeValueToggle`.

- [ ] **Step 1: Расширить RED-харнесы**

В `verify_scheme_per_monitor_toggles.ps1` добавить проверки: `SchemeGateSync.Apply(...)` во всех пяти точках `MainWindow.Scheme.cs` и конструкторе; отсутствие `SchemeDataAvailability.ApplyForScheme` в `MainWindow.Scheme.cs`; стиль `SchemeValueToggle` в XAML; `BuildDisplayControl` имеет параметры `bool localOn` и `Action<bool> onToggle`, создаёт `ToggleButton` с этим стилем, меняет `IsEnabled` у TextBox/Slider и подпись «—»; в `MainWindow.xaml` у глобальных ☀/☾ нет добавленной подписи. В `verify_scheme_data_toggles.ps1` заменить проверки редактора (строки 43–52) на проверки нового хелпера: `toggle.IsEnabled = true`, `IsChecked` из `s.ApplyBrightness/ApplyDimming` (или `true` при `s == null`).

- [ ] **Step 2: Прогнать оба харнеса и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_per_monitor_toggles.ps1'`, затем `verify_scheme_data_toggles.ps1`.
Expected: FAIL по отсутствующим `SchemeGateSync`, стилю и параметрам `BuildDisplayControl`.

- [ ] **Step 3: Реализовать `SchemeGateSync` и заменить вызовы в редакторе**

`public static class SchemeGateSync { public static void Apply(Scheme s, ToggleButton brightness, ToggleButton dimming) }`: оба переключателя `IsEnabled = true`; `IsChecked = s == null || s.ApplyBrightness/ApplyDimming`. Заменить все `SchemeDataAvailability.ApplyForScheme(...)` в `MainWindow.Scheme.cs` и `MainWindow.xaml.cs` на `SchemeGateSync.Apply(...)`;.internal поля `schemeApplyBrightness/Dimming` уже Assignются явно в `OpenSchemeInEditor`.

- [ ] **Step 4: Добавить стиль кликабельной подписи в `MainWindow.xaml`**

Стиль `SchemeValueToggle` (`TargetType=ToggleButton`, `OverridesDefaultStyle=True`, `Cursor=Hand`, `FontSize=11`): шаблон с `ContentPresenter` и `Line` с `StrokeDashArray="2,2"`; триггеры `IsMouseOver`/`IsKeyboardFocused` меняют цвет на `Accent`. Цвет `Foreground` задаётся в коде: обычный `FgDim`, выключенный `#6F6F74`.

- [ ] **Step 5: Сделать подписи переключателями в `BuildDisplayControl`**

Добавить параметры `bool localOn` и `Action<bool> onToggle`; вместо `TextBlock` создать `ToggleButton` со стилем `SchemeValueToggle`, `Content = title`, `ToolTip = hint`, `IsChecked = localOn`, `IsEnabled = enabled`. В `Click`: вызвать `onToggle`, обновить `IsEnabled` у `TextBox`/`Slider`, показать «—» при выключении, вернуть число при включении, записать статус. Вызовы в `RenderScheme()` передают `emLocal.BrightnessOn`/`DimmingOn` и обработчики, меняющие флаг.

- [ ] **Step 6: Прогнать харнесы, сборку и C# тесты**

Run: оба харнеса, `build\build_task12.ps1`, `verify_csharp_unit.ps1`, `tests\run_verify_all.ps1`.
Expected: `HARNESS_FAIL=0`, `MSBUILD_EXIT=0`, `CSHARP_TESTS_FAIL=0`.

- [ ] **Step 7: Коммит**

commit `feat: clickable per-monitor brightness and dimming labels`.

### Task 4: Релиз 0.0.18b

**Files:**
- Modify: `build/version.txt`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `docs/superpowers/specs/2026-11-29-per-monitor-display-toggles.md`, `docs/superpowers/ROADMAP.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`

**Interfaces:**
- Consumes: зелёные харнесы из Tasks 1–3.
- Produces: установщик `DS_0.0.18b_setup.exe`, задеплоенное приложение, свежий граф, коммит.

- [ ] **Step 1: Обновить version.txt и ожидания харнесов**

`VERSION=0.0.18`, `SUFFIX=b`, `DATE=29.11.2026`, `ASSEMBLY=0.0.18`; `build\set_version.ps1`; заменить `0.0.17.28` → `0.0.18` и `0.0.17.28b` → `0.0.18b` в перечисленных файлах; в спецификации задачи добавить раздел «Итог реализации (0.0.18b)».

- [ ] **Step 2: Верификация перед релизом**

Run: `tests\run_verify_all.ps1`
Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.18b_setup.exe`, все `*_FAIL=0`.

- [ ] **Step 3: Сборка, деплой, установщик, граф**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `SETUP_EXIT=0`; stale `DS_0.0.17.28b_setup.exe` удалить; граф через uv-tool python → `GRAPH_EXIT=0`; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 4: Коммит**

commit `release: 0.0.18b and per-monitor display toggles`; проверить `git status --porcelain --untracked-files=no` чистым.
