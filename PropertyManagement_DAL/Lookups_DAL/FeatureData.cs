using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class FeatureData
    {
        public static int AddFeature(string FeatureNameAr, string FeatureNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Features]
                    ([FeatureNameAr], [FeatureNameEn])
                VALUES
                    (@FeatureNameAr, @FeatureNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter featureNameArParameter = command.Parameters.Add(
                    "@FeatureNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                featureNameArParameter.Value = FeatureNameAr;

                SqlParameter featureNameEnParameter = command.Parameters.Add(
                    "@FeatureNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                featureNameEnParameter.Value = FeatureNameEn;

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

        public static bool GetFeatureByID(
            int FeatureID,
            ref string FeatureNameAr,
            ref string FeatureNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [FeatureID], [FeatureNameAr], [FeatureNameEn]
                FROM [dbo].[Features]
                WHERE [FeatureID] = @FeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            FeatureNameAr = Convert.ToString(reader["FeatureNameAr"]);
                            FeatureNameEn = Convert.ToString(reader["FeatureNameEn"]);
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

        public static DataTable GetAllFeatures()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [FeatureID], [FeatureNameAr], [FeatureNameEn]
                FROM [dbo].[Features];";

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

        public static bool UpdateFeature(string FeatureNameAr, string FeatureNameEn, int FeatureID)
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Features]
                SET [FeatureNameAr] = @FeatureNameAr,
                    [FeatureNameEn] = @FeatureNameEn
                WHERE [FeatureID] = @FeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter featureNameArParameter = command.Parameters.Add(
                    "@FeatureNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                featureNameArParameter.Value = FeatureNameAr;

                SqlParameter featureNameEnParameter = command.Parameters.Add(
                    "@FeatureNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                featureNameEnParameter.Value = FeatureNameEn;

                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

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

        public static bool DeleteFeature(int FeatureID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Features]
                WHERE [FeatureID] = @FeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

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

        public static bool IsFeatureExists(int FeatureID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Features]
                WHERE [FeatureID] = @FeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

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
