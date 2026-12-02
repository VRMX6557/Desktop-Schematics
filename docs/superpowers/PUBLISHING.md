# Публикация Desktop Schematics — инструкция для будущих агентов

Режим проекта: **разработка ведётся в приватном репозитории; в открытом репозитории
появляются только отобранные версии как чистый снимок исходников**. Текущая история
приватного репозитория содержит удалённые пользовательские данные (пресеты, события,
горячие клавиши, конфиги) и **не должна публиковаться напрямую** — ни целиком, ни
через добавление публичного remote к рабочей копии.

## 0. Сначала определить тип публикации

- **Закрытая (CLOSED)** — новая версия остаётся только в приватном репозитории:
  коммит, тег, сборка, установщик, деплой. Публичный remote не трогается.
  Приватный репозиторий может хоститься на GitHub, но push разрешается только
  в **private** remote; `publish_public.ps1` и публичный remote не используются.
  Из `userdata\` в релиз не включаются файлы с расширениями `.png`, `.txt`, `.dok`,
  `.cfg`, `.json` (и ничего другого из `userdata\`); папки `userdata\schemes`,
  `userdata\screenshots`, `userdata\icons_data`, `userdata\icons_data\icons`,
  `userdata\icons_data\icons_screenshots`, `userdata\windows_data`,
  `userdata\windows_data\windows`, `userdata\windows_data\windows_screenshots`
  остаются без файлов; локальная `userdata\` не чистится.
- **Открытая (OPEN)** — отобранная версия дополнительно публикуется в отдельном
  публичном репозитории как снимок с одним коммитом и тегом, плюс установщик как
  ассет GitHub Release.

Если пользователь не сказал явно, что публикация открытая, считать её закрытой и
уточнить. Формулировки «выложить на GitHub», «опубликовать версию» сами по себе
не означают публичный репозиторий — уточнить тип.

## 1. Общие шаги (для обоих типов)

1. Прочитать `docs\superpowers\HANDOFF.md` и `AGENTS.md` — актуальные правила и версию.
2. Проверить, что дерево Git не содержит пользовательских данных. Запрещено трогать
   `userdata\`, `app.settings.json`, `app.events.json`, `events\`, `hotkeys\`;
   кнопку «Применить» не нажимать, мониторы не перестраивать.
   `userdata\` не коммитится (`/userdata/` в `.gitignore`, `tracked_userdata=0`);
   из `userdata\` в релиз не попадают `.png`, `.txt`, `.dok`, `.cfg`, `.json`;
   `userdata`-папки остаются пустыми. В установщике `installer\DesktopSchematics.iss`
   `[Files]` не содержит `userdata`, а `[Dirs]` создаёт пустые `{app}\userdata\...`
   (`schemes`, `screenshots`, `icons_data\icons`, `icons_data\icons_screenshots`,
   `windows_data\windows`, `windows_data\windows_screenshots`); пользовательские
   файлы `.png/.txt/.dok/.cfg/.json` в релиз не выносятся.
3. Если код приложения менялся — повысить версию по правилам `AGENTS.md`:
   `build\version.txt` → `build\set_version.ps1` → `.iss`, README, spec
   `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, ожидания
   `tests\verify_app_version.ps1` и `tests\verify_installer.ps1`. Мелкая правка —
   четвёртый компонент (`vNN → +1 в четвёртом числе`), крупная — третий (`+1 в третьем числе`);
   текущую версию не фиксировать в документе — смотреть `build\version.txt`.
   Суффикс пишется слитно. Если менялась только процедура публикации или документация —
   версию не повышать.
4. Прогнать полный набор проверок:

   ```
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'
   ```

   Успех: `HARNESS_FAIL=0`, `PRESETS_IDENTICAL=True`, `USERDATA_UNCHANGED=True`, все `*_FAIL=0`.
   `PRESETS_IDENTICAL=True` означает «`userdata\` не изменилась во время теста», а не
   «совпадает с `tests\presets_before_icon.txt`». Харнесы `verify_presets_unchanged.ps1`
   и `verify_userdata_folder.ps1` сравнивают снимок `userdata` до и после теста, а не
   с эталоном; `tests\presets_before_icon.txt` сохраняется и не правится. Агрегатор
   дополнительно сверяет `userdata` до и после всего прогона (`USERDATA_UNCHANGED`).
   Текущие пользовательские данные могут отличаться от эталона и всё равно не попадают
   в релиз.
5. Собрать exe и установщик: `build\build_task12.ps1`, `build\build_installer.ps1`.
   Успех: `MSBUILD_EXIT=0`; допустимые предупреждения MSB3644/MSB3270/CS0414.
6. Пересобрать Граф (если менялся код):

   ```
   $py = Join-Path (uv tool dir) 'graphifyy\Scripts\python.exe'
   & $py graphify-local\run.py update '<корень репозитория>' --force
   ```

7. Сделать коммит **только исходников и документации**; в коммит не должны попадать
   `userdata\`, `app.*.json`, `events\`, `hotkeys\`, `*.zip`, `*.mppack`,
   `*.log`, `backup_*`, новые установщики `installer\Output\*.exe`.

## 2. Закрытая публикация (CLOSED)

1. Выполнить раздел 1.
2. При необходимости задеплоить: `build\deploy_restart.ps1` — только после
   `HARNESS_FAIL=0` и `MSBUILD_EXIT=0`; успех = `hash match: True`.
3. Поставить тег в приватном репозитории, например `v<VERSION><SUFFIX>-private`, если нужно
   зафиксировать именно эту сборку. Тег остаётся только в приватном remote.
4. Обновить `CHANGELOG.md` и `docs\superpowers\HANDOFF.md` (версия, дата, что сделано).
5. **Не выполнять** `publish_public.ps1`, `git push` в публичный remote и
   `gh release create`. Ни один файл приватного репозитория не копируется наружу.

## 3. Открытая публикация (OPEN)

1. Выполнить раздел 1 — включая зелёные харнесы и собранный установщик.
2. Проверить, что в открытом репозитории ещё нет тега этой версии. Опубликованный тег
   нельзя перезаписывать и удалять — только новые версии.
3. Подготовить чистый снимок **без push**:

   ```
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\publish_public.ps1' -Staging '<временная папка>'
   ```

   Скрипт копирует файлы строго по allowlist, проверяет отсутствие локальных путей и
   пользовательских данных, создаёт свежий git-репозиторий с одним коммитом и тегом
   из `build\version.txt`. Ожидаемый вывод: `TAG=v<версия><суффикс>`,
   `PUSH=SKIPPED`, `FILES=<число>`. Проверить харнес:

   ```
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_public_publish.ps1'
   ```

   Успех: `RESULT=PASS`, `FAIL=0`.
4. Создать публичный репозиторий (если его ещё нет). `gh` CLI в среде может отсутствовать:
   тогда создать репозиторий через веб-интерфейс GitHub. С командами CLI:

   ```
   gh repo create <владелец>/desktop-schematics --public
   ```

   Публичный remote добавляется **только внутри подготовленного снимка** параметром
   `-PublicUrl`; в рабочей копии remote не трогается.

   Поле About: «Утилита для схем мониторов, значков, раскладок окон и профилей
   (WPF, .NET Framework 4.8)»; темы: `wpf`, `csharp`, `windows`, `desktop`,
   `multimonitor`.
5. Опубликовать снимок (только после шага 3!):

   ```
   powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\publish_public.ps1' -Staging '<временная папка>' -PublicUrl 'https://github.com/<владелец>/desktop-schematics.git' -Push
   ```

   Скрипт выполнит `git push` в remote `public` на ветку `main` и выложит тег.
   Ветка `main` — перемещаемый указатель на текущий снимок (force-push допустим);
   опубликованные теги не перезаписываются.
   `/userdata/`, `app.*.json`, `events\`, `hotkeys\`, `AGENTS.md`,
   `docs\superpowers\`, `graphify-out\`, `installer\Output\`, `refs\*.dll` и `*.exe`
   в снимок **не попадают**.
6. Создать GitHub Release с установщиком как ассетом:

   ```
   gh release create v<версия><суффикс> installer\Output\DS_<версия><суффикс>_setup.exe --title "Desktop Schematics v<версия><суффикс>" --notes "<краткие заметки к версии>"
   ```

   Установщик не коммитится в git — он существует только как артефакт сборки и ассет
   Release. Если `gh` недоступен, загрузить файл через веб-интерфейс GitHub.
7. Обновить `CHANGELOG.md` и `HANDOFF.md`: зафиксировать, что версия опубликована
   открыто, тег и ссылку на Release. Сделать коммит в приватном репозитории.

## 4. Жёсткие запреты

- Не добавлять публичный remote к рабочей копии до подготовленного снимка и не пушить
  из неё: история содержит пользовательские данные.
- Не публиковать `userdata\`, `app.*.json`, `events\`, `hotkeys\`,
  `monitors.cfg`, `DesktopOK.ini`, `MultiMonitorTool.cfg`, `query`, скриншоты и
  внутренние документы (`AGENTS.md`, `HANDOFF.md`, `docs\superpowers\plans\*`,
  `docs\superpowers\specs\*`).
- Не перезаписывать уже опубликованные теги.
- Не коммитить и не публиковать бинарники третьих лиц и справочные сборки
  (`MultiMonitorTool.exe`, `DesktopOK.exe`, `refs\*.dll`).
- Не нажимать «Применить» и не перестраивать мониторы во время проверок.

## 5. Ссылки

- Дизайн: `docs\superpowers\specs\2026-11-23-public-private-release-design.md`
- План: `docs\superpowers\plans\2026-11-23-public-private-release.md`
- Скрипт публикации: `build\publish_public.ps1`
- Харнес: `tests\verify_public_publish.ps1`
