# Чекбокс «Работать в фоне»: короткий дизайн

Дата: 2026-11-22

## Намерение

Пользователь видит выключенный чекбокс «Работать в фоне», хотя значение по умолчанию сохранено как включённое, и переключение без нажатия «Применить» теряется при выходе. Нужно, чтобы чекбокс отражал сохранённое значение и его изменение сохранялось при закрытии приложения.

## Причина

- `AppUiSettings.RunInBackground` уже возвращает `Get("background", "true")`, `app.ui.settings.json` содержит `"background":"true"`.
- `MainWindow.Settings.cs::RefreshSettingsUi()` выставляет Marks/Autostart/ShowLog/ForbidScreenshots, но не выставляет `SettingsBackground.IsChecked = selBackground;`.
- Значение пишется только в `ApplyPendingSettings()`, поэтому переключение без «Применить» не доходит до `app.ui.settings.json`.

## Подход 1 (одобрен пользователем @633@)

1. В `RefreshSettingsUi()` добавить `SettingsBackground.IsChecked = selBackground;`.
2. Открыть в `MainWindow` read-only свойство `public bool SelectedRunInBackground { get { return selBackground; } }`.
3. В `App.OnExit()` записать `AppUiSettings.RunInBackground = w.SelectedRunInBackground`, где `w = Application.Current.MainWindow as MainWindow`.

Механика отложенного применения, маркеры Applied/Dirty и остальные настройки не меняются. Сохраняется только этот чекбокс.

## Отклонённые подходы

- Сохранять при каждом переключении — ломает отложенное применение и маркеры.
- Сохранять при закрытии окна — в фоновом режиме закрытие окна не завершает программу; настоящий выход идёт через трей/`Shutdown`, то есть через `OnExit`.

## Ограничения и проверка

- Ответы и UI — только на русском; `.ps1` — только ASCII, без `Format-Table`.
- C# 5 / .NET 4.8 / AnyCPU; `presets/`, `app.settings.json`, `app.events.json` не трогать напрямую.
- RED→GREEN-харнесс `tests/verify_background_checkbox.ps1` регистрируется в `tests/run_verify_all.ps1`.
- После зелёного прогона — сборка и деплой; коммит только по явной просьбе; GUI визуально не проверять.
