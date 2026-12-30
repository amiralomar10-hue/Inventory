using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using BLL.Models;
using DAL;

namespace BLL
{
    public class clsSaleReturn
    {
        public int ReturnID { get; private set; }
        public int SaleInvoiceID { get; set; }
        public clsSaleInvoices saleInvoice
        {
            get
            {
                return clsSaleInvoices.GetSaleInvoiceByID(SaleInvoiceID);
            }
        }
        public int BranchID { get; set; }
        public clsBranches Branch
        {
            get
            {
                return clsBranches.GetBranchByID(BranchID);
            }
        }
        public int CreatedByUserID { get; private set; }
        public clsUsers CreatedByUser
        {
            get
            {
                return clsUsers.GetUserByID(CreatedByUserID);
            }
        }
        public DateTime ReturnDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Reason { get; set; }

        public List<mdlSaleReturnDetails> Details { get; set; }

        public bool IsNew => ReturnID <= 0;

        public clsSaleReturn()
        {
            ReturnID = -1;
            SaleInvoiceID = 0;
            BranchID = 0;
            CreatedByUserID = 0;
            ReturnDate = DateTime.MinValue;
            TotalAmount = 0m;
            Reason = string.Empty;
            Details = new List<mdlSaleReturnDetails>();
        }

        private clsSaleReturn(int returnId, int saleInvoiceId, int branchId, int createdByUserId,
            DateTime returnDate, decimal totalAmount, string reason, List<mdlSaleReturnDetails> details)
        {
            ReturnID = returnId;
            SaleInvoiceID = saleInvoiceId;
            BranchID = branchId;
            CreatedByUserID = createdByUserId;
            ReturnDate = returnDate;
            TotalAmount = totalAmount;
            Reason = reason;
            Details = details ?? new List<mdlSaleReturnDetails>();
        }

        public static DataTable GetAllSaleReturns(int? branchId = null, int? saleInvoiceId = null,
            DateTime? fromDate = null, DateTime? toDate = null)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView, branchId);
            return clsSaleReturnsData.GetAllSaleReturns(branchId, saleInvoiceId, fromDate, toDate);
        }

        public static DataTable GetSaleReturnDetailsTable(int returnId)
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);
            if (returnId <= 0)
                return new DataTable();

            return clsSaleReturnDetailsData.GetSaleReturnDetailsByReturnID(returnId);
        }

        public static DataTable GetAllSaleReturnDetails()
        {
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView);
            return clsSaleReturnDetailsData.GetAllSaleReturnDetails();
        }

        public static clsSaleReturn Find(int returnId)
        {
            if (returnId <= 0)
                return null;

            int saleInvoiceId = 0, branchId = 0, createdByUserId = 0;
            DateTime returnDate = DateTime.MinValue;
            decimal totalAmount = 0m;
            string reason = string.Empty;

            bool found = clsSaleReturnsData.GetSaleReturnByID(
                returnId, ref saleInvoiceId, ref branchId, ref createdByUserId,
                ref returnDate, ref totalAmount, ref reason);

            if (!found)
                return null;

            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesView, branchId);

            DataTable dtDetails = clsSaleReturnDetailsData.GetSaleReturnDetailsByReturnID(returnId);
            var detailsList = new List<mdlSaleReturnDetails>();

            foreach (DataRow row in dtDetails.Rows)
            {
                detailsList.Add(new mdlSaleReturnDetails
                {
                    ReturnDetailID = row["ReturnDetailID"] != DBNull.Value ? Convert.ToInt32(row["ReturnDetailID"]) : 0,
                    ReturnID = returnId,
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    Quantity = Convert.ToDecimal(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"])
                });
            }

            return new clsSaleReturn(
                returnId, saleInvoiceId, branchId, createdByUserId,
                returnDate, totalAmount, reason, detailsList);
        }

        public void AddDetail(int productId, decimal quantity, decimal unitPrice = 0m,
            string productName = "", string sku = "")
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid ProductID.", nameof(productId));

            if (quantity <= 0m)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));

            var existing = Details.FirstOrDefault(d => d.ProductID == productId);
            if (existing != null)
            {
                existing.Quantity += quantity;
                if (unitPrice > 0m)
                    existing.UnitPrice = unitPrice;
            }
            else
            {
                Details.Add(new mdlSaleReturnDetails(productId, quantity, unitPrice));
            }
        }

        private DataTable BuildDetailsTvp()
        {
            // مطابق لنوع dbo.SaleReturnDetailsType (ProductID INT PRIMARY KEY, Quantity DECIMAL(18,3))
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductID", typeof(int));
            dt.Columns.Add("Quantity", typeof(decimal));

            foreach (var item in Details)
            {
                dt.Rows.Add(item.ProductID, item.Quantity);
            }

            return dt;
        }

        public bool Create(int createdByUserId, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (!IsNew)
            {
                errorMessage = "Sale returns are immutable and cannot be modified.";
                return false;
            }

            if (SaleInvoiceID <= 0)
            {
                errorMessage = "Please specify a valid Sale Invoice ID.";
                return false;
            }

            if (createdByUserId <= 0)
            {
                errorMessage = "Invalid user ID.";
                return false;
            }

            if (Details == null || Details.Count == 0)
            {
                errorMessage = "The return must contain at least one product.";
                return false;
            }

            if (Details.Any(d => d.ProductID <= 0 || d.Quantity <= 0m))
            {
                errorMessage = "All returned items must have a valid product and quantity greater than zero.";
                return false;
            }

            if (Details.Select(d => d.ProductID).Distinct().Count() != Details.Count)
            {
                errorMessage = "Duplicate products are not allowed in the same sale return.";
                return false;
            }

            // فحص الصلاحية ونطاق الفرع
            clsPermissionGuard.EnsurePermission(PermissionCodes.SalesReturnCreate, BranchID > 0 ? (int?)BranchID : null);

            DataTable tvpDetails = BuildDetailsTvp();
            string normalizedReason = string.IsNullOrWhiteSpace(Reason) ? null : Reason.Trim();

            int newId = clsSaleReturnsData.CreateSaleReturn(
                SaleInvoiceID,
                createdByUserId,
                tvpDetails,
                normalizedReason);

            if (newId <= 0)
            {
                errorMessage = "Failed to create sale return. Ensure the invoice is Completed, quantities do not exceed remaining sold quantities, and check error logs.";
                return false;
            }

            // إعادة تحميل الرأس والتفاصيل لحفظ BranchID و TotalAmount المحسوبين في SQL Server
            clsSaleReturn created = Find(newId);
            if (created != null)
            {
                ReturnID = created.ReturnID;
                BranchID = created.BranchID;
                CreatedByUserID = created.CreatedByUserID;
                ReturnDate = created.ReturnDate;
                TotalAmount = created.TotalAmount;
                Reason = created.Reason;
                Details = created.Details;
            }
            else
            {
                ReturnID = newId;
                CreatedByUserID = createdByUserId;
                Reason = normalizedReason ?? string.Empty;
                ReturnDate = DateTime.Now;
            }

            return true;
        }
    }
}