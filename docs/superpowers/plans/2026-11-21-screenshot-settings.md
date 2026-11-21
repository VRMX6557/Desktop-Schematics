# Настройки скриншотов Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline, по решению проекта) — реализовать план по задачам. Шаги отмечены `- [ ]`.

**Goal:** добавить в «Настройки» чекбокс «Запретить создание скриншотов» (по умолчанию выключен, применяется через «Применить») и кнопку «Удалить скриншоты» (немедленное действие с подтверждением).

**Architecture:** флаг живёт в `AppUiSettings` (`app.ui.settings.json`, ключ `forbidScreenshots`, default `false`), проверяется в трёх существующих точках захвата; удаление — общий харнесс-дружелюбный помощник `Tools.DeleteScreenshots()`, вызываемый из обработчика кнопки. Формат пресетов и событий не меняется; мониторы и трей не затрагиваются.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический csproj; PowerShell 5.1 харнессы (ASCII, русские строки через `U()`).

**Spec:** `docs/superpowers/specs/2026-11-21-screenshot-settings-design.md`

## Global Constraints

- Ответы и интерфейс — только на русском; имена файлов и журналы остаются на русском.
- `.ps1` — только ASCII, без `Format-Table`; русские строки собираются через `U([int[]]$codes)`.
- C# 5, AnyCPU, `Prefer32Bit=false`; сборка через `build\build_task12.ps1`, успех = `MSBUILD_EXIT=0`.
- `presets\` (13 пользовательских файлов), `app.settings.json`, `app.events.json` — не трогать напрямую; удалять только `.png`/`.shot.txt` в `presets\screenshots`, `presets\icons`, `windows\`.
- Регистрация нового харнесса в `tests\run_verify_all.ps1` после `verify_tray_layouts.ps1`, перед `verify_cleanup.ps1`.
- Коммит в этой задаче НЕ делать (явной просьбы нет). Деплой — после зелёных проверок.

## Review Focus

- Флаг по умолчанию выключен: старые конфиги без ключа должны продолжать создавать снимки — тест `model.defaultFalse` в Task 1.
- Включённый флаг не должен портить основное сохранение: DesktopOK/раскладка всё равно сохраняются, пропускается только снимок — тесты `guard.icons`, `guard.store`, `guard.windows` в Task 2.
- Кнопка удаления не трогает `.dok`/`.cfg`/`.preset.json` и не требует «Применить» — тесты `delete.safeExt`, `delete.immediate` в Task 2.
- Пустые/отсутствующие папки не должны ронять кнопку — тест `delete.dirs` в Task 2.
- Старые снимки и превью остаются доступными; кэш превью не сбрасывается при пропуске — тест `guard.previewCache` в Task 2.

---

### Task 1: RED-харнесс и регистрация

**Files:**
- Create: `tests/verify_screenshot_settings.ps1`
- Modify: `tests/run_verify_all.ps1` (массив `$harnesses`)

**Interfaces:**
- Consumes: исходники `Settings.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.Settings.cs`, `MainWindow.Icons.cs`, `MainWindow.Windows.cs`, `Services.Store.cs`, `Services.cs`.
- Produces: `SCREENSHOTS_FAIL=N` в выводе и exit code N; в агрегаторе — ещё один `$fail` приexit!=0.

- [ ] **Step 1: создать харнесс сCheck и U()**

Шаблон: `$repo = Split-Path -Parent $PSScriptRoot`; `function Check([bool]$ok,[string]$name)`; `function U([int[]]$codes)`; `function ReadText([string]$p)`; `function MethodBody($src,$sig)` — regex `'void ' + $sig + '\([^)]*\)\s*\{([\s\S]*?)\n        \}'`; для `SaveCurrentWithShot` — `'\b(public static bool SaveCurrentWithShot)\([^)]*\)\s*\{([\s\S]*?)\n        \}'`. EMBEDDED русские строки ТОЛЬКО через U(): `$forbid` = «Запретить создание скриншотов», `$delete` = «Удалить скриншоты», `$confirm` = «Удалить все сохранённые скриншоты?», `$count` = «Удалено снимков: », `$saved` = «Раскладка сохранена: ». `$q = [string][char]34`.

- [ ] **Step 2: написать 18 проверок**

1. `model.property`: `Settings.cs` содержит `ForbidScreenshots` и `Get("forbidScreenshots", "false")`.
2. `model.defaultFalse`: подстрока `Get("forbidScreenshots", "false")` присутствует (default false).
3. `ui.checkbox`: `MainWindow.xaml` содержит `x:Name="SettingsForbidScreenshots"` и `$forbid`.
4. `ui.checkboxHandlers`: `Checked="SettingsForbidScreenshots_Changed"` и `Unchecked="SettingsForbidScreenshots_Changed"`.
5. `ui.dirty`: `x:Name="ForbidScreenshotsDirty"`.
6. `ui.deleteButton`: `x:Name="BtnDeleteScreenshots"` и `$delete`.
7. `logic.fields`: `MainWindow.xaml.cs` содержит `baseForbidScreenshots = AppUiSettings.ForbidScreenshots;` и `selForbidScreenshots = baseForbidScreenshots;`.
8. `logic.refresh`: тело `RefreshSettingsUi()` содержит `SettingsForbidScreenshots.IsChecked = selForbidScreenshots;`.
9. `logic.handler`: тело `SettingsForbidScreenshots_Changed` содержит `selForbidScreenshots = SettingsForbidScreenshots.IsChecked == true;` и `UpdatePendingMarkers();`.
10. `logic.pending`: `HasPendingChanges()` содержит `selForbidScreenshots != baseForbidScreenshots`; `UpdatePendingMarkers()` содержит `ForbidScreenshotsDirty.Visibility =` и `BtnSettingsApply.IsEnabled = HasPendingChanges();`.
11. `logic.apply`: тело `ApplyPendingSettings()` содержит `AppUiSettings.ForbidScreenshots = selForbidScreenshots;`, `App.AppliedSettings.Add("forbidScreenshots")`, `baseForbidScreenshots = selForbidScreenshots;`.
12. `guard.icons`: тело `BtnIconsSave_Click` содержит `if (!AppUiSettings.ForbidScreenshots)` перед `DesktopCapture.Save(png, hwnd)`.
13. `guard.previewCache`: тело `BtnIconsSave_Click` содержит `if (shotOk && !AppUiSettings.ForbidScreenshots)` рядом с `currentShotPath = null;`.
14. `guard.store`: тело `SaveCurrentWithShot` содержит `if (!AppUiSettings.ForbidScreenshots)` и `DesktopCapture.Save(ShotPathOf(name)` внутри этой проверки.
15. `guard.windows`: тело `BtnWindowSaveCurrent_Click` содержит `AppUiSettings.ForbidScreenshots` и `$saved` («Раскладка сохранена: »).
16. `delete.dirs`: `Services.cs` содержит `public static int DeleteScreenshots()` и три пути `ShotsDir`, `IconLayoutStore.Dir`, `WindowLayoutStore.Dir`.
17. `delete.safeExt`: метод `DeleteScreenshots()` содержит `*.png` и `*.shot.txt` и НЕ содержит `.dok`, `.cfg`, `.preset.json`.
18. `delete.immediate`: тело `BtnDeleteScreenshots_Click` содержит `MessageBoxButton.YesNo`, `Tools.DeleteScreenshots()`, `$count`, `SetStatus(`.

- [ ] **Step 3: финал харнесса**

`Write-Output ('SCREENSHOTS_FAIL=' + $script:fail)`; `exit $script:fail`.

- [ ] **Step 4: RED-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_screenshot_settings.ps1'`
Expected: exit 15–18, `SCREENSHOTS_FAIL` > 0, FAIL почти по всем проверкам (разрешить PASS только тем, что уже выполняется в коде).

- [ ] **Step 5: зарегистрировать в агрегаторе**

В `tests\run_verify_all.ps1` вставить `'verify_screenshot_settings.ps1',` после `'verify_tray_layouts.ps1',` и перед `'verify_cleanup.ps1',`.

- [ ] **Step 6: RED-прогон агрегатора**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `SCREENSHOTS_FAIL` > 0 и `HARNESS_FAIL=1`.

### Task 2: GREEN — модель, UI, guards, удаление

**Files:**
- Modify: `Desktop Schematics\Settings.cs` (AppUiSettings + Loc.En)
- Modify: `Desktop Schematics\MainWindow.xaml` (674-751)
- Modify: `Desktop Schematics\MainWindow.xaml.cs` (46-54, 102-110)
- Modify: `Desktop Schematics\MainWindow.Settings.cs` (25-68, 102-167, 170-227, 250-260)
- Modify: `Desktop Schematics\MainWindow.Icons.cs` (37-77)
- Modify: `Desktop Schematics\Services.Store.cs` (417-428)
- Modify: `Desktop Schematics\MainWindow.Windows.cs` (127-161)
- Modify: `Desktop Schematics\Services.cs` (после DirForExt)

**Interfaces:**
- Consumes: харнесс из Task 1; `AppUiSettings`, `Tools.ShotsDir`, `IconLayoutStore.Dir`, `WindowLayoutStore.Dir`.
- Produces: `AppUiSettings.ForbidScreenshots` (bool get/set), `Tools.DeleteScreenshots()` (int), обработчики `SettingsForbidScreenshots_Changed`, `BtnDeleteScreenshots_Click`.

- [ ] **Step 1: модель и локализация**

В `AppUiSettings` (`Settings.cs:187-193`) добавить свойство `public static bool ForbidScreenshots { get { return Get("forbidScreenshots", "false") == "true"; } set { Set("forbidScreenshots", value ? "true" : "false"); } }`. В `Loc.En` (`Settings.cs:230+`) добавить ключи для `$forbid`, `$delete`, `$confirm`, `$count`, `$saved` (тексты из Task 1).

- [ ] **Step 2: XAML**

В секции «Система» после чекбокса `SettingsBackground` (строка 738) добавить StackPanel с Ellipse `ForbidScreenshotsApplied`/`ForbidScreenshotsDirty` и CheckBox `SettingsForbidScreenshots` Content="$forbid" с `Checked`/`Unchecked="SettingsForbidScreenshots_Changed"`. В той же секции после строки кнопок 739-749 добавить Button `BtnDeleteScreenshots` Content="$delete" Click="BtnDeleteScreenshots_Click".

- [ ] **Step 3: поля и инициализация**

В `MainWindow.xaml.cs` добавить `bool baseForbidScreenshots;` рядом с `baseBackground` (строки 46-48) и `bool selForbidScreenshots;` рядом с `selBackground` (54). В конструкторе после строк 104 и 110 добавить `baseForbidScreenshots = AppUiSettings.ForbidScreenshots;` и `selForbidScreenshots = baseForbidScreenshots;`.

- [ ] **Step 4: логика отложенного применения**

В `MainWindow.Settings.cs`: `RefreshSettingsUi()` — `SettingsForbidScreenshots.IsChecked = selForbidScreenshots;` после строки 55; новый обработчик `SettingsForbidScreenshots_Changed` по образцу `SettingsBackground_Changed` (126-132) с `selForbidScreenshots` и `App.AppliedSettings.Clear()`; `HasPendingChanges()` — условие `selForbidScreenshots != baseForbidScreenshots`; `UpdatePendingMarkers()` — `ForbidScreenshotsDirty.Visibility = ...`; `UpdateAppliedMarkers()` — `ForbidScreenshotsApplied.Visibility = App.AppliedSettings.Contains("forbidScreenshots") ? ...`; `ApplyPendingSettings()` — записать `AppUiSettings.ForbidScreenshots = selForbidScreenshots;`, добавить `"forbidScreenshots"` в AppliedSettings и `baseForbidScreenshots = selForbidScreenshots;` (до ветки пересоздания окна).

- [ ] **Step 5: guards в трёх точках захвата**

1. `MainWindow.Icons.cs:43-49`: обернуть `DesktopCapture.Save(png, hwnd)` в `if (!AppUiSettings.ForbidScreenshots) { ... }`, иначе `shotOk = false` и в Log.Write пометку о пропуске. Сброс кэша превью (строки 65-74) сделать под `if (shotOk && !AppUiSettings.ForbidScreenshots)`; статус при пропуске — «Значки сохранены, создание снимка запрещено».
2. `Services.Store.cs:420-422`: `if (!AppUiSettings.ForbidScreenshots) { try { shotOk = DesktopCapture.Save(...); } catch ... }`; `DesktopOkSave` (425) выполняется всегда.
3. `MainWindow.Windows.cs:131-138`: перед вызовом `SaveSelectedWindows` проверить `AppUiSettings.ForbidScreenshots`; `WindowLayoutStore.Save(layout)` и `saved = true` выполняются всегда. В Dispatcher (156-158) при `AppUiSettings.ForbidScreenshots` использовать `$saved` вместо сообщения о неудачном снимке.

- [ ] **Step 6: удаление снимков**

В `Services.cs` добавить `public static int DeleteScreenshots()` — обойти `new[] { ShotsDir, IconLayoutStore.Dir, WindowLayoutStore.Dir }`, для каждого существующего каталога `Directory.GetFiles(dir, "*.png")` + `Directory.GetFiles(dir, "*.shot.txt")`, `File.Delete` в try/catch с `Log.Write`, вернуть счётчик. В `MainWindow.Settings.cs` рядом с `BtnSettingsClearLog_Click` добавить `BtnDeleteScreenshots_Click`: `MessageBox.Show(Loc.T($confirm), Loc.T($delete), MessageBoxButton.YesNo, MessageBoxImage.Question)`, при Yes — `int n = Tools.DeleteScreenshots();`, `SetStatus(Loc.T($count) + n);`, `Log.Write(...)`. С Immediate-кнопкой «Применить» не связана.

- [ ] **Step 7: GREEN-прогон харнесса**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_screenshot_settings.ps1'`
Expected: все 18 PASS, `SCREENSHOTS_FAIL=0`, exit 0.

- [ ] **Step 8: сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270).

### Task 3: проверки и деплой

**Files:** `tests\run_verify_all.ps1`, `%TEMP%\opencode\sdd-new-triggers\progress.md`

- [ ] **Step 1: ASCII-проверка нового харнесса**

Run (PowerShell): прочитать байты `tests\verify_screenshot_settings.ps1`, посчитать байты >127; дополнительно проверить отсутствие `Format-Table` в коде (подстроку собирать как `'Format-' + 'Table'`, иначе tools-gate блокирует команду).
Expected: `NON_ASCII=0`, `BANNED_TABLE_IN_CODE=0`.

- [ ] **Step 2: полный прогон харнессов до деплоя**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`; возможен единственный `artifact.hashMatch` FAIL (корневой exe ещё не обновлён).

- [ ] **Step 3: деплой и финальный прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'`, затем повторить `tests\run_verify_all.ps1`.
Expected: `hash match: True`, `HARNESS_FAIL=0`, `SCREENSHOTS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`.

- [ ] **Step 4: леджер**

Добавить запись в `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\progress.md`: результаты RED/GREEN, Ruling о default false и об удалении только `.png`/`.shot.txt`, деплой, визуальная GUI-проверка не проводилась. Коммит НЕ делать.
