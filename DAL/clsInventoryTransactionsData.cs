using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsInventoryTransactionsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetInventoryTransactions(int? BranchID = null, int? ProductID = null,
            byte? TransactionType = null, DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtTransactions = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetInventoryTransactions", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", (object)BranchID ?? DBNull.Value);
                command.Parameters.AddWithValue("@ProductID", (object)ProductID ?? DBNull.Value);
                command.Parameters.AddWithValue("@TransactionType", (object)TransactionType ?? DBNull.Value);
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtTransactions.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetInventoryTransactions while executing SP_GetInventoryTransactions.");
                }
            }

            return dtTransactions;
        }

        public static int AddNewInventoryTransaction(int BranchID, int ProductID, int UserID,
            byte TransactionType, decimal QuantityChange, int? ReferenceID)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewInventoryTransaction", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@ProductID", ProductID);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@TransactionType", TransactionType);

                command.Parameters.AddWithValue("@QuantityChange", QuantityChange);

                command.Parameters.AddWithValue("@ReferenceID", (object)ReferenceID ?? DBNull.Value);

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
                    clsLogEvent.LogError(ex, $"Error in AddNewInventoryTransaction for BranchID = {BranchID}, ProductID = {ProductID}.");
                }
            }

            return ID;
        }
    }
}