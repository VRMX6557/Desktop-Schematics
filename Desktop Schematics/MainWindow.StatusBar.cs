using System;
using System.Windows;
using System.Windows.Threading;

namespace MonitorPresets
{
    public partial class MainWindow : Window
    {
        // Раз в минуту: «Сегодня» должно смениться на дату после полуночи.
        DispatcherTimer statusClockTimer;

        void StartStatusClock()
        {
            if (statusClockTimer != null) return;
            statusClockTimer = new DispatcherTimer(DispatcherPriority.Background);
            statusClockTimer.Interval = TimeSpan.FromMinutes(1);
            statusClockTimer.Tick += StatusClock_Tick;
            statusClockTimer.Start();
        }

        void StopStatusClock()
        {
            if (statusClockTimer == null) return;
            statusClockTimer.Stop();
            statusClockTimer.Tick -= StatusClock_Tick;
            statusClockTimer = null;
        }

        void StatusClock_Tick(object sender, EventArgs e)
        {
            RefreshStatusInfo();
        }

        // Этап 57: информационные чипы строки состояния (профиль/схема и время).
        void RefreshStatusInfo()
        {
            if (StatusInfoPanel == null) return;
            if (!AppSettings.ShowStatusBar)
            {
                StatusInfoPanel.Visibility = Visibility.Collapsed;
                return;
            }
            string kind = AppliedState.LastKind;
            string target = AppliedState.LastTargetName;
            bool showProfile = AppliedState.LastKind != null && !string.IsNullOrEmpty(AppliedState.LastTargetName);
            if (StatusProfileChip != null)
            {
                if (showProfile)
                {
                    StatusKindText.Text = AppliedState.LastKind == "scheme" ? Loc.T("Схема") : Loc.T("Профиль");
                    StatusNameText.Text = target;
                    StatusProfileChip.Visibility = Visibility.Visible;
                }
                else
                {
                    StatusProfileChip.Visibility = Visibility.Collapsed;
                }
            }
            DateTime? at = AppliedState.LastAppliedAt;
            bool showTime = at.HasValue;
            if (StatusTimeChip != null)
            {
                if (showTime)
                {
                    DateTime dt = at.Value;
                    StatusTimeText.Text = dt.Date == DateTime.Today
                        ? Loc.T("Сегодня") + ", " + dt.ToString("HH:mm")
                        : dt.ToString("dd.MM.yyyy, HH:mm");
                    StatusTimeChip.Visibility = Visibility.Visible;
                }
                else
                {
                    StatusTimeChip.Visibility = Visibility.Collapsed;
                }
            }
            StatusInfoPanel.Visibility = (showProfile || showTime) ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
