using System;
using System.Collections.Generic;
using System.Linq;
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
using travel_agency.DataLayer;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для version_for_employee.xaml
    /// </summary>
    public partial class version_for_employee : Window
    {
        public version_for_employee()
        {
            InitializeComponent();
            bt_dir.IsEnabled = false;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            accountant accountant = new accountant();
            accountant.ShowDialog();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            manager manager = new manager();
            manager.ShowDialog();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {

            director director = new director();
            director.ShowDialog();
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            try
            {
                DL.ArchiveCompletedTours();
                MessageBox.Show($"Архивация прошла успешно\n");

                //LoadTours();  // Обновить ComboBox
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка архивации: {ex.Message}");
            }
        }
    }
}
