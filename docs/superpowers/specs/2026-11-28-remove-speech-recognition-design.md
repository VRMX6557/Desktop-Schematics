# Удаление распознавания речи — короткий дизайн

Дата: 2026-11-28  
Версия на момент начала: 0.0.16.6b (коммит `2e5c676`, правка меток)  
Автор: агент (inline, без подагентов)

## Почему

Пользователь просит «убрать вообще распознавание речи». Vosk-модель (`model\vosk-model-small-ru-0.22`) остаётся в памяти после первого русского диктанта и не освобождается автоматически; фоновый распознаватель Microsoft Speech Platform 11 держит отдельный engine и таймеры. Удаление снимает эту нагрузку, зависимости Speech/Vosk и UI-контролы диктовки.

## Цель

Полностью удалить голосовой функционал из приложения:

- диктовку текста (Vosk + системный `SpeechRecognitionEngine`);
- фоновые голосовые команды и WakeWord/Command-триггеры;
- UI-контролы голоса в `EventDialog` и настройках;
- тип `Voice` из `EventBinding` и схемы событий;
- зависимости `System.Speech`/`Microsoft.Speech` и SWIG-обёртки Vosk;
- папку `model\vosk-model-small-ru-0.22` из сборки/установщика;
- харнесы, проверяющие голос.

Старые voice-события в `app.events.json` игнорируются при загрузке; сам файл не меняем.

## Не цель / ограничения

- Не трогаем `userdata\`, `app.settings.json`, `app.events.json`, `presets.settings.json`.
- Не меняем внешний вид других вкладок, кроме удаления voice-контролов.
- Не меняем версию, не собираем и не коммитим до одобрения дизайна и плана.
- GUI-проверка — только с отдельного разрешения пользователя и с навыком `impeccable`.
- C# 5, классический MSBuild, `.ps1` только ASCII, без `Format-Table`, русские строки через `U()`.

## Решённый scope (дословно)

- @513@: «Полностью голосовой функционал».
- @514@: «Полностью убрать тип Voice».

## Что удаляется

### Код

- `Desktop Schematics\Services.Voice.cs` — целиком.
- `Desktop Schematics\EventTriggers.Voice.cs` — целиком (сейчас `VoiceTrigger.IsTrue` всегда false).
- `Events.cs`: подписки/отписки `VoiceTriggerService.Instance.CommandRecognized`, методы `OnVoiceCommand`, `NotifyVoice`, `FindVoiceRules` и связанные поля.
- `EventDialog.xaml`: панель `VoicePanel`, `VoiceModeCombo`, `WakeWordBox`, `WakeWordHint`, `WakeWordMicButton`, `CommandBox`, `CommandMicButton`, связанные подписи.
- `EventDialog.xaml.cs`: обработчики диктовки, `UpdateWakeHint`, поля `wakeWord`/`command`.
- `MainWindow.Settings.cs`: блок настроек «Голос», поля `selVoiceAllow`/`selVoiceDevice`/`base*`, чтение/запись `VoiceStore`.
- `MainWindow.xaml.cs`: вызовы `VoiceTriggerService.Instance.ApplySettings`/`Start`/`Stop` (если есть).
- `App.xaml.cs`: применение voice-настроек при старте.
- `Settings.cs`: `VoiceSettings`, `VoiceStore` (если больше не используются), локализация «Голосовая команда», комментарии.
- `EventBinding`/схема событий: полностью убрать тип `Voice` (enum/switch/сериализация). Старые voice-события игнорируются при загрузке.
- `MonitorPresets.csproj`: `System.Speech`, `Microsoft.Speech`, `Services.Voice.cs`, `Voice.cs`, `EventTriggers.Voice.cs`, `Vosk\*.cs`.

### Данные и ресурсы

- Папка `model\vosk-model-small-ru-0.22` и её копирование в установщик/выход.
- Зависимости от native Vosk DLL и SWIG-обёртки.

### Харнесы

- Обновить `tests\*.ps1`, где проверяется голос (найти grep'ом по `Voice`).

## Что остаётся

- `userdata\`, `app.*.json`, `presets.settings.json`.
- Остальные типы событий и их триггеры.
- Яркость/затемнение мониторов, `ShotCache`, календарь, метки имён.

## Риски и совместимость

- Старые voice-события в `app.events.json` не должны ломать загрузку: игнорируются с логом, файл не перезаписывается.
- Если `EventDialog`/настройки ссылаются на voice-поля, удалить их согласованно, чтобы не было ошибок компиляции.
- `System.Speech`/`Microsoft.Speech` могут использоваться только голосом — проверить grep перед удалением ссылок из csproj.

## Подход

1. Сначала прочитать все ссылки на `Voice` и `Speech` (grep по `.cs`, `.xaml`, `.csproj`, `.ps1`).
2. Удалить тип `Voice` из `EventBinding` и обработку загрузки.
3. Удалить UI и code-behind.
4. Удалить `Services.Voice.cs`, `EventTriggers.Voice.cs` и ссылки.
5. Удалить зависимости из csproj и ресурсы модели.
6. Обновить харнесы RED→GREEN.
7. Сборка/харнесы/Граф/версия/коммит — только после одобрения.

## Что остаётся реализатору

- Конкретные номера строк и имена полей уточняются при grep (в плане).
- Версия: мелкая правка → 4-й компонент (например, `0.0.16.7b`), но менять только после полной проверки.
- GUI-проверка — только с отдельного разрешения.

## Критерий готовности

- Проект собирается (`MSBUILD_EXIT=0`).
- `tests\run_verify_all.ps1` без новых FAIL (только предсуществующие по userdata, если появятся).
- В приложении нет voice-UI, voice-событий и зависимостей Speech/Vosk.
- Старый `app.events.json` с voice-событиями загружается без ошибок.
