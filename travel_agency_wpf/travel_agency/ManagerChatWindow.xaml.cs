using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для ManagerChatWindow.xaml
    /// </summary>
    public partial class ManagerChatWindow : Window
    {
        private TcpListener listener;
        private TcpClient client;
        private StreamWriter writer;
        private StreamReader reader;
        private int touristId;
        public ManagerChatWindow(int id)
        {
            InitializeComponent();
            touristId = id;
            Title = $"Менеджер - Турист #{id}";
            txtChatLog.Text = "Ожидание туриста...\n";
            StartChatServer();
        }

        private async void StartChatServer()
        {
            try
            {
                listener = new TcpListener(IPAddress.Any, 13000);
                listener.Start();

                // Ждем туриста
                client = await listener.AcceptTcpClientAsync();
                var stream = client.GetStream();
                reader = new StreamReader(stream);
                writer = new StreamWriter(stream) { AutoFlush = true };

                // Читаем данные туриста
                txtChatLog.Text += "Информация о туристе:\n";
                string line;
                while ((line = await reader.ReadLineAsync()) != "START_CHAT")
                {
                    txtChatLog.Text += $"{line}\n";
                }

                txtChatLog.Text += "\nТурист подключен!\n";
                await writer.WriteLineAsync("Здравствуйте! Добро пожаловать в чат!");

                _ = Task.Run(ReadMessages);
            }
            catch
            {
                txtChatLog.Text += "Ошибка сервера\n";
            }
        }

        private async Task ReadMessages()
        {
            try
            {
                while (client.Connected)
                {
                    string msg = await reader.ReadLineAsync();
                    Dispatcher.Invoke(() =>
                    {
                        txtChatLog.Text += $"Турист: {msg}\n";
                        txtChatLog.ScrollToEnd();
                    });
                }
            }
            catch { }
        }

        private async void btnSend_Click(object sender, RoutedEventArgs e)
        {
            string msg = txtMessage.Text;
            if (!string.IsNullOrEmpty(msg))
            {
                await writer.WriteLineAsync(msg);
                txtChatLog.Text += $"Менеджер: {msg}\n";
                txtChatLog.ScrollToEnd();
                txtMessage.Text = "";
            }
        }
        private void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
                btnSend_Click(sender, null);
        }
    }
}
