# Desktop Schematics

## Поддержать автора

- [Boosty](https://boosty.to/vrmx)
- [DonationAlerts](https://www.donationalerts.com/r/vrmx)

## Кратко

**Desktop Schematics** — Windows-утилита для сохранения и быстрого восстановления рабочего пространства:
схемы мониторов, раскладки значков, позиции окон и объединяющие их профили.
Нужен **.NET Framework 4.8** и внешние **MultiMonitorTool.exe** + **DesktopOK.exe**.
Интерфейс по умолчанию русский; английский можно включить отдельно в настройках. Приложение сворачивается в трей и работает с горячими клавишами и событиями.

**English:** Windows app for saving/restoring monitor layouts, desktop icons, window positions and profiles. Needs **.NET Framework 4.8** and **MultiMonitorTool.exe** / **DesktopOK.exe**. Install `DS_*_setup.exe` from **Releases**, no admin; Russian UI is default, English can be enabled in **Настройки / Settings**. `*` is a placeholder, not input; choose the real filename. See **Быстрый старт**, **Releases**, `LICENSE`, and **Поддержать автора**.

## Быстрый старт

1. Установите **.NET Framework 4.8 Runtime**; если нужно, скачайте **Runtime** с официальной страницы [Microsoft .NET Framework 4.8](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48).
2. Откройте [**Releases** этого репозитория](https://github.com/VRMX6557/Desktop-Schematics/releases).
3. Скачайте `DS_*_setup.exe` и запустите. **`DS_`** — префикс; **`*`** означает версию/суффикс; **`_setup.exe`** — концовка. `*` не вводить: берите файл с реальным именем, актуальное имя видно на странице релиза. **Без прав администратора**, установка в `%LOCALAPPDATA%`; данные — в `userdata\`. Версия не хардкодится в README.
4. Создайте тестовый профиль, сохраните раскладку, измените и восстановите. Для резерва — экспорт ZIP.

**Внешние программы.** `MultiMonitorTool.exe` ([NirSoft](https://www.nirsoft.net/utils/multi_monitor_tool.html)) и `DesktopOK.exe` ([SoftwareOK](https://www.softwareok.com/?seite=Microsoft/DesktopOK)) — отдельные утилиты, не код под MIT. Для `DS_*_setup.exe`, собранного `build_installer.ps1`, они **упаковываются установщиком**; отдельно качать не нужно. Для сборки из исходников/работы без установщика положите их рядом с `Desktop Schematics.exe`. Без них соответствующие мониторы/значки могут не работать. Скачивайте с сайтов разработчиков и соблюдайте их лицензии. Минимальная Windows не утверждается; ориентируйтесь на требования `.NET Framework 4.8`, `MultiMonitorTool`, `DesktopOK` и своей конфигурации.

## Что сохраняется, что нет, риски

**Сценарий ноутбук + внешний монитор.** Сохраните профиль при подключённом мониторе; отключите; подключите обратно; восстановите вручную или проверьте сценарий по **подключение монитора**. Автовосстановление зависит от настроек сценария, не гарантируется; отдельное **отключение монитора** не обещаем. Если монитор отключён, восстанавливайте после подключения; что происходит с окнами на отключённом мониторе — проверьте на тестовом профиле.

**Сохраняется раскладка, не содержимое.** Профили связывают схему мониторов, значки, окна. Схемы мониторов — выбранная раскладка; значки — позиции + снимки для предпросмотра; окна — позиции выбранных окон. **Не сохраняется/не восстанавливается:** содержимое окон, состояние приложений, открытые файлы, фокус, несохранённые данные, обои/панель задач/приложения, если не выбрано отдельно; точное входит — смотрите в редакторе. Окна: **«Открыть и переместить»** vs **«Только переместить»**; во втором режиме окно само приложением не открывается.

**Риски.** Применение может перестроить мониторы, изменить размеры/положение окон, восстановить значки; сценарии могут применить профиль автоматически. Проверьте на тестовом профиле; сделайте экспорт ZIP/резерв `userdata`; не применяйте во время важной работы без проверки. Кнопка **«Применить»** — явное действие; в автоматических проверках её не нажимаем.

## Возможности

- **Профили** — схема мониторов + значки + окна; применение одной кнопкой.
- **Схемы** — захват текущей раскладки, редактирование, масштабирование, применение, сохранение.
- **Значки** — сохранение/восстановление, снимки рабочего стола, предпросмотр.
- **Окна** — захват выбранных окон, восстановление; «Открыть и переместить» / «Только переместить».
- **Сценарии** — горячие клавиши и события: расписание, бездействие, питание, подключение монитора, активное приложение, процесс, голосовая команда.
- **Настройки** — тема, язык, автозапуск, журнал, ограничения снимков, экспорт/импорт ZIP, трей.

## Для разработчиков

Обычному пользователю не нужно. Сборка из исходников отделена; правила публикации — `docs\superpowers\PUBLISHING.md`.

- Нужны **.NET Framework 4.8 Targeting Pack / Developer Pack** ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)), **MSBuild из .NET Framework 4.8**, для установщика **Inno Setup 6**; `refs\*.dll` не обязательны при targeting pack. Прямая `MSBuild.exe ...` может с `/p:FrameworkPathOverride=<refs> /p:TargetFrameworkVersion=v4.8`.
- `build\set_version.ps1` берёт `build\version.txt`, **только** патчит 3 поля `AssemblyInfo.cs` + `const string BuildDate` в `MainWindow.xaml.cs`, не `.iss`/README/PUBLISHING/harnesses. `DS_*_setup.exe` получает версию из exe + `SetupSuffix`.
- `build\set_version.ps1` → `build\build_task12.ps1` → `Desktop Schematics\bin\Desktop Schematics.exe` → **обновить корневой `Desktop Schematics.exe`** → `build\build_installer.ps1`. `build_task12` **не** копирует `bin\` в корень. `MultiMonitorTool.exe` + `DesktopOK.exe` в корне; `.iss` пакует их, не `userdata`. `DS_*_setup.exe` не в git.
- `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`; успех `MSBUILD_EXIT=0`, `SETUP_EXIT=0`, `HARNESS_FAIL=0`, `PRESETS_IDENTICAL=True`, `USERDATA_UNCHANGED=True`, `PASS graph.fresh`, `RESULT=PASS`, `FAIL=0`, `FILES=13`, `*_FAIL=0`; `FILES=19` для `userdata` брать из вывода. `.ps1` ASCII, без `Format-Table`, `U()`, `.NET Delete`, `uv run python`. Формат пресетов/событий не менять.
- `CLOSED` = приватный repo, `OPEN` = отдельный чистый публичный snapshot; **не лицензия**. `PUBLISHING`. `userdata\`, `app.*.json`, `app.settings.json`, `app.events.json`, `app.windows.json`, `app.voice.json`, `app.profiles.json`, `app.icon_*.json`, `events`, `hotkeys`, `userdata`-файлы `.png/.txt/.dok/.cfg/.json`, `userdata`-папки пустые; `*.zip/.mppack/.log`, `backup_*`, `*.exe`, `*.dll`, `refs`, `AGENTS`, `docs\superpowers`, `graphify-out`, `installer\Output`, `screenshots`, `schemes`, сторонние бинарники не коммитим/не публикуем; теги не перезаписываем.
- `userdata` локальный, не Git; не меняется проверками (`USERDATA_UNCHANGED=True`, `PRESETS_IDENTICAL=True` = не изменилось, не совпадение с эталоном); `tests\presets_before_icon.txt` не подгонять; резерв ZIP. `verify_public_docs`, `verify_no_user_data_in_git`, `verify_public_publish`, `verify_ci_workflow`.

## Лицензия

Собственный код/документация **Desktop Schematics** — **MIT**, см. [`LICENSE`](LICENSE); `Copyright (c) 2026 Desktop Schematics contributors`. `MIT` не покрывает `MultiMonitorTool.exe`, `DesktopOK.exe`, другие сторонние утилиты/библиотеки: свои лицензии (`License`, `EULA`), ссылки выше; соблюдайте их. `CLOSED`/`OPEN` не меняет лицензию. `userdata` не публикуется.
