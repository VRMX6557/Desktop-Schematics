using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MonitorPresets
{
    // Сравнение снимков: меню выбора, наложение второй картинки и режим разницы.
    public partial class ShotViewer
    {
        // Пункт меню сравнения: имя из вкладки и путь к его снимку.
        class CompareShot
        {
            public string Name { get; set; }
            public string DisplayName { get; set; }
            public string Path { get; set; }
            public string Category { get; set; }
            public CompareShot(string name, string path)
            {
                Name = name;
                DisplayName = name;
                Path = path;
            }
        }

        void Compare_Click(object sender, RoutedEventArgs e)
        {
            if (original == null) return;
            Button btn = sender as Button;
            compareMenuWidth = btn != null && btn.ActualWidth > 0 ? btn.ActualWidth : 70;
            var menu = NewCompareMenu(btn);
            menu.Items.Add(BuildCompareGroup(Loc.T("Пресеты"), PresetShots()));
            menu.Items.Add(BuildCompareGroup(Loc.T("Значки"), IconShots()));
            menu.Items.Add(BuildCompareGroup(Loc.T("Окна"), WindowShots()));
            menu.IsOpen = true;
        }

        ContextMenu NewCompareMenu(Button target)
        {
            return new ContextMenu
            {
                PlacementTarget = target,
                Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom,
                Width = compareMenuWidth
            };
        }

        // Вложенное подменю открывается при наведении на пункт «Пресеты» / «Значки» / «Окна».
        MenuItem BuildCompareGroup(string header, List<CompareShot> shots)
        {
            var group = new MenuItem { Header = header, Width = compareMenuWidth };
            if (shots.Count == 0)
            {
                group.Items.Add(new MenuItem
                {
                    Header = Loc.T("Нет сохранённых снимков"),
                    IsEnabled = false,
                    Width = compareMenuWidth
                });
                return group;
            }
            foreach (CompareShot s in shots)
            {
                s.Category = header;
                string label = string.IsNullOrEmpty(s.DisplayName) ? s.Name : s.DisplayName;
                var item = new MenuItem { Header = label, Tag = s, Width = compareMenuWidth };
                item.Click += CompareShot_Click;
                group.Items.Add(item);
            }
            return group;
        }

        // Снимки пресетов вкладки «Пресеты».
        static List<CompareShot> PresetShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (Preset p in PresetStore.LoadAll())
                {
                    string path = DesktopCapture.PathOf(p.name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(p.name, path)
                        {
                            DisplayName = NameMarks.SchemeName(p.name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare preset list: " + ex); }
            return res;
        }

        // Снимки раскладок вкладки «Значки».
        static List<CompareShot> IconShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (string name in IconLayoutStore.List())
                {
                    string path = IconLayoutStore.ShotPathOf(name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(name, path)
                        {
                            DisplayName = NameMarks.IconName(name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare icon list: " + ex); }
            return res;
        }

        // Снимки раскладок вкладки «Окна».
        static List<CompareShot> WindowShots()
        {
            var res = new List<CompareShot>();
            try
            {
                foreach (string name in WindowLayoutStore.List())
                {
                    string path = WindowLayoutStore.ShotPathOf(name);
                    if (File.Exists(path))
                        res.Add(new CompareShot(name, path)
                        {
                            DisplayName = NameMarks.WindowName(name)
                        });
                }
            }
            catch (Exception ex) { Log.Write("compare window list: " + ex); }
            return res;
        }

        void CompareShot_Click(object sender, RoutedEventArgs e)
        {
            var item = sender as MenuItem;
            if (item == null) return;
            CompareShot shot = item.Tag as CompareShot;
            if (shot == null) return;
            string path = shot.Path;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                BitmapImage second = LoadBitmap(path);
                if (second == null) return;
                BitmapSource src = second;
                if (src.PixelWidth != original.PixelWidth || src.PixelHeight != original.PixelHeight)
                {
                    src = new TransformedBitmap(src, new ScaleTransform(
                        (double)original.PixelWidth / src.PixelWidth,
                        (double)original.PixelHeight / src.PixelHeight));
                }
                comparison = src;
                compareImage.Source = comparison;
                opacitySlider.IsEnabled = true;
                diffCheck.IsEnabled = true;
                diffCheck.IsChecked = false;
                diff = null;
                string shotName = string.IsNullOrEmpty(shot.DisplayName) ? shot.Name : shot.DisplayName;
                string pair = originalCategory + " — " + originalDisplayName + "  ⇄  " +
                    (string.IsNullOrEmpty(shot.Category) ? Loc.T("Снимок") : shot.Category) +
                    " — " + shotName;
                captionText.Text = pair;
                dateText.Text = ModifiedAt(originalCategory, originalName) + "  ⇄  " +
                                ModifiedAt(shot.Category, shot.Name);
                SetStatusLocal(Loc.T("Сравнение: ") + pair);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, Loc.T("Не удалось загрузить второй снимок: ") + ex.Message,
                    "Desktop Schematics", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        void ShowDiff(bool show)
        {
            if (diffImage == null || mainImage == null || compareImage == null) return;
            if (show)
            {
                if (comparison == null) { diffCheck.IsChecked = false; return; }
                try { if (diff == null) diff = BuildDiff(original, comparison); }
                catch (Exception ex)
                {
                    Log.Write("diff error: " + ex);
                    diffCheck.IsChecked = false;
                    return;
                }
                diffImage.Source = diff;
                diffImage.Visibility = Visibility.Visible;
                mainImage.Visibility = Visibility.Hidden;
                compareImage.Visibility = Visibility.Hidden;
            }
            else
            {
                diffImage.Visibility = Visibility.Collapsed;
                mainImage.Visibility = Visibility.Visible;
                compareImage.Visibility = Visibility.Visible;
            }
        }

        static WriteableBitmap BuildDiff(BitmapSource a, BitmapSource b)
        {
            var fa = new FormatConvertedBitmap(a, PixelFormats.Bgra32, null, 0);
            var fb = new FormatConvertedBitmap(b, PixelFormats.Bgra32, null, 0);
            int w = fa.PixelWidth, h = fa.PixelHeight;
            var pa = new int[w * h];
            var pb = new int[w * h];
            fa.CopyPixels(pa, w * 4, 0);
            fb.CopyPixels(pb, w * 4, 0);
            var result = new WriteableBitmap(w, h, 96, 96, PixelFormats.Bgra32, null);
            var outPx = new int[w * h];
            const int same = unchecked((int)0xFF303034);
            const int different = unchecked((int)0xFFFF3040);
            for (int i = 0; i < outPx.Length; i++)
            {
                outPx[i] = pa[i] == pb[i] ? same : different;
            }
            result.WritePixels(new Int32Rect(0, 0, w, h), outPx, w * 4, 0);
            return result;
        }
    }
}
