using System;
using System.Diagnostics;

namespace MonitorPresets
{
    // Условие "Запуск приложения": появление или закрытие процесса.
    // param = "<процесс>|start" / "<процесс>|stop"; старые значения без суффикса = |start.
    public static class ForegroundTrigger
    {
        public static bool IsTrue(EventBinding b)
        {
            if (b == null || string.IsNullOrEmpty(b.param)) return false;
            try
            {
                string proc;
                string mode;
                ParseParam(b.param, out proc, out mode);
                if (string.IsNullOrEmpty(proc)) return false;
                bool running = IsProcessRunning(proc);
                return string.Equals(mode, "stop", StringComparison.OrdinalIgnoreCase) ? !running : running;
            }
            catch
            {
                return false;
            }
        }

        public static void ParseParam(string param, out string proc, out string mode)
        {
            proc = param == null ? "" : param.Trim();
            mode = "start";
            if (string.IsNullOrEmpty(proc)) return;

            int sep = proc.LastIndexOf('|');
            if (sep > 0 && sep < proc.Length - 1)
            {
                string suffix = proc.Substring(sep + 1);
                if (string.Equals(suffix, "start", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(suffix, "stop", StringComparison.OrdinalIgnoreCase))
                {
                    mode = suffix.ToLowerInvariant();
                    proc = proc.Substring(0, sep).Trim();
                }
            }
        }

        private static bool IsProcessRunning(string expected)
        {
            if (string.IsNullOrEmpty(expected)) return false;
            string want = NormalizeName(expected);
            Process[] processes = Process.GetProcesses();
            try
            {
                foreach (Process process in processes)
                {
                    try
                    {
                        string name = process.ProcessName;
                        if (string.IsNullOrEmpty(name)) continue;
                        if (string.Equals(NormalizeName(name), want, StringComparison.OrdinalIgnoreCase))
                            return true;
                    }
                    catch (Exception ex) { Log.Write("foreground process probe error: " + ex.Message); }
                }
                return false;
            }
            finally
            {
                foreach (Process process in processes)
                {
                    if (process != null) process.Dispose();
                }
            }
        }

        private static string NormalizeName(string name)
        {
            if (string.IsNullOrEmpty(name)) return "";
            if (!name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) name += ".exe";
            return name;
        }
    }
}
