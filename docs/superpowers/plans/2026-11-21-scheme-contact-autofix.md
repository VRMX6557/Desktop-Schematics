# Автоматическое восстановление касания мониторов — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** После изменения позиций в редакторе схемы автоматически притягивать изолированные включённые мониторы к ближайшему соседу без перекрытий.

**Architecture:** Добавить в `MainWindow.Scheme.cs` три метода: проверку касания двух прямоугольников, поиск ближайшей позиции касания для одного монитора и итерационный проход, устраняющий изоляцию. Вызвать проход во всех трёх точках изменения позиции (перетаскивание, стрелки, поля X/Y), обновить схему и статус.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, MSBuild, PowerShell-харнессы (ASCII).

**Spec:** `docs/superpowers/specs/2026-11-21-scheme-contact-autofix-design.md`

## Global Constraints

- Ответы и интерфейс приложения — только на русском; `.ps1` — только ASCII, без `Format-Table`, русские строки через `U()`.
- C# 5 / .NET Framework 4.8 / AnyCPU; сборка через `build\build_task12.ps1`.
- `presets\` (13 файлов), `app.settings.json`, `app.events.json` не трогать; не нажимать кнопку «Применить» во время проверок.
- tools-gate блокирует `Remove-Item -Recurse` и подстроку `format`; обход: `[System.IO.Directory]::Delete(path,$true)` и `'Format-' + 'Table'`.
- Коммит не делать без отдельной просьбы; Граф не пересобирать; GUI визуально не проверять.

## Review Focus

- Изменение позиции перетаскиванием может изолировать **другой** монитор — тест проверяет вызов автоисправления в `FinishDrag()`.
- Стрелки и поля X/Y тоже меняют позиции — тесты проверяют вызовы в `Scheme_PreviewKeyDown()` и обработчиках `LostFocus`.
- Касание должно быть по кромке с пересечением проекции, без перекрытия — тест проверяет условия `AreTouching`.
- Нужно ограничить число итераций, чтобы не зациклиться — тест проверяет цикл с границей по числу мониторов.
- Новый статус должен быть локализован — тест проверяет строку и ключ `Loc.En`.

---

### Task 1: RED-харнесс проверки связности схемы

**Files:**
- Create: `tests/verify_scheme_contact.ps1`
- Modify: `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: исходники `Desktop Schematics\MainWindow.Scheme.cs` и `Desktop Schematics\Settings.cs`.
- Produces: харнесс с 10 проверками и кодом выхода, равным числу FAIL; запись в агрегаторе между `verify_tray_layouts.ps1` и `verify_cleanup.ps1`.

- [ ] **Step 1: Создать ASCII-харнесс `tests/verify_scheme_contact.ps1`**

```
$repo = Split-Path -Parent $PSScriptRoot
function Check([bool]$ok,[string]$name)
function ReadText([string]$p)
function U([int[]]$codes)
function MethodBody([string]$src,[string]$sig)  # regex '\b' + sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}'
```

Русские строки только через `U()`: `$status = "Притянуто для касания: "`.

Проверки (10):
1. `scheme.touchMethod` — подпись `bool AreTouching(EditableMonitor a, EditableMonitor b)`.
2. `scheme.touchEdge` — тело `AreTouching` содержит проверки вертикальной и горизонтальной кромки (`ox - ow` или `ox + ow`, `oy - oh` или `oy + oh`) и пересечение проекций (`ovX`/`ovY`).
3. `scheme.contactMethod` — подпись `int[] NearestContact(EditableMonitor em)`.
4. `scheme.contactNoOverlap` — тело `NearestContact` содержит проверку отсутствия перекрытия (`ovX > 0 && ovY > 0` или вызов `RectFits`).
5. `scheme.ensureMethod` — подпись `bool EnsureAllMonitorsTouch()`.
6. `scheme.ensureBounded` — тело `EnsureAllMonitorsTouch` содержит цикл с границей по числу включённых мониторов (например, `enabled.Count`).
7. `scheme.call.finishDrag` — тело `FinishDrag` содержит `EnsureAllMonitorsTouch()`.
8. `scheme.call.arrowKeys` — тело `Scheme_PreviewKeyDown` содержит `EnsureAllMonitorsTouch()`.
9. `scheme.call.positionFields` — `MainWindow.Scheme.cs` содержит не менее двух вызовов `EnsureAllMonitorsTouch()` рядом с `xBox.LostFocus` и `yBox.LostFocus` (проверить, что всего вызовов ≥ 5, включая три точки).
10. `scheme.statusLocalized` — `$status` есть в исходниках и в `Settings.cs` есть En-ключ для неё.

Финал: `CONTACT_FAIL=$script:fail`, `exit $script:fail`.

- [ ] **Step 2: Зарегистрировать харнесс в `tests\run_verify_all.ps1`**

Добавить `'verify_scheme_contact.ps1',` после `'verify_tray_layouts.ps1',` перед `'verify_cleanup.ps1'`.

- [ ] **Step 3: Запустить RED и зафиксировать падение**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_contact.ps1'`
Expected: все 10 FAIL, `CONTACT_FAIL=10`, exit 10.

- [ ] **Step 4: Запустить агрегатор**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `CONTACT_FAIL=10`, `HARNESS_FAIL >= 1`, `FILES=13`, `PRESETS_IDENTICAL=True`.

---

### Task 2: GREEN — реализация автоисправления

**Files:**
- Modify: `Desktop Schematics\MainWindow.Scheme.cs`
- Modify: `Desktop Schematics\Settings.cs`

**Interfaces:**
- Consumes: `EditableMonitor` (`Info.Width/Height`, `X`, `Y`, `Enabled`), `editorMonitors`, `RenderScheme()`, `BuildEditorPanel()`, `editorPosBoxes`, `SetStatus()`.
- Produces: `AreTouching`, `NearestContact`, `EnsureAllMonitorsTouch`, локализованный статус.

- [ ] **Step 1: Добавить En-ключ в `Settings.cs`**

Рядом с ключами схемы добавить `{ "Притянуто для касания: ", "Pulled into contact: " }`.

- [ ] **Step 2: Добавить три метода в `MainWindow.Scheme.cs` рядом с `ResolveToContact()`**

Сигнатуры:
```
bool AreTouching(EditableMonitor a, EditableMonitor b)
int[] NearestContact(EditableMonitor em)
bool EnsureAllMonitorsTouch()
```

`AreTouching`: касание по вертикальной кромке (`a.X + a.Width == b.X` или наоборот) с пересечением по Y хотя бы 1 px; либо по горизонтальной кромке с пересечением по X. Перекрытие площадей не считается касанием.

`NearestContact`: перебрать всех включённых мониторов, кроме `em`, те же четыре варианта примыкания, что в `ResolveToContact`, отфильтровать позиции, не перекрывающие другие мониторы, вернуть ближайшую по манхэттенскому расстоянию к текущим `em.X/em.Y`; если ничего нет — `null`.

`EnsureAllMonitorsTouch`: взять список включённых мониторов; если их меньше двух — `false`; повторять до `enabled.Count` итераций: найти первый монитор, для которого `AreTouching` ложна со всеми остальными; притянуть его через `NearestContact`, если позиция найдена и отличается; вернуть `true`, если хоть один сдвинут.

- [ ] **Step 3: Вызвать `EnsureAllMonitorsTouch()` в трёх точках**

- `FinishDrag()` — после `ResolveToContact`, до `RenderScheme()`; запомнить результат и дописать в статус `$status + имена притянутых мониторов`.
- `Scheme_PreviewKeyDown()` — после `selectedEm.X += dx; selectedEm.Y += dy;`, до `RenderScheme()`.
- Оба обработчика `xBox.LostFocus` / `yBox.LostFocus` — после записи `emLocal.X/Y`, до `RenderScheme()`.

После автоисправления обновить поля X/Y у всех сдвинутых мониторов через `editorPosBoxes`; если какого-то поля нет — `BuildEditorPanel()`.

- [ ] **Step 4: GREEN-прогон харнесса**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_contact.ps1'`
Expected: 10/10 PASS, `CONTACT_FAIL=0`, exit 0.

- [ ] **Step 5: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).

---

### Task 3: Проверки и деплой

**Files:**
- Modify (log only): `%TEMP%\opencode\sdd-new-triggers\progress.md`

- [ ] **Step 1: Полный прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `HARNESS_FAIL=0`, `CONTACT_FAIL=0`, `LAYOUTS_FAIL=0`, `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.

Expected до деплоя: возможен единственный `FAIL artifact.hashMatch` — корневой exe ещё не скопирован из `bin\`.

- [ ] **Step 2: ASCII-проверка харнесса**

Run: проверка байтов `tests\verify_scheme_contact.ps1` на `> 127`.
Expected: `NON_ASCII=0`.

- [ ] **Step 3: Деплой**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'`
Expected: `hash match: True`, заголовок «Desktop Schematics - 0.0.5 beta».

- [ ] **Step 4: Повторный полный прогон и леджер**

Run: `tests\run_verify_all.ps1`
Expected: `HARNESS_FAIL=0`, `CONTACT_FAIL=0`, `LAYOUTS_FAIL=0`, `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.

Записать в `%TEMP%\opencode\sdd-new-triggers\progress.md`: RED/GREEN, деплой, состояние проверок, «коммит не делался, Граф не пересобирался, GUI визуально не проверялась».
