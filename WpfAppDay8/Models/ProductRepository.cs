using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfAppDay8.Models
{
    public interface IProductService
    {
        //write method which returns all product table data
        ObservableCollection<Product> GetAllProducts();

        //write a method for adding product
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(Product product);

    }

    public class ProductRepository: IProductService
    {
        NorthwindEntities db;
        public ProductRepository()
        {
            db = new NorthwindEntities();

        }

        public void AddProduct(Product product)
        {
            db.Products.Add(product);
            db.SaveChanges();
        }

        public ObservableCollection<Product> GetAllProducts()
        {
            ObservableCollection<Product>products = new ObservableCollection<Product>(db.Products.ToList());
            return products;
        }
        public void UpdateProduct(Product product)
        {
            Product searchproduct = db.Products.SingleOrDefault(p => p.ProductID == product.ProductID);
            if (searchproduct != null)
            {
                db.Entry(product).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
            }
        }

        public void DeleteProduct(Product product)
        {
            db.Products.Remove(product);
            db.SaveChanges();

        }

    }
    public enum DBOperation
    {
        Add=1,
        Edit,
        Delete
    }
}
