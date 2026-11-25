# UI Polish Batch 3 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Собрать время в одну строку, сделать popup календаря тёмным, убрать подпись «Профиль:» и вывести режимы повтора в журнал событий; после каждой задачи провести GUI-проверку.

**Architecture:** Четыре независимые правки: XAML `EventDialog` (время), `Themes/Common.xaml` (глобальные стили календаря), XAML/код `HotkeyDialog` (профиль в строке), `Events.cs` + `App.xaml.cs` (подписи журнала). Каждая задача имеет свой RED/GREEN-харнес и отдельную GUI-проверку. Релиз `0.0.15.5b` — отдельная задача.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы, agent-desktop для GUI.

**Spec:** `docs/superpowers/specs/2026-11-25-ui-polish-batch3-design.md`, макет `docs/prototypes/ui_polish_batch3_mockup.png`.

## Global Constraints

- Ответы и UI только на русском; C# 5 без синтаксиса C# 6+.
- `.ps1` только ASCII, без `Format-Table`; русские строки через `U()`.
- Версия максимум 4 числа: `0.0.15.5b` (`VERSION=0.0.15.5`, `SUFFIX=b`, `ASSEMBLY=0.0.15.5`).
- GUI-проверка после каждой задачи; «Применить»/«Сохранить» не нажимать, диалоги закрывать «Отмена».
- Не трогать `userdata\`, `app.*.json`, чужие `Services.Voice.cs` и `verify_voice_*.ps1`.
- Сборка `build\build_task12.ps1`: успех `MSBUILD_EXIT=0`.

## Review Focus

- Строка времени: подпись, часы, минуты и «Добавить» видимы в одной строке при любом режиме повтора — `tests/verify_ui_polish_batch3.ps1` (`time.oneRow`).
- Календарь: тёмный фон и контрастные числа в popup после открытия — GUI-скриншот задачи 2 + харнес `calendar.globalStyles`.
- Профиль: переключение на «Профиль» показывает комбо в строке режима и скрывает три списка — харнес `profile.inline` и GUI задачи 3.
- Журнал: Daily/Weekly/Once дают разные подписи без изменения формата данных — харнес `journal.labels`.
- Релиз: версия из 4 чисел, установщик `DS_0.0.15.5b_setup.exe` — харнесы версии/установщика.

---

### Task 1: Время в одну строку

**Files:** Modify `Desktop Schematics/EventDialog.xaml:68-76`; Test `tests/verify_ui_polish_batch3.ps1` (создать).

- [ ] **Step 1: RED-харнес.** Создать файл с `Verify-Lib.ps1`, `Finalize` и проверкой `time.oneRow`: в срезе от `x:Name="HourCombo"` до `</StackPanel>` подпись «Время:» (`U @(...)`) находится до `HourCombo`, а между ними нет `</StackPanel>`. Запустить → FAIL.
- [ ] **Step 2: Правка XAML.** Удалить отдельный `<Label Content="Время:" .../>`, добавить `<Label Content="Время:" Padding="0" VerticalAlignment="Center" Margin="0,0,6,0"/>` первым элементом в `StackPanel` с `HourCombo`.
- [ ] **Step 3: GREEN + сборка.** Харнес PASS; `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
- [ ] **Step 4: GUI-проверка.** Открыть «Сценарии» → «События» → «Создать» (правый «Создать»), снять скриншот задачи 1, убедиться, что «Время: 00 : 00 [Добавить]» на одной строке, закрыть «Отмена».
- [ ] **Step 5: Коммит.** `style: inline time row in event dialog`.

### Task 2: Тёмный popup календаря

**Files:** Modify `Desktop Schematics/Themes/Common.xaml:521-635`; Test `tests/verify_ui_polish_batch3.ps1`.

- [ ] **Step 1: RED-харнес.** Добавить `calendar.globalStyles`: стили `Calendar`, `CalendarDayButton`, `CalendarButton` находятся ВНЕ `<Style.Resources>` `DatePicker` (проверить substring до `TargetType="{x:Type DatePicker}"`). Запустить → FAIL.
- [ ] **Step 2: Правка XAML.** Вынести три указанных стиля на уровень `ResourceDictionary` перед `Style TargetType="{x:Type DatePicker}"`; оставить `DatePickerTextBox`, `TextBlock`, `Button` внутри `Style.Resources`.
- [ ] **Step 3: GREEN + сборка.** Харнес PASS; `MSBUILD_EXIT=0`.
- [ ] **Step 4: GUI-проверка.** Открыть диалог события, выбрать «Один раз», открыть календарь кнопкой, сделать полноэкранный скриншот и кроп; убедиться, что фон тёмный. Закрыть «Отмена».
- [ ] **Step 5: Коммит.** `style: dark calendar popup styles`.

### Task 3: Профиль в строке режима

**Files:** Modify `Desktop Schematics/HotkeyDialog.xaml:60-71`, `Desktop Schematics/HotkeyDialog.xaml.cs:253-259`; Test `tests/verify_ui_polish_batch3.ps1`.

- [ ] **Step 1: RED-харнес.** Добавить `profile.inline`: в HotkeyDialog подписи «Профиль:» нет, `ProfileCombo` имеет `Grid.Column="2" Grid.ColumnSpan="5"`, в обработчике есть `ProfileCombo.Visibility`. Запустить → FAIL.
- [ ] **Step 2: Правка.** Удалить Label «Профиль:» и `ProfileCombo` из `ProfilePanel`; добавить `ProfileCombo` в `Grid.Row="3"` с `Grid.Column="2" Grid.ColumnSpan="5" Width="230" Visibility="Collapsed"`; в `ModeCombo_SelectionChanged` переключать `ProfileCombo.Visibility`.
- [ ] **Step 3: GREEN + сборка.** Харнес PASS; `MSBUILD_EXIT=0`.
- [ ] **Step 4: GUI-проверка.** Открыть «Горячая клавиша» (левый «Создать»), выбрать «Профиль», снять скриншот: комбо в строке режима, подписи «Профиль:» нет; закрыть «Отмена». Повторить для диалога события.
- [ ] **Step 5: Коммит.** `style: inline profile picker in hotkey dialog`.

### Task 4: Режим повтора в журнале

**Files:** Modify `Desktop Schematics/Events.cs:100-130`, `Desktop Schematics/App.xaml.cs:138-142`; Test `tests/verify_ui_polish_batch3.ps1`.

- [ ] **Step 1: RED-харнес.** Добавить `journal.labels`: `ScheduleJournalDetail` существует, возвращает `Loc.T("Дни недели")`, `Loc.T("Дата")`, `Loc.T("Каждый день")`; `App.xaml.cs` вызывает `ScheduleJournalDetail`. Русские подписи через `U()`. Запустить → FAIL.
- [ ] **Step 2: Реализация.** Добавить `public static string ScheduleJournalDetail(EventBinding b)`, сохранив `ScheduleDetail` без изменений. В `App.xaml.cs` заменить вызов на новый метод.
- [ ] **Step 3: GREEN + сборка.** Харнес PASS; `MSBUILD_EXIT=0`.
- [ ] **Step 4: GUI-проверка.** Открыть вкладку с журналом событий, снять скриншот и сообщить, какие записи видны; новые подписи появятся в новых записях после срабатывания правил (правила не запускать).
- [ ] **Step 5: Коммит.** `feat: show repeat mode labels in event history`.

### Task 5: Релиз 0.0.15.5b

**Files:** `build/version.txt`, `Desktop Schematics/AssemblyInfo.cs`, `installer/DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `tests/verify_independent_types_compat.ps1`, `graphify-out/*`.

- [ ] **Step 1: Патч версии** `0.0.15.4` → `0.0.15.5` в перечисленных файлах, `build\set_version.ps1`.
- [ ] **Step 2: Сборка/деплой/установщик.** `MSBUILD_EXIT=0`, `hash match: True`, `DS_0.0.15.5b_setup.exe`.
- [ ] **Step 3: Харнесы и граф.** Агрегатор с ожидаемыми расхождениями; пересборка графа uv-tool, `verify_graph_extractor.ps1` зелёный.
- [ ] **Step 4: Коммит и тег** только своих файлов; тег `v0.0.15.5b`, CLOSED.
