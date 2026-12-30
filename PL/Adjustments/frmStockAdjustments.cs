using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using BLL.Models;

namespace PL.Adjustments
{
    public partial class frmStockAdjustments : Form
    {
        private DataTable _dtAdjustments;
        private readonly int? _branchFilter;
        public frmStockAdjustments() : this(null)
        {
        }
        public frmStockAdjustments(int? branchId = null)
        {
            _branchFilter = branchId;
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmStockAdjustments_Load;
            bAdd.Click += bAdd_Click;
            bClose.Click += (s, e) => Close();
            cmbTypeFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvStockAdjustments.DoubleClick += (s, e) => ShowSelectedDetails();
            tsmShowDetails.Click += (s, e) => ShowSelectedDetails();
        }

        private void frmStockAdjustments_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);

                cmbTypeFilter.Items.Clear();
                cmbTypeFilter.Items.Add("All");
                cmbTypeFilter.Items.Add("Increase (+)");
                cmbTypeFilter.Items.Add("Decrease (-)");
                cmbTypeFilter.SelectedIndex = 0;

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
            bool canAdjust = clsGlobalSession.HasPermission(PermissionCodes.InventoryAdjust);
            bAdd.Visible = canAdjust;
            bAdd.Enabled = canAdjust;
            tsmShowDetails.Visible = clsGlobalSession.HasPermission(PermissionCodes.InventoryView);
        }

        private void RefreshData()
        {
            try
            {
                _dtAdjustments = clsStockAdjustment.GetAllStockAdjustments(_branchFilter) ?? new DataTable();
                ApplyFilter();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyFilter()
        {
            if (_dtAdjustments == null)
            {
                dgvStockAdjustments.DataSource = null;
                tlbCount.Text = "0";
                return;
            }

            DataView dv = _dtAdjustments.DefaultView;

            if (_dtAdjustments.Columns.Contains("AdjustmentType"))
            {
                switch (cmbTypeFilter.SelectedItem?.ToString())
                {
                    case "Increase (+)":
                        dv.RowFilter = $"AdjustmentType = {(byte)enAdjustmentType.Increase}";
                        break;
                    case "Decrease (-)":
                        dv.RowFilter = $"AdjustmentType = {(byte)enAdjustmentType.Decrease}";
                        break;
                    default:
                        dv.RowFilter = string.Empty;
                        break;
                }
            }
            else
            {
                dv.RowFilter = string.Empty;
            }

            dgvStockAdjustments.DataSource = dv;
            tlbCount.Text = dv.Count.ToString();
        }

        private int GetSelectedAdjustmentId()
        {
            if (dgvStockAdjustments.CurrentRow == null) return -1;
            object val = dgvStockAdjustments.CurrentRow.Cells["AdjustmentID"]?.Value;
            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : -1;
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.InventoryAdjust))
            {
                MessageBox.Show("You do not have permission to adjust inventory.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmAddStockAdjustment(_branchFilter))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void ShowSelectedDetails()
        {
            int id = GetSelectedAdjustmentId();
            if (id <= 0) return;

            clsStockAdjustment adj = clsStockAdjustment.Find(id);
            if (adj == null)
            {
                MessageBox.Show("Adjustment record not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string details =
                $"Adjustment ID : {adj.AdjustmentID}\n" +
                $"Branch ID     : {adj.BranchID}\n" +
                $"Product ID    : {adj.ProductID}\n" +
                $"Type          : {adj.AdjustmentType}\n" +
                $"Quantity      : {adj.QuantityChange:0.###}\n" +
                $"User ID       : {adj.UserID}\n" +
                $"Date          : {adj.AdjustmentDate:yyyy-MM-dd HH:mm}\n" +
                $"Reason        : {adj.Reason}";

            MessageBox.Show(details, "Stock Adjustment Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}