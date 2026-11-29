# Пилюли яркости/затемнения мониторов — план

**Goal:** Показать ☀/☾-пилюли каждого монитора на вкладке «Схемы» и в предпросмотре «Профилей» по одобренному варианту A.

**Tech:** WPF / C# 5 / .NET 4.8; харнесы `tests\verify_*.ps1`.

## Global Constraints
- C# 5; `.ps1` ASCII; не трогать userdata/app-файлы и «Применить».
- GUI только по явной команде. Релиз `0.0.19.7b`.

### Task 1: Хелпер пилюль и оба рендера

**Files:** `Desktop Schematics\MonitorDataPills.cs` (new), `Desktop Schematics\CfgMonitor` in `Services.Store.cs`, `SchemeLayout.cs`, `PreviewHelper.cs`, `MainWindow.Scheme.cs`, `tests\verify_monitor_data_pills.ps1` (new), `tests\run_verify_all.ps1`.

- [ ] RED: новый харнес проверяет существование `MonitorDataPills.cs`, вызов хелпера в `PreviewHelper.cs` и `MainWindow.Scheme.cs`, поля `Brightness`/`Dimming` в `CfgMonitor`, заполнение их в `SchemeLayout.Load`, текст `☀`/`☾` и «—». Зарегистрировать харнес в агрегаторе. Запуск → `HARNESS_FAIL>0`.
- [ ] Создать `MonitorDataPills.cs`: статический метод `UIElement Build(bool brightnessOn, int? brightness, bool dimmingOn, int? dimming, Func<string, Brush> res)`; пилюли `Border` с `TextBlock` `☀ <значение или —>` / `☾ <...>`, кисти `SchemeDataSunBrush`/`SchemeDataMoonBrush` (или res), нейтральный `FgDim` при отсутствии; `StackPanel Orientation=Horizontal`, `HorizontalAlignment=Right`, `VerticalAlignment=Top`, `Margin=3`; `IsHitTestVisible=false`.
- [ ] Добавить `public int? Brightness; public int? Dimming;` в `CfgMonitor`; в `SchemeLayout.Load` при сопоставлении с `MonitorRef mr` проставлять `cm.Brightness = mr.brightness; cm.Dimming = mr.dimming;` (и для новых MonitorRef без CfgMonitor).
- [ ] В `PreviewHelper.RenderMonitors`: обернуть `box.Child` в `Grid`, оставить центрированный `sp`, добавить пилюли из `cm.Brightness/cm.Dimming` с учётом `scheme.ApplyBrightness/ApplyDimming` и `HasValue`.
- [ ] В `MainWindow.Scheme.cs/RenderScheme`: добавить третий ребёнок `overlay` — пилюли из `em.Brightness/em.Dimming` через `SchemeDisplayToggles.CanWrite(schemeApplyBrightness, em.BrightnessOn)` и аналогично для dimming.
- [ ] GREEN: харнес `HARNESS_FAIL=0`; `build\build_task12.ps1` → `MSBUILD_EXIT=0`; `tests\verify_csharp_unit.ps1` → `CSHARP_TESTS_FAIL=0`.
- [ ] Коммит отложить до релиза.

### Task 2: Релиз `0.0.19.7b`
- [ ] Версии в `build\version.txt`, `.iss`, README, ROADMAP, spec 2026-11-21, `tests\verify_app_version.ps1`, `verify_installer.ps1`, `verify_independent_types_compat.ps1`, CHANGELOG; `build\set_version.ps1`.
- [ ] Сборка → деплой (`hash match: True`) → установщик `DS_0.0.19.7b_setup.exe` → удалить старый → `verify_installer.ps1`.
- [ ] Граф: `graphify-local\run.py update '<root>' --force`, свежий `GRAPH_SOURCE_HASH` в `graphify-out\graph_source_hash.txt`, cleanup, `verify_graph_extractor.ps1`.
- [ ] Агрегатор (только известные внешние красные), коммит через `git add -u` + явный add новых доков, `task-done`.
