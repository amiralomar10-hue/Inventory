using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsSaleReturnsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllSaleReturns(int? BranchID = null, int? SaleInvoiceID = null,
            DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtReturns = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllSaleReturns", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", (object)BranchID ?? DBNull.Value);
                command.Parameters.AddWithValue("@SaleInvoiceID", (object)SaleInvoiceID ?? DBNull.Value);
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtReturns.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAllSaleReturns while executing SP_GetAllSaleReturns.");
                }
            }

            return dtReturns;
        }

        public static bool GetSaleReturnByID(int ReturnID, ref int SaleInvoiceID, ref int BranchID,
            ref int CreatedByUserID, ref DateTime ReturnDate, ref decimal TotalAmount, ref string Reason)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetSaleReturnByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ReturnID", ReturnID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            SaleInvoiceID = (int)reader["SaleInvoiceID"];
                            BranchID = (int)reader["BranchID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            ReturnDate = (DateTime)reader["ReturnDate"];
                            TotalAmount = reader["TotalAmount"] != DBNull.Value ? (decimal)reader["TotalAmount"] : 0m;
                            Reason = reader["Reason"] != DBNull.Value ? (string)reader["Reason"] : string.Empty;
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetSaleReturnByID for ReturnID = {ReturnID}.");
                }
            }

            return isFound;
        }

       
        public static int CreateSaleReturn(int SaleInvoiceID, int UserID, DataTable Details, string Reason)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_CreateSaleReturn", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SaleInvoiceID", SaleInvoiceID);
                command.Parameters.AddWithValue("@UserID", UserID);

                SqlParameter detailsParam = command.Parameters.AddWithValue("@Details", Details);
                detailsParam.SqlDbType = SqlDbType.Structured;
                detailsParam.TypeName = "dbo.SaleReturnDetailsType";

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
                    clsLogEvent.LogError(ex, $"Error in CreateSaleReturn for SaleInvoiceID = {SaleInvoiceID}.");
                }
            }

            return ID;
        }
    }
}
