using System;
using System.Data;
using DAL;

namespace BLL
{
    public enum enAuditAction
    {
        Insert = 1,
        Update = 2,
        Delete = 3,
        Approve = 4,
        Cancel = 5,
        Login = 6,
        Logout = 7
    }

    public class clsAuditLog
    {
        public int AuditID { get; private set; }
        public int UserID { get; private set; }
        public string Action { get; private set; }
        public string TableName { get; private set; }
        public int? RecordID { get; private set; }
        public string OldValues { get; private set; }
        public string NewValues { get; private set; }

      
        public static int AddNewAuditLog(
            int userId,
            enAuditAction action,
            string tableName,
            int? recordId = null,
            string oldValues = null,
            string newValues = null,
            int? fallbackUserIdForErrorLog = null)
        {
            return AddNewAuditLog(
                userId: userId,
                action: action.ToString(),
                tableName: tableName,
                recordId: recordId,
                oldValues: oldValues,
                newValues: newValues,
                fallbackUserIdForErrorLog: fallbackUserIdForErrorLog
            );
        }

        public static int AddNewAuditLog(
            int userId,
            string action,
            string tableName,
            int? recordId = null,
            string oldValues = null,
            string newValues = null,
            int? fallbackUserIdForErrorLog = null)
        {
            if (userId <= 0) return -1;
            if (string.IsNullOrWhiteSpace(action) || string.IsNullOrWhiteSpace(tableName)) return -1;

            try
            {
                int auditId = clsAuditLogData.AddNewAuditLog(
                    UserID: userId,
                    Action: action.Trim(),
                    TableName: tableName.Trim(),
                    RecordID: recordId,
                    OldValues: oldValues,
                    NewValues: newValues
                );

                if (auditId <= 0)
                {
                    clsErrorLog.AddNewErrorLog(
                        errorNumber: null,
                        errorMessage: $"SP_AddNewAuditLog returned non-positive ID ({auditId}) for Table={tableName}, Action={action}, RecordID={recordId}.",
                        procedureName: $"{nameof(clsAuditLog)}.{nameof(AddNewAuditLog)}",
                        errorLine: null,
                        userId: fallbackUserIdForErrorLog ?? userId
                    );
                }

                return auditId;
            }
            catch (Exception ex)
            {
                clsErrorLog.AddNewErrorLog(
                    ex: ex,
                    procedureName: $"{nameof(clsAuditLog)}.{nameof(AddNewAuditLog)}",
                    userId: fallbackUserIdForErrorLog ?? userId
                );
                return -1;
            }
        }

        
        public static DataTable GetAuditLog(
            int? userId = null,
            string tableName = null,
            int? recordId = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            return clsAuditLogData.GetAuditLog(
                UserID: userId,
                TableName: string.IsNullOrWhiteSpace(tableName) ? null : tableName.Trim(),
                RecordID: recordId,
                FromDate: fromDate,
                ToDate: toDate
            );
        }
    }
}