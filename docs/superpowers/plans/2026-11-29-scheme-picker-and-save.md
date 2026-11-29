# Scheme Picker and Save Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Сохранение в выбранную схему без диалога имени, служебные пункты пикера без иконок, контекстное меню схем и удаление дублирующей кнопки.

**Architecture:** Правки в существующем пикере `SchemePicker`: новый `NameKind.None` у служебных пунктов, переписанный `BtnSaveScheme_Click`, контекстное меню на `ComboBox` и его контейнерах, новые обработчики в `MainWindow.Scheme.cs` и `SchemeStore.Delete`.

**Tech Stack:** C# 5 / WPF / .NET Framework 4.8, классический MSBuild, статические PowerShell-харнесы.

**Spec:** `docs/superpowers/specs/2026-11-29-scheme-picker-and-save-design.md`

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`, классический MSBuild.
- `.ps1` — только ASCII; русские строки через `U()`; без `Format-Table`.
- Не трогать `userdata\`, `app.*.json`, форматы данных, Apply и триггеры.
- Кнопку «Создать» рядом с пикером не добавлять.

## Review Focus

- Сохранение при выбранном `-` создаёт новую схему, а не перезаписывает существующую.
- Сохранение при выбранной реальной схеме не открывает диалог имени.
- Контекстное меню отключается для `-` и «Создать».
- Дублирование и удаление работают со всеми файлами схемы (`.scheme.json`, `.cfg`, `.png`, `.shot.txt`).
- Отсутствие отдельной кнопки «Переименовать» не ломает переименование через меню.

---

### Task 1: RED — обновить харнес пикера под новое поведение

**Files:**
- Modify: `tests/verify_scheme_picker.ps1`
- Test: `tests/verify_scheme_picker.ps1`

**Interfaces:**
- Produces: ожидаемые признаки в коде для Tasks 2–4.

- [ ] **Step 1: Rewrite `tests/verify_scheme_picker.ps1` с новыми ожиданиями**

Проверки: `NameKind.None` в `Settings.cs`; `-` и `PickerCreateText` создаются с `NameKind.None`; реальные схемы через `NameMarks.SchemeName`; `BtnSaveScheme_Click` содержит `RawSchemeName(SchemePicker.SelectedItem)` и `allowExisting: false`; в XAML нет `x:Name="BtnRenameScheme"` и нет кнопки «Создать» рядом с пикером; есть `SchemeContextMenu_Opened`, `BtnSchemeRename_Click`, `BtnSchemeDuplicate_Click`, `BtnSchemeDelete_Click`; пункты меню «Переименовать / Дублировать / Удалить»; `SchemeStore.Delete` в `SchemeStore.cs`; в методе保存 нет безусловного `new RenameDialog` до ветвления.

- [ ] **Step 2: Run harness, expect RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'`
Expected: `HARNESS_FAIL=1`, падают проверки новых признаков.

### Task 2: GREEN — пикер, сохранение,NameKind.None

**Files:**
- Modify: `Desktop Schematics/Settings.cs`
- Modify: `Desktop Schematics/MarkIconConverter.cs`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs`
- Test: `tests/verify_scheme_picker.ps1`

- [ ] **Step 1: Implement `NameKind.None`, служебные пункты и Save**

Добавить `None` в enum и `case NameKind.None: return null;`. В `RefreshSchemePicker()` служебные пункты — `NameKind.None`. Убрать обращения к `BtnRenameScheme`. Переписать `BtnSaveScheme_Click` по spec: выбор имени из пикера,ветвление для `-`/`Создать`, подтверждение, сохранение, обновление пикера.

- [ ] **Step 2: Run harness, expect GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'`
Expected: `HARNESS_FAIL=0`.

### Task 3: GREEN — контекстное меню, дублирование, удаление

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml`
- Modify: `Desktop Schematics/MainWindow.Scheme.cs`
- Modify: `Desktop Schematics/SchemeStore.cs`
- Test: `tests/verify_scheme_picker.ps1`

- [ ] **Step 1: Implement menu and actions**

Добавить в XAML `ContextMenu` с тремя пунктами и `ItemContainerStyle` для `SchemePicker`; удалить кнопку `BtnRenameScheme`. Добавить `SchemeContextMenu_Opened`, `SchemeMarkedNameFrom`, `BtnSchemeRename_Click`, `BtnSchemeDuplicate_Click`, `BtnSchemeDelete_Click` и `SchemeStore.Delete`.

- [ ] **Step 2: Run harness, expect GREEN**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_scheme_picker.ps1'`
Expected: `HARNESS_FAIL=0`.

### Task 4: Verification

**Files:**
- Test: `tests/run_verify_all.ps1`

- [ ] **Step 1: Run full suite**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `HARNESS_FAIL=0`.
