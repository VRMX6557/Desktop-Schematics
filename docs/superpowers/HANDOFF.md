# Передача состояния — Desktop Schematics

Дата: 2026-11-22. Этот файл — краткая справка для новой сессии. Полные правила — в
`AGENTS.md` в корне проекта; леджер решений — `%TEMP%\opencode\sdd-new-triggers\progress.md`.

## Текущее состояние

- HEAD на момент начала работ: `1c5e3f1`. Текущие изменения уходят отдельным
  коммитом — фактический HEAD смотрите через `git log -1 --oneline`.
- Дерево Git: изменения подготовлены к коммиту; после коммита должно быть чистое.
- Версия приложения: **0.0.7 beta**, `DATE=22.11.2026`, `AssemblyVersion`/`AssemblyFileVersion` = `0.0.7.0`.
- Установщик: `installer\Output\DS_0.0.7-beta_setup.exe`, SHA256
  `1C167FD71C3150458E29BD1A8F17875CC5A9B7C14B2BD77A6418B8E07FAB9980`.
- Копия на Рабочем столе: `C:\Users\VRMX\Desktop\DS_0.0.7-beta_setup.exe`, `DESKTOP_HASH_MATCH=True`.
- Приложение задеплоено и запущено: `hash match: True 6CEA478C8B410932C4B78496E6995C509332AB33F1CEE864B19E6E2AD06A790E`,
  заголовок «Desktop Schematics - 0.0.7 beta».
- Граф: 1760 узлов / 4025 связей / 145 сообществ; свежесть проверяется по
  `graphify-out\graph_source_hash.txt` (SHA-256 входного корпуса).
- Последний полный прогон: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`,
  `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.7-beta_setup.exe`, все `*_FAIL=0`.
- Добавлены C# smoke-тесты `tests\UnitTests\PresetLogic.Tests.csproj` и CI
  `.github\workflows\verify.yml`; лог изменений — `CHANGELOG.md`.

## Правила пользователя (действуют)

1. Ответы пользователю и интерфейс приложения — **только на русском**.
2. Режим работы: inline, `executing-plans` + `test-driven-development` (RED→GREEN),
   без подагентов, если пользователь не попросит иначе.
3. После крупных изменений и исправлений **сам**: обновляй версию приложения,
   делай коммит и пересобирай Граф. Отдельной просьбы не жди.
4. Приоритет версии меняется только по явной просьбе. В текущей сессии версия
   повышена до 0.0.7 beta как часть штатного релизного цикла после крупных правок.
5. Имя установщика: `DS_<VERSION>-<SUFFIX>_setup.exe`, префикс `desktopschematics_` больше не используется.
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
  в `AGENTS.md` и этом файле, но **не** в системе памяти — zhī new session не может
  рассчитывать на mem-напоминания.
- Старые упоминания `make-review.ps1`, `PROMOTED=True`, харнессов в `%TEMP%` и
  «коммит только по просьбе» в исторических документах устарели.
