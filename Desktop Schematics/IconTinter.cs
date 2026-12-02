using System;
using System.Collections.Concurrent;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    public static class IconTinter
    {
        private static readonly ConcurrentDictionary<string, BitmapSource> Cache = new ConcurrentDictionary<string, BitmapSource>();

        public static BitmapSource Tint(BitmapSource source, TintOptions options)
        {
            if (source == null) { throw new ArgumentNullException("source"); }
            TintOptions opt = options;
            if (opt == null) { opt = new TintOptions(); }

            int w = source.PixelWidth;
            int h = source.PixelHeight;
            int stride = w * 4;
            int size = stride * h;
            byte[] pixels = new byte[size];

            WriteableBitmap wb = new WriteableBitmap(w, h, 96.0, 96.0, PixelFormats.Bgra32, null);
            wb.Lock();
            try
            {
                source.CopyPixels(new Int32Rect(0, 0, w, h), pixels, 0, stride);

                double satFactor = ColorUtils.Clamp01(opt.Saturation);
                double opacity = ColorUtils.Clamp01(opt.Opacity);
                double angleRad = opt.GradientAngle * Math.PI / 180.0;
                double ux = Math.Cos(angleRad);
                double uy = Math.Sin(angleRad);
                double axisLen = Math.Sqrt(((double)w * ux) * ((double)w * ux) + ((double)h * uy) * ((double)h * uy));
                double denom = axisLen > 0.0 ? axisLen : 1.0;

                Parallel.For(0, h, delegate(int row)
                {
                    int baseIdx = row * stride;
                    for (int c = 0; c < w; c++)
                    {
                        int i = baseIdx + (c * 4);
                        byte b = pixels[i];
                        byte g = pixels[i + 1];
                        byte r = pixels[i + 2];
                        byte a = pixels[i + 3];
                        if (a == 0) { continue; }
                        double invA = 1.0 / a;
                        double sr = r * invA;
                        double sg = g * invA;
                        double sb = b * invA;
                        double luma = ColorUtils.Luma(sr, sg, sb);
                        double h1, s1, l1;
                        ColorUtils.RgbToHsl(sr, sg, sb, out h1, out s1, out l1);
                        double th = h1;
                        double ts = satFactor * s1;
                        double tl = luma;

                        if (opt.GradientMode == GradientMode.ByLuminance && opt.Color2.HasValue)
                        {
                            double h2, s2, l2;
                            double r2 = (double)opt.Color2.Value.R / 255.0;
                            double g2 = (double)opt.Color2.Value.G / 255.0;
                            double b2 = (double)opt.Color2.Value.B / 255.0;
                            ColorUtils.RgbToHsl(r2, g2, b2, out h2, out s2, out l2);
                            double t = luma;
                            th = h1 + ((h2 - h1) * t);
                            ts = (satFactor * s1) + (((satFactor * s2) - (satFactor * s1)) * t);
                            tl = luma;
                        }
                        else if (opt.GradientMode == GradientMode.Linear && opt.Color2.HasValue)
                        {
                            double r2 = (double)opt.Color2.Value.R / 255.0;
                            double g2 = (double)opt.Color2.Value.G / 255.0;
                            double b2 = (double)opt.Color2.Value.B / 255.0;
                            double h2, s2, l2;
                            ColorUtils.RgbToHsl(r2, g2, b2, out h2, out s2, out l2);
                            double t = (((double)c * ux) + (((double)row) * uy)) / denom;
                            if (t < 0.0) { t = 0.0; }
                            if (t > 1.0) { t = 1.0; }
                            th = h1 + ((h2 - h1) * t);
                            ts = (satFactor * s1) + (((satFactor * s2) - (satFactor * s1)) * t);
                            tl = luma;
                        }

                        double tr, tg, tb;
                        ColorUtils.HslToRgb(th, ts, tl, out tr, out tg, out tb);
                        double outA = (double)a * opacity;
                        double outR = tr;
                        double outG = tg;
                        double outB = tb;
                        double outAlpha = outA;

                        if (opt.BackgroundColor.HasValue)
                        {
                            double bgA = (double)opt.BackgroundColor.Value.A / 255.0;
                            double bgR = (double)opt.BackgroundColor.Value.R / 255.0;
                            double bgG = (double)opt.BackgroundColor.Value.G / 255.0;
                            double bgB = (double)opt.BackgroundColor.Value.B / 255.0;
                            double co = outA;
                            double cb = bgA;
                            double oa = outA + (cb * (1.0 - co));
                            if (oa > 0.0)
                            {
                                outR = ((co * outR) + ((cb * bgR) * (1.0 - co))) / oa;
                                outG = ((co * outG) + ((cb * bgG) * (1.0 - co))) / oa;
                                outB = ((co * outB) + ((cb * bgB) * (1.0 - co))) / oa;
                                outAlpha = oa;
                            }
                        }

                        pixels[i] = (byte)(outB * outA);
                        pixels[i + 1] = (byte)(outG * outA);
                        pixels[i + 2] = (byte)(outR * outA);
                        pixels[i + 3] = (byte)(outAlpha * 255.0);
                    }
                });

                wb.WritePixels(new Int32Rect(0, 0, w, h), pixels, size, stride, 0);
                wb.AddDirtyRect(new Int32Rect(0, 0, w, h));
            }
            finally
            {
                wb.Unlock();
            }

            wb.Freeze();
            return wb;
        }

        public static BitmapSource TintByPath(string path, TintOptions options)
        {
            string key = path;
            if (options != null)
            {
                key = key + "|" + options.Color1.R + "," + options.Color1.G + "," + options.Color1.B + "," + options.Color1.A + "," +
                    (options.Color2.HasValue ? options.Color2.Value.R + "," + options.Color2.Value.G + "," + options.Color2.Value.B + "," + options.Color2.Value.A : "-") + "," +
                    options.GradientMode + "," + options.GradientAngle + "," + options.Saturation + "," + options.Opacity + "," +
                    (options.BackgroundColor.HasValue ? options.BackgroundColor.Value.R + "," + options.BackgroundColor.Value.G + "," + options.BackgroundColor.Value.B + "," + options.BackgroundColor.Value.A : "-");
            }
            return Cache.GetOrAdd(key, delegate(string k) { return Tint(CreateBitmapSource(path), options); });
        }

        private static BitmapSource CreateBitmapSource(string path)
        {
            System.Drawing.Bitmap bmp = IconThemeArt.Extract(path);
            if (bmp == null) { return null; }
            MemoryStream ms = new MemoryStream();
            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Position = 0;
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.StreamSource = ms;
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.EndInit();
            bi.Freeze();
            return bi;
        }
    }
}
