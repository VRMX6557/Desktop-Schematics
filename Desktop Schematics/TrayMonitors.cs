using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MonitorPresets
{
    // Ползунок для меню трея: цветной трек, круглый бегунок и значение справа.
    // Без текстовых подписей: верхний ползунок — яркость, нижний — затемнение.
    public class TraySlider : Control
    {
        int value;
        bool valueEnabled = true;
        bool dragging;
        bool hover;

        public Color AccentColor = Color.FromArgb(0xB9, 0x8A, 0x22);
        public Color TrackColor = Color.FromArgb(0x4A, 0x4A, 0x50);
        public Color ThumbColor = Color.FromArgb(0xE1, 0xE1, 0xE1);
        public Color TextColor = Color.FromArgb(0xE1, 0xE1, 0xE1);

        public event EventHandler ValueChanged;

        const int TrackHeight = 4;
        const int ThumbSize = 12;
        const int ValueWidth = 40;

        public TraySlider()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Width = 228;
            Height = 22;
            TabStop = true;
            Cursor = Cursors.Hand;
        }

        public int Value
        {
            get { return value; }
            set { SetValue(value, false); }
        }

        public bool ValueEnabled
        {
            get { return valueEnabled; }
            set
            {
                if (valueEnabled == value) return;
                valueEnabled = value;
                Invalidate();
            }
        }

        public void SetValue(int v, bool raise)
        {
            int clamped = v < 0 ? 0 : (v > 100 ? 100 : v);
            if (clamped == value) return;
            value = clamped;
            Invalidate();
            if (raise && ValueChanged != null) ValueChanged(this, EventArgs.Empty);
        }

        // Отступы на радиус бегунка (6 px) + запас, чтобы крайние положения не обрезались.
        int TrackLeft { get { return 8; } }
        int TrackRight { get { return Math.Max(TrackLeft + 1, Width - ValueWidth - 8); } }

        static Color WithOpacity(Color c, float opacity)
        {
            int a = (int)Math.Round(255f * Math.Max(0f, Math.Min(1f, opacity)));
            return Color.FromArgb(a, c.R, c.G, c.B);
        }

        static void FillRound(Graphics g, Brush brush, RectangleF r, float radius)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            using (GraphicsPath path = new GraphicsPath())
            {
                if (d <= 0.5f)
                {
                    path.AddRectangle(r);
                }
                else
                {
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                }
                g.FillPath(brush, path);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color bg = Parent != null ? Parent.BackColor : BackColor;
            using (SolidBrush bgBrush = new SolidBrush(bg))
                g.FillRectangle(bgBrush, ClientRectangle);

            int left = TrackLeft;
            int right = TrackRight;
            int cy = Height / 2;
            int trackW = Math.Max(1, right - left);
            float opacity = valueEnabled ? 1f : 0.45f;
            float trackY = cy - TrackHeight / 2f;

            using (SolidBrush trackBrush = new SolidBrush(WithOpacity(TrackColor, opacity)))
                FillRound(g, trackBrush, new RectangleF(left, trackY, trackW, TrackHeight), 2f);

            int thumbX = left + (int)Math.Round(trackW * (value / 100.0));
            if (value > 0)
            {
                using (SolidBrush fillBrush = new SolidBrush(WithOpacity(AccentColor, opacity)))
                    FillRound(g, fillBrush, new RectangleF(left, trackY, Math.Max(0, thumbX - left), TrackHeight), 2f);
            }

            Color thumb = WithOpacity(ThumbColor, opacity);
            if (valueEnabled && hover) thumb = WithOpacity(AccentColor, 1f);
            using (SolidBrush thumbBrush = new SolidBrush(thumb))
                g.FillEllipse(thumbBrush, thumbX - ThumbSize / 2f, cy - ThumbSize / 2f, ThumbSize, ThumbSize);

            string text = valueEnabled ? value.ToString() + "%" : "\u2014";
            using (SolidBrush textBrush = new SolidBrush(WithOpacity(TextColor, valueEnabled ? 1f : 0.55f)))
            using (StringFormat sf = new StringFormat())
            {
                sf.Alignment = StringAlignment.Far;
                sf.LineAlignment = StringAlignment.Center;
                sf.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(text, Font, textBrush, new RectangleF(right + 2, 0, Width - right - 4, Height), sf);
            }
        }

        void SetFromX(int x)
        {
            int left = TrackLeft;
            int right = TrackRight;
            double ratio = (x - left) / (double)Math.Max(1, right - left);
            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;
            SetValue((int)Math.Round(ratio * 100.0), true);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (!valueEnabled || e.Button != MouseButtons.Left) return;
            Focus();
            dragging = true;
            Capture = true;
            SetFromX(e.X);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) SetFromX(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                dragging = false;
                Capture = false;
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = false;
            Invalidate();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!valueEnabled) return;
            SetValue(value + (e.Delta > 0 ? 5 : -5), true);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!valueEnabled) return;
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Down) { SetValue(value - 1, true); e.Handled = true; }
            else if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Up) { SetValue(value + 1, true); e.Handled = true; }
            else if (e.KeyCode == Keys.Home) { SetValue(0, true); e.Handled = true; }
            else if (e.KeyCode == Keys.End) { SetValue(100, true); e.Handled = true; }
        }
    }

    // Подменю трея «Мониторы»: все включённые мониторы, под именем — ползунки
    // яркости и затемнения. Изменения применяются сразу.
    public static class TrayMonitorMenu
    {
        static readonly object brightnessSync = new object();
        static readonly object brightnessApplySync = new object();
        static readonly Dictionary<string, int> pendingBrightness = new Dictionary<string, int>();
        static readonly Dictionary<string, bool> brightnessWorker = new Dictionary<string, bool>();

        public static ToolStripMenuItem Build(ContextMenuStrip menu, bool light, Action<string> log)
        {
            ToolStripMenuItem sub = new ToolStripMenuItem(Loc.T("Мониторы"));
            sub.DropDown.BackColor = menu.BackColor;
            sub.DropDown.ForeColor = menu.ForeColor;
            ToolStripDropDownMenu subMenu = sub.DropDown as ToolStripDropDownMenu;
            if (subMenu != null)
            {
                subMenu.ShowImageMargin = false;
                subMenu.ShowCheckMargin = false;
            }
            FillItems(sub.DropDownItems, sub.DropDown, menu, light, log);
            return sub;
        }

        // Заполняет пункты мониторов напрямую в меню (для одиночного клика по иконке трея)
        // или в подменю «Мониторы» (для контекстного меню).
        public static void FillItems(ToolStripItemCollection target, ToolStrip dropDown,
                                     ContextMenuStrip menu, bool light, Action<string> log)
        {
            List<MonitorInfo> monitors = new List<MonitorInfo>();
            try { monitors = MonitorService.GetMonitors(); }
            catch (Exception ex) { if (log != null) log("tray monitors: " + ex.Message); }

            Dictionary<string, string> names = new Dictionary<string, string>();
            try { names = Tools.LoadNames(); }
            catch (Exception ex) { if (log != null) log("tray monitor names: " + ex.Message); }
            int maxLabelWidth = 0;

            foreach (MonitorInfo m in monitors)
            {
                if (m == null || !m.Active || m.Disconnected) continue;
                MonitorInfo mon = m;
                bool demo = DemoMode.Enabled;
                DemoMonitor dm = demo ? FindDemoMonitor(mon) : null;

                ToolStripLabel header = new ToolStripLabel(MonitorLabel(mon, names));
                header.Font = new Font(menu.Font, FontStyle.Bold);
                header.ForeColor = menu.ForeColor;
                header.Padding = new Padding(0, 4, 0, 2);
                int labelWidth = header.GetPreferredSize(Size.Empty).Width;
                if (labelWidth > maxLabelWidth) maxLabelWidth = labelWidth;
                target.Add(header);

                bool brightOn = false;
                int brightValue = 0;
                if (demo)
                {
                    brightOn = dm != null && dm.Enabled && dm.BrightnessOn;
                    brightValue = dm != null ? Clamp(dm.Brightness) : 100;
                }
                else
                {
                    BrightnessInfo info = new BrightnessInfo();
                    try { info = DisplayService.GetBrightnessInfo(mon); }
                    catch (Exception ex) { if (log != null) log("tray brightness read: " + ex.Message); }
                    brightOn = info.Kind != BrightnessKind.None && info.Current >= 0;
                    brightValue = brightOn ? Clamp(info.Current) : 0;
                }
                // Без DDC/CI и WMI ползунок яркости не показываем: остаётся только затемнение.
                if (brightOn)
                {
                    TraySlider bright = MakeSlider(menu, light, true, true, brightValue);
                    bright.ValueChanged += delegate { OnBrightnessChanged(mon, dm, bright.Value, log); };
                    target.Add(MakeHost(bright, menu));
                }

                int dimValue = 100;
                if (demo) dimValue = dm != null ? Clamp(dm.Dimming) : 100;
                else
                {
                    try { dimValue = Clamp(DimOverlayManager.GetDimming(mon)); }
                    catch (Exception ex) { if (log != null) log("tray dimming read: " + ex.Message); }
                }
                TraySlider dim = MakeSlider(menu, light, false, true, dimValue);
                dim.ValueChanged += delegate { OnDimmingChanged(mon, dm, dim.Value, log); };
                target.Add(MakeHost(dim, menu));
            }

            if (target.Count == 0)
            {
                ToolStripMenuItem empty = new ToolStripMenuItem(Loc.T("(нет мониторов)"));
                empty.Enabled = false;
                target.Add(empty);
                int emptyWidth = empty.GetPreferredSize(Size.Empty).Width;
                if (emptyWidth > maxLabelWidth) maxLabelWidth = emptyWidth;
            }
            // Штатный AutoSize подменю WinForms оставляет справа ~28 px пустоты.
            // Фиксируем ширину по содержимому (контрол + равные поля), высоту берём расчётную.
            int contentWidth = Math.Max(228, maxLabelWidth);
            int menuHeight = dropDown.GetPreferredSize(Size.Empty).Height;
            dropDown.AutoSize = false;
            dropDown.Size = new Size(contentWidth + 16, menuHeight);
        }

        static int Clamp(int v)
        {
            return v < 0 ? 0 : (v > 100 ? 100 : v);
        }

        static string MonitorKey(MonitorInfo m)
        {
            if (m == null) return "";
            if (!string.IsNullOrEmpty(m.MonitorId)) return m.MonitorId;
            if (!string.IsNullOrEmpty(m.ShortId)) return m.ShortId;
            return m.Name ?? "";
        }

        static string MonitorLabel(MonitorInfo m, Dictionary<string, string> names)
        {
            string key = m.MonitorId.Length > 0 ? m.MonitorId :
                         (m.ShortId.Length > 0 ? m.ShortId : m.Name);
            string custom = "";
            string value;
            if (names != null && names.TryGetValue(key, out value)) custom = value ?? "";
            string shortId = m.ShortId.Length > 0 ? m.ShortId : m.Name;
            return custom.Length > 0 && !string.Equals(custom, shortId, StringComparison.OrdinalIgnoreCase)
                ? custom + " (" + shortId + ")" : shortId;
        }

        static DemoMonitor FindDemoMonitor(MonitorInfo m)
        {
            foreach (DemoMonitor dm in DemoData.Monitors)
            {
                if (dm == null) continue;
                if (!string.IsNullOrEmpty(m.MonitorId) &&
                    string.Equals(dm.MonitorId, m.MonitorId, StringComparison.OrdinalIgnoreCase)) return dm;
                if (!string.IsNullOrEmpty(m.ShortId) &&
                    string.Equals(dm.MonitorId, m.ShortId, StringComparison.OrdinalIgnoreCase)) return dm;
                if (string.Equals(dm.Name, m.Name, StringComparison.OrdinalIgnoreCase)) return dm;
            }
            return null;
        }

        static TraySlider MakeSlider(ContextMenuStrip menu, bool light, bool brightness, bool enabled, int value)
        {
            TraySlider s = new TraySlider();
            s.BackColor = menu.BackColor;
            s.ForeColor = menu.ForeColor;
            s.TextColor = menu.ForeColor;
            s.AccentColor = brightness
                ? (light ? Color.FromArgb(0xE9, 0xB8, 0x24) : Color.FromArgb(0xB9, 0x8A, 0x22))
                : Color.FromArgb(0x8B, 0x62, 0xD6);
            s.TrackColor = light ? Color.FromArgb(0xC4, 0xC4, 0xCC) : Color.FromArgb(0x4A, 0x4A, 0x50);
            s.ThumbColor = light ? Color.FromArgb(0x1E, 0x1E, 0x22) : Color.FromArgb(0xE1, 0xE1, 0xE1);
            s.ValueEnabled = enabled;
            s.Value = value;
            return s;
        }

        static ToolStripControlHost MakeHost(TraySlider slider, ContextMenuStrip menu)
        {
            ToolStripControlHost host = new ToolStripControlHost(slider);
            host.AutoSize = false;
            host.Size = new Size(228, 24);
            host.Margin = Padding.Empty;
            host.Padding = Padding.Empty;
            host.BackColor = menu.BackColor;
            slider.BackColor = menu.BackColor;
            slider.Width = 228;
            slider.Height = 22;
            return host;
        }

        static void OnBrightnessChanged(MonitorInfo mon, DemoMonitor dm, int value, Action<string> log)
        {
            int v = Clamp(value);
            if (DemoMode.Enabled)
            {
                if (dm != null)
                {
                    dm.Brightness = v;
                    DemoData.Notify();
                }
                return;
            }
            string key = MonitorKey(mon);
            lock (brightnessSync)
            {
                pendingBrightness[key] = v;
                bool running;
                if (brightnessWorker.TryGetValue(key, out running) && running) return;
                brightnessWorker[key] = true;
            }
            Task.Run(delegate
            {
                try
                {
                    while (true)
                    {
                        int next;
                        lock (brightnessSync)
                        {
                            if (!pendingBrightness.ContainsKey(key))
                            {
                                brightnessWorker[key] = false;
                                return;
                            }
                            next = pendingBrightness[key];
                            pendingBrightness.Remove(key);
                        }
                        bool applied;
                        lock (brightnessApplySync) { applied = DisplayService.SetBrightness(mon, next); }
                        if (!applied && log != null)
                            log("tray brightness failed: " + mon.ShortId + " " + next);
                    }
                }
                catch (Exception ex)
                {
                    lock (brightnessSync)
                    {
                        brightnessWorker[key] = false;
                        pendingBrightness.Remove(key);
                    }
                    if (log != null) log("tray brightness error: " + ex.Message);
                }
            });
        }

        static void OnDimmingChanged(MonitorInfo mon, DemoMonitor dm, int value, Action<string> log)
        {
            int v = Clamp(value);
            if (DemoMode.Enabled)
            {
                if (dm != null)
                {
                    dm.Dimming = v;
                    DemoData.Notify();
                }
                return;
            }
            try { DimOverlayManager.Show(mon, v); }
            catch (Exception ex) { if (log != null) log("tray dimming error: " + ex.Message); }
        }
    }
}
