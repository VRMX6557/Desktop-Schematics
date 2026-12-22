# Desktop Schematics

*Русская версия ниже.*

Windows desktop utility (WPF, .NET Framework 4.8) for saving and restoring workspace layouts: monitor schemes, desktop icon positions, window layouts, and profiles.

## Support

- [Boosty](https://boosty.to/vrmx)
- [DonationAlerts](https://www.donationalerts.com/r/vrmx)

## Features

- **Profiles** — monitors + icons + windows in one action.
- **Monitor schemes** — save/edit/apply monitor layouts.
- **Desktop icons** — save/restore icon positions (optional local preview snapshots).
- **Windows** — save/restore selected windows ("Open and move" or "Move only").
- **Scenarios** — hotkeys and events: schedule, idle, power, monitor connect/disconnect, process start/close.
- **Settings** — theme, language, autostart, logs, ZIP export/import, tray.

Layouts are saved, not content. Data is stored locally.

## Install

1. Install **.NET Framework 4.8 Runtime** ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)).
2. Download the `setup.exe` installer from [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases).
3. Run the installer (`%LOCALAPPDATA%\Desktop Schematics`) and launch the app.

Default language is Russian: **Settings → Appearance → Language → English → Apply**.

## Before You Apply

- Applying changes monitors/windows/icons and may cause brief screen flicker.
- **No undo, no dry-run, no guaranteed auto-restore.**
- Scenarios auto-apply only while the app runs with **"Run in background"** enabled.
- Make a ZIP backup in Settings before important changes.

## License

**MIT** for this repository's own code and documentation only (see [`LICENSE`](LICENSE)). It does not cover .NET Framework, Inno Setup, other third-party software, or `userdata`.

---

# Desktop Schematics (Русский)

Windows-утилита (WPF, .NET Framework 4.8) для сохранения и восстановления рабочего пространства: схемы мониторов, значки рабочего стола, окна и профили.

## Поддержать автора

- [Boosty](https://boosty.to/vrmx)
- [DonationAlerts](https://www.donationalerts.com/r/vrmx)

## Возможности

- **Профили** — мониторы + значки + окна одним действием.
- **Схемы** — сохранить/изменить/применить раскладку мониторов.
- **Значки** — сохранить/восстановить позиции (можно хранить локальные снимки для предпросмотра).
- **Окна** — сохранить/восстановить выбранные окна («Открыть и переместить» / «Только переместить»).
- **Сценарии** — горячие клавиши и события: расписание, бездействие, питание, монитор, запуск/закрытие процесса.
- **Настройки** — тема, язык, автозапуск, журнал, ZIP экспорт/импорт, трей.

Сохраняется раскладка, а не содержимое. Данные хранятся локально.

## Установка

1. Установите **.NET Framework 4.8 Runtime** ([Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net48)).
2. Скачайте установщик `setup.exe` со страницы [GitHub Releases](https://github.com/VRMX6557/Desktop-Schematics/releases).
3. Запустите установщик (`%LOCALAPPDATA%\Desktop Schematics`) и откройте приложение.

Язык по умолчанию — русский. Переключение на английский: **Настройки → Внешний вид → Язык → English → Применить**.

## Перед применением

- Применение меняет мониторы/окна/значки и может вызвать краткое мигание экрана.
- **Нет отмены, dry-run и гарантированного автовосстановления.**
- Сценарии срабатывают автоматически только при запущенном приложении и включённом режиме **«Работать в фоне»**.
- Перед важными изменениями сделайте ZIP-бэкап в настройках.

## Лицензия

**MIT** — только для собственного кода и документации этого репозитория (см. [`LICENSE`](LICENSE)). Не покрывает .NET Framework, Inno Setup, другие сторонние компоненты и `userdata`.
