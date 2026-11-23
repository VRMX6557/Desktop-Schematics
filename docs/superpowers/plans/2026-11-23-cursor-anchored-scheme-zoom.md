# Привязка зума схемы к курсору: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** При колесе мыши во вкладке «Схема» точка под курсором остаётся на месте; шаг зума нормализуется по `Delta`; при загрузке другой схемы вид сбрасывается.

**Architecture:** Правка только в `MainWindow.Scheme.cs`: пересчёт `schemePanX/Y` в `SchemeCanvas_MouseWheel` по формуле из спеки, нормализация шага через `Math.Pow(1.12, Clamp(e.Delta/120.0,-2,2))`, сброс factor/pan в `OpenSchemeInEditor`, единая константа отступа `SchemeZoomPadding`. XAML и формат данных не меняются.

**Tech Stack:** WPF/XAML, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-cursor-anchored-scheme-zoom-design.md`.

## Global Constraints

- Версия релиза: `0.0.13.1b`, `ASSEMBLY=0.0.13.1`; источник — `build\version.txt`.
- C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`; tools-gate блокирует `Remove-Item -Recurse` и `git log --format=...`.
- Не трогать чужие незакоммиченные правки и пользовательские данные (`presets\`, `app.*.json`, `windows\`, mockup-файлы, `docs/prototypes/`, `ROADMAP.md`); в коммит только свои файлы.
- GUI-проверка разрешена репликой «Делай с GUI»; кнопку «Применить» вкладки «Профили» не нажимать.
- Релиз: версия → Rebuild → deploy → installer → Граф → полный прогон → GUI → коммит.

## Review Focus

- `Delta` трекпада (единицы или 0) не должен давать взрывной зум → харнес `zoom.wheelDelta` требует `Math.Pow(1.12, ...)` с `e.Delta / 120.0` и ограничением `[-2, 2]`.
- `oldScale` близко к нулю (вырожденный bbox) не должен делить на ноль → харнес `zoom.anchor` требует защитной проверки `oldScale <= 0.000001` с выходом.
- Отступ 20 px в `CurrentScale()` и `RenderScheme()` должен совпадать с формулой привязки → харнес `zoom.anchor` требует использования `SchemeZoomPadding` во всех трёх местах.
- Выбор «-» («Текущее») не должен сбрасывать вид → `zoom.resetOnLoad` проверяет сброс только в `OpenSchemeInEditor`, а не в `BtnRefreshScheme_Click`.
- Границы `[0.15, 8.0]` и подпись «Масштаб: N%» сохраняются → `zoom.wheelDelta` проверяет `Math.Max(0.15, Math.Min(8.0, ...))`; остальные харнесы схемы прогоняются на GREEN.

---

### Task 1: RED-харнес привязки зума

**Files:**
- Create: `tests/verify_scheme_zoom_anchor.ps1`
- Test: `tests/verify_scheme_zoom_anchor.ps1`

**Interfaces:**
- Consumes: `Src`, `U`, `Check` из `tests/Verify-Lib.ps1`; локальная функция `MethodBody($src, $sig)` по образцу `tests/verify_scheme_picker.ps1`.
- Produces: три проверки `zoom.anchor`, `zoom.wheelDelta`, `zoom.resetOnLoad`, падающие до правки кода.

- [x] **Step 1: Создать харнес с проверками**

```powershell
$scheme = Src 'MainWindow.Scheme.cs'
$wheel = MethodBody $scheme 'SchemeCanvas_MouseWheel'
$open = MethodBody $scheme 'OpenSchemeInEditor'
$current = MethodBody $scheme 'CurrentScale'
$render = MethodBody $scheme 'RenderScheme'
Check (...) 'zoom.anchor'        # SchemeZoomPadding=20; oldScale до смены; wx/wy; panX/panY после; guard; const в CurrentScale и RenderScheme
Check (...) 'zoom.wheelDelta'    # Math.Pow(1.12, e.Delta / 120.0), Clamp(-2, 2), Math.Max(0.15, Math.Min(8.0, ...))
Check (...) 'zoom.resetOnLoad'   # в $open: schemeZoomFactor = 1.0, schemePanX = 0, schemePanY = 0 до RenderScheme(); в BtnRefreshScheme_Click сброса нет
```

Точные подстроки: `const double SchemeZoomPadding = 20`, `oldScale = CurrentScale()`, `oldScale <= 0.000001`, `newScale`, `Math.Pow(1.12`, `e.Delta / 120.0`, `-2`, `2`, `schemeZoomFactor = 1.0`, `schemePanX = 0`, `schemePanY = 0`.

- [x] **Step 2: Запустить и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_zoom_anchor.ps1'`
Expected: `FAIL zoom.anchor`, `FAIL zoom.wheelDelta`, `FAIL zoom.resetOnLoad`; EXIT=1.

- [x] **Step 3: Закоммитить RED**

`git add -- tests\verify_scheme_zoom_anchor.ps1`; `git commit -m "Test: cursor-anchored scheme zoom harness (RED)."`

### Task 2: GREEN — правка `MainWindow.Scheme.cs`

**Files:**
- Modify: `Desktop Schematics/MainWindow.Scheme.cs:599-635`, `:194-247`, `:609-620`, `:705-789`

**Interfaces:**
- Consumes: `CurrentScale()`, `RenderScheme()`, `EditorMonitors` (существующие члены класса).
- Produces: `const double SchemeZoomPadding`, обновлённые `SchemeCanvas_MouseWheel`, `OpenSchemeInEditor`, `CurrentScale`, `RenderScheme`.

- [x] **Step 1: Ввести константу и использовать её**

За рядом с `schemeZoomFactor` добавить `const double SchemeZoomPadding = 20;`. В `CurrentScale()` заменить `cw - 40` / `ch - 40` на `cw - SchemeZoomPadding * 2` / `ch - SchemeZoomPadding * 2`; в `RenderScheme()` заменить `+ 20` в `left`/`top` на `+ SchemeZoomPadding`.

- [x] **Step 2: Переписать `SchemeCanvas_MouseWheel`**

Сохранить проверку `editorMonitors.Count == 0`. Последовательно: `double oldScale = CurrentScale(); if (oldScale <= 0.000001) return;`; `Point p = e.GetPosition(SchemeCanvas);`; `double wx = (p.X - SchemeZoomPadding - schemePanX) / oldScale;` (аналогично `wy` с `p.Y`, `schemePanY`); `double k = Math.Pow(1.12, Math.Max(-2.0, Math.Min(2.0, e.Delta / 120.0)));`; `schemeZoomFactor = Math.Max(0.15, Math.Min(8.0, schemeZoomFactor * k));`; `double newScale = CurrentScale();`; `schemePanX = p.X - SchemeZoomPadding - wx * newScale;` (аналогично Y); `UpdateZoomLabel(); RenderScheme(); e.Handled = true;`.

- [x] **Step 3: Сброс вида при загрузке схемы**

В `OpenSchemeInEditor(Scheme s, bool edit)` перед `RenderScheme()` (L238) добавить `schemeZoomFactor = 1.0; schemePanX = 0; schemePanY = 0;`. В `BtnRefreshScheme_Click` сброс НЕ добавлять.

- [x] **Step 4: Прогнать харнесы**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_zoom_anchor.ps1'`; Expected: три PASS, EXIT=0. Затем прогнать `tests\verify_scheme_picker.ps1`, `tests\verify_scheme_field.ps1`, `tests\verify_scheme_contact.ps1`, `tests\verify_scheme_preset_suppression.ps1`, `tests\verify_independent_types_scheme.ps1` (все EXIT=0).

- [x] **Step 5: Собрать и закоммитить**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`; Expected `MSBUILD_EXIT=0`. `git add -- 'Desktop Schematics\MainWindow.Scheme.cs'`; `git commit -m "UI: Anchor scheme zoom under cursor and reset view on scheme load."`

### Task 3: Релиз `0.0.13.1b`

- [x] **Step 1: Версия во всех файлах**

`build\version.txt`: `VERSION=0.0.13.1`, `SUFFIX=b`, `DATE=23.11.2026`, `ASSEMBLY=0.0.13.1`. Запустить `build\set_version.ps1`; заменить `0.0.13b` → `0.0.13.1b` и `0.0.13` → `0.0.13.1` в `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`, `docs/superpowers/HANDOFF.md`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`; добавить секцию в `CHANGELOG.md`.

- [x] **Step 2: Rebuild, deploy, installer**

Закрыть процесс приложения; Rebuild через `$fw=[System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory(); $msbuild=Join-Path $fw 'MSBuild.exe'; & $msbuild 'Desktop Schematics\MonitorPresets.csproj' /t:Rebuild /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → `REBUILD_EXIT=0`. Затем `build\deploy_restart.ps1` (`hash match: True`) и `build\build_installer.ps1` (`DS_0.0.13.1b_setup.exe`).

- [x] **Step 3: Граф и полный прогон**

Пересобрать Граф uv-tool python, удалить служебные файлы через .NET Delete, записать `graph_source_hash.txt`; `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=16`, `PRESETS_IDENTICAL=True`, `graph.fresh PASS`, `artifact.hashMatch PASS`, `RESULT=PASS`.

- [x] **Step 4: GUI-проверка**

Проверить во вкладке «Схема»: колесо сохраняет точку под курсором, «Текущее» не сбрасывает вид, выбор другой схемы сбрасывает масштаб и панорамирование. «Применить» вкладки «Профили» не нажимать.

- [x] **Step 5: Финальный коммит**

Обновить леджер `.superpowers\sdd\2026-11-23-cursor-anchored-scheme-zoom\progress.md`; `git status --short` — добавить только свои файлы; `git diff --cached --check`; `git commit -m "UI: Cursor-anchored scheme zoom, release 0.0.13.1b."`
