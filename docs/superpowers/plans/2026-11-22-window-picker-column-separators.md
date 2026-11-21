# Разграничители колонок в «Выборе окон» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить тонкие вертикальные линии между колонками диалога «Выбор окон», не меняя выбор и ширины колонок.

**Architecture:** В `WindowPickerDialog.xaml` добавляются линии в шапке и отдельный прозрачный слой поверх `ListBox` с `IsHitTestVisible="False"`. Слой использует те же `SharedSizeGroup`, что и шапка/строки, поэтому линии совпадают с колонками и не прокручиваются.

**Tech Stack:** WPF / XAML, C# 5 / .NET Framework 4.8; PowerShell-харнессы.

**Spec:** `docs/superpowers/specs/2026-11-22-window-picker-column-separators-design.md`

## Global Constraints

- Ответы и UI — только на русском.
- `.ps1` — чистый ASCII, без `Format-Table`; русские строки — через `U()`.
- Ширины колонок, порядок пунктов, выбор окон и локализация не меняются.
- `presets/` (13 файлов), `app.settings.json`, `app.events.json` не трогать.
- GUI визуально не проверять; пользователь подтверждает сам.
- После крупных изменений/исправлений самостоятельно сделать деплой, пересобрать Граф и коммит.

## Review Focus

- Линии не должны перехватывать клики по чекбоксам и выделению — `IsHitTestVisible="False"`.
- Линии должны совпадать с колонками и не смещаться при прокрутке — те же `SharedSizeGroup`, слой поверх списка.
- Отступ под вертикальный скроллбар сохраняется — `Margin="0,0,17,0"` в слое и шапке.
- Цвет линий берётся из темы — `BorderCol`.
- Логика кнопок и выбор окон не меняются — харнесс сверяет, что обработчики остались.

---

### Task 1: RED-харнесс разграничителей

**Files:**
- Create: `tests/verify_window_picker_separators.ps1`
- Modify: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: `Desktop Schematics/WindowPickerDialog.xaml`
- Produces: `SEPARATORS_FAIL`, exit code; регистрация в агрегаторе перед `verify_cleanup.ps1`.

- [ ] **Step 1: Создать харнесс с проверками**
  - `$xaml` читает `WindowPickerDialog.xaml`.
  - Извлечь шапку по regex `<Grid Grid\.Row="2"[\s\S]*?</Grid>` → `$header`.
  - Извлечь слой по regex `<Grid IsHitTestVisible="False"[\s\S]*?</Grid>` → `$overlay`.
  - Проверки (8): `sep.header.borders` (в `$header` минимум 2 `Border`), `sep.header.color` (`BorderCol`), `sep.overlay.present`, `sep.overlay.hitTestFalse`, `sep.overlay.columns` (все четыре `SharedSizeGroup`), `sep.overlay.borders` (минимум 2 `Border`), `sep.overlay.scrollbarMargin` (`Margin="0,0,17,0"`), `sep.listbox.handlers` (`WindowList_SelectionChanged` и `RowCheck_Click` остались).
  - Финал: `SEPARATORS_FAIL=$script:fail`, `exit $script:fail`.

- [ ] **Step 2: Зарегистрировать в агрегаторе**
  - Добавить `'verify_window_picker_separators.ps1',` после `'verify_scheme_preset_suppression.ps1',`.

- [ ] **Step 3: RED-прогон**
  - Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_window_picker_separators.ps1'`
  - Expected: FAIL, `SEPARATORS_FAIL=8`, exit 8.

### Task 2: GREEN — XAML

**Files:**
- Modify: `Desktop Schematics/WindowPickerDialog.xaml`

**Interfaces:**
- Consumes: проверки Task 1.
- Produces: линии в шапке и слое поверх списка.

- [ ] **Step 1: Добавить линии в шапку**
  - В `Grid Grid.Row="2"` после `TextBlock`-ов добавить два `Border` в `Grid.Column="1"` и `Grid.Column="2"`: `Width="1"`, `HorizontalAlignment="Right"`, `VerticalAlignment="Stretch"`, `BorderBrush="{DynamicResource BorderCol}"`, `BorderThickness="1,0,0,0"`.

- [ ] **Step 2: Обернуть ListBox и добавить слой**
  - `ListBox x:Name="WindowList"` поместить внутрь `<Grid Grid.Row="3">` как первого ребёнка.
  - Вторым ребёнком добавить `<Grid IsHitTestVisible="False" Margin="0,0,17,0">` с четырьмя `ColumnDefinition` и теми же `SharedSizeGroup`, что у списка (`ProcCheck`, `ProcCol`, `TitleCol`, `MonCol`), и двумя `Border` между колонками 1|2 и 2|3 с теми же параметрами, что в шапке.

- [ ] **Step 3: GREEN-прогон**
  - Run: тот же харнесс.
  - Expected: 8 PASS, `SEPARATORS_FAIL=0`, exit 0.

- [ ] **Step 4: Сборка**
  - Run: `build\build_task12.ps1`
  - Expected: `MSBUILD_EXIT=0`.

### Task 3: проверки, деплой, Граф, коммит

**Files:**
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\progress.md`

- [ ] **Step 1: Полный прогон**
  - Run: `tests\run_verify_all.ps1`
  - Expected: `HARNESS_FAIL=0`, `SEPARATORS_FAIL=0`, `SCHEME_PRESET_FAIL=0`, `CONTACT_FAIL=0`, `BACKGROUND_FAIL=0`, `LAYOUTS_FAIL=0`, `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 2: ASCII-проверка**
  - Проверить новый харнесс: NON_ASCII=0.

- [ ] **Step 3: Деплой**
  - Run: `build\deploy_restart.ps1`
  - Expected: `hash match: True`, заголовок «Desktop Schematics - 0.0.5 beta».

- [ ] **Step 4: Граф и коммит**
  - Пересобрать Граф через `(uv tool dir)\graphifyy\Scripts\python.exe`, удалить служебные файлы.
  - Прогнать `verify_graph_extractor.ps1` и `run_verify_all.ps1`.
  - `git add -A` (проверить, что пользовательские данные не отслеживаются) и один коммит со всеми накопленными правками.
  - Обновить леджер.
