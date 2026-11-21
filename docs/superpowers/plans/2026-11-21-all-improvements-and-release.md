# Все улучшения и релиз 0.0.4 beta — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:subagent-driven-development (адаптировано: параллельные субагенты с непересекающимися файлами). Ответы и UI — только русский.

**Goal:** Реализовать 12 новых идей улучшений из обзора проекта, провести релиз `0.0.4 beta` (версия, Граф, сборка, оба установщика, деплой) и сделать один финальный коммит.

**Architecture:** Работы делятся на 5 независимых потоков с жёстко закреплёнными файлами. Каждый поток пишет свои RED-проверки в `tests/verify_<topic>.ps1` (ASCII, `U()` для русского), но НЕ редактирует `tests/run_verify_all.ps1` — агрегатор обновляет координатор после слияния.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический csproj, PowerShell-харнессы, Inno Setup 6, graphify + локальный INI/CFG/ISS-экстрактор.

**Spec:** обзор проекта в чате @437@ и отчёты разведок @432@, @435@.

## Global Constraints
- Язык ответов и интерфейса — русский; логи/имена файлов — как есть.
- C# 5: никаких C# 6+ конструкций (интерполяция, `nameof`, expression-bodied и т.п.).
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`.
- `presets\` (13 файлов) и пользовательские данные НЕ трогать и НЕ коммитить; только шаблоны и git-индекс.
- Не нажимать «Применить» и не перестраивать мониторы во время проверок.
- Коммит — один, только в конце, по явному указанию пользователя @438@.
- Версия релиза: `VERSION=0.0.4`, `SUFFIX=beta`, `DATE=21.11.2026`, `ASSEMBLY=0.0.4.0`.
- Установщик: `desktopschematics_0.0.4-beta_setup.exe` в `installer\Output\` и на Рабочем столе.

## File ownership (не_crossing)
| Поток | Исключительные файлы |
|---|---|
| A — инфраструктура/релиз | `.gitignore`, `build/version.txt`, `build/set_version.ps1`, `Desktop Schematics/AssemblyInfo.cs`, `Desktop Schematics/MainWindow.xaml`, `installer/**`, `tests/**` (кроме verify-скриптов других потоков), `README_DesktopSchematics.txt`, `docs/superpowers/specs/**`, `_ не трогать этот план _` |
| B — локализация/UX | `Desktop Schematics/Settings.cs`, `Desktop Schematics/MonitorPresets.csproj`, `Desktop Schematics/ShotViewer.cs` (+ новые `ShotViewer.*.cs`), `PresetDialog.xaml.cs`, `RenameDialog.cs`, `ImportDialog.cs`, `HotkeyDialog.xaml.cs`, `EventDialog.xaml.cs`, `WindowPickerDialog.xaml.cs`, `tests/verify_localization.ps1` |
| C — бэкап v2 | `Desktop Schematics/Services.Backup.cs`, `Desktop Schematics/MainWindow.Backup.cs`, `tests/verify_backup_v2.ps1` |
| D — поведение | `Desktop Schematics/App.xaml.cs`, `MainWindow.Scheme.cs`, `MainWindow.Presets.cs`, `MainWindow.xaml.cs`, `tests/verify_behavior.ps1` |
| E — уборка | `MainWindow.Events.cs`, `MainWindow.Hotkeys.cs`, `MainWindow.Settings.cs`, `tests/verify_cleanup.ps1` |

## Review Focus
- Свежесть бинарников: хеш корневого exe, `bin\exe` и exe внутри setup должны совпадать после сборки (`verify_build_artifacts.ps1`).
- Утечка данных: `git ls-files` не содержит пользовательских данных и новых архивов (`verify_no_user_data_in_git.ps1`).
- Одновременное применение мониторов: схема и пресет не могут запускаться параллельно (`verify_behavior.ps1`).
- Импорт бэкапа при ошибке оставляет исходные данные (`verify_backup_v2.ps1`).
- Чистый клон: все скрипты находятся в репозитории и не имеют абсолютных путей (`tests/run_verify_all.ps1`).

---

### Task A — Инфраструктура, версия, установщик, тесты, документы
**Files:** см. таблицу, поток A.
**Interfaces:** Produce `AppSettings.ResetCache()` / `AppUiSettings.ResetCache()` ожидаются от потока B (поток C их вызывает). Produce `MainWindow.PickerCreateText` ожидается от потока D (поток A подставляет его в XAML DataTrigger).
- [ ] Version bump: `build/version.txt` → `0.0.4/beta/21.11.2026/0.0.4.0`; `AssemblyInfo.cs` → `0.0.4.0` и `0.0.4 beta`.
- [ ] `.gitignore`: добавить `/*.zip`, `/*.mppack`, `/backup_*/`, `/*.log`, `/query`, `/monitors.cfg`, `/DesktopOK.ini`, `/MultiMonitorTool.cfg`.
- [ ] Перевести `monitors.cfg`, `DesktopOK.ini`, `MultiMonitorTool.cfg` в `installer/templates/` как обезличенные шаблоны; `.iss` использовать `Source: templates\...; DestName: ...`. Убрать оригиналы и `query` из git-индекса (`git rm --cached`), с диска не удалять.
- [ ] `app.ui.settings.template.json`: добавить `"background":"true"`.
- [ ] `.iss`: `#ifndef AppVersion` / `#ifndef SetupSuffix` с значениями по умолчанию из version.txt.
- [ ] Перенести ~40 `.ps1` из Temp в `tests/` и `build/`, заменить абсолютный корень на `$PSScriptRoot`/родителя; сохранить ASCII.
- [ ] Создать `verify_no_user_data_in_git.ps1`, `verify_build_artifacts.ps1`, `verify_backup_runtime.ps1` (из `backup_func_test.ps1`), `run_verify_all.ps1` со всеми verify-скриптами (включая скрипты B–E по именам из плана).
- [ ] `MainWindow.xaml`: `DataTrigger Value="Создать"` → `{x:Static local:MainWindow.PickerCreateText}`.
- [ ] README и спеки: обновить под 6 вкладок, локализацию, бэкап, установщик, политику данных; пометить `remove-event-triggers-design.md` устаревшим; добавить `2026-11-21-data-policy-and-release.md`.
- [ ] RED→GREEN свои проверки; НЕ коммитить.

### Task B — Локализация, мелочи UX, разбиение ShotViewer
**Files:** см. таблицу, поток B.
- [ ] `Localizer.Apply`: обходить строковые `ToolTipService.GetToolTip`; добавитьEn-ключи для ToolTip и хардкодов диалогов.
- [ ] `TranslateMenu` для `PresetListEmptyMenu` вызывается из потока D — не дублировать.
- [ ] Локализовать хардкоды `PresetDialog.xaml.cs`, `RenameDialog.cs`, `ImportDialog.cs`, диалоги.
- [ ] `ShotViewer.ModifiedAt`: для «Окна» брать `WindowLayoutStore.Load(name).SavedAt`, fallback — `File.GetLastWriteTime(ShotPathOf(name))`; `InvariantCulture`.
- [ ] Разбить `ShotViewer.cs` на `ShotViewer.cs`, `ShotViewer.Compare.cs`, `ShotViewer.Bounds.cs`; добавить файлы в csproj.
- [ ] Добавить `public static void ResetCache()` в `AppSettings` и `AppUiSettings` (сбрасывает `loaded` и `data`).
- [ ] Удалить `AppSettings.Hotkeys`, если не используется.
- [ ] RED→GREEN `verify_localization.ps1`; НЕ коммитить.

### Task C — Backup v2
**Files:** см. таблицу, поток C.
- [ ] `BackupManifest`: версия 2 + `checksums` (SHA-256 по записям); читать v1.
- [ ] Лимиты распакованного размера/числа записей; откат из `BackupExisting()` при любом исключении.
- [ ] Экспорт: `FileMode.CreateNew` + подтверждение перезаписи; ретенция `backup_*`.
- [ ] Импорт настроек: режим «Заменить» с подтверждением, вызывать `AppSettings.ResetCache()` / `AppUiSettings.ResetCache()` и перечитать хранилища.
- [ ] Защита от reparse point при проверке пути.
- [ ] RED→GREEN `verify_backup_v2.ps1`; НЕ коммитить.

### Task D — Поведение приложения
**Files:** см. таблицу, поток D.
- [ ] `App.TryBeginApply(string source)` / `EndApply()` на базе `Interlocked`; scheme и preset используют один шлагбаум.
- [ ] Трей: `ApplyPresetInBackground(p, "tray", true, …)` — учитывать `iconLayout`.
- [ ] `SetRunInBackground(true)`: идемпотентно запускать HotkeyManager/EventManager/трей в той же сессии; `false` — останавливать.
- [ ] История событий: учитывать время в дедупликации.
- [ ] `TabSwitch_PreviewKeyDown`: D5/D6 + NumPad5/6.
- [ ] `MainWindow.PickerCreateText` — публичное статическое свойство, использовать вместо `const PickerCreate`.
- [ ] `TranslateMenu` для `PresetListEmptyMenu`; убрать пустые секционные комментарии.
- [ ] RED→GREEN `verify_behavior.ps1`; НЕ коммитить.

### Task E — Уборка мёртвого кода
**Files:** см. таблицу, поток E.
- [ ] Удалить мёртвые `SettingsTheme_Click`/`SettingsLang_Click`, ветку `MenuItem` в `EventEnabled_Click`, отладочный `Log.Write("menu width=…")`.
- [ ] RED→GREEN `verify_cleanup.ps1`; НЕ коммитить.

### Task F — Интеграция и релиз (координатор, после всех потоков)
- [ ] Обновить `tests/run_verify_all.ps1` всеми новыми verify-скриптами; `HARNESS_FAIL=0`.
- [ ] `build_task12.ps1` → MSBUILD_EXIT=0; `build_installer.ps1` → 0.0.4 setup; `test_installer_silent.ps1` 9+/9.
- [ ] Обновить Граф: `python graphify-local\run.py update '<root>' --force`, удалить служебные файлы/бэкап.
- [ ] Деплой: `Stop-Process` + `deploy_restart.ps1` → `hash match: True`; скопировать setup.exe на Рабочий стол, HASH_MATCH=True.
- [ ] Леджер `progress.md`; один коммит со всеми изменениями.
