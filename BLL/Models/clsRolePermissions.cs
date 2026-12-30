using System;
using System.Collections.Generic;

namespace BLL.Models
{
    public enum RoleIds
    {
        GeneralManager = 1,
        BranchManager = 2,
        WarehouseClerk = 3,
        SalesStaff = 4
    }

    public enum enAdjustmentType : byte
    {
        Increase = 1,
        Decrease = 2
    }

    public static class PermissionCodes
    {
        public const string ViewDashboard = "DASHBOARD_VIEW";
        public const string SalesView = "SALES_VIEW";
        public const string SalesCreate = "SALES_CREATE";
        public const string SalesReturnView = "SALES_RETURN_VIEW";
        public const string SalesReturnCreate = "SALES_RETURN_CREATE";
        public const string SalesReturnApprove = "SALES_RETURN_APPROVE";
        public const string PurchasesView = "PURCHASES_VIEW";
        public const string PurchasesCreate = "PURCHASES_CREATE";
        public const string PurchasesApprove = "PURCHASES_APPROVE";
        public const string PurchasesReceive = "PURCHASES_RECEIVE";
        public const string InventoryView = "INVENTORY_VIEW";
        public const string InventoryManage = "INVENTORY_MANAGE";
        public const string InventoryAdjust = "INVENTORY_ADJUST";

        public const string TransfersView = "TRANSFERS_VIEW";
        public const string TransfersCreate = "TRANSFERS_CREATE";
        public const string TransfersApprove = "TRANSFERS_APPROVE";
        public const string TransfersExecute = "TRANSFERS_EXECUTE";

        public const string CatalogView = "CATALOG_VIEW";
        public const string CatalogManage = "CATALOG_MANAGE";
        public const string ViewCostPrice = "COST_PRICE_VIEW";
        public const string AdminManage = "ADMIN_MANAGE";
        public const string LogsView = "LOGS_VIEW";
    }

    internal static class clsRolePermissions
    {
        private static readonly Dictionary<int, HashSet<string>> _map =
            new Dictionary<int, HashSet<string>>
            {
                [(int)RoleIds.GeneralManager] = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    PermissionCodes.ViewDashboard,
                    PermissionCodes.SalesView,
                    PermissionCodes.SalesReturnView,
                    PermissionCodes.SalesReturnApprove,
                    PermissionCodes.PurchasesView,
                    PermissionCodes.PurchasesApprove,
                    PermissionCodes.PurchasesReceive,
                    PermissionCodes.InventoryView,
                    PermissionCodes.InventoryManage,
                    PermissionCodes.InventoryAdjust,
                    PermissionCodes.TransfersView,
                    PermissionCodes.TransfersCreate,
                    PermissionCodes.TransfersApprove,
                    PermissionCodes.TransfersExecute,
                    PermissionCodes.CatalogView,
                    PermissionCodes.CatalogManage,
                    PermissionCodes.ViewCostPrice,
                    PermissionCodes.AdminManage,
                    PermissionCodes.LogsView
                },

                [(int)RoleIds.BranchManager] = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    PermissionCodes.ViewDashboard,
                    PermissionCodes.SalesView,
                    PermissionCodes.SalesCreate,
                    PermissionCodes.SalesReturnView,
                    PermissionCodes.SalesReturnApprove,
                    PermissionCodes.PurchasesView,
                    PermissionCodes.PurchasesCreate,
                    PermissionCodes.PurchasesApprove,
                    PermissionCodes.PurchasesReceive,
                    PermissionCodes.InventoryView,
                    PermissionCodes.InventoryManage,
                    PermissionCodes.InventoryAdjust,
                    PermissionCodes.TransfersView,
                    PermissionCodes.TransfersCreate,
                    PermissionCodes.TransfersApprove,
                    PermissionCodes.TransfersExecute,
                    PermissionCodes.CatalogView
                },

                [(int)RoleIds.WarehouseClerk] = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    PermissionCodes.ViewDashboard,
                    PermissionCodes.PurchasesView,
                    PermissionCodes.PurchasesReceive,
                    PermissionCodes.InventoryView,
                    PermissionCodes.InventoryManage,
                    PermissionCodes.InventoryAdjust,
                    PermissionCodes.TransfersView,
                    PermissionCodes.TransfersCreate,
                    PermissionCodes.TransfersExecute,
                    PermissionCodes.CatalogView
                },

                [(int)RoleIds.SalesStaff] = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    PermissionCodes.ViewDashboard,
                    PermissionCodes.SalesView,
                    PermissionCodes.SalesCreate,
                    PermissionCodes.SalesReturnView,
                    PermissionCodes.SalesReturnCreate,
                    PermissionCodes.InventoryView,
                    PermissionCodes.CatalogView
                }
            };

        public static IEnumerable<string> GetByRoleId(int roleId) =>
            _map.TryGetValue(roleId, out var perms) ? perms : Array.Empty<string>();
    }
}