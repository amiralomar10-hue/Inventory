using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using ValidationAttributes;
namespace BLL
{
    public class clsProducts
    {
        public enum Mode
        {
            AddNew = 1,
            Update = 2
        };

        public int ProductID { get; set; }
        public string ProductName { get; set; }
        [Required("ProductName is required filed")]
        public string SKU { get; set; }
        [Required("SKU is required filed")]
        public DateTime? ProductionDate { get; set; }

        public DateTime? ExpiryDate { get; set; }

        public decimal Price { get; set; }
        [Required("Price is required filed")]
        public int? CategoryID { get; set; }

        public clsCategories category
        {
            get
            {
                return clsCategories.GetCategoryByID((int)CategoryID);
            }
        }

        public int SupplierID { get; set; }

        public clsSuppliers Supplier
        {
            get
            {
                return clsSuppliers.GetSupplierByID(SupplierID);
            }
        }

        public bool IsActive { get; set; }

        public Mode mode { get; set; }
        public clsProducts()
        {
            this.ProductID = 0;
            this.ProductName = string.Empty;
            this.SKU = string.Empty;
            this.ProductionDate = DateTime.MinValue;
            this.ExpiryDate = DateTime.MinValue;
            this.Price = 0;
            this.CategoryID = 0;
            this.SupplierID = 0;
            this.IsActive = true;
            this.mode = Mode.AddNew;
        }

        public clsProducts(int productID, string productName, string sKU, DateTime? productionDate, DateTime? expiryDate, decimal price, int? categoryID, int supplierID, bool isActive)
        {
            ProductID = productID;
            ProductName = productName;
            SKU = sKU;
            ProductionDate = productionDate;
            ExpiryDate = expiryDate;
            Price = price;
            CategoryID = categoryID;
            SupplierID = supplierID;
            IsActive = isActive;
            this.mode = Mode.Update;
        }

        public static DataTable GetAllProducts()
        {
            return clsProductsData.GetAllProducts();
        }

        public static clsProducts GetProductByID(int ProductID)
        {
            string ProductName = string.Empty;
            string SKU = string.Empty;
            DateTime? ProductionDate = DateTime.MinValue;
            DateTime? ExpiryDate = DateTime.MinValue;
            decimal Price = 0;
            int? CategoryID = 0;
            int SupplierID = 0;
            bool isActive = false;

            if (clsProductsData.GetProductByProductID(ProductID, ref ProductName, ref SKU, ref ProductionDate, ref ExpiryDate, ref Price, ref CategoryID, ref SupplierID, ref isActive))
            {
                return new clsProducts(ProductID, ProductName, SKU, ProductionDate, ExpiryDate, Price, CategoryID, SupplierID, isActive);
            }

            return null;
        }

        public static clsProducts GetProductBySKU(string SKU)
        {
            int ProductID = 0;
            string ProductName = string.Empty;
            DateTime? ProductionDate = DateTime.MinValue;
            DateTime? ExpiryDate = DateTime.MinValue;
            decimal Price = 0;
            int? CategoryID = 0;
            int SupplierID = 0;
            bool isActive = false;

            if (clsProductsData.GetProductBySKU(SKU, ref ProductID, ref ProductName, ref ProductionDate, ref ExpiryDate, ref Price, ref CategoryID, ref SupplierID, ref isActive))
            {
                return new clsProducts(ProductID, ProductName, SKU, ProductionDate, ExpiryDate, Price, CategoryID, SupplierID, isActive);
            }

            return null;
        }

        private bool AddNewProduct()
        {
            this.ProductID = clsProductsData.AddNewProduct(this.ProductName, this.SKU, this.ProductionDate, this.ExpiryDate, this.Price, this.CategoryID, this.SupplierID);
            return ProductID > 0;

        }
        private bool UpdateProduct()
        {
            return clsProductsData.UpdateProduct(this.ProductID, this.ProductName, this.SKU, this.ProductionDate, this.ExpiryDate, this.Price, this.CategoryID, this.SupplierID, this.IsActive);

        }

        public bool Save()
        {
            switch (mode)
            {
                case Mode.AddNew:
                    return AddNewProduct();
                case Mode.Update: 
                    return UpdateProduct();
                default:
                    return false;

            }
        }

        public static bool DeletePrdduct(int ProductID)
        {
            return clsProductsData.DeleteProduct(ProductID);   
        }

        public static bool IsSKUExists(string SKU)
        {
            return clsProductsData.IsExistProductBySKU(SKU);
        }
    }


}
