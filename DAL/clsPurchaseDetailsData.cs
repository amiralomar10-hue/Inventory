using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsPurchaseDetailsData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetPurchaseDetailsByInvoiceID(int PurchaseInvoiceID)
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetPurchaseDetailsByInvoiceID", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@PurchaseInvoiceID", PurchaseInvoiceID);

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
                    clsLogEvent.LogError(ex, $"Error in GetPurchaseDetailsByInvoiceID for PurchaseInvoiceID = {PurchaseInvoiceID}.");
                }
            }

            return dtDetails;
        }

        public static DataTable GetAllPurchaseDetails()
        {
            DataTable dtDetails = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAllPurchaseDetails", connection))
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
                    clsLogEvent.LogError(ex, "Error in GetAllPurchaseDetails while executing SP_GetAllPurchaseDetails.");
                }
            }

            return dtDetails;
        }
    }
}
