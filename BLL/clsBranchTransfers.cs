using BLL.Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public enum enBranchTransferStatus : byte
    {
        Pending = 1,
        Approved = 2,
        Executed = 3,
        Cancelled = 4
    }

    public class clsBranchTransfer
    {
        public int TransferID { get; set; }
        public int SourceBranchID { get; set; }
        public clsBranches SourceBranch => clsBranches.GetBranchByID(SourceBranchID);

        public int TargetBranchID { get; set; }
        public clsBranches TargetBranch => clsBranches.GetBranchByID(TargetBranchID);

        public int RequestedByUserID { get; set; }
        public clsUsers RequestedByUser => clsUsers.GetUserByID(RequestedByUserID);
        public DateTime RequestDate { get; set; }

        public int? ApprovedByUserID { get; set; }
        public clsUsers ApprovedByUser => ApprovedByUserID.HasValue ? clsUsers.GetUserByID(ApprovedByUserID.Value) : null;
        public DateTime? ApprovedDate { get; set; }

        public int? ExecutedByUserID { get; set; }
        public clsUsers ExecutedByUser => ExecutedByUserID.HasValue ? clsUsers.GetUserByID(ExecutedByUserID.Value) : null;
        public DateTime? ExecutedDate { get; set; }

        public enBranchTransferStatus Status { get; set; }
        public List<mdlTransferDetails> TransferDetails { get; set; } = new List<mdlTransferDetails>();

        public clsBranchTransfer()
        {
            TransferID = -1;
            RequestDate = DateTime.Now;
            Status = enBranchTransferStatus.Pending;
        }

        private clsBranchTransfer(int transferID, int sourceBranchID, int targetBranchID,
            int requestedByUserID, DateTime requestDate, int? approvedByUserID,
            DateTime? approvedDate, int? executedByUserID, DateTime? executedDate, byte status)
        {
            TransferID = transferID;
            SourceBranchID = sourceBranchID;
            TargetBranchID = targetBranchID;
            RequestedByUserID = requestedByUserID;
            RequestDate = requestDate;
            ApprovedByUserID = approvedByUserID;
            ApprovedDate = approvedDate;
            ExecutedByUserID = executedByUserID;
            ExecutedDate = executedDate;
            Status = (enBranchTransferStatus)status;
        }

        public static DataTable GetAllBranchTransfers()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);

            DataTable dt = clsBranchTransfersData.GetAllBranchTransfers();
            if (dt == null || dt.Columns.Count == 0)
                return new DataTable();

            if (clsGlobalSession.IsGeneralManager || dt.Rows.Count == 0)
                return dt;

            int branchId = (int)clsGlobalSession.BranchID;
            DataTable dtFiltered = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                int src = row["SourceBranchID"] == DBNull.Value ? 0 : Convert.ToInt32(row["SourceBranchID"]);
                int tgt = row["TargetBranchID"] == DBNull.Value ? 0 : Convert.ToInt32(row["TargetBranchID"]);
                if (src == branchId || tgt == branchId)
                    dtFiltered.ImportRow(row);
            }

            return dtFiltered;
        }

        public static clsBranchTransfer GetBranchTransferByID(int transferId)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);

            int sourceBranchId = 0, targetBranchId = 0, requestedByUserId = 0;
            DateTime requestDate = DateTime.MinValue;
            int? approvedByUserId = null, executedByUserId = null;
            DateTime? approvedDate = null, executedDate = null;
            byte status = (byte)enBranchTransferStatus.Pending;

            if (!clsBranchTransfersData.GetBranchTransferByID(
                transferId, ref sourceBranchId, ref targetBranchId,
                ref requestedByUserId, ref requestDate, ref approvedByUserId,
                ref approvedDate, ref executedByUserId, ref executedDate, ref status))
                return null;

            if (!clsGlobalSession.IsGeneralManager)
            {
                int currentBranchId = (int)clsGlobalSession.BranchID;
                if (sourceBranchId != currentBranchId && targetBranchId != currentBranchId)
                    clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView, sourceBranchId);
            }

            return new clsBranchTransfer(
                transferId, sourceBranchId, targetBranchId,
                requestedByUserId, requestDate, approvedByUserId,
                approvedDate, executedByUserId, executedDate, status);
        }

        public static DataTable GetTransferDetailsByTransferID(int transferId)
        {
            var transfer = GetBranchTransferByID(transferId);
            if (transfer == null)
                return new DataTable();

            return clsTransferDetailsData.GetTransferDetailsByTransferID(transferId);
        }

        public static DataTable GetAllTransferDetails()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersView);
            return clsTransferDetailsData.GetAllTransferDetails();
        }

        public bool CreateTransferRequest()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersCreate, SourceBranchID);

            if (SourceBranchID <= 0 || TargetBranchID <= 0 || SourceBranchID == TargetBranchID)
                return false;

            if (TransferDetails == null || TransferDetails.Count == 0)
                return false;

            var details = new List<(int ProductID, decimal Quantity)>(TransferDetails.Count);
            foreach (var item in TransferDetails)
            {
                if (item == null || item.ProductID <= 0 || item.Quantity <= 0m)
                    return false;

                details.Add((item.ProductID, item.Quantity));
            }

            int newId = clsBranchTransfersData.AddBranchTransferWithDetails(
                SourceBranchID,
                TargetBranchID,
                RequestedByUserID,
                RequestedByUserID,
                details);

            if (newId <= 0)
                return false;

            TransferID = newId;
            Status = enBranchTransferStatus.Pending;
            return true;
        }

        public bool UpdateTransferRequest(int userId)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersCreate, SourceBranchID);

            if (TransferID <= 0 || Status != enBranchTransferStatus.Pending)
                return false;

            if (SourceBranchID <= 0 || TargetBranchID <= 0 || SourceBranchID == TargetBranchID)
                return false;

            return clsBranchTransfersData.UpdateBranchTransfer(
                TransferID, SourceBranchID, TargetBranchID, (byte)Status, userId);
        }

        public static bool ApproveTransfer(int transferId, int approvedByUserId)
        {
            var transfer = GetBranchTransferByID(transferId);
            if (transfer == null || transfer.Status != enBranchTransferStatus.Pending)
                return false;

            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersApprove, transfer.SourceBranchID);
            return clsBranchTransfersData.ApproveBranchTransfer(transferId, approvedByUserId);
        }

        public bool ExecuteTransfer(int executedByUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersExecute, SourceBranchID);

            if (TransferID <= 0)
            {
                errorMessage = "Invalid transfer ID.";
                return false;
            }

            if (Status != enBranchTransferStatus.Approved)
            {
                errorMessage = "Transfer must be approved before execution.";
                return false;
            }

            if (TransferDetails == null || TransferDetails.Count == 0)
            {
                errorMessage = "Transfer has no items to execute.";
                return false;
            }

            foreach (var item in TransferDetails)
            {
                if (item.ProductID <= 0 || item.Quantity <= 0m)
                {
                    errorMessage = $"Invalid product or quantity for ProductID = {item.ProductID}.";
                    return false;
                }

                bool executed = clsBranchTransfersData.ExecuteTransferItem(
                    TransferID,
                    item.ProductID,
                    item.Quantity,
                    executedByUserId);

                if (!executed)
                {
                    errorMessage = $"Failed to execute ProductID = {item.ProductID}. Check source stock, approval status, and error logs.";
                    return false;
                }
            }

            bool markedExecuted = clsBranchTransfersData.MarkBranchTransferExecuted(TransferID, executedByUserId);
            if (!markedExecuted)
            {
                errorMessage = "Items were transferred, but updating transfer status to Executed failed.";
                return false;
            }

            ExecutedByUserID = executedByUserId;
            ExecutedDate = DateTime.Now;
            Status = enBranchTransferStatus.Executed;
            return true;
        }
        public static bool CancelTransfer(int transferId, int userId)
        {
            var transfer = GetBranchTransferByID(transferId);
            if (transfer == null || transfer.Status != enBranchTransferStatus.Pending)
                return false;

            clsPermissionGuard.EnsurePermission(PermissionCodes.TransfersApprove, transfer.SourceBranchID);

            return clsBranchTransfersData.UpdateBranchTransfer(
                transferId,
                transfer.SourceBranchID,
                transfer.TargetBranchID,
                (byte)enBranchTransferStatus.Cancelled,
                userId);
        }
    }
}