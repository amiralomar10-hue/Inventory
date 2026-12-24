using BLL;
using BLL.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PL.Inventory
{
    public partial class frmBranchInventory : Form
    {
        private static readonly Color LowStockBackColor = Color.FromArgb(255, 244, 229);
        private static readonly Color LowStockForeColor = Color.FromArgb(153, 51, 0);

        public frmBranchInventory()
        {
            InitializeComponent();
            dgvBranchInventory.CellFormatting -= dgvBranchInventory_CellFormatting;
            dgvBranchInventory.CellFormatting += dgvBranchInventory_CellFormatting;
        }

        private void ApplyPermissions()
        {
            bool canManage = clsGlobalSession.HasPermission(PermissionCodes.InventoryManage);
            bool canViewCost = clsGlobalSession.HasPermission(PermissionCodes.ViewCostPrice);

            bAdd.Visible = canManage;
            tsmEditStock.Visible = canManage;
            tsmDeleteStock.Visible = canManage;

            if (dgvBranchInventory.Columns.Contains("Price"))
                dgvBranchInventory.Columns["Price"].Visible = canViewCost;
            if (dgvBranchInventory.Columns.Contains("CostPrice"))
                dgvBranchInventory.Columns["CostPrice"].Visible = canViewCost;
        }

        private void RefreshData()
        {
            DataTable dt = clsBranchInventory.GetAllGetAllBranchInventory();

            // عزل بيانات الفرع لغير المدير العام إذا كان العمود موجوداً
            if (!clsGlobalSession.IsGeneralManager &&
                clsGlobalSession.BranchID.HasValue &&
                dt.Columns.Contains("BranchID"))
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"BranchID = {clsGlobalSession.BranchID.Value}";
                dgvBranchInventory.DataSource = dv.ToTable();
            }
            else
            {
                dgvBranchInventory.DataSource = dt;
            }

            int lowStockCount = CountLowStockRows();
            tlbCount.Text = lowStockCount > 0
                ? $"{dgvBranchInventory.Rows.Count} (Low: {lowStockCount})"
                : dgvBranchInventory.Rows.Count.ToString();

            ApplyPermissions();
        }

        private int CountLowStockRows()
        {
            if (!(dgvBranchInventory.DataSource is DataTable dt))
                return 0;

            if (!dt.Columns.Contains("Quantity") || !dt.Columns.Contains("ReorderLimit"))
                return 0;

            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (row["Quantity"] == DBNull.Value || row["ReorderLimit"] == DBNull.Value)
                    continue;

                decimal qty = Convert.ToDecimal(row["Quantity"]);
                decimal limit = Convert.ToDecimal(row["ReorderLimit"]);
                if (qty <= limit)
                    count++;
            }

            return count;
        }

        private void dgvBranchInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvBranchInventory.Rows[e.RowIndex];
            if (!dgvBranchInventory.Columns.Contains("Quantity") ||
                !dgvBranchInventory.Columns.Contains("ReorderLimit"))
                return;

            object qtyObj = row.Cells["Quantity"].Value;
            object limitObj = row.Cells["ReorderLimit"].Value;

            if (qtyObj == null || qtyObj == DBNull.Value ||
                limitObj == null || limitObj == DBNull.Value)
                return;

            if (decimal.TryParse(qtyObj.ToString(), out decimal qty) &&
                decimal.TryParse(limitObj.ToString(), out decimal limit) &&
                qty <= limit)
            {
                e.CellStyle.BackColor = LowStockBackColor;
                e.CellStyle.ForeColor = LowStockForeColor;
            }
        }

        private void frmBranchInventory_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
                return;
            }
        }

        private void bAdd_Click(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage);
                using (var frm = new frmBranchInventoryInfo())
                {
                    frm.ShowDialog();
                }
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsmShowDetails_Click(object sender, EventArgs e)
        {
            if (dgvBranchInventory.CurrentRow == null) return;
            using (var frm = new frmShowBranchInventory(Convert.ToInt32(dgvBranchInventory.CurrentRow.Cells[0].Value)))
            {
                frm.ShowDialog();
            }
            RefreshData();
        }

        private void tsmEditStock_Click(object sender, EventArgs e)
        {
            if (dgvBranchInventory.CurrentRow == null) return;
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage);
                using (var frm = new frmBranchInventoryInfo(Convert.ToInt32(dgvBranchInventory.CurrentRow.Cells[0].Value)))
                {
                    frm.ShowDialog();
                }
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tsmDeleteStock_Click(object sender, EventArgs e)
        {
            if (dgvBranchInventory.CurrentRow == null) return;
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage);
                int id = Convert.ToInt32(dgvBranchInventory.CurrentRow.Cells[0].Value);
                var result = MessageBox.Show($"Are you sure you want to delete inventory record with ID {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    if (clsBranchInventory.DeleteBranchInventory(id))
                        MessageBox.Show("Stock deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    else
                        MessageBox.Show("Failed to delete stock.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                RefreshData();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void bClose_Click(object sender, EventArgs e) => Close();
    }
}