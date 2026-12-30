using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsStockAdjustmentsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetAllStockAdjustments(int? BranchID = null, int? ProductID = null,
            DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtAdjustments = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllStockAdjustments", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", (object)BranchID ?? DBNull.Value);
                command.Parameters.AddWithValue("@ProductID", (object)ProductID ?? DBNull.Value);
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtAdjustments.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllStockAdjustments while executing SP_GetAllStockAdjustments.");
                }
            }

            return dtAdjustments;
        }

        public static bool GetStockAdjustmentByID(int AdjustmentID, ref int BranchID, ref int ProductID,
            ref int UserID, ref byte AdjustmentType, ref decimal QuantityChange, ref string Reason,
            ref DateTime AdjustmentDate)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetStockAdjustmentByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@AdjustmentID", AdjustmentID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchID = (int)reader["BranchID"];
                            ProductID = (int)reader["ProductID"];
                            UserID = (int)reader["UserID"];
                            AdjustmentType = (byte)reader["AdjustmentType"];
                            QuantityChange = reader["QuantityChange"] != DBNull.Value ? (decimal)reader["QuantityChange"] : 0m;
                            Reason = reader["Reason"] != DBNull.Value ? (string)reader["Reason"] : string.Empty;
                            AdjustmentDate = (DateTime)reader["AdjustmentDate"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsEventLogger.LogError(ex, $"Error in GetStockAdjustmentByID for AdjustmentID = {AdjustmentID}.");
                }
            }

            return isFound;
        }

        // AdjustmentType: 1 = Increase, 2 = Decrease. Quantity is always a POSITIVE number;
        // the SP stores QuantityChange with the right sign. Returns the new AdjustmentID, or -1 on failure.
        public static int CreateStockAdjustment(int BranchID, int ProductID, int UserID,
            byte AdjustmentType, decimal Quantity, string Reason)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_CreateStockAdjustment", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@ProductID", ProductID);
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@AdjustmentType", AdjustmentType);
                SqlParameter qtyParam = new SqlParameter("@Quantity", SqlDbType.Decimal)
                {
                    Precision = 18,
                    Scale = 3,
                    Value = Quantity
                };
                command.Parameters.Add(qtyParam);
                command.Parameters.AddWithValue("@Reason", (object)Reason ?? DBNull.Value);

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
                    clsEventLogger.LogError(ex, $"Error in CreateStockAdjustment for BranchID = {BranchID}, ProductID = {ProductID}.");
                }
            }

            return ID;
        }
    }
}
