using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using exam_travel_agency_ADO_net.Models;
using travel_agency.DataLayer;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для checking_locations.xaml
    /// </summary>
    public partial class checking_locations : Window
    {
        public checking_locations()
        {
            InitializeComponent();
            LoadTours();
        }
        void LoadTours()
        {
            cbTours.ItemsSource = DL.Tours.All_detached_mode();
            if (cbTours.Items.Count > 0) cbTours.SelectedIndex = 0;
        }

        private async void btnBook_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(txtSurname.Text) || string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Заполните ФИО!"); return;
            }

            try
            {
                btnBook.Content = "Бронируем...";

                var tourist = new PotentialTourist
                {
                    Name = txtName.Text,
                    Surname = txtSurname.Text,
                    Patronymic = txtPatronymic.Text,
                    NumberPhone = txtPhone.Text,
                    Email = txtEmail.Text,
                    TourId = (int)cbTours.SelectedValue
                };

                int id = DL.AddPotentialTourist(tourist);  

                MessageBox.Show($"Забронировано! ID: {id}");

                ManagerChatWindow managerChat = new ManagerChatWindow(id);
                managerChat.Show();

                
                await Task.Delay(500);
                TouristChatWindow touristChat = new TouristChatWindow(id, tourist);
                touristChat.Show();

                txtSurname.Text = txtName.Text = txtPhone.Text = "";
                LoadTours();
            }
            catch (SqlException ex) when (ex.Message.Contains("Тур полон"))
            {
                MessageBox.Show("Тур переполнен!\nВыберите другой тур.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
            finally
            {
                btnBook.Content = "Забронировать и открыть чат";
            }
        }

        //async Task StartChat(int touristId)
        //{
        //    try
        //    {
        //        var client = new TcpClient("127.0.0.1", 8080);
        //        var stream = client.GetStream();

        //        var msg = new { ClientId = touristId, Name = $"{txtSurname.Text} {txtName.Text}", Type = "NEW" };
        //        await new StreamWriter(stream) { AutoFlush = true }
        //            .WriteLineAsync(JsonSerializer.Serialize(msg));

        //        new ChatWindow(client, msg.Name.ToString()).ShowDialog();
        //    }
        //    catch { MessageBox.Show("Чат сервер недоступен"); }
        //}
    }

}
