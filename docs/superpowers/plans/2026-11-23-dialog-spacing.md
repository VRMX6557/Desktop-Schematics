# Dialog Spacing Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сжать зазор между списками «Схема / Значки / Окна» до 12 px, сузить диалоги «Горячая клавиша» и «Событие» до 518 px с симметричными полями 22 px и сделать вертикальный отступ под строкой «Режим» равным нижнему отступу подписей — 4 px.

**Architecture:** Правки только в XAML двух диалогов и в PowerShell-харнесах. Внутренний `Grid` `SeparatePanel` переходит с трёх равных звёздочных колонок на фиксированные `150 / 12 / 150 / 12 / 150`; подписи и комбобоксы занимают колонки 0, 2 и 4. Ширина `Window` меняется с 600 на 518.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-dialog-spacing-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; синтаксис C# 6+ запрещён.
- Ответы и UI — только на русском; `.ps1` — ASCII-only, русские строки через `U()`, без `Format-Table`.
- Не трогать `presets\`, `app.*.json`, `windows\`, `events\`, `hotkeys\`; формат данных не менять.
- GUI-проверка только после отдельного разрешения пользователя.
- Релиз: `0.0.12.6b`, `ASSEMBLY=0.0.12.6`, установщик `DS_0.0.12.6b_setup.exe`.
- Граф пересчитывать последним после всех правок `.cs`/`.ps1`/`.md`/`.iss`/`.txt`.
- Долгая память `mem` недоступна: правила в `AGENTS.md`.

## Review Focus

- Ширина окна 518 px должна сохранить симметрию полей: `2×22 + 3×150 + 2×12 = 518` — проверки `ui.hotkeySpacing` и `ui.eventSpacing`.
- Комбобоксы обязаны оставаться прижатыми к левому краю своих колонок (`HorizontalAlignment="Left"`) — существующие проверки `ui.hotkeyComboLeft` и `ui.eventComboLeft` должны остаться зелёными.
- Старый харнес закрепляет `Width="600"`; после сужения окна он упадёт — правка `verify_window_dialogs.ps1` в Task 1.
- Вертикальный отступ 4 px должен появиться в обоих диалогах одинаково и равняться нижнему отступу подписей — проверки `ui.hotkeyVerticalGap` и `ui.eventVerticalGap` в Task 2.
- Другие редакторы события («Монитор», «Процесс», голосовая команда) имеют фиксированную ширину до 320 px и должны помещаться в 518 px — GUI-проверка по заданным типам события после сборки.

---

### Task 1: Харнесы (RED)

**Files:**
- Modify: `tests/verify_ui_design_fixes.ps1`
- Modify: `tests/verify_window_dialogs.ps1`

**Interfaces:**
- Consumes: текущие XAML `HotkeyDialog.xaml` и `EventDialog.xaml`.
- Produces: проверки `ui.hotkeySpacing` и `ui.eventSpacing`, которые Task 2 переводит в GREEN.

- [x] **Step 1: Добавить проверки зазоров**

В `tests/verify_ui_design_fixes.ps1` добавить две проверки. Для каждого диалога взять срез `SeparatePanel` (от `x:Name="SeparatePanel"` до `x:Name="ProfilePanel"`) и требовать:
  - `Width="518" SizeToContent="Height"` в шапке окна;
  - ровно три `<ColumnDefinition Width="150"/>` и два `<ColumnDefinition Width="12"/>` в срезе;
  - подписи и комбобоксы `PresetCombo`, `IconCombo`, `WindowCombo` имеют `Grid.Column="0"`, `"2"`, `"4"` соответственно.

Имена проверок: `ui.hotkeySpacing`, `ui.eventSpacing`. Русские строки не использовать.

- [x] **Step 2: Обновить старый харнес ширины**

В `tests/verify_window_dialogs.ps1` заменить ожидания `Width="600"` на `Width="518"` в проверках `event.width600` и `hotkey.width600`, переименовав их в `event.width518` и `hotkey.width518`

- [x] **Step 3: RED-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`  
Expected: `EXIT=1`, FAIL `ui.hotkeySpacing`, `ui.eventSpacing`; остальные 11 проверок PASS.

- [x] **Step 4: Коммит RED**

`git commit -m "Test: dialog spacing harness (RED)."`

---

### Task 2: XAML и GREEN

**Files:**
- Modify: `Desktop Schematics/HotkeyDialog.xaml:6,47,48-67`
- Modify: `Desktop Schematics/EventDialog.xaml:6,151,152-171`
- Modify: `tests/verify_ui_design_fixes.ps1` (vertical-gap checks)

**Interfaces:**
- Consumes: проверки из Task 1.
- Produces: XAML, удовлетворяющий `ui.hotkeySpacing`, `ui.eventSpacing`, `ui.hotkeyVerticalGap`, `ui.eventVerticalGap`, при сохранении `ui.hotkeyComboLeft` / `ui.eventComboLeft`.

- [x] **Step 1: Сузить окна**

В обоих файлах заменить `Width="600" SizeToContent="Height"` на `Width="518" SizeToContent="Height"`.

- [x] **Step 2: Перестроить колонки SeparatePanel**

В обоих файлах заменить три `<ColumnDefinition Width="*"/>` во внутреннем `Grid` `SeparatePanel` на последовательность `150 / 12 / 150 / 12 / 150`. У трёх `Label` и трёх `ComboBox` выставить `Grid.Column="0"`, `"2"`, `"4"` соответственно. `Width="150"` и `HorizontalAlignment="Left"` у комбобоксов сохранить.

- [x] **Step 3: RED-проверки вертикального отступа**

В `tests/verify_ui_design_fixes.ps1` проверить `ui.hotkeyVerticalGap` и `ui.eventVerticalGap`: opening tag `x:Name="SeparatePanel"` содержит `Margin="0,4,0,0"`.  
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`  
Expected: `EXIT=1`, FAIL только две проверки, пока в XAML остаётся `0,8,0,0`; остальные 13 PASS.

Ruling: пользователь сначала утвердил 8 px по макету `dialog-vertical-gap-v1.png`, затем уточнил: верхний отступ подписей должен равняться их нижнему отступу до комбобоксов (`Margin="0,0,6,4"` у `Label`), то есть 4 px. Значение 8 px заменено на 4 px по макету `dialog-vertical-gap-4px.png`/скриншоту `dialog-vertical-gap-4px.png`; горизонтальный зазор 12 px и ширина 518 px не меняются.

- [x] **Step 4: Добавить вертикальный отступ**

В обоих диалогах у `StackPanel x:Name="SeparatePanel"` заменить `Margin="0,8,0,0"` на `Margin="0,4,0,0"`.

- [x] **Step 5: GREEN-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`  
Expected: 15 проверок PASS, `EXIT=0`.

- [x] **Step 6: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`  
Expected: `MSBUILD_EXIT=0`, только штатные предупреждения.

- [x] **Step 7: Коммит**

`git commit -m "UI: tighten dialog spacing to 12px, width 518, vertical gap 4px."`

---

### Task 3: Релиз 0.0.12.6b

**Files:**
- Modify: `build/version.txt`, `build/set_version.ps1` (через вызов), `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `CHANGELOG.md`, `docs/superpowers/HANDOFF.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`

**Interfaces:**
- Consumes: зелёный харнес и сборка из Task 2.
- Produces: установщик `DS_0.0.12.6b_setup.exe`, обновлённый Граф, чистый полный прогон.

- [x] **Step 1: Поднять версию**

Заменить `0.0.12.5` → `0.0.12.6` во всех перечисленных файлах (четвёртый компонент), дата релиза `23.11.2026`, запустить `build\set_version.ps1`. Expected: `VERSION=0.0.12.6b`, `ASSEMBLY=0.0.12.6`. Ранее собранные артефакты `0.0.12.5b` не коммитить — они содержат отступ 8 px.

- [x] **Step 2: Сборка, деплой, установщик**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.12.6b_setup.exe`. Подставить реальные SHA256 в `HANDOFF.md` вместо старых.

- [x] **Step 3: Граф и полный прогон**

Пересобрать Граф через uv-tool python, удалить служебные файлы через .NET Delete, записать новый хеш в `graphify-out\graph_source_hash.txt`. Затем `tests\run_verify_all.ps1`.  
Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12.6b_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`, `graph.fresh` PASS, `artifact.hashMatch` PASS.

- [x] **Step 4: GUI-проверка и коммит**

После отдельного разрешения пользователя открыть оба диалога и подтвердить зазор 12 px, симметричные поля и верхний отступ 4 px, равный нижнему. Затем `git commit -m "UI: dialog spacing release 0.0.12.6b."`
