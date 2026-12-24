using BLL;
using BLL.Models;
using System;
using System.Windows.Forms;

namespace PL.Sales
{
    public partial class frmSales : Form
    {
        public frmSales()
        {
            InitializeComponent();
        }

        private void ApplyPermissions()
        {
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.SalesCreate);
            bool canCancel = clsGlobalSession.HasPermission(PermissionCodes.SalesReturnApprove);

            bAdd.Visible = canCreate;
            bAdd.Enabled = canCreate;

            tsmCancelInvoice.Visible = canCancel;
            tsmCancelInvoice.Enabled = canCancel;
        }

        private void frmSales_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);
                ApplyPermissions();
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }
        private void RefreshData()
        {
            int? branchFilter = clsGlobalSession.IsGeneralManager ? null : clsGlobalSession.BranchID;
            dgvSales.DataSource = clsSaleInvoices.GetAllSaleInvoices(branchFilter, null, null, null);
            tlbCount.Text = dgvSales.Rows.Count.ToString();
            ApplyPermissions();
        }

        

        private void bAdd_Click(object sender, EventArgs e)
        {
            using (var frm = new frmSalesInfo())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void tsmShowInvoice_Click(object sender, EventArgs e)
        {
            if (dgvSales.CurrentRow == null) return;
            int invoiceId = Convert.ToInt32(dgvSales.CurrentRow.Cells[0].Value);
            using (var frm = new frmShowSaleInvoice(invoiceId))
            {
                frm.ShowDialog();
            }
        }

        private void tsmCancelInvoice_Click(object sender, EventArgs e)
        {
            if (dgvSales.CurrentRow == null) return;
            int invoiceId = Convert.ToInt32(dgvSales.CurrentRow.Cells[0].Value);

            if (MessageBox.Show($"Cancel invoice #{invoiceId}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (clsSaleInvoices.CancelSaleInvoice(invoiceId, clsGlobalSession.UserID))
                {
                    MessageBox.Show("Invoice cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData();
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bClose_Click(object sender, EventArgs e) => Close();
    }
}