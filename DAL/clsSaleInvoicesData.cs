using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsSaleInvoicesData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAllSaleInvoices(int? BranchID = null, byte? Status = null,
            DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtInvoices = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllSaleInvoices", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", (object)BranchID ?? DBNull.Value);
                command.Parameters.AddWithValue("@Status", (object)Status ?? DBNull.Value);
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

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
                    clsLogEvent.LogError(ex, "Error in GetAllSaleInvoices while executing SP_GetAllSaleInvoices.");
                }
            }

            return dtInvoices;
        }

        public static bool GetSaleInvoiceByID(int SaleInvoiceID, ref int BranchID, ref int CreatedByUserID,
            ref DateTime InvoiceDate, ref decimal TotalAmount, ref byte Status)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetSaleInvoiceByID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SaleInvoiceID", SaleInvoiceID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            BranchID = (int)reader["BranchID"];
                            CreatedByUserID = (int)reader["CreatedByUserID"];
                            InvoiceDate = (DateTime)reader["InvoiceDate"];
                            TotalAmount = reader["TotalAmount"] != DBNull.Value ? (decimal)reader["TotalAmount"] : 0m;
                            Status = (byte)reader["Status"];
                        }
                    }
                }
                catch (Exception ex)
                {
                    isFound = false;
                    clsLogEvent.LogError(ex, $"Error in GetSaleInvoiceByID for SaleInvoiceID = {SaleInvoiceID}.");
                }
            }

            return isFound;
        }

        public static int CreateSaleInvoice(int BranchID, int UserID, DataTable Details)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_CreateSaleInvoice", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BranchID", BranchID);
                command.Parameters.AddWithValue("@UserID", UserID);

                SqlParameter detailsParam = command.Parameters.AddWithValue("@Details", Details);
                detailsParam.SqlDbType = SqlDbType.Structured;
                detailsParam.TypeName = "dbo.SaleDetailsType";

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
                    clsLogEvent.LogError(ex, $"Error in CreateSaleInvoice for BranchID = {BranchID}.");
                }
            }

            return ID;
        }

        public static bool CancelSaleInvoice(int SaleInvoiceID, int UserID)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_CancelSaleInvoice", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SaleInvoiceID", SaleInvoiceID);
                command.Parameters.AddWithValue("@UserID", UserID);

                try
                {
                    connection.Open();
                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, $"Error in CancelSaleInvoice for SaleInvoiceID = {SaleInvoiceID}.");
                    return false;
                }
            }

            return true;
        }
    }
}
