# Подменю «Пресеты» в трее Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить плоский список пресетов в меню трея одним пунктом «Пресеты» с выпадающим списком, сохранив текущее поведение выбора.

**Architecture:** `App.CreateTray()` продолжает перестраивать динамическую зону при каждом `Opening`. Список имён пресетов передаётся в обобщённый `MakeLayoutSubmenu` (добавлен параметр `emptyText`), а применение выносится в `ApplyPresetFromTray(string name)`. Подменю «Пресеты» вставляется перед «Значки»/«Окна»; старый инлайн-foreach и лишний разделитель удаляются.

**Tech Stack:** C# 5 / .NET Framework 4.8 / WPF + WinForms `ContextMenuStrip`; тесты — PowerShell 5.1 харнессы.

**Spec:** `docs/superpowers/specs/2026-11-21-tray-presets-submenu-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; все русские строки в `Loc.En`.
- `.ps1` — только ASCII, русские строки собираются через `U()`; без `Format-Table`.
- C# 5 / .NET Framework 4.8 / AnyCPU; замыкания копируют переменную цикла в локальную (`string picked = n;`).
- `presets\` (13 файлов), `app.settings.json`, `app.events.json` не трогать.
- Не нажимать кнопку «Применить» во время проверок.
- GUI визуально не проверять: AX-дерево не раскрывает внутренние элементы вкладок.
- Коммит НЕ делать без отдельной явной просьбы.

## Review Focus

- Пустой список пресетов: подменю «Пресеты» есть, внутри неактивная надпись «(нет пресетов)» → тест `tray.presets.emptyLocalized` в Task 1.
- Старый плоский список полностью убран, разделитель между «Пресеты» и «Значки» не появляется → тесты `tray.presets.noFlatItems`, `tray.presets.noSeparatorBetweenLayouts` в Task 1.
- Выбор пресета сохраняет шлагбаум `trayApplying` и вызов `ApplyPresetInBackground(p, "tray", true, iconLayout, ...)` → тесты `tray.presets.apply`, `tray.presets.guard` в Task 1.
- Подменю очищается и Dispose-ится при повторном `Opening` → уже существующий тест `tray.dropdown.cleanup` в Task 1.
- Английский режим: заголовок «Presets» и плейсхолдер `(no presets)` локализованы → тест `tray.presets.emptyLocalized` в Task 1.

---

### Task 1: RED-харнесс для подменю «Пресеты»

**Files:**
- Modify: `tests/verify_tray_layouts.ps1`
- Test: `tests/verify_tray_layouts.ps1`

**Interfaces:**
- Consumes: текущие 13 проверок харнесса и `MethodBody($src,$sig)` (`void <sig>\([^)]*\)\s*\{([\s\S]*?)\n        \}`).
- Produces: 8 новых проверок, ожидаемый RED — `LAYOUTS_FAIL=8`, exit 8.

- [ ] **Step 1: Добавить русские строки и переменные в харнесс**

В `tests/verify_tray_layouts.ps1` после `$windows` добавить:
```powershell
$presets = U @(0x041F,0x0440,0x0435,0x0441,0x0435,0x0442,0x044B)
$emptyPresetsRu = U @(0x28,0x043D,0x0435,0x0442,0x20,0x043F,0x0440,0x0435,0x0441,0x0435,0x0442,0x043E,0x0432,0x29)
```
`$presets` = «Пресеты», `$emptyPresetsRu` = `(нет пресетов)`.

- [ ] **Step 2: Добавить 8 RED-проверок перед финальным `Write-Output`**

```powershell
$createBody = MethodBody $app 'CreateTray'

# 1. Подменю смонтировано с локализованными заголовком и плейсхолдером.
Check ($app.Contains('MakeLayoutSubmenu(Loc.T(' + $q + $presets + $q +
       '), presetNames, ApplyPresetFromTray, Loc.T(' + $q + $emptyPresetsRu + $q + '))')) 'tray.presets.submenu'

# 2. Плоский список пресетов удалён.
Check (-not $createBody.Contains('foreach (Preset pr in presets)') -and
       -not $createBody.Contains('MakeItem(prName')) 'tray.presets.noFlatItems'

# 3. Порядок: Пресеты перед Значки.
$ixPresets = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $presets + $q)
$ixIcons = $app.IndexOf('MakeLayoutSubmenu(Loc.T(' + $q + $icons + $q)
Check ($ixPresets -ge 0 -and $ixIcons -ge 0 -and $ixPresets -lt $ixIcons) 'tray.presets.order'

# 4. Между Пресеты и Значки нет разделителя.
if ($ixPresets -ge 0 -and $ixIcons -ge $ixPresets) {
  $between = $app.Substring($ixPresets, $ixIcons - $ixPresets)
} else {
  $between = ''
}
Check (-not $between.Contains('new ToolStripSeparator()')) 'tray.presets.noSeparatorBetweenLayouts'

# 5. Применение пресета вынесено в отдельный метод.
$presetBody = MethodBody $app 'ApplyPresetFromTray'
Check ($presetBody.Contains('PresetStore.LoadAll()') -and
       $presetBody.Contains('ApplyPresetInBackground(p, "tray", true')) 'tray.presets.apply'

# 6. Шлагбаум сохраняется.
Check ($presetBody.Contains('if (trayApplying)') -and
       $presetBody.Contains('trayApplying = false')) 'tray.presets.guard'

# 7. Плейсхолдер локализован.
Check ($app.Contains('Loc.T(' + $q + $emptyPresetsRu + $q + ')') -and
       $settings.Contains($emptyPresetsRu) -and $settings.Contains('(no presets)')) 'tray.presets.emptyLocalized'

# 8. Обобщённый помощник принимает текст для пустого списка.
Check ($app.Contains('string emptyText') -and
       $app.Contains('if (string.IsNullOrEmpty(emptyText))')) 'tray.presets.helperSignature'
```

- [ ] **Step 3: Запустить харнесс и подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: 13 PASS / 8 FAIL, `LAYOUTS_FAIL=8`, exit 8. Все 8 FAIL — новые проверки.

- [ ] **Step 4: Зафиксировать RED в леджере**

Добавить в `%TEMP%\opencode\sdd-new-triggers\progress.md` строку про RED-прогон (21 проверка, 8 FAIL). Коммит не делать.

---

### Task 2: GREEN — модель, харнесс-помощник и CreateTray

**Files:**
- Modify: `Desktop Schematics\Settings.cs`
- Modify: `Desktop Schematics\App.xaml.cs`
- Test: `tests/verify_tray_layouts.ps1`

**Interfaces:**
- Consumes: 8 RED-проверок из Task 1.
- Produces: `MakeLayoutSubmenu(..., string emptyText = null)`, `void ApplyPresetFromTray(string name)`, подменю «Пресеты» в `CreateTray()`.

- [ ] **Step 1: Локализация плейсхолдера**

В `Desktop Schematics\Settings.cs` в `Loc.En` рядом с `{ "Пресеты", "Presets" }` добавить:
```csharp
{ "(нет пресетов)", "(no presets)" },
```

- [ ] **Step 2: Обобщить `MakeLayoutSubmenu`**

В `Desktop Schematics\App.xaml.cs` заменить сигнатуру:
```csharp
ToolStripMenuItem MakeLayoutSubmenu(string title, List<string> names, Action<string> onPick)
```
на
```csharp
ToolStripMenuItem MakeLayoutSubmenu(string title, List<string> names, Action<string> onPick,
                                    string emptyText = null)
```
В начале тела после создания `sub` и до проверки `names` добавить:
```csharp
if (string.IsNullOrEmpty(emptyText)) emptyText = Loc.T("(нет раскладок)");
```
В ветке пустого списка заменить `Loc.T("(нет раскладок)")` на `emptyText`. Остальное тело не трогать.

- [ ] **Step 3: Добавить `ApplyPresetFromTray`**

Сразу после `ApplyIconLayoutFromTray` добавить метод со сигнатурой `void ApplyPresetFromTray(string name)` и телом, повторяющим текущую логику замыкания:
- если `trayApplying` — `Log.Write("tray apply уже выполняется"); return;`;
- `Preset p = PresetStore.LoadAll().Find(x => x.name == name); if (p == null) return;`;
- `trayApplying = true;`;
- `string iconLayout = string.IsNullOrEmpty(p.iconLayout) ? null : p.iconLayout;`;
- `ApplyPresetInBackground(p, "tray", true, iconLayout, delegate(string result) { trayApplying = false; })`;
- при `false` — сбросить `trayApplying` и `Log.Write("tray apply skipped: " + p.name);`.

- [ ] **Step 4: Перестроить динамическую зону `CreateTray()`**

В блоке `Opening` заменить строки 493-526 на:
```csharp
                var presets = PresetStore.LoadAll();
                List<string> presetNames = new List<string>();
                foreach (Preset pr in presets) presetNames.Add(pr.name);
                int idx = 2;
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Пресеты"),
                    presetNames, ApplyPresetFromTray, Loc.T("(нет пресетов)")));
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Значки"),
                    IconLayoutStore.List(), ApplyIconLayoutFromTray));
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Окна"),
                    WindowLayoutStore.List(), ApplyWindowLayoutFromTray));
```
Удалить старый `if (presets.Count == 0) ... else foreach ...` и отдельный `ToolStripSeparator` между пресетами и «Значки». Цикл очистки 476-491 не трогать.

- [ ] **Step 5: GREEN-прогон харнесса**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_tray_layouts.ps1'`
Expected: 21 PASS, `LAYOUTS_FAIL=0`, exit 0.

- [ ] **Step 6: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0` (допустимы штатные MSB3644/MSB3270).

- [ ] **Step 7: Леджер**

Записать в `%TEMP%\opencode\sdd-new-triggers\progress.md`: GREEN 21/21, `MSBUILD_EXIT=0`. Коммит не делать.

---

### Task 3: Проверки и деплой

**Files:**
- Modify: `%TEMP%\opencode\sdd-new-triggers\progress.md`

**Interfaces:**
- Consumes: GREEN-состояние из Task 2.
- Produces: зелёный полный прогон, задеплоенное приложение.

- [ ] **Step 1: Полный прогон харнессов**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `HARNESS_FAIL=0`, `LAYOUTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SCREENSHOTS_FAIL=0`.

- [ ] **Step 2: ASCII-проверка харнесса**

Run (PowerShell):
```powershell
$p='tests\verify_tray_layouts.ps1'; $b=[IO.File]::ReadAllBytes((Resolve-Path $p)); 'NON_ASCII=' + @($b | Where-Object { $_ -gt 127 }).Count
```
Expected: `NON_ASCII=0`.

- [ ] **Step 3: Деплой**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'`
Expected: `hash match: True`, приложение запущено с заголовком «Desktop Schematics - 0.0.4 beta».

- [ ] **Step 4: Леджер и финальное сообщение**

Записать в `%TEMP%\opencode\sdd-new-triggers\progress.md` результаты Task 3. Сообщить пользователю: подменю готово, проверки/сборка/деплой зелёные, коммит не делался, GUI визуально не проверялась.
