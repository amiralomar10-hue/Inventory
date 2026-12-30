using BLL;
using BLL.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace PL.Transfers
{
    public partial class frmShowBranchTransfer : Form
    {
        private readonly int _transferId;
        private clsBranchTransfer _transfer;

        public frmShowBranchTransfer(int transferId)
        {
            _transferId = transferId;
            InitializeComponent();
            WireEvents();
        }

        private void WireEvents()
        {
            this.Load += frmShowBranchTransfer_Load;
            btnApprove.Click += btnApprove_Click;
            btnExecute.Click += btnExecute_Click;
            btnCancelTransfer.Click += btnCancelTransfer_Click;
            btnClose.Click += (s, e) => Close();
        }

        private void frmShowBranchTransfer_Load(object sender, EventArgs e)
        {
            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);
                RefreshView();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                BeginInvoke(new Action(this.Close));
            }
        }

        private void ApplyPermissions()
        {
            bool canApprove = clsGlobalSession.HasPermission(PermissionCodes.TransfersApprove);
            bool canExecute = clsGlobalSession.HasPermission(PermissionCodes.TransfersExecute);

            btnApprove.Visible = canApprove;
            btnCancelTransfer.Visible = canApprove;
            btnExecute.Visible = canExecute;

            if (_transfer == null)
            {
                btnApprove.Enabled = false;
                btnCancelTransfer.Enabled = false;
                btnExecute.Enabled = false;
                return;
            }

            btnApprove.Enabled = canApprove && _transfer.Status == enBranchTransferStatus.Pending;
            btnCancelTransfer.Enabled = canApprove && _transfer.Status == enBranchTransferStatus.Pending;
            btnExecute.Enabled = canExecute && _transfer.Status == enBranchTransferStatus.Approved;
        }

        private void RefreshView()
        {
            transferInfoControl.LoadTransferData(_transferId);
            _transfer = clsBranchTransfer.GetBranchTransferByID(_transferId);
            ApplyPermissions();
        }

        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.TransfersApprove))
            {
                MessageBox.Show("You do not have permission to approve transfers.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Approve this transfer request?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (clsBranchTransfer.ApproveTransfer(_transferId, clsGlobalSession.UserID))
                {
                    MessageBox.Show("Transfer approved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    RefreshView();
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

        private void btnExecute_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.TransfersExecute))
            {
                MessageBox.Show("You do not have permission to execute transfers.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_transfer == null)
            {
                MessageBox.Show("Transfer record could not be loaded.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Execute this transfer and update branch inventories?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            DataTable dtDetails = clsBranchTransfer.GetTransferDetailsByTransferID(_transferId);
            _transfer.TransferDetails = new List<mdlTransferDetails>();
            foreach (DataRow row in dtDetails.Rows)
            {
                _transfer.TransferDetails.Add(new mdlTransferDetails
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Quantity = Convert.ToDecimal(row["Quantity"])
                });
            }

            try
            {
                string err;
                if (_transfer.ExecuteTransfer(clsGlobalSession.UserID, out err))
                {
                    MessageBox.Show("Transfer executed.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    RefreshView();
                }
                else
                {
                    MessageBox.Show(err, "Execution Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancelTransfer_Click(object sender, EventArgs e)
        {
            if (!clsGlobalSession.HasPermission(PermissionCodes.TransfersApprove))
            {
                MessageBox.Show("You do not have permission to cancel transfers.", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Cancel this transfer request?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                if (clsBranchTransfer.CancelTransfer(_transferId, clsGlobalSession.UserID))
                {
                    MessageBox.Show("Transfer cancelled.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    RefreshView();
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