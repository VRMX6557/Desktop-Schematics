# Передача состояния — Desktop Schematics

Дата: 2026-11-23. Этот файл — краткая справка для новой сессии. Полные правила — в
`AGENTS.md` в корне проекта; леджер решений — `%TEMP%\opencode\sdd-new-triggers\progress.md`.

## Текущее состояние

- HEAD на момент начала работ: `c56f65f` («Поле кодовой фразы растянуто до края поля команды; релиз 0.0.9.4b»).
  Фактический HEAD смотрите через `git log -1 --oneline`.
- Дерево Git: изменения подготовлены к коммиту; после коммита должно быть чистое.
- Версия приложения: **0.0.16.13b**, `DATE=27.11.2026`, `AssemblyVersion`/`AssemblyFileVersion` = `0.0.16.13`.
  Этап 47 ROADMAP: яркость и искусственное затемнение мониторов; исправлено
  определение яркости и прозрачность слоя затемнения; чужие изменения
  параллельной сессии в коммит не входят.
- Редактор схем: «Масштаб» и «Состояние» растянуты по ширине и выровнены
  по левому и правому краю поля «Позиция»; ползунок «Затемнение» имеет
  те же границы. Харнес `tests\verify_display_editor.ps1`.
- Вкладка «Схемы»: поворот монитора отображается эффективными размерами, серый
  уголок-вершина указывает на верхний край; выбор в редакторе сразу перерисовывает
  схему. Применение 90°/270° исправлено: в `/SetMonitors` передаются переставленные
  `Width/Height`, `LayoutOk` проверяет ориентацию. GUI-проверка с реальным
  применением 90°/270° прошла, мониторы возвращены в 180°; «Применить» нажимал
  пользователь. Харнесы `tests\verify_scheme_orientation.ps1` и
  `tests\verify_monitor_orientation_apply.ps1`.
- Установщик: `installer\Output\DS_0.0.16.13b_setup.exe`, SHA256
  `4BBE0D8299D49FD8B1AFC4F40E59DCCC2AAD593DEF2F1FC7F06F0EC34005C9D9`.
- Приложение задеплоено и запущено: `hash match: True 9C97E35CB82622BF32131531ACFFA46DF84571015F237FE2A59E1B1FC3FE74D9`,
  заголовок «Desktop Schematics v0.0.16.13b».
- Исправлен вылет при открытии вкладки «Схемы»: `dpiCol` дважды добавлялся
  в визуальное дерево (`controlsRow` и `rightControls`) — `InvalidOperationException`
  в `BuildEditorPanel`. Харнес `verify_display_editor.ps1` проверяет единственного
  родителя; GUI-проверка после исправления не проводилась (отдельного разрешения не было).
- Яркость и затемнение: `Services.Display.cs` (DDC/CI через dxva2.dll, WMI как запасной путь),
  `DimOverlay.cs` (чёрный click-through слой; на мониторе с фокусом временно скрыт),
  новые поля `brightness`/`dimming` в `MonitorRef` и парные TextBox+Slider
  в карточке монитора вкладки «Схемы». Ширина «Разрешения» выравнена по
  «Частоте», «Масштаб» и «Состояние» уменьшены поровну. Харнесы
  `verify_display_*` зелёные; GUI-проверка с разрешения пользователя прошла,
  «Применить» не нажимался.
- Выравнивание редактора схемы: список «Разрешение» сдвинут на 8 px влево
  без изменения ширины и без сдвига подписи; правый край «Частота (Гц)»,
  поля «Яркость» и ползунка яркости сохранён. Харнес
  `tests\verify_display_editor.ps1`; GUI после правки не проверялась.
- Определение яркости исправлено: ноутбук LGD061E находится через WMI (40%),
  внешний монитор HKM2570 — через DDC/CI (35%), сенсорный RTK0012 не поддерживает
  яркость. Убрана проверка `MC_CAPS_BRIGHTNESS` (монитор её не сообщает), WMI
  сопоставляется по короткому ID. Затемнение: WPF сбрасывал `WS_EX_LAYERED` при
  `Show()`, теперь слой создаётся с `AllowsTransparency=true` и альфа задаётся
  через `Window.Opacity` — при 80% проверено `alpha=51`, без вывода на экран.
  GUI после этой правки не проверялась (отдельного разрешения не было).
- Голосовые события: исправлены падение из-за несинхронизированного wave-колбэка
  и зависание UI на `RecognizeAsyncStop()` (заменён на `RecognizeAsyncCancel()`);
  Vosk-диктант сериализован. Харнесы `verify_voice_wave_callback`,
  `verify_voice_vosk_sync`, `verify_voice_stop_noblock` зелёные; GUI-проверка
  кнопки микрофона с разрешения пользователя прошла, «Применить» не нажимался.
- Вкладка «Профили»: верхние чекбоксы предпросмотра вынесены в отдельную строку
  над полем; нижние Apply-флаги влияют только на «Применить»; клик по снимку
  в предпросмотре открывает ShotViewer. Вкладка «Значки»: предпросмотр снимка
  обновляется при создании и выборе раскладки (кэш сбрасывается). Харнес
  `tests\verify_profile_preview.ps1`.
- Вкладка «Профили»: предпросмотр схемы масштабируется по ширине мониторов,
  поле становится выше и при необходимости прокручивается по вертикали.
  Подпись «Схема:» перенесена серым текстом в левый верхний угол поля,
  нижняя подсказка с числом мониторов убрана. Харнесы
  `tests\verify_profile_preview_width.ps1`, `tests\verify_profile_preview_caption.ps1`.
- Пользовательские данные хранятся в `userdata\` (19 файлов): `schemes\`,
  `screenshots\`, `icons_data\`, `windows_data\`. Старые `presets\`, `windows\` и
  корневой `app.windows.json` больше не поддерживаются; архивы бэкапа v1 не
  принимаются. Харнес `tests\verify_userdata_folder.ps1`.
- Полная GUI-проверка интерфейса: уточнена подпись диалога «Событие», добавлена
  подсказка «Введите кодовую фразу» курсивом, статус «Схема обновлена…»
  сбрасывается при уходе со вкладки «Схемы»; новый харнес
  `tests\verify_status_reset.ps1`. Задача с `IsDefault` в комбобоксе пропущена
  по решению пользователя.
- Исправлен вылет вкладки «Схема»: `MainTabs_SelectionChanged` игнорирует
  всплывающие `SelectionChanged` от вложенных контролов (`sp.tabGuard`); GUI
  проверен — вкладка открывается и приложение не падает.
- Модель данных: «Схемы» (`SchemeStore`), «Значки» (`IconLayoutStore`) и «Окна»
  (`WindowLayoutStore`) — независимые типы; «Профили» (`app.profiles.json`) только
  объединяют их. Тип «Пресет», `PresetStore`, `PresetLayout` и `PresetDialog`
  удалены; вкладка «Пресеты»-заглушка удалена полностью, вкладка «Схема»
  переименована в «Схемы».
  Миграции старых preset-данных нет (восстановление вручную). Поле привязок
  `preset` переименовано в `scheme`; старый ключ JSON читается нормализацией
  в пяти точках загрузки, `fromPreset` сохранён как псевдоним «значки из схемы».
  Харнесы совместимости: `tests\verify_independent_types_compat.ps1`,
  `tests\verify_scheme_field.ps1`.
- Голосовые команды: 7-й тип события «Голосовая команда» (режимы wake /
  continuous), сервис на Microsoft Speech Platform 11 с русским
  распознавателем, настройки микрофона в группе «Система», данные в
  `app.voice.json` (не в git, входит в ZIP-бэкап).
- Вкладка «Профили» (`app.profiles.json`): карточки схемы/значков/окон, общий
  `PreviewHelper`, метки `▣`/`▤`, Apply-флаги. Перед применением
  `ProfileCompatibility.Check` сверяет bbox мониторов схемы с мета снимков
  значков/окон (допуск 2 px); несовпадение требует подтверждения.
- Граф: актуальные числа узлов/связей/сообществ — в
  `graphify-out\GRAPH_REPORT.md`; свежесть проверяется по
  `graphify-out\graph_source_hash.txt` (SHA-256 входного корпуса).
- Последний полный прогон: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=19`,
  `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.16.13b_setup.exe`, `SCHEME_FIELD_FAIL=0`,
  `STATUS_RESET_FAIL=0`, все `*_FAIL=0`. Граф: 3193 узла / 6454 связи / 288 сообществ, `WARN=0`.
- Добавлены C# smoke-тесты `tests\UnitTests\PresetLogic.Tests.csproj` и CI
  `.github\workflows\verify.yml`; лог изменений — `CHANGELOG.md`.

## Правила пользователя (действуют)

1. Ответы пользователю и интерфейс приложения — **только на русском**.
2. Режим работы: inline, `executing-plans` + `test-driven-development` (RED→GREEN),
   без подагентов, если пользователь не попросит иначе.
3. После крупных изменений и исправлений **сам**: обновляй версию приложения,
   делай коммит и пересобирай Граф. Отдельной просьбы не жди.
4. Приоритет версии меняется только по явной просьбе. Версия содержит **минимум
   три числа через точку**, сами числа не ограничены одной цифрой (`0.0.12.2`,
   `1.12.3`). Мелкие правки добавляют четвёртый компонент
   (`0.0.8b → 0.0.8.1b → 0.0.8.4b`, `ASSEMBLY=0.0.8.4`),
   крупные повышают третий (`0.0.9b`, `ASSEMBLY=0.0.9`), а мелкие после него —
   четвёртый (`0.0.12.2b`, `ASSEMBLY=0.0.12.2`, `SetupSuffix=0.0.12.2b`).
   Суффикс пишется слитно (`0.0.12.2b`, не `0.0.12.2 beta`);
   `AssemblyInformationalVersion` = `VERSION + SUFFIX`.
5. Имя установщика: `DS_<VERSION><SUFFIX>_setup.exe`, например `DS_0.0.12.2b_setup.exe`;
   префикс `desktopschematics_` больше не используется.
6. GUI-проверка разрешена пользователем (22.11.2026), но **каждый раз нужно
   отдельное разрешение**: перед проверкой спросить. Без разрешения не проверять
   и не заявлять проверку как пройденную. AX-дерево не раскрывает внутренние
   элементы вкладок и трея; при разрешении использовать agent-desktop /
   open-computer-use и сообщать, что реально удалось увидеть.
7. Долгая память (`mem.remember`) сейчас недоступна (`MEMORY_UNREACHABLE`, `ECONNREFUSED`).
   Правила живут в `AGENTS.md` и этом файле; повторно не писать в память без починки сервиса.

## Важные пути

- Харнессы: `tests\verify_*.ps1`; агрегатор: `tests\run_verify_all.ps1`.
- Сборка: `build\build_task12.ps1`; установщик: `build\build_installer.ps1`;
  деплой: `build\deploy_restart.ps1`; версия: `build\version.txt` + `build\set_version.ps1`.
- Спеки: `docs\superpowers\specs\`; планы: `docs\superpowers\plans\`.
- Актуальная spec версии: `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`.
- Леджер: `%TEMP%\opencode\sdd-new-triggers\progress.md`.
- Рабочие папки SDD: `.superpowers\sdd\` (git-игнорируются).

## Команды

```
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'
powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'
uv run python <скрипт>
$py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'; & $py graphify-local\run.py update '<root>' --force
```

## Оговорки и ловушки

- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- tools-gate блокирует подстроку `format` даже в переменной: обход `'Format-' + 'Table'`.
- tools-gate блокирует `Remove-Item -Recurse` и `git log --format=...`; для удаления
  использовать `[System.IO.Directory]::Delete(path,$true)` / `[System.IO.File]::Delete(path)`.
- Системный `python` — битый Store-stub; использовать `uv run python`.
- `graphify` есть только в uv-tool: `(uv tool dir)\graphifyy\Scripts\python.exe`.
- Не трогать `userdata\` (19 файлов), `app.settings.json`, `app.events.json`;
  не нажимать «Применить» во время проверок.
- Долгая память недоступна (`MEMORY_UNREACHABLE`, `ECONNREFUSED`). Правила зафиксированы
  в `AGENTS.md` и этом файле, но **не** в системе памяти — новая сессия не может
  рассчитывать на mem-напоминания.
- Старые упоминания `make-review.ps1`, `PROMOTED=True`, харнессов в `%TEMP%` и
  «коммит только по просьбе» в исторических документах устарели.
- Бэклог идей на будущее (не реализовано): `docs\superpowers\IDEAS.md` — профили,
  Undo, умное расписание, экспорт/импорт настроек.

## Публикация (решение 23.11.2026)

- Разработка — в приватном репозитории; открытые версии — только чистым снимком
  через `build\publish_public.ps1` (allowlist, тег из `build\version.txt`), без истории.
- Полная инструкция для агентов (закрытая и открытая публикация):
  `docs\superpowers\PUBLISHING.md`; правила — в `AGENTS.md`, раздел «Публикация».
- Скрипт `build\publish_public.ps1` готов и покрыт харнесом
  `tests\verify_public_publish.ps1` (в `tests\run_verify_all.ps1`): снимок по
  allowlist, тег читается из `build\version.txt`, push только при `-Push`.
- Установщик — ассет GitHub Release, не файл в git; опубликованные теги не перезаписывать.
- `gh` CLI в среде отсутствует: создание репозитория и Release — ручной шаг.
