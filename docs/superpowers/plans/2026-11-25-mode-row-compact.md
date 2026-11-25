# Compact Mode Row Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Убрать подпись «Режим:» и собрать выборы «Схема/Значки/Окна» на одной строке со списком режимов в редакторе события и в диалоге горячих клавиш.

**Architecture:** В обоих диалогах строка режима превращается в `Grid` из четырёх видимых элементов: `ModeCombo` и три списка. В `EventDialog` поверх трёх списков расположен `ProfileCombo` с `Grid.ColumnSpan`, который показывается только в режиме «Профиль». Обработчики `ModeCombo_SelectionChanged` переключают видимость вместо старого `SeparatePanel`. Поведение выбора пресетов не меняется.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-25-mode-row-compact-design.md`, макет `docs/prototypes/mode_row_layout_before_after.png` (вариант A).

## Global Constraints

- Ответы и UI только на русском; C# 5 без синтаксиса C# 6+.
- `.ps1` только ASCII, без `Format-Table`; русские строки через `U()`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`.
- Не нажимать «Применить» и не перестраивать мониторы во время проверок.
- Харнесы `tests\verify_*.ps1`; сборка `build\build_task12.ps1`; успех `HARNESS_FAIL=0`, `MSBUILD_EXIT=0`.
- Релиз: версия `0.0.15.4b` (`VERSION=0.0.15.4`, `SUFFIX=b`, `ASSEMBLY=0.0.15.4`), установщик `DS_0.0.15.4b_setup.exe`, публикация CLOSED. Версия уже подготовлена в дереве параллельной голосовой правкой; перезаписывать не следует (решение пользователя 25.11.2026).
- Не коммитить чужие `Services.Voice.cs`, `verify_voice_wave_callback.ps1`, `verify_voice_mic_buttons.ps1`, `userdata\`, чужие PNG/HTML.

## Review Focus

- Режим «Теперь в отдельности» (`SelectedIndex == 0`) в `EventDialog`: три списка видимы, `ProfileCombo` и `ProfilePanel` скрыты — проверка в `tests/verify_mode_row_compact.ps1` (`mode.eventSeparateVisibility`).
- Режим «Профиль» (`SelectedIndex == 1`) в `EventDialog`: `ProfileCombo` и `ProfilePanel` видимы, три списка скрыты — проверка `mode.eventProfileVisibility`.
- `HotkeyDialog`: подпись «Режим:» удалена, `ModeCombo` и три списка лежат в одной строке-сетке — проверка `mode.hotkeyGrid`.
- Выбор пресета по-прежнему обновляет значки: обработчик `PresetCombo_SelectionChanged` сохранён и вызывается — проверка `mode.presetHandler`.
- Четыре списка влезают в полезную ширину 490 px: сумма ширин и зазоров `120 + 6 + 112 + 6 + 112 + 6 + 112 = 474` — проверка `mode.widthsFit`.

---

### Task 1: Компактная строка режима

**Files:**
- Modify: `Desktop Schematics/EventDialog.xaml:184-218`
- Modify: `Desktop Schematics/EventDialog.xaml.cs:546-553`
- Modify: `Desktop Schematics/HotkeyDialog.xaml:37-70`
- Modify: `Desktop Schematics/HotkeyDialog.xaml.cs:253-259`
- Test: `tests/verify_mode_row_compact.ps1` (создать)

**Interfaces:**
- Consumes: `ModeCombo.SelectedIndex`, `ProfilePanel`, `ProfileCombo`, `PresetCombo`, `IconCombo`, `WindowCombo` — имена и типы сохраняются без изменений.
- Produces: строка-сетка с четырьмя списками; обработчик видимости в обоих диалогах.

- [ ] **Step 1: Написать RED-харнес**

Создать `tests/verify_mode_row_compact.ps1` (ASCII, `. "$PSScriptRoot\Verify-Lib.ps1"`, `Finalize`) с проверками:
  - `mode.noModeLabel`: в обоих XAML нет `Content="Режим:"` (подпись через `U @(1056,1077,1078,1080,1084,58)`).
  - `mode.eventGrid`: в `EventDialog.xaml` `ModeCombo`, `PresetCombo`, `IconCombo`, `WindowCombo` имеют `Grid.Column` со значениями 0/2/4/6 в пределах одного `Grid` и отсутствует `x:Name="SeparatePanel"`.
  - `mode.eventProfileCombo`: `ProfileCombo` имеет `Grid.Column="2" Grid.ColumnSpan="5"` и `Visibility="Collapsed"`.
  - `mode.hotkeyGrid`: в `HotkeyDialog.xaml` нет `x:Name="SeparatePanel"`, `ModeCombo` и три списка имеют `Grid.Column` 0/2/4/6.
  - `mode.eventSeparateVisibility`: в `EventDialog.xaml.cs` обработчик содержит `if (profileMode)` и назначает `PresetCombo.Visibility` (и `IconCombo`/`WindowCombo` через цикл или отдельно), а также `ProfileCombo.Visibility`.
  - `mode.eventProfileVisibility`: обработчик содержит `ProfilePanel.Visibility = profileMode ? Visibility.Visible : Visibility.Collapsed`.
  - `mode.hotkeyVisibility`: в `HotkeyDialog.xaml.cs` обработчик назначает `PresetCombo.Visibility` и `ProfilePanel.Visibility`.
  - `mode.presetHandler`: `PresetCombo_SelectionChanged` объявлен в обоих `.cs` и имеет `SelectionChanged="PresetCombo_SelectionChanged"` в обоих XAML.
  - `mode.widthsFit`: в обоих XAML встречаются `Width="120"`, `Width="112"` для списков (три раза в каждом).

Запустить: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests\verify_mode_row_compact.ps1`. Expected: все проверки FAIL.

- [ ] **Step 2: Переписать строку режима в `EventDialog.xaml`**

Заменить `StackPanel` строки 10 и `StackPanel x:Name="SeparatePanel"` строки 11 на один `Grid Grid.Row="10" Grid.ColumnSpan="3"` со столбцами `120,6,112,6,112,6,112`. В столбцах 0/2/4/6 разместить `ModeCombo`/`PresetCombo`/`IconCombo`/`WindowCombo` шириной 120/112/112/112, высотой 28, сохранив все `x:Name`, `SelectionChanged` и `HorizontalAlignment`. `ProfileCombo` перенести в этот же `Grid` с `Grid.Column="2" Grid.ColumnSpan="5" Width="230" Height="28" Visibility="Collapsed"`. `ProfilePanel` оставить в `Grid.Row="12"`.

- [ ] **Step 3: Переписать строку режима в `HotkeyDialog.xaml`**

Заменить `StackPanel` строки 3 и `SeparatePanel` строки 4 на `Grid Grid.Row="3" Grid.ColumnSpan="3"` с теми же семью столбцами. `ProfilePanel` оставить в `Grid.Row="5"`, убрать из него подпись «Профиль:»? — нет, подпись оставить: требование касается только «Режим:».

- [ ] **Step 4: Обновить обработчики видимости**

В `EventDialog.xaml.cs` `ModeCombo_SelectionChanged`: убрать проверку `SeparatePanel == null`; для трёх списков и `ProfileCombo` выставить `Visibility = profileMode ? Collapsed : Visible`; `ProfilePanel` — наоборот. В `HotkeyDialog.xaml.cs` то же для трёх списков и `ProfilePanel` (без `ProfileCombo`, если он внутри `ProfilePanel`).

- [ ] **Step 5: GREEN-проверка и сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests\verify_mode_row_compact.ps1`; затем `build\build_task12.ps1`.
Expected: все проверки PASS, `MSBUILD_EXIT=0`.

- [ ] **Step 6: Коммит**

`git add` оба XAML, оба `.cs`, новый харнес; коммит `style: compact mode row in event and hotkey dialogs`.

### Task 2: Релиз 0.0.15.4b

**Files:**
- Modify: `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`
- Modify: `graphify-out/*`

**Interfaces:**
- Consumes: коммиты задач 1–3 этого спринта и задач 1–3 плана `2026-11-25-repeat-order-and-cards.md`.
- Produces: тег `v0.0.15.4b`, установщик `DS_0.0.15.4b_setup.exe`, задеплоенный exe.
- Заменяет задачу 4 плана `docs/superpowers/plans/2026-11-25-repeat-order-and-cards.md`.

- [ ] **Step 1: Подтвердить версию**

Версия `0.0.15.4b` уже выставлена в дереве (`VERSION=0.0.15.4`, `SUFFIX=b`, `ASSEMBLY=0.0.15.4`) вместе с ожиданиями харнесов; ничего перезаписывать не нужно. Проверить `build\version.txt` и `AssemblyInfo.cs`.

- [ ] **Step 2: Сборка, деплой, установщик**

`build\build_task12.ps1` → `build\deploy_restart.ps1` → `build\build_installer.ps1`.
Expected: `MSBUILD_EXIT=0`, `hash match: True`, `DS_0.0.15.4b_setup.exe`.

- [ ] **Step 3: Харнесы и граф**

`tests\run_verify_all.ps1` → ожидаемо `HARNESS_FAIL=5` (два голосовых расхождения + три файла userdata). Пересобрать граф через uv-tool, перезаписать штамп, удалить служебные файлы; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 4: Выборочный коммит и тег**

Коммит только своих файлов (версии, CHANGELOG, доки, ожидания харнесов, граф, exe); чужие `Services.Voice.cs` и `verify_voice_*.ps1` не коммитить. Аннотированный тег `v0.0.15.4b`. Публикация CLOSED, публичный remote не подключать.

- [ ] **Step 5: GUI-проверка**

По разрешению пользователя открыть редактор события и диалог горячих клавиш, проверить компактную строку; «Применить» не нажимать, закрывать «Отмена». Скриншот сохранить в `docs/prototypes/`, показать через `tools.browser.tabs.open({path})` и дать `file:///`-ссылку и абсолютный путь.
