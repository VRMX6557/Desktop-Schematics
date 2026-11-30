# Пункт 8 (локализация и диалоги) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans or subagent-driven execution. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Russian UI in Russian mode, English UI in English mode; dark themed message boxes; light tray submenu arrows; safe Enter on screenshot deletion.

**Architecture:** Three fixes to localization mechanics (whole-string `Loc.Msg`, `Localizer.Apply` in dialogs, `Loc.T` for dynamic literals) plus a WPF `ThemedMessageBox` facade and a `ToolStripProfessionalRenderer` arrow override.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classic MSBuild, PowerShell ASCII harnesses.

**Spec:** `docs/superpowers/specs/2026-11-30-item8-localization-dialogs-design.md`

## Global Constraints

- C# 5 only; .NET Framework 4.8; AnyCPU; classic `MonitorPresets.csproj`.
- `.ps1` ASCII-only, Russian via `U()`, no `Format-Table`; tools-gate blocks `Remove-Item -Recurse` and literal `format`.
- Never touch `userdata\`, `app.*.json`, `presets.settings.json`; never click «Применить» or rebuild monitors.
- GUI check only after explicit `GUI` / `GUI N`; here the user pre-authorized exactly 2 subagents per task with `impeccable`.
- Version: fourth component → `0.0.20.2b`, `ASSEMBLY=0.0.20.2` (explicit user instruction; recheck `build\version.txt` at release).
- Do not translate user data names («Все три», «Для стриминга» etc.).
- No push.

## Review Focus

- English mode mixed strings: `Layout updated (3 мониторов)`, ` Sunе tri`, `уyesлены` — fixed by whole-string `Loc.Msg` and exact keys.
- Dialogs stuck in Russian: `AboutDialog`, `ProfileDialog`, `WindowPickerDialog`, `EventDialog`, `HotkeyDialog` — fixed by `Localizer.Apply` and explicit `ComboBoxItem` translation.
- Tray item text and arrows: raw literals and black `▶` on dark menu — fixed by `Loc.T` and `OnRenderArrow`.
- Native light `MessageBox` breaking dark theme — fixed by `ThemedMessageBox`.
- Enter activating destructive default in screenshot deletion — fixed by «Отмена» as default button.
- All 26 `MessageBox.Show` call sites converted — explicit count check because `ThemedMessageBox.Show(` contains the old substring.

---

### Task E1: Loc.Message exact translation and En map

**Files:** Modify `Desktop Schematics\Settings.cs`. Test: `tests\verify_loc_exact_match.ps1`.

- [ ] Step 1: RED harness — `Loc.Msg("Схема обновлена (3 мониторов, выключено: 1).")` in English must not contain Russian characters and must not contain `Sunе`/`уyesлены`; `Loc.T("Все три")` must remain `Все три` (user data).
- [ ] Step 2: Run harness, expect failure.
- [ ] Step 3: Replace substring loop in `Loc.Msg` with whole-string dictionary lookup; add exact En entries for high-frequency status strings from the spec inventory; keep `Loc.T` exact map behavior.
- [ ] Step 4: Run harness GREEN (`HARNESS_FAIL=0`).

### Task E2: Dialog localization

**Files:** Modify dialog XAML/cs: `EventDialog`, `HotkeyDialog`, `ProfileDialog`, `WindowPickerDialog`, `AboutDialog`, `RenameDialog`, `ProfileDialog.xaml.cs`, `ShotViewer.cs`, `ShotViewer.Compare.cs`. Test: `tests\verify_dialog_localization.ps1`.

- [ ] Step 1: RED harness — each dialog constructor/cs file calls `Localizer.Apply(this)`; XAML Russian literals that lack En keys are absent or wrapped; `ComboBoxItem` lists translated explicitly.
- [ ] Step 2: Run harness, expect failure.
- [ ] Step 3: Add `Localizer.Apply(this)`, translate ComboBox items, replace raw Russian literals with `Loc.T(...)`; convert dialog `MessageBox.Show` to `ThemedMessageBox.Show`.
- [ ] Step 4: Run harness GREEN.

### Task E3: Tray localization and arrows

**Files:** Modify `Desktop Schematics\App.xaml.cs`, `Desktop Schematics\TrayColors.cs`. Tests: `tests\verify_tray_localization.ps1`, `tests\verify_tray_arrows.ps1`.

- [ ] Step 1: RED harness — tray labels created via `Loc.T`; no raw «Тема»/«Язык»/«DesktopOK icons: »/«Windows: »/«ОШИБКА: »/«Профиль (трей): »; `OnRenderArrow` sets `e.ArrowColor` from item `ForeColor`.
- [ ] Step 2: Run harnesses, expect failure.
- [ ] Step 3: Replace tray literals with `Loc.T`; override `OnRenderArrow` in `TrayColors.cs`; convert 3 `MessageBox.Show` in `App.xaml.cs`.
- [ ] Step 4: Run harnesses GREEN.

### Task E4: ThemedMessageBox facade and remaining call sites

**Files:** Create `Desktop Schematics\ThemedMessageBox.cs`; modify `Desktop Schematics\MonitorPresets.csproj`, `MainWindow.Backup.cs`? NO — those belong to F. E converts only `App.xaml.cs`, dialogs listed in E2, `Events.cs`? Check ownership: E owns `Events.cs`, `HotkeyDialog*`, `ProfileDialog*`, `RenameDialog.cs`, `ShotViewer*`, `RenameDialog.cs`. Test: `tests\verify_themed_messagebox.ps1`.

- [ ] Step 1: RED harness — file exists and is compiled; static `Show` facade; no `MessageBox.Show(` left in E-owned files (count-check ignoring `ThemedMessageBox.Show(`).
- [ ] Step 2: Run harness, expect failure.
- [ ] Step 3: Implement `ThemedMessageBox : Window` using `RenameDialog.cs:25-96` pattern (code-only, theme resources, `Loc.T`, buttons per `MessageBoxButton`, `SizeToContent`, `NoResize`, `ShowInTaskbar=false`); add `<Compile Include="ThemedMessageBox.cs" />`; replace call sites.
- [ ] Step 4: Run harness GREEN.

### Task F1: MainWindow C# literals

**Files:** Modify `Desktop Schematics\MainWindow.*.cs` (all partials, including `.Backup.cs`, `.Events.cs`? NO — `MainWindow.Backup.cs`, `MainWindow.Events.cs`, `MainWindow.Hotkeys.cs`, `MainWindow.Settings.cs`, `MainWindow.Icons.cs`, `MainWindow.Windows.cs`, `MainWindow.Profiles.cs`, `MainWindow.Scheme.cs`, `MainWindow.xaml.cs` all belong to F; `Events.cs` (non-MainWindow) belongs to E). Test: `tests\verify_mainwindow_localization.ps1`.

- [ ] Step 1: RED harness — no raw Russian string literals passed to `SetStatus`/`Warn`/`SchemeHint.Text`/`MessageBox` title or message in MainWindow partials; dynamic strings use `Loc.T`/`Loc.Msg`.
- [ ] Step 2: Run harness, expect failure.
- [ ] Step 3: Wrap literals with `Loc.T`; use exact keys whose En translations E will add; convert `Loc.Msg` uses to whole-string keys; convert all `MessageBox.Show` in these files to `ThemedMessageBox.Show`.
- [ ] Step 4: Run harness GREEN.

### Task F2: MainWindow XAML strings

**Files:** Modify `Desktop Schematics\MainWindow.xaml`. Test: `tests\verify_mainwindow_xaml_localization.ps1`.

- [ ] Step 1: RED harness — every Russian literal visible on main window is a `Loc.T` key present in En map (E adds keys); «Показать:» and tooltips from inventory are covered.
- [ ] Step 2: Run harness, expect failure.
- [ ] Step 3: Adjust XAML where needed (e.g. `Text="{loc:Loc ...}"` if project pattern supports it; otherwise leave plain text and ensure E adds En keys); do not change layout.
- [ ] Step 4: Run harness GREEN.

### Task D: Release and GUI checks

- [ ] Step 1: Create `docs/superpowers/plans/…` (this file) and spec (done).
- [ ] Step 2: Version `0.0.20.2b` in `build\version.txt`, `.iss`, README, CHANGELOG, ROADMAP, `2026-11-21-data-policy-and-release.md`, `verify_app_version.ps1`, `verify_installer.ps1`, `verify_independent_types_compat.ps1`; run `build\set_version.ps1` only after E/F finish (it edits `MainWindow.xaml.cs`).
- [ ] Step 3: Build (`build\build_task12.ps1`), full aggregator, deploy (`build\deploy_restart.ps1`), installer (`build\build_installer.ps1`), graph rebuild + fresh stamp + service cleanup, verify graph harness.
- [ ] Step 4: Exactly 2 GUI subagents per task (E1–E4, F1–F2, plus previously completed tasks 1–7 if user expects all → 16 total), each with `impeccable`, native WPF screenshots, honest reporting.
- [ ] Step 5: Commit only own files; no push; ledger update.

## File ownership (no overlap)

- **E:** `Settings.cs`, `App.xaml.cs`, `TrayColors.cs`, `MonitorPresets.csproj`, all dialog files outside `MainWindow.*`, `Events.cs`, `ThemedMessageBox.cs`, harnesses E.
- **F:** `MainWindow.xaml`, all `MainWindow.*.cs`, harnesses F.
- **D:** docs, `build\version.txt`, version plumbing files, aggregator, graph, commit.

Harness names E: `verify_loc_exact_match.ps1`, `verify_dialog_localization.ps1`, `verify_tray_localization.ps1`, `verify_tray_arrows.ps1`, `verify_themed_messagebox.ps1`.
Harness names F: `verify_mainwindow_localization.ps1`, `verify_mainwindow_xaml_localization.ps1`.
