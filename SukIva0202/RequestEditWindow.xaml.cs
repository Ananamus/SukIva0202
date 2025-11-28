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
    /// Interaction logic for RequestEditWindow.xaml
    /// </summary>
    public partial class RequestEditWindow : Window
    {
        private SukIva0202Entities BD;
        private RequestPartnerProduct request;
        public RequestEditWindow(SukIva0202Entities BD, RequestPartnerProduct request)
        {
            InitializeComponent();
            this.BD = BD;
            this.request = request;
            cbProduct.ItemsSource = BD.Products.ToList();
            if (request != null)
            {
                cbProduct.SelectedItem = request.Product;
            }
        }
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (request == null) 
            {
                request = new RequestPartnerProduct();
            }
            else
            {
                request = BD.RequestPartnerProducts.FirstOrDefault(x => x.ID == request.ID);
            }
            request.ProductID = (cbProduct.SelectedItem as Product).ID;
            request.Quanity = Convert.ToInt32(txtQuanity.Text);
            BD.SaveChanges();
        }

        private void cbProduct_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Product product = cbProduct.SelectedItem as Product;
            txtCosts.Text = product.MinPrice.ToString();
        }
    }
}
