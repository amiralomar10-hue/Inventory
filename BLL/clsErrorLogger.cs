using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using DAL;

namespace BLL
{
    public class clsErrorLog
    {
        public int ErrorLogID { get; private set; }
        public int? ErrorNumber { get; private set; }
        public string ErrorMessage { get; private set; }
        public string ProcedureName { get; private set; }
        public int? ErrorLine { get; private set; }
        public int? UserID { get; private set; }

        public static int AddNewErrorLog(
            Exception ex,
            string procedureName,
            int? userId = null,
            int? fallbackErrorNumber = null,
            int? fallbackErrorLine = null)
        {
            if (ex == null) return -1;

            int? errorNumber = fallbackErrorNumber;
            int? errorLine = fallbackErrorLine;
            string message = ex.Message;

            if (ex is SqlException sqlEx)
            {
                errorNumber = sqlEx.Number;
                errorLine = sqlEx.LineNumber;
            }
            else if (errorLine == null)
            {
                errorLine = ExtractLineNumber(ex);
            }

            if (ex.InnerException != null && !string.IsNullOrWhiteSpace(ex.InnerException.Message))
            {
                message = $"{ex.Message} | Inner: {ex.InnerException.Message}";
            }

            try
            {
                return clsErrorLogData.AddNewErrorLog(
                    ErrorNumber: errorNumber,
                    ErrorMessage: message,
                    ProcedureName: procedureName ?? "Unknown",
                    ErrorLine: errorLine,
                    UserID: userId
                );
            }
            catch (Exception loggingEx)
            {
                WriteToEventLogFallback(ex, procedureName, loggingEx.Message);
                return -1;
            }
        }


        public static int AddNewErrorLog(
            int? errorNumber,
            string errorMessage,
            string procedureName,
            int? errorLine,
            int? userId = null)
        {
            try
            {
                return clsErrorLogData.AddNewErrorLog(
                    ErrorNumber: errorNumber,
                    ErrorMessage: errorMessage,
                    ProcedureName: procedureName ?? "Unknown",
                    ErrorLine: errorLine,
                    UserID: userId
                );
            }
            catch (Exception loggingEx)
            {
                WriteToEventLogFallback(
                    new Exception(errorMessage),
                    procedureName,
                    loggingEx.Message
                );
                return -1;
            }
        }

      
        public static DataTable GetErrorLog(DateTime? fromDate = null, DateTime? toDate = null)
        {
            return clsErrorLogData.GetErrorLog(fromDate, toDate);
        }

        private static int? ExtractLineNumber(Exception ex)
        {
            if (string.IsNullOrWhiteSpace(ex?.StackTrace)) return null;

            var st = new StackTrace(ex, true);
            for (int i = 0; i < st.FrameCount; i++)
            {
                int line = st.GetFrame(i).GetFileLineNumber();
                if (line > 0) return line;
            }

            return null;
        }

        private static void WriteToEventLogFallback(
            Exception originalEx,
            string procedureName,
            string fallbackReason)
        {
            try
            {
                const string source = "InventoryApp";
                if (!EventLog.SourceExists(source))
                {
                    EventLog.CreateEventSource(source, "Application");
                }

                string text =
                    $"Procedure/Location: {procedureName}\n" +
                    $"Message: {originalEx?.Message}\n" +
                    $"StackTrace: {originalEx?.StackTrace}\n" +
                    $"Fallback Reason: {fallbackReason}";

                EventLog.WriteEntry(source, text, EventLogEntryType.Error);
            }
            catch
            {
                
            }
        }
    }
}