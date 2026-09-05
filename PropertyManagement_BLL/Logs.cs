using System;

namespace PropertyManagement_Business
{
    public static class Logs
    {
        public static void LogException(Exception ex)
        {
            PropertyManagement_DataAccess.Logs.LogException(ex);
        }

        public static void LogError(string errorMessage)
        {
            PropertyManagement_DataAccess.Logs.LogError(errorMessage);
        }
    }
}
