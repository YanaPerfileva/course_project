using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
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
using MailKit.Net.Smtp;     
using MimeKit;
using travel_agency.DataLayer;
using System.Linq;


namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для accountant.xaml
    /// </summary>
    public partial class accountant : Window
    {
        public accountant()
        {
            InitializeComponent();
            List<PotentialTourists> list_t = DL.All_Potential_tourists_detached_mode();
            DataGrid.ItemsSource = list_t;
            foreach (PotentialTourists tourist in list_t)
            {
                listtourist.Items.Add(tourist.Id);
            }

        }

private async void listtourist_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (listtourist.SelectedItem == null) return;

        try
        {
            int selectedId = (int)listtourist.SelectedItem;
            DL.Update_Paid_Tour(selectedId);

                var tourists = DL.All_Potential_tourists_detached_mode();
                PotentialTourists tourist = tourists.FirstOrDefault(t => t.Id == selectedId);

                if (!string.IsNullOrEmpty(tourist.Email))
            {
                await SendMailKitEmail(tourist);
            }

            DataGrid.ItemsSource = DL.All_Potential_tourists_detached_mode();
            MessageBox.Show("Оплата + Email отправлены!");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}");
        }
    }


    private async Task SendMailKitEmail(PotentialTourists tourist)
    {
        string gmail = "perfilevajana@gmail.com";           
        string appPassword = "jztp cdrs ldiu sqgd";    

        
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress("ТурАгентство", gmail));
        emailMessage.To.Add(new MailboxAddress("", tourist.Email)); 
        emailMessage.Subject = $"Путевка #{tourist.Id} оплачена!";

        emailMessage.Body = new TextPart("plain")
        {
            Text = $@"Добрый день, {tourist.Surname} {tourist.Name}!

ПУТЕВКА ОПЛАЧЕНА!

{tourist.Id}
{tourist.Surname} {tourist.Name}
{tourist.NumberPhone}
{tourist.Email}

Путевка готова! 

ТурАгентство"
        };

        // 2. Подключаемся к Gmail
        var smtpClient = new MailKit.Net.Smtp.SmtpClient();
            await smtpClient.ConnectAsync("smtp.gmail.com", 587, MailKit.Security.SecureSocketOptions.StartTls); ;

        // 3. Авторизуемся
        await smtpClient.AuthenticateAsync(gmail, appPassword);

        // 4. Отправляем
        await smtpClient.SendAsync(emailMessage);

        // 5. Отключаемся
        await smtpClient.DisconnectAsync(true);
    }

}
}
