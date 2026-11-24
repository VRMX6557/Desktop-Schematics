# Профили и предпросмотр: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline mode per project AGENTS.md) to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Чекбоксы предпросмотра больше не перекрывают схему, Apply-флаги не влияют на предпросмотр, клик по предпросмотру открывает снимок, а новые раскладки значков сразу показывают свой снимок.

**Architecture:** Правки в XAML вкладки «Профили» (отдельная строка чекбоксов, Image прозрачен для кликов, курсор Hand на Canvas) и в трёх C#-файлах (`MainWindow.Profiles.cs`, `MainWindow.Icons.cs`, `MainWindow.xaml.cs` не меняется). Харнес читает исходники и проверяет отсутствие старых вызовов.

**Tech Stack:** WPF/XAML, C# 5, .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-24-profile-preview-and-icon-shot-design.md`.

## Global Constraints

- Версия релиза: `0.0.14.2.1b`, `ASSEMBLY=0.0.14.2.1`; источник — `build\version.txt`.
- C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`; удаление через .NET Delete.
- Не трогать `userdata\`, `app.*.json`, чужие незакоммиченные файлы; в коммит только свои.
- GUI-проверка требует отдельного разрешения; «Применить» не нажимать.
- Релиз: версия → Rebuild → deploy → installer → Граф → полный прогон → коммит.

## Review Focus

- Профиль без схемы/значков/окон: предпросмотр пуст, без исключений → харнес требует `ProfileStore.None` из помощника и проверку `p == null`.
- Снятый Apply-флаг: предпросмотр всё ещё показывает данные → `ProfilePreviewPath` и `RenderProfilePreview` не содержат `SchemeOf/IconsOf/WindowsOf`; `ProfileApplyFlag_Changed` не вызывает `RenderProfilePreview`.
- Клик по снимку в режиме «Значки/Окна» и по схеме → XAML: `ProfilePreviewImage` с `IsHitTestVisible="False"`, Canvas с `Cursor="Hand"`, обработчик на Canvas сохранён.
- Overlay чекбоксов над мониторами → `PreviewOnlyPanel` в `Grid.Row="0"`, Canvas/Image в `Grid.Row="1"`; старый `Panel.ZIndex="1"` вокруг PreviewSchemeCheck отсутствует.
- Перезаписанный снимок значков → после успешного сохранения `currentShotPath = null`, `currentShotImage = null`, `RenderIconPreview()`.

---

### Task 1: RED-харнес

**Files:** Create `tests/verify_profile_preview.ps1`; Test: тот же файл.

**Interfaces:**
- Consumes: `Src`, `U`, `Check`, `Finalize` из `tests/Verify-Lib.ps1`; локальная `MethodBody($src, $sig)` как в `verify_scheme_zoom_anchor.ps1`.
- Produces: проверки `preview.checkboxRow`, `preview.applyFlagsIndependent`, `preview.shotClickable`, `icons.previewRefreshed`, падающие до правки кода.

- [ ] **Step 1: Создать харнес**

```powershell
$xaml = Src 'MainWindow.xaml'
$profiles = Src 'MainWindow.Profiles.cs'
$icons = Src 'MainWindow.Icons.cs'
$helper = MethodBody $profiles 'ProfilePreviewName'
$path = MethodBody $profiles 'ProfilePreviewPath'
$apply = MethodBody $profiles 'ProfileApplyFlag_Changed'
$iconSel = MethodBody $icons 'IconList_SelectionChanged'
$iconSave = MethodBody $icons 'BtnIconSaveCurrent_Click'
```

Проверки (точные подстроки):
- `preview.checkboxRow`: `$xaml` содержит `x:Name="PreviewOnlyPanel"`, `Grid.Row="0"` перед `Grid.Row="1"`; `x:Name="ProfilePreviewCanvas"` и `x:Name="ProfilePreviewImage"` находятся после `PreviewOnlyPanel`; `Panel.ZIndex="1"` отсутствует в блоке чекбоксов `PreviewSchemeCheck`.
- `preview.applyFlagsIndependent`: `$helper` содержит `p.scheme`, `p.icons`, `p.windows`, `ProfileStore.None`; `$path` содержит `ProfilePreviewName(p)` и не содержит `SchemeOf(`, `IconsOf(`, `WindowsOf(`; `$apply` не содержит `RenderProfilePreview(`.
- `preview.shotClickable`: в XAML `x:Name="ProfilePreviewCanvas"` содержит `Cursor="Hand"` и `MouseLeftButtonUp="ProfilePreview_Click"`; `ProfilePreviewImage` содержит `IsHitTestVisible="False"`.
- `icons.previewRefreshed`: `$iconSel` и `$iconSave` содержат `RenderIconPreview()`; `$iconSave` содержит `currentShotPath = null` и `currentShotImage = null`.

- [ ] **Step 2: Запустить и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview.ps1'`
Expected: четыре `FAIL`, `EXIT=1`.

- [ ] **Step 3: Закоммитить RED**

`git add -- tests\verify_profile_preview.ps1 docs\superpowers\specs\... docs\superpowers\plans\...`; `git commit -m "Test: profile preview independence and icon shot harness (RED)."` — только свои файлы.

### Task 2: GREEN — XAML вкладки «Профили»

**Files:** Modify `Desktop Schematics/MainWindow.xaml:248-273`.

- [ ] **Step 1: Перестроить сетку предпросмотра**

Заменить `<Grid Grid.Column="1">…</Grid>` на сетку с двумя строками: `RowDefinition Height="Auto"` и `RowDefinition Height="*"`. В `Grid.Row="0"` — `<StackPanel x:Name="PreviewOnlyPanel" Orientation="Horizontal" Margin="0,0,0,6">` с тремя существующими `CheckBox` (`PreviewSchemeCheck`, `PreviewIconsCheck`, `PreviewWindowsCheck`, обработчик `ProfilePreviewOnly_Changed`) и `TextBlock x:Name="ProfilePreviewCaption"`. В `Grid.Row="1"` — существующий `<Border>` с `<Grid>`, где `Canvas x:Name="ProfilePreviewCanvas"` получает `Cursor="Hand"` и сохраняет `MouseLeftButtonUp="ProfilePreview_Click"`, `Image x:Name="ProfilePreviewImage"` получает `IsHitTestVisible="False"`, `TextBlock x:Name="ProfilePreviewHint"` сохраняет `IsHitTestVisible="False"`. Удалить старый `StackPanel` с `Panel.ZIndex="1"`.

- [ ] **Step 2: Прогнать харнес**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview.ps1'`
Expected: `preview.checkboxRow PASS`, `preview.shotClickable PASS`, остальные два ещё FAIL.

### Task 3: GREEN — C#-логика

**Files:** Modify `Desktop Schematics/MainWindow.Profiles.cs:77-192`, `Desktop Schematics/MainWindow.Icons.cs:131-134`, `:187-199`.

- [ ] **Step 1: Добавить помощник сырого имени**

В `MainWindow.Profiles.cs` перед `ProfilePreviewPath` добавить `string ProfilePreviewName(ProfileBinding p)`: при `p == null` вернуть `ProfileStore.None`; если `PreviewSchemeCheck.IsChecked == true` — `p.scheme` или `ProfileStore.None` при пустом; иначе для `PreviewIconsCheck` — `p.icons`; иначе `p.windows`. Не использовать `SchemeOf/IconsOf/WindowsOf`.

- [ ] **Step 2: Перевести предпросмотр на сырые поля**

В `ProfilePreviewPath` заменить обращения к `SchemeOf/IconsOf/WindowsOf` на `string s = ProfilePreviewName(p);` с проверкой `s == ProfileStore.None` до выбора пути. В `RenderProfilePreview` и `ProfilePreview_Click` заменить `ProfileStore.SchemeOf(p)` на `ProfilePreviewName(p)`. Из `ProfileApplyFlag_Changed` убрать `RenderProfilePreview();`.

- [ ] **Step 3: Обновить предпросмотр значков**

В `IconList_SelectionChanged` после `ShowIconDetails(SelectedIcon);` добавить `RenderIconPreview();`. В `BtnIconSaveCurrent_Click` внутри ветки `if (iconsOk)` перед `RefreshIconLibrary();` добавить `currentShotPath = null; currentShotImage = null;`; после `ShowIconDetails(name);` добавить `RenderIconPreview();`.

- [ ] **Step 4: Прогнать харнесы**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_preview.ps1'` → четыре PASS, EXIT=0. Затем прогнать существующие `tests\verify_profiles_model.ps1`, `verify_icons*.ps1` (если есть), `verify_voice_ui.ps1`, `verify_create_buttons.ps1`; все EXIT=0.

- [ ] **Step 5: Собрать**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.

- [ ] **Step 6: Закоммитить GREEN**

`git add -- 'Desktop Schematics\MainWindow.xaml' 'Desktop Schematics\MainWindow.Profiles.cs' 'Desktop Schematics\MainWindow.Icons.cs'`; коммит «UI: Independent profile preview, clickable shot and icon screenshot refresh.».

### Task 4: Релиз `0.0.14.2.1b`

- [ ] **Step 1: Версия**

`build\version.txt`: `VERSION=0.0.14.2.1`, `SUFFIX=b`, `DATE=24.11.2026`, `ASSEMBLY=0.0.14.2.1`; `build\set_version.ps1`. Заменить `0.0.14.2b` → `0.0.14.2.1b`, `0.0.14.2` → `0.0.14.2.1` в README, `.iss`, spec `2026-11-21-data-policy-and-release.md`, HANDOFF, `verify_app_version.ps1`, `verify_installer.ps1`, прочих харнесах с ожиданием версии. Добавить секцию в CHANGELOG. Обновить хеши HANDOFF после сборки.

- [ ] **Step 2: Rebuild, deploy, installer**

Закрыть процесс; `$fw=[System.Runtime.InteropServices.RuntimeEnvironment]::GetRuntimeDirectory(); $msbuild=Join-Path $fw 'MSBuild.exe'; & $msbuild 'Desktop Schematics\MonitorPresets.csproj' /t:Rebuild /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → 0; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.14.2.1b_setup.exe`.

- [ ] **Step 3: Граф и полный прогон**

`$py='C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe'; & $py 'graphify-local\run.py' update $root --force`; удалить служебные файлы .NET Delete; записать `graph_source_hash.txt`; `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=19`, `PRESETS_IDENTICAL=True`, `graph.fresh PASS`, `artifact.hashMatch PASS`, `RESULT=PASS`.

- [ ] **Step 4: GUI**

GUI-проверка только после отдельного разрешения пользователя: чекбоксы над полем, Apply-флаги не меняют вид, клик открывает ShotViewer, новый снимок значков виден. «Применить» не нажимать.

- [ ] **Step 5: Финальный коммит**

Обновить леджер `.superpowers\sdd\2026-11-24-profile-preview-fixes\progress.md`; `git status --short` — добавить только свои файлы; `git diff --cached --check`; коммит «UI: Profile preview fixes, icon shot refresh, release 0.0.14.2.1b.».
