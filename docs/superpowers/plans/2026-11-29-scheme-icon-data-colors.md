# Значок схемы с цветом по данным — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить пару ☀/☾ после имени схемы цветом иконки схемы в `SchemePicker` и автоподогнать ширину пикера.

**Architecture:** Новый `IValueConverter` получает уже существующий `MarkedName` (флаги `HasBrightness`/`HasDimming`) и возвращает кисть: синяя, жёлтая, фиолетовая или двухцветная `LinearGradientBrush` с жёсткой границей на 50%. Иконка в `SchemePicker` показывается всегда и не зависит от `AppUiSettings.Marks`; ширина считается по самому длинному имени с минимумом 130 px.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-icon-data-colors-design.md`

## Global Constraints

- C# 5, без синтаксиса C# 6+; AnyCPU, `Prefer32Bit=false`.
- Версия релиза: `0.0.17.21b`, `ASSEMBLY=0.0.17.21`, установщик `DS_0.0.17.21b_setup.exe`.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- Не нажимать «Применить», не трогать мониторы, `userdata\`, `app.settings.json`, `app.events.json`.
- Формат `.scheme.json` и `MarkedName.Equals/GetHashCode` не меняются.
- Успешный полный прогон: `HARNESS_FAIL=2` ровно из-за внешних изменений `userdata` (`verify_presets_unchanged.ps1`, `verify_userdata_folder.ps1`), `FILES=19`, все остальные `*_FAIL=0`.
- GUI-проверка после релиза — ровно 5 субагентов по команде `GUI 5`, каждый с `impeccable` в Operate, только по скриншотам.

## Review Focus

1. Длинное имя схемы — иконка и имя не обрезаются; тест: `colors.autofitMinWidth` + GUI-проверка Task 4.
2. Только яркость / только затемнение — включается ровно одна кисть, перекрёстной связи нет; тест: `colors.singleFlagBranches`.
3. Выключенные «Метки» — иконка схемы всё равно цветная; тест: `colors.iconIgnoresMarksSetting`.
4. Светлая тема — жёлтая кисть контрастна на белом; тест: `colors.lightThemeBrushes`.
5. Служебные пункты `-` / `Создать` и `null` — синяя иконка без кодирования данных; тест: `colors.noneIsBase`.

---

### Task 1: Конвертер цвета иконки схемы

**Files:**
- Create: `Desktop Schematics/SchemeIconBrushConverter.cs`
- Modify: `Desktop Schematics/Themes/Dark.xaml` (новые кисти)
- Modify: `Desktop Schematics/Themes/Light.xaml` (новые кисти)
- Modify: `Desktop Schematics/MainWindow.xaml` (ресурс конвертера + ItemTemplate `SchemePicker`)
- Test: `tests/verify_scheme_display_data_marks.ps1` (переписать под новое поведение)
- Modify: `tests/run_verify_all.ps1` (убедиться, что харнес в списке)

**Interfaces:**
- Consumes: `MarkedName.Kind/Name/HasBrightness/HasDimming` (`Settings.cs`), `SchemeMarkGeometry` (`Themes/Common.xaml`).
- Produces: `SchemeIconBrushConverter.Convert(object, Type, object, CultureInfo)` → `Brush`; ключи ресурсов `SchemeIconBrush`, `SchemeDataSunBrush`, `SchemeDataMoonBrush`.

- [ ] **Step 1: Переписать харнес под RED**

В `tests/verify_scheme_display_data_marks.ps1` заменить проверки старых Path ☀/☾ на проверки:
`colors.converterClass` (`class SchemeIconBrushConverter : IValueConverter`), `colors.hasBrightnessRead`, `colors.hasDimmingRead`, `colors.noneIsBase` (ветка `NameKind.None`/`null` возвращает `ApplyIconGlyph`), `colors.singleFlagBranches` (отдельные ветки `HasBrightness`/`HasDimming`), `colors.twoToneHardStop` (`LinearGradientBrush` + `0.5`), `colors.iconIgnoresMarksSetting` (в `SchemePicker` нет `SunMarkGeometry`/`MoonMarkGeometry` и нет `MarksVisible` у иконки), `colors.iconBrushBinding` (`Stroke="{Binding Converter={StaticResource SchemeIconBrush}}"`), `colors.themeKeys` (новые ключи в обеих темах), `colors.lightThemeBrushes` (`#FF995F00` и `#FF6A3FB0`), `colors.autofitMinWidth` (`MinWidth="130"` и отсутствие `Width="130"`).

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_display_data_marks.ps1'`
Expected: `HARNESS_FAIL` > 0, перечисленные проверки `FAIL`.

- [ ] **Step 2: Создать `SchemeIconBrushConverter.cs`**

`public sealed class SchemeIconBrushConverter : IValueConverter` в namespace `MonitorPresets`. `Convert` приводит `value` к `MarkedName`; для `null` или `NameKind.None` возвращает кисть `ApplyIconGlyph` через `Application.Current.TryFindResource`. Если `HasBrightness` и `HasDimming` оба — возвращает кэшированную `LinearGradientBrush` из кистей `SchemeDataSunBrush`/`SchemeDataMoonBrush` с остановками `0, 0.5, 0.5, 1` и `StartPoint(0,0.5)`/`EndPoint(1,0.5)`. Если только один флаг — возвращает соответствующую кисть. `ConvertBack` возвращает `null`. Кисти заморозить `Freeze()`.

- [ ] **Step 3: Добавить кисти и ресурс в XAML**

В `Dark.xaml`: `SchemeDataSunBrush` = `#FFFFD35C`, `SchemeDataMoonBrush` = `#FFC9AEFF`. В `Light.xaml`: `#FF995F00`, `#FF6A3FB0`. В `MainWindow.xaml` в `Window.Resources` добавить `<local:SchemeIconBrushConverter x:Key="SchemeIconBrush"/>`. В ItemTemplate `SchemePicker` у `Path` иконки заменить `Stroke` на `{Binding Converter={StaticResource SchemeIconBrush}}`, убрать `Visibility` с `MarksVisible` и удалить весь `StackPanel` с `SunMarkGeometry`/`MoonMarkGeometry`.

- [ ] **Step 4: Run harness to GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_display_data_marks.ps1'`
Expected: `HARNESS_FAIL=0`, все `colors.*` = `PASS`.

- [ ] **Step 5: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0`.

- [ ] **Step 6: Commit**

```bash
git add Desktop Schematics/SchemeIconBrushConverter.cs Desktop Schematics/Themes/Dark.xaml Desktop Schematics/Themes/Light.xaml Desktop Schematics/MainWindow.xaml tests/verify_scheme_display_data_marks.ps1 tests/run_verify_all.ps1
git commit -m "feat: color scheme icon by saved display data"
```

### Task 2: Автоподгон ширины `SchemePicker`

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:513` (`Width="130"` → `MinWidth="130" MaxWidth="360"`)
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:280-296` (вызов `UpdateSchemePickerWidth()` в `RefreshSchemePicker()`)
- Test: тот же `tests/verify_scheme_display_data_marks.ps1`

**Interfaces:**
- Consumes: `SchemePicker.Items` (`MarkedName`), `FormattedText`, шрифт `SchemePicker`.
- Produces: `void UpdateSchemePickerWidth()` — задаёт `SchemePicker.Width` в диапазоне `[130, 360]` по самому длинному имени.

- [ ] **Step 1: RED-проверка автоподгона**

Добавить в харнес проверки `colors.autofitHelper` (`void UpdateSchemePickerWidth()`), `colors.autofitCall` (`UpdateSchemePickerWidth();` внутри `RefreshSchemePicker`), `colors.minWidth`.
Run: тот же харнес. Expected: новые проверки `FAIL`.

- [ ] **Step 2: Реализовать `UpdateSchemePickerWidth()`**

В `MainWindow.Scheme.cs` рядом с `RefreshSchemePicker()`: для каждого `MarkedName` в `SchemePicker.Items` считать `FormattedText` с `SchemePicker.FontFamily/FontStyle/FontWeight/FontStretch/FontSize`, `FlowDirection.LeftToRight`, `CultureInfo.CurrentCulture`; `w = Math.Max(130, ft.Width + 60)`; `SchemePicker.Width = Math.Min(w, 360)`. Вызвать в конце `RefreshSchemePicker()` после выставления `SelectedItem`.

- [ ] **Step 3: GREEN**

Run: тот же харнес. Expected: `HARNESS_FAIL=0`.

- [ ] **Step 4: Commit**

```bash
git add Desktop Schematics/MainWindow.xaml Desktop Schematics/MainWindow.Scheme.cs tests/verify_scheme_display_data_marks.ps1
git commit -m "feat: autofit scheme picker width for long names"
```

### Task 3: Релиз `0.0.17.21b`

**Files:**
- Modify: `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/ROADMAP.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `docs/superpowers/specs/2026-11-29-scheme-icon-data-colors-design.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`
- Produce: `Desktop Schematics\bin\Desktop Schematics.exe`, `installer\Output\DS_0.0.17.21b_setup.exe`, Граф, коммит.

**Interfaces:**
- Consumes: предыдущие задачи.
- Produces: задеплоенное приложение v0.0.17.21b.

- [ ] **Step 1: Поднять версию**

Заменить `0.0.17.20` → `0.0.17.21` в перечисленных файлах (не трогать исторические планы/макеты и `graphify-out`). Run: `build\set_version.ps1`. Expected: `VERSION=0.0.17.21b`, `ASSEMBLY=0.0.17.21`.

- [ ] **Step 2: Сборка и деплой**

Run: `build\build_task12.ps1`, затем `build\deploy_restart.ps1`.
Expected: `MSBUILD_EXIT=0`, `hash match: True`, заголовок `Desktop Schematics v0.0.17.21b`.

- [ ] **Step 3: Установщик**

Run: `build\build_installer.ps1`. Expected: `SETUP_EXIT=0`, `SETUP_NAME=DS_0.0.17.21b_setup.exe`.

- [ ] **Step 4: Полный прогон харнесов**

Run: `tests\run_verify_all.ps1`. Expected: `HARNESS_FAIL=2`, `FILES=19`, `SETUP_NAME=DS_0.0.17.21b_setup.exe`, красные только `verify_presets_unchanged.ps1` и `verify_userdata_folder.ps1` по внешним `userdata`.

- [ ] **Step 5: Граф**

Run: uv-tool `python.exe graphify-local\run.py update '<root>' --force`. Expected: `GRAPH_EXIT=0`, новый штамп в `graphify-out\graph_source_hash.txt`; служебные файлы удалить через `[System.IO.File]::Delete`.

- [ ] **Step 6: Commit**

```bash
git commit -m "release: 0.0.17.21b - color scheme icon by saved data"
```

### Task 4: GUI-проверка `GUI 5`

**Files:**
- Леджер: `.superpowers\sdd\2026-11-29-scheme-display-data-save\progress.md`

**Interfaces:**
- Consumes: задеплоенное приложение v0.0.17.21b.
- Produces: сведённая таблица 5 проверок и решение о принятии.

- [ ] **Step 1: Подготовить сценарий**

В popup «Схема расположения» должна быть временная схема с `brightness`/`dimming` и длинным именем; существующие 3 схемы не трогать. Снять скриншоты через PowerShell + `System.Drawing` + `GetWindowRect`.

- [ ] **Step 2: Запустить ровно 5 субагентов**

Каждый: `skill impeccable`, Operate, только скриншоты, без браузерного детектора, без нажатия «Применить» и без изменения данных. Области: визуальная точность, содержимое/цвета, доступность и контраст, сверка код↔экран, граничные случаи.

- [ ] **Step 3: Свести отчёты**

Записать findings P0–P3 в леджер; если P1 — зафиксировать и вернуться к исправлению; если чисто — удалить временную схему через `[System.IO.File]::Delete`, восстановить picker и завершить задачу.
