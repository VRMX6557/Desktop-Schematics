using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace MonitorPresets
{
    public partial class MainWindow
    {
        void InitConnectionTab()
        {
            try
            {
                if (ConnectionIpBox != null && string.IsNullOrWhiteSpace(ConnectionIpBox.Text))
                    ConnectionIpBox.Text = ConnectionService.GetLocalIpv4();
                if (ConnectionPortBox != null && string.IsNullOrWhiteSpace(ConnectionPortBox.Text))
                    ConnectionPortBox.Text = ConnectionService.DefaultPort.ToString();
                if (ConnectionModeText != null)
                    ConnectionModeText.Text = Loc.T("Локальная сеть (LAN)");
                ConnectionService.Changed = delegate
                {
                    try
                    {
                        Dispatcher.BeginInvoke(new Action(delegate { RefreshConnectionUi(); }));
                    }
                    catch (Exception) { }
                };
                RefreshConnectionUi();
            }
            catch (Exception ex)
            {
                try { SetStatus(Loc.T("Ошибка вкладки подключения") + ": " + ex.Message); }
                catch (Exception ex2) { Log.Write("connection tab init status: " + ex2.Message); }
            }
        }

        void RefreshConnectionUi()
        {
            RefreshDeviceCards();

            if (ConnectionDevicesList != null)
            {
                ConnectionDevice selected = ConnectionDevicesList.SelectedItem as ConnectionDevice;
                ConnectionDevicesList.ItemsSource = new List<ConnectionDevice>(ConnectionService.Devices);

                ConnectionDevice toSelect = ConnectionService.Current;
                if (toSelect == null && selected != null)
                {
                    // keep previous selection if still present
                    foreach (ConnectionDevice d in ConnectionService.Devices)
                    {
                        if (d == selected) { toSelect = d; break; }
                    }
                }
                if (toSelect != null)
                    ConnectionDevicesList.SelectedItem = toSelect;
            }

            bool connected = ConnectionService.Current != null && ConnectionService.Current.Connected;
            if (ConnectionStatusDot != null)
                ConnectionStatusDot.Fill = new SolidColorBrush(connected
                    ? (Color)ColorConverter.ConvertFromString("#45C27A")
                    : (Color)ColorConverter.ConvertFromString("#8A9099"));

            string status = connected
                ? "Подключено: " + SafeDeviceText(ConnectionService.Current)
                : "Не подключено";
            if (ConnectionStatusText != null) ConnectionStatusText.Text = status;
            if (ConnectionDetailStatusText != null) ConnectionDetailStatusText.Text = status;

            string last = string.IsNullOrEmpty(ConnectionService.LastSession) ? "—" : ConnectionService.LastSession;
            if (ConnectionLastSessionText != null) ConnectionLastSessionText.Text = last;
            if (ConnectionModeText != null) ConnectionModeText.Text = Loc.T("Локальная сеть (LAN)");
        }

        void RefreshDeviceCards()
        {
            if (ConnectionDeviceCards == null) return;

            List<ConnectionDeviceCardVm> cards = new List<ConnectionDeviceCardVm>();
            List<ConnectionDevice> devices = ConnectionService.Devices;
            if (devices == null || devices.Count == 0)
            {
                cards.Add(ConnectionDeviceCardVm.Placeholder());
            }
            else
            {
                for (int i = 0; i < devices.Count; i++)
                {
                    if (devices[i] != null) cards.Add(new ConnectionDeviceCardVm(devices[i]));
                }
                if (cards.Count == 0) cards.Add(ConnectionDeviceCardVm.Placeholder());
            }
            ConnectionDeviceCards.ItemsSource = cards;
        }

        string SafeDeviceText(ConnectionDevice device)
        {
            if (device == null) return "";
            try { return device.ToString(); } catch { return (device.Name ?? "") + " (" + (device.Ip ?? "") + ")"; }
        }

        private void BtnConnectPhone_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ip = ConnectionService.GetLocalIpv4();
                int port = ConnectionService.DefaultPort;
                ConnectionService.StartListener(port);
                string payload = ConnectionService.BuildPairingPayload(ip, port);
                if (ConnectionPairingPayloadBox != null) ConnectionPairingPayloadBox.Text = payload;
                try
                {
                    var qr = SimpleQr.Create(payload, 6);
                    if (ConnectionQrImage != null) { ConnectionQrImage.Source = qr; ConnectionQrImage.Visibility = Visibility.Visible; }
                    if (ConnectionQrPlaceholder != null) ConnectionQrPlaceholder.Visibility = Visibility.Collapsed;
                }
                catch (Exception exQr) { Log.Write("QR render failed: " + exQr.Message); }
                ConnectionService.LastSession = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                RefreshConnectionUi();
                LogUi("Connection listener started on port " + port);
                SetStatus(Loc.T("QR payload готов (MVP)"));
            }
            catch (Exception ex)
            {
                if (ConnectionStatusText != null) ConnectionStatusText.Text = Loc.T("Ошибка подключения");
                SetStatus(Loc.T("Ошибка подключения") + ": " + ex.Message);
            }
        }

        private void BtnDisconnectPhone_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ConnectionService.Current == null)
                {
                    RefreshConnectionUi();
                    return;
                }

                ConnectionDevice device = ConnectionService.Current;
                ConnectionService.SetDisconnected(device);
                ConnectionService.Current = null;
                ConnectionService.StopListener();
                RefreshConnectionUi();
                LogUi("Disconnect: " + SafeDeviceText(device));
                SetStatus(Loc.T("Устройство отключено"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка отключения") + ": " + ex.Message);
            }
        }

        private void BtnRefreshConnection_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ConnectionIpBox != null && string.IsNullOrWhiteSpace(ConnectionIpBox.Text))
                    ConnectionIpBox.Text = ConnectionService.GetLocalIpv4();
                RefreshConnectionUi();
                SetStatus(Loc.T("Статус подключения обновлён"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка обновления") + ": " + ex.Message);
            }
        }

        private void DeviceConnect_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            ConnectionDeviceCardVm card = button != null ? button.DataContext as ConnectionDeviceCardVm : null;
            if (card == null || card.Device == null) return;
            ConnectionDevice device = card.Device;

            try
            {
                if (ConnectionService.Current != null && ConnectionService.Current != device && ConnectionService.Current.Connected)
                    ConnectionService.SetDisconnected(ConnectionService.Current);

                ConnectionService.Current = device;
                device.Connected = true;
                device.LastSeen = DateTime.Now;
                ConnectionService.LastSession = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
                RefreshConnectionUi();
                LogUi("Device selected: " + SafeDeviceText(device));
                SetStatus(Loc.T("Устройство подключено"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка подключения") + ": " + ex.Message);
            }
        }

        private void DeviceDisconnect_Click(object sender, RoutedEventArgs e)
        {
            Button button = sender as Button;
            ConnectionDeviceCardVm card = button != null ? button.DataContext as ConnectionDeviceCardVm : null;
            if (card == null || card.Device == null) return;
            ConnectionDevice device = card.Device;

            try
            {
                ConnectionService.SetDisconnected(device);
                if (ConnectionService.Current == device) ConnectionService.Current = null;
                RefreshConnectionUi();
                LogUi("Disconnect: " + SafeDeviceText(device));
                SetStatus(Loc.T("Устройство отключено"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка отключения") + ": " + ex.Message);
            }
        }

        private void BtnClearConnectionHistory_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ConnectionService.Devices.Clear();
                ConnectionService.Current = null;
                ConnectionService.LastSession = "";
                RefreshConnectionUi();
                SetStatus(Loc.T("Очистить историю"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка обновления") + ": " + ex.Message);
            }
        }

        private void ConnectionDevicesList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                ConnectionDevice device = ConnectionDevicesList != null
                    ? ConnectionDevicesList.SelectedItem as ConnectionDevice
                    : null;
                if (device == null) return;

                if (ConnectionDeviceNameBox != null) ConnectionDeviceNameBox.Text = device.Name ?? "";
                if (ConnectionIpBox != null) ConnectionIpBox.Text = device.Ip ?? "";
                if (ConnectionPortBox != null) ConnectionPortBox.Text = device.Port > 0 ? device.Port.ToString() : ConnectionService.DefaultPort.ToString();

                string status = device.Connected ? "Подключено" : "Не подключено";
                if (ConnectionDetailStatusText != null) ConnectionDetailStatusText.Text = status + ": " + SafeDeviceText(device);
                if (ConnectionLastSessionText != null)
                    ConnectionLastSessionText.Text = string.IsNullOrEmpty(ConnectionService.LastSession) ? "—" : ConnectionService.LastSession;
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка выбора устройства") + ": " + ex.Message);
            }
        }

        private void BtnShowPairingQr_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ip = ConnectionService.GetLocalIpv4();
                int port = ConnectionService.DefaultPort;
                ConnectionService.StartListener(port);
                string payload = ConnectionService.BuildPairingPayload(ip, port);
                if (ConnectionPairingPayloadBox != null) ConnectionPairingPayloadBox.Text = payload;
                try
                {
                    var qr = SimpleQr.Create(payload, 6);
                    if (ConnectionQrImage != null)
                    {
                        ConnectionQrImage.Source = qr;
                        ConnectionQrImage.Visibility = Visibility.Visible;
                    }
                    if (ConnectionQrPlaceholder != null) ConnectionQrPlaceholder.Visibility = Visibility.Collapsed;
                }
                catch (Exception exQr)
                {
                    Log.Write("QR render failed: " + exQr.Message);
                    if (ConnectionQrPlaceholder != null)
                    {
                        ConnectionQrPlaceholder.Text = Loc.T("QR payload готов (MVP)");
                        ConnectionQrPlaceholder.Visibility = Visibility.Visible;
                    }
                }
                SetStatus(Loc.T("QR payload готов (MVP)"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка QR payload") + ": " + ex.Message);
            }
        }

        private void BtnCopyPairingPayload_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string payload = ConnectionPairingPayloadBox != null ? (ConnectionPairingPayloadBox.Text ?? "") : "";
                if (string.IsNullOrEmpty(payload))
                {
                    string ip = ConnectionIpBox != null ? (ConnectionIpBox.Text ?? "").Trim() : "";
                    if (string.IsNullOrEmpty(ip)) ip = ConnectionService.GetLocalIpv4();
                    int port;
                    string portText = ConnectionPortBox != null ? (ConnectionPortBox.Text ?? "").Trim() : "";
                    if (!ConnectionService.TryParsePort(portText, out port)) port = ConnectionService.DefaultPort;
                    payload = ConnectionService.BuildPairingPayload(ip, port);
                    if (ConnectionPairingPayloadBox != null) ConnectionPairingPayloadBox.Text = payload;
                }

                Clipboard.SetText(payload);
                SetStatus(Loc.T("Данные скопированы"));
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Не удалось скопировать") + ": " + ex.Message);
            }
        }

        private void BtnOpenPhoneClientTest_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ip = ConnectionIpBox != null ? (ConnectionIpBox.Text ?? "").Trim() : "";
                int port;
                string portText = ConnectionPortBox != null ? (ConnectionPortBox.Text ?? "").Trim() : "";
                if (!ConnectionService.TryParsePort(portText, out port)) port = ConnectionService.DefaultPort;
                if (string.IsNullOrEmpty(ip)) ip = "127.0.0.1";
                string token = ConnectionService.CurrentToken ?? "";
                PhoneClientWindow win = new PhoneClientWindow(ip, port, token);
                win.Owner = this;
                win.Show();
            }
            catch (Exception ex)
            {
                SetStatus(Loc.T("Ошибка подключения") + ": " + ex.Message);
            }
        }
    }

    // Обёртка над ConnectionDevice: сервис хранит публичные поля, а WPF-привязки
    // требуют свойств. Одна карточка = одно устройство или заглушка пустого списка.
    public class ConnectionDeviceCardVm
    {
        static readonly Brush ConnectedBrush = MakeBrush("#45C27A");
        static readonly Brush OfflineBrush = MakeBrush("#8A9099");
        static readonly Brush PlaceholderBrush = MakeBrush("#8A9099");

        public ConnectionDevice Device { get; private set; }
        public bool IsPlaceholder { get; private set; }
        public string Name { get; private set; }
        public string MetaText { get; private set; }
        public string StatusText { get; private set; }
        public string LastSeenText { get; private set; }
        public string ActionText { get; private set; }
        public Brush AccentBrush { get; private set; }
        public Brush StatusBrush { get; private set; }
        public Visibility ConnectVisibility { get; private set; }
        public Visibility DisconnectVisibility { get; private set; }

        ConnectionDeviceCardVm()
        {
        }

        public ConnectionDeviceCardVm(ConnectionDevice device)
        {
            Device = device;
            IsPlaceholder = false;
            Name = device != null && !string.IsNullOrEmpty(device.Name)
                ? device.Name : Loc.T("Устройство");
            MetaText = device == null ? "" : ((device.Ip ?? "") + ":" + device.Port.ToString());
            bool connected = device != null && device.Connected;
            StatusText = Loc.T(connected ? "Подключено" : "Не подключено");
            LastSeenText = device == null || device.LastSeen == DateTime.MinValue
                ? "—" : device.LastSeen.ToString("dd.MM.yyyy HH:mm");
            ActionText = Loc.T(connected ? "Отключить" : "Подключить");
            AccentBrush = connected ? ConnectedBrush : OfflineBrush;
            StatusBrush = AccentBrush;
            ConnectVisibility = connected ? Visibility.Collapsed : Visibility.Visible;
            DisconnectVisibility = connected ? Visibility.Visible : Visibility.Collapsed;
        }

        public static ConnectionDeviceCardVm Placeholder()
        {
            ConnectionDeviceCardVm card = new ConnectionDeviceCardVm();
            card.IsPlaceholder = true;
            card.Name = Loc.T("Устройств пока нет");
            card.MetaText = "";
            card.StatusText = "";
            card.LastSeenText = "";
            card.ActionText = "";
            card.AccentBrush = PlaceholderBrush;
            card.StatusBrush = PlaceholderBrush;
            card.ConnectVisibility = Visibility.Collapsed;
            card.DisconnectVisibility = Visibility.Collapsed;
            return card;
        }

        static Brush MakeBrush(string hex)
        {
            Brush brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }
    }
}
