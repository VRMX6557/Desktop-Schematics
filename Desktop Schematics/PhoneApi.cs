using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows;

namespace MonitorPresets
{
    // TCP API для мобильного приложения: CRUD, мониторы, сценарии, яркость, превью.
    // Только данные и безопасные операции; визуальный интерфейс ПК не меняется.
    public static class PhoneApi
    {
        static JavaScriptSerializer Js()
        {
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        }

        static string B64(string s)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(s ?? ""));
        }

        static string FromB64(string s)
        {
            try { return Encoding.UTF8.GetString(Convert.FromBase64String(s ?? "")); }
            catch { return ""; }
        }

        static void Reply(StreamWriter w, string s)
        {
            try { w.WriteLine(s); w.Flush(); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
        }

        static string DecodeName(string b64)
        {
            return FromB64(b64).Trim();
        }

        static void SendBlob(StreamWriter w, string tag, string data)
        {
            const int chunk = 24000;
            if (data == null) data = "";
            for (int i = 0; i < data.Length; i += chunk)
            {
                int len = Math.Min(chunk, data.Length - i);
                w.WriteLine(tag + "|" + data.Substring(i, len));
            }
            w.WriteLine("END;" + tag);
            w.Flush();
        }

        static void RefreshUi(string kind)
        {
            try
            {
                Application app = Application.Current;
                if (app == null) return;
                app.Dispatcher.BeginInvoke(new Action(delegate
                {
                    try
                    {
                        MainWindow mw = app.MainWindow as MainWindow;
                        if (mw != null) mw.PhoneRefresh(kind);
                    }
                    catch (Exception ex) { Log.Write("phone refresh UI error: " + ex.Message); }
                }));
            }
            catch (Exception ex) { Log.Write("phone refresh error: " + ex.Message); }
        }

        static void RefreshUiAll()
        {
            RefreshUi("all");
        }

        public static bool TryHandle(string cmd, string arg, StreamWriter writer)
        {
            try
            {
                if (cmd == "SCENARIOS_GET") { HandleScenariosGet(writer); return true; }
                if (cmd == "HOTKEYS_SAVE") { HandleHotkeysSave(arg, writer); return true; }
                if (cmd == "EVENTS_SAVE") { HandleEventsSave(arg, writer); return true; }
                if (cmd == "EVENT_RUN") { HandleEventRun(arg, writer); return true; }
                if (cmd == "HOTKEY_RUN") { HandleHotkeyRun(arg, writer); return true; }
                if (cmd == "EVENT_HISTORY_CLEAR") { HandleHistoryClear(writer); return true; }
                if (cmd == "PROFILE_GET") { HandleProfileGet(arg, writer); return true; }
                if (cmd == "PROFILE_SAVE") { HandleProfileSave(arg, writer); return true; }
                if (cmd == "PROFILE_RENAME") { HandleProfileRename(arg, writer); return true; }
                if (cmd == "PROFILE_DUPLICATE") { HandleProfileDuplicate(arg, writer); return true; }
                if (cmd == "PROFILE_DELETE") { HandleProfileDelete(arg, writer); return true; }
                if (cmd == "SCHEME_RENAME") { HandleSchemeRename(arg, writer); return true; }
                if (cmd == "SCHEME_DUPLICATE") { HandleSchemeDuplicate(arg, writer); return true; }
                if (cmd == "SCHEME_DELETE") { HandleSchemeDelete(arg, writer); return true; }
                if (cmd == "ICON_RENAME") { HandleIconRename(arg, writer); return true; }
                if (cmd == "ICON_DUPLICATE") { HandleIconDuplicate(arg, writer); return true; }
                if (cmd == "ICON_DELETE") { HandleIconDelete(arg, writer); return true; }
                if (cmd == "ICON_CAPTURE") { HandleIconCapture(arg, writer); return true; }
                if (cmd == "WINDOW_RENAME") { HandleWindowRename(arg, writer); return true; }
                if (cmd == "WINDOW_DUPLICATE") { HandleWindowDuplicate(arg, writer); return true; }
                if (cmd == "WINDOW_DELETE") { HandleWindowDelete(arg, writer); return true; }
                if (cmd == "WINDOW_CAPTURE") { HandleWindowCapture(arg, writer); return true; }
                if (cmd == "MONITORS_APPLY") { HandleMonitorsApply(arg, writer); return true; }
                if (cmd == "MONITORS_SAVE") { HandleMonitorsSave(arg, writer); return true; }
                if (cmd == "GET_BRIGHTNESS") { HandleGetBrightness(writer); return true; }
                if (cmd == "SET_BRIGHTNESS") { HandleSetBrightness(arg, writer); return true; }
                if (cmd == "SET_DIMMING") { HandleSetDimming(arg, writer); return true; }
                if (cmd == "PROFILE_CHECK") { HandleProfileCheck(arg, writer); return true; }
                if (cmd == "PREVIEW_GET") { HandlePreviewGet(arg, writer); return true; }
            }
            catch (Exception ex)
            {
                Log.Write("PhoneApi " + cmd + " error: " + ex.Message);
                Reply(writer, "ERR;" + ex.Message.Replace("\r", " ").Replace("\n", " "));
                return true;
            }
            return false;
        }

        // ---------- scenarios ----------

        class ScenarioBundle
        {
            public List<HotkeyBinding> hotkeys { get; set; }
            public List<EventBinding> events { get; set; }
            public List<EventRecord> history { get; set; }
        }

        static void HandleScenariosGet(StreamWriter w)
        {
            EventStoreData data = EventStore.Load();
            var bundle = new ScenarioBundle
            {
                hotkeys = HotkeyStore.Load() ?? new List<HotkeyBinding>(),
                events = data != null && data.rules != null ? data.rules : new List<EventBinding>(),
                history = data != null && data.history != null ? data.history : new List<EventRecord>()
            };
            SendBlob(w, "SCENARIOS_CHUNK", B64(Js().Serialize(bundle)));
        }

        static void HandleHotkeysSave(string arg, StreamWriter w)
        {
            string json = FromB64(arg);
            List<HotkeyBinding> items = Js().Deserialize<List<HotkeyBinding>>(json);
            if (items == null) items = new List<HotkeyBinding>();
            var used = new List<string>();
            foreach (HotkeyBinding b in items)
            {
                if (b == null) continue;
                if (string.IsNullOrEmpty(b.combo)) { Reply(w, "ERR;missing_combo"); return; }
                int mods; System.Windows.Input.Key key;
                if (!HotkeyStore.TryParse(b.combo, out mods, out key)) { Reply(w, "ERR;bad_combo|" + b.combo); return; }
                foreach (string u in used)
                    if (string.Equals(u, b.combo, StringComparison.OrdinalIgnoreCase)) { Reply(w, "ERR;duplicate_combo|" + b.combo); return; }
                used.Add(b.combo);
            }
            HotkeyStore.Save(items);
            try { HotkeyManager.Reload(); } catch (Exception ex) { Log.Write("phone hotkey reload: " + ex.Message); }
            RefreshUi("hotkeys");
            Reply(w, "OK;saved_hotkeys=" + items.Count);
        }

        static void HandleEventsSave(string arg, StreamWriter w)
        {
            string json = FromB64(arg);
            List<EventBinding> rules = Js().Deserialize<List<EventBinding>>(json);
            if (rules == null) rules = new List<EventBinding>();
            List<string> errors = new List<string>();
            foreach (EventBinding r in rules)
            {
                if (r == null) continue;
                if (Array.IndexOf(EventStore.Types, r.type) < 0) { Reply(w, "ERR;bad_event_type|" + (r.type ?? "")); return; }
                string err = EventStore.Validate(r, SchemeStore.LoadAll().Select(x => x.name).ToList());
                if (!string.IsNullOrEmpty(err)) errors.Add(err);
            }
            if (errors.Count > 0) { Reply(w, "ERR;validation|" + string.Join("; ", errors.ToArray())); return; }
            EventStoreData old = EventStore.Load();
            EventStore.Save(rules, old != null && old.history != null ? old.history : new List<EventRecord>());
            EventStore.Reload();
            try { EventManager.Reload(); } catch (Exception ex) { Log.Write("phone event reload: " + ex.Message); }
            RefreshUi("events");
            Reply(w, "OK;saved_events=" + rules.Count);
        }

        static void HandleEventRun(string arg, StreamWriter w)
        {
            EventBinding e = Js().Deserialize<EventBinding>(FromB64(arg));
            if (e == null) { Reply(w, "ERR;bad_event"); return; }
            bool ok = App.RunEventRuleNow(e);
            Reply(w, ok ? "OK;event_started" : "ERR;busy");
        }

        static void HandleHotkeyRun(string arg, StreamWriter w)
        {
            HotkeyBinding h = Js().Deserialize<HotkeyBinding>(FromB64(arg));
            if (h == null) { Reply(w, "ERR;bad_hotkey"); return; }
            bool ok = App.RunHotkeyNow(h);
            Reply(w, ok ? "OK;hotkey_started" : "ERR;busy");
        }

        static void HandleHistoryClear(StreamWriter w)
        {
            EventStoreData d = EventStore.Load();
            EventStore.Save(d != null && d.rules != null ? d.rules : new List<EventBinding>(), new List<EventRecord>());
            EventStore.Reload();
            RefreshUi("events");
            Reply(w, "OK;history_cleared");
        }

        // ---------- profiles ----------

        static int FindProfileIndex(List<ProfileBinding> list, string name)
        {
            for (int i = 0; i < list.Count; i++)
                if (list[i] != null && string.Equals(list[i].name, name, StringComparison.OrdinalIgnoreCase)) return i;
            return -1;
        }

        static void HandleProfileGet(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            ProfileBinding p = null;
            foreach (ProfileBinding item in ProfileStore.Load())
                if (item != null && string.Equals(item.name, name, StringComparison.OrdinalIgnoreCase)) { p = item; break; }
            if (p == null) { Reply(w, "ERR;not_found|" + name); return; }
            Reply(w, "PROFILE_JSON|" + B64(Js().Serialize(p)));
        }

        static void HandleProfileSave(string arg, StreamWriter w)
        {
            ProfileBinding p = Js().Deserialize<ProfileBinding>(FromB64(arg));
            if (p == null) { Reply(w, "ERR;bad_profile"); return; }
            string err = ProfileStore.Validate(p);
            if (!string.IsNullOrEmpty(err)) { Reply(w, "ERR;validation|" + err); return; }
            p.name = p.name.Trim();
            if (p.scheme == null) p.scheme = ProfileStore.None;
            if (p.icons == null) p.icons = ProfileStore.None;
            if (p.windows == null) p.windows = ProfileStore.None;
            List<ProfileBinding> list = ProfileStore.Load();
            int idx = FindProfileIndex(list, p.name);
            if (idx >= 0) list[idx] = p; else list.Add(p);
            ProfileStore.Save(list);
            RefreshUi("profiles");
            Reply(w, "OK;saved_profile=" + p.name);
        }

        static void HandleProfileRename(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            if (newName.Length == 0) { Reply(w, "ERR;missing_name"); return; }
            List<ProfileBinding> list = ProfileStore.Load();
            int idx = FindProfileIndex(list, oldName);
            if (idx < 0) { Reply(w, "ERR;not_found|" + oldName); return; }
            if (FindProfileIndex(list, newName) >= 0 && !string.Equals(oldName, newName, StringComparison.OrdinalIgnoreCase))
            { Reply(w, "ERR;exists|" + newName); return; }
            list[idx].name = newName;
            ProfileStore.Save(list);
            RefreshUi("profiles");
            Reply(w, "OK;renamed_profile=" + newName);
        }

        static void HandleProfileDuplicate(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            List<ProfileBinding> list = ProfileStore.Load();
            int idx = FindProfileIndex(list, oldName);
            if (idx < 0) { Reply(w, "ERR;not_found|" + oldName); return; }
            if (newName.Length == 0) newName = oldName + " (копия)";
            if (FindProfileIndex(list, newName) >= 0) { Reply(w, "ERR;exists|" + newName); return; }
            ProfileBinding copy = Js().Deserialize<ProfileBinding>(Js().Serialize(list[idx]));
            copy.name = newName;
            list.Add(copy);
            ProfileStore.Save(list);
            RefreshUi("profiles");
            Reply(w, "OK;duplicated_profile=" + newName);
        }

        static void HandleProfileDelete(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            List<ProfileBinding> list = ProfileStore.Load();
            int removed = list.RemoveAll(delegate(ProfileBinding p) { return p != null && string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase); });
            if (removed == 0) { Reply(w, "ERR;not_found|" + name); return; }
            ProfileStore.Save(list);
            try { ShortcutStore.Remove(ShortcutStore.Profile, name); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("profiles");
            Reply(w, "OK;deleted_profile=" + name);
        }

        // ---------- schemes ----------

        static string CfgPath(string name)
        {
            return Path.Combine(SchemeStore.Dir(), Tools.SafeName(name) + ".cfg");
        }

        static void HandleSchemeRename(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            Scheme sc = SchemeStore.FindScheme(oldName);
            if (sc == null) { Reply(w, "ERR;not_found|" + oldName); return; }
            if (newName.Length == 0) { Reply(w, "ERR;missing_name"); return; }
            if (SchemeStore.FindScheme(newName) != null && !string.Equals(oldName, newName, StringComparison.OrdinalIgnoreCase))
            { Reply(w, "ERR;exists|" + newName); return; }
            SchemeStore.Rename(sc, newName);
            try { ShortcutStore.Remove(ShortcutStore.Scheme, oldName); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("schemes");
            Reply(w, "OK;renamed_scheme=" + newName);
        }

        static void HandleSchemeDuplicate(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            Scheme sc = SchemeStore.FindScheme(oldName);
            if (sc == null) { Reply(w, "ERR;not_found|" + oldName); return; }
            if (newName.Length == 0) newName = oldName + " (копия)";
            if (SchemeStore.FindScheme(newName) != null) { Reply(w, "ERR;exists|" + newName); return; }
            List<Scheme> all = SchemeStore.LoadAll();
            Scheme copy = Js().Deserialize<Scheme>(Js().Serialize(sc));
            copy.name = newName;
            copy.order = all.Count;
            SchemeStore.Save(copy);
            try
            {
                string oldCfg = CfgPath(oldName);
                if (File.Exists(oldCfg)) File.Copy(oldCfg, CfgPath(newName), true);
            }
            catch (Exception ex) { Log.Write("scheme duplicate cfg: " + ex.Message); }
            RefreshUi("schemes");
            Reply(w, "OK;duplicated_scheme=" + newName);
        }

        static void HandleSchemeDelete(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            if (SchemeStore.FindScheme(name) == null) { Reply(w, "ERR;not_found|" + name); return; }
            SchemeStore.Delete(name);
            try { ShortcutStore.Remove(ShortcutStore.Scheme, name); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("schemes");
            Reply(w, "OK;deleted_scheme=" + name);
        }

        // ---------- icons / windows ----------

        static void HandleIconRename(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            IconLayoutStore.Rename(oldName, newName);
            try { ShortcutStore.Remove(ShortcutStore.Icons, oldName); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("icons");
            Reply(w, "OK;renamed_icon=" + newName);
        }

        static void HandleIconDuplicate(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            if (newName.Length == 0) newName = oldName + " (копия)";
            if (IconLayoutStore.List().Contains(newName)) { Reply(w, "ERR;exists|" + newName); return; }
            IconLayoutStore.Save(newName, IconLayoutStore.PathOf(oldName));
            RefreshUi("icons");
            Reply(w, "OK;duplicated_icon=" + newName);
        }

        static void HandleIconDelete(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            IconLayoutStore.Delete(name);
            try { ShortcutStore.Remove(ShortcutStore.Icons, name); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("icons");
            Reply(w, "OK;deleted_icon=" + name);
        }

        static void HandleIconCapture(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            if (name.Length == 0) name = "PhoneIcons_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (IconLayoutStore.List().Contains(name)) { Reply(w, "ERR;exists|" + name); return; }
            string path = IconLayoutStore.PathOf(name);
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            bool ok = DesktopIcons.IconsSave(path);
            Reply(w, ok ? ("OK;captured_icon=" + name) : "ERR;save_icons_failed");
            if (ok) RefreshUi("icons");
        }

        static void HandleWindowRename(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            WindowLayoutStore.Rename(oldName, newName);
            try { ShortcutStore.Remove(ShortcutStore.Windows, oldName); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("windows");
            Reply(w, "OK;renamed_window=" + newName);
        }

        static void HandleWindowDuplicate(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string oldName = DecodeName(parts[0]);
            string newName = DecodeName(parts[1]);
            WindowLayout src = WindowLayoutStore.Load(oldName);
            if (src == null) { Reply(w, "ERR;not_found|" + oldName); return; }
            if (newName.Length == 0) newName = oldName + " (копия)";
            if (WindowLayoutStore.List().Contains(newName)) { Reply(w, "ERR;exists|" + newName); return; }
            WindowLayout copy = Js().Deserialize<WindowLayout>(Js().Serialize(src));
            copy.Name = newName;
            WindowLayoutStore.Save(copy);
            RefreshUi("windows");
            Reply(w, "OK;duplicated_window=" + newName);
        }

        static void HandleWindowDelete(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            WindowLayoutStore.Delete(name);
            try { ShortcutStore.Remove(ShortcutStore.Windows, name); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            RefreshUi("windows");
            Reply(w, "OK;deleted_window=" + name);
        }

        static void HandleWindowCapture(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            if (name.Length == 0) name = "PhoneWindows_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
            if (WindowLayoutStore.List().Contains(name)) { Reply(w, "ERR;exists|" + name); return; }
            WindowLayoutStore.CaptureCurrent(name);
            RefreshUi("windows");
            Reply(w, "OK;captured_window=" + name);
        }

        // ---------- monitors ----------

        class MonitorPayload
        {
            public string name { get; set; }
            public string shortId { get; set; }
            public string monitorId { get; set; }
            public string label { get; set; }
            public int width { get; set; }
            public int height { get; set; }
            public int freq { get; set; }
            public int orient { get; set; }
            public int posX { get; set; }
            public int posY { get; set; }
            public bool enabled { get; set; }
            public bool primary { get; set; }
            public string mode { get; set; }
            public string mirrorSource { get; set; }
            public int? brightness { get; set; }
            public int? dimming { get; set; }
        }

        class MonitorsPayload
        {
            public string name { get; set; }
            public bool applyBrightness { get; set; }
            public bool applyDimming { get; set; }
            public List<MonitorPayload> monitors { get; set; }
        }

        static List<EditableMonitor> BuildEditable(MonitorsPayload p)
        {
            var list = new List<EditableMonitor>();
            if (p == null || p.monitors == null) return list;
            foreach (MonitorPayload mp in p.monitors)
            {
                if (mp == null || string.IsNullOrEmpty(mp.name)) continue;
                var em = new EditableMonitor();
                em.Info = new MonitorInfo
                {
                    Name = mp.name,
                    ShortId = mp.shortId ?? "",
                    MonitorId = mp.monitorId ?? "",
                    MonitorName = mp.label ?? "",
                    Width = mp.width,
                    Height = mp.height,
                    Freq = mp.freq,
                    PosX = mp.posX,
                    PosY = mp.posY,
                    HasMode = mp.width > 0 && mp.height > 0,
                    HasPosition = true,
                    OrientationText = mp.orient == 1 ? "90 Degrees" : mp.orient == 2 ? "180 Degrees" : mp.orient == 3 ? "270 Degrees" : "Default",
                    Active = mp.enabled,
                    Primary = mp.primary && mp.enabled
                };
                em.X = mp.posX;
                em.Y = mp.posY;
                em.Freq = mp.freq;
                em.OrientIndex = Math.Max(0, Math.Min(3, mp.orient));
                em.Primary = mp.primary && mp.enabled;
                em.Enabled = mp.enabled;
                em.HasPosition = true;
                em.Mode = string.IsNullOrEmpty(mp.mode) ? MirrorSchemePlanner.ExtendMode : mp.mode;
                em.MirrorSource = mp.mirrorSource ?? "";
                em.Brightness = mp.brightness.HasValue ? mp.brightness.Value : 100;
                em.Dimming = mp.dimming.HasValue ? mp.dimming.Value : 100;
                em.BrightnessOn = mp.brightness.HasValue;
                em.DimmingOn = mp.dimming.HasValue;
                list.Add(em);
            }
            return list;
        }

        static Scheme BuildScheme(MonitorsPayload p, string name)
        {
            List<EditableMonitor> ems = BuildEditable(p);
            var refs = new List<MonitorRef>();
            foreach (EditableMonitor em in ems)
            {
                string id = !string.IsNullOrEmpty(em.Info.ShortId) ? em.Info.ShortId : em.Info.Name;
                refs.Add(new MonitorRef
                {
                    name = em.Info.Name,
                    shortId = id,
                    monitorId = em.Info.MonitorId ?? "",
                    summary = string.Format("{0}  {1}  @{2} Hz  {3}, {4}{5}",
                        id, em.Info.Width > 0 && em.Info.Height > 0 ? (em.Info.Width + "×" + em.Info.Height) : "—",
                        em.Freq, em.X, em.Y, em.Primary && em.Enabled ? "  [основной]" : ""),
                    enabled = em.Enabled,
                    primary = em.Primary && em.Enabled && MirrorSchemePlanner.IsExtend(em.Mode),
                    brightness = em.BrightnessOn ? (int?)Math.Max(0, Math.Min(100, em.Brightness)) : null,
                    dimming = em.DimmingOn ? (int?)Math.Max(0, Math.Min(100, em.Dimming)) : null,
                    mode = MirrorSchemePlanner.IsMirror(em.Mode) ? MirrorSchemePlanner.MirrorMode : MirrorSchemePlanner.ExtendMode,
                    mirrorSource = em.MirrorSource ?? ""
                });
            }
            var s = new Scheme
            {
                name = name,
                created = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                order = SchemeStore.LoadAll().Count,
                monitors = refs,
                applyBrightness = p.applyBrightness,
                applyDimming = p.applyDimming
            };
            return s;
        }

        static void SaveLabels(MonitorsPayload p)
        {
            if (p == null || p.monitors == null) return;
            foreach (MonitorPayload mp in p.monitors)
            {
                if (mp == null || string.IsNullOrEmpty(mp.label)) continue;
                string key = !string.IsNullOrEmpty(mp.monitorId) ? mp.monitorId : mp.shortId;
                if (string.IsNullOrEmpty(key)) continue;
                try { Tools.SaveName(key, mp.label.Trim()); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
            }
        }

        static void HandleMonitorsSave(string arg, StreamWriter w)
        {
            MonitorsPayload p = Js().Deserialize<MonitorsPayload>(FromB64(arg));
            if (p == null || string.IsNullOrEmpty(p.name)) { Reply(w, "ERR;missing_name"); return; }
            p.name = p.name.Trim();
            if (p.name.Length == 0) { Reply(w, "ERR;missing_name"); return; }
            if (SchemeStore.FindScheme(p.name) != null) { Reply(w, "ERR;exists|" + p.name); return; }
            SaveLabels(p);
            List<EditableMonitor> ems = BuildEditable(p);
            if (ems.Count == 0) { Reply(w, "ERR;no_monitors"); return; }
            Scheme s = BuildScheme(p, p.name);
            try
            {
                SchemeLayout.SaveConfig(s, ems);
                SchemeStore.Save(s);
            }
            catch (Exception ex) { Reply(w, "ERR;" + ex.Message); return; }
            RefreshUi("schemes");
            Reply(w, "OK;saved_scheme=" + p.name);
        }

        static void HandleMonitorsApply(string arg, StreamWriter w)
        {
            MonitorsPayload p = Js().Deserialize<MonitorsPayload>(FromB64(arg));
            if (p == null || p.monitors == null || p.monitors.Count == 0) { Reply(w, "ERR;no_monitors"); return; }
            SaveLabels(p);
            List<EditableMonitor> ems = BuildEditable(p);
            string tempName = "__phone_apply_" + Guid.NewGuid().ToString("N");
            Scheme s = BuildScheme(p, tempName);
            try { SchemeLayout.SaveConfig(s, ems); }
            catch (Exception ex) { Reply(w, "ERR;" + ex.Message); return; }

            ManualResetEvent done = new ManualResetEvent(false);
            string result = "";
            bool started = App.ApplySchemeInBackground(s, "phone", false, null, "-", true, true, true, delegate(string msg)
            {
                try
                {
                    result = msg ?? "";
                    string cfg = CfgPath(tempName);
                    if (File.Exists(cfg)) File.Delete(cfg);
                    done.Set();
                }
                catch (Exception ex) { Log.Write("phone monitors apply cleanup: " + ex.Message); }
            });
            if (!started)
            {
                try { string cfg = CfgPath(tempName); if (File.Exists(cfg)) File.Delete(cfg); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
                Reply(w, "ERR;busy");
                return;
            }
            if (done.WaitOne(25000)) Reply(w, "OK;applied|" + (result ?? "").Replace("\r", " ").Replace("\n", " "));
            else Reply(w, "OK;applying|Применение запущено");
        }

        // ---------- brightness / dimming ----------

        class BrightnessItem
        {
            public string name { get; set; }
            public string shortId { get; set; }
            public string label { get; set; }
            public int brightness { get; set; }
            public int dimming { get; set; }
            public bool supported { get; set; }
            public string kind { get; set; }
        }

        static MonitorInfo FindActiveMonitor(string name)
        {
            foreach (MonitorInfo m in MonitorService.GetMonitors())
            {
                if (m == null) continue;
                if (string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(m.ShortId, name, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(m.MonitorId, name, StringComparison.OrdinalIgnoreCase))
                    return m;
            }
            return null;
        }

        static void HandleGetBrightness(StreamWriter w)
        {
            var items = new List<BrightnessItem>();
            foreach (MonitorInfo m in MonitorService.GetMonitors())
            {
                if (m == null || m.Disconnected) continue;
                BrightnessInfo bi = DisplayService.GetBrightnessInfo(m);
                int dim = 100;
                try { dim = DimOverlayManager.GetDimming(m); } catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
                string label = m.ShortId;
                try
                {
                    var names = Tools.LoadNames();
                    string key = !string.IsNullOrEmpty(m.MonitorId) ? m.MonitorId : m.ShortId;
                    string custom;
                    if (names != null && !string.IsNullOrEmpty(key) && names.TryGetValue(key, out custom) && !string.IsNullOrEmpty(custom))
                        label = custom;
                    else if (!string.IsNullOrEmpty(m.MonitorName)) label = m.MonitorName;
                }
                catch (Exception ex) { Log.Write("PhoneApi: " + ex.Message); }
                items.Add(new BrightnessItem
                {
                    name = m.Name, shortId = m.ShortId, label = label,
                    brightness = bi.Current >= 0 ? bi.Current : 100,
                    dimming = dim,
                    supported = bi.Kind != BrightnessKind.None,
                    kind = DisplayService.KindText(bi.Kind)
                });
            }
            Reply(w, "BRIGHTNESS|" + B64(Js().Serialize(items)));
        }

        static void HandleSetBrightness(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split('|');
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string name = DecodeName(parts[0]);
            int val;
            if (!int.TryParse(parts[1], out val)) { Reply(w, "ERR;bad_value"); return; }
            val = Math.Max(0, Math.Min(100, val));
            MonitorInfo m = FindActiveMonitor(name);
            if (m == null) { Reply(w, "ERR;not_found|" + name); return; }
            bool ok = DisplayService.SetBrightness(m, val);
            Reply(w, ok ? "OK;brightness=" + val : "ERR;unsupported");
        }

        static void HandleSetDimming(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split('|');
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string name = DecodeName(parts[0]);
            int val;
            if (!int.TryParse(parts[1], out val)) { Reply(w, "ERR;bad_value"); return; }
            val = Math.Max(0, Math.Min(100, val));
            MonitorInfo m = FindActiveMonitor(name);
            if (m == null) { Reply(w, "ERR;not_found|" + name); return; }
            try
            {
                if (Application.Current != null) Application.Current.Dispatcher.Invoke(new Action(delegate { DimOverlayManager.Show(m, val); }));
                else DimOverlayManager.Show(m, val);
                Reply(w, "OK;dimming=" + val);
            }
            catch (Exception ex) { Reply(w, "ERR;" + ex.Message); }
        }

        // ---------- preview / compatibility ----------

        static void HandleProfileCheck(string arg, StreamWriter w)
        {
            string name = DecodeName(arg);
            ProfileBinding p = null;
            foreach (ProfileBinding item in ProfileStore.Load())
                if (item != null && string.Equals(item.name, name, StringComparison.OrdinalIgnoreCase)) { p = item; break; }
            if (p == null) { Reply(w, "ERR;not_found|" + name); return; }
            CompatibilityResult res = ProfileCompatibility.Check(p);
            var obj = new Dictionary<string, object>();
            obj["ok"] = res.Ok;
            obj["warning"] = res.Warning;
            obj["message"] = res.Message ?? "";
            Reply(w, "CHECK|" + B64(Js().Serialize(obj)));
        }

        static string PreviewPath(string kind, string name)
        {
            string k = (kind ?? "").Trim().ToLowerInvariant();
            if (k == "scheme" || k == "screenshot") return DesktopCapture.PathOf(name);
            if (k == "icons" || k == "icon") return IconLayoutStore.ShotPathOf(name);
            if (k == "windows" || k == "window") return WindowLayoutStore.ShotPathOf(name);
            return null;
        }

        static void HandlePreviewGet(string arg, StreamWriter w)
        {
            string[] parts = (arg ?? "").Split(new char[] { '|' }, 2);
            if (parts.Length < 2) { Reply(w, "ERR;bad_args"); return; }
            string kind = parts[0].Trim();
            string name = DecodeName(parts[1]);
            string path = PreviewPath(kind, name);
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) { Reply(w, "ERR;not_found"); return; }
            try
            {
                byte[] bytes = File.ReadAllBytes(path);
                SendBlob(w, "PREVIEW_CHUNK", Convert.ToBase64String(bytes));
            }
            catch (Exception ex) { Reply(w, "ERR;" + ex.Message); }
        }
    }
}
