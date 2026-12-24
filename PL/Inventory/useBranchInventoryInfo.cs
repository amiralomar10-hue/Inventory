using BLL;
using PL.Products;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PL.Inventory
{
    public partial class uscBranchInventoryInfo : UserControl
    {
        int _ID;
        public uscBranchInventoryInfo()
        {
            InitializeComponent();
        }

        public void FillBranchInventoryInfo(int branchInventoryID)
        {
            this._ID = branchInventoryID;
            clsBranchInventory branchInventory = clsBranchInventory.GetBranchInventoryByID(branchInventoryID);
            if (branchInventory != null)
            {
                tlbInventoryID.Text = branchInventory.BranchInventoryID.ToString();
                tlbBranch.Text = branchInventory.Branch.BranchName;
                tlbProduct.Text = branchInventory.Product.ProductName;
                tlbSKU.Text = branchInventory.Product.SKU;
                tlbQuantity.Text = branchInventory.Quantity.ToString();
                tlbReorderLevel.Text = branchInventory.ReorderLimit.ToString();
                tlbLastUpdated.Text = (branchInventory.LastUpdated != null) ? branchInventory.LastUpdated.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
            }
        }

     
    }
}