# AGENTS.md — проект Desktop Schematics

Этот файл дополняет глобальный `C:\Users\VRMX\.config\opencode\AGENTS.md` и описывает
только особенности данного проекта. При конфликте приоритет у явных указаний
пользователя в текущей задаче.

## Что это

Графическая утилита для пресетов мониторов, значков, раскладок окон и событий.
Код — WPF / C# 5 / .NET Framework 4.8, классический (не SDK-стиля) проект
`Desktop Schematics\MonitorPresets.csproj`. Работает поверх внешних утилит
`MultiMonitorTool.exe`, `DesktopOK.exe` (лежат в этой папке). Результат сборки —
`Desktop Schematics\bin\Desktop Schematics.exe`, рабочая копия — корневой
`Desktop Schematics.exe`. Live-приложение называется «Desktop Schematics».

**Первое действие в новой сессии:** прочитать
`docs\superpowers\HANDOFF.md` — там актуальное состояние, правила и команды.
Подробное описание возможностей — в `README_DesktopSchematics.txt`.

## Язык

- Ответы пользователю и весь интерфейс приложения — **только на русском**.
- Логи и имена файлов остаются на русском (это диагностика и совместимость
  с уже сохранёнными пресетами).

## Структура

- `Desktop Schematics\` — исходники (WPF-проект).
  - `Settings.cs` — локализация (`Loc.En`), метки имён `NameMarks`
    (`▣` пресет, `◆` значки, `◧` раскладки окон), `AppUiSettings`.
  - `Services.cs` — `Tools` (Root, SafeName, WriteTextAtomic, LoadNames…).
  - `Services.Store.cs` — `PresetStore`, `IconLayoutStore`, `PresetLayout`.
  - `Services.Capture.cs` — P/Invoke и захват снимков (`DesktopCapture`,
    `SaveSelectedWindows` для вкладки «Окна»).
  - `Services.Windows.cs` — хранилище раскладок окон (`WindowLayoutStore`),
    перечисление/восстановление внешних окон (`app.windows.json`).
  - `Services.Monitors.cs` — опрос мониторов (`MonitorService.GetMonitors`).
  - `Events.cs`, `EventTriggers*.cs` — события и их триггеры.
  - `EventDialog.xaml(.cs)`, `WindowPickerDialog.xaml(.cs)` — диалоги.
  - `Themes\Dark.xaml`, `Themes\Light.xaml` — темы (неявные стили
    Button/TextBlock/CheckBox/TextBox/ListBox). ListView/GridView в темах
    удалены; диалог «Выбор окон» стилизуется локально.
- `presets\` — 13 файлов пресетов и снимков. **НЕ трогать.**
- `app.settings.json`, `app.events.json`, `presets.settings.json` — данные
  приложения. **НЕ трогать напрямую** (только через `Tools.*` API).
- `app.windows.json`, `windows\` — раскладки окон и их снимки.

## Сборка

Проект классический, C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`:

```
MSBuild.exe "Desktop Schematics\MonitorPresets.csproj" /p:FrameworkPathOverride="<папка>\refs" /p:TargetFrameworkVersion=v4.8
```

Скрипт-обёртка: `build\build_task12.ps1`. Установщик: `build\build_installer.ps1`.
Деплой и перезапуск: `build\deploy_restart.ps1`. Версию задаёт `build\version.txt`,
перенос в `AssemblyInfo.cs` и `BuildDate` делает `build\set_version.ps1`.
Допустимы штатные предупреждения MSB3644/MSB3270/CS0414; успех = `MSBUILD_EXIT=0`.

## Рабочий процесс (важно)

- Режим выполнения: **inline** (`executing-plans` + TDD `RED→GREEN`), без
  подагентов, если пользователь не попросит иначе.
- Харнессы лежат в `tests\verify_*.ps1`. Агрегатор — `tests\run_verify_all.ps1`.
  Успех: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
  Старый сценарий `make-review.ps1` / `PROMOTED=True` больше не используется.
- **`.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.**
  Запуск: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '<путь>.ps1'`.
  tools-gate блокирует подстроку `format` даже в переменной — обход:
  `'Format-' + 'Table'`.
- **После крупных изменений и исправлений делать автоматически, без отдельной
  просьбы:** обновить версию, собрать exe и установщик, задеплоить,
  пересобрать Граф и сделать git-коммит.
  - Версия: `build\version.txt` → `build\set_version.ps1`, затем `.iss`, README,
    актуальная spec (`docs\superpowers\specs\2026-11-21-data-policy-and-release.md`)
    и ожидания `tests\verify_app_version.ps1` / `tests\verify_installer.ps1`.
  - Установщик: `DS_<VERSION>-<SUFFIX>_setup.exe` (префикс `DS_`, не `desktopschematics_`).
  - Граф: `$py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'`;
    `& $py graphify-local\run.py update '<root>' --force`. Служебные файлы и бэкап
    удалять через `[System.IO.File]::Delete` / `[System.IO.Directory]::Delete`.
  - Деплой: `build\deploy_restart.ps1` только после `HARNESS_FAIL=0` и
    `MSBUILD_EXIT=0`. Успех = `hash match: True`.
- Леджер решений и проверок: `%TEMP%\opencode\sdd-new-triggers\progress.md`.
  Краткая справка для новой сессии: `docs\superpowers\HANDOFF.md`.
- Спеки и планы: `docs\superpowers\specs\`, `docs\superpowers\plans\`
  (перед кодом — brainstorming → writing-plans → план → реализация).
- Системный `python` битый; для скриптов использовать `uv run python`.

## Жёсткие запреты

- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json`.
- Не нажимать кнопку «Применить» и не перестраивать мониторы во время проверок.
- Не включать в коммит пользовательские данные (`presets\`, `app.*.json`,
  `windows\`, `events\`, `hotkeys\`); коммит после крупных изменений делать
  автоматически по правилу выше.
- Не менять формат данных пресетов/событий без крайней нужды (старые правила
  должны оставаться совместимыми).

## Полезные детали

- Метки имён добавляются только в UI (`NameMarks.*`), в файлы не пишутся.
- При перечислении окон исключаются системные окна, своё приложение и
  cloaked-окна; имя монитора берётся из «Схемы» как `custom + " (" + shortId + ")"`.
- GUI-проверка через accessibility ограничена: AX-дерево показывает только
  вкладки главного окна, внутренние элементы вкладок недоступны; координатные
  клики и UIAutomation часто не срабатывают. Не заявлять визуальную проверку
  как пройденную, если она не выполнена.
