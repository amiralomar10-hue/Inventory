using System;
using System.Data;
using DAL;

namespace BLL
{
    public static class clsErrorLog
    {
        public static DataTable GetErrorLogs(DateTime fromDate, DateTime toDate)
        {
            if (fromDate.Date > toDate.Date)
                throw new ArgumentException("From date cannot be later than To date.");

            return clsErrorLogData.GetErrorLogs(fromDate.Date, toDate.Date);
        }

        public static int LogError(Exception ex, string source = null, int? userId = null)
        {
            if (ex == null)
                return -1;

            string resolvedSource = string.IsNullOrWhiteSpace(source) ? ex.Source : source;
            string innerMessage = ex.InnerException?.ToString();

            return clsErrorLogData.AddErrorLog(
                userId: userId,
                source: resolvedSource,
                message: ex.Message,
                stackTrace: ex.StackTrace,
                innerException: innerMessage);
        }
    }
}