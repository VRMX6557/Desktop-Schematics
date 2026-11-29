# Иконки служебных пунктов пикера — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** В пикере «Схема расположения» пустой пункт показывает серую иконку схемы без текста, «Создать» — значок «+»; внутренняя логика имён `-` и `PickerCreateText` не меняется.

**Architecture:** Два новых значения `NameKind` (`NoScheme`, `CreateScheme`) в конце enum; `MarkIconConverter` отдаёт геометрии, `SchemeIconBrushConverter` — кисти из тем; `DataTrigger` в `ItemTemplate` скрывает текст только у `NoScheme`. Существующие ветви для схем не трогаются.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, харнесы PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-picker-service-icons-design.md`; макет `docs/prototypes/empty-scheme-icon-mockup.png` одобрен пользователем.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; синтаксис C# 6+ запрещён.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`.
- Харнесы в `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`; успех = `HARNESS_FAIL=0` для целевых харнесов.
- Не трогать `userdata\`, `app.*.json`, `events\`, `hotkeys\`; не нажимать «Применить».
- Версия: `build\version.txt` → `build\set_version.ps1` → `.iss`, README, spec-док `2026-11-21-data-policy-and-release.md`, ожидания `verify_app_version.ps1` / `verify_installer.ps1`; название установщика `DS_<VERSION><SUFFIX>_setup.exe`.
- Релиз только после зелёных харнесов и `MSBUILD_EXIT=0`; деплой `build\deploy_restart.ps1` — успех `hash match: True`.
- GUI-проверка только по явной команде `GUI 5`: ровно 5 субагентов, `impeccable` в Operate, только скриншоты/код.

## Review Focus

- Внутреннее имя `-` у пустого пункта: выбор, сброс и проверки при сохранении обязаны работать как раньше — тест `service.emptyNameKept` в Task 2.
- Пункт «Создать» остаётся доступным по `PickerCreateText` — тест `service.createNameKept` в Task 2.
- Обе темы содержат новые кисти с заданными цветами — тесты `service.darkBrushes`, `service.lightBrushes` в Task 1.
- Окраска существующих схем не меняется — тест `service.oldBranchesKept` в Task 1.
- Автоподгон ширины и existing-ветки конвертера не ломаются — тест `service.autofitKept` в Task 2.

---

### Task 1: Типы, геометрия, кисти и конвертеры

**Files:**
- Modify: `Desktop Schematics/Settings.cs:209-216`
- Modify: `Desktop Schematics/Themes/Common.xaml:13-20`
- Modify: `Desktop Schematics/Themes/Dark.xaml:43-45`, `Desktop Schematics/Themes/Light.xaml:43-45`
- Modify: `Desktop Schematics/MarkIconConverter.cs:38-46`
- Modify: `Desktop Schematics/SchemeIconBrushConverter.cs:22-39`
- Test: `tests/verify_scheme_picker_service_icons.ps1` (создать)

**Interfaces:**
- Consumes: `NameKind` (`Settings.cs`), `MarkedName.Kind/HasBrightness/HasDimming`, ресурсы тем.
- Produces: `NameKind.NoScheme`, `NameKind.CreateScheme`, `CreateMarkGeometry`, `EmptySchemeIconBrush`, `CreateSchemeIconBrush`; конвертеры возвращают геометрию/кисть для этих двух типов.

- [ ] **Step 1: Write the failing test**

Создать `tests/verify_scheme_picker_service_icons.ps1` по образцу `verify_scheme_picker_autofit.ps1` (ASCII, `. Verify-Lib.ps1`, `Check`, `Write-Output 'HARNESS_FAIL=' + $fail`, `Finalize`). Проверки:
`service.enumNoScheme`, `service.enumCreateScheme` (`Settings.cs`), `service.geometryCreate` (`Common.xaml` содержит `CreateMarkGeometry` и `M6,1 L6,11 M1,6 L11,6`), `service.darkBrushes` / `service.lightBrushes` (ключи и точные цвета из spec), `service.markNoScheme`, `service.markCreate` (`MarkIconConverter.cs`), `service.brushNoScheme`, `service.brushCreate`, `service.oldBranchesKept` (ветви `SchemeDataSunBrush`/`SchemeDataMoonBrush` на месте), `service.noneStillNull` (`NameKind.None → null`).

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker_service_icons.ps1'`  
Expected: `HARNESS_FAIL>0`, падают только `service.*`.

- [ ] **Step 3: Implement the types, geometry, brushes and converters**

В `NameKind` добавить `NoScheme, CreateScheme` в конец. В `Common.xaml` добавить `CreateMarkGeometry` с figures из spec. В обе темы добавить `EmptySchemeIconBrush` и `CreateSchemeIconBrush` с цветами из spec. В `MarkVisual.GeometryOf` добавить два `case`: `NoScheme → SchemeMarkGeometry`, `CreateScheme → CreateMarkGeometry`. В `SchemeIconBrushConverter.Convert` добавить два `if` сразу после проверки `NameKind.None`.

- [ ] **Step 4: Run test to verify it passes**

Run: та же команда. Expected: `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

`git add` изменённые файлы + харнес; `git commit -m "feat: service icons for scheme picker"`.

---

### Task 2: Подключение пунктов и сокрытие текста

**Files:**
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:285-289`
- Modify: `Desktop Schematics/MainWindow.xaml:519-529`
- Modify: `tests/run_verify_all.ps1` (добавить имя нового харнеса после `verify_scheme_picker_autofit.ps1`)

**Interfaces:**
- Consumes: `NameKind.NoScheme`, `NameKind.CreateScheme` из Task 1; `PickerCreateText`, `SchemePicker.Items`.
- Produces: пикер с серой иконкой пустого пункта и плюсом у «Создать».

- [ ] **Step 1: Write the failing test**

Дополнить `tests/verify_scheme_picker_service_icons.ps1` проверками: `service.emptyNameKept` (`new MarkedName(NameKind.NoScheme, "-")`), `service.createNameKept` (`new MarkedName(NameKind.CreateScheme, PickerCreateText)`), `service.textBindingKept` (`<TextBlock Text="{Binding Text}"/>`), `service.textHiddenForEmpty` (`DataTrigger Binding="{Binding Kind}" Value="{x:Static local:NameKind.NoScheme}"` и `Visibility`=`Collapsed` в пределах `ItemTemplate`), `service.autofitKept` (`MinWidth="130"`, `MaxWidth="360"`, `UpdateSchemePickerWidth();` в `RefreshSchemePicker`).

- [ ] **Step 2: Run test to verify it fails**

Run: та же команда. Expected: `HARNESS_FAIL>0`, падают только новые `service.*`.

- [ ] **Step 3: Wire the picker items**

В `RefreshSchemePicker()` заменить `NameKind.None` на новые значения в двух `SchemePicker.Items.Add(...)`. В `ItemTemplate` добавить inline-Style для `TextBlock` с `DataTrigger` по `Kind == NameKind.NoScheme`, setting `Visibility=Collapsed`; сам `TextBlock Text="{Binding Text}"` оставить.

- [ ] **Step 4: Run test to verify it passes и собрать проект**

Run: харнес + `build\build_task12.ps1`. Expected: `HARNESS_FAIL=0`, `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).

- [ ] **Step 5: Commit**

`git add` изменённые файлы, харнес и агрегатор; `git commit -m "feat: wire service icons in scheme picker"`.

---

### Task 3: Релиз 0.0.17.23b и GUI 5

**Files:**
- Modify: `build/version.txt`, `build/set_version.ps1` (iza), `Desktop Schematics/AssemblyInfo.cs`, `installer/*.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `docs/superpowers/HANDOFF.md`, `docs/ROADMAP.md` (если есть упоминание версии)

**Interfaces:**
- Consumes: зелёные харнесы Tasks 1–2, `MSBUILD_EXIT=0`.
- Produces: `Desktop Schematics.exe`, `installer\Output\DS_0.0.17.23b_setup.exe`, свежий Граф, коммит, 5 GUI-отчётов.

- [ ] **Step 1: Bump version**

`build\set_version.ps1` с `VERSION=0.0.17.23b`, `ASSEMBLY=0.0.17.23`; обновить все ожидания версии в харнесах/документах.

- [ ] **Step 2: Build, installer, deploy, graph**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\build_installer.ps1` → `SETUP_EXIT=0`; `tests\run_verify_all.ps1` → целевые харнесы FAIL=0 (external-userdata reds допустимы); `build\deploy_restart.ps1` → `hash match: True`; граф через uv-tool `update --force`, служебные файлы удалить через `[System.IO.File]::Delete`.

- [ ] **Step 3: Commit release**

Коммит без userdata/бинарников third-party; леджер в `.superpowers\sdd\...` обновить.

- [ ] **Step 4: GUI 5**

Ровно 5 субагентов с `impeccable` в Operate, только скриншоты/код, без «Применить» и без изменения данных. Свести отчёты, временные схемы удалить.

- [ ] **Step 5: Final review**

`git diff --stat` от базы, проверить `FORBIDDEN_CHANGED=0`; не начинать пункты 2 и 3 исходной задачи до принятия пользователем.
