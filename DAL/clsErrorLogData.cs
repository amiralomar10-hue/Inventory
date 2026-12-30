using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public static class clsErrorLogData
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetErrorLogs(DateTime? fromDate = null, DateTime? toDate = null)
        {
            DataTable dtErrors = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetErrorLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@FromDate", SqlDbType.Date).Value =
                    fromDate.HasValue ? (object)fromDate.Value.Date : DBNull.Value;

                command.Parameters.Add("@ToDate", SqlDbType.Date).Value =
                    toDate.HasValue ? (object)toDate.Value.Date : DBNull.Value;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dtErrors.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetErrorLogs while executing SP_GetErrorLog.");
                }
            }

            return dtErrors;
        }
        public static int AddErrorLog(
            int? userId,
            string source,
            string message,
            string stackTrace,
            string innerException)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message is required.", nameof(message));

            int newId = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddErrorLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserID", SqlDbType.Int).Value =
                    userId.HasValue ? (object)userId.Value : DBNull.Value;

                command.Parameters.Add("@Source", SqlDbType.NVarChar, 150).Value =
                    string.IsNullOrWhiteSpace(source) ? DBNull.Value : (object)source.Trim();

                command.Parameters.Add("@Message", SqlDbType.NVarChar, -1).Value = message;

                command.Parameters.Add("@StackTrace", SqlDbType.NVarChar, -1).Value =
                    stackTrace == null ? DBNull.Value : (object)stackTrace;

                command.Parameters.Add("@InnerException", SqlDbType.NVarChar, -1).Value =
                    innerException == null ? DBNull.Value : (object)innerException;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value && int.TryParse(result.ToString(), out int parsedId))
                    {
                        newId = parsedId;
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, $"Error in AddErrorLog for Source = {source}.");
                }
            }

            return newId;
        }
    }
}