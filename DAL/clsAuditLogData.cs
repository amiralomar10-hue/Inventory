using LogEvent;
using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class clsAuditLogData
    {
        private static readonly string ConnectionString =
            System.Configuration.ConfigurationManager.ConnectionStrings["connectionString"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'connectionString' not found.");

        public static DataTable GetAuditLog(int? UserID = null, string TableName = null, int? RecordID = null,
            DateTime? FromDate = null, DateTime? ToDate = null)
        {
            DataTable dtAudit = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAuditLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);
                command.Parameters.AddWithValue("@TableName", (object)TableName ?? DBNull.Value);
                command.Parameters.AddWithValue("@RecordID", (object)RecordID ?? DBNull.Value);
                command.Parameters.AddWithValue("@FromDate", (object)FromDate ?? DBNull.Value);
                command.Parameters.AddWithValue("@ToDate", (object)ToDate ?? DBNull.Value);

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dtAudit.Load(reader);
                        }
                    }
                }
                catch (Exception ex)
                {
                    clsLogEvent.LogError(ex, "Error in GetAuditLog while executing SP_GetAuditLog.");
                }
            }

            return dtAudit;
        }

        public static int AddNewAuditLog(int UserID, string Action, string TableName, int? RecordID,
            string OldValues, string NewValues)
        {
            int ID = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewAuditLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@UserID", UserID);
                command.Parameters.AddWithValue("@Action", Action);
                command.Parameters.AddWithValue("@TableName", TableName);
                command.Parameters.AddWithValue("@RecordID", (object)RecordID ?? DBNull.Value);
                command.Parameters.AddWithValue("@OldValues", (object)OldValues ?? DBNull.Value);
                command.Parameters.AddWithValue("@NewValues", (object)NewValues ?? DBNull.Value);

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
                    clsLogEvent.LogError(ex, $"Error in AddNewAuditLog for TableName = {TableName}, Action = {Action}.");
                }
            }

            return ID;
        }
    }
}