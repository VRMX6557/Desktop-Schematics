using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows;

namespace MonitorPresets
{
    public partial class PhoneClientWindow : Window
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private StreamReader _reader;
        private StreamWriter _writer;
        private readonly object _sync = new object();

        public PhoneClientWindow() : this("127.0.0.1", 51515, "")
        {
        }

        public PhoneClientWindow(string ip, int port, string token)
        {
            InitializeComponent();
            IpBox.Text = string.IsNullOrEmpty(ip) ? "127.0.0.1" : ip;
            PortBox.Text = (port <= 0 ? 51515 : port).ToString();
            TokenBox.Text = token ?? "";
            AppendLog("Готово. Укажите IP/порт и нажмите Подключить.");
        }

        private void ConnectBtn_Click(object sender, RoutedEventArgs e)
        {
            string ip = (IpBox.Text ?? "").Trim();
            string portText = (PortBox.Text ?? "").Trim();
            string token = (TokenBox.Text ?? "").Trim();
            int port;
            if (string.IsNullOrEmpty(ip)) ip = "127.0.0.1";
            if (!int.TryParse(portText, out port) || port < 1 || port > 65535) port = 51515;

            AppendLog("Подключение к " + ip + ":" + port + " ...");
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    TcpClient client = new TcpClient();
                    client.ReceiveTimeout = 5000;
                    client.SendTimeout = 5000;
                    client.Connect(ip, port);
                    NetworkStream stream = client.GetStream();
                    StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                    StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };

                    lock (_sync)
                    {
                        CloseClientNoLock();
                        _client = client;
                        _stream = stream;
                        _reader = reader;
                        _writer = writer;
                    }

                    UiLog("TCP соединение установлено.");

                    if (!string.IsNullOrEmpty(token))
                    {
                        writer.WriteLine("PAIR;token=" + token);
                        UiLog(">> PAIR;token=" + token);
                        string resp = SafeReadLine(reader);
                        if (resp != null) UiLog("<< " + resp);
                        string hello = SafeReadLine(reader);
                        if (hello != null) UiLog("<< " + hello);
                    }
                    else
                    {
                        // MVP: сервер ждёт первую строку; отправим PING как приветствие.
                        writer.WriteLine("PING");
                        UiLog(">> PING");
                        string resp = SafeReadLine(reader);
                        if (resp != null) UiLog("<< " + resp);
                        string hello = SafeReadLine(reader);
                        if (hello != null) UiLog("<< " + hello);
                    }
                }
                catch (Exception ex)
                {
                    UiLog("Ошибка подключения: " + ex.Message);
                }
            });
        }

        private void PingBtn_Click(object sender, RoutedEventArgs e)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    StreamReader reader;
                    StreamWriter writer;
                    lock (_sync)
                    {
                        reader = _reader;
                        writer = _writer;
                    }
                    if (writer == null || reader == null)
                    {
                        UiLog("Нет подключения.");
                        return;
                    }

                    writer.WriteLine("PING");
                    UiLog(">> PING");
                    string resp = SafeReadLine(reader);
                    if (resp != null) UiLog("<< " + resp);
                    else UiLog("<< (нет ответа)");
                }
                catch (Exception ex)
                {
                    UiLog("Ошибка PING: " + ex.Message);
                }
            });
        }

        private void DisconnectBtn_Click(object sender, RoutedEventArgs e)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    StreamWriter writer;
                    lock (_sync)
                    {
                        writer = _writer;
                    }
                    try
                    {
                        if (writer != null)
                        {
                            writer.WriteLine("BYE");
                            UiLog(">> BYE");
                        }
                    }
                    catch (Exception) { }
                }
                finally
                {
                    lock (_sync)
                    {
                        CloseClientNoLock();
                    }
                    UiLog("Отключено.");
                }
            });
        }

        private static string SafeReadLine(StreamReader reader)
        {
            try
            {
                if (reader == null) return null;
                return reader.ReadLine();
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void CloseClientNoLock()
        {
            try { if (_writer != null) _writer.Dispose(); } catch (Exception) { }
            try { if (_reader != null) _reader.Dispose(); } catch (Exception) { }
            try { if (_stream != null) _stream.Dispose(); } catch (Exception) { }
            try { if (_client != null) _client.Close(); } catch (Exception) { }
            _writer = null;
            _reader = null;
            _stream = null;
            _client = null;
        }

        private void UiLog(string message)
        {
            try
            {
                Dispatcher.BeginInvoke(new Action(delegate { AppendLog(message); }));
            }
            catch (Exception) { }
        }

        private void AppendLog(string message)
        {
            string line = DateTime.Now.ToString("HH:mm:ss") + " " + (message ?? "");
            LogBox.AppendText(line + Environment.NewLine);
            LogBox.ScrollToEnd();
        }

        protected override void OnClosed(EventArgs e)
        {
            try
            {
                lock (_sync)
                {
                    CloseClientNoLock();
                }
            }
            catch (Exception) { }
            base.OnClosed(e);
        }
    }
}
