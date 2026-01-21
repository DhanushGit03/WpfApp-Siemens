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
using WpfAppDay8.Models;

namespace WpfAppDay8
{
    /// <summary>
    /// Interaction logic for ProductDML.xaml
    /// </summary>
    public partial class ProductDML : Window
    {
        IProductService productRepository;
        ObservableCollection<Product> productCollection;
        DBOperation dBOperation;

        public ProductDML()
        {
            InitializeComponent();
            productRepository = new ProductRepository();
            productCollection = new ObservableCollection<Product>();
        }

        private void maingrid_Loaded(object sender, RoutedEventArgs e)
        {
            productCollection = productRepository.GetAllProducts();
            lstItems.DataContext = productCollection;
        }

        private void lstItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            maingrid.DataContext = lstItems.SelectedValue as Product;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            productCollection.Add(new Product());
            lstItems.SelectedIndex = productCollection.Count - 1;
            txtProdname.Focus();
            btnSave.IsEnabled = false;
            dBOperation = DBOperation.Add;
        }


        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            //Product newProduct= lstItems.SelectedValue as Product;
            //productRepository.AddProduct(newProduct);
            //MessageBox.Show("Product Added Successfully");
            //btnAdd.IsEnabled = true;
            //btnAdd.IsEnabled = false;
            try
            {
                if (dBOperation == DBOperation.Add)  //flag ==1
                {
                    Product newProduct1 = lstItems.SelectedItem as Product;
                    productRepository.AddProduct(newProduct1);
                    MessageBox.Show("Record Inserted");

                }

                if (dBOperation == DBOperation.Edit)
                {
                    Product modifyedProduct = lstItems.SelectedItem as Product;
                    productRepository.UpdateProduct(modifyedProduct);
                    MessageBox.Show("Record Modified");

                }

                if (dBOperation == DBOperation.Delete)
                {
                    Product product = lstItems.SelectedItem as Product;
                    productRepository.DeleteProduct(product);
                    MessageBox.Show("Record removed");
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                btnSave.IsEnabled = false;
                btnAdd.IsEnabled = true;
                btnEdit.IsEnabled = true;
                btnDelete.IsEnabled = true;

                productCollection = productRepository.GetAllProducts();
                lstItems.DataContext = productCollection;
            }



            lstItems.DataContext= productRepository.GetAllProducts();
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            dBOperation = DBOperation.Edit;
            btnSave.IsEnabled = true;
            btnEdit.IsEnabled = false;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            dBOperation = DBOperation.Delete;
            btnSave.IsEnabled = true;
            btnDelete.IsEnabled = false;

        }
    }
}
