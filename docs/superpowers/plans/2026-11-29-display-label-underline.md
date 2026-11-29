# Удаление подчёркивания подписей «Яркость» и «Затемнение»: план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Убрать пунктирное подчёркивание под кликабельными подписями ползунков, сохранив их поведение.

**Architecture:** В общем WPF-стиле `SchemeValueToggle` удаляются декоративная линия и ставшая ненужной вторая строка Grid; логика `BuildDisplayControl` не трогается. Проверка — отсутствие разметки линии в исходнике.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild; ASCII PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-display-label-underline-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; без синтаксиса C# 6+.
- `.ps1` — только ASCII, русские строки через `U()`, без `Format-Table`.
- Не трогать `userdata\`, `app.*.json`, чужие untracked-файлы.
- GUI-проверка только по явной команде `GUI` / `GUI N`.
- Версия `0.0.19.5b`, `ASSEMBLY=0.0.19.4`, `DATE=29.11.2026`.

## Review Focus

- Обе подписи («Яркость ⓘ», «Затемнение») больше не имеют подчёркивания — тест проверяет отсутствие `Line`/`StrokeDashArray` в стиле.
- Клик по подписи по-прежнему переключает ползунок — тест проверяет сохранение `label.Click`, `IsChecked`, `Cursor Hand`.
- ToolTip, hover/focus-подсветка и цвет текста не изменились — тест проверяет сохранение `ToolTip = hint`, триггеров и `Foreground` в коде.
- Разметка соседних стилей не пострадала — тест извлекает только блок `SchemeValueToggle`.
- Релизные файлы и харнесы согласованы с новой версией — `run_verify_all.ps1`.

---

### Task 1: RED-харнес отсутствия подчёркивания

**Files:**
- Create: `tests/verify_display_label_underline.ps1`
- Test: `tests/verify_display_label_underline.ps1`

**Interfaces:**
- Consumes: `tests/Verify-Lib.ps1` (`Src`, `ReadText`, `Check`, `Finalize`), `Desktop Schematics\MainWindow.xaml`.
- Produces: `HARNESS_FAIL=0` после Task 2.

- [ ] **Step 1: Создать харнес с проверками отсутствия линии в стиле `SchemeValueToggle`**

ASCII-файл: подключить `Verify-Lib.ps1`, прочитать `MainWindow.xaml` через `ReadText`, выделить блок от `<Style x:Key="SchemeValueToggle"` до следующего `</Style>`. Проверить: стиль найден; в блоке нет `<Line`, `StrokeDashArray`, `Grid.Row="1"`; число `<RowDefinition` равно 1; есть `ContentPresenter`, `Cursor` Value="Hand", оба триггера `IsMouseOver` и `IsKeyboardFocused`. Отдельно прочитать `Src 'MainWindow'` и проверить, что `label.SetResourceReference(FrameworkElement.StyleProperty, "SchemeValueToggle")` и `label.Click += delegate` на месте, а `BuildDisplayControl("Яркость ⓘ"` и `BuildDisplayControl("Затемнение"` присутствуют (строки через `U()`).

- [ ] **Step 2: Запустить харнес и убедиться в RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_display_label_underline.ps1'`
Expected: `HARNESS_FAIL>0`, падают проверки на `Line`, `StrokeDashArray`, `Grid.Row`, `RowDefinition`.

### Task 2: Минимальная правка разметки

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml:100-120`

**Interfaces:**
- Consumes: стиль `SchemeValueToggle` из Task 1.
- Produces: тот же стиль без декоративной линии.

- [ ] **Step 1: Удалить линию и вторую строку Grid**

Удалить `<Line Grid.Row="1" .../>` вместе с продолжающимися строками атрибутов и `<RowDefinition Height="Auto"/>` для строки 1. Обновить комментарий над стилем: подпись остаётся кликабельной, но без подчёркивания.

- [ ] **Step 2: Запустить харнес и убедиться в GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_display_label_underline.ps1'`
Expected: `HARNESS_FAIL=0`.

### Task 3: Релиз `0.0.19.5b`

**Files:**
- Modify: `build\version.txt`, `README_DesktopSchematics.txt`, `installer\DesktopSchematics.iss`, `tests\verify_app_version.ps1`, `tests\verify_independent_types_compat.ps1`, `tests\verify_installer.ps1`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\ROADMAP.md`, `CHANGELOG.md`.

**Interfaces:**
- Consumes: зелёный харнес из Task 2.
- Produces: собранный и задеплоенный exe, установщик `DS_0.0.19.5b_setup.exe`, свежий граф, коммит.

- [ ] **Step 1: Поднять версию и обновить ссылки**

В `build\version.txt`: `VERSION=0.0.19.4`, `SUFFIX=b`, `ASSEMBLY=0.0.19.4`, дата та же. Запустить `build\set_version.ps1` → `VERSION=0.0.19.5b`, `ASSEMBLY=0.0.19.4`, `PATCHED=3+1`. Заменить `0.0.19.3b` → `0.0.19.5b` и `0.0.19.3` → `0.0.19.4` только в перечисленных файлах; исторические спеки/планы не трогать. Добавить запись в `CHANGELOG.md`.

- [ ] **Step 2: Сборка, харнесы, деплой, установщик**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'` → `MSBUILD_EXIT=0`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'` → все own-харнесы `HARNESS_FAIL=0` (чужой `userdata` может давать 2).
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\deploy_restart.ps1'` → `hash match: True`.
Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_installer.ps1'` (только после деплоя!) → `DS_0.0.19.5b_setup.exe`.

- [ ] **Step 3: Граф, финальная проверка, коммит**

Обновить граф: `& 'C:\Users\VRMX\AppData\Roaming\uv\tools\graphifyy\Scripts\python.exe' graphify-local\run.py update '<root>' --force`; удалить служебные файлы через `[System.IO.File]::Delete`; при необходимости перепечатать `graph_source_hash.txt` из `tests\graph_source_hash.ps1`. Повторить `run_verify_all.ps1`, затем `git add` только наших файлов и `git commit -m "Remove display label underline and release 0.0.19.5b"`. Не пушить.
