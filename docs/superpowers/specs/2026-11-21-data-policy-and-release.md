# Политика данных и релиз

Дата: 2026-11-30 (актуальная версия — 0.0.21.3b)

## Намерение

Подготовить проект к первому публичному релизу: отделить пользовательские
данные от исходников, сделать версию единственным источником правды, перенести
проверки в репозиторий и собрать установщик без Defender-подозрений на
«чужые» данные.

## Решение

### 1. Граница данных

В git не попадают: `userdata\`, `events\`, `hotkeys\`,
`app.settings.json`, `app.events.json`, `app.ui.settings.json`,
`app.voice.json`, `app.shortcuts.json`, `shortcut-icons\`,
`presets.settings.json`, `icon2.png`, архивы `*.zip`,
`*.mppack`, журналы `*.log`, папки `backup_*`, а также файлы `query`,
`monitors.cfg`, `DesktopOK.ini`, `MultiMonitorTool.cfg`.

Последние четыре удалены из индекса через `git rm --cached`, но остались на
диске — рабочая копия пользователя продолжает использовать их как есть.
В установщике вместо них используются обезличенные шаблоны:

| Шаблон | Целевой файл |
|---|---|
| `installer\templates\monitors.template.cfg` | `monitors.cfg` |
| `installer\templates\DesktopOK.template.ini` | `DesktopOK.ini` |
| `installer\templates\MultiMonitorTool.template.cfg` | `MultiMonitorTool.cfg` |

Шаблоны не содержат серийных номеров, Monitor ID, аппаратных ID, позиций
окон и шрифтовых BLOB'ов. `app.ui.settings.template.json` дополнен полем
`"background":"true"`.

Проверка: `tests\verify_no_user_data_in_git.ps1` разбирает `git ls-files`
по запретным шаблонам, проверяет наличие шаблонов и отсутствие их
аппаратных признаков, а также наличие всех ignore-строк в `.gitignore`.

### 2. Версия

`build\version.txt` — единственный источник: `VERSION=0.0.21.3`, `SUFFIX=b`,
`DATE=30.11.2026`, `ASSEMBLY=0.0.21.3`. `build\set_version.ps1` переносит
значения в `AssemblyInfo.cs` (AssemblyVersion, AssemblyFileVersion —
`0.0.21.3`; InformationalVersion — `0.0.21.3b`) и `BuildDate` в
`MainWindow.xaml.cs`.

`installer\DesktopSchematics.iss` содержит `#ifndef AppVersion` /
`#ifndef SetupSuffix` с дефолтами `0.0.21.3` и `0.0.21.3b` (версия 0.0.21.3,
суффикс b из version.txt), поэтому собирается из IDE без ключей `/d`.
`build\build_installer.ps1` по-прежнему передаёт значения явно.

### 3. Свежесть бинарников

`tests\verify_build_artifacts.ps1` сравнивает SHA-256 корневого `Desktop
Schematics.exe` и `Desktop Schematics\bin\Desktop Schematics.exe`, сверяет
ProductVersion/FileVersion с version.txt и проверяет наличие
`installer\Output\DS_0.0.21.3b_setup.exe`. Это post-build
проверка: до сборки она ожидаемо красная (RED), зелёной становится только
после сборки и копирования setup.

### 4. Харнессы в репозитории

Все проверки перенесены из `%TEMP%\opencode` в `tests\`, build/deploy-скрипты —
в `build\`. Абсолютный корень заменён на `$PSScriptRoot` и его родителя,
общая библиотека — `tests\Verify-Lib.ps1`. Файлы остаются ASCII; русские
строки собираются через `U()`. `tests\run_verify_all.ps1` запускает все
verify-скрипты, включая проверки потоков B–E, и печатает `HARNESS_FAIL`.

`tests\verify_backup_runtime.ps1` — функциональный smoke-тест BackupService
в изолированном TEMP-каталоге (происходит от `backup_func_test.ps1`), с
явным `RESULT=PASS/FAIL`.

### 5. Локализация и XAML

`MainWindow.xaml` ссылается на `MainWindow.PickerCreateText` через
`{x:Static local:MainWindow.PickerCreateText}` вместо хардкода «Создать» —
свойство предоставляет поток D. Метки имён остаются только в UI
(`NameMarks.*`), в файлы не пишутся. С 0.0.17.4b метки показываются векторными
значками по `NameKind` (`MarkedName`) и общему стилю `ListMarkIcon`; Символьные
`▣/▤/◆/◧` остались только как устаревшие константы для совместимости.

## Ограничения

C# 5 / WPF / .NET 4.8, классический MSBuild, AnyCPU; ответы и UI — только
на русском; `.ps1` — только ASCII, без `Format-Table`; `userdata\` (19 файлов),
`app.settings.json` и `app.events.json` во время проверок не трогаются;
«Применить» не нажимается, мониторы не перестраиваются. После крупных
изменений коммит выполняется автоматически по правилам `AGENTS.md` и
`HANDOFF.md` (версия → exe/установщик → деплой → Граф → один коммит в конце).

## Статус предыдущего дизайна

`2026-11-20-remove-event-triggers-design.md` помечен устаревшим: он описывал
промежуточное состояние с пустым списком типов событий.
