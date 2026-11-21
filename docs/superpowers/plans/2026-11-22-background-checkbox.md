# Чекбокс «Работать в фоне» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Чекбокс «Работать в фоне» отражает сохранённое значение, а его изменение без «Применить» сохраняется при выходе из приложения.

**Architecture:** В `RefreshSettingsUi()` добавляется недостающее присваивание чекбокса; `MainWindow` открывает read-only доступ к выбранному значению; `App.OnExit()` пишет это значение в `AppUiSettings`. Отложенное применение и маркеры остаются прежними.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, PowerShell 5.1-харнессы.

**Spec:** `docs/superpowers/specs/2026-11-22-background-checkbox-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском.
- `.ps1` — только ASCII, без `Format-Table`; русские строки собираются через `U()`.
- C# 5 / .NET 4.8 / AnyCPU, классический проект `Desktop Schematics\MonitorPresets.csproj`.
- Не трогать `presets/` (13 файлов), `app.settings.json`, `app.events.json`; не нажимать «Применить».
- Замена exe только через `build/deploy_restart.ps1`; коммит — только по явной просьбе.
- GUI визуально не проверять (accessibility-дерево не раскрывает внутренние элементы вкладок).

## Review Focus

- Чекбокс должен показывать сохранённое значение при первом открытии Настроек — тест проверяет присваивание в `RefreshSettingsUi`.
- Переключение без «Применить» не должно сразу писать файл — тест проверяет отсутствие записи в `SettingsBackground_Changed`.
- Настоящий выход возможен через трей; сохранение должно быть в `App.OnExit`, а не в `Closing` — тест проверяет Body `OnExit`.
- Значение по умолчанию остаётся `true` — тест проверяет `Get("background", "true")`.
- Нужно сохранить только фоновый режим, не затрагивая остальные отложенные настройки — тест проверяет одну строку записи и отсутствие вызовов Apply в `OnExit`.

---

### Task 1: RED-харнесс

**Files:**
- Create: `tests/verify_background_checkbox.ps1`
- Modify: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: текущие сигнатуры `RefreshSettingsUi()`, `SettingsBackground_Changed`, `App.OnExit(ExitEventArgs e)`.
- Produces: `BACKGROUND_FAIL=<count>` и exit-код, равный числу проваленных проверок.

- [ ] **Step 1: Создать харнесс**

`tests/verify_background_checkbox.ps1`: `$repo = Split-Path -Parent $PSScriptRoot`; функции `Check`, `ReadText`, `U`, `MethodBody($src,$sig)` с regex `'\b' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}'`. Проверки (6):
  - `bg.defaultTrue`: в `Settings.cs` есть `Get("background", "true")`.
  - `bg.refresh`: Body `RefreshSettingsUi` содержит `SettingsBackground.IsChecked = selBackground;`.
  - `bg.property`: в `MainWindow.xaml.cs` есть `public bool SelectedRunInBackground` и `return selBackground;`.
  - `bg.onExit`: Body `OnExit` содержит `AppUiSettings.RunInBackground = w.SelectedRunInBackground`.
  - `bg.noImmediateWrite`: Body `SettingsBackground_Changed` НЕ содержит `AppUiSettings.RunInBackground`.
  - `bg.noApplyOnExit`: Body `OnExit` НЕ содержит `ApplyPendingSettings(`.
Финал: `BACKGROUND_FAIL=$script:fail`, `exit $script:fail`.

- [ ] **Step 2: Зарегистрировать харнесс**

В `tests/run_verify_all.ps1` добавить `'verify_background_checkbox.ps1',` после `'verify_scheme_contact.ps1',` перед `'verify_cleanup.ps1'`.

- [ ] **Step 3: RED-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_background_checkbox.ps1'`
Expected: 6 FAIL, `BACKGROUND_FAIL=6`, exit 6 (или ненулевой). Записать лог в `%TEMP%/opencode/run_verify_background_red.log`.

### Task 2: GREEN-реализация и проверки

**Files:**
- Modify: `Desktop Schematics\MainWindow.Settings.cs`, `Desktop Schematics\MainWindow.xaml.cs`, `Desktop Schematics\App.xaml.cs`.

**Interfaces:**
- Consumes: `selBackground` из `MainWindow`, `AppUiSettings.RunInBackground`.
- Produces: `MainWindow.SelectedRunInBackground`, запись в `App.OnExit`.

- [ ] **Step 1: GREEN-правки**

В `MainWindow.Settings.cs::RefreshSettingsUi()` после `SettingsShowLog.IsChecked = selShowLog;` добавить `SettingsBackground.IsChecked = selBackground;`. В `MainWindow.xaml.cs` рядом с публичным `PickerCreateText` добавить `public bool SelectedRunInBackground { get { return selBackground; } }`. В `App.xaml.cs::OnExit()` после `running = false;` добавить:
  `MainWindow w = Application.Current.MainWindow as MainWindow;`
  `if (w != null) AppUiSettings.RunInBackground = w.SelectedRunInBackground;`

- [ ] **Step 2: GREEN-прогон харнесса**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_background_checkbox.ps1'`
Expected: `BACKGROUND_FAIL=0`, exit 0.

- [ ] **Step 3: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).

- [ ] **Step 4: Деплой и полный прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'`, затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`.
Expected: `hash match: True`, заголовок «Desktop Schematics - 0.0.5 beta»; `HARNESS_FAIL=0`, `BACKGROUND_FAIL=0`, `CONTACT_FAIL=0`, `LAYOUTS_FAIL=0`, `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 5: Леджер**

Добавить результат RED→GREEN, сборку, деплой и полный прогон в `%TEMP%/opencode/sdd-new-triggers/progress.md`. КОММИТ НЕ ДЕЛАТЬ.
