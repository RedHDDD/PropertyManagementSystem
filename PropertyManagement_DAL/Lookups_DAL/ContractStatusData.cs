using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class ContractStatusData
    {
        public static int AddContractStatus(string StatusNameAr, string StatusNameEn)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[ContractStatuses]
                    ([StatusNameAr], [StatusNameEn])
                VALUES
                    (@StatusNameAr, @StatusNameEn);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter statusNameArParameter = command.Parameters.Add(
                    "@StatusNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                statusNameArParameter.Value = StatusNameAr;

                SqlParameter statusNameEnParameter = command.Parameters.Add(
                    "@StatusNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                statusNameEnParameter.Value = StatusNameEn;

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

        public static bool GetContractStatusByID(
            int ContractStatusID,
            ref string StatusNameAr,
            ref string StatusNameEn
        )
        {
            bool isFound = false;
            string query =
                @"SELECT [ContractStatusID], [StatusNameAr], [StatusNameEn]
                FROM [dbo].[ContractStatuses]
                WHERE [ContractStatusID] = @ContractStatusID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter contractStatusIDParameter = command.Parameters.Add(
                    "@ContractStatusID",
                    SqlDbType.Int
                );
                contractStatusIDParameter.Value = ContractStatusID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            StatusNameAr = Convert.ToString(reader["StatusNameAr"]);
                            StatusNameEn = Convert.ToString(reader["StatusNameEn"]);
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

        public static DataTable GetAllContractStatuses()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [ContractStatusID], [StatusNameAr], [StatusNameEn]
                FROM [dbo].[ContractStatuses];";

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

        public static bool UpdateContractStatus(
            string StatusNameAr,
            string StatusNameEn,
            int ContractStatusID
        )
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[ContractStatuses]
                SET [StatusNameAr] = @StatusNameAr,
                    [StatusNameEn] = @StatusNameEn
                WHERE [ContractStatusID] = @ContractStatusID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter statusNameArParameter = command.Parameters.Add(
                    "@StatusNameAr",
                    SqlDbType.NVarChar,
                    50
                );
                statusNameArParameter.Value = StatusNameAr;

                SqlParameter statusNameEnParameter = command.Parameters.Add(
                    "@StatusNameEn",
                    SqlDbType.NVarChar,
                    50
                );
                statusNameEnParameter.Value = StatusNameEn;

                SqlParameter contractStatusIDParameter = command.Parameters.Add(
                    "@ContractStatusID",
                    SqlDbType.Int
                );
                contractStatusIDParameter.Value = ContractStatusID;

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

        public static bool DeleteContractStatus(int ContractStatusID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[ContractStatuses]
                WHERE [ContractStatusID] = @ContractStatusID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter contractStatusIDParameter = command.Parameters.Add(
                    "@ContractStatusID",
                    SqlDbType.Int
                );
                contractStatusIDParameter.Value = ContractStatusID;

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

        public static bool IsContractStatusExists(int ContractStatusID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[ContractStatuses]
                WHERE [ContractStatusID] = @ContractStatusID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter contractStatusIDParameter = command.Parameters.Add(
                    "@ContractStatusID",
                    SqlDbType.Int
                );
                contractStatusIDParameter.Value = ContractStatusID;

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
