# Подменю «Значки» и «Окна» в меню трея — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить в контекстное меню иконки трея два подменю — «Значки» и «Окна» — с выбором сохранённой раскладки без открытия главного окна; значки применяются только как значки, окна — только как окна.

**Architecture:** Всё монтируется в `App.CreateTray()` (`Desktop Schematics\App.xaml.cs:431-515`). Динамическая зона меню (между разделителем после «Открыть» и пунктом «Тема») уже перестраивается при каждом `Opening`; два подменю создаются в этой зоне и пересоздаются вместе со списком пресетов. Клик по значку идёт через существующий `ApplyPresetInBackground(null, "tray icons", true, имя, …)` (внутри уже есть шлагбаум `TryBeginApply`, мониторы не трогаются). Клик по окну вызывает новый метод-обёртку с `WindowLayoutStore.Restore(WindowLayoutStore.Load(имя))` на потоке UI.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, WinForms `NotifyIcon` + `ContextMenuStrip`; PowerShell 5.1-харнессы (только ASCII, русские строки через `U()`); MSBuild + Inno Setup.

**Spec:** `docs/superpowers/specs/2026-11-21-tray-icon-window-menus-design.md`

## Global Constraints

- Ответы пользователю и интерфейс — только на русском; логи и имена файлов остаются на русском.
- `.ps1` — только ASCII, без `Format-Table`; русские строки собираются функцией `U()` из кодов символов.
- C# 5: никакого синтаксиса C# 6+ (никаких `$"..."`, `nameof`, expression-bodied members, null-conditional `?.`). Замыкания: имя цикла копируется в локальную переменную перед `delegate`.
- Проект классический (не SDK-стиля), AnyCPU, `Prefer32Bit=false`.
- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json` — напрямую и через харнессы только чтение.
- Не нажимать кнопку «Применить» и не перестраивать мониторы во время проверок.
- Коммит **не делать** — пользователь не просил коммит для этой задачи.
-tools-gate: запрещены `Remove-Item -Recurse` (использовать `[System.IO.Directory]::Delete(path,$true)`) и `git log --format=...`.
- Критерии успеха: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`.

## Review Focus

- **Пустой список раскладок.** Пользователь открывает «Значки» или «Окна», когда ничего не сохранено → неактивная надпись `(нет раскладок)` / `(no layouts)`, не пустое подменю и не исключение. Тест: `tray.empty.*` в Task 1.
- **Замыкание C# 5.** Несколько раскладок в списке; без копирования имени в локальную переменную все пункты получат последнее имя. Тест: `tray.closure.copy` в Task 1.
- **Повторное открытие меню.** Меню открывается десятки раз; неочищенные `DropDownItems` у старых подменю копятся → утечка. Тест: `tray.dropdown.cleanup` в Task 1.
- **Английский язык интерфейса.** Заголовки и заглушка переводятся; absence ключа создаёт crash/сырой русский текст. Тесты: `tray.headers.*`, `tray.loc.enKey` в Task 1.
- **Окна не должны трогать мониторы.** Выбор раскладки окон не должен применять текущий пресет мониторов. Тест: `tray.windows.noMonitors` в Task 1.

---

### Task 1: RED-харнесс и регистрация в агрегаторе

**Files:**
- Create: `tests\verify_tray_layouts.ps1`
- Modify: `tests\run_verify_all.ps1:52-53` (добавить имя в массив `$harnesses`)

**Interfaces:**
- Consumes: исходники `Desktop Schematics\App.xaml.cs` и `Desktop Schematics\Settings.cs` (только чтение).
- Produces: харнесс с exit code = числу FAIL; зарегистрирован в агрегаторе. Ожидаемые имена методов, которые он проверяет: `void ApplyIconLayoutFromTray(string name)`, `void ApplyWindowLayoutFromTray(string name)`, `ToolStripMenuItem MakeLayoutSubmenu(string title, List<string> names, Action<string> onPick)`.

- [ ] **Step 1: Создать `tests\verify_tray_layouts.ps1`**

Шаблон: `$repo = Split-Path -Parent $PSScriptRoot`; `$ErrorActionPreference='Stop'`; `Check([bool]$ok,[string]$name)` печатает `PASS`/`FAIL` и инкрементирует `$script:fail`; `U([int[]]$codes)` собирает строку; `ReadText($p)` — `[System.IO.File]::ReadAllText($p, [System.Text.Encoding]::UTF8)`; в конце `Write-Output ('LAYOUTS_FAIL=' + $script:fail)` и `exit $script:fail`. Русские литералы объявить через `U()`:
  - `$icons` = `Значки` → `0x0417,0x043D,0x0430,0x0447,0x043A,0x0438`
  - `$windows` = `Окна` → `0x041E,0x043A,0x043D,0x0430`
  - `$emptyRu` = `(нет раскладок)` → `0x28,0x043D,0x0435,0x0442,0x20,0x0440,0x0430,0x0441,0x043A,0x043B,0x0430,0x0434,0x043E,0x043A,0x29`
  - `$q = [string][char]34`

Поместить проверки (все — по тексту исходников):

| Имя проверки | Условие |
|---|---|
| `tray.submenu.icons` | `$app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $icons + $q` |
| `tray.submenu.windows` | `$app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $windows + $q` |
| `tray.icons.list` | `$app.Contains('IconLayoutStore.List()')` |
| `tray.windows.list` | `$app.Contains('WindowLayoutStore.List()')` |
| `tray.icons.apply` | тело `ApplyIconLayoutFromTray` содержит `ApplyPresetInBackground(null, "tray icons", true` |
| `tray.icons.noMonitors` | тело `ApplyIconLayoutFromTray` НЕ содержит `MonitorService.ApplyPreset` |
| `tray.windows.restore` | тело `ApplyWindowLayoutFromTray` содержит `WindowLayoutStore.Restore(WindowLayoutStore.Load(` |
| `tray.windows.noMonitors` | тело `ApplyWindowLayoutFromTray` НЕ содержит `MonitorService.ApplyPreset` |
| `tray.dropdown.cleanup` | `$app.Contains('while (mi.DropDownItems.Count > 0)')` |
| `tray.closure.copy` | `$app.Contains('string picked = n;')` |
| `tray.empty.localized` | `$app.Contains('Loc.T(' + $q + $emptyRu + $q + ')')` |
| `tray.loc.enKey` | `$settings.Contains($emptyRu)` И `$settings.Contains('(no layouts)')` |
| `tray.headers.localized` | `$app.Contains('Loc.T(' + $q + $icons + $q + ')')` И то же для `$windows` |

Извлечение тела метода — функция `MethodBody($src,$sig)` через `[regex]::Match($src, 'void ' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}')`, вернуть `$m.Groups[1].Value` или `''`.

- [ ] **Step 2: Проверить, что харнесс падает (RED)**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: exit code > 0, большинство проверок `FAIL` (методов и ключа ещё нет).

- [ ] **Step 3: Зарегистрировать харнесс в агрегаторе**

В `tests\run_verify_all.ps1` в массиве `$harnesses` между `'verify_behavior.ps1',` и `'verify_cleanup.ps1'` добавить строку `  'verify_tray_layouts.ps1',`.

- [ ] **Step 4: Подтвердить RED через агрегатор**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1' *>&1 | Select-String -Pattern 'LAYOUTS_FAIL|HARNESS_FAIL'`
Expected: `LAYOUTS_FAIL=>0`, `HARNESS_FAIL=>0`.

### Task 2: Реализация подменю (GREEN)

**Files:**
- Modify: `Desktop Schematics\App.xaml.cs:20-30` (поля/константы при необходимости), `:469-513` (`Opening`-обработчик), `:476-481` (цикл очистки), `:529-535` (рядом с `MakeItem`)
- Modify: `Desktop Schematics\Settings.cs` (En-словарь, рядом с ключами раскладок ~строка 279 или в блоке назначений ~558)

**Interfaces:**
- Consumes: `IconLayoutStore.List()` (`Services.Store.cs:397`), `WindowLayoutStore.List()` / `Load()` (`Services.Windows.cs:264-281`), `WindowLayoutStore.Restore(WindowLayout)` (`Services.Windows.cs:459`), `ApplyPresetInBackground(Preset, string, bool, string, Action<string>)` (`App.xaml.cs:272`), `MakeItem(string, EventHandler, bool)`, `HotkeyStatus(string)`, `Loc.T(string)`.
- Produces: три новых метода в `App`: `void ApplyIconLayoutFromTray(string name)`, `void ApplyWindowLayoutFromTray(string name)`, `ToolStripMenuItem MakeLayoutSubmenu(string title, List<string> names, Action<string> onPick)`; En-ключ `(нет раскладок)` → `(no layouts)`.

- [ ] **Step 1: Добавить En-ключ в `Settings.cs`**

В словарь `En` добавить `{ "(нет раскладок)", "(no layouts)" },`. Ключи `Значки`/`Окна` уже есть (`Settings.cs:235-236`) — не дублировать.

- [ ] **Step 2: Добавить три метода-помощника в `App.xaml.cs` рядом с `MakeItem` (строки 529-535)**

Сигнатуры ровно такие, как в Interfaces. Тела:

`MakeLayoutSubmenu`: создать `new ToolStripMenuItem(title)`; у `sub.DropDown` скопировать `BackColor`/`ForeColor` из `trayMenu`; если `names == null || names.Count == 0` — добавить `MakeItem(Loc.T("(нет раскладок)"), null, false)`; иначе в цикле `foreach (string n in names)` сделать `string picked = n;` и добавить `MakeItem(picked, delegate { onPick(picked); })`; вернуть `sub`.

`ApplyIconLayoutFromTray(string name)`: вызвать `ApplyPresetInBackground(null, "tray icons", true, name, delegate(string result) { Log.Write("tray icons applied: " + name + " " + result); });`. Никаких вызовов `MonitorService` — метод уже сам грузит только `IconLayoutStore.Load(iconLayout)` при `p == null`.

`ApplyWindowLayoutFromTray(string name)`: в `try` — `WindowLayout layout = WindowLayoutStore.Load(name);`, если `null` → `Log.Write("tray window layout not found: " + name); return;`; иначе `int moved = WindowLayoutStore.Restore(layout);`, `HotkeyStatus(Loc.T("Перемещено") + " " + moved)`, `Log.Write("tray windows restored: " + name + " (" + moved + ")")`. В `catch (Exception ex)` — `Log.Write("tray window restore error: " + ex);`. Вызывать на потоке UI (клики `ContextMenuStrip` приходят на нём). `MonitorService.ApplyPreset` НЕ вызывать.

- [ ] **Step 3: Усилить очистку динамических пунктов в `Opening`**

В цикле `for (int i = themeIdx - 1; i >= 2; i--)` (строки 476-481) после `trayMenu.Items.RemoveAt(i)` и перед `old.Dispose()` добавить:
```csharp
ToolStripMenuItem mi = old as ToolStripMenuItem;
if (mi != null && mi.HasDropDownItems)
{
    while (mi.DropDownItems.Count > 0)
    {
        ToolStripItem child = mi.DropDownItems[0];
        mi.DropDownItems.RemoveAt(0);
        child.Dispose();
    }
}
```

- [ ] **Step 4: Вставить подменю в динамическую зону `Opening`**

После блока с пресетами (после `trayMenu.Items.Insert(idx++, new ToolStripSeparator());`, строка 512) добавить:
```csharp
trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Значки"),
    IconLayoutStore.List(), ApplyIconLayoutFromTray));
trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Окна"),
    WindowLayoutStore.List(), ApplyWindowLayoutFromTray));
```
Порядок: пресеты → разделитель → Значки → Окна → (существующий themeItem). Пункты попадают в диапазон, очищаемый циклом из Step 3.

- [ ] **Step 5: Прогнать харнесс (GREEN)**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: все проверки `PASS`, `LAYOUTS_FAIL=0`, exit code 0.

- [ ] **Step 6: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0` (допустимы штатные предупреждения MSB3644/MSB3270).

### Task 3: Интеграция, проверки и деплой

**Files:**
- Modify: `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\progress.md` (леджер)
- Modify (только пересборкой): корневой `Desktop Schematics.exe` и `graphify-out\*` при необходимости

**Interfaces:**
- Consumes: результаты Task 1 и Task 2.
- Produces: зелёный агрегатор, обновлённый exe, запущенное приложение, записи в леджере.

- [ ] **Step 1: Полный прогон харнессов**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1' *>&1 | Tee-Object -FilePath 'C:\Users\VRMX\AppData\Local\Temp\opencode\run_verify_tray.log' | Select-String -Pattern 'LAYOUTS_FAIL|HARNESS_FAIL|FILES=|PRESETS_IDENTICAL|^FAIL '`
Expected: `LAYOUTS_FAIL=0`, `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, ни одной строки `FAIL `.

- [ ] **Step 2: Проверка ASCII нового харнесса**

Run:
```powershell
$b=[IO.File]::ReadAllBytes((Resolve-Path 'tests\verify_tray_layouts.ps1'));
'NON_ASCII=' + @($b | Where-Object { $_ -gt 127 }).Count
```
Expected: `NON_ASCII=0`.

- [ ] **Step 3: Деплой**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'`
Expected: `hash match: True`, в выводе процесс `Desktop Schematics` с заголовком containing `0.0.4 beta`.

- [ ] **Step 4: Обновить леджер**

Дописать в `progress.md` короткую запись: дизайн и план приняты, проверки зелёные, MSBUILD_EXIT=0, деплой hash match True, GUI визуально не проверялся, коммит не делался.

## Self-Review (заполняется автором плана)

- **Spec coverage:** все цели дизайна покрыты: подменю (Task 2 Step 4), обновление списков (Task 2 Step 4 через `Opening`), значки только значки (Task 2 Step 2 + `tray.icons.*`), окна только окна (Task 2 Step 2 + `tray.windows.*`), пустые списки (Task 2 Step 2 + `tray.empty.*`), локализация (Task 2 Step 1), формат данных не меняется (нет задач на изменение формата).
- **Review Focus:** все пять строк имеют тест в Task 1; см. таблицу проверок.
- **Type consistency:** имена методов и сигнатуры одинаковы в Interfaces Task 1, Task 2 и в проверках харнесса.
- **Proportion:** план короче кода не является транскриптом — тела даны только для нетривиальных алгоритмов (`MakeLayoutSubmenu`, очистка `DropDownItems`), остальное — сигнатуры и точные значения.
