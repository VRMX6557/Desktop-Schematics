# Вкладка «Настройки» Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Добавить пятую вкладку «Настройки» с tema/язык/автозапуск/метки/папка/журнал/«О программе», сохранив открытую вкладку при пересоздании окна.

**Architecture:** `AppUiSettings` хранит только новые UI-флаги в отдельном `app.ui.settings.json`; `app.settings.json` не меняется. Существующий `TabControl` получает пятый `TabItem`; контролы правят те же точки входа (`App.SwitchTheme/SwitchLang`, `AutoStart`, `NameMarks`, `Log`), что и статус-бар, поэтому дублирования логики нет.

**Tech Stack:** C# 5 / WPF / .NET Framework 4.8 / классический MSBuild, AnyCPU; тесты — PowerShell-харнесс regex-проверок.

**Spec:** `docs/superpowers/specs/2026-11-19-settings-gear-design.md`

## Global Constraints

- Отвечать пользователю только на русском.
- `.ps1` только ASCII; не использовать `Format-Table`.
- Не удалять/перезаписывать `presets\` (`.cfg/.dok/.png/.shot.txt`).
- Не подписывать скриншоты; не запускать `label_shots.ps1`.
- Тесты не применяют пресеты к мониторам и не перестраивают мониторы.
- `app.settings.json` (реальные привязки пользователя) не должен измениться — побайтово.
- Сборка: `& 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe' 'C:\Users\VRMX\Documents\OpenCode projects\Desktop Schematics\Desktop Schematics\MonitorPresets.csproj' /p:Configuration=Debug /p:Platform=AnyCPU /v:minimal /nologo`
- Деплой: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\deploy_restart.ps1'`
- Харнесс: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1'`
- Рабочая папка не git-репозиторий: вместо commit — запись в `C:\Users\VRMX\AppData\Local\Temp\opencode\settings_tab_ledger.md`.

## Review Focus

- Метки ▣/◆ выключены, но имена файлов/пресетов содержат символы → `NameMarks.Strip()` обязана остаться безусловной; проверить тестом `marks.stripUnchanged`.
- Смена темы/языка пересоздаёт окно → пользователь должен вернуться на вкладку «Настройки»; проверить `ui.restoreTab`.
- Автозапуск в двух местах (статус-бар и вкладка) должен быть синхронизирован → проверить `ui.autostartSync`.
- `app.settings.json` не должен получить новые ключи → проверить `SETTINGS_IDENTICAL=True` после всех правок.
- Журнал скрыт, но `LogUi` продолжает писать → проверить `ui.showLogToggle` и визально, что скрытие не ломает запись.

---

### Task 1: AppUiSettings и условные метки

**Files:**
- Modify: `MonitorPresetsApp\Settings.cs` (после `AppSettings`, строки 74-99)

**Interfaces:**
- Produces: `AppUiSettings.Marks` (bool get/set), `AppUiSettings.ShowLog` (bool get/set), файл `app.ui.settings.json`.

- [ ] **Step 1: Добавить проверки в харнесс**

В конец `C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1` перед `Write-Output ('RESULT=' ...)` добавить ASCII-проверки:

```powershell
$settings = [System.IO.File]::ReadAllText((Join-Path $root 'Settings.cs'))
Check ([regex]::IsMatch($settings, 'class AppUiSettings')) 'ui.settingsClass'
Check ([regex]::IsMatch($settings, 'app\.ui\.settings\.json')) 'ui.separateFile'
Check ([regex]::IsMatch($settings, 'bool Marks')) 'ui.marksProp'
Check ([regex]::IsMatch($settings, 'bool ShowLog')) 'ui.showLogProp'
Check ([regex]::IsMatch($settings, 'AppUiSettings\.Marks')) 'ui.marksUsed'
```

- [ ] **Step 2: Запустить харнесс и убедиться в провале**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'C:\Users\VRMX\AppData\Local\Temp\opencode\verify_hotkey_cards.ps1'`
Expected: `FAIL ui.settingsClass` и ещё 4 FAIL, `RESULT=FAIL`.

- [ ] **Step 3: Реализовать `AppUiSettings` в `Settings.cs`**

Скопировать шаблон `AppSettings`: `JavaScriptSerializer` → `Dictionary<string,object>`, `Tools.WriteTextAtomic(..., new UTF8Encoding(false))`, файл `Path.Combine(Tools.Root, "app.ui.settings.json")`. Свойства `Marks` и `ShowLog` читают `Get("marks", "true") == "true"` / `Get("showLog", "true") == "true"` и пишут `"true"/"false"`. В `NameMarks.With()` добавить в начало: `if (!AppUiSettings.Marks) return name ?? "";`. `Strip()` оставить как есть.

- [ ] **Step 4: Запустить харнесс**

Run: та же команда. Expected: все `ui.*` → `PASS`; общий `RESULT` может остаться `FAIL` из-за задач 2-4.

- [ ] **Step 5: Записать в журнал**

Добавить строку `Task 1: complete` в `C:\Users\VRMX\AppData\Local\Temp\opencode\settings_tab_ledger.md`.

---

### Task 2: XAML вкладки «Настройки» и локализация

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml` (после строки 478; строка 234)
- Modify: `MonitorPresetsApp\Settings.cs` (`Loc.En`)

**Interfaces:**
- Consumes: `AppUiSettings` (Task 1).
- Produces: имена контролов `BtnSettingsTheme`, `SettingsLang`, `SettingsAutostart`, `SettingsMarks`, `BtnSettingsOpenFolder`, `BtnSettingsOpenLog`, `SettingsShowLog`, `BtnSettingsClearLog`, `BtnAbout`, `LogLabel`.

- [ ] **Step 1: Добавить проверки в харнесс**

```powershell
Check ([regex]::IsMatch($xaml, 'Header="\u041d\u0430\u0441\u0442\u0440\u043e\u0439\u043a\u0438"')) 'ui.tabHeader'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnSettingsTheme"')) 'ui.themeBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsLang"')) 'ui.langBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsAutostart"')) 'ui.autostartBox'
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsMarks"')) 'ui.marksBox'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnSettingsOpenFolder"')) 'ui.folderBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnSettingsOpenLog"')) 'ui.openLogBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="SettingsShowLog"')) 'ui.showLogBox'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnSettingsClearLog"')) 'ui.clearLogBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="BtnAbout"')) 'ui.aboutBtn'
Check ([regex]::IsMatch($xaml, 'x:Name="LogLabel"')) 'ui.logLabel'
Check (-not [regex]::IsMatch($xaml, '\u2699')) 'ui.noGear'
```

- [ ] **Step 2: Запустить харнесс, убедиться в провале**

Expected: `FAIL ui.tabHeader` и остальные новые проверки.

- [ ] **Step 3: Добавить `TabItem` в `MainWindow.xaml`**

После `</TabItem>` «Сценариев» (строка 478) вставить `<TabItem Header="Настройки">` с `ScrollViewer` и `StackPanel` секций «Внешний вид», «Система», «Журнал», «О программе» ровно с перечисленными в Interfaces именами. Заголовок — только текст «Настройки», без ⚙. У TextBlock «Журнал:» (строка 234) добавить `x:Name="LogLabel"`. Статус-бар не трогать.

- [ ] **Step 4: Дополнить `Loc.En`**

Добавить ключи из спецификации: «Настройки», «Метки ▣/◆», «Открыть папку», «Открыть журнал», «Показать журнал», «Скрыть журнал», «Очистить журнал», «О программе», «Внешний вид», «Система», «Журнал», «Тёмная», «Светлая», «Версия», «Путь программы», «Путь журнала».

- [ ] **Step 5: Запустить харнесс**

Expected: все `ui.*` → `PASS`.

- [ ] **Step 6: Записать в журнал**

`Task 2: complete`.

---

### Task 3: Обработчики и инициализация вкладки

**Files:**
- Modify: `MonitorPresetsApp\MainWindow.xaml.cs` (конструктор ~102-106; рядом с `Autostart_Changed` ~1435)

**Interfaces:**
- Consumes: контролы Task 2; `AppUiSettings` Task 1.
- Produces: `RefreshSettingsUi()`, обработчики `SettingsTheme_Click`, `SettingsLang_Click`, `SettingsAutostart_Changed`, `SettingsMarks_Changed`, `SettingsShowLog_Changed`, `BtnSettingsOpenFolder_Click`, `BtnSettingsOpenLog_Click`, `BtnSettingsClearLog_Click`, `BtnAbout_Click`.

- [ ] **Step 1: Добавить проверки в харнесс**

```powershell
Check ([regex]::IsMatch($code, 'void RefreshSettingsUi\(')) 'ui.refreshFn'
Check ([regex]::IsMatch($code, 'void SettingsTheme_Click')) 'ui.themeHandler'
Check ([regex]::IsMatch($code, 'void SettingsLang_Click')) 'ui.langHandler'
Check ([regex]::IsMatch($code, 'void SettingsAutostart_Changed')) 'ui.autostartHandler'
Check ([regex]::IsMatch($code, 'AutostartBox\.IsChecked = on')) 'ui.autostartSync'
Check ([regex]::IsMatch($code, 'void SettingsMarks_Changed')) 'ui.marksHandler'
Check ([regex]::IsMatch($code, 'void SettingsShowLog_Changed')) 'ui.showLogHandler'
Check ([regex]::IsMatch($code, 'LogBox\.Visibility')) 'ui.visibilityApplied'
Check ([regex]::IsMatch($code, 'void BtnSettingsOpenFolder_Click')) 'ui.folderHandler'
Check ([regex]::IsMatch($code, 'void BtnSettingsOpenLog_Click')) 'ui.openLogHandler'
Check ([regex]::IsMatch($code, 'void BtnSettingsClearLog_Click')) 'ui.clearLogHandler'
Check ([regex]::IsMatch($code, 'void BtnAbout_Click')) 'ui.aboutHandler'
Check ([regex]::IsMatch($code, 'Assembly\.GetExecutingAssembly\(\)\.GetName\(\)\.Version')) 'ui.version'
```

- [ ] **Step 2: Запустить харнесс, убедиться в провале**

Expected: `FAIL ui.refreshFn` и остальные новые проверки.

- [ ] **Step 3: Инициализация в конструкторе**

После блока `BtnTheme.Content = ...` вызвать `RefreshSettingsUi()` (внутри — те же `_suppress`-защиты, что и для статус-бара): `SettingsAutostart.IsChecked = AutoStart.IsEnabled()`, `SettingsMarks.IsChecked = AppUiSettings.Marks`, `SettingsShowLog.IsChecked = AppUiSettings.ShowLog`, `LogLabel.Visibility`/`LogBox.Visibility`, подписи кнопок «☾ Тёмная»/«☀ Светлая» и «RU»/«EN». Повторно вызывать `RefreshSettingsUi()` после **`SettingsShowLog_Changed`** и **`SettingsAutostart_Changed`**; после смены темы/языка окно пересоздаётся и инициализация произойдёт сама.

- [ ] **Step 4: Реализовать обработчики**

Точные точки входа перечислены в Interfaces. `SettingsMarks_Changed`: записать `AppUiSettings.Marks`, затем `RefreshPresets()`, `RefreshIconLibrary()`, `RefreshHotkeys()`. `BtnSettingsOpenLog_Click` и `BtnAbout_Click`: путь `%TEMP%\DesktopSchematics.log` через `Path.Combine(Path.GetTempPath(), "DesktopSchematics.log")`. Все внешние вызовы (`Process.Start`, `File.WriteAllText`) обернуть в `try/catch` с `Warn(...)` по образцу `EmptyViewRoot_Click`.

- [ ] **Step 5: Сборка и харнесс**

Run: MSBuild (команда из Global Constraints), затем харнесс.
Expected: `MSBUILD_EXIT=0` (только MSB3644/MSB3270), все `ui.*` → `PASS`.

- [ ] **Step 6: Записать в журнал**

`Task 3: complete`.

---

### Task 4: Восстановление вкладки и итоговая верификация

**Files:**
- Modify: `MonitorPresetsApp\App.xaml.cs` (`RebuildUi()`, строки 226-233)

**Interfaces:**
- Consumes: `MainTabs` из `MainWindow.xaml`.

- [ ] **Step 1: Добавить проверку в харнесс**

```powershell
Check ([regex]::IsMatch($appCode, 'SelectedIndex')) 'ui.restoreTab'
```
(Добавить в начало харнесса `$appCode = [System.IO.File]::ReadAllText((Join-Path $root 'App.xaml.cs'))`.)

- [ ] **Step 2: Запустить харнесс, убедиться в провале**

Expected: `FAIL ui.restoreTab`.

- [ ] **Step 3: Изменить `RebuildUi()`**

Перед `old.Close()` запомнить `int idx = old.MainTabs.SelectedIndex;`; после `w.ShowMain()` получить новое окно и, если оно не null, поставить `SelectedIndex = Math.Min(idx, newWindow.MainTabs.Items.Count - 1)` (при `idx >= 0`). Остальной код (`UpdateTrayText`) не трогать.

- [ ] **Step 4: Сборка, деплой и харнесс**

Run: MSBuild → deploy → харнесс.
Expected: `MSBUILD_EXIT=0`, `RESULT=PASS`.

- [ ] **Step 5: Визуальная проверка**

`verify_settings_tab.ps1` (создать по образцу `verify_scheme_snap.ps1`): открыть вкладку «Настройки» (координаты взять из снимка), снять `settings_tab.png`; выключить метки → снимок, проверить, что имена в списках потеряли ▣/◆, а файлы в `presets\` не изменились; скрыть/показать журнал; сменить тему и убедиться, что после пересоздания окна открыта вкладка «Настройки». Все снимки показать через `tools.browser.preview` + `file:///`-ссылки.

- [ ] **Step 6: Проверки целостности**

Run: `verify_presets_unchanged.ps1`, сравнение хэшей `app.settings.json` и `app.settings.user.real.json`.
Expected: `PRESETS_IDENTICAL=True`, `SETTINGS_IDENTICAL=True`. Мониторы не перестраивались.

- [ ] **Step 7: Записать в журнал**

`Task 4: complete` + итог `RESULT=PASS`.
