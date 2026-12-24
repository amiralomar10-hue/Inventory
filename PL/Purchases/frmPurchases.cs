using System;
using System.Windows.Forms;
using BLL;
using BLL.Models;
using clsGolbal;

namespace PL.Purchases
{
    public partial class frmPurchases : Form
    {
        public frmPurchases()
        {
            InitializeComponent();
        }

        private void ApplyPermissions()
        {
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.PurchasesCreate);
            bool canViewCost = clsGlobalSession.HasPermission(PermissionCodes.ViewCostPrice);

            bAdd.Visible = canCreate;

            if (dgvPurchases.Columns.Contains("TotalAmount"))
                dgvPurchases.Columns["TotalAmount"].Visible = canViewCost;
            if (dgvPurchases.Columns.Contains("UnitCost"))
                dgvPurchases.Columns["UnitCost"].Visible = canViewCost;
        }

        private void frmPurchases_Load(object sender, EventArgs e)
        {
            try
            {
                if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                    throw new UnauthorizedAccessException("Access Denied.");

                LoadPurchases();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void LoadPurchases()
        {
            int? effectiveBranchId = clsGlobalSession.GetEffectiveBranchID(null);

            // إذا كان لديك نسخة تقبل branchId في BLL استخدمها لمدير الفرع
            // مثال: clsPurachaseInvoies.GetPurchaseInvoicesByBranch(effectiveBranchId)
            dgvPurchases.DataSource = clsPurachaseInvoies.GetAllPurchaseInvoices();
            tlbCount.Text = dgvPurchases.Rows.Count.ToString();
            ApplyPermissions();
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.PurchasesCreate);
                using (var frm = new frmPurchasesInfo())
                {
                    if (frm.ShowDialog() == DialogResult.OK)
                        LoadPurchases();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripMenuItemShowInvoice_Click(object sender, EventArgs e)
        {
            if (dgvPurchases.CurrentRow == null) return;

            int purchaseId = Convert.ToInt32(dgvPurchases.CurrentRow.Cells[0].Value);
            if (purchaseId <= 0)
            {
                MessageBox.Show("Please select a purchase invoice first.", "Notice",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (var frm = new frmShowPurchaseInvoice(purchaseId))
                {
                    frm.ShowDialog();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void toolStripMenuItemRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                LoadPurchases();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bClose_Click(object sender, EventArgs e) => this.Close();
    }
}