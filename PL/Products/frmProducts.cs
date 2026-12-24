using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL.Products
{
    public partial class frmProducts : Form
    {
        public frmProducts()
        {
            InitializeComponent();
        }

        private void ApplyPermissions()
        {
            bool canManage = clsGlobalSession.HasPermission(PermissionCodes.CatalogManage);
            bool canViewCost = clsGlobalSession.HasPermission(PermissionCodes.ViewCostPrice);

            bAdd.Visible = canManage;
            tsmEditProduct.Visible = canManage;
            tsmDeleteProduct.Visible = canManage;

            if (dgvProducts.Columns.Contains("Price"))
                dgvProducts.Columns["Price"].Visible = canViewCost;
            if (dgvProducts.Columns.Contains("CostPrice"))
                dgvProducts.Columns["CostPrice"].Visible = canViewCost;
        }

        private void RefreshData()
        {
            dgvProducts.DataSource = clsProducts.GetAllProducts();
            tlbCount.Text = dgvProducts.Rows.Count.ToString();
            ApplyPermissions();
        }

        private void frmProducts_Load_1(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogView);
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bClose_Click_1(object sender, EventArgs e) => this.Close();

        private void bAdd_Click_1(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);
                var frm = new frmProductInfo();
                frm.ShowDialog();
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsmShowProduct_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var frm = new frmShowProduct(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void tsmEditProduct_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);
                var frm = new frmProductInfo(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsmDeleteProduct_Click_1(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.CatalogManage);
                int productID = Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value);
                clsProducts.DeletePrdduct(productID);
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}