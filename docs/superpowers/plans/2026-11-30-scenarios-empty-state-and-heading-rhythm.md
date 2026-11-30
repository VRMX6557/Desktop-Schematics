# Подсказка пустого списка сценариев и ритм заголовков: план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** дать объяснение пустому списку «Горячие клавиши» и закрепить одинаковый зазор заголовков «Настроек» харнесом.

**Architecture:** в рамке `HotkeyList` появляется текстовый слой с `DataTrigger` на `Items.Count == 0`; слой не перехватывает ввод. Разметка «Настроек» не меняется — добавляется только проверка уже правильного ритма.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-30-scenarios-empty-state-and-heading-rhythm-design.md`

## Global Constraints

- C# 5, AnyCPU; `.ps1` — только ASCII, без `Format-Table`.
- Харнесы в `tests\verify_*.ps1`; успех = `HARNESS_FAIL=0`, `MSBUILD_EXIT=0`.
- Не трогать локализацию и `userdata\`, `app.*.json`, «Применить».
- Версия `0.0.20.6b`; установщик `DS_0.0.20.6b_setup.exe`.
- Граф пересобирать после релиза; GUI — только по команде `GUI`.

## Review Focus

- Пустой список «Горячие клавиши» объяснён → `empty.visibleWhenZero`.
- Слой подсказки не мешает правому клику и контекстному меню → `empty.mouseTransparent`.
- Появление первой горячей клавиши скрывает подсказку → `empty.triggerBoundToHotkeyList`.
- Ритм заголовков «Настроек» не регрессирует → `layout.threeHeadings` и `layout.panelsFollow`.
- Локализация не затронута → `empty.noLocChanges`.

---

### Task 1: подсказка и харнесы

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:839-874`
- Create: `tests/verify_scenarios_empty_state.ps1`
- Modify: `tests/verify_settings_spacing.ps1`, `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: `Verify-Lib.ps1` (`Src`, `Check`, `Finalize`), имя `HotkeyList`, стили `FgDim`.
- Produces: XAML со слоем подсказки и харнес с 6+ проверками.

- [ ] **Step 1: RED-харнес** `tests/verify_scenarios_empty_state.ps1` (ASCII): выделить фрагмент от `<ListBox x:Name="HotkeyList"` до закрывающего `</Border>`; проверки `empty.text` (обе строки подсказки), `empty.mouseTransparent` (`IsHitTestVisible="False"`), `empty.triggerBoundToHotkeyList` (`Items.Count`, `ElementName=HotkeyList`, `Value="0"`), `empty.dimText` (`Foreground="{StaticResource FgDim}"`), `empty.centered` (`HorizontalAlignment="Center"`, `VerticalAlignment="Center"`), `empty.noLocChanges` (нет `Loc.T` внутри фрагмента).

- [ ] **Step 2: обновить харнес отступов** — добавить в `verify_settings_spacing.ps1` проверки `layout.threeHeadings` (ровно три `Margin="12,0,0,8"` рядом с заголовками) и `layout.panelsFollow` (после каждого заголовка идёт `Border` с `Padding="12"`, `Margin="0,0,0,12"`); в `run_verify_all.ps1` добавить новый харнес.

- [ ] **Step 3: RED** — запустить оба харнеса, зафиксировать падения ровно по новым проверкам.

- [ ] **Step 4: GREEN-правка XAML** — обернуть `ListBox` в `Grid`; добавить `StackPanel` с `IsHitTestVisible="False"`, центрированием и двумя `TextBlock` (`FgDim`), у которого `Style.Triggers` содержит `DataTrigger Binding="{Binding Items.Count, ElementName=HotkeyList}" Value="0"` → `Visibility=Visible`, базовое `Visibility=Collapsed`. У `ListBox` сохранить все существующие атрибуты и контекстное меню.

- [ ] **Step 5: проверка** — харнесы `HARNESS_FAIL=0`, `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 6: коммит** — `git commit -m "feat: explain empty hotkey list and lock settings rhythm"`.

### Task 2: релиз 0.0.20.6b

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `docs/superpowers/ROADMAP.md`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`

**Interfaces:**
- Consumes: коммит задачи 1.
- Produces: задеплоенный `0.0.20.6b`, установщик `DS_0.0.20.6b_setup.exe`, обновлённый граф.

- [ ] **Step 1: версия** — заменить ожидания `0.0.20.5`/`0.0.20.5b` на `0.0.20.6`/`0.0.20.6b`, добавить секцию CHANGELOG, `build\version.txt` → `VERSION=0.0.20.6`, `SUFFIX=b`, `DATE=30.11.2026`, `ASSEMBLY=0.0.20.6`.

- [ ] **Step 2: сборка и деплой** — `set_version.ps1`, `build_task12.ps1`, `deploy_restart.ps1` (`hash match: True`), `build_installer.ps1`, удалить старый установщик, `verify_installer.ps1` → `FAIL=0`.

- [ ] **Step 3: граф и проверки** — пересобрать граф через uv-tool, обновить hash, `run_verify_all.ps1` (только два известных внешних красных), `verify_app_version.ps1` → `FAIL=0`.

- [ ] **Step 4: коммит** — `git commit -m "release: 0.0.20.6b and empty hotkey hint"`.
