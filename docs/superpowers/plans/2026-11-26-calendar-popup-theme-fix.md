# Calendar Popup Theme Fix Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make the DatePicker popup calendar use the custom dark `CalendarItem` template instead of the system Aero template.

**Architecture:** Move `DarkCalendarItemStyle` from the dead `Border.Resources` inside the DatePicker ControlTemplate to top-level resources in `Common.xaml`, keep `DynamicResource` lookup and theme tokens, add `TextElement.Foreground` for weekday titles and inactive dates. Geometry and data format stay untouched.

**Tech Stack:** WPF / C# 5 / .NET 4.8, classic MSBuild, PowerShell harnesses.

**Spec:** `docs/superpowers/specs/2026-11-26-calendar-popup-theme-design.md`

## Global Constraints
- C# 5, AnyCPU, `Prefer32Bit=false`; no C# 6+ syntax.
- `.ps1` files are ASCII-only, no `Format-Table`, Russian text via `U()`.
- Do not touch `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`.
- Do not change preset/event data formats or `EventDialog.xaml.cs:625–627` date format.
- Do not change popup geometry, `Placement`, `MenuDropAlignment`, Width/Height/Margin/FontSize.
- Keep existing XAML contract strings used by `verify_calendar_theme_contrast.ps1` and `verify_once_date_ui.ps1`.

## Review Focus
- Theme switch: `App.xaml.cs:486–488` recreates `MergedDictionaries` — `StaticResource` to theme brushes in `Common.xaml` is invalid; use `DynamicResource`.
- Light theme: hardcoded dark literals would break contrast — keep theme tokens.
- Resource scope: style must be reachable from the calendar reparented by `DatePicker.OnApplyTemplate()`.
- Hidden XAML contract: existing harnesses search exact strings in `DarkCalendarItemStyle` — preserve them.
- Inactive dates: inherited Foreground may be overridden by the system `CalendarDayButton` template — set `TextElement.Foreground` explicitly.

---

### Task 1: Structural harness for reachable CalendarItem style

**Files:**
- Create: `tests/verify_calendar_item_theme.ps1`
- Modify: `tests/run_verify_all.ps1` (add harness after `verify_calendar_theme_contrast.ps1`)

**Interfaces:**
- Produces: harness exit code 0 only when the style is outside `Popup`, no dead `Border.Resources`, `DayTitleTemplate` and `IsInactive` set `TextElement.Foreground`, and `PART_Calendar` keeps `CalendarItemStyle="{DynamicResource DarkCalendarItemStyle}"`.

- [ ] **Step 1: Write the failing test** in `tests/verify_calendar_item_theme.ps1`: dot-source `Verify-Lib.ps1`, read `Themes/Common.xaml` via `Src`, extract style block with `Block`, assert: style index < `<Popup x:Name="PART_Popup"` index; no `<Border.Resources>` in theme; `DayTitleTemplate` block contains `TextElement.Foreground="{DynamicResource Fg}"`; `IsInactive` block contains `TextElement.Foreground`; calendar element contains the `CalendarItemStyle` string. End with `Finalize`.
- [ ] **Step 2: Run it** with `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_calendar_item_theme.ps1'`. Expected: FAIL on style scope / dead resources / TextElement setters.
- [ ] **Step 3: Register** the harness in `tests/run_verify_all.ps1` directly after `'verify_calendar_theme_contrast.ps1'`.
- [ ] **Step 4: Commit** the red test (optional if bundling with Task 2).

### Task 2: Move style and fix foreground

**Files:**
- Modify: `Desktop Schematics/Themes/Common.xaml:537–572, 608–763`

**Interfaces:**
- Consumes: harness assertions from Task 1.
- Produces: passive XAML change; no C# API changes.

- [ ] **Step 1: Add `TextElement.Foreground` to `DarkCalendarDayButtonStyle`** — base setter `TextElement.Foreground="#FFE0E0E0"` and in the `IsInactive` trigger `TextElement.Foreground="#FF8A8A92"`; keep all existing setters and order.
- [ ] **Step 2: Move `DarkCalendarItemStyle`** — cut the whole `<Style x:Key="DarkCalendarItemStyle" ...>...</Style>` from `Border.Resources` (currently 613–758) and paste it at top level immediately after `</Style>` of `DarkCalendarStyle` (line 572). Preserve exact attribute strings used by harnesses.
- [ ] **Step 3: Add `TextElement.Foreground="{DynamicResource Fg}"`** to the `TextBlock` inside `DayTitleTemplate` (line 624), next to its `Foreground` attribute.
- [ ] **Step 4: Remove the now-empty `<Border.Resources>` wrapper** (lines 610 and 759); keep the `Border` and the `Calendar` element unchanged.
- [ ] **Step 5: Run the new harness and the full aggregator.** Expected: new harness PASS; `HARNESS_FAIL=0` (except pre-existing `verify_presets_unchanged.ps1`/`verify_userdata_folder.ps1` failures caused by three files created by the user on 25.11 — do not touch them).
- [ ] **Step 6: Build** with `build\build_task12.ps1`; expected `MSBUILD_EXIT=0`.

### Task 3: Release and verification

**Files:**
- Modify: `build/version.txt`, `build/set_version.ps1` outputs, `.iss`, README, release spec, version harness expectations.

- [ ] **Step 1:** Bump version to `0.0.15.8b` (`ASSEMBLY=0.0.15.8`, `SUFFIX=b`, `DATE=26.11.2026`) via `build\set_version.ps1`; update installer name `DS_0.0.15.8b_setup.exe`, README, spec `2026-11-21-data-policy-and-release.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`.
- [ ] **Step 2:** Build exe + installer; `MSBUILD_EXIT=0`.
- [ ] **Step 3:** Deploy with `build\deploy_restart.ps1`; expected `hash match: True`.
- [ ] **Step 4:** Update Graph and commit (exclude userdata, app.*.json, binaries).
- [ ] **Step 5:** After user permission, run repeat GUI check with 5 agents using `impeccable`, plus pixel measurement.
