using DAL;
using Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Types;

namespace Repository
{
    public class ProductRepo
    {
        private readonly DataAccess db;

        public ProductRepo()
        {
            db = new DataAccess();
        }

        public List<Product> GetProducts()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetProducts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductObj(row));
            }

            return info;
        }

        public List<Product> GetEnabledProducts()
        {
            List<Product> info = new List<Product>();

            DataTable dt = db.GetData("spGetEnabledProducts");

            foreach (DataRow row in dt.Rows)
            {
                info.Add(PopulateProductObj(row));
            }

            return info;
        }

        public Product GetProduct(int productID)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input)
            };

            DataTable dt = db.GetData("spGetProduct", parms);

            return PopulateProductObj(dt.Rows[0]);
        }

        public bool EditProduct(Product info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, info.ProductID, ParameterDirection.Input),
                new ParmStruct("@ProductName", SqlDbType.VarChar, 50, info.ProductName, ParameterDirection.Input),
                new ParmStruct("@MinimumQuantity", SqlDbType.Int, 0, info.MinimumQuantity, ParameterDirection.Input),
                new ParmStruct("@MaximumQuantity", SqlDbType.Int, 0, info.MaximumQuantity, ParameterDirection.Input)
            };

            return db.SendData("spEditProduct", parms) > 0;
        }

        public bool AddProduct(Product info)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProductName", SqlDbType.VarChar, 50, info.ProductName, ParameterDirection.Input),
                new ParmStruct("@MinimumQuantity", SqlDbType.Int, 0, info.MinimumQuantity, ParameterDirection.Input),
                new ParmStruct("@MaximumQuantity", SqlDbType.Int, 0, info.MaximumQuantity, ParameterDirection.Input)
            };

            return db.SendData("spAddProduct", parms) > 0;
        }

        public bool EnabledDisableProduct(int productID, bool value)
        {
            List<ParmStruct> parms = new List<ParmStruct>()
            {
                new ParmStruct("@ProductID", SqlDbType.Int, 0, productID, ParameterDirection.Input),
                new ParmStruct("@Value", SqlDbType.Bit, 0, value, ParameterDirection.Input)
            };

            return db.SendData("spEnableDisableProduct", parms) > 0;
        }

        private static Product PopulateProductObj(DataRow row)
        {
            return new Product
            {
                ProductID = Convert.ToInt32(row["ProductID"]),
                ProductName = row["ProductName"].ToString(),
                MinimumQuantity = Convert.ToInt32(row["MinimumQuantity"]),
                MaximumQuantity = Convert.ToInt32(row["MaximumQuantity"]),
                Enabled = Convert.ToBoolean(row["Enabled"])
            };
        }
    }
}
