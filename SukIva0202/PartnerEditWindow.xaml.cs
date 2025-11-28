using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SukIva0202
{
    /// <summary>
    /// Interaction logic for PartnerEditWindow.xaml
    /// </summary>
    public partial class PartnerEditWindow : Window
    {
        private SukIva0202Entities BD;
        private Partner partner;
        private RequestPartnerProduct request;
        bool red;
        public PartnerEditWindow(Partner partner, SukIva0202Entities BD)
        {
            InitializeComponent();
            this.BD = BD;
            cbTypePartner.ItemsSource = BD.TypePartners.ToList();
            cbRegion.ItemsSource = BD.Regions.ToList();
            cbStreet.ItemsSource = BD.Streets.ToList();
            cbCity.ItemsSource = BD.Cities.ToList();
            if (partner == null) 
            {
                this.partner = new Partner();
                this.partner.Adress = new Adress();
                red = false;
                return;
            }
            this.partner = partner;
            LoadPartnerData();
            RequestsListBox.ItemsSource = BD.RequestPartnerProducts.Where(x => x.PartnerID == partner.ID && x.StatusRequestID == 1).ToList();
            red = true;
        }
        private void LoadPartnerData()
        {
            cbTypePartner.SelectedItem = partner.TypePartner;
            txtName.Text = partner.Name;
            txtDirectorName.Text = partner.Director;
            txtPhone.Text = partner.Phone;
            txtEmail.Text = partner.Email;
            txtRating.Text = partner.Rating.ToString();

            if (partner.Adress != null)
            {
                cbRegion.SelectedItem = partner.Adress.Region;
                cbCity.SelectedItem = partner.Adress.City;
                cbStreet.SelectedItem = partner.Adress.Street;
                txtHouse.Text = partner.Adress.Number;
                txtPostalCode.Text = partner.Adress.PostalCode;
            }
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void AddRequest_Click(object sender, RoutedEventArgs e)
        {
            request = null;
            RequestEditWindow requestEditWindow = new RequestEditWindow(BD,request);
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if(red)
                    partner = BD.Partners.FirstOrDefault(x => x.ID == partner.ID);
                // Основные данные
                partner.TypePartnerID = (cbTypePartner.SelectedItem as TypePartner).ID;
                partner.Name = txtName.Text;
                partner.Director = txtDirectorName.Text;
                partner.Phone = txtPhone.Text;
                partner.Email = txtEmail.Text;
                partner.Rating = int.Parse(txtRating.Text);

                // Адрес
                partner.Adress.Region = cbRegion.SelectedItem as Region;
                partner.Adress.City = cbCity.SelectedItem as City;
                partner.Adress.Street = cbStreet.SelectedItem as Street;
                partner.Adress.Number = txtHouse.Text;
                partner.Adress.PostalCode = txtPostalCode.Text;

                // Сохранение
                if (!red)
                    BD.Partners.Add(partner);

                BD.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            } 
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void RequestsListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            request = RequestsListBox.SelectedItem as RequestPartnerProduct;
            RequestEditWindow requestEditWindow = new RequestEditWindow(BD,request);
            requestEditWindow.ShowDialog();
            RequestsListBox.ItemsSource = BD.RequestPartnerProducts.Where(x => x.PartnerID == partner.ID && x.StatusRequestID == 1).ToList();
        }
    }
}
