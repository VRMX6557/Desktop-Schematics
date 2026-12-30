using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media;
using Application = System.Windows.Application;

namespace MonitorPresets
{
    public partial class App : Application
    {
        // Пункты, которые реально применены («Применить»). Общие для пересоздаваемого окна.
        public static HashSet<string> AppliedSettings = new HashSet<string>();

        const string MutexName = "DesktopSchematics_Mutex";
        const string WakeName = "DesktopSchematics_Wake";
        const string ClosingName = "DesktopSchematics_Closing";
        const int MutexWaitStepMs = 400;
        const int MutexWaitAttempts = 25;

        private static NotifyIcon tray;
        // Этап 24: текущая иконка трея с цветной точкой и ключ кэша (kind|name).
        private static System.Drawing.Icon trayBadgeIcon;
        private static string trayBadgeKey;
        // Фоновые менеджеры уже подняты в этой сессии (идемпотентный запуск).
        private static bool managersStarted;
        private ContextMenuStrip trayMenu;
        // Одиночный ЛКМ по иконке открывает меню яркости мониторов отдельно от полного меню трея.
        private ContextMenuStrip trayBrightnessMenu;
        private Mutex mutex;
        private EventWaitHandle wake;
        private EventWaitHandle shortcut;
        private EventWaitHandle closingEvent;
        private Task wakeTask;
        private volatile bool running = true;
        // Ярлык применён в фоне: главное окно при этом старте не показываем.
        private bool shortcutPending;
        private bool trayApplying;
        // Принудительный фоновый режим действует только в текущей сессии и не пишется в настройки.
        public static bool ForceBackgroundSession;
        // Эффективный режим: сохранённая настройка либо флаг текущей сессии.
        public static bool BackgroundActive
        {
            get { return AppUiSettings.RunInBackground || ForceBackgroundSession; }
        }
        // Сериализация записи истории событий: колбэки триггеров приходят из разных потоков.
        static readonly object EventHistorySync = new object();
        private ToolStripMenuItem exitItem;
        private ToolStripMenuItem themeItem;
        private ToolStripMenuItem langItem;

        // Сигнал первому экземпляру: показать своё окно. Ошибка здесь не важна —
        // пользователь всё равно увидит сообщение о таймауте, если запуск не удался.
        void SignalWake()
        {
            try
            {
                using (EventWaitHandle ev = EventWaitHandle.OpenExisting(WakeName))
                    ev.Set();
            }
            catch (Exception) { }
        }

        void App_Startup(object sender, StartupEventArgs e)
        {
            ApplyResources();
            // Иконка процесса не должна наследоваться от ярлыка быстрого действия.
            ShortcutLink.SetProcessAppId();
            string shortcutId;
            bool shortcutLaunch = AutoStart.IsShortcutLaunch(e.Args, out shortcutId);
            bool createdNew;
            mutex = new Mutex(false, MutexName, out createdNew);
            bool acquired = false;
            if (createdNew)
            {
                try { acquired = mutex.WaitOne(0); }
                catch (AbandonedMutexException) { acquired = true; }
                if (shortcutLaunch)
                {
                    shortcutPending = true;
                    ShortcutTask.Write(shortcutId);
                }
            }
            else
            {
                if (shortcutLaunch)
                {
                    // Второй экземпляр передаёт задание и уходит, окно не открывает.
                    // Если первый уже закрывается, ждём мьютекс и становимся новым
                    // владельцем: иначе задание осталось бы без получателя.
                    ShortcutTask.Write(shortcutId);
                    bool shortcutClosing = false;
                    try
                    {
                        using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ClosingName))
                            shortcutClosing = ev.WaitOne(0);
                    }
                    catch (Exception) { }
                    if (shortcutClosing)
                    {
                        try
                        {
                            for (int attempt = 0; attempt < MutexWaitAttempts; attempt++)
                            {
                                try
                                {
                                    using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ShortcutTask.ShortcutName))
                                        ev.Set();
                                }
                                catch (Exception) { }
                                if (mutex.WaitOne(MutexWaitStepMs))
                                {
                                    acquired = true;
                                    shortcutPending = true;
                                    break;
                                }
                            }
                        }
                        catch (AbandonedMutexException) { acquired = true; shortcutPending = true; }
                    }
                    if (!acquired)
                    {
                        try
                        {
                            using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ShortcutTask.ShortcutName))
                                ev.Set();
                        }
                        catch (Exception ex) { Log.Write("shortcut signal error: " + ex.Message); }
                        mutex.Dispose();
                        mutex = null;
                        Shutdown();
                        return;
                    }
                }
                // Второй запуск: если первый ещё жив, просим его показать окно.
                // Если он уже закрывается, ждём освобождения мьютекса — иначе
                //双击 из Проводника молча завершался и пользователь видел «ничего не происходит».
                bool instanceClosing = false;
                try
                {
                    using (EventWaitHandle ev = EventWaitHandle.OpenExisting(ClosingName))
                        instanceClosing = ev.WaitOne(0);
                }
                catch (Exception) { }
                SignalWake();
                if (!instanceClosing)
                {
                    mutex.Dispose();
                    mutex = null;
                    Shutdown();
                    return;
                }
                try
                {
                    for (int attempt = 0; attempt < MutexWaitAttempts; attempt++)
                    {
                        SignalWake();
                        if (mutex.WaitOne(MutexWaitStepMs)) { acquired = true; break; }
                    }
                }
                catch (AbandonedMutexException) { acquired = true; }
                SignalWake();
            }
            if (!acquired)
            {
                SignalWake();
                ThemedMessageBox.Show(
                    Loc.T("Другое окно приложения уже закрывается. Повторите запуск."),
                    "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Information);
                mutex.Dispose();
                mutex = null;
                Shutdown();
                return;
            }

            closingEvent = new EventWaitHandle(false, EventResetMode.ManualReset, ClosingName);
            wake = new EventWaitHandle(false, EventResetMode.AutoReset, WakeName);
            shortcut = new EventWaitHandle(false, EventResetMode.AutoReset, ShortcutTask.ShortcutName);
            this.DispatcherUnhandledException += OnUnhandled;
            Log.Write("=== app started ===");
            // Автозапуск с флагом --tray открывает только трей; старые записи реестра
            // без флага переписываются явно, чтобы следующий запуск был тоже в трей.
            bool trayLaunch = AutoStart.IsTrayLaunch(e.Args);
            AutoStart.UpgradeLegacyCommand();
            if (trayLaunch && !AppUiSettings.RunInBackground) ForceBackgroundSession = true;
            // Фоновый режим: трей, горячие клавиши и события работают только при включении.
            // При выключении окно закрывает программу (ShutdownMode.OnMainWindowClose).
            List<string> hotkeyFailures = new List<string>();
            if (BackgroundActive)
            {
                hotkeyFailures = StartBackgroundManagers();
            }
            else
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            if (shortcutPending) ProcessShortcutTask();
            if (!trayLaunch && !shortcutPending) ShowMain();
            // Окно создано — показываем комбинации, занятые при запуске.
            if (hotkeyFailures.Count > 0)
            {
                string msg = Loc.T("Не удалось зарегистрировать: ") + string.Join(", ", hotkeyFailures.ToArray());
                HotkeyStatus(msg);
                try
                {
                    MainWindow w = Application.Current.MainWindow as MainWindow;
                    if (w != null) w.LogUiExternal(msg);
                }
                catch (Exception ex) { Log.Write("hotkey startup status error: " + ex.Message); }
            }
            wakeTask = Task.Run(delegate
            {
                while (running)
                {
                    int signaled = WaitHandle.WaitAny(new WaitHandle[] { wake, shortcut }, 1000);
                    if (signaled == WaitHandle.WaitTimeout) continue;
                    if (!running) return;
                    if (signaled == 1)
                    {
                        try { ProcessShortcutTask(); }
                        catch (Exception ex) { Log.Write("shortcut dispatch error: " + ex.Message); }
                        continue;
                    }
                    try { Dispatcher.Invoke(delegate { ShowMain(); }); }
                    catch (Exception ex) { Log.Write("wake dispatch error: " + ex.Message); }
                }
            });
        }

        // Идемпотентный запуск фоновых менеджеров в текущей сессии.
        // Возвращает комбинации, которые Windows отказалась зарегистрировать.
        static List<string> StartBackgroundManagers()
        {
            if (managersStarted) return new List<string>();
            // Помечаем запуск ДО создания скрытых окон: повторный вызов не должен
            // зарегистрировать WM_HOTKEY второй раз.
            managersStarted = true;
            // В профильном режиме подпись источника имеет вид "Профиль: <имя> (<источник>)";
            // снятые чекбоксы категорий резолвятся в ProfileStore.None.
            List<string> failures = HotkeyManager.Init(delegate(HotkeyBinding h)
            {
                if (AutomationPause.IsPaused)
                {
                    Log.Write("hotkey skipped: automation paused: " + h.combo);
                    return;
                }
                if (HotkeyStore.ActionOf(h) == EventStore.ActionBrightness)
                {
                    ApplyBrightnessHotkey(h, Loc.T("Горячая клавиша") + ": " + h.combo);
                    return;
                }
                if (h.saveMode)
                {
                    ApplySaveBinding(h, Loc.T("Горячая клавиша") + ": " + h.combo, HotkeyStatus);
                    return;
                }
                string schemeName;
                string iconsName;
                string windowsName;
                bool brightness = true, dimming = true;
                bool applyLayout = true;
                if (h.profileMode)
                {
                    BindingProfiles.Resolve(h.profile, h.profileScheme, h.profileIcons, h.profileWindows,
                                            out schemeName, out iconsName, out windowsName);
                    ProfileDisplayFlags(h.profile, out brightness, out dimming);
                    applyLayout = !h.profileScheme || ProfileLayoutFlag(h.profile);
                }
                else
                {
                    schemeName = HotkeyStore.PresetOf(h);
                    iconsName = HotkeyStore.IconOf(h);
                    windowsName = HotkeyStore.WindowOf(h);
                }
                string source = Loc.T("Горячая клавиша") + ": " + h.combo;
                if (h.profileMode)
                {
                    source = Loc.T("Профиль") + ": " + h.profile + " (" + source + ")";
                    ApplyBinding(schemeName, iconsName, windowsName, source, brightness, dimming, applyLayout, HotkeyStatus, profileName: h.profile);
                }
                else
                {
                    ApplyBinding(schemeName, iconsName, windowsName, source, brightness, dimming, applyLayout, HotkeyStatus);
                }
            });
            App current = Application.Current as App;
            if (current != null) current.CreateTray();
            else Log.Write("tray skipped: no current App");
            // Системные события идут через тот же путь применения, что и клавиши.
            try
            {
                EventManager.Init(delegate(EventBinding e)
                {
                    if (AutomationPause.IsPaused)
                    {
                        Log.Write("event skipped: automation paused: " + (e == null ? "" : e.type));
                        return;
                    }
                    string type = e.type;
                    string presetName = EventStore.PresetOf(e);
                    string icons = EventStore.IconOf(e);
                    string param = e.param ?? "";
                    string scheduleDetail = EventBinding.JournalDetail(e);
                    if (scheduleDetail.Length > 0)
                        param = param.Length > 0 ? param + " · " + scheduleDetail : scheduleDetail;
                    string eventAction = EventStore.ActionOf(e);
                    if (eventAction == EventStore.ActionSaveProfile || eventAction == EventStore.ActionSaveLayout)
                    {
                        ApplySaveEvent(e, type, param);
                        return;
                    }
                    if (eventAction == EventStore.ActionBrightness)
                    {
                        ApplyBrightnessEvent(e, type, param);
                        return;
                    }
                    string schemeName;
                    string iconsName;
                    string windowsName;
                    bool brightness = true, dimming = true;
                    bool applyLayout = true;
                    if (e.profileMode)
                    {
                        BindingProfiles.Resolve(e.profile, e.profileScheme, e.profileIcons, e.profileWindows,
                                                out schemeName, out iconsName, out windowsName);
                        ProfileDisplayFlags(e.profile, out brightness, out dimming);
                        applyLayout = !e.profileScheme || ProfileLayoutFlag(e.profile);
                    }
                    else
                    {
                        schemeName = presetName;
                        iconsName = icons;
                        windowsName = EventStore.WindowOf(e);
                    }
                    string historyProfileName = e.profileMode ? e.profile : presetName;
                    string label = Loc.T("Событие") + ": " + EventStore.TypeName(type);
                    if (e.profileMode)
                    {
                        label = Loc.T("Профиль") + ": " + historyProfileName + " (" + label + ")";
                    }
                    bool ok;
                    if (e.profileMode)
                        ok = ApplyBinding(schemeName, iconsName, windowsName, label, brightness, dimming, applyLayout, null,
                                          profileName: e.profile);
                    else
                        ok = ApplyBinding(schemeName, iconsName, windowsName, label, brightness, dimming, applyLayout, null);
                    string result = ok ? Loc.T("Применено") : Loc.T("Не удалось");
                    lock (EventHistorySync)
                    {
                        EventStoreData data = EventStore.Load();
                        // Время входит в ключ: повтор того же события на другой секунде
                        // (в том числе в ту же минуту) не должен теряться как дубликат.
                        string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        bool duplicate = false;
                        if (data.history.Count > 0)
                        {
                            EventRecord last = data.history[data.history.Count - 1];
                            duplicate = last.Type == type && last.Preset == historyProfileName && last.Param == param && last.Result == result;
                            // + время: повтор в ту же минуту (но на другой секунде) не теряется.
                            if (duplicate) duplicate = last.Time == nowTime;
                        }
                        if (!duplicate)
                        {
                            data.history.Add(new EventRecord
                            {
                                Time = nowTime,
                                Type = type,
                                Preset = historyProfileName,
                                Param = param,
                                Result = result,
                                Scheme = schemeName == "-" ? null : schemeName,
                                Icons = iconsName == "-" ? null : iconsName,
                                Windows = windowsName == "-" ? null : windowsName,
                                ApplyBrightness = brightness,
                                ApplyDimming = dimming,
                                ApplyLayout = applyLayout
                            });
                        }
                        EventStore.Save(data.rules, data.history);
                    }
                    Log.Write("event fired: " + type + " -> " + historyProfileName);
                    try
                    {
                        MainWindow w = Application.Current.MainWindow as MainWindow;
                        if (w != null) w.RefreshEventsPublic();
                    }
                    catch (Exception ex) { Log.Write("events refresh error: " + ex.Message); }
                });
            }
            catch (Exception ex) { Log.Write("events init error: " + ex); }

            return failures;
        }

        // Освобождение трея и его контекстного меню. Идемпотентно: повторный
        // вызов (в том числе при повторном включении фона) не оставляет утечек.
        void DisposeTray()
        {
            CloseTrayBrightness();
            try { AppliedState.Changed -= UpdateTrayBadge; }
            catch (Exception ex) { Log.Write("tray badge unsubscribe error: " + ex.Message); }
            if (tray != null)
            {
                try { tray.Visible = false; } catch (Exception ex) { Log.Write("tray hide error: " + ex.Message); }
                try { tray.ContextMenuStrip = null; } catch (Exception ex) { Log.Write("tray menu detach error: " + ex.Message); }
                try { tray.Dispose(); } catch (Exception ex) { Log.Write("tray dispose error: " + ex.Message); }
                tray = null;
            }
            if (trayBadgeIcon != null)
            {
                try { trayBadgeIcon.Dispose(); } catch (Exception ex) { Log.Write("tray icon dispose error: " + ex.Message); }
                trayBadgeIcon = null;
            }
            trayBadgeKey = null;
            if (trayMenu != null)
            {
                try { trayMenu.Dispose(); } catch (Exception ex) { Log.Write("tray menu dispose error: " + ex.Message); }
                trayMenu = null;
            }
            themeItem = null;
            langItem = null;
            exitItem = null;
        }

        // Остановка фоновых менеджеров: безопасна при повторном вызове.
        static void StopBackgroundManagers()
        {
            if (!managersStarted) return;
            managersStarted = false;
            App current = Application.Current as App;
            if (current != null) current.DisposeTray();
            EventManager.Dispose();
            HotkeyManager.Dispose();
        }

        // Старые профили и привязки без новых полей применяют оба значения.
        public static void ProfileDisplayFlags(string profileName, out bool brightness, out bool dimming)
        {
            brightness = true;
            dimming = true;
            if (string.IsNullOrEmpty(profileName)) return;
            foreach (ProfileBinding p in ProfileStore.Load())
            {
                if (!string.Equals(p.name, profileName, StringComparison.Ordinal)) continue;
                brightness = p.ApplyBrightness;
                dimming = p.ApplyDimming;
                return;
            }
        }

        public static bool ProfileLayoutFlag(string profileName)
        {
            if (string.IsNullOrEmpty(profileName)) return true;
            foreach (ProfileBinding p in ProfileStore.Load())
            {
                if (!string.Equals(p.name, profileName, StringComparison.Ordinal)) continue;
                return p.ApplyLayout;
            }
            return true;
        }

        static int ClampDisplayValue(int value)
        {
            if (value < 0) return 0;
            if (value > 100) return 100;
            return value;
        }

        public static bool ApplyBinding(string preset, string icons, string sourceLabel, Action<string> status)
        {
            return ApplyBinding(preset, icons, "-", sourceLabel, true, true, status);
        }

        public static bool ApplyBinding(string preset, string icons, string sourceLabel,
                                        bool applyBrightness, bool applyDimming, Action<string> status)
        {
            return ApplyBinding(preset, icons, "-", sourceLabel, applyBrightness, applyDimming, status);
        }

        // Общий путь применения привязки: горячие клавиши и системные события
        // вызывают один и тот же метод. preset/icons/windows — уже извлечённые из
        // привязки имена ("-" = не выбрано, "fromPreset" = устаревшее значение:
        // значки из схемы, оставлено для совместимости со старыми привязками).
        public static bool ApplyBinding(string preset, string icons, string windows, string sourceLabel, Action<string> status)
        {
            return ApplyBinding(preset, icons, windows, sourceLabel, true, true, status);
        }

        public static bool ApplyBinding(string preset, string icons, string windows, string sourceLabel,
                                        bool applyBrightness, bool applyDimming, Action<string> status)
        {
            return ApplyBinding(preset, icons, windows, sourceLabel, applyBrightness, applyDimming, true, status);
        }

        public static bool ApplyBinding(string preset, string icons, string windows, string sourceLabel,
                                        bool applyBrightness, bool applyDimming, bool applyLayout, Action<string> status,
                                        string profileName = null)
        {
            string presetName = string.IsNullOrEmpty(preset) ? "-" : preset;
            string iconName = string.IsNullOrEmpty(icons) ? "-" : icons;
            string windowName = string.IsNullOrEmpty(windows) ? "-" : windows;
            Scheme found = null;
            if (presetName != "-")
            {
                foreach (Scheme pr in SchemeStore.LoadAll())
                    if (string.Equals(pr.name, presetName, StringComparison.Ordinal)) { found = pr; break; }
                if (found == null)
                {
                    Log.Write("Scheme not found: " + presetName);
                    if (status != null) status(Loc.T("Схема не найдена") + ": " + presetName);
                    return false;
                }
            }
            // Legacy-значение "fromPreset" означает "значки из схемы". У схемы нет
            // отдельного поля значков, поэтому при отсутствии схемы применяем без иконок.
            bool legacyFromSchemeIcons = iconName == "fromPreset";
            if (windowName != "-")
            {
                if (!WindowLayoutStore.List().Contains(windowName))
                {
                    if (status != null) status(Loc.T("Окна не найдена") + ": " + windowName);
                    return false;
                }
            }
            if (found == null && (iconName == "-" || legacyFromSchemeIcons) && windowName == "-")
            {
                if (status != null) status(Loc.T("Выберите схему, значки или окна"));
                return false;
            }
            string layout = null;
            if (iconName != "-" && !legacyFromSchemeIcons)
            {
                if (!IconLayoutStore.List().Contains(iconName))
                {
                    if (status != null) status(Loc.T("Раскладка значков не найдена") + ": " + iconName);
                    return false;
                }
                layout = iconName;
            }
            if (!ApplySchemeInBackground(found, sourceLabel, legacyFromSchemeIcons, layout, windowName,
                                         applyBrightness, applyDimming, applyLayout, null, appliedProfile: profileName))
            {
                Log.Write("apply binding skipped (busy): " + sourceLabel);
                if (status != null) status(Loc.T("Применение уже выполняется, подождите."));
                return false;
            }
            string msg = sourceLabel;
            if (presetName != "-") msg += " -> " + presetName;
            if (iconName != "-") msg += " + " + (legacyFromSchemeIcons ? Loc.T("Из схемы") : iconName);
            if (windowName != "-") msg += " + " + NameMarks.WindowName(windowName);
            if (status != null) status(msg);
            return true;
        }

        // Ручной запуск правила события/горячей клавиши с телефона (кнопка «Запустить сейчас»).
        public static bool RunEventRuleNow(EventBinding e)
        {
            if (e == null) return false;
            string type = e.type ?? "";
            string action = EventStore.ActionOf(e);
            string param = "";
            if (action == EventStore.ActionSaveProfile || action == EventStore.ActionSaveLayout)
            {
                ApplySaveEvent(e, type, param);
                return true;
            }
            if (action == EventStore.ActionBrightness)
            {
                ApplyBrightnessEvent(e, type, param);
                return true;
            }
            string schemeName, iconsName, windowsName;
            bool brightness = true, dimming = true, applyLayout = true;
            if (e.profileMode)
            {
                BindingProfiles.Resolve(e.profile, e.profileScheme, e.profileIcons, e.profileWindows,
                    out schemeName, out iconsName, out windowsName);
                ProfileDisplayFlags(e.profile, out brightness, out dimming);
                applyLayout = !e.profileScheme || ProfileLayoutFlag(e.profile);
            }
            else
            {
                schemeName = EventStore.PresetOf(e);
                iconsName = EventStore.IconOf(e);
                windowsName = EventStore.WindowOf(e);
            }
            string label = Loc.T("Событие") + ": " + EventStore.TypeName(type);
            bool ok = ApplyBinding(schemeName, iconsName, windowsName, label, brightness, dimming, applyLayout, null,
                                   e.profileMode ? e.profile : null);
            try
            {
                lock (EventHistorySync)
                {
                    EventStoreData data = EventStore.Load();
                    data.history.Add(new EventRecord
                    {
                        Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Type = type,
                        Preset = e.profileMode ? e.profile : schemeName,
                        Param = "запуск с телефона",
                        Result = ok ? Loc.T("Применено") : Loc.T("Не удалось"),
                        Scheme = schemeName == "-" ? null : schemeName,
                        Icons = iconsName == "-" ? null : iconsName,
                        Windows = windowsName == "-" ? null : windowsName,
                        ApplyBrightness = brightness,
                        ApplyDimming = dimming,
                        ApplyLayout = applyLayout
                    });
                    EventStore.Save(data.rules, data.history);
                }
            }
            catch (Exception ex) { Log.Write("RunEventRuleNow history: " + ex.Message); }
            return ok;
        }

        public static bool RunHotkeyNow(HotkeyBinding h)
        {
            if (h == null) return false;
            if (HotkeyStore.ActionOf(h) == EventStore.ActionBrightness)
            {
                ApplyBrightnessHotkey(h, "phone");
                return true;
            }
            if (h.saveMode)
            {
                ApplySaveBinding(h, "phone", null);
                return true;
            }
            string schemeName, iconsName, windowsName;
            bool brightness = true, dimming = true, applyLayout = true;
            if (h.profileMode)
            {
                BindingProfiles.Resolve(h.profile, h.profileScheme, h.profileIcons, h.profileWindows,
                    out schemeName, out iconsName, out windowsName);
                ProfileDisplayFlags(h.profile, out brightness, out dimming);
                applyLayout = !h.profileScheme || ProfileLayoutFlag(h.profile);
            }
            else
            {
                schemeName = HotkeyStore.PresetOf(h);
                iconsName = HotkeyStore.IconOf(h);
                windowsName = HotkeyStore.WindowOf(h);
            }
            return ApplyBinding(schemeName, iconsName, windowsName, "phone", brightness, dimming, applyLayout, null,
                                h.profileMode ? h.profile : null);
        }

        // Этап 130: сохранение текущей Схемы/Значков/Окон/Профиля по горячей клавише.
        public static void ApplySaveBinding(HotkeyBinding h, string source, Action<string> status)
        {
            if (h == null) return;
            Task.Run(delegate
            {
                try
                {
                    var saved = new List<string>();
                    if (h.profileMode && HasSaveTarget(h.saveProfile))
                        saved.Add(SaveProfileByHotkey(h));
                    else if (!h.profileMode)
                    {
                        if (HasSaveTarget(h.saveScheme)) saved.Add(SaveSchemeByHotkey(h));
                        if (HasSaveTarget(h.saveIcons)) saved.Add(SaveIconsByHotkey(h));
                        if (HasSaveTarget(h.saveWindows)) saved.Add(SaveWindowsByHotkey(h));
                    }
                    string msg = saved.Count > 0
                        ? DemoMode.StatusPrefix + Loc.T("Сохранено") + ": " + string.Join(", ", saved.ToArray())
                        : source + " — " + Loc.T("Не выбрано ни одной цели");
                    Log.Write("hotkey save: " + msg);
                    if (status != null)
                    {
                        try { Application.Current.Dispatcher.Invoke(delegate { status(msg); }); }
                        catch (Exception ex) { Log.Write("hotkey save status error: " + ex.Message); }
                    }
                }
                catch (Exception ex)
                {
                    Log.Write("hotkey save error: " + ex);
                    if (status != null)
                    {
                        try { Application.Current.Dispatcher.Invoke(delegate { status(Loc.T("Ошибка сохранения: ") + ex.Message); }); }
                        catch (Exception ex2) { Log.Write("hotkey save error status: " + ex2.Message); }
                    }
                }
            });
        }

        static bool HasSaveTarget(string value)
        {
            return !string.IsNullOrEmpty(value) && value != "-";
        }

        static string ResolveSaveTarget(string value, string template, string kind)
        {
            return value == "@new" ? HotkeyBinding.ExpandNameTemplate(template, kind) : value;
        }

        static string SaveSchemeByHotkey(HotkeyBinding h)
        {
            string name = ResolveSaveTarget(h.saveScheme, h.saveSchemeTemplate, "Схема");
            MonitorPresets.MainWindow.CaptureCurrentScheme(name);
            return name;
        }

        static string SaveIconsByHotkey(HotkeyBinding h)
        {
            string name = ResolveSaveTarget(h.saveIcons, h.saveIconsTemplate, "Значки");
            IconLayoutStore.SaveCurrentWithShot(name, IntPtr.Zero);
            return name;
        }

        static string SaveWindowsByHotkey(HotkeyBinding h)
        {
            string name = ResolveSaveTarget(h.saveWindows, h.saveWindowsTemplate, "Окна");
            WindowLayoutStore.CaptureCurrent(name);
            return name;
        }

        static string SaveProfileByHotkey(HotkeyBinding h)
        {
            string name = ResolveSaveTarget(h.saveProfile, h.saveProfileTemplate, "Профиль");
            var list = ProfileStore.Load();
            list.RemoveAll(p => p != null && string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase));
            var schemes = SchemeStore.LoadAll();
            var icons = IconLayoutStore.List();
            var windows = WindowLayoutStore.List();
            list.Add(new ProfileBinding
            {
                name = name,
                scheme = schemes.Count > 0 ? schemes[0].name : ProfileStore.None,
                icons = icons.Count > 0 ? icons[0] : ProfileStore.None,
                windows = windows.Count > 0 ? windows[0] : ProfileStore.None,
                applyScheme = h.profileScheme, applyIcons = h.profileIcons, applyWindows = h.profileWindows,
                applyBrightness = true, applyDimming = true, applyLayout = h.profileScheme
            });
            ProfileStore.Save(list);
            return name;
        }

        // Этап 131: сохранение профиля/раскладки по событию (как этап 130 для клавиш).
        static void ApplySaveEvent(EventBinding e, string type, string param)
        {
            string action = EventStore.ActionOf(e);
            Task.Run(delegate
            {
                string result;
                try
                {
                    var saved = new List<string>();
                    if (action == EventStore.ActionSaveProfile)
                    {
                        if (HasSaveTarget(e.saveProfile)) saved.Add(SaveProfileByEvent(e));
                    }
                    else
                    {
                        if (HasSaveTarget(e.saveScheme)) saved.Add(SaveSchemeByEvent(e));
                        if (HasSaveTarget(e.saveIcons)) saved.Add(SaveIconsByEvent(e));
                        if (HasSaveTarget(e.saveWindows)) saved.Add(SaveWindowsByEvent(e));
                    }
                    result = saved.Count > 0
                        ? DemoMode.StatusPrefix + Loc.T("Сохранено") + ": " + string.Join(", ", saved.ToArray())
                        : Loc.T("Не выбрано ни одной цели");
                    Log.Write("event save: " + result);
                }
                catch (Exception ex)
                {
                    result = Loc.T("Ошибка сохранения: ") + ex.Message;
                    Log.Write("event save error: " + ex);
                }
                RecordEventHistory(type, EventStore.ActionName(action), param, result);
                RefreshEventsAfterEvent();
            });
        }

        static string SaveSchemeByEvent(EventBinding e)
        {
            string name = ResolveSaveTarget(e.saveScheme, e.saveSchemeTemplate, "Схема");
            MonitorPresets.MainWindow.CaptureCurrentScheme(name);
            return name;
        }

        static string SaveIconsByEvent(EventBinding e)
        {
            string name = ResolveSaveTarget(e.saveIcons, e.saveIconsTemplate, "Значки");
            IconLayoutStore.SaveCurrentWithShot(name, IntPtr.Zero);
            return name;
        }

        static string SaveWindowsByEvent(EventBinding e)
        {
            string name = ResolveSaveTarget(e.saveWindows, e.saveWindowsTemplate, "Окна");
            WindowLayoutStore.CaptureCurrent(name);
            return name;
        }

        static string SaveProfileByEvent(EventBinding e)
        {
            string name = ResolveSaveTarget(e.saveProfile, e.saveProfileTemplate, "Профиль");
            var list = ProfileStore.Load();
            list.RemoveAll(p => p != null && string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase));
            var schemes = SchemeStore.LoadAll();
            var icons = IconLayoutStore.List();
            var windows = WindowLayoutStore.List();
            list.Add(new ProfileBinding
            {
                name = name,
                scheme = schemes.Count > 0 ? schemes[0].name : ProfileStore.None,
                icons = icons.Count > 0 ? icons[0] : ProfileStore.None,
                windows = windows.Count > 0 ? windows[0] : ProfileStore.None,
                applyScheme = e.profileScheme, applyIcons = e.profileIcons, applyWindows = e.profileWindows,
                applyBrightness = true, applyDimming = true, applyLayout = e.profileScheme
            });
            ProfileStore.Save(list);
            return name;
        }

        // Этап 131: относительное/абсолютное изменение яркости и затемнения по событию.
        static readonly object EventBrightnessSync = new object();

        static MonitorInfo FindMonitorForChange(List<MonitorInfo> mons, EventMonitorChange c)
        {
            if (mons == null || c == null) return null;
            foreach (MonitorInfo m in mons)
            {
                if (m == null) continue;
                if (!string.IsNullOrEmpty(c.monitorId) && string.Equals(m.MonitorId, c.monitorId, StringComparison.OrdinalIgnoreCase)) return m;
                if (!string.IsNullOrEmpty(c.shortId) && string.Equals(m.ShortId, c.shortId, StringComparison.OrdinalIgnoreCase)) return m;
                if (!string.IsNullOrEmpty(c.name) && string.Equals(m.Name, c.name, StringComparison.OrdinalIgnoreCase)) return m;
            }
            return null;
        }

        static DemoMonitor FindDemoMonitorForChange(EventMonitorChange c)
        {
            if (c == null) return null;
            foreach (DemoMonitor dm in DemoData.Monitors)
            {
                if (dm == null) continue;
                if (!string.IsNullOrEmpty(c.monitorId) && string.Equals(dm.MonitorId, c.monitorId, StringComparison.OrdinalIgnoreCase)) return dm;
                if (!string.IsNullOrEmpty(c.shortId) && string.Equals(dm.MonitorId, c.shortId, StringComparison.OrdinalIgnoreCase)) return dm;
                if (!string.IsNullOrEmpty(c.name) && string.Equals(dm.Name, c.name, StringComparison.OrdinalIgnoreCase)) return dm;
            }
            return null;
        }

        static bool ApplyDemoMonitorChanges(List<EventMonitorChange> brightnessChanges, List<EventMonitorChange> dimmingChanges)
        {
            bool changed = false;
            if (brightnessChanges != null)
            {
                foreach (EventMonitorChange c in brightnessChanges)
                {
                    DemoMonitor dm = FindDemoMonitorForChange(c);
                    if (dm == null) continue;
                    dm.Brightness = EventStore.ApplyMonitorChange(dm.Brightness, c.value);
                    changed = true;
                }
            }
            if (dimmingChanges != null)
            {
                foreach (EventMonitorChange c in dimmingChanges)
                {
                    DemoMonitor dm = FindDemoMonitorForChange(c);
                    if (dm == null) continue;
                    dm.Dimming = EventStore.ApplyMonitorChange(dm.Dimming, c.value);
                    changed = true;
                }
            }
            if (changed) DemoData.Notify();
            return changed;
        }

        static bool ApplyRealMonitorChanges(List<EventMonitorChange> brightnessChanges, List<EventMonitorChange> dimmingChanges)
        {
            bool applied = false;
            try
            {
                List<MonitorInfo> mons = MonitorService.GetMonitors();
                if (brightnessChanges != null)
                {
                    foreach (EventMonitorChange c in brightnessChanges)
                    {
                        MonitorInfo mon = FindMonitorForChange(mons, c);
                        if (mon == null) { Log.Write("brightness monitor not found: " + (c == null ? "" : c.shortId)); continue; }
                        BrightnessInfo info = DisplayService.GetBrightnessInfo(mon);
                        if (info.Kind == BrightnessKind.None || info.Current < 0) { Log.Write("brightness unsupported: " + mon.ShortId); continue; }
                        int target = EventStore.ApplyMonitorChange(info.Current, c.value);
                        bool ok;
                        lock (EventBrightnessSync) { ok = DisplayService.SetBrightness(mon, target); }
                        if (ok) applied = true;
                        else Log.Write("brightness failed: " + mon.ShortId + " " + target);
                    }
                }
                if (dimmingChanges != null && dimmingChanges.Count > 0 && Application.Current != null)
                {
                    bool dimApplied = false;
                    Application.Current.Dispatcher.Invoke(delegate
                    {
                        foreach (EventMonitorChange c in dimmingChanges)
                        {
                            MonitorInfo mon = FindMonitorForChange(mons, c);
                            if (mon == null) { Log.Write("dimming monitor not found: " + (c == null ? "" : c.shortId)); continue; }
                            int current = DimOverlayManager.GetDimming(mon);
                            int target = EventStore.ApplyMonitorChange(current, c.value);
                            try { DimOverlayManager.Show(mon, target); dimApplied = true; }
                            catch (Exception ex) { Log.Write("dimming error: " + ex.Message); }
                        }
                    });
                    if (dimApplied) applied = true;
                }
            }
            catch (Exception ex) { Log.Write("brightness action error: " + ex); }
            return applied;
        }

        static void ApplyBrightnessEvent(EventBinding e, string type, string param)
        {
            if (DemoMode.Enabled)
            {
                bool changed = ApplyDemoMonitorChanges(e.brightness, e.dimming);
                RecordEventHistory(type, Loc.T("Яркость"), param, changed ? Loc.T("Применено") : Loc.T("Не удалось"));
                RefreshEventsAfterEvent();
                return;
            }
            Task.Run(delegate
            {
                bool applied = ApplyRealMonitorChanges(e.brightness, e.dimming);
                RecordEventHistory(type, Loc.T("Яркость"), param, applied ? Loc.T("Применено") : Loc.T("Не удалось"));
                RefreshEventsAfterEvent();
            });
        }

        static void ApplyBrightnessHotkey(HotkeyBinding h, string source)
        {
            if (h == null) return;
            if (DemoMode.Enabled)
            {
                bool changed = ApplyDemoMonitorChanges(h.brightness, h.dimming);
                HotkeyStatus(source + " — " + (changed ? Loc.T("Применено") : Loc.T("Не удалось")));
                return;
            }
            Task.Run(delegate
            {
                bool applied = ApplyRealMonitorChanges(h.brightness, h.dimming);
                string msg = source + " — " + (applied ? Loc.T("Применено") : Loc.T("Не удалось"));
                Log.Write("hotkey brightness: " + msg);
                try
                {
                    if (Application.Current != null)
                        Application.Current.Dispatcher.Invoke(delegate { HotkeyStatus(msg); });
                }
                catch (Exception ex) { Log.Write("hotkey brightness status error: " + ex.Message); }
            });
        }

        static void RecordEventHistory(string type, string presetName, string param, string result)
        {
            try
            {
                lock (EventHistorySync)
                {
                    EventStoreData data = EventStore.Load();
                    string nowTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                    bool duplicate = false;
                    if (data.history.Count > 0)
                    {
                        EventRecord last = data.history[data.history.Count - 1];
                        duplicate = last.Type == type && last.Preset == presetName && last.Param == param && last.Result == result;
                        if (duplicate) duplicate = last.Time == nowTime;
                    }
                    if (!duplicate)
                    {
                        data.history.Add(new EventRecord
                        {
                            Time = nowTime,
                            Type = type,
                            Preset = presetName,
                            Param = param,
                            Result = result
                        });
                    }
                    EventStore.Save(data.rules, data.history);
                }
            }
            catch (Exception ex) { Log.Write("event history error: " + ex.Message); }
        }

        static void RefreshEventsAfterEvent()
        {
            try
            {
                if (Application.Current == null) return;
                Application.Current.Dispatcher.Invoke(delegate
                {
                    MainWindow w = Application.Current.MainWindow as MainWindow;
                    if (w != null) w.RefreshEventsPublic();
                });
            }
            catch (Exception ex) { Log.Write("events refresh error: " + ex.Message); }
        }

        // Единый шлагбаум применений: схема, пресет, трей, горячие клавиши и события
        // делят один Interlocked-флаг, поэтому два применения не идут параллельно.
        static int applyingFlag;

        // Захватывает шлагбаум. false — другое применение уже выполняется.
        // Заодно гасим события: смена мониторов не должна зациклит применение.
        public static bool TryBeginApply(string source)
        {
            if (Interlocked.CompareExchange(ref applyingFlag, 1, 0) != 0)
            {
                Log.Write("apply already running, skipped source=" + source);
                return false;
            }
            EventManager.SetApplying(true);
            ApplyProgress.Begin(Loc.T("Применяю…"));
            return true;
        }

        // Освобождает шлагбаум и возвращает обработку событий в нормальный режим.
        public static void EndApply()
        {
            Interlocked.Exchange(ref applyingFlag, 0);
            EventManager.SetApplying(false);
            ApplyProgress.End();
        }

        public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons, Action<string> onFinished)
        {
            return ApplySchemeInBackground(p, source, withIcons, null, "-", true, true, onFinished);
        }

        public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,
                                                   string iconLayout, Action<string> onFinished)
        {
            return ApplySchemeInBackground(p, source, withIcons, iconLayout, "-", true, true, onFinished);
        }

        public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,
                                                   string iconLayout, string windowLayout, Action<string> onFinished)
        {
            return ApplySchemeInBackground(p, source, withIcons, iconLayout, windowLayout, true, true, onFinished);
        }

        // iconLayout — явная раскладка из библиотеки; загружается после пресета.
        // windowLayout — раскладка окон; "-" означает «окна не трогать».
        // Если схемы нет (p == null), применяются значки и/или окна.
        // applyBrightness/applyDimming — независимые переключатели; выключенный
        // переключатель оставляет текущее состояние монитора без изменений.
        public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,
                                                   string iconLayout, string windowLayout,
                                                   bool applyBrightness, bool applyDimming, Action<string> onFinished)
        {
            return ApplySchemeInBackground(p, source, withIcons, iconLayout, windowLayout,
                                           applyBrightness, applyDimming, true, onFinished);
        }

        static void RecordApplied(Scheme p, string iconLayout, string windows, bool monitorsOk, string appliedProfile)
        {
            // Неудачное применение (в т.ч. не применившиеся мониторы) ничего не фиксирует.
            if (!monitorsOk) return;
            bool hasIcons = !string.IsNullOrEmpty(iconLayout);
            bool hasWindows = !string.IsNullOrEmpty(windows) && windows != "-";
            // Временная схема телефона не должна попадать в LastKind/LastTargetName.
            if (p != null && p.name != null && p.name.StartsWith("__phone_apply_", StringComparison.Ordinal))
            {
                if (hasIcons || hasWindows)
                    AppliedState.RecordApply(null, null, iconLayout, windows, false, false, hasIcons, hasWindows);
                else
                    AppliedState.Touch();
                return;
            }
            bool hasProfile = !string.IsNullOrEmpty(appliedProfile);
            bool hasScheme = p != null && !string.IsNullOrEmpty(p.name);
            if (hasProfile || hasScheme || hasIcons || hasWindows)
            {
                AppliedState.RecordApply(appliedProfile, p != null ? p.name : null, iconLayout, windows,
                                         hasProfile, hasScheme, hasIcons, hasWindows);
            }
            else if (p != null)
            {
                AppliedState.Touch();
            }
        }

        public static bool ApplySchemeInBackground(Scheme p, string source, bool withIcons,
                                                   string iconLayout, string windowLayout,
                                                   bool applyBrightness, bool applyDimming, bool applyLayout, Action<string> onFinished,
                                                   string appliedProfile = null)
        {
            string wl = string.IsNullOrEmpty(windowLayout) ? "-" : windowLayout;
            if (p == null && string.IsNullOrEmpty(iconLayout) && wl == "-") return false;
            // Этап 74: предпроверка до шлагбаума и до захвата снимка Undo.
            if (!Precheck.EnsureReady(p, iconLayout, wl)) return false;
            string undoLabel = UndoStore.LabelFor(source, p != null ? p.name : "", iconLayout, wl);
            if (DemoMode.Enabled)
            {
                try
                {
                    string demo = DemoMode.StatusPrefix + (p == null ? Loc.T("Применение (демо)") : Loc.T("Схема") + ": " + p.name);
                    UndoCapture demoUndo = p != null ? UndoStore.Capture(undoLabel, true, false, false) : null;
                    if (p != null) DemoData.ApplyScheme(p, applyBrightness, applyDimming, applyLayout);
                    if (!string.IsNullOrEmpty(iconLayout)) { DemoData.AddLog("Значки (демо): " + iconLayout); demo += " → " + Loc.T("Значки") + ": " + iconLayout; }
                    if (wl != "-") { DemoData.AddLog("Окна (демо): " + wl); demo += " → " + Loc.T("Окна") + ": " + wl; }
                    if (demoUndo != null) UndoStore.Push(demoUndo);
                    DemoData.Notify();
                    Log.Write("DEMO apply scheme: " + demo);
                    RecordApplied(p, iconLayout, wl, true, appliedProfile);
                    if (onFinished != null)
                    {
                        try { Application.Current.Dispatcher.Invoke(delegate { onFinished(demo); }); }
                        catch (Exception ex) { Log.Write("demo apply callback error: " + ex.Message); }
                    }
                }
                catch (Exception ex) { Log.Write("demo apply error: " + ex); return false; }
                return true;
            }
            if (!TryBeginApply(source)) return false;
            ApplyProgress.SetLabel(Loc.T("Применяю: ") + undoLabel + "…");
            Log.Write("apply from " + source + ": " + (p == null ? iconLayout : p.name));
            Task.Run(delegate
            {
                string result = "";
                UndoCapture undoCapture = null;
                bool monitorsOk = true;
                bool anyChanged = false;
                bool applySucceeded = false;
                try
                {
                    undoCapture = UndoStore.Capture(undoLabel, p != null && (applyLayout || applyBrightness || applyDimming),
                        !string.IsNullOrEmpty(iconLayout), wl != "-");
                    if (p != null)
                    {
                        anyChanged = true;
                        // Снимок на UI-потоке: фон не должен зависеть от изменений интерфейса.
                        // Геометрия мониторов читается SchemeLayout.Load из .cfg схемы.
                        var ap = new Scheme
                        {
                            name = p.name, created = p.created,
                            applyBrightness = p.applyBrightness, applyDimming = p.applyDimming,
                            monitors = new List<MonitorRef>()
                        };
                        foreach (MonitorRef m in p.monitors)
                            ap.monitors.Add(new MonitorRef
                            {
                                name = m.name, shortId = m.shortId, monitorId = m.monitorId,
                                summary = m.summary, enabled = m.enabled, primary = m.primary,
                                brightness = m.brightness, dimming = m.dimming,
                                mode = m.mode ?? MirrorSchemePlanner.ExtendMode,
                                mirrorSource = m.mirrorSource
                            });
                        bool mirrorScheme = MonitorService.HasMirror(ap);
                        bool schemeApplied = true;
                        if (applyLayout)
                        {
                            result = MonitorService.ApplyScheme(ap);
                            // Full mirror extras only after confirmed topology success; invalid schemes
                            // and rolled-back mode=mirror must not receive brightness/dimming side effects.
                            schemeApplied = !mirrorScheme || result == MonitorService.MirrorAppliedMessage;
                            if (!schemeApplied)
                            {
                                monitorsOk = false;
                                Log.Write("apply step monitors: failed, icons/windows skipped");
                            }
                            else
                            {
                                // Этап 76: явная стабилизация между этапами «мониторы → значки → окна».
                                List<MonitorInfo> stable;
                                MonitorService.WaitStable(out stable);
                                Log.Write("apply step monitors: stable");
                            }
                        }
                        // Геометрия применена; теперь выборочно переносим значения
                        // яркости и затемнения на актуальные мониторы.
                        List<MonitorInfo> current = MonitorService.GetMonitors();
                        foreach (MonitorRef m in ap.monitors)
                        {
                            MonitorInfo mi = null;
                            if (!string.IsNullOrEmpty(m.monitorId))
                            {
                                foreach (MonitorInfo info in current)
                                    if (string.Equals(info.MonitorId, m.monitorId, StringComparison.Ordinal)) { mi = info; break; }
                            }
                            if (mi == null && !string.IsNullOrEmpty(m.name))
                            {
                                foreach (MonitorInfo info in current)
                                    if (string.Equals(info.Name, m.name, StringComparison.Ordinal)) { mi = info; break; }
                            }
                            if (mi == null && !string.IsNullOrEmpty(m.shortId))
                            {
                                foreach (MonitorInfo info in current)
                                    if (string.Equals(info.ShortId, m.shortId, StringComparison.Ordinal)) { mi = info; break; }
                            }
                            if (mi == null) continue;
                            if (!m.enabled) continue;
                            if (applyBrightness && schemeApplied)
                            {
                                if (m.brightness.HasValue)
                                    DisplayService.SetBrightness(mi, ClampDisplayValue(m.brightness.Value));
                            }
                            if (applyDimming && schemeApplied)
                            {
                                if (m.dimming.HasValue)
                                {
                                    int dim = ClampDisplayValue(m.dimming.Value);
                                    if (Application.Current != null)
                                        Application.Current.Dispatcher.Invoke(delegate { DimOverlayManager.Show(mi, dim); });
                                }
                            }
                        }
                        if (applyDimming && schemeApplied) DimOverlayManager.UpdateFocused();
                    }
                    if (!string.IsNullOrEmpty(iconLayout))
                    {
                        if (!monitorsOk)
                        {
                            Log.Write("apply step icons skipped: monitors not applied");
                            if (result.Length > 0) result += " → ";
                            result += Loc.T("Значки пропущены: мониторы не применились");
                        }
                        else
                        {
                            bool iconsChanged;
                            IconLayoutStore.Load(iconLayout, out iconsChanged);
                            if (iconsChanged)
                            {
                                anyChanged = true;
                                if (result.Length > 0) result += " → ";
                                result += Loc.T("DesktopOK icons: ") + iconLayout;
                            }
                            else Log.Write("apply icons: already matches, skipped (0 written)");
                        }
                    }
                    if (wl != "-")
                    {
                        if (!monitorsOk)
                        {
                            Log.Write("apply step windows skipped: monitors not applied");
                            if (result.Length > 0) result += " → ";
                            result += Loc.T("Окна пропущены: мониторы не применились");
                        }
                        else
                        {
                            WindowLayout layout = WindowLayoutStore.Load(wl);
                            if (layout == null) Log.Write("window layout not found: " + wl);
                            else
                            {
                                bool windowsChanged;
                                int moved = WindowLayoutStore.Restore(layout, out windowsChanged);
                                if (windowsChanged)
                                {
                                    anyChanged = true;
                                    if (result.Length > 0) result += " → ";
                                    result += Loc.T("Windows: ") + wl + " (" + moved + ")";
                                }
                                else Log.Write("apply windows: already matches, skipped");
                            }
                        }
                    }
                    if (p == null && !anyChanged)
                    {
                        result = Loc.T("Изменений не требуется.");
                        Log.Write("apply done: changes not required");
                    }
                    applySucceeded = true;
                }
                catch (Exception ex)
                {
                    Log.Write("ApplyPreset error: " + ex);
                    result = Loc.T("ОШИБКА: ") + ex.Message;
                }
                finally
                {
                    if (undoCapture != null && anyChanged) UndoStore.Push(undoCapture);
                    if (applySucceeded) RecordApplied(p, iconLayout, wl, monitorsOk, appliedProfile);
                    EndApply();
                    EventManager.SetApplying(false);
                    if (onFinished != null)
                    {
                        try { Application.Current.Dispatcher.Invoke(delegate { onFinished(result); }); }
                        catch (Exception ex) { Log.Write("apply callback error: " + ex); }
                    }
                }
            });
            return true;
        }

        // Статус от горячей клавиши: окно может быть в трее, тогда просто пишем в лог.
        public static void HotkeyStatus(string message)
        {
            try
            {
                Application app = Application.Current;
                if (app == null) return;
                if (!app.Dispatcher.CheckAccess())
                {
                    app.Dispatcher.BeginInvoke(new Action(delegate { HotkeyStatus(message); }));
                    return;
                }
                MainWindow w = app.MainWindow as MainWindow;
                if (w != null) w.SetStatusExternal(message);
            }
            catch (Exception ex) { Log.Write("hotkey status error: " + ex.Message); }
        }

        // Тема и язык задаются настройками. При смене пересоздаём окно: все кисти
        // в XAML — StaticResource, поэтому старое окно не перекрасилось бы.
        public static void ApplyResources()
        {
            Application app = Application.Current;
            if (app == null) return;
            app.Resources.MergedDictionaries.Clear();
            bool light = AppSettings.EffectiveTheme == "light";
            string src = light ? "Themes/Light.xaml" : "Themes/Dark.xaml";
            app.Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(src, UriKind.Relative) });
            // Этап 58: переопределения акцента и плотности списков поверх темы.
            string accent = AppSettings.Accent;
            string density = AppSettings.ListDensity;
            ResourceDictionary overrides = new ResourceDictionary();
            overrides["Accent"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                "#FF" + AppSettings.AccentColor(accent, light)));
            overrides["ListSel"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(
                "#FF" + AppSettings.ListSelColor(accent, light)));
            overrides["ListItemPadding"] = density == "compact"
                ? new Thickness(8, 3, 8, 3)
                : new Thickness(8, 6, 8, 6);
            overrides["ListItemMargin"] = new Thickness(0, 0, 0, 1);
            app.Resources.MergedDictionaries.Add(overrides);
        }

        public void SwitchTheme()
        {
            AppSettings.Theme = AppSettings.Theme == "light" ? "dark" : "light";
            ShortcutIcons.InvalidateAll();
            ApplyResources();
            RebuildUi();
        }

        public void SwitchLang()
        {
            AppSettings.Lang = AppSettings.English ? "ru" : "en";
            RebuildUi();
        }

        // Публичная обёртка для отложенного применения настроек из MainWindow.
        // Логика RebuildUi() (включая восстановление MainTabs.SelectedIndex) не меняется.
        public void RebuildUiPublic() { RebuildUi(); }

        void RebuildUi()
        {
            App w = this;
            MainWindow old = w.MainWindow as MainWindow;
            // Сохраняем открытую вкладку: окно пересоздаётся полностью.
            int idx = (old != null) ? old.MainTabs.SelectedIndex : -1;
            // При выключенном фоновом режиме закрытие окна завершает процесс.
            // На время пересоздания окна запрещаем выход, затем восстанавливаем режим.
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            try
            {
                if (old != null) old.Close();
                w.ShowMain();
            }
            finally
            {
                ShutdownMode = BackgroundActive
                    ? ShutdownMode.OnExplicitShutdown
                    : ShutdownMode.OnMainWindowClose;
            }
            MainWindow current = w.MainWindow as MainWindow;
            if (current != null && idx >= 0 && current.MainTabs.Items.Count > 0)
                current.MainTabs.SelectedIndex = Math.Min(idx, current.MainTabs.Items.Count - 1);
            if (tray != null) UpdateTrayText();
        }

        void UpdateTrayText()
        {
            if (themeItem != null)
                themeItem.Text = AppSettings.Theme == "light" ? Loc.T("Тема: светлая") : Loc.T("Тема: тёмная");
            if (langItem != null)
                langItem.Text = AppSettings.English ? Loc.T("Язык: English") : Loc.T("Язык: русский");
            if (exitItem != null) exitItem.Text = Loc.T("Выход");
            // Пункт «Открыть» — первый в меню.
            if (trayMenu != null && trayMenu.Items.Count > 0) trayMenu.Items[0].Text = Loc.T("Открыть");
            // Подсказка трея зависит от языка — обновляем сразу, не дожидаясь Changed.
            if (tray != null)
            {
                try { tray.Text = TrayBadge.BuildTooltip(); }
                catch (Exception ex) { Log.Write("tray tooltip update error: " + ex.Message); }
            }
        }

        void OnUnhandled(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Write("FATAL: " + e.Exception);
            string logPath = Path.Combine(Path.GetTempPath(), "DesktopSchematics.log");
            ThemedMessageBox.Show(
                Loc.T("Произошла непредвиденная ошибка. Подробности записаны в лог:\n") + logPath,
                Loc.T("Ошибка Desktop Schematics"), MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        public void ShowMain()
        {
            CloseTrayBrightness();
            MainWindow w = MainWindow as MainWindow;
            if (w == null || !w.IsLoaded)
            {
                w = new MainWindow();
                MainWindow = w;
                w.Show();
            }
            else
            {
                w.Show();
                if (w.WindowState == WindowState.Minimized) w.WindowState = WindowState.Normal;
                w.Activate();
            }
        }

        void UpdateTrayBadge()
        {
            try
            {
                Application app = Application.Current;
                if (app != null && app.Dispatcher != null && !app.Dispatcher.CheckAccess())
                {
                    app.Dispatcher.BeginInvoke(new Action(delegate { UpdateTrayBadge(); }));
                    return;
                }
            }
            catch (Exception ex) { Log.Write("tray badge dispatch error: " + ex.Message); return; }
            ApplyTrayBadge();
        }

        void ApplyTrayBadge()
        {
            if (tray == null) return;
            try
            {
                string key = (AppliedState.LastKind ?? "") + "|" + (AppliedState.LastTargetName ?? "");
                if (trayBadgeIcon == null || trayBadgeKey != key)
                {
                    System.Drawing.Icon next = TrayBadge.Create(TrayBadge.ColorForApplied());
                    System.Drawing.Icon old = trayBadgeIcon;
                    try
                    {
                        tray.Icon = next;
                    }
                    catch
                    {
                        // Присваивание не удалось: новую иконку освобождаем, кэш не трогаем.
                        try { next.Dispose(); } catch (Exception ex) { Log.Write("tray new icon dispose error: " + ex.Message); }
                        throw;
                    }
                    trayBadgeIcon = next;
                    trayBadgeKey = key;
                    if (old != null)
                    {
                        try { old.Dispose(); } catch (Exception ex) { Log.Write("tray old icon dispose error: " + ex.Message); }
                    }
                }
                else
                {
                    tray.Icon = trayBadgeIcon;
                }
                tray.Text = TrayBadge.BuildTooltip();
            }
            catch (Exception ex) { Log.Write("tray badge update error: " + ex.Message); }
        }

        void CreateTray()
        {
            // Повторное включение фона не должно оставлять предыдущий NotifyIcon.
            DisposeTray();
            tray = new NotifyIcon();
            trayBadgeKey = null;
            ApplyTrayBadge();
            AppliedState.Changed += UpdateTrayBadge;
            tray.Visible = true;
            tray.DoubleClick += delegate { ShowMain(); };
            tray.Click += delegate(object sender, EventArgs e)
            {
                MouseEventArgs me = e as MouseEventArgs;
                if (me == null || me.Button != MouseButtons.Left) return;
                if (trayBrightnessMenu != null)
                {
                    CloseTrayBrightness();
                    return;
                }
                trayBrightnessMenu = new ContextMenuStrip();
                StyleTrayMenu(trayBrightnessMenu);
                TrayMonitorMenu.FillItems(trayBrightnessMenu.Items, trayBrightnessMenu,
                    trayBrightnessMenu, AppSettings.Theme == "light", Log.Write);
                trayBrightnessMenu.Show(Cursor.Position);
            };

            trayMenu = new ContextMenuStrip();
            ApplyTrayColors();
            trayMenu.Items.Add(MakeItem(Loc.T("Открыть"), delegate { ShowMain(); }));
            trayMenu.Items.Add(new ToolStripSeparator());
            themeItem = MakeItem(Loc.T("Тема"), delegate { SwitchTheme(); });
            langItem = MakeItem(Loc.T("Язык"), delegate { SwitchLang(); });
            trayMenu.Items.Add(themeItem);
            trayMenu.Items.Add(langItem);
            trayMenu.Items.Add(new ToolStripSeparator());
            exitItem = MakeItem(Loc.T("Выход"), delegate
            {
                tray.Visible = false;
                Log.Write("=== exit (tray) ===");
                Shutdown();
            });
            trayMenu.Items.Add(exitItem);
            UpdateTrayText();

            trayMenu.Opening += delegate
            {
                ApplyTrayColors();
                UpdateTrayText();
                // Удаляем только динамические пункты с пресетами: всё между
                // разделителем после «Открыть» и пунктом «Тема».
                int themeIdx = trayMenu.Items.IndexOf(themeItem);
                for (int i = themeIdx - 1; i >= 2; i--)
                {
                    ToolStripItem old = trayMenu.Items[i];
                    trayMenu.Items.RemoveAt(i);
                    ToolStripMenuItem mi = old as ToolStripMenuItem;
                    if (mi != null && mi.HasDropDownItems)
                    {
                        while (mi.DropDownItems.Count > 0)
                        {
                            ToolStripItem child = mi.DropDownItems[0];
                            mi.DropDownItems.RemoveAt(0);
                            child.Dispose();
                        }
                    }
                    old.Dispose();
                }

                List<string> profileNames = new List<string>();
                foreach (ProfileBinding profileItem in ProfileStore.Load()) profileNames.Add(profileItem.name);
                int idx = 2;
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Профили"), profileNames, ApplyProfileFromTray, Loc.T("(нет профилей)"), StartGuestProfile));
                var presets = SchemeStore.LoadAll();
                List<string> presetNames = new List<string>();
                foreach (Scheme presetItem in presets) presetNames.Add(presetItem.name);
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Схемы"), presetNames, ApplySchemeFromTray, Loc.T("(нет схем)"), StartGuestScheme));
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Значки"),
                    IconLayoutStore.List(), ApplyIconLayoutFromTray));
                trayMenu.Items.Insert(idx++, MakeLayoutSubmenu(Loc.T("Окна"),
                    WindowLayoutStore.List(), ApplyWindowLayoutFromTray));
                trayMenu.Items.Insert(idx++, TrayMonitorMenu.Build(trayMenu, AppSettings.Theme == "light", Log.Write));
                trayMenu.Items.Insert(idx++, MakePauseSubmenu());
                if (GuestMode.IsActive)
                    trayMenu.Items.Insert(idx++, MakeItem(Loc.T("Вернуть гостевой режим"), delegate { GuestMode.ReturnNow(); }));
            };
            tray.ContextMenuStrip = trayMenu;
        }

        static void StyleTrayMenu(ContextMenuStrip menu)
        {
            bool light = AppSettings.Theme == "light";
            // Текст начинается у левого края: места под иконку/галочку не нужно.
            menu.BackColor = light ? System.Drawing.Color.FromArgb(0xF3, 0xF3, 0xF5)
                                   : System.Drawing.Color.FromArgb(0x1E, 0x1E, 0x20);
            menu.ForeColor = light ? System.Drawing.Color.FromArgb(0x1E, 0x1E, 0x22)
                                   : System.Drawing.Color.FromArgb(0xE1, 0xE1, 0xE1);
            // Текст начинается у левого края: места под иконку/галочку не нужно.
            menu.ShowImageMargin = false;
            menu.ShowCheckMargin = false;
            // Один рендерер для обеих тем: он рисует разделители на всю ширину.
            menu.Renderer = new TrayMenuRenderer(light);
        }

        void ApplyTrayColors()
        {
            bool light = AppSettings.Theme == "light";
            trayMenu.BackColor = light ? System.Drawing.Color.FromArgb(0xF3, 0xF3, 0xF5)
                                        : System.Drawing.Color.FromArgb(0x1E, 0x1E, 0x20);
            trayMenu.ForeColor = light ? System.Drawing.Color.FromArgb(0x1E, 0x1E, 0x22)
                                        : System.Drawing.Color.FromArgb(0xE1, 0xE1, 0xE1);
            // Текст начинается у левого края: места под иконку/галочку не нужно.
            trayMenu.ShowImageMargin = false;
            trayMenu.ShowCheckMargin = false;
            // Один рендерер для обеих тем: он рисует разделители на всю ширину.
            trayMenu.Renderer = new TrayMenuRenderer(light);
        }

        void CloseTrayBrightness()
        {
            if (trayBrightnessMenu == null) return;
            try { trayBrightnessMenu.Close(); } catch (Exception ex) { Log.Write("tray brightness menu close error: " + ex.Message); }
            while (trayBrightnessMenu.Items.Count > 0)
            {
                ToolStripItem item = trayBrightnessMenu.Items[0];
                trayBrightnessMenu.Items.RemoveAt(0);
                item.Dispose();
            }
            try { trayBrightnessMenu.Dispose(); } catch (Exception ex) { Log.Write("tray brightness menu dispose error: " + ex.Message); }
            trayBrightnessMenu = null;
        }

        static ToolStripMenuItem MakeItem(string text, EventHandler click, bool enabled = true)
        {
            var item = new ToolStripMenuItem(text);
            item.Enabled = enabled;
            if (click != null) item.Click += click;
            return item;
        }

        // Подменю со списком сохранённых раскладок (значки или окна).
        ToolStripMenuItem MakeLayoutSubmenu(string title, List<string> names, Action<string> onPick,
                                            string emptyText = null, Action<string, int> onGuestPick = null)
        {
            ToolStripMenuItem sub = new ToolStripMenuItem(title);
            sub.DropDown.BackColor = trayMenu.BackColor;
            sub.DropDown.ForeColor = trayMenu.ForeColor;
            ToolStripDropDownMenu subMenu = sub.DropDown as ToolStripDropDownMenu;
            if (subMenu != null)
            {
                subMenu.ShowImageMargin = false;
                subMenu.ShowCheckMargin = false;
            }
            if (string.IsNullOrEmpty(emptyText)) emptyText = Loc.T("(нет раскладок)");
            if (names == null || names.Count == 0)
            {
                sub.DropDownItems.Add(MakeItem(emptyText, null, false));
                return sub;
            }
            foreach (string n in names)
            {
                // Копия имени обязательна: замыкания C# 5 ловят переменную цикла.
                string picked = n;
                ToolStripMenuItem item = MakeItem(picked, delegate { onPick(picked); });
                if (onGuestPick != null)
                {
                    Action<string, int> guestPick = onGuestPick;
                    item.MouseUp += delegate(object s, MouseEventArgs e)
                    {
                        if (e.Button != MouseButtons.Right) return;
                        ShowGuestTimeMenu(picked, guestPick);
                    };
                }
                sub.DropDownItems.Add(item);
            }
            return sub;
        }

        // Этап 68: ПКМ по профилю/схеме в трее открывает выбор времени гостевого режима.
        void ShowGuestTimeMenu(string name, Action<string, int> onGuestPick)
        {
            var menu = new ContextMenuStrip();
            StyleTrayMenu(menu);
            menu.Items.Add(MakeItem(Loc.T("Гостевой режим") + ": «" + name + "»", null, false));
            menu.Items.Add(MakeItem(Loc.T("30 минут"), delegate { onGuestPick(name, 30); }));
            menu.Items.Add(MakeItem(Loc.T("1 час"), delegate { onGuestPick(name, 60); }));
            menu.Items.Add(MakeItem(Loc.T("2 часа"), delegate { onGuestPick(name, 120); }));
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(MakeItem(Loc.T("До выхода из системы"), delegate { onGuestPick(name, 0); }));
            if (GuestMode.IsActive)
            {
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(MakeItem(Loc.T("Вернуть гостевой режим"), delegate { GuestMode.ReturnNow(); }));
            }
            menu.Closed += delegate
            {
                try { menu.Dispose(); }
                catch (Exception ex) { Log.Write("guest menu dispose error: " + ex.Message); }
            };
            try { trayMenu.Close(); }
            catch (Exception ex) { Log.Write("tray close error: " + ex.Message); }
            menu.Show(System.Windows.Forms.Cursor.Position);
        }

        void StartGuestProfile(string name, int minutes)
        {
            bool ok = GuestMode.StartProfile(name, minutes, delegate { ApplyProfileFromTray(name); return true; });
            Log.Write("guest profile requested: " + name + " " + minutes + " " + ok);
        }

        void StartGuestScheme(string name, int minutes)
        {
            if (trayApplying) { Log.Write("guest scheme skipped (busy)"); return; }
            bool ok = GuestMode.StartScheme(name, minutes, delegate { ApplySchemeFromTray(name); return true; });
            Log.Write("guest scheme requested: " + name + " " + minutes + " " + ok);
        }

        // Этап 30: подменю паузы автоматизации в меню трея.
        ToolStripMenuItem MakePauseSubmenu()
        {
            ToolStripMenuItem sub = new ToolStripMenuItem(Loc.T("Пауза автоматизации"));
            sub.DropDown.BackColor = trayMenu.BackColor;
            sub.DropDown.ForeColor = trayMenu.ForeColor;
            ToolStripDropDownMenu subMenu = sub.DropDown as ToolStripDropDownMenu;
            if (subMenu != null)
            {
                subMenu.ShowImageMargin = false;
                subMenu.ShowCheckMargin = false;
            }
            TimeSpan? left = null;
            DateTime? until = AutomationPause.IsPaused ? AutomationPause.PausedUntil : null;
            if (until.HasValue) left = until.Value - DateTime.Now;
            string mark = AutomationPause.IsPaused ? "• " : "";
            string fifteen = mark + Loc.T("15 минут");
            if (until.HasValue && left.HasValue && left.Value.TotalMinutes >= 10 && left.Value.TotalMinutes < 20)
                fifteen = "✓ " + Loc.T("15 минут (осталось ") + Math.Max(0, (int)left.Value.TotalMinutes) + Loc.T(" мин)");
            sub.DropDownItems.Add(MakeItem(fifteen, delegate { AutomationPause.Pause(15); }));
            string thirty = Loc.T("30 минут");
            if (until.HasValue && left.HasValue && left.Value.TotalMinutes >= 20 && left.Value.TotalMinutes < 40)
                thirty = "✓ " + Loc.T("30 минут (осталось ") + Math.Max(0, (int)left.Value.TotalMinutes) + Loc.T(" мин)");
            sub.DropDownItems.Add(MakeItem(thirty, delegate { AutomationPause.Pause(30); }));
            string indefinite = Loc.T("До снятия вручную");
            if (AutomationPause.IsPaused && !until.HasValue) indefinite = "✓ " + indefinite;
            sub.DropDownItems.Add(MakeItem(indefinite, delegate { AutomationPause.Pause(0); }));
            sub.DropDownItems.Add(new ToolStripSeparator());
            sub.DropDownItems.Add(MakeItem(Loc.T("Снять паузу"), delegate { AutomationPause.Resume(); }, AutomationPause.IsPaused));
            return sub;
        }

        // Только значки: p == null заставляет ApplySchemeInBackground пропустить мониторы.
        void ApplyIconLayoutFromTray(string name)
        {
            ApplySchemeInBackground(null, "tray icons", true, name,
                delegate(string result) { Log.Write("tray icons applied: " + name + " " + result); });
        }

        void ApplySchemeFromTray(string name)
        {
            if (trayApplying) { Log.Write("tray apply уже выполняется"); return; }
            Scheme p = SchemeStore.LoadAll().Find(x => x.name == name);
            if (p == null) return;
            trayApplying = true;
            // Как у горячих клавиш и событий: стягиваем значки из пресета
            // и явную раскладку iconLayout, если она к нему привязана.
            if (!ApplySchemeInBackground(p, "tray", true, null,
                                         delegate(string result) { trayApplying = false; }))
            {
                trayApplying = false;
                Log.Write("tray apply skipped: " + p.name);
            }
        }

        // Профиль из трея: Apply-флаги уже учтены в ProfileStore.*Of.
        // Окно не создаётся — фоновый режим работает без MainWindow.
        static void ApplyProfileFromTray(string name)
        {
            ProfileBinding found = null;
            foreach (ProfileBinding profileItem in ProfileStore.Load())
                if (string.Equals(profileItem.name, name, StringComparison.Ordinal)) { found = profileItem; break; }
            if (found == null) { Log.Write("tray profile not found: " + name); return; }
            string schemeSource = ProfileStore.SchemeOf(found);
            string layoutScheme = ProfileStore.LayoutSchemeOf(found);
            string icons = ProfileStore.IconsOf(found);
            string windows = ProfileStore.WindowsOf(found);
            bool applyLayout = layoutScheme != ProfileStore.None;
            bool applyBrightness = found.ApplyBrightness && schemeSource != ProfileStore.None;
            bool applyDimming = found.ApplyDimming && schemeSource != ProfileStore.None;
            string schemeForApply = (applyLayout || applyBrightness || applyDimming) ? schemeSource : ProfileStore.None;
            if (schemeForApply == ProfileStore.None && icons == ProfileStore.None && windows == ProfileStore.None)
            {
                Log.Write("tray profile has no applied categories: " + name);
                return;
            }
            // У трея нет возможности задать модальный Yes/No: при расхождении
            // раскладки пропускаем применение и пишем причину в лог.
            CompatibilityResult compat = ProfileCompatibility.Check(found);
            if (!compat.Ok)
            {
                Log.Write("tray profile skipped (incompatible): " + name + " " + compat.Message);
                return;
            }
            if (compat.Warning) Log.Write("tray profile warning: " + name + " " + compat.Message);
            bool ok = ApplyBinding(schemeForApply, icons, windows, Loc.T("Профиль (трей): ") + name,
                                   applyBrightness, applyDimming, applyLayout,
                                   delegate(string s) { Log.Write(s); }, profileName: name);
            Log.Write("tray profile applied: " + name + " " + ok);
        }

        // Только окна: не трогаем мониторы и текущий пресет.
        async void ApplyWindowLayoutFromTray(string name)
        {
            try
            {
                WindowLayout layout = WindowLayoutStore.Load(name);
                if (layout == null)
                {
                    Log.Write("tray window layout not found: " + name);
                    return;
                }
                int moved = await WindowLayoutStore.RestoreAsync(layout);
                AppliedState.SetWindows(name);
                HotkeyStatus(Loc.T("Перемещено") + " " + moved);
                Log.Write("tray windows restored: " + name + " (" + moved + ")");
            }
            catch (Exception ex)
            {
                Log.Write("tray window restore error: " + ex);
            }
        }

        // Включение/выключение фонового режима («Работать в фоне»).
        // Включение поднимает трей и менеджеры в той же сессии, выключение — останавливает.
        public static void SetRunInBackground(bool on)
        {
            // Явное действие пользователя сбрасывает принуждение текущей сессии.
            ForceBackgroundSession = false;
            AppUiSettings.RunInBackground = on;
            if (Application.Current != null)
                Application.Current.ShutdownMode = on
                    ? ShutdownMode.OnExplicitShutdown
                    : ShutdownMode.OnMainWindowClose;
            if (!on)
            {
                StopBackgroundManagers();
                return;
            }
            if (managersStarted) return;
            try
            {
                StartBackgroundManagers();
            }
            catch (Exception ex)
            {
                // Безопасный откат: флаг сброшен, настройка сохранена. Менеджеры
                // поднимутся при следующем запуске — предупреждаем об этом.
                StopBackgroundManagers();
                string msg = Loc.T("Не удалось включить фоновый режим в этой сессии. Перезапустите программу.") +
                             " " + ex.Message;
                Log.Write("SetRunInBackground(true) failed: " + ex);
                HotkeyStatus(msg);
                try
                {
                    if (Application.Current != null && Application.Current.MainWindow != null)
                        ThemedMessageBox.Show(Application.Current.MainWindow, msg,
                            "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                catch (Exception ex2) { Log.Write("fatal message box error: " + ex2.Message); }
            }
        }

        // Закрытие главного окна при выключенном фоновом режиме завершает программу.
        public static void OnMainWindowClose()
        {
            if (Application.Current != null) Application.Current.Shutdown();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            running = false;
            // Сохраняем выбранное значение «Работать в фоне» при настоящем выходе
            // (в том числе через трей), не дожидаясь нажатия «Применить».
            MainWindow w = Application.Current.MainWindow as MainWindow;
            if (w != null) AppUiSettings.RunInBackground = w.SelectedRunInBackground;
            if (closingEvent != null) closingEvent.Set();
            try { if (wake != null) wake.Set(); } catch (Exception ex) { Log.Write("wake set error: " + ex.Message); }
            try { if (wakeTask != null) wakeTask.Wait(1000); } catch (Exception ex) { Log.Write("wake task wait error: " + ex.Message); }
            try { GuestMode.ReturnNow(); } catch (Exception ex) { Log.Write("guest exit rollback error: " + ex.Message); }
            // Останавливаем только реально запущенные менеджеры (идемпотентно).
            StopBackgroundManagers();
            DimOverlayManager.CloseAll();
            // Страховка: освободить трей, даже если флаг уже сброшен.
            DisposeTray();
            if (wake != null) wake.Dispose();
            if (closingEvent != null) closingEvent.Dispose();
            if (mutex != null)
            {
                try { mutex.ReleaseMutex(); } catch (Exception ex) { Log.Write("mutex release error: " + ex.Message); }
                mutex.Dispose();
            }
            Log.Write("=== exit ===");
            base.OnExit(e);
        }

        // Применение действия ярлыка: никакого показа окна и второго экземпляра.
        void ProcessShortcutTask()
        {
            string id;
            if (!ShortcutTask.TryRead(out id)) return;
            ShortcutEntry entry = ShortcutStore.Find(id);
            if (entry == null)
            {
                Log.Write("Shortcut task: unknown id " + id);
                ShortcutTask.Clear();
                return;
            }
            try
            {
                if (entry.Category == ShortcutStore.Profile) ApplyProfileFromTray(entry.Name);
                else if (entry.Category == ShortcutStore.Scheme) ApplySchemeFromTray(entry.Name);
                else if (entry.Category == ShortcutStore.Icons) ApplyIconLayoutFromTray(entry.Name);
                else if (entry.Category == ShortcutStore.Windows) ApplyWindowLayoutFromTray(entry.Name);
            }
            catch (Exception ex) { Log.Write("Shortcut task apply error: " + ex.Message); }
            ShortcutTask.Clear();
        }
    }
}
