# About Dialog Dark Theme Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Заменить системный MessageBox окна «О программе» на собственный WPF-диалог в тёмной теме с шестью строками, ссылкой VRMX на GitHub и без кнопки «ОК».

**Architecture:** `BtnAbout_Click` создаёт `AboutDialog` с `Owner = this` и вызывает `ShowDialog()`. Диалог сам строит шесть строк через `Loc.T`, получая четыре значения параметрами конструктора; цвета берутся через `DynamicResource`, чтобы следовать за активной темой. Закрытие — крестиком и Esc.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild-проект, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-23-about-dark-theme-design.md`

## Global Constraints

- C# 5: без интерполяции строк, expression-bodied членов, `nameof`.
- Классический `.csproj`: каждый новый XAML — `<Page Include>` + `<Compile Include>` с `<DependentUpon>`.
- `.ps1` — только ASCII; русские строки через `U()`; без `Format-Table`; удаление через .NET `File.Delete`/`Directory.Delete`, не `Remove-Item -Recurse`.
- Релиз: `VERSION=0.0.12.7`, `SUFFIX=b`, `ASSEMBLY=0.0.12.7` (ровно четыре компонента; пять дают CS0647); установщик `DS_0.0.12.7b_setup.exe`.
- Не трогать `presets\`, `app.*.json`, `windows\`, `events\`, `hotkeys\`; не нажимать «Применить» и не перестраивать мониторы при проверках.
- Хеш Графа пересчитывать после ЛЮБОЙ правки `.md`/`.txt`/`.cs`; в `graphify-out\graph_source_hash.txt` — чистый 64-hex без префикса.
- Язык ответов и интерфейса — русский; логи и имена файлов остаются русскими.

## Review Focus

- Смена темы во время открытого диалога → цвета обновляются, потому что все кисти `DynamicResource`, а не `StaticResource`. Тест: `about.resourceBinding` в Task 2.
- Английский режим → подпись «Разработчик» локализована, «VRMX» и URL остаются как есть. Тесты: `about.developerLocalized`, `about.developerKey` в Task 2.
- Закрытие без кнопки → Esc и крестик закрывают окно; тест `about.escapeClose` в Task 2.
- Гиперссылка → `NavigateUri` и обработчик `RequestNavigate` присутствуют; тест `about.githubLink` в Task 2.
- Отсутствие системного MessageBox в обработчике → тест `about.noMessageBox` в Task 2.

---

### Task 1: RED-харнес

**Files:**
- Create: `tests/verify_about_dialog.ps1`

**Interfaces:**
- Consumes: `Src`, `U`, `Check` из `tests/Verify-Lib.ps1`.
- Produces: харнес с именами проверок `about.*`, который Task 2 делает зелёным.

- [ ] **Step 1: Создать харнес с проверками будущего поведения**

`tests/verify_about_dialog.ps1`: `. "$PSScriptRoot\Verify-Lib.ps1"`; прочитать через `Src`: `MainWindow.xaml.cs`, `Settings.cs`, `MonitorPresets.csproj`, `AboutDialog.xaml`, `AboutDialog.xaml.cs`. Локальная функция `Slice` (как в `verify_ui_design_fixes.ps1`) для куска от `BtnAbout_Click` до `EmptyViewRoot_Click`. Русские строки задать через `U()` (коды: Разработчик = `1056,1072,1079,1088,1072,1073,1086,1090,1095,1080,1082`).

Проверки (все на текущем коде должны быть FAIL):
- `about.filesExist` — оба файла диалога существуют;
- `about.csprojRegistered` — в .csproj есть `Include="AboutDialog.xaml"` и `Include="AboutDialog.xaml.cs"`;
- `about.showDialog` — в срезе `BtnAbout_Click` есть `new AboutDialog` и `ShowDialog()`;
- `about.noMessageBox` — в том же срезе нет `MessageBox.Show`;
- `about.developerLocalized` — в `AboutDialog.xaml.cs` есть `Loc.T(U(...Разработчик...))`;
- `about.developerKey` — в `Loc.En` есть ключ `U(...Разработчик...)` и значение `Developer`;
- `about.githubLink` — есть `https://github.com/VRMX6557`, `NavigateUri` и `RequestNavigate` (в XAML или .cs);
- `about.escapeClose` — есть `Key.Escape` и `Close()`;
- `about.resourceBinding` — в `AboutDialog.xaml` есть `DynamicResource WindowBg` и нет `StaticResource WindowBg`;
- `about.noOkButton` — в `AboutDialog.xaml` нет `<Button`.

- [ ] **Step 2: RUN RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_about_dialog.ps1'`
Expected: `EXIT=1`, FAIL все проверки `about.*` (кроме `about.developerKey` — он уже зелёный после правки `Settings.cs`).

- [ ] **Step 3: Коммит RED**

`git add tests/verify_about_dialog.ps1 && git commit -m "Test: about dialog dark theme harness (RED)."`

---

### Task 2: Реализация диалога

**Files:**
- Create: `Desktop Schematics/AboutDialog.xaml`
- Create: `Desktop Schematics/AboutDialog.xaml.cs`
- Modify: `Desktop Schematics/MonitorPresets.csproj:60-105`
- Modify: `Desktop Schematics/MainWindow.xaml.cs:205-215`
- Test: `tests/verify_about_dialog.ps1`

**Interfaces:**
- Consumes: `Loc.T`, `AppVersion()`, `BuildDate`, `Tools.Root` из Task 1 окружения; `U()`-коды из Task 1.
- Produces: `public AboutDialog(string version, string buildDate, string appPath, string logPath)`; `BtnAbout_Click` вызывает `new AboutDialog(AppVersion(), BuildDate, Tools.Root, logPath) { Owner = this }.ShowDialog()`.

- [ ] **Step 1: Создать `AboutDialog.xaml`**

Корневой `<Window>` по шаблону `EventDialog.xaml` L1-11: `x:Class="MonitorPresets.AboutDialog"`, Title=`U(...О программе...)` можно оставить русской строкой прямо в XAML (файл не обязан быть ASCII), `Icon="appicon.ico"`, `Width="460"`, `SizeToContent="Height"`, `ResizeMode="NoResize"`, `WindowStartupLocation="CenterOwner"`, `ShowInTaskbar="False"`, `Background="{DynamicResource WindowBg}"`, `FontFamily="Segoe UI" FontSize="12"`, `KeyDown="Window_KeyDown"`. Внутри `Grid Margin="18"`: строка заголовка с эллипсом `Fill="{DynamicResource Accent}"` и белым «i»; пять именованных `TextBlock` (`ProgramRow`, `VersionRow`, `BuildRow`, `AppPathRow`, `LogPathRow`) с `Foreground="{DynamicResource Fg}"` и `TextWrapping="Wrap"`; строка разработчика — `TextBlock` с `<Run x:Name="DeveloperLabel"/>` и `<Hyperlink NavigateUri="https://github.com/VRMX6557" RequestNavigate="Hyperlink_RequestNavigate" Foreground="{DynamicResource Accent}">VRMX</Hyperlink>`. Никакого `<Button`.

- [ ] **Step 2: Создать `AboutDialog.xaml.cs`**

`namespace MonitorPresets`, `public partial class AboutDialog : Window`. Конструктор `AboutDialog(string version, string buildDate, string appPath, string logPath)` вызывает `InitializeComponent()` и присваивает шесть строк через `Loc.T(...)`: `ProgramRow` = `Loc.T("Программа") + ": Desktop Schematics"`, `DeveloperLabel.Text` = `Loc.T("Разработчик") + ": "`, `VersionRow`, `BuildRow`, `AppPathRow`, `LogPathRow` — из параметров. Обработчик `Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)` → `Process.Start(e.Uri.ToString())`. Обработчик `Window_KeyDown(object sender, KeyEventArgs e)` → `if (e.Key == Key.Escape) Close();`. using-директивы по образцу `EventDialog.xaml.cs`.

- [ ] **Step 3: Зарегистрировать файлы в .csproj**

Добавить рядом с `EventDialog`: `<Page Include="AboutDialog.xaml">` + `<Generator>MSBuild:Compile</Generator>` + `<SubType>Designer</SubType>` + `</Page>`; и `<Compile Include="AboutDialog.xaml.cs"><DependentUpon>AboutDialog.xaml</DependentUpon></Compile>` — скопировать структуру из L64/L97.

- [ ] **Step 4: Заменить обработчик в MainWindow.xaml.cs**

В `BtnAbout_Click` оставить вычисление `logPath`, убрать сборку `text` и `MessageBox.Show`, записать:
`new AboutDialog(AppVersion(), BuildDate, Tools.Root, logPath) { Owner = this }.ShowDialog();`

- [ ] **Step 5: GREEN-прогон**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_about_dialog.ps1'`
Expected: все проверки PASS, `EXIT=0`.

- [ ] **Step 6: Сборка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`
Expected: `MSBUILD_EXIT=0`, только штатные предупреждения MSB3644/MSB3270/CS0414.

- [ ] **Step 7: Коммит**

`git add Desktop\ Schematics/AboutDialog.xaml Desktop\ Schematics/AboutDialog.xaml.cs Desktop\ Schematics/MonitorPresets.csproj Desktop\ Schematics/MainWindow.xaml.cs tests/verify_about_dialog.ps1 && git commit -m "UI: dark About dialog with GitHub link."`

---

### Task 3: Релиз 0.0.12.7b

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `docs/superpowers/HANDOFF.md`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`
- Produces: установщик `DS_0.0.12.7b_setup.exe`, обновлённый Граф, чистый полный прогон, GUI-проверка.

- [x] **Step 1: Обновить версию**

Заменить `0.0.12.6` → `0.0.12.7` во всех перечисленных файлах; `DATE=23.11.2026` не менять. В `docs/superpowers/HANDOFF.md` поставить `PENDING_SETUP_SHA256` / `PENDING_EXE_SHA256`. Run: `build\set_version.ps1`. Expected: `VERSION=0.0.12.7b`, `ASSEMBLY=0.0.12.7`.

- [x] **Step 2: Сборка, деплой, установщик**

Закрыть процесс Desktop Schematics перед сборкой. `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `build\deploy_restart.ps1` → `hash match: True`; `build\build_installer.ps1` → `DS_0.0.12.7b_setup.exe`. Подставить реальные SHA256 в HANDOFF вместо `PENDING_*`.

- [x] **Step 3: Граф и полный прогон**

Пересобрать Граф через uv-tool python; удалить служебные файлы из `graphify-out\` через .NET Delete; записать чистый хеш из `tests\graph_source_hash.ps1` в `graphify-out\graph_source_hash.txt`. Run: `tests\run_verify_all.ps1`. Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12.7b_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`, `graph.fresh` PASS, `artifact.hashMatch` PASS.

- [x] **Step 4: GUI-проверка**

Разрешение пользователя уже получено («GUI разрешаю до и после исправления»). Открыть вкладку «Настройки», нажать «О программе», проверить тёмный фон, 6 строк, порядок «Разработчик» под «Программа», серую/акцентную ссылку VRMX, отсутствие кнопки «ОК», закрытие по Esc и крестиком. «Применить» не нажимать.

- [x] **Step 5: task-done и коммит**

`task-done` для Task 3 с BASE = хеш коммита Task 2. Затем `git commit -m "UI: About dialog dark theme release 0.0.12.7b."` — включить скриншот `docs/superpowers/screenshots/about-dark-theme-link.png`, НЕ включать пользовательские данные.
