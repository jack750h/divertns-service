using Model;
using Repository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Service
{
    public class ProductService
    {
        private readonly ProductRepo repo;

        public ProductService()
        {
            repo = new ProductRepo();
        }

        public List<Product> GetProducts()
        {
            return repo.GetProducts();
        }

        public List<Product> GetEnabledProducts()
        {
            return repo.GetEnabledProducts();
        }

        public Product GetProduct(int productID)
        {
            return repo.GetProduct(productID);
        }

        public bool EditProduct(Product info)
        {
            return repo.EditProduct(info);
        }

        public bool AddProduct(Product info)
        {
            return repo.AddProduct(info);
        }

        public bool EnabledDisableProduct(int productID, bool value)
        {
            return repo.EnabledDisableProduct(productID, value);
        }
    }
}
