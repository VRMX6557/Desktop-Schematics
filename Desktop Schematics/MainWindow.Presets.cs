using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using Microsoft.Win32;              // SaveFileDialog (WPF)
using WinForms = System.Windows.Forms;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        void RefreshPresets()
        {
            presets = PresetStore.LoadAll();
            _pickerSync = true;
            PresetList.ItemsSource = presets;
            var names = presets.Select(p => p.name).ToList();
            names.Add(PickerCreateText); // «Создать» всегда последним
            PresetPicker.ItemsSource = names;
            if (presets.Count > 0)
            {
                PresetList.SelectedIndex = 0;
                PresetPicker.SelectedIndex = 0;
            }
            else
            {
                PresetPicker.SelectedIndex = 0;
                ShowDetails(null);
            }
            _pickerSync = false;
        }

        Preset Selected
        {
            get { return PresetList.SelectedItem as Preset; }
        }

        void PresetList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Preset sel = Selected;
            if (!_pickerSync && (string)PresetPicker.SelectedItem != (sel == null ? null : sel.name))
            {
                _pickerSync = true;
                PresetPicker.SelectedItem = sel == null ? (object)PickerCreateText : sel.name;
                _pickerSync = false;
            }
            if (editingPreset != null && editingPreset != sel)
            {
                // Старая схема больше не соответствует выбранному пресету — сбрасываем её,
                // иначе «Сохранить» запишет мониторы от прежнего пресета в новый.
                editingPreset = null;
                editorMonitors.Clear();
                editorBoxes.Clear();
                editorPrimaryBoxes.Clear();
                editorPosBoxes.Clear();
                selectedEm = null;
                EditorList.Children.Clear();
                SchemeCanvas.Children.Clear();
                SchemeHint.Text = "Схема сброшена при смене пресета — нажмите «Обновить»";
            }
            ApplyWithIconsCheck.IsChecked = sel == null || sel.desktopok;
            ShowDetails(sel);
        }

        // ===== drag & drop reordering of presets =====
        void PresetList_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _dragStart = e.GetPosition(null);
            _dragPending = true;
        }

        void PresetList_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_dragPending || e.LeftButton != MouseButtonState.Pressed) return;
            Vector v = _dragStart - e.GetPosition(null);
            if (Math.Abs(v.X) < 8 && Math.Abs(v.Y) < 8) return;
            _dragPending = false;
            Preset p = Selected;
            if (p == null) return;
            DragDrop.DoDragDrop(PresetList, p, DragDropEffects.Move);
        }

        void PresetList_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = e.Data.GetDataPresent(typeof(Preset)) ? DragDropEffects.Move : DragDropEffects.None;
            e.Handled = true;
        }

        void PresetList_Drop(object sender, DragEventArgs e)
        {
            e.Handled = true;
            Preset src = e.Data.GetData(typeof(Preset)) as Preset;
            if (src == null) return;
            Point pt = e.GetPosition(PresetList);
            DependencyObject elt = PresetList.InputHitTest(pt) as DependencyObject;
            while (elt != null && !(elt is ListBoxItem)) elt = VisualTreeHelper.GetParent(elt);
            int idx = elt == null ? presets.Count : PresetList.ItemContainerGenerator.IndexFromContainer(elt);
            if (idx < 0) idx = presets.Count;
            int old = presets.IndexOf(src);
            if (old < 0 || old == idx) return;
            presets.RemoveAt(old);
            if (old < idx) idx--;
            if (idx < 0) idx = 0;
            if (idx > presets.Count) idx = presets.Count;
            presets.Insert(idx, src);
            PresetStore.SaveOrder(presets);
            PresetList.Items.Refresh();
            _pickerSync = true;
            var names = presets.Select(p => p.name).ToList();
            names.Add(PickerCreateText);
            PresetPicker.ItemsSource = names;
            PresetList.SelectedItem = src;
            PresetPicker.SelectedItem = src.name;
            _pickerSync = false;
            LogUi("Порядок пресетов изменён: " + src.name);
            SetStatus("Порядок пресетов сохранён: " + src.name);
        }

        void PresetPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_pickerSync) return;
            string name = ((ComboBox)sender).SelectedItem as string;
            if (name == null) return;
            if (name == PickerCreateText)
            {
                Preset cur = Selected;
                _pickerSync = true;
                PresetPicker.SelectedItem = cur == null ? (object)PickerCreateText : cur.name;
                _pickerSync = false;
                CreateFromCurrentState();
                return;
            }
            Preset p = presets.FirstOrDefault(x => x.name == name);
            if (p == null) return;
            if (PresetList.SelectedItem != p) PresetList.SelectedItem = p;
            OpenPresetScheme(p, false);
        }

        void ShowDetails(Preset p)
        {
            DetailsPanel.Children.Clear();
            if (p == null)
            {
                DetailsPanel.Children.Add(new TextBlock
                {
                    Text = "Выберите пресет слева или создайте новый.",
                    Foreground = (Brush)FindResource("FgDim"),
                    TextWrapping = TextWrapping.Wrap
                });
                RenderPresetPreview(null);
                return;
            }
            var title = new TextBlock { Text = NameMarks.PresetName(p.name), FontSize = 17, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 4) };
            var sub = new TextBlock { Text = Loc.T("создан: ") + (p.created.Length > 0 ? p.created : "—"), Foreground = (Brush)FindResource("FgDim"), FontSize = 11, Margin = new Thickness(0, 0, 0, 10) };
            DetailsPanel.Children.Add(title);
            DetailsPanel.Children.Add(sub);
            DetailsPanel.Children.Add(new TextBlock { Text = Loc.T("Сначала расширенный режим: ") + (p.extendFirst ? Loc.T("да") : Loc.T("нет")), Margin = new Thickness(0, 0, 0, 2) });
            DetailsPanel.Children.Add(new TextBlock { Text = Loc.T("Восстанавливать значки: ") + (p.desktopok ? Loc.T("да") : Loc.T("нет")), Margin = new Thickness(0, 0, 0, 2) });
            string saved = p.iconsSaved;
            if (string.IsNullOrEmpty(saved))
            {
                string dok = Tools.PresetFile(p.name, ".dok");
                saved = System.IO.File.Exists(dok)
                    ? System.IO.File.GetLastWriteTime(dok).ToString("yyyy-MM-dd HH:mm") : "—";
            }
            DetailsPanel.Children.Add(new TextBlock
            {
                Text = Loc.T("Значки сохранены: ") + saved,
                Foreground = (Brush)FindResource("FgDim"),
                FontSize = 11,
                Margin = new Thickness(0, 0, 0, 10)
            });
            RenderPresetPreview(p);
        }

        // ======================= preset scheme preview =======================
        bool PreviewLabels
        {
            get { return ShowLabelsCheck == null || ShowLabelsCheck.IsChecked == true; }
        }

        void PreviewLabels_Changed(object sender, RoutedEventArgs e)
        {
            // IsChecked в XAML срабатывает во время InitializeComponent, когда canvas ещё нет.
            if (PreviewCanvas == null) return;
            RenderPresetPreview(Selected);
        }

        static Brush BuildMonitorBrush(CfgMonitor cm, BitmapImage shot, int sx, int sy, int sw, int sh)
        {
            // Выключенные мониторы заливаются непрозрачным цветом — снимок сквозь них не просвечивает.
            if (shot == null || !cm.Enabled)
                return new SolidColorBrush(cm.Enabled
                    ? Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42)
                    : Color.FromArgb(0xFF, 0x2A, 0x2A, 0x2E));
            double vx = (cm.PosX - sx) / (double)sw;
            double vy = (cm.PosY - sy) / (double)sh;
            double vw = cm.Width / (double)sw;
            double vh = cm.Height / (double)sh;
            vx = Math.Max(0, Math.Min(1, vx)); vy = Math.Max(0, Math.Min(1, vy));
            // Обрезаем область по границам снимка: иначе WPF рисует прозрачную зону,
            // и она выглядит серой полосой (монитор выходит за виртуальный экран).
            vw = Math.Max(0, Math.Min(1 - vx, vw));
            vh = Math.Max(0, Math.Min(1 - vy, vh));
            if (vw <= 0 || vh <= 0)
                return new SolidColorBrush(Color.FromArgb(0xB3, 0x3E, 0x3E, 0x42));
            return new ImageBrush
            {
                ImageSource = shot,
                Stretch = Stretch.Fill,
                ViewboxUnits = BrushMappingMode.RelativeToBoundingBox,
                Viewbox = new Rect(vx, vy, vw, vh)
            };
        }

        void RenderPresetPreview(Preset p)
        {
            PreviewCanvas.Children.Clear();
            LoadPreviewShot(p);
            List<CfgMonitor> items = PresetLayout.Load(p);
            if (items.Count == 0)
            {
                PreviewHint.Text = p == null ? "" : "нет снимка конфигурации (.cfg)";
                PreviewCanvas.Children.Add(new TextBlock
                {
                    Text = p == null ? "" : "Снимок конфигурации пресета отсутствует",
                    Foreground = (Brush)FindResource("FgDim"),
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                });
                return;
            }
            int on = items.Count(i => i.Enabled);
            PreviewHint.Text = items.Count + " " + Loc.T("мониторов, включено:") + " " + on;

            double cw = PreviewCanvas.ActualWidth > 10 ? PreviewCanvas.ActualWidth : 520;
            double ch = PreviewCanvas.ActualHeight > 10 ? PreviewCanvas.ActualHeight : 180;
            double minX = items.Min(i => i.PosX), minY = items.Min(i => i.PosY);
            double maxX = items.Max(i => i.PosX + i.Width), maxY = items.Max(i => i.PosY + i.Height);
            double scale = Math.Min((cw - 30) / Math.Max(1, maxX - minX), (ch - 30) / Math.Max(1, maxY - minY));

            // Load the saved desktop screenshot once and crop a region per monitor.
            BitmapImage shotImg = null;
            int sx = (int)minX, sy = (int)minY, sw = (int)Math.Max(1, maxX - minX), sh = (int)Math.Max(1, maxY - minY);
            if (p != null && !string.IsNullOrEmpty(currentShotPath) && File.Exists(currentShotPath))
            {
                int mx, my, mw, mh;
                if (DesktopCapture.LoadMeta(p.name, out mx, out my, out mw, out mh) && mw > 0 && mh > 0)
                {
                    sx = mx; sy = my; sw = mw; sh = mh;
                }
                // Уже загружен и заморожен в LoadPreviewShot — не декодируем второй раз.
                shotImg = currentShotImage;
            }

            foreach (CfgMonitor cm in items)
            {
                double bw = Math.Max(24, cm.Width * scale), bh = Math.Max(20, cm.Height * scale);
                var box = new Border
                {
                    Width = bw,
                    Height = bh,
                    CornerRadius = new CornerRadius(4),
                    Background = BuildMonitorBrush(cm, shotImg, sx, sy, sw, sh),
                    BorderBrush = (Brush)FindResource(!cm.Enabled ? "FgDim"
                        : cm.Primary ? "PrimaryCol" : "BorderCol"),
                    BorderThickness = new Thickness(cm.Enabled && cm.Primary ? 2 : 1)
                };
                var sp = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Label + (cm.Primary ? "  ★" : ""),
                    FontWeight = FontWeights.SemiBold,
                    TextAlignment = TextAlignment.Center,
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = Math.Max(24, bw - 6)
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.Width + "×" + cm.Height,
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                sp.Children.Add(new TextBlock
                {
                    Text = cm.PosX + ", " + cm.PosY,
                    Foreground = (Brush)FindResource("Accent"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                if (!cm.Enabled) sp.Children.Add(new TextBlock
                {
                    Text = "ВЫКЛЮЧЕН",
                    Foreground = (Brush)FindResource("FgDim"),
                    FontSize = 10,
                    HorizontalAlignment = HorizontalAlignment.Center
                });
                // Подписи можно отключить — тогда снимок виден целиком, без затемнения.
                // В обычном режиме подложка легкая, а текст читается за счёт тени.
                if (shotImg == null || PreviewLabels)
                {
                    byte scrimAlpha = shotImg == null ? (byte)0xB3
                                    : (cm.Enabled ? (byte)0x2E : (byte)0x00);
                    if (shotImg != null)
                    {
                        foreach (UIElement el in sp.Children)
                        {
                            TextBlock tb = el as TextBlock;
                            if (tb != null)
                                tb.Effect = new DropShadowEffect
                                {
                                    Color = Colors.Black,
                                    ShadowDepth = 1,
                                    BlurRadius = 2,
                                    Opacity = 0.95,
                                    Direction = 90
                                };
                        }
                    }
                    box.Child = new Border
                    {
                        Background = new SolidColorBrush(Color.FromArgb(scrimAlpha, 0x00, 0x00, 0x00)),
                        CornerRadius = new CornerRadius(2),
                        Padding = new Thickness(3, 2, 3, 2),
                        Child = sp
                    };
                }
                Canvas.SetLeft(box, (cm.PosX - minX) * scale + 15);
                Canvas.SetTop(box, (cm.PosY - minY) * scale + 15);
                PreviewCanvas.Children.Add(box);
            }
        }

        void LoadPreviewShot(Preset p)
        {
            if (p == null)
            {
                currentShotPath = null;
                currentShotPreset = null;
                currentShotImage = null;
                return;
            }
            string path = DesktopCapture.PathOf(p.name);
            if (!File.Exists(path))
            {
                currentShotPath = null;
                currentShotPreset = null;
                currentShotImage = null;
                return;
            }
            // Превью перерисовывается на каждом SizeChanged — не открываем и не
            // декодируем один и тот же файл заново. Инвалидация — в BtnIconsSave_Click
            // после перезаписи снимка.
            if (currentShotImage != null &&
                string.Equals(currentShotPath, path, StringComparison.OrdinalIgnoreCase) &&
                currentShotPreset != null &&
                string.Equals(currentShotPreset.name, p.name, StringComparison.OrdinalIgnoreCase))
            {
                currentShotPreset = p;
                return;
            }
            try
            {
                BitmapImage img;
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    img = new BitmapImage();
                    img.BeginInit();
                    img.CacheOption = BitmapCacheOption.OnLoad;
                    img.StreamSource = fs;
                    img.EndInit();
                }
                img.Freeze();
                currentShotImage = img;
                currentShotPath = path;
                currentShotPreset = p;
            }
            catch (Exception ex) { LogUi("Не удалось загрузить снимок стола: " + ex.ToString()); }
        }

        void PreviewShot_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(currentShotPath) || !File.Exists(currentShotPath)) return;
            if (shotViewer != null && shotViewer.IsLoaded)
            {
                shotViewer.Activate();
                return;
            }
            string name = currentShotPreset != null ? currentShotPreset.name : "Пресет";
            try
            {
                List<CfgMonitor> bounds = currentShotPreset == null
                    ? new List<CfgMonitor>() : PresetLayout.Load(currentShotPreset);
                shotViewer = new ShotViewer(currentShotPath, name, bounds) { Owner = this };
                shotViewer.Closed += delegate { shotViewer = null; };
                shotViewer.Show();
            }
            catch (Exception ex) { LogUi("Не удалось открыть снимок стола: " + ex.Message); }
        }

        void BtnViewScheme_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            OpenPresetScheme(p, false);
        }

        void OpenPresetScheme(Preset p, bool edit)
        {
            List<CfgMonitor> items = PresetLayout.Load(p);
            if (items.Count == 0) { Warn("У пресета нет снимка конфигурации (.cfg)."); return; }

            var names = Tools.LoadNames();
            editorMonitors.Clear();
            editorBoxes.Clear();
            editorPrimaryBoxes.Clear();
            editorPosBoxes.Clear();
            foreach (CfgMonitor cm in items)
            {
                var mi = new MonitorInfo
                {
                    Name = cm.Name,
                    MonitorId = cm.MonitorId,
                    ShortId = cm.ShortId,
                    MonitorName = cm.Label,
                    Width = cm.Width,
                    Height = cm.Height,
                    Freq = cm.Freq,
                    PosX = cm.PosX,
                    PosY = cm.PosY,
                    Active = cm.Enabled,
                    Disconnected = false,
                    Primary = cm.Primary,
                    ResolutionText = cm.Width + " X " + cm.Height,
                    PositionText = cm.PosX + ", " + cm.PosY,
                    FrequencyText = cm.Freq + " Hz",
                    OrientationText = cm.OrientIndex == 1 ? "90 Degrees"
                        : cm.OrientIndex == 2 ? "180 Degrees"
                        : cm.OrientIndex == 3 ? "270 Degrees" : "Default"
                };
                var em = new EditableMonitor
                {
                    Info = mi,
                    X = cm.PosX,
                    Y = cm.PosY,
                    Freq = cm.Freq > 0 ? cm.Freq : 60,
                    OrientIndex = Math.Max(0, Math.Min(3, cm.OrientIndex)),
                    Primary = cm.Primary,
                    Enabled = cm.Enabled
                };
                string key = cm.MonitorId.Length > 0 ? cm.MonitorId : cm.Name;
                em.CustomName = names.ContainsKey(key) ? names[key] : "";
                editorMonitors.Add(em);
            }
            selectedEm = null;
            RenderScheme();
            BuildEditorPanel();
            editingPreset = edit ? p : null;
            SchemeHint.Text = Loc.Msg(edit
                ? "Пресет «" + p.name + "»: «Сохранить» — в файл пресета, «Применить» — на мониторы без сохранения"
                : "Схема пресета «" + p.name + "» (не применена)");
            _suppressSchemeAutoRefresh = true;
            MainTabs.SelectedIndex = 1;
            _suppressSchemeAutoRefresh = false;
            SetStatus(edit
                ? "Редактируется пресет «" + p.name + "». «Сохранить» меняет файл пресета; «Применить» — только мониторы."
                : "Просмотр схемы пресета «" + p.name + "». Текущие мониторы не изменены.");
        }

        // ======================= preset actions =======================
        void BtnNew_Click(object sender, RoutedEventArgs e) { CreateOrEdit(null); }
        void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            // If there is no saved layout yet, fall back to the metadata dialog.
            if (PresetLayout.Load(p).Count == 0) { CreateOrEdit(p); return; }
            OpenPresetScheme(p, true);
        }

        void BtnRename_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            var dlg = new RenameDialog(p.name, presets.Where(x => x != p).Select(x => x.name),
                prefix: NameMarks.Preset) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            try
            {
                string oldName = p.name;
                PresetStore.Rename(p, dlg.Result);
                RefreshPresets();
                _pickerSync = true;
                PresetList.SelectedItem = presets.FirstOrDefault(x => x.name == dlg.Result);
                PresetPicker.SelectedItem = dlg.Result;
                _pickerSync = false;
                LogUi("Пресет «" + oldName + "» переименован в «" + dlg.Result + "».");
                SetStatus("Пресет переименован: " + dlg.Result);
            }
            catch (Exception ex) { Warn("Не удалось переименовать пресет: " + ex.Message); }
        }

        void BtnDuplicate_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn(Loc.T("Выберите пресет.")); return; }
            try
            {
                string oldName = p.name;
                string newName = PresetStore.Duplicate(oldName);
                RefreshPresets();
                _pickerSync = true;
                Preset target = presets.FirstOrDefault(x => x.name == newName);
                PresetList.SelectedItem = target;
                PresetPicker.SelectedItem = newName;
                _pickerSync = false;
                if (target != null) ShowDetails(target);
                LogUi(Loc.T("Пресет скопирован: ") + oldName + " → " + newName);
                SetStatus(Loc.T("Пресет скопирован: ") + newName);
            }
            catch (Exception ex) { Warn("Не удалось скопировать пресет: " + ex.Message); }
        }

        void CreateOrEdit(Preset editing)
        {
            editingPreset = null;
            var mons = MonitorService.GetMonitors().Where(m => m.Active && !m.Disconnected).ToList();
            if (mons.Count == 0) { Warn("Не удалось получить список мониторов (MultiMonitorTool не найден?)."); return; }

            var dlg = new PresetDialog(mons, editing) { Owner = this };
            if (dlg.ShowDialog() != true) return;
            Preset pr = dlg.Result;

            string oldName = editing != null ? editing.name : null;
            bool renamed = oldName != null && !string.Equals(oldName, pr.name, StringComparison.OrdinalIgnoreCase);
            try
            {
                // При переименовании переносим только те сайдкары, которые НЕ перезаписываются
                // свежим снимком конфигурации (.cfg создаётся заново ниже).
                if (renamed)
                {
                    foreach (string ext in new[] { ".dok", ".png", ".shot.txt" })
                    {
                        string dir = Tools.DirForExt(ext);
                        if (!System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
                        string a = System.IO.Path.Combine(dir, Tools.SafeName(oldName) + ext);
                        string b = System.IO.Path.Combine(dir, Tools.SafeName(pr.name) + ext);
                        try
                        {
                            if (System.IO.File.Exists(a))
                            {
                                if (System.IO.File.Exists(b)) System.IO.File.Delete(b);
                                System.IO.File.Move(a, b);
                            }
                        }
                        catch (Exception ex) { LogUi("Не удалось перенести " + ext + ": " + ex.Message); }
                    }
                }
                PresetStore.Save(pr);
                MonitorService.SaveConfig(Tools.PresetFile(pr.name, ".cfg"));
                if (renamed) PresetStore.Delete(oldName);

                RefreshPresets();
                PresetList.SelectedItem = presets.FirstOrDefault(x => x.name == pr.name);
                LogUi(editing == null ? "Создан пресет: " + pr.name : "Изменён пресет: " + pr.name);
                SetStatus("Пресет сохранён: " + pr.name);
            }
            catch (Exception ex) { Warn("Не удалось сохранить пресет: " + ex.Message); }
        }

        // «Создать» in the preset picker: one-click preset from the current monitor state.
        void CreateFromCurrentState()
        {
            var mons = CaptureAllMonitors();
            if (mons.Count == 0) { Warn("Не удалось получить текущее состояние мониторов."); return; }

            string name;
            int n = 1;
            do { name = "Новый " + n++; } while (presets.Any(p => p.name == name));

            var pr = new Preset
            {
                name = name,
                created = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
                extendFirst = true,
                desktopok = true
            };
            foreach (MonitorInfo mi in mons)
            {
                pr.monitors.Add(new MonitorRef
                {
                    name = mi.Name,
                    shortId = DisplayId(mi),
                    monitorId = mi.MonitorId,
                    enabled = mi.Active,
                    primary = mi.Primary,
                    summary = string.Format("{0}  {1}×{2} @{3} Hz  {4}, {5}{6}",
                        DisplayId(mi), mi.Width, mi.Height, mi.Freq > 0 ? mi.Freq : 60, mi.PosX, mi.PosY,
                        mi.Primary ? "  [основной]" : "")
                });
            }
            if (!pr.monitors.Any(m => m.primary))
            {
                var first = pr.monitors.FirstOrDefault(m => m.enabled);
                if (first != null) first.primary = true;
            }

            try
            {
                PresetStore.Save(pr);
                MonitorService.SaveConfig(Tools.PresetFile(pr.name, ".cfg"));

                RefreshPresets();
                Preset target = presets.FirstOrDefault(p => p.name == pr.name);
                _pickerSync = true;
                PresetList.SelectedItem = target;
                PresetPicker.SelectedItem = pr.name;
                _pickerSync = false;
                editingPreset = null;
                if (target != null) OpenPresetScheme(target, true);
                LogUi("Создан пресет «" + pr.name + "» из текущего состояния мониторов.");
                SetStatus("Создан пресет «" + pr.name + "» из текущего состояния мониторов.");
            }
            catch (Exception ex) { Warn("Не удалось создать пресет: " + ex.Message); }
        }

        void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            var r = System.Windows.MessageBox.Show(this, "Удалить пресет «" + p.name + "» (вместе с .cfg и .dok)?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            try
            {
                PresetStore.Delete(p.name);
                RefreshPresets();
                LogUi("Удалён пресет: " + p.name);
            }
            catch (Exception ex) { Warn("Не удалось удалить пресет: " + ex.Message); }
        }

        void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            Preset p = Selected;
            if (p == null) { Warn("Выберите пресет."); return; }
            if (_applying) { Warn("Применение уже выполняется, подождите."); return; }
            var r = System.Windows.MessageBox.Show(this,
                "Применить пресет «" + p.name + "»?\nМониторы временно переключатся (обычно 5–15 секунд).",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            _applying = true;
            BtnApply.IsEnabled = false;
            SetStatus("Применяю пресет: " + p.name + " ...");
            LogUi("Применяю пресет: " + p.name);
            bool withIcons = ApplyWithIconsCheck.IsChecked == true;
            string presetName = p.name;

            // Снимок списка: фоновый поток не должен зависеть от изменений UI.
            var ap = new Preset { name = p.name, created = p.created, extendFirst = p.extendFirst,
                desktopok = withIcons,
                monitors = p.monitors.Select(m => new MonitorRef
                {
                    name = m.name, shortId = m.shortId, monitorId = m.monitorId,
                    summary = m.summary, enabled = m.enabled, primary = m.primary
                }).ToList() };

            if (!App.ApplyPresetInBackground(ap, "button", withIcons, delegate(string result)
            {
                _applying = false;
                BtnApply.IsEnabled = true;
                LogUi("Готово: " + result);
                SetStatus("Пресет применён: " + presetName + " — " + result);
            }))
            {
                _applying = false;
                BtnApply.IsEnabled = true;
                Warn("Применение уже выполняется, подождите.");
            }
        }

        void PresetList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            DependencyObject hit = PresetList.InputHitTest(e.GetPosition(PresetList)) as DependencyObject;
            bool onItem = false;
            while (hit != null)
            {
                if (hit is ListBoxItem) { onItem = true; break; }
                hit = VisualTreeHelper.GetParent(hit);
            }
            if (onItem)
            {
                PresetList.ContextMenu = _itemMenu;
                return;
            }
            e.Handled = true;
            ContextMenu menu = FindResource("PresetListEmptyMenu") as ContextMenu;
            if (menu == null) return;
            TranslateMenu(menu);
            PresetList.ContextMenu = menu;
            menu.PlacementTarget = PresetList;
            menu.IsOpen = true;
        }

        void EmptyExport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new SaveFileDialog();
            dlg.FileName = "presets.mppack";
            dlg.InitialDirectory = Tools.Root;
            dlg.Filter = "Пакет пресетов (*.mppack)|*.mppack";
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                PresetStore.ExportAll(dlg.FileName);
                LogUi("Экспортированы пресеты: " + dlg.FileName);
                SetStatus("Экспортировано: " + dlg.FileName);
            }
            catch (Exception ex) { Warn("Ошибка экспорта: " + ex.Message); }
        }

        void EmptyImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.InitialDirectory = Tools.Root;
            dlg.Filter = "Пакет (*.mppack)|*.mppack|Файл пресета (*.preset.json)|*.preset.json";
            if (dlg.ShowDialog(this) != true) return;
            try
            {
                List<string> names;
                if (dlg.FileName.EndsWith(".mppack", StringComparison.OrdinalIgnoreCase))
                {
                    var groups = PresetStore.ReadPackage(dlg.FileName);
                    var preview = new ImportDialog(groups, dlg.FileName) { Owner = this };
                    if (preview.ShowDialog() != true) return;
                    PresetStore.BackupPresets();
                    names = PresetStore.ImportGroups(groups, preview.Selected);
                }
                else names = PresetStore.ImportSingleJson(dlg.FileName);
                RefreshPresets();
                if (names.Count > 0)
                {
                    Preset target = presets.FirstOrDefault(x => x.name == names[0]);
                    if (target != null)
                    {
                        _pickerSync = true;
                        PresetList.SelectedItem = target;
                        PresetPicker.SelectedItem = target.name;
                        _pickerSync = false;
                        ShowDetails(target);
                    }
                }
                LogUi("Импортировано пресетов: " + names.Count);
                SetStatus("Импортировано: " + string.Join(", ", names.ToArray()));
            }
            catch (Exception ex) { Warn("Ошибка импорта: " + ex.Message); }
        }
    }
}
