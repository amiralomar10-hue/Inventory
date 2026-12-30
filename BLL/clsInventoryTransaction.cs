using System;
using System.Data;
using DAL;

namespace BLL
{
    public static class clsInventoryTransaction
    {
        public static DataTable GetTransactions(
            int? branchId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null,
            int? productId = null,
            byte? transactionType = null)
        {
            if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
                throw new ArgumentException("From date cannot be later than To date.");

            return clsInventoryTransactionsData.GetInventoryTransactions(
                BranchID: branchId,
                ProductID: productId,
                TransactionType: transactionType,
                FromDate: fromDate,
                ToDate: toDate);
        }

        public static int AddTransaction(
            int branchId,
            int productId,
            int userId,
            byte transactionType,
            decimal quantityChange,
            int? referenceId = null)
        {
            if (branchId <= 0)
                throw new ArgumentOutOfRangeException(nameof(branchId));

            if (productId <= 0)
                throw new ArgumentOutOfRangeException(nameof(productId));

            if (userId <= 0)
                throw new ArgumentOutOfRangeException(nameof(userId));

            if (quantityChange == 0)
                throw new ArgumentException("Quantity change cannot be zero.", nameof(quantityChange));

            return clsInventoryTransactionsData.AddNewInventoryTransaction(
                BranchID: branchId,
                ProductID: productId,
                UserID: userId,
                TransactionType: transactionType,
                QuantityChange: quantityChange,
                ReferenceID: referenceId);
        }
    }
}