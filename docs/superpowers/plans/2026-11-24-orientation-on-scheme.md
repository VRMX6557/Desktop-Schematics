# Отображение поворота монитора на схеме — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Схема показывает монитор портретным при повороте 90°/270°, сразу отражает не применённый выбор «Поворот» и указывает верхний край серым маркером внутри рамки.

**Architecture:** Один хелпер вычисляет эффективный размер из `em.Info` и редактируемого `em.OrientIndex`; его используют `RenderScheme` и `CurrentScale`, чтобы геометрия, зум и панорама согласованы. Данные монитора и форматы файлов не меняются.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы PowerShell (ASCII, русское через `U()`).

**Spec:** `docs/superpowers/specs/2026-11-24-orientation-on-scheme-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический `MonitorPresets.csproj`; без синтаксиса C# 6+.
- Харнесы: `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`; успех = `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True`.
- `.ps1` только ASCII; русские строки через `U()`; не использовать `Format-Table`, `Remove-Item -Recurse`, подстроку `format`.
- Не трогать `userdata\`, `app.*.json`, `events\`, `hotkeys\`; не нажимать «Применить», не перестраивать мониторы.
- Инлайн-выполнение (без подагентов); GUI-проверка после работы разрешена пользователем 24.11.2026, изменение поворота экрана для неё разрешено; прочие настройки не менять.
- Версию/сборку/установщик/граф/коммит — только по отдельной явной просьбе.

## Review Focus

- Угол 90/270°: эффективные размеры должны меняться местами ( framing `1080x1920`), а не оставаться альбомными → тест `orientation.swap90`, `orientation.swap270` в Task 1.
- Угол 0/180°: размеры остаются как есть, серый маркер смещается на верх/низ → тесты `orientation.noSwap0`, `orientation.noSwap180` в Task 1 и `orientation.markerPositions` в Task 2.
- Не применённый поворот: смена комбобокса должна сразу перерисовать схему → тест `orientation.comboRedraw` в Task 2.
- Единая геометрия: `CurrentScale` должен считать bbox по эффективным размерам, иначе зум/панорама разойдутся с рамкой → тест `orientation.scaleUsesHelper` в Task 1.
- Нельзя писать угол в данные монитора или менять формат cfg → тест `orientation.noDataChange` в Task 1.

---

### Task 1: Эффективные размеры в отрисовке и масштабе

**Files:**
- Modify: `Desktop Schematics\MainWindow.Scheme.cs` (добавить хелпер рядом с `CurrentScale()` L614–625; изменить `RenderScheme()` L718–802 и `CurrentScale()` L614–625)
- Test: `tests\verify_scheme_orientation.ps1` (создать)

**Interfaces:**
- Consumes: `EditableMonitor.OrientIndex` (редактируемый), `EditableMonitor.Info.Width/Height`, `System.Windows.Size` (доступен через `using System.Windows;` L9).
- Produces: `static Size SchemeSizeOf(EditableMonitor em)` — для `OrientIndex` 1/3 возвращает `new Size(em.Info.Height, em.Info.Width)`, иначе `new Size(em.Info.Width, em.Info.Height)`; `em.Info == null` → `Size(0,0)`.

- [ ] **Step 1: Создать RED-харнес с проверками хелпера, рендера и масштаба**

```powershell
$src = Src 'MainWindow.Scheme.cs'
$render = MethodBody $src 'void RenderScheme()' '// --- drag ---'
$scale = MethodBody $src 'double CurrentScale()' 'void SchemeCanvas_MouseWheel'
Check ($src.Contains('static Size SchemeSizeOf(EditableMonitor em)')) 'orientation.helper'
Check ($src.Contains('em.OrientIndex == 1 || em.OrientIndex == 3')) 'orientation.helperAxes'
Check ($render.Contains('SchemeSizeOf(em)')) 'orientation.renderUsesHelper'
Check (-not $render.Contains('em.Info.Width * scale')) 'orientation.noRawWidth'
Check (-not $render.Contains('em.Info.Height * scale')) 'orientation.noRawHeight'
Check ($scale.Contains('SchemeSizeOf(m).Width')) 'orientation.scaleUsesHelperX'
Check ($scale.Contains('SchemeSizeOf(m).Height')) 'orientation.scaleUsesHelperY'
Check (-not $src.Contains('DisplayOrientation = em.OrientIndex')) 'orientation.noDataChange'
Finalize
```

- [ ] **Step 2: Запустить харнес и убедиться, что он RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_orientation.ps1'`
Expected: `orientation.helper` и остальные проверки FAIL, `EXIT=1`.

- [ ] **Step 3: Реализовать хелпер и заменить чтение размеров**

Сигнатура ровно `static Size SchemeSizeOf(EditableMonitor em)`; угол брать из `em.OrientIndex` (не из `em.Info.OrientIndex`), размеры — из `em.Info`. В `RenderScheme` получить `Size es = SchemeSizeOf(em);` и использовать `es.Width/es.Height` для `Width`, `Height`, `MaxWidth` имени и подписи разрешения. В `CurrentScale` заменить `m.Info.Width/Height` в `Max(...)` на `SchemeSizeOf(m).Width/Height`.

- [ ] **Step 4: Прогнать харнес до GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_orientation.ps1'`
Expected: все проверки Task 1 PASS.

- [ ] **Step 5: Коммит не делать** — коммит/Merge по явной просьбе пользователя (см. Global Constraints).

### Task 2: Мгновенная перерисовка и указатель края

**Files:**
- Modify: `Desktop Schematics\MainWindow.Scheme.cs` (`BuildEditorPanel` L425–435; блок создания `Border`/подписи в `RenderScheme` L718–802)
- Test: `tests\verify_scheme_orientation.ps1` (дополнить)

**Interfaces:**
- Consumes: `SchemeSizeOf(EditableMonitor em)` из Task 1; `em.OrientIndex` (0..3).
- Produces: при смене `cbo.SelectedIndex` вызывается `RenderScheme()`; внутри каждого `Border` монитора exists серый треугольный маркер с положением по `em.OrientIndex` (0 top, 1 right, 2 bottom, 3 left), отступ 3 px, без текстового угла.

- [ ] **Step 1: Дополнить харнес RED-проверками**

```powershell
Check ($src.Contains('cbo.SelectionChanged') -and $combo.Contains('RenderScheme()')) 'orientation.comboRedraw'
Check ($render.Contains('Polygon') -or $render.Contains('Path')) 'orientation.markerShape'
Check ($render.Contains('Colors.Gray')) 'orientation.markerColor'
Check ($render.Contains('em.OrientIndex == 0')) 'orientation.markerTop'
Check ($render.Contains('em.OrientIndex == 1')) 'orientation.markerRight'
Check ($render.Contains('em.OrientIndex == 2')) 'orientation.markerBottom'
Check ($render.Contains('em.OrientIndex == 3')) 'orientation.markerLeft'
Check ($render.Contains('3')) 'orientation.markerInset'
Check (-not $render.Contains('\" + em.OrientIndex')) 'orientation.noAngleText'
Finalize
```

- [ ] **Step 2: Запустить харнес и убедиться, что новые проверки RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_orientation.ps1'`
Expected: проверки `orientation.comboRedraw` и `orientation.marker*` FAIL, `EXIT=1`.

- [ ] **Step 3: Перерисовка при смене комбобокса**

В обработчике `cbo.SelectionChanged`现有的 `emLocal.OrientIndex = cbo.SelectedIndex;` оставить и добавить вызов `RenderScheme()` после присваивания.

- [ ] **Step 4: Добавить серый маркер края**

В `RenderScheme` поверх текущего содержимого `Border` добавить `Path`/`Polygon` с треугольником (`M0,0 L8,4 L0,8 Z`), `Fill = Colors.Gray`, привязкой к краю через `HorizontalAlignment`/`VerticalAlignment` и `Margin=3`. Положение выбрать из `em.OrientIndex`: 0 — верх, 1 — право (поворот на 90°), 2 — низ, 3 — лево. Внутри рамки не добавлять текстовую подпись угла.

- [ ] **Step 5: Прогнать харнес до GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_orientation.ps1'`
Expected: все проверки PASS, `EXIT=0`.

### Task 3: Полная верификация

**Files:**
- Modify: `tests\run_verify_all.ps1` (добавить `verify_scheme_orientation.ps1` в список харнесов)

**Interfaces:**
- Consumes: зелёный `tests\verify_scheme_orientation.ps1` из Tasks 1–2.
- Produces: `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 1: Добавить харнес в агрегатор и запустить**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `RESULT=PASS`, `EXIT=0`, `HARNESS_FAIL=0`; отдельно `verify_presets_unchanged.ps1` → `FILES=19`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 2: Сборка и граф для согласованности артефактов**

Run: `build\build_task12.ps1` → `MSBUILD_EXIT=0`; граф через uv-tool → `graph.fresh` PASS. Expected: без ошибок.

- [ ] **Step 3: Отчёт пользователю** — описать результат; GUI-проверку провести после работы по отдельному разрешению пользователя от 24.11.2026 и честно сообщить о её исходе.
