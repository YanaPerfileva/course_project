using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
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
using exam_travel_agency_ADO.net.ClassForLINQ;
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using Microsoft.Win32;
using travel_agency.DataLayer;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для manager.xaml
    /// </summary>
    public partial class manager : Window
    {
        SqlConnection conn = null;
        //SqlDataAdapter da = null;
        //DataSet ds = null;
        string str = ConfigurationManager.ConnectionStrings["exam_travel_agency_db"].ConnectionString;

        SqlCommandBuilder cmd = null;
        string filename = "";

        public manager()
        {
            InitializeComponent();
            poisk_name.IsEnabled = false;
            poisk_id.IsEnabled = false;
            bt_load.IsEnabled = false;
            textBox1.IsEnabled = false;
            conn = new SqlConnection(str);
            List<AgencyClientsAll> list_clients = DL.AgencyClients.All_Tourist();
            foreach (var item in list_clients)
            {
                poisk_name.Items.Add($"{item.Name_} {item.Patronymic} {item.Surname}");

            }
            List<EmployeeModel> list_empl = DL.All_Employee();
            foreach (var item in list_empl)
            {
                poisk_id.Items.Add(item.Id);
            }


        }


        private void LoadPicture()
        {
            if (combo_box_poisk.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите тип загрузки");
                return;
            }

            if (string.IsNullOrEmpty(filename))
            {
                MessageBox.Show("Выберите файл изображения");
                return;
            }

            byte[] bytes = CreateCopy();
            if (bytes == null) return;

            if (!int.TryParse(textBox1.Text, out int id) || id <= 0)
            {
                MessageBox.Show("Укажите корректный ID");
                return;
            }

            string table = combo_box_poisk.SelectedIndex == 0 ? "Hotels" : "LandmarkTour";
            string column = combo_box_poisk.SelectedIndex == 0 ? "ImageHotel" : "ImageLandmarkTour";

            try
            {
                using (var conn = new SqlConnection(str))
                {
                    conn.Open();
                    var cmd = new SqlCommand($"update {table} set {column} = @picture where Id = @id", conn);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    cmd.Parameters.Add("@picture", SqlDbType.VarBinary, -1).Value = bytes;
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Фото загружено!");
                    try
                    {
                        using (var selectConn = new SqlConnection(str))
                        {
                            var selectDa = new SqlDataAdapter("select ImageHotel from Hotels where Id = @Id", selectConn);
                            selectDa.SelectCommand.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                            var selectDs = new DataSet();
                            selectDa.Fill(selectDs);

                            if (selectDs.Tables[0].Rows.Count == 0)
                            {
                                MessageBox.Show("Отель не найден");
                                return;
                            }

                            var row = selectDs.Tables[0].Rows[0];
                            if (row["ImageHotel"] == DBNull.Value)
                            {
                                MessageBox.Show("Изображение не загружено в БД");
                                return;
                            }

                            byte[] bytes1 = (byte[])row["ImageHotel"];
                            using (var ms = new MemoryStream(bytes))
                            {
                                var bitmapImage = new BitmapImage();
                                bitmapImage.BeginInit();
                                bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                                bitmapImage.StreamSource = ms;
                                bitmapImage.EndInit();
                                Picture.Source = bitmapImage;
                            }
                        }
                        var da = new SqlDataAdapter("SELECT * FROM dbo.Hotels", conn);
                        var ds = new DataSet();
                        da.Fill(ds, "Hotel");
                        Datagrid.ItemsSource = ds.Tables["Hotel"].DefaultView;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при загрузке изображения: {ex.Message}"); // картинка
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }


        private byte[] CreateCopy()
        {
            try
            {
                System.Drawing.Image img = System.Drawing.Image.FromFile(filename);
                int maxWidth = 300, maxHeight = 300;
                double ratioX = (double)maxWidth / img.Width;
                double ratioY = (double)maxHeight / img.Height;
                double ratio = Math.Min(ratioX, ratioY);
                int newWidth = (int)(img.Width * ratio);
                int newHeight = (int)(img.Height * ratio);

                System.Drawing.Image im = new Bitmap(newWidth, newHeight);
                Graphics g = Graphics.FromImage(im);
                g.DrawImage(img, 0, 0, newWidth, newHeight);
                MemoryStream ms = new MemoryStream();
                im.Save(ms, ImageFormat.Jpeg);
                ms.Flush();
                ms.Seek(0, SeekOrigin.Begin);
                BinaryReader br = new BinaryReader(ms);
                byte[] buf = br.ReadBytes((int)ms.Length);
                return buf;
            }
            catch (Exception)
            {
                MessageBox.Show("Error CreateCopy");
                return null;
            }
        }

        private void bt_load_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Графические файлы | *.bmp; *.png; *.jpeg; *.gif; *.jpg";
            ofd.FileName = "";
            if (ofd.ShowDialog() == true)
            {
                filename = ofd.FileName;
                LoadPicture();
            }
        }

        private void combo_box_poisk_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if ((combo_box_poisk.SelectedItem is ComboBoxItem one && one.Content.ToString() == "Загрузить фотографию отеля"))
            {
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = true;
                textBox1.IsEnabled = true;
                poisk_name.IsEnabled = true;
            }
            if ((combo_box_poisk.SelectedItem is ComboBoxItem two && two.Content.ToString() == "Загрузить фотографию отеля"))
            {
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = true;
                textBox1.IsEnabled = true;
                poisk_name.IsEnabled = false;
            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem three && three.Content.ToString() == "Добавить тур")
            {
                manager_add_tour manager_add_tour = new manager_add_tour();
                manager_add_tour.Show();
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;
                poisk_name.IsEnabled = false;

            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem four && four.Content.ToString() == "Просмотреть туры, закрепленные за определнным сотрудником")
            {

                poisk_id.IsEnabled = true;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;
                poisk_name.IsEnabled = false;


            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem five && five.Content.ToString() == "Посмотреть информацию о сотруднике")
            {

                poisk_id.IsEnabled = true;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;
                poisk_name.IsEnabled = false;

            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem six && six.Content.ToString() == "Просмотреть информацию о тураx по каждому туристу")
            {
                poisk_name.IsEnabled = true;
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;

            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem seven && seven.Content.ToString() == "Проверить находится ли клиен в туре")
            {
                poisk_name.IsEnabled = true;
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;
            }
            if(combo_box_poisk.SelectedItem is ComboBoxItem eight && eight.Content.ToString() == "Данные о самом активном туристе")
            {
                poisk_name.IsEnabled = false;
                poisk_id.IsEnabled = false;
                bt_load.IsEnabled = false;
                textBox1.IsEnabled = false;

                try
                {
                    List<AgencyClientsModel> list = DL.AgencyClients.ActiveTourist_detached_mode();
                    Datagrid.ItemsSource = list;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
     
        }

        private void poisk_id_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (poisk_id.SelectedItem == null)
                return;
            if (combo_box_poisk.SelectedItem is ComboBoxItem four && four.Content.ToString() == "Просмотреть туры, закрепленные за определнным сотрудником")
            {
                try
                {

                    int selectId = (int)poisk_id.SelectedItem;
                    List<ToursModel> list = DL.Tours.EmployeeTour(selectId);
                    Datagrid.ItemsSource = list;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
            if (combo_box_poisk.SelectedItem is ComboBoxItem five && five.Content.ToString() == "Посмотреть информацию о сотруднике")
            {
                try
                {
                    int selectId = (int)poisk_id.SelectedItem;
                    List<EmployeeModel> list = DL.InfoEmployee(selectId);
                    Datagrid.ItemsSource = list;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }

        
        }

        private void poisk_name_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

            if (combo_box_poisk.SelectedItem is ComboBoxItem six && six.Content.ToString() == "Просмотреть информацию о тураx по каждому туристу")
            {
                try
                {
                    
                    string selectedFio = poisk_name.SelectedItem?.ToString();

                    
                    string[] parts = selectedFio.Split
                        (new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);


                    string selectName = parts[0];
                    string selectPatronymic = parts.Length > 2 ? parts[1] : null;
                    string selectSurname = parts.Length == 2 ? parts[1] : parts[2];



                    List<ListToursModel> list = DL.Tours.GetListTours_detached_mode(selectName, selectPatronymic, selectSurname);
                    Datagrid.ItemsSource = list;

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
            else if (combo_box_poisk.SelectedItem is ComboBoxItem seven && seven.Content.ToString() == "Проверить находится ли клиен в туре")
            {
                try
                {
                    
                    string selectedFio = poisk_name.SelectedItem?.ToString();

                  
                    string[] parts = selectedFio.Split
                        (new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);


                    string selectName = parts[0];
                    string selectPatronymic = parts.Length > 2 ? parts[1] : null;
                    string selectSurname = parts.Length == 2 ? parts[1] : parts[2];

                    List<ListToursModel> list = DL.Tours.IsOnTour_detached_mode(selectName, selectPatronymic, selectSurname);

                    if (list == null || list.Count == 0)
                    {
                        MessageBox.Show("Выбранный клиент не находится в туре");
                        Datagrid.ItemsSource = null;  
                    }
                    else
                    {
                        Datagrid.ItemsSource = list;  
                    }



                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}");
                }
            }
         
        }    
    }

}





