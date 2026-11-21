# Единицы простоя и отступы редакторов — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** В диалоге события для типа «Простой» заменить подпись «Минут» и редактируемое комбо на селектор «Секунды/Минуты» и текстовое поле количества; введённые секунды переводить в минуты вверх; сделать отступы всех шести редакторов одинаковыми.

**Architecture:** Правка только в UI-слое: `EventDialog.xaml` и `EventDialog.xaml.cs`. Формат правила (`param` = целое число минут 1..1440), `EventStore.Validate`, `EventTriggers.Idle.cs` и данные не меняются. Локализация добавляет два ключа в `Settings.cs`. Существующие текстовые харнессы дополняются новыми проверками.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, AnyCPU, `Prefer32Bit=false`.

**Spec:** `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\docs\superpowers\specs\2026-11-20-idle-units-and-spacing-design.md`

## Global Constraints

- Ответы и UI только на русском.
- C# 5, WPF, .NET Framework 4.8, MSBuild, AnyCPU, `Prefer32Bit=false`; новые `<Reference>` не добавлять.
- `.ps1` только ASCII, без `Format-Table`; русские строки в харнессах — через `U()`-helper.
- Харнессы запускать через `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '<путь>.ps1'`.
- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json`; не запускать `label_shots.ps1`, не нажимать «Применить», не перестраивать мониторы.
- Сборка: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → `MSBUILD_EXIT=0`.
- Полный прогон: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\run_verify_all.ps1'` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.
- Git-дерева нет. Изменения фиксируются snapshot'ами; генератор — `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\make-review.ps1`.
- Деплой `deploy_restart.ps1` выполнять ТОЛЬКО по отдельному сигналу пользователя.

## Review Focus

| Вход / условие | Ожидаемое поведение | Где закреплено тестом |
|---|---|---|
| Пустое или нечисловое значение `IdleTextBox` | `BuildParam()` возвращает исходную строку, чтобы `EventStore.Validate` показал ошибку; без исключения | Task 1, `verify_new_triggers_ui.ps1` |
| `30` / `60` / `90` секунд | `1` / `1` / `2` минуты в `param` (`ceil`, минимум 1) | Task 1, `verify_new_triggers_ui.ps1` |
| Старое правило `idle` | Открывается с «Минуты» и `IdleTextBox.Text = param`; единицы не меняют сохранённое значение | Task 1, `verify_new_triggers_ui.ps1` |
| Значение > 1440 минут или отрицательное | Не обрезается в UI; валидация правила сообщает об ошибке | Task 1, `verify_new_triggers_ui.ps1` |
| Все шесть панелей редакторов | Одинаковый верхний и нижний отступ `Margin="0,8,0,8"`; `IdlePanel` больше не «прилипает» к строке «Значки» | Task 1, `verify_new_triggers_ui.ps1` |

---

### Task 1: UI «Простого» и отступы редакторов

**Files:**
- Modify: `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\EventDialog.xaml` (`IdlePanel` ≈ 58–62; `Margin` всех шести панелей 46–92)
- Modify: `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\EventDialog.xaml.cs` (конструктор 51–56, восстановление `param` ≈ 121, `BuildParam()` ≈ 231–232)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_new_triggers_ui.ps1`

**Interfaces:**
- Consumes: `EventStore.Types`, `EventStore.Validate` (`Events.cs`) — формат `param` для `idle` не меняется.
- Produces: XAML-имена `UnitCombo`, `IdleTextBox`; `BuildParam()` для `idle` возвращает строку целого числа минут; старые правила открываются в минутах.

- [ ] **Step 1: RED-харнесс.** Дополнить `verify_new_triggers_ui.ps1` проверками (ASCII, `U()`, без `Format-Table`):
  - XAML содержит `x:Name="UnitCombo"`, `<ComboBoxItem Content="Секунды"/>`, `<ComboBoxItem Content="Минуты"/>`, `SelectedIndex="1"`, `x:Name="IdleTextBox"`;
  - XAML НЕ содержит `x:Name="IdleCombo"` и `Content="Минут"`;
  - у всех шести панелей (`SchedulePanel`, `IdlePanel`, `PowerPanel`, `MonitorPanel`, `ForegroundPanel`, `DevicePanel`) `Margin="0,8,0,8"`;
  - code-behind НЕ содержит `idleMinutes`, `IdleCombo`, `AddChoice(IdleCombo`, `IdleCombo.IsEditable`;
  - code-behind содержит `UnitCombo.SelectedIndex = 1`, `IdleTextBox.Text = param`, `IdleTextBox.Text.Trim()`, `int.TryParse`, `(seconds + 59) / 60`, `Math.Max(1,`, `CultureInfo.InvariantCulture`;
  - проверки на level исходника для `30 → 1`, `60 → 1`, `90 → 2` (можно через блок-константы/формулировку расчёта в комментарии + точное выражение в коде).
  Прогнать харнесс → FAIL.

- [ ] **Step 2: GREEN XAML.** В `IdlePanel` заменить `<Label Content="Минут">` на `UnitCombo` с двумя `ComboBoxItem` и `SelectedIndex="1"`, а `IdleCombo` на `TextBox x:Name="IdleTextBox" Width="120" Height="26" VerticalContentAlignment="Center"`; между полем и селектором отступ 8. У всех шести панелей поставить `Margin="0,8,0,8"`. Остальные имена и структура сетки не менять.

- [ ] **Step 3: GREEN code-behind.** Убрать массив `idleMinutes`, `AddChoice(IdleCombo...)` и `IdleCombo.IsEditable`; в конструкторе выбрать `UnitCombo.SelectedIndex = 1`. При `binding != null && type == "idle"` выставлять `UnitCombo.SelectedIndex = 1` и `IdleTextBox.Text = param`. В `BuildParam()` для `idle`: распарсить `IdleTextBox.Text.Trim()` через `int.TryParse`; при неудаче вернуть исходную строку; при «Секунды» — `minutes = Math.Max(1, (seconds + 59) / 60)` (отрицательные оставить как есть); вернуть `minutes.ToString(CultureInfo.InvariantCulture)`; при «Минуты» — вернуть введённую строку. Добавить `using System.Globalization;`.

- [ ] **Step 4: Верификация.** `verify_new_triggers_ui.ps1` → PASS; `verify_events_ui.ps1` → PASS; MSBuild → `MSBUILD_EXIT=0`.

- [ ] **Step 5: Отчёт.** Написать `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\ui-units-task1-report.md` с RED/GREEN-выводом, командами, ASCII-проверкой и Concerns.

---

### Task 2: Локализация новых подписей

**Files:**
- Modify: `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\Settings.cs` (блок `En[...]` событий, ≈ 501–527)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_localization.ps1`

**Interfaces:**
- Consumes: русские строки `Секунды`, `Минуты` из XAML Task 1.
- Produces: `En["Секунды"] = "Seconds"`, `En["Минуты"] = "Minutes"`; старый ключ `En["Минут"]` остаётся.

- [ ] **Step 1: RED-харнесс.** Дополнить `verify_events_localization.ps1` проверками наличия `En[U("Секунды")]` и `En[U("Минуты")]` (ASCII, `U()`, без `Format-Table`). Прогнать → FAIL.

- [ ] **Step 2: GREEN.** Добавить две записи в `Settings.cs`, сохранив стиль surrounding-кода; дубли не создавать; старый `En["Минут"]` удалять не обязательно.

- [ ] **Step 3: Верификация.** `verify_events_localization.ps1` → PASS; `verify_new_triggers_ui.ps1` → PASS.

- [ ] **Step 4: Отчёт.** Написать `...\sdd-new-triggers\ui-units-task2-report.md`.

---

### Task 3: Полная верификация

**Files:**
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\run_verify_all.ps1` (только запуск, без изменений)

- [ ] **Step 1.** Прогнать `run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все харнессы `EXIT=0`.
- [ ] **Step 2.** Сборка → `MSBUILD_EXIT=0` (штатные MSB3644/MSB3270 допустимы).
- [ ] **Step 3.** DELETE/DEPLOY GATE: деплой НЕ запускать. Отчёт `...\sdd-new-triggers\ui-units-task3-report.md` с полным выводом раннера и сборки.
