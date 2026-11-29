# План: выравнивание пилюль данных монитора

> REQUIRED SUB-SKILL: `executing-plans` (inline), `test-driven-development` RED→GREEN.

**Goal:** Сделать пилюли 22×14 px с центрированным текстом и зазором 2 px, убрав разную ширину и смещение базовой линии.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8; харнесы PowerShell `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-29-monitor-pills-even-design.md`, макет `docs/prototypes/monitor-pills-even-mockup.png`.

## Global constraints

- C# 5, классический MSBuild; успех сборки = `MSBUILD_EXIT=0`.
- `.ps1` только ASCII; русские строки через `U()`; без `Format-Table`.
- Не трогать пользовательские данные и «Применить»; GUI только по явной команде.
- Версия релиза `0.0.19.10b`.

## Task 1: RED→GREEN выравнивания

**Files:** `Desktop Schematics\MonitorDataPills.cs`, `tests\verify_monitor_data_pills.ps1`

- [ ] **Step 1: RED-харнес.** Добавить проверки `helper.fixedWidth` (`Width = 22`), `helper.fixedHeight` (`Height = 14`), `helper.centerText` (`HorizontalAlignment = HorizontalAlignment.Center`), `helper.centerVertical` (`VerticalAlignment = VerticalAlignment.Center`), `helper.noPadding` (`Padding = new Thickness(0)`). Запустить: ожидается `HARNESS_FAIL=5` ровно по новым проверкам.
- [ ] **Step 2: Реализация.** В `Pill`: `Border` получает `Width = 22`, `Height = 14`, `Margin = new Thickness(2,0,0,0)`, `Padding = new Thickness(0)`; `TextBlock` получает `HorizontalAlignment=Center`, `VerticalAlignment=Center`, `TextAlignment=Center`, без Margin. Остальное не менять.
- [ ] **Step 3: GREEN.** `verify_monitor_data_pills.ps1` → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`; агрегатор — только два известных внешних красных.
- [ ] **Step 4: Коммит.** `feat: even monitor data pills`.

## Task 2: Релиз 0.0.19.10b

- [ ] **Step 1: Версии.** UTF8-замена `0.0.19.9b`→`0.0.19.10b` и `0.0.19.9`→`0.0.19.10` в версионных файлах/харнесах/README/ROADMAP/spec 2026-11-21/нашем spec; новая секция CHANGELOG перед 0.0.19.9b; `build\set_version.ps1` → `VERSION=0.0.19.10b`, `ASSEMBLY=0.0.19.10`, `PATCHED=3+1`.
- [ ] **Step 2: Сборка и деплой.** `build_task12.ps1` → `MSBUILD_EXIT=0`; `deploy_restart.ps1` → `hash match: True`; `build_installer.ps1` → `DS_0.0.19.10b_setup.exe`; удалить `DS_0.0.19.9b_setup.exe`; `verify_installer.ps1` → `FAIL=0`.
- [ ] **Step 3: Граф.** uv-tool python `graphify-local\run.py update '<root>' --force`; записать чистый hex из `tests\graph_source_hash.ps1`; удалить service-файлы; `verify_graph_extractor.ps1` → `HARNESS_FAIL=0`.
- [ ] **Step 4: Проверки и коммит.** `verify_app_version.ps1` → `FAIL=0`; агрегатор — только известные красные; коммит `release: 0.0.19.10b and even monitor data pills`; task-done.
