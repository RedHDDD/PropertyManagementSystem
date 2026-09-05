using System;

namespace PropertyManagement_DataAccess
{
    public static class Logs
    {
        public static void LogException(Exception ex)
        {
            if (ex == null)
                return;

            Write("EXCEPTION", ex.ToString());
        }

        public static void LogError(string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
                return;

            Write("ERROR", errorMessage);
        }

        private static void Write(string logType, string message)
        {
            string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] " + $"[{logType}] {message}";

            //  Database or TXT.
            //  Trace.WriteLine(logEntry);
        }
    }
}
