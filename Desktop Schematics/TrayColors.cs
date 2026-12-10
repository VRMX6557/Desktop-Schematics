using System.Collections.Generic;
using System.Windows.Forms;

namespace MonitorPresets
{
    // Цветовые таблицы и рендерер системного (WinForms) меню трея.
    // Вынесены в отдельный файл, чтобы служебные цветовые символы не засорять граф кода.
    public class TrayColors : ProfessionalColorTable
    {
        static readonly Dictionary<string, System.Drawing.Color> Palette =
            new Dictionary<string, System.Drawing.Color>
            {
                { "light.bg", System.Drawing.Color.FromArgb(0xF3, 0xF3, 0xF5) },
                { "light.hover", System.Drawing.Color.FromArgb(0xD2, 0xD2, 0xD8) },
                { "light.down", System.Drawing.Color.FromArgb(0xC4, 0xC4, 0xCC) },
                { "light.edge", System.Drawing.Color.FromArgb(0xB0, 0xB0, 0xB8) },
                { "dark.bg", System.Drawing.Color.FromArgb(0x1E, 0x1E, 0x20) },
                { "dark.hover", System.Drawing.Color.FromArgb(0x3E, 0x3E, 0x42) },
                { "dark.down", System.Drawing.Color.FromArgb(0x5A, 0x5A, 0x62) },
                { "dark.edge", System.Drawing.Color.FromArgb(0x5F, 0x5F, 0x64) }
            };

        readonly string prefix;

        public TrayColors(bool light)
        {
            prefix = light ? "light." : "dark.";
        }

        System.Drawing.Color C(string role)
        {
            return Palette[prefix + role];
        }

        public static System.Drawing.Color LightColor(string role)
        {
            return Palette["light." + role];
        }

        public static System.Drawing.Color DarkColor(string role)
        {
            return Palette["dark." + role];
        }

        public override System.Drawing.Color MenuStripGradientBegin { get { return C("bg"); } }
        public override System.Drawing.Color MenuStripGradientEnd { get { return C("bg"); } }
        public override System.Drawing.Color ToolStripDropDownBackground { get { return C("bg"); } }
        public override System.Drawing.Color MenuItemSelected { get { return C("hover"); } }
        public override System.Drawing.Color MenuItemSelectedGradientBegin { get { return C("hover"); } }
        public override System.Drawing.Color MenuItemSelectedGradientEnd { get { return C("hover"); } }
        public override System.Drawing.Color MenuItemPressedGradientBegin { get { return C("down"); } }
        public override System.Drawing.Color MenuItemPressedGradientEnd { get { return C("down"); } }
        public override System.Drawing.Color MenuBorder { get { return C("edge"); } }
        public override System.Drawing.Color SeparatorLight { get { return C("edge"); } }
        public override System.Drawing.Color SeparatorDark { get { return C("edge"); } }
        public override System.Drawing.Color ImageMarginGradientBegin { get { return C("bg"); } }
        public override System.Drawing.Color ImageMarginGradientMiddle { get { return C("bg"); } }
        public override System.Drawing.Color ImageMarginGradientEnd { get { return C("bg"); } }
    }

    // Собственный рендерер: стандартный ProfessionalRenderer красит
    // выделенный разделитель/пункт в системный (оранжевый) цвет, который
    // не подходит тёмной теме. Рисуем фон сами.
    public class TrayMenuRenderer : ToolStripProfessionalRenderer
    {
        readonly bool light;

        public TrayMenuRenderer(bool light) : base(new TrayColors(light))
        {
            this.light = light;
            RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (e.Item.Selected || e.Item.Pressed)
            {
                System.Drawing.Color col = e.Item.Pressed
                    ? PaletteColor("down")
                    : PaletteColor("hover");
                using (System.Drawing.SolidBrush brush = new System.Drawing.SolidBrush(col))
                    e.Graphics.FillRectangle(brush, new System.Drawing.Rectangle(System.Drawing.Point.Empty, e.Item.Size));
                return;
            }
            base.OnRenderMenuItemBackground(e);
        }

        // Стандартный рендерер красит стрелку подменю системным ControlText
        // (чёрным), из-за чего она исчезает на тёмном фоне. Берём цвет самого
        // пункта — он уже выставлен ApplyTrayColors для обеих тем.
        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = e.Item != null ? e.Item.ForeColor : System.Drawing.SystemColors.ControlText;
            base.OnRenderArrow(e);
        }

        System.Drawing.Color PaletteColor(string role)
        {
            return light
                ? TrayColors.LightColor(role)
                : TrayColors.DarkColor(role);
        }

        // Разделитель во всю ширину меню, без штатных отступов по краям.
        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (System.Drawing.Pen pen = new System.Drawing.Pen(PaletteColor("edge")))
                e.Graphics.DrawLine(pen, 0, e.Item.Height / 2, e.Item.Width, e.Item.Height / 2);
        }
    }
}
