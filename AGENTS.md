# AGENTS.md — проект Desktop Schematics / MonitorPresetsApp

Этот файл дополняет глобальный `C:\Users\VRMX\.config\opencode\AGENTS.md` и описывает
только особенности данного проекта. При конфликте приоритет у явных указаний
пользователя в текущей задаче.

## Что это

Графическая утилита для пресетов мониторов, значков, раскладок окон и событий.
Код — WPF / C# 5 / .NET Framework 4.8, классический (не SDK-стиля) проект
`MonitorPresetsApp\MonitorPresets.csproj`. Работает поверх внешних утилит
`MultiMonitorTool.exe`, `DesktopOK.exe` (лежат в этой папке). Готовый билд —
`bin\Desktop Schematics.exe`; live-приложение называется «Desktop Schematics».
Подробное описание возможностей — в `README_DesktopSchematics.txt`.

## Язык

- Ответы пользователю и весь интерфейс приложения — **только на русском**.
- Логи и имена файлов остаются на русском (это диагностика и совместимость
  с уже сохранёнными пресетами).

## Структура

- `MonitorPresetsApp\` — исходники (WPF-проект).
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
MSBuild.exe MonitorPresetsApp\MonitorPresets.csproj /p:FrameworkPathOverride="<папка>\refs" /p:TargetFrameworkVersion=v4.8
```

Скрипт-обёртка: `C:\Users\VRMX\AppData\Local\Temp\opencode\build_task12.ps1`.
Допустимы штатные предупреждения MSB3644/MSB3270; успех = `MSBUILD_EXIT=0`.

## Рабочий процесс (важно)

- Режим выполнения: **inline** (`executing-plans` + TDD `RED→GREEN`), без
  подагентов, если пользователь не попросит иначе.
- Изменения проверяются PowerShell-харнессами из
  `C:\Users\VRMX\AppData\Local\Temp\opencode\` (`verify_*.ps1`).
  Агрегатор — `run_verify_all.ps1`. Успех: `HARNESS_FAIL=0`, `FILES=13`,
  `PRESETS_IDENTICAL=True`.
- **`.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.**
  Запуск: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '<путь>.ps1'`.
- Снимки/промоут вместо git-коммитов: `make-review.ps1 -Task N [-Promote]` из
  `C:\Users\VRMX\AppData\Local\Temp\opencode\sdd-new-triggers\`. Успех =
  `PROMOTED=True`. Git-репозиторий инициализирован, но коммит отложен пользователем.
- Леджер решений и проверок: `...\sdd-new-triggers\progress.md`.
- Деплой: `deploy_restart.ps1` **только после** `HARNESS_FAIL=0`,
  `MSBUILD_EXIT=0`, `PROMOTED=True`. Успех = `hash match: True`.
- Спеки и планы: `...\sdd-new-triggers\specs\`, `...\sdd-new-triggers\plans\`
  (перед кодом — brainstorming → writing-plans → план → реализация).

## Жёсткие запреты

- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json`.
- Не нажимать кнопку «Применить» и не перестраивать мониторы во время проверок.
- Не делать git-коммит без явной просьбы.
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
