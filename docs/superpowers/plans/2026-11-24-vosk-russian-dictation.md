# Vosk Russian Dictation Implementation Plan

**For agentic workers:** REQUIRED SUB-SKILL: Use `superpowers:executing-plans` (inline mode confirmed by project rules). Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Диктант в кнопках микрофона диалога события распознаёт русскую речь через офлайн Vosk, выбирая движок по языку интерфейса приложения.

**Architecture:** `CapturePhrase()` в `Services.Voice.cs` выбирает `AppSettings.EffectiveLang == "ru"` → Vosk (`vosk-model-small-ru-0.22`), иначе System.Speech/en-US. Аудио `WaveInStream` (16000 Гц, 16 бит, моно) напрямую подаётся в `Recognizer.AcceptWaveForm`; финал — `FinalResult()`. Жизненный цикл Vosk-движка встраивается в существующие `FinishDictation()`/`CompleteDictation()`/таймер 4 сек. Нативная `libvosk.dll`, C#-обёртка и папка модели поставляются рядом с exe.

**Tech Stack:** C# 5 / .NET Framework 4.8 / AnyCPU / Prefer32Bit=false, классический MSBuild-проект; Vosk 0.3.45 (win64, P/Invoke), модель `vosk-model-small-ru-0.22`.

**Spec:** `docs/superpowers/specs/2026-11-24-vosk-russian-dictation-design.md` (одобрен @168@, уточнён @172@).

## Global Constraints

- Ответы и UI — только на русском; логи — на русском.
- Публикация CLOSED: приватный репозиторий, тег; не трогать `publish_public.ps1`, `gh release`, публичный remote.
- Режим inline, TDD RED→GREEN, без подагентов.
- `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json` — не трогать.
- C# 5 (без синтаксиса C# 6+), AnyCPU, `Prefer32Bit=false`, классический csproj.
- `.ps1` — только ASCII, без `Format-Table`; русские строки через `U()`; tools-gate блокирует подстроку `format`.
- Успех сборки: `MSBUILD_EXIT=0` (допустимы MSB3644/MSB3270/CS0414).
- Успех проверок: `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, все `*_FAIL=0`.
- Версия: 0.0.14.3b (`VERSION=0.0.14.3`, `SUFFIX=b`, `ASSEMBLY=0.0.14.3`).
- Установщик: `DS_0.0.14.3b_setup.exe`.
- Деплой только после `HARNESS_FAIL=0` и `MSBUILD_EXIT=0`; успех = `hash match: True`.
- Штамп `graphify-out\graph_source_hash.txt` записать ПОСЛЕДНИМ, после всех правок .md/.cs/.txt и версии.
- Служебные файлы графа удалять через `[System.IO.File]::Delete` / `[System.IO.Directory]::Delete`.

## Review Focus

- Переключение языка интерфейса на английский → диктант идёт через System.Speech, не Vosk (тест `voiceDictation.engineByAppLanguage`).
- Отсутствие `libvosk.dll` или папки модели → fallback на System.Speech без падения (тест `voiceDictation.voskFallback`).
- Повторное нажатие кнопки во время записи → корректная остановка Vosk без зависания (тесты `voiceMic.stopRecording`, `voiceMic.completeDictation` остаются зелёными).
- Первый диктант после запуска → ленивая загрузка модели, static cache, повторный вызов не перезагружает модель (тест `voiceDictation.modelCached`).
- Установка на другой машине → установщик содержит DLL и модель, путиRelative к exe (тест `verify_installer.ps1`).

---

### Task 1: Vosk P/Invoke-обёртка и нативная библиотека

**Files:**
- Create: `Desktop Schematics\Vosk.cs`
- Create: `Desktop Schematics\libvosk.dll` (из `vosk-win64-0.3.45.zip`)
- Modify: `Desktop Schematics\MonitorPresets.csproj`
- Test: `tests\verify_voice_mic_buttons.ps1`

**Interfaces:**
- Consumes: P/Invoke API `Vosk.Model(string path)`, `Vosk.Recognizer(Model model, float sampleRate)`, `Recognizer.SetWords(bool)`, `Recognizer.AcceptWaveForm(byte[] data, int len)`, `Recognizer.Result()`, `Recognizer.FinalResult()`, `Recognizer.Reset()`, `Recognizer.PartialResult()`; результат — `Vosk.ResultText` с полями `text`, `conf` (deserialize через `JavaScriptSerializer`).
- Produces: типы `Vosk.Model`, `Vosk.Recognizer`, `Vosk.ResultText` для Task 3 и Task 4.

- [ ] **Step 1: Write the failing test** — в `tests\verify_voice_mic_buttons.ps1` добавить `Check ($code.Contains('class Vosk')...)`, `Check ($code.Contains('DllImport("libvosk")'))`, `Check ($code.Contains('AcceptWaveForm'))`, `Check ($csproj.Contains('Vosk.cs'))`, `Check (Test-Path 'Desktop Schematics\libvosk.dll')`.
- [ ] **Step 2: Run test to verify it fails** — `powershell.exe -NoProfile -ExecutionPolicy Bypass -File 'tests\verify_voice_mic_buttons.ps1'` → FAIL новых проверок.
- [ ] **Step 3: Implement** — скачать `vosk-win64-0.3.45.zip` с GitHub Releases `alphacep/vosk-api`, извлечь `libvosk.dll` в `Desktop Schematics\`; добавить `Vosk.cs` — минимальную P/Invoke-обёртку из `alphacep/vosk-api/csharp/nuget/Vosk.cs` (без NuGet); добавить `<Compile Include="Vosk.cs" />` в csproj.
- [ ] **Step 4: Run test to verify it passes** — тот же харнес → всеChecks PASS, `HARNESS_FAIL=0`.
- [ ] **Step 5: Commit** — `git add Desktop Schematics/Vosk.cs Desktop Schematics/libvosk.dll Desktop Schematics/MonitorPresets.csproj tests/verify_voice_mic_buttons.ps1`.

### Task 2: Модель рядом с exe и в установщике

**Files:**
- Create: `Desktop Schematics\model\vosk-model-small-ru-0.22\...` (содержимое распакованной модели)
- Modify: `installer\DesktopSchematics.iss`
- Modify: `build\build_task12.ps1`
- Test: `tests\verify_installer.ps1`, `tests\verify_voice_mic_buttons.ps1`

**Interfaces:**
- Consumes: `%TEMP%\opencode\vosk\vosk-model-small-ru-0.22\` (уже распакована, SHA256 архива `961d5ff98a17f4aa6de69864d0aa71fa5bac682301d2b5d17a3f24c5c99a46d4`).
- Produces: путь модели `Path.Combine(Tools.Root, "model", "vosk-model-small-ru-0.22")` для Task 3.

- [ ] **Step 1: Write the failing test** — в `verify_voice_mic_buttons.ps1` добавить проверки существования `Desktop Schematics\model\vosk-model-small-ru-0.22\conf\model.conf` и упоминания `vosk-model-small-ru-0.22` в `.iss`; в `verify_installer.ps1` — ожидание папки модели в секции `Files`.
- [ ] **Step 2: Run test to verify it fails** — FAIL.
- [ ] **Step 3: Implement** — скопировать папку модели в `Desktop Schematics\model\`; обновить `.iss` (добавить `Source: "...\model\vosk-model-small-ru-0.22\*"; DestDir: "{app}\model\vosk-model-small-ru-0.22"; Flags: ignoreversion recursesubdirs createallsubdirs` и `libvosk.dll` в `{app}`); обновить `build_task12.ps1`, чтобы копировал модель и DLL в `bin\`.
- [ ] **Step 4: Run test to verify it passes** — FAIL=0.
- [ ] **Step 5: Commit** — только исходники и конфиги (модель ~46 МБ коммитить как обычный файл; бинарники третьих лиц в приватный репозиторий допустимы).

### Task 3: Выбор движка по языку приложения

**Files:**
- Modify: `Desktop Schematics\Services.Voice.cs` (`CapturePhrase`, строка ~183)
- Modify: `tests\UnitTests\Program.cs`
- Test: `tests\verify_csharp_unit.ps1`, `tests\verify_voice_mic_buttons.ps1`

**Interfaces:**
- Consumes: `AppSettings.EffectiveLang` (`Settings.cs:105–116`), `Vosk.Model`, `Vosk.Recognizer`.
- Produces: `bool IsRussianDictation { get; }` (public static) — истинно при `AppSettings.EffectiveLang == "ru"`; лог `voice dictation engine: vosk ru-RU` / `voice dictation engine: system en-US`.

- [ ] **Step 1: Write the failing test** — в `UnitTests/Program.cs` добавить тест `voiceDictation.engineByAppLanguage`: `IsRussianDictation` соответствует `AppSettings.EffectiveLang == "ru"`; в харнесе — проверки на `AppSettings.EffectiveLang` и строки логов.
- [ ] **Step 2: Run test to verify it fails** — RED.
- [ ] **Step 3: Implement** — добавить `public static bool IsRussianDictation { get { return AppSettings.EffectiveLang == "ru"; } }`; в `CapturePhrase()` Branch: если `IsRussianDictation` и Vosk доступен → `IsVoskDictation = true`, иначе System.Speech как сейчас; логировать выбор. Поле `VoiceSettings.language` оставить в JSON, но не использовать для выбора.
- [ ] **Step 4: Run test to verify it passes** — `CSHARP_TESTS_FAIL=0`,Checks PASS.
- [ ] **Step 5: Commit**.

### Task 4: Vosk-распознавание и жизненный цикл

**Files:**
- Modify: `Desktop Schematics\Services.Voice.cs` (`WaveInStream`, `FinishDictation`, `CompleteDictation`, `CapturePhrase`)
- Test: `tests\verify_voice_mic_buttons.ps1`, `tests\verify_csharp_unit.ps1`

**Interfaces:**
- Consumes: `Vosk.Recognizer.AcceptWaveForm`, `FinalResult()`, `Reset()`; `dictationInput` (WaveInStream); `NormalizeDictationText(string)`.
- Produces: `VoskDictationEngine` — внутренний класс с методами `Start()`, `Feed(byte[] chunk)`, `Finish()` returning string; статический кэш модели `static Vosk.Model voskModel` с ленивой загрузкой.

- [ ] **Step 1: Write the failing test** — харнес-проверки: `Check ($voice.Contains('voskEngine.Feed('))`, `Check ($voice.Contains('FinalResult()'))`, `Check ($voice.Contains('static Vosk.Model voskModel'))`, `Check ($voice.Contains('voskEngine.Finish()'))`; сохранить зелёными существующие `voiceMic.stopRecording/completeDictation/finishGuard`.
- [ ] **Step 2: Run test to verify it fails** — RED.
- [ ] **Step 3: Implement** — добавить `VoskDictationEngine` с ленивой загрузкой модели (`Path.Combine(Tools.Root, "model", "vosk-model-small-ru-0.22")`), `Feed` передаёт чанки 16-бит/ mono в `AcceptWaveForm`; `Finish()` вызывает `FinalResult()`, парсит `ResultText.text`, нормализует и возвращает; в `FinishDictation()` при `IsVoskDictation` вызывать ` voskEngine.Finish()` → `onResult`, затем обычная очистка; `StopRecording()` остаётся как EOF-сигнал; при отсутствии DLL/модели — fallback на System.Speech с логом `voice vosk unavailable: ...`.
- [ ] **Step 4: Run test to verify it passes** —Checks PASS, unit FAIL=0.
- [ ] **Step 5: Commit**.

### Task 5: Сборка, установщик, проверки, релиз 0.0.14.3b (CLOSED)

**Files:**
- Modify: `build\version.txt`, `installer\DesktopSchematics.iss`, `README_DesktopSchematics.txt`, `docs\superpowers\specs\2026-11-21-data-policy-and-release.md`, `tests\verify_app_version.ps1`, `tests\verify_installer.ps1`
- Test: `tests\run_verify_all.ps1`, `tests\verify_presets_unchanged.ps1`

**Interfaces:**
- Consumes: все предыдущие задачи.
- Produces: `DS_0.0.14.3b_setup.exe`, задеплоенный exe, тег CLOSED.

- [ ] **Step 1: Write the failing test** — обновить ожидания версии в `verify_app_version.ps1`/`verify_installer.ps1` на `0.0.14.3b` → RED.
- [ ] **Step 2: Run test to verify it fails** — RED.
- [ ] **Step 3: Implement** — `build\version.txt` → `build\set_version.ps1` → `.iss`, README, spec, ожидания verify; собрать exe и установщик; прогнать `build\build_task12.ps1`, `tests\verify_csharp_unit.ps1`, `tests\verify_voice_mic_buttons.ps1`, `tests\run_verify_all.ps1`, `tests\verify_presets_unchanged.ps1`; задеплоить `build\deploy_restart.ps1` (hash match True); попросить пользователя проверить русский диктант в UI.
- [ ] **Step 4: Run test to verify it passes** — `HARNESS_FAIL=0`, `FILES=13`, `PRESETS_IDENTICAL=True`, `MSBUILD_EXIT=0`.
- [ ] **Step 5: Commit и тег** — записать штамп графа ПОСЛЕДНИМ (`graphify-out\graph_source_hash.txt`), коммит, тег `v0.0.14.3b` в приватном репозитории.
