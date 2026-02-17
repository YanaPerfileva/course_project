using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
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
using travel_agency.DataLayer;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для manager_add_tour.xaml
    /// </summary>
    public partial class manager_add_tour : Window
    {
        public manager_add_tour()
        {
            InitializeComponent();
        }

        private void bt_add_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_nametour.Text) ||
                string.IsNullOrWhiteSpace(tb_costtour.Text) ||
                tb_startdate.SelectedDate == null ||
                tb_enddate.SelectedDate == null ||
                string.IsNullOrWhiteSpace(maxvalue.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            if (tb_nametour.Text.Length > 200)
            {
                MessageBox.Show("Слишком длинный текст, сократире название тура");
                return;
            }
            decimal costTour;
            int maxValueTourist;

            if (!decimal.TryParse(tb_costtour.Text, out costTour))
            {
                MessageBox.Show("Стоимость тура должна быть числом!");
                return;
            }

            if (!int.TryParse(maxvalue.Text, out maxValueTourist))
            {
                MessageBox.Show("Максимальное количество туристов должно быть целым числом!");
                return;
            }

            DateTime startDate = tb_startdate.SelectedDate.Value;
            DateTime endDate = tb_enddate.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Дата начала тура не может быть больше даты окончания тура");
                return;
            }

            ToursModel tour = new ToursModel
            {
                Id = 0, 
                NameTour = tb_nametour.Text,
                CostTour = costTour,
                StartDate = startDate,
                EndDate = endDate,
                MaxValueTourist = maxValueTourist
            };
            try
            {
                int newId = DL.Tours.AddTour(tour);
                MessageBox.Show($"Тур добавлен! ID: {newId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении тура: {ex.Message}");
            }
        }
    }
}
