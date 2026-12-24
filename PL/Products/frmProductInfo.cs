using BLL;
using BLL.Models;
using System;
using System.ComponentModel;
using System.Windows.Forms;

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
            if (_product == null) return;

            tlbID.Text = _product.ProductID.ToString();
            tSKU.Text = _product.SKU;
            tProductName.Text = _product.ProductName;
            tPrice.Text = _product.Price.ToString();
            rbActive.Checked = _product.IsActive;
            rbInactive.Checked = !_product.IsActive;

            if (_product.ProductionDate.HasValue) dtpProductionDate.Value = _product.ProductionDate.Value;
            if (_product.ExpiryDate.HasValue) dtpExpiryDate.Value = _product.ExpiryDate.Value;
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
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);
                _FillCategoriesComboBox();
                _FillSuppliersComboBox();

                if (_product != null && _product.mode == clsProducts.Mode.Update)
                {
                    if (_product.CategoryID.HasValue) cbCategory.SelectedValue = _product.CategoryID.Value;
                    cbSupplier.SelectedValue = _product.SupplierID;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bClose_Click(object sender, EventArgs e) => Close();

        private void tSKU_Validating(object sender, CancelEventArgs e)
        {
            string sku = tSKU.Text.Trim();
            if (string.IsNullOrWhiteSpace(sku))
            {
                errorProvider1.SetError(tSKU, "SKU is required.");
                e.Cancel = true;
                return;
            }

            if (_product.mode == clsProducts.Mode.AddNew && clsProducts.IsSKUExists(sku))
            {
                errorProvider1.SetError(tSKU, "This SKU already exists for another product.");
                e.Cancel = true;
            }
            else
            {
                errorProvider1.SetError(tSKU, string.Empty);
            }
        }

        private void FillProductInfo(ref clsProducts product)
        {
            product.ProductName = !string.IsNullOrWhiteSpace(tProductName.Text) ? tProductName.Text.Trim() : null;
            product.SKU = tSKU.Text.Trim();
            product.ProductionDate = dtpProductionDate.Value;
            product.ExpiryDate = dtpExpiryDate.Value;
            product.Price = decimal.TryParse(tPrice.Text, out decimal price) ? price : 0;

            if (cbCategory.SelectedValue != null)
                product.CategoryID = Convert.ToInt32(cbCategory.SelectedValue);

            if (cbSupplier.SelectedValue != null)
                product.SupplierID = Convert.ToInt32(cbSupplier.SelectedValue);

            product.IsActive = rbActive.Checked;
        }

        private void bSave_Click(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);

                FillProductInfo(ref _product);
                if (!this.ValidateChildren())
                {
                    MessageBox.Show("Please check the highlighted fields.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_product.Save())
                {
                    if (_product.mode == clsProducts.Mode.AddNew)
                    {
                        _productId = _product.ProductID;
                        tlbID.Text = _productId.ToString();
                        _product.mode = clsProducts.Mode.Update;
                    }
                    MessageBox.Show("Product saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Could not save product. The SKU may already be in use.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}