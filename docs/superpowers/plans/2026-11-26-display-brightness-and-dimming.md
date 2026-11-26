# Управление яркостью и затемнение мониторов — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить в редактор «Схемы» два независимых значения на монитор — реальную яркость (DDC/CI или WMI) и искусственное затемнение полупрозрачным слоем, с сохранением в схеме, применением по кнопке «Применить» и временным снятием затемнения на мониторе с активным окном.

**Architecture:** `DisplayService` инкапсулирует поиск монитора, определение типа яркости и чтение/запись значения; `DimOverlayManager` держит по одному click-through окну на монитор; редактор хранит значения в `EditableMonitor` и пишет их в дополнительные поля `MonitorRef`, не меняя `.cfg` и профили.

**Tech Stack:** C# 5 / WPF / .NET Framework 4.8, P/Invoke `user32.dll`, `dxva2.dll`, WMI через `System.Management`, PowerShell-харнесы `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-26-display-brightness-and-dimming-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; логи/имена файлов — на русском.
- C# 5 без синтаксиса C# 6+, классический MSBuild, AnyCPU, `Prefer32Bit=false`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` напрямую.
- Не менять формат `.cfg`, `app.profiles.json`, событий и горячих клавиш.
- Не нажимать «Применить» и не перестраивать мониторы в диагностических проверках.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- Успех сборки: `MSBUILD_EXIT=0`; успех харнесов: `HARNESS_FAIL=0`, все `*_FAIL=0`.

## Review Focus

1. **Неподдерживаемый монитор:** ползунок и поле яркости неактивны, подсказка честно говорит «не поддерживается», затемнение продолжает работать → тест `display_editor.unsupportedDisabled` в задаче 3.
2. **Старая схема без новых полей:** загружается без исключения, значения берутся из текущего состояния → `display_storage.oldScheme` в задаче 3.
3. **Некорректный ввод 0–100:** пустое поле, буквы, 150 и -5 не ломают ползунок и не пишут мусор в схему → `display_editor.clamp` в задаче 3.
4. **Несколько мониторов с отрицательными координатами и разным DPI:** слой покрывает свой экран и не перехватывает ввод → `display_overlay.clickThrough` и `display_overlay.multiMonitor` в задаче 2.
5. **Фокус перешёл на затемнённый монитор:** слой на нём временно скрыт, сохранённое значение не изменилось, при уходе фокуса слой восстановлен → `display_overlay.focusAutoClear` в задаче 2.
6. **Ошибка DDC/CI или WMI:** приложение не падает, состояние показывается честно, слой затемнения снимается при выходе → `display_service.noCrash` в задаче 1 и `display_overlay.cleanup` в задаче 2.

---

### Task 1: Сервис определения и управления яркостью

**Files:**
- Create: `Desktop Schematics\Services.Display.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj` (reference `System.Management`)
- Test: `tests\verify_display_service.ps1`

**Interfaces:**
- Consumes: `MonitorInfo.Name`, `.ShortId`, `.MonitorId` из `Services.Monitors.cs`.
- Produces: `BrightnessKind { None, DdcCi, Wmi }`, `BrightnessInfo { Kind, Current }`, `DisplayService.GetBrightnessInfo(MonitorInfo) -> BrightnessInfo`, `DisplayService.GetBrightness(MonitorInfo) -> int` (-1 если недоступна), `DisplayService.SetBrightness(MonitorInfo, int) -> bool`, `DisplayService.KindText(BrightnessKind) -> string`.

- [ ] **Step 1: RED-харнес.** Создать `tests\verify_display_service.ps1` на `Verify-Lib.ps1`, который проверяет в `Src 'Services.Display.cs'`: `enum BrightnessKind` с `DdcCi` и `Wmi`; `GetPhysicalMonitorsFromHMONITOR`; `GetMonitorBrightness`; `SetMonitorBrightness`; `GetMonitorCapabilities`; `DestroyPhysicalMonitors`; `WmiMonitorBrightness` и `WmiMonitorBrightnessMethods`; `GetBrightnessInfo`, `GetBrightness`, `SetBrightness`, `KindText`; что `SetBrightness` ограничивает значение 0..100; что каждый P/Invoke в `try/catch` и `return false` при ошибке (`display_service.noCrash`).

- [ ] **Step 2: RED.** Запустить `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_display_service.ps1'`. Expected: `HARNESS_FAIL>0`,Failure `display_service.*`, файл отсутствует.

- [ ] **Step 3: Реализация.** Создать `Services.Display.cs` с P/Invoke `EnumDisplayMonitors`, `GetMonitorInfo` (`MONITORINFOEX`), `EnumDisplayDevices`, `GetPhysicalMonitorsFromHMONITOR`, `GetMonitorCapabilities`, `GetMonitorBrightness`, `SetMonitorBrightness`, `DestroyPhysicalMonitors`. Сопоставлять `HMONITOR` с `MonitorInfo.Name` через `GetMonitorInfo`. DDC/CI — основной путь; при отсутствии `MC_CAPS_BRIGHTNESS` или ошибке — WMI через `System.Management`, затем `None`. Кэшировать тип по `MonitorId`/`Name`. `KindText` возвращает `«DDC/CI»`, `«WMI»`, `«не поддерживается»`. Добавить `<Reference Include="System.Management" />` в `.csproj`.

- [ ] **Step 4: GREEN.** Power Shell харнес и сборка: `tests\verify_display_service.ps1` → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 5: Commit.** `git add` только новые/изменённые файлы задачи, `git commit -m "feat: DDC/CI and WMI brightness service"`.

---

### Task 2: Слой искусственного затемнения

**Files:**
- Create: `Desktop Schematics\DimOverlay.cs`
- Test: `tests\verify_display_overlay.ps1`

**Interfaces:**
- Consumes: `System.Windows.Rect` (физические координаты монитора), `double` масштаб преобразования.
- Produces: `DimOverlayManager()`; `Apply(string id, int value, Rect bounds, double scale)`; `UpdateFocused()`; `CloseAll()`; внутренний `DimOverlayWindow`. `Apply` запоминает целевое значение по `id`; `UpdateFocused` временно скрывает слой на мониторе с активным окном и восстанавливает сохранённые значения на остальных.

- [ ] **Step 1: RED-харнес.** `tests\verify_display_overlay.ps1` проверяет в `Src 'DimOverlay.cs'`: `WindowStyle = WindowStyle.None`; `AllowsTransparency = true`; `ShowInTaskbar = false`; `ShowActivated = false`; `IsHitTestVisible = false`; `Topmost = true`; `WS_EX_TRANSPARENT` и `WS_EX_NOACTIVATE` в `CreateParams`/`SetWindowLong`; `Opacity` считается как `1 - value / 100.0`; при `value == 100` вызывается `Hide()`; `CloseAll()` закрывает все окна (`display_overlay.cleanup`); в `Apply` используется `TransformFromDevice` (`display_overlay.multiMonitor`); `IsHitTestVisible = false` и `WS_EX_TRANSPARENT` (`display_overlay.clickThrough`); `UpdateFocused` использует `GetForegroundWindow`, `GetWindowRect`, `MonitorFromRect` и `DispatcherTimer` с интервалом 500 (`display_overlay.focusAutoClear`).

- [ ] **Step 2: RED.** Запустить харнес. Expected: `HARNESS_FAIL>0`, `display_overlay.*` FAIL.

- [ ] **Step 3: Реализация.** `DimOverlayManager` содержит `Dictionary<string, DimOverlayWindow>` и словарь целевых значений по `id`; `Apply` создаёт окно при первом вызове, обновляет `Left/Top/Width/Height` из `bounds` через `TransformFromDevice`, запоминает значение и ставит `Opacity`, при 100 скрывает. `DimOverlayWindow` обрабатывает `SourceInitialized` и выставляет extended style через `WindowInteropHelper.Handle` + `SetWindowLongPtr`. `UpdateFocused` определяет активный монитор через `GetForegroundWindow`/`GetWindowRect`/`MonitorFromRect`/`GetMonitorInfo`, на нём скрывает слой, на остальных восстанавливает сохранённое значение; `DispatcherTimer` 500 мс запускает проверку. `CloseAll` закрывает и очищает словари.

- [ ] **Step 4: GREEN.** `tests\verify_display_overlay.ps1` → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 5: Commit.** `git commit -m "feat: click-through dimming overlay per monitor"`.

---

### Task 3: Поля в редакторе схемы и сохранение в схеме

**Files:**
- Modify: `Desktop Schematics\Services.cs` (`EditableMonitor`), `Desktop Schematics\Services.Capture.cs` (`MonitorRef`), `Desktop Schematics\MainWindow.Scheme.cs`, `Desktop Schematics\EventDialog.xaml` (только проверка отсутствия новых чекбоксов)
- Test: `tests\verify_display_editor.ps1`, `tests\verify_display_storage.ps1`

**Interfaces:**
- Consumes: `DisplayService.GetBrightnessInfo` / `KindText` из задачи 1.
- Produces: `EditableMonitor.Brightness` (int, -1 = нет), `.Dimming` (int 0..100), `.BrightnessKind`; `MonitorRef.brightness`, `.dimming`; `SchemeSnapshot()` копирует новые поля; `SaveScheme()` пишет их в `MonitorRef`; `OpenSchemeInEditor()` читает их из `Scheme.monitors`.

- [ ] **Step 1: RED-харнесы.** `verify_display_editor.ps1`: в `Src 'Services.cs'` — поля `Brightness`, `Dimming`, `BrightnessKind`; в `Src 'MainWindow.Scheme.cs'` — `Slider`, `TextBox`, синхронизация в обе стороны (`ValueChanged` → `TextBox`, `LostFocus`/`KeyDown` → `Slider`), `KindText` в `ToolTip`, `IsEnabled = false` для неподдерживаемой яркости, clamp 0..100 (`display_editor.clamp`), нет новых чекбоксов в `EventDialog.xaml` (`display_editor.noEventCheckbox`). `verify_display_storage.ps1`: `MonitorRef` содержит `brightness`/`dimming`; `SchemeSnapshot` копирует их; `SaveScheme` присваивает `mr.brightness`/`mr.dimming`; `OpenSchemeInEditor` читает их; отсутствие полей в старой схеме не ломает загрузку (`display_storage.oldScheme`).

- [ ] **Step 2: RED.** Запустить оба харнеса. Expected: FAIL по большинству проверок.

- [ ] **Step 3: Реализация.** Добавить поля в `EditableMonitor` и `MonitorRef`. В `BuildEditorPanel` после `controlsRow` добавить двухколоночный `Grid`: слева «Яркость ⓘ» + `TextBox` + `Slider`, справа «Затемнение» + `TextBox` + `Slider`. При недоступной яркости `IsEnabled=false`, текст «—». Обновлять `emLocal.Brightness/Dimming` из обоих контролов с ограничением 0..100. В `OpenSchemeInEditor` искать `MonitorRef` по `monitorId` → `name` → `shortId` и подставлять значения, иначе брать текущие из `DisplayService`. В `SchemeSnapshot` и `SaveScheme` переносить значения. Не добавлять чекбоксы в диалог события.

- [ ] **Step 4: GREEN.** Оба харнеса `HARNESS_FAIL=0`; `MSBUILD_EXIT=0`.

- [ ] **Step 5: Commit.** `git commit -m "feat: brightness and dimming controls in scheme editor"`.

---

### Task 4: Применение значений и очистка слоёв

**Files:**
- Modify: `Desktop Schematics\MainWindow.Scheme.cs`, `Desktop Schematics\MainWindow.xaml.cs`
- Test: `tests\verify_display_apply.ps1`

**Interfaces:**
- Consumes: `DisplayService.SetBrightness` (задача 1), `DimOverlayManager.Apply/CloseAll` (задача 2), `SchemeSnapshot()` (задача 3).
- Produces: поведение кнопки «Применить» для яркости/затемнения; `displayOverlays.CloseAll()` при закрытии окна.

- [ ] **Step 1: RED-харнес.** `verify_display_apply.ps1` проверяет: в `BtnApplyScheme_Click` есть вызов `DisplayService.SetBrightness` и `DimOverlayManager.Apply`; вызовы в фоновой задаче `Task.Run` (не в UI-потоке); `Dispatcher.Invoke` для обновления слоёв; `CloseAll` в обработчике закрытия `MainWindow`; при ошибке яркости статус не становится «применено» (`display_apply.honestStatus`).

- [ ] **Step 2: RED.** Запустить харнес. Expected: FAIL.

- [ ] **Step 3: Реализация.** В `BtnApplyScheme_Click` после цикла применяем `SetBrightness` для каждого `EditableMonitor` с `Brightness >= 0`, в `try/catch` логируем ошибки; в `Dispatcher.Invoke` после `Task.Run` вызываем `displayOverlays.Apply` для всех мониторов и обновляем статус. Поле `readonly DimOverlayManager displayOverlays` в `MainWindow`, закрытие через `Closing +=` в конструкторе. Не нажимать «Применить» в проверках.

- [ ] **Step 4: GREEN.** `verify_display_apply.ps1` → `HARNESS_FAIL=0`; `MSBUILD_EXIT=0`; `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.

- [ ] **Step 5: Commit.** `git commit -m "feat: apply brightness and dimming with scheme"`.

---

### Task 5: Релиз 0.0.16b

**Files:**
- Modify: `build\version.txt`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `CHANGELOG.md`, `docs\superpowers\HANDOFF.md`, `docs\superpowers\ROADMAP.md`
- Test: `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_graph_extractor.ps1`

**Interfaces:**
- Consumes: результаты задач 1–4.
- Produces: `VERSION=0.0.16`, `SUFFIX=b`, `ASSEMBLY=0.0.16`; установщик `DS_0.0.16b_setup.exe`.

- [ ] **Step 1: RED.** Обновить ожидания версии в `verify_app_version.ps1` и `verify_installer.ps1` до `0.0.16b`; запустить — Expected: FAIL на текущей версии.

- [ ] **Step 2: GREEN.** `build\version.txt` → `build\set_version.ps1`; обновить `.iss`, README, spec, CHANGELOG, HANDOFF, ROADMAP; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\build_installer.ps1` → `SETUP_NAME=DS_0.0.16b_setup.exe`; `build\deploy_restart.ps1` → `hash match: True`; граф `graphify-local\run.py update <root> --force`, удалить служебные файлы графа; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 3: Commit.** `git commit -m "Release 0.0.16b: monitor brightness and dimming"`.

## Self-review

- Spec coverage: DDC/CI, WMI, автоопределение, подсказка типа, отключение яркости, независимое затемнение, значение по умолчанию 100/0, сохранение в схеме, изменения только в карточке монитора, отказ от гаммы — покрыты задачами 1–4.
- Step scan: каждый шаг задаёт один файл/одну проверку; произвольных «TBD» нет.
- Type consistency: `BrightnessKind`, `EditableMonitor.Brightness/Dimming`, `MonitorRef.brightness/dimming`, `DisplayService.*` и `DimOverlayManager.*` используются одинаково во всех задачах.
- Review Focus: шесть пунктов закреплены тестами в задачах 1–3.
- Proportion: план короче кода; тела алгоритмов не переписаны, кроме контрактов P/Invoke.
