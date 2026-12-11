using BLL;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace PL.Products
{
    public partial class frmProductInfo : Form
    {
        int _productId;
        clsProducts _product;
        public frmProductInfo()
        {
            InitializeComponent();
            _productId = -1;
            _product = new clsProducts();
        }

        public frmProductInfo(int ID)
        {
            InitializeComponent();
            _productId = ID;
            _product = clsProducts.GetProductByID(_productId);
            tlbID.Text = _product.ProductID.ToString();
            tSKU.Text = _product.SKU;
            tProductName.Text = _product.ProductName;
            tPrice.Text = _product.Price.ToString();
            if (_product.IsActive)
            {
                rbActive.Checked = true;
            }
            else
            {
                rbInactive.Checked = true;
            }
            cbCategory.SelectedValue = (_product.CategoryID !=null) ? _product.CategoryID : null ;

            cbSupplier.SelectedValue = _product.SupplierID;

            dtpProductionDate.Value = _product.ProductionDate.Value;
            dtpExpiryDate.Value = _product.ExpiryDate.Value;
        }
        private void _FillCategoriesComboBox()
        {

            cbCategory.DataSource = clsCategories.GetAllCategories();
            cbCategory.DisplayMember = "categoryName";
            cbCategory.ValueMember = "categoryID";
        }

        private void _FillSuppliersComboBox()
        {
            cbSupplier.DataSource = clsSuppliers.GetAllSuppliers();
            cbSupplier.DisplayMember = "SupplierName";
            cbSupplier.ValueMember = "SupplierID";  
        }

        private void frmProductInfo_Load(object sender, EventArgs e)
        {
            _FillCategoriesComboBox();
            _FillSuppliersComboBox();   
        }


        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tSKU_Validating(object sender, CancelEventArgs e)
        {
            string sku = tSKU.Text.Trim();

            if (string.IsNullOrWhiteSpace(sku))
            {
                errorProvider1.SetError(tSKU, "SKU is required.");
                e.Cancel = true;
                return;
            }


            if (clsProducts.IsSKUExists(sku))
            {
                errorProvider1.SetError(tSKU, "This SKU already exists for another product.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tSKU, string.Empty);
            }
        }
        private void FillProductInfo(ref clsProducts _product)
        {

            _product.ProductName = (!string.IsNullOrEmpty(tProductName.Text)) ? tProductName.Text : null;   

            _product.SKU = tSKU.Text;
            _product.ProductionDate = dtpProductionDate.Value;

            _product.ExpiryDate = dtpExpiryDate.Value;

            _product.Price = (!string.IsNullOrEmpty(tPrice.Text)) ? Convert.ToDecimal(tPrice.Text) : 0;

            if (cbCategory.SelectedValue != null)
            {
                _product.CategoryID = Convert.ToInt32(cbCategory.SelectedValue);
            }

            if (cbSupplier.SelectedValue != null)
            {
                _product.SupplierID = Convert.ToInt32(cbSupplier.SelectedValue);
            }
            
            _product.IsActive = (rbActive.Checked) ? true : false;
        }
     
        private void bSave_Click(object sender, EventArgs e)
        {
            FillProductInfo(ref  _product);
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Please check the highlighted fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            if (!_product.Save())
            {
                if (_product.mode == clsProducts.Mode.AddNew)
                {
                    _productId = _product.ProductID;
                    tlbID.Text = _productId.ToString();
                    _product.mode = clsProducts.Mode.Update;
                }
               
                MessageBox.Show("Could not save product. The SKU may already be in use.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Product saved successfully.", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
   
}
