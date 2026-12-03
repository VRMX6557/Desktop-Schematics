# Desktop Schematics

**Windows-утилита (WPF / .NET Framework 4.8)** для сохранения и быстрого восстановления рабочего пространства: схемы мониторов, раскладки значков, позиции окон и объединяющие их профили.

Интерфейс по умолчанию русский; английский можно включить в настройках. Приложение сворачивается в трей, работает с горячими клавишами и сценариями (события). Работает поверх внешних **MultiMonitorTool.exe** и **DesktopOK.exe**.

## Поддержать автора

Донат **добровольный** и **не влияет на лицензию**: не открывает платные функции, не меняет **MIT**, не даёт прав на сторонние программы; приложение работает без оплаты. Условия Boosty/DonationAlerts смотрите на их сайтах.

- [Boosty](https://boosty.to/vrmx)
- [DonationAlerts](https://www.donationalerts.com/r/vrmx)

## Быстрый старт

1. Установите **.NET Framework 4.8 Runtime**, если его нет ([Microsoft .NET Framework 4.8](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)). Установка самого Runtime может требовать прав администратора; установщик приложения ставится без администратора.
2. Откройте страницу **Releases** репозитория: [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases). Это приватный репозиторий — нужен доступ к нему.
3. На странице релиза скачайте установщик — файл `.exe`, имя которого начинается на `DS_` и заканчивается на `_setup.exe` (например, `DS_0.0.0b_setup.exe` — это только пример формата; берите актуальный файл со страницы релиза). Запустите его. Приложение ставится в `%LOCALAPPDATA%\Desktop Schematics`. В официальный установщик входят `MultiMonitorTool.exe` и `DesktopOK.exe`.
4. Сделайте **тестовый профиль**, сохраните раскладку, измените её и восстановите; перед важной работой сделайте **экспорт ZIP** (резерв `userdata`).

Язык: **Настройки → Внешний вид → Язык → English → Применить**; потом **Settings → Appearance → Language → English → Apply**. Кнопку применяет пользователь.

Если запускаете **без установщика / из исходников**, положите `MultiMonitorTool.exe` ([NirSoft](https://www.nirsoft.net/utils/multi_monitor_tool.html)) и `DesktopOK.exe` ([SoftwareOK](https://www.softwareok.com/?seite=Microsoft/DesktopOK)) рядом с `Desktop Schematics.exe`. Без них соответствующие мониторы/значки могут не работать. Это **отдельные программы** со своими лицензиями, **не** под MIT; качать с сайтов разработчиков.

## Требования

- **Windows**; **.NET Framework 4.8** (`v4.8`, не `.NET Core`/`.NET 8`). Пользователю нужен **Runtime**; для сборки из исходников — **Targeting Pack / Developer Pack**. Минимальная версия Windows **не заявляется**.
- Установщик — файл `.exe` со страницы релиза (имя вида `DS_..._setup.exe`), без администратора, в `%LOCALAPPDATA%\Desktop Schematics`; данные — `userdata\`.
- `MultiMonitorTool.exe` + `DesktopOK.exe`: в официальном установщике есть; без установщика/из исходников — рядом с exe; отдельные программы, свои лицензии, **не** под MIT.

## Возможности

- **Профили** — схема мониторов + значки + окна; применение одной кнопкой.
- **Схемы** — захват текущей раскладки, редактирование, применение, сохранение.
- **Значки** — сохранение/восстановление, снимки для предпросмотра (снимок рабочего стола **не** сохраняет обои).
- **Окна** — захват выбранных окон, восстановление; «Открыть и переместить» / «Только переместить» (во втором окно приложением не открывается).
- **Сценарии** — горячие клавиши и события (расписание, бездействие, питание, подключение/отключение монитора, запуск/закрытие процесса; проверяйте конфликты и требования в настройках).
- **Настройки** — тема, язык, автозапуск, журнал, экспорт/импорт ZIP, трей.

## Что сохраняется, что не сохраняется, риски

**Сохраняется раскладка, не содержимое.** Схемы — выбранная раскладка мониторов; значки — позиции (+ снимки для предпросмотра); окна — позиции выбранных окон. **Не сохраняется/не восстанавливается:** содержимое окон, состояние приложений, открытые файлы, фокус, несохранённые данные, обои/панель задач/приложения.

**Риски.** «Применить»/`Apply` — явное действие пользователя; применение может перестроить мониторы, изменить размеры/положение окон, восстановить значки; сценарии могут применить профиль автоматически. Сценарии работают только при включённом режиме **«Работать в фоне»** и при запущенном приложении; если фон выключен — горячие клавиши и события не работают. Не применяйте во время эфира/важной работы без проверки, особенно полноэкранные окна. Несохранённая работа внутри окон не спасается. **Отмены автоматического применения/Undo нет**; предпросмотр (dry-run) не обещаем — сначала тестовый профиль + экспорт ZIP/резерв `userdata`.

**Ноутбук + внешний монитор.** Сохраните профиль; подключите/отключите монитор; восстановите вручную или проверьте сценарий «подключение монитора». Если монитор отключён, поведение окон не гарантируется — восстанавливайте после подключения. **Автовосстановление зависит от настроек сценария и не гарантируется**; автозапуск/трей не гарантируют автовосстановление. Событие монитора реализовано в режимах **«Подключение» / «Отключение» / «Оба»**; при этом гарантировать восстановление всё равно нельзя.

**Окна.** В «Открыть и переместить» приложение пытается открыть сохранённое окно/приложение (если путь/запуск доступен); если окно/приложение не запущено/не найдено/не сохранено, не гарантируется; точный итог смотрите в приложении.

## Данные и резерв

`userdata\` локальный (обычно `%LOCALAPPDATA%\Desktop Schematics\userdata`); настройки, `app.*.json`, `events`, `hotkeys`, `schemes`, `screenshots`, снимки — **локальные данные**, не редактировать вручную и **не публиковать**. Резерв — экспорт **ZIP**; перед обновлением/удалением сделайте бэкап `userdata`. Пользовательские данные не входят в git и в релиз; `userdata`-папки в релизе пустые. Обновление/удаление через установщик; свои данные перед удалением проверьте.

## English quick start

1. Install **.NET Framework 4.8 Runtime** ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)); the app itself needs **no admin**. Minimum Windows is not claimed.
2. Open [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases) (private repository; access required).
3. Download the installer from the release page — an `.exe` file whose name starts with `DS_` and ends with `_setup.exe` (e.g. `DS_0.0.0b_setup.exe` is only a format example; pick the actual file from the release page). App installs to `%LOCALAPPDATA%\Desktop Schematics`; data `userdata\`. Official installer bundles `MultiMonitorTool.exe` + `DesktopOK.exe`.
4. Without installer/source builds, put `MultiMonitorTool.exe` + `DesktopOK.exe` next to `Desktop Schematics.exe`; separate programs, own licenses, not MIT.
5. Make a test profile, save and verify; backup **ZIP**; don’t apply during important work. Layout is saved, content isn’t. Scenarios require the app running + background mode. Language: **`Настройки → Внешний вид → Язык → English → Применить`**, then **`Settings → Appearance → Language → English → Apply`**. Applying can rearrange monitors/windows; no undo; no dry-run.

## Для разработчиков

Обычному пользователю не нужно. Проект **WPF / C# 5 / .NET Framework 4.8**, не SDK-style, AnyCPU, `Prefer32Bit=false`, `TargetFrameworkVersion=v4.8`. Подробности **не дублирую** здесь.

- **Сборка/публикация/проверки:** `docs\superpowers\PUBLISHING.md`, `AGENTS.md` (приватные документы), `docs\superpowers\CHANGELOG.md`.
- **Полная проверка:** `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`.
- **Публикация:** закрытая (`CLOSED`, приватный remote) или открытая (`OPEN`, отдельный чистый снимок); `CLOSED`/`OPEN` — **тип публикации, не лицензия**; теги не перезаписываются; установщик — артефакт/ассет, **не коммитится**; `userdata`, `app.*.json`, `events`, `hotkeys`, бинарники третьих лиц не коммитятся/не публикуются. См. `PUBLISHING.md`.
- **Версия:** `build\version.txt`; `build\set_version.ps1`; без повышения версии для правок только документации.

## Лицензия

Собственный код и документация **Desktop Schematics** — **MIT**, см. [`LICENSE`](LICENSE); `Copyright (c) 2026 Desktop Schematics contributors`.

**MIT касается только своего кода/документации.** Не покрывает `MultiMonitorTool.exe`, `DesktopOK.exe`, `.NET Framework 4.8`, `Inno Setup 6`, `Vosk`, Microsoft Speech, сторонние библиотеки и утилиты, `userdata`; у сторонних компонентов свои лицензии (`License`/`EULA`, условия Microsoft/NirSoft/SoftwareOK/Vosk) — соблюдайте их и условия их сайтов. Донат не меняет лицензию. Это документация, **не юридическая консультация**.
