using System;

namespace MonitorPresets
{
    public enum GradientMode { ByLuminance, Linear }

    public sealed class TintOptions
    {
        public System.Windows.Media.Color Color1 { get; set; }
        public System.Windows.Media.Color? Color2 { get; set; }
        public GradientMode GradientMode { get; set; }
        public double GradientAngle { get; set; }
        public double Saturation { get; set; }
        public double Opacity { get; set; }
        public System.Windows.Media.Color? BackgroundColor { get; set; }

        public TintOptions()
        {
            this.Color1 = System.Windows.Media.Color.FromRgb(255, 0, 0);
            this.GradientMode = GradientMode.ByLuminance;
            this.GradientAngle = 0;
            this.Saturation = 1;
            this.Opacity = 1;
        }

        public TintOptions(System.Windows.Media.Color color1) : this()
        {
            this.Color1 = color1;
        }
    }
}
