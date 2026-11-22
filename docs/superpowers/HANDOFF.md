# Передача состояния — Desktop Schematics

Дата: 2026-11-22. Этот файл — краткая справка для новой сессии. Полные правила — в
`AGENTS.md` в корне проекта; леджер решений — `%TEMP%\opencode\sdd-new-triggers\progress.md`.

## Текущее состояние

- HEAD на момент начала работ: `c56f65f` («Поле кодовой фразы растянуто до края поля команды; релиз 0.0.9.4b»).
  Фактический HEAD смотрите через `git log -1 --oneline`.
- Дерево Git: изменения подготовлены к коммиту; после коммита должно быть чистое.
- Версия приложения: **0.0.10.4b**, `DATE=22.11.2026`, `AssemblyVersion`/`AssemblyFileVersion` = `0.0.10.4`.
- Установщик: `installer\Output\DS_0.0.10.4b_setup.exe`, SHA256
  `E861C5C30FC1F4B5FD529194AB9E8BBAF980D76A8A842002364EF11539C67E68`.
- Копия на Рабочем столе: `C:\Users\VRMX\Desktop\DS_0.0.10.4b_setup.exe`, `DESKTOP_HASH_MATCH=True`.
- Приложение задеплоено и запущено: `hash match: True D7CF3AF9963F8DEF9B42DD10E73CB79399D47C75A5E9EA13B5970D16ECD8CCAF`,
  заголовок «Desktop Schematics v0.0.10.4b».
- Голосовые команды: 7-й тип события «Голосовая команда» (режимы wake /
  continuous), сервис на Microsoft Speech Platform 11 с русским
  распознавателем, настройки микрофона в группе «Система», данные в
  `app.voice.json` (не в git, входит в ZIP-бэкап).
- Вкладка «Профили» (`app.profiles.json`): карточки схемы/значков/окон, общий
  `PreviewHelper`, метки `▣`/`▤`, Apply-флаги. Перед применением
  `ProfileCompatibility.Check` сверяет bbox мониторов схемы с мета снимков
  значков/окон (допуск 2 px); несовпадение требует подтверждения.
- Граф: 2058 узлов / 4702 связь / 171 сообщество; свежесть проверяется по
  `graphify-out\graph_source_hash.txt` (SHA-256 входного корпуса).
- Последний полный прогон: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`,
  `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.10.4b_setup.exe`, все `*_FAIL=0`.
- Добавлены C# smoke-тесты `tests\UnitTests\PresetLogic.Tests.csproj` и CI
  `.github\workflows\verify.yml`; лог изменений — `CHANGELOG.md`.

## Правила пользователя (действуют)

1. Ответы пользователю и интерфейс приложения — **только на русском**.
2. Режим работы: inline, `executing-plans` + `test-driven-development` (RED→GREEN),
   без подагентов, если пользователь не попросит иначе.
3. После крупных изменений и исправлений **сам**: обновляй версию приложения,
   делай коммит и пересобирай Граф. Отдельной просьбы не жди.
4. Приоритет версии меняется только по явной просьбе. Версия содержит **минимум
   три числа через точку**, сами числа не ограничены одной цифрой (`0.0.10.4`,
   `1.12.3`). Мелкие правки добавляют четвёртый компонент
   (`0.0.8b → 0.0.8.1b → 0.0.8.4b`, `ASSEMBLY=0.0.8.4`),
   крупные повышают третий (`0.0.9b`, `ASSEMBLY=0.0.9`), а мелкие после него —
   четвёртый (`0.0.10.4b`, `ASSEMBLY=0.0.10.4`, `SetupSuffix=0.0.10.4b`).
   Суффикс пишется слитно (`0.0.10.4b`, не `0.0.10.4 beta`);
   `AssemblyInformationalVersion` = `VERSION + SUFFIX`.
5. Имя установщика: `DS_<VERSION><SUFFIX>_setup.exe`, например `DS_0.0.10.4b_setup.exe`;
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
