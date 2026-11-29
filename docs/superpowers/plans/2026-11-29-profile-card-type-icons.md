# Profile Card Type Icons Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Show compact type marks next to every category name in profile cards, with the scheme mark colored by saved brightness/dimming data.

**Architecture:** `ProfileItem` exposes a structured `Categories` list (`MarkedName`, brush, enabled flag) built from the same sources as `Profile.Description`. The profile-card `ItemTemplate` renders that list with `ItemsControl`; the scheme mark reuses `SchemeIconBrushConverter`. Data formats stay unchanged.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classic MSBuild; PowerShell verification harnesses.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-card-type-icons-design.md`

## Global Constraints

- C# 5 only; no C# 6+ syntax. AnyCPU, `Prefer32Bit=false`, classic MSBuild.
- UI text in Russian only; file names/logs stay Russian.
- Do not touch `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` except via `Tools.*`.
- Do not change profile/scheme/event data formats; `Description` and `Info` remain for compatibility.
- `.ps1` files are ASCII-only; Russian strings via `U()`; never use `Format-Table`.
- GUI check only under explicit `GUI 3`: exactly 3 subagents, skill `impeccable`, screenshot-based native WPF inspection, no browser detector, honest reporting.

## Review Focus

- Scheme name with only brightness saved → gold `#B98A22` mark; only dimming → purple `#8B62D6`; both → horizontal gradient; neither → neutral `#C8C8CE`.
- Profile with a missing scheme file → mark still shown with its name, neutral color, no crash.
- `applyScheme/applyIcons/applyWindows` off → corresponding category mark dimmed, name still readable.
- Profile with no categories → «Нет применённых категорий» shown without a stray icon.
- Theme switch Dark/Light → colors come from theme resources, not hard-coded per theme.

---

### Task 1: Structured categories and card rendering

**Files:**
- Modify: `Desktop Schematics\MainWindow.Profiles.cs`
- Modify: `Desktop Schematics\MainWindow.xaml`
- Create: `tests\verify_profile_card_type_icons.ps1`
- Modify: `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: `ProfileBinding`, `NameMarks.*`, `SchemeIconBrushConverter`, `MarkIconConverter`.
- Produces: `ProfileItem.Categories` (`List<ProfileCategoryItem>`), `ProfileCategoryItem { MarkedName Name; NameKind Kind; Brush Brush; double IconWidth; double Opacity; }`.

- [ ] **Step 1: Write the RED harness**

Create `tests/verify_profile_card_type_icons.ps1` (ASCII, `U()` for Russian) with checks:
- `ProfileItem` has `Categories` property; `ProfileCategoryItem` has `Name`, `Kind`, `Brush`, `IconWidth`, `Opacity`.
- `RefreshProfiles` builds categories for scheme/icons/windows from `ProfileStore.SchemeOf/IconsOf/WindowsOf`.
- Scheme category uses `NameMarks.SchemeName(name, scheme.HasBrightnessData, scheme.HasDimmingData)` when the scheme loads; otherwise falls back to a plain `MarkedName(NameKind.Scheme, name)`.
- Scheme category brush comes from `SchemeIconBrushConverter.Convert`.
- Category opacity comes from `ApplyScheme/ApplyIcons/ApplyWindows`.
- Empty category list still produces «Нет применённых категорий» via `U(1053,...)` comparison of source constant or `Loc.T` call.
- XAML profile `ItemTemplate` uses `ItemsControl ItemsSource={Binding Categories}`; `Path Data={Binding Kind, Converter={StaticResource MarkIcon}}`, `Stroke={Binding Brush}`, `Width={Binding IconWidth}`, `Opacity={Binding Opacity}`; lower `TextBlock Text={Binding Info}` removed.
- Register the harness in `tests\run_verify_all.ps1`.

- [ ] **Step 2: Verify RED**

Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_card_type_icons.ps1'`.
Expected: `HARNESS_FAIL>0`, failures on missing `Categories`, `ProfileCategoryItem`, XAML bindings.

- [ ] **Step 3: Implement the model**

In `MainWindow.Profiles.cs`, add `public sealed class ProfileCategoryItem` with the five properties above; add `public List<ProfileCategoryItem> Categories` to `ProfileItem`, built in its constructor or a helper `BuildCategories(ProfileBinding p)` using `SchemeOfProfile(p)`, `NameMarks.SchemeName/IconName/WindowName`, `ApplyScheme/ApplyIcons/ApplyWindows`, `IconWidth = 13` (0 for the empty placeholder), `Opacity = enabled ? 1.0 : 0.55`. For the scheme brush, instantiate `SchemeIconBrushConverter` and call `Convert(name, typeof(Brush), null, CultureInfo.InvariantCulture) as Brush`; other categories use `FindResource("ApplyIconGlyph")` as `Brush`. Keep `Info` unchanged.

- [ ] **Step 4: Implement the XAML**

In `MainWindow.xaml` profile `ItemTemplate`, replace the lower `TextBlock Text={Binding Info}` with an `ItemsControl` bound to `Categories` with a horizontal `StackPanel` panel and a `DataTemplate` containing `Path` (mark icon + category brush + width/opacity bindings) and `TextBlock Text={Binding Name}` (`Foreground=FgDim`, `FontSize=11`). Keep the top name row and `ProfileCard` spacing unchanged.

- [ ] **Step 5: Verify GREEN**

Run the new harness, then `build\build_task12.ps1`, `tests\verify_csharp_unit.ps1`, and `tests\run_verify_all.ps1`.
Expected: `HARNESS_FAIL=0` for the new harness, `MSBUILD_EXIT=0`, `CSHARP_TESTS_FAIL=0`; only already-known external userdata reds may remain in the aggregator.

- [ ] **Step 6: Commit**

`git add` only the four explicit files; commit `feat: type icons in profile cards`.

### Task 2: Release 0.0.19b

**Files:**
- Modify: `build\version.txt`, `Desktop Schematics\AssemblyInfo.cs`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs\superpowers\ROADMAP.md`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `docs\superpowers\specs\2026-11-29-profile-card-type-icons-design.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`, `tests\verify_independent_types_compat.ps1`

- [ ] **Step 1: Bump version**

Set `VERSION=0.0.19`, `SUFFIX=b`, `ASSEMBLY=0.0.19`, `DATE=29.11.2026`; run `build\set_version.ps1`; replace `0.0.18b`→`0.0.19b` and `0.0.18`→`0.0.19` in the listed files. Do not edit historical specs/plans.

- [ ] **Step 2: Verify, build, deploy, installer**

Run version/installer harnesses, `build\build_task12.ps1` (`MSBUILD_EXIT=0`), `build\deploy_restart.ps1` (`hash match: True`), `build\build_installer.ps1` (`SETUP_EXIT=0`, `DS_0.0.19b_setup.exe`), delete the stale `DS_0.0.18b_setup.exe` via `[System.IO.File]::Delete`.

- [ ] **Step 3: Rebuild graph**

Run the uv-tool graphify update, then write a fresh `graphify-out\graph_source_hash.txt` from `tests\graph_source_hash.ps1` and delete `.graphify_build_state.json`, `.graphify_labels.json.sig`, and the backup folder via `[System.IO.File]::Delete` / `[System.IO.Directory]::Delete`. `verify_graph_extractor.ps1` must be green.

- [ ] **Step 4: Verify and commit**

Run `tests\run_verify_all.ps1`, then commit with `release: 0.0.19b and profile card type icons`. Tracked tree must be clean.

### Task 3: GUI check with exactly 3 subagents

**Files:** none (verification only)

- [ ] **Step 1: Load `impeccable` skill**

Invoke the `impeccable` skill before any GUI work. Native WPF windows are checked from screenshots only; no browser detector.

- [ ] **Step 2: Dispatch exactly 3 subagents**

Launch exactly three `general` subagents in parallel. Each gets the same goal: inspect the deployed app's «Профили» tab, confirm every category name in each profile card has its type mark, confirm scheme mark colors for gold/purple/gradient/neutral, confirm dimming of disabled apply flags, and report what is actually visible from screenshots. Tell each to use `impeccable` critique/audit in Operate mode and to be honest about limits.

- [ ] **Step 3: Consolidate**

Collect the three reports, note disagreements or limitations, and report to the user exactly what was seen. Do not claim a check that could not be performed.
