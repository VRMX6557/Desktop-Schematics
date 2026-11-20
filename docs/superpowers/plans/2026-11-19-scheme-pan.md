# Панорамирование схемы перетаскиванием по пустому полю

> **For agentic workers:** REQUIRED SUB-SKILL: superpowers:executing-plans (native). Steps use `- [ ]`.

**Goal:** Позволить двигать editable-схему мониторов, перетаскивая мышью по пустому месту `SchemeCanvas`, не меняя координаты самих мониторов.

**Architecture:** Добавить смещение просмотра `schemePanX/Y`, прибавляемое к экранным координатам каждого `Border` в `RenderScheme`. Пустое поле `SchemeCanvas` получает обработчики левой кнопки и отслеживает дельту; перетаскивание мониторов остаётся на своих обработчиках (они гасят событие через `e.Handled`). Сдвиг живёт поверх масштаба и не затрагивает `EditableMonitor.X/Y`.

**Tech Stack:** C# 5 / WPF / .NET Framework 4.8, классический MSBuild, AnyCPU.

**Spec:** одобренный в чате дизайн (сообщение перед «Согласен»).

## Global Constraints
- Ответы пользователю — только на русском; код/комментарии на русском.
- .ps1-скрипты только ASCII; не использовать Format-Table.
- Не удалять/перезаписывать `presets\`; не подписывать скриншоты; тесты не применяют пресеты к мониторам.
- Не менять `app.settings.json` (реальные привязки пользователя).
- Сборка: `MSBuild.exe MonitorPresets.csproj /p:Configuration=Debug /p:Platform=AnyCPU`; деплой через `deploy_restart.ps1`.

## Review Focus
- Клик по монитору НЕ должен запускать панорамирование (событие гасится обработчиком монитора) — тест: `menu/handler` разделины, OriginalSource-проверка присутствует.
- Сдвиг сохраняется при колесе мыши и «Обновить», но сбрасывается «Сбросить».
- Потеря захвата мыши (alt-tab) корректно завершает панорамирование.
- Курсор: `Hand` на пустом поле, `ScrollAll` во время перетаскивания; на мониторе остаётся `SizeAll`.

---

### Task 1: Смещение просмотра и обработчики панорамирования

**Files:**
- Modify: `MonitorPresetsApp/MainWindow.xaml` — `SchemeCanvas` (строки ~293-297), подсказка «?» (~260-270)
- Modify: `MonitorPresetsApp/MainWindow.xaml.cs` — `RenderScheme` (~1981-1982), `BtnZoomReset_Click` (~1886), новые поля/обработчики рядом с drag-секцией (~1993)

**Interfaces:**
- Consumes: `schemeZoomFactor`, `CurrentScale()`, `editorMonitors`, `e.GetPosition(SchemeCanvas)`.
- Produces: `schemePanX`, `schemePanY`, `SchemeCanvas_MouseLeftButtonDown/Move/Up`, `EndSchemePan()`.

- [ ] **Step 1:** В `MainWindow.xaml` добавить к `SchemeCanvas`: `Cursor="Hand"`, `MouseLeftButtonDown="SchemeCanvas_MouseLeftButtonDown"`, `MouseMove="SchemeCanvas_MouseMove"`, `MouseLeftButtonUp="SchemeCanvas_MouseLeftButtonUp"`.
- [ ] **Step 2:** В подсказку «?» добавить строку «перетащите поле — сдвинуть схему».
- [ ] **Step 3:** В `MainWindow.xaml.cs` завести поля `schemePanX/schemePanY` и состояние `panning/panStart/panStartX/panStartY`.
- [ ] **Step 4:** В `RenderScheme()` прибавить `schemePanX/Y` к `left/top`; курсор монитора — `panning ? Cursors.ScrollAll : Cursors.SizeAll`.
- [ ] **Step 5:** Реализовать обработчики: старт только если `e.OriginalSource == sender`; захват мыши; дельта → `schemePanX/Y`; `RenderScheme()`; finalization + `LostMouseCapture`.
- [ ] **Step 6:** В `BtnZoomReset_Click` обнулить `schemePanX/Y`.
- [ ] **Step 7:** Сборка MSBuild → `MSBUILD_EXIT=0`; обновить харнесс проверками; `RESULT=PASS`; деплой; визуальная проверка скриншотом; `PRESETS_IDENTICAL=True`; `SETTINGS_IDENTICAL=True`.

### Task 2: Верификация

- [ ] **Step 1:** Добавить ASCII-проверки в `verify_hotkey_cards.ps1`: наличие обработчиков, `OriginalSource == sender`, `schemePanX` в `RenderScheme`, сброс в `BtnZoomReset_Click`, новая строка подсказки.
- [ ] **Step 2:** Запустить харнесс, сборку, деплой, скриншот (перетаскивание поля), проверить целостность presets/settings.
