using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;

namespace MonitorPresets
{
    public class ConnectionDevice
    {
        public string Name;
        public string Ip;
        public int Port;
        public bool Connected;
        public DateTime LastSeen;

        public override string ToString()
        {
            string status = Connected ? Loc.T("Подключено") : Loc.T("Не подключено");
            string name = Name;
            string ip = Ip;
            if (name == null) name = "";
            if (ip == null) ip = "";
            return name + " (" + ip + ":" + Port.ToString() + ") — " + status;
        }
    }

    public static class ConnectionService
    {
        public static readonly List<ConnectionDevice> Devices = new List<ConnectionDevice>();
        public static ConnectionDevice Current;
        public static string LastSession = "";
        public static string CurrentToken = "";
        public static string LastPairingPayload = "";
        public const int DefaultPort = 51515;
        public static int ListenPort = DefaultPort;
        public static bool Listening;
        public static string LastError = "";
        static TcpListener _listener;
        static TcpClient _client;
        static readonly object _sync = new object();
        public static Action Changed;

        public static string BuildPairingPayload(string ip, int port)
        {
            string safeIp = ip == null ? "" : ip;
            // Токен стабилен в рамках сессии ПК: повторное «Показать код» не ломает сохранённый код телефона.
            string token;
            lock (_sync)
            {
                if (string.IsNullOrEmpty(CurrentToken)) CurrentToken = Guid.NewGuid().ToString("N");
                token = CurrentToken;
            }
            string name = Environment.MachineName;
            if (name == null) name = "";

            string payload = "ds://pair?ip=" + Uri.EscapeDataString(safeIp)
                + "&port=" + port.ToString()
                + "&token=" + Uri.EscapeDataString(token)
                + "&name=" + Uri.EscapeDataString(name);

            lock (_sync)
            {
                CurrentToken = token;
                LastPairingPayload = payload;
            }

            return payload;
        }

        public static string GetLocalIpv4()
        {
            try
            {
                IPHostEntry entry = Dns.GetHostEntry(Dns.GetHostName());
                string best = "";
                int bestScore = -1;
                if (entry != null && entry.AddressList != null)
                {
                    for (int i = 0; i < entry.AddressList.Length; i++)
                    {
                        IPAddress addr = entry.AddressList[i];
                        if (addr == null || addr.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(addr)) continue;
                        string s = addr.ToString();
                        int score = ScoreIpv4(s);
                        if (score > bestScore) { bestScore = score; best = s; }
                    }
                }
                if (!string.IsNullOrEmpty(best)) return best;
            }
            catch (Exception ex)
            {
                Log.Write("Connect GetLocalIpv4: " + ex.Message);
            }

            return "127.0.0.1";
        }

        private static int ScoreIpv4(string ip)
        {
            if (string.IsNullOrEmpty(ip)) return -1;
            if (ip.StartsWith("192.168.", StringComparison.Ordinal)) return 100;
            if (ip.StartsWith("10.", StringComparison.Ordinal)) return 80;
            if (ip.StartsWith("172.", StringComparison.Ordinal)) return 70;
            if (ip.StartsWith("100.", StringComparison.Ordinal)) return 40; // Tailscale/VPN overlay
            if (ip.StartsWith("26.", StringComparison.Ordinal)) return 10; // Radmin VPN
            return 50;
        }

        public static bool TryParsePort(string text, out int port)
        {
            port = 0;
            if (string.IsNullOrEmpty(text)) return false;

            int parsed;
            if (!int.TryParse(text.Trim(), out parsed)) return false;
            if (parsed < 1 || parsed > 65535) return false;

            port = parsed;
            return true;
        }

        public static ConnectionDevice AddOrUpdate(string name, string ip, int port, bool connected)
        {
            string safeName = name == null ? "" : name;
            string safeIp = ip == null ? "" : ip;

            ConnectionDevice found = null;
            for (int i = 0; i < Devices.Count; i++)
            {
                ConnectionDevice d = Devices[i];
                if (d != null && string.Equals(d.Ip, safeIp, StringComparison.OrdinalIgnoreCase) && d.Port == port)
                {
                    found = d;
                    break;
                }
            }

            if (found == null)
            {
                found = new ConnectionDevice();
                found.Name = safeName;
                found.Ip = safeIp;
                found.Port = port;
                Devices.Add(found);
            }
            else
            {
                if (!string.IsNullOrEmpty(safeName))
                {
                    found.Name = safeName;
                }
                found.Ip = safeIp;
                found.Port = port;
            }

            found.Connected = connected;
            found.LastSeen = DateTime.Now;
            return found;
        }

        public static void SetDisconnected(ConnectionDevice device)
        {
            if (device == null) return;
            device.Connected = false;
            device.LastSeen = DateTime.Now;
        }

        public static void StartListener(int port)
        {
            lock (_sync)
            {
                if (Listening) return;
                if (port < 1 || port > 65535) port = DefaultPort;
                ListenPort = port;
                LastError = "";
                _listener = new TcpListener(IPAddress.Any, port);
                _listener.Start();
                Listening = true;
            }
            System.Threading.ThreadPool.QueueUserWorkItem(delegate { AcceptLoop(); });
        }

        public static void StopListener()
        {
            lock (_sync)
            {
                Listening = false;
                try { if (_client != null) _client.Close(); } catch (Exception ex) { Log.Write("Connect StopListener client: " + ex.Message); }
                _client = null;
                try { if (_listener != null) _listener.Stop(); } catch (Exception ex) { Log.Write("Connect StopListener listener: " + ex.Message); }
                _listener = null;
            }
            NotifyChanged();
        }

        static void NotifyChanged()
        {
            Action cb = Changed;
            if (cb == null) return;
            try { cb(); } catch (Exception ex) { Log.Write("Connect Changed callback: " + ex.Message); }
        }

        static void AcceptLoop()
        {
            while (true)
            {
                TcpListener listener;
                lock (_sync)
                {
                    if (!Listening || _listener == null) return;
                    listener = _listener;
                }
                try
                {
                    TcpClient client = listener.AcceptTcpClient();
                    lock (_sync)
                    {
                        try { if (_client != null && !object.ReferenceEquals(_client, client)) _client.Close(); } catch (Exception ex) { Log.Write("Connect AcceptLoop close old client: " + ex.Message); }
                        _client = client;
                        client.ReceiveTimeout = 60000;
                        client.SendTimeout = 15000;
                        client.NoDelay = true;
                    }
                    TcpClient accepted = client;
                    System.Threading.ThreadPool.QueueUserWorkItem(delegate { HandleClient(accepted); });
                }
                catch (Exception ex)
                {
                    lock (_sync)
                    {
                        if (!Listening) return;
                    }
                    Log.Write("Connect AcceptLoop: " + ex.Message);
                    System.Threading.Thread.Sleep(200);
                }
            }
        }

        static void HandleClient(TcpClient client)
        {
            ConnectionDevice dev = null;
            try
            {
                using (client)
                using (NetworkStream ns = client.GetStream())
                using (System.IO.StreamReader reader = new System.IO.StreamReader(ns, System.Text.Encoding.UTF8))
                using (System.IO.StreamWriter writer = new System.IO.StreamWriter(ns, new System.Text.UTF8Encoding(false)) { AutoFlush = true })
                {
                    string remote = "";
                    try
                    {
                        IPEndPoint ep = client.Client.RemoteEndPoint as IPEndPoint;
                        if (ep != null) remote = ep.Address.ToString();
                    }
                    catch (Exception ex)
                    {
                        Log.Write("Connect remote endpoint: " + ex.Message);
                        remote = "";
                    }
                    if (string.IsNullOrEmpty(remote)) remote = "android";

                    string firstLine = reader.ReadLine();
                    if (firstLine == null) return;
                    firstLine = firstLine.Trim();

                    string expectedToken;
                    lock (_sync)
                    {
                        expectedToken = CurrentToken;
                    }

                    bool isPair = StartsWithCommand(firstLine, "PAIR") || StartsWithCommand(firstLine, "HELLO");
                    bool isPing = string.Equals(firstLine, "PING", StringComparison.OrdinalIgnoreCase);
                    string providedToken = GetTokenFromLine(firstLine);

                    if (!string.IsNullOrEmpty(expectedToken))
                    {
                        if (isPair)
                        {
                            if (!string.Equals(providedToken, expectedToken, StringComparison.Ordinal))
                            {
                                writer.WriteLine("ERR;bad_token");
                                return;
                            }
                        }
                        else if (isPing)
                        {
                            // MVP: allow PING as first line
                        }
                        else
                        {
                            writer.WriteLine("ERR;bad_token");
                            return;
                        }
                    }

                    dev = AddOrUpdate(remote, remote, ListenPort, true);
                    Current = dev;
                    LastSession = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                    NotifyChanged();

                    if (isPair)
                    {
                        writer.WriteLine("OK;paired=1");
                    }

                    writer.WriteLine("HELLO;name=" + Environment.MachineName + ";version=0.3.0b");

                    bool stop = false;
                    if (isPing)
                    {
                        writer.WriteLine("PONG");
                    }
                    else if (!isPair && firstLine.Length > 0)
                    {
                        if (string.Equals(firstLine, "BYE", StringComparison.OrdinalIgnoreCase))
                        {
                            stop = true;
                        }
                        else
                        {
                            DispatchCommand(firstLine, writer);
                        }
                    }

                    string line;
                    while (!stop && (line = reader.ReadLine()) != null)
                    {
                        line = line.Trim();
                        if (line.Length == 0) continue;
                        dev.LastSeen = DateTime.Now;
                        if (string.Equals(line, "PING", StringComparison.OrdinalIgnoreCase))
                        {
                            writer.WriteLine("PONG");
                            continue;
                        }
                        if (string.Equals(line, "BYE", StringComparison.OrdinalIgnoreCase))
                        {
                            break;
                        }
                        DispatchCommand(line, writer);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("Connect HandleClient: " + ex.Message);
            }
            finally
            {
                try
                {
                    if (dev != null && object.ReferenceEquals(Current, dev))
                    {
                        SetDisconnected(dev);
                        Current = null;
                    }
                    NotifyChanged();
                }
                catch (Exception ex2)
                {
                    Log.Write("Connect HandleClient cleanup: " + ex2.Message);
                }
            }
        }

        static void DispatchCommand(string line, System.IO.StreamWriter writer)
        {
            int semi = line.IndexOf(';');
            string cmd = semi < 0 ? line : line.Substring(0, semi);
            string arg = semi < 0 ? "" : line.Substring(semi + 1).Trim();
            cmd = cmd.Trim().ToUpperInvariant();

            if (PhoneApi.TryHandle(cmd, arg, writer)) return;
            if (cmd == "PING") { writer.WriteLine("PONG"); return; }
            if (cmd == "LIST_SCHEMES") { WriteList(writer, "SCHEME", GetSchemes()); return; }
            if (cmd == "LIST_ICONS") { WriteList(writer, "ICON", GetIcons()); return; }
            if (cmd == "LIST_WINDOWS") { WriteList(writer, "WINDOW", GetWindows()); return; }
            if (cmd == "LIST_PROFILES") { WriteProfiles(writer); return; }
            if (cmd == "LIST_HOTKEYS") { WriteHotkeys(writer); return; }
            if (cmd == "LIST_EVENTS") { WriteEvents(writer); return; }
            if (cmd == "LIST_MONITORS") { WriteMonitors(writer); return; }
            if (cmd == "MONITOR_APPLY")
            {
                // MVP: безопасного non-UI пути применения одной настройки монитора из TCP-потока нет.
                // Применение мониторов в приложении идёт через MonitorService.ApplyScheme/SetMonitors
                // с полной схемой и UI-потоком/фоновым apply-потоком; произвольный одиночный apply
                // здесь не выполняем, чтобы не менять состояние дисплеев небезопасно.
                writer.WriteLine("ERR;unsupported");
                return;
            }
            if (cmd == "SAVE_ICONS") { HandleSaveIcons(arg, writer); return; }
            if (cmd == "RESTORE_WINDOWS") { HandleRestoreWindows(arg, writer); return; }

            if (cmd == "APPLY_SCHEME" || cmd == "APPLY_ICONS" || cmd == "APPLY_WINDOWS" || cmd == "APPLY_PROFILE")
            {
                if (arg.Length == 0) { writer.WriteLine("ERR;missing_name"); return; }
                bool known = false;
                if (cmd == "APPLY_SCHEME") known = SchemeStore.FindScheme(arg) != null;
                else if (cmd == "APPLY_ICONS") known = IconLayoutStore.List().Contains(arg);
                else if (cmd == "APPLY_WINDOWS") known = WindowLayoutStore.List().Contains(arg);
                else known = ProfileStore.Load().Exists(delegate(ProfileBinding p) { return string.Equals(p.name, arg, StringComparison.OrdinalIgnoreCase); });
                if (!known) { writer.WriteLine("ERR;not_found|" + arg); return; }

                string preset = cmd == "APPLY_SCHEME" ? arg : "-";
                string icons = cmd == "APPLY_ICONS" ? arg : "-";
                string windows = cmd == "APPLY_WINDOWS" ? arg : "-";
                if (cmd == "APPLY_PROFILE")
                {
                    ProfileBinding p = null;
                    foreach (ProfileBinding item in ProfileStore.Load())
                    {
                        if (string.Equals(item.name, arg, StringComparison.OrdinalIgnoreCase)) { p = item; break; }
                    }
                    if (p != null)
                    {
                        preset = p.scheme;
                        icons = p.icons;
                        windows = p.windows;
                    }
                }
                bool ok = App.ApplyBinding(preset, icons, windows, "phone", true, true, true, null,
                                           cmd == "APPLY_PROFILE" ? arg : null);
                writer.WriteLine(ok ? ("OK;applied=" + cmd + "|" + arg) : "ERR;busy");
                return;
            }

            writer.WriteLine("OK");
        }

        static List<string> GetSchemes()
        {
            List<string> res = new List<string>();
            try
            {
                foreach (Scheme s in SchemeStore.LoadAll())
                    if (s != null && !string.IsNullOrEmpty(s.name)) res.Add(s.name);
            }
            catch (Exception ex)
            {
                Log.Write("Connect GetSchemes: " + ex.Message);
            }
            return res;
        }

        static List<string> GetIcons()
        {
            List<string> res = new List<string>();
            try { res.AddRange(IconLayoutStore.List()); }
            catch (Exception ex)
            {
                Log.Write("Connect GetIcons: " + ex.Message);
            }
            return res;
        }

        static List<string> GetWindows()
        {
            List<string> res = new List<string>();
            try { res.AddRange(WindowLayoutStore.List()); }
            catch (Exception ex)
            {
                Log.Write("Connect GetWindows: " + ex.Message);
            }
            return res;
        }

        static void WriteList(System.IO.StreamWriter writer, string prefix, List<string> items)
        {
            foreach (string s in items)
            {
                string safe = SafeField(s);
                writer.WriteLine(prefix + "|" + safe);
            }
            writer.WriteLine("END;" + prefix);
        }

        static void WriteProfiles(System.IO.StreamWriter writer)
        {
            try
            {
                foreach (ProfileBinding p in ProfileStore.Load())
                {
                    if (p == null) continue;
                    writer.WriteLine("PROFILE|" + SafeField(p.name) + "|" + SafeField(p.scheme) + "|" + SafeField(p.icons) + "|" + SafeField(p.windows));
                }
            }
            catch (Exception ex)
            {
                Log.Write("Connect LIST_PROFILES: " + ex.Message);
            }
            writer.WriteLine("END;PROFILE");
        }

        static void WriteHotkeys(System.IO.StreamWriter writer)
        {
            try
            {
                foreach (HotkeyBinding b in HotkeyStore.Load())
                {
                    if (b == null) continue;
                    writer.WriteLine("HOTKEY|" + SafeField(b.combo) + "|" + SafeField(b.scheme) + "|" + SafeField(b.icons) + "|" + SafeField(b.windows));
                }
            }
            catch (Exception ex)
            {
                Log.Write("Connect LIST_HOTKEYS: " + ex.Message);
            }
            writer.WriteLine("END;HOTKEY");
        }

        static void WriteEvents(System.IO.StreamWriter writer)
        {
            try
            {
                EventStoreData data = EventStore.Load();
                if (data != null && data.rules != null)
                {
                    foreach (EventBinding b in data.rules)
                    {
                        if (b == null) continue;
                        writer.WriteLine("EVENT|" + SafeField(b.type) + "|" + SafeField(b.param) + "|" + SafeField(b.scheme) + "|" + SafeField(b.icons) + "|" + SafeField(b.windows));
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write("Connect LIST_EVENTS: " + ex.Message);
            }
            writer.WriteLine("END;EVENT");
        }

        static void WriteMonitors(System.IO.StreamWriter writer)
        {
            try
            {
                Dictionary<string, string> names = Tools.LoadNames();
                List<MonitorInfo> monitors = MonitorService.GetMonitors();
                foreach (MonitorInfo m in monitors)
                {
                    if (m == null) continue;
                    if (m.Disconnected) continue;
                    string name = SafeField(m.Name);
                    string res = SafeField(m.ResolutionText);
                    string primary = m.Primary ? "1" : "0";
                    string posX = m.PosX.ToString();
                    string posY = m.PosY.ToString();
                    string width = m.Width.ToString();
                    string height = m.Height.ToString();
                    string freq = m.Freq.ToString();
                    string shortId = SafeField(m.ShortId);
                    string friendly = "";
                    if (names != null)
                    {
                        string key = !string.IsNullOrEmpty(m.MonitorId) ? m.MonitorId : m.ShortId;
                        string custom;
                        if (!string.IsNullOrEmpty(key) && names.TryGetValue(key, out custom) && !string.IsNullOrEmpty(custom))
                            friendly = custom;
                    }
                    if (string.IsNullOrEmpty(friendly)) friendly = m.MonitorName;
                    if (string.IsNullOrEmpty(friendly)) friendly = m.ShortId;
                    if (string.IsNullOrEmpty(friendly)) friendly = m.Name;
                    string friendlyName = SafeField(friendly);
                    string orient = SafeField(m.OrientIndex);
                    string mode = "extend";
                    string mirrorSource = "";
                    if (m != null && m.Active)
                    {
                        try
                        {
                            string custom2;
                            string mkey = !string.IsNullOrEmpty(m.MonitorId) ? m.MonitorId : m.ShortId;
                            if (names != null && !string.IsNullOrEmpty(mkey) && names.TryGetValue("mode:" + mkey, out custom2) && !string.IsNullOrEmpty(custom2))
                            {
                                string md = custom2.Trim().ToLowerInvariant();
                                if (md == "mirror" || md == "extend") mode = md;
                            }
                        }
                        catch (Exception ex) { Log.Write("Connect LIST_MONITORS: " + ex.Message); }
                    }
                    int? br = null;
                    try
                    {
                        BrightnessInfo bi = DisplayService.GetBrightnessInfo(m);
                        if (bi != null && bi.Current >= 0) br = bi.Current;
                    }
                    catch (Exception ex) { Log.Write("Connect LIST_MONITORS: " + ex.Message); }
                    int dim = 100;
                    try { dim = DimOverlayManager.GetDimming(m); } catch (Exception ex) { Log.Write("Connect LIST_MONITORS: " + ex.Message); }
                    string brText = br.HasValue ? br.Value.ToString() : "";
                    string dimText = dim.ToString();
                    string enabledText = m.Active ? "1" : "0";
                    string monitorId = SafeField(m.MonitorId ?? "");
                    writer.WriteLine("MONITOR|" + name + "|" + res + "|" + primary + "|" + posX + "|" + posY + "|" + width + "|" + height + "|" + freq + "|" + shortId + "|" + friendlyName
                        + "|" + orient + "|" + mode + "|" + enabledText + "|" + brText + "|" + dimText + "|" + monitorId + "|" + SafeField(mirrorSource));
                }
            }
            catch (Exception ex)
            {
                Log.Write("Connect LIST_MONITORS: " + ex.Message);
                writer.WriteLine("ERR;" + SafeField(ex.Message));
                return;
            }
            writer.WriteLine("END;MONITOR");
        }

        static void HandleSaveIcons(string arg, System.IO.StreamWriter writer)
        {
            try
            {
                string name = arg == null ? "" : arg.Trim();
                if (name.Length == 0)
                    name = "PhoneIcons_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                // Нормализуем имя под файловую систему; фактическую нормализацию пути делает IconLayoutStore.PathOf.
                char[] invalid = System.IO.Path.GetInvalidFileNameChars();
                for (int i = 0; i < invalid.Length; i++)
                    name = name.Replace(invalid[i], '_');
                name = name.Trim();
                if (name.Length == 0)
                    name = "PhoneIcons_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");

                string path = IconLayoutStore.PathOf(name);
                string dir = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                    System.IO.Directory.CreateDirectory(dir);

                bool ok = DesktopIcons.IconsSave(path);
                if (!ok)
                {
                    writer.WriteLine("ERR;save_icons_failed");
                    return;
                }
                writer.WriteLine("OK;saved_icons=" + SafeField(name));
            }
            catch (Exception ex)
            {
                Log.Write("Connect SAVE_ICONS: " + ex.Message);
                writer.WriteLine("ERR;" + SafeField(ex.Message));
            }
        }

        static void HandleRestoreWindows(string arg, System.IO.StreamWriter writer)
        {
            try
            {
                string name = arg == null ? "" : arg.Trim();
                WindowLayout layout = null;
                if (name.Length > 0)
                {
                    layout = WindowLayoutStore.Load(name);
                    if (layout == null)
                    {
                        writer.WriteLine("ERR;not_found|" + SafeField(name));
                        return;
                    }
                }
                else
                {
                    layout = LoadLatestWindowLayout();
                }

                if (layout == null)
                {
                    writer.WriteLine("ERR;not_found");
                    return;
                }

                int moved = WindowLayoutStore.Restore(layout);
                AppliedState.SetWindows(name.Length > 0 ? name : layout.Name);
                writer.WriteLine("OK;restored_windows=" + moved.ToString());
            }
            catch (Exception ex)
            {
                Log.Write("Connect RESTORE_WINDOWS: " + ex.Message);
                writer.WriteLine("ERR;" + SafeField(ex.Message));
            }
        }

        static WindowLayout LoadLatestWindowLayout()
        {
            WindowLayout best = null;
            DateTime bestTime = DateTime.MinValue;
            List<string> names = WindowLayoutStore.List();
            for (int i = 0; i < names.Count; i++)
            {
                WindowLayout l = WindowLayoutStore.Load(names[i]);
                if (l == null) continue;
                DateTime t;
                if (!DateTime.TryParse(l.SavedAt, out t)) t = DateTime.MinValue;
                if (best == null || t >= bestTime)
                {
                    best = l;
                    bestTime = t;
                }
            }
            return best;
        }

        static string SafeField(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("|", "_").Replace("\n", " ").Replace("\r", " ");
        }

        static bool StartsWithCommand(string line, string command)
        {
            if (line == null) return false;
            if (string.Equals(line, command, StringComparison.OrdinalIgnoreCase)) return true;
            if (line.Length > command.Length && line[command.Length] == ';')
            {
                string head = line.Substring(0, command.Length);
                return string.Equals(head, command, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        static string GetTokenFromLine(string line)
        {
            if (string.IsNullOrEmpty(line)) return "";
            string[] parts = line.Split(';');
            for (int i = 0; i < parts.Length; i++)
            {
                string part = parts[i];
                if (part == null) continue;
                int eq = part.IndexOf('=');
                if (eq <= 0) continue;
                string key = part.Substring(0, eq).Trim();
                if (!string.Equals(key, "token", StringComparison.OrdinalIgnoreCase)) continue;
                return part.Substring(eq + 1).Trim();
            }
            return "";
        }
    }
}
