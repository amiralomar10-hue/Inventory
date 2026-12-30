using BLL;
using BLL.Models;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PL.Transfers
{
    public partial class usefrmBranchTransferInfo : UserControl
    {
        private int _transferId = -1;

        public usefrmBranchTransferInfo()
        {
            InitializeComponent();
        }

        public void LoadTransferData(int transferId)
        {
            _transferId = transferId;

            try
            {
                clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);
                var transfer = clsBranchTransfer.GetBranchTransferByID(transferId);

                if (transfer == null)
                {
                    ResetFields();
                    return;
                }

                lblTransferIdValue.Text = transfer.TransferID.ToString();
                lblSourceValue.Text = transfer.SourceBranch?.BranchName ?? $"Branch #{transfer.SourceBranchID}";
                lblTargetValue.Text = transfer.TargetBranch?.BranchName ?? $"Branch #{transfer.TargetBranchID}";
                lblStatusValue.Text = transfer.Status.ToString();
                lblStatusValue.ForeColor = GetStatusColor(transfer.Status);

                string reqBy = transfer.RequestedByUser?.FullName ?? $"User #{transfer.RequestedByUserID}";
                lblRequestedValue.Text = $"{reqBy} ({transfer.RequestDate:yyyy-MM-dd HH:mm})";

                lblApprovedValue.Text = transfer.ApprovedByUserID.HasValue
                    ? $"{transfer.ApprovedByUser?.FullName ?? $"User #{transfer.ApprovedByUserID}"} ({transfer.ApprovedDate:yyyy-MM-dd HH:mm})"
                    : "Not approved yet";

                lblExecutedValue.Text = transfer.ExecutedByUserID.HasValue
                    ? $"{transfer.ExecutedByUser?.FullName ?? $"User #{transfer.ExecutedByUserID}"} ({transfer.ExecutedDate:yyyy-MM-dd HH:mm})"
                    : "Not executed yet";

                DataTable dtDetails = clsBranchTransfer.GetTransferDetailsByTransferID(transferId);
                dgvDetails.DataSource = dtDetails;
            }
            catch (UnauthorizedAccessException)
            {
                ResetFields();
            }
        }

        public void ResetFields()
        {
            _transferId = -1;
            lblTransferIdValue.Text = "-";
            lblSourceValue.Text = "-";
            lblTargetValue.Text = "-";
            lblStatusValue.Text = "-";
            lblRequestedValue.Text = "-";
            lblApprovedValue.Text = "-";
            lblExecutedValue.Text = "-";
            dgvDetails.DataSource = null;
        }

        private Color GetStatusColor(enBranchTransferStatus status)
        {
            switch (status)
            {
                case enBranchTransferStatus.Pending: return Color.FromArgb(217, 119, 6);
                case enBranchTransferStatus.Approved: return Color.FromArgb(37, 99, 235);
                case enBranchTransferStatus.Executed: return Color.FromArgb(22, 163, 74);
                case enBranchTransferStatus.Cancelled: return Color.FromArgb(220, 38, 38);
                default: return Color.FromArgb(15, 23, 42);
            }
        }
    }
}