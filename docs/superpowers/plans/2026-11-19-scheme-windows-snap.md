# Реализация: поведение схемы как в Windows (зазоры, прилипание, перекрытия)

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сделать перетаскивание мониторов во вкладке «Схема» таким, чтобы после отпускания не было зазоров и наложений, а кнопка «Прилипание» отвечала только за точное выравнивание краёв и центров.

**Architecture:** Заменяем `SnapPosition` на `ResolveToContact`: перебор кандидатов, где перемещаемый монитор касается кромки другого, с отсечкой наложений и выбором ближайшего. Кнопка `SnapToggle` и `Shift` влияют только на приоритет точного выравнивания в пределах порога; инвариант «нет зазоров и наложений» соблюдается при любом завершении драга.

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild, AnyCPU, Prefer32Bit=false.

**Spec:** `docs/superpowers/specs/2026-11-19-scheme-windows-snap-design.md`

## Global Constraints

- Русский интерфейс; все ответы пользователю — на русском.
- Без изменений `presets\`, `app.settings.json`, реальных координат мониторов во время тестов.
- `.ps1` только ASCII; не использовать `Format-Table`; не запускать `label_shots.ps1`; не подписывать скриншоты.
- Сборка: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo`
- Деплой: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\deploy_restart.ps1'`

## Review Focus

- Отрыв монитора на пустое место → после drop он касается хотя бы одного соседа, без зазора. Тест: харнесс-проверка `snap.contactAlways`.
- Перетаскивание через другой монитор → после drop нет перекрытия. Тест: `snap.noOverlap`.
- Выключенная кнопка «Прилипание» → контакт сохраняется, но без точного выравнивания. Тест: `snap.toggleOnlyAlign`.
- Зажатый `Shift` → по-прежнему запрещены зазоры и наложения; отключается только точное выравнивание. Тест: `snap.shiftOnlyAlign`.
- Уже сохранённые координаты с зазором → не меняются автоматически до действия пользователя. Тест: `snap.noNormalizeOnLoad`.

---

### Task 1: Контактный алгоритм завершения драга

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml.cs:2086-2179` (замена `SnapPosition`)
- Modify: `MonitorPresetsApp\MainWindow.xaml.cs:2181-2240` (`MouseMove`, `FinishDrag`)
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1`

**Interfaces:**
- Consumes: `dragEm`, `dragScale`, `editorMonitors`, `RectFits(int,int,int,int)`, `SnapToggle.IsChecked`, `Keyboard.Modifiers`
- Produces: `int[] ResolveToContact(int nx, int ny)` — финальные координаты без наложений и с касанием; `FinishDrag()` всегда вызывает его.

- [ ] **Step 1: Добавить в харнесс проверки контракта**

Добавить ASCII-строки (использовать `\\u`-escape для кириллицы):
`Check ([regex]::IsMatch($code, 'int\[\] ResolveToContact\(int nx, int ny\)')) 'snap.resolveFn'`
`Check ([regex]::IsMatch($code, 'ResolveToContact\(dragEm.X, dragEm.Y\)')) 'snap.alwaysOnDrop'`
`Check (-not [regex]::IsMatch($code, 'SnapToggle.IsChecked == true && !dragFree')) 'snap.noFreeEscape'`
`Check ([regex]::IsMatch($code, 'bool fineAlign')) 'snap.toggleOnlyAlign'`
`Check ([regex]::IsMatch($code, 'ModifierKeys\\.Shift')) 'snap.shiftOnlyAlign'`
`Check (-not [regex]::IsMatch($code, 'ResolveToContact\\([^)]*\\).*editorMonitors\\s*=')) 'snap.noNormalizeOnLoad'`

- [ ] **Step 2: Запустить харнесс и убедиться в FAIL**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1'`
Expected: FAIL по новым меткам.

- [ ] **Step 3: Реализовать `ResolveToContact`**

Сигнатура: `int[] ResolveToContact(int nx, int ny)`. Перебрать всех включённых мониторов, кроме `dragEm`; для каждого сгенерировать кандидаты:
- X: `o.X - w`, `o.X + ow`, `o.X`, `o.X + ow - w`, `o.X + ow/2 - w/2`;
- Y: `o.Y - h`, `o.Y + oh`, `o.Y`, `o.Y + oh - h`, `o.Y + oh/2 - h/2`.

Пары кандидатов допустимы, если `RectFits(x,y,w,h)` и есть касание по одной оси при положительном перекрытии проекции на другую. Если исходная `(nx,ny)` уже допустима — вернуть её. Среди допустимых выбрать ближайшую по `|x-nx|+|y-ny|`. При `SnapToggle.IsChecked == true` и наличии кандидатов с точным совпадением краёв/центров на расстоянии `<= 20/dragScale` выбрать ближайший из них.

- [ ] **Step 4: Подключить к `FinishDrag`, убрать старый путь**

Заменять `SnapPosition(...)` на `ResolveToContact(...)`, удалить ветку `if (dragEm != null && SnapToggle.IsChecked == true && !dragFree)`. Убрать из `SchemeBorder_MouseMove` условие `SnapToggle... ? SnapPosition(...) : ...` — во время драга позиция остаётся сырой. Удалить неиспользуемый `dragFree`.

- [ ] **Step 5: Run harness → PASS**

Run: тот же харнесс. Expected: `RESULT=PASS`.

- [ ] **Step 6: Сборка**

Run: команда сборки из Global Constraints. Expected: `MSBUILD_EXIT=0` (только известные MSB3644/MSB3270).

### Task 2: Тексты интерфейса и визуальная проверка

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml:261-272,313-315`
- Test: `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1`

**Interfaces:**
- Consumes: `SnapToggle`, tooltip подсказки «?»
- Produces: обновлённые тексты, снимки `scheme_snap_*.png`

- [ ] **Step 1: Добавить проверки текстов в харнесс**

`snap.helpShift` — отсутствие «Shift — свободно»; `snap.toggleTooltip` — наличие «выравнивание» в ToolTip `SnapToggle`.

- [ ] **Step 2: Запустить, увидеть FAIL**

Run: харнесс. Expected: FAIL по двум новым меткам.

- [ ] **Step 3: Обновить XAML**

Заменить строку подсказки на «Shift — без точного выравнивания». ToolTip кнопки: «При отпускании монитор точно выравнивает края и центры по соседям; зазоры и наложения недопустимы всегда».

- [ ] **Step 4: Run harness → PASS, собрать, развернуть**

Expected: `RESULT=PASS`, `MSBUILD_EXIT=0`, приложение перезапущено.

- [ ] **Step 5: Визуальная проверка**

Скрипт драга: отрыв монитора вниз, перетаскивание через соседа, драг с выключенным «Прилипанием», драг с `Shift`. Снимки сохранить в `C:\Users\VRMX\AppData\Local\Temp\opencode\scheme_snap_*.png` и показать через preview.

- [ ] **Step 6: Проверки целостности**

`verify_presets_unchanged.ps1` → `PRESETS_IDENTICAL=True`; сравнение `app.settings.json` с бэкапом → `SETTINGS_IDENTICAL=True`.
