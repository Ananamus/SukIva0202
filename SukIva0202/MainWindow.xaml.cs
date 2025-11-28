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

namespace SukIva0202
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private SukIva0202Entities BD;
        public MainWindow()
        {
            InitializeComponent();
            BD = new SukIva0202Entities();
            RequestListBox.ItemsSource = BD.Partners.ToList();
        }
        private Partner thisPartner = null;

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            thisPartner = null;
            PartnerEditWindow partnerEditWindow = new PartnerEditWindow(thisPartner, BD);
            Hide();
            partnerEditWindow.ShowDialog();
            Show();
        }

        private void RequestListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            thisPartner = RequestListBox.SelectedItem as Partner;
            PartnerEditWindow partnerEditWindow = new PartnerEditWindow(thisPartner, BD);
            partnerEditWindow.Hide();
            partnerEditWindow.ShowDialog();
            Show();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {

        }
    }
}
