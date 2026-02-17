using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices.ComTypes;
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
using System.Xml.Serialization;
using exam_travel_agency_ADO.net;
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using exam_travel_agency_ADO_net.Models;
using travel_agency.DataLayer;
using static exam_travel_agency_ADO.net.Serialization;




namespace travel_agency
{

    /// <summary>
    /// Логика взаимодействия для version_for_tourists.xaml
    /// </summary>
    /// 

    public partial class version_for_tourists : Window
    {

        public version_for_tourists()
        {
            InitializeComponent();

            pod_combo_poisk.IsEnabled = false;
            Calendar.IsEnabled = false;
            CalendarEnd.IsEnabled = false;
            bt_add.IsEnabled = false;
        }

        private void combo_poisk_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (combo_poisk.SelectedItem is ComboBoxItem one && one.Content.ToString() == "Информация о всех актуальных турах")
            {
                pod_combo_poisk.IsEnabled = false;
                pod_combo_poisk.SelectedIndex = -1;
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                List<ToursModel> list = DL.Tours.All_detached_mode();
                DataGrid.ItemsSource = list;
         
            }
            else if (combo_poisk.SelectedItem is ComboBoxItem two && two.Content.ToString() == "Информация о турах, стартующих в заданном диапазоне дат")
            {
                pod_combo_poisk.IsEnabled = false;
              
                pod_combo_poisk.SelectedIndex = -1;
                Calendar.IsEnabled = true;
                CalendarEnd.IsEnabled = true;
                bt_add.IsEnabled = true;

            }
            else if (combo_poisk.SelectedItem is ComboBoxItem three && three.Content.ToString() == "Информация о турах, по выбранной стране")
            {

                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = true;

                var countries = new List<string>
                {
                "Россия",
                "Турция",
                "Мексика"
                };

                pod_combo_poisk.ItemsSource = countries;
                pod_combo_poisk.SelectedIndex = -1;


            }
            else if (combo_poisk.SelectedItem is ComboBoxItem four && four.Content.ToString() == "Информация о турах, по выбранному способу передвижения")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = true;

                var transport = new List<string>
                {
                "Поезд",
                "Самолет",
                "Автобус"
                };

                pod_combo_poisk.ItemsSource = transport;
                pod_combo_poisk.SelectedIndex = -1;
            }
            else if (combo_poisk.SelectedItem is ComboBoxItem five && five.Content.ToString() == "Информация о самом популярном актуальном туре")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = false;
                try
                {
                    List<PopularTourModel> list = DL.Tours.Popular_Tour_detached_mode();
                    DataGrid.ItemsSource = list;
                
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке популярного тура: {ex.Message}");
                }

            }
            else if (combo_poisk.SelectedItem is ComboBoxItem six && six.Content.ToString() == "Информация о самом популярном архивном туре")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = false;
                try
                {
                    List<PopularArchiveTourModel> list = DL.Tours.Popular_Archive_Tour_detached_mode();
                    DataGrid.ItemsSource = list;
                    
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке популярного тура: {ex.Message}");
                }
            }
            else if (combo_poisk.SelectedItem is ComboBoxItem seven && seven.Content.ToString() == "Информация о самом непопулярном актуальном туре")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = false;
                try
                {
                    List<PopularTourModel> list = DL.Tours.Anti_Popular_Tour_detached_mode();
                    DataGrid.ItemsSource = list;
             
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке популярного тура: {ex.Message}");
                }
            }
            else if (combo_poisk.SelectedItem is ComboBoxItem eight && eight.Content.ToString() == "Самая популярная страна")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = false;
                try
                {
                    List<CountryMiniModel> list = DL.Country.PopularCountry_detached_mode();
                    DataGrid.ItemsSource = list;
                  
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке популярной страны: {ex.Message}");
                }
            }
            else if (combo_poisk.SelectedItem is ComboBoxItem nine && nine.Content.ToString() == "Самая популярная гостиница")
            {
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;
                pod_combo_poisk.IsEnabled = false;
                try
                {

                    List<HotelModel> list = DL.Hotel.PopularHotel_detached_mode();
                    DataGrid.ItemsSource = list;
                


                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке популярной гостиницы: {ex.Message}");
                }
            }
        }

        private void bt_add_Click(object sender, RoutedEventArgs e)
        {
            if (Calendar.SelectedDate == null)
            {
                MessageBox.Show("Выберите начальную дату!");
                return;
            }

            if (CalendarEnd.SelectedDate == null)
            {
                MessageBox.Show("Выберите конечную дату!");
                return;
            }

            DateTime startDate = Calendar.SelectedDate.Value;
            DateTime endDate = CalendarEnd.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Начальная дата не может быть позже конечной!");
                return;
            }
            try
            {
                List<ToursModel> list = DL.Tours.Certains_Dates_detached_mode(startDate, endDate);
                DataGrid.ItemsSource = list;
                Calendar.IsEnabled = false;
                CalendarEnd.IsEnabled = false;
                bt_add.IsEnabled = false;


            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }

        }

        private void pod_combo_poisk_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (pod_combo_poisk.SelectedItem == null)
                return;

            string selectedValue = pod_combo_poisk.SelectedItem.ToString();

            try
            {
                List<ToursModel> list = null;


                if (combo_poisk.SelectedItem is ComboBoxItem item)
                {
                    switch (item.Content?.ToString())
                    {
                        case "Информация о турах, по выбранной стране":
                            list = DL.Tours.Tour_country_detached_mode(selectedValue);
                            break;

                        case "Информация о турах, по выбранному способу передвижения":
                            list = DL.Tours.Tour_transport_detached_mode(selectedValue);
                            break;
                    }
                }

                DataGrid.ItemsSource = list;
                

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки туров: {ex.Message}");
            }




        }

       

        private void bt_chat_Click(object sender, RoutedEventArgs e)
        {
            checking_locations check = new checking_locations();
            check.ShowDialog();
        }
    }
}
