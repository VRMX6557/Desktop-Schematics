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
        // Служебная кнопка «Создать» всегда присутствует в списке, поэтому
        // пустоту определяем по реальным привязкам, а не по Items.Count.
        public static readonly DependencyProperty HotkeysEmptyProperty =
            DependencyProperty.Register("HotkeysEmpty", typeof(bool), typeof(MainWindow),
                                        new PropertyMetadata(true));

        public bool HotkeysEmpty
        {
            get { return (bool)GetValue(HotkeysEmptyProperty); }
            set { SetValue(HotkeysEmptyProperty, value); }
        }

        void RefreshHotkeys()
        {
            var items = new List<object>();
            foreach (HotkeyBinding h in HotkeyStore.Load()) items.Add(h);
            bool empty = !items.Any(i => i is HotkeyBinding);
            HotkeysEmpty = empty;
            items.Add(new HotkeyCreateMarker());
            HotkeyList.ItemsSource = items;
        }

        HotkeyBinding SelectedHotkey
        {
            get { return HotkeyList.SelectedItem as HotkeyBinding; }
        }

        void HotkeyList_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e)
        {
            // По строке — меню строки; по пустому месту — меню колонки.
            DependencyObject hit = HotkeyList.InputHitTest(e.GetPosition(HotkeyList)) as DependencyObject;
            while (hit != null && !(hit is ListBoxItem))
                hit = VisualTreeHelper.GetParent(hit);
            ListBoxItem row = hit as ListBoxItem;
            object item = row == null ? null : HotkeyList.ItemContainerGenerator.ItemFromContainer(row);
            // Строка «Создать» тоже является ListBoxItem, растянутым на всю ширину списка.
            // По ней должно открываться меню колонки, а не меню карточки.
            if (item is HotkeyBinding)
            {
                HotkeyList.SelectedItem = item;
                HotkeyList.ContextMenu = _hkItemMenu;
                return;
            }

            e.Handled = true;
            HotkeyList.SelectedItem = null;
            HotkeyList.ContextMenu = _hkEmptyMenu;
            if (_hkEmptyMenu != null)
            {
                _hkEmptyMenu.PlacementTarget = HotkeyList;
                _hkEmptyMenu.IsOpen = true;
            }
        }

        // Подсказка открывается правым краем у курсора — сдвигаем на свою ширину,
        // чтобы левый верхний угол совпадал с курсором.
        void ToolTip_Opened(object sender, RoutedEventArgs e)
        {
            ToolTip tip = sender as ToolTip;
            if (tip == null) return;
            double w = tip.ActualWidth;
            if (w <= 0)
            {
                tip.Measure(new Size(2000, 2000));
                w = tip.DesiredSize.Width;
            }
            if (w > 0) tip.HorizontalOffset = w;
        }

        // Контекстное меню открывается по умолчанию правым краем у курсора.
        // Сдвигаем его на собственную ширину: левый верхний угол совпадает с курсором.
        void ContextMenu_Opened(object sender, RoutedEventArgs e)
        {
            ContextMenu menu = sender as ContextMenu;
            if (menu == null) return;
            double w = menu.ActualWidth;
            if (w <= 0)
            {
                menu.Measure(new Size(2000, 2000));
                w = menu.DesiredSize.Width;
            }
            if (w > 0) menu.HorizontalOffset = w;
        }

        void HotkeyMenuCreate_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(null, false);
        }

        void HotkeyItemDuplicate_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(SelectedHotkey, true);
        }

        void HotkeyItemEdit_Click(object sender, RoutedEventArgs e)
        {
            EditHotkey(SelectedHotkey, false);
        }

        void EditHotkey(HotkeyBinding existing, bool duplicate)
        {
            if (existing == null && duplicate) return;
            var names = new List<string>();
            foreach (Scheme sc in SchemeStore.LoadAll()) names.Add(sc.name);
            var iconNames = IconLayoutStore.List();
            if (names.Count == 0 && iconNames.Count == 0 && BindingProfiles.CountProfiles() == 0)
            {
                Warn(Loc.T("Нет ни схем, ни значков, ни профилей"));
                return;
            }

            var dlg = new HotkeyDialog(existing, names, iconNames, duplicate);
            dlg.Owner = this;
            if (dlg.ShowDialog() != true || dlg.Result == null) return;

            var items = HotkeyStore.Load();
            if (existing == null || duplicate)
            {
                items.Add(dlg.Result);
            }
            else
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (string.Equals(items[i].combo, existing.combo, StringComparison.OrdinalIgnoreCase))
                    {
                        // Редактирование не должно включать отключённую ранее привязку.
                        dlg.Result.enabled = existing.enabled;
                        items[i] = dlg.Result;
                        break;
                    }
                }
            }
            CommitHotkeys(items);
        }

        void HotkeyItemDelete_Click(object sender, RoutedEventArgs e)
        {
            HotkeyBinding b = SelectedHotkey;
            if (b == null) { Warn(Loc.T("Выберите горячую клавишу.")); return; }
            var r = ThemedMessageBox.Show(this,
                Loc.T("Удалить привязку «") + b.combo + "»?",
                Loc.T("Подтверждение"), MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;

            var items = HotkeyStore.Load();
            for (int i = 0; i < items.Count; i++)
            {
                if (string.Equals(items[i].combo, b.combo, StringComparison.OrdinalIgnoreCase))
                {
                    items.RemoveAt(i);
                    break;
                }
            }
            CommitHotkeys(items);
            LogUi(Loc.T("Удалена привязка: ") + b.combo);
        }

        void HotkeyMenuImport_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog();
            dlg.Title = Loc.T("Импорт привязок");
            dlg.Filter = "Hotkeys (*.hotkeys.json)|*.hotkeys.json|JSON (*.json)|*.json";
            dlg.InitialDirectory = Tools.Root;
            if (dlg.ShowDialog(this) != true) return;

            List<HotkeyBinding> incoming;
            try { incoming = HotkeyStore.ReadFile(dlg.FileName); }
            catch (Exception ex) { Warn(ex.Message); return; }

            var items = HotkeyStore.Load();
            var used = new List<string>();
            foreach (HotkeyBinding h in items) used.Add(h.combo);
            var names = new List<string>();
            foreach (Scheme sc in SchemeStore.LoadAll()) names.Add(sc.name);
            var iconNames = IconLayoutStore.List();

            int added = 0, skipped = 0;
            foreach (HotkeyBinding b in incoming)
            {
                if (b == null) { skipped++; continue; }
                if (HotkeyStore.Validate(b, used, names, iconNames) != null) { skipped++; continue; }
                items.Add(b);
                used.Add(b.combo);
                added++;
            }

            CommitHotkeys(items);
            LogUi(Loc.T("Импортировано: ") + added + " / " + skipped);
        }

        void CommitHotkeys(List<HotkeyBinding> items)
        {
            HotkeyStore.Save(items);
            RefreshHotkeys();
            List<string> failed = HotkeyManager.Reload();
            if (failed.Count > 0)
            {
                string msg = Loc.T("Не удалось зарегистрировать: ") + string.Join(", ", failed.ToArray());
                LogUi(msg);
                SetStatus(msg);
            }
            else
            {
                SetStatus(Loc.T("Горячие клавиши сохранены") + ": " + items.Count);
            }
        }

        // Чекбокс в карточке: сохраняем флаг и сразу перерегистрируем горячие клавиши.
        void HotkeyEnabled_Click(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var b = cb == null ? null : cb.DataContext as HotkeyBinding;
            if (b == null) return;

            b.enabled = cb.IsChecked == true;
            var items = new List<HotkeyBinding>();
            foreach (object o in HotkeyList.ItemsSource)
            {
                var h = o as HotkeyBinding;
                if (h != null) items.Add(h);
            }
            HotkeyStore.Save(items);
            List<string> failed = HotkeyManager.Reload();
            if (failed.Count > 0)
                SetStatus(Loc.T("Не удалось зарегистрировать: ") + string.Join(", ", failed.ToArray()));
            else
                SetStatus(b.enabled
                    ? Loc.T("Горячая клавиша включена")
                    : Loc.T("Горячая клавиша отключена"));
        }
    }
}
