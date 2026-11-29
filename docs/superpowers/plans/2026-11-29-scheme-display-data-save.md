# Сохранение яркости/затемнения по флагам и метки в списке схем — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Выключенный переключатель яркости/затемнения удаляет соответствующее число из схемы при «Сохранить», а схемы с сохранёнными числами помечаются ☀/☾ после имени в списке редактора.

**Architecture:** Используются уже существующие nullable-поля `MonitorRef.brightness/dimming`: `null` означает «числа нет», и применение его игнорирует. Модель `Scheme` получает два вычисляемых признака наличия данных; `MarkedName` получает два булевых поля, не влияющих на равенство, поэтому выбор в `ComboBox` остаётся прежним. Метки рисуются Path-иконками в ItemTemplate и подчиняются общему переключателю меток.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы PowerShell (ASCII, `U()` для русского).

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-display-data-save-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль).
- Ответы и интерфейс — только на русском; имена файлов/логи остаются русскими.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- tools-gate: не использовать `Remove-Item -Recurse` и `git log --format=...`; удалять через `[System.IO.File]::Delete`.
- Системный `python` битый: только `uv run python`; graphify — только uv-tool python.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, не нажимать «Применить».
- Не менять формат `.cfg`, событий, горячих клавиш и профилей.
- Успех сборки = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- Успех харнесов = `HARNESS_FAIL=0`, `FILES=19`, все `*_FAIL=0`; ожидаемые красные — только внешние изменения `userdata` (`verify_presets_unchanged.ps1`, `verify_userdata_folder.ps1`).
- GUI работающего приложения — только по явной команде `GUI` (или `GUI N` для N субагентов).
- Версия релиза: `0.0.17.20b`, `ASSEMBLY=0.0.17.20`, установщик `DS_0.0.17.20b_setup.exe`.

## Review Focus

- **Старые схемы без чисел и флагов:** выбираются и применяются как раньше — тест: `tests\verify_scheme_display_data_save.ps1` проверяет, что `ApplyBrightness`/`ApplyDimming` и чтение `FromJson` не тронуты; `tests\verify_display_flags_scheme.ps1` остаётся зелёным.
- **Выключенный переключатель при сохранении:** старые числа исчезают из файла — тест: `tests\verify_scheme_display_data_save.ps1` проверяет `: (int?)null` для обоих полей в `SaveScheme`.
- **Включённый переключатель при сохранении:** число пишется как раньше — тест: тот же харнес проверяет ветку `schemeApplyBrightness ? ClampDisplayValue(...)`.
- **Частичные данные:** если есть только яркость, показывается только ☀ — тест: `tests\verify_scheme_display_data_marks.ps1` проверяет отдельные биндинги `HasBrightness` и `HasDimming` и отдельные свойства `HasBrightnessData`/`HasDimmingData`.
- **Метки выключены в настройках:** новые значки скрываются вместе с меткой типа — тест: тот же харнес проверяет `Visibility` контейнера на `AppUiSettings.Marks`.
- **Выбор в `SchemePicker`:** новые поля не ломают `Equals`/`GetHashCode` — тест: тот же харнес проверяет, что сравнение осталось по `Kind` и `Name`.

---

### Task 1: Сохранение по флагам и признаки наличия данных

**Files:**
- Modify: `Desktop Schematics/Scheme.cs`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs` (`SaveScheme`, строки 1554–1588)
- Test: `tests/verify_scheme_display_data_save.ps1`

**Interfaces:**
- Consumes: `Scheme.applyBrightness/applyDimming`, `MonitorRef.brightness/dimming` (`int?`), `MainWindow.schemeApplyBrightness/schemeApplyDimming`, `ClampDisplayValue(int)`.
- Produces: `Scheme.HasBrightnessData`, `Scheme.HasDimmingData` (`bool`, `[ScriptIgnore]`); в `SaveScheme` при выключенном флаге в `MonitorRef` пишется `null`.

- [ ] **Step 1: Создать RED-харнес `tests/verify_scheme_display_data_save.ps1`**

Писать только ASCII. Подключить `. (Join-Path $PSScriptRoot 'Verify-Lib.ps1')`, считать `Src 'Scheme.cs'` и `Src 'MainWindow'`; дать `Check(...)`-проверки:
- `HasBrightnessData` и `HasDimmingData` объявлены как `public bool` с `[ScriptIgnore]`;
- в каждом свойстве используется `monitors.Any(m => m.brightness.HasValue)` / `m.dimming.HasValue`;
- в `SaveScheme` есть `mr.brightness = schemeApplyBrightness ? ClampDisplayValue(em.Brightness) : (int?)null` и аналогично `mr.dimming = schemeApplyDimming ? ... : (int?)null`;
- `target.applyBrightness = schemeApplyBrightness;` и `target.applyDimming = schemeApplyDimming;` сохранены;
- `Scheme.ApplyBrightness` по-прежнему возвращает `true` при `null`.
Завершить `Finalize` (или штатным exit харнесов).

- [ ] **Step 2: Убедиться, что харнес красный**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_display_data_save.ps1'`
Expected: `HARNESS_FAIL=1`, падают проверки новых свойств и обнуления.

- [ ] **Step 3: Добавить свойства в `Scheme.cs`**

Добавить `using System.Linq;` и два `[ScriptIgnore]`-свойства `HasBrightnessData` / `HasDimmingData`, возвращающие `monitors != null && monitors.Any(...)`. Не менять `applyBrightness`, `ApplyBrightness`, `ApplyDimming`, `DisplayName`.

- [ ] **Step 4: Обнулять значения в `SaveScheme`**

Заменить безусловные присваивания `mr.brightness`/`mr.dimming` на условные с `: (int?)null`, как в харнесе. `target.monitors = refs` и вызов `SchemeStore.Save(target)` оставить без изменений.

- [ ] **Step 5: Убедиться, что харнес зелёный**

Run: та же команда, что в Step 2.
Expected: все PASS, `HARNESS_FAIL=0`.

- [ ] **Step 6: Прогнать смежные харнесы**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_display_flags_scheme.ps1'` (если файл отсутствует — пропустить) и `tests\verify_display_flags_profiles_ui.ps1`.
Expected: `HARNESS_FAIL=0`.

- [ ] **Step 7: Commit (только файлы этого таска)**

```powershell
git add "Desktop Schematics/Scheme.cs" "Desktop Schematics/MainWindow.Scheme.cs" tests/verify_scheme_display_data_save.ps1
git commit -m "feat: drop display values on save when scheme toggles are off"
```

### Task 2: Метки ☀/☾ в списке схем

**Files:**
- Modify: `Desktop Schematics/Settings.cs` (`MarkedName`, `NameMarks`)
- Modify: `Desktop Schematics/Themes/Common.xaml`
- Modify: `Desktop Schematics/MainWindow.xaml` (`SchemePicker.ItemTemplate`, строки 518–527)
- Modify: `Desktop Schematics/MainWindow.Scheme.cs` (`RefreshSchemePicker`, строка 288)
- Test: `tests/verify_scheme_display_data_marks.ps1`

**Interfaces:**
- Consumes: `Scheme.HasBrightnessData`/`HasDimmingData` из Task 1, `MarksVisible` (`BooleanToVisibilityConverter`), `ListMarkIcon`, `DisplaySunGlyph`/`DisplayMoonGlyph`.
- Produces: `MarkedName.HasBrightness`/`HasDimming`, `NameMarks.SchemeName(string, bool, bool)`, геометрии `SunMarkGeometry`/`MoonMarkGeometry`.

- [ ] **Step 1: Создать RED-харнес `tests/verify_scheme_display_data_marks.ps1`**

ASCII-only. Проверки:
- в `Settings.cs` есть `public bool HasBrightness { get; private set; }` и `HasDimming`, конструктор `MarkedName(NameKind kind, string name, bool hasBrightness, bool hasDimming)`;
- `Equals`/`GetHashCode` по-прежнему используют только `Kind` и `Name` (проверить absence `HasBrightness` внутри этих методов);
- `NameMarks.SchemeName(string name, bool hasBrightness, bool hasDimming)` существует;
- `MainWindow.Scheme.cs` содержит `NameMarks.SchemeName(sc.name, sc.HasBrightnessData, sc.HasDimmingData)`;
- `Common.xaml` содержит `PathGeometry x:Key="SunMarkGeometry"` и `"MoonMarkGeometry"`;
- в фрагменте `SchemePicker.ItemTemplate` есть `Path` с `Data="{StaticResource SunMarkGeometry}"` и `MoonMarkGeometry`, биндинги `HasBrightness` / `HasDimming` на `Visibility` и внешний `Visibility` на `AppUiSettings.Marks`.
Завершить `Finalize`.

- [ ] **Step 2: Убедиться, что харнес красный**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_display_data_marks.ps1'`
Expected: `HARNESS_FAIL=1`.

- [ ] **Step 3: Расширить `MarkedName` и `NameMarks` в `Settings.cs`**

Добавить два `bool`-свойства, конструктор с четырьмя параметрами (двухаргументный оставить как есть/делегировать), и перегрузку `SchemeName(name, hasBrightness, hasDimming)`. Равенство и хэш НЕ трогать.

- [ ] **Step 4: Добавить геометрии в `Themes/Common.xaml`**

`SunMarkGeometry` и `MoonMarkGeometry` — уменьшенные до 12×12 версии существующих `SunIconGeometry` / `MoonIconGeometry` (Units 0–12). Кисти задаются темой, в Common.xaml их не добавлять.

- [ ] **Step 5: Изменить ItemTemplate `SchemePicker` в `MainWindow.xaml`**

После `TextBlock Text="{Binding Text}"` добавить `StackPanel Orientation="Horizontal"` с `Visibility`, привязанным к `AppUiSettings.Marks` через `MarksVisible`, и два `Path` (Width/Height 12, `Style="{StaticResource ListMarkIcon}"`, Stroke из `DisplaySunGlyph`/`DisplayMoonGlyph`, Visibility по `HasBrightness`/`HasDimming`). Служебные пункты «-» и «Создать» остаются `NameKind.None` — новые поля у них `false`.

- [ ] **Step 6: Обновить `RefreshSchemePicker`**

Заменить `NameMarks.SchemeName(sc.name)` на `NameMarks.SchemeName(sc.name, sc.HasBrightnessData, sc.HasDimmingData)`. Логику `RawSchemeName`, `schemePickerPrevious` и `_pickerSync` не трогать.

- [ ] **Step 7: Убедиться, что харнес зелёный**

Run: та же команда, что в Step 2.
Expected: все PASS, `HARNESS_FAIL=0`.

- [ ] **Step 8: Прогнать смежные харнесы**

Run: `verify_profile_toolbar_symmetry.ps1`, `verify_display_flags_profiles_ui.ps1`, `verify_scheme_picker.ps1`, `verify_ui_design_fixes.ps1`.
Expected: `HARNESS_FAIL=0`.

- [ ] **Step 9: Commit (только файлы этого таска)**

```powershell
git add "Desktop Schematics/Settings.cs" "Desktop Schematics/Themes/Common.xaml" "Desktop Schematics/MainWindow.xaml" "Desktop Schematics/MainWindow.Scheme.cs" tests/verify_scheme_display_data_marks.ps1 docs/superpowers/specs/2026-11-29-scheme-display-data-save-design.md docs/superpowers/plans/2026-11-29-scheme-display-data-save.md docs/prototypes/scheme-data-marks.html docs/prototypes/scheme-data-marks-render.png
git commit -m "feat: mark schemes with saved brightness and dimming data"
```

### Task 3: Релиз 0.0.17.20b

**Files:**
- Modify: `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs` (через `build/set_version.ps1`)
- Modify: `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/ROADMAP.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`
- Modify: `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`
- Modify: `Desktop Schematics.exe`, `graphify-out/*` (результаты сборки/Графа)

**Interfaces:**
- Consumes: готовый код Task 1–2 с зелёными харнесами.
- Produces: `DS_0.0.17.20b_setup.exe`, задеплоенный exe, обновлённый Граф, коммит релиза.

- [ ] **Step 1: Поднять версию до `0.0.17.20`**

Заменить `0.0.17.15` → `0.0.17.20` в перечисленных файлах, затем Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\set_version.ps1'`.
Expected: `VERSION=0.0.17.20b`, `ASSEMBLY=0.0.17.20`.

- [ ] **Step 2: Сборка и деплой**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`, затем `build\deploy_restart.ps1`.
Expected: `MSBUILD_EXIT=0`, `hash match: True`, заголовок `Desktop Schematics v0.0.17.20b`.

- [ ] **Step 3: Установщик**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'`.
Expected: `SETUP_EXIT=0`, `SETUP_NAME=DS_0.0.17.20b_setup.exe`.

- [ ] **Step 4: Граф и штамп**

Run: `$py='C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe'; & $py 'graphify-local\run.py' update '<root>' --force`, затем `tests\graph_source_hash.ps1`, записать штамп в `graphify-out\graph_source_hash.txt`, удалить `.graphify_build_state.json` и `.graphify_labels.json.sig` через `[System.IO.File]::Delete`.
Expected: `GRAPH_EXIT=0`, штамп записан.

- [ ] **Step 5: Полный прогон харнесов**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`.
Expected: `HARNESS_FAIL=2` ровно из-за внешних изменений `userdata`, `FILES=19`, `SETUP_NAME=DS_0.0.17.20b_setup.exe`, все остальные `*_FAIL=0`. Если красных больше — чинить до релиза.

- [ ] **Step 6: Коммит релиза**

Добавить только свои файлы (включая изменённые `Desktop Schematics.exe`, `AssemblyInfo.cs`, version-файлы, `.iss`, README, ROADMAP, spec, graphify-out и харнесы), не добавлять `userdata\` и чужие untracked-артефакты.
Run: `git commit -m "release: 0.0.17.20b — save display values by flags and mark schemes"`.
Expected: коммит создан; `git status --short` по своим файлам чистый.

- [ ] **Step 7: Сообщить пользователю**

Кратко: что сделано, версия, результат харнесов, путь установщика, что GUI не проверялось (если не было команды `GUI`).
