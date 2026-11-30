# Настройки: единая сетка и видимый низ журнала — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Привести вкладку «Настройки» к одобренному варианту A: выровнять заголовки и кнопки по одной сетке, убрать двойной зазор перед логом, показать нижнюю границу журнала и совместить нижнюю панель с рамками панелей.

**Architecture:** Изменения только в разметке `MainWindow.xaml`. Новый харнес проверяет точные значения отступов по якорям `x:Name`, чтобы не зависеть от локализации текста.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1` на PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-30-settings-spacing-grid-design.md`, макет `docs/prototypes/settings-spacing-mockup-a.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- `.ps1` — только ASCII; русские строки через `U()`; без `Format`-команд; tools-gate блокирует подстроку `format`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; кнопку «Применить» не нажимать.
- Версия релиза: `0.0.20.3b`, `ASSEMBLY=0.0.20.3`, `DATE=30.11.2026` (после параллельного `0.0.20.2b`).
- GUI-проверку не проводить без явной команды `GUI` / `GUI N`.

## Review Focus

- Узкое окно: высота лога 360 и ScrollViewer продолжают работать без обрезания кнопок «Применить» → харнес `spacing.logHeight`, `spacing.footerAligned`.
- Светлая тема: границы панелей остаются видимыми → проверка цветов не требуется (темы не меняются).
- Локализация: харнес ищет по `x:Name`, а не по русским подписям → все проверки используют якоря.
- Пустой журнал: нижняя граница видна и при пустом `LogBox` → высота фиксирована, данные не меняются.
- Кнопки «Система»: четыре равные кнопки не переполняют панель → `spacing.systemButtonsFixed`, `spacing.systemButtonGaps`.

---

### Task 1: Единая сетка и видимая граница журнала

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml:951-1051`
- Test: `tests\verify_settings_spacing.ps1` (новый), `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: якоря `x:Name="ThemeLabel"`, `SettingsAutostart`, `BtnSettingsOpenLog`, `BtnSettingsApply`.
- Produces: обновлённая разметка вкладки «Настройки» без изменения обработчиков и модели.

- [ ] **Step 1: RED — написать харнес**

Создать `tests\verify_settings_spacing.ps1` (чистый ASCII, `Verify-Lib.ps1`, `Finalize`) с проверками:
  - `spacing.appearancePadding` — во фрагменте первой панели есть `Padding="12"`;
  - `spacing.noTightPadding` — там же нет `Padding="12,12,12,8"`;
  - `spacing.headingsAligned` — минимум три `Margin="12,0,0,8"`;
  - `spacing.systemButtonsFixed` — ровно четыре `Width="150"` в блоке «Система»;
  - `spacing.systemButtonGaps` — ровно три `Margin="0,0,8,0"` там же;
  - `spacing.systemNoOddGap` — нет `Margin="8,0,0,0"`;
  - `spacing.logButtonsNoGap` — перед `BtnSettingsClearLog` есть `Margin="0,0,0,0"`;
  - `spacing.logSingleGap` — `Margin="0,10,0,0"`;
  - `spacing.logHeight` — `Height="360"`;
  - `spacing.footerAligned` — `Margin="16,6,16,10"`.

Зарегистрировать харнес в `tests\run_verify_all.ps1` рядом с `verify_settings_log_compact.ps1`.

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_settings_spacing.ps1'`
Expected: `HARNESS_FAIL>0`, падения только по новым проверкам.

- [ ] **Step 3: внести правки в XAML**

В `MainWindow.xaml`:
  - три заголовка секций `Margin="6,0,0,8"` → `Margin="12,0,0,8"`;
  - первая панель `Padding="12,12,12,8"` → `Padding="12"`;
  - четыре кнопки «Системы»: `Width="150"` у `BtnSettingsOpenFolder` и `BtnDeleteScreenshots`, у первых трёх `Margin="0,0,8,0"`, у последней зазор убрать;
  - строка кнопок журнала `Margin="0,0,0,10"` → `Margin="0,0,0,0"`;
  - `Grid Margin="0,10,0,0" Height="460"` → `Height="360"`;
  - нижний `DockPanel Margin="10,6,10,10"` → `Margin="16,6,16,10"`.

- [ ] **Step 4: GREEN и проверки**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_settings_spacing.ps1'` → `HARNESS_FAIL=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1'` → `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.

- [ ] **Step 5: коммит Task 1**

```bash
git add "Desktop Schematics/MainWindow.xaml" tests/verify_settings_spacing.ps1 tests/run_verify_all.ps1 docs/superpowers/specs/2026-11-30-settings-spacing-grid-design.md docs/superpowers/plans/2026-11-30-settings-spacing-grid.md
git commit -m "feat: align settings spacing and close log panel"
```

### Task 2: Релиз `0.0.20.3b`

**Files:**
- Modify: `build\version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`, `docs\superpowers\ROADMAP.md`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\specs\2026-11-30-settings-spacing-grid-design.md`

- [ ] **Step 1: версии**

UTF8-безопасно заменить `0.0.20.2b` → `0.0.20.3b` и `0.0.20.2` → `0.0.20.3` в перечисленных файлах. В `CHANGELOG.md` вставить НОВУЮ секцию `## 0.0.20.3b — 30.11.2026` перед `## 0.0.20.2b — 30.11.2026`, историю не перезаписывать.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\set_version.ps1'`
Expected: `VERSION=0.0.20.3b`, `ASSEMBLY=0.0.20.3`, `PATCHED=3+1`.

- [ ] **Step 2: сборка, деплой, установщик**

Run: `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
Run: `build\deploy_restart.ps1` → `hash match: True`.
Run: `build\build_installer.ps1` → `DS_0.0.20.3b_setup.exe`.
Удалить `DS_0.0.20.2b_setup.exe` через `[System.IO.File]::Delete`.
Run: `tests\verify_installer.ps1` → `RESULT=PASS`, `FAIL=0`.

- [ ] **Step 3: граф**

`$py = 'C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe'`; `& $py graphify-local\run.py update '<root>' --force`.
Записать чистый hex из `tests\graph_source_hash.ps1` в `graphify-out\graph_source_hash.txt`.
Удалить `graphify-out\.graphify_build_state.json` и `.graphify_labels.json.sig`.
Run: `tests\verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 4: финальные проверки и коммит**

Run: `tests\verify_app_version.ps1` → `FAIL=0`; `tests\run_verify_all.ps1` → только два известных внешних красных (`verify_presets_unchanged.ps1`, `verify_userdata_folder.ps1`).
```bash
git add -u
git commit -m "release: 0.0.20.3b and settings spacing grid"
```
