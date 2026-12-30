using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Returns
{
    public partial class frmSaleReturns : Form
    {
        private readonly int? _branchFilter;

        public frmSaleReturns() : this(null) { }
        public frmSaleReturns(int? branchId = null)
        {
            _branchFilter = branchId;
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmSaleReturns_Load;
            bFilter.Click += (s, e) => RefreshData();
            bAdd.Click += bAdd_Click;
            bClose.Click += (s, e) => Close();
            dgvSaleReturns.DoubleClick += (s, e) => ShowSelectedDetails();
            tsmShowDetails.Click += (s, e) => ShowSelectedDetails();
        }

        private void frmSaleReturns_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView, _branchFilter);
                ApplyPermissions();
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void ApplyPermissions()
        {
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.SalesReturnCreate);
            bAdd.Visible = canCreate;
            bAdd.Enabled = canCreate;
            tsmShowDetails.Visible = clsGlobalSession.HasPermission(PermissionCodes.SalesView);
        }

        private void RefreshData()
        {
            try
            {
                int? invoiceId = null;
                if (!string.IsNullOrWhiteSpace(txtInvoiceFilter.Text))
                {
                    if (!int.TryParse(txtInvoiceFilter.Text.Trim(), out int parsedId) || parsedId <= 0)
                    {
                        MessageBox.Show("Please enter a valid numeric Invoice ID.", "Validation",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    invoiceId = parsedId;
                }

                DataTable dt = clsSaleReturn.GetAllSaleReturns(_branchFilter, invoiceId) ?? new DataTable();
                dgvSaleReturns.DataSource = dt;
                tlbCount.Text = dt.Rows.Count.ToString();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private int GetSelectedReturnId()
        {
            if (dgvSaleReturns.CurrentRow == null) return -1;
            object val = dgvSaleReturns.CurrentRow.Cells["ReturnID"]?.Value;
            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : -1;
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.SalesReturnCreate))
            {
                MessageBox.Show("You do not have permission to create sale returns.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmAddSaleReturn(_branchFilter))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void ShowSelectedDetails()
        {
            int returnId = GetSelectedReturnId();
            if (returnId <= 0) return;

            clsSaleReturn saleReturn = clsSaleReturn.Find(returnId);
            if (saleReturn == null)
            {
                MessageBox.Show("Sale return record not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string header =
                $"Return ID     : {saleReturn.ReturnID}\n" +
                $"Invoice ID    : {saleReturn.SaleInvoiceID}\n" +
                $"Branch ID     : {saleReturn.BranchID}\n" +
                $"Date          : {saleReturn.ReturnDate:yyyy-MM-dd HH:mm}\n" +
                $"Total Amount  : {saleReturn.TotalAmount:0.00}\n" +
                $"Reason        : {saleReturn.Reason}\n" +
                $"Items Count   : {saleReturn.Details.Count}";

            MessageBox.Show(header, "Sale Return Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}