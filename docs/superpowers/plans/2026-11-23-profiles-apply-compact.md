# Profiles Compact Apply Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task.

**Goal:** Сделать кнопку «Применить» в «Профилях» шириной 100 px и центрировать чекбоксы в оставшемся пространстве панели.

**Architecture:** Замена `DockPanel` в панели «Применить» на `Grid` с колонками `100` и `*`; кнопка фиксированной ширины слева, чекбоксы по центру второй колонки.

**Tech Stack:** WPF/XAML, C# 5, .NET Framework 4.8, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-profiles-apply-compact-design.md`.

## Global Constraints
- Версия релиза: `0.0.12.11b`, `ASSEMBLY=0.0.12.11`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`.
- Не трогать `presets\`, пользовательские данные, кнопку «Применить» не нажимать при GUI.
- Релиз: Rebuild → deploy → installer → Graph → полный прогон → GUI по разрешению → коммит.

---

### Task 1: RED-харнес компактной панели

**Files:**
- Modify: `tests/verify_ui_design_fixes.ps1`
- Test: `tests/verify_ui_design_fixes.ps1`

- [x] **Step 1: Добавить проверку `ui.applyCompact`**

Проверять в блоке «Применить» вкладки «Профили»: `<Grid>` с `ColumnDefinition Width="100"`, `HorizontalAlignment="Center"` у чекбоксов; у тега `BtnProfileApply` — `Width="100"` и отсутствие `HorizontalAlignment="Stretch"`.

- [x] **Step 2: Запустить харнес и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`
Expected: `FAIL ui.applyCompact`, EXIT=1.

- [x] **Step 3: Закоммитить RED**

`git commit -m "Test: compact Profiles Apply harness (RED)."`

### Task 2: GREEN — правка XAML

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml`

- [x] **Step 1: Заменить `DockPanel` на `Grid` в панели «Применить»**

Колонки `Width="100"` и `Width="*"`; кнопка `Grid.Column="0" Width="100" HorizontalAlignment="Left"`; стек чекбоксов `Grid.Column="1" HorizontalAlignment="Center"` без `DockPanel.Dock="Right"` и старого `Margin="8,0,0,0"`.

- [x] **Step 2: Запустить харнес и убедиться в GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`
Expected: все PASS, EXIT=0.

- [x] **Step 3: Собрать и закоммитить**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `git commit -m "UI: Compact Profiles Apply button with centered checkboxes."`

### Task 3: Релиз 0.0.12.11b

- [x] **Step 1: Обновить версию во всех файлах** через `build\set_version.ps1` и правки (.iss, README, spec 2026-11-21, HANDOFF, CHANGELOG, verifiers).
- [x] **Step 2: Rebuild, deploy, installer**.
- [x] **Step 3: Пересобрать Граф, записать хеш, прогнать `tests\run_verify_all.ps1`**.
- [x] **Step 4: GUI-проверка по отдельному разрешению; «Применить» не нажимать**.
- [x] **Step 5: Финальный коммит с одобренным макетом `profiles-apply-width-mockup.png`**.
