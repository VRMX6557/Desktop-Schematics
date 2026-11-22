# Independent Types (Scheme / Icons / Windows) Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Make schemes, icon layouts and window layouts independent data types; profiles merely combine them; remove the Preset type from the application while keeping a stub tab moved to the right of Settings.

**Architecture:** Introduce `Scheme`/`SchemeStore` with its own `*.scheme.json` + `.cfg` files in `schemes\`, replacing `Preset`/`PresetStore` everywhere scheme semantics are meant. Icon and window layouts keep their existing stores (`IconLayoutStore`, `WindowLayoutStore`) and become directly selectable. A compatibility shim keeps old `fromPreset` binding values meaningful by treating them as "from scheme". No migration of old preset files; bindings keep their JSON shape.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classic MSBuild, AnyCPU Prefer32Bit=false; PowerShell harnesses (`tests\verify_*.ps1`, ASCII only, `U()` for Russian).

**Spec:** `docs/superpowers/specs/2026-11-22-independent-types-design.md`

## Global Constraints

- C# 5 only (no C# 6+ syntax); classic `MonitorPresets.csproj`, AnyCPU, `Prefer32Bit=false`.
- All UI strings Russian; log/file names stay Russian.
- `.ps1` files ASCII only; Russian strings via `U()`; no `Format-Table` (tools-gate blocks the substring `format`).
- `presets\` (13 files), `app.settings.json`, `app.events.json`, `app.*.json`, `windows\`, `events\`, `hotkeys\` are user data — never read/modify directly in harnesses, never commit.
- Verification: `tests\run_verify_all.ps1` → `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`; build `MSBUILD_EXIT=0`.
- TDD RED→GREEN; inline execution (no subagents) per AGENTS.md; commit after each task.
- Release: version `0.0.12b` (ASSEMBLY=0.0.12), installer `DS_0.0.12b_setup.exe`; after major change automatically bump version → build → deploy → installer → Graph → commit.
- GUI checks only after explicit per-case permission from the user.
- No migration of old preset files (user: «Без миграции, эти данные мне будет самому легко восстановить»).

## Review Focus

- Stale preset data present (`presets\*.preset.json` still on disk) must NOT be read by the new model and must NOT crash the app — pinned by `verify_independent_types_storage.ps1` (`no preset file reads`).
- Old binding JSON with `fromPreset` in hotkeys/events must still apply as "from scheme" — pinned by `verify_independent_types_compat.ps1` (`legacyFromPreset`).
- Profile cards whose scheme points at a name with no `.scheme.json` must render empty preview, not crash — pinned by `verify_independent_types_ui.ps1` (`missingSchemeSafe`).
- The stub «Пресеты» tab must be last, after «Настройки», and must not enumerate preset files — pinned by `verify_independent_types_ui.ps1` (`stubTabLast`).
- Icon tab must use `IconLayoutStore` names directly, with no preset dependency — pinned by `verify_independent_types_ui.ps1` (`iconsNoPreset`).

---

### Task 1: Scheme type and SchemeStore

**Files:**
- Create: `Desktop Schematics/Scheme.cs`, `Desktop Schematics/SchemeStore.cs`
- Modify: `Desktop Schematics/MonitorPresets.csproj`, `tests/run_verify_all.ps1`
- Test: `tests/verify_independent_types_storage.ps1`

**Interfaces:**
- Produces: `class Scheme` with fields `name`, `created`, `order`, `List<MonitorRef> monitors` (reuse `MonitorRef` from Services.Capture.cs), ctor defaults `name=""`, `created=""`, `order=-1`, `monitors=new List<MonitorRef>()`, `[ScriptIgnore] DisplayName => NameMarks.SchemeName(name)`.
- Produces: `static class SchemeStore` with `static string Dir()` (returns `Tools.Root + "schemes"`), `static string PathOf(string name)` (`Dir() + "\\" + SafeName(name) + ".scheme.json"`), `static List<Scheme> LoadAll()` (read `*.scheme.json`, sort by `order` then `name`, missing order → end), `static void Save(Scheme s)` (write Dictionary name/created/order/monitors via `Tools.WriteTextAtomic` UTF-8 BOM), `static void SaveOrder(IEnumerable<Scheme> schemes)`, `static void Rename(Scheme s, string newName)` (staged GUID `.scheme.json`/`.cfg`/`.png`/`.shot.txt`, rollback).
- Produces: `static class SchemeLayout` with `static List<CfgMonitor> Load(Scheme s)` (reads `Tools.Root + "schemes\\" + SafeName(s.name) + ".cfg"` via `MonitorService.LoadConfig`, with meta `s.monitors`; `s==null` → empty list) and `static void SaveConfig(Scheme s, ...)` mirroring `PresetLayout.SaveConfig` semantics with `.cfg` under `schemes\`.

- [ ] **Step 1: Write the failing test**

`tests/verify_independent_types_storage.ps1` (ASCII only; Russian via `U()`), checks:
- `storage.schemeClass`: `Src 'Scheme.cs'` contains `class Scheme`, `List<MonitorRef> monitors`, `NameMarks.SchemeName(`, `public Scheme(`.
- `storage.schemeStore`: `Src 'SchemeStore.cs'` contains `static class SchemeStore`, `static string PathOf(string name)`, `static List<Scheme> LoadAll()`, `static void Save(Scheme s)`, `static void SaveOrder(`, `static void Rename(`, `*.scheme.json` literal, `schemes` literal.
- `storage.schemeLayout`: `Src 'SchemeLayout.cs'` contains `static class SchemeLayout`, `static List<CfgMonitor> Load(Scheme s)`, `static void SaveConfig(`, `.cfg` literal.
- `storage.noPresetReads`: none of the three new files contains `PresetStore`, `PresetFile`, or `*.preset.json`.
- `storage.csproj`: `MonitorPresets.csproj` contains `<Compile Include="Scheme.cs" />`, `SchemeStore.cs`, `SchemeLayout.cs`.
- `storage.harnessRegistered`: `tests\run_verify_all.ps1` contains `verify_independent_types_storage.ps1`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_storage.ps1'`
Expected: FAIL on all `storage.*` checks.

- [ ] **Step 3: Implement Scheme, SchemeStore, SchemeLayout**

Create the three files with the exact signatures from Interfaces. Reuse `Tools.SafeName`/`Tools.WriteTextAtomic`/`Tools.Root`; copy Rename staging logic from `PresetStore.Rename`. Do not reference Preset types. Add the three `<Compile Include=... />` entries to the csproj. Register the harness in `run_verify_all.ps1` after `verify_profiles_data.ps1`.

- [ ] **Step 4: Run test to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_storage.ps1'`
Expected: all `storage.*` PASS.

- [ ] **Step 5: Commit**

```
git add -A
git commit -m "Independent types: Scheme/SchemeStore/SchemeLayout storage (no preset reads)."
```

### Task 2: Switch scheme consumers from Preset to Scheme

**Files:**
- Modify: `Desktop Schematics/App.xaml.cs`, `Services.Monitors.cs`, `PreviewHelper.cs`, `Profiles.Compatibility.cs`, `MainWindow.Profiles.cs`, `MainWindow.Scheme.cs`, `ShotViewer.cs`, `ShotViewer.Compare.cs`, `ProfileDialog.xaml.cs`
- Test: `tests/verify_independent_types_scheme.ps1`

**Interfaces:**
- Consumes: `SchemeStore.LoadAll()`, `SchemeLayout.Load(Scheme)`, `SchemeLayout.SaveConfig(Scheme, ...)` from Task 1.
- Produces: all scheme lookups by name go through `SchemeStore`; `PresetStore`/`PresetLayout`/`Preset` no longer referenced in these files.

- [ ] **Step 1: Write the failing test**

`tests/verify_independent_types_scheme.ps1` checks (per file):
- `scheme.app`: `Src 'App.xaml.cs'` contains `SchemeStore.LoadAll()` and `SchemeLayout` usage; no `PresetStore.LoadAll()`.
- `scheme.monitors`: `Src 'Services.Monitors.cs'` has `ApplyScheme(Scheme s)` (replaces `ApplyPreset(Preset)`) and no `PresetStore`/`Preset pr`.
- `scheme.preview`: `Src 'PreviewHelper.cs'` has `RenderMonitors(Canvas canvas, Scheme scheme, ...)` and `SchemeLayout.Load(scheme)`.
- `scheme.compat`: `Src 'Profiles.Compatibility.cs'` uses `SchemeStore.LoadAll()`.
- `scheme.profiles`: `Src 'MainWindow.Profiles.cs'` uses `SchemeStore.LoadAll()` and `SchemeLayout.Load`.
- `scheme.schemeTab`: `Src 'MainWindow.Scheme.cs'` uses `Scheme`/`SchemeStore`/`SchemeLayout`, no `SaveSchemeToPreset` name.
- `scheme.shot`: `Src 'ShotViewer.cs'`/`ShotViewer.Compare.cs` use `SchemeStore`.
- `scheme.dialog`: `Src 'ProfileDialog.xaml.cs'` receives `schemes` from `SchemeStore.LoadAll()` and no `Preset`.
- `scheme.missingSchemeSafe`: `Src 'PreviewHelper.cs'` `RenderMonitors` uses `SchemeLayout.Load(scheme)` which returns an empty list for `scheme == null` (no null dereference); `Src 'MainWindow.Profiles.cs'` guards `FirstOrDefault(...) == null` before calling it.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_scheme.ps1'`
Expected: all `scheme.*` FAIL.

- [ ] **Step 3: Replace Preset scheme references with Scheme**

Mechanical but per-file: rename method params/types `Preset`→`Scheme` where they mean a monitor scheme; replace `PresetStore.LoadAll()`→`SchemeStore.LoadAll()`, `PresetLayout.Load`→`SchemeLayout.Load`, `PresetLayout.SaveConfig`→`SchemeLayout.SaveConfig`, `PresetStore.PathOf`→`SchemeStore.PathOf`, `PresetStore.Save`→`SchemeStore.Save`. Keep behaviour identical. In `App.ApplyBinding`, when `iconName=="fromPreset"` treat as "from scheme" (legacy value still valid) — keep the literal `fromPreset` in a comment with Russian explanation.

- [ ] **Step 4: Run test to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_scheme.ps1'`
Expected: all `scheme.*` PASS.

- [ ] **Step 5: Commit**

```
git add -A
git commit -m "Independent types: all scheme consumers switched from Preset to Scheme."
```

### Task 3: Icons independent of presets

**Files:**
- Modify: `Desktop Schematics/MainWindow.Icons.cs`, `Services.Store.cs`, `App.xaml.cs`, `Settings.cs`
- Test: `tests/verify_independent_types_ui.ps1` (part 1: `iconsNoPreset`)

**Interfaces:**
- Consumes: `IconLayoutStore.Load(name)`, `IconLayoutStore.PathOf(name)`, `IconLayoutStore.SaveFromPreset` replaced by `IconLayoutStore.Save(name, ...)` from existing store.
- Produces: icon tab lists `IconLayoutStore` names directly; no `Preset` dependency.

- [ ] **Step 1: Write the failing test**

`tests/verify_independent_types_ui.ps1` checks `ui.iconsNoPreset`: `Src 'MainWindow.Icons.cs'` contains `IconLayoutStore.LoadAll()` (or equivalent enumeration) and no `PresetStore`, `Preset p`, `presets.Where(`; `Src 'Services.Store.cs'` no `SaveFromPreset` method tied to `Preset`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_ui.ps1'`
Expected: FAIL `ui.iconsNoPreset`.

- [ ] **Step 3: Make icons select layouts directly**

Replace preset-based icon source in `MainWindow.Icons.cs` with `IconLayoutStore` names; rewrite `SaveFromPreset` into a neutral `Save(name, ...)`; update `App.xaml.cs` `fromPreset` icon case to resolve from the scheme's icon name if present, else no icons. Update Russian UI strings in `Settings.cs` where «Пресет» meant the icon source.

- [ ] **Step 4: Run test to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_ui.ps1'`
Expected: `ui.iconsNoPreset` PASS.

- [ ] **Step 5: Commit**

```
git add -A
git commit -m "Independent types: icon layouts selected directly from IconLayoutStore."
```

### Task 4: Presets tab stub, tab order, and Preset removal

**Files:**
- Modify: `Desktop Schematics/MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.Presets.cs`, `Services.Store.cs`, `Services.Capture.cs`, `MonitorPresets.csproj`
- Test: `tests/verify_independent_types_ui.ps1` (part 2: `stubTabLast`, `noPresetType`)

**Interfaces:**
- Consumes: Tasks 1–3 complete; no code references `Preset`/`PresetStore`/`PresetLayout`.
- Produces: tab «Пресеты» is the last `TabItem` in `MainTabs`, after «Настройки»; its content is a stub TextBlock with no data bindings; no `Preset` class/`PresetStore`/`PresetLayout` remain.

- [ ] **Step 1: Write the failing test**

Add checks to `tests/verify_independent_types_ui.ps1`:
- `ui.stubTabLast`: in `MainWindow.xaml`, index of `Header="Пресеты"` (Russian via `U()`) > index of `Header="Настройки"` within `MainTabs`; stub content contains a TextBlock and no `ItemsSource`/`Binding`.
- `ui.noPresetType`: no `class Preset`, `class PresetStore`, `class PresetLayout` in any `Src` file; csproj has no `PresetStore.cs`/`PresetLayout.cs` `<Compile>` entries.
- `ui.tabIndices`: `MainTabs.SelectedIndex == 1` still «Профили» and `== 2` «Схема» (from AGENTS.md), verified by counting TabItems before «Пресеты».

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_ui.ps1'`
Expected: FAIL on `ui.stubTabLast`, `ui.noPresetType`, `ui.tabIndices`.

- [ ] **Step 3: Replace Presets tab with stub and remove Preset type**

In `MainWindow.xaml`, move the «Пресеты» TabItem to the end after «Настройки» and replace its content with a stub TextBlock (Russian «Пресеты больше не используются. Данные можно восстановить вручную.»). Keep all other tab headers and their `SelectedIndex` positions 0..N unchanged for indices 1 and 2. Remove `MainWindow.Presets.cs` logic (replace with empty partial class if needed), delete `PresetStore.cs`/`PresetLayout.cs` files and `Preset` class from `Services.Capture.cs`, and remove their `<Compile>` entries. Fix any remaining references surfaced by build.

- [ ] **Step 4: Run test to verify it passes**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_ui.ps1'`
Expected: all `ui.*` PASS.

- [ ] **Step 5: Commit**

```
git add -A
git commit -m "Independent types: presets removed, stub tab moved after Settings."
```

### Task 5: Compatibility, harnesses, release 0.0.12b

**Files:**
- Modify: `tests/verify_independent_types_compat.ps1` (new), `tests/run_verify_all.ps1`, version files (`build\version.txt`, `.iss`, README, spec, HANDOFF, CHANGELOG, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`)
- Test: `tests/verify_independent_types_compat.ps1`, `tests\run_verify_all.ps1`

**Interfaces:**
- Consumes: Tasks 1–4.
- Produces: release `0.0.12b` with installer `DS_0.0.12b_setup.exe`.

- [ ] **Step 1: Write the failing test**

`tests/verify_independent_types_compat.ps1` checks:
- `compat.legacyFromPreset`: `Src 'Hotkeys.cs'` and `Src 'Events.cs'` still accept `fromPreset` as a literal (comment or code) and treat it as scheme source.
- `compat.noMigration`: no harness or app file copies `*.preset.json` into `schemes\`.
- `compat.bindingsShape`: binding JSON field names unchanged (`scheme`, `icons`, `windows`, `profileMode`, `profile`, `profileScheme`, etc.) in `Hotkeys.cs`/`Events.cs`/`Profiles.cs`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_independent_types_compat.ps1'`
Expected: FAIL on `compat.*`.

- [ ] **Step 3: Implement compatibility and release**

Ensure `fromPreset` literal is preserved with a Russian comment as legacy alias. Register the compat harness in `run_verify_all.ps1`. Bump version everywhere with literal `.Replace()` (never regex): `0.0.11.4b`→`0.0.12b`, `0.0.11.4`→`0.0.12`; write `build\version.txt` (VERSION=0.0.12, SUFFIX=b, DATE=22.11.2026, ASSEMBLY=0.0.12); manually verify `tests\verify_app_version.ps1` L25-27. Add CHANGELOG section. Run `set_version.ps1`, `build_task12.ps1`, `deploy_restart.ps1`, `build_installer.ps1`, rebuild Graph, run `run_verify_all.ps1`. Update HANDOFF SHA256/deploy hash.

- [ ] **Step 4: Run verification**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\run_verify_all.ps1'`
Expected: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `SETUP_NAME=DS_0.0.12b_setup.exe`, `CSHARP_TESTS_FAIL=0`, `BACKUP_V2_FAIL=0`.

- [ ] **Step 5: Commit**

```
git add -A
git commit -m "Independent types: compatibility and release 0.0.12b, installer DS_0.0.12b_setup.exe."
```

### Task 6: GUI verification (after explicit permission)

**Files:** none (verification only)

**Interfaces:** Consumes the released 0.0.12b build.

- [ ] **Step 1: Ask the user for GUI permission** if not already granted for this specific check.
- [ ] **Step 2: Open «Схема» tab**, create a scheme, verify it writes `schemes\*.scheme.json` + `.cfg` and appears in the list.
- [ ] **Step 3: Open «Значки» tab**, verify layouts come from `IconLayoutStore` with no preset dependency.
- [ ] **Step 4: Open «Профили» tab**, create a profile combining scheme/icons/windows, verify card renders.
- [ ] **Step 5: Open «Сценарии» tab**, create a hotkey and an event in profile mode, verify cards appear and event history records the profile name.
- [ ] **Step 6: Verify «Пресеты» tab is last and is a stub**; take a screenshot, show via `tools.browser.preview` with `file:///` link and plain path.
