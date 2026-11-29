# Profile Dialog Even Gaps Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сделать все вертикальные и горизонтальные зазоры в диалоге «Профиль» равными 8 px и уменьшить высоту окна до 178 px.

**Architecture:** Чисто XAML-правка компактного диалога: уменьшаются margins, высота окна и пересчитываются spacer-колонки. Логика C# и форматы данных не меняются.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, классический MSBuild.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-dialog-compact-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; только классический MSBuild.
- `.ps1` — ASCII-only, русские строки через `U()`, без `Format-Table`.
- Харнесы `tests\verify_*`, агрегатор `tests\run_verify_all.ps1`; успех: `HARNESS_FAIL=0` кроме известных чужих `userdata\`.
- GUI-проверка — только по явной команде пользователя; дана команда `GUI 10` → ровно 10 субагентов с навыком `impeccable`.
- Версия: `0.0.17.19b` (четвёртый компонент), suffix слитно, установщик `DS_0.0.17.19b_setup.exe`.
- Не трогать `userdata\`, `app.*.json`, чужие untracked-файлы.

## Review Focus

- Все четыре вертикальных зазора видимо 8 px: поле→подсказка, подсказка→поля, поля→кнопки, кнопки→низ.
- Горизонтальные зазоры sun↔moon↔поле === 8 px; три ComboBox по 124 px со стрелками без обрезки.
- Общий правый край имени, трёх полей и кнопок сохраняется.
- Серый первый пункт «Схема», ToolTip sun/moon, подпись «ОК» без акцента сохраняются.
- Высота окна 178 px без наложения/обрезания контролов.

---

### Task 1: RED-харнесы

**Files:**
- Modify: `tests/verify_profile_dialog_compact.ps1`
- Modify: `tests/verify_profile_dialog_icon_toggles.ps1`

- [ ] **Step 1:** Обновить ожидания: Height=178, Grid Margin=8, колонки 196/12/124/12/124, toggle Margins 8, nameRow/hint margins 8, combo margins 0.
- [ ] **Step 2:** Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'` и такой же для icon_toggles. Expected: FAIL только по новым проверкам.
- [ ] **Step 3:** Commit: `git add tests/verify_profile_dialog_compact.ps1 tests/verify_profile_dialog_icon_toggles.ps1 && git commit -m "RED profile dialog even gaps harnesses"`.

### Task 2: GREEN XAML

**Files:**
- Modify: `Desktop Schematics/ProfileDialog.xaml`

- [ ] **Step 1:** Применить XAML-правки из спеки.
- [ ] **Step 2:** Run оба харнеса. Expected: все PASS, `HARNESS_FAIL=0`.
- [ ] **Step 3:** Commit: `git add "Desktop Schematics/ProfileDialog.xaml" && git commit -m "GREEN profile dialog even gaps"`.

### Task 3: Релиз, GUI 10 и коммит

**Files:**
- Modify: все ссылки `0.0.17.18` → `0.0.17.19`, `AGENTS.md`, `HANDOFF.md`, spec/plan/ledger.
- Test: `tests/run_verify_all.ps1`

- [ ] **Step 1:** Байтовая замена версии во всех ссылках, `build\set_version.ps1`, `build\build_task12.ps1`, `build\deploy_restart.ps1`, `build\build_installer.ps1`.
- [ ] **Step 2:** Пересобрать граф, записать `graph_source_hash.txt`, удалить служебные файлы graphify.
- [ ] **Step 3:** Run `tests\run_verify_all.ps1`. Expected: `HARNESS_FAIL=2` только по чужим `userdata\`.
- [ ] **Step 4:** GUI-проверка по `GUI 10`: открыть диалог, снять скриншот, запустить 10 impeccable-субагентов, собрать выводы.
- [ ] **Step 5:** Commit только своих файлов (включая AGENTS.md, HANDOFF.md, новый план/спека), без `userdata\` и чужих untracked.
