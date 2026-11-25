# Исправление дефектов диалога «По расписанию» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) или dispatching-parallel-agents по явной просьбе пользователя. Шаги используют checkbox (`- [ ]`).

**Goal:** Устранить подтверждённые 30 ревьюерами дефекты диалога «Событие» в режиме «По расписанию».

**Architecture:** Три непересекающихся потока: A — логика сброса ошибки (codebehind + локализация), B — разметка диалога и геометрия, C — стили тёмной темы. Каждый поток пишет свой харнес RED→GREEN. Главный сливает, обновляет агрегатор, версию и релиз.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-26-schedule-dialog-defects-design.md`

## Global Constraints

- C# 5 без синтаксиса 6+, AnyCPU, Prefer32Bit=false.
- `.ps1` только ASCII, без `format`, без `Remove-Item -Recurse`; русские строки через `U([int[]]$codes)`.
- Успех харнесов: `HARNESS_FAIL=0`, `FILES>=19`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
- Агрегатор `tests\run_verify_all.ps1` правит только главный.
- Пользовательские данные и «Применить» не трогать.

## Review Focus

- Ввод `99:30` → `09:30`: ошибка обязана исчезнуть без нажатия «Добавить» → харнес A.
- Удаление записи двойным щелчком и смена Repeat/Mode/даты: ошибка обязана сброситься → харнес A.
- Calendar popup: белая рамка, дни недели, стрелки, чужие даты → харнес C.
- Высота контролов «Повтор» 24 vs 34 и зазор подсказки → харнес B.
- Сетка x=488 в «Профиль» при сохранении старых ожиданий Width → харнес B.

---

### Task A: Сброс ошибки времени и конкретизация сообщения

**Files:** Modify `Desktop Schematics\EventDialog.xaml.cs`, `Desktop Schematics\Settings.cs`; Create `tests\verify_time_error_reset.ps1`.

**Interfaces:** Produces: `ClearTimeError()` — приватный метод в EventDialog, вызывает `TimeErrorText.Visibility = Collapsed` и `SetError("")`. Consumes: `SetError(string)` (строка 640), `Loc.T` (Settings.cs).

- [ ] **Step 1:** Написать харнес, требующий обработчики TextChanged у HourCombo/MinuteCombo, сброс в `TimeList_MouseDoubleClick`, в `RepeatCombo_SelectionChanged`, `ModeCombo_SelectionChanged`, `OnceDatePicker_SelectedDateChanged` и наличие `ClearTimeError()`; прогнать — FAIL.
- [ ] **Step 2:** Добавить `En["Время ЧЧ:ММ: час 0–23, минуты 0–59"]` в Settings.cs (старый ключ «Недопустимый формат времени» оставить).
- [ ] **Step 3:** Реализовать `ClearTimeError()` и подключить обработчики, сохранив guard в `RepeatCombo_SelectionChanged`.
- [ ] **Step 4:** Прогнать новый харнес — PASS; прогнать `verify_new_triggers_ui.ps1` — PASS.
- [ ] **Step 5:** Сообщить главному об изменённых файлах (коммит делает главный).

### Task B: Геометрия и контраст разметки

**Files:** Modify `Desktop Schematics\EventDialog.xaml` и, при изменении Width, `tests\verify_binding_profiles_ui.ps1`, `tests\verify_mode_row_compact.ps1`, `tests\verify_ui_design_fixes.ps1`, `tests\verify_repeat_order_and_cards.ps1`, `tests\verify_once_date_ui.ps1`; Create `tests\verify_schedule_dialog_layout.ps1`.

**Interfaces:** Consumes: `TimeErrorText`, `OnceHint`, `RepeatCombo`, `OnceDatePicker`, `ProfileCombo`, `ModeCombo`, `PresetCombo/IconCombo/WindowCombo`.

- [ ] **Step 1:** Написать харнес: RepeatCombo `Height="28"`, OnceDatePicker `Height="28"` ПОСЛЕ `Margin="8,0,0,0"`, OnceHint `Margin="0,0,0,6"`, TimeErrorText `Foreground="#FFFFA0A0"`, строка «Повтор» имеет одинаковую высоту; прогнать — FAIL.
- [ ] **Step 2:** Внести правки в XAML, сохраняя подстроку `x:Name="OnceDatePicker" Width="128" Margin="8,0,0,0"`.
- [ ] **Step 3:** Прогнать новый харнес — PASS.
- [ ] **Step 4 (по решению главного):** Выровнять сетку до x=488 (ProfileCombo Width 370,第一列 112) и обновить ожидания 4 старых харнесов; прогнать их — PASS.
- [ ] **Step 5:** Прогнать `run_verify_all.ps1` и сообщить результат главному.

### Task C: Тёмная тема календаря и пилюль

**Files:** Modify `Desktop Schematics\Themes\Common.xaml`; Create `tests\verify_calendar_theme_contrast.ps1`.

**Interfaces:** Consumes: `DarkCalendarStyle`, `DarkCalendarDayButtonStyle`, `DarkCalendarButtonStyle`, `WeekdayPill`, `Fg`, `FgDim`, `BorderCol`, `BtnBg`, `Accent`.

- [ ] **Step 1:** Написать харнес, требующий: CalendarItemStyle с BorderBrush `{DynamicResource BorderCol}` и BorderThickness 1; кисти заголовков дней и стрелок не `#333333`; Watermark/#FgDim заменён на контрастный; WeekdayPill без `FocusVisualStyle={x:Null}` и порядок триггеров IsMouseOver до IsChecked; прогнать — FAIL.
- [ ] **Step 2:** Добавить `CalendarItemStyle` в `DarkCalendarStyle` через Setter `Calendar.ItemContainerStyle` (или аналог), явные кисти `CalendarDayButton`/`CalendarButton`/шаблона, не трогая `Foreground Value="{DynamicResource Fg}"` у `<Style TargetType="{x:Type Calendar}">` и не добавляя `Foreground` в `<Calendar x:Name="PART_Calendar" …/>`.
- [ ] **Step 3:** Поднять контраст пилюль, watermark, выключенного чекбокса (локальными кистями), вернуть focus-визуал и корректный порядок триггеров.
- [ ] **Step 4:** Прогнать новый харнес и `verify_once_date_ui.ps1` — PASS.
- [ ] **Step 5:** Сообщить главному об изменённых файлах.

### Task D: Интеграция и релиз (главный)

- [ ] **Step 1:** Слить изменения трёх агентов, проверить конфликты (`git diff --stat`).
- [ ] **Step 2:** Добавить имена новых харнесов в `tests\run_verify_all.ps1`, прогнать: `HARNESS_FAIL=0`, `FILES>=19`, `PRESETS_IDENTICAL=True`.
- [ ] **Step 3:** Собрать exe: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- [ ] **Step 4:** Обновить версию 0.0.15.5.1b (VERSION=0.0.15.5.1, ASSEMBLY=0.0.15.5.1, SUFFIX=b) в 6 файлах.
- [ ] **Step 5:** Собрать установщик `DS_0.0.15.5.1b_setup.exe` и задеплоить (`hash match: True`).
- [ ] **Step 6:** Пересобрать Граф, сделать git-коммит.
