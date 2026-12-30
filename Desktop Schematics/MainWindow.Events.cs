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
        bool _eventHistoryVisible;

        public void RefreshEventsPublic() { RefreshEvents(); }

        void BtnEventHistory_Click(object sender, RoutedEventArgs e)
        {
            _eventHistoryVisible = !_eventHistoryVisible;
            BtnEventHistory.Content = _eventHistoryVisible ? Loc.T("Правила") : Loc.T("История");
            BtnEventHistory.ToolTip = _eventHistoryVisible ? Loc.T("Показать правила событий") : Loc.T("Показать историю событий");
            BtnEventClearHistory.Visibility = _eventHistoryVisible ? Visibility.Visible : Visibility.Collapsed;
            RefreshEvents();
        }

        void RefreshEvents()
        {
            var data = EventStore.Load();
            var items = new List<object>();
            if (_eventHistoryVisible)
            {
                // История показывается отдельно, по кнопке, без дублей в списке правил.
                int start = Math.Max(0, data.history.Count - 20);
                for (int i = start; i < data.history.Count; i++) items.Add(data.history[i]);
            }
            else
            {
                foreach (EventBinding b in data.rules) items.Add(b);
                items.Add(new EventCreateMarker());
            }
            EventList.ItemsSource = items;
        }

        // Правила берём из списка: чекбокс меняет объект на месте, перечитывать файл не нужно.
        List<EventBinding> CurrentEventRules()
        {
            var rules = new List<EventBinding>();
            if (EventList.ItemsSource == null) return rules;
            foreach (object o in EventList.ItemsSource)
            {
                var b = o as EventBinding;
                if (b != null) rules.Add(b);
            }
            return rules;
        }

        // Сохраняем правила вместе с историей, иначе правка правил вытерла бы журнал.
        void CommitEvents(List<EventBinding> rules)
        {
            EventStore.Save(rules, EventStore.Load().history);
            EventManager.Reload();
            RefreshEvents();
        }

        EventBinding SelectedEvent
        {
            get { return EventList.SelectedItem as EventBinding; }
        }

        void EventList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // По строке правила — меню правила; по истории, разделителю и пустому
            // месту — меню колонки.
            DependencyObject hit = EventList.InputHitTest(e.GetPosition(EventList)) as DependencyObject;
            while (hit != null && !(hit is ListBoxItem))
                hit = ParentOf(hit);
            ListBoxItem row = hit as ListBoxItem;
            object item = row == null ? null : EventList.ItemContainerGenerator.ItemFromContainer(row);
            if (item is EventBinding)
            {
                EventList.SelectedItem = item;
                EventList.ContextMenu = _evItemMenu;
                return;
            }

            e.Handled = true;
            EventList.SelectedItem = null;
            EventList.ContextMenu = _evEmptyMenu;
            if (_evEmptyMenu != null)
            {
                _evEmptyMenu.PlacementTarget = EventList;
                _evEmptyMenu.IsOpen = true;
            }
        }

        void EventMenuCreate_Click(object sender, RoutedEventArgs e) { EditEvent(null, false); }
        void EventMenuEdit_Click(object sender, RoutedEventArgs e) { EditEvent(SelectedEvent, false); }
        void EventMenuDuplicate_Click(object sender, RoutedEventArgs e) { EditEvent(SelectedEvent, true); }

        void EditEvent(EventBinding existing, bool duplicate)
        {
            // Правило с неизвестным типом открывать нельзя: правка испортила бы его.
            // Оно остаётся в списке и удаляется через контекстное меню.
            if (existing != null && Array.IndexOf(EventStore.Types, existing.type) < 0)
            {
                Warn(Loc.T("Неизвестное событие")); return;
            }

            // Дублирование заполняет форму из исходного правила, но отдельным объектом:
            // правка дубля не должна менять оригинал.
            EventBinding seed = existing;
            if (existing != null && duplicate)
                seed = new EventBinding
                {
                    type = existing.type,
                    profileMode = existing.profileMode,
                    profile = existing.profile,
                    profileScheme = existing.profileScheme,
                    profileIcons = existing.profileIcons,
                    profileWindows = existing.profileWindows,
                    scheme = existing.scheme,
                    icons = existing.icons,
                    enabled = existing.enabled,
                    param = existing.param,
                    delay = existing.delay,
                    action = existing.action,
                    saveProfile = existing.saveProfile,
                    saveScheme = existing.saveScheme,
                    saveIcons = existing.saveIcons,
                    saveWindows = existing.saveWindows,
                    saveProfileTemplate = existing.saveProfileTemplate,
                    saveSchemeTemplate = existing.saveSchemeTemplate,
                    saveIconsTemplate = existing.saveIconsTemplate,
                    saveWindowsTemplate = existing.saveWindowsTemplate,
                    brightness = existing.brightness,
                    dimming = existing.dimming
                };
            var dlg = new EventDialog(seed) { Owner = this };
            if (existing != null && !duplicate)
                dlg.originalConditionKey = EventStore.ConditionKey(existing);
            if (dlg.ShowDialog() != true || dlg.Binding == null) return;

            List<EventBinding> rules = CurrentEventRules();
            if (existing != null && !duplicate)
            {
                int idx = rules.IndexOf(existing);
                if (idx >= 0) rules[idx] = dlg.Binding;
                else rules.Add(dlg.Binding);
            }
            else rules.Add(dlg.Binding);

            CommitEvents(rules);
            LogUi(existing == null || duplicate
                ? Loc.T("Правило события создано")
                : Loc.T("Правило события изменено"));
            SetStatus(Loc.T("Правила событий сохранены"));
        }

        void EventMenuDelete_Click(object sender, RoutedEventArgs e)
        {
            EventBinding b = SelectedEvent;
            if (b == null) { Warn(Loc.T("Выберите правило события.")); return; }
            var r = ThemedMessageBox.Show(this,
                Loc.T("Удалить правило «") + b.Description + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            List<EventBinding> rules = CurrentEventRules();
            rules.Remove(b);
            CommitEvents(rules);
            LogUi(Loc.T("Удалено правило события: ") + b.Description);
        }

        // Этап 6: «Повторить» из истории — тот же ApplyBinding, что у событий и клавиш.
        void EventHistoryRepeat_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            EventRecord rec = btn == null ? null : btn.DataContext as EventRecord;
            if (rec == null || !rec.CanRepeat) return;
            string scheme = rec.Scheme ?? "-";
            string icons = rec.Icons ?? "-";
            string windows = rec.Windows ?? "-";
            bool brightness = !rec.ApplyBrightness.HasValue || rec.ApplyBrightness.Value;
            bool dimming = !rec.ApplyDimming.HasValue || rec.ApplyDimming.Value;
            bool applyLayout = !rec.ApplyLayout.HasValue || rec.ApplyLayout.Value;
            string label = Loc.T("Повтор") + ": " + (rec.Preset ?? "");
            string failure = null;
            bool started = App.ApplyBinding(scheme, icons, windows, label, brightness, dimming, applyLayout,
                delegate(string msg) { failure = msg; }, ProfileNameForHistory(rec));
            if (started)
            {
                SetStatus(Loc.T("Повтор применения запущен: ") + label);
                LogUi(Loc.T("Повтор применения: ") + label);
            }
            else if (!string.IsNullOrEmpty(failure))
            {
                SetStatus(failure);
                LogUi(failure);
            }
            else
            {
                SetStatus(Loc.T("Повтор не выполнен."));
            }
        }

        // Профильные записи истории: Preset = имя профиля, Scheme = схема профиля.
        // У обычных схемных событий Preset == Scheme. Формат хранения не меняем.
        static string ProfileNameForHistory(EventRecord rec)
        {
            if (rec == null) return null;
            string preset = rec.Preset;
            if (string.IsNullOrEmpty(preset)) return null;
            if (string.Equals(preset, rec.Scheme, StringComparison.Ordinal)) return null;
            try
            {
                foreach (ProfileBinding p in ProfileStore.Load())
                {
                    if (p != null && string.Equals(p.name, preset, StringComparison.Ordinal)) return preset;
                }
            }
            catch (Exception ex) { Log.Write("event repeat profile lookup: " + ex.Message); }
            return null;
        }

        void EventClearHistory_Click(object sender, RoutedEventArgs e)
        {
            var r = ThemedMessageBox.Show(this,
                Loc.T("Очистить историю событий?"),
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;
            EventStore.Save(EventStore.Load().rules, new List<EventRecord>());
            RefreshEvents();
            SetStatus(Loc.T("История событий очищена"));
        }

        // Чекбокс в карточке меняет флаг правила.
        void EventEnabled_Click(object sender, RoutedEventArgs e)
        {
            CheckBox cb = sender as CheckBox;
            if (cb == null) return;
            EventBinding b = cb.DataContext as EventBinding;
            if (b == null) return;

            b.enabled = cb.IsChecked == true;
            CommitEvents(CurrentEventRules());
            SetStatus(b.enabled
                ? Loc.T("Правило события включено")
                : Loc.T("Правило события отключено"));
        }
    }
}
