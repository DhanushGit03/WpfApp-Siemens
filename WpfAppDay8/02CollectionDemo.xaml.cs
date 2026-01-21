using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace WpfAppDay8
{
    /// <summary>
    /// Interaction logic for _02CollectionDemo.xaml
    /// </summary>
    public partial class _02CollectionDemo : Window
    {
        //List<ProductInfo> productList;
        ObservableCollection<ProductInfo> productList;
        public _02CollectionDemo()
        {
            InitializeComponent();
            //INtitalize collection with 2 records 
            productList = new ObservableCollection<ProductInfo>()
            {
                new ProductInfo(){ ProductId=101, ProductName="Laptop", ProductPrice=45000 },
                new ProductInfo(){ ProductId=102, ProductName="Desktop", ProductPrice=55000 }
            };  

            //Bind collection with datagrid
            datagridProducts.ItemsSource = productList;

        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            ProductInfo productInfo = new ProductInfo();
            productInfo.ProductId = Convert.ToInt32(txtId.Text);
            productInfo.ProductName = txtName.Text;
            productInfo.ProductPrice = Convert.ToDouble(txtPrice.Text);
            productList.Add(productInfo);
            //Here list won't update the UI automatically. so we use observable collection
        }
    }
}
