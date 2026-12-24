using BLL.Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public class clsBranchInventory
    {
        public enum Mode { AddNew = 1, Update = 2 };

        public int BranchInventoryID { get; set; }
        public int BranchID { get; set; }
        public clsBranches Branch => clsBranches.GetBranchByID(BranchID);

        public int ProductID { get; set; }
        public clsProducts Product => clsProducts.GetProductByID(ProductID);

        public decimal Quantity { get; set; }
        public decimal ReorderLimit { get; set; }
        public DateTime? LastUpdated { get; set; }
        public Mode mode { get; set; }

        public clsBranchInventory()
        {
            this.BranchInventoryID = 0;
            this.BranchID = 0;
            this.ProductID = 0;
            this.Quantity = 0m;
            this.ReorderLimit = 0m;
            this.LastUpdated = DateTime.MinValue;
            this.mode = Mode.AddNew;
        }

        private clsBranchInventory(int branchInventoryID, int branchID, int productID, decimal quantity, decimal reorderLimit, DateTime? lastUpdated)
        {
            this.BranchInventoryID = branchInventoryID;
            this.BranchID = branchID;
            this.ProductID = productID;
            this.Quantity = quantity;
            this.ReorderLimit = reorderLimit;
            this.LastUpdated = lastUpdated;
            this.mode = Mode.Update;
        }

        private static void EnsureNotSalesStaff()
        {
            if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                throw new UnauthorizedAccessException("Sales staff are not allowed to access Branch Inventory.");
        }

        public static DataTable GetAllGetAllBranchInventory()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
            EnsureNotSalesStaff();

            DataTable dt = clsBranchInventoryData.GetAllBranchInventory();

            if (!clsGlobalSession.IsGeneralManager && dt != null && dt.Columns.Contains("BranchID"))
            {
                int myBranchId = clsGlobalSession.BranchID ?? -1;
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"BranchID = {myBranchId}";
                return dv.ToTable();
            }

            return dt;
        }

        public static clsBranchInventory GetBranchInventoryByID(int branchInventoryID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
            EnsureNotSalesStaff();

            int branchID = 0, productID = 0;
            decimal quantity = 0m, reorderLimit = 0m;
            DateTime? lastUpdated = null;

            if (clsBranchInventoryData.GetBranchInventoryByID(branchInventoryID, ref branchID, ref productID, ref quantity, ref reorderLimit, ref lastUpdated))
            {
                if (!clsGlobalSession.IsGeneralManager && clsGlobalSession.BranchID != branchID)
                    throw new UnauthorizedAccessException("You cannot access inventory records of another branch.");

                return new clsBranchInventory(branchInventoryID, branchID, productID, quantity, reorderLimit, lastUpdated);
            }
            return null;
        }

        public static clsBranchInventory GetBranchInventoryByBranchID(int branchID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
            EnsureNotSalesStaff();

            if (!clsGlobalSession.IsGeneralManager && clsGlobalSession.BranchID != branchID)
                throw new UnauthorizedAccessException("You cannot access inventory records of another branch.");

            int branchInventoy = 0, productID = 0;
            decimal quantity = 0m, reorderLimit = 0m;
            DateTime? lastUpdated = null;

            if (clsBranchInventoryData.GetBranchInventoryByBranchID(branchID, ref branchInventoy, ref productID, ref quantity, ref reorderLimit, ref lastUpdated))
            {
                return new clsBranchInventory(branchInventoy, branchID, productID, quantity, reorderLimit, lastUpdated);
            }
            return null;
        }

        public static clsBranchInventory GetBranchInventoryByBranchAndProduct(int BranchID, int ProductID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
            EnsureNotSalesStaff();

            if (!clsGlobalSession.IsGeneralManager && clsGlobalSession.BranchID != BranchID)
                throw new UnauthorizedAccessException("You cannot access inventory records of another branch.");

            int branchInventoy = 0;
            decimal quantity = 0m, reorderLimit = 0m;
            DateTime? lastUpdated = null;

            if (clsBranchInventoryData.GetBranchInventoryByBranchAndProduct(BranchID, ProductID, ref branchInventoy, ref quantity, ref reorderLimit, ref lastUpdated))
            {
                return new clsBranchInventory(branchInventoy, BranchID, ProductID, quantity, reorderLimit, lastUpdated);
            }
            return null;
        }

        private bool AddNewBranchInventory()
        {
            this.BranchInventoryID = clsBranchInventoryData.AddNewBranchInventory(this.BranchID, this.ProductID, this.Quantity, this.ReorderLimit);
            return BranchInventoryID > 0;
        }

        private bool UpdateBranchInventory()
        {
            return clsBranchInventoryData.UpdateBranchInventory(this.BranchInventoryID, this.Quantity, this.ReorderLimit);
        }

        public bool Save()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage, this.BranchID);

            switch (mode)
            {
                case Mode.AddNew:
                    return AddNewBranchInventory();
                case Mode.Update:
                    return UpdateBranchInventory();
                default:
                    return false;
            }
        }

        public static bool DeleteBranchInventory(int id)
        {
            var existing = GetBranchInventoryByID(id);
            if (existing == null) return false;

            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryManage, existing.BranchID);
            return clsBranchInventoryData.DeleteBranchInventory(id);
        }

        public static bool IsExistBranchInventoryByBranchAndProduct(int BranchID, int ProductID)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.InventoryView);
            return clsBranchInventoryData.IsExistBranchInventoryByBranchAndProduct(BranchID, ProductID);
        }

        public static DataTable GetBranchLowStockTable(int branchId)
        {
            if (branchId <= 0)
                throw new ArgumentException("Invalid BranchID.", nameof(branchId));

            if (!clsGlobalSession.HasPermission(PermissionCodes.CatalogManage) &&
                !clsGlobalSession.HasPermission(PermissionCodes.CatalogView) &&
                !clsGlobalSession.HasPermission(PermissionCodes.PurchasesCreate) &&
                !clsGlobalSession.HasPermission(PermissionCodes.PurchasesView))
            {
                throw new UnauthorizedAccessException("You do not have permission to perform this action.");
            }

            int effectiveBranchId = clsGlobalSession.IsGeneralManager
                ? branchId
                : (clsGlobalSession.BranchID ?? 0);

            if (effectiveBranchId <= 0)
                throw new UnauthorizedAccessException("Current user is not assigned to a valid branch.");

            if (!clsGlobalSession.IsGeneralManager && branchId != effectiveBranchId)
                throw new UnauthorizedAccessException("You cannot view stock alerts outside your assigned branch.");

            return clsBranchInventoryData.GetBranchLowStockProducts(effectiveBranchId);
        }

        public static List<mdlBranchStockSuggestion> GetBranchLowStockSuggestions(int branchId)
        {
            DataTable dt = GetBranchLowStockTable(branchId);
            var list = new List<mdlBranchStockSuggestion>(dt.Rows.Count);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new mdlBranchStockSuggestion
                {
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    ProductName = row["ProductName"]?.ToString() ?? string.Empty,
                    Quantity = Convert.ToDecimal(row["Quantity"]),
                    ReorderLimit = Convert.ToDecimal(row["ReorderLimit"]),
                    IsLowStock = Convert.ToBoolean(row["IsLowStock"]),
                    SuggestedQty = Convert.ToDecimal(row["SuggestedQty"])
                });
            }

            return list;
        }
    }
}