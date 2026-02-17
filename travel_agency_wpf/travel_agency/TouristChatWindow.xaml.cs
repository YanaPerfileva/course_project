using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
using exam_travel_agency_ADO_net.Models;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для TouristChatWindow.xaml
    /// </summary>
    public partial class TouristChatWindow : Window
    {
        private TcpClient client;
        private StreamWriter writer;
        private StreamReader reader;
        private int touristId;
        private PotentialTourist tourist;

        public TouristChatWindow(int id, PotentialTourist t)
        {
            InitializeComponent();
            touristId = id;
            tourist = t;
            Title = $"Турист #{id} - {t.Surname} {t.Name}";
            txtChatLog.Text = "Подключение к менеджеру...\n";
            ConnectToManager();
        }

        private async void ConnectToManager()
        {
            try
            {
                client = new TcpClient("127.0.0.1", 13000);
                var stream = client.GetStream();
                writer = new StreamWriter(stream) { AutoFlush = true };
                reader = new StreamReader(stream);

                // Отправляем данные менеджеру
                await writer.WriteLineAsync($"ID:{touristId}");
                await writer.WriteLineAsync($"{tourist.Surname} {tourist.Name}");
                await writer.WriteLineAsync(tourist.NumberPhone);
                await writer.WriteLineAsync(tourist.Email ?? "");
                await writer.WriteLineAsync($"Тур #{tourist.TourId}");
                await writer.WriteLineAsync("START_CHAT");

                txtChatLog.Text += "Подключен к менеджеру!\n";
                _ = Task.Run(ReadMessages);
            }
            catch
            {
                txtChatLog.Text += "Ошибка подключения\n";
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
                        txtChatLog.Text += $"Менеджер: {msg}\n";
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
                txtChatLog.Text += $"Я: {msg}\n";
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
