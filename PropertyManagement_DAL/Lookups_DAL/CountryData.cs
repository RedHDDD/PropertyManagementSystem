using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class CountryData
    {
        public static int AddCountry(string CountryCode, string CountryNameAr, string CountryNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Countries]
                    ([CountryCode], [CountryNameAr], [CountryNameEn])
                VALUES
                    (@CountryCode, @CountryNameAr, @CountryNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter countryCodeParameter = command.Parameters.Add(
                    "@CountryCode",
                    SqlDbType.Char,
                    2
                );
                countryCodeParameter.Value = CountryCode;

                SqlParameter countryNameArParameter = command.Parameters.Add(
                    "@CountryNameAr",
                    SqlDbType.NVarChar,
                    100
                );
                countryNameArParameter.Value = CountryNameAr;

                SqlParameter countryNameEnParameter = command.Parameters.Add(
                    "@CountryNameEn",
                    SqlDbType.NVarChar,
                    100
                );
                countryNameEnParameter.Value = CountryNameEn;

                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        newId = Convert.ToInt32(result);
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return newId;
        }

        public static bool GetCountryByID(
            int CountryID,
            ref string CountryCode,
            ref string CountryNameAr,
            ref string CountryNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [CountryID], [CountryCode], [CountryNameAr], [CountryNameEn]
                FROM [dbo].[Countries]
                WHERE [CountryID] = @CountryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter countryIDParameter = command.Parameters.Add(
                    "@CountryID",
                    SqlDbType.Int
                );
                countryIDParameter.Value = CountryID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            CountryCode = Convert.ToString(reader["CountryCode"]);
                            CountryNameAr = Convert.ToString(reader["CountryNameAr"]);
                            CountryNameEn = Convert.ToString(reader["CountryNameEn"]);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return isFound;
        }

        public static DataTable GetAllCountries()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [CountryID], [CountryCode], [CountryNameAr], [CountryNameEn]
                FROM [dbo].[Countries];";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                try
                {
                    adapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return dataTable;
        }

        public static bool UpdateCountry(
            string CountryCode,
            string CountryNameAr,
            string CountryNameEn,
            int CountryID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Countries]
                SET [CountryCode] = @CountryCode,
                    [CountryNameAr] = @CountryNameAr,
                    [CountryNameEn] = @CountryNameEn
                WHERE [CountryID] = @CountryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter countryCodeParameter = command.Parameters.Add(
                    "@CountryCode",
                    SqlDbType.Char,
                    2
                );
                countryCodeParameter.Value = CountryCode;

                SqlParameter countryNameArParameter = command.Parameters.Add(
                    "@CountryNameAr",
                    SqlDbType.NVarChar,
                    100
                );
                countryNameArParameter.Value = CountryNameAr;

                SqlParameter countryNameEnParameter = command.Parameters.Add(
                    "@CountryNameEn",
                    SqlDbType.NVarChar,
                    100
                );
                countryNameEnParameter.Value = CountryNameEn;

                SqlParameter countryIDParameter = command.Parameters.Add(
                    "@CountryID",
                    SqlDbType.Int
                );
                countryIDParameter.Value = CountryID;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return rowsAffected > 0;
        }

        public static bool DeleteCountry(int CountryID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Countries]
                WHERE [CountryID] = @CountryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter countryIDParameter = command.Parameters.Add(
                    "@CountryID",
                    SqlDbType.Int
                );
                countryIDParameter.Value = CountryID;

                try
                {
                    connection.Open();
                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                }
            }

            return rowsAffected > 0;
        }

        public static bool IsCountryExists(int CountryID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Countries]
                WHERE [CountryID] = @CountryID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter countryIDParameter = command.Parameters.Add(
                    "@CountryID",
                    SqlDbType.Int
                );
                countryIDParameter.Value = CountryID;

                try
                {
                    connection.Open();
                    return command.ExecuteScalar() != null;
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);
                    return false;
                }
            }
        }
    }
}
