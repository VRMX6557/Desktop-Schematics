# Profile dialog UX fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans (inline) with superpowers:test-driven-development. Steps use checkbox (`- [ ]`) syntax.

**Goal:** Restore combo affordances and align the compact profile dialog with the approved UX mockup.

**Architecture:** Local XAML/C# changes in `ProfileDialog` only; no global theme edits. Static PowerShell harnesses pin XAML/code signatures. Release follows the project's standard version/build/deploy/graph/commit cycle.

**Tech Stack:** WPF / C# 5 / .NET Framework 4.8; classic MSBuild; ASCII-only PowerShell harnesses.

**Spec:** `docs/superpowers/specs/2026-11-29-profile-dialog-compact-design.md` (section «UX-правки по отзывам 10 субагентов»).

## Global Constraints

- C# 5, AnyCPU, `Prefer32Bit=false`; no C# 6+ syntax.
- `.ps1` only ASCII; Russian strings via `U()` or char codes.
- Do not touch `userdata\`, `app.*.json`, other people's untracked files.
- GUI check only with explicit permission (given: 10 subagents + `impeccable`).
- Version format: minimum three numeric components; next version `0.0.17.19b`.
- Harness success: all `*_FAIL=0`; aggregate has two known failures from foreign userdata changes, do not fix them.

## Review Focus

- Closed `SchemeList` shows a chevron and a dim category label; selecting a real scheme restores normal foreground. Test: harness asserts chevron overlay, `FgDim`/`Fg` assignment, `SelectionChanged` handler.
- All three combos keep equal `Width=124` and fixed 12 px gaps; name field/buttons right edges align. Test: harness asserts `NameBox Width=350`, fixed columns, combo widths.
- `ОК` is visibly accented without changing global theme; `Отмена` unchanged. Test: harness asserts `AccentButton` style and its use on `OkButton`.
- Toggle tooltips remain and no visible captions are added. Test: harness asserts ToolTip text and absence of caption controls.
- Edit-mode preselection still works after foreground updates. Test: C# harness asserts `Fill` sets selection before foreground update.

---

### Task 1: RED harnesses

**Files:**
- Modify: `tests/verify_profile_dialog_compact.ps1`
- Modify: `tests/verify_profile_dialog_icon_toggles.ps1`

- [ ] **Step 1: Update harness assertions to the approved UX values**

In `verify_profile_dialog_compact.ps1`: expect `NameBox Width="350"`, fixed columns `196/124/124`, `ComboBox Width="124"`, `box.Foreground` update and `SelectionChanged` handler, `AccentButton` style applied to `OkButton`, chevron overlay path.
In `verify_profile_dialog_icon_toggles.ps1`: replace `Width="110"` with `Width="124"`, keep toggle/button checks, add ToolTip-preserved checks.

- [ ] **Step 2: Run both harnesses and verify RED**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_profile_dialog_compact.ps1'` and same for icon toggles.
Expected: FAIL only on the new assertions.

### Task 2: GREEN XAML layout

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml`

- [ ] **Step 1: Apply approved layout**

Change `NameBox` to `Width=350`; Row2 columns to fixed `196/124/124` with 12 px margins; all three `ComboBox` to `Width=124`; add chevron overlay `Path` to `SchemeList`; add `AccentButton` style and apply to `OkButton`. Keep ToolTips and `ОК` caption.

- [ ] **Step 2: Run harnesses**

Expected: layout checks pass; code checks still fail until Task 3.

### Task 3: GREEN code-behind

**Files:**
- Modify: `Desktop Schematics\ProfileDialog.xaml.cs`

- [ ] **Step 1: Update category foreground**

Add `static void UpdateCategoryForeground(ComboBox box)` using `FgDim`/`Fg`; call it at end of `Fill` and from `SelectionChanged` handler attached in `Fill`.

- [ ] **Step 2: Run harnesses**

Expected: all checks in both harnesses PASS.

### Task 4: Verification and release

- [ ] **Step 1: Build**

Run `build\build_task12.ps1`; expect `MSBUILD_EXIT=0`.

- [ ] **Step 2: Bump version to 0.0.17.19b**

Replace `0.0.17.16` → `0.0.17.19` in the 11 known files; run `build\set_version.ps1`.

- [ ] **Step 3: Deploy, installer, graph, full suite**

Deploy → installer → graph rebuild → `tests\run_verify_all.ps1`. Expect our checks green; only known foreign userdata failures remain.

- [ ] **Step 4: GUI check with 10 subagents**

With `impeccable`, capture dialog screenshot and dispatch 10 subagents; collect results, no code changes from deferred minors.

- [ ] **Step 5: Commit**

Commit only own files, never `userdata\` or foreign untracked artifacts.
