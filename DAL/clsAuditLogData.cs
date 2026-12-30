using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public static class clsAuditLogData
    {
        private static readonly string ConnectionString = ConfigurationManager.ConnectionStrings["MyConnection"]?.ConnectionString
            ?? throw new InvalidOperationException("Connection string 'MyConnection' not found.");

        public static DataTable GetAuditLog(
            int? userId = null,
            string tableName = null,
            int? recordId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            DataTable dtAudit = new DataTable();

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_GetAuditLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserID", SqlDbType.Int).Value =
                    userId.HasValue ? (object)userId.Value : DBNull.Value;

                command.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value =
                    string.IsNullOrWhiteSpace(tableName) ? DBNull.Value : (object)tableName.Trim();

                command.Parameters.Add("@RecordID", SqlDbType.Int).Value =
                    recordId.HasValue ? (object)recordId.Value : DBNull.Value;

                command.Parameters.Add("@FromDate", SqlDbType.DateTime).Value =
                    fromDate.HasValue ? (object)fromDate.Value : DBNull.Value;

                command.Parameters.Add("@ToDate", SqlDbType.DateTime).Value =
                    toDate.HasValue ? (object)toDate.Value : DBNull.Value;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        dtAudit.Load(reader);
                    }
                }
                catch (Exception ex)
                {
                    clsEventLogger.LogError(ex, "Error in GetAuditLog while executing SP_GetAuditLog.");
                }
            }

            return dtAudit;
        }

        public static int AddNewAuditLog(
            int userId,
            string action,
            string tableName,
            int? recordId,
            string oldValues,
            string newValues)
        {
            if (string.IsNullOrWhiteSpace(action))
                throw new ArgumentException("Action is required.", nameof(action));

            int newId = -1;

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand("SP_AddNewAuditLog", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                command.Parameters.Add("@Action", SqlDbType.NVarChar, 100).Value = action.Trim();
                command.Parameters.Add("@TableName", SqlDbType.NVarChar, 128).Value =
                    string.IsNullOrWhiteSpace(tableName) ? DBNull.Value : (object)tableName.Trim();

                command.Parameters.Add("@RecordID", SqlDbType.Int).Value =
                    recordId.HasValue ? (object)recordId.Value : DBNull.Value;

                command.Parameters.Add("@OldValues", SqlDbType.NVarChar, -1).Value =
                    oldValues == null ? DBNull.Value : (object)oldValues;

                command.Parameters.Add("@NewValues", SqlDbType.NVarChar, -1).Value =
                    newValues == null ? DBNull.Value : (object)newValues;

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
                    clsEventLogger.LogError(
                        ex,
                        $"Error in AddNewAuditLog for TableName = {tableName}, Action = {action}.");
                }
            }

            return newId;
        }
    }
}