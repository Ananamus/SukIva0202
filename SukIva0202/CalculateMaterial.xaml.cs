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

namespace SukIva0202
{
    /// <summary>
    /// Interaction logic for CalculateMaterial.xaml
    /// </summary>
    public partial class CalculateMaterial : Window
    {
        public CalculateMaterial()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            TypeProduct typeProduct = cbProductType.SelectedItem as TypeProduct;
            if (typeProduct != null) { MessageBox.Show("Вы не выбрали тип продукта"); return; }
            TypeMaterial typeMaterial = cbMaterialType.SelectedItem as TypeMaterial;
            if (typeMaterial != null) { MessageBox.Show("Вы не вырбрали тип материала"); return; }
            if(!int.TryParse(tbRQ.Text, out int RQ) || !int.TryParse(tbIS.Text, out int IS))
            {
                MessageBox.Show("Количество должно быть заполнено целым числом");
                return;
            }
            if(double.TryParse(tbPar1.Text,out double par1) && double.TryParse(tbPar2.Text, out double par2))
            {
                if(par1 < 0 && par2 < 0)
                {;
                    MessageBox.Show("Параметры должны быть положительны");
                    return;
                }
                tbResult.Text = calculateRequiredMaterial.CalculateRequiredMaterial(typeProduct.ID, typeMaterial.ID,RQ,IS,par1,par2).ToString();
                return;
            }
            MessageBox.Show("Параметры должны быть числом");
            return;
        }
    }
}
