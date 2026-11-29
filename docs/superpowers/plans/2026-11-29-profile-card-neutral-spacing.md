# Профили: нейтральные знаки категорий и плотные горизонтальные отступы — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по правилу проекта) для выполнения задач по очереди. Шаги отмечены чекбоксами `- [ ]`.

**Goal:** Привести строки категорий в карточках профилей к одобренному варианту A: нейтральный цвет `#C8C8CE` и горизонтальные зазоры 2/6 px при сохранении вертикального отступа 1 px.

**Architecture:** Кисть `FgDimStrong` темы используется как нейтральная только для карточек профилей; `SchemeIconBrushConverter` получает параметр-область `profileCard`, чтобы не менять другие списки. XAML меняет только горизонтальные `Margin` внутри шаблона карточки.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; харнесы `tests\verify_*.ps1` на PowerShell.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-card-neutral-spacing-design.md`, макет `docs/prototypes/profile-card-spacing-tight-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414/CS0169/CS0618).
- `.ps1` — только ASCII; русские строки через `U()`; без `Format-Table`; tools-gate блокирует подстроку `format`.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` не трогать; формат данных не менять.
- Флаги применений в `Profiles.cs` — `applyScheme` / `applyIcons` / `applyWindows` (строчные).
- Релиз: `0.0.19.2b`, `ASSEMBLY=0.0.19.2`, `DATE=29.11.2026`; установщик `DS_0.0.19.2b_setup.exe`.
- GUI-проверку не проводить без явной команды `GUI` / `GUI N`.

## Review Focus

- Профиль со схемой без `brightness`/`dimming`: нейтральный знак `#C8C8CE`, а не голубой `#58B6FF` → харнес `converter.neutralBrush`, `model.fallbackBrush`.
- Профиль со схемой, где есть только яркость или только затемнение: золотой/фиолетовый или градиент сохраняются → существующие проверки `model.schemeBrightness`, `model.schemeDimming`, `model.schemeBrush` остаются зелёными.
- Выключенный apply-флаг: знак и подпись приглушаются 0.55 → `model.opacityOff` остаётся зелёным.
- Пустой профиль: плейсхолдер «Нет применённых категорий» с нулевой шириной знака → `model.emptyMessage` остаётся зелёным.
- Светлая тема: `FgDimStrong` = `#FF404048`, нейтральный цвет читается на светлом фоне → отдельная проверка значения в `Themes\Light.xaml` не требуется (ресурс уже существует).

---

### Task 1: Нейтральная кисть и плотные горизонтальные зазоры

**Files:**
- Modify: `Desktop Schematics\MainWindow.Profiles.cs:80-135`
- Modify: `Desktop Schematics\SchemeIconBrushConverter.cs:18-46`
- Modify: `Desktop Schematics\MainWindow.xaml:402-419`
- Test: `tests\verify_profile_card_type_icons.ps1` (уже зарегистрирован в `tests\run_verify_all.ps1`)

**Interfaces:**
- Consumes: `MarkedName`, `NameKind`, ресурс `FgDimStrong` из `Themes\Dark.xaml` / `Themes\Light.xaml`, `SchemeIconBrushConverter.Convert(object, Type, object, CultureInfo)`.
- Produces: `ProfileCategoryItem.Brush` = `FgDimStrong` для нейтральных категорий; `SchemeIconBrushConverter` понимает параметр-область `"profileCard"`.

- [ ] **Step 1: RED — расширить харнес**

В `tests\verify_profile_card_type_icons.ps1` (ASCII):
  - добавить `$conv = try { Src 'SchemeIconBrushConverter.cs' } catch { '' }` рядом с `$code`/`$xaml`;
  - заменить `Check ($code -match 'ApplyIconGlyph') 'model.fallbackBrush'` на `Check ($code -match 'FgDimStrong') 'model.fallbackBrush'`;
  - добавить проверки:
    - `Check ($code -match 'Convert\(marked, typeof\(Brush\), "profileCard"') 'model.profileCardScope'`
    - `Check ($conv -match '"profileCard"') 'converter.profileCardScope'`
    - `Check ($conv -match 'FgDimStrong') 'converter.neutralBrush'`
    - `Check ($xaml -match 'Margin="0,0,2,0"') 'xaml.gapIconText'`
    - `Check ($xaml -match 'Margin="0,0,6,0"') 'xaml.gapCategories'`
    - `Check ($xaml -match 'Foreground="\{StaticResource FgDimStrong\}"') 'xaml.strongText'`
    - `Check ($xaml -match 'Margin="0,1,0,0"') 'xaml.verticalMarginKept'`

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_card_type_icons.ps1'`
Expected: `HARNESS_FAIL>0`, падения только по новым проверкам `model.profileCardScope`, `converter.*`, `xaml.gap*`, `xaml.strongText`, `model.fallbackBrush`.

- [ ] **Step 3: реализовать нейтральную кисть**

В `MainWindow.Profiles.cs` в `BuildCategories(ProfileBinding p)`:
  - `Brush fallback = FindResource("FgDimStrong") as Brush;`
  - вызов конвертера schemes: `new SchemeIconBrushConverter().Convert(marked, typeof(Brush), "profileCard", CultureInfo.InvariantCulture) as Brush ?? fallback`.
Остальные ветви (`NameMarks.IconName`, `NameMarks.WindowName`, плейсхолдер) продолжают использовать `fallback`. `Info` и `Profile.Description` не трогать.

В `SchemeIconBrushConverter.cs` в `Convert`:
  - вычислить `bool profileCard = "profileCard".Equals(parameter as string, StringComparison.Ordinal);`
  - для `item.Kind == NameKind.None` и для состояния «нет данных» (после проверок brightness/dimming) при `profileCard` возвращать `app.TryFindResource("FgDimStrong") as Brush ?? baseBrush`;
  - ветки `NoScheme`, `CreateScheme`, золотой/фиолетовый/градиент оставить без изменений; `ConvertBack` не трогать.

- [ ] **Step 4: реализовать отступы и цвет подписи в WPF**

В `MainWindow.xaml` внутри шаблона карточки профиля (`ProfileCard`):
  - внутренний `<StackPanel Orientation="Horizontal" Margin="0,0,10,0">` → `Margin="0,0,6,0"`;
  - `<Path ... Margin="0,0,3,0" ...>` → `Margin="0,0,2,0"`;
  - `<TextBlock Text="{Binding Name}" Foreground="{StaticResource FgDim}" ...>` → `Foreground="{StaticResource FgDimStrong}"`;
  - `<ItemsControl ... Margin="0,1,0,0">` не менять.

- [ ] **Step 5: GREEN и полные проверки**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_card_type_icons.ps1'`
Expected: `HARNESS_FAIL=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_csharp_unit.ps1'`
Expected: `CSHARP_TESTS_FAIL=0`, `HARNESS_FAIL=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: только два известных внешних красных — `verify_presets_unchanged.ps1` (`FILES=19`, `PRESETS_IDENTICAL=False`) и `verify_userdata_folder.ps1` (`userdata.hashesMatch`); остальные `*_FAIL=0`.

- [ ] **Step 6: коммит Task 1**

```bash
git add "Desktop Schematics/MainWindow.Profiles.cs" "Desktop Schematics/SchemeIconBrushConverter.cs" "Desktop Schematics/MainWindow.xaml" tests/verify_profile_card_type_icons.ps1 docs/superpowers/specs/2026-11-29-profile-card-neutral-spacing-design.md docs/superpowers/plans/2026-11-29-profile-card-neutral-spacing.md
git commit -m "feat: neutral profile category icons and tighter spacing"
```

### Task 2: Релиз `0.0.19.2b`

**Files:**
- Modify: `build\version.txt`, `Desktop Schematics\AssemblyInfo.cs`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs\superpowers\ROADMAP.md`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\specs\2026-11-29-profile-card-neutral-spacing-design.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`

**Interfaces:**
- Consumes: результат Task 1, закоммиченный перед началом релиза.
- Produces: `DS_0.0.19.2b_setup.exe`, задеплоенный корневой `Desktop Schematics.exe`, свежий граф.

- [ ] **Step 1: версии**

В `build\version.txt`: `VERSION=0.0.19.2`, `SUFFIX=b`, `ASSEMBLY=0.0.19.2`, `DATE=29.11.2026`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\set_version.ps1'`
Expected: `VERSION=0.0.19.2b`, `ASSEMBLY=0.0.19.2`, `PATCHED=3+1`.
Заменить `0.0.19.1b` → `0.0.19.2b` и `0.0.19.1` → `0.0.19.2` в перечисленных файлах (исторические спеки/планы не трогать). В spec `2026-11-29-profile-card-neutral-spacing-design.md` добавить раздел «Итог реализации (0.0.19.2b)».

- [ ] **Step 2: сборка, деплой, установщик**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'` → `hash match: True`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'` → `SETUP_EXIT=0`, `installer\Output\DS_0.0.19.2b_setup.exe`.
Удалить старый `DS_0.0.19.1b_setup.exe` через `[System.IO.File]::Delete`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_installer.ps1'` → `RESULT=PASS`, `FAIL=0`.

- [ ] **Step 3: граф**

`$py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'`; `& $py graphify-local\run.py update '<root>' --force`.
Записать свежий `GRAPH_SOURCE_HASH` (вывод `tests\graph_source_hash.ps1`) в `graphify-out\graph_source_hash.txt` через `WriteAllText`.
Удалить `graphify-out\.graphify_build_state.json` и `.graphify_labels.json.sig` через `[System.IO.File]::Delete`; папку бэкапа удалять только если она есть.
Run: `tests\verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.

- [ ] **Step 4: финальные проверки и коммит**

Run: `tests\verify_app_version.ps1` → `FAIL=0`; `tests\run_verify_all.ps1` → только два известных внешних красных.
```bash
git add -A
git commit -m "release: 0.0.19.2b and neutral profile category icons"
```
Expected: tracked-дерево чистое; в коммит не попадают `userdata\`, `app.*.json`, `events\`, `hotkeys\`, `*.zip`, `*.mppack`, `*.log`, `backup_*`.
