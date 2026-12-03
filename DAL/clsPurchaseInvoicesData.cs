using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsPurchaseInvoicesData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllPurchaseInvoices()
        {
            DataTable dtInvoices = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllPurchaseInvoices", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtInvoices.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAllPurchaseInvoices while executing SP_GetAllPurchaseInvoices.");
                }
            }

            return dtInvoices;
        }

        public static bool GetPurchaseInvoiceByID(int PurchaseInvoiceID, ref int SupplierID, ref int BranchID,
            ref int CreatedByUserID, ref DateTime InvoiceDate, ref decimal TotalAmount)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetPurchaseInvoiceByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PurchaseInvoiceID", PurchaseInvoiceID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            SupplierID = (int)reader["SupplierID"];
                            BranchID = (int)reader["BranchID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            InvoiceDate = (DateTime)reader["InvoiceDate"];
                            TotalAmount = reader["TotalAmount"] != DBNull.Value ? (decimal)reader["TotalAmount"] : 0m;
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetPurchaseInvoiceByID for PurchaseInvoiceID = {PurchaseInvoiceID}.");
                }
            }

            return isFound;
        }

        // Details must be a DataTable with exactly three columns, in this order:
        //   ProductID (int), Quantity (decimal), UnitCost (decimal)
        // Creates the invoice + its lines + the inventory increase in one SQL Transaction.
        // Returns the new PurchaseInvoiceID, or -1 on failure (the reason is saved in ErrorLog).
        public static int CreatePurchaseInvoice(int SupplierID, int BranchID, int CreatedByUserID, DataTable Details)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_CreatePurchaseInvoice", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SupplierID", SupplierID);
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@UserID", CreatedByUserID);

                SqlParameter detailsParam = command.Parameters.AddWithValue("@Details", Details);
                detailsParam.SqlDbType = SqlDbType.Structured;
                detailsParam.TypeName = "dbo.PurchaseDetailsType";

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        ID = Convert.ToInt32(result);
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in CreatePurchaseInvoice for SupplierID = {SupplierID}, BranchID = {BranchID}.");
                }
            }

            return ID;
        }
    }
}
