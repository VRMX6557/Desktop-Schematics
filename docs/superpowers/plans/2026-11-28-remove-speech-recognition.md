# Удаление распознавания речи Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Fully remove speech recognition (Vosk dictation, system dictation, background voice commands, voice UI, `Voice` event type, Speech/Vosk dependencies and model resources) without touching user data files.

**Architecture:** Remove the `Voice` type at the event-model boundary and filter legacy voice rules on load; remove all voice UI/code-behind and service integrations; delete `Services.Voice.cs`, `EventTriggers.Voice.cs`, `Voice.cs`, Vosk wrappers, Speech references and model/native-DLL content from the project and installer; realign harnesses and verify with a single removal harness plus the existing suite.

**Tech Stack:** WPF / C# 5 / classic MSBuild (.NET Framework 4.8), PowerShell harnesses (`tests\verify_*.ps1`), Inno Setup installer.

**Spec:** `docs/superpowers/specs/2026-11-28-remove-speech-recognition-design.md`

## Global Constraints

- C# 5 only (no C# 6+ syntax); AnyCPU, `Prefer32Bit=false`; classic `MonitorPresets.csproj`.
- `.ps1` files: ASCII only, no `Format-Table`, Russian strings via `U()`; tools-gate blocks `Remove-Item -Recurse` and literal `format` — delete via `[System.IO.File]::Delete`.
- Do not modify `userdata\`, `app.settings.json`, `app.events.json`, `app.voice.json`, `presets.settings.json`; legacy voice events are ignored at load, not rewritten.
- Do not change appearance of non-voice controls; remove voice controls consistently in XAML and code-behind.
- GUI verification only with separate user permission and `impeccable`.
- Version, installer, deploy, graph and commit only after full verification and explicit approval.

## Review Focus

- Legacy `app.events.json` contains `"type":"voice"` → load succeeds, rule ignored, file not rewritten.
- Settings screen still has no `VoiceAllowRecording`/`VoiceDeviceCombo`; EventDialog still has no `VoicePanel`/mic buttons.
- `MonitorPresets.csproj` has no `System.Speech`, `Microsoft.Speech`, Vosk compile items or model/native-DLL content; the app builds.
- Installer has no `model\vosk-model-small-ru-0.22` source line.
- `run_verify_all.ps1` has no voice harness entries and no remaining expectations of `"voice"` in type lists.

---

### Task 1: Event model without `Voice` + safe legacy load

**Files:**
- Modify: `Desktop Schematics\Events.cs:27-29,52-53,211,372,490-495,690` and load method around `242-286`
- Modify: `Desktop Schematics\EventTriggers.cs:17`
- Test: `tests\verify_no_speech_recognition.ps1` (new)

**Interfaces:**
- Consumes: none.
- Produces: `EventBinding.Types` = six types; `EventStore.Load()` filters `"voice"` rules with `Log.Write`; no voice fields in `EventBinding`.

- [ ] **Step 1: Write the failing test**

Create ASCII-only harness `tests\verify_no_speech_recognition.ps1` using `Verify-Lib.ps1`, `$fail=0`, `Check`, `Finalize`. Add checks: `Src 'Events.cs'` does not contain `public string voiceMode`, `public string wakeWord`, `case "voice":`, and `Types` array equals six types without `"voice"`; `Src 'Events.cs'` contains a load-time filter `b.type == "voice"` together with `Log.Write`; `Src 'EventTriggers.cs'` does not contain `case "voice":`.

- [ ] **Step 2: Run test to verify it fails**

Run: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_no_speech_recognition.ps1'`
Expected: FAIL on the new checks, exit 1.

- [ ] **Step 3: Implement the model change**

In `Events.cs`: remove `voiceMode`/`wakeWord` properties and their constructor defaults; remove `"voice"` from `Types`; remove `case "voice"` from type-name and validation switches; remove the `FindVoiceRules`/`NotifyVoice`/`OnVoiceCommand` block and subscription/unsubscription (lines ~659-682, 552, 714); in `EventStore.Load()` skip rules with `b.type == "voice"` and log `events legacy voice rule ignored`. In `EventTriggers.cs` remove `case "voice": return VoiceTrigger.IsTrue(b);`.

- [ ] **Step 4: Run test to verify it passes**

Run: same harness. Expected: all Task 1 checks PASS.

- [ ] **Step 5: Commit**

Do not commit yet; commits are made at release per project rules.

### Task 2: Remove voice UI and service/app integration

**Files:**
- Modify: `Desktop Schematics\EventDialog.xaml:134-173`, `EventDialog.xaml.cs:128-131,226-241,299-300,404,416,447,500,615`
- Modify: `Desktop Schematics\MainWindow.xaml:714-717`, `MainWindow.xaml.cs:56-59,111-122`
- Modify: `Desktop Schematics\MainWindow.Settings.cs:60-70,157-170,183-184,207-208,238-246`
- Modify: `Desktop Schematics\App.xaml.cs:269-270,300`
- Modify: `Desktop Schematics\Settings.cs:643` (localization `Голосовая команда`)

**Interfaces:**
- Consumes: Task 1 (`Voice` type gone).
- Produces: no voice controls/fields/handlers in UI; no `VoiceTriggerService` references in app code.

- [ ] **Step 1: Extend the failing test**

Add to `tests\verify_no_speech_recognition.ps1`: `EventDialog.xaml` does not contain `VoicePanel`, `VoiceModeCombo`, `WakeWordBox`, `WakeWordMicButton`, `CommandBox`, `CommandMicButton`; `EventDialog.xaml.cs` does not contain `VoiceTriggerService` or `WakeWord`; `MainWindow.xaml` does not contain `VoiceAllowRecording`/`VoiceDeviceCombo`; `App.xaml.cs` does not contain `VoiceTriggerService`; `Settings.cs` does not contain `Голосовая команда`.

- [ ] **Step 2: Run test to verify it fails**

Run: same harness. Expected: new checks FAIL.

- [ ] **Step 3: Implement UI removal**

Delete the voice StackPanel/controls from `EventDialog.xaml`; remove all voice handlers, choices, visibility updates and `b.voiceMode` assignment from code-behind. Remove voice setting controls from `MainWindow.xaml`; remove voice fields/load/save/apply code from `MainWindow.xaml.cs` and `MainWindow.Settings.cs`. Remove voice start/stop/apply calls from `App.xaml.cs`. Remove the `Голосовая команда` localization entry.

- [ ] **Step 4: Run test and build**

Run harness (all checks PASS), then `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'build\build_task12.ps1'`. Expected: `MSBUILD_EXIT=0`.

### Task 3: Delete voice service, Vosk wrappers, dependencies and resources

**Files:**
- Delete: `Desktop Schematics\Services.Voice.cs`, `Desktop Schematics\EventTriggers.Voice.cs`, `Desktop Schematics\Voice.cs`, `Desktop Schematics\Vosk\*.cs`, `Desktop Schematics\model\vosk-model-small-ru-0.22\**`
- Modify: `Desktop Schematics\MonitorPresets.csproj:29,36-38,135,137,145,156-160,164-168`
- Modify: `installer\DesktopSchematics.iss:42,47`

**Interfaces:**
- Consumes: Task 2 (no code references remain).
- Produces: no Speech/Vosk compile items, references, content or installer model line.

- [ ] **Step 1: Extend the failing test**

Add checks: `Src 'MonitorPresets.csproj'` does not contain `System.Speech`, `Microsoft.Speech`, `Services.Voice.cs`, `Voice.cs`, `EventTriggers.Voice.cs`, `Vosk\`, `libvosk.dll`, `model\**\*`; `ReadText 'installer\DesktopSchematics.iss'` does not contain `vosk-model-small-ru-0.22`; files `Services.Voice.cs`, `Voice.cs`, `EventTriggers.Voice.cs` do not exist.

- [ ] **Step 2: Run test to verify it fails**

Run: same harness. Expected: new checks FAIL.

- [ ] **Step 3: Delete files and references**

Delete the listed source files, Vosk wrapper directory and model directory via `[System.IO.File]::Delete` (enumerate first; never `Remove-Item -Recurse`). Remove the corresponding `<Reference>`, `<Compile>` and `<Content>` lines from `MonitorPresets.csproj`; remove the Vosk comment and `Source:` line from `.iss`.

- [ ] **Step 4: Run test and build**

Run harness (all checks PASS), then `build\build_task12.ps1`. Expected: `MSBUILD_EXIT=0`.

### Task 4: Realign harnesses and full verification

**Files:**
- Modify: `tests\run_verify_all.ps1:9-14` (remove six voice harness names)
- Delete: `tests\verify_voice_model.ps1`, `verify_voice_service.ps1`, `verify_voice_ui.ps1`, `verify_voice_mic_buttons.ps1`, `verify_voice_integration.ps1`, `verify_voice_commands_fix.ps1`
- Modify: `tests\verify_events_model.ps1:17`, `tests\verify_new_triggers_model.ps1:59,80`, `tests\verify_no_old_triggers.ps1:37`, `tests\verify_triggers_dispatch.ps1:36-37,55,70,72,74,81-83`, `tests\verify_backup_v2.ps1:51`, `tests\verify_backup_package.ps1:44`, `tests\verify_public_publish.ps1:57`, `tests\verify_no_user_data_in_git.ps1:19,59`

**Interfaces:**
- Consumes: Tasks 1–3.
- Produces: `run_verify_all.ps1` green with no voice expectations.

- [ ] **Step 1: Extend the failing test**

Add checks: `run_verify_all.ps1` contains no `verify_voice_...` entry; none of the listed harnesses contains `"voice"` or `Voice` in type lists/compile lists/reference lists, except `verify_no_user_data_in_git.ps1` which may keep `app.voice.json` as a forbidden data-file name (legacy safety).

- [ ] **Step 2: Run test to verify it fails**

Run: same harness. Expected: new checks FAIL.

- [ ] **Step 3: Update harnesses**

Remove the six voice harness entries from the aggregator and delete those files via `[System.IO.File]::Delete`. Change six-type expectations in the other harnesses; remove `EventTriggers.Voice.cs`, `Voice.cs`, `Services.Voice.cs`, Vosk files, `System.Speech`/`Microsoft.Speech` from expected lists; keep `app.voice.json` only in the "must not be committed" list.

- [ ] **Step 4: Verify**

Run `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_no_speech_recognition.ps1'` (all PASS), then `tests\run_verify_all.ps1`. Expected: `HARNESS_FAIL=0`, `EXIT=0` (or only documented pre-existing userdata FAIL).

### Task 5: Release steps (blocked until explicit approval)

**Files:** `build\version.txt`, `AssemblyInfo.cs`, README, spec `2026-11-21-data-policy-and-release.md`, `installer\DesktopSchematics.iss`, version harnesses, `graphify-out\`.

- [ ] **Step 1:** After user approval, increment version (small change → fourth component, e.g. `0.0.16.7b`) via `build\set_version.ps1` and update manual version strings.
- [ ] **Step 2:** Build exe and installer, deploy with `build\deploy_restart.ps1` (`hash match: True`).
- [ ] **Step 3:** Rebuild graph, record source hash last, remove hidden service files via `[System.IO.File]::Delete`, rerun `run_verify_all.ps1` → `HARNESS_FAIL=0`.
- [ ] **Step 4:** Commit only relevant files (no userdata, `app.*.json`, events/hotkeys, archives, prototypes).

## Self-review

- Spec coverage: every "what is removed" bullet maps to Tasks 1–4; legacy events, compatibility and constraints are covered.
- Type consistency: all tasks use `EventBinding.Types` (six), `EventStore.Load()` filter, and the single removal harness name `tests\verify_no_speech_recognition.ps1`.
- RED→GREEN: each task extends the same harness before implementation; build gates after Tasks 2 and 3.
- Version/release intentionally deferred to Task 5 pending approval.
