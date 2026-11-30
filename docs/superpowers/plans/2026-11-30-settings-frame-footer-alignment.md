# Замкнутая рамка лога и выравнивание нижней панели: план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** сделать нижнюю линию поля лога видимой без прокрутки и совместить нижнюю панель кнопок с рамками панелей «Настроек».

**Architecture:** фиксированная высота сетки лога уменьшается с 360 до 120, чтобы её нижняя граница попадала в видимую область `ScrollViewer` при высоте окна 700. Правый отступ нижней панели зависит от видимости полосы прокрутки: `DataTrigger` переключает `Margin` с `16,6,16,10` на `16,6,20.5,10`.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild, PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-30-settings-frame-footer-alignment-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; успех сборки = `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- Харнесы в `tests\verify_*.ps1`; успех агрегатора = `HARNESS_FAIL=0`.
- Не трогать `userdata\`, `app.*.json` и незакоммиченные правки параллельной сессии (`MainWindow.Scheme.cs`, `tests\verify_pill_toggle_off.ps1`).
- Релиз: версия с минимум тремя числами через точку; мелкая правка увеличивает четвёртый компонент (`0.0.20.5b`), suffix пишется слитно; установщик `DS_0.0.20.5b_setup.exe`.
- Повторная GUI-проверка без явной команды `GUI` не проводится.

## Review Focus

- Окно высотой 700 — нижняя рамка лога видна без прокрутки → проверка `frame.logHeightCompact` в задаче 1.
- Высокая вкладка без полосы прокрутки — нижняя панель не сужается → проверка `frame.footerBaseMargin` в задаче 1.
- Прокрутка видна — правый край не выступает → проверки `frame.footerScrollbarMargin` и `frame.scrollbarTrigger` в задаче 1.
- Старые харнесы, зафиксировавшие 360 и старый отступ, не мешают релизу → проверки задачи 1.
- Расхождение версий в `AssemblyInfo`, `.iss`, README, харнесах и CHANGELOG → проверка `verify_app_version`/`verify_installer` в задаче 2.

---

### Task 1: исправление разметки и харнесов

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml:1019`, `Desktop Schematics/MainWindow.xaml:1037-1043`
- Create: `tests/verify_settings_frame_footer.ps1`
- Modify: `tests/verify_settings_spacing.ps1`, `tests/verify_log_stub_removed.ps1`, `tests/run_verify_all.ps1`

**Interfaces:**
- Consumes: шаблон `Verify-Lib.ps1` (`Src`, `ReadText`, `Check`, `Finalize`), существующие имена `LogBox`, `BtnSettingsApply`.
- Produces: XAML с `Height="120"` у сетки лога и стилем нижнего `DockPanel` с `DataTrigger` на `ComputedVerticalScrollBarVisibility`.

- [ ] **Step 1: написать RED-харнес** `tests/verify_settings_frame_footer.ps1` (ASCII, через `Verify-Lib.ps1`), проверки: `frame.logHeightCompact` (`Height="120"` рядом с `Margin="0,10,0,0"`), `frame.noTallLog` (нет `Height="360"`), `frame.footerBaseMargin` (`Margin="16,6,16,10"`), `frame.footerScrollbarMargin` (`Margin="16,6,20.5,10"`), `frame.scrollbarTrigger` (`ComputedVerticalScrollBarVisibility` и `Value="Visible"` в фрагменте нижней панели), `frame.logBoxKept` (`x:Name="LogBox"`).

- [ ] **Step 2: обновить старые харнесы** — в `verify_settings_spacing.ps1` заменить ожидание `Height="360"` на `Height="120"`, а проверку `spacing.footerAligned` делать на базовый `Margin="16,6,16,10"`; в `verify_log_stub_removed.ps1` заменить строку поиска на `<Grid Margin="0,10,0,0" Height="120">`; в `run_verify_all.ps1` добавить `verify_settings_frame_footer.ps1` в список `$harnesses`.

- [ ] **Step 3: запустить харнесы и зафиксировать RED** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_settings_frame_footer.ps1'` и два обновлённых харнеса. Ожидается `HARNESS_FAIL>0` ровно по новым/изменённым проверкам.

- [ ] **Step 4: внести минимальную правку в XAML** — у сетки лога `Height="120"`; нижний `DockPanel` получает `<DockPanel.Style>` со стилем `TargetType="DockPanel"`, базовым `Margin="16,6,16,10"` и `Style.Triggers` → `DataTrigger Binding="{Binding ComputedVerticalScrollBarVisibility, ElementName=SettingsScroll}" Value="Visible"` задаёт `Margin="16,6,20.5,10"`; у `ScrollViewer` добавить `x:Name="SettingsScroll"`.

- [ ] **Step 5: GREEN и сборка** — повторить харнесы (`HARNESS_FAIL=0`), затем `build\build_task12.ps1` → `MSBUILD_EXIT=0`.

- [ ] **Step 6: коммит** — `git add` только файлы задачи, `git commit -m "fix: close log frame and align settings footer"`.

### Task 2: релиз 0.0.20.5b

**Files:**
- Modify: `build/version.txt`, `CHANGELOG.md`, `README_DesktopSchematics.txt`, `installer/DesktopSchematics.iss`, `tests/verify_app_version.ps1`, `tests/verify_installer.ps1`, `docs/superpowers/specs/2026-11-21-data-policy-and-release.md`

**Interfaces:**
- Consumes: коммит задачи 1, утилиты `build\set_version.ps1`, `build\build_installer.ps1`, `build\deploy_restart.ps1`, `tests\graph_source_hash.ps1`, uv-tool graphify.
- Produces: собранный и задеплоенный `0.0.20.5b`, установщик `DS_0.0.20.5b_setup.exe`, обновлённый граф, коммит релиза.

- [ ] **Step 1: обновить ожидания версии** — заменить в перечисленных файлах `0.0.20.4`/`0.0.20.4b` на `0.0.20.5`/`0.0.20.5b`, добавить секцию CHANGELOG с описанием двух исправлений; в `build/version.txt` установить `VERSION=0.0.20.5`, `SUFFIX=b`, `DATE=30.11.2026`, `ASSEMBLY=0.0.20.5`.

- [ ] **Step 2: применить версию и собрать** — `build\set_version.ps1`, `build\build_task12.ps1` (`MSBUILD_EXIT=0`), `build\deploy_restart.ps1` (`hash match: True`), `build\build_installer.ps1` (`SETUP_EXIT=0`, `SETUP_NAME=DS_0.0.20.5b_setup.exe`), удалить старый `DS_0.0.20.4b_setup.exe`, `tests\verify_installer.ps1` → `FAIL=0`.

- [ ] **Step 3: граф и проверки** — пересобрать граф через uv-tool, обновить `graphify-out\graph_source_hash.txt`, удалить служебные файлы графа, затем `tests\run_verify_all.ps1` (допустимы только два известных внешних красных `userdata.hashesMatch` и пресетный), `tests\verify_app_version.ps1` → `FAIL=0`.

- [ ] **Step 4: коммит релиза** — `git add` только файлы задачи, `git commit -m "release: 0.0.20.5b and closed settings log frame"`.
