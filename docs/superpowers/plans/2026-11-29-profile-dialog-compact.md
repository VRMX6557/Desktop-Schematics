# Компактный диалог «Профиль» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Убрать чекбоксы из диалога «Профиль», сделать окно компактнее и определять активную категорию выбором в ComboBox.

**Architecture:** Изменения только в `ProfileDialog.xaml(.cs)`; состояние Apply вычисляется из выбранного Tag. Статический PowerShell-харнес проверяет разметку и код по образцу существующих харнесов проекта, затем TDD-правки XAML и кода.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild; PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-dialog-compact-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; без синтаксиса C# 6+.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`.
- Харнесы `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`.
- Успех: `MSBUILD_EXIT=0`, `HARNESS_FAIL=0`, `PRESETS_IDENTICAL=True` (кроме чужих userdata).
- GUI-проверка только по разрешению и с навыком `impeccable`.
- Не трогать `userdata\`, `app.*.json`.

## Review Focus

- Пустой список раскладок: первый пункт-категория должен оставаться и давать `None`.
- Редактирование профиля с выключенной категорией: должен выбираться первый пункт, а не старое имя.
- Редактирование с включённой категорией: должен выбираться реальный пункт.
- Sun/moon: состояние пишется в `ApplyBrightness/ApplyDimming`, а не в `Apply*`.
- Тема: цвет первого пункта берётся из `FgDim`, без жёсткого hex.

---

### Task 1: RED-харнес компактного диалога

**Files:**
- Create: `tests\verify_profile_dialog_compact.ps1`
- Modify: `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: нет.
- Produces: `tests\verify_profile_dialog_compact.ps1` с проверками `pd.*`; харнес включён в агрегатор.

- [ ] **Step 1: Write the failing test**

Создать ASCII-only харнес с `Src`, `U`, `Check`, `Finalize`. Проверки:
`pd.noCheckBoxes` — в XAML нет `ApplySchemeCheck`, `ApplyIconsCheck`, `ApplyWindowsCheck`;
`pd.windowWidth` — `Title="Профиль" Height="230" Width="500"`;
`pd.hintText` — `Text="Выберите раскладку"`;
`pd.nameBox` — `x:Name="NameBox" Width="300"`;
`pd.columnRatios` — три `ColumnDefinition` с `Width="1.15*"`, `"1*"`, `"1*"`;
`pd.sunMoonBeforeScheme` — в XAML `ApplyBrightnessIcon`, `ApplyDimmingIcon`, `SchemeList` идут в этом порядке;
`pd.fillSignature` — `static void Fill(ComboBox box, NameKind kind, IEnumerable<string> names, string selected, string category)`;
`pd.categoryFirst` — `Content = category` и `Tag = ProfileStore.None`;
`pd.applyFromPick` — в `OkButton_Click` `ApplyScheme = Pick(SchemeList) != ProfileStore.None`;
`pd.editingFlags` — в конструкторе `editing.applyScheme ? editing.scheme : ProfileStore.None`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'`
Expected: FAIL по большинству `pd.*`, `HARNESS_FAIL=1`.

- [ ] **Step 3: Add the harness to `tests\run_verify_all.ps1`**

Добавить имя харнеса в список рядом с остальными `verify_*`.

- [ ] **Step 4: Verify the harness is red in the aggregator**

Run: `tests\run_verify_all.ps1`
Expected: новый харнес FAIL, остальные проверки без новых провалов (кроме известных userdata).

- [ ] **Step 5: Commit**

`git add tests\verify_profile_dialog_compact.ps1 tests\run_verify_all.ps1` → коммит `RED profile dialog compact harness`.

---

### Task 2: GREEN — XAML диалога

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml`

**Interfaces:**
- Consumes: проверки `pd.*` из Task 1.
- Produces: XAML без чекбоксов, с шириной 500 и пропорциональными колонками.

- [ ] **Step 1: Rewrite layout**

Изменить `Width` на 500, подсказку на `Выберите раскладку`, `NameBox Width="300"`, отступы строк 12/16/16, три колонки с ширинами `1.15*`, `1*`, `1*`. В колонке 0 — `StackPanel Orientation="Horizontal"` с `ApplyBrightnessIcon`, `ApplyDimmingIcon`, `SchemeList` (порядок важен). Удалить все три `CheckBox`.

- [ ] **Step 2: Run the harness**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'`
Expected: XAML-проверки PASS; code-проверки ещё FAIL.

- [ ] **Step 3: Commit**

`git add Desktop Schematics\ProfileDialog.xaml` → коммит `GREEN profile dialog compact layout`.

---

### Task 3: GREEN — код диалога

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml.cs`

**Interfaces:**
- Consumes: XAML из Task 2; `ProfileStore.None`, `MarkVisual.Label`.
- Produces: `Result.Apply*` из выбранного пункта; редактирование восстанавливает состояние.

- [ ] **Step 1: Change `Fill` signature and first item**

`Fill(..., string category)` добавляет первый `ComboBoxItem` с `Content = category`, `Tag = ProfileStore.None`, `Foreground = {DynamicResource FgDim}` без иконки. Вызовы передают `Схема`, `Значки`, `Окна`.

- [ ] **Step 2: Restore editing state via flags**

В конструкторе выбрать `editing.applyX ? editing.x : ProfileStore.None` для каждой категории; sun/moon по-прежнему из `editing.ApplyBrightness/ApplyDimming`.

- [ ] **Step 3: Derive Apply flags in `OkButton_Click`**

`ApplyScheme = Pick(SchemeList) != ProfileStore.None`, и т.д.; убрать обращения к чекбоксам.

- [ ] **Step 4: Run the harness**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'`
Expected: все `pd.*` PASS, `HARNESS_FAIL=0`.

- [ ] **Step 5: Commit**

`git add Desktop Schematics\ProfileDialog.xaml.cs` → коммит `GREEN profile dialog compact logic`.

---

### Task 4: Verification, GUI review and release

**Files:**
- Modify: `build\version.txt`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `Desktop Schematics\AssemblyInfo.cs`, spec `2026-11-21-data-policy-and-release.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`

**Interfaces:**
- Consumes: GREEN-код Tasks 2–3.
- Produces: собранный/deployed exe, установщик 0.0.17.19b, скриншоты для пяти субагентов.

- [ ] **Step 1: Build**

Run: `build\build_task12.ps1`
Expected: `MSBUILD_EXIT=0`.

- [ ] **Step 2: Full harness suite**

Run: `tests\run_verify_all.ps1`
Expected: `HARNESS_FAIL=0` либо только известные провалы по чужим userdata; все `pd.*` PASS.

- [ ] **Step 3: Bump version to 0.0.17.19b**

Заменить `0.0.17.14` → `0.0.17.19` в указанных файлах, запустить `build\set_version.ps1`, пересобрать exe, затем `build\deploy_restart.ps1`, затем `build\build_installer.ps1`.
Expected: `hash match: True`, `SETUP_NAME=DS_0.0.17.19b_setup.exe`.

- [ ] **Step 4: GUI check**

С разрешения пользователя открыть диалог «Профиль», проверить вид и состояние с навыком `impeccable`; сохранить скриншоты в `docs\superpowers\mockups\`.

- [ ] **Step 5: Five-subagent screenshot review**

Передать скриншоты пяти субагентам (`general`) с просьбой проверить компактность, выравнивание, читаемость и соответствие макету; свести замечания и исправить Critical/Important.

- [ ] **Step 6: Graph and commit**

Пересобрать граф через uv-tool python, записать `graph_source_hash.txt`, удалить служебные файлы через `[System.IO.File]::Delete`, прогнать suite, закоммитить только свои файлы.
