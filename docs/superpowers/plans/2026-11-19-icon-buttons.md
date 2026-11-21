# Icon Buttons Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** В вкладке «Пресеты» добавить кнопку «Применить значки» (прежняя логика загрузки) и переделать «Загрузить значки» в импорт раскладки из библиотеки значков.

**Architecture:** XAML-ряд из трёх кнопок; старый обработчик переименован в `BtnIconsApply_Click`; новый `BtnIconsLoad_Click` копирует `.dok`/`.png`/`.shot.txt` выбранной раскладки в файлы выбранного пресета и перерисовывает предпросмотр. `DesktopOkLoad` остаётся только в обработчике «Применить значки».

**Tech Stack:** C# 5, WPF, .NET Framework 4.8, классический MSBuild.

**Spec:** `docs/superpowers/specs/2026-11-19-icon-buttons-design.md`

## Global Constraints

- `LangVersion 5`, .NET Framework 4.8, WPF, классический не-SDK MSBuild, AnyCPU, `Prefer32Bit=false`.
- Только встроенные средства Windows/MSBuild; `.ps1` только ASCII; сборка после каждого изменения.
- Никогда не удалять данные в `presets/`; в тестах не применять пресеты, не менять конфигурацию мониторов; после теста восстановить файлы тестового пресета из копии и сверить хэши.
- Команда сборки: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo` → `MSBUILD_EXIT=0`.
- Деплой: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\deploy_restart.ps1'`.

## Review Focus

- Нет выбранного пресета или нет выбранной раскладки в `IconList` → предупреждение, без копирования и без исключения (Task 2).
- В библиотеке есть только `.dok` без снимка/метаданных → копируется только `.dok`, прежние `.png`/`.shot.txt` пресета остаются, предпросмотр не падает (Task 2).
- Импорт должен менять только `.dok`/`.png`/`.shot.txt` выбранного пресета; `.cfg` и библиотека остаются нетронутыми (Task 2).
- После импорта предпросмотр сразу показывает новый снимок — кэш `currentShot*` сброшен (Task 2).
- В логе при импорте нет `DesktopOK load` — импорт не применяет значки к столу (Task 2).

---

### Task 1: Разметка и разделение обработчиков

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml` (строки 120–125)
- Modify: `MonitorPresetsApp/MainWindow.xaml.cs` (строки 1003–1071)

**Interfaces:**
- Consumes: `Selected` (Preset), `IconLayoutStore.PathOf/ShotPathOf/MetaPathOf`, `DesktopCapture.PathOf/MetaPathOf`, `Tools.PresetFile`, `PresetStore.Save`, `RenderPresetPreview`.
- Produces: `BtnIconsApply_Click(object, RoutedEventArgs)` — старая логика; `BtnIconsLoad_Click(object, RoutedEventArgs)` — импорт.

- [x] **Step 1: Write the failing test**
  Create `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_icon_buttons.ps1` (ASCII): reflection — `MonitorPresets.MainWindow` содержит `BtnIconsApply_Click`; сканирование `MainWindow.xaml.cs` — тело `BtnIconsApply_Click` содержит `DesktopOkLoad`, тело `BtnIconsLoad_Click` содержит `File.Copy` и НЕ содержит `DesktopOkLoad`; сканирование XAML — `<UniformGrid Columns="3"` и порядок `BtnIconsApply`, `BtnIconsSave`, `BtnIconsLoad`.

- [x] **Step 2: Run test to verify it fails**
  Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_icon_buttons.ps1'`
  Expected: FAIL с `RED: BtnIconsApply_Click missing` и замечаниями по разметке.

- [x] **Step 3: Change XAML to three buttons**
  In `MainWindow.xaml`, заменить `<UniformGrid Columns="2" Rows="1">` в блоке «Значки рабочего стола» на `Columns="3"`; добавить первым `<Button x:Name="BtnIconsApply" Content="Применить значки" Click="BtnIconsApply_Click" Margin="2,0" Padding="1,4" FontSize="10"/>`. Остальные кнопки оставить с Content «Сохранить значки» и «Загрузить значки», FontSize 10.

- [x] **Step 4: Rename the old handler**
  In `MainWindow.xaml.cs`, переименовать `void BtnIconsLoad_Click(object sender, RoutedEventArgs e)` (реализация DesktopOK) в `void BtnIconsApply_Click(object sender, RoutedEventArgs e)`; оставить тело без изменений.

- [x] **Step 5: Build**
  Run: команда сборки из Global Constraints.
  Expected: `MSBUILD_EXIT=0` (возможны известные warning MSB3644/MSB3270).

### Task 2: Импорт раскладки в пресет

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml.cs` (новый `BtnIconsLoad_Click` рядом с `BtnIconsApply_Click`)
- Modify: `MonitorPresetsApp/Settings.cs` (`Loc.En`, если нужны новые строки)

**Interfaces:**
- Consumes: `SelectedIcon`, `Selected`, `IconLayoutStore`, `DesktopCapture`, `PresetStore.Save`, `LogUi`, `SetStatus`, `Warn`.
- Produces: поведение `BtnIconsLoad_Click` по Review Focus.

- [x] **Step 1: Write the failing cases**
  Дополнить `verify_icon_buttons.ps1` проверками: тело `BtnIconsLoad_Click` содержит `IconLayoutStore.PathOf`, `IconLayoutStore.ShotPathOf`, `IconLayoutStore.MetaPathOf`, `File.Copy(...true)`, `currentShotPath = null`, `RenderPresetPreview(p)` и `Warn(`; не содержит `DesktopOkLoad`.

- [x] **Step 2: Run test to verify it fails**
  Run: тот же powershell-харнес.
  Expected: FAIL — новые проверки импорта не проходят.

- [x] **Step 3: Implement the import handler**
  `void BtnIconsLoad_Click(object sender, RoutedEventArgs e)`:
  - `Preset p = Selected; string icon = SelectedIcon;`; при `p == null` → `Warn("Выберите пресет.")`, при пустом `icon` → `Warn("Выберите раскладку значков.")`, `return`.
  - Источники: `IconLayoutStore.PathOf(icon)`, `ShotPathOf(icon)`, `MetaPathOf(icon)`; получатели: `Tools.PresetFile(p.name, ".dok")`, `DesktopCapture.PathOf(p.name)`, `DesktopCapture.MetaPathOf(p.name)`.
  - Для каждой пары, где исходник `File.Exists` — `File.Copy(src, dst, true)`; считаем скопированные файлы. Если `.dok` нет → `Warn("У раскладки нет сохранённых значков.")`, `return`.
  - `p.iconsSaved = DateTime.Now.ToString("yyyy-MM-dd HH:mm"); PresetStore.Save(p);`
  - `currentShotPath = null; currentShotImage = null; currentShotPreset = null; RenderPresetPreview(p);`
  - `LogUi("Значки импортированы из раскладки «" + icon + "» в пресет «" + p.name + "» (без применения)"); SetStatus(...)`; при отсутствии `.png` добавить в статус, что снимок раскладки отсутствует.
  - Обернуть в `try/catch` с `Warn("Ошибка импорта значков: " + ex.Message)`.

- [x] **Step 4: Add localization keys**
  В `Loc.En` в `Settings.cs` добавить точные ключи для новых русских сообщений, если они отличаются от уже существующих.

- [x] **Step 5: Build**
  Run: команда сборки из Global Constraints. Expected: `MSBUILD_EXIT=0`.

- [x] **Step 6: Run test to verify it passes**
  Run: харнес. Expected: `PASS: icon buttons OK`.

### Task 3: Деплой и smoke без применения

**Files:** none (verification only)

- [x] **Step 1: Backup and deploy**
  Скопировать в Temp/reserve `.dok`, `.png`, `.shot.txt` одного тестового пресета; запустить сборку и деплой; сверить хэш EXE.

- [x] **Step 2: UI smoke**
  Открыть вкладку «Пресеты», проверить три кнопки и порядок; выбрать раскладку во вкладке «Значки», вернуться в «Пресеты», нажать «Загрузить значки»; проверить, что файлы пресета обновились, предпросмотр показывает новый снимок, в логе нет `DesktopOK load`; проверить, что «Применить значки» содержит прежний код (не нажимать — не менять конфигурацию мониторов).

- [x] **Step 3: Restore and report**
  Вернуть файлы тестового пресета из копии, сверить хэши `presets/` с исходными, составить отчёт на русском.
