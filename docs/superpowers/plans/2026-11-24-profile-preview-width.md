# Ширина предпросмотра схемы в «Профилях»: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [x]`) syntax for tracking.

**Goal:** Масштаб схемы в предпросмотре профиля считается по ширине набора мониторов, поле становится выше и прокручивается по вертикали.

**Architecture:** Правка только в `PreviewHelper.RenderMonitors` (масштаб + высота `Canvas`) и `MainWindow.xaml` (обёртка `ScrollViewer` вокруг поля предпросмотра). Логика Apply-флагов, клик по снимку и вкладки «Значки/Окна» не меняются.

**Tech Stack:** WPF/XAML, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-24-profile-preview-width-design.md`.

## Global Constraints

- Версия релиза: `0.0.14.4b`, `ASSEMBLY=0.0.14.4`; источник — `build\version.txt`. Предыдущая версия `0.0.14.3b`; увеличиваем четвёртый компонент, не пятый.
- C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`;/tools-gate: удаление через .NET Delete, `git log --format` не использовать.
- Не трогать пользовательские данные (`userdata\`, `app.*.json`) и чужие незакоммиченные правки: `Services.Voice.cs`, `MonitorPresets.csproj`, `Vosk\`, `model\`, `tests/UnitTests/Program.cs`, `tests/verify_voice_mic_buttons.ps1`, Vosk-строки в `installer\DesktopSchematics.iss`.
- Не нажимать кнопку «Применить» и не перестраивать мониторы.
- GUI-проверка разрешена репликой «После работы - gui» — после завершения релиза.
- Исторические/публичные документы с `0.0.14.2b` не переписывать.

## Review Focus

- Масштаб не должен зависеть от высоты: при узком/высоком наборе мониторов ширина всё равно заполняет поле → харнес `preview.widthScale` требует `scale = (cw - 30) / Math.Max(1, maxX - minX)` и отсутствия `Math.Min((cw - 30)`.
- Мониторы не должны обрезаться снизу при высоком наборе → харнес `preview.canvasHeight` требует `canvas.Height = Math.Max(ch, (maxY - minY) * scale + 30)`.
- Прокрутка не должна ломать клик по снимку → харнес `preview.scrollHost` требует `ScrollViewer x:Name="ProfilePreviewScroll"` с вертикальным `Auto`, горизонтальным `Disabled`, `Cursor="Hand"` на Canvas и `IsHitTestVisible="False"` на Image.
- Вкладки «Значки/Окна» не должны измениться → `RenderIconPreview`/`WindowPreview_Click` не трогаем; прогон смежных харнесов.

---

### Task 1: RED-харнес ширины предпросмотра

**Files:**
- Create: `tests/verify_profile_preview_width.ps1`
- Test: `tests/verify_profile_preview_width.ps1`

**Interfaces:**
- Consumes: `Src`, `Check`, `Finalize` из `tests/Verify-Lib.ps1`; локальная `MethodBody($src, $sig)` по образцу `tests/verify_scheme_zoom_anchor.ps1`.
- Produces: три проверки `preview.widthScale`, `preview.canvasHeight`, `preview.scrollHost`, падающие до правки кода.

- [x] **Step 1: Создать харнес**

```powershell
$helper = Src 'PreviewHelper.cs'
$xaml = Src 'MainWindow.xaml'
$render = MethodBody $helper 'RenderMonitors'
Check ($render.Contains('double scale = (cw - 30) / Math.Max(1, maxX - minX)') -and
       -not $render.Contains('Math.Min((cw - 30)')) 'preview.widthScale'
Check ($render.Contains('canvas.Height = Math.Max(ch, (maxY - minY) * scale + 30)')) 'preview.canvasHeight'
$sv = '<ScrollViewer x:Name="ProfilePreviewScroll" VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Disabled">'
Check ($xaml.Contains($sv) -and
       $xaml.IndexOf('ProfilePreviewScroll') -lt $xaml.IndexOf('x:Name="ProfilePreviewCanvas"') -and
       [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewCanvas"[^>]*Cursor="Hand"[^>]*MouseLeftButtonUp="ProfilePreview_Click"') -and
       [regex]::IsMatch($xaml, '(?s)x:Name="ProfilePreviewImage"[^>]*IsHitTestVisible="False"')) 'preview.scrollHost'
Finalize
```

- [x] **Step 2: Убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview_width.ps1'`
Expected: `FAIL preview.widthScale`, `FAIL preview.canvasHeight`, `FAIL preview.scrollHost`; `PREVIEW_WIDTH_EXIT=1`.

- [x] **Step 3: Закоммитить RED**

`git add -- tests\verify_profile_preview_width.ps1 docs\superpowers\specs\2026-11-24-profile-preview-width-design.md docs\superpowers\plans\2026-11-24-profile-preview-width.md`; `git diff --cached --check`; `git commit -m "Test: width-based profile preview harness (RED)."`

### Task 2: GREEN — масштаб по ширине и прокрутка

**Files:**
- Modify: `Desktop Schematics/PreviewHelper.cs:88-203`
- Modify: `Desktop Schematics/MainWindow.xaml:248-276`
- Test: `tests/verify_profile_preview_width.ps1`

**Interfaces:**
- Consumes:Sign `RenderMonitors(Canvas, Scheme, string, bool, ref BitmapImage, Func<string,Brush>)`; существующий `<Border Grid.Row="1">` с внутренним `<Grid>`.
- Produces: `ProfilePreviewScroll`, динамическая высота `Canvas`.

- [x] **Step 1: Изменить масштаб и высоту**

В `RenderMonitors`: заменить `double scale = Math.Min((cw - 30) / Math.Max(1, maxX - minX), (ch - 30) / Math.Max(1, maxY - minY));` на `double scale = (cw - 30) / Math.Max(1, maxX - minX);`. После цикла рисования добавить `canvas.Height = Math.Max(ch, (maxY - minY) * scale + 30);` (до `return`).

- [x] **Step 2: Обернуть поле в ScrollViewer**

В `MainWindow.xaml` внутри `<Border Grid.Row="1">` обернуть внутренний `<Grid>` в `<ScrollViewer x:Name="ProfilePreviewScroll" VerticalScrollBarVisibility="Auto" HorizontalScrollBarVisibility="Disabled"> ... </ScrollViewer>`, сохранив `Canvas Cursor="Hand" MouseLeftButtonUp="ProfilePreview_Click"` и `Image IsHitTestVisible="False"`. `ProfilePreviewHint` впоследствии удалён (см. Task 5).

- [x] **Step 3: Прогнать харнесы**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview_width.ps1'` → EXIT=0, три PASS. Затем `verify_profile_preview.ps1`, `verify_profiles_ui.ps1`, `verify_independent_types_scheme.ps1` → EXIT=0.

- [x] **Step 4: Собрать и закоммитить**

`build\build_task12.ps1` → `MSBUILD_EXIT=0`. `git add -- 'Desktop Schematics\PreviewHelper.cs' 'Desktop Schematics\MainWindow.xaml'`; `git commit -m "UI: Fit profile preview to monitor-layout width with vertical scroll."`

### Task 3: Релиз `0.0.14.4b`

- [x] **Step 1: Версия в текущих документах**

`build\version.txt`: VERSION=0.0.14.4, SUFFIX=b, DATE=24.11.2026, ASSEMBLY=0.0.14.4. Запустить `build\set_version.ps1`. Заменить `0.0.14.3` → `0.0.14.4` в README_DesktopSchematics.txt, spec 2026-11-21, HANDOFF, CHANGELOG (новая секция), `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`, новой spec. В `installer\DesktopSchematics.iss` заменить только два дефолта (`AppVersion`, `SetupSuffix`) — чужие Vosk-строки [Files] не трогать.

**Ruling (зафиксировать в леджере):** `.iss` одновременно содержит чужие незакоммиченные Vosk-строки, поэтому в индекс положить blob, собранный из HEAD-версии файла с заменёнными двумя версионными строками (`git hash-object -w` + `git update-index --cacheinfo`), а рабочую копию оставить с чужими строками. Так версия в репозитории обновится без коммита чужой работы.

- [x] **Step 2: Rebuild, deploy, установщик**

Закрыть процесс; `MSBuild.exe ... /t:Rebuild /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → `REBUILD_EXIT=0`. `build\deploy_restart.ps1` → `hash match: True`. `build\build_installer.ps1` → `DS_0.0.14.4b_setup.exe`. `verify_app_version.ps1` и `verify_installer.ps1` → PASS.

- [x] **Step 3: Граф и проверки**

Пересобрать Граф uv-tool python, удалить служебные файлы через .NET Delete, записать `graph_source_hash.txt`. Прогнать `tests\run_verify_all.ps1`; известные внешние провалы (userdata baseline, voiceMic Vosk, csproj/artifact hash из-за параллельной сборки) зафиксировать в леджере как ruling, не править чужие данные.

- [x] **Step 4: GUI-проверка**

После работы, по данному разрешению: открыть вкладку «Профили», выбрать профиль со схемой, убедиться, что мониторы занимают всю ширину поля, поле стало выше и прокручивается; клик по снимку открывает ShotViewer. «Применить» не нажимать.

- [x] **Step 5: Финальный коммит**

Отметить чекбоксы плана, обновить леджер, `git status --short`, добавить только свои файлы, `git diff --cached --check`, `git commit -m "UI: Width-based profile preview, release 0.0.14.4b."`

### Task 5: Подпись предпросмотра в левом верхнем углу (дополнение к релизу 0.0.14.4b)

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:253-277`
- Test: `tests/verify_profile_preview_caption.ps1`

**Interfaces:**
- Consumes: `ProfilePreviewCaption` (уже объявлен и заполняется в `MainWindow.Profiles.cs`).
- Produces: подпись внутри поля предпросмотра, не ловит клики.

- [x] **Step 1: RED-харнес**

Создать `tests/verify_profile_preview_caption.ps1`: проверить, что `x:Name="ProfilePreviewCaption"` находится после `<Border Grid.Row="1"` и отсутствует до него; тег содержит `HorizontalAlignment="Left"`, `VerticalAlignment="Top"`, `Margin="6,4,0,0"`, `Foreground="#8B8B95"`, `IsHitTestVisible="False"`; `PreviewOnlyPanel` сохраняет три чекбокса. Дополнительно проверить `caption.hintRemoved`: XAML не содержит `ProfilePreviewHint`, C# не содержит ссылок на него.

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview_caption.ps1'`
Expected: `FAIL caption.inFieldTopLeft`, EXIT=1.

- [x] **Step 2: GREEN-правка XAML**

Удалить `ProfilePreviewCaption` из `PreviewOnlyPanel`; добавить его внутрь внутреннего `<Grid>` после Canvas/Image с атрибутами из Step 1. Удалить `ProfilePreviewHint` из XAML и все ссылки в `MainWindow.Profiles.cs` (guard, `Visibility`, `Text`), оставив вызов `PreviewHelper.RenderMonitors(...)` без использования возвращаемой строки. Логика `ProfilePreviewCaption.Text` не меняется.

- [x] **Step 3: Проверки и сборка**

Run: caption-харнес, `verify_profile_preview_width.ps1`, `verify_profile_preview.ps1`, `verify_profiles_ui.ps1`; все EXIT=0. `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [x] **Step 4: Пересборка установщика и GUI**

Повторить deploy + installer (exe изменился), обновить хеши в HANDOFF. GUI по уже данному разрешению: убедиться, что подпись серя в левом верхнем углу поля, клик по превью не заблокирован, «Применить» не нажимать.

- [x] **Step 5: Коммит**

Отдельный коммит RED/GREEN (если ещё не включён в финальный), затем включить все свои файлы в финальный коммит релиза `0.0.14.4b`.
