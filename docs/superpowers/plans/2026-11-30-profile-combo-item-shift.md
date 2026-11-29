# Профили: исправление сдвига элементов в комбобоксе — план реализации

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) для выполнения задач по очереди.

**Goal:** Устранить горизонтальный сдвиг значка и текста в комбобоксах диалога «Профиль» сразу после открытия диалога.

**Architecture:** Вместо готового `StackPanel` в `ComboBoxItem.Content` используются данные `MarkedName` и `DataTemplate` в `ProfileDialog.xaml`; шаблон создаёт отдельные визуальные экземпляры для списка и выбранного значения.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8; харнесы `tests\verify_*.ps1`.

**Spec:** `docs/superpowers/specs/2026-11-30-profile-combo-item-shift-design.md`; макет `docs/prototypes/combobox-item-shift-mockup.png`.

## Global Constraints

- C# 5, AnyCPU, классический MSBuild; сборка через `build\build_task12.ps1`, успех `MSBUILD_EXIT=0`.
- `.ps1` только ASCII; русские строки通过 `U()`; без `Format-Table`.
- Не трогать `userdata\`, `app.*.json`, `presets.settings.json`; не нажимать «Применить».
- Версия релиза `0.0.19.15b`; GUI только по явной команде.

## Review Focus

- Диалог открывается для профиля со схемой, значками и окнами — все три комбобокса показывают значок+текст без сдвига.
- Категория «−» отображается без значка, подпись приглушена как раньше.
- Выбор в комбобоксе сохраняется в профиль через `Tag` без изменений.
- Светлая и тёмная темы: цвета значков и текста не меняются.

---

### Task 1: Отдельная разметка для элементов комбобокса

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml:1-10,6-73,107-130`
- Modify: `Desktop Schematics\ProfileDialog.xaml.cs:107-130`
- Test: `tests\verify_profile_combo_items.ps1` (новый), зарегистрировать в `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: `MarkedName.Kind/Text`, `MarkIconConverter`, `ProfileStore.None`.
- Produces: `ProfileDialog` использует `DataTemplate` для элементов комбобокса; `Tag` остаётся строкой.

- [ ] **Step 1: RED — новый харнес**

Создать `tests\verify_profile_combo_items.ps1` (ASCII, Verify-Lib, Finalize): загрузить `Src 'ProfileDialog.xaml'` и `Src 'ProfileDialog.xaml.cs'`; проверить:
  - `xaml.converter` — `MarkIconConverter`
  - `xaml.template` — `DataTemplate` c `MarkIcon`
  - `code.markedName` — `new MarkedName(` в `Fill`
  - `code.itemTemplate` — `ItemTemplate` в `Fill`
  - `code.noLabel` — в `Fill` нет `MarkVisual.Label`
Зарегистрировать в `tests\run_verify_all.ps1`.

- [ ] **Step 2: подтвердить RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_combo_items.ps1'`
Expected: ровно 5 новых FAIL.

- [ ] **Step 3: реализовать DataTemplate и данные**

В `ProfileDialog.xaml`: добавить `xmlns:local`, resource `MarkIconConverter`, `DataTemplate` с `Path` (Data через конвертер, скрыт при `Kind=None`) и `TextBlock Text="{Binding Text}"`.

В `ProfileDialog.xaml.cs` в `Fill`: вместо `MarkVisual.Label(...)` использовать `new MarkedName(kind, n)` и `new MarkedName(NameKind.None, category)`; задать `box.ItemTemplate` из ресурсов; сохранить `Tag` и `UpdateCategoryForeground`.

- [ ] **Step 4: GREEN и проверки**

Run: харнес → `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.

- [ ] **Step 5: коммит Task 1**

```bash
git add "Desktop Schematics/ProfileDialog.xaml" "Desktop Schematics/ProfileDialog.xaml.cs" tests/verify_profile_combo_items.ps1 tests/run_verify_all.ps1 docs/superpowers/specs/2026-11-30-profile-combo-item-shift-design.md docs/superpowers/plans/2026-11-30-profile-combo-item-shift.md
git commit -m "fix: avoid reusing combo item visuals in profile dialog"
```

### Task 2: Релиз `0.0.19.15b`

Версии, CHANGELOG, set_version, сборка, деплой, установщик `DS_0.0.19.15b_setup.exe`, удаление `DS_0.0.19.14b_setup.exe`, граф, финальные проверки, коммит `release: 0.0.19.15b and profile combo item fix`, task-done.
