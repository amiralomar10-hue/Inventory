using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using BLL.Models;
using ValidationAttributes;

namespace BLL
{
    public class clsPurachaseInvoies
    {
        public int PurchaseInvoiceID { get; set; }

        [Required("Supplier ID is required!")]
        public int SupplierID { get; set; }
        public clsSuppliers Supplier => clsSuppliers.GetSupplierByID(SupplierID);

        [Required("BranchID ID is required!")]
        public int BranchID { get; set; }
        public clsBranches Branch => clsBranches.GetBranchByID(BranchID);

        [Required("Created By User ID is required!")]
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser => clsUsers.GetUserByID(CreatedByUserID);

        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<mdlPurchaseDetails> PurchaseDetails { get; set; } = new List<mdlPurchaseDetails>();

        public clsPurachaseInvoies()
        {
            this.PurchaseInvoiceID = 0;
            this.SupplierID = 0;
            this.BranchID = 0;
            this.CreatedByUserID = 0;
            this.InvoiceDate = DateTime.MinValue;
            this.TotalAmount = 0m;
        }

        private clsPurachaseInvoies(int purchaseInviterID, int supplierID, int branchID, int createByUserID, DateTime invoiceDate, decimal totalAmount)
        {
            this.PurchaseInvoiceID = purchaseInviterID;
            this.SupplierID = supplierID;
            this.BranchID = branchID;
            this.CreatedByUserID = createByUserID;
            this.InvoiceDate = invoiceDate;
            this.TotalAmount = totalAmount;
        }

        private static void EnsurePurchasesAccess()
        {
            if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                throw new UnauthorizedAccessException("Sales staff are not allowed to access Purchases.");

            bool allowed = clsGlobalSession.HasPermission(PermissionCodes.PurchasesCreate)
                        || clsGlobalSession.HasPermission(PermissionCodes.PurchasesApprove)
                        || clsGlobalSession.HasPermission(PermissionCodes.PurchasesReceive);

            if (!allowed)
                throw new UnauthorizedAccessException("You do not have permission to access Purchases.");
        }

        public static DataTable GetAllPurchaseInvoices()
        {
            EnsurePurchasesAccess();

            DataTable dt = clsPurchaseInvoicesData.GetAllPurchaseInvoices();

            if (!clsGlobalSession.IsGeneralManager && dt != null && dt.Columns.Contains("BranchID"))
            {
                int myBranchId = clsGlobalSession.BranchID ?? -1;
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"BranchID = {myBranchId}";
                return dv.ToTable();
            }

            return dt;
        }

        public static clsPurachaseInvoies GetPurchaseInvoiceByID(int purchaseInviterID)
        {
            EnsurePurchasesAccess();

            int SupplierID = 0, BranchID = 0, CreateByUserID = 0;
            DateTime InvoiceDate = DateTime.MinValue;
            decimal TotalAmount = 0m;

            if (clsPurchaseInvoicesData.GetPurchaseInvoiceByID(purchaseInviterID, ref SupplierID, ref BranchID, ref CreateByUserID, ref InvoiceDate, ref TotalAmount))
            {
                if (!clsGlobalSession.IsGeneralManager && clsGlobalSession.BranchID != BranchID)
                    throw new UnauthorizedAccessException("You cannot view purchase invoices of another branch.");

                return new clsPurachaseInvoies(purchaseInviterID, SupplierID, BranchID, CreateByUserID, InvoiceDate, TotalAmount);
            }

            return null;
        }

        public static DataTable GetPurchaseDetailsByInvoiceID(int purchaseInvoiceID)
        {
            EnsurePurchasesAccess();
            return clsPurchaseDetailsData.GetPurchaseDetailsByInvoiceID(purchaseInvoiceID);
        }

        public static DataTable GetAllPurchaseDetails()
        {
            EnsurePurchasesAccess();
            return clsPurchaseDetailsData.GetAllPurchaseDetails();
        }

        public bool CreatePurchaseInvoice()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.PurchasesCreate, this.BranchID);

            if (clsGlobalSession.RoleID == (int)RoleIds.SalesStaff)
                throw new UnauthorizedAccessException("Sales staff cannot create purchase invoices.");

            DataTable dtDetails = new DataTable();
            dtDetails.Columns.Add("ProductID", typeof(int));
            dtDetails.Columns.Add("Quantity", typeof(decimal));
            dtDetails.Columns.Add("UnitCost", typeof(decimal));

            foreach (var item in PurchaseDetails)
            {
                if (item.ProductID <= 0 || item.Quantity <= 0 || item.UnitCost < 0)
                    throw new ArgumentException("Invalid value in purchase invoice details.");

                dtDetails.Rows.Add(item.ProductID, item.Quantity, item.UnitCost);
            }

            this.PurchaseInvoiceID = clsPurchaseInvoicesData.CreatePurchaseInvoice(
                SupplierID, BranchID, CreatedByUserID, dtDetails);

            return PurchaseInvoiceID > 0;
        }
    }
}