
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsSaleDetailsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetSaleDetailsByInvoiceID(int SaleInvoiceID)
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetSaleDetailsByInvoiceID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@SaleInvoiceID", SaleInvoiceID);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtDetails.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in GetSaleDetailsByInvoiceID for SaleInvoiceID = {SaleInvoiceID}.");
                }
            }

            return dtDetails;
        }

        public static DataTable GetAllSaleDetails()
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllSaleDetails", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtDetails.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAllSaleDetails while executing SP_GetAllSaleDetails.");
                }
            }

            return dtDetails;
        }
    }
}
