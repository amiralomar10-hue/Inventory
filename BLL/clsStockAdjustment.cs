using System;
using System.Data;
using BLL.Models;
using DAL;

namespace BLL
{
    public class clsStockAdjustment
    {
        public int AdjustmentID { get; private set; }
        public int BranchID { get; set; }
        public clsBranches Branch
        {
            get
            { 
                return clsBranches.GetBranchByID(BranchID); 
            }
        }
        public int ProductID { get; set; }
        public clsProducts Products
        {
            get
            {
                return clsProducts.GetProductByID(ProductID);
            }
        }
        public int UserID { get; set; }
        public clsUsers User
        {
            get
            {
                return clsUsers.GetUserByID(UserID);
            }
        }
        public enAdjustmentType AdjustmentType { get; set; }
        public decimal QuantityChange { get; private set; }
        public string Reason { get; set; }
        public DateTime AdjustmentDate { get; private set; }

        public bool IsNew => AdjustmentID <= 0;

        public clsStockAdjustment()
        {
            AdjustmentID = -1;
            BranchID = 0;
            ProductID = 0;
            UserID = 0;
            AdjustmentType = enAdjustmentType.Increase;
            QuantityChange = 0m;
            Reason = string.Empty;
            AdjustmentDate = DateTime.MinValue;
        }

        private clsStockAdjustment(int adjustmentId, int branchId, int productId, int userId,
            enAdjustmentType adjustmentType, decimal quantityChange, string reason, DateTime adjustmentDate)
        {
            AdjustmentID = adjustmentId;
            BranchID = branchId;
            ProductID = productId;
            UserID = userId;
            AdjustmentType = adjustmentType;
            QuantityChange = quantityChange;
            Reason = reason;
            AdjustmentDate = adjustmentDate;
        }

        public static DataTable GetAllStockAdjustments(int? branchId = null, int? productId = null,
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView, branchId);
            return clsStockAdjustmentsData.GetAllStockAdjustments(branchId, productId, fromDate, toDate);
        }

        public static clsStockAdjustment Find(int adjustmentId)
        {
            if (adjustmentId <= 0)
                return null;

            int branchId = 0, productId = 0, userId = 0;
            byte adjustmentType = 0;
            decimal quantityChange = 0m;
            string reason = string.Empty;
            DateTime adjustmentDate = DateTime.MinValue;

            bool found = clsStockAdjustmentsData.GetStockAdjustmentByID(
                adjustmentId, ref branchId, ref productId, ref userId,
                ref adjustmentType, ref quantityChange, ref reason, ref adjustmentDate);

            if (!found)
                return null;

            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView, branchId);

            return new clsStockAdjustment(
                adjustmentId, branchId, productId, userId,
                (enAdjustmentType)adjustmentType, quantityChange, reason, adjustmentDate);
        }

        public bool Create(decimal quantity, int executedByUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsNew)
            {
                errorMessage = "Stock adjustments are immutable and cannot be updated.";
                return false;
            }

            if (BranchID <= 0)
            {
                errorMessage = "Invalid branch ID.";
                return false;
            }

            if (ProductID <= 0)
            {
                errorMessage = "Invalid product ID.";
                return false;
            }

            if (executedByUserId <= 0)
            {
                errorMessage = "Invalid user ID.";
                return false;
            }

            if (quantity <= 0m)
            {
                errorMessage = "Quantity must be greater than zero.";
                return false;
            }

            if (!Enum.IsDefined(typeof(enAdjustmentType), AdjustmentType))
            {
                errorMessage = "Invalid adjustment type.";
                return false;
            }

            // فحص الصلاحية ونطاق الفرع بنفس أسلوب وحدة النقل
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryAdjust, BranchID);

            string normalizedReason = string.IsNullOrWhiteSpace(Reason) ? null : Reason.Trim();

            int newId = clsStockAdjustmentsData.CreateStockAdjustment(
                BranchID,
                ProductID,
                executedByUserId,
                (byte)AdjustmentType,
                quantity,
                normalizedReason);

            if (newId <= 0)
            {
                errorMessage = "Failed to create stock adjustment. Check branch stock and error logs.";
                return false;
            }

            AdjustmentID = newId;
            UserID = executedByUserId;
            Reason = normalizedReason ?? string.Empty;
            QuantityChange = AdjustmentType == enAdjustmentType.Increase ? quantity : -quantity;
            AdjustmentDate = DateTime.Now;
            return true;
        }
    }
}