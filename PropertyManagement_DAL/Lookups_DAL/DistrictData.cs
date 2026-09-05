using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class DistrictData
    {
        public static int AddDistrict(int CityID, string DistrictNameAr, string DistrictNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Districts]
                    ([CityID], [DistrictNameAr], [DistrictNameEn])
                VALUES
                    (@CityID, @DistrictNameAr, @DistrictNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

                SqlParameter districtNameArParameter = command.Parameters.Add(
                    "@DistrictNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                districtNameArParameter.Value = DistrictNameAr;

                SqlParameter districtNameEnParameter = command.Parameters.Add(
                    "@DistrictNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                districtNameEnParameter.Value = DistrictNameEn;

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

        public static bool GetDistrictByID(
            int DistrictID,
            ref int CityID,
            ref string DistrictNameAr,
            ref string DistrictNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [DistrictID], [CityID], [DistrictNameAr], [DistrictNameEn]
                FROM [dbo].[Districts]
                WHERE [DistrictID] = @DistrictID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            CityID = Convert.ToInt32(reader["CityID"]);
                            DistrictNameAr = Convert.ToString(reader["DistrictNameAr"]);
                            DistrictNameEn = Convert.ToString(reader["DistrictNameEn"]);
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

        public static DataTable GetAllDistricts()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [DistrictID], [CityID], [DistrictNameAr], [DistrictNameEn]
                FROM [dbo].[Districts];";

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

        public static bool UpdateDistrict(
            int CityID,
            string DistrictNameAr,
            string DistrictNameEn,
            int DistrictID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Districts]
                SET [CityID] = @CityID,
                    [DistrictNameAr] = @DistrictNameAr,
                    [DistrictNameEn] = @DistrictNameEn
                WHERE [DistrictID] = @DistrictID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter cityIDParameter = command.Parameters.Add("@CityID", SqlDbType.Int);
                cityIDParameter.Value = CityID;

                SqlParameter districtNameArParameter = command.Parameters.Add(
                    "@DistrictNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                districtNameArParameter.Value = DistrictNameAr;

                SqlParameter districtNameEnParameter = command.Parameters.Add(
                    "@DistrictNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                districtNameEnParameter.Value = DistrictNameEn;

                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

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

        public static bool DeleteDistrict(int DistrictID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Districts]
                WHERE [DistrictID] = @DistrictID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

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

        public static bool IsDistrictExists(int DistrictID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Districts]
                WHERE [DistrictID] = @DistrictID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter districtIDParameter = command.Parameters.Add(
                    "@DistrictID",
                    SqlDbType.Int
                );
                districtIDParameter.Value = DistrictID;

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
