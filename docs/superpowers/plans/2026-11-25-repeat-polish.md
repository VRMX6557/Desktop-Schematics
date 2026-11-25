# Повтор — polish Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить нативные чекбоксы дней недели на компактные «пилюли» и уменьшить поле даты до 128 px с отступом 8 px.

**Architecture:** Локальный стиль CheckBox с кастомным ControlTemplate в теме, применяемый к семи существующим `Day1Check`..`Day7Check`; логика `IsChecked` и формат данных не меняются. Поле даты — правка двух атрибутов в `EventDialog.xaml`.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild.

**Spec:** `docs/superpowers/specs/2026-11-25-repeat-polish-design.md`; макет `docs/prototypes/smart_schedule_repeat_polish_mockup.html` (одобрен).

## Global Constraints

- C# 5, без синтаксиса C# 6+; AnyCPU, Prefer32Bit=false.
- Ответы и UI — только на русском; `.ps1` — только ASCII, русские строки через `U()`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`; не нажимать «Применить».
- Харнесы: `tests\verify_*.ps1`; успех `HARNESS_FAIL=0`, все `*_FAIL=0` (кроме принятых `verify_userdata_folder`, `verify_presets_unchanged`).
- Сборка `build\build_task12.ps1` → `MSBUILD_EXIT=0`; деплой `build\deploy_restart.ps1` → `hash match: True`.
- Релиз 0.0.15.2b (`ASSEMBLY=0.0.15.2`), установщик `DS_0.0.15.2b_setup.exe`, тег `v0.0.15.2b`, публикация CLOSED.

## Review Focus

- Сохранённые правила с weeklies: снятие/установка галочек должны по-прежнему писать те же биты дней — тест `once.pillStyleApplied` проверяет, что заменяется только шаблон, а `x:Name` и `Content`Control'ов не меняются.
- regime «Каждый день»: пилюли скрыты — GUI-кадр `smart_schedule_gui_daily.png`.
- Режим «Один раз»: пилюли скрыты, поле даты видимо с отступом — GUI-кадр `smart_schedule_gui_once.png`.
- Всплывающий календарь: остаётся нативным, но читаемым — `once.calendarNativeFg`.
- GUIData: ничего не сохраняется, диалог закрывается «Отмена».

---

### Task 1: Пилюли дней недели

**Files:**
- Modify: `Desktop Schematics\Themes\Common.xaml` (новый стиль `x:Key="WeekdayPill"`)
- Modify: `Desktop Schematics\EventDialog.xaml` (применить стиль к `Day1Check`..`Day7Check`)
- Test: `tests\verify_once_date_ui.ps1`

**Interfaces:**
- Consumes: существующие `CheckBox x:Name="Day1Check".."Day7Check"` с `Content="Пн".."Вс"`.
- Produces: стиль `WeekdayPill` в `Themes\Common.xaml`; семь контролов с `Style="{StaticResource WeekdayPill}"`.

- [ ] **Step 1: Write the failing test** — в `tests\verify_once_date_ui.ps1` добавить проверки: `$common.Contains('x:Key="WeekdayPill"')`, `$common.Contains('<ControlTemplate TargetType="{x:Type CheckBox}"')` внутри блока пилюли, `$xaml` содержит семь вхождений `Style="{StaticResource WeekdayPill}"` и по-прежнему `x:Name="Day1Check"`.
- [ ] **Step 2: Run test to verify it fails** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_once_date_ui.ps1'` → RESULT=FAIL.
- [ ] **Step 3: Implement the style** — в `Themes\Common.xaml` добавить стиль `WeekdayPill` с `OverridesDefaultStyle=True`, ControlTemplate: `Border x:Name="pillBd"` CornerRadius=11, Background BtnBg, BorderBrush BorderCol; внутри `TextBlock x:Name="pillText" Text="{TemplateBinding Content}"` с FgDim. Триггеры: `IsChecked=True` → фон `Accent`-тёмный, граница `Accent`, текст `Fg`; `IsMouseOver=True` → фон `BtnHover`. В `EventDialog.xaml` у семи чекбоксов заменить `Margin="0,0,4,0"` на `Style="{StaticResource WeekdayPill}"`, сохранив x:Name и Content.
- [ ] **Step 4: Run test to verify it passes** — тот же харнес → RESULT=PASS; затем `build\build_task12.ps1` → MSBUILD_EXIT=0.
- [ ] **Step 5: Commit** — `git add ... && git commit -m "style: weekday pills in repeat selector"`.

### Task 2: Компактное поле даты с отступом

**Files:**
- Modify: `Desktop Schematics\EventDialog.xaml`
- Test: `tests\verify_once_date_ui.ps1`

**Interfaces:**
- Consumes: `OnceDatePicker` из Task 1.
- Produces: `Width="128" Margin="8,0,0,0"` у `OnceDatePicker`.

- [ ] **Step 1: Write the failing test** — заменить проверку `once.pickerWidth` на `Width="128"` и добавить `once.pickerMargin` на `Margin="8,0,0,0"` в том же теге.
- [ ] **Step 2: Run test to verify it fails** — харнес → RESULT=FAIL.
- [ ] **Step 3: Implement** — в `EventDialog.xaml` у `OnceDatePicker` заменить `Width="160"` на `Width="128" Margin="8,0,0,0"`, сохранив локальные цвета и подписку на `SelectedDateChanged`.
- [ ] **Step 4: Run test to verify it passes** — харнес → RESULT=PASS; сборка → MSBUILD_EXIT=0.
- [ ] **Step 5: Commit** — `git commit -m "style: compact date field with margin"`.

### Task 3: Релиз 0.0.15.2b

**Files:**
- Modify: `build\version.txt`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`
- Modify: `graphify-out\*`, `Desktop Schematics\Properties\AssemblyInfo.cs`

- [ ] **Step 1: Version bump** — записать `VERSION=0.0.15.2`, `SUFFIX=b`, `ASSEMBLY=0.0.15.2`; выполнить `build\set_version.ps1`; заменить `0.0.15.1`→`0.0.15.2` в перечисленных файлах.
- [ ] **Step 2: Build + installer** — `build\build_task12.ps1` → MSBUILD_EXIT=0; `build\build_installer.ps1` → `DS_0.0.15.2b_setup.exe`.
- [ ] **Step 3: Verify** — `tests\run_verify_all.ps1` → HARNESS_FAIL=2 только по принятым расхождениям, остальные `*_FAIL=0`.
- [ ] **Step 4: Graph + deploy** — пересобрать Граф (`graphify-local\run.py update '<root>' --force`), задеплоить `build\deploy_restart.ps1` → hash match: True.
- [ ] **Step 5: Commit + tag** — выборочный коммит без чужих untracked и пользовательских данных; аннотированный тег `v0.0.15.2b`. Публикация CLOSED, без публичного remote.
