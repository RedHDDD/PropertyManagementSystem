using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class AirConditionTypeData
    {
        public static int AddAirConditionType(
            string AirConditionTypeNameAr,
            string AirConditionTypeNameEn
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[AirConditionTypes]
                    ([AirConditionTypeNameAr], [AirConditionTypeNameEn])
                VALUES
                    (@AirConditionTypeNameAr, @AirConditionTypeNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter airConditionTypeNameArParameter = command.Parameters.Add(
                    "@AirConditionTypeNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                airConditionTypeNameArParameter.Value = AirConditionTypeNameAr;

                SqlParameter airConditionTypeNameEnParameter = command.Parameters.Add(
                    "@AirConditionTypeNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                airConditionTypeNameEnParameter.Value = AirConditionTypeNameEn;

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

        public static bool GetAirConditionTypeByID(
            int AirConditionTypeID,
            ref string AirConditionTypeNameAr,
            ref string AirConditionTypeNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [AirConditionTypeID], [AirConditionTypeNameAr], [AirConditionTypeNameEn]
                FROM [dbo].[AirConditionTypes]
                WHERE [AirConditionTypeID] = @AirConditionTypeID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = AirConditionTypeID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            AirConditionTypeNameAr = Convert.ToString(
                                reader["AirConditionTypeNameAr"]
                            );
                            AirConditionTypeNameEn = Convert.ToString(
                                reader["AirConditionTypeNameEn"]
                            );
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

        public static DataTable GetAllAirConditionTypes()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [AirConditionTypeID], [AirConditionTypeNameAr], [AirConditionTypeNameEn]
                FROM [dbo].[AirConditionTypes];";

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

        public static bool UpdateAirConditionType(
            string AirConditionTypeNameAr,
            string AirConditionTypeNameEn,
            int AirConditionTypeID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[AirConditionTypes]
                SET [AirConditionTypeNameAr] = @AirConditionTypeNameAr,
                    [AirConditionTypeNameEn] = @AirConditionTypeNameEn
                WHERE [AirConditionTypeID] = @AirConditionTypeID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter airConditionTypeNameArParameter = command.Parameters.Add(
                    "@AirConditionTypeNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                airConditionTypeNameArParameter.Value = AirConditionTypeNameAr;

                SqlParameter airConditionTypeNameEnParameter = command.Parameters.Add(
                    "@AirConditionTypeNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                airConditionTypeNameEnParameter.Value = AirConditionTypeNameEn;

                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = AirConditionTypeID;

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

        public static bool DeleteAirConditionType(int AirConditionTypeID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[AirConditionTypes]
                WHERE [AirConditionTypeID] = @AirConditionTypeID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = AirConditionTypeID;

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

        public static bool IsAirConditionTypeExists(int AirConditionTypeID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[AirConditionTypes]
                WHERE [AirConditionTypeID] = @AirConditionTypeID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter airConditionTypeIDParameter = command.Parameters.Add(
                    "@AirConditionTypeID",
                    SqlDbType.Int
                );
                airConditionTypeIDParameter.Value = AirConditionTypeID;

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
