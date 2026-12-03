# Desktop Schematics

**Windows-утилита (WPF / .NET Framework 4.8)** для сохранения и восстановления рабочего пространства: схемы мониторов, раскладки значков, позиции окон и профили.

Интерфейс по умолчанию русский; английский можно включить в настройках. Работает поверх внешних **MultiMonitorTool.exe** и **DesktopOK.exe**.

## Поддержать автора

Донат добровольный.

- [Boosty](https://boosty.to/vrmx)
- [DonationAlerts](https://www.donationalerts.com/r/vrmx)

## Быстрый старт

1. Установите **.NET Framework 4.8 Runtime**, если его нет ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)).
2. Откройте [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases) (приватный репозиторий — нужен доступ).
3. Скачайте установщик со страницы релиза — файл `.exe`, имя которого начинается на `DS_` и заканчивается на `_setup.exe` (например, `DS_0.0.0b_setup.exe` — это только пример формата; берите актуальный файл). Запустите его. Приложение ставится в `%LOCALAPPDATA%\Desktop Schematics`; в установщик входят `MultiMonitorTool.exe` и `DesktopOK.exe`.
4. При запуске без установщика/из исходников положите `MultiMonitorTool.exe` ([NirSoft](https://www.nirsoft.net/utils/multi_monitor_tool.html)) и `DesktopOK.exe` ([SoftwareOK](https://www.softwareok.com/?seite=Microsoft/DesktopOK)) рядом с `Desktop Schematics.exe`. Это отдельные программы со своими лицензиями, не под MIT.

Язык: **Настройки → Внешний вид → Язык → English → Применить**.

## Возможности

- **Профили** — схема мониторов + значки + окна; применение одной кнопкой.
- **Схемы** — захват, редактирование, применение раскладки мониторов.
- **Значки** — сохранение/восстановление позиций; снимки для предпросмотра (обои не сохраняются).
- **Окна** — захват и восстановление выбранных окон; «Открыть и переместить» / «Только переместить».
- **Сценарии** — горячие клавиши и события: расписание, бездействие, питание, подключение/отключение монитора, запуск/закрытие процесса.
- **Настройки** — тема, язык, автозапуск, журнал, экспорт/импорт ZIP, трей.

## Важно знать

- **Сохраняется раскладка, не содержимое.** Не сохраняются содержимое окон, состояние приложений, открытые файлы, фокус, несохранённые данные, обои/панель задач.
- **«Применить»/Apply** — явное действие пользователя. Применение может перестроить мониторы и изменить положение окон/значков. **Undo/dry-run нет.**
- **Сценарии** могут применить профиль автоматически, но только при запущенном приложении и включённом режиме **«Работать в фоне»**. Автовосстановление не гарантируется; автозапуск/трей его не гарантируют.
- **Мониторы:** событие монитора есть в режимах «Подключение»/«Отключение»/«Оба», но гарантировать восстановление нельзя. Если монитор отключён, поведение окон не гарантируется.
- **Окна:** «Открыть и переместить» пытается открыть приложение, если путь доступен; «Только переместить» не открывает. Если окно не найдено — не гарантируется.
- **Риски:** не применяйте во время важной работы, особенно с полноэкранными окнами. Несохранённая работа внутри окон не спасается. Перед важными изменениями делайте резервную копию ZIP.

## English quick start

1. Install **.NET Framework 4.8 Runtime** if needed ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)).
2. Open [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases) (private repo, access required).
3. Download the installer `.exe` from Releases (name starts with `DS_`, ends with `_setup.exe`; pick the actual file from the release page). App installs to `%LOCALAPPDATA%\Desktop Schematics`; official installer bundles `MultiMonitorTool.exe` and `DesktopOK.exe`.
4. Without installer/source build, place `MultiMonitorTool.exe` and `DesktopOK.exe` next to `Desktop Schematics.exe` (separate programs, own licenses, not MIT).

Layout is saved, not content. Apply is explicit; scenarios may auto-apply only when app runs in background mode. No undo/dry-run; no guaranteed auto-restore. Language: **Настройки → Внешний вид → Язык → English → Применить**.

<!-- run_verify_all.ps1 -->

## Лицензия

Собственный код и документация **Desktop Schematics** — **MIT**, см. [`LICENSE`](LICENSE); `Copyright (c) 2026 Desktop Schematics contributors`.

**MIT касается только собственного кода и документации.** Не покрывает `MultiMonitorTool.exe`, `DesktopOK.exe`, `.NET Framework 4.8`, `Inno Setup 6`, другие сторонние программы/библиотеки и `userdata`; у сторонних компонентов свои лицензии/условия (Microsoft, NirSoft, SoftwareOK и др.) — соблюдайте их. Донат не меняет лицензию. Это документация, **не юридическая консультация**.
