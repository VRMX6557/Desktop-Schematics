# Icon Load to Apply Implementation Plan

> REQUIRED SUB-SKILL: superpowers:executing-plans. TDD RED→GREEN.

**Goal:** Переименовать кнопку «Загрузить» и подсказку вкладки «Значки» в «Применить».

**Spec:** docs/superpowers/specs/2026-11-23-icon-load-to-apply-design.md

## Global Constraints
- C# 5, .NET 4.8, classic MSBuild.
- .ps1 only ASCII; Russian via U().
- Version 0.0.12.10b / ASSEMBLY 0.0.12.10.
- BASE: b9e0bc0.

---

### Task 1: RED-харнес

**Files:** Modify `tests/verify_create_buttons.ps1`

- [x] **Step 1: Добавить проверки подписи**

В конец перед `Finalize`:
```powershell
$iconApply = U @(0x041F,0x0440,0x0438,0x043C,0x0435,0x043D,0x0438,0x0442,0x044C)
Check ($icons.Contains('x:Name="BtnIconLoad" Content="' + $iconApply + '"')) 'create.iconLoadLabel'
Check ($icons.Contains('нажмите «' + $iconApply + '»')) 'create.iconHintLabel'
```
($icons уже содержит XAML вкладки «Значки».)

- [x] **Step 2: RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_create_buttons.ps1'`
Expected: `FAIL create.iconLoadLabel`, `FAIL create.iconHintLabel`, EXIT=1.

- [x] **Step 3: Commit**

`git commit -m "Test: icon Apply label harness (RED)."`

### Task 2: XAML

**Files:** Modify `Desktop Schematics/MainWindow.xaml`

- [x] **Step 1: GREEN**

В `BtnIconLoad`: `Content="Загрузить"` → `Content="Применить"`.
В подсказке: `нажмите «Загрузить»` → `нажмите «Применить»`.

- [x] **Step 2: Проверка**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_create_buttons.ps1'`
Expected: все PASS, EXIT=0.

### Task 3: Релиз

- [x] **Step 1: Версия**

`build/version.txt` → VERSION=0.0.12.10, SUFFIX=b, ASSEMBLY=0.0.12.10; `build/set_version.ps1`; обновить `.iss`, README, спецификацию релиза, CHANGELOG, HANDOFF, ожидания `verify_app_version.ps1`/`verify_installer.ps1`.

- [x] **Step 2: Сборка и деплой**

`/t:Rebuild`, `build/deploy_restart.ps1`, `build/build_installer.ps1`.

- [x] **Step 3: Граф и прогон**

Пересобрать Граф, записать хеш, `tests/run_verify_all.ps1` → HARNESS_FAIL=0.

- [x] **Step 4: GUI и коммит**

GUI только по отдельному разрешению. Коммит с макетом `load-to-apply-mockup.png`.
