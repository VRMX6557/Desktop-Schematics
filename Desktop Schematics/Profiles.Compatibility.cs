using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace MonitorPresets
{
    public class CompatibilityResult
    {
        public bool Ok;
        public bool Warning;
        public string Message;

        public CompatibilityResult() { Ok = true; Message = ""; }
    }

    // Сверяет расположение мониторов, зафиксированное в схемах, снимках значков
    // и снимках окон. Расхождение означает, что профиль применится к другому
    // рабочему столу — пользователь должен подтвердить такой запуск вручную.
    public static class ProfileCompatibility
    {
        const int Tol = 2;

        static bool ReadRect(string path, out int x, out int y, out int w, out int h)
        {
            x = y = w = h = 0;
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
                string[] a = File.ReadAllText(path).Split(',');
                return a.Length == 4 && int.TryParse(a[0], out x) && int.TryParse(a[1], out y)
                    && int.TryParse(a[2], out w) && int.TryParse(a[3], out h) && w > 0 && h > 0;
            }
            catch { return false; }
        }

        static bool Same(int ax, int ay, int aw, int ah, int bx, int by, int bw, int bh)
        {
            return Math.Abs(ax - bx) <= Tol && Math.Abs(ay - by) <= Tol
                && Math.Abs(aw - bw) <= Tol && Math.Abs(ah - bh) <= Tol;
        }

        public static CompatibilityResult Check(ProfileBinding p)
        {
            var res = new CompatibilityResult();
            if (p == null) return res;
            string scheme = ProfileStore.SchemeOf(p);
            string icons = ProfileStore.IconsOf(p);
            string windows = ProfileStore.WindowsOf(p);

            Scheme sch = null;
            if (scheme != ProfileStore.None)
                sch = SchemeStore.LoadAll().FirstOrDefault(x => x.name == scheme);
            List<CfgMonitor> mons = sch == null ? new List<CfgMonitor>() : SchemeLayout.Load(sch);
            bool hasScheme = mons.Count > 0;

            int sx = 0, sy = 0, sw = 0, sh = 0;
            if (hasScheme)
            {
                sx = mons.Min(m => m.PosX);
                sy = mons.Min(m => m.PosY);
                sw = mons.Max(m => m.PosX + m.Width) - sx;
                sh = mons.Max(m => m.PosY + m.Height) - sy;
            }

            var missing = new List<string>();
            var mismatched = new List<string>();
            if (scheme != ProfileStore.None && !hasScheme) missing.Add("схема " + scheme);

            if (icons != ProfileStore.None)
            {
                int x, y, w, h;
                if (!ReadRect(IconLayoutStore.MetaPathOf(icons), out x, out y, out w, out h))
                    missing.Add("значки " + icons);
                else if (hasScheme && !Same(sx, sy, sw, sh, x, y, w, h))
                    mismatched.Add("значки " + icons);
            }
            if (windows != ProfileStore.None)
            {
                int x, y, w, h;
                if (!ReadRect(WindowLayoutStore.MetaPathOf(windows), out x, out y, out w, out h))
                    missing.Add("окна " + windows);
                else if (hasScheme && !Same(sx, sy, sw, sh, x, y, w, h))
                    mismatched.Add("окна " + windows);
            }

            if (mismatched.Count > 0)
            {
                res.Ok = false;
                res.Message = Loc.T("Расположение мониторов не совпадает: ") + string.Join(", ", mismatched.ToArray());
            }
            else if (missing.Count > 0)
            {
                res.Warning = true;
                res.Message = Loc.T("Нет данных о мониторах: ") + string.Join(", ", missing.ToArray());
            }
            else res.Message = Loc.T("Расположение мониторов совпадает");
            return res;
        }
    }
}
