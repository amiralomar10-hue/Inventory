using BLL.Models;
using DAL;
using System;
using System.Collections.Generic;
using System.Data;

namespace BLL
{
    public enum enSaleInvoiceStatus : byte
    {
        Completed = 1,
        Cancelled = 2
       
    }

    public class clsSaleInvoices
    {
        public int SaleInvoiceID { get; set; }
        public int BranchID { get; set; }
        public clsBranches Branches => clsBranches.GetBranchByID(BranchID);
        public int CreatedByUserID { get; set; }
        public clsUsers CreatedByUser => clsUsers.GetUserByID(CreatedByUserID);
        public DateTime InvoiceDate { get; set; }
        public decimal TotalAmount { get; set; }
        public enSaleInvoiceStatus Status { get; set; }
        public List<mdlSaleDetails> SaleDetails { get; set; } = new List<mdlSaleDetails>();

        public clsSaleInvoices()
        {
            SaleInvoiceID = -1;
            InvoiceDate = DateTime.Now;
            Status = enSaleInvoiceStatus.Completed;
        }

        private clsSaleInvoices(int saleInvoiceID, int branchID, int createdByUserID,
            DateTime invoiceDate, decimal totalAmount, byte status)
        {
            SaleInvoiceID = saleInvoiceID;
            BranchID = branchID;
            CreatedByUserID = createdByUserID;
            InvoiceDate = invoiceDate;
            TotalAmount = totalAmount;
            Status = (enSaleInvoiceStatus)status;
        }

        public static DataTable GetAllSaleInvoices()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);

            int? effectiveBranchId = clsGlobalSession.IsGeneralManager
                ? null
                : clsGlobalSession.BranchID;

            return clsSaleInvoicesData.GetAllSaleInvoices(effectiveBranchId, null, null, null);
        }

        public static DataTable GetAllSaleInvoices(int? branchId, enSaleInvoiceStatus? status,
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);

            int? effectiveBranchId = clsGlobalSession.IsGeneralManager
                ? branchId
                : clsGlobalSession.BranchID;

            byte? statusByte = status.HasValue ? (byte)status.Value : (byte?)null;

            return clsSaleInvoicesData.GetAllSaleInvoices(effectiveBranchId, statusByte, fromDate, toDate);
        }

        public static clsSaleInvoices GetSaleInvoiceByID(int saleInvoiceId)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);

            int branchId = 0, createdBy = 0;
            DateTime date = DateTime.MinValue;
            decimal total = 0m;
            byte status = 1;

            if (!clsSaleInvoicesData.GetSaleInvoiceByID(saleInvoiceId, ref branchId, ref createdBy, ref date, ref total, ref status))
                return null;

            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView, branchId);
            return new clsSaleInvoices(saleInvoiceId, branchId, createdBy, date, total, status);
        }


        public static DataTable GetSaleDetailsByInvoiceID(int saleInvoiceId)
        {
            var invoice = GetSaleInvoiceByID(saleInvoiceId);
            if (invoice == null)
                return new DataTable();

            return clsSaleDetailsData.GetSaleDetailsByInvoiceID(saleInvoiceId);
        }

        public bool CreateSaleInvoice()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesCreate, BranchID);

            if (SaleDetails == null || SaleDetails.Count == 0)
                return false;

            // مطابق لـ dbo.SaleDetailsType (ProductID INT, Quantity DECIMAL)
            DataTable dtDetails = new DataTable();
            dtDetails.Columns.Add("ProductID", typeof(int));
            dtDetails.Columns.Add("Quantity", typeof(decimal));

            foreach (var item in SaleDetails)
            {
                dtDetails.Rows.Add(item.ProductID, Convert.ToDecimal(item.Quantity));
            }

            int newId = clsSaleInvoicesData.CreateSaleInvoice(BranchID, CreatedByUserID, dtDetails);
            if (newId <= 0)
                return false;

            SaleInvoiceID = newId;
            return true;
        }

        public static bool CancelSaleInvoice(int saleInvoiceId, int userId)
        {
            var invoice = GetSaleInvoiceByID(saleInvoiceId);
            if (invoice == null)
                return false;

            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesReturnApprove, invoice.BranchID);
            return clsSaleInvoicesData.CancelSaleInvoice(saleInvoiceId, userId);
        }

        public static DataTable GetSaleInvoiceDetails(int saleInvoiceId)
        {
            var invoice = GetSaleInvoiceByID(saleInvoiceId);
            if (invoice == null)
                return new DataTable();
            
            return clsSaleDetailsData.GetSaleDetailsByInvoiceID(saleInvoiceId);
        }
    }
}