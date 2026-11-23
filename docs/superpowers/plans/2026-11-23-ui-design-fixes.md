# UI Design Fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Привести карточки профилей к стилю «Значков»/«Окон», выровнять подсказку и блок «Применить» в предпросмотре, выровнять списки в режиме «Отдельно», поставить «Профиль:» в одну строку в диалоге события, удалить заглушку вкладки «Пресеты» и переименовать вкладку «Схема» в «Схемы».

**Architecture:** Все правки — в XAML трёх файлов (`MainWindow.xaml`, `HotkeyDialog.xaml`, `EventDialog.xaml`). Для карточек профилей используется локальный `ItemContainerStyle` (как у `IconList`/`WindowList`) вместо стиля темы с синим `ListSel`; глобальные цвета не меняются. Проверки — PowerShell-харнесы, ищущие точные XAML-признаки.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-ui-design-fixes-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; синтаксис C# 6+ запрещён.
- Ответы и UI — только на русском; `.ps1` — ASCII-only, русские строки через `U()`, без `Format-Table`.
- Не трогать `presets\`, `app.*.json`, `windows\`, `events\`, `hotkeys\`; формат данных не менять.
- GUI-проверка только после отдельного разрешения пользователя.
- Релиз: `0.0.12.3b`, `ASSEMBLY=0.0.12.3`, установщик `DS_0.0.12.3b_setup.exe`.
- Stamp Графа пересчитывать последним после всех правок `.cs`/`.ps1`/`.md`/`.iss`/`.txt`.
- Долгая память `mem` недоступна: правила в `AGENTS.md`.

## Review Focus

- Стиль карточки профиля не должен зависеть от глобального `ListSel` — проверка `ui.profileCardStyle` в Task 1.
- Кнопка «Создать» должна остаться последним пунктом списка, не вынестись наружу — проверка `ui.createLast` в Task 1.
- Надпись «Снимок конфигурации отсутствует» должна быть в правом нижнем углу, а не у чекбоксов — проверка `ui.captionBottomRight` в Task 1.
- Блок «Применить» должен заканчиваться на одной линии с предпросмотром — проверка `ui.applyAlign` в Task 1.
- При переключении режимов в диалогах левые края подписей и списков должны совпадать — проверки `ui.hotkeyAlign` и `ui.eventAlign` в Task 1.
- Старый харнес требует наличия заглушки «Пресеты»; после удаления вкладки он должен быть обновлён, иначе полный прогон упадёт — проверка `ui.noPresetsTab` и правка `verify_independent_types_ui.ps1` в Task 1.
- Старый харнес ищет заголовок «Схема»; после переименования в «Схемы» он должен быть обновлён — проверка `ui.schemesTabRename` и замена `$schema` в `verify_independent_types_ui.ps1` в Task 1.

---

### Task 1: Харнес визуальных правок (RED)

**Files:**
- Create: `tests/verify_ui_design_fixes.ps1`
- Modify: `tests/run_verify_all.ps1` (реестр)
- Modify: `tests/verify_independent_types_ui.ps1` (убрать проверки заглушки)

**Interfaces:**
- Consumes: существующие XAML-файлы и утилиты `. "$PSScriptRoot\Verify-Lib.ps1"`, `Src()`, `U()`, `Check()`, `Finalize`.
- Produces: проверки `ui.*`, которые Task 2 переводит в GREEN.

- [ ] **Step 1: Создать харнес**

Создать `tests/verify_ui_design_fixes.ps1` с проверками:
  - `ui.profileCardStyle`: `MainWindow.xaml` содержит `x:Name="ProfilesList"` с дочерним `<ListBox.ItemContainerStyle>` и `TargetType="ListBoxItem"`, а `ProfileCard` больше не имеет `Margin="4"`.
  - `ui.createLast`: в `ItemTemplate` профилей `Button x:Name="BtnProfileNew" Content="Создать"` остаётся внутри `ItemTemplate` после `ProfileCard`.
  - `ui.captionBottomRight`: `ProfilePreviewCaption` содержит `HorizontalAlignment="Right"` и `VerticalAlignment="Bottom"`.
  - `ui.applyAlign`: левая колонка профилей имеет `Grid.Column="0" Margin="0,0,10,0"` (без нижнего отступа 8).
  - `ui.hotkeyAlign`: в `HotkeyDialog.xaml` нет `Margin="6,0,` у подписей/списков и нет `Margin="0,0,6,0"` у комбобоксов.
  - `ui.eventAlign`: то же для `EventDialog.xaml`.
  - `ui.eventProfileInline`: в `EventDialog.xaml` блок `ProfilePanel` содержит `Orientation="Horizontal"` и `VerticalAlignment="Center"` рядом с `ProfileCombo`.
  - `ui.noPresetsTab`: `MainWindow.xaml` не содержит `Header="Пресеты"`; `MainWindow.Presets.cs` удалён; `MonitorPresets.csproj` не содержит `MainWindow.Presets.cs`.
  - `ui.schemesTabRename`: `MainWindow.xaml` содержит `Header="Схемы"` и не содержит `Header="Схема"`; словарь `Settings.cs` уже содержит `{ "Схемы", "Schemes" }`.

- [ ] **Step 2: Зарегистрировать харнес**

Добавить `verify_ui_design_fixes.ps1` в `tests/run_verify_all.ps1` после `verify_scheme_picker.ps1`.

- [ ] **Step 3: Обновить старый харнес вкладок**

В `tests/verify_independent_types_ui.ps1` удалить переменные `$pres`, `$stub` и проверки `ui.stubTabLast`, `ui.stubContent`, `ui.stubText`; заменить `ui.tabIndices` на проверку `Профили < Схемы < Настройки` без `$iPres`. Переменную `$schema` заменить с `U(1057,1093,1077,1084,1072)` («Схема») на `U(1057,1093,1077,1084,1099,1099)` («Схемы»). Это нужно, чтобы удаление вкладки «Пресеты» и переименование «Схемы» не сломали полный прогон.

- [ ] **Step 4: RED-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`  
Expected: `EXIT=1`, большинство `ui.*` FAIL, кроме тех, что уже выполнены в коде.

- [ ] **Step 5: Коммит RED**

`git commit -m "Test: UI design fixes harness (RED)."`

---

### Task 2: XAML-правки

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:176-262`
- Modify: `Desktop Schematics/HotkeyDialog.xaml:47-68`
- Modify: `Desktop Schematics/EventDialog.xaml:151-180`
- Delete: `Desktop Schematics/MainWindow.Presets.cs`
- Modify: `Desktop Schematics/MonitorPresets.csproj:85`

**Interfaces:**
- Consumes: проверки из Task 1.
- Produces: XAML, удовлетворяющий `ui.*`.

- [ ] **Step 1: Карточки профилей**

В `ProfilesList` добавить локальный `ItemContainerStyle` с `Setter Property="ToolTip"` (по образцу `IconList`), убрать `Margin="4"` у `StackPanel x:Name="ProfileCard"`. Кнопку `BtnProfileNew` оставить в том же `ItemTemplate` последним элементом.

- [ ] **Step 2: Предпросмотр и блок «Применить»**

У левой колонки профилей заменить `Margin="0,0,10,8"` на `Margin="0,0,10,0"`. Перенести `ProfilePreviewCaption` из верхнего `StackPanel` в конец внутреннего `Grid` предпросмотра с `VerticalAlignment="Bottom" HorizontalAlignment="Right" Margin="8"`. `ProfilePreviewHint` оставить слева внизу.

- [ ] **Step 3: Выравнивание в «Горячая клавиша»**

В `SeparatePanel` убрать боковые `Margin` у подписей «Схема/Значки/Окна» и у трёх комбобоксов, чтобы левые края совпадали с краями подписей.

- [ ] **Step 4: Выравнивание в «Событие»**

В `SeparatePanel` выполнить ту же правку. В `ProfilePanel` заменить вертикальную пару «Профиль:» + `ProfileCombo` на горизонтальный `StackPanel` с `VerticalAlignment="Center"`.

- [ ] **Step 5: Переименовать вкладку «Схема» в «Схемы»**

В `MainWindow.xaml` заменить `TabItem Header="Схема"` на `TabItem Header="Схемы"`. Словарь `Settings.cs` не трогать: пара `{ "Схемы", "Schemes" }` уже есть. Индекс вкладки остаётся 1.

- [ ] **Step 6: Удалить заглушку «Пресеты»**

Удалить `TabItem Header="Пресеты"` вместе с комментарием над ним из `MainWindow.xaml`; удалить файл `Desktop Schematics/MainWindow.Presets.cs`; удалить строку `<Compile Include="MainWindow.Presets.cs" />` из `MonitorPresets.csproj`. Индексы остальных вкладок не меняются.

- [ ] **Step 7: Коммит**

`git commit -m "UI: align cards, rename Schemes tab, drop Presets stub."`

---

### Task 3: GREEN и сборка

**Files:**
- Modify: нет (проверка и сборка)

**Interfaces:**
- Consumes: XAML из Task 2.
- Produces: зелёный харнес и `MSBUILD_EXIT=0`.

- [ ] **Step 1: GREEN-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_ui_design_fixes.ps1'`  
Expected: все `ui.*` PASS, `EXIT=0`.

- [ ] **Step 2: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`  
Expected: `MSBUILD_EXIT=0`, только штатные предупреждения MSB3644/MSB3270/CS0414.

- [ ] **Step 3: Коммит**

`git commit -m "Verify: UI design fixes green."` (если изменились только проверки/Scripts)

---

### Task 4: Релиз 0.0.12.3b

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `docs/superpowers/HANDOFF.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`

**Interfaces:**
- Consumes: зелёный харнес и сборка из Task 3.
- Produces: установщик `DS_0.0.12.3b_setup.exe`, обновлённый Граф, чистый полный прогон.

- [ ] **Step 1: Поднять версию**

Заменить `0.0.12.2` → `0.0.12.3` во всех перечисленных файлах, запустить `build\set_version.ps1`. Expected: `VERSION=0.0.12.3b`, `ASSEMBLY=0.0.12.3`.

- [ ] **Step 2: Сборка, деплой, установщик**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `SETUP_EXIT=0`, файл `installer\Output\DS_0.0.12.3b_setup.exe`.

- [ ] **Step 3: Граф**

Обновить Граф через uv-tool python, удалить служебные файлы через .NET Delete, записать чистый хеш из `tests\graph_source_hash.ps1` в `graphify-out\graph_source_hash.txt`.

- [ ] **Step 4: Полный прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`  
Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12.3b_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`, `PASS graph.fresh`.

- [ ] **Step 5: Коммит**

`git commit -m "UI design fixes: release 0.0.12.3b, installer DS_0.0.12.3b_setup.exe."`
