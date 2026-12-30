using BLL;
using BLL.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace PL.Transfers
{
    public partial class frmBranchTransfers : Form
    {
        private DataTable _dtTransfers;

        public frmBranchTransfers()
        {
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmBranchTransfers_Load;
            btnNewTransfer.Click += btnNewTransfer_Click;
            cmbStatusFilter.SelectedIndexChanged += (s, e) => ApplyFilter();
            dgvTransfers.DoubleClick += (s, e) => OpenSelectedShowForm();
            btnClose.Click += (s, e) => Close();

            cmsTransfers.Opening += cmsTransfers_Opening;
            mniShow.Click += (s, e) => OpenSelectedShowForm();
            mniEdit.Click += (s, e) => OpenSelectedEditForm();
            mniApprove.Click += (s, e) => ApproveSelected();
            mniExecute.Click += (s, e) => OpenSelectedShowForm();
            mniCancel.Click += (s, e) => CancelSelected();
        }

        private void ApplyPermissions()
        {
            bool canView = clsGlobalSession.HasPermission(PermissionCodes.TransfersView);
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.TransfersCreate);
            bool canApprove = clsGlobalSession.HasPermission(PermissionCodes.TransfersApprove);
            bool canExecute = clsGlobalSession.HasPermission(PermissionCodes.TransfersExecute);

            btnNewTransfer.Visible = canCreate;
            btnNewTransfer.Enabled = canCreate;

            mniShow.Visible = canView;
            mniEdit.Visible = canCreate;
            mniApprove.Visible = canApprove;
            mniCancel.Visible = canApprove;
            mniExecute.Visible = canExecute;
        }

        private void cmsTransfers_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            bool canView = clsGlobalSession.HasPermission(PermissionCodes.TransfersView);
            bool canCreate = clsGlobalSession.HasPermission(PermissionCodes.TransfersCreate);
            bool canApprove = clsGlobalSession.HasPermission(PermissionCodes.TransfersApprove);
            bool canExecute = clsGlobalSession.HasPermission(PermissionCodes.TransfersExecute);

            bool hasRow = dgvTransfers.CurrentRow != null;

            mniShow.Enabled = hasRow && canView;
            mniEdit.Enabled = false;
            mniApprove.Enabled = false;
            mniCancel.Enabled = false;
            mniExecute.Enabled = false;

            if (!hasRow || _dtTransfers == null || !_dtTransfers.Columns.Contains("Status"))
                return;

            object statusObj = dgvTransfers.CurrentRow.Cells["Status"]?.Value;
            if (statusObj == null || statusObj == DBNull.Value)
                return;

            var status = (enBranchTransferStatus)Convert.ToByte(statusObj);
            mniEdit.Enabled = canCreate && status == enBranchTransferStatus.Pending;
            mniApprove.Enabled = canApprove && status == enBranchTransferStatus.Pending;
            mniCancel.Enabled = canApprove && status == enBranchTransferStatus.Pending;
            mniExecute.Enabled = canExecute && status == enBranchTransferStatus.Approved;
        }

        private void frmBranchTransfers_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);

                cmbStatusFilter.Items.Clear();
                cmbStatusFilter.Items.Add("All");
                cmbStatusFilter.Items.Add("Pending");
                cmbStatusFilter.Items.Add("Approved");
                cmbStatusFilter.Items.Add("Executed");
                cmbStatusFilter.Items.Add("Cancelled");
                cmbStatusFilter.SelectedIndex = 0;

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
            try
            {
                _dtTransfers = clsBranchTransfer.GetAllBranchTransfers() ?? new DataTable();

                ApplyFilter();
                ApplyPermissions();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ApplyFilter()
        {
            if (_dtTransfers == null)
            {
                dgvTransfers.DataSource = null;
                lblTotalTransfersValue.Text = "0";
                return;
            }

            DataView dv = _dtTransfers.DefaultView;

            if (_dtTransfers.Rows.Count == 0 || !_dtTransfers.Columns.Contains("Status"))
            {
                dv.RowFilter = string.Empty;
                dgvTransfers.DataSource = dv;
                lblTotalTransfersValue.Text = "0";
                return;
            }

            switch (cmbStatusFilter.SelectedItem?.ToString())
            {
                case "Pending":
                    dv.RowFilter = "Status = 1";
                    break;
                case "Approved":
                    dv.RowFilter = "Status = 2";
                    break;
                case "Executed":
                    dv.RowFilter = "Status = 3";
                    break;
                case "Cancelled":
                    dv.RowFilter = "Status = 4";
                    break;
                default:
                    dv.RowFilter = string.Empty;
                    break;
            }

            dgvTransfers.DataSource = dv;
            lblTotalTransfersValue.Text = dv.Count.ToString();
        }

        private int GetSelectedTransferId()
        {
            if (dgvTransfers.CurrentRow == null) return -1;
            object val = dgvTransfers.CurrentRow.Cells["TransferID"]?.Value;
            return (val != null && val != DBNull.Value) ? Convert.ToInt32(val) : -1;
        }

        private void btnNewTransfer_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.TransfersCreate))
            {
                MessageBox.Show("You do not have permission to create transfers.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var frm = new frmBranchTransfersInfo())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void OpenSelectedShowForm()
        {
            int id = GetSelectedTransferId();
            if (id <= 0) return;

            using (var frm = new frmShowBranchTransfer(id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void OpenSelectedEditForm()
        {
            int id = GetSelectedTransferId();
            if (id <= 0) return;

            using (var frm = new frmBranchTransfersInfo(id))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                    RefreshData();
            }
        }

        private void ApproveSelected()
        {
            int id = GetSelectedTransferId();
            if (id <= 0) return;

            try
            {
                if (clsBranchTransfer.ApproveTransfer(id, clsGlobalSession.UserID))
                {
                    MessageBox.Show("Transfer approved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData();
                }
                else
                {
                    MessageBox.Show("Failed to approve transfer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void CancelSelected()
        {
            int id = GetSelectedTransferId();
            if (id <= 0) return;

            if (MessageBox.Show($"Cancel transfer #{id}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (clsBranchTransfer.CancelTransfer(id, clsGlobalSession.UserID))
                {
                    MessageBox.Show("Transfer cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshData();
                }
                else
                {
                    MessageBox.Show("Failed to cancel transfer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}