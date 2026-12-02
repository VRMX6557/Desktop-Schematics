using System;

namespace MonitorPresets
{
    public static class ColorUtils
    {
        public static double Luma(double r, double g, double b)
        {
            return 0.299 * r + 0.587 * g + 0.114 * b;
        }

        public static void RgbToHsl(double r, double g, double b, out double h, out double s, out double l)
        {
            double max = Math.Max(r, Math.Max(g, b));
            double min = Math.Min(r, Math.Min(g, b));
            double d = max - min;
            l = (max + min) / 2.0;
            if (d < 1e-9) { h = 0.0; s = 0.0; return; }
            s = (max + min) == 0.0 ? 0.0 : d / (1.0 - Math.Abs(2.0 * l - 1.0));
            if (max == min) { h = 0.0; return; }
            if (max == r) { h = ((g - b) / d) % 6.0; }
            else if (max == g) { h = (b - r) / d + 2.0; }
            else { h = (r - g) / d + 4.0; }
            h = ((h * 60.0) + 360.0) % 360.0;
        }

        public static void HslToRgb(double h, double s, double l, out double r, out double g, out double b)
        {
            if (s < 0.0) s = 0.0;
            if (s > 1.0) s = 1.0;
            if (l < 0.0) l = 0.0;
            if (l > 1.0) l = 1.0;
            double c = (1.0 - Math.Abs((2.0 * l) - 1.0)) * s;
            double hp = ((h % 360.0) / 60.0);
            double x = c * (1.0 - Math.Abs((hp % 2.0) - 1.0));
            double m = l - (c / 2.0);
            double cc = c;
            double xx = x;
            double mm = m;
            int n = (int)Math.Floor(hp);
            switch (n % 6)
            {
                case 0: r = cc; g = xx; b = mm; break;
                case 1: r = xx; g = cc; b = mm; break;
                case 2: r = mm; g = cc; b = xx; break;
                case 3: r = mm; g = xx; b = cc; break;
                case 4: r = xx; g = mm; b = cc; break;
                default: r = cc; g = mm; b = xx; break;
            }
            r = Math.Min(1.0, Math.Max(0.0, r + m));
            g = Math.Min(1.0, Math.Max(0.0, g + m));
            b = Math.Min(1.0, Math.Max(0.0, b + m));
        }

        public static double Clamp01(double v)
        {
            return v < 0.0 ? 0.0 : (v > 1.0 ? 1.0 : v);
        }
    }
}
