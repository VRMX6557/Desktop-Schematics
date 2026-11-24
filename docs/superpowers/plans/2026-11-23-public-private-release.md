# Публикация Desktop Schematics (приватная разработка + выборочные публичные версии) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Подготовить локальные артефакты и сценарий, позволяющие публиковать отобранные версии приложения в отдельный публичный репозиторий как чистый снимок без истории и пользовательских данных.

**Architecture:** Текущий репозиторий остаётся приватным и единственным местом разработки. Скрипт `build\publish_public.ps1` собирает снимок по жёсткому allowlist во временную папку, создаёт там свежий git-репозиторий с одним коммитом и тегом версии; push в публичный remote происходит только при явном флаге `-Push`. Установщик публикуется отдельно как ассет GitHub Release.

**Tech Stack:** Windows PowerShell 5.1, Git, GitHub (public/private repos, Releases), Markdown, MIT license.

**Spec:** `docs/superpowers/specs/2026-11-23-public-private-release-design.md`

## Global Constraints

- Версия и тег берутся из `build\version.txt` в момент запуска: `TAG=v<VERSION><SUFFIX>`. Конкретные числа в документе не фиксируются, чтобы тег не расходился с версией после правок.
- `.ps1` — только ASCII, без `Format-Table`; русские строки — через `U()`.
- tools-gate блокирует `Remove-Item -Recurse` и `git log --format=...`; удаление — через `[System.IO.Directory]::Delete(path, $true)` / `[System.IO.File]::Delete(path)`.
- Системный `python` битый; для скриптов — `uv run python`.
- Не трогать `userdata\`, `app.settings.json`, `app.events.json`; не нажимать «Применить».
- `gh` CLI отсутствует: создание репозитория и Release выполняет пользователь вручную по `docs\superpowers\PUBLISHING.md`.
- Режим: inline, TDD RED→GREEN, без подагентов.
- Версию приложения не повышать: код и формат данных не меняются.

## Review Focus

- Пользовательские данные в снимке: `userdata\`, `app.*.json`, `events\`, `hotkeys\`, `monitors.cfg`, `DesktopOK.ini`, `query` — тест на отсутствие в `verify_public_publish.ps1`.
- Локальные абсолютные пути `C:\Users\`, `%TEMP%\opencode`, `sdd-new-triggers`, `graphify-out\.graphify_*` в публичных текстах — сканирование всех текстовых файлов снимка в `verify_public_publish.ps1`. Голое имя автора (`VRMX`) не запрещается: оно используется как атрибуция в `AboutDialog.xaml` и проверяется харнесом `verify_about_dialog.ps1`.
- Бинарники третьих лиц и тяжёлые файлы (`*.exe`, `refs\*.dll`, `installer\Output\`, `docs\superpowers\screenshots\`) — тест на отсутствие в `verify_public_publish.ps1`.
- Рассинхрон тега с `build\version.txt` — харнес сам читает версию и ожидает `TAG=v<VERSION><SUFFIX>`.
- Случайный push без `-Push` — статическая проверка, что `git push` находится внутри ветки `if ($Push)`, и проверка `PUSH=SKIPPED` в выводе.

---

### Task 1: Публичные документы, лицензия и инструкция публикации

**Files:**
- Create: `README.md`
- Create: `LICENSE`
- Create: `.gitattributes`
- Create: `build\public.gitignore.template`
- Create: `docs\superpowers\PUBLISHING.md`
- Modify: `.gitignore` (добавить шаблон будущих сборок установщика)
- Test: `tests\verify_public_docs.ps1`

**Interfaces:**
- Consumes: `README_DesktopSchematics.txt` (источник фактических сведений о возможностях и сборке), `build\version.txt`.
- Produces: файлы, которые `build\publish_public.ps1` (Task 2) копирует в снимок: `README.md`, `LICENSE`, `.gitattributes`, `build\public.gitignore.template`. `docs\superpowers\PUBLISHING.md` остаётся только в приватном репозитории.

- [x] **Step 1: Написать падающий харнес `tests\verify_public_docs.ps1`** (ASCII, `Check`, `RESULT=`, `FAIL=`, `Finalize` из `Verify-Lib.ps1`):
  - `README.md` существует и содержит подряд заголовки `## Возможности`, `## Установка`, `## Сборка`, `## Лицензия`;
  - `LICENSE` содержит `MIT License` и `Copyright (c) 2026 Desktop Schematics contributors`;
  - `.gitattributes` содержит `* text=auto` и `*.ps1 text eol=crlf`;
  - `build\public.gitignore.template` содержит `/userdata/`, `/app.settings.json`, `/installer/Output/*.exe`, `graphify-out/`, `refs/`;
  - `docs\superpowers\PUBLISHING.md` содержит `gh repo create`, `git remote add public`, `publish_public.ps1 -Push`, `gh release create`;
  - ни один из созданных `.md`-файлов не содержит `VRMX` или `C:\Users\`.

- [x] **Step 2: Запустить харнес и убедиться, что он падает**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_public_docs.ps1'`
Expected: `FAIL>0`, проверки `docs.*` провалены.

- [x] **Step 3: Создать документы**

`README.md` — страница проекта на русском: короткое описание (схемы мониторов, значки, раскладки окон, профили, сценарии; WPF / C# 5 / .NET Framework 4.8), раздел «Возможности» по шести вкладкам из `README_DesktopSchematics.txt`, «Установка» (распаковать, рядом `MultiMonitorTool.exe` и `DesktopOK.exe`, либо установщик из Releases), «Сборка» (`MSBuild.exe` проекта `Desktop Schematics\MonitorPresets.csproj`; нужен установленный .NET Framework 4.8 Targeting Pack — справочные сборки `refs\*.dll` в публичный репозиторий не входят по лицензионным причинам), «Проверки» (`tests\run_verify_all.ps1`), «Лицензия» (MIT), ссылка на Releases. Без скриншотов и без абсолютных путей.

`LICENSE` — стандартный текст MIT license с копирайтом `Copyright (c) 2026 Desktop Schematics contributors`.

`.gitattributes` — `* text=auto`, `*.ps1 text eol=crlf`, `*.cs text eol=crlf`, `*.xaml text eol=crlf`, `*.png binary`, `*.exe binary`.

`build\public.gitignore.template` — ASCII-шаблон для копирования в `.gitignore` публичного снимка: `bin/`, `obj/`, `/userdata/`, `/schemes/`, `/events/`, `/hotkeys/`, `/app.*.json`, `/presets.settings.json`, `/icon2.png`, `/*.zip`, `/*.mppack`, `/*.log`, `/backup_*/`, `/installer/Output/*.exe`, `refs/`, `graphify-out/`.

`docs\superpowers\PUBLISHING.md` — пошаговая инструкция на русском: создать публичный репозиторий (`gh repo create <owner>/desktop-schematics --public` или через веб), `git remote add public https://github.com/<owner>/desktop-schematics.git`, запуск `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\publish_public.ps1' -Staging '<папка>'` для проверки снимка, затем тот же вызов с `-Push`, затем `gh release create v<VERSION><SUFFIX> installer\Output\DS_<VERSION><SUFFIX>_setup.exe --title "Desktop Schematics v<VERSION><SUFFIX>"` (версию подставляет `build\version.txt`). Описание репозитория (About): «Утилита для схем мониторов, значков, раскладок окон и профилей (WPF, .NET Framework 4.8)»; темы: `wpf`, `csharp`, `windows`, `desktop`, `multimonitor`. Предупреждение: опубликованный тег не перезаписывать.

В `.gitignore` приватного репозитория добавить строку `/installer/Output/*.exe` с комментарием, что новые сборки не коммитятся (уже отслеживаемые старые файлы остаются).

- [x] **Step 4: Запустить харнес и убедиться, что он проходит**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_public_docs.ps1'`
Expected: `RESULT=PASS`, `FAIL=0`.

- [x] **Step 5: Коммит**

```bash
git add README.md LICENSE .gitattributes .gitignore build/public.gitignore.template docs/superpowers/PUBLISHING.md docs/superpowers/specs/2026-11-23-public-private-release-design.md tests/verify_public_docs.ps1
git commit -m "docs: prepare public release description, license and publishing runbook"
```

### Task 2: Скрипт публикации по allowlist и защита от утечек

**Files:**
- Create: `build\publish_public.ps1`
- Create: `tests\verify_public_publish.ps1`
- Modify: `tests\run_verify_all.ps1` (добавить `'verify_public_publish.ps1',` в список перед `'verify_cleanup.ps1'`)
- Modify: `docs\superpowers\HANDOFF.md` (короткий раздел о схеме публикации)

**Interfaces:**
- Consumes: `build\version.txt` (`VERSION`, `SUFFIX`), `build\public.gitignore.template` из Task 1, `README.md`, `LICENSE`, `CHANGELOG.md` из Task 1 (существует в репозитории).
- Produces: `build\publish_public.ps1` с параметрами `-Remote`, `-Branch`, `-Staging`, `-PublicUrl`, `-Push`; вывод `STAGING=`, `TAG=`, `FILES=`, `PUSH=SKIPPED|PUSHED`; тег `v<VERSION><SUFFIX>` в подготовленном репозитории.

- [x] **Step 1: Написать падающий харнес `tests\verify_public_publish.ps1`** (ASCII):
  - создать уникальную папку `$env:TEMP\ds-public-harness-<GUID>`;
  - вызвать `build\publish_public.ps1` с `-Staging <папка>` **без** `-Push`, перехватить вывод;
  - харнес читает `build\version.txt` и ожидает в выводе `TAG=v<VERSION><SUFFIX>`, а также `PUSH=SKIPPED`, `STAGING=`;
  - присутствуют: `README.md`, `LICENSE`, `.gitignore`, `CHANGELOG.md`, `Desktop Schematics\MainWindow.xaml.cs`, `Desktop Schematics\Themes\Dark.xaml`, `build\build_task12.ps1`, `build\publish_public.ps1`, `installer\DesktopSchematics.iss`, `installer\templates\monitors.template.cfg`, `tests\run_verify_all.ps1`, `.github\workflows\verify.yml`;
  - отсутствуют: `AGENTS.md`, `docs\superpowers\HANDOFF.md`, `docs`, `graphify-out`, `graphify-local`, `userdata`, `schemes`, `events`, `hotkeys`, `app.settings.json`, `app.events.json`, `app.profiles.json`, `app.voice.json`, `presets.settings.json`, `icon2.png`, `Desktop Schematics.exe`, `MultiMonitorTool.exe`, `DesktopOK.exe`, `Desktop Schematics\refs`, `installer\Output`, `tests\presets_before_icon.txt`;
  - ни в одном текстовом файле снимка (`*.ps1`, `*.md`, `*.cs`, `*.xaml`, `*.json`, `*.yml`, `*.txt`, `.gitignore`, `LICENSE`) нет `C:\Users\`, `%TEMP%\opencode`, `sdd-new-triggers`, `.graphify_python`. Паттерны собираются из частей, чтобы сканер не находил их в собственном коде;
  - в исходнике `publish_public.ps1` все вхождения `git push` находятся после строки `if ($Push)`;
  - удалить папку через `[System.IO.Directory]::Delete($p, $true)`, вывести `RESULT=`/`FAIL=`, вызвать `Finalize`.

- [x] **Step 2: Запустить харнес и убедиться, что он падает**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_public_publish.ps1'`
Expected: `FAIL>0`, скрипт `build\publish_public.ps1` не найден.

- [x] **Step 3: Реализовать `build\publish_public.ps1`**

Сигнатура:
```powershell
param(
  [string]$Remote = 'public',
  [string]$Branch = 'main',
  [string]$Staging = (Join-Path $env:TEMP 'desktop-schematics-public'),
  [string]$PublicUrl = '',
  [switch]$Push
)
```

Логика (ASCII, `$ErrorActionPreference='Stop'`):
1. `$repo = Split-Path -Parent $PSScriptRoot`; прочитать `build\version.txt`, собрать `$tag = 'v' + VERSION + SUFFIX` из актуальных значений файла (без хардкода версии).
2. Если `$Staging` существует — `[System.IO.Directory]::Delete($Staging, $true)`; создать заново.
3. Скопировать по точному списку (только это): корневые `README.md`, `LICENSE`, `CHANGELOG.md`; `build\build_installer.ps1`, `build\build_task12.ps1`, `build\set_version.ps1`, `build\version.txt`, `build\publish_public.ps1`; отдельно `build\public.gitignore.template` → `<Staging>\.gitignore`; `Desktop Schematics\*.cs`, `Desktop Schematics\*.xaml`, `Desktop Schematics\*.csproj`, `Desktop Schematics\Themes\*.xaml`, `Desktop Schematics\appicon.ico`, `Desktop Schematics\appicon.png`; `installer\DesktopSchematics.iss`, `installer\templates\*`; `tests\*.ps1`, только `tests\UnitTests\presetlogic.tests.csproj` и `tests\UnitTests\Program.cs` (каталоги `bin\` и `obj\` с exe/dll/pdb в снимок не входят); `.github\workflows\verify.yml`.
4. Просканировать все скопированные текстовые файлы на `C:\Users\`, `%TEMP%\opencode`, `sdd-new-triggers`, `.graphify_python` (паттерн собирается из частей, чтобы сканер не находил его в собственном исходнике); при совпадении — `throw` и выход с кодом 1.
5. В `$Staging`: `git init`, `git checkout -b $Branch`, `git add -A`, `git -c user.name='Desktop Schematics' -c user.email='release@example.invalid' commit -m "Public release $tag"`, `git tag $tag`.
6. Если `-Push`: проверить remote `$Remote`, при отсутствии и заданном `$PublicUrl` выполнить `git remote add`; `git push -u $Remote $Branch` и `git push $Remote $tag`; вывести `PUSH=PUSHED`. Иначе вывести `PUSH=SKIPPED`.
7. Вывести `STAGING=`, `TAG=`, `FILES=` (число файлов без `.git`), `exit 0`.

- [x] **Step 4: Запустить харнес и убедиться, что он проходит**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_public_publish.ps1'`
Expected: `RESULT=PASS`, `FAIL=0`.

- [x] **Step 5: Подключить харнес к агрегатору и выполнить полную проверку**

Modify `tests\run_verify_all.ps1`: добавить `'verify_public_publish.ps1',` перед `'verify_cleanup.ps1'`.

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `HARNESS_FAIL=0`, все `*_FAIL=0`, `FILES` и `PRESETS_IDENTICAL=True` без изменений.

- [x] **Step 6: Обновить `docs\superpowers\HANDOFF.md` и закоммитить**

Добавить короткий раздел: приватная разработка, публикация через `build\publish_public.ps1`, тег из `build\version.txt`, установщик как Release, инструкция `docs\superpowers\PUBLISHING.md`, `gh` отсутствует.

```bash
git add build/publish_public.ps1 tests/verify_public_publish.ps1 tests/run_verify_all.ps1 docs/superpowers/HANDOFF.md docs/superpowers/plans/2026-11-23-public-private-release.md
git commit -m "feat: add allowlist-based public release publish script and harness"
```
