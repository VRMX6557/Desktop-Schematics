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
- `userdata\` — 19 файлов пользовательских данных: `schemes\` (схемы),
  `screenshots\` (снимки схем), `icons_data\` (раскладки значков и снимки),
  `windows_data\` (раскладки окон и снимки). **НЕ трогать.**
- `app.settings.json`, `app.events.json`, `presets.settings.json` — данные
  приложения. **НЕ трогать напрямую** (только через `Tools.*` API).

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
  - Нумерация (правило пользователя 22.11.2026): версия содержит **минимум три
    числа через точку**; сами числа не ограничены одной цифрой (`0.0.10`,
    `1.12.3`). Мелкая правка увеличивает четвёртый компонент —
    `0.0.8b → 0.0.8.1b → 0.0.8.4b` (`ASSEMBLY=0.0.8.4`),
    крупная — третий: `0.0.9b` (`ASSEMBLY=0.0.9`, `SetupSuffix=0.0.9b`).
  - Формат версии с 22.11.2026: `VERSION` и `SUFFIX` пишутся слитно (`0.0.9b`),
    без слова `beta` и пробела; `AssemblyInformationalVersion` = `VERSION + SUFFIX`.
  - Установщик: `DS_<VERSION><SUFFIX>_setup.exe`, например `DS_0.0.9b_setup.exe`
    (префикс `DS_`, не `desktopschematics_`).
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

- Не трогать `userdata\` (19 файлов), `app.settings.json`, `app.events.json`.
- Не нажимать кнопку «Применить» и не перестраивать мониторы во время проверок.
- Не включать в коммит пользовательские данные (`userdata\`, `app.*.json`,
  `events\`, `hotkeys\`); коммит после крупных изменений делать
  автоматически по правилу выше.
- Не менять формат данных пресетов/событий без крайней нужды (старые правила
  должны оставаться совместимыми).

## Полезные детали

- Метки имён добавляются только в UI (`NameMarks.*`), в файлы не пишутся.
- При перечислении окон исключаются системные окна, своё приложение и
  cloaked-окна; имя монитора берётся из «Схемы» как `custom + " (" + shortId + ")"`.
- GUI-проверка **разрешена пользователем (22.11.2026), но только после его
  разрешения в конкретном случае**: каждый раз, когда она нужна, спрашивать
  разрешение отдельно. Без разрешения проверку не проводить и не заявлять её
  как пройденную. AX-дерево показывает только вкладки главного окна,
  внутренние элементы вкладок недоступны; координатные клики и UIAutomation
  часто не срабатывают — при разрешении использовать доступные средства
  управления Windows (agent-desktop / open-computer-use) и сообщать о result.

## Свод правил для агентов (канонический чек-лист)

Ниже — единый список правил, собранный из этого файла, `HANDOFF.md` и глобального
`C:\Users\VRMX\.config\opencode\AGENTS.md`. При расхождении деталей вышеприведённые
разделы и явные указания пользователя в текущей задаче имеют приоритет.

### Язык и общение
1. Ответы пользователю и весь интерфейс приложения — **только на русском**. Логи и
   имена файлов остаются на русском (диагностика и совместимость с пресетами).
2. GUI-проверка разрешена пользователем (22.11.2026), но **каждый раз требуется
   отдельное разрешение**. Сначала спросить; без разрешения не проверять и не
   заявлять проверку как пройденную. AX-дерево не раскрывает внутренние элементы
   вкладок и трея, поэтому при разрешении использовать agent-desktop /
   open-computer-use и честно сообщать, что удалось увидеть. С 26.11.2026
   **любую GUI-проверку (свою и субагентов) делать также с навыком `impeccable`**:
   загрузить через `skill`, применять рубрики critique/audit в режиме Operate;
   нативные WPF-окна проверять по скриншотам, без браузерного детектора.
3. После создания/сохранения изображения показывать его через
   `tools.browser.preview({path})` и давать в ответе кликабельную `file:///`-ссылку
   и обычный абсолютный путь (правило глобального AGENTS.md).

### Сессия и режим работы
4. **Первое действие в новой сессии** — прочитать `docs\superpowers\HANDOFF.md`;
   леджер — `%TEMP%\opencode\sdd-new-triggers\progress.md`.
5. Режим **inline**: `executing-plans` + `test-driven-development` (RED→GREEN), без
   подагентов, если пользователь не попросит иначе.
6. Перед кодом: `brainstorming` → `writing-plans` → план → реализация. Спеки в
   `docs\superpowers\specs\`, планы в `docs\superpowers\plans\`.
7. Устаревшие упоминания игнорируются: `make-review.ps1`, `PROMOTED=True`, харнессы в
   `%TEMP%`, «коммит только по просьбе» больше не действуют.

### Код и архитектура
8. C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild (не SDK-стиль); не
   использовать синтаксис C# 6+.
9. Метки имён (`▣`/`◆`/`◧`) добавляются только в UI (`NameMarks.*`), в файлы не пишутся.
10. При перечислении окон исключать системные окна, своё приложение и cloaked-окна;
    имя монитора = `custom + " (" + shortId + ")"`.
11. Не менять формат данных пресетов/событий без крайней нужды: старые правила
    должны оставаться совместимыми.
12. Настройки применяются кнопкой «Применить» (deferred apply); параллельные
    применения блокируются общим `Interlocked`-шлагбаумом.

### Жёсткие запреты
13. Не трогать `userdata\` (19 файлов), `app.settings.json`, `app.events.json`,
    `presets.settings.json` — только через `Tools.*` API.
14. Не нажимать «Применить» и не перестраивать мониторы во время проверок.
15. Не включать в коммит пользовательские данные: `userdata\`, `app.*.json`,
    `events\`, `hotkeys\`, `*.zip`, `*.mppack`, `*.log`, `backup_*`.

### Сборка, проверки, релиз
16. Харнессы — `tests\verify_*.ps1`, агрегатор `tests\run_verify_all.ps1`. Успех:
    `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
17. `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
    tools-gate блокирует подстроку `format` даже в переменной → обход `'Format-' + 'Table'`.
18. tools-gate блокирует `Remove-Item -Recurse` и `git log --format=...` → удаление
    через `[System.IO.File]::Delete` / `[System.IO.Directory]::Delete`.
19. Системный `python` битый → использовать `uv run python`; graphify — только uv-tool
    (`C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe`).
20. После крупных изменений **автоматически**: обновить версию → собрать exe и
    установщик → задеплоить → пересобрать Граф → сделать git-коммит.
21. Версия: `build\version.txt` → `build\set_version.ps1` → `.iss`, README, spec
    `2026-11-21-data-policy-and-release.md`, ожидания `verify_app_version.ps1` и
    `verify_installer.ps1`. Приоритет меняется только по явной просьбе. Мелкие
    правки дают четвёртый компонент (`0.0.8.1b`, `0.0.8.4b`), крупные — третий
    (`0.0.9b`). Суффикс пишется слитно: `0.0.9b`, не `0.0.9 beta`.
22. Имя установщика `DS_<VERSION><SUFFIX>_setup.exe`, например `DS_0.0.9b_setup.exe`,
    префикс `desktopschematics_` больше не используется.
23. Деплой `build\deploy_restart.ps1` — только после `HARNESS_FAIL=0` и
    `MSBUILD_EXIT=0`; успех = `hash match: True`.
24. Граф: `& $py graphify-local\run.py update '<root>' --force`. Допустимые
    предупреждения MSBuild: MSB3644/MSB3270/CS0414; успех = `MSBUILD_EXIT=0`.

### Память
25. Согласно HANDOFF, долгая память (`mem.remember`) недоступна
    (`MEMORY_UNREACHABLE`, `ECONNREFUSED`) — правила живут в `AGENTS.md` и HANDOFF;
    повторно не писать в память без починки сервиса. Это зафиксированное состояние
    на 22.11.2026, а не результат текущей проверки.

### Визуальные изменения
26. Если изменения касаются внешнего вида (UI, макеты, диалоги, стили, отступы,
    цвета, подписи в интерфейсе), **всегда** сначала делать макет «до/после» в
    браузере (visual companion навыка brainstorming) и дожидаться утверждения;
    только после этого переходить к spec/плану и коду. Правило пользователя от
    23.11.2026.
27. После создания макета обязательно присылать скриншот готового экрана:
    сохранить изображение, показать его через `tools.browser.preview({path})`
    и дать в ответе кликабельную `file:///`-ссылку и обычный абсолютный путь
    по правилу глобального `AGENTS.md`. Правило пользователя от 23.11.2026.
28. Браузер с макетом открывать на другом мониторе, не на том, где работает
    пользователь. Правило пользователя от 23.11.2026.

### Публикация
29. Перед любой публикацией определить тип: закрытая (CLOSED) или открытая (OPEN).
    Если пользователь не указал явно открытую — считать закрытой и уточнить. Полная
    инструкция для агентов: `docs\superpowers\PUBLISHING.md`.
30. Разработка ведётся в приватном репозитории. Открытая публикация — только через
    `build\publish_public.ps1` (чистый снимок по allowlist, тег из `build\version.txt`);
    публичный remote не подключать к рабочей копии и не пушить из неё.
31. Установщик публикуется как ассет GitHub Release, не в git. Опубликованные теги
    не перезаписываются. `userdata\`, `app.*.json`, `events\`, `hotkeys\`,
    внутренние документы и бинарники третьих лиц в открытый репозиторий не попадают.
