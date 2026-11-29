# Пилюли мониторов только со значением — план

**Goal:** убрать глифы ☀/☾, оставить число и унаследовать цвет пилюли от кистей данных.

**Constraints:** C# 5, `.ps1` ASCII, GUI только по явной команде, формат данных не менять, релиз `0.0.19.9b`.

### Task 1: RED→GREEN

- Modify: `Desktop Schematics\MonitorDataPills.cs`
- Test: `tests\verify_monitor_data_pills.ps1`

1. RED: заменить проверку `helper.glyph` на `helper.noGlyph` (отсутствие `0x2600`/`0x263D`), добавить проверки `helper.sunBrush` (`SchemeDataSunBrush`), `helper.moonBrush` (`SchemeDataMoonBrush`), `helper.neutralBrush` (`FgDimStrong`), `helper.valueOnly` (`value.Value.ToString()` без `glyph +`).
2. Подтвердить RED по новым проверкам.
3. В `MonitorDataPills.cs`: `Build` вызывает `Pill("SchemeDataSunBrush", ...)`, `Pill("SchemeDataMoonBrush", ...)`; `Pill` получает `Brush baseBrush = res(resourceName) as SolidColorBrush`,色 = `baseBrush.Color`, foreground/border = baseBrush, background = `Color.FromArgb(0x2E, color.R, color.G, color.B)`, Text = значение или «—», глифы убрать.
4. GREEN: харнес, сборка, csharp unit, агрегатор (только известные красные).

### Task 2: Релиз 0.0.19.9b

Версии/CHANGELOG → set_version → сборка → депLOY hash true → установщик `DS_0.0.19.9b_setup.exe` (удалить `DS_0.0.19.8b_setup.exe`) → граф → финальные проверки → коммит → task-done.
