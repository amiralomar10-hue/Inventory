using System;
using System.Data;
using DAL;

namespace BLL
{
    public static class clsAuditLog
    {
        public static DataTable GetAuditLogs(int? userId, DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
                throw new ArgumentException("From date cannot be later than To date.");

            return clsAuditLogData.GetAuditLog(userId, null, null, fromDate, toDate);
        }

        public static bool AddLog(int? userId, string action, string entityName, string entityId, string details)
        {
            if (string.IsNullOrWhiteSpace(action))
                return false;

            return clsAuditLogData.AddNewAuditLog(userId ?? 0, action.Trim(), entityName, int.TryParse(entityId, out int parsedId) ? (int?)parsedId : null, details, details) > 0;
        }
    }
}