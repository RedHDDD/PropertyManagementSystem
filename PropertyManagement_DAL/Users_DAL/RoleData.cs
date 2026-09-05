using System;
using System.Data;
using System.Data.SqlClient;
using PropertyManagement_DataAccess;

namespace PropertyManagement.DataAccess
{
    public static class RoleData
    {
        public static int AddRole(string RoleName, int Permissions)
        {
            int newId = -1;
            string query =
                @"INSERT INTO [dbo].[Roles]
                    ([RoleName], [Permissions])
                VALUES
                    (@RoleName, @Permissions);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter roleNameParameter = command.Parameters.Add(
                    "@RoleName",
                    SqlDbType.NVarChar,
                    50
                );
                roleNameParameter.Value = RoleName;

                SqlParameter permissionsParameter = command.Parameters.Add(
                    "@Permissions",
                    SqlDbType.Int
                );
                permissionsParameter.Value = Permissions;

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

        public static bool GetRoleByID(int RoleID, ref string RoleName, ref int Permissions)
        {
            bool isFound = false;
            string query =
                @"SELECT [RoleID], [RoleName], [Permissions]
                FROM [dbo].[Roles]
                WHERE [RoleID] = @RoleID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter roleIDParameter = command.Parameters.Add("@RoleID", SqlDbType.Int);
                roleIDParameter.Value = RoleID;

                try
                {
                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isFound = true;
                            RoleName = Convert.ToString(reader["RoleName"]);
                            Permissions = Convert.ToInt32(reader["Permissions"]);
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

        public static DataTable GetAllRoles()
        {
            DataTable dataTable = new DataTable();
            string query =
                @"SELECT [RoleID], [RoleName], [Permissions]
                FROM [dbo].[Roles];";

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

        public static bool UpdateRole(string RoleName, int Permissions, int RoleID)
        {
            int rowsAffected = 0;
            string query =
                @"UPDATE [dbo].[Roles]
                SET [RoleName] = @RoleName,
                    [Permissions] = @Permissions
                WHERE [RoleID] = @RoleID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter roleNameParameter = command.Parameters.Add(
                    "@RoleName",
                    SqlDbType.NVarChar,
                    50
                );
                roleNameParameter.Value = RoleName;

                SqlParameter permissionsParameter = command.Parameters.Add(
                    "@Permissions",
                    SqlDbType.Int
                );
                permissionsParameter.Value = Permissions;

                SqlParameter roleIDParameter = command.Parameters.Add("@RoleID", SqlDbType.Int);
                roleIDParameter.Value = RoleID;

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

        public static bool DeleteRole(int RoleID)
        {
            int rowsAffected = 0;
            string query =
                @"DELETE FROM [dbo].[Roles]
                WHERE [RoleID] = @RoleID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter roleIDParameter = command.Parameters.Add("@RoleID", SqlDbType.Int);
                roleIDParameter.Value = RoleID;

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

        public static bool IsRoleExists(int RoleID)
        {
            string query =
                @"SELECT TOP (1) 1
                FROM [dbo].[Roles]
                WHERE [RoleID] = @RoleID;";

            using (
                SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)
            )
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                SqlParameter roleIDParameter = command.Parameters.Add("@RoleID", SqlDbType.Int);
                roleIDParameter.Value = RoleID;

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
