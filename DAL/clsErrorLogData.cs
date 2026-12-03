using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsErrorLogData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetErrorLog(DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtErrors = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetErrorLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtErrors.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetErrorLog while executing SP_GetErrorLog.");
                }
            }

            return dtErrors;
        }

        public static int AddNewErrorLog(int? ErrorNumber, string ErrorMessage, string ProcedureName,
            int? ErrorLine, int? UserID)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewErrorLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@ErrorNumber", (object)ErrorNumber ?? DBNull.Value);
                command.Parameters.AddWithValue("@ErrorMessage", (object)ErrorMessage ?? DBNull.Value);
                command.Parameters.AddWithValue("@ProcedureName", (object)ProcedureName ?? DBNull.Value);
                command.Parameters.AddWithValue("@ErrorLine", (object)ErrorLine ?? DBNull.Value);
                command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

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
                    
                    clsLogEvent.LogError(ex, "Error in AddNewErrorLog while executing SP_AddNewErrorLog.");
                }
            }

            return ID;
        }
    }
}