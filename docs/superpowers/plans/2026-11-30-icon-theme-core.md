# Icon Theme Core Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline execution chosen by the user). Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Apply editable, ID-based themes to every desktop `.lnk`, with an immutable built-in “По умолчанию” theme that restores original icons.

**Architecture:** A JSON store holds themes and original icon locations; a thin COM layer reads/writes `IShellLinkW` icon locations; an art service extracts and tints the original icon; a WPF partial wires the approved “Тема” subtab. Existing shortcut/preset data formats are unchanged.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8, classic MSBuild, System.Drawing + IShellLinkW COM, PowerShell verification harnesses.

**Spec:** `docs/superpowers/specs/2026-11-30-icon-theme-core-design.md`

## Global Constraints

- Responses and UI only in Russian; logs/file names may stay Russian.
- C# 5, AnyCPU, `Prefer32Bit=false`; classic MSBuild, no C# 6+ syntax.
- `.ps1` files ASCII only; Russian strings through `U()`. No `Format-Table`.
- Never touch `userdata\`, `app.settings.json`, `app.events.json`, `app.shortcuts.json` directly; use `Tools.*` API.
- Do not press the Settings “Применить” button during checks.
- GUI verification only with explicit permission; the user gave `Давай попробуем, потом GUI` and `GUI разрешаю` — run GUI only after deployment, then restore desktop icons to default.
- New service files must be registered in `MonitorPresets.csproj`.

## Review Focus

- Built-in theme cannot be renamed, duplicated, deleted, or edited — Test: `store.defaultImmutable`.
- Original icon location is saved once and reused on restore — Test: `apply.rememberOnce`.
- Tint preserves alpha/shape instead of replacing the icon with a category glyph — Test: `runtime.tintPreservesAlpha`.
- Applying to all `.lnk` does not skip shortcuts without an explicit IconLocation — Test: `apply.emptyLocationFallback`.
- Removing the active theme switches back to default and does not leave `.lnk` pointing at a deleted cache file — Test: `store.removeActive`.

---

### Task 1: Theme store and model

**Files:**
- Create: `Desktop Schematics\Services.IconThemes.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_icon_themes.ps1`

**Interfaces:**
- Consumes: `Tools.Root`, `Tools.SafeName`, `Tools.WriteTextAtomic`, `Log.Write`.
- Produces: `IconThemeEntry`, `IconThemeState`, `IconOriginalRecord`, `IconThemeStore` with `Load()`, `Save(IconThemeState)`, `EnsureDefault`, `Add`, `Duplicate`, `Rename`, `Remove`, `Find`, `SetActive`, `SetAskOnCreate`, constants `DefaultId`, `DefaultName`, `StorePath`, `OriginalsPath`.

- [ ] **Step 1: Write failing tests** for store classes, public fields, `app.icon_themes.json`, `app.icon_theme_originals.json`, default entry first with `BuiltIn=true`, and all store methods. Add checks `store.*` to `tests/verify_icon_themes.ps1`.
- [ ] **Step 2: Run harness, verify RED** — expected failures exactly in `store.*`.
- [ ] **Step 3: Implement `Services.IconThemes.cs`** in C# 5 with `JavaScriptSerializer`, atomic writes and defensive load; register compile entry in csproj.
- [ ] **Step 4: Run harness, verify GREEN**, then `build\build_task12.ps1` → `MSBUILD_EXIT=0`.
- [ ] **Step 5: Commit** `feat: add icon theme storage`.

### Task 2: Icon extraction, tint and COM icon location

**Files:**
- Modify: `Desktop Schematics\Services.ShortcutIcons.cs`, `Desktop Schematics\Services.ShortcutLink.cs`
- Create: `Desktop Schematics\Services.IconThemeArt.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_icon_themes.ps1`, `tests\verify_icon_theme_runtime.ps1`

**Interfaces:**
- Consumes: `IconThemeEntry`.
- Produces: `ShortcutIcons.WriteIco(Bitmap, string)` public; `ShortcutLink.GetIconLocation(string, out string, out int)` and `SetIconLocation(string, string, int)`; `IconThemeArt.SplitIconLocation`, `Extract`, `Tint`, `CachePath`.

- [ ] **Step 1: Write failing tests** `art.*`, `com.*` and runtime `runtime.*` (real `Tint` on a synthetic bitmap preserves nonzero alpha and changes color; `WriteIco` writes a 22-byte ICONDIR header).
- [ ] **Step 2: Run harnesses, verify RED**.
- [ ] **Step 3: Implement extraction via `ExtractIconEx`, tint via `System.Drawing` with alpha/luminance preservation, rounded-corner mask, background/transparency blend, and cache hash path; add COM read/write methods using `IPersistFile.Load/Save`.**
- [ ] **Step 4: Run harnesses GREEN and MSBuild**.
- [ ] **Step 5: Commit** `feat: render and apply themed shortcut icons`.

### Task 3: Apply and restore service

**Files:**
- Create: `Desktop Schematics\Services.IconThemeService.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_icon_themes.ps1`

**Interfaces:**
- Consumes: `IconThemeStore`, `IconThemeArt`, `ShortcutIcons`, `ShortcutLink`.
- Produces: `IconThemeService.DesktopLinks()`, `ApplyAll()`, `RestoreAll()`, `ApplyTo(string linkPath)`, `Restore(string linkPath)`, `ActiveTheme()`, `ApplyNewShortcut(ShortcutEntry entry, string linkPath)`.

- [ ] **Step 1: Write failing tests** `apply.*` including the five Review Focus cases.
- [ ] **Step 2: Run harness, verify RED**.
- [ ] **Step 3: Implement service** that enumerates `*.lnk` in `ShortcutLink.DesktopDirectory`, remembers original icon locations, skips built-in theme generation, restores from `IconOriginalRecord`, and never writes into `userdata\`.
- [ ] **Step 4: Run harness GREEN and MSBuild**.
- [ ] **Step 5: Commit** `feat: apply icon themes to all desktop shortcuts`.

### Task 4: Theme subtab UI and creation prompt

**Files:**
- Modify: `Desktop Schematics\MainWindow.xaml`, `Desktop Schematics\Settings.cs`, `Desktop Schematics\MainWindow.Shortcuts.cs`
- Create: `Desktop Schematics\MainWindow.IconThemes.cs`
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_icon_themes.ps1`

**Interfaces:**
- Consumes: `IconThemeService`, `IconThemeStore`, `IconThemeEntry`, `Loc.T`, `ThemedMessageBox`, `ShortcutLink.FileName`.
- Produces: `RefreshIconThemes`, `SelectedIconTheme`, handlers `BtnIconThemeNew_Click`, `IconThemeEdit_Click`, `IconThemeDuplicate_Click`, `IconThemeDelete_Click`, `BtnThemeApply_Click`, `BtnThemeRestore_Click`, `ThemeAskNew_Changed`, `ThemeField_Changed`.

- [ ] **Step 1: Write failing tests** `ui.*` and `loc.*` for the card list, context menu, Create button under the list, preview panel, all template fields, apply/restore buttons, disabled built-in theme, and localization keys.
- [ ] **Step 2: Run harness, verify RED**.
- [ ] **Step 3: Replace the placeholder in the “Тема” subtab with the approved v5 layout; add the partial handlers and localization; hook `CreateShortcut` to `ApplyNewShortcut`.**
- [ ] **Step 4: Run harness GREEN and MSBuild**.
- [ ] **Step 5: Commit** `feat: add icon theme editor to the icons tab`.

### Task 5: Release and GUI verification

**Files:** version files, `CHANGELOG.md`, README, installer script, release spec, ROADMAP, version harnesses, graph outputs.

- [ ] **Step 1: Run full `tests\run_verify_all.ps1`**; only known external reds allowed.
- [ ] **Step 2: Bump version to `0.0.22b` (`ASSEMBLY=0.0.22`)** in all current version locations; update CHANGELOG, README, `.iss`, release spec, ROADMAP, `verify_app_version`, `verify_installer`, `verify_independent_types_compat`.
- [ ] **Step 3: `build\set_version.ps1`, `build\build_task12.ps1`, `build\deploy_restart.ps1`, `build\build_installer.ps1`**; expect `MSBUILD_EXIT=0`, `hash match: True`, `DS_0.0.22b_setup.exe`.
- [ ] **Step 4: Rebuild graph**, clean service files, rerun full aggregator.
- [ ] **Step 5: GUI verification under the already granted permission**: open “Значки” → “Тема”, verify default card, create/edit/apply/restore on test `.lnk`, then restore all desktop icons to default and remove test artifacts. Report honestly what AX did not expose.
- [ ] **Step 6: Commit** `release: 0.0.22b and icon themes`.
