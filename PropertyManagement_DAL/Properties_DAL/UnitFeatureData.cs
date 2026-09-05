using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class UnitFeatureData
    {
        public static int AddUnitFeature(
            int? ResidentialPropertyID,
            int? CommercialPropertyID,
            int FeatureID
        )
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[UnitFeatures]
                    ([ResidentialPropertyID], [CommercialPropertyID], [FeatureID])
                VALUES
                    (@ResidentialPropertyID, @CommercialPropertyID, @FeatureID);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value =
                    (object)ResidentialPropertyID ?? DBNull.Value;

                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = (object)CommercialPropertyID ?? DBNull.Value;

                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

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

        public static bool GetUnitFeatureByID(
            int UnitFeatureID,
            ref int? ResidentialPropertyID,
            ref int? CommercialPropertyID,
            ref int FeatureID
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [UnitFeatureID], [ResidentialPropertyID], [CommercialPropertyID], [FeatureID]
                FROM [dbo].[UnitFeatures]
                WHERE [UnitFeatureID] = @UnitFeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter unitFeatureIDParameter = command.Parameters.Add(
                    "@UnitFeatureID",
                    SqlDbType.Int
                );
                unitFeatureIDParameter.Value = UnitFeatureID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            ResidentialPropertyID =
                                reader["ResidentialPropertyID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["ResidentialPropertyID"]);
                            CommercialPropertyID =
                                reader["CommercialPropertyID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["CommercialPropertyID"]);
                            FeatureID = Convert.ToInt32(reader["FeatureID"]);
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

        public static DataTable GetAllUnitFeatures()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [UnitFeatureID], [ResidentialPropertyID], [CommercialPropertyID], [FeatureID]
                FROM [dbo].[UnitFeatures];";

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

        public static bool UpdateUnitFeature(
            int? ResidentialPropertyID,
            int? CommercialPropertyID,
            int FeatureID,
            int UnitFeatureID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[UnitFeatures]
                SET [ResidentialPropertyID] = @ResidentialPropertyID,
                    [CommercialPropertyID] = @CommercialPropertyID,
                    [FeatureID] = @FeatureID
                WHERE [UnitFeatureID] = @UnitFeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter residentialPropertyIDParameter = command.Parameters.Add(
                    "@ResidentialPropertyID",
                    SqlDbType.Int
                );
                residentialPropertyIDParameter.Value =
                    (object)ResidentialPropertyID ?? DBNull.Value;

                SqlParameter commercialPropertyIDParameter = command.Parameters.Add(
                    "@CommercialPropertyID",
                    SqlDbType.Int
                );
                commercialPropertyIDParameter.Value = (object)CommercialPropertyID ?? DBNull.Value;

                SqlParameter featureIDParameter = command.Parameters.Add(
                    "@FeatureID",
                    SqlDbType.Int
                );
                featureIDParameter.Value = FeatureID;

                SqlParameter unitFeatureIDParameter = command.Parameters.Add(
                    "@UnitFeatureID",
                    SqlDbType.Int
                );
                unitFeatureIDParameter.Value = UnitFeatureID;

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

        public static bool DeleteUnitFeature(int UnitFeatureID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[UnitFeatures]
                WHERE [UnitFeatureID] = @UnitFeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter unitFeatureIDParameter = command.Parameters.Add(
                    "@UnitFeatureID",
                    SqlDbType.Int
                );
                unitFeatureIDParameter.Value = UnitFeatureID;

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

        public static bool IsUnitFeatureExists(int UnitFeatureID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[UnitFeatures]
                WHERE [UnitFeatureID] = @UnitFeatureID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter unitFeatureIDParameter = command.Parameters.Add(
                    "@UnitFeatureID",
                    SqlDbType.Int
                );
                unitFeatureIDParameter.Value = UnitFeatureID;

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

        public static bool DeleteResidentialUnitFeatures(int residentialPropertyID)
        {
            int rowsAffected = 0;

            string query =
                @"DELETE FROM [dbo].[UnitFeatures]
          WHERE [ResidentialPropertyID] = @ResidentialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ResidentialPropertyID", SqlDbType.Int).Value =
                    residentialPropertyID;

                try
                {
                    connection.Open();

                    rowsAffected = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Logs.LogException(ex);

                    return false;
                }
            }

            return true;
        }

        public static bool DeleteCommercialUnitFeatures(int commercialPropertyID)
        {
            string query =
                @"DELETE FROM [dbo].[UnitFeatures]
          WHERE [CommercialPropertyID] = @CommercialPropertyID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@CommercialPropertyID", SqlDbType.Int).Value =
                    commercialPropertyID;

                try
                {
                    connection.Open();

                    command.ExecuteNonQuery();

                    return true;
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
