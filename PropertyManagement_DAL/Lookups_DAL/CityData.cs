using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class CityData
    {
        public static int AddCity(string CityNameAr, string CityNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Cities]
                    ([CityNameAr], [CityNameEn])
                VALUES
                    (@CityNameAr, @CityNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityNameArParameter = command.Parameters.Add(
                    "@CityNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                cityNameArParameter.Value = CityNameAr;

                SqlParameter cityNameEnParameter = command.Parameters.Add(
                    "@CityNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                cityNameEnParameter.Value = CityNameEn;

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

        public static bool GetCityByID(int CityID, ref string CityNameAr, ref string CityNameEn)
        {
            bool isFound = false;
            string query =
                @"SELECT [CityID], [CityNameAr], [CityNameEn]
                FROM [dbo].[Cities]
                WHERE [CityID] = @CityID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            CityNameAr = Convert.ToString(reader["CityNameAr"]);
                            CityNameEn = Convert.ToString(reader["CityNameEn"]);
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

        public static DataTable GetAllCities()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [CityID], [CityNameAr], [CityNameEn]
                FROM [dbo].[Cities];";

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

        public static bool UpdateCity(string CityNameAr, string CityNameEn, int CityID)
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Cities]
                SET [CityNameAr] = @CityNameAr,
                    [CityNameEn] = @CityNameEn
                WHERE [CityID] = @CityID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityNameArParameter = command.Parameters.Add(
                    "@CityNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                cityNameArParameter.Value = CityNameAr;

                SqlParameter cityNameEnParameter = command.Parameters.Add(
                    "@CityNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                cityNameEnParameter.Value = CityNameEn;

                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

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

        public static bool DeleteCity(int CityID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Cities]
                WHERE [CityID] = @CityID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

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

        public static bool IsCityExists(int CityID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Cities]
                WHERE [CityID] = @CityID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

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
