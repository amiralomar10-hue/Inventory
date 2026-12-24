using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BLL;
using System.Windows.Forms;

namespace PL.Products
{
    public partial class uscProductInfo : UserControl
    {
        public uscProductInfo()
        {
            InitializeComponent();
        }

        public void FillProductInfo(int productID)
        {
            clsProducts product = clsProducts.GetProductByID(productID);
            if (product != null)
            {
                tlbID.Text = product.ProductID.ToString();
                tlbSKU.Text = product.SKU;
                tlbName.Text = product.ProductName;
                tlbPrice.Text = product.Price.ToString("F2");
                tlbCategory.Text = (product.CategoryID != null) ? product.category.CategoryName : "";
                tlbSupplier.Text = (product.SupplierID != -1) ? product.Supplier.SupplierName : "";
                tlbProdDate.Text = (product.ProductionDate != null) ? product.ProductionDate.Value.ToString("yyyy-MM-dd") : "";
                tlbExpDate   .Text = (product.ExpiryDate != null) ? product.ExpiryDate.Value.ToString("yyyy-MM-dd") : "";
                tlbStatus.Text = (product.IsActive) ? "Yes" : "No";
            }
        }

    }
}
