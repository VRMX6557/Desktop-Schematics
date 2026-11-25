# Вторая партия визуальной полировки — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Применить три одобренные визуальные правки и выпустить релиз `0.0.15.3b`.

**Architecture:** Три независимые source-level правки (XAML-отступ, XAML+code-behind видимость, один метод форматирования подписи), каждая со своим харнесом, затем общий релизный шаг.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-25-ui-polish-batch2-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; `.ps1` только ASCII, русские строки через `U()`.
- Не использовать `Format-Table` и подстроку `format`; удаление через `[System.IO.File]::Delete`.
- C# 5: никакого синтаксиса C# 6+. Успех сборки = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- Не трогать `userdata\`, `app.*.json`, чужие правки `Services.Voice.cs` и голосовых харнесов; не коммитить чужие PNG/HTML.
- Харнесы: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '<abs path>.ps1'`; успех = `HARNESS_FAIL=0` (кроме принятых расхождений 0.0.15.2b).
- Релиз: `0.0.15.3b`, `ASSEMBLY=0.0.15.3`, тег `v0.0.15.3b`, установщик `DS_0.0.15.3b_setup.exe`, публикация CLOSED.
- GUI-проверка только по отдельному разрешению пользователя.
- Режим выполнения: inline (`executing-plans` + `test-driven-development`), коммиты по задачам.

## Review Focus

- Выбран режим «Профиль» при редактировании существующего события → комбо и чекбоксы должны быть видимы сразу после загрузки. Тест: `verify_profile_mode_inline.ps1` проверяет, чтоhandler обновляет и `ProfileCombo.Visibility`, и `ProfilePanel.Visibility`, а XAML даёт комбо стартовую видимость `Collapsed`.
- Метки имён отключены пользователем → подпись профиля без `▣` не должна ломаться. Тест: `verify_profile_card_only.ps1` проверяет, что метод возвращает `NameMarks.ProfileName(profile)` (эта функция учитывает настройку меток).
- Событие с условием (например, голосовое) в режиме «Профиль» → условие должно остаться в подписи. Тест: тот же харнес проверяет, что `Events.cs` по-прежнему добавляет `ConditionText(type, param)` рядом с вызовом `BindingProfiles.Description`.
- Библиотека профилей → её подпись по-прежнему показывает состав. Тест: харнес проверяет, что `Profiles.cs` сохраняет `SchemeName`/`IconName`/`WindowName` в своём `Description`.
- Пустой профиль / отсутствие категорий → card показывает только имя профиля, без «∅». Тест: харнес проверяет отсутствие `Resolve(` и `parts.Add(` в методе `BindingProfiles.Description`.

---

### Task 1: Отступ пилюль дней недели

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml:60`
- Test: `tests/verify_once_date_ui.ps1`

**Interfaces:** Produces: `<StackPanel x:Name="WeekdaysPanel" ... Margin="12,0,0,0">`.

- [ ] **Step 1: Добавить RED-проверку**

В `tests/verify_once_date_ui.ps1` после блока `repeat.pillApplied` добавить:
```powershell
Check ($xaml.Contains('x:Name="WeekdaysPanel" Orientation="Horizontal" Visibility="Collapsed" VerticalAlignment="Center" Margin="12,0,0,0"')) 'repeat.gap12'
```
Порядок атрибутов в XAML можно задать любым, но проверка должна искать реально записанную строку.

- [ ] **Step 2: Запустить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_once_date_ui.ps1'`
Expected: `FAIL repeat.gap12`, `HARNESS_FAIL=1`.

- [ ] **Step 3: Добавить отступ**

В `Desktop Schematics/EventDialog.xaml` у `WeekdaysPanel` добавить `Margin="12,0,0,0"`.

- [ ] **Step 4: Запустить GREEN**

Run: тот же харнес. Expected: `PASS repeat.gap12`, `HARNESS_FAIL=0`.

- [ ] **Step 5: Коммит**

`git add` только `EventDialog.xaml` и `verify_once_date_ui.ps1`; commit `style: 12px gap before weekday pills`.

### Task 2: Профиль в одну строку с режимом

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml:183-227`, `Desktop Schematics/EventDialog.xaml.cs:546-552`
- Create: `tests/verify_profile_mode_inline.ps1`

**Interfaces:** Produces: `ProfileCombo` в строке `ModeCombo` с `Visibility="Collapsed"`; `ProfilePanel` содержит только чекбоксы; `ModeCombo_SelectionChanged` переключает оба `Visibility`.

- [ ] **Step 1: Написать RED-харнес**

Создать `tests/verify_profile_mode_inline.ps1` по шаблону `verify_once_date_ui.ps1` (`U()` для русских строк). Проверки:
```powershell
$modeRow = BlockAfter $xaml '<StackPanel Orientation="Horizontal" Grid.Row="10"'
Check ($modeRow.Contains('x:Name="ProfileCombo"')) 'mode.profileComboInRow'
Check ($modeRow.Contains('Margin="8,0,0,0"') -and $modeRow.Contains('Visibility="Collapsed"')) 'mode.profileComboCollapsed'
$profilePanel = BlockAfter $xaml '<StackPanel x:Name="ProfilePanel"'
Check (-not $profilePanel.Contains('x:Name="ProfileCombo"')) 'mode.comboNotInPanel'
Check (-not $xaml.Contains('Content="' + U(@(1055,1088,1086,1092,1088,1083,1100,58)) + '"')) 'mode.noProfileLabel'
$handler = BlockAfter $code 'void ModeCombo_SelectionChanged('
Check ($handler.Contains('ProfileCombo.Visibility =')) 'mode.comboVisibilityToggle'
Check ($handler.Contains('ProfilePanel.Visibility =')) 'mode.panelVisibilityToggle'
```

- [ ] **Step 2: Запустить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_mode_inline.ps1'`
Expected: `HARNESS_FAIL >= 1`.

- [ ] **Step 3: Изменить разметку**

Перенести `ComboBox x:Name="ProfileCombo" Width="230" Height="28"` в StackPanel строки «Режим:» после `ModeCombo`, добавив `Margin="8,0,0,0" Visibility="Collapsed"`. Из `ProfilePanel` убрать горизонтальный StackPanel с подписью и комбо, оставив только чекбоксы.

- [ ] **Step 4: Изменить handler**

В `ModeCombo_SelectionChanged` добавить `ProfileCombo.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed;` рядом с существующим переключением `ProfilePanel`.

- [ ] **Step 5: Запустить GREEN и сборку**

Run: харнес; затем `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`.
Expected: `HARNESS_FAIL=0`, `MSBUILD_EXIT=0`.

- [ ] **Step 6: Коммит**

`git add` только XAML, code-behind и новый харнес; commit `style: inline profile picker with mode`.

### Task 3: Только профиль на карточке

**Files:**
- Modify: `Desktop Schematics/BindingProfiles.cs:69-80`
- Create: `tests/verify_profile_card_only.ps1`

**Interfaces:** Produces: `BindingProfiles.Description(string, bool, bool, bool)` возвращает `NameMarks.ProfileName(profile)` без категорий.

- [ ] **Step 1: Написать RED-харнес**

Проверки в новом ASCII-харнесе:
```powershell
$desc = BlockAfter $bp 'public static string Description('
Check ($desc.Contains('return NameMarks.ProfileName(profile);')) 'card.profileOnly'
Check (-not $desc.Contains('parts.Add(') -and -not $desc.Contains('Resolve(')) 'card.noCategoryMarks'
Check ($events.Contains('ConditionText(type, param)') -and $events.Contains('BindingProfiles.Description(')) 'card.eventConditionKept'
Check ($hotkeys.Contains('BindingProfiles.Description(')) 'card.hotkeyUsesHelper'
$profileDesc = BlockAfter $profiles 'public string Description'
Check ($profileDesc.Contains('NameMarks.SchemeName(') -and $profileDesc.Contains('NameMarks.IconName(')) 'card.libraryUnchanged'
```

- [ ] **Step 2: Запустить RED** — ожидаемо `FAIL card.profileOnly`, `FAIL card.noCategoryMarks`.

- [ ] **Step 3: Упростить метод**

Заменить тело `BindingProfiles.Description` на `return NameMarks.ProfileName(profile);`; удалить локальные переменные `s, ic, w`, `parts` и `string.Join`.

- [ ] **Step 4: Запустить GREEN и сборку** — `HARNESS_FAIL=0`, `MSBUILD_EXIT=0`.

- [ ] **Step 5: Коммит** — commit `fix: show only profile on binding cards`.

### Task 4: Релиз 0.0.15.3b

**Files:** `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `.superpowers/sdd/2026-11-25-ui-polish-batch2/progress.md`

- [ ] **Step 1: Обновить версию**

Записать `VERSION=0.0.15.3 / SUFFIX=b / DATE=25.11.2026 / ASSEMBLY=0.0.15.3`, запустить `build\set_version.ps1`, заменить `0.0.15.2` → `0.0.15.3` в шести указанных файлах.

- [ ] **Step 2: Сборка, деплой, установщик**

`build_task12.ps1` → `MSBUILD_EXIT=0`; `deploy_restart.ps1` → `hash match: True`; `build_installer.ps1` → `DS_0.0.15.3b_setup.exe`.

- [ ] **Step 3: Харнесы и граф**

`run_verify_all.ps1` — ожидаемо `HARNESS_FAIL=3` по уже принятым причинам (2 пользовательских расхождения + чужая голосовая правка). Пересобрать граф uv-tool, перезаписать `graph_source_hash.txt`, удалить служебные файлы, проверить `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 4: Выборочный коммит и тег**

Коммит только файлов этой задачи + трёх задач выше + spec/plan/макетов; исключить чужие голосовые файлы, userdata, чужие PNG/HTML. Аннотированный тег `v0.0.15.3b`. Публикация CLOSED.
