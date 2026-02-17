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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace travel_agency
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            version_for_tourists vf_tourists = new version_for_tourists();
            vf_tourists.ShowDialog();
        }

        private void bt_ve_Click(object sender, RoutedEventArgs e)
        {
            version_for_employee vf_employee = new version_for_employee();
            vf_employee.ShowDialog();
        }
    }
}
