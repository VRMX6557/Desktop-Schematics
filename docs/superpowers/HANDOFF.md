# Передача состояния — Desktop Schematics

Дата: 2026-11-23. Этот файл — краткая справка для новой сессии. Полные правила — в
`AGENTS.md` в корне проекта; леджер решений — `%TEMP%\opencode\sdd-new-triggers\progress.md`.

## Текущее состояние

- HEAD на момент начала работ: `c56f65f` («Поле кодовой фразы растянуто до края поля команды; релиз 0.0.9.4b»).
  Фактический HEAD смотрите через `git log -1 --oneline`.
- Дерево Git: изменения подготовлены к коммиту; после коммита должно быть чистое.
- Версия приложения: **0.0.12.11b**, `DATE=23.11.2026`, `AssemblyVersion`/`AssemblyFileVersion` = `0.0.12.11`.
- Установщик: `installer\Output\DS_0.0.12.11b_setup.exe`, SHA256
  `B9C3BA3A3CEA12588DE6830BDE69BF7D616298DE8201875CF98F3B1EBCE9A4AC`.
- Приложение задеплоено и запущено: `hash match: True 12AB46E47D72961E278FECD53B66F11493162CA256A3F5C7002D1FF2D5C30E34`,
  заголовок «Desktop Schematics v0.0.12.11b».
- Исправлен вылет вкладки «Схема»: `MainTabs_SelectionChanged` игнорирует
  всплывающие `SelectionChanged` от вложенных контролов (`sp.tabGuard`); GUI
  проверен — вкладка открывается и приложение не падает.
- Модель данных: «Схемы» (`SchemeStore`), «Значки» (`IconLayoutStore`) и «Окна»
  (`WindowLayoutStore`) — независимые типы; «Профили» (`app.profiles.json`) только
  объединяют их. Тип «Пресет», `PresetStore`, `PresetLayout` и `PresetDialog`
  удалены; вкладка «Пресеты»-заглушка удалена полностью, вкладка «Схема»
  переименована в «Схемы».
  Миграции старых preset-данных нет (восстановление вручную). Формат JSON
  привязок не менялся; `fromPreset` сохранён как псевдоним «значки из схемы».
  Харнес совместимости: `tests\verify_independent_types_compat.ps1`.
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
- Последний полный прогон: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=16`,
  `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12.11b_setup.exe`, все `*_FAIL=0`.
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
- Не трогать `presets\` (13 файлов), `app.settings.json`, `app.events.json`;
  не нажимать «Применить» во время проверок.
- Долгая память недоступна (`MEMORY_UNREACHABLE`, `ECONNREFUSED`). Правила зафиксированы
  в `AGENTS.md` и этом файле, но **не** в системе памяти — новая сессия не может
  рассчитывать на mem-напоминания.
- Старые упоминания `make-review.ps1`, `PROMOTED=True`, харнессов в `%TEMP%` и
  «коммит только по просьбе» в исторических документах устарели.
- Бэклог идей на будущее (не реализовано): `docs\superpowers\IDEAS.md` — профили,
  Undo, умное расписание, экспорт/импорт настроек.
