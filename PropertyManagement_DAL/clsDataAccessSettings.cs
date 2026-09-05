using System;
using System.Configuration;

namespace PropertyManagement_DataAccess
{
    public static class clsDataAccessSettings
    {
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[
                    "MainConnection"
                ];
                if (settings == null)
                    throw new InvalidOperationException(
                        "Connection string 'MainConnection' was not found in App.config."
                    );
                return settings.ConnectionString;
            }
        }
    }
}
