# Новые триггеры событий — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить в «Desktop Schematics» шесть новых типов правил событий (`schedule`, `idle`, `power`, `monitor`, `foreground`, `device`) с типизированными редакторами, задержкой с отменой по варианту B и историей срабатываний.

**Architecture:** Единый вычислитель `EventTriggers.IsTrue(b)` — единственное место, где проверяется условие; шесть детекторов лежат в изолированных файлах и вызываются из него. Центральный `DispatcherTimer` в `EventManager` раз в секунду пересчитывает состояния, отслеживает переходы `false → true` и отложенные срабатывания; скрытое окно ловит `WM_DISPLAYCHANGE`/`WM_DEVICECHANGE` только как флаг перечитки тяжёлых источников. Общий каркас (модель, локализация, csproj, вычислитель) пишется последовательно, шесть детекторов — параллельно изолированными агентами, затем снова последовательно UI, менеджер, история, интеграция.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, P/Invoke `user32`/`setupapi`, `System.Windows.Forms.PowerStatus`, `MonitorService.GetMonitors()` (MMT `/stab`), `JavaScriptSerializer`.

**Spec:** `docs/superpowers/specs/2026-11-20-new-event-triggers-design.md`

## Global Constraints

- C# 5 `LangVersion`, WPF, .NET Framework 4.8, `AnyCPU`, `Prefer32Bit=false`; новые `Reference` в `csproj` не добавлять.
- Ответы и UI только на русском; локализационные ключи — русские строки, английские значения добавлять в `Loc.En`.
- `.ps1` только ASCII, без `Format-Table`; русские строки в харнессах задавать через `U()`-helper из `verify_no_old_triggers.ps1`.
- Тесты не нажимают «Применить» и не перестраивают мониторы.
- `presets\` (13 файлов), `app.settings.json`, `app.events.json` вручную не менять; `label_shots.ps1` не запускать, скриншоты не подписывать.
- `Tools.Root` — `C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\` (не подпапка `MonitorPresetsApp`).
- Git в рабочем дереве отсутствует: шагов `git commit` нет, вместо них — верификация.
- Сборка: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → `MSBUILD_EXIT=0`.
- Харнессы: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '<путь>.ps1'` (прямой `&` блокируется ExecutionPolicy).
- Деплой: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\deploy_restart.ps1'` → `hash match: True`.

## Review Focus

- **Два правила одного типа и пресета, но с разными условиями** должны давать две разные строки истории — добавить проверку `Param` в дедупликацию в задаче 14 (тест `verify_new_triggers_history.ps1`).
- **Условие закончилось во время задержки** — срабатывание обязано отмениться; тест «fresh IsTrue на deadline» в задаче 11 (`verify_new_triggers_manager.ps1`).
- **Первое наблюдение при старте/перечитывании** не должно стрелять; тест «нет ключа в lastState → только запись» в задаче 11 (там же).
- **Рассинхрон источника монитора** между редактором и детектором: и там, и там `MonitorService.GetMonitors()` + `ShortId` + `Active && !Disconnected`; тест в задачах 8 и 12.
- **Зацикливание после применения пресета**: срабатывание, срок которого наступил при `SetApplying(true)`, поглощается без повторного выстрела; тест в задаче 11 (там же).

---

### Task 1: Модель правила — `param`, `delay`, шесть типов, валидация

**Files:**
- Modify: `MonitorPresetsApp\Events.cs` (`EventBinding` 12–44, `EventRecord` 48–54, `EventStore.Types` 64–66, `TypeName` 149–154, `Validate` 156–177)

**Interfaces:**
- Consumes: `Loc.T`, `Loc.En` (задача 2), `NameMarks`, `EventStore.None/FromPreset`.
- Produces: `EventBinding.param` (`string`), `EventBinding.delay` (`int`, секунды, 0 по умолчанию, игнорируется для `schedule`); `EventStore.Types` = `{ schedule, idle, power, monitor, foreground, device }`; `EventStore.TypeName(type)`; обновлённая `EventStore.Validate`.

- [ ] **Step 1: RED-харнесс.** Создать `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_new_triggers_model.ps1` (ASCII, `U()` для русских строк). Проверки в исходниках: `public string param { get; set; }`, `public int delay { get; set; }`, `delay = 0` в конструкторе; `Types` содержит все шесть идентификаторов и ни одного старого; `TypeName` содержит `case "schedule"` … `case "device"` и `Loc.T(U("Расписание"))` …; `Validate` содержит `b.delay < 0`, `below:`, `above:`, `1440`, `b.param`. Прогнать → FAIL.

- [ ] **Step 2: GREEN-правки `Events.cs`.**
  - Добавить `using System.Text.RegularExpressions;`.
  - `EventBinding`: `public string param { get; set; }`, `public int delay { get; set; }`; в конструкторе `param = ""; delay = 0;` (сохранить `enabled = true`).
  - `Description`: после существующих `parts` добавить `if (!string.IsNullOrEmpty(param)) parts.Add(param);` и `if (type != "schedule" && delay > 0) parts.Add(delay + Loc.T(" сек"));`.
  - `EventStore.Types` заменить на `new string[] { "schedule", "idle", "power", "monitor", "foreground", "device" }`.
  - `TypeName`: `switch (type)` с шестью `case`, каждый возвращает `Loc.T(...)` с русской строкой; `default: return type ?? "";`.
  - `Validate`: после существующих проверок добавить `if (b.delay < 0) return Loc.T("Задержка не может быть отрицательной");` и `switch (b.type)`:
    - `schedule` — разбить `param` по `,`, each trim, regex `^(\d{1,2}):(\d{2})$`, час `0..23`, минута `0..59`, хотя бы один; иначе `Loc.T("Укажите время в формате ЧЧ:ММ")`;
    - `idle` — `int.TryParse`, `1..1440`, иначе `Loc.T("Укажите простой от 1 до 1440 минут")`;
    - `power` — `"ac"` либо `below:N`/`above:N`, `N` `0..100`, иначе `Loc.T("Некорректные настройки питания")`;
    - `monitor` / `foreground` / `device` — непустой `param`, иначе `Loc.T("Выберите монитор")`, `Loc.T("Укажите имя процесса")`, `Loc.T("Укажите устройство")`.

- [ ] **Step 3: Верификация.** Прогнать `verify_new_triggers_model.ps1` → PASS; прогнать обновлённый `verify_events_model.ps1` → PASS.

---

### Task 2: Локализация новых типов и редакторов

**Files:**
- Modify: `MonitorPresetsApp\Settings.cs` (блок `En[...]` событий, строки 472–493)

**Interfaces:**
- Consumes: ключи, использованные в задачах 1, 4–13.
- Produces: записи `Loc.En` для всех новых русских строк.

- [ ] **Step 1: RED-харнесс.** Обновить `verify_events_localization.ps1`: шесть старых проверок отсутствия заменить на проверки наличия `En[U("Расписание")]`, `"Простой"`, `"Питание"`, `"Монитор"`, `"Приложение в фокусе"`, `"Устройство"`, плюс подписи `"Время"`, `"Добавить время"`, `"Минут"`, `"Режим питания"`, `"От сети"`, `"Меньше"`, `"Больше"`, `"Процент заряда"`, `"Процесс"`, `"Задержка, сек."`, `" сек"`, и сообщения валидации из задачи 1. Прогнать → FAIL.

- [ ] **Step 2: GREEN-правки `Settings.cs`.** Добавить перечисленные `En[...]`; старый ключ `"Нет доступных триггеров"` оставить; старые ключи пяти удалённых типов не возвращать.

- [ ] **Step 3: Верификация.** `verify_events_localization.ps1` → PASS.

---

### Task 3: Каркас вычислителя условий и регистрация файлов в csproj

**Files:**
- Create: `MonitorPresetsApp\EventTriggers.cs`
- Modify: `MonitorPresetsApp\MonitorPresets.csproj` (ItemGroup `<Compile Include>`, строки 84–94)

**Interfaces:**
- Consumes: `EventBinding` (задача 1).
- Produces: `EventTriggers.IsTrue(EventBinding b) -> bool` — точка входа для менеджера (задача 11). Контракт детекторов: каждый изолированный файл определяет отдельный `public static class <Name>Trigger` с `public static bool IsTrue(EventBinding b)`.

- [ ] **Step 1: RED-харнесс.** Создать `verify_triggers_dispatch.ps1`: проверить наличие `public static class EventTriggers`, `public static bool IsTrue(EventBinding b)`, шести `case` и вызовов `ScheduleTrigger.IsTrue(b)` … `DeviceTrigger.IsTrue(b)`, отсутствие直接在 `EventTriggers.cs` тяжёлых P/Invoke. Прогнать → FAIL.

- [ ] **Step 2: GREEN-правки.** Создать `EventTriggers.cs`:
  ```csharp
  using System;
  namespace MonitorPresets
  {
      public static class EventTriggers
      {
          public static bool IsTrue(EventBinding b)
          {
              if (b == null) return false;
              switch (b.type)
              {
                  case "schedule": return ScheduleTrigger.IsTrue(b);
                  case "idle": return IdleTrigger.IsTrue(b);
                  case "power": return PowerTrigger.IsTrue(b);
                  case "monitor": return MonitorTrigger.IsTrue(b);
                  case "foreground": return ForegroundTrigger.IsTrue(b);
                  case "device": return DeviceTrigger.IsTrue(b);
                  default: return false;
              }
          }
      }
  }
  ```
  Добавить в `csproj` рядом с `<Compile Include="Events.cs" />` семь строк: `EventTriggers.cs`, `EventTriggers.Schedule.cs`, `EventTriggers.Idle.cs`, `EventTriggers.Power.cs`, `EventTriggers.Monitor.cs`, `EventTriggers.Foreground.cs`, `EventTriggers.Device.cs`.

- [ ] **Step 3: Верификация.** `verify_triggers_dispatch.ps1` → PASS. Сборка на этом шаге ожидаемо RED (пока нет шести детекторов) — это осознанный RED всей фазы детекторов, снимаемый в задаче 10.

---

### Tasks 4–9: шесть изолированных детекторов (параллельная фаза)

Общие правила для задач 4–9 (выполняются шестью изолированными агентами параллельно):

- Каждый агент трогает **только** свой файл из списка ниже. Общие файлы (`Events.cs`, `Settings.cs`, `EventDialog.*`, `MainWindow.xaml.cs`, `App.xaml.cs`, `csproj`) трогать запрещено.
- Каждый файл — `namespace MonitorPresets`, `public static class <Name>Trigger`, метод `public static bool IsTrue(EventBinding b)`.
- `using System.Runtime.InteropServices;` — по необходимости; новые `Reference` не нужны.
- RED перед GREEN: свой харнесс `verify_trigger_<name>.ps1` (ASCII, `U()`) сначала FAIL, после реализации PASS.
-После всех шести агентов — одна общая сборка → `MSBUILD_EXIT=0` (снимает RED из задачи 3).

#### Task 4: `EventTriggers.Schedule.cs` — расписание

- [ ] **Step 1: RED.** `verify_trigger_schedule.ps1`: проверить `class ScheduleTrigger`, `IsTrue(EventBinding b)`, разбор `b.param` по `','`, `DateTime.Now`, сравнение `.Hour` и `.Minute`, отсутствие задержки/таймера внутри детектора. FAIL.
- [ ] **Step 2: GREEN.** Разбить `param` на части по `,`, для каждой `HH:MM` распарсить; вернуть `true`, если текущие `DateTime.Now.Hour` и `.Minute` совпадают с любой парой; неверный формат → `false`. Кэш не использовать.
- [ ] **Step 3: PASS** харнесса.

#### Task 5: `EventTriggers.Idle.cs` — простой

- [ ] **Step 1: RED.** `verify_trigger_idle.ps1`: `class IdleTrigger`, `GetLastInputInfo`, `LASTINPUTINFO`, `Environment.TickCount`, умножение на `60000`, `int.TryParse(b.param, ...)`. FAIL.
- [ ] **Step 2: GREEN.** P/Invoke `GetLastInputInfo(ref LASTINPUTINFO)`; структура `uint cbSize; uint dwTime;`; `cbSize = Marshal.SizeOf(...)`; `int idleMs = unchecked(Environment.TickCount - (int)info.dwTime);`; распарсить минуты из `b.param`, вернуть `idleMs >= minutes * 60000`. При ошибке P/Invoke/`TryParse` → `false`.
- [ ] **Step 3: PASS** харнесса.

#### Task 6: `EventTriggers.Power.cs` — питание

- [ ] **Step 1: RED.** `verify_trigger_power.ps1`: `class PowerTrigger`, `SystemInformation.PowerStatus`, `PowerLineStatus.Online`, `BatteryLifePercent`, `"ac"`, `"below:"`, `"above:"`, `* 100`. FAIL.
- [ ] **Step 2: GREEN.** Добавить `using System.Windows.Forms;`. Для `"ac"` — true при `PowerLineStatus.Online`. Для `below:N`/`above:N` — только при `PowerLineStatus.Offline` и `BatteryLifePercent * 100 < N` / `> N` соответственно. Неизвестный формат → `false`.
- [ ] **Step 3: PASS** харнесса.

#### Task 7: `EventTriggers.Monitor.cs` — конкретный монитор

- [ ] **Step 1: RED.** `verify_trigger_monitor.ps1`: `class MonitorTrigger`, `MonitorService.GetMonitors()`, `.Active`, `.Disconnected`, `.ShortId`, `StringComparison.OrdinalIgnoreCase`, отсутствие `EnumDisplayDevices`. FAIL.
- [ ] **Step 2: GREEN.** Перебрать `MonitorService.GetMonitors()`; вернуть `true`, если есть `m.Active && !m.Disconnected` и `string.Equals(m.ShortId, b.param, StringComparison.OrdinalIgnoreCase)`. Источник строго тот же, что в редакторе (задача 12); `EnumDisplayDevices` не использовать.
- [ ] **Step 3: PASS** харнесса.

#### Task 8: `EventTriggers.Foreground.cs` — приложение в фокусе

- [ ] **Step 1: RED.** `verify_trigger_foreground.ps1`: `class ForegroundTrigger`, `GetForegroundWindow`, `GetWindowThreadProcessId`, `Process.GetProcessById`, `.ProcessName`, `OrdinalIgnoreCase`, try/catch. FAIL.
- [ ] **Step 2: GREEN.** P/Invoke `GetForegroundWindow()` и `GetWindowThreadProcessId(IntPtr, out uint)`; `Process.GetProcessById((int)pid).ProcessName`; сравнить с `b.param` без учёта регистра, допуская как `chrome.exe`, так и `chrome` (добавить `.exe`, если его нет). Всё в `try/catch` → `false`.
- [ ] **Step 3: PASS** харнесса.

#### Task 9: `EventTriggers.Device.cs` — подключение устройств + список для редактора

- [ ] **Step 1: RED.** `verify_trigger_device.ps1`: `class DeviceTrigger`, `SetupDiGetClassDevs`, `SetupDiEnumDeviceInfo`, `SetupDiGetDeviceInstanceId`, `SetupDiGetDeviceRegistryProperty`, `SPDRP_FRIENDLYNAME`, `SPDRP_DEVICEDESC`, `public static List<string> DescribeDevices()`, `OrdinalIgnoreCase`, GUID'ы USB/Bluetooth/HID/MEDIA/Storage. FAIL.
- [ ] **Step 2: GREEN.** P/Invoke setupapi; перечислить классы с GUID: USB `{88BAE032-5A81-49f0-BC3D-A4FF138216D6}`, Bluetooth `{E0CBF06C-CD8B-4647-BB8A-263B43F0F974}`, HID `{4D1E55B2-F16F-11CF-88CB-001111000030}`, MEDIA `{4D36E96C-E325-11CE-BFC1-08002BE10318}`, Storage `{4D36E967-E325-11CE-BFC1-08002BE10318}`. Для каждого устройства получить instance ID и `FriendlyName`/`DeviceDesc`. `DescribeDevices()` возвращает строки формата `"<FriendlyName> (<InstanceId>)"` — именно их показывает редактор. `IsTrue(b)` возвращает true, если `b.param` (регистронезависимая подстрока) содержится в любой такой строке или в самом instance ID. Все P/Invoke обернуть в `try/finally` с `SetupDiDestroyDeviceInfoList`.
- [ ] **Step 3: PASS** харнесса.

#### Task 10: Общая верификация фазы детекторов

- [ ] **Step 1.** Прогнать все шесть `verify_trigger_*.ps1` и `verify_triggers_dispatch.ps1` → PASS.
- [ ] **Step 2.** Сборка по команде из Global Constraints → `MSBUILD_EXIT=0`.
- [ ] **Step 3.** Проверить, что ни один детектор не изменил общие файлы (`verify_presets_unchanged.ps1` → PASS, `FILES=13`, `PRESETS_IDENTICAL=True`).

---

### Task 11: `EventManager` — таймер, состояния, задержка B, гейтирование

**Files:**
- Modify: `MonitorPresetsApp\Events.cs` (заменить `EventManager` 192–218)

**Interfaces:**
- Consumes: `EventTriggers.IsTrue` (задача 3), `EventStore.Load/IsEnabled` (задача 1), `DispatcherTimer` (`System.Windows.Threading`), `HwndSource` (`System.Windows.Interop`).
- Produces: неизменный публичный контракт `Init(Action<EventBinding>)`, `SetApplying(bool)`, `Reload()`, `Dispose()`; поведение, описанное в шагах.

- [ ] **Step 1: RED-харнесс.** Создать `verify_new_triggers_manager.ps1`: проверить наличие `DispatcherTimer`, `HwndSource`, `WM_DISPLAYCHANGE` (`0x007E`), `WM_DEVICECHANGE` (`0x0219`), `lastState`, `pending`, `KeyOf`, `AddSeconds(b.delay)`, `EventTriggers.IsTrue(b)`, `if (applying) return;` (или эквивалент), `Reload` с очисткой `lastState`. Прогнать → FAIL.

- [ ] **Step 2: GREEN-правки `Events.cs`.** Добавить `using System.Windows.Threading;` и `using System.Windows.Interop;`. Реализовать:
  - Поля: `static Action<EventBinding> onFired; static DispatcherTimer timer; static Dictionary<string,bool> lastState; static Dictionary<string,DateTime> pending; static HwndSource notifyWindow; static bool applying; static int heavyDirty = 1;`.
  - `KeyOf(b)` = `(b.type ?? "") + "|" + (b.param ?? "") + "|" + (b.preset ?? "") + "|" + (b.icons ?? "")`.
  - `Heavy(b)` = `b.type == "monitor" || b.type == "device"`.
  - `Init`: сохранить колбэк, создать словари, завести `DispatcherTimer` с `Interval = TimeSpan.FromSeconds(1)` и `Tick += Tick`, `timer.Start()`; создать скрытое `HwndSource` (`HwndSourceParameters("DesktopSchematicsEvents", 0, 0)`, `parentWindow = new IntPtr(-3)`) с хуком: на `WM_DISPLAYCHANGE`/`WM_DEVICECHANGE` выставлять `heavyDirty = 1`. Первый тик увидит `heavyDirty == 1`.
  - `Tick`: прочитать `EventStore.Load().rules`; для каждого включённого правила вычислить ключ; тяжёлые правила опрашивать только если `heavyDirty == 1`, остальные — каждый тик; после прохода тяжёлых `heavyDirty = 0`. Если ключа нет в `lastState` — только записать текущее значение и `continue` (первое наблюдение, без выстрела). Переход `false → true`: пока `applying == true`, только обновить `lastState` (ни `Fire`, ни `pending` — это полное поглощение во время применения пресета); иначе для `schedule` или `delay <= 0` сразу `Fire(b)`, а для остальных `pending[key] = DateTime.Now.AddSeconds(b.delay)`. Переход `true → false`: `pending.Remove(key)`. Удалить из словарей ключи правил, которых больше нет. Затем по снимку `pending`, у которых срок наступил: удалить запись, найти правило по ключу и **свежо** вызвать `EventTriggers.IsTrue(b)` (минуя `heavyDirty`); если true — `Fire(b)`.
  - `Fire(b)`: `if (applying) return;` затем вызвать `onFired` (если не null). Возврат без выстрела при applying — поглощение истёкшей задержки.
  - `SetApplying(bool value) { applying = value; }`.
  - `Reload()`: очистить `lastState` и `pending`, выставить `heavyDirty = 1` — после правки правила состояние переснимается без выстрела.
  - `Dispose()`: остановить таймер, снять хук, `notifyWindow.Dispose()`, очистить словари и колбэк.

- [ ] **Step 3: Верификация.** `verify_new_triggers_manager.ps1` → PASS; `verify_new_triggers_model.ps1` → PASS; сборка → `MSBUILD_EXIT=0`.

---

### Task 12: Диалог правила — типизированные редакторы и задержка

**Files:**
- Modify: `MonitorPresetsApp\EventDialog.xaml` (сетка 17–53)
- Modify: `MonitorPresetsApp\EventDialog.xaml.cs` (конструктор 19–50, `TypeCombo_SelectionChanged` 79–82, `BtnOk_Click` 97–119)

**Interfaces:**
- Consumes: `EventStore.Types/TypeName/Validate` (задача 1), `MonitorService.GetMonitors()` (MMT `ShortId`), `DeviceTrigger.DescribeDevices()` (задача 9), `Process.GetProcesses()` для фокуса.
- Produces: `EventDialog.Binding` с заполненными `param` и `delay`.

- [ ] **Step 1: RED-харнесс.** Создать `verify_new_triggers_ui.ps1`: в XAML проверить имена `SchedulePanel`, `HourCombo`, `MinuteCombo`, `AddTimeButton`, `TimeList`, `IdlePanel`, `IdleCombo`, `PowerPanel`, `PowerModeCombo`, `PowerPercentBox`, `MonitorPanel`, `MonitorCombo`, `ForegroundPanel`, `ForegroundCombo`, `DevicePanel`, `DeviceCombo`, `DelayLabel`, `DelayBox`; в `.cs` — `BuildParam()`, `UpdateEditorVisibility()`, `MonitorService.GetMonitors()`, `DeviceTrigger.DescribeDevices()`, `Process.GetProcesses()`, `int.TryParse(DelayBox.Text`, отсутствие блока `Types.Length == 0`. FAIL.

- [ ] **Step 2: GREEN XAML.** Расширить сетку: добавить строки под параметры (редакторы в отдельной строке с `Grid.ColumnSpan="2"`), затем строку «Задержка, сек.» и оставить кнопки в последней строке. Каждый редактор — `StackPanel` со своим `x:Name`, `Visibility="Collapsed"` по умолчанию. `PowerPercentBox` видим только для режимов `below`/`above`; `DelayLabel`/`DelayBox` скрыты для `schedule`.

- [ ] **Step 3: GREEN code-behind.**
  - Конструктор: заполнить `HourCombo` (0..23), `MinuteCombo` (0..59), `IdleCombo` вариантами 1/5/10/15/30/60 и `IsEditable="True"`, `PowerModeCombo` элементами с `Tag` `ac`/`below`/`above` и русскими подписями, `MonitorCombo` из `MonitorService.GetMonitors()` (подпись `MonitorName + ShortId`, `Tag = ShortId`, только `Active && !Disconnected`), `ForegroundCombo` из `Process.GetProcesses()` (имя процесса + `.exe`, `IsEditable="True"`), `DeviceCombo` из `DeviceTrigger.DescribeDevices()` (`IsEditable="True"`).
  - При `binding != null` разобрать `binding.param`: `schedule` — split `,` и заполнить `TimeList`; `idle`/`foreground`/`device` — текст в комбо; `power` — режим и процент; `monitor` — `SelectByTag`. `DelayBox.Text = binding.delay.ToString()`.
  - `TypeCombo_SelectionChanged`: `UpdateEditorVisibility()` + `SetError("")`.
  - `BuildParam()`: `schedule` — join добавленных времён через `,`; `idle` — текст `IdleCombo`; `power` — `ac` либо `below:N`/`above:N`; `monitor` — `SelectedTag(MonitorCombo)`; `foreground`/`device` — введённый текст.
  - `BtnOk_Click`: убрать guard `Types.Length == 0`; собрать `param = BuildParam()`, `delay = type == "schedule" ? 0 : int.TryParse(DelayBox.Text, out d) ? d : -1`; вызвать `EventStore.Validate`; при ошибке/отрицательном `delay` — `SetError(...)`; иначе `Binding = b; DialogResult = true; Close();`.

- [ ] **Step 4: Верификация.** `verify_new_triggers_ui.ps1` → PASS; `verify_events_ui.ps1` → PASS; сборка → `MSBUILD_EXIT=0`.

---

### Task 13: Главное окно — редактирование, дублирование, карточка, Reload

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml.cs` (`EditEvent` 1146–1184, `CommitEvents` 1105–1109)

**Interfaces:**
- Consumes: `EventStore.Types`, `EventBinding.param/delay/Description` (задача 1), `EventManager.Reload()` (задача 11).

- [ ] **Step 1: RED-харнесс.** Обновить `verify_events_ui.ps1` и/или создать `verify_new_triggers_main.ps1`: проверить отсутствие `Types.Length == 0` в `EditEvent`, наличие `param = existing.param`, `delay = existing.delay` в seed дублирования, вызов `EventManager.Reload()` в `CommitEvents`, проверку `Array.IndexOf(EventStore.Types, existing.type) < 0` и `Warn(...)`. FAIL.

- [ ] **Step 2: GREEN-правки.**
  - Удалить guard «Нет доступных триггеров» из `EditEvent`.
  - Перед открытием диалога, если `existing != null && Array.IndexOf(EventStore.Types, existing.type) < 0` — `Warn(Loc.T("Неизвестное событие")); return;` (удаление через ПКМ остаётся).
  - В seed дублирования добавить `param = existing.param, delay = existing.delay`.
  - В `CommitEvents` после `EventStore.Save(...)` вызвать `EventManager.Reload()`.
  - `Description` правила уже обновлён в задаче 1 — дополнительных правок не требует.

- [ ] **Step 3: Верификация.** `verify_new_triggers_main.ps1` → PASS; сборка → `MSBUILD_EXIT=0`.

---

### Task 14: История — поле `Param` в записи и дедупликация

**Files:**
- Modify: `MonitorPresetsApp\Events.cs` (`EventRecord` 48–54)
- Modify: `MonitorPresetsApp\App.xaml.cs` (колбэк 64–97)

**Interfaces:**
- Consumes: `EventBinding.param` (задача 1).

- [ ] **Step 1: RED-харнесс.** Создать `verify_new_triggers_history.ps1`: в `EventRecord` — `public string Param { get; set; }`; в `App.xaml.cs` — `b.param`, `Param =`, сравнение `last.Param == param`; сохранение старых проверок `Type`/`Preset`/`Result`. FAIL.

- [ ] **Step 2: GREEN-правки.** Добавить `public string Param { get; set; }` в `EventRecord`. В колбэке: `string param = b.param ?? "";`; дедупликация `duplicate = last.Type == type && last.Preset == presetName && last.Param == param && last.Result == result;`; в новой записи `Param = param`. Старые записи без поля загружаются как `null` — это не ломает чтение.

- [ ] **Step 3: Верификация.** `verify_new_triggers_history.ps1` → PASS; сборка → `MSBUILD_EXIT=0`.

---

### Task 15: Интеграция, полный прогон, деплой

**Files:**
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_no_old_triggers.ps1` (переписать проверки: ровно шесть новых типов, старых нет, слушатели и задержка есть)
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_events_manager.ps1` (снять проверки «нет таймера», заменить на проверки нового менеджера)
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\run_verify_all.ps1` (добавить все новые харнессы)
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\deploy_restart.ps1` — только если изменился путь EXE (обычно нет)

**Interfaces:**
- Consumes: все предыдущие задачи.

- [ ] **Step 1.** Переписать `verify_no_old_triggers.ps1` и `verify_events_manager.ps1` под новое состояние; прогнать → PASS.
- [ ] **Step 2.** Дополнить `run_verify_all.ps1` списком: `verify_no_old_triggers`, `verify_events_model`, `verify_new_triggers_model`, `verify_events_manager`, `verify_new_triggers_manager`, `verify_events_ui`, `verify_new_triggers_ui`, `verify_new_triggers_main`, `verify_events_localization`, `verify_triggers_dispatch`, шесть `verify_trigger_*`, `verify_new_triggers_history`, `verify_event_toggle_menu`, `verify_event_clear_button`, `verify_event_history_button`, `verify_no_event_buttons`, `verify_presets_unchanged`.
- [ ] **Step 3.** Прогнать раннер → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.
- [ ] **Step 4.** Сборка → `MSBUILD_EXIT=0`.
- [ ] **Step 5.** Деплой → `hash match: True`; отдельно отчитаться о результате.
