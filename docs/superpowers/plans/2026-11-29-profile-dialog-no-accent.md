# Profile dialog no-accent and no-clip Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Убрать акцент у кнопки «ОК» и устранить обрезку ComboBox в компактном диалоге «Профиль», сохранив остальные одобренные UX-правки.

**Architecture:** Правится только `ProfileDialog.xaml`; харнесы `verify_profile_dialog_compact.ps1` и `verify_profile_dialog_icon_toggles.ps1` получают RED-проверки до правки. Зазоры между колонками реализуются spacer-колонками, чтобы не уменьшать ширину ComboBox.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-dialog-compact-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild.
- `.ps1` — только ASCII, русские строки через `U()`, без `Format-Table`.
- Не трогать `userdata\`, `app.*.json`, `events\`, `hotkeys\`.
- Два провала в suite по чужим userdata — не исправлять без разрешения.
- GUI-проверка только после отдельного разрешения и с `impeccable`; разрешение пользователя есть.
- Версия 0.0.17.19b, суффикс слитно, установщик `DS_0.0.17.19b_setup.exe`.

## Review Focus

-复合材料 Диалог с длинным именем профиля: NameBox 350 и ComboBox 124 не обрезаются.
- Открытый ComboBox со списком: стрелка видна, первый пункт серый.
- Кнопка «ОК» не акцентирована, но остаётся доступной по Tab/Enter.
- Светлая тема: цвета берутся из динамических ресурсов, без жёстких hex.
- Повторное открытие диалога: состояние категорий и toggle сохраняется.

---

### Task 1: RED-харнесы

**Files:**
- Modify: `tests/verify_profile_dialog_compact.ps1`
- Modify: `tests/verify_profile_dialog_icon_toggles.ps1`

**Interfaces:**
- Consumes: текущий XAML с `AccentButton` и колонками `196/124/124`.
- Produces: проверки `pd.noAccentOk`, `pd.spacerColumns`, `iconToggles.noAccentOk`, `iconToggles.comboWidths124`.

- [ ] **Step 1: Добавить проверки absence accent и spacer-колонок**
  В `verify_profile_dialog_compact.ps1` заменить `pd.accentOk` на negation; обновить `pd.fixedColumns` на шаблон `196`,`12`,`124`,`12`,`124`. В `verify_profile_dialog_icon_toggles.ps1` добавить `iconToggles.noAccentOk` и обновить `fixedColumns`.

- [ ] **Step 2: Запустить оба харнеса и увидеть RED**
  Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'` и同样的 `verify_profile_dialog_icon_toggles.ps1`.
  Expected: FAIL ровно по новым проверкам.

- [ ] **Step 3: Коммит RED**
  `git add tests\verify_profile_dialog_compact.ps1 tests\verify_profile_dialog_icon_toggles.ps1` и commit `RED no-accent and no-clip profile dialog harnesses`.

### Task 2: GREEN XAML

**Files:**
- Modify: `Desktop Schematics/ProfileDialog.xaml`

**Interfaces:**
- Consumes: RED-проверки из Task 1.
- Produces: XAML без `AccentButton`, с колонками `196/12/124/12/124` и `Width=124` у всех ComboBox.

- [ ] **Step 1: Удалить акцент ОК**
  Удалить `<Style x:Key="AccentButton"...>` и `Style="{StaticResource AccentButton}"` у `OkButton`.

- [ ] **Step 2: Заменить сетку Row2**
  `<ColumnDefinition Width="196"/>`, spacer `12`, `124`, spacer `12`, `124`; контент в `Grid.Column="0"`, `"2"`, `"4"` с `Margin=0`.

- [ ] **Step 3: Запустить харнесы и увидеть GREEN**
  Run: оба харнеса.
  Expected: `HARNESS_FAIL=0`, все проверки PASS.

- [ ] **Step 4: Коммит GREEN**
  `git add Desktop Schematics/ProfileDialog.xaml` и commit `GREEN no-accent and no-clip profile dialog`.

### Task 3: Релиз и проверка

**Files:**
- Modify: version-ссылки (11 файлов), `build/version.txt`, граф, скриншот.

**Interfaces:**
- Consumes: GREEN-код из Task 2.
- Produces: версия 0.0.17.19b, установщик, граф, suite, GUI-скриншот, коммит.

- [ ] **Step 1: Поднять версию до 0.0.17.19b**
  Байтовая замена `0.0.17.17` → `0.0.17.19` во всех файлах со ссылками; `build\set_version.ps1`.

- [ ] **Step 2: Сборка и деплой**
  `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `SETUP_NAME=DS_0.0.17.19b_setup.exe`.

- [ ] **Step 3: Граф и полный suite**
  Пересобрать граф uv-tool python, записать хеш, удалить служебные файлы; `tests\run_verify_all.ps1` — ожидаем `HARNESS_FAIL=2` только по чужим userdata.

- [ ] **Step 4: GUI-проверка с 10 субагентами**
  Открыть диалог «Профиль», снять чистый скриншот через `agent-desktop`, показать пользователю, запустить 10 `general`-субагентов с навыком `impeccable` на русском; собрать консенсус, код не менять без отдельного одобрения.

- [ ] **Step 5: Финальный коммит**
  Коммит только своих файлов, без userdata и чужих untracked.
